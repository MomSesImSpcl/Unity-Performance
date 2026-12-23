# Slash, trail, shockwave, heat haze, impact cracks

Unity 6.7 / URP 17.7. Open for the material of sword slashes, ribbons, pressure waves, hot air, ground cracks, splashes. Vertex streams, soft fade, frame blending, blend modes: [particle shaders](../shader-authoring/particles-vfx.md). [Fire and smoke](fire-smoke.md).

**Start from**: UrpParticle in [templates](../shader-authoring/templates.md) or template **Particle Unlit**.

**Sword slash** on an arc mesh: u along the swing, v = 1 at the tip of the blade, 0.12 to 0.25 s. [Slash effect](../particle-recipes/sword-slash.md)

```hlsl
float3 Slash(float2 uv, float age, float3 hue)                           // additive; age 0..1
{
    float head = lerp(0.15, 1.35, 1 - pow(1 - age, 3)), behind = head - uv.x;   // runs out over the end
    float tail = saturate(1 - behind / 0.75) * smoothstep(0, 0.02, behind);   // sharp front, long fade
    float n = GradientNoise(float2(uv.x * 3, uv.y * 14)) - 0.5;               // streaks along the swing
    float body = smoothstep(0.25, 0.75, saturate(uv.y * 1.3 - behind * 0.9) * tail * 1.6 + n * 0.9 * behind + 0.15 * tail)
               * tail * smoothstep(1, 0.95, uv.y);
    float edge = exp(-pow((uv.y - 0.93) / 0.05, 2)) * tail * tail;   // white line of the blade
    return (lerp(hue, 1, 0.5 * body * body) * body * 2 + edge * 4) * (1 - 0.5 * age);
}
```

Heavy weapon: 0.3 s, a second darker arc 0.05 s later. Toon: `step(0.5, body)`.

**Trail**: Trail Renderer, Time 0.2 to 0.4 s, Texture Mode Stretch, gradient alpha 1 to 0 (vertex color). `v = abs(uv.y * 2 - 1)`; `core = exp(-v * v * 30)`, `halo = (1 - v) * (1 - v)`, `torn = saturate(1.4 - age * 1.2 + (n - 0.5) * 2 * age)` with `n = Fbm(float2(uv.x * 4 - t * 2, uv.y * 3), 3, 0.5)`, age = distance from the head. Color `(core * 3 + lerp(hue, hue2, age) * halo) * torn * vertexColor.a`. Head at the wrong end: `1 - uv.x`. [Ribbons](../particle-techniques/trails-ribbons.md).

**Shockwave and heat haze**: Transparent, Alpha 1, Opaque Texture on

```hlsl
float2 p = uv * 2 - 1; float r = max(length(p), 1e-4);                   // wave: age 0..1 in 0.3 s
float x = (r - 0.95 * (1 - pow(1 - age, 3))) / lerp(0.22, 0.05, age), ring = exp(-x * x) * (1 - age) * step(r, 1);
float3 wave = SampleSceneColor(screenUV - p / r * ring * 0.03) + ring * saturate(x + 0.5) * float3(0.28, 0.35, 0.42);
// haze: two noises that rise, strongest in the middle
float2 h = float2(GradientNoise(uv * 5 - float2(0, t * 1.2)), GradientNoise(uv * 5 + 7 - float2(0, t * 0.9))) - 0.5;
float3 haze = SampleSceneColor(screenUV + h * 0.012 * smoothstep(1, 0.3, r));
```

More than 0.03 of the screen looks like jelly. 2D Renderer: Camera Sorting Layer Texture. Shipped: graph Distortion, sample Particle Shaders. [Ring timing](../particle-techniques/bursts-shockwaves.md).

**Impact cracks**: decal or quad on the ground, grow = 0 to 1 in 0.12 s

```hlsl
float2 p = (uv - 0.5) * 2; float r = length(p);
float reach = grow * (0.45 + 0.6 * GradientNoise(p / max(r, 1e-3) * 3)) + 1e-3, fade = saturate(1 - r / reach);   // uneven outline
float3 v = Voronoi(p * 3.5 + 5, 1);
float d = v.y - v.x - 0.2 * fade, hole = SdfFill(d) * (r < reach), glow = exp(-max(d, 0) * 8) * fade;             // wide in the middle
```

Hot cracks: hole (1, 0.25, 0.03) × 3 and glow × 0.4, fading in 1.5 s; the black crack stays 5 s. Splash: [liquid effect](../particle-recipes/liquids.md) with [water](water.md) colors.

**What goes wrong**: slash is a gray fan (white over the whole width); black rectangle (Opaque Texture off).

Code rendered outside Unity.
