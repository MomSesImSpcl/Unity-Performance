# Lighting models as artistic choices

Unity 6.7 / URP 17.7. N, L (surface to light), V (surface to camera), H = normalize(L + V), all unit length in one space. HLSL `Light.direction` is L; the Graph node **Main Light Direction** returns the opposite, so put Negate behind it.

| Model | Expression |
| --- | --- |
| Lambert | `saturate(dot(N, L))` |
| Half-Lambert | `dot(N, L) * 0.5 + 0.5`; squared for softer dolls and characters |
| Wrapped | `saturate((dot(N, L) + w) / (1 + w))`, w 0.3 to 0.5: leaves, wax, skin |
| Blinn-Phong | `pow(saturate(dot(N, H)), e) * step(0, dot(N, L))`, e 20 to 200 |
| Phong | `pow(saturate(dot(reflect(-L, N), V)), e) * step(0, dot(N, L))` |
| Toon | `smoothstep(threshold - feather, threshold + feather, dot(N, L))` |
| Hair strand | `pow(sqrt(saturate(1 - pow(dot(T, H), 2))), e)`, T = strand direction, e 50 to 100 |
| Velvet | `pow(1 - saturate(dot(N, V)), 3)` × sheen color |
| Backlight | `pow(saturate(dot(V, -normalize(L + N * 0.3))), 4) * exp(-4 * thickness) * scatterColor` |
| PBR | the pipeline's Lit target; do not rebuild GGX by hand |

**Two signs that are easy to get wrong**: a specular term without the `dot(N, L)` gate shines on the unlit side when the light is behind the object. Backlight must **fall** with thickness: in Unity's thickness maps white is thick, so ears and leaf edges are dark in the map and must glow.

**Toon**: use the raw dot product, **no Saturate before Smoothstep**. Threshold 0 lights half of a sphere, 0.5 only a quarter; start 0 to 0.1, feather 0.01 to 0.03 (never 0). Shadow color: albedo × (0.45, 0.45, 0.65), not black. Hard highlight: `smoothstep(0.45, 0.55, specular)`.

```hlsl
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
#pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
#pragma multi_compile_fragment _ _SHADOWS_SOFT
#pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

float3 ToonLight(float3 albedo, float3 posWS, float3 N, float4 positionCS)
{
    InputData inputData = (InputData)0;        // this name and these fields are read by the loop macro
    inputData.positionWS = posWS;
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(positionCS);
    Light m = GetMainLight(TransformWorldToShadowCoord(posWS, false), true, false);
    float lit = smoothstep(-0.02, 0.02, dot(N, m.direction)) * m.shadowAttenuation;
    float3 col = albedo * (lerp(_ShadowTint.rgb, 1, lit) * m.color + SampleSH(N) * 0.3);
    LIGHT_LOOP_BEGIN(GetAdditionalLightsCount())
        Light a = GetAdditionalLight(lightIndex, posWS, half4(1, 1, 1, 1), true);
        col += albedo * a.color * a.distanceAttenuation * a.shadowAttenuation * step(0, dot(N, a.direction));
    LIGHT_LOOP_END
    return col;
}
```

Without `_CLUSTER_LIGHT_LOOP` extra lights are missing in Forward+; without the first line no shadow is received, without `_ADDITIONAL_LIGHT_SHADOWS` none of the extra lights. A second Directional Light is skipped in Forward+: [add it before the loop](../shader-authoring/custom-lighting.md). Before 6.7 the calls have fewer arguments. Complete file with shadow and depth passes: [templates](../shader-authoring/templates.md).

**Graph**: Normal Vector World · Negate(Main Light Direction) → Smoothstep → Lerp(shadow, lit) into an Unlit target has no shadows and no other lights. For those start from the Custom Lighting sample. [Custom lighting](../shader-authoring/custom-lighting.md).

[Rim and matcap](fresnel-matcap.md), [materials](../shader-authoring/materials.md).

Sources: URP 17.7 `RealtimeLights.hlsl`, `Shadows.hlsl`, `Lit.shader`; HDRP `Material-Type.md` (thickness).
