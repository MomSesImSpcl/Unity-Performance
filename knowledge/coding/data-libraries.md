# Data libraries, costs and limits: LinqGen, BurstLinq, MemoryPack, R3, MasterMemory, ObservableCollections, Ulid, UnitGenerator

For code with one of these libraries. Which library for which job: [libraries](libraries.md#picks). Suggest a library in one line with why; add it only after the user says yes. Figures come from Windows x64 players: LinqGen, BurstLinq, ObservableCollections.R3 and the comparison with SQLite from 6000.7.1f1, the others from Unity 6.6 ([numbers](../../numbers/libraries.md)).

## Queries: LinqGen

- **What it does**: generates a flat loop per call site, 0 B with struct functions, as a replacement for System.Linq on hot paths.
- **Use struct functions**: with them it runs at hand-loop speed over arrays and lists on IL2CPP Master and CoreCLR and takes 1.2-3.7x a loop's time on Mono ([numbers](../../numbers/libraries.md#linqgen)). Lambdas keep a delegate call per element (1.5-4.3x slower on IL2CPP).
- **Recheck `ToList` after every Unity upgrade**: it writes `List<T>` fields directly (correct on 6.7, a class-library change can break it). There has been no release since 2023-10 (0.3.1), so pin the version.
- **Code size**: 3.2 KB `GameAssembly.dll` per call site (hand loop 0.7, System.Linq 15.5).
- `OrderBy`, `GroupBy` and `ToArray` not timed.

## Sum, min, max over number arrays: BurstLinq

- [BurstLinq](https://github.com/annulusgames/BurstLinq) 1.2.0 (MIT) from about 64 elements: at 1,024 and more it is at least 5x faster than a `for` loop on IL2CPP and 3x on CoreCLR ([numbers](../../numbers/libraries.md#burstlinq)). At 8 elements a loop.
- **Searches**: BurstLinq (`Contains`) above 64 elements. Up to 64 `Span.IndexOf`, but only in IL2CPP Master and CoreCLR players: in IL2CPP Release, and on Mono for `int`, a plain loop was faster ([one value](managed-simd.md#searching-bytes-and-text)).
- Its `Sum` throws on an empty source (6000.7.1f1).

## MemoryPack

When to use it: [bytes, messages and files](bytes-files.md#which-format-or-serializer).

- **What is fast**: the memory layout *is* the wire format, so unmanaged structs (and arrays of them) are one memcpy; not so for object graphs or strings. An incremental source generator emits the readers and writers. On Unity's netstandard build every nested serialize call is a generic virtual call (a locked hash lookup per call on IL2CPP), so keep messages flat.
- Binaries are portable only for structs with a fixed layout: Unity lays out `LayoutKind.Auto` structs (`DateTimeOffset`, `ValueTuple`) differently from CoreCLR.
- **Trusted data only**, as its authors state: not for messages from other players or files that players exchange ([serializers for foreign data](outside-data.md#serializers)).
- **Data that outlives a build (saves)**: `GenerateType.VersionTolerant`; the default mode can only add members at the end ([versions of a save type](save-formats.md)).
- **Other languages**: weaker than protobuf for cross-language use; the payoff is largest when both ends are C# (client + C# server).
- **Unity 2022.3.12f1 or later**, by its README.

## Event streams: R3

- UniRx's successor. It allocates per subscription, not per event: 112 B per plain subscription, 272 B for `Where.Select.Subscribe`, 0 B per event (6000.6.11f1, Mono and IL2CPP; a `Subject` subscription in 6000.7.1f1: 127 B).
- **The reactive paradigm itself has a learning cost; on hot paths still prefer the bare patterns** in [events](timers-events.md#patterns-without-allocations).
- **Frame providers**: subscribing is O(n) in live subscriptions (tens of µs per new one at 10,000-30,000).
- **`RegisterTo`/`AddTo(this)`** cost 720-728 B each on the main thread as the netstandard shim captures the execution context (48 B inside `ExecutionContext.SuppressFlow`).

## Master data tables: MasterMemory

- **What it does**: a read-only typed in-memory database, 0 B per query, built on MessagePack v4, whose default formatter factory is `DefaultAot`. It replaces SQLite or hand-built lookup tables: against SQLite with a prepared statement it is at least 10x faster inside one transaction and over 600x outside one ([numbers](../../numbers/libraries.md#mastermemory)).
- **Keep the `Dictionary` for key lookups and use MasterMemory for ranges**: `FindById` takes 2.2-4.5x a `Dictionary`'s time.
- **Install** 4.0.0 (Unity 2022.3.12f1+) through NuGetForUnity or by hand: `MasterMemory.dll`, `MessagePack.dll`, `SerializerFoundation.dll` and `System.IO.Pipelines.dll` as plugins, and `MasterMemory.SourceGenerator.dll`, `MessagePack.SourceGenerator.dll` and `SerializerFoundation.Analyzers.dll` labelled `RoslynAnalyzer`; `init` properties need an `IsExternalInit` polyfill at C# 9.
- **IL2CPP**: a 10,000-row table with its key in a base class built, loaded and looked up on Mono and IL2CPP Master with no `MasterMemoryResolver`, no resolver registration, no extra roots and no `link.xml`, at Minimal stripping (Medium and High not tried).

## Change events: ObservableCollections

- **What it does**: generic change events with `readonly ref struct` args, and views that are built once, useful to map items to prefabs. Install through NuGetForUnity.
- **Fit for UI and model binding at event rates, not for per-frame simulation data**: every member, reads and enumeration included, takes a lock and runs handlers inside it, and `foreach` allocates an 82 B iterator that holds the lock for the whole loop and takes over 3x as long as over a `List<int>` on Mono and IL2CPP. Read hot data from a plain `List<T>` or array.
- **`AttachFilter`** re-tests every item and enumeration tests the filter per item, so attach once; an unfiltered view enumerates 1.2-3.2x slower than the list.

With **ObservableCollections.R3** (3.3.4):

- Each `ObserveAdd`/`ObserveRemove`/... subscription allocates an observable, an observer and a delegate, plus a token registration when the token can cancel: pass none and `Dispose` the subscription.
- **Keep subscribers per collection few**: each subscribe on Mono and IL2CPP and each `Dispose` on every backend also copies the collection's whole handler list (4.9-6.5 KB per call at 1,000 subscribers).
- Each change then reaches R3 as a struct event without allocating, synchronously and inside the collection's lock, so every operator and subscriber runs under it.
- **Skip the `ToNotifyCollectionChanged` bridge** unless a binding framework needs it: it allocates per `Add` (224 B on Mono and IL2CPP, 144 B on CoreCLR), and through the `SynchronizationContext` dispatcher a worker-thread change arrives one frame later ([numbers](../../numbers/libraries.md#observablecollections)).

## IDs and units: Ulid, UnitGenerator

- **Ulid** instead of `Guid`: sortable; 0 B parse, hash, equals, compare. `NewUlid` costs the same as `Guid.NewGuid` on Mono and half on IL2CPP; parsing is 3-4.5x faster than `Guid.Parse`; equality and dictionary lookups on Mono cost 2-3x a Guid's. NuGet or .unitypackage.
- **UnitGenerator** for IDs and units of primitive types (`int`, `Guid`): `readonly struct` value objects, type-safe, arithmetic and serialization generated. Unity 2022.3.12f1+, NuGetForUnity. On hot paths use `Equals(T)` and `AsPrimitive()`, which stay near raw cost: the generated `==` goes through `EqualityComparer<T>.Default` and costs 9.5x (Mono) to 19x (IL2CPP) a raw `int` compare.

## Struct of arrays: StructureOfArraysGenerator

- One `byte[]` with `Span<T>` views per field instead of a hand-written SoA; Unity 2021.3+, UPM git or .unitypackage.
- **On Unity's backends the layout gain measured about 1.0-1.4x** (one 12-byte struct, 65,536 elements), there is no Burst path and members are packed into one `byte[]` without alignment padding; the README's 2x and 10x are CoreCLR `Vector<T>` results. When SoA pays, and with which arrays: [AoS and SoA](aos-soa.md).
- **Take each member span once per loop**: per-element member property access rebuilds the span (10-30x slower).

## Very large arrays: NativeMemoryArray

- For more than `Array.MaxLength` (~2 GB of bytes): native memory, `Span`/`Memory` slices, `IBufferWriter<T>`. C#-side only; `NativeArray<T>` stays for engine interop.
- **Import**: do not import the three DLLs that its 1.2.2 `.unitypackage` puts into Assets/Plugins. System.Memory and System.Buffers are built into Unity since 2021.2 and System.Runtime.CompilerServices.Unsafe since 6.5; shipping those DLLs breaks the build or is dropped.
- **Hot loops**: take a span once; its `long` indexer costs 2.4x an `int[]` loop on Mono.
