# Gold and silver foil, metallic cards and glitter

Uses `p` (position in card heights, center 0) and `s` (view slope) from [card foil](card-foil.md).

**Real metal (Lit graph, mesh card)**: Metallic 1, Smoothness 0.75, Base Color from the **Metal Reflectance** node: gold (1.000 0.766 0.336), silver (0.972 0.960 0.915), copper (0.955 0.637 0.538). Metal shows its surroundings: without a reflection probe or a sky with bright and dark areas it stays black or flat. Then add the ramp below × 0.3 to Emission.

**Painted metal (UI, sprite, Unlit)**: light and dark bands that slide with the tilt make the metal, not the yellow color.
```hlsl
float3 Metal(float tone, float3 deep, float3 mid, float3 light) {
    float3 c = lerp(deep, mid, smoothstep(0, 0.55, tone));
    return lerp(c, light, smoothstep(0.55, 1, tone));
}
float tone = 0.5 + 0.5 * sin(6.28318 * (dot(p, float2(0.2, 0.35)) * _Bands + dot(s + n.xy, float2(0.45, 0.7))));
```
`n.xy` = tilt of an engraving or bevel, 0 on a flat face. `_Bands` 1 for a frame, 3 to 4 for a full foil face. For a brushed look add `0.08 * (Noise(p * float2(6, 300)) - 0.5)` to `tone`.

| Colors (sRGB) | deep | mid | light |
| --- | --- | --- | --- |
| Gold | 0.46 0.27 0.08 | 0.90 0.67 0.28 | 1.00 0.94 0.74 |
| Silver | 0.28 0.31 0.38 | 0.66 0.70 0.77 | 0.97 0.98 1.00 |
| Rose gold, copper | 0.38 0.16 0.12 | 0.85 0.50 0.40 | 1.00 0.86 0.78 |
| Dark steel | 0.08 0.09 0.12 | 0.30 0.33 0.38 | 0.80 0.85 0.92 |

Trap: a gold of one color is mustard yellow. Keep deep parts brown, not dark yellow, and let about a fifth of the area reach the light color.

**Glitter**: one flake per cell, each with its own lean; it flashes only at some tilts, so no time input is needed.
```hlsl
float3 Hash(float2 c) {
    float3 h = frac(c.xyx * float3(0.1031, 0.1030, 0.0973));
    h += dot(h, h.yxz + 33.33);
    return frac((h.xxy + h.yzz) * h.zyx);
}
float Glitter(float2 p, float2 s, float cells) {               // cells per card height
    float2 g = p * cells, id = floor(g), px = fwidth(g);
    float3 r = Hash(id);
    float d = length(g - id - 0.5 - (r.xy - 0.5) * 0.6);         // flake at a random place in its cell
    float lean = 0.5 + 0.5 * cos(6.28318 * (r.z + dot(s, 3 + 4 * r.xy)));
    return (1 - smoothstep(0.03, 0.18, d)) * pow(lean, 32)       // 32: about 9 % of the flakes are bright
         * saturate(1.6 - 4 * max(px.x, px.y));                  // gone when a cell is under 2.5 pixels
}
float g = Glitter(p, s, 45) + 0.6 * Glitter(p + 3.1, s, 80);
rgb += g * lerp(1, Rainbow(r_or_position), 0.5) * lerp(1, 0.15, subject) * _Glitter;
```
`Rainbow` input: `p.x * 2 + p.y`. `_Glitter`: 1 in UI, 1.5 to 2.5 in the scene with bloom. Fewer flakes: exponent 80 (6 %). More: exponent 8 (19 %). Finer dust: more cells, not larger dots.

Flakes on a lit mesh: `n = normalize(float3((r.xy * 2 - 1) * 0.35, 1))`, `h` = half vector of light and view in tangent space, replace `pow(lean, 32)` by `pow(saturate(dot(n, h)), 600)`. Texture route: Sub Graph Snow_Sparkles in the sample Production Ready Shaders (Weather).

Trap: random numbers from `_Time` or from screen position flicker; the seed is the cell on the card. Shift a slow shimmer in with `r.z + t * 0.1`.

More: [metals](metals.md), [look values](../shader-authoring/look-values.md), [noise](../shader-techniques/noise.md).
