## More Cysharp replacements (MIT, Unity-supported)

Core picks (UniTask, TMP `SetText`, LinqGen, MemoryPack, R3): [library selection](library-selection.md). Suggest a library in one line with why; add it only after the user says yes. Gains are the README's own benchmarks: measure in the project.

| Library | Replaces | Gain (README) | Unity setup and limits |
|----|----|----|----|
| **ObservableCollections** | `ObservableCollection<T>`, hand-synced lists | Generic change events with `readonly ref struct` args; views built once, useful to map items to prefabs; every member locks: UI binding, not per-frame data | NuGetForUnity |
| **ZLogger** | string-built file or structured logs | UTF-8 logging (Utf8StringInterpolation); not 0 B on Unity | 2022.2+ (source generator 2022.3.12f1+); `csc.rsp` `-langVersion:10`, NuGetForUnity, CsprojModifier; the Unity sink still writes through Unity's debug log, so hot-path dev logs stay stripped in non-development players only ([string system](string-system.md)) |
| **MasterMemory** | SQLite or hand-built lookup tables for master data | Read-only typed in-memory DB; 0 B per query; the pick for ranges (key lookups take 2.2-4.5x a `Dictionary`'s time) | 4.0.0 on MessagePack v4, 2022.3.12f1+; IL2CPP: no resolver setup; install, limits: [details](library-selection-more-costs.md) |
| **Ulid** | `Guid` | Sortable; 0 B parse, hash, equals, compare | NuGet or .unitypackage |
| **NativeCompressions** | `System.IO.Compression` (GZip, Brotli) | Native LZ4 (decompression speed) and Zstandard (ratio vs speed); encoder API shaped like `BrotliEncoder`. Measured, the compression pick (6000.7.1f1 Mono, IL2CPP and CoreCLR, 0 B per call): Zstandard 3 by default (GZip's ratio, 7-8x its compression and 2.2-3.2x its decompression speed on Mono and IL2CPP), LZ4 where decompression speed outweighs size (3.0-3.9 GB/s); without a native library, `BrotliStream` Fastest (5-8x GZip's compression speed, 70 KB per call) | NuGetForUnity; win-arm64, linux-arm64, android-arm, android-x64, ios-x64 need the README's runtime settings file; iOS also needs `NativeCompressions.Unity`; no iOS Simulator on Apple Silicon; no Web or console native library |
| **StructureOfArraysGenerator** | hand-written SoA, array of structs | One `byte[]` with `Span<T>` views per field; the README's 2x and 10x are CoreCLR results | 2021.3+, UPM git or .unitypackage ([SoA](../memory-layout/data-oriented-pipeline.md)) |
| **NativeMemoryArray** | `T[]` past `Array.MaxLength` (~2 GB of bytes) | Native memory, `Span`/`Memory` slices, `IBufferWriter<T>` | C#-side only; `NativeArray<T>` stays for engine interop; needs no extra DLLs |
| **Utf8StreamReader** | `StreamReader.ReadLine` (a string per line) | UTF-8 lines without strings; faster `ReadToEnd` | .NET Standard 2.1; NuGetForUnity. |
| **YetAnotherHttpHandler** | `HttpClient`'s handler (no HTTP/2 in Unity) | HTTP/2 for gRPC (grpc-dotnet) and asset downloads; drop-in handler | 2021.3+; NuGetForUnity plus git package |
| **UnitGenerator** | primitive IDs and units (`int`, `Guid`) | `readonly struct` value objects: type-safe, arithmetic and serialization generated; generated `==` is slow | 2022.3.12f1+, NuGetForUnity |

Measured costs and limits: [messaging and data](library-selection-more-costs.md), [logging, CSV, file reads, memory](library-selection-more-io-costs.md).

Utf8StringInterpolation (ZString's UTF-8 successor) reaches Unity only through ZLogger; for UTF-16 text see [string system](string-system.md).

Sources: each library's README at https://github.com/Cysharp/<name>.
