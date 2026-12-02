## Cameras, culling, lights and shadows

GPU-side levers: [GPU load](gpu-load.md). Batching: [DrawCalls and batching](drawcalls-batching.md).

- **Every enabled camera costs culling and rendering CPU**, even when it draws nothing (**[mobile]** up to ~1 ms each). Keep only the cameras you need: for a weapon or overlay view use a URP Render Objects renderer feature or an HDRP Custom Pass Volume instead of camera stacking.
- **Fullscreen UI**: when a pause or start screen covers the scene, disable the 3D scene camera and any hidden Canvases behind it (and consider a lower `Application.targetFrameRate`).
- **Per-layer cull distances**: `Camera.layerCullDistances` (32 entries, one per layer; 0 = use the far clip plane) culls small objects sooner. With very large object counts, split the world into sectors and disable sectors outside the frustum.
- **Render path**: URP Forward is the mobile default (max 9 realtime lights per object); Forward+ culls lights spatially for many lights; Deferred suits many dynamic lights but has no MSAA and renders overlay cameras with Forward. Built-in Forward draws each light in a separate pass per object, so keep realtime lights few.
- **Shadows**: turn off Cast Shadows per renderer and per light wherever possible (fewer draw calls); fake ground shadows with a blurred quad or a blob-shadow shader. A shadowed point light renders 6 shadow-map passes against 1 for a spot light: prefer spot lights, or a cubemap cookie on an unshadowed point light. **[PC]**/**[console]** HDRP High quality defaults to a 4K shadow map: lower the resolution and measure.
- **Reflection probes**: Type Baked where possible; with low-resolution, compressed cubemaps and a culling mask. Realtime in URP: avoid Every Frame, use Time Slicing or Via Scripting. Realtime in HDRP: On Demand, and reduce Realtime Reflection quality in Frame Settings.
- **Light Layers / culling masks**: in scenes with many lights, confine each light to the layers it must affect.
- **Dynamic lights**: **[mobile]** keep them few; light dynamic objects with light probes and static ones with lightmaps.
