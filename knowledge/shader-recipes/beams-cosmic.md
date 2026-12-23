# Lasers, lightning, plasma, thrusters

Unity 6.7. Open for beams, electric arcs, tractor beams, engine flames. Path and sparks: [beams](../particle-recipes/beams.md), [chain lightning](../particle-recipes/lightning.md). Space: [stars, planets](space-scenes.md), [black hole, warp speed](black-hole-warp.md).

**Start from**: Line Renderer with 2 points (Alignment View, Texture Mode Stretch: uv.x 0 to 1 along the line, uv.y across), UrpUnlit in [templates](../shader-authoring/templates.md) or an Unlit graph, Transparent, Additive. Line 6 to 10 times as wide as the core: the halo needs room.

**Laser**

```hlsl
float3 Laser(float2 uv, float len, float t, float3 hue)                  // len in meters; hue 1, 0.05, 0.02
{
    float x = uv.x * len, y = (uv.y - 0.5) * 6;
    float d = abs(y + 0.1 * (GradientNoise(float2(x * 1.5 - t * 5, 0)) - 0.5));   // slight trembling
    float core = exp(-pow(d / 0.09, 2)), halo = exp(-d * 4) * saturate(1 - abs(y) / 3);
    float energy = 0.6 + 0.8 * GradientNoise(float2(x - t * 8, 3));      // 8 m per second
    return lerp(hue, 1, core * 0.8) * core * 5 + hue * halo * 1.2 * energy;
}
```

On: width 0 to 1.3 to 1 in 0.08 s. Off: width to 0 in 0.15 s. A glow sprite at the hit hides the cut end. Tractor beam: cone mesh, halo only, rings `pow(0.5 + 0.5 * cos(6.28 * (uv.x * 6 + t)), 4)` toward the source.

**Lightning**: jagged line in one quad, 12 new shapes per second

```hlsl
float BoltY(float x, int seed)                                           // height at x 0..1, both ends at 0
{
    float y = 0, amp = 0.35, freq = 5;
    for (int i = 0; i < 4; i++, amp *= 0.5, freq *= 2.1)
    {
        int c = (int)floor(x * freq), s = seed + i * 31;
        y += amp * (2 * lerp(HashInt2(int2(c, s)).x, HashInt2(int2(c + 1, s)).x, frac(x * freq)) - 1);
    }
    return y * saturate(x * 8) * saturate(8 - x * 8);
}
float3 Arc(float d, float3 hue) { return saturate(1 - d / 0.02) * 6 + hue * (1.5 * exp(-d * 25) + 0.3 * exp(-d * 6)); }
float3 Lightning(float2 uv, float t, float3 hue)                         // hue 0.25, 0.45, 1
{
    int seed = (int)floor(t * 12); float y = uv.y * 2 - 1;
    float start = 0.25 + 0.4 * HashInt1(seed).x, along = (uv.x - start) / 0.35;      // one branch
    float side = HashInt1(seed).y > 0.5 ? 0.5 : -0.5;
    float b = abs(y - BoltY(start, seed) - side * along - 0.4 * BoltY(uv.x, seed + 500) * saturate(along * 6));
    float3 col = max(Arc(abs(y - BoltY(uv.x, seed)), hue), Arc(b, hue) * saturate(1 - along) * step(0, along));
    return col * saturate(4 - abs(y) * 4) * exp(-3 * frac(t * 12));
}
```

Core half width 0.02: at least 1.5 pixels. Straight pieces make it lightning; smooth noise looks like a wet string. Sky bolt: one shape, two flashes 0.1 s apart, with a Directional Light flash.

**Plasma beam**: laser, core 0.2 wide, halo × `Fbm(float2(x * 2 - t * 3, y * 2), 4, 0.5) * 2`, two BoltY lines around it. Plasma ball: orb in [spells](magic-spells.md).

**Thruster**: cone or crossed quads, x = 0 at the nozzle, y = -1 to 1

```hlsl
float n = Fbm(float2(x * 3 - t * 6, y * 2.5), 3, 0.5) - 0.5, width = lerp(0.75, 0.08, pow(x, 0.7));
float body = saturate(1.15 - abs(y) / width - n * 1.8 * x) * (1 - smoothstep(0.55, 1, x + n * 0.5));
float diamonds = pow(0.5 + 0.5 * cos(x * 40), 4) * exp(-pow(abs(y) / (width * 0.45), 2) - x * 3);
float3 col = lerp(float3(0.05, 0.25, 1), float3(0.75, 0.9, 1), body * body) * body * 2.5 + float3(1, 0.75, 0.5) * diamonds * 4;
```

**What goes wrong**: glowing sausage (core over 15 % of the width); visible quad edge (halo not 0 there).

[Heat haze](particle-trails.md), [brightness](../shader-authoring/look-values.md). Code rendered outside Unity.
