# Color formulas for effects

Unity 6.7 / URP 17.7. Colors in URP shaders are linear, also after post. `Luminance`, `LinearToSRGB`, `SRGBToLinear` come from core `Color.hlsl`, which the [template](renderer-volume.md) includes.

| Wish | Formula |
| --- | --- |
| Brighter by stops | `c * exp2(stops)` |
| Gray, less color | `lerp(Luminance(c).xxx, c, saturation)`; 0 gray, 1 same, 1.3 stronger |
| Contrast, any brightness | `0.18 * pow(max(c, 0) / 0.18, contrast)`; 1.2 clear, 1.5 strong |
| Tint only shadows | `lerp(c * tint, c, smoothstep(0, 0.4, Luminance(c)))` |
| Duotone | `lerp(dark, bright, LinearToSRGB(saturate(Luminance(c))))` |
| Color ramp (heat, night) | sample a 256 × 1 texture at the sRGB brightness; Wrap Clamp, no compression |
| Few levels | see below |
| Negative | `SRGBToLinear(1 - LinearToSRGB(saturate(c)))`; in linear, middle gray turns nearly white |
| Glow of a mask | `c + glowColor * mask`, color above 1, Before post |
| Darken like glass | `c * tint` |

**Round and compare in sRGB.** Four levels in linear light turn everything below sRGB 113 black, nearly half of what the eye sees. Always [after post](../post-processing-recipes/screen-styles.md), or tone mapping and bloom change the palette again:

```hlsl
float3 d = LinearToSRGB(saturate(c));
d = floor(d * (n - 1) + 0.5) / (n - 1);      // n = 4 to 6
return SRGBToLinear(d);
```

**Dither** (more apparent levels, no bands): add a pattern before rounding: `d + (pattern - 0.5) / (n - 1)`.
- `InterleavedGradientNoise(uv * _ScreenSize.xy, 0)`: fine, hardly visible.
- 4 × 4 Bayer table: the old console look: [retro](../shader-recipes/retro.md).
- Pattern per virtual pixel, not per screen pixel: `floor(uv * virtualSize)`.

**Contrast around 0.5 is wrong in linear light**: 1.5 times contrast makes everything below sRGB 113 black. The pivot is 0.18.

**Safe math**: `max(c, 0)` before `pow` and `log`; one invalid value (NaN) becomes a growing black square through bloom. `normalize(v + 1e-5)`. Exponents of fog between -60 and 60.

**Nice colors by hand**: pick them as sRGB hex, convert with `SRGBToLinear`; darker shade = slightly toward blue or violet, lighter shade = toward yellow; not only black and white added.

Noise and patterns: [procedural math](../shaders/hlsl-procedural-math.md). Built-in tools before formulas: [color tools](builtin-color-tools.md).
