# Palette, posterize, pixel, ASCII, CRT, comic: styles for the finished picture

Unity 6.7 / URP 17.7. These styles replace the picture. Two rules decide whether they look right:

1. **After Rendering Post Processing**, and quantize **sRGB** values, not linear ones. In linear light, four levels turn everything darker than a middle gray black; before post, tone mapping and bloom create new colors.
2. **Prepare the picture first**: contrast +20 and a slightly brighter exposure. A style with 4 levels needs an image that already has 3 to 4 clear brightness groups.

| Wish | Start from | Strength and sizes |
| --- | --- | --- |
| CRT monitor, video tape | [CRT code](../shader-recipes/fullscreen-stylization.md), graph `PostProcessVHS` | 240 lines at 1080p; tape: weak color, sharp brightness |
| Pixel art, handheld, dither | [retro code](../shader-recipes/retro.md) | 320 × 180, whole multiples only |
| Comic dots, hatching, oil | [illustration code](../shader-recipes/illustration.md), graph `PostProcessHalfTone` | dots of 6 to 10 pixels at 1080p |
| Ink lines | [outlines](../shader-recipes/outlines-selection.md), graph `PostProcessEdgeDetection` | 1.5 pixels at 1080p |
| Few colors, screen print | code below | 3 to 5 inks |

The graphs are in the Shader Graph sample Production Ready Shaders, folder PostProcess.

**Three inks** in the [PostEffect template](conventions.md):

```hlsl
// After post
float3 Effect(float2 uv)
{
    float3 color = LinearToSRGB(saturate(Source(uv)));
    float light = dot(color, float3(0.3, 0.55, 0.15));
    float dither = (InterleavedGradientNoise(floor(uv * _ScreenSize.xy / 3), 0) - 0.5) * 0.10;   // grain of 3 pixels
    light += dither + (Noise(uv * 260) - 0.5) * 0.05;                                            // uneven ink
    float3 paper = float3(0.96, 0.91, 0.80), mid = float3(0.86, 0.43, 0.31), dark = float3(0.09, 0.14, 0.29);
    float3 ink = light > 0.62 ? paper : light > 0.30 ? mid : dark;
    return lerp(Source(uv), SRGBToLinear(ink), _Strength);
}
```
Set the two borders (0.62, 0.30) so that each ink covers about a third of the picture: paper = light and air, middle = most shapes, dark = weight and shadows.

**Plain posterize**: `d = floor(d * (n - 1) + 0.5) / (n - 1)` on the sRGB value, n = 4 to 6 levels, back with `SRGBToLinear`.

**ASCII**: cells of 8 × 12 pixels, average color of the cell, brightness picks one of 8 to 10 signs in an atlas sorted from empty to full. Take the cell's color for the sign, black behind it. Sample the atlas with LOD 0, or lines show between the cells.

**Mosaic, stained glass**: `Hash` per cell for the cell's center, nearest center wins, black line where two centers are equally near.

- Hero disappears in the pattern: light outline of 2 to 4 pixels around the hero and enemies, or draw them with more levels.
- Pattern crawls when the camera moves: snap the camera to whole cells, or fix the pattern to the world.
- FXAA and upscaling run after this pass and soften exact pixels: switch them off for pixel styles.
- UI: Overlay canvas stays clean; put it on the game camera only if it should wear the style too.
