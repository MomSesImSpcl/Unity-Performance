# Data from outside: readers for packets, files, downloads and settings from a server

Read this whole page before you write the code. It applies whenever bytes or text were written by somebody else or can be changed on the way: network packets and messages, save files and levels that players share, downloads, remote config, mods, clipboard and command line, answers of a web API; to parsers, deserializers and packet readers, and to every attempt to make one of them faster. How to read and write bytes fast: [bytes and files](bytes-files.md).

**Kind of project.** In every game a damaged or foreign file must not crash it, hang it or lose the save. When the data comes over a network, the same checks also stop somebody who breaks it on purpose. Data that the build itself contains needs none of them.

## A reader that cannot go wrong

The reader remembers the first error and returns harmless values from then on, so the calling code has no branch per field. No exceptions, no garbage.

```csharp
public ref struct Reader
{
    ReadOnlySpan<byte> rest;
    public bool Failed;
    public Reader(ReadOnlySpan<byte> data) { rest = data; Failed = false; }
    public bool Complete => !Failed && rest.Length == 0;   // bytes left over are an error too

    public int Int()
    {
        if (rest.Length < 4) { Failed = true; rest = default; return 0; }
        int v = BinaryPrimitives.ReadInt32LittleEndian(rest);
        rest = rest.Slice(4);
        return v;
    }
    public int Int(int min, int max)
    {
        int v = Int();
        if (v >= min && v <= max) return v;
        Failed = true;
        return min;
    }
    public float Float(float min, float max)
    {
        float v = BitConverter.Int32BitsToSingle(Int());
        if (v >= min && v <= max) return v;                // NaN and infinity fail here
        Failed = true;
        return min;
    }
    // A count within the caller's limit that the remaining bytes can really hold.
    public int Count(int max, int elementSize)
    {
        int n = Int(0, max);
        if (n <= rest.Length / elementSize) return n;
        Failed = true;
        return 0;
    }
}
```

Read the whole message into a preallocated temporary struct, ask `Complete` once, and only then change the game. A message that is wrong at the end has then changed nothing.

## What to check, and before what

- **Size of the whole message or file before reading it**, with a limit of its own per kind: a chat line needs 500 bytes, not the 6 KB or 64 KB the transport allows.
- **Count before allocating or looping**: at most the game's limit, and at most `bytes left / smallest element`. Not `count * size <= left`: the product overflows and passes. The same for a size made of two fields: compare `(long)width * height` with the bytes left before you create the grid. A file of 40 bytes can claim 128 x 128.
- **Index and enum before use**: `(uint)i < (uint)array.Length`; enums with a range test, flags with `(value & ~AllFlags) == 0`. `Enum.IsDefined` makes garbage and is slow on IL2CPP.
- **Floats before anything else**: NaN passes `if (distance > range) return;`, because every comparison with it is false. Write the test for what is allowed: `if (!(distance <= range)) return;`. NaN spreads: one position with NaN breaks physics, sorting and the save. Cast to `int` only after the test, the result for NaN differs between backends.
  - In Burst with `FloatMode.Fast`, `math.isfinite` and `math.isinf` are compiled away. Test the bits there: `(math.asuint(x) & 0x7F800000) != 0x7F800000`.
  - Directions: length near 1, or normalise yourself. Rotations: normalise, reject length 0.
- **Text**: length in bytes before decoding, then the characters by an allow-list for names; cut control characters and rich-text tags before it reaches a label or a log. In TextMeshPro filtering `<` is not enough: a typed `\u003C` becomes `<` and `\u000A` a new line, even with `parseCtrlCharacters` off (tested, ugui of Unity 6.7), and somebody can fake a line of another player; `richText` off stops the tags, not the new line. Break both: `.Replace("\\", "\\\u200B").Replace("<", "<\u200B")`. A UI Toolkit `Label` converts such codes only with `parseEscapeSequences` on, but real tags work in it by default. Regular expressions on foreign text need a timeout.
- **Nesting**: a limit in every recursive reader, or a short file can end the process with a stack overflow.
  - **`JsonUtility` has no limit**: about 12,000 brackets inside each other, a file of 12 KB, end a CoreCLR or IL2CPP player on Windows, and no `catch` helps. The Editor only throws an exception, so a test there does not show it. Count the nesting before you call it: `Mod.ReadJson` in [`templates/ModLoader.cs`](../../templates/ModLoader.cs).
- **Compressed data**: 200 MB of zeros fit into 40 KB of Brotli or 0.2 to 2 MB of Deflate. Unpack into a buffer of the allowed size and stop when it is full; a size stated in the header is a claim, use it only when it is below your limit.
- **References between objects**: ids that do not exist, circles, the same id twice.
- **Time**: large files on a worker or in slices, with a way to cancel.

## Serializers

| Source of the data | Use |
| --- | --- |
| written by this build or your own server, on a trusted way | [MemoryPack or your own writer](bytes-files.md#which-format-or-serializer) |
| messages from players or hosts, files that players exchange | the reader above, or MessagePack for C# v4: its defaults are made for untrusted data (limits for depth and unpacked size, lengths checked against the data); set `RejectTrailingData`. Versions 2 and 3 need `MessagePackSecurity.UntrustedData`. MemoryPack's authors say: trusted data only |
| JSON from the web or from players | System.Text.Json with generated contexts; `MaxDepth` is 64 by default, limit the length yourself. `JsonUtility` only behind a check of the nesting, see above |

- **Never**: `BinaryFormatter`, JSON.NET with `TypeNameHandling` other than `None`, MessagePack `Typeless` without a list of allowed types. They create the types that the data names.
- Lengths and depth are checked by the library, **meaning is not**: `health = -5` or a price of 0 deserialises without an error. Run your own check over the finished object before it is used.
- No foreign object as state: copy the fields you expect into your own type. A field the client should not set ("isAdmin", "gold") is then not in it.
- Dictionaries keyed by foreign text or by your own struct: limit the number of entries, chosen keys can make every lookup slow.

## Settings from a server and downloads

- Remote config: a value range for every key and the built-in value as fallback; the game starts without the server. It is not secret, every player can read it, so nothing in it proves anything about a player.
- Downloads only over HTTPS, with a size limit and a time limit. For content that must be yours: compare a SHA-256 from a file list that came over HTTPS or in the build. The CRC of an AssetBundle finds damage, not a change on purpose.
- Never switch off certificate checks ([calls from the game](accounts-api.md#calls-from-the-game)).

## Making such code faster

**A check on foreign data stays, whatever the profiler says.** Make it cheaper instead:

- The reader above is fast enough on CoreCLR and IL2CPP: one length check per record instead of one per field gained nothing ([numbers](../../numbers/security.md#reading-a-message-with-checks)). For hot loops on Mono: [read typed after one check per record](bytes-files.md#read-messages-and-binary-files), with the same range checks.
- Cheap tests first: size, count, range; then lookups, distance, and at last what costs much.
- The checks of `NativeArray` and other native containers run in the Editor only. In a player `array[i]` with a foreign `i` reads or writes any memory. The same is true with `[NativeDisableContainerSafetyRestriction]`, pointers, `Unsafe.As` and with IL2CPP's array checks switched off (`Il2CppSetOption`): test the index yourself, once, before the job.
- Reused buffers still hold the last message: work with the length received, not with the array's length, and clear what is sent out again if it is not filled completely.
- Bytes handed to a job or a worker: they must not go back to the pool before it is done.

## Tests

Take one valid message and: cut it at every length from 0 to full; set every byte to 0, 127, 128 and 255; append one byte; run 100,000 random buffers with a fixed seed. Every run ends with `Failed` or a value inside the limits, without an exception, and the game state is unchanged when it failed. Base: [`templates/RequestTests.cs`](../../templates/RequestTests.cs).

## Open only if

- the data is a file a player made for others (level, skin, picture, archive, mod): [mods and user content](mods.md)
- it is a save file: [save formats](save-formats.md)
- you read with pointers or map structs onto bytes: [unsafe](unsafe.md), [bytes and files](bytes-files.md#read-messages-and-binary-files)
