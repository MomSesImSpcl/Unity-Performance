# Measurement and localization workflow (the prerequisite for all optimization)

## Tool matrix

| Tool | How to open | What question it answers |
|------|---------|----------------|
| Unity Profiler | Window > Analysis > Profiler | Where did this frame's time go? Who is allocating GC? |
| Profile Analyzer (package) | Install via Package Manager | Statistical comparison of two recordings before and after (mean / median / outlier frames) |
| Memory Profiler (package) | Install via Package Manager | What is holding memory? What grew between two points in time? (Leak localization) |
| Frame Debugger | Window > Analysis > Frame Debugger | Which DrawCalls did this frame issue? Why didn't they batch? |
| Physics Debugger | Window > Analysis > Physics Debugger | Collider distribution / which objects are participating in physics |
| RenderDoc / Xcode GPU / AGI | External tools | The truth inside the GPU (bandwidth, overdraw, shader cost) — use these when the Unity Profiler's GPU module is unreliable |
| Rendering Debugger (URP/HDRP) | Window > Analysis > Rendering Debugger; LeftCtrl+Backspace (macOS LeftCtrl+Delete) in Play mode or a desktop player | Overdraw, lighting complexity, material properties; Display Stats shows CPU/GPU numbers in a player; players need the Debug or Checked managed code variant ([rendering debug tools](rendering-debug-tools.md)) |
| Remote Frame Debugging | Development Build player running; Frame Debugger > player dropdown > Enable | Frame Debugger on the device (not WebGL; desktop needs Run In Background) |
| Project Auditor (built into the Editor) | Window > Analysis > Project Auditor; rules package `com.unity.project-auditor-rules` 3.2.0 bundled | Static issues: allocating code, settings, shader variants, upgrade and CoreCLR migration ([Project Auditor](project-auditor.md)) |

- The Frame Debugger shows how a frame is built (draw calls, batching breaks, shader values) but **no GPU timings**; time the GPU with a native GPU profiler.
- **[DEFAULT] Start with Unity's tools; go native when you need more detail** (full call stacks on device, hardware counters, GPU timings):

| Platform | Native / platform profilers |
|------|------|
| iOS / macOS | Xcode Instruments, Xcode frame debugger **[mobile]** |
| Android | Android Studio Profiler, Snapdragon Profiler (Snapdragon only), Arm Performance Studio: Streamline, Frame Advisor (Arm Mali/Immortalis GPUs) **[mobile]** |
| Windows / Xbox | PIX (DirectX 12), Visual Studio Graphics Diagnostics **[PC]** **[console]** |
| PlayStation | Razor and Sony's CPU profiler tools (registered developers) **[console]** |
| PC / universal | Superluminal (paid; Windows, Xbox, PlayStation), Intel VTune (Windows, Linux; hardware counters need an Intel CPU), Intel GPA (Intel only; end of life, 2025.1 final), AMD uProf, AMD Radeon Developer Tool Suite, NVIDIA Nsight, Samply **[PC]** |
| Web | Firefox Profiler, Chrome DevTools Performance **[web]** |

Per-platform native tools and capture tips: [platforms](../platforms/INDEX.md).
Free counter tools, symbols per backend, Mono JIT frames: [native profilers](native-profilers.md).
Profiler modules worth enabling and where script code shows up: [Profiler modules](profiler-modules.md). Rendering Debugger, GPU Resident Drawer analysis: [rendering debug tools](rendering-debug-tools.md).
