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
// xy = how far the picture is bent, z = dark upper and bright lower rim
float3 Drops(float2 p, float cells, float seed)
{
    p = p * cells + seed;
    float2 cell = floor(p);
    float size = Hash(cell + 7), life = frac(_Time.y * 0.12 + Hash(cell + 3));
    float2 center = 0.5 + 0.25 * (float2(Hash(cell + 17), Hash(cell + 31)) - 0.5);
    center.y += 0.2 * (0.5 - life);                                     // slides down while it dries
    float radius = max(0.22 * size * (1 - life * life), 1e-3);
    float2 d = (p - cell - center) * float2(1, 0.8) * (0.8 + 0.5 * Noise(p * 5)); // no perfect circles
    float r = length(d) / radius;
    float inside = smoothstep(1, 0.7, r) * step(0.45, size);            // half of the cells stay empty
    return float3(-d / cells, -0.7 * r * d.y / radius) * inside;
}
float3 Effect(float2 uv)
{
    float2 p = Centered(uv);
    float3 drop = Drops(p, 5, 3) + Drops(p, 11, 40) + Drops(p, 23, 90);
    return Source(uv + drop.xy * 3.5 * _Strength) * (1 + drop.z * _Strength);
}
```
3.5 is the strength of the lens: above 2 the picture inside a drop is mirrored, which is what makes it look like water.

- Looks like bubbles: smaller cells count more; keep large drops rare and never in the middle third while the player aims.
- Rain that streams: stretch p.y by 0.4 and let the center move by a full cell per second.
- Under a roof: fade the strength to 0 in 1.5 s; drops that stay indoors look like a bug.
- Drops over the menu: run the effect on the game camera only, UI on an Overlay camera.
