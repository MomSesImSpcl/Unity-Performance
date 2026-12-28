using System;
using System.IO;
using System.Security.Cryptography;

/// <summary>For the comparison only: the same chunks with what .NET brings, AES-256 in counter mode and HMAC-SHA256.</summary>
public sealed class LibraryCipherStream : Stream
{
    private const int ChunkSize = 65536, TagSize = 32;
    private readonly FileStream _file;
    private readonly byte[] _chunk = new byte[ChunkSize + TagSize], _counters = new byte[ChunkSize], _keyStream = new byte[ChunkSize];
    private readonly ICryptoTransform _aes;
    private readonly HMACSHA256 _mac;
    private long _chunkIndex = -1;

    public LibraryCipherStream(string path, byte[] key)
    {
        _file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1);
        Length = _file.Length - (_file.Length + ChunkSize + TagSize - 1) / (ChunkSize + TagSize) * TagSize;
        Aes aes = Aes.Create();
        aes.Mode = CipherMode.ECB; // only to encrypt the counters: this is how counter mode is defined
        aes.Padding = PaddingMode.None;
        _aes = aes.CreateEncryptor(key, new byte[16]);
        _mac = new HMACSHA256(key);
    }

    /// <summary>The probe uses a fixed key and no random value per file: never copy this method.</summary>
    public static void Encrypt(string source, string target, byte[] key)
    {
        File.WriteAllBytes(target, Array.Empty<byte>());
        using var s = new LibraryCipherStream(target, key);
        s._file.Dispose();
        byte[] plain = File.ReadAllBytes(source);
        using FileStream to = File.Create(target);
        for (int at = 0, i = 0; at < plain.Length; at += ChunkSize, i++)
        {
            int size = Math.Min(ChunkSize, plain.Length - at);
            Buffer.BlockCopy(plain, at, s._chunk, 0, size);
            s.Xor(i, size);
            to.Write(s._chunk, 0, size);
            to.Write(s._mac.ComputeHash(s._chunk, 0, size), 0, TagSize);
        }
    }

    private void Xor(long index, int size)
    {
        for (int b = 0; b < ChunkSize / 16; b++) BitConverter.TryWriteBytes(new Span<byte>(_counters, b * 16, 8), index * (ChunkSize / 16) + b);
        _aes.TransformBlock(_counters, 0, ChunkSize, _keyStream, 0);
        Span<ulong> to = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, ulong>(_chunk.AsSpan(0, ChunkSize)), k = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, ulong>(_keyStream.AsSpan());
        if (size == ChunkSize) for (int i = 0; i < to.Length; i++) to[i] ^= k[i];
        else for (int i = 0; i < size; i++) _chunk[i] ^= _keyStream[i];
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        int total = 0;
        while (total < count && Position < Length)
        {
            long index = Position / ChunkSize;
            int size = (int)Math.Min(ChunkSize, Length - index * ChunkSize);
            if (index != _chunkIndex)
            {
                _file.Position = index * (ChunkSize + TagSize);
                for (int read = 0; read < size + TagSize;) read += _file.Read(_chunk, read, size + TagSize - read);
                if (!CryptographicOperations.FixedTimeEquals(_mac.ComputeHash(_chunk, 0, size), new ReadOnlySpan<byte>(_chunk, size, TagSize))) throw new InvalidDataException("changed");
                Xor(index, size);
                _chunkIndex = index;
            }
            int at = (int)(Position % ChunkSize), n = Math.Min(count - total, size - at);
            Buffer.BlockCopy(_chunk, at, buffer, offset + total, n);
            total += n;
            Position += n;
        }
        return total;
    }

    public override bool CanRead => true;
    public override bool CanSeek => true;
    public override bool CanWrite => false;
    public override long Length { get; }
    public override long Position { get; set; }
    public override long Seek(long offset, SeekOrigin origin) => Position = offset + (origin == SeekOrigin.Begin ? 0 : origin == SeekOrigin.Current ? Position : Length);
    public override void Flush() { }
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    protected override void Dispose(bool disposing) { if (disposing) _file.Dispose(); base.Dispose(disposing); }
}
