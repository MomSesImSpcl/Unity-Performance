## 4. Main-thread scheduling techniques (the fallback when you don't Job-ify)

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

The 4 ms is an example: as a recommended default, derive the slice from the [frame budget](../measurement/frame-budgets.md). Reading the clock per item is an engine call, which matters only when items are cheap.

- **Background threads**: computation that calls no main-thread-only API can be thrown onto the thread pool with `Task.Run` or Unity 6's `Awaitable.BackgroundThreadAsync()`, then switched back with `Awaitable.MainThreadAsync()` to apply the result. This work competes with the job worker threads for the same cores: Unity's thread pool sizes itself to every core and ignores the job workers.
  - Neither route is free from the main thread (heap bytes in Windows x64 Mono and IL2CPP Master players): each `BackgroundThreadAsync()` switch is an unpooled `Task.Run` that copies the main-thread context (about 1.0-1.1 kB per round trip; `MainThreadAsync()` back adds about nothing), and `Task.Run` copies the execution and synchronization context (about 860 B on Mono and 780 B on IL2CPP more than with flow suppressed). Fine for coarse work (one switch per load or request); for per-frame or per-item work use jobs, or queue with `ThreadPool.UnsafeQueueUserWorkItem` or inside `ExecutionContext.SuppressFlow()`.
  - Jobs against `Task.Run` (same players, i7-5930K, 12 logical CPUs, 11 job workers; managed jobs, Burst not measured): 1,000 `Task.Run` units from the main thread took 4.1x (Mono) and 7.9x (IL2CPP Master) as long as 1,000 jobs scheduled and completed one by one, 17x and 36x as a batch, 12x and 21x as a dependency chain; each task allocated about 1.1 kB, each job 0 B.
  - On Web there are no managed threads: an awaited `Task.Run` never starts and never continues, without an error, and blocking on it freezes the page. Use `Awaitable` without parallelism, or Burst jobs.
- **Rate reduction**: tick non-critical systems at 0.1–0.5 s intervals (AI decisions, pathfinding recomputation) and interpolate the presentation.
