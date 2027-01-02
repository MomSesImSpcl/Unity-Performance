// The save file: a header with version, counter and checksum, written to a temp file, flushed and swapped in with a backup.
//
//   write, on a worker (AutoSave.cs does this):
//   SaveFile.Write(path, buffer, payload, version: 3, ++counter);                 // buffer: HeaderSize free bytes, then the payload
//
//   load:
//   byte[] file = SaveFile.Read(path);
//   if (file == null) ...                                                         // no save; if path + ".broken" exists, there was one
//   else if (SaveFile.Version(file) > 3) ...                                      // from a newer game: say so, keep it, never save over it
//   else Parse(new ReadOnlySpan<byte>(file, SaveFile.HeaderSize, file.Length - SaveFile.HeaderSize));
//
// Needs "Allow 'unsafe' code" and the package com.unity.collections (for the checksum).
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Unity.Collections;

/// <summary>Writes and reads one save file so that a crash at any moment leaves a whole save. <i>Not for two writers on the same path at once.</i></summary>
public static unsafe class SaveFile
{
    /// <summary>Free bytes that <see cref="Write"/> needs in front of the payload, and where the payload begins in a loaded file.</summary>
    public const int HeaderSize = 24;

    /// <summary>First bytes of each save: "SAV1".</summary>
    private const uint Magic = 0x31564153;

    /// <summary>How often a move is tried while a virus scanner or cloud client has the file open.</summary>
    private const int MoveTries = 6;

    /// <summary>Wait between two tries, in milliseconds.</summary>
    private const int MoveWaitMs = 20;

    /// <summary>The first 24 bytes of the file, without gaps.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct Header
    {
        /// <summary><see cref="SaveFile.Magic"/>.</summary>
        public uint Magic;

        /// <summary>Version of the payload's format.</summary>
        public int Version;

        /// <summary>Length of the payload in bytes.</summary>
        public int Length;

        /// <summary>Number of the save: the higher one is the newer one.</summary>
        public uint Counter;

        /// <summary>Checksum over the whole file, worked out while this field is 0.</summary>
        public ulong Hash;
    }

    /// <summary>Writes a save. It counts once this returns. Holds the thread for some milliseconds, so call it on a worker.</summary>
    /// <param name="path">The save.</param>
    /// <param name="buffer"><see cref="HeaderSize"/> free bytes, then the payload. The header is written into it.</param>
    /// <param name="payload">Length of the payload in bytes.</param>
    /// <param name="version">Version of the payload's format.</param>
    /// <param name="counter">Number of the save, one more than that of the save before.</param>
    /// <exception cref="IOException">The disk is full, or the file stays locked. The old save is still there.</exception>
    /// <exception cref="UnauthorizedAccessException">The folder or file may not be written. The old save is still there.</exception>
    public static void Write(string path, byte[] buffer, int payload, int version, uint counter)
    {
        int size = HeaderSize + payload;
        if (payload < 0 || size > buffer.Length) throw new ArgumentOutOfRangeException(nameof(payload));
        fixed (byte* bytes = buffer)
        {
            var header = (Header*)bytes;
            *header = new Header { Magic = Magic, Version = version, Length = payload, Counter = counter };
            header->Hash = Hash(bytes, size);
        }
        using (var stream = new FileStream(path + ".tmp", FileMode.Create, FileAccess.Write, FileShare.None, 1))
        {
            stream.Write(buffer, 0, size);
            stream.Flush(true); // through the system's cache to the disk
        }
        Commit(path);
    }

    /// <summary>
    /// The newest whole file: the save, a swap that a crash cut short, or the backup. Puts the files in order on the way: a damaged save
    /// is moved to <c>path + ".broken"</c>, or the next swap would make it the backup.
    /// </summary>
    /// <param name="path">The save.</param>
    /// <returns>The whole file with its header, or <see langword="null"/> if there is none. If <c>path + ".broken"</c> exists then, there was one.</returns>
    /// <exception cref="IOException">A file cannot be opened. <b>That is not "no save"</b>: do not start a new game over it.</exception>
    /// <exception cref="UnauthorizedAccessException">As above.</exception>
    public static byte[] Read(string path)
    {
        byte[] main = Load(path);
        byte[] unfinished = Load(path + ".tmp");
        if (main == null && File.Exists(path))
        {
            Repair(() =>
            {
                File.Delete(path + ".broken");
                File.Move(path, path + ".broken");
            });
        }
        byte[] best = main ?? Load(path + ".bak");
        if (unfinished == null || Counter(unfinished) <= Counter(best)) return best;
        Repair(() => Commit(path));
        return unfinished;
    }

    /// <summary>Loads one file without touching the others. Use it for <c>path + ".bak"</c> when a file with a right checksum cannot be parsed.</summary>
    /// <param name="file">The file.</param>
    /// <returns>The whole file with its header, or <see langword="null"/> if it is missing or damaged.</returns>
    public static byte[] Load(string file)
    {
        if (!File.Exists(file)) return null;
        byte[] bytes = File.ReadAllBytes(file);
        return IsWhole(bytes) ? bytes : null;
    }

    /// <summary>The version of the payload's format. <b>Refuse a file that is newer than the game, with a message, and keep it</b>: no <c>AutoSave.Init</c> with its path.</summary>
    /// <param name="file">A loaded file.</param>
    /// <returns>The version that <see cref="Write"/> got.</returns>
    public static int Version(byte[] file) => BitConverter.ToInt32(file, 4);

    /// <summary>The number of the save.</summary>
    /// <param name="file">A loaded file, or <see langword="null"/>.</param>
    /// <returns>The counter that <see cref="Write"/> got, 0 without a file.</returns>
    public static uint Counter(byte[] file) => file == null ? 0 : BitConverter.ToUInt32(file, 12);

    /// <summary>Swaps the temp file in. The save before becomes the backup.</summary>
    /// <param name="path">The save.</param>
    private static void Commit(string path) => Move(() =>
    {
        if (File.Exists(path)) File.Replace(path + ".tmp", path, path + ".bak");
        else File.Move(path + ".tmp", path);
    });

    /// <summary>Runs a move, and tries again while another program has the file open.</summary>
    /// <param name="move">The move.</param>
    private static void Move(Action move)
    {
        for (int tries = 1; ; tries++)
        {
            try
            {
                move();
                return;
            }
            catch (Exception e) when (tries < MoveTries && (e is IOException or UnauthorizedAccessException))
            {
                Thread.Sleep(MoveWaitMs);
            }
        }
    }

    /// <summary>Runs a move while loading. It may fail: the data is already in memory, and the next load tries again.</summary>
    /// <param name="repair">The move.</param>
    private static void Repair(Action repair)
    {
        try { Move(repair); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>Checks magic number, length and checksum.</summary>
    /// <param name="file">The bytes of a file.</param>
    /// <returns><see langword="true"/> if the file is as it was written, <see langword="false"/> otherwise.</returns>
    private static bool IsWhole(byte[] file)
    {
        if (file.Length < HeaderSize) return false;
        fixed (byte* bytes = file)
        {
            var header = (Header*)bytes;
            ulong hash = header->Hash;
            if (header->Magic != Magic || header->Length != file.Length - HeaderSize) return false;
            header->Hash = 0;
            bool isWhole = Hash(bytes, file.Length) == hash;
            header->Hash = hash;
            return isWhole;
        }
    }

    /// <summary>The checksum. It finds damage, not cheating: everybody can work it out.</summary>
    /// <param name="bytes">The first byte.</param>
    /// <param name="size">The number of bytes.</param>
    /// <returns>64 bits.</returns>
    private static ulong Hash(byte* bytes, int size)
    {
        var hash = xxHash3.Hash64(bytes, size);
        return hash.x | (ulong)hash.y << 32;
    }
}
