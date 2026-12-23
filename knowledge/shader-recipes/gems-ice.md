# Gems, crystals and ice

Unity 6.7 / URP 17.7. Facets need hard edges. A smooth tinted ball is never a gem.

| Object | Build |
| --- | --- |
| Cut gem, seen close | `Gem` below: follows the light through the stone |
| Many small gems | flat-shaded mesh, Lit, Metallic 1, Smoothness 0.95 |
| See-through crystal | flat-shaded mesh, `Refracted()` with strength 0.3 × absorption → Emission, Base Color black: [refraction](../shader-techniques/reflection-refraction.md) |
| Ice | layers below, or **IceShader** (sample Production Ready Shaders) |

Reflection and Refract nodes: In = **Negate**(View Direction).

**Cut gem**: cube mesh, object-space ray × 2.4 (`BoxRay`, [ray marching](../shader-techniques/raymarching.md)). First `Cut(p, d, t, nIn, nOut)`: discard if `t.x > t.y`, call `Gem` with `p + d * t.x` and `nIn`.

```hlsl
float4 Facet(int i)                          // 26 planes: normal, distance
{
    if (i == 0) return float4(0, 1, 0, 0.42);
    if (i == 25) return float4(0, -1, 0, 1);
    float3 row = i < 9 ? float3(1.15, 0.80, 0) : i < 17 ? float3(0.62, 0.90, 0.5) : float3(-0.92, 0.70, 0.25);
    float a = (i + row.z) * PI / 4;
    return float4(normalize(float3(cos(a), row.x, sin(a))), row.y);
}
void Cut(float3 p, float3 d, out float2 t, out float3 nIn, out float3 nOut)
{
    t = float2(-100, 100); nIn = nOut = 0;
    for (int i = 0; i < 26; i++)
    {
        float4 f = Facet(i);
        float s = dot(f.xyz, d), h = (f.w - dot(f.xyz, p)) / s;
        if (s < 0) { if (h > t.x) { t.x = h; nIn = f.xyz; } }
        else if (s > 1e-4 && h < t.y) { t.y = h; nOut = f.xyz; }
    }
}
float3 Gem(float3 p, float3 d, float3 n, float ior, float3 density, float dispersion)
{
    float f0 = pow((ior - 1) / (ior + 1), 2), f = f0 + (1 - f0) * pow(1 - saturate(dot(-d, n)), 5);
    float3 sum = f * Sky(reflect(d, n)), light = 1 - f;
    d = refract(d, n, 1 / ior);
    for (int b = 0; b < 6; b++)
    {
        float2 t; float3 nIn; Cut(p, d, t, nIn, n);
        p += d * t.y; light *= exp(-density * t.y);
        float3 o = refract(d, -n, ior), s = (o - d) * dispersion;
        if (dot(o, o) > 0.01)
        {
            f = f0 + (1 - f0) * pow(1 - saturate(dot(o, n)), 5);
            sum += light * (1 - f) * float3(Sky(o - s).r, Sky(o).g, Sky(o + s).b);
            light *= f;
        }
        d = reflect(d, n);
    }
    return sum;
}
```

`Sky(dir)` = your cubemap, LOD 0, direction in world space. The sparkle comes from it: dark, with 10 to 20 small lights of brightness 2 to 4. An even sky gives gray glass.

| Stone | ior | density | dispersion |
| --- | --- | --- | --- |
| Diamond | 2.42 | 0.02 | 0.04 |
| Ruby | 1.77 | 0.05 2.2 1.8 | 0.01 |
| Sapphire | 1.77 | 2.4 1.1 0.06 | 0.01 |
| Emerald | 1.58 | 2.2 0.12 1.2 | 0.01 |
| Amethyst | 1.55 | 0.5 0.95 0.12 | 0.01 |

**Ice**: opaque Lit; cracks, cloud, bubbles at different depths, frost on top

```hlsl
float2 s = -viewTS.xy / max(viewTS.z, 0.3);
float3 v = Voronoi(uv * 2 + s * 0.1 + Fbm(uv * 3, 3, 0.5) * 0.6, 1), b = Voronoi(uv * 11 + s * 0.9, 1);
float cloud = smoothstep(0.45, 0.8, Fbm(uv * 3 + s * 0.6, 4, 0.5));
float white = 0.55 * (1 - smoothstep(0, 0.035, v.y - v.x)) + 0.35 * step(0.75, b.z) * step(b.x, 0.1);
float frost = smoothstep(0.55, 0.75, Fbm(uv * 6, 4, 0.5) + 0.35 * pow(1 - NdotV, 2));
color = lerp(float3(0.02, 0.16, 0.26), float3(0.30, 0.60, 0.72), cloud) + white * float3(0.7, 0.9, 1);
color = lerp(color, float3(0.55, 0.68, 0.75), 0.7 * frost);
baseColor = 0.55 * color;  emission = 0.25 * color;  smoothness = lerp(0.93, 0.45, frost);
```

Sources: Shader Graph 17.7 `RefractNode.cs`, sample IceShader.
