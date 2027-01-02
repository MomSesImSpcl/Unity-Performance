// Title, date, play time and picture of a save, in front of its payload, so that a slot menu reads only the front of each file.
// Needs SaveFile.cs and SaveParts.cs.
//
//   capture: new SlotInfo { Title = title, SavedAt = DateTime.UtcNow, PlayTime = seconds, Picture = jpg }.Write(writer);      // then the world
//   menu:    List<SlotInfo> slots = await Task.Run(() => SlotInfo.List(folder));  // folder from Application.persistentDataPath, read before
//   load:    the block is skipped by its first int, its size without the 8 bytes in front
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Collections;

/// <summary>What the slot menu shows of one save. The block has a checksum of its own.</summary>
public sealed class SlotInfo
{
    /// <summary>Largest block in bytes. The menu reads this much of each file at most.</summary>
    private const int MaxSize = 64 * 1024;

    /// <summary>Size and checksum in front of the block.</summary>
    private const int FrontSize = 8;

    /// <summary>Room for the date, the play time and the two lengths.</summary>
    private const int OtherSize = 64;

    /// <summary>A longer title is cut, since it must not stop the save either.</summary>
    private const int MaxTitle = 1000;

    /// <summary>The file, as <see cref="SaveFile.Read"/> takes it.</summary>
    public string Path { get; private set; }

    /// <summary>The name for the player. <i>Never use it as a file name.</i></summary>
    public string Title { get; set; } = "";

    /// <summary>When it was saved, in UTC.</summary>
    public DateTime SavedAt { get; set; }

    /// <summary>Time played, in seconds.</summary>
    public float PlayTime { get; set; }

    /// <summary>A JPG, for example from SlotPicture.cs. Left out if it does not fit: a picture that is too large must not stop the save.</summary>
    public byte[] Picture { get; set; } = Array.Empty<byte>();

    /// <summary><see langword="true"/> if the block cannot be read. Show the slot and offer the backup, never hide it.</summary>
    public bool Damaged { get; private set; }

    /// <summary>Writes the block. It must be the first one behind <see cref="SaveFile.HeaderSize"/>.</summary>
    /// <param name="writer">Where to.</param>
    public void Write(SaveWriter writer)
    {
        byte[] title = Encoding.UTF8.GetBytes(Title.Length > MaxTitle ? Title.Substring(0, MaxTitle) : Title);
        int start = writer.Position;
        writer.Int(0); // size, below
        writer.Int(0); // checksum, below
        writer.Int(title.Length);
        writer.Bytes(title);
        writer.Int((int)(SavedAt.Ticks >> 32));
        writer.Int((int)SavedAt.Ticks);
        writer.Float(PlayTime);
        bool fits = Picture.Length + title.Length < MaxSize - OtherSize;
        writer.Int(fits ? Picture.Length : 0);
        if (fits) writer.Bytes(Picture);
        int size = writer.Position - start - FrontSize;
        writer.IntAt(start, size);
        writer.IntAt(start + 4, Checksum(writer.Buffer, start + FrontSize, size));
    }

    /// <summary>Lists every slot of a folder. Reads files: call it on a worker.</summary>
    /// <param name="folder">The folder. Created if it is missing.</param>
    /// <returns>The slots, the newest first, damaged ones included. Of a slot that was loaded damaged only its backup may be left: it is listed too.</returns>
    public static List<SlotInfo> List(string folder)
    {
        var slots = new List<SlotInfo>();
        var buffer = new byte[SaveFile.HeaderSize + FrontSize + MaxSize];
        Directory.CreateDirectory(folder);
        var paths = new HashSet<string>(Directory.GetFiles(folder, "*.sav"));
        foreach (string backup in Directory.GetFiles(folder, "*.sav.bak")) paths.Add(backup.Substring(0, backup.Length - ".bak".Length));
        foreach (string path in paths)
        {
            var slot = new SlotInfo { Path = path };
            try { slot.Damaged = !slot.Read(buffer); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { slot.Damaged = true; }
            slots.Add(slot);
        }
        slots.Sort((a, b) => b.SavedAt.CompareTo(a.SavedAt));
        return slots;
    }

    /// <summary>Reads the front of the file.</summary>
    /// <param name="buffer">Room for it, shared by all slots.</param>
    /// <returns><see langword="false"/> if the block is damaged, <see langword="true"/> otherwise.</returns>
    private bool Read(byte[] buffer)
    {
        int got = 0;
        using (var stream = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1))
        {
            for (int read; (read = stream.Read(buffer, got, buffer.Length - got)) > 0;) got += read;
        }
        const int Content = SaveFile.HeaderSize + FrontSize;
        if (got < Content) return false;
        var reader = new SaveReader(new ReadOnlySpan<byte>(buffer, SaveFile.HeaderSize, got - SaveFile.HeaderSize), SaveFile.Version(buffer));
        int size = reader.Int(0, MaxSize);
        int checksum = reader.Int();
        if (reader.Failed || Content + size > got || Checksum(buffer, Content, size) != checksum) return false;
        string title = Encoding.UTF8.GetString(reader.Bytes(reader.Int()));
        long ticks = (long)reader.Int() << 32 | (uint)reader.Int();
        float playTime = reader.Float();
        byte[] picture = reader.Bytes(reader.Int()).ToArray();
        if (reader.Failed || ticks < 0 || ticks > DateTime.MaxValue.Ticks) return false; // a wrong date throws, and one file would hide all slots
        Title = title;
        SavedAt = new DateTime(ticks, DateTimeKind.Utc);
        PlayTime = playTime;
        Picture = picture;
        return true;
    }

    /// <summary>The checksum of the block alone.</summary>
    /// <param name="bytes">The buffer.</param>
    /// <param name="start">Where the block begins.</param>
    /// <param name="size">Its size in bytes.</param>
    /// <returns>32 bits.</returns>
    private static unsafe int Checksum(byte[] bytes, int start, int size)
    {
        fixed (byte* first = bytes) return (int)xxHash3.Hash64(first + start, size).x;
    }
}
