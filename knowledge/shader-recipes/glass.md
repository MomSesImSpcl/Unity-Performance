# Glass: window, bottle, frosted, stained, cracked

Unity 6.7 / URP 17.7. Three things show glass: a bright reflection, a darker tinted **edge**, a shifted background.

| Object | Build |
| --- | --- |
| Window | URP Lit, Transparent, Preserve Specular Lighting on, dark green, Alpha 0.1, Smoothness 0.95 |
| Bottle, thick glass | `Refracted()` from [refraction](../shader-techniques/reflection-refraction.md) → Emission, Base Color black, Alpha 1 |
| Solid ball, drop | `BallView`: surroundings upside down. Scene objects: `Refracted()`, strength -1.5 × diameter |
| HDRP | Lit, Transparent, **Refraction Model** Thin (pane), Planar (block, bubble), Sphere (solid round); low Smoothness also blurs the background. Transparent Samples, `SG_Lens_Glass` |

**In this order**: reflection (probe with a bright window) → edge → background shift.

**Edge**: `e = smoothstep(0.42, 0.5, max(abs(uv.x - 0.5), abs(uv.y - 0.5)))`; shift the background by `-(uv - 0.5) * 0.1 * e`, mix in `0.75 * e` of (0.10 0.35 0.30). On round glass: `lerp(1, float3(0.45, 0.75, 0.65), pow(1 - NdotV, 2))` as a factor. Without it glass looks like plastic film.

```hlsl
// direction seen through a solid ball; sample the reflection probe with it
float3 BallView(float3 N, float3 V, float ior, out float path)
{
    float3 d = refract(-V, N, 1 / ior);
    path = -2 * dot(N, d);                                    // in ball radii, for the absorption
    return refract(d, -normalize(N + d * path), ior);
}
// radius 0.01 light, 0.03 strong (share of the screen height)
float3 Frosted(float2 uv, float2 pixel, float radius)
{
    float3 sum = 0; float turn = TWO_PI * InterleavedGradientNoise(pixel, 0);
    for (int i = 0; i < 16; i++)
    {
        float a = i * 2.39996 + turn, r = sqrt((i + 0.5) / 16) * radius;
        sum += SampleSceneColor(uv + r * float2(cos(a) * _ScreenParams.y / _ScreenParams.x, sin(a)));
    }
    return sum / 16 * 0.85 + 0.05;          // white haze
}
// p: offset from the hit point, pane 2 wide. x = crack line, y = 1 in the hole, shift = random per splinter
float2 Cracks(float2 p, out float2 shift)
{
    float r = length(p), a = frac(atan2(p.y, p.x) / TWO_PI + 0.04 * ValueNoise(float2(r * 2, 7))) * 13;
    float s = frac(a) - 0.5;
    float3 h = HashInt1(int(floor(a))), e = HashInt1(int(fmod(floor(a + 0.5), 13)) + 50);
    float ray = (1 - smoothstep(0.002, 0.007, (0.5 - abs(s)) * TWO_PI / 13 * r)) * step(r, lerp(0.5, 1.5, e.x));
    float k = r * cos(s * TWO_PI / 13) * 4.5 + h.x * 0.8;
    float ring = (1 - smoothstep(0.01, 0.035, abs(frac(k) - 0.5))) * step(k, 2.6 + h.y * 1.6);
    shift = HashInt2(int2(floor(a), floor(k + 0.5))).xy - 0.5;
    return float2(max(ray, ring), step(r, 0.05));
}
```

**Frosted**: contact stays sharp: radius × `saturate(Behind(...) / 0.5)`; Depth Texture Mode After Opaques ([depth](../shader-techniques/depth.md)). Lower alpha does not blur.

**Cracked**: background at `screenUV + shift * 0.05`, brightness + `shift.x * 0.12`, then crack lines (0.85 0.95 0.95) at 0.8; in the hole the plain background. The jump of the background between splinters makes it glass; lines alone look drawn.

**Stained**: `v = Voronoi(uv * 5, 0.9)`; lead where `v.y - v.x < 0.08`, Metallic 1, gray 0.05, raised. Panes: background × `exp(-density * (0.7 + 0.8 * noise))`, density (0.15 2.5 2.8) red, (2.6 1.2 0.15) blue, (0.2 0.6 3) yellow.

**What goes wrong**: gray or black (Opaque Texture off); other glass missing behind it (drawn after the copy).

Sources: URP 17.7 `DeclareOpaqueTexture.hlsl`; HDRP 17.7 `refraction-models.md`.
