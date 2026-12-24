# Portals, magic circles and runes

Unity 6.7. Open for swirling gates, summoning circles, rune rings, a view into another place. Particles, opening: [particle portal](../particle-recipes/portal.md).

**Start from**: a quad with UrpUnlit in [templates](../shader-authoring/templates.md), Transparent: circle `return half4(MagicCircle(uv, _Time.y, hue), 0)`, gate `return Portal(...)`. Graph: Additive, Premultiply. Uneven ground: Decal graph and URP Decal feature.

**Magic circle**

```hlsl
float Ring(float r, float radius, float halfWidth) { return SdfFill(abs(r - radius) - halfWidth); }
float3 MagicCircle(float2 uv, float t, float3 hue)                       // hue 0.05, 0.25, 1
{
    float2 p = (uv - 0.5) * 2.1; float r = length(p), a = atan2(p.x, p.y) / 6.2831853;   // turns, clockwise
    float cell = (a - 0.03 * t + 1) * 16;                                // 16 letters, 0.03 turns per second
    float band = (r - 0.67) / 0.18;                                      // letters between radius 0.67 and 0.85
    float rune = SAMPLE_TEXTURE2D(_Runes, sampler_Runes, float2(cell / 8, band)).r * (band > 0 && band < 1);
    float s = sin(0.3 * t), c = cos(0.3 * t);
    float star = SdfFill(abs(SdStar(mul(float2x2(c, s, -s, c), p), 0.62, 0.31, 6)) - 0.006);
    float rings = Ring(r, 0.95, 0.012) + Ring(r, 0.89, 0.004) + Ring(r, 0.63, 0.008);
    float glow = exp(-abs(r - 0.92) * 14) * 0.5 + 0.17 * exp(-r * 4);
    return (lerp(hue, 1, 0.35) * max(max(rings, rune), star) * 3 + hue * glow) * (0.8 + 0.2 * sin(2.5 * t)) * saturate((1.05 - r) * 12);
}
```

`_Runes`: 8 white letters in a row, sRGB off, Wrap Repeat, no mip maps (they draw a line at the seam). Appear, 0.4 s: rings × `step(frac(a), progress)`, letters, star.

**Swirling gate**: dark center, bright uneven edge

```hlsl
float4 Portal(float2 uv, float t, float3 hue)                            // hue 0.45, 0.12, 1; alpha hides the background
{
    float2 p = (uv - 0.5) * 2.4; float r = length(p);
    float a = atan2(p.y, p.x) + 2.5 / (r + 0.35) - t * 0.8;              // twist grows toward the center
    float2 dir = float2(cos(a), sin(a));                                 // direction instead of angle: no seam
    float swirl = saturate(Fbm(float3(dir * 1.6, r * 3 + t * 0.9), 4, 0.5) * 2.2 - 0.6);
    float edge = r - 0.8 - 0.1 * (GradientNoise(dir * 2 + t * 0.4) - 0.5), rim = exp(-abs(edge) * 22);
    float inside = SdfFill(edge);
    float3 col = hue * (0.03 + 0.7 * swirl + 1.6 * pow(swirl, 4)) * saturate(r * 1.2) * inside;   // dark center = depth
    return float4(col + lerp(hue, 1, pow(rim, 3)) * rim * 3, inside);
}
```

**View into another place**
- Hidden room, [stencil](../shaders/shaderlab-render-state.md): window quad in queue Geometry-10, `ColorMask 0`, `ZWrite Off`, `Stencil { Ref 1 Pass Replace }`; room materials `Stencil { Ref 1 Comp Equal }`. A wall between needs a hole. Graph: Override Stencil (URP).
- Real portal: second camera, texture of the screen size, placed at `exit.localToWorldMatrix * Matrix4x4.Rotate(Quaternion.Euler(0, 180, 0)) * entry.worldToLocalMatrix * mainCam.localToWorldMatrix`. `Camera.CalculateObliqueMatrix` cuts away what stands in front of the exit. Sample the texture with **Screen Position**, not UV.
- Fake room: [interior mapping](../shader-techniques/parallax.md).

**What goes wrong**: a straight cut from center to edge (angle fed to noise, or no whole number of letters).

[Spells](magic-spells.md), [brightness](../shader-authoring/look-values.md).

Source: [portal study](https://danielilett.com/2020-06-14-tut5-8-urp-vfx-portal/).
