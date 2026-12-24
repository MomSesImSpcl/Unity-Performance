# Glitch: broken signal, hacked display, teleport

Unity 6.7 / URP 17.7. A glitch is a short exception. Rows jump, colors separate, then everything is normal again. Constant noise is not a glitch, it is a bad picture.

**Rhythm**: bursts of 0.08 to 0.25 s, pauses of 1 to 6 s with random length; one strong burst (1), then one or two weak ones (0.3) within half a second.

```csharp
IEnumerator Burst(Volume volume) // unscaled, so that it also runs in menus
{
    foreach (float strength in new[] { 1f, 0f, 0.35f, 0f, 0.2f, 0f })
    {
        volume.weight = strength;
        yield return new WaitForSecondsRealtime(Random.Range(0.05f, 0.14f));
    }
}
```

[PostEffect template](conventions.md):

```hlsl
// After post
float3 Effect(float2 uv)
{
    const float rate = 12;                                         // new pattern 12 times per second
    float t = floor(_Time.y * rate);
    float thick = floor(uv.y * 14), thin = floor(uv.y * 90);
    float jump = step(1 - 0.35 * _Strength, Hash(float2(thick, t))) * (Hash(float2(thick, t + 50)) - 0.5) * 0.12;
    jump += step(1 - 0.15 * _Strength, Hash(float2(thin, t + 9))) * (Hash(float2(thin, t + 70)) - 0.5) * 0.05;
    float2 block = floor(uv * float2(16, 12));
    float broken = step(1 - 0.08 * _Strength, Hash(block + t * 3.1));
    uv.x += jump + broken * 0.08;
    uv = lerp(uv, (floor(uv * float2(96, 54)) + 0.5) / float2(96, 54), broken); // broken tiles are coarse
    float split = 0.004 * _Strength + abs(jump) * 0.25;
    float3 color = float3(Source(uv + float2(split, 0)).r, Source(uv).g, Source(uv - float2(split, 0)).b);
    float3 bits = floor(color * 5 + 0.5) / 5;
    return lerp(color, bits.gbr, 0.6 * broken) * (1 - 0.12 * _Strength * step(0.5, frac(uv.y * 180)));
}
```

| Wish | Change |
| --- | --- |
| Broken camera, drone | rate 8, blocks off, add [grain](cinema-film.md) 0.4 and saturation -60 |
| Digital, hacker | blocks 0.15, split 0.008, tint cyan and magenta |
| Magic, reality tears | thick rows only, rate 6, split 0.015, no lines |
| Old tape | [CRT and tape](../shader-recipes/fullscreen-stylization.md) |

- Only an object glitches (robot, ghost): do it in its material; ready graph `GlitchEffect` in the URP Package Samples draws chosen layers.
- Looks random and cheap: fewer, bigger rows; leave 60 % of the picture untouched.
- Text must be read: end the burst before the text appears.
- **Datamosh** (old pixels are pushed on) needs the previous picture: [feedback](temporal-art.md).
- Flashing: no more than three strong light changes per second; offer an off switch.
