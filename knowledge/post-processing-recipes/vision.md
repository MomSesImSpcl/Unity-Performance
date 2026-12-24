# Scanner, detective mode, night and heat vision

Unity 6.7 / URP 17.7. A vision mode answers a question ("where are clues, enemies, heat?"). Dim everything else first, then show the answer in one bright color.

| Mode | World | Answer | Extra |
| --- | --- | --- | --- |
| Scanner pulse | unchanged | ring runs over surfaces (below); found things keep a mark for 5 s | sound when the ring passes |
| Detective | saturation -85, exposure -0.4, temperature -20 | [outline or silhouette](../shader-recipes/outlines-selection.md) in one color | vignette 0.4 |
| Night vision | [green ramp](../shader-recipes/fullscreen-stylization.md), Before post, gain 22 at night | eyes and lamps white | grain, round border |
| Heat | [heat ramp](../shader-recipes/fullscreen-stylization.md) | living things from a mask, not from brightness | light blur |
| Sin City: only red stays | no shader: saturation curve per hue | red | contrast 20 |

**Only one color stays**, built in:
```csharp
look.SaturateHues((0, .7f), (.04f, .5f), (.07f, 0), (.5f, 0), (.93f, 0), (.96f, .5f)); // red; add .33 to all hues for green
```

**Scanner pulse** in the [PostEffect template](conventions.md); `_Event` = origin, w = seconds:

```hlsl
// Before post, Inputs: Depth
float3 Effect(float2 uv)
{
    float3 color = Source(uv), position;
    if (!WorldPosition(uv, position)) return color;
    float d = distance(position, _Event.xyz), radius = 16 * _Event.w;     // 16 m per second
    float trail = smoothstep(radius - 6, radius, d) * step(d, radius);
    float front = exp(-abs(d - radius) * 6);
    float level = frac(position.y * 2);
    float lines = smoothstep(0.1, 0.03, min(level, 1 - level));           // one height line per 0.5 m
    float fade = saturate(1 - radius / 60) * _Strength;
    return color * (1 - 0.4 * trail * fade) + (front * 1.5 + trail * (0.12 + 0.8 * lines)) * fade * float3(0.05, 0.65, 1);
}
```

- Modes switch in 0.15 to 0.25 s; keep the last 20 % of the original color, or players lose their orientation.
- Two answers (enemy and clue) need two shapes, not only two colors.
- Ring looks flat: it must bend over steps and walls. If it does not, Depth is missing in the feature's Inputs.
- Stripes flicker far away: fade the lines out beyond 25 m.
- A mode that is always useful is always on: limit it by time, by movement or by making it dark.
