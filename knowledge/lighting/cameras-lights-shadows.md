## Cameras, culling, lights and shadows

GPU-side levers: [GPU load](../rendering-engine/gpu-load.md). Batching: [DrawCalls and batching](../rendering-engine/drawcalls-batching.md). URP shadow settings: [URP shadow cost](urp-shadows.md).

Deeper decisions: [lighting paths](rendering-path-selection.md), [assignment](light-assignment.md), [many-light budgets](many-lights.md), [lighting diagnosis](lighting-profiling.md).

- **Every enabled camera costs culling and rendering CPU**, even when it draws nothing; the cost weighs most on low-end mobile, so measure it per device. Keep only the cameras you need: for a weapon or overlay view use a URP Render Objects renderer feature or an HDRP Custom Pass Volume instead of camera stacking.
- **Fullscreen UI**: when a pause or start screen covers the scene, disable the 3D scene camera and any hidden Canvases behind it (and consider a lower `Application.targetFrameRate`).
- **Per-layer cull distances**: `Camera.layerCullDistances` (32 entries, one per layer; 0 = use the far clip plane) culls small objects sooner. With very large object counts, split the world into sectors and disable sectors outside the frustum.
- **Render path**: URP Forward is the starting point for low-end mobile (max 8 additional lights per object plus the main light; profile Forward+ and Deferred as alternatives); Forward+ culls lights spatially for many lights, but on the CPU every frame; Deferred suits many dynamic lights but adds significant G-buffer memory and bandwidth, has no MSAA and renders overlay cameras with Forward. Built-in Forward draws each light in a separate pass per object, so keep realtime lights few.
- **Shadows**: turn off Cast Shadows per renderer and per light wherever possible (fewer draw calls); fake ground shadows with a blurred quad or a blob-shadow shader. A shadowed point light renders 6 shadow-map passes against 1 for a spot light: prefer spot lights, or a cubemap cookie on an unshadowed point light. **[PC]**/**[console]** HDRP High quality defaults to a 4K shadow map: lower the resolution and measure.
- **Reflection probes**: Type Baked where possible; with low-resolution, compressed cubemaps and a culling mask. Realtime in URP: avoid Every Frame, use Time Slicing or Via Scripting. Realtime in HDRP: On Demand, and reduce Realtime Reflection quality in Frame Settings.
- **Light Layers / culling masks**: in scenes with many lights, confine each light to the layers it must affect.
- **[URP]** **Rendering Layers**: keep the count low and delete unused layers. Above each multiple of 8 (at 9, 17 and 25 layers) URP adds a texture channel the GPU must read; with decals more layers cost bandwidth; used for lights only in Forward, the impact is insignificant.
- Light probe tetrahedralization after scene loads, runtime light probes and their measured costs: [Light probe updates](light-probe-updates.md).
- **Dynamic lights**: **[mobile]** keep them few; light dynamic objects with light probes and static ones with lightmaps.
- Render path details, Forward+ overrides and shader choice: [URP settings](../rendering-engine/urp-settings.md). Mixed lighting and lightmaps: [Lighting and lightmaps](lighting-lightmaps.md).
