# Rendering Profiler, GPU module, Frame Debugger, RenderDoc

Tool choice: [Profiling tool matrix](profiling-tools.md). Remote Frame Debugger basics are there. Stats overlay, Rendering Debugger, GRD analysis: [rendering debug tools](rendering-debug-tools.md).

## Rendering module
- **Chart counters**: Draw Calls, SetPass Calls, Triangles, Vertices; the chart-mode dropdown adds four GPU Resident Drawer (GRD) modes. Details pane matches the Game view Stats overlay (Play mode > Stats).
- **In Release Players** the high-level numbers exist: SetPass Calls, Draw Calls, Triangles, Vertices, Render Textures (and Changes), Used Buffers, Vertex and Index Buffer Upload In Frame, Shadow Casters, and the per-path draw call and instance counts (Standard, Standard Instanced, SRP Batcher, BRG with the GPU Resident Drawer's draws; Draw Calls is their sum). Dynamic, Static and Instanced batching counters and Used Textures are development-only.
- **Read in a player** with `ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count")` (also "Draw Calls Count", "Vertices Count", "SRP Batcher Draw Calls Count", "BRG Draw Calls Count"); check `.Valid` before `LastValue`. The per-path counts let a release-player test check batching coverage.

## GPU Usage module
- Play mode or a build only (not the Editor itself); off by default. **Not supported with Graphics Jobs on.** Windows Editor Play mode: D3D11 and D3D12 only, and Editor overhead makes results less accurate than a build.
- **Not supported**: Vulkan (Android, Linux, Windows), Metal (use Xcode GPU Frame Debugger), WebGL, Tizen. Supported: Windows DX11, DX12, OpenGL; Linux and macOS OpenGL; Android OpenGL only on NVIDIA or Intel GPUs.
- Columns: Total (% of time), GPU ms, DrawCalls (calls to that function this frame). Raw Hierarchy lists each call stack separately instead of merging them. Chart categories (Opaque, Transparent, Shadows/Depth, Deferred, PostProcess) describe the Built-In pipeline; SRP time lands in Other.

## Frame Debugger
- Enabling it pauses a running app. The window itself updates every frame and can't be paused, so when pass or draw counts change fast the event list may be unreadable.
- Render Graph frames: parent event **ExecuteRenderGraph**, children `(RP <pass>:<subpass>)`; only passes with a draw call show.
- A built player must also support multithreaded rendering (every platform except Web).

## RenderDoc
- Version 0.26 or later; capture works in the Editor only on an API RenderDoc supports (players need no setup). Right-click Game or Scene tab > Load RenderDoc (reloads the graphics device: save first), or `-load-renderdoc`.
- `#pragma enable_debug_symbols` keeps DX11 shader names and source; it can hurt performance and cause non-deterministic compiles: remove before a final build.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-rendering, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-gpu, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/debug, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/attach, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profiling/render-doc-integration
