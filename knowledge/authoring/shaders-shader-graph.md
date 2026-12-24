## Shader Graph basics

Open when: creating or editing a Shader Graph. Hand-written URP HLSL and porting Built-In shaders: [URP HLSL](shaders-urp-hlsl.md).

Costs: [GPU load](../rendering-engine/gpu-load.md) (variants, graph tips), [URP settings](../rendering-engine/urp-settings.md) (shader choice), [DrawCalls and batching](../rendering-engine/drawcalls-batching.md) (SRP Batcher). Effects: [Shader recipes](shaders-recipes.md), [URP features](shaders-urp-features.md).

**Graph types** (Create > Shader Graph > URP > …)
- **Lit**: PBR, lights and shadows. **Unlit**: no lighting; cost is then the graph's own nodes (halos, holograms, FX).
- **Sprite Lit / Sprite Unlit**: 2D Renderer sprites; Sprite Lit reacts to 2D lights.
- **Fullscreen**: post-style pass; **Decal**: for Decal Projectors.
- Graph Inspector > Graph Settings: Material type, Surface Type (Transparent adds Alpha), Render Face, Alpha Clipping, shadow casting. Change the type there instead of rebuilding.
- **Depth and stencil overrides** (URP Lit and Unlit graphs, Unity 6.7+): Graph Settings > Override Depth, Override Stencil, Override Passes; Unlit with Write Color off is a depth/stencil-only shader. Stencil settings are render state, so objects with different settings batch less. Use Ref and masks 0-15 (URP reserves the rest; 0-3 with LOD Cross Fade Dithering Type 2x2 Stencil). Deferred and Deferred+ override the stencil of opaque materials: use Forward or Forward+.

**Building blocks**
- **Properties**: exposed ones show on the material; defaults in Node Settings. C# sets them by Reference name (`_BaseColor`) via `Shader.PropertyToID`. Graphs are SRP Batcher compatible.
- **Sub Graph** (Create > Shader Graph > Sub Graph): reusable node group (depth fade, UV panner); edit once, every graph updates.
- **Custom Function**: HLSL file or string; name the function `Name_float` / `Name_half`; give the editor preview fallback values under `#ifdef SHADERGRAPH_PREVIEW` (shadersvfx p38).
- **Keywords**: under a Shader Feature or Multi Compile definition each Boolean keyword doubles variants (Enum: one per entry); Dynamic Branch adds none. Shader Feature keeps only variants materials use; Multi Compile keeps all (needed when toggled at runtime). The Branch node computes both inputs, so it skips no work: prefer a float plus Lerp unless a keyword or a Custom Function `if` skips real work ([graph costs](../shaders/shader-graph-performance.md)). Check counts per [GPU load](../rendering-engine/gpu-load.md).
- **Examples**: Package Manager > Shader Graph > Samples (e.g. Feature Examples, Production Ready Shaders) shows nodes in use.
