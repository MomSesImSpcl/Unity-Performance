## Diagnostic methodology

Start from the symptom; don't guess. This tree is a fallback starting point — your own diagnostic ability is the primary engine.

```
Low FPS / stutter → check the Profiler Timeline first: what is the main thread waiting on?
├─ Gfx.WaitForPresent dominates + render thread in Gfx.PresentFrame / <API>.WaitForLastPresent → GPU bound → engine-layer dimension ([GPU load](../rendering-engine/gpu-load.md) as fallback); render thread busy in Camera.Render instead → render-thread bound (too many cameras, poor culling)
├─ Render thread waits in Gfx.WaitForCommands → main-thread bound → look at the main thread's own work
├─ WaitForJobGroupID dominates → job sync point → schedule earlier / complete later, Burst, parallelize ([CPU-bound vs GPU-bound](cpu-vs-gpu-bound.md))
├─ User scripts dominate → CPU logic bound → algorithm dimension + hot-path dimension ([loops](../coding/loops.md), [lookups](../coding/lookups.md) and [garbage](../coding/garbage.md) as fallback)
├─ CanvasUpdate.Layout/PostLayout, Graphic.OnPopulateMesh or UGUI.Rendering.UpdateBatches dominates → UI rebuild → UI dimension ([rebuild trigger inventory](../coding/ugui.md#what-rebuilds-a-canvas) as fallback)
└─ Physics.Processing dominates → physics configuration
Periodic spikes → check GC.Collect first (incremental GC, on by default, spreads a collection over several frames) → sort by GC Alloc to find the allocation source; other periodic causes: FixedUpdate catch-up, asset loads, shader compilation, UnloadUnusedAssets
Stutter only during a specific action (opening a view / spawning enemies / loading) → burst cost → pooling / async loading / spreading across frames
Memory climbing / crashes → leak → two-snapshot comparison in Memory Profiler ([memory leak localization](memory-leak-snapshots.md))
```
