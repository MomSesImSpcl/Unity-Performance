# Flame, smoke and explosion material

Unity 6.7. Open for flames, magic fire, smoke, fireballs. Timing: [campfire](../particle-recipes/campfire.md), [smoke](../particle-recipes/smoke-exhaust.md), [explosion](../particle-recipes/explosion.md).

**Start from**: UrpParticle in [templates](../shader-authoring/templates.md) or template **Particle Unlit**. All functions return straight color and alpha, as its `EffectColor` expects; premultiplied blending: rgb × alpha. Realistic smoke: [flipbook](../shader-techniques/flipbooks.md).

**Flame on a quad**, twice as high as wide, foot at uv.y 0, `_Additive` 0.4

```hlsl
float3 FireRamp(float heat)  // dark red to pale yellow
{
    float3 c = lerp(float3(0.5, 0.02, 0), float3(1, 0.25, 0.01), smoothstep(0, 0.45, heat));
    return lerp(c, float3(1, 0.6, 0.14), smoothstep(0.4, 0.9, heat)) * lerp(1, 3, heat * heat);
}
float4 Flame(float2 uv, float t, float seed)
{
    float2 p = float2((uv.x - 0.5) * 2, uv.y);
    p.x += (GradientNoise(float2(seed * 17, p.y * 1.5 - t * 1.4)) - 0.5) * 1.4 * p.y;   // tip sways
    float2 q = float2(p.x * 2.5 + seed * 17, p.y * 2.2 - t * 1.8);   // noise rises
    float n = Fbm(q + (GradientNoise(q * 1.5 + 9 - float2(0, t)) - 0.5) * 0.9, 4, 0.5) - 0.5;
    float width = 0.62 * sqrt(saturate(p.y * 6)) * (1 - p.y);   // round foot, thin tip
    float heat = saturate((width - abs(p.x)) * 1.8 + n * (0.5 + 2.5 * p.y));   // tip tears apart
    return float4(FireRamp(heat), smoothstep(0, 0.12, heat) * saturate(4 - 4 * p.y));
}
```

Candle: noise and sway × 0.3, width 0.35, blue foot `lerp(color, float3(0.05, 0.2, 1), saturate(1 - uv.y * 7))`. Magic fire: other [three colors](magic-spells.md). Cartoon: `floor(heat * 3) / 3`. Add a warm Point Light, ± 12 % at 8 Hz noise.

**Round smoke**: density a second time toward the light

```hlsl
float Density(float2 p, float age, float seed)   // p -1..1, age 0..1
{
    float n = Fbm(float3(p * 2.2, age * 1.2 + seed * 10), 4, 0.55) - 0.5;
    return max((1 - length(p) / lerp(0.5, 1, age) + n * 1.8 - 0.35 * age) * 1.6, 0);
}
float4 Smoke(float2 p, float age, float seed, float2 toLight)
{
    float a = 1 - exp(-3 * Density(p, age, seed)), lit = exp(-1.6 * Density(p + toLight * 0.18, age, seed));
    return float4(lerp(float3(0.05, 0.055, 0.08), float3(0.85, 0.78, 0.7), lit), a * (1 - age * age));
}
```

`toLight = normalize(mul((float3x3)UNITY_MATRIX_V, lightDir).xy)`, then turned by the particle's rotation: `float2(c * x - s * y, s * x + c * y)`. Add to the template the [vertex streams](../particle-authoring/vertex-streams.md) AgePercent (age), StableRandom.x (seed), Rotation. Black smoke: colors × 0.15. Steam: alpha × 0.4.

**Six-way lighting** for baked smoke sheets: Create > Shader Graph > URP > **Six Way Shader Graph** (maps: right, top, back, opacity; left, bottom, front, glow). VFX Graph: Material Type **Six-Way Smoke Lit**.

**Fireball**, age 0 to 1 in 0.4 to 0.6 s, 6 to 8 turned copies

```hlsl
float2 s = p / (0.35 + 0.6 * (1 - pow(1 - age, 4)));   // full size after a quarter
float n = Fbm(float3(s * 1.8, 1.2 * age + seed * 10), 5, 0.5) - 0.5;
float heat = saturate(0.8 + n * 2.6 - 1.5 * age - 0.3 * length(s));
float a = saturate((1 - length(s) + n * 1.2) * 4) * (1 - smoothstep(0.6, 1, age));
float3 col = lerp(0.02, 0.15, n + 0.5) + FireRamp(heat) * smoothstep(0, 0.3, heat);   // dark smoke
```

**What goes wrong**: white fire (stacked additive layers); smoke like cotton wool (no light side); hard cut at the ground ([soft fade](../shader-authoring/particles-vfx.md): Depth Texture Mode After Opaques).
