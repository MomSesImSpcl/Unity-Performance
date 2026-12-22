# Stats overlay, Rendering Debugger, GPU Resident Drawer analysis

Split from [Rendering and GPU profiling tools](rendering-profiler-gpu-tools.md) and the [tool matrix](profiling-tools.md). Final timings still come from a Release-variant player without these tools.

## Stats overlay (Rendering Statistics)
- **Stats overlay**: Global vs GPU Frametime, main vs render thread share (main includes Editor work), Draw Calls split into SRP Batcher, BRG/GRD, Non-SRP Compatible, Standard Instanced. Each Set Pass call binds a new shader, which might add CPU overhead.
- **GPU Resident Drawer foldout**: Unique Materials, Unique Meshes and Single-Instance Batches (counted after CPU culling, before GPU occlusion culling). High unique counts mean few objects share a mesh and material, and a single-instance batch saves no draw call.

## Rendering Debugger (URP)
- **In a player** it runs only with the Debug or Checked managed code variant; all sections also need URP Global Settings > **Strip Runtime Debug Shaders** off, otherwise only Display Stats shows.
- **Frame Timing Stats** (Player Settings) enables Display Stats in the Rendering Debugger, also in a player (Ctrl+Backspace); profile in a player build rather than the Editor for accuracy.
- **Occlusion Test Overlay** (Rendering Debugger > GPU Resident Drawer) shows a heatmap of instances culled by GPU occlusion culling; culling may run slower while it is on.
- **URP Asset Debug Level** (Show Additional Properties) adds Frame Debugger detail but costs performance: turn it off when not debugging.

## GPU Resident Drawer (GRD) analysis (URP)
Conditions, exclusion reasons and the full analysis workflow: [GPU Resident Drawer analysis](../rendering-engine/gpu-resident-drawer-analysis.md).
- **Rendering Profiler module**: per frame a GRD coverage bar (GRD against Excluded renderers, count per exclusion reason), culling, LOD distribution and pipeline CPU time; chart modes GRD Pipeline, Coverage, Instances and Batches. Its counters (Profiler category GPU Resident Drawer, readable with `ProfilerRecorder`) exist only in the Editor and development players. GRD Instances counts camera culling only, per camera.
- **Frame Debugger**: a GRD Exclusion Cause per SRP Batch or draw call.
- **Rendering Debugger > Rendering > Batching Type** (Editor only, GRD enabled): green GRD, blue SRP Batcher, orange no batching, grey untracked (skinned meshes, terrain, also transparent objects); blue and orange are predicted from the exclusion reason, not read from the draw.

## Render graph markers
- Render graph and per-pass profiler markers appear only with the Debug, Checked or Instrumented managed code variant: profile URP passes in such a build.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profiling/rendering-statistics, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/understand-performance/rendering-debugger/use, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer-analyze, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/understand-performance/analyze-your-project
