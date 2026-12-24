# Blur, sharpen, edges: effects that read neighbors

Unity 6.7 / URP 17.7. All need filtered samples: [`Source(uv)`](renderer-volume.md), in Shader Graph the [custom function](../shader-authoring/fullscreen.md). One pixel is `1 / _ScreenSize.xy`; think in 1080p pixels and multiply by `_ScreenSize.y / 1080`, or the effect is half as big in 4K.

**Small blur in one pass** (8 to 20 samples on a spiral, up to about 20 pixels radius):
```hlsl
float turn = InterleavedGradientNoise(uv * _ScreenSize.xy, 0) * TWO_PI;
float3 sum = 0;
for (int i = 0; i < 16; i++)
{
    float a = turn + i * 2.4;
    sum += Source(uv + float2(cos(a), sin(a)) * sqrt((i + 0.5) / 16) * radius / _ScreenSize.xy);
}
return sum / 16;
```
The random turn changes rings into fine grain. Bigger or stronger: several half-size passes: [Dual, Kawase](../post-processing/downsample-upsample-filters.md), [Gaussian](../post-processing/separable-gaussian.md).

| Wish | Way |
| --- | --- |
| Toward a point (speed) | samples along `center - uv`: [zoom blur](../post-processing-recipes/speed-impact.md) |
| In one direction (streak, swipe) | samples along a fixed direction, weights falling |
| Only far or near | radius × mask from depth; reject samples much nearer than the pixel, or the hero bleeds |
| Behind a menu | [menu blur](../post-processing-recipes/menu-blur.md) |

**Sharpen**: `c + amount * (c - blurred)`, radius 1 pixel, amount 0.3 to 0.6; clamp the result between the smallest and largest neighbor, or white lines appear.

**Edges** (ink lines, sketch): difference of the diagonal neighbors.
- From color: `length(Source(a).rgb - Source(b).rgb)`: also draws texture details and shadows.
- From depth and normals: only shapes: [outlines with code](../shader-recipes/outlines-selection.md). Depth difference relative to the distance, or far things turn black.
- Line width 1 to 2 pixels at 1080p, thickness slightly varied by noise looks hand-drawn.

**Oil paint** (Kuwahara), hatching, halftone: [illustration](../shader-recipes/illustration.md). Pixelate: `Source((floor(uv * size) + 0.5) / size)`.

**What goes wrong**
- Picture gets darker or brighter: weights do not add up to 1.
- Rings: too few samples; random turn, or more passes.
- Border stretched: normal for a clamped picture; fade the blur in the last 2 %.
- Flicker of thin bright lines in motion: run Before post with bloom's threshold in mind, or clamp samples to 10.
- Text unreadable: blur runs over the UI: [camera and UI](camera-ui.md).
