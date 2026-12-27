# Bytes, messages and files: network packets, binary formats, serializers, JSON, save files

Read this whole page before you write the code. It applies to code that receives or sends network messages or packets, reads or writes binary or large text data (config tables, caches, the bytes of a save file; the save system itself: [save data](save-data.md); `File`, `FileStream`, `BinaryPrimitives`), calls a serializer (JSON, `JsonUtility`, System.Text.Json, MemoryPack, protobuf, YAML) or fills byte buffers. Sending and receiving on the network is a hot path: 0 B of garbage per frame. Fields of components and assets that Unity serializes itself: [serialized fields](serialized-fields.md).

## Which format or serializer

- **Hot paths** (messages, snapshots, everything that runs every frame): a hand-written reader and writer over spans, as in the sections below: 0 B, and 1.2-1.8x faster than MemoryPack on IL2CPP Master ([numbers](../../numbers/bytes-files.md#hand-written-code-and-memorypack)). On Mono, for a message of 64 entities, a hand writer with `BinaryPrimitives` took about 1.2x as long as MemoryPack and a hand reader about the same time; whole arrays were still faster by hand.
- **Binary data elsewhere** (config, rare messages from your own server, own saves with `GenerateType.VersionTolerant`: [versions and limits](save-formats.md)): MemoryPack, the fastest library both ways on Mono, IL2CPP and CoreCLR. **Only for data you trust**, as its authors state: for messages from other players and files that players exchange, use a hand-written reader with checks or MessagePack for C# v4 ([data from outside](outside-data.md#serializers)). The payoff is largest when both ends are C#. Write into an `IBufferWriter<byte>` (0 B) and read into existing objects.
  - Its binaries are portable only for structs with a fixed layout: Unity lays out `LayoutKind.Auto` structs (`DateTimeOffset`, `ValueTuple`) differently from CoreCLR (a .NET server, for example).
  - Design for later versions first: which fields can be added or removed is set by its version tolerance rules, see its docs. Other limits: [MemoryPack](data-libraries.md#memorypack).
- Config tables use a binary format decoded once at load into struct arrays.
- **Text formats**: **JSON and reflection-based serialization are banned on hot paths** (every parse is an allocation storm). Off hot paths: [JSON](#json). YAML, off hot paths only: VYaml ([how to call it](serializers.md#yaml-vyaml)).
- **The other side dictates the format**: FlatSharp only where a FlatBuffers schema is required, protobuf-net only for protobuf interop. On IL2CPP protobuf-net loses `List<T>` members without an error on later calls: [serializers](serializers.md).
- **A library that the project does not have yet**: suggest it in one line with why and add it only after the user says yes.
- **Large text line by line, CSV, compression, whole-file reads**: the picks stand in [libraries for logs, CSV, files and compression](io-libraries.md).

## Read messages and binary files

- **Receiving**: read directly from `ReadOnlySpan<byte>` slices (the `BinaryPrimitives.ReadInt32LittleEndian` family), and map structured data straight onto structs with `MemoryMarshal.Cast/Read` — **zero copy, zero parse** — only for unmanaged structs with a fixed sequential layout of fixed-size primitives in the wire's byte order (Unity targets are little-endian). Example:

```csharp
// Reinterpreting bulk data (network packet → struct array), zero copy:
ReadOnlySpan<Quote> quotes = MemoryMarshal.Cast<byte, Quote>(packetBytes);
// Cast throws if either type is or contains a reference, and silently drops a tail shorter than one Quote: check that
// packetBytes.Length is a whole number of Quotes first, and not more of them than your own limit.
// Never read a bool field of Quote: validate the raw byte first (raw != 0, or reject anything but 0 and 1).
```

- **Validate on the byte** (all checks for foreign data, with a reader that cannot run past the end: [data from outside](outside-data.md)): range-check enum fields and check lengths against the buffer after the read; turn a `bool` byte into a `bool` yourself (`raw != 0`, or reject anything but 0 and 1) and never read the `bool` field of a struct mapped onto untrusted bytes. Such a `bool` with the byte value 2 is true in one place and false or unequal to `true` in another, depending on the backend ([numbers](../../numbers/bytes-files.md#a-bool-with-another-byte-value)).
- **Mono hot loops**: `BinaryPrimitives` and `MemoryMarshal.Read` are fine for IL2CPP-only and cold code. On Mono each such read takes at least 16x as long as `Unsafe.As<byte, int>` ([numbers](../../numbers/bytes-files.md#reading-one-value)): in Mono hot loops read typed through `Unsafe.As` after one bounds check per record, or through a `fixed` pointer (needs [`unsafe`](unsafe.md)). On IL2CPP the pointer was the fastest form too (2.7x faster than `BinaryPrimitives`).
- **`decimal`**: read with the constructor `decimal(int lo, int mid, int hi, bool isNegative, byte scale)`.
- **Numbers written as text**: parse on the slice, without a substring, and with `CultureInfo.InvariantCulture`; from UTF-8 bytes `Utf8Parser.TryParse` ([example](spans.md#parse-and-format)). `float` and `double` text is not parsed exactly on Mono and IL2CPP: [float and double text](float-text.md).
- **Keep only what you need**: a whole message kept in a field, because one or two of its values are read later, stays in memory as long as its owner. Copy the values into fields of their own and drop the message ([large data kept alive by a field](lifecycle.md#large-data-kept-alive-by-a-field)).

## Write messages and binary files

- **Sending**: write directly into `IBufferWriter<byte>` or a pooled buffer; a struct written as bytes sends its padding bytes too.
- **On IL2CPP slice the span once**: a write through an `AsSpan(offset)` that is rebuilt for every value is slow ([numbers](../../numbers/bytes-files.md#reading-one-value)).
- **Whole numbers**: varints for small non-negative fields, zigzag varints for fields that can go negative (a plain varint takes 10 bytes for every negative number), fixed width for hashes, ids and floats as bits ([file and network formats](struct-layout.md#file-and-network-formats)).
- **`decimal`**: `decimal.GetBits` allocates an `int[4]` per call, so keep it out of hot write loops. `MemoryMarshal.Cast<decimal, int>` over a one-element span reads the 16 bytes as `flags, hi, lo, mid` without allocating on both backends (27.9 ns on Mono, 0.84 ns on IL2CPP), but that order is a class-library detail, not an API promise.
- **Later versions of a format**: add fields, never change the meaning of old ones (MemoryPack: its own version tolerance rules).
- **Struct types whose exact bytes are written**: `[StructLayout]`, `Pack` and class field order in [struct layout](struct-layout.md).

## Buffers

Recommended default: every `byte[]` comes from a pool; fixed-size, long-lived data may instead use a resident buffer allocated once (for example at load). Which one depends on size and lifetime:

- **Up to 512 B, used only inside the method**: `stackalloc` into a `Span<byte>`. Never inside a loop body, whatever the size: the memory is freed only when the method returns, so allocate once before the loop and reuse the span. Async methods cannot use it: move the synchronous core into a method of its own.
- **Larger or for a few frames**: `ArrayPool<byte>.Shared`. The rented array can be longer than you asked for: slice it to the real length. Arrays over 1,048,576 elements are never pooled. Return it in `finally`, and only when nothing else (job, callback, pending I/O) still holds it.
- **Used every frame** (receive and send buffers), or large and long-lived: a resident buffer, allocated once at load and reused. `ArrayPool<T>.Shared` re-allocates its arrays after every GC on Mono, and in 6000.6 IL2CPP players a 64 KB `byte[]` after some (not in 6000.7.1f1).
- Packet-reassembly buffers and resend queues are all ring buffers.
- **Method signatures**: public methods take a `ReadOnlySpan<byte>` or `Span<byte>`, not an array; the method picks the storage inside. The whole table and larger `stackalloc` sizes: [buffers](buffers.md).

## JSON

Off hot paths only. System.Text.Json (STJ) ships with Unity from 6.5 on (8.0.18 in 6000.6.11f1, 10.0.8 in 6000.7.1f1); a copy of your own is left out of the compile.

- **The pick is STJ** with `[JsonSerializable]` generated contexts, the `JsonTypeInfo<T>` overloads, a reused `Utf8JsonWriter` and cached `JsonSerializerOptions` (a new options object per call was slower and allocated more). It writes fastest, and on CoreCLR it also reads fastest ([numbers](../../numbers/bytes-files.md#json)).
- **`JsonUtility.FromJsonOverwrite`** reads faster on Mono and IL2CPP (up to 1.2x) with about an eighth of the garbage: use it only for flat Unity-serializable types read into an existing object.
- **Silent data loss**: On IL2CPP the reflection path silently writes `{}` from Medium stripping for a type no generated context covers, so IL2CPP builds need a generated context for every serialized type (`link.xml` or `[Preserve]` not tested); generated contexts are unaffected by Medium stripping.

## Save files, config files and caches

- **Savegames**: when, on which thread, and how the old save survives a crash: [save data](save-data.md).
- **Format**: MemoryPack for binary files, STJ for JSON ([above](#which-format-or-serializer)). A ScriptableObject is no place for saves: its runtime changes are lost in a build at the next launch ([saves, JSON and mods](scriptableobjects.md#saves-json-and-mods)).
- **What goes missing only on IL2CPP**: STJ writes `{}` for a type without a generated context, from Medium stripping on ([JSON](#json)), protobuf-net drops `List<T>` members ([protobuf-net](serializers.md#protobuf-net)). Neither shows in the Editor.
- **Compatible versions**: a new version of the format adds fields and never changes the meaning of old ones ([write messages and binary files](#write-messages-and-binary-files)).
- **Check what you load**: files that a player can edit are untrusted input, like packets. Check lengths, enum values and `bool` bytes as [above](#read-messages-and-binary-files), and every value after loading; keep currency and account data on the server.
- **Checksums and cache keys**: XXH64 (a package or your own port), or one `Hash128.Compute` over the whole buffer, through the pointer overload (`Compute(byte[])` takes 1.6-1.8x as long). A persisted `Hash128` ties the data to Unity keeping SpookyHash V2 and the same input encoding. Neither protects against someone who changes the file on purpose. Which hash on which backend: [hashes](hashing.md).
- **Reading a whole file**: where the frame may block, `FileStream` into a reused `byte[]`. While frames must go on, `ReadAllBytesAsync` of the library [Unio](https://github.com/hadashiA/Unio): it returns native memory you dispose, and it continues on a thread-pool thread, so `await Awaitable.MainThreadAsync()` before Unity API calls. `File.ReadAllBytesAsync` blocks its caller (6.2 ms on IL2CPP and 31.6 ms on CoreCLR at 64 MB; [file reads](io-libraries.md#whole-file-reads)).

## Open only if

- you use FlatSharp, protobuf-net or VYaml: [serializers](serializers.md)
- a buffer on the stack is larger than 512 B, code recurses deeply or runs on threads with a small stack: [buffers and stack sizes](buffers.md)
- you slice, parse or format text with spans, or a span has to be stored: [spans](spans.md); more text: [text](text.md)
- you compute checksums, cache keys or cryptographic hashes: [hashes](hashing.md)
- you need pointers, `fixed` or fixed buffers: [unsafe](unsafe.md); to skip the zeroing of a `stackalloc` buffer: [`[SkipLocalsInit]`](function-pointers.md#skip-zeroing-a-stackalloc-buffer-skiplocalsinit)
- the data comes from or goes to a native library: [native plug-ins](native-plugins.md)
