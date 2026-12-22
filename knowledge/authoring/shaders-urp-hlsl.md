## Hand-written URP HLSL and porting Built-In shaders

Open when: writing a URP shader in HLSL, or porting a Built-In shader to URP.

Graphs: [Shader Graph basics](shaders-shader-graph.md). Costs: [GPU load](../rendering-engine/gpu-load.md), [DrawCalls and batching](../rendering-engine/drawcalls-batching.md) (SRP Batcher).

**Hand-written URP HLSL** (urp p94–104)
- `Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }`; code in `HLSLPROGRAM`/`ENDHLSL`, not CGPROGRAM.
- `#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"`; add `Lighting.hlsl` for `GetMainLight()`, `LightingLambert`.
- Material values in `CBUFFER_START(UnityPerMaterial)`…`CBUFFER_END` (with `float4 _BaseMap_ST` for `TRANSFORM_TEX`); textures outside: `TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);`. Every pass needs the same CBUFFER, or the shader leaves the SRP Batcher; its Inspector says whether it is compatible.
- `TransformObjectToHClip`, `SAMPLE_TEXTURE2D(tex, sampler, uv)`, `GetVertexPositionInputs`, `GetVertexNormalInputs`.
- Receive shadows: `#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN`, `GetShadowCoord`, `MainLightRealtimeShadow`. Cast shadows or appear in depth/SSAO: add `ShadowCaster` and `DepthOnly`/`DepthNormals` passes.
- Create > Shader > Unlit Shader is a Built-In template: not URP, not SRP Batcher compatible.
- **Light Falloff Mode** (Unity 6.7+, Project Settings > Graphics > Pipeline Specific Settings > URP > Lighting; project-wide, builds only the chosen mode's variants): passes that evaluate additional lights need `#pragma multi_compile _ _LIGHT_FALLOFF_QUADRATIC`, or they always use inverse-square falloff.
- **Surface Cache GI**: lighting passes need `#pragma multi_compile_fragment _ _SCREEN_SPACE_IRRADIANCE` and `GIParams.positionSS`, or they get no indirect light: [Surface Cache GI](../lighting/surface-cache-gi.md).

**Converting Built-In**
1. Window > Rendering > Render Pipeline Converter: Initialize Converters (pick items) or Initialize And Convert. Converts built-in materials only.
2. Custom shaders: port by hand or rebuild in Shader Graph. `UnityCG.cginc` → Core.hlsl, `UnityObjectToClipPos` → `TransformObjectToHClip`, `tex2D` → `SAMPLE_TEXTURE2D`, `_WorldSpaceLightPos0` → `GetMainLight().direction`, surface shader → Lit graph.
3. Magenta: no SubShader runs in URP (missing tag or Built-In-only code).

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/light-falloff-mode, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/surface-cache-gi/custom-shader
