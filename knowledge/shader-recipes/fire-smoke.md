# Flame, smoke and explosion material

Unity 6.7. Open for candle and torch flames, magic fire, smoke that looks round, fireballs. Emission and timing: [campfire](../particle-recipes/campfire.md), [smoke](../particle-recipes/smoke-exhaust.md), [explosion](../particle-recipes/explosion.md).

**Start from**: UrpParticle in [templates](../shader-authoring/templates.md) or template **Particle Unlit**, blend One OneMinusSrcAlpha. Ready effects: Flames and Smoke in the VFX Graph sample Visual Effect Graph Additions. Close, realistic smoke: [flipbook](../shader-techniques/flipbooks.md).

**Flame on a quad**, foot at uv.y 0

```hlsl
float3 FireRamp(float heat)                                              // dark red, orange, pale yellow
{
    float3 c = lerp(float3(0.5, 0.02, 0), float3(1, 0.25, 0.01), smoothstep(0, 0.45, heat));
    return lerp(c, float3(1, 0.75, 0.25), smoothstep(0.4, 0.9, heat)) * lerp(1, 4, heat * heat);
}
float4 Flame(float2 uv, float t, float seed)
{
    float2 p = float2((uv.x - 0.5) * 2, uv.y), q = float2(p.x * 2.5 + seed * 17, p.y * 1.8 - t * 1.6);   // noise rises
    float n = Fbm(q + (GradientNoise(q * 1.5 + 9 - float2(0, t)) - 0.5) * 0.9, 4, 0.5) - 0.5;
    float width = 0.62 * sqrt(saturate(p.y * 6)) * (1 - p.y);            // round foot, thin tip
    float heat = saturate(1 - abs(p.x) / max(width, 1e-3) + n * (0.6 + 3.2 * p.y) - 0.15 * p.y);   // tip tears apart
    float a = smoothstep(0, 0.12, heat);
    return float4(FireRamp(heat) * a, a * 0.6);
}
```

Candle: noise × 0.3, width 0.35, blue foot. Magic fire: other [three colors](magic-spells.md). Cartoon: `floor(heat * 3) / 3`. Add a warm Point Light, intensity ± 12 % at 8 Hz noise.

**Smoke that looks round**: ask the density a second time toward the light

```hlsl
float Density(float2 p, float age, float seed)                           // p -1..1, age 0..1
{
    float n = Fbm(float3(p * 2.2, age * 1.2 + seed * 10), 4, 0.55) - 0.5;
    return max((1 - length(p) / lerp(0.5, 1, age) + n * 1.8 - 0.35 * age) * 1.6, 0);   // grows, then tears open
}
float4 Smoke(float2 p, float age, float seed, float2 toLight)
{
    float a = 1 - exp(-3 * Density(p, age, seed)), lit = exp(-1.6 * Density(p + toLight * 0.18, age, seed));
    return float4(lerp(float3(0.05, 0.055, 0.08), float3(0.85, 0.78, 0.7), lit) * a, a) * (1 - age * age);
}
```

`toLight = normalize(mul((float3x3)UNITY_MATRIX_V, lightDir).xy)`, turned back by the particle's rotation. age and seed: AgePercent and StableRandom.x as [vertex streams](../particle-authoring/vertex-streams.md). Black smoke: colors × 0.15. Steam: dark color 0.5, alpha × 0.4.

**Six-way lighting** for baked smoke sheets, URP and HDRP: Create > Shader Graph > URP > **Six Way Shader Graph**. Map A: right, top, back, opacity; map B: left, bottom, front, glow. VFX Graph: Material Type **Six-Way Smoke Lit**.

**Fireball**, age 0 to 1 in 0.4 to 0.6 s, 6 to 8 turned copies

```hlsl
float2 s = p / (0.35 + 0.6 * (1 - pow(1 - age, 4)));                     // nearly full size after a quarter of the time
float n = Fbm(float3(s * 1.8, 1.2 * age + seed * 10), 5, 0.5) - 0.5;
float heat = saturate(0.8 + n * 2.6 - 1.5 * age - 0.3 * length(s));
float a = saturate((1 - length(s) + n * 1.2) * 4) * (1 - smoothstep(0.6, 1, age));
float3 col = lerp(0.02, 0.15, n + 0.5) + FireRamp(heat) * smoothstep(0, 0.3, heat);   // dark smoke where the heat is gone
```

**What goes wrong**: fire turns white (stacked additive layers); smoke like cotton wool (no light side); hard cut at the ground ([soft fade](particle-trails.md)).

Code rendered outside Unity.
