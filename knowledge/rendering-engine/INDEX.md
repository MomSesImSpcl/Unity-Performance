# Rendering and engine

DrawCalls, GPU load, physics, assets and memory, loading, quality tiers. Open only the topics that match the task.

- [DrawCalls and batching](drawcalls-batching.md): SRP Batcher, GPU Resident Drawer, occlusion culling, instancing, static batching, atlases
- [GPU load](gpu-load.md): resolution and STP, overdraw, shaders, lighting, post-processing
- [Physics](physics.md): fixed timestep, collision matrix, colliders, raycasts, rigidbodies
- [Assets and memory](assets-memory.md): textures, meshes, audio, Addressables, unloading, build size
- [Startup and scene transitions](startup-scene-transitions.md): LoadSceneAsync, InstantiateAsync, shader and pool warm-up
- [Quality tiers and adaptation](quality-tiers.md): device tiers on mobile
- [Physics colliders and 2D](physics-colliders-2d.md): MeshCollider cooking, BakeMesh, broadphase, NonAlloc, 2D queries
- [Textures and meshes](textures-meshes.md): formats, Read/Write, upload buffer, mip streaming, mesh import
- [Audio](audio.md): mono, sample rate, codecs, load types, AudioMixer
- [Cameras, lights and shadows](cameras-lights-shadows.md): camera cost, cull distances, render path, shadows, probes
- [Instancing and GPU-driven drawing](instancing-gpu-driven.md): dynamic/static batching details, GPU Resident Drawer prerequisites, procedural instancing, compute dispatch, graphics jobs
- [URP settings](urp-settings.md): Forward+/Deferred options, HDR format, shader choice, render scale, Render Graph pass merging, framebuffer fetch, decals
- [Lighting and lightmaps](lighting-lightmaps.md): mixed lighting modes, lightmap size, APV streaming, light caps per camera
- [Post-processing](post-processing.md): Volumes, effect cost, SSAO, Motion Blur, STP, SSR
- [Particles and VFX](particles-vfx.md): Particle System vs VFX Graph, capacity, bounds and culling, particle rendering cost, VFX profiling
- [VFX Graph data and events](particles-vfx-graph.md): attributes, GPU and Output Events, GraphicsBuffer, instancing, flipbooks, six-way lighting, collisions and SDF
- [2D rendering and lights](2d-rendering.md): 2D light cost and batching, SRP Batcher vs dynamic batching for sprites, sprite mesh and PPU, Sprite Atlas Analyzer, tilemaps, Sprite Shape
