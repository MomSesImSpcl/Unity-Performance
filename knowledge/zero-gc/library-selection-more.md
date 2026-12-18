## More Cysharp replacements (MIT, Unity-supported)

Core picks (UniTask, ZString, ZLinq, MemoryPack, R3): [library selection](library-selection.md). Suggest a library in one line with why; add it only after the user says yes. Gains are the README's own benchmarks: measure in the project.

| Library | Replaces | Gain (README) | Unity setup and limits |
|----|----|----|----|
| **MessagePipe** | C# events, event aggregators | Faster than a C# event; 0 B per publish; analyzer against subscription leaks | UPM git; needs UniTask and a DI container (VContainer, Zenject or its built-in one); no open generics on IL2CPP, register every type by hand |
| **ObservableCollections** | `ObservableCollection<T>`, hand-synced lists | Generic change events with `readonly ref struct` args; views built once, useful to map items to prefabs | NuGetForUnity |
| **ZLogger** | string-built file or structured logs | 0 B logging, writes UTF-8 directly (Utf8StringInterpolation) | 2022.2+ (source generator 2022.3.12f1+); `csc.rsp` `-langVersion:10`, NuGetForUnity, CsprojModifier; the Unity sink still writes through Unity's debug log, so hot-path dev logs stay stripped ([string system](string-system.md)) |
| **MasterMemory** | SQLite or hand-built lookup tables for master data | Read-only typed in-memory DB; 0 B per query, dictionary-like lookups; 1900x faster than SQLite (.NET) | 4.0.0 on MessagePack v4, 2022.3.12f1+; IL2CPP: no resolver setup; install, limits: [details](library-selection-more-costs.md) |
| **Ulid** | `Guid` | Sortable; `NewUlid()` faster than `Guid.NewGuid()`; 0 B parse, hash, equals, compare | NuGet or .unitypackage |
| **NativeCompressions** | `System.IO.Compression` (GZip, Brotli) | Native LZ4 (decompression speed) and Zstandard (ratio vs speed); encoder API shaped like `BrotliEncoder` | NuGetForUnity; win-arm64, linux-arm64, android-arm, android-x64, ios-x64 need the README's runtime settings file; iOS also needs `NativeCompressions.Unity`; no iOS Simulator on Apple Silicon |
| **StructureOfArraysGenerator** | hand-written SoA, array of structs | One `byte[]` with `Span<T>` views per field; README example: 2x, 10x with SIMD | 2021.3+, UPM git or .unitypackage ([SoA](../memory-layout/data-oriented-pipeline.md)) |
| **NativeMemoryArray** | `T[]` past `Array.MaxLength` (~2 GB of bytes) | Native memory, `Span`/`Memory` slices, `IBufferWriter<T>` | C#-side only; `NativeArray<T>` stays for engine interop; needs System.Memory, System.Buffers, Unsafe DLLs |
| **Utf8StreamReader** | `StreamReader.ReadLine` (a string per line) | UTF-8 lines without strings; faster `ReadToEnd` | .NET Standard 2.1; NuGetForUnity. Measured: UTF-8 lines 3.6x (Mono) and 1.6x (IL2CPP) faster than `ReadLine`, 0 B per line; `ReadToEnd` only 1.3-1.4x and allocates more; its char-line reader is slower than `StreamReader` on Mono. Each reader rents 64 KB from `ArrayPool<byte>.Shared`: re-allocated after every GC on Mono, after most forced and some automatic GCs in IL2CPP Windows x64 players |
| **YetAnotherHttpHandler** | `HttpClient`'s handler (no HTTP/2 in Unity) | HTTP/2 for gRPC (grpc-dotnet) and asset downloads; drop-in handler | 2021.3+; NuGetForUnity plus git package |
| **UnitGenerator** | primitive IDs and units (`int`, `Guid`) | `readonly struct` value objects: type-safe, arithmetic and serialization generated | 2022.3.12f1+, NuGetForUnity |

Utf8StringInterpolation (ZString's UTF-8 successor) reaches Unity only through ZLogger; for UTF-16 text keep ZString.

Sources: each library's README at https://github.com/Cysharp/<name> (the twelve named above).
