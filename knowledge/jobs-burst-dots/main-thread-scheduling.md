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
  - Neither route is free from the main thread (measured on Mono x64; IL2CPP runs the same IL, not measured): each `BackgroundThreadAsync()` switch is an unpooled `Task.Run` that copies the main-thread context (816 B; `MainThreadAsync()` back costs nothing), and `Task.Run` copies the execution and synchronization context (about 670 B more than with flow suppressed). Fine for coarse work (one switch per load or request); for per-frame or per-item work use jobs, or queue with `ThreadPool.UnsafeQueueUserWorkItem` or inside `ExecutionContext.SuppressFlow()`.
  - On Web there are no managed threads and `Task.Run` causes an unrecoverable browser hang: use `Awaitable` without parallelism, or Burst jobs.
- **Rate reduction**: tick non-critical systems at 0.1–0.5 s intervals (AI decisions, pathfinding recomputation) and interpolate the presentation.
