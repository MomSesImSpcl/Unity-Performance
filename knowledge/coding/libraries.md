# Third-party libraries: which one for which job

Read this whole page before you add a third-party library, choose between several or replace one. When the project already has one of them, read its entry here and the limits it links to before you write code with it. Jobs: async, events, tweens, dependency injection, text, logs, CSV, files, compression, HTTP/2, serialization, LINQ-style queries, sums over arrays, collections with change events, lookup tables, IDs, temporary buffers. Unity's own packages: [package catalog](../packages/INDEX.md); what the project has chosen wins.

## Before you add a library

1. **Suggest it in one line with why, and add it only after the user says yes.** License and lowest Unity version: [library licenses](library-licenses.md).
2. **Measured pick first**: every third-party library picked below without the mark **(README)** is measured: use it for its job, also over an official API (UniTask over `Awaitable`); the official API (UnityEngine.Pool, `Awaitable`, Unity.Collections) stays the default only where no measured pick exists or the measured gap is small.
3. **AOT/IL2CPP compatibility is a hard gate**: exclude outright any library that depends on runtime Emit. A source-generator approach (compile-time generation) is a heuristic marker of AOT friendliness, not proof: it avoids reflection, but the IL2CPP limits (no `Reflection.Emit`, generics need compile-time instantiation) still apply.
4. **Hot-path libraries must be source-controllable** (readable, modifiable, version-lockable); SDK-grade black boxes don't go on hot paths.
5. **Check the claimed zero allocation** on your Unity version + IL2CPP before you rely on it: allocation checks of the [Unity Performance Testing package](../measurement/unity-performance-testing.md) or Test Framework in the Editor and in a Development IL2CPP player ([CI allocation assertions](allocation-checks.md)). [BenchmarkDotNet](../measurement/benchmarkdotnet.md) cannot verify it: it does not run on IL2CPP or Burst, and it reads 0 B for allocating code on Unity's standalone Mono.
6. **Generic-heavy plugin DLLs need a stripping level**: Managed Stripping Level Minimal (the IL2CPP default) leaves plugin DLLs whole, so LinqAF's 26 MB DLL drove il2cpp.exe to 24 GB with no output (Windows x64 build), while Low or Medium linked it to 13 KB. Check the DLL size before adopting such a library and build above Minimal, with no `link.xml` that preserves the assembly.

## Picks

One pick per job; others only under a stated condition. Unless an entry says otherwise, the picks were measured in 6000.7.1f1 Mono, IL2CPP and CoreCLR players on Windows x64 ([numbers](../../numbers/libraries.md)). BurstLinq, CsvHelper and the file reads: IL2CPP and CoreCLR only. MasterMemory, Ulid, Utf8StreamReader and StructureOfArraysGenerator: Unity 6.6, Mono and IL2CPP. Entries marked **(README)** were not compared: their gains are the README's own benchmarks.

### Async, events, tweens, dependency injection

- **Async methods, loading, waits with a result**: **UniTask** instead of `Task` and `Awaitable`, and instead of coroutines where you need a return value or exceptions; plain delays: [which form](timers-events.md#which-form-to-use). 0 B per awaited call, except on IL2CPP for a call that completes within one frame (below), 25-36x faster than `Awaitable` per synchronously completing await, 3x per suspend-resume. Method signatures change to `UniTask`; cancellation needs `CancellationToken` discipline. Rules for both: [async code](async-threads.md). `Awaitable` only where one of these decides:
  - idle cost: UniTask's 33 PlayerLoop systems take per idle frame 10.6 µs (Mono), 9.9 µs (IL2CPP) and 6.3 µs (CoreCLR) in 6000.7.1f1, and 20-26 µs (Mono) and 10 µs (IL2CPP) in 6000.6.11f1; `Awaitable` costs nothing, also with 1,000 long waits pending;
  - bytes per dropped result: 160-406 B against 96-111 B;
  - resumes within the same frame on IL2CPP: 421 B against 0 with the shipped package.
- **Tweens and easing**: a hand easing loop for many simple tweens of one kind on hot paths, **PrimeTween** for sequences and callbacks: [tweens](tweens.md).
- **Events**: on hot paths no library, but the [plain patterns](timers-events.md#events). Event streams with operators: **R3**, the fastest library publish on IL2CPP at 1-64 listeners; it allocates per subscription, not per event. MessagePipe publishes faster on Mono and on CoreCLR at 8-64 listeners. UniRx projects migrate to R3. Costs: [R3](data-libraries.md#event-streams-r3).
- **Dependency injection**: **VContainer** 1.20.0 or later with its source generator, which you build from the tag source; without it injection fails silently or throws at Medium or High stripping: [dependency injection](dependency-injection.md).
- **Entities (ECS)**: [Entities or Arch](ecs-ecosystem.md#entities-or-arch).

### Text, logs, files

- **Text into TextMeshPro**: no library. `SetText(format, …)`, whose arguments are `float` (integers above 16,777,216 lose precision), or on hot labels digits in a cached `char[]` and `SetText(ReadOnlySpan<char>)`, both 0 B. Only on change: a mesh rebuild costs 20-50x any formatting. Not through ZString or `string.Format` first (in the CoreCLR player ZString is faster than `SetText(format, …)`, not than the hand writer): [text](text.md#show-numbers-and-composed-text).
- **Other strings**: `string.Create` where hot; else **ZString** (CoreCLR: a cached `StringBuilder`): [string building](string-building.md). An undisposed `notNested` builder (`CreateStringBuilder(true)`) makes later `ZString.Format`/`Concat`/`Join` on that thread throw.
- **File or structured logs**: **ZLogger** (README). Not 0 B on Unity and it needs C# 10: [ZLogger](io-libraries.md#logs-zlogger).
- **CSV**: **CsvHelper** with its source generator, the fastest on IL2CPP and CoreCLR; hand code for number-only files that are read often: [CSV](io-libraries.md#csv).
- **Whole files**: `FileStream` into a reused `byte[]` where the frame may block, else **Unio**, which continues on a thread-pool thread by default: [file reads](io-libraries.md#whole-file-reads).
- **Text files line by line**: **Utf8StreamReader** instead of `StreamReader.ReadLine`, which makes a string per line: [lines](io-libraries.md#text-files-line-by-line-utf8streamreader).
- **Compression**: **NativeCompressions**, Zstandard 3 by default. It has no native library for Web (WebAssembly) and consoles; without a native library `BrotliStream` Fastest (timed in Windows x64 players only): [compression](io-libraries.md#compression-nativecompressions).
- **HTTP/2** for gRPC (grpc-dotnet) and asset downloads: **YetAnotherHttpHandler** (README), a drop-in handler for `HttpClient`, whose own handler has no HTTP/2 in Unity. Unity 2021.3+; NuGetForUnity plus git package.

### Serialization

- **Binary** (own saves with `GenerateType.VersionTolerant` ([why](save-formats.md)), config tables, messages from your own server): **MemoryPack** on every backend; on the hottest paths, and for messages from other players, a hand-written reader and writer (1.2-1.8x faster on IL2CPP Master). For foreign data that is not hot also MessagePack for C# v4 ([why](outside-data.md#serializers)). **JSON**, off hot paths only: System.Text.Json, which ships with Unity from 6.5 on, with a `[JsonSerializable]` generated context for every serialized type: without one IL2CPP builds silently write `{}` from Medium stripping. **YAML**, off hot paths only: VYaml. FlatSharp and protobuf-net only where the other side dictates the format. All conditions: [bytes, messages and files](bytes-files.md#which-format-or-serializer), [MemoryPack's limits](data-libraries.md#memorypack).

### Queries and numbers

- **LINQ-style queries that must stay readable on hot paths**: **LinqGen** 0.3.1 with struct functions, 0 B. A hand loop is as fast on IL2CPP Master, faster on Mono and smallest in code size, so converting hot LINQ into `for` loops is usually enough: [LinqGen](data-libraries.md#queries-linqgen).
- **Sum, minimum, maximum and search over plain number arrays** from about 64 elements: **BurstLinq** (its `Sum` throws on an empty source); below that a loop (searches: `Span.IndexOf` in IL2CPP Master and CoreCLR players): [BurstLinq](data-libraries.md#sum-min-max-over-number-arrays-burstlinq).

### Collections, tables and IDs

- **Data for jobs and Burst**: **Unity.Collections** (`NativeArray`, `NativeList`, `NativeHashMap`): unmanaged memory, invisible to the GC, manual `Dispose`, no managed objects inside: [native containers](jobs-containers.md).
- **Temporary arrays**: `ArrayPool<T>` from **System.Buffers** (built in) for occasional and worker-thread buffers; per-frame ones stay resident. Slice the array to the length you asked for, and return it: forgetting to return degrades the pool ([limits](garbage.md#arraypooltshared)).
- **Read-only master data with range queries**: **MasterMemory**, 0 B per query, instead of SQLite. For lookups by key keep a `Dictionary`, which is 2.2-4.5x faster: [MasterMemory](data-libraries.md#master-data-tables-mastermemory).
- **Collections with change events for UI binding**: **ObservableCollections** (README) instead of `ObservableCollection<T>` and hand-synced lists. Every member takes a lock: not for per-frame data: [ObservableCollections](data-libraries.md#change-events-observablecollections).
- **Sortable IDs instead of `Guid`**: **Ulid** (on Mono equality and dictionary lookups cost 2-3x a `Guid`'s). **Type-safe IDs and units** (`int`, `Guid` in a generated `readonly struct`): **UnitGenerator** (README), whose generated `==` is slow: [IDs](data-libraries.md#ids-and-units-ulid-unitgenerator).
- **Struct of arrays without writing it by hand**: **StructureOfArraysGenerator**. It has no Burst path and gained little on Unity's backends (about 1.0-1.4x): [SoA generator](data-libraries.md#struct-of-arrays-structureofarraysgenerator), [which layout](aos-soa.md).
- **More than about 2 GB in one array**: **NativeMemoryArray** (README): [large arrays](data-libraries.md#very-large-arrays-nativememoryarray).

## Combinations by kind of project

- **Ordinary mobile game** (0 B per frame on hot paths): UniTask + UnityEngine.Pool + ArrayPool, text through TMP `SetText` (a hand span writer on hot labels). Hand-converting hot-path LINQ into for loops is enough; where a query must stay readable, LinqGen. Keep per-frame main-thread buffers in a resident buffer or a hand pool: `ArrayPool<T>.Shared`, and ZString's default builder that rents from it, re-allocate after every GC on Mono ([limits](garbage.md#arraypooltshared)).
- **Logic-heavy or lockstep game** (the logic frame allocates nothing at all): UniTask (on IL2CPP `Awaitable` for calls that complete within one frame), UnityEngine.Pool and ArrayPool as above + MemoryPack (own snapshots; commands of other players through a hand-written reader) + an SoA / NativeCollections skeleton ([frame data](lookups.md#handles-double-buffers-and-reused-containers)); no third-party black boxes at all inside the logic frame.
- **UI / cinematics-heavy**: add PrimeTween for tweens and a hand easing loop for many simple tweens on hot paths ([tweens](tweens.md)); write text with TMP `SetText(format, …)` or a hand span writer into `SetText(ReadOnlySpan<char>)`, never through ZString or `string.Format` first.
- **Existing UniRx codebase**: while migrating to R3, take the opportunity to convert high-frequency streams to the bare events in [timers and events](timers-events.md#events) — reactive sugar doesn't belong on hot paths.

## Versions and maintenance (mid-2026)

The Cysharp picks (UniTask / MemoryPack / R3) are actively maintained, support both Unity and .NET, and install via UPM/NuGet; LinqGen has had no release since 2023-10 (pin its version, recheck `ToList` after Unity upgrades). MemoryPack's README states Unity 2022.3.12f1 as its minimum, and MessagePack for C# v4 states the same; earlier 2022.3 releases do not qualify. When adopting any of these, defer to the current requirements in the official README — this page is a selection map, not a version lock.

## Open only if

- you use LinqGen, BurstLinq, MemoryPack, R3, MasterMemory, ObservableCollections, Ulid, UnitGenerator, StructureOfArraysGenerator or NativeMemoryArray: [data libraries](data-libraries.md)
- you use ZLogger, CsvHelper, Unio, Utf8StreamReader or NativeCompressions: [logs, CSV, files, compression](io-libraries.md)
- you animate values from code: [tweens](tweens.md)
- you register or inject dependencies with a container: [dependency injection](dependency-injection.md)
- a library is about to be added: [licenses and lowest Unity versions](library-licenses.md)
