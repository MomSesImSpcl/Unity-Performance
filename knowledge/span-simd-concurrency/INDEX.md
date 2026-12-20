# Span, SIMD and concurrency

Span family, SIMD routes, async/concurrency performance, string parsing. Open only the topics that match the task.

- [The Span family](span-family.md): Span parsing and formatting, zero-copy slices
- [SIMD vectorization (L4)](simd.md): Unity → Burst; portable `Vector<T>` and hardware intrinsics are CoreCLR routes (neither Unity's Mono nor IL2CPP maps `Vector<T>` to SIMD; Unity has no .NET intrinsics)
- [SIMD loops](simd-loops.md): portable `Vector<T>` loop (CoreCLR), independent accumulators, the class-library check, loop tails (pad, overlap, mask, scalar last)
- [SIMD patterns in managed code](simd-patterns.md): class-library search against hand SWAR loops per backend, IL2CPP build and size, UTF-8 validation and the ASCII skip
- [Burst SIMD: intrinsics, reductions and masks](burst-intrinsics.md): explicit gathers, `math.dot` against `dpps`, `cmin` trees, byte masks with movemask, `math.any` guard cost, `System.Numerics` in Burst
- [Concurrency and async performance](concurrency-async.md): Interlocked and `Volatile` cost per backend, locks, Parallel.For, task granularity, ValueTask, Span in async, thread count
- [Concurrency and async costs in Unity 6.6](concurrency-async-costs.md): `ReaderWriterLockSlim` and `SpinWait` `Sleep(1)` fallback, spin unit per backend, ValueTask, pooled sources, UniTask against `Awaitable`
- [Extreme string handling and parsing](string-parsing.md): Utf8Parser/Formatter, IBufferWriter, float round-trip text, ordinal comparison, interning
