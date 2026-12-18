## XR (VR, AR, MR)

Open only when the project targets a headset or another XR device. Standalone headsets are mobile hardware: also open [mobile](mobile.md).

### Frame budget

- High, stable frame rates prevent motion sickness: **72 fps = 13.88 ms**, **90 fps = 11.11 ms** (the most common VR target), **120 fps = 8.33 ms**.
- Every frame renders twice (once per eye), and small timing errors are far more visible than on a flat screen.
- Devices enforce vsync (usually 90 Hz or more), and **any single frame over budget is a visible hitch**. Judge by the worst frames, not the average.
- CPU side: the 6.6 XR Manual's optimization pages cover only rendering and GPU, so there are no XR-specific CPU rules; apply the general [frame budget](../measurement/frame-budgets.md) and [job](../jobs-burst-dots/INDEX.md) rules.

### Rendering

- **Render Mode: Single Pass Instanced** (Project Settings > XR Plug-in Management > provider, for example OpenXR). The scene is rendered once and shaders run for both eyes together.
- **Foveated rendering** (Unity 6, OpenXR, including PlayStation VR2; the Oculus XR plug-in is deprecated from Unity 6.5): full resolution only where the eye looks, lower in the periphery; cuts GPU load substantially.
- Textures: ASTC, as on mobile (see [assets and memory](../rendering-engine/assets-memory.md)).

### Tools

- For Meta Quest, use Meta's developer tools alongside the Unity Profiler; on Quest and other Arm-based headsets the Arm tools in [mobile profiling](mobile-profiling.md) apply.

### Apple Vision Pro (visionOS)

- Use URP: **foveated rendering** is on by default and Vision Pro allows full native resolution only with it; don't turn it off.
- Single Pass Instanced rendering supports Metal: one draw call for both eyes.
- The depth buffer drives reprojection: shaders must write depth, or the system shows an error color.
- Mixed reality (PolySpatial, RealityKit): VFX Graph isn't supported (render it into a Render Texture); simple Particle Systems are translated, complex ones are baked into meshes.

### Comfort

- Offer **teleportation** and **snap turn**, and a **tunneling vignette** (FOV reduction while moving) to reduce motion sickness.

### Meta Quest setup

- URP, XR Plug-in Management with **OpenXR**, ASTC texture compression, and **Performant** as the default Quality level.
- Small scenes: aim for one lightmap. Lower the lightmap **texel density** (e.g. 40 to 20) to fit one lightmap instead of shrinking the lightmap size, which splits it into several lightmaps and adds draw calls.
