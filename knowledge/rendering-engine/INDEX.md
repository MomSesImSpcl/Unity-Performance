# Rendering and engine

Lighting, VFX, 2D, physics and audio have their own categories. Open only the topics that match the task.

- [DrawCalls and batching](drawcalls-batching.md): priority order, SRP Batcher, GPU Resident Drawer, static batching
- [GPU load](gpu-load.md): resolution, overdraw, shaders, lighting, AA
- [Assets and memory](assets-memory.md): Addressables, unloading, build size
- [Startup and scene transitions](startup-scene-transitions.md): async loads, warm-up, PSOs
- [Quality tiers and adaptation](quality-tiers.md): device tiers on mobile
- [Textures and meshes](textures-meshes.md): formats, Read/Write, mip streaming, mesh buffers
- [Instancing and GPU-driven drawing](instancing-gpu-driven.md): RenderMeshInstanced, procedural instancing, graphics jobs
- [URP settings](urp-settings.md): render paths, shaders, pass merging, mobile AA, decals
- [Post-processing](post-processing.md): Volumes, effect cost, exposure, on-tile
- [LOD: Mesh LOD, LOD Group](lod-mesh-lod-lod-group.md): generator limits, threshold, cross-fade
- [GPU Resident Drawer conditions](gpu-resident-drawer-conditions.md): skip list, GPU cost
- [GPU Resident Drawer analysis](gpu-resident-drawer-analysis.md): coverage tools
- [Draw-call method choice](draw-call-method-choice.md): SRP Batcher rules, instancing limits
- [URP settings checklist](urp-settings-checklist.md): Unity's costly URP settings
- [URP upscaling](urp-upscaling.md): upscalers, dynamic resolution
- [URP AO and SSR](urp-ao-ssr.md): GTAO, SSAO, screen space reflections
- [URP Tile-Only, VRS, depth fetch](urp-tile-vrs-depth-fetch.md): bandwidth tools
- [Mesh compression, async upload](mesh-compression-async-upload.md): ratios, upload ring buffer
- [AssetBundles and content](asset-bundles-content.md): bundle memory, TypeTrees, content directories
- [Render bottleneck causes](render-bottleneck-causes.md): fill rate, bandwidth, OnDemandRendering
- [Baked occlusion culling](baked-occlusion-culling.md): deprecated; setup, removal
- [Render Graph principles](render-graph-principles.md): pass culling, merging, pass types
- [URP assets and quality levels](urp-quality-assets.md): per quality level, converter
- [Overdraw and draw order](overdraw-render-queue.md): queue sorting, debug views
- [Geometry density, baked detail](geometry-density-textures.md): micro-triangles, unseen faces
- [Shader Graph, compile log](shader-graph-compile-log.md): half, variant counts, shader memory
- [Shader build settings](shader-build-settings.md): dynamic_branch, Fast Build, stripping
