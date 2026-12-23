# Glass: window, bottle, frosted, stained, cracked

Unity 6.7 / URP 17.7. Glass is seen by three things: a bright reflection, a darker tinted **edge**, and the shifted background. The middle of a pane is almost invisible.

| Object | Build |
| --- | --- |
| Window, screen, vitrine | URP Lit, Surface Type Transparent, Preserve Specular Lighting on, Base Color dark green, Alpha 0.1, Smoothness 0.95. No scene copy needed |
| Bottle, thick or curved glass | screen refraction: `Refracted()` in [reflection and refraction](../shader-techniques/reflection-refraction.md), result → Emission, Base Color black, Alpha 1 |
| Solid ball, lens, drop | `BallView` below: shows the surroundings upside down like real glass |
| HDRP | Lit, Transparent, **Refraction Model**: Thin (pane, bubble), Planar (block, hollow), Sphere (solid round); Smoothness below 0.9 blurs the background by itself. Sample Transparent Samples, `SG_Lens_Glass` |

**In this order**: reflection (probe with a bright window, F0 0.04) → edge → background shift → dirt.

**Edge**: in the outer 5 % of the pane move the background by 0.05 and mix 0.75 of (0.10 0.35 0.30) over it. On round glass: `lerp(1, float3(0.45, 0.75, 0.65), pow(1 - NdotV, 2))` as a factor. Without the dark edge glass looks like plastic film.

```hlsl
// direction in which the background is seen through a solid ball; sample the reflection probe with it
float3 BallView(float3 N, float3 V, float ior, out float path)
{
    float3 d = refract(-V, N, 1 / ior);
    path = -2 * dot(N, d);                                    // in ball radii, for the absorption
    return refract(d, -normalize(N + d * path), ior);
}
// frosted: 16 samples on a turned disc; radius 0.02 light, 0.06 strong (share of the screen height)
float3 Frosted(float2 uv, float2 pixel, float radius)
{
    float3 sum = 0; float turn = TWO_PI * InterleavedGradientNoise(pixel, 0);
    for (int i = 0; i < 16; i++)
    {
        float a = i * 2.39996 + turn, r = sqrt((i + 0.5) / 16) * radius;
        sum += SampleSceneColor(uv + r * float2(cos(a) * _ScreenParams.y / _ScreenParams.x, sin(a)));
    }
    return sum / 16 * 0.85 + 0.05;                            // a little white haze
}
// p: offset from the hit point, pane about 2 wide. x = crack line, y = hole, shift = random per splinter
float2 Cracks(float2 p, out float2 shift)
{
    float r = length(p), a = frac(atan2(p.y, p.x) / TWO_PI + 0.04 * ValueNoise(float2(r * 2, 7))) * 13;
    float s = frac(a) - 0.5;
    float3 h = HashInt1(int(floor(a))), e = HashInt1(int(fmod(floor(a + 0.5), 13)) + 50);
    float ray = (1 - smoothstep(0.002, 0.007, (0.5 - abs(s)) * TWO_PI / 13 * r)) * step(r, lerp(0.5, 1.5, e.x));
    float k = r * cos(s * TWO_PI / 13) * 4.5 + h.x * 0.8;     // straight pieces between the rays
    float ring = (1 - smoothstep(0.01, 0.035, abs(frac(k) - 0.5))) * step(k, 2.6 + h.y * 1.6);
    shift = HashInt2(int2(floor(a), floor(k + 0.5))).xy - 0.5;
    return float2(max(ray, ring), step(r, 0.05));
}
```

**Frosted**: things that touch the glass stay sharp: radius × `saturate(Behind / 0.5 m)` ([depth](../shader-techniques/depth.md)). A lower alpha does not blur. Fingerprints and wiped areas: radius from a mask.

**Cracked**: background at `uv + shift * 0.05`, brightness + `shift.x * 0.12`, then crack lines (0.85 0.95 0.95) at 0.8. The jump of the background between splinters makes it glass; white lines alone look like a drawing.

**Stained**: `v = Voronoi(uv * 5, 0.9)`; lead where `v.y - v.x < 0.08`, Metallic 1, gray 0.05, raised. Panes: background × `exp(-density * (0.7 + 0.8 * noise))`, density (0.15 2.5 2.8) red, (2.6 1.2 0.15) blue, (0.2 0.6 3) yellow. It needs bright light from behind. Colored patch on the floor: light cookie.

**What goes wrong**: gray or black (Opaque Texture off); other glass missing behind it (drawn after the copy); two panes flicker (sort by Sorting Priority).

[Crystal, ice](gems-ice.md), [bubbles](iridescence.md).

Sources: URP 17.7 `DeclareOpaqueTexture.hlsl`; HDRP 17.7 `refraction-models.md`.
