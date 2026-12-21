## 4. The performance side of concurrency and async

```csharp
// Lock-free counting / accumulation:
Interlocked.Increment(ref count);                      // faster than lock, but cache-line ping-pong is still costly under contention
// → Better: accumulate per thread locally and merge at the end
//   (eliminates the shared write entirely; for false sharing see [false sharing](../memory-layout/false-sharing.md))

// Fine-grained spinning: lock (Monitor) is the default; on CoreCLR it spins then escalates,
// on Unity a contended lock blocks at once; SpinLock beat it most at long holds there ([locks](concurrency-locks.md)).
// Read-heavy: ReaderWriterLockSlim often loses to lock — measure first;
// an immutable snapshot (replacing a volatile reference wholesale) is frequently the faster answer.
// Publish it with Volatile.Write, read it once into a local with Volatile.Read ([memory model](concurrency-memory-model.md)).
// In Unity contended ReaderWriterLockSlim and SpinWait waits fall back to Thread.Sleep(1).

// The correct form of a parallel loop:
Parallel.For(0, n, () => 0L,                            // thread-local state
    (i, _, local) => local + Work(i),
    local => Interlocked.Add(ref total, local));        // synchronize once, at the end
// Task granularity: if a unit takes <1 μs, chunk manually (Partitioner.Create),
// otherwise scheduling overhead dominates.
// In Unity keep Parallel for editor tools or offline work (set MaxDegreeOfParallelism): it runs part
// of the loop on the calling thread (from the main thread it blocks the frame, and main-thread-only APIs
// or waits on the main thread fail or deadlock), allocates per call, competes with the job workers and
// hangs on the Web. Per-frame data-parallel work: IJobFor/IJobParallelFor with Burst.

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

Locks and `SpinLock` in Unity: [locks](concurrency-locks.md); memory ordering, `Volatile` and `Interlocked` per backend: [memory model](concurrency-memory-model.md).

Thread-count discipline: parallelism for CPU-bound work equals the physical core count (beyond that you're only buying context switches) only as a starting point: Unity 6.6 keeps one job worker per logical processor minus one by default ([job scaling](../jobs-burst-dots/job-rules-and-scaling.md)) and on Android adapts the count at run time, big.LITTLE cores make core counts misleading, and AMD advises physical cores for gameplay only on Ryzen with 8 or more cores (all logical processors below that); outside Unity's main loop, use the Job System rather than starting your own threads (which fight the engine's worker threads).
