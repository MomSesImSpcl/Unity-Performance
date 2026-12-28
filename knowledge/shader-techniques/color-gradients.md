# Color transforms, ramps and palettes

Unity 6.7, linear color space. Open for color ramps, rainbow palettes, hue shift, recoloring, indexed sprites, glow colors.

```hlsl
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"   // Luminance, RgbToHsv
// rainbow without a texture; t repeats every 1
float3 rainbow = 0.5 + 0.5 * cos(TWO_PI * (t + float3(0, 0.33, 0.67)));
// ramp texture, wrap Clamp: half a texel away from both ends
float u = (saturate(t) * (_RampTex_TexelSize.z - 1) + 0.5) * _RampTex_TexelSize.x;
float3 ramp = SAMPLE_TEXTURE2D(_RampTex, sampler_RampTex, float2(u, 0.5)).rgb;
// adjustments
float3 c = color * exp2(_Stops);                                      // exposure: +1 = twice as bright
c = lerp(Luminance(c).xxx, c, _Saturation);                           // 0 gray, 1 unchanged, 1.3 vivid
c = max(0, (c - 0.2176) * _Contrast + 0.2176);                        // turns around middle gray
float3 hsv = RgbToHsv(saturate(c)); hsv.x = frac(hsv.x + _HueShift);  // 0.5 = opposite color
c = HsvToRgb(hsv);
```

**Hue shift of HDR colors**: `RgbToHsv` needs `saturate` and cuts off everything above 1. A turn around the gray axis does not: `float s, k; sincos(_HueShift * TWO_PI, s, k); c = max(0, c * k + cross(0.57735, c) * s + dot(c, 1.0 / 3) * (1 - k));`. Gray stays gray, but the brightness changes with strong colors: pure blue turned to green looks about ten times as bright, and half way between two primaries the largest channel falls to two thirds, which can take a glow below the threshold of Bloom.

**Fire ramp**: `float3 fire = saturate(float3(t * 3, t * 3 - 1, t * 3 - 2)) * lerp(1, 4, t);` runs from black over red and orange to white. In general go from dark and saturated to bright and pale, and change the hue on the way: shadows towards blue or violet, light towards yellow. A ramp that only changes brightness looks like plastic.

**Keep the hue of a glow**: a color of (4, 0.2, 0.1) turns into orange or white under tone mapping. Raise the intensity only in the core and keep the falloff at 1 to 2. A color glows when its brightest part exceeds the **Threshold** of the Bloom override (default 0.9) and Bloom **Intensity** is above 0 (default 0). Color property: `[HDR]`, Graph Mode HDR. [Look values](../shader-authoring/look-values.md).

**Recolor one color** (team color, skin): distance to the source color, soft tolerance, keep the shading:
`k = 1 - smoothstep(_Range, _Range + _Softness, distance(tex.rgb, _From.rgb)); c = lerp(tex.rgb, _To.rgb * Luminance(tex.rgb) / Luminance(_From.rgb), k);` A painted mask is safer than a color distance on compressed textures.

**Layer blending**, base a, layer b, both 0 to 1: Multiply `a * b` darkens; Add `a + b` light; Screen `1 - (1 - a) * (1 - b)` lightens without clipping; Overlay `a < 0.5 ? 2 * a * b : 1 - 2 * (1 - a) * (1 - b)` raises contrast. Values above 1 break Screen and Overlay.

**Indexed sprite**: texture stores the index as `i / (N - 1)`, sRGB off, Filter Point, no compression, no mip maps.
`index = round(r * (N - 1)); palette = SAMPLE_TEXTURE2D(_Palette, sampler_PointClamp, float2((index + 0.5) / N, 0.5));` Swap the palette texture or row for variants; shift the index over time for retro water and fire.

**Graph nodes**: Sample Gradient, Hue (Range Degrees or Normalized), Saturation, Contrast, Replace Color, Channel Mixer, Colorspace Conversion (RGB, Linear, HSV), Blackbody (Kelvin: 1500 ember, 3000 lamp, 6500 white, 9000 blue), Blend (Screen, Overlay, Soft Light and more, with Opacity), Posterize. A Gradient property cannot be exposed in the material: use a ramp texture for that.

**What goes wrong**
- Ramp shows the last color at the start: Wrap Mode Repeat.
- Colors washed out or too dark: a data texture imported as sRGB, or a color texture without it.
- Hue shift does nothing: gray has no hue; colorize with Lerp.

[Thin film](thin-film.md), [transparency](transparency.md).

Sources: core 17.7 `Color.hlsl`; Shader Graph 17.7 Artistic nodes; URP `Bloom.cs`.
