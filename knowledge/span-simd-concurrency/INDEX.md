# Span, SIMD and concurrency

Span family, async/concurrency performance, string parsing. Open only the topics that match the task.

- SIMD vectorization, `Vector<T>`, Burst intrinsics: [heavy calculations](../coding/burst-jobs.md), [SIMD without Burst](../coding/managed-simd.md)
- [The Span family](span-family.md): Span parsing and formatting, zero-copy slices, ref struct limits, span cost per backend
- [Concurrency and async performance](concurrency-async.md): lock-free counting, lock choice, Parallel.For against jobs, task granularity, ValueTask, Span in async, thread count
- [Locks in Unity](concurrency-locks.md): `lock` never spins on Mono or IL2CPP, IL2CPP monitor-record cost and lock-rate ceiling, `SpinLock` setup and when it wins
- [Memory ordering per backend](concurrency-memory-model.md): safe publication with `Volatile`, ARM64 and IL2CPP reorderings, polling loops, `Volatile` and `Interlocked` cost per backend
- [Concurrency costs in 6.6](concurrency-async-costs.md): `ReaderWriterLockSlim`/`SpinWait` `Sleep(1)` fallback, spin unit, `ConcurrentDictionary`, timers
- [Async method costs](async-method-costs.md): ValueTask, pooled sources, UniTask vs `Awaitable`, forwarders, rethrow per await
- [Division cost per core](division-cost.md): x86 and Apple divide tables (not timed in Unity), reciprocal estimates
- [Extreme string handling and parsing](string-parsing.md): Utf8Parser/Formatter, IBufferWriter, ordinal comparison, interning
- [Float and double text in Unity](float-text.md): inexact class-library parsers and csFastFloat, `Utf8Formatter` float allocations, round-trip formats, C runtime formatting cost
