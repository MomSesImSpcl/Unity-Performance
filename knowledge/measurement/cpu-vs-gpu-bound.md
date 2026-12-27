## CPU-bound vs GPU-bound (the most important first split)

Look at what the end of the main-thread Timeline is waiting on:

| Symptom | Verdict | Direction |
|------|------|------|
| High proportion of `Gfx.WaitForPresentOnGfxThread` **and** the render thread sits in `Gfx.PresentFrame` / `<GraphicsAPI>.WaitForLastPresent` | The GPU can't keep up; the CPU is waiting | GPU-bound → [GPU load](../rendering-engine/gpu-load.md). If the render thread is instead busy in `Camera.Render`: render-thread bound (too many cameras, poor culling, poor batching) → cut cameras to one, fix culling, Frame Debugger |
| High proportion of `WaitForTargetFPS` | You hit the target frame rate and are waiting on vsync | No bottleneck (or there's budget to spare) |
| User scripts / engine modules fill the frame | CPU-bound | [loops](../coding/loops.md), [lookups](../coding/lookups.md) and [garbage](../coding/garbage.md) / the corresponding system |
| The render thread's `Gfx.*` is saturated while the GPU is idle | Too many DrawCalls submitted (a CPU-side rendering bottleneck) | Batching / GPU Resident Drawer |
| Render thread waits in `Gfx.WaitForCommands` | Render thread is ready; the main thread is the bottleneck | Main-thread CPU work (scripts, physics, animation, UI) |
| Main thread waits in `WaitForJobGroupID` | Job sync point: the main thread needs job results before workers finish | Schedule jobs earlier / complete later, Burst-compile, parallelize long single jobs, fewer sync points; Timeline **Flow Events** show schedule vs. completion |

Quick corroboration: halve the render resolution (`Screen.SetResolution`, or URP Render Scale = 0.5, which shows only with Scaling Mode Upscaling; put Auto first in Upscaler Priority, as new URP assets list STP first, which also forces TAA on). A large FPS jump → GPU-bound; almost no change → CPU-bound or vertex-bound: a lower resolution cuts only fill rate and memory bandwidth, so a vertex-bound GPU barely changes either. With VSync on, FPS moves in refresh-rate steps ([frame budgets](frame-budgets.md)).

**[HARD RULE] The frame is bound by the slowest thread or chip.** Compare CPU time (per thread, excluding VSync wait) and GPU time against the budget; optimize only the one over it. Example at 33.33 ms with VSync: CPU 25 / GPU 20 ms → within budget, nothing to gain unless both drop under 16.66 ms (60 fps); CPU 40 / GPU 20 → CPU-bound, GPU work won't help (consider moving work to compute shaders); CPU 20 / GPU 40 → GPU-bound; both 40 → optimize both. A device family can be GPU-bound on one model and CPU-bound on another: measure each target.

**[DEFAULT] Read CPU and GPU frame time directly**: the Unity 6 Profiler **Highlights** module (off by default: activate it in the Profiler's module list) shows CPU vs. GPU against the target frame time on all platforms; its CPU Active Time is the longer of main and render thread after subtracting wait markers, so it can exceed the CPU time shown in Timeline; at runtime `FrameTimingManager` gives CPU and GPU frame times where a platform GPU profiler is impractical (4-frame delay, off in release builds by default, can reduce GPU performance on OpenGL ES: [FrameTimingManager](frame-timing-manager.md)).
