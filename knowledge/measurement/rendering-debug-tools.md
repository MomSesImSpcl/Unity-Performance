# Stats overlay, Rendering Debugger, GPU Resident Drawer analysis

Split from [Rendering and GPU profiling tools](rendering-profiler-gpu-tools.md) and the [tool matrix](profiling-tools.md). Final timings still come from a Release-variant player without these tools.

## Stats overlay (Rendering Statistics)
- **Stats overlay**: Global vs GPU Frametime, main vs render thread share (main includes Editor work), Draw Calls split into SRP Batcher, BRG/GRD, Non-SRP Compatible, Standard Instanced. Each Set Pass call binds a new shader, which might add CPU overhead.
- **GPU Resident Drawer foldout**: batching-quality counters ([how to read them](../rendering-engine/gpu-resident-drawer-analysis.md)).

## Rendering Debugger (URP)
- **In a player** it runs only with the Debug or Checked managed code variant; all sections also need URP Global Settings > **Strip Runtime Debug Shaders** off, otherwise only Display Stats shows.
- **Frame Timing Stats** (Player Settings) enables Display Stats in the Rendering Debugger, also in a player (Ctrl+Backspace); profile in a player build rather than the Editor for accuracy.
- **Occlusion Test Overlay** (Rendering Debugger > GPU Resident Drawer) shows a heatmap of instances culled by GPU occlusion culling; culling may run slower while it is on.
- **URP Asset Debug Level** (Show Additional Properties) adds Frame Debugger detail but costs performance: turn it off when not debugging.

## GPU Resident Drawer (GRD) analysis (URP)
Profiler module coverage and charts, Frame Debugger exclusion causes, the Batching Type view and counter limits: [GPU Resident Drawer analysis](../rendering-engine/gpu-resident-drawer-analysis.md).

## Render graph markers
- Render graph and per-pass profiler markers appear only with the Debug, Checked or Instrumented managed code variant: profile URP passes in such a build.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profiling/rendering-statistics, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/understand-performance/rendering-debugger/use, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer-analyze, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/understand-performance/analyze-your-project
