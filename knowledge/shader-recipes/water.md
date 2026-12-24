# Water: ocean, lake, river, waterfall, shore foam

Unity 6.7 / URP 17.7. Graph steps: [water overview](../authoring/shaders-water-refraction.md).

- **HDRP**: GameObject > Water > Surface; Volume override Water Rendering.
- **URP**: Shader Graph sample **Production Ready Shaders**: `WaterSimple_FoamMask`, `WaterLake`, `WaterStream`, `WaterStreamFalls`.

**Own water in URP**: Lit graph, Transparent, Workflow Mode Specular 0.02, Alpha 1, Smoothness 0.95, Base Color black.
1. **Waves** move the vertices (mesh cells 0.3 to 0.5 m): 3 to 5.
2. **Ripples**: two normal maps in world XZ, 0.45 and 0.17 repeats per meter, against each other at 0.4 and 0.1 UV/s, strength 0.2, gone from 8 to 80 m.
3. **Color** → Emission: `lerp(deep, refracted, exp(-float3(0.6, 0.12, 0.08) * b))`, deep = (0.004 0.03 0.045). `b = Behind(...)` along the view; Depth Texture on, Depth Texture Mode After Opaques: [depth](../shader-techniques/depth.md). [`Refracted(positionCS, posWS, N - float3(0, 1, 0), 0.2)`](../shader-techniques/reflection-refraction.md).
4. **Foam** last → Base Color, and Smoothness × (1 - foam).

```hlsl
// start: offset 0, normal (0,1,0), squeeze 1; normalize at the end; sum of sharp < 1
void Wave(float2 xz, float2 dir, float len, float height, float sharp, float time,
          inout float3 offset, inout float3 normal, inout float squeeze)
{
    dir = normalize(dir);
    float k = TWO_PI / len, f = k * dot(dir, xz) - sqrt(9.81 * k) * time, s = sin(f), c = cos(f);
    offset += float3(-dir.x * s * sharp / k, height * c, -dir.y * s * sharp / k);
    normal += float3(dir.x * k * height * s, -sharp * c, dir.y * k * height * s);
    squeeze -= sharp * c;    // small on crests
}
float ShoreFoam(float2 xz, float depth, float time)       // depth: posWS.y - SceneWorldPosition(screenUV).y
{
    float n = Fbm(xz * 2.5 + time * 0.2, 4, 0.5);
    float edge = 1 - smoothstep(0.02, 0.10, depth + (n - 0.5) * 0.12);
    float roll = frac(depth * 1.6 + time * 0.2 + (n - 0.5) * 0.5);   // run to the beach
    float lines = (1 - smoothstep(0, 0.16, roll)) * saturate(1.6 - depth * 4);  // sea: 4 -
    return saturate(max(edge, lines) * smoothstep(0.35, 0.65, n + edge * 0.25));
}
float Waterfall(float2 uv, float time)                    // 1 = white; uv.y 0 = foot
{
    float n = 0.6 * Fbm(float2(uv.x * 14, uv.y * 1.2 + time * 1.1), 4, 0.5)
            + 0.4 * Fbm(float2(uv.x * 30, uv.y * 2.1 + time * 1.5), 3, 0.5);
    float foot = 1 - smoothstep(0, 0.35, uv.y + 0.35 * (Fbm(float2(uv.x * 10, time * 2), 3, 0.5) - 0.5));
    return saturate(smoothstep(0.42, 0.62, n) * (1 - 0.45 * uv.y) + 1.1 * foot);
}
```

| Water | Waves: direction, length m, height m, sharp |
| --- | --- |
| Ocean | (1, 0.3) 14 0.32 0.26; (0.7, -0.7) 8.5 0.17 0.22; (0.9, 0.9) 5 0.09 0.20; (-0.3, 1) 2.9 0.045 0.16 |
| Lake, wind | (1, 0) 3 0.05 0.3; (0.2, 0.7) 2.5 0.04 0.3; (0.5, -0.5) 1.8 0.03 0.3 |
| Calm shore | (1, 0) 2.5 0.012 0.1; (0.2, 0.7) 1.7 0.008 0.1; (0.5, -0.5) 1.1 0.005 0.1 |

Crest foam (ocean): `1 - smoothstep(0.30, 0.62, squeeze)` × noise. Oily loops (ripples reflect the ground below the horizon): `R = reflect(-V, N); R.y = abs(R.y); N = normalize(V + R);`. Crest light: + (0.02 0.16 0.14) × wave height → Emission. **River**: [flow map](../shader-techniques/flow.md), slower at the banks.

**What goes wrong**: calm water looks choppy: wide highlights (narrow them to points), foam `lines` (use `edge` alone); foam grows at flat angles (`b` used); wrong normals (pass undisplaced XZ to the fragment); boats sink (same waves in C#).

Source: HDRP 17.7 `water.md`.
