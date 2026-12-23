# Gems, crystals and ice

Unity 6.7 / URP 17.7. Facets need hard edges in the mesh or in the formula. A smooth ball with a tint is never a gem.

| Object | Build |
| --- | --- |
| Cut gem: diamond, ruby | `Gem` below: follows the light through the stone; hero objects |
| Many small gems | flat-shaded mesh, opaque Lit, Metallic 1, Smoothness 0.95, gem color; a cubemap with small bright lights |
| See-through crystal | flat-shaded mesh, `Refracted()` with strength 0.3 → Emission, Base Color black, × absorption; [reflection and refraction](../shader-techniques/reflection-refraction.md) |
| Ice | layers below, or graph **IceShader** in the Shader Graph sample Production Ready Shaders |

Reflection node: In = **Negate**(View Direction); without Negate the reflections point inwards.

**Cut gem**: cube mesh, opaque, ray in object space × 2.4 (`BoxRay` in [ray marching](../shader-techniques/raymarching.md)). First `Cut(p, d, t, nIn, nOut)`: discard if `t.x > t.y`, start at `p + d * t.x` with `n = nIn`.

```hlsl
float4 Facet(int i)                                              // brilliant cut: 26 planes, normal and distance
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
    for (int b = 0; b < 6; b++)                                  // inner reflections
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

`Sky(dir)` = a cubemap sample at LOD 0 with the direction in world space. Sparkle comes from this cubemap: dark, with 10 to 20 small lights of brightness 2 to 4. An even sky gives gray glass.

| Stone | ior | density | dispersion |
| --- | --- | --- | --- |
| Diamond | 2.42 | 0.02 | 0.04 |
| Ruby | 1.77 | 0.05 2.2 1.8 | 0.01 |
| Sapphire | 1.77 | 2.4 1.1 0.06 | 0.01 |
| Emerald | 1.58 | 2.2 0.12 1.2 | 0.01 |
| Amethyst | 1.55 | 0.5 0.95 0.12 | 0.01 |
