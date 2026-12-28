using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using Unity.Burst;
using Unity.Mathematics;

/// <summary>
/// Reads a file that <see cref="Encrypt"/> wrote as if it were the plain file. Only the parts that are read get decrypted and checked, so
/// <c>AssetBundle.LoadFromStream</c> can take single assets out of a large LZ4 bundle.
/// </summary>
/// <remarks>
/// Ready-made asset viewers no longer open such a file. The game holds the key, so somebody who searches the game for it still gets the content.
/// Cipher: ChaCha20-Poly1305 (RFC 8439), one nonce and one tag per chunk of 64 KiB. An older version of the same file passes the check.
/// Keep the stream open until the bundle is unloaded, then dispose it. Not safe for use by two threads at once.
/// Opens a real file: a bundle in StreamingAssets on Android lies packed inside the app and probably has to be copied out first. Tested on Windows only.
/// Needs the packages Burst and Mathematics and an assembly definition with <c>Allow 'unsafe' Code</c>. Without Burst it takes five to eight times as long.
/// </remarks>
public sealed unsafe class EncryptedBundleStream : Stream
{
    private const int ChunkSize = 65536, TagSize = 16, HeaderSize = 16, KeySize = 32;

    private readonly FileStream _file;
    private readonly byte[] _key;
    /// <summary>8 random bytes, then the length of the plain file. Every tag covers it.</summary>
    private readonly byte[] _header = new byte[HeaderSize];
    /// <summary>The buffer of the last closed stream, so that files opened one after the other share one.</summary>
    private static byte[] s_spare;
    private byte[] _chunk = Interlocked.Exchange(ref s_spare, null) ?? new byte[ChunkSize + TagSize];
    private long _chunkIndex = -1;
    private long _position;

    /// <summary>True after a read met a damaged block. Unity only logs that exception and goes on with a broken asset, so ask here after loading.</summary>
    public bool IsDamaged { get; private set; }

    /// <summary>Opens an encrypted file.</summary>
    /// <param name="path">A file written by <see cref="Encrypt"/>.</param>
    /// <param name="key">The 32 bytes the file was encrypted with.</param>
    /// <exception cref="InvalidDataException">The file is damaged or was changed. The same exception comes from <see cref="Read"/>.</exception>
    public EncryptedBundleStream(string path, byte[] key)
    {
        _key = CheckKey(key);
        _file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1); // 1: no second buffer below _chunk
        try
        {
            ReadFully(_header, HeaderSize);
            Length = BitConverter.ToInt64(_header, 8);
            if (Length < 0 || Length > _file.Length || _file.Length != HeaderSize + Length + (Length + ChunkSize - 1) / ChunkSize * TagSize) throw Damaged();
        }
        catch { _file.Dispose(); throw; }
    }

    /// <inheritdoc/>
    public override bool CanRead => true;
    /// <inheritdoc/>
    public override bool CanSeek => true;
    /// <inheritdoc/>
    public override bool CanWrite => false;
    /// <summary>The length of the plain file.</summary>
    public override long Length { get; }
    /// <inheritdoc/>
    public override long Position { get => _position; set => _position = value >= 0 ? value : throw new ArgumentOutOfRangeException(nameof(value)); }

    /// <summary>Encrypts a finished bundle. Belongs into the build, not into the game.</summary>
    /// <param name="source">The plain file, already compressed.</param>
    /// <param name="target">The file to write.</param>
    /// <param name="key">32 random bytes.</param>
    public static void Encrypt(string source, string target, byte[] key)
    {
        CheckKey(key);
        using FileStream from = File.OpenRead(source), to = File.Create(target);
        byte[] header = new byte[HeaderSize], chunk = new byte[ChunkSize + TagSize];
        RandomNumberGenerator.Fill(header.AsSpan(0, 8));
        BitConverter.TryWriteBytes(header.AsSpan(8), from.Length);
        to.Write(header, 0, HeaderSize);
        uint* nonce = stackalloc uint[3];
        for (long done = 0, index = 0; done < from.Length; index++)
        {
            int size = (int)Math.Min(ChunkSize, from.Length - done);
            for (int read = 0; read < size;)
            {
                int n = from.Read(chunk, read, size - read);
                if (n == 0) throw new EndOfStreamException(source);
                read += n;
            }
            fixed (byte* k = key, h = header, c = chunk)
            {
                nonce[0] = ((uint*)h)[0];
                nonce[1] = ((uint*)h)[1];
                nonce[2] = checked((uint)index);
                ChaChaPoly.Xor((uint*)k, nonce, c, size);
                ChaChaPoly.Tag((uint*)k, nonce, h, c, size, (uint*)(c + size));
            }
            to.Write(chunk, 0, size + TagSize);
            done += size;
        }
    }

    /// <inheritdoc/>
    public override int Read(byte[] buffer, int offset, int count)
    {
        int total = 0;
        while (total < count && _position < Length)
        {
            LoadChunk(_position / ChunkSize);
            int at = (int)(_position % ChunkSize);
            int n = (int)Math.Min(Math.Min(count - total, ChunkSize - at), Length - _position);
            Buffer.BlockCopy(_chunk, at, buffer, offset + total, n);
            total += n;
            _position += n;
        }
        return total;
    }

    /// <inheritdoc/>
    public override long Seek(long offset, SeekOrigin origin) => Position = offset + (origin == SeekOrigin.Begin ? 0 : origin == SeekOrigin.Current ? _position : Length);

    /// <inheritdoc/>
    public override void Flush() { }
    /// <inheritdoc/>
    public override void SetLength(long value) => throw new NotSupportedException();
    /// <inheritdoc/>
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _file.Dispose();
            _chunkIndex = -1; // a read after this must fail at the closed file, not return data of the next stream
            if (Interlocked.Exchange(ref _chunk, null) is { } chunk) s_spare = chunk;
        }
        base.Dispose(disposing);
    }

    private void LoadChunk(long index)
    {
        if (index == _chunkIndex) return;
        _chunkIndex = -1;
        int size = (int)Math.Min(ChunkSize, Length - index * ChunkSize);
        _file.Position = HeaderSize + index * (ChunkSize + TagSize);
        ReadFully(_chunk, size + TagSize);
        fixed (byte* k = _key, h = _header, c = _chunk)
        {
            uint* nonce = stackalloc uint[3] { ((uint*)h)[0], ((uint*)h)[1], (uint)index };
            uint* tag = stackalloc uint[4];
            ChaChaPoly.Tag((uint*)k, nonce, h, c, size, tag);
            if (!CryptographicOperations.FixedTimeEquals(new ReadOnlySpan<byte>(tag, TagSize), new ReadOnlySpan<byte>(c + size, TagSize))) throw Damaged();
            ChaChaPoly.Xor((uint*)k, nonce, c, size);
        }
        _chunkIndex = index;
    }

    private void ReadFully(byte[] buffer, int count)
    {
        for (int read = 0; read < count;)
        {
            int n = _file.Read(buffer, read, count - read);
            if (n == 0) throw Damaged();
            read += n;
        }
    }

    private InvalidDataException Damaged()
    {
        IsDamaged = true;
        return new InvalidDataException($"{_file.Name} is damaged, was changed, or the key is wrong.");
    }

    private static byte[] CheckKey(byte[] key) => key?.Length == KeySize ? key : throw new ArgumentException("The key must have 32 bytes.", nameof(key));
}

/// <summary>ChaCha20 and Poly1305 as RFC 8439 combines them. Little-endian devices only, like all that Unity supports.</summary>
[BurstCompile]
internal static unsafe class ChaChaPoly
{
    /// <summary>Encrypts or decrypts in place.</summary>
    [BurstCompile]
    public static void Xor(uint* key, uint* nonce, byte* data, int length)
    {
        uint4* x = stackalloc uint4[16];
        uint4* block = stackalloc uint4[16];
        for (uint counter = 1; length > 0; counter += 4, data += 256, length -= 256)
        {
            FourBlocks(key, nonce, counter, x);
            uint4* to = length >= 256 ? (uint4*)data : block;
            if (length < 256) for (int i = 0; i < length; i++) ((byte*)block)[i] = data[i];
            for (int i = 0; i < 4; i++)
            {
                uint4x4 t = math.transpose(new uint4x4(x[4 * i], x[4 * i + 1], x[4 * i + 2], x[4 * i + 3]));
                to[i] ^= t.c0;
                to[4 + i] ^= t.c1;
                to[8 + i] ^= t.c2;
                to[12 + i] ^= t.c3;
            }
            if (length < 256) for (int i = 0; i < length; i++) data[i] = ((byte*)block)[i];
        }
    }

    /// <summary>Computes the tag over the 16 bytes of the header and the encrypted data.</summary>
    [BurstCompile]
    public static void Tag(uint* key, uint* nonce, byte* header, byte* data, int length, uint* tag)
    {
        uint4* x = stackalloc uint4[16];
        FourBlocks(key, nonce, 0, x);
        // r (clamped) and h are numbers of 130 bits in five parts of 26 bits
        ulong k0 = x[0].x, k1 = x[1].x, k2 = x[2].x, k3 = x[3].x;
        const ulong M = 0x3ffffff;
        ulong r0 = k0 & M, r1 = (k0 >> 26 | k1 << 6) & 0x3ffff03, r2 = (k1 >> 20 | k2 << 12) & 0x3ffc0ff, r3 = (k2 >> 14 | k3 << 18) & 0x3f03fff, r4 = k3 >> 8 & 0x00fffff;
        ulong s1 = r1 * 5, s2 = r2 * 5, s3 = r3 * 5, s4 = r4 * 5;
        ulong h0 = 0, h1 = 0, h2 = 0, h3 = 0, h4 = 0;
        uint* last = stackalloc uint[4];
        for (int at = -16; at <= length; at += 16) // the header, the data, the two lengths
        {
            uint* m = (uint*)(data + at);
            if (at < 0) m = (uint*)header;
            else if (at + 16 > length)
            {
                last[0] = last[1] = last[2] = last[3] = 0;
                for (int i = at; i < length; i++) ((byte*)last)[i - at] = data[i];
                m = last;
                if (at == length) { last[0] = 16; last[2] = (uint)length; }
            }
            ulong m0 = m[0], m1 = m[1], m2 = m[2], m3 = m[3];
            h0 += m0 & M;
            h1 += (m0 >> 26 | m1 << 6) & M;
            h2 += (m1 >> 20 | m2 << 12) & M;
            h3 += (m2 >> 14 | m3 << 18) & M;
            h4 += m3 >> 8 | 1 << 24;
            ulong d0 = h0 * r0 + h1 * s4 + h2 * s3 + h3 * s2 + h4 * s1;
            ulong d1 = h0 * r1 + h1 * r0 + h2 * s4 + h3 * s3 + h4 * s2 + (d0 >> 26);
            ulong d2 = h0 * r2 + h1 * r1 + h2 * r0 + h3 * s4 + h4 * s3 + (d1 >> 26);
            ulong d3 = h0 * r3 + h1 * r2 + h2 * r1 + h3 * r0 + h4 * s4 + (d2 >> 26);
            ulong d4 = h0 * r4 + h1 * r3 + h2 * r2 + h3 * r1 + h4 * r0 + (d3 >> 26);
            h0 = (d0 & M) + (d4 >> 26) * 5;
            h1 = (d1 & M) + (h0 >> 26);
            h0 &= M;
            h2 = d2 & M;
            h3 = d3 & M;
            h4 = d4 & M;
            if (at >= 0 && at < length && at + 16 > length) at = length - 16; // a short last block: the lengths come next
        }
        h2 += h1 >> 26; h1 &= M;
        h3 += h2 >> 26; h2 &= M;
        h4 += h3 >> 26; h3 &= M;
        h0 += (h4 >> 26) * 5; h4 &= M;
        h1 += h0 >> 26; h0 &= M;
        // h - (2^130 - 5) if that is not negative, without a branch
        ulong g0 = h0 + 5, g1 = h1 + (g0 >> 26), g2 = h2 + (g1 >> 26), g3 = h3 + (g2 >> 26), g4 = h4 + (g3 >> 26);
        ulong take = 0 - (g4 >> 26);
        h0 = (h0 & ~take | g0 & take) & M;
        h1 = (h1 & ~take | g1 & take) & M;
        h2 = (h2 & ~take | g2 & take) & M;
        h3 = (h3 & ~take | g3 & take) & M;
        h4 = (h4 & ~take | g4 & take) & M;
        ulong t0 = ((h0 | h1 << 26) & 0xffffffff) + x[4].x;
        ulong t1 = ((h1 >> 6 | h2 << 20) & 0xffffffff) + x[5].x + (t0 >> 32);
        ulong t2 = ((h2 >> 12 | h3 << 14) & 0xffffffff) + x[6].x + (t1 >> 32);
        ulong t3 = ((h3 >> 18 | h4 << 8) & 0xffffffff) + x[7].x + (t2 >> 32);
        tag[0] = (uint)t0; tag[1] = (uint)t1; tag[2] = (uint)t2; tag[3] = (uint)t3;
    }

    /// <summary>Four blocks of the key stream at once: <paramref name="x"/>[word][block].</summary>
    private static void FourBlocks(uint* key, uint* nonce, uint counter, uint4* x)
    {
        uint4* start = stackalloc uint4[16];
        start[0] = 0x61707865; start[1] = 0x3320646e; start[2] = 0x79622d32; start[3] = 0x6b206574;
        for (int i = 0; i < 8; i++) start[4 + i] = key[i];
        start[12] = counter + new uint4(0, 1, 2, 3);
        for (int i = 0; i < 3; i++) start[13 + i] = nonce[i];
        for (int i = 0; i < 16; i++) x[i] = start[i];
        for (int i = 0; i < 10; i++)
        {
            Quarter(ref x[0], ref x[4], ref x[8], ref x[12]);
            Quarter(ref x[1], ref x[5], ref x[9], ref x[13]);
            Quarter(ref x[2], ref x[6], ref x[10], ref x[14]);
            Quarter(ref x[3], ref x[7], ref x[11], ref x[15]);
            Quarter(ref x[0], ref x[5], ref x[10], ref x[15]);
            Quarter(ref x[1], ref x[6], ref x[11], ref x[12]);
            Quarter(ref x[2], ref x[7], ref x[8], ref x[13]);
            Quarter(ref x[3], ref x[4], ref x[9], ref x[14]);
        }
        for (int i = 0; i < 16; i++) x[i] += start[i];
    }

    private static void Quarter(ref uint4 a, ref uint4 b, ref uint4 c, ref uint4 d)
    {
        a += b; d = math.rol(d ^ a, 16);
        c += d; b = math.rol(b ^ c, 12);
        a += b; d = math.rol(d ^ a, 8);
        c += d; b = math.rol(b ^ c, 7);
    }
}
