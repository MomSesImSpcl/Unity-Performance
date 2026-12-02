## CPU-bound vs GPU-bound (the most important first split)

Look at what the end of the main-thread Timeline is waiting on:

| Symptom | Verdict | Direction |
|------|------|------|
| High proportion of `Gfx.WaitForPresentOnGfxThread` | The GPU can't keep up; the CPU is waiting | GPU-bound → [GPU load](../rendering-engine/gpu-load.md) |
| High proportion of `WaitForTargetFPS` | You hit the target frame rate and are waiting on vsync | No bottleneck (or there's budget to spare) |
| User scripts / engine modules fill the frame | CPU-bound | [algorithms](../algorithms/INDEX.md) and [GC allocation sources](../gc-allocation/INDEX.md) / the corresponding system |
| The render thread's `Gfx.*` is saturated while the GPU is idle | Too many DrawCalls submitted (a CPU-side rendering bottleneck) | Batching / GPU Resident Drawer |

Quick corroboration: halve the render resolution (`Screen.SetResolution`, or URP Render Scale = 0.5). A large FPS jump → GPU-bound; almost no change → CPU-bound.
