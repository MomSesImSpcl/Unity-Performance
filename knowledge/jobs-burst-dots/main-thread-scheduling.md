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

- **Background threads**: pure computation (touching no UnityEngine API) can be thrown onto the thread pool with `Task.Run` or Unity 6's `Awaitable.BackgroundThreadAsync()`, then switched back with `Awaitable.MainThreadAsync()` to apply the result.
- **Rate reduction**: tick non-critical systems at 0.1–0.5 s intervals (AI decisions, pathfinding recomputation) and interpolate the presentation.
