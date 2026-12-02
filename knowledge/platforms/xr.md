## XR (VR, AR, MR)

Open only when the project targets a headset or another XR device. Standalone headsets are mobile hardware: also open [mobile](mobile.md).

### Frame budget

- High, stable frame rates prevent motion sickness: **72 fps = 13.88 ms**, **90 fps = 11.11 ms** (the most common VR target), **120 fps = 8.33 ms**.
- Every frame renders twice (once per eye), and small timing errors are far more visible than on a flat screen.
- Devices enforce vsync (usually 90 Hz or more), and **any single frame over budget is a visible hitch**. Judge by the worst frames, not the average.

### Rendering

- **Render Mode: Single Pass Instanced** (Project Settings > XR Plug-in Management > provider, for example OpenXR). The scene is rendered once and shaders run for both eyes together.
- **Foveated rendering** (Unity 6, Oculus XR and OpenXR, including PlayStation VR2): full resolution only where the eye looks, lower in the periphery; cuts GPU load substantially.
- Textures: ASTC, as on mobile (see [assets and memory](../rendering-engine/assets-memory.md)).

### Tools

- For Meta Quest, use Meta's developer tools alongside the Unity Profiler; on Quest and other Arm-based headsets the Arm tools in [mobile](mobile.md) apply.
