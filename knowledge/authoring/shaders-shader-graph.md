## Shader Graph and URP shader basics

Open when: creating or editing a Shader Graph, writing a URP shader in HLSL, or porting a Built-In shader to URP.

Costs: [GPU load](../rendering-engine/gpu-load.md) (variants, graph tips), [URP settings](../rendering-engine/urp-settings.md) (shader choice), [DrawCalls and batching](../rendering-engine/drawcalls-batching.md) (SRP Batcher). Effects: [Shader recipes](shaders-recipes.md), [URP features](shaders-urp-features.md).

**Graph types** (Create > Shader Graph > URP > …)
- **Lit**: PBR, lights and shadows. **Unlit**: no lighting, cheapest (halos, holograms, FX).
- **Sprite Lit / Sprite Unlit**: 2D Renderer sprites; Sprite Lit reacts to 2D lights.
- **Fullscreen**: post-style pass; **Decal**: for Decal Projectors.
- Graph Inspector > Graph Settings: Material type, Surface Type (Transparent adds Alpha), Render Face, Alpha Clipping, shadow casting. Change the type there instead of rebuilding.

**Building blocks**
- **Properties**: exposed ones show on the material; defaults in Node Settings. C# sets them by Reference name (`_BaseColor`) via `Shader.PropertyToID`. Graphs are SRP Batcher compatible.
- **Sub Graph** (Create > Shader Graph > Sub Graph): reusable node group (depth fade, UV panner); edit once, every graph updates.
- **Custom Function**: HLSL file or string; name the function `Name_float` / `Name_half`; give the editor preview fallback values under `#ifdef SHADERGRAPH_PREVIEW` (shadersvfx p38).
- **Keywords**: each Boolean keyword doubles variants (Enum: one per entry). Shader Feature keeps only variants materials use; Multi Compile keeps all (needed when toggled at runtime). Prefer a float plus Lerp unless the branch skips real work. Check counts per [GPU load](../rendering-engine/gpu-load.md).
- **Examples**: Package Manager > Shader Graph > Samples (e.g. Feature Examples, Production Ready Shaders) shows nodes in use.

**Hand-written URP HLSL** (urp p94–104)
- `Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }`; code in `HLSLPROGRAM`/`ENDHLSL`, not CGPROGRAM.
- `#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"`; add `Lighting.hlsl` for `GetMainLight()`, `LightingLambert`.
- Material values in `CBUFFER_START(UnityPerMaterial)`…`CBUFFER_END` (with `float4 _BaseMap_ST` for `TRANSFORM_TEX`); textures outside: `TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);`. Every pass needs the same CBUFFER, or the shader leaves the SRP Batcher; its Inspector says whether it is compatible.
- `TransformObjectToHClip`, `SAMPLE_TEXTURE2D(tex, sampler, uv)`, `GetVertexPositionInputs`, `GetVertexNormalInputs`.
- Receive shadows: `#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN`, `GetShadowCoord`, `MainLightRealtimeShadow`. Cast shadows or appear in depth/SSAO: add `ShadowCaster` and `DepthOnly`/`DepthNormals` passes.
- Create > Shader > Unlit Shader is a Built-In template: not URP, not SRP Batcher compatible.

**Converting Built-In**
1. Window > Rendering > Render Pipeline Converter: Initialize Converters (pick items) or Initialize And Convert. Converts built-in materials only.
2. Custom shaders: port by hand or rebuild in Shader Graph. `UnityCG.cginc` → Core.hlsl, `UnityObjectToClipPos` → `TransformObjectToHClip`, `tex2D` → `SAMPLE_TEXTURE2D`, `_WorldSpaceLightPos0` → `GetMainLight().direction`, surface shader → Lit graph.
3. Magenta: no SubShader runs in URP (missing tag or Built-In-only code).
