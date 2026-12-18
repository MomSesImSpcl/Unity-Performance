# Span, SIMD and concurrency

Span family, SIMD routes, async/concurrency performance, string parsing. Open only the topics that match the task.

- [The Span family](span-family.md): Span parsing and formatting, zero-copy slices
- [SIMD vectorization (L4)](simd.md): Unity → Burst; portable `Vector<T>` and hardware intrinsics are CoreCLR routes (neither Unity's Mono nor IL2CPP maps `Vector<T>` to SIMD; Unity has no .NET intrinsics)
- [Concurrency and async performance](concurrency-async.md): Interlocked and `Volatile` cost per backend, locks, Parallel.For, task granularity, ValueTask, Span in async, thread count
- [Extreme string handling and parsing](string-parsing.md): Utf8Parser/Formatter, IBufferWriter, ordinal comparison, interning
