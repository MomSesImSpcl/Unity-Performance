# Serializers with special conditions: YAML (VYaml), FlatBuffers (FlatSharp), protobuf-net

Which format to use, JSON and MemoryPack: [bytes, messages and files](bytes-files.md#which-format-or-serializer). FlatSharp only where a FlatBuffers schema is required, protobuf-net only for protobuf interop; suggest either in one line with why and add it only after the user says yes.

## YAML: VYaml

- Off hot paths only. The pick is [VYaml](https://github.com/hadashiA/VYaml) 1.6.2 (MIT, source-generated `[YamlObject]`): on IL2CPP and CoreCLR it parsed at least 4.6x and wrote at least 12x faster than YamlDotNet ([numbers](../../numbers/bytes-files.md#yaml)), and it passed Managed Stripping High without a `link.xml`.
- Write through a reused `IBufferWriter<byte>`: `Serialize<T>(T)` allocates a 64 KB buffer per call.

## FlatBuffers: FlatSharp

- **Set-up** (7.9.0): run its compiler outside Unity and commit the generated C#; it compiles at C# 9 with the netstandard2.1 runtime in 6.7 Mono and IL2CPP players.
- **Modes** (Windows x64 players): for one pass over every field Lazy was fastest; Progressive beat Lazy on repeated reads of part of a message only on Mono (on IL2CPP Lazy stayed faster); Greedy paid off only from about the second full read of the same parsed message ([numbers](../../numbers/bytes-files.md#flatsharp-reads)).
- **Untrusted input**: Lazy and Progressive throw on truncated input at field access, Greedy at parse: parse untrusted input with Greedy.
- **`UnityNativeArray` vectors** need a pinned input and a shim for the missing `NativeArrayUnsafeUtilityEx.ConvertExistingDataToNativeArray<T>(Span<T>, Allocator)` that forwards to `NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray` (it compiles at C# 9). Lazy then aliases the input; Greedy, and any copy of a parsed object, allocates one `Allocator.Persistent` NativeArray per vector that leaks unless you `Dispose` it.

## protobuf-net

- **On IL2CPP** (3.4.51 runtime model; its build-time generator cannot run at C# 9): a contract with a `List<T>` member throws `NotSupportedException` at the first `Serialize`, and later calls write the message without that member and without throwing (read back, the list is null), so a caught failure becomes silent data loss. Fields, properties, nested messages, arrays of messages and Immutable collections round-tripped, and Mono passed every shape. On IL2CPP use arrays or hand-written `ISerializer<T>` code, or test every contract shape in an IL2CPP player.
- **Its Immutable reference** (System.Collections.Immutable 10.0.0.0) binds to Unity's 8.0.0.0 in the Editor and both players with no message (Assembly Version Validation off, the default); do not ship a newer Immutable DLL: it is ignored.
