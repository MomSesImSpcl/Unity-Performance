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
