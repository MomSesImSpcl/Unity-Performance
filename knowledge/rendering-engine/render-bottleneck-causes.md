# Rendering bottleneck causes and render frequency

Find the bound first: [CPU-bound vs GPU-bound](../measurement/cpu-vs-gpu-bound.md). GPU fixes: [GPU load](gpu-load.md).

- **CPU side**: the biggest cost is usually sending commands to the GPU (draw calls, state changes). Cut objects (skybox for far geometry, GPU occlusion culling ([baked](baked-occlusion-culling.md) is deprecated), shorter far clip plane, per-layer `Camera.layerCullDistances`) and renders per object (bake lighting, fewer per-pixel realtime lights in Forward, sparing realtime shadows, tuned Reflection Probes). Baking costs build time, memory and storage.
- **GPU fill rate**: overdraw from overlapping transparent UI, particles and sprites (Editor Overdraw draw mode), fragment shader cost, Dynamic Resolution to scale render targets. With built-in shaders, prefer the Mobile or Unlit categories: simplified approximations that also work on non-mobile platforms.
- **GPU memory bandwidth** (too many or too large textures): mipmaps help when camera distance varies, at a memory and storage cost; compressed textures use a fraction of the bandwidth of uncompressed ones.
- **GPU vertex processing**: vertex shader cost, no more triangles than needed, few UV seams and hard edges (they double vertices), LOD: [Level of detail](lod-mesh-lod-lod-group.md).
- **Lower render frequency** with `OnDemandRendering` (menus, pause screens, turn-based waits, mostly static UI). It does not make one frame cheaper and does not slow script updates; it saves power and heat so the CPU is not throttled. Raise the render rate temporarily on input to avoid lag. Pairs with Adaptive Performance. Not supported in VR (desynchronizes head motion, raises motion-sickness risk).
- Built-In Render Pipeline is deprecated; supported through the full Unity 6.7 LTS lifecycle.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/optimizing-graphics-performance, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/reduce-draw-calls/optimizing-draw-calls-choose-method
