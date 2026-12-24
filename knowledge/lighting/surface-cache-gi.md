## Surface Cache GI (URP)

Choosing a GI system: [GI systems and lightmap formats](gi-systems-lightmap-formats.md). Static batching: [DrawCalls and batching](../rendering-engine/drawcalls-batching.md).

- **What it does**: runtime indirect diffuse light, no bake: rays traced each frame from patches on visible surfaces in a camera-following volume, accumulated over frames, so light takes several frames to settle. It replaces baked GI: while active, Unity stops applying lightmap and APV indirect light to opaque surfaces.
- **When**: only when indirect light must follow moving lights or geometry and the per-frame GPU cost and extra video memory fit the target. Static scenes stay cheaper with baked GI.
- **Requirements**: compute shaders (not on Web); **Static Batching** off for the whole project (the default in new 6.7 projects; upgraded projects keep theirs), because it reads the original mesh data; Graphics > Mesh Settings > **Default Mesh Buffer Target** Raw; the Surface Cache Global Illumination renderer feature; its Volume override. Static batching off can raise draw calls on its own: measure both.
- **Costs, tuning and runtime changes** (measured GPU, memory and CPU cost, the two cost halves, Unity tuning order, State, toggling the renderer feature): [Surface Cache GI costs and tuning](surface-cache-gi-tuning.md).
- **Limits**: no specular, no transparents (ambient probe only), alpha clipping counts as opaque (foliage blocks light), skinned meshes receive but don't bounce, `_Time`-driven shader or skybox changes go unseen; Reflection Probes don't capture it.
- **Custom URP shaders**: every lighting pass (UniversalForward, UniversalGBuffer) needs `#pragma multi_compile_fragment _ _SCREEN_SPACE_IRRADIANCE` and `GIParams.positionSS` set before `InitializeBakedGI`; not in ShadowCaster. Lit Shader Graphs already do this; older shaders compile but get no indirect light. URP strips these variants when no build URP asset has an active Surface Cache feature.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/lightmapping/surface-cache-gi-introduction, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/surface-cache-gi/custom-shader
