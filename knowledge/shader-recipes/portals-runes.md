# Portals, magic circles and runes

Unity 6.7. Open for swirling gates, summoning circles, rune rings, a window into another place. Particles, opening and closing: [particle portal](../particle-recipes/portal.md).

**Start from**: a quad and UrpUnlit in [templates](../shader-authoring/templates.md) or an Unlit graph, Transparent: circle Additive, gate Alpha. Circle on uneven ground: Decal graph with the URP Decal feature. Sample sub graphs: `Rings`, `Ring Segments`.

**Magic circle**

```hlsl
float Ring(float r, float radius, float halfWidth) { return SdfFill(abs(r - radius) - halfWidth); }
float3 MagicCircle(float2 uv, float t, float3 hue)                       // hue 0.05, 0.25, 1
{
    float2 p = (uv - 0.5) * 2.1; float r = length(p), a = atan2(p.x, p.y) / 6.2831853;   // turns, clockwise
    float cell = (a - 0.03 * t + 1) * 16;                                // 16 letters, 0.03 turns per second
    float2 q = float2(frac(cell), (r - 0.67) / 0.18);                    // position in one letter
    float rune = SAMPLE_TEXTURE2D(_Runes, sampler_Runes, float2(cell % 8 / 8, q.y)).r * (q.y > 0 && q.y < 1);
    float s = sin(0.3 * t), c = cos(0.3 * t);
    float star = SdfFill(abs(SdStar(mul(float2x2(c, s, -s, c), p), 0.62, 0.31, 6)) - 0.006);
    float rings = Ring(r, 0.95, 0.012) + Ring(r, 0.89, 0.004) + Ring(r, 0.63, 0.008);
    float glow = exp(-abs(r - 0.92) * 14) * 0.5 + 0.17 * exp(-r * 4);
    return (lerp(hue, 1, 0.35) * max(max(rings, rune), star) * 3 + hue * glow) * (0.8 + 0.2 * sin(2.5 * t));
}
```

`_Runes`: 8 white letters in a row, sRGB off, no mip maps (they draw lines between the letters). Appear in 0.4 s: rings × `step(frac(a), progress)`, then letters, then star.

**Swirling gate**: dark center, bright uneven edge

```hlsl
float4 Portal(float2 uv, float t, float3 hue)                            // hue 0.45, 0.12, 1; returns color, alpha
{
    float2 p = (uv - 0.5) * 2.4; float r = length(p);
    float a = atan2(p.y, p.x) + 2.5 / (r + 0.35) - t * 0.8;              // twist grows toward the center
    float2 dir = float2(cos(a), sin(a));                                 // direction instead of angle: no seam
    float swirl = saturate(Fbm(float3(dir * 1.6, r * 3 + t * 0.9), 4, 0.5) * 2.2 - 0.6);
    float edge = r - 0.8 - 0.1 * (GradientNoise(dir * 2 + t * 0.4) - 0.5), rim = exp(-abs(edge) * 22);
    float inside = SdfFill(edge);
    float3 col = hue * (0.03 + 0.7 * swirl + 1.6 * pow(swirl, 4)) * saturate(r * 1.2) * inside;   // dark center = depth
    return float4(col + lerp(hue, 1, pow(rim, 3)) * rim * 3, saturate(inside + rim));
}
```

Graph: UV → Twirl (Strength 5) → Rotate (Time) → Simple Noise (Scale 20).

**View into another place**
- Hidden room in the same scene: the window writes [stencil](../shaders/shaderlab-render-state.md) Ref 1, the room draws where Equal 1. Graph: Override Stencil (URP), sample Shader Graph Stencil Override Samples.
- Real portal: a second camera renders into a texture of the screen size, placed at `exit.localToWorldMatrix * Matrix4x4.Rotate(Quaternion.Euler(0, 180, 0)) * entry.worldToLocalMatrix * mainCam.localToWorldMatrix`. `Camera.CalculateObliqueMatrix` cuts away what stands in front of the exit. Sample the texture with **Screen Position**, not UV.
- Fake room: [interior mapping](../shader-techniques/parallax.md).

**What goes wrong**: a straight cut from center to edge (angle fed to noise, or no whole number of letters); mirrored letters (`atan2` arguments swapped).

[Spells](magic-spells.md), [brightness](../shader-authoring/look-values.md).

Sources: [Portal study](https://danielilett.com/2020-06-14-tut5-8-urp-vfx-portal/); code rendered outside Unity.
