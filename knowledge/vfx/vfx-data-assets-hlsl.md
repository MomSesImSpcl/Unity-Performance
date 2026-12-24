# VFX Graph data assets, Custom HLSL, debug panels

Capacity, bounds, events, SDF collisions: [Particles and VFX](particles-vfx.md), [VFX Graph data and events](particles-vfx-graph.md). Authoring steps: [VFX graph techniques](../authoring/vfx-graph-techniques.md).

## Shape data: pick by what the effect needs

- **Point Cache** (`.pCache`): a fixed list of points with position, normal, color or UV, baked from a mesh or a 2D texture (Window > Visual Effects > Utilities > Point Cache Bake Tool). Unity states it is less resource intensive than an SDF. Use it to place or morph particles on a shape; it holds points, not geometry.
- **Signed Distance Field** (`.vf` 3D texture): costs more to calculate than a Point Cache (memory: [VFX Graph data and events](particles-vfx-graph.md)). Use it when particles must attract to, conform to or collide with a volume.
- **Vector Field** (`.vf` grid of vectors): pushes particles by sampling the field at their position; a longer vector means faster movement.
- Physics-based effects need workarounds, since particles cannot hit Rigidbody Colliders ([why](particles-vfx.md)): depth buffer, primitive shapes, SDF, Point Cache or Vector Field.

## Custom HLSL

- **Custom HLSL** Block (inside a Context) or Operator runs your code during simulation. A Block must return `void` and take one `VFXAttributes` parameter marked `inout`.
- Unity says a few lines of HLSL can be more efficient than a large node network for compute-heavy effects (custom physics, flocking, procedural attributes). Measure against the node version.

## Debug panels (Unity 6)

- **Graph Debug Information** shows full graph update time, CPU parameter evaluation time, per-system update time, GPU time and GPU memory, and the textures used with size and memory. A heatmap threshold marks expensive parts.
- **Runtime Mode** (toolbar) compiles the runtime-optimized effect instead of the authoring version; turn it off to keep the effect re-authorable.
- Particle System Info also shows playing or paused, awake or asleep, visible or culled.

## Case study: Smoke Portal (HDRP sample)

- Flipbook cut from 8K to 2K, alpha clipping to cut transparent overdraw, VFX instancing for repeated crystal effects, small point-light radius.

## Platform limits

- Compute shaders needed: Metal (macOS, iOS), Vulkan (Linux, Windows); VFX Graph 17.7 does not support OpenGL ES. Android: only a subset of high-end devices, URP only. In URP, VFX Graph does not support gamma color space.
- **[HDRP]** Ray tracing works with quad, triangle and octagon outputs, not mesh or strip outputs.

Sources: https://unity.com/resources/creating-advanced-vfx-unity6 (p11, p13, p30, p69, p83-p84, p92, p109, p112, p139-p145, p149-p150, p162-p163), https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/System-Requirements.html
