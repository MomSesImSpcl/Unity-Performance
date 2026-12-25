# Long work without jobs: spread over frames, background threads, lower rate

For work that cannot become a [job](burst-jobs.md), for example because it needs Unity objects.

## Spread over frames

- **Time slicing**: split a large task and run a fixed budget per frame:

```csharp
IEnumerator BuildLevel() {
    var t = Time.realtimeSinceStartupAsDouble;
    foreach (var cell in cells) {
        Place(cell);
        if (Time.realtimeSinceStartupAsDouble - t > 0.004) {  // at most 4 ms per frame
            yield return null;
            t = Time.realtimeSinceStartupAsDouble;
        }
    }
}
```

The 4 ms is an example: as a recommended default, derive the slice from the [frame budget](../measurement/frame-budgets.md). Reading the clock per item is an engine call, which matters only when items are cheap. A clock makes the split depend on the machine: simulation that several machines or a replay must repeat takes a fixed count per frame ([budgets](ai-scheduling.md#budget-per-frame)).

## Background threads

- **Background threads**: computation that calls no main-thread-only API can be thrown onto the thread pool with `Task.Run` or Unity 6's `Awaitable.BackgroundThreadAsync()`, then switched back with `Awaitable.MainThreadAsync()` to apply the result. This work competes with the job worker threads for the same cores: Unity's thread pool sizes itself to every core and ignores the job workers.
- Neither route is free from the main thread: each `BackgroundThreadAsync()` switch is an unpooled `Task.Run` that copies the main-thread context (`MainThreadAsync()` back adds about nothing), and `Task.Run` copies the execution and synchronization context: about 1 kB of garbage per call ([numbers](../../numbers/jobs.md#taskrun-against-jobs)). Fine for coarse work (one switch per load or request); for per-frame or per-item work use jobs, or queue with `ThreadPool.UnsafeQueueUserWorkItem` or inside `ExecutionContext.SuppressFlow()`.
- **Many small units**: jobs, not `Task.Run`: at 1,000 units jobs were several times faster and allocated nothing, while each task allocated about 1.1 kB ([numbers](../../numbers/jobs.md#taskrun-against-jobs)).
- On Web there are no managed threads: an awaited `Task.Run` never starts and never continues, without an error, and blocking on it freezes the page. Use `Awaitable` without parallelism, or Burst jobs.

## Lower rate

- **Rate reduction**: tick non-critical systems at 0.1–0.5 s intervals (AI decisions, pathfinding recomputation) and interpolate the presentation.
- Many objects with the same interval: [different first delays](many-object-gameplay.md#many-timers-with-the-same-interval).
