# Skin and eyes

Unity 6.7 / URP 17.7. Hair, beard, fur: [hair and fur](hair-fur.md). Drawn faces: [toon](toon.md).

**Start**: HDRP: Create > Shader Graph > From Template > **Skin**, **Eye**; finished eyes with mesh in the sample Material Samples (scene Eye; the graph fits only that mesh, because it finds the iris by position). URP has no skin or eye target: Lit graph with the two functions below.

**Skin**, in this order
1. Base Color without painted light: (0.55 0.30 0.21) light, (0.16 0.07 0.04) dark. More red on cheeks, nose, ears; gray-blue on the beard area. One even tone looks like a doll.
2. Smoothness 0.4 cheeks, 0.55 forehead, nose, 0.65 lips. Pores: normal detail, about 90 per face width, strength 0.1.
3. Soft light: at the shadow edge the light turns red. That line makes skin.
4. Light through the ears, from a thickness map (white = thick).

```hlsl
float3 SkinGlow(float3 N, float3 V, float3 L, float3 albedo, float thickness)     // × light color → Emission
{
    float3 w = float3(0.45, 0.18, 0.08);                                          // red travels farthest
    float nl = dot(N, L);
    float3 wrap = saturate((nl + w) / (1 + w)) - saturate(nl);                    // what Lambert leaves dark
    float back = pow(saturate(dot(V, -normalize(L + N * 0.3))), 4) * exp(-4 * thickness);
    return albedo * wrap + float3(0.9, 0.2, 0.08) * back;
}
```

Wrapper with the main light: [directional highlights](directional-highlights.md). Multiply by `lerp(0.6, 1, shadow)`: the far side lies in its own shadow. HDRP instead: Material Type **Subsurface Scattering**, Diffusion Profile, **Transmission**.

**Eye**: opaque Lit with **Clear Coat** (Coat Mask 1, Coat Smoothness 0.98), Smoothness 0.5, this color as Base Color

```hlsl
// e: offset from the iris center in iris radii, right and up of the gaze; v, l: view, light in these axes, z = gaze
float3 Eye(float2 e, float3 v, float3 l, float pupil, float3 inner, float3 outer)
{
    float r = length(e);
    float3 rd = refract(-v, normalize(float3(e * 0.38, 1)), 1 / 1.376);
    float2 i = e + rd.xy / max(-rd.z, 0.3) * 0.38 * saturate(1 - r * r);          // iris lies below the cornea
    float ri = length(i), t = saturate((ri - pupil) / (1 - pupil));
    float2 d = i / max(ri, 1e-3);
    float fiber = Fbm(d * 6 + float2(1.2, -1.2) * t, 4, 0.5), fine = ValueNoise(d * 22 + 1.5 * t);
    float3 iris = lerp(inner, outer, smoothstep(0.1, 0.6, t + 0.7 * (fiber - 0.5)));
    iris *= lerp(0.45, 1.5, saturate(0.7 * fine + 0.5 * fiber - 0.1));
    iris *= 1 - 0.75 * smoothstep(0.8, 1, ri);                                    // dark outer ring
    iris *= 1 + 1.6 * t * saturate(dot(d, -normalize(l.xy + 1e-4)));              // bright opposite the light
    iris *= smoothstep(pupil - 0.03, pupil + 0.05, ri);
    float3 white = float3(0.78, 0.74, 0.70) * lerp(float3(0.95, 0.75, 0.70), 1, smoothstep(2.4, 1.2, r));
    return lerp(iris, white, smoothstep(0.93, 1.08, r));                          // soft border
}
```

Start: iris radius 0.42 of the eyeball radius, pupil 0.36 (sun 0.25, dark room 0.6, change in 0.4 s), blue-green (0.05 0.16 0.20) outside, amber (0.35 0.22 0.07) inside. The eye lives from **one** sharp highlight above the pupil and a shadow of the upper lid (AO × 0.5 on the top quarter).

**What goes wrong**: face glows in the dark (light color missing); dead eyes (no reflection probe, no highlight).

[Lighting models](../shader-techniques/lighting-models.md), noise: [templates](../shader-authoring/templates.md).

Sources: HDRP 17.7 `eyes.md`, `Material-Type.md`, graph templates.
