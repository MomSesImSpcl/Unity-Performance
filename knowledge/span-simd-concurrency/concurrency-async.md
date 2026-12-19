## 4. The performance side of concurrency and async

```csharp
// Lock-free counting / accumulation:
Interlocked.Increment(ref count);                      // faster than lock, but cache-line ping-pong is still costly under contention
// → Better: accumulate per thread locally and merge at the end
//   (eliminates the shared write entirely; for false sharing see [false sharing](../memory-layout/false-sharing.md))

// Fine-grained spinning: lock (Monitor) is already good (it spins then escalates);
// use SpinLock only for extremely short critical sections and only when measurement proves it wins.
// Read-heavy: ReaderWriterLockSlim often loses to lock — measure first;
// an immutable snapshot (replacing a volatile reference wholesale) is frequently the faster answer.
// In Unity contended ReaderWriterLockSlim and SpinWait waits fall back to Thread.Sleep(1).

// The correct form of a parallel loop:
Parallel.For(0, n, () => 0L,                            // thread-local state
    (i, _, local) => local + Work(i),
    local => Interlocked.Add(ref total, local));        // synchronize once, at the end
// Task granularity: if a unit takes <1 μs, chunk manually (Partitioner.Create),
// otherwise scheduling overhead dominates.

// Async on hot paths:
// ValueTask: use ValueTask<T> for high-frequency interfaces that usually complete synchronously,
//            avoiding the Task allocation (await it exactly once).
//            In Unity a suspending call allocates like Task<T>: add a non-async fast path.
// The limit: pooling with IValueTaskSource (see Kestrel); in Unity just use UniTask/Awaitable
//            (they've already done this layer).
//            In Unity a hand-written source posts a Tuple per main-thread completion;
//            UniTask completes synchronously faster than Awaitable.
// A Span inside an async method won't compile: hoist the synchronous core into a non-async
// method that takes the Span, and leave only IO in the async shell.
```

Unity 6.6 costs behind these comments, per backend: [concurrency and async costs](concurrency-async-costs.md).

**`Volatile` and `Interlocked` per backend**: IL2CPP inlines `Volatile.*` and `Interlocked.CompareExchange`/`Exchange`; `Increment`, `Add`, `Read` and `Thread.Volatile*` are runtime calls, and every volatile access carries a full fence. On Windows x64 that fence is a locked instruction, called out of line in Release (with it `Volatile.Read` and `Volatile.Write` cost 17.6 and 21.0 ns against 0.61 on Mono, 17-21x a plain read) and inlined in Master, where one thread on a `long` static took, in ns per operation Mono / IL2CPP Master, 0.279 / 5.42 for a `Volatile.Read` loop, 1.83 / 5.45 for `Volatile.Write` and 5.35 / 5.52 for `Interlocked.Increment`: each volatile access costs about one `Interlocked.Increment`. Mono x64 compiles `Volatile.*` to plain accesses. On IL2CPP read a shared volatile value once per batch into a local and publish once per batch; fenced volatile accesses also false-share there like atomics ([false sharing](../memory-layout/false-sharing.md)). A misaligned `Interlocked` faults on ARM64 on both backends, except on LSE2 cores, where one inside a 16-byte block runs and one crossing a 16-byte boundary may fault or run: align atomics naturally.

Thread-count discipline: parallelism for CPU-bound work equals the physical core count (beyond that you're only buying context switches); outside Unity's main loop, use the Job System rather than starting your own threads (which fight the engine's worker threads).
