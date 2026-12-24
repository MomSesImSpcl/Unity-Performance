# Plastic, rubber, ceramic, wax and jade

Unity 6.7 / URP 17.7. Lit graph or `UrpLit.shader` ([templates](../shader-authoring/templates.md)), opaque, **Metallic 0**. These materials differ in the width of the highlight, the fine surface relief and in how much light passes through.

| Material | Base Color | Smoothness | Relief and extras |
| --- | --- | --- | --- |
| Glossy plastic | strong hue, no channel above 0.8 | 0.85, noise ±0.05 | waves of 3 per width, normal strength 0.02 |
| Molded plastic (housing, toy) | same | 0.5 | grain 150 per width, strength 0.1; mold seam, rounded edges |
| Rubber | 0.025 gray, never 0 | 0.35 | grain 100 per width, strength 0.1; dust: 0.08 gray, Smoothness 0.15 on top faces |
| Porcelain | 0.85 0.84 0.80 | 0.95 | soft light below at 0.3, scatter 0.5 0.45 0.4 |
| Glazed ceramic | glaze code below | 0.93 | glaze gathers in grooves; unglazed foot 0.55 0.35 0.22, Smoothness 0.2 |
| Wax, soap | 0.75 0.58 0.36 | 0.45 | soft light, scatter 0.9 0.35 0.10 |
| Jade | clouds between 0.06 0.25 0.12 and 0.35 0.55 0.38, 4 per width | 0.85 | soft light, scatter 0.08 0.35 0.15 |

Leave the reflectance at the default of 0.04. In a Specular Workflow the node **Dielectric Specular** gives it.

**Glaze** (`groove` 1 in recesses, from the height or the inverted AO map)

```hlsl
float pool = smoothstep(0, 0.6, groove);
baseColor = lerp(float3(0.45, 0.60, 0.52), float3(0.12, 0.30, 0.27), pool);     // thin, thick
float3 v = Voronoi(uv * 10, 1);
baseColor *= lerp(0.75, 1, smoothstep(0, 0.02, v.y - v.x));                      // fine cracks in the glaze
```

**Soft light through wax, jade, porcelain.** HDRP: Lit, Material Type **Subsurface Scattering** with a Diffusion Profile, or **Translucent** for thin parts. URP: Custom Function in the Lit graph, result × light color → Emission ([wrapper with GetMainLight](directional-highlights.md)).

```hlsl
float3 SoftLight(float3 N, float3 V, float3 L, float3 scatter, float thickness)   // thickness 0 thin, 1 thick
{
    float nl = dot(N, L);
    float wrap = saturate((nl + 0.5) / 1.5) - saturate(nl);          // the part Lambert leaves dark
    float back = pow(saturate(dot(V, -normalize(L + N * 0.3))), 4) * exp(-4 * thickness);
    return scatter * (0.7 * wrap + back + 0.1);
}
```

The scatter color is redder or more saturated than the base color; with the same color the object only looks brighter. Backlight **falls** with thickness: candle rims and ear edges glow, the core stays dark. Multiply it by `lerp(0.6, 1, shadow)`, not by the full shadow, because the far side always lies in the object's own shadow. A burning candle: add `scatter * exp(-8 * distance to the flame in meters / height)`.

**In this order**: highlight width against a bright window in the reflection → relief → color → soft light.

**What goes wrong**
- Chalky plastic: no reflection source, or a roughness map used as Smoothness.
- Everything looks like the same plastic: one Smoothness value for the whole object and no relief.
- Rubber looks like metal: base color 0 or Smoothness above 0.6.
- Wax glows in the dark: soft light not multiplied by the light color.

[Lighting models](../shader-techniques/lighting-models.md), [clear lacquer](coated-materials.md).

Sources: Shader Graph 17.7 `Dielectric-Specular-Node.md`; HDRP 17.7 `Material-Type.md`.
