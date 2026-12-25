## Project settings checklist: Player settings

Use when: the user asks to review or set up project settings for performance. Quality, physics, frame rate and Editor settings: [part 2](project-settings-runtime.md).

### Steps

1. Read `ProjectSettings/ProjectSettings.asset` (Player settings; many keys are per-platform maps) and the target platforms from the user or the build setup. Open only the matching [platform pages](../platforms/INDEX.md).
2. For each row: check the key, compare with the recommendation, change it where nothing in "depends on" argues against it. Ask first where the row names an owner choice. Report each change with its trade-off.
3. Build and profile on the target device afterwards; settings change behavior only in players ([device acceptance](../workflows/device-acceptance.md)).

| Setting (key) | Recommended | Trade-off | Depends on |
|---|---|---|---|
| Prebake Collision Meshes (`bakeCollisionMeshes`) | 1 | Longer builds; avoids cooking MeshColliders at load | MeshColliders in use ([physics](../coding/colliders.md#meshcollider-cooking)) |
| Optimize Mesh Data (`stripUnusedMeshComponents`) | 1 | Strips channels no material uses; a material switched at runtime may lack them | Runtime material swaps |
| Vertex Compression (`VertexChannelCompressionMask`) | All channels except position and lightmap UVs | Precision loss; ignored for meshes with import Mesh Compression | [Assets and memory](../rendering-engine/assets-memory.md) |
| Managed Stripping Level (`managedStrippingLevel`) | High for release | Reflection-only types get stripped: add `[Preserve]` or `link.xml` and test the build | Reflection, serializers, DI, attributes derived from `PreserveAttribute` ([stripping](../coding/build-runtime.md#types-and-members-that-only-reflection-reaches)) |
| Scripting backend (`scriptingBackend`, 0 Mono, 1 IL2CPP) | IL2CPP for release, Mono for local iteration | IL2CPP runs faster, builds slower; profile on IL2CPP only | Mono runs only on Windows, macOS, Linux x64 and Android ARMv7; every other target (Android ARM64, iOS, Web, consoles) is IL2CPP-only; owner sets the build pipeline |
| IL2CPP Code Generation (`il2cppCodeGeneration`) | Faster runtime (`OptimizeSpeed`) for release | `OptimizeSize`: smaller build, faster iteration, slower generic code | Build-time pressure on dev builds |
| Accelerometer Frequency (`accelerometerFrequency`) | 0 (disabled) when unused, else lowest that works | Disabled removes tilt input | Game design ([mobile](../platforms/mobile.md)) |
| Graphics APIs (`m_BuildTargetGraphicsAPIs`, Auto off) | Only the APIs you ship | Fewer shader variants and smaller build; devices without them can't run | Device support list ([GPU load](../rendering-engine/gpu-load.md)) |
| Target Architectures (e.g. `AndroidTargetArchitectures`) | Only shipped CPUs (usually ARM64) | Smaller build; dropped CPUs can't install | Store requirements, device list: owner |
| Incremental GC (`gcIncremental`) | 1 while gameplay still allocates | Spreads GC spikes; adds a write barrier to every heap reference store (100,000 stores per frame cost about 1 ms on IL2CPP, 1.5 ms on Mono, on one desktop CPU); off brings full stop-the-world collections: compare both builds on device | Zero-GC status ([GC strategy](../coding/gc-strategy.md)) |
| Stack Trace per log type (`m_StackTraceTypes`) | None for Log and Warning in release; keep for Error and Exception if crash reports need them | Less context in player logs | Crash reporting tool ([code hygiene](../coding/logging.md)) |
