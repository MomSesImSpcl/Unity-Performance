# Screen looks: CRT, VHS, night vision, speed lines, damage, wipes

Unity 6.7 / URP 17.7. Open to restyle the finished picture. Setup of the pass: [full-screen effects](../shader-authoring/fullscreen.md). Bloom, grading, blur, cost: [post-processing](../post-processing/INDEX.md). Also [halftone, hatching, paint](illustration.md) and [pixels, palettes](retro.md).

**Use what ships first**

| Need | Take |
| --- | --- |
| VHS tape, underwater, rain on the lens | graphs `PostProcessVHS`, `PostProcessUnderwater`, `PostProcessRainOnLens`, sample Production Ready Shaders |
| Lens bulge, color fringe, dark corners | Volume overrides Lens Distortion (-0.3 barrel), Chromatic Aberration (0.3), Vignette (0.35) |
| Glitch, tunnel, frame echo | GlitchEffect, DistortTunnel, KeepFrame, URP Package Samples |
| HDRP | SpeedLines, Nighvision, EdgeDetection, Fullscreen Samples |

Otherwise UrpFullscreen in [templates](../shader-authoring/templates.md), After Rendering Post Processing. `p = uv * 2 - 1`, `a = atan2(p.y, p.x) / 6.2832 + 0.5`, `Lum(c) = dot(c, float3(0.2126, 0.7152, 0.0722))`.

```hlsl
float3 Crt(float2 uv, float lines)   // 240 at 1080
{
    float2 p = uv * 2 - 1, q = p * (1 + 0.06 * p.yx * p.yx), s = q * 0.5 + 0.5;      // curved glass
    float row = s.y * lines, gap = abs(frac(row) - 0.5) * 2; s.y = (floor(row) + 0.5) / lines;
    float3 c = float3(SampleSource(s + float2(0.0025, 0)).r, SampleSource(s).g, SampleSource(s - float2(0.0025, 0)).b);
    c *= lerp(1, 0.35, gap * gap * (1 - 0.5 * Lum(c))) * 1.5;   // bright lines are thicker
    uint k = (uint)(uv.x * _ScreenParams.x) % 3; c *= lerp(0.75, 1.25, float3(k == 0, k == 1, k == 2)) * (1 - 0.18 * dot(p, p));
    float2 border = 1 - abs(q); return c * saturate(min(border.x, border.y) * 60);
}
float3 NightVision(float2 uv, float2 p, float t)
{
    float l = 1 - exp(-Lum(SampleSource(uv).rgb) * 22);                  // gain 22: night, 2: day
    float noise = HashInt3(int3(uv * _ScreenParams.xy / 2, (int)(t * 24))).x - 0.5;
    l = saturate(l + noise * 0.22 * (1.2 - l));
    return lerp(float3(0, 0.05, 0.01), lerp(float3(0.1, 0.9, 0.2), 1, l * l * 0.6), l) * smoothstep(1.05, 0.75, length(p));
}
float SpeedLines(float2 p, float a, float t)   // mask for white
{
    float3 h = HashInt2(int2((int)floor(a * 70), (int)floor(t * 12)));   // redrawn 12 times per second
    float width = saturate((length(p) - 0.55 - 0.45 * h.x) * 1.8) * (h.y > 0.35);      // center stays free
    return saturate((width - abs(frac(a * 70) - 0.5) * 2) * 6);
}
float Damage(float2 uv, float2 p, float amount, float beat)   // mask for dark red (0.25, 0, 0.01)
{
    float edge = max(length(p) - 0.55, 0) / 0.75;
    return smoothstep(0.3, 0.8, edge * (0.9 + 0.25 * beat) + (Fbm(uv * 5, 4, 0.55) - 0.5) * 0.9 * saturate(edge * 2)) * amount;
}
```

Damage also takes 60 % of the saturation; beat `pow(saturate(sin(t * 5.5)), 6)`; a hit fades in 0.5 s.

**Thermal**: ramp (0, 0, .08), (.2, 0, .45), (.85, .08, .2), (1, .55, 0), (1, 1, .75). Heat is not brightness: warm objects go into a [mask](outlines-selection.md); heat = mask × 0.8 + brightness × 0.25.

**Distortion** (drunk, shock, dream): `uv + float2(sin(uv.y * 9 + t * 2), cos(uv.x * 7 + t * 1.6)) * k`, k 0.004 slight, 0.015 strong; 0.001 is only 2 pixels. Zoom in by 3 %.

**Transition**, 0.4 s: `m = smoothstep(0, 0.02, amount * 1.02 - f)`, field f 0 to 1 = uv.x (wipe), `length(p) / 1.415` (iris), noise (dissolve), `frac(uv.x * 12) * 0.3 + uv.x * 0.7` (blinds).

**What goes wrong**: moiré in CRT lines (under 4 pixels per line, or Render Scale below 1).

Code rendered outside Unity.
