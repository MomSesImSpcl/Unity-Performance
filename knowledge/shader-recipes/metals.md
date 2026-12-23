# Metal: gold, chrome, brushed and scratched steel

Unity 6.7. For armor, vehicles, coins, tools. Painted metal on cards and UI: [gold, foil](card-metal-glitter.md).

**In this order**
1. **Lit** graph or `UrpLit.shader` ([templates](../shader-authoring/templates.md)), opaque, **Metallic 1**.
2. Base Color from the node **Metal Reflectance** ([values](../shader-authoring/look-values.md)). No painted light in it.
3. Give it something to reflect: a Reflection Probe or an HDRI sky with a bright window or strip **and** a dark floor. Even gray surroundings turn every metal into gray plastic. Flat floors: renderer feature **Screen Space Reflection** plus the Volume override of the same name.
4. Vary **Smoothness** by ±0.15 with noise of 4 to 6 patches per object width; leave the color alone.
5. Bevel the edges in the model. Without a bevel there is no bright edge line.

| Finish | Base Color | Smoothness | Makes it recognizable |
| --- | --- | --- | --- |
| Polished gold, silver | node | 0.9 | grooves × 0.35 darker, Smoothness 0.6 there |
| Platinum | node (0.672 0.637 0.585) | 0.9 | darker and warmer than silver |
| Chrome | node Chromium | 0.95 | no noise, hard contrast in the surroundings |
| Brushed stainless steel | 0.56 0.57 0.58 | 0.65 | streaks and a stretched highlight, below |
| Cast, sandblasted aluminium | node | 0.45 | normal noise, 200 per width, strength 0.1 |
| Anodized aluminium | dye as metal, red 0.70 0.04 0.03 | 0.55 | normal noise, 300 per width, strength 0.12 |
| Titanium | node (0.542 0.497 0.449) | 0.6 | heat colors at welds: [iridescence](iridescence.md) |
| Copper with patina | node; patina 0.12 0.36 0.30, Metallic 0 | 0.8; patina 0.2 | patina in recesses, noise edge 0.5 to 0.6 |

**Brushed metal** (`uv` 1 = object width; noise from ShaderNoise.hlsl)

```hlsl
float Streaks(float2 uv, float lines)      // long along u, thin along v
{
    return 0.6 * ValueNoise(uv * float2(lines * 0.02, lines))
         + 0.4 * ValueNoise(uv * float2(lines * 0.06, lines * 2.3) + 7);
}
float s = Streaks(uv, 100) - 0.5;
baseColor *= 1 + 0.25 * s;  smoothness = 0.65 - 0.2 * s;
normalTS = normalize(float3(0, 0.15 * s, 1));
```

Streaks alone still give a round highlight. It must become a line **across** the brushing. HDRP: Lit graph, Material Type **Anisotropy**. URP has none: use [directional highlights](directional-highlights.md). Turned disc, knob: `uv = float2(angle * 0.3, radius)`, brushing direction = tangent of the circle; the highlight becomes a double wedge.

**Scratched armor steel**

```hlsl
float Scratches(float2 uv, float2 dir)     // dir = unit vector along the scratch
{
    float2 p = float2(dot(uv, dir), dot(uv, float2(-dir.y, dir.x)));
    float groups = smoothstep(0.45, 0.6, ValueNoise(p * float2(4, 9)));
    return smoothstep(0.8, 0.9, 1.1 * groups * ValueNoise(p * float2(5, 170)));
}
float cut = max(Scratches(uv, float2(0.8, 0.6)), Scratches(uv + 4, float2(0.95, -0.31)));
float grime = Fbm(uv * 6, 5, 0.5);
baseColor = lerp(float3(0.30, 0.31, 0.33) * lerp(0.55, 1.15, grime), 0.62, cut);
smoothness = lerp(lerp(0.42, 0.72, smoothstep(0.35, 0.6, grime)), 0.8, cut);
```

More wear on edges: multiply `groups` by a baked curvature mask. Paint, rust, flakes: [coated materials](coated-materials.md).

**What goes wrong**
- Black: nothing to reflect, or the probe is not baked.
- Yellow plastic instead of gold: Metallic below 1, or light painted into the color.
- Streaks flicker far away: thinner than a pixel; fade `s` or use a texture with mipmaps.

Sources: Shader Graph 17.7 `Metal-Reflectance-Node.md`; HDRP 17.7 `Material-Type.md`.
