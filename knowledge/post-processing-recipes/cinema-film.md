# Film grain, scratches, dust, light leaks, flicker

Unity 6.7 / URP 17.7. Grain makes flat surfaces alive and hides color steps in the sky. Damage tells a time: use it for memories, archives and title screens, not for hours of play.

**Grain** (Volume override Film Grain)

| Look | Type | Intensity | Response |
| --- | --- | --- | --- |
| Barely there | Thin1 | 0.15 | 0.8 |
| Modern film | Thin2 | 0.3 | 0.7 |
| Pushed night film, horror | Medium3 | 0.35 | 0.5 |
| Old, coarse | Large01 | 0.4 to 0.6 | 0.3 |

Below 0.1 nobody sees it. Response 0.8 keeps bright areas clean. Large types look like noise from a bad video at small intensity: use Thin or Medium there.

**Color of the time**: [vintage film look](style-retro.md), [noir](style-cinematic.md).

**Scratches, dust, leak** in the [PostEffect template](conventions.md):

```hlsl
// After post
float3 Effect(float2 uv)
{
    float3 color = Source(uv);
    float frame = floor(_Time.y * 16);                                                  // 16 pictures per second
    float place = 0.15 + 0.7 * Hash(float2(floor(frame / 5), 1));                       // one scratch, jumps 3 times per second
    float wobble = 0.004 * Noise(float2(uv.y * 5, frame));
    float scratch = smoothstep(0.0012, 0.0004, abs(uv.x - place - wobble)) * smoothstep(0.35, 0.6, Noise(float2(uv.y * 3, frame)));
    float speck = Noise(Centered(uv) * 22 + frame * 13.7) * Noise(Centered(uv) * 60 + frame * 7.3);
    float dust = smoothstep(0.80, 0.86, speck);
    float leak = pow(saturate(0.9 - uv.x * 1.6 + 0.7 * (Noise(float2(uv.y * 2, _Time.y * 0.5)) - 0.5)), 3);
    float3 film = lerp(color, 0.8, scratch * 0.6) * (1 - 0.85 * dust);
    film = film * (0.95 + 0.1 * Hash(float2(frame, 9))) + leak * float3(0.9, 0.28, 0.06);   // flicker of 5 %, leak
    return lerp(color, film, _Strength);
}
```
- One scratch and five to ten specks per picture look like film; twenty look like rain.
- Light leak only for 1 to 2 s at a cut: fade the strength.
- Real film also stands unsteadily: shift the picture by 1 to 2 pixels per film frame, `uv + (float2(Hash(frame), Hash(frame + 3)) - 0.5) * 0.002`.
- Flicker above 5 to 8 % tires; never between 3 and 30 strong changes per second.

**Own grain texture** (Type Custom): the effect reads the alpha channel, 0.5 = no change, sRGB off.
