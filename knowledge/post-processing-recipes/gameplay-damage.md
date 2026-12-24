# Damage, low health, healing

Unity 6.7 / URP 17.7. The player must notice it at the edge of the eye and still see what hit them: keep the middle 60 % of the screen clear.

| Moment | Strength over time |
| --- | --- |
| Hit | up in 0.04 s, hold 0.06 s, down in 0.45 s; peak 0.35 for a scratch, 1 for a third of the health |
| Low health | starts at 35 %, full at 10 %; pulse of 25 % about once per second |
| Healing | 0.6 s, soft green-gold edge `#7ACB6A`, no dark corners |
| Death | saturation to -100 in 1 s, exposure -1.5 in 2 s |

**Without own shader**: a global Volume with priority 100, weight 0 and this look, driven by code. The vignette runs before the grade, so saturation -100 turns its red gray; stay above -40.

```csharp
look.Edges(0.45f, 0.5f, "#6A0008"); look.Fringes(0.5f); // plus Color Adjustments: Saturation -30, Contrast 12
```
```csharp
[SerializeField] Volume volume;
[Range(0, 1)] public float health = 1;
float hit;
public void Hit(float shareOfHealth) => hit = Mathf.Max(hit, Mathf.Clamp01(0.35f + 2 * shareOfHealth));
void Update()
{
    hit = Mathf.MoveTowards(hit, 0, Time.unscaledDeltaTime / 0.45f);
    float low = Mathf.InverseLerp(0.35f, 0.1f, health) * (0.75f + 0.25f * Mathf.Sin(Time.time * 6));
    volume.weight = Mathf.Max(hit * hit, 0.7f * low);
}
```
The strongest request wins; adding them up blinds the player in a fight.

**With direction**: [PostEffect template](conventions.md), `_Event.xy` = direction of the attacker on the screen.

```hlsl
// Before post
float3 Effect(float2 uv)
{
    float2 p = Centered(uv);
    float edge = smoothstep(0.32, 0.9, length(p) + 0.3 * (Noise(uv * 9) - 0.5));
    float side = smoothstep(-0.2, 0.8, dot(normalize(p + 1e-5), normalize(_Event.xy + 1e-5)));
    float amount = edge * lerp(0.35, 1, side) * _Strength * (2 - _Strength); // half strength must look like half
    float3 color = Source(uv);
    color = lerp(color, Luminance(color).xxx, amount * 0.6);
    return lerp(color, float3(0.16, 0, 0.006), amount * 0.85);
}
```

- Looks like a flat red frame: more noise, less smooth edge. Blood drops with a pulse: [damage mask](../shader-recipes/fullscreen-stylization.md).
- Red on a red level is invisible: use a dark edge and desaturate the scene instead.
- Color-blind players and dark rooms: add a sound or an icon; offer a strength setting. No full-screen white or red flash more than three times per second.
