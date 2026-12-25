# Libraries for logs, CSV, file reads, compression: ZLogger, CsvHelper, Unio, Utf8StreamReader, NativeCompressions

For code with one of these libraries. Which library for which job: [libraries](libraries.md#picks). Suggest a library in one line with why; add it only after the user says yes. Figures come from Windows x64 players: CSV, whole-file reads and compression from 6000.7.1f1, the others from Unity 6.6 ([numbers](../../numbers/libraries.md)).

## Logs: ZLogger

For file or structured logs that would otherwise be built as strings; hot-path dev logs stay behind a `[Conditional]` method: [log calls](garbage.md#log-calls).

- **Set-up**: Unity 2022.2+ (source generator 2022.3.12f1+); `csc.rsp` `-langVersion:10`, NuGetForUnity, CsprojModifier. The API is interpolated-string handlers only, so every calling assembly needs C# 10 (CS8773 at C# 9). `[ZLoggerMessage]` methods need C# 11 and allocate 224 B per call on Mono.
- **Not 0 B on Unity**: the enabled path allocates 96 B per call on Mono and 32 B on IL2CPP (boxed log-state struct), the Unity sink builds a `string` per message for `Debug.Log`, and on netstandard each enabled call hashes the literal text for its template lookup; the disabled path is free. Holes with a `double`, `float`, `DateTime` or enum allocate 64-88 B each, and custom numeric formats throw (Utf8StringInterpolation).
- **Set `PrettyStacktrace = false`** where the Unity sink stays on: with the default `true` it builds a `StackTrace` per message (63-333 µs on Mono, 66 µs on IL2CPP, about 3.8 KB), because it reads Unity's stack-trace settings once at startup.
- **Release players**: the Unity sink still writes through Unity's debug log. Hot-path dev logs stay stripped only in non-development players: Development players define `DEBUG`.
- Utf8StringInterpolation (ZString's UTF-8 successor) reaches Unity only through ZLogger; for UTF-16 text see [string system](text.md#show-numbers-and-composed-text).

## CSV

- **CSV**: [CsvHelper](https://github.com/JoshClose/CsvHelper) 34.1 (MS-PL or Apache-2.0) with its source generator (`[CsvRecord]`) is the fastest library game code can use for reading and writing on IL2CPP and CoreCLR, and it writes floats exactly.
- Hand code for number-only files that are read often (about 4x faster; 6000.7.1f1).

## Whole-file reads

Measured in 6000.7.1f1 IL2CPP and CoreCLR players, files in the OS cache, so no disk time ([numbers](../../numbers/libraries.md#whole-file-reads)).

- **Where the frame may block**: `FileStream` into a reused `byte[]`.
- **While frames must go on**: [Unio](https://github.com/hadashiA/Unio) 0.3.0 (MIT) `ReadAllBytesAsync`: it blocks its caller 0.07-0.14 ms at any size and returns native memory you dispose. It continues on a thread-pool thread by default, so `await Awaitable.MainThreadAsync()` before Unity API calls.
- `File.ReadAllBytesAsync` blocks its caller much longer: 6.2 ms on IL2CPP and 31.6 ms on CoreCLR at 64 MB.

## Text files line by line: Utf8StreamReader

- UTF-8 lines 3.6x (Mono) and 1.6x (IL2CPP) faster than `StreamReader.ReadLine`, 0 B per line. .NET Standard 2.1; NuGetForUnity.
- **Not for everything**: `ReadToEnd` is only 1.3-1.4x faster and allocates more; its char-line reader is slower than `StreamReader` on Mono.
- Each reader rents 64 KB from `ArrayPool<byte>.Shared`: re-allocated after every GC on Mono, after most forced and some automatic GCs in IL2CPP Windows x64 players of 6000.6 (not in 6000.7.1f1: [limits](garbage.md#arraypooltshared)).

## Compression: NativeCompressions

- **Zstandard 3 by default**: GZip's ratio, 7-8x its compression and 2.2-3.2x its decompression speed on Mono and IL2CPP. **LZ4** where decompression speed outweighs size (3.0-3.9 GB/s). 0 B per call; the encoder API is shaped like `BrotliEncoder`.
- **Without a native library**: `BrotliStream` Fastest (5-8x GZip's compression speed, 70 KB per call).
- **Platforms**: NuGetForUnity; win-arm64, linux-arm64, android-arm, android-x64, ios-x64 need the README's runtime settings file; iOS also needs `NativeCompressions.Unity`; no iOS Simulator on Apple Silicon.
- **Web and consoles**: no Web (WebAssembly) native library, so on Web a managed codec is the only route; none for consoles either: build `lz4`/`libzstd` from the pinned versions with the platform toolchain.
