## GC modes and heap behavior (Unity 6 manual)

Strategy and tiers: [The GC strategy itself](gc-strategy.md).

- **When GC runs**: when a script requests a managed allocation and free heap cannot fit it. If collecting does not free enough, the heap grows. Unity's scripting backends keep objects alive while any reference variable can reach them.
- **Scale**: 1 KB per frame at 60 FPS is 60 KB/s, 3.6 MB per minute of garbage. Target 0 B per frame, or close.
- **Loading**: temporary objects held by references during a long load cannot be collected, so the heap expands for objects freed soon after. Drop references early where possible.
- **Incremental GC** (default): spreads collection over frames. With VSync or `Application.targetFrameRate` Unity uses idle frame time for GC. Without them, compute the remaining frame time and pass it to the GC API yourself. Not supported on the web platform.
- **Incremental costs**: write barriers add overhead whenever references change. Heavy reference churn can stop marking from finishing; the GC then falls back to a full non-incremental collection (a spike). So in some projects disabling incremental GC improves performance; measure with and without (per-frame figure: [The GC strategy itself](gc-strategy.md)).
- **Non-incremental**: stops the main thread for the whole heap; pauses can reach hundreds of milliseconds. Non-compacting. Problematic for real-time games: hard to hold a steady frame rate.
- **`GarbageCollector.GCMode`**: `Manual` stops automatic GC; `System.GC.Collect()` (full, blocking) and `GarbageCollector.CollectIncremental` still work. `Disabled` makes `System.GC.Collect` a no-op and memory never decreases: allocate everything before disabling and avoid allocating while disabled, or the heap grows until the OS shuts the app down.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/garbage-collector, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/incremental-garbage-collection, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/disabling-garbage-collection
