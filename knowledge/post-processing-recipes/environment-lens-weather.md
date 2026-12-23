# Drops, dirt and dust on the lens

Unity 6.7 / URP 17.7. These say "there is a camera". They fit chase cams, racing, helmets and first person; in a game without a visible camera they feel wrong.

| Effect | Route | Start |
| --- | --- | --- |
| Rain on the lens | graph `PostProcessRainOnLens`, Shader Graph sample Production Ready Shaders; or the code below | 0.5 in rain, 1 for 2 s after diving |
| Dirt that shows in bright light | Bloom > Lens Dirt: any smudge texture | intensity 1.5 to 4 |
| Frost | [frost](gameplay-status.md) | 0.4 |
| Dust storm | color `#E8C48E` fog, [desert look](style-environment.md), particles close to the camera | |
| Heat haze | [distortion](../post-processing-authoring/distortion.md) at the lower third | 0.002 |
| Snow, falling rain | particles, never post: they need depth | |

**Drops** in the [PostEffect template](conventions.md): each drop is a small lens that shows the scene upside down.

```hlsl
// Before post
float2 Drops(float2 p, float cells, float seed)
{
    p = p * cells + seed;
    float2 cell = floor(p);
    float size = Hash(cell + 7), life = frac(_Time.y * 0.12 + Hash(cell + 3));
    float2 center = 0.5 + 0.35 * (float2(Hash(cell + 17), Hash(cell + 31)) - 0.5);
    center.y += 0.25 * (0.5 - life);                              // slides down while it dries
    float radius = 0.32 * size * (1 - life) * step(0.45, size);   // half of the cells stay empty
    float2 d = p - cell - center;
    d.y *= 0.85;
    return -d / cells * smoothstep(radius, radius * 0.7, length(d));
}
float3 Effect(float2 uv)
{
    float2 p = Centered(uv);
    float2 bend = Drops(p, 7, 3) + Drops(p, 15, 40) + 0.6 * Drops(p, 31, 90);
    float wet = saturate(length(bend) * 60);
    return Source(uv + bend * 3.5 * _Strength) * (1 + 0.15 * wet * _Strength);
}
```
3.5 is the strength of the lens: above 2 the picture inside a drop is mirrored, which is what makes it look like water.

- Looks like bubbles: smaller cells count more; keep large drops rare and never in the middle third while the player aims.
- Rain that streams: stretch p.y by 0.4 and let the center move by a full cell per second.
- Under a roof: fade the strength to 0 in 1.5 s; drops that stay indoors look like a bug.
- Drops over the menu: run the effect on the game camera only, UI on an Overlay camera.
