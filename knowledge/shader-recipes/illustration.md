# Comic, ink, pencil, watercolor, oil paint

Unity 6.7 / URP 17.7. Open for halftone, cross-hatching, sketch, painted looks. Decide first: **whole screen** (one Full Screen Pass, fits any scene) or **material** (stays on the object, UI stays clean).

**Start from**: sample Production Ready Shaders, `PostProcessHalfTone` (one dot grid each for red, green, blue) and `PostProcessEdgeDetection` (ink lines), both URP Fullscreen graphs. HLSL: UrpFullscreen in [templates](../shader-authoring/templates.md); below, `SampleSource(uv)` is its function, `S = _ScreenParams.xy * 1080 / _ScreenParams.y` and `px = uv * S`.

`float Bright(float3 c) { return pow(saturate(dot(c, float3(0.2126, 0.7152, 0.0722))), 0.4545); }` gives perceived brightness; linear thresholds crush everything into black.

**Comic halftone**: light = colored dots on paper, dark = black dots on solid color; ink lines

```hlsl
const float2x2 R = { 0.707, -0.707, 0.707, 0.707 };
float2 g = mul(R, px) / 8, cell = floor(g) + 0.5;   // 45 degrees, one dot per 8 pixels
float2 cuv = mul(transpose(R), cell * 8) / S;   // dot center
float dark = 1 - Bright(SampleSource(cuv).rgb);
float2 area = saturate(float2(dark * 1.8, dark * 2.4 - 1.4));   // color, black
float2 dots = saturate(0.5 - (length(g - cell) - sqrt(area) * 0.72) * 8);
float3 ink = max(SampleSource(uv).rgb, 0.001); ink = 0.7 * ink / max(ink.r, max(ink.g, ink.b));
float3 col = lerp(lerp(float3(0.92, 0.88, 0.76), ink, dots.x), float3(0.03, 0.02, 0.06), dots.y);
```

**Pencil and cross-hatch**: one stroke direction per darkness step

```hlsl
float Hatch(float2 p, float2 dir, float dark)                            // p = px / 5
{
    float2 q = float2(dot(p, dir), dot(p, float2(-dir.y, dir.x))); float row = floor(q.y);
    float press = GradientNoise(float2(q.x * 0.25 + HashInt1((int)row).x * 90, row));   // pencil pressure
    float wobble = (GradientNoise(float2(q.x * 0.15, row * 3.7)) - 0.5) * 0.25;
    return saturate((saturate(dark) * (0.35 + 0.3 * press) - abs(frac(q.y) - 0.5 + wobble)) * 5) * (0.45 + 0.55 * press);
}
float ink = max(Hatch(p, float2(0.71, 0.71), (0.75 - b) * 3), Hatch(p, float2(0.78, -0.62), (0.5 - b) * 3)); // b = Bright(scene)
col = lerp(_Paper.rgb, _Pencil.rgb, saturate(ink * 0.8 + edge));         // paper 0.93 0.90 0.82, edge from outlines
```

On an object use its UV or object position × 40 instead of px, otherwise strokes swim. New strokes 8 times per second (add `floor(_Time.y * 8)` to the row hash) look hand-animated.

**Watercolor**: wobble the sample position with noise (7 cells, 0.025 UV) → 5 soft steps → multiply pigment
`dens = 1 + (Fbm(uv * 4, 5, 0.6) - 0.5) * 1.4 + saturate(edge * 4) * 0.9 + (paperGrain - 0.5) * 0.5; col = paper * pow(max(col, 0), dens * 0.75);`
Pigment gathers at the edges and in the grain: those two terms make the look.

**Oil paint** (Kuwahara): four 5 × 5 squares that touch the pixel; take mean and variance of each, output the mean of the calmest one. Sample step 1.5 pixels, 100 samples. Then × `1 + 0.5 * (Fbm(px / float2(34, 9), 3, 0.5) - 0.5)` for brush strokes. Hand-painted props: brush strokes belong in the base map, light with [toon](toon.md).

**What goes wrong**: dots crawl (scene sampled per pixel, not per dot); text unreadable (inject before UI); pattern too fine at 4K (missing 1080 scale); gray mush (more than two patterns on one surface).

[Outlines](outlines-selection.md), [full-screen setup](../shader-authoring/fullscreen.md).

Sources: Shader Graph 17.7 `Production-Ready-Post`; formulas rendered with D3D11 outside Unity.
