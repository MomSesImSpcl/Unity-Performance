# Status looks on a sprite: poisoned, enchanted, gold, petrified, shocked, burning, cursed

Start: Sprite Unlit or Sprite Custom Lit, one Custom Function `Look` and a Float `_Look`, `_Amount` 0 to 1. For characters and items that change their state without new art. Freeze and dissolve: [sprite surface](sprite-surface.md). Hit flash, gray, damage tint: [sprite color](sprite-color.md).

All looks follow one plan: the brightness `l` of the art goes through a new dark and light color, so eyes, folds and shading stay readable, and one moving pattern lies on top.

```hlsl
// c art color (linear), l = dot(c, float3(0.2126, 0.7152, 0.0722)), t seconds
// p = localUV * sprite size in units: the pattern has the same grain on a small and a large sprite
float3 Ramp(float l, float3 dark, float3 light) { return lerp(dark, light, saturate(l)); }

float3 Poison(float3 c, float l, float2 p, float t)
{
    float b = GradientNoise(p * 7 + float2(sin(t + p.y * 6) * 0.15, -t * 0.7));
    return Ramp(l * 1.6, float3(.02, .1, .01), float3(.35, .95, .1)) + float3(.25, .5, .02) * smoothstep(.62, .72, b);
}
float3 Enchanted(float3 c, float l, float2 p, float t)
{
    float n = GradientNoise(p * 4 + float2(0, -t * 0.5)), b = GradientNoise(p * 3 + n * 0.8 + t * 0.15);
    return c * 0.8 + (0.25 + l) * lerp(float3(.45, .05, 1), float3(.05, .5, 1), b) * smoothstep(.35, .8, n + b * 0.4);
}
float3 Gold(float3 c, float l, float2 p, float t)
{
    float b = saturate(l * 1.5), shine = smoothstep(.06, 0, abs(frac((p.x + p.y) * 0.4 - t * 0.35) - .5));
    return Ramp(b * b * (3 - 2 * b), float3(.12, .045, .008), float3(1, .68, .18)) + 0.8 * smoothstep(.75, 1, b) + 0.5 * shine * b;
}
float3 Stone(float3 c, float l, float2 p, float t)
{
    float grain = GradientNoise(p * 9), crack = smoothstep(.07, 0, abs(GradientNoise(p * 2.5) - .5));
    return Ramp(l * 1.3, .06, .5) * (0.7 + 0.6 * grain) * lerp(1, .35, crack);
}
float3 Shock(float3 c, float l, float2 p, float t)
{
    float bolt = abs(GradientNoise(p * 3 + fmod(floor(t * 12), 97) * 7.3) - .5);   // a new pattern 12 times per second
    return c * 0.7 + l * float3(.05, .2, .4) + float3(.4, .9, 1.6) * smoothstep(.045, 0, bolt);
}
float3 Burning(float3 c, float l, float2 p, float t)
{
    float b = GradientNoise(p * 5 + float2(0, -t * 1.5));
    return Ramp(l * 1.2, float3(.15, .01, 0), float3(1, .35, .04)) + float3(1.6, .5, .05) * smoothstep(.55, .8, b) * (0.4 + l);
}
float3 Cursed(float3 c, float l, float2 p, float t)
{
    float n = GradientNoise(p * 4 + float2(0, -t * 0.5));
    return Ramp(l, float3(.01, 0, .03), float3(.12, .04, .22)) + float3(.25, .05, .45) * smoothstep(.6, .85, n);
}
```

**Let the look grow from the hit.** The same line for every look; `origin` in the units of `p`, `reach` = distance from there to the far end of the sprite. `_Amount` 0 to 1 in 0.4 s, back in 0.6 s.

```hlsl
float Spread(float2 p, float2 origin, float reach, float amount, float n)
{
    return smoothstep(0, 0.15, amount * 1.5 - 0.175 - distance(p, origin) / reach - (n - 0.5) * 0.35);
}
c = lerp(c, Poison(c, l, p, t), Spread(p, origin, reach, _Amount, GradientNoise(p * 6)));
```

**Line boil** (hand-drawn picture that seems redrawn): move the UV by noise whose offset jumps instead of flowing. 5 texels, 8 times per second; needs 5 empty texels around the art.

```hlsl
float k = fmod(floor(t * 8), 97);   // stays small: after an hour of play a float would only move in visible steps
uv += (float2(GradientNoise(p * 7 + k * 17.3), GradientNoise(p * 7 + 40 + k * 9.1)) - 0.5) * 5 * texel;
```

- `GradientNoise` (0 to 1): [ShaderNoise.hlsl](../../templates/shaders/ShaderNoise.hlsl), copied next to the shader. On phones a noise texture (Repeat, mips, sRGB **off**) in its place; four different noises fit into R, G, B and A.
- **Looks that are never on together**: a branch on a material value, not one keyword each. Eight effects in one shader, all off, cost 0.026 ms per full screen instead of 0.013 for the plain sprite with `[branch] if (_Amount > 0)`, and 0.071 ms as `lerp` by the amount ([numbers](../../numbers/sprite-shaders.md#eight-effects-in-one-shader-all-switched-off)). Texture reads inside such a branch need `SAMPLE_TEXTURE2D_LOD` or `_GRAD`.
- Tell states apart by motion and pattern too, not only by color: poison and burn look alike to players with a red-green weakness. Add an icon.
- With 2D lights the look darkens with the lights: glowing parts go the [emission route](sprite-lighting.md).
- Many sprites in different states: [values per sprite](../shader-authoring/sprites-atlases.md).
