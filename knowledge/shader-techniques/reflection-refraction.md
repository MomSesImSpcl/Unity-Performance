# Reflection, refraction and absorption

Unity 6.7 / URP 17.7. Open for glass, water, ice, gems, lenses, heat haze. V points from the surface to the camera; every reflect and refract call needs the **negated** V.

**Reflection**: `R = reflect(-V, N)`. HLSL, with probes in Forward and Forward+: `GlossyEnvironmentReflection(R, posWS, roughness, 1, screenUV, true)` (keywords `_REFLECTION_PROBE_BLENDING`, `_REFLECTION_PROBE_BOX_PROJECTION`, `_REFLECTION_PROBE_ATLAS`, `_CLUSTER_LIGHT_LOOP`). Graph: View Direction → **Negate** → Reflection.In, then sub graph **SampleReflectionProbes** (sample Common; reflectVector, positionWS, smoothness) or Sample Cubemap. The Reflection Probe node is deprecated: in Forward+ and Deferred+ it returns only the sky.

**Refraction direction**: `refract(-V, N, 1 / 1.5)` when entering glass, 1.33 water, 1.31 ice, 2.42 diamond. HLSL returns 0 on total reflection. Graph **Refract**: Incident = Negate(View Direction), IOR Source 1, IOR Medium 1.5; on total reflection in mode Safe the output **Intensity** is 0, so test that and not the vector.

**Screen refraction**, the usual glass and water in URP. Transparent queue, Opaque Texture and Depth Texture enabled in the URP asset:

```hlsl
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

float3 Refracted(float4 positionCS, float3 posWS, float3 N, float strength)
{
    float2 uv = GetNormalizedScreenSpaceUV(positionCS);
    float eye = LinearEyeDepth(posWS, UNITY_MATRIX_V);
    float2 offset = TransformWorldToViewNormal(N).xy * strength / eye;   // same bend at any distance
    offset.x *= _ScreenParams.y / _ScreenParams.x;
    float behind = LinearEyeDepth(SampleSceneDepth(uv + offset), _ZBufferParams);
    if (behind < eye) offset = 0;                                        // would show something in front
    return SampleSceneColor(uv + offset);
}
```

Start: strength 0.1 to 0.3 for a pane with a normal map, 0.5 for a solid ball seen from 5 m. Plus makes the background smaller (bubble), minus enlarges it (lens). Orthographic camera: [depth](depth.md).

**Putting it together** (unlit transparent, alpha 1, because the background is already in the color):
`color = lerp(refracted * absorption, reflection, fresnel) + specular`, fresnel with F0 0.04. In a Lit graph put the refracted color into **Emission** with Base Color black; Base Color would light it a second time. [Fresnel](fresnel-matcap.md).

**Absorption**: `exp(-density.rgb * distance)`, density per meter. Water start (0.6, 0.12, 0.08), distance = scene depth minus surface depth. Solid ball: `dot(N, V) * diameter`. A 5 mm pane needs about 60 per meter to lose a quarter of the light.

**Variations**: frosted = average of 8 to 16 samples on a small disc, or a blurred copy; lower alpha does not blur. Dispersion = three samples with strength × 0.95, 1, 1.05. Ice and gems = add a second, parallax-shifted inner layer. [Parallax](parallax.md).

**What goes wrong**
- Gray or black: Opaque Texture off, or opaque queue.
- Other glass and particles missing: drawn after the copy.
- Sprites: no opaque texture in the 2D Renderer, use `_CameraSortingLayerTexture`. [Screen mapping](screen-mapping.md).
- HDRP: use the Refraction Model of its Lit target.

[Glass](../shader-recipes/glass.md), [gems, ice](../shader-recipes/gems-ice.md), [water](../shader-recipes/water.md).

Sources: Shader Graph 17.7 `RefractNode.cs`, `ReflectionNode.cs`, `Reflection-Probe-Node.md`; URP `GlobalIllumination.hlsl`.
