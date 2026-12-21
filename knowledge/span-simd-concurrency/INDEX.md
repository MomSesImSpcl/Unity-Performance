# Span, SIMD and concurrency

Span family, SIMD routes, async/concurrency performance, string parsing. Open only the topics that match the task.

- [The Span family](span-family.md): Span parsing and formatting, zero-copy slices, ref struct limits, span cost per backend
- [SIMD vectorization (L4)](simd.md): SoA prerequisite, lane counts, Unity → Burst; portable `Vector<T>` is not SIMD on Mono or IL2CPP
- [SIMD intrinsics and dispatch](simd-intrinsics.md): .NET intrinsics are CoreCLR only; Burst intrinsics: `IsXxxSupported` guards (BC1200), the ladder outside the loop, `burst_abort`; SSE/AVX transitions in players
- [SIMD loops](simd-loops.md): portable `Vector<T>` loop (CoreCLR), independent accumulators, the class-library check, loop tails (pad, overlap, mask, scalar last)
- [Burst auto-vectorization](burst-autovec.md): loop counter, aliasing, early exits, reductions and float modes, select stores and masked stores per target
- [SIMD patterns in managed code](simd-patterns.md): class-library search against hand SWAR loops per backend, IL2CPP build and size, UTF-8 validation and the ASCII skip
- [Burst SIMD: intrinsics, reductions and masks](burst-intrinsics.md): explicit gathers, `math.dot` against `dpps`, `cmin` trees, byte masks with movemask, `math.any` guard cost, `System.Numerics` in Burst
- [Concurrency and async performance](concurrency-async.md): lock-free counting, lock choice, Parallel.For against jobs, task granularity, ValueTask, Span in async, thread count
- [Locks in Unity](concurrency-locks.md): `lock` never spins on Mono or IL2CPP, IL2CPP monitor-record cost and lock-rate ceiling, `SpinLock` setup and when it wins
- [Memory ordering per backend](concurrency-memory-model.md): safe publication with `Volatile`, ARM64 and IL2CPP reorderings, polling loops, `Volatile` and `Interlocked` cost per backend
- [Concurrency costs in 6.6](concurrency-async-costs.md): `ReaderWriterLockSlim`/`SpinWait` `Sleep(1)` fallback, spin unit, `ConcurrentDictionary`, timers
- [Async method costs](async-method-costs.md): ValueTask, pooled sources, UniTask vs `Awaitable`, forwarders, rethrow per await
- [Division cost per core](division-cost.md): x86 and Apple divide tables (not timed in Unity), reciprocal estimates
- [Extreme string handling and parsing](string-parsing.md): Utf8Parser/Formatter, IBufferWriter, ordinal comparison, interning
- [Float and double text in Unity](float-text.md): inexact class-library parsers and csFastFloat, `Utf8Formatter` float allocations, round-trip formats, C runtime formatting cost
