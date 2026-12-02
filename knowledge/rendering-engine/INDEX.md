# Rendering and engine

DrawCalls, GPU load, URP, LOD, assets and memory, loading, quality tiers. Lighting, VFX, 2D, physics and audio have their own categories. Open only the topics that match the task.

- [DrawCalls and batching](drawcalls-batching.md): SRP Batcher, GPU Resident Drawer, occlusion culling, instancing, static batching, atlases
- [GPU load](gpu-load.md): resolution and STP, overdraw, shaders, lighting, post-processing
- [Assets and memory](assets-memory.md): textures, meshes, audio, Addressables, unloading, build size
- [Startup and scene transitions](startup-scene-transitions.md): LoadSceneAsync, InstantiateAsync, shader and pool warm-up
- [Quality tiers and adaptation](quality-tiers.md): device tiers on mobile
- [Textures and meshes](textures-meshes.md): formats, Read/Write, upload buffer, mip streaming, mesh import
- [Instancing and GPU-driven drawing](instancing-gpu-driven.md): dynamic/static batching details, GPU Resident Drawer prerequisites, procedural instancing, compute dispatch, graphics jobs
- [URP settings](urp-settings.md): Forward+/Deferred options, HDR format, shader choice, render scale, Render Graph pass merging, framebuffer fetch, decals
- [Post-processing](post-processing.md): Volumes, effect cost, SSAO, Motion Blur, STP, SSR
- [LOD: Mesh LOD, LOD Group](lod-mesh-lod-lod-group.md): generator limits, threshold, cross-fade
- [GPU Resident Drawer conditions](gpu-resident-drawer-conditions.md): skip list, GPU cost, occlusion
- [Draw-call method choice](draw-call-method-choice.md): SRP Batcher rules, instancing limits
- [URP settings checklist](urp-settings-checklist.md): Unity's list of costly URP settings
- [URP Tile-Only, VRS, depth fetch](urp-tile-vrs-depth-fetch.md): bandwidth tools, platforms
- [Mesh compression, async upload](mesh-compression-async-upload.md): ratios, ring buffer, time slice
- [Render bottleneck causes](render-bottleneck-causes.md): fill rate, bandwidth, OnDemandRendering
