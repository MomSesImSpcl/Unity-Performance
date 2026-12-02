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

// The correct form of a parallel loop:
Parallel.For(0, n, () => 0L,                            // thread-local state
    (i, _, local) => local + Work(i),
    local => Interlocked.Add(ref total, local));        // synchronize once, at the end
// Task granularity: if a unit takes <1 μs, chunk manually (Partitioner.Create),
// otherwise scheduling overhead dominates.

// Async on hot paths:
// ValueTask: use ValueTask<T> for high-frequency interfaces that usually complete synchronously,
//            avoiding the Task allocation (await it exactly once).
// The limit: pooling with IValueTaskSource (see Kestrel); in Unity just use UniTask/Awaitable
//            (they've already done this layer).
// A Span inside an async method won't compile: hoist the synchronous core into a non-async
// method that takes the Span, and leave only IO in the async shell.
```

Thread-count discipline: parallelism for CPU-bound work equals the physical core count (beyond that you're only buying context switches); outside Unity's main loop, use the Job System rather than starting your own threads (which fight the engine's worker threads).
