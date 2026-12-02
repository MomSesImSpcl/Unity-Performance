# GPU Resident Drawer and GPU occlusion culling: conditions

Priority order and setup: [DrawCalls and batching](drawcalls-batching.md). Prerequisites: [Instancing and GPU-driven drawing](instancing-gpu-driven.md).

- **Pays off when** the scene has many objects (CPU-bound on draw calls) that share a mesh and a material shader variant. Gains are larger in Play mode or a build than in the Scene and Game views.
- **GPU cost**: it cuts CPU time but slightly raises GPU load, more so on low-end mobile and VR. When GPU-bound, frame time can get worse. Watch vertex and fragment cost.
- **Overdraw**: merged instanced draws can raise overdraw, especially on non-tiled GPUs (desktop, console). With Forward+, set Depth Priming Mode to Auto or Forced.
- **Faster with**: Static Batching off (Player settings), Fixed Lightmap Size on and Use Mipmap Limits off (Lighting > Lightmapping Settings).
- **Platform**: compute shaders needed ([Instancing and GPU-driven drawing](instancing-gpu-driven.md)); visionOS also excluded. Enlighten realtime GI must be off.
- **A Mesh Renderer is skipped** (falls back to normal drawing) if it: uses Light Probes Use Proxy Volume or an Anchor Override; has a `MaterialPropertyBlock`; changes sortingLayerID or sortingOrder; uses more than 128 materials; has a Text Mesh; has a script with `OnWillRenderObject`, `OnBecameVisible`, `OnBecameInvisible` or `OnRenderObject`; sits under an Animation or Animator; or moves between two cameras' renders. The shader must support DOTS instancing.
- **Exclude on purpose**: add the **Disallow GPU Driven Rendering** component (tick Apply to Children Recursively for the subtree).
- **Side effects**: all BatchRendererGroup shader variants are compiled (longer builds); Probe Atlas Blending is on with Forward+ or Deferred+. `Light.shadowMatrixOverride` does not affect shadow caster culling.
- **GPU occlusion culling** (Universal Renderer > GPU Occlusion; needs GPU Resident Drawer): each object is tested as a bounding sphere against a downsampled depth buffer from the current and previous frame; conservative, so it errs toward drawing. Thin or elongated objects are less likely to be culled. Best with many occluded objects that share a mesh, have many vertices and a small screen radius. With little occlusion the GPU setup work can raise render time: compare Rendering Statistics before and after.
- **Check it works**: Frame Debugger shows draws named **Hybrid Batch Group**; Rendering Statistics should show higher FPS, lower CPU time and fewer Set Pass calls.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer-performance, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/make-object-compatible-gpu-rendering, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/in-urp/gpu-culling
