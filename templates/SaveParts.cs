// Several systems in one save file: each writes a block with a number, a version and its length. Needs SavedWorld.cs and SavedObject.cs.
//
//   var world = new SavedWorld(registry);
//   var parts = new SaveParts(world);
//   parts.Add(inventory);                                                         // each system is an ISavePart
//
//   in AutoSave.Capture, with a SaveWriter that is kept:
//   _writer.Restart(buffer, SaveFile.HeaderSize);
//   parts.Write(_writer);
//   buffer = _writer.Buffer;
//   return _writer.Position - SaveFile.HeaderSize;
//
//   load: when this is false, the same with SaveFile.Load(path + ".bak")
//   parts.Read(new ReadOnlySpan<byte>(file, SaveFile.HeaderSize, file.Length - SaveFile.HeaderSize));
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using UnityEngine;

/// <summary>One block of the save, written and read by the system or component that owns the state.</summary>
public interface ISavePart
{
    /// <summary>Fixed for ever, one per class (per scene for <see cref="SavedWorld"/>), never used again for something else.</summary>
    int Number { get; }

    /// <summary>Version of this block alone. <see cref="Read"/> gets the one of the file in <see cref="SaveReader.Version"/>.</summary>
    int Version { get; }

    /// <summary>Writes the state.</summary>
    /// <param name="writer">Where to.</param>
    void Write(SaveWriter writer);

    /// <summary>Reads the state in the order in which it was written. Loops over a count from the file also check <see cref="SaveReader.Failed"/>.</summary>
    /// <param name="reader">The block, nothing behind it.</param>
    void Read(ref SaveReader reader);
}

/// <summary>Writes numbers, vectors, references and blocks into a buffer that grows. Little endian.</summary>
public sealed class SaveWriter
{
    /// <summary>The bytes, longer than what is written. <i>It is another array after it has grown.</i></summary>
    public byte[] Buffer { get; private set; }

    /// <summary>Where the next value goes.</summary>
    public int Position { get; private set; }

    /// <summary>Creates a writer.</summary>
    /// <param name="buffer">The buffer.</param>
    /// <param name="start">Where to begin.</param>
    public SaveWriter(byte[] buffer, int start) => Restart(buffer, start);

    /// <summary>Begins again, so that one writer serves all saves without garbage.</summary>
    /// <param name="buffer">The buffer.</param>
    /// <param name="start">Where to begin.</param>
    public void Restart(byte[] buffer, int start)
    {
        Buffer = buffer;
        Position = start;
    }

    /// <summary>Writes 4 bytes.</summary>
    /// <param name="value">The value.</param>
    public void Int(int value) => BinaryPrimitives.WriteInt32LittleEndian(Space(4), value);

    /// <summary>Writes over a number that is already there, such as a length that is only known afterwards.</summary>
    /// <param name="position">Where it stands.</param>
    /// <param name="value">The value.</param>
    public void IntAt(int position, int value) => BinaryPrimitives.WriteInt32LittleEndian(Buffer.AsSpan(position), value);

    /// <summary>Writes 4 bytes. NaN and infinity become 0 with an error, since the reader refuses them: for "not set" write a flag.</summary>
    /// <param name="value">The value.</param>
    public void Float(float value)
    {
        if (!float.IsFinite(value))
        {
            Debug.LogError("NaN or infinity in the save, 0 written");
            value = 0f;
        }
        Int(BitConverter.SingleToInt32Bits(value));
    }

    /// <summary>Writes 12 bytes.</summary>
    /// <param name="value">The value.</param>
    public void Vector(Vector3 value)
    {
        Float(value.x);
        Float(value.y);
        Float(value.z);
    }

    /// <summary>Writes bytes as they are, without their length.</summary>
    /// <param name="bytes">The bytes.</param>
    public void Bytes(ReadOnlySpan<byte> bytes) => bytes.CopyTo(Space(bytes.Length));

    /// <summary>Writes the id of an object.</summary>
    /// <param name="target">The object. None and a destroyed one are written as 0.</param>
    public void Reference(SavedObject target) => Int(target ? target.Id : 0);

    /// <summary>Writes a block: number, version, length, content. So a reader can skip or keep what it does not know.</summary>
    /// <param name="part">Who writes the content.</param>
    public void Part(ISavePart part)
    {
        Int(part.Number);
        Int(part.Version);
        Int(0);
        int start = Position;
        part.Write(this);
        IntAt(start - 4, Position - start);
    }

    /// <summary>Takes the next bytes of the buffer, and makes it longer if needed.</summary>
    /// <param name="size">The number of bytes.</param>
    /// <returns>The bytes to fill.</returns>
    private Span<byte> Space(int size)
    {
        int start = Position;
        if (start + size > Buffer.Length)
        {
            byte[] longer = Buffer;
            Array.Resize(ref longer, Math.Max(longer.Length * 2, start + size));
            Buffer = longer;
        }
        Position = start + size;
        return Buffer.AsSpan(start, size);
    }
}

/// <summary>Reads what <see cref="SaveWriter"/> wrote. It never throws on damaged data: it sets <see cref="Failed"/> and gives 0 from then on.</summary>
public ref struct SaveReader
{
    /// <summary>What is not read yet.</summary>
    private ReadOnlySpan<byte> _rest;

    /// <summary>Where references are looked up.</summary>
    private readonly SavedWorld _world;

    /// <summary>Version of the block in the file, which may be older than the one of the code.</summary>
    public readonly int Version;

    /// <summary><see langword="true"/> after a read past the end or outside the limits. May also be set by the code that reads.</summary>
    public bool Failed { get; set; }

    /// <summary><see langword="true"/> while there is something to read and nothing has failed, <see langword="false"/> otherwise.</summary>
    public bool More => !Failed && _rest.Length > 0;

    /// <summary>Creates a reader.</summary>
    /// <param name="data">The bytes.</param>
    /// <param name="version">See <see cref="Version"/>.</param>
    /// <param name="world">Needed for <see cref="Reference"/> only.</param>
    public SaveReader(ReadOnlySpan<byte> data, int version = 0, SavedWorld world = null)
    {
        _rest = data;
        _world = world;
        Version = version;
        Failed = false;
    }

    /// <summary>Reads 4 bytes.</summary>
    /// <returns>The value, 0 past the end.</returns>
    public int Int()
    {
        ReadOnlySpan<byte> bytes = Bytes(4);
        return bytes.Length == 4 ? BinaryPrimitives.ReadInt32LittleEndian(bytes) : 0;
    }

    /// <summary>Reads 4 bytes and fails outside the limits. Use it for every count, index and enum.</summary>
    /// <param name="min">The lowest value allowed.</param>
    /// <param name="max">The highest value allowed.</param>
    /// <returns>The value, or <paramref name="min"/> after a failure.</returns>
    public int Int(int min, int max)
    {
        int value = Int();
        if (value >= min && value <= max) return value;
        Failed = true;
        return min;
    }

    /// <summary>Reads 4 bytes and fails on NaN and infinity.</summary>
    /// <returns>The value, 0 after a failure.</returns>
    public float Float()
    {
        float value = BitConverter.Int32BitsToSingle(Int());
        if (float.IsFinite(value)) return value;
        Failed = true;
        return 0f;
    }

    /// <summary>Reads 12 bytes.</summary>
    /// <returns>The value.</returns>
    public Vector3 Vector() => new Vector3(Float(), Float(), Float());

    /// <summary>Reads the id of an object and looks it up.</summary>
    /// <returns>The object, or <see langword="null"/> if it does not exist.</returns>
    public SavedObject Reference() => _world.Find(Int());

    /// <summary>Takes bytes as they are, without a copy.</summary>
    /// <param name="size">The number of bytes. Comes from the file, so it may be wrong.</param>
    /// <returns>The bytes, empty after a failure.</returns>
    public ReadOnlySpan<byte> Bytes(int size)
    {
        if (size < 0 || size > _rest.Length)
        {
            Failed = true;
            _rest = default;
            return default;
        }
        ReadOnlySpan<byte> bytes = _rest.Slice(0, size);
        _rest = _rest.Slice(size);
        return bytes;
    }

    /// <summary>Takes a block.</summary>
    /// <param name="number">Number of the one who wrote it.</param>
    /// <returns>A reader for its content. Check <see cref="Failed"/> of this one before you use it.</returns>
    public SaveReader Part(out int number)
    {
        number = Int();
        int version = Int();
        return new SaveReader(Bytes(Int()), version, _world);
    }

    /// <summary>Copies what is not read yet, and leaves it there.</summary>
    /// <returns>The bytes.</returns>
    public byte[] Rest() => _rest.ToArray();
}

/// <summary>
/// All systems in one file with one commit, so that they always agree. Blocks nobody asks for (missing mod, scene that is not loaded)
/// stay in the save.
/// </summary>
public sealed class SaveParts
{
    /// <summary>The systems. The world is first: the others may refer to its objects.</summary>
    private readonly List<ISavePart> _parts = new List<ISavePart>();

    /// <summary>Blocks without a system.</summary>
    private readonly List<(int number, int version, byte[] bytes)> _waiting = new List<(int, int, byte[])>();

    /// <summary>Where references are looked up.</summary>
    private readonly SavedWorld _world;

    /// <summary>Creates the save with its world.</summary>
    /// <param name="world">The world that the other systems refer to. Take the one that is never unloaded.</param>
    public SaveParts(SavedWorld world)
    {
        _world = world;
        _parts.Add(world);
    }

    /// <summary>Adds a system, before or after <see cref="Read"/>. If its block waits, the system reads it now.</summary>
    /// <param name="part">The system.</param>
    /// <returns><see langword="false"/> if its block is damaged, <see langword="true"/> otherwise.</returns>
    /// <exception cref="ArgumentException">Another system has the same number.</exception>
    public bool Add(ISavePart part)
    {
        if (_parts.Exists(p => p.Number == part.Number)) throw new ArgumentException($"two parts with the number {part.Number}");
        _parts.Add(part);
        int i = _waiting.FindIndex(w => w.number == part.Number);
        if (i < 0) return true;
        var reader = new SaveReader(_waiting[i].bytes, _waiting[i].version, _world);
        _waiting.RemoveAt(i);
        part.Read(ref reader);
        return !reader.Failed;
    }

    /// <summary>The system ends, for example because its scene is unloaded. Its state stays in the save, and <see cref="Add"/> gives it back.</summary>
    /// <param name="part">The system, still with its state.</param>
    public void Remove(ISavePart part)
    {
        if (!_parts.Remove(part)) return; // else it would be in the save twice
        var writer = new SaveWriter(new byte[1024], 0);
        part.Write(writer);
        _waiting.Add((part.Number, part.Version, writer.Buffer.AsSpan(0, writer.Position).ToArray()));
    }

    /// <summary>Writes all blocks.</summary>
    /// <param name="writer">Where to.</param>
    public void Write(SaveWriter writer)
    {
        foreach (ISavePart part in _parts) writer.Part(part);
        foreach ((int number, int version, byte[] bytes) in _waiting)
        {
            writer.Int(number);
            writer.Int(version);
            writer.Int(bytes.Length);
            writer.Bytes(bytes);
        }
    }

    /// <summary>Reads all blocks. A system without a block in the save keeps the state it has.</summary>
    /// <param name="payload">What <see cref="Write"/> wrote.</param>
    /// <returns><see langword="false"/> if the data is damaged: then read the backup the same way, it replaces what this one has set.</returns>
    public bool Read(ReadOnlySpan<byte> payload)
    {
        _waiting.Clear();
        var reader = new SaveReader(payload, 0, _world);
        while (reader.More)
        {
            SaveReader content = reader.Part(out int number);
            if (reader.Failed) return false;
            ISavePart part = _parts.Find(p => p.Number == number);
            if (part == null)
            {
                _waiting.Add((number, content.Version, content.Rest()));
                continue;
            }
            part.Read(ref content);
            if (content.Failed) return false;
        }
        return !reader.Failed;
    }
}
