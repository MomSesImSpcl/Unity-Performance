# What a complete URP shader needs

Unity 6.7 / URP 17.7. Open when writing or repairing a handwritten URP shader. One color pass compiles and looks right in an empty scene, then the object vanishes or loses its shadow in a real project. Copy `UrpUnlit.shader` or, for a surface that moves, is cut out or lit, `UrpLit.shader` from the [templates](templates.md); this topic explains their passes.

| `LightMode` | What you see without it |
| --- | --- |
| `SRPDefaultUnlit` (unlit) or `UniversalForwardOnly` (lit) | no color. With both in one shader the object is drawn twice |
| `DepthOnly` | **invisible object**, no error, with Depth Priming Mode Forced, or Auto outside mobile (Forward, Forward+, MSAA off): opaque color is then drawn with `ZTest Equal` against the prepass |
| `DepthNormalsOnly` | missing in the depth and normals textures as soon as a feature needs normals, as SSAO does by default: no soft particles, water depth, fog or outline reacts to the object. With depth priming also invisible |
| `ShadowCaster` | casts no shadow |
| `MotionVectors` | a moving object smears with TAA or motion blur |

**Shape and alpha come only from the mesh**: use URP's own files, one pass each, in this form:

```shaderlab
Pass
{
    Tags { "LightMode" = "DepthOnly" }
    ColorMask R
    HLSLPROGRAM
    #pragma vertex DepthOnlyVertex
    #pragma fragment DepthOnlyFragment
    #pragma multi_compile_instancing
    #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
    ENDHLSL
}
```

| Pass | File in `Shaders/` | Functions | Extra lines |
| --- | --- | --- | --- |
| `DepthNormalsOnly` | `UnlitDepthNormalsPass.hlsl` | `DepthNormalsVertex`, `DepthNormalsFragment` | `#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT`, `#include_with_pragmas` of `ShaderLibrary/RenderingLayers.hlsl`; no `ColorMask` |
| `ShadowCaster` | `ShadowCasterPass.hlsl` | `ShadowPassVertex`, `ShadowPassFragment` | `#pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW`; `ColorMask 0` |
| `MotionVectors` | none | none | `UsePass "Hidden/Universal Render Pipeline/ObjectMotionVectorFallback/MOTIONVECTORS"` |

**The shader moves vertices or uses `clip()`**: URP's files do not know that, so shadow and depth keep the old shape. Write one vertex and one clip function in the SubShader's `HLSLINCLUDE` and call them in every pass, as `UrpLit.shader` does. Previous-frame motion: [passes](passes.md).

**SRP Batcher**: put `CBUFFER_START(UnityPerMaterial)` with every property that is not a texture into that same `HLSLINCLUDE`, so all passes share one layout. Textures and samplers stay outside. The shader's Inspector shows whether it is compatible.

**Fog** in the color pass, with the `SV_POSITION` value and no interpolator:

```hlsl
#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
color = BlendDistanceFog(color, input.positionCS); // last step
```

**GPU Resident Drawer and Entities Graphics** also need `#include_with_pragmas` of `ShaderLibrary/DOTS.hlsl` in each pass; without it the object is drawn the ordinary way.

Transparent shaders (queue above 2500) take no part in depth priming and need none of the depth passes: [transparency](../shader-techniques/transparency.md).

Sources: Manual `urp/writing-shaders-urp-depth-only`, `urp/features/motion-vectors-custom-shader`; URP `Shaders/Unlit.shader`. Depth priming and the fix were rendered in 6000.7.1f1.
