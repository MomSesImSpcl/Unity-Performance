# Cloth and leather: denim, silk, velvet, wool, lace

Unity 6.7 / URP 17.7. Lit, Metallic 0. Cloth is recognized by three things: thread pattern, highlight shape and folds (from the mesh or a normal map).

**Start**: HDRP: Create > Shader Graph > From Template > **Fabric Cotton Wool** or **Fabric Silk**; finished examples in the sample Material Samples (scenes Fabric, Stacklit). URP has no fabric target: Lit graph plus the lobes in [directional highlights](directional-highlights.md).

```hlsl
// p = uv * threads. x: 1 = lengthwise thread on top, y: roundness of the thread, z: -1..1 across it
float3 Weave(float2 p, float over, float total, float shift)
{
    float2 cell = floor(p), f = frac(p) - 0.5;
    bool top = frac((cell.x + cell.y * shift) / total + 0.001) < over / total;
    float a = top ? f.x : f.y;
    return float3(top, sqrt(saturate(1 - 3.6 * a * a)), a * 2);
}
float Knit(float2 p)                                       // height; p = uv * float2(16, 20)
{
    float s = abs(frac(p.x) - 0.5);
    float2 q = float2((s - 0.25) * 2.1, (frac(p.y + 1.1 * s) - 0.5) * 1.05);
    return sqrt(saturate(1 - 3.2 * dot(q, q)));
}
```

| Cloth | Pattern (threads per visible width) | Color and light |
| --- | --- | --- |
| Linen, canvas | `Weave(uv * 40, 1, 2, 1)` | color × lerp(0.6, 1, y); Smoothness 0.1 |
| Denim | `Weave(uv * 50, 3, 4, 1)` | below |
| Silk, satin | `Weave(uv * 60, 4, 5, 2)`, barely visible | Smoothness 0.4 + stretched highlight, soft folds |
| Velvet | none; pile direction: noise of 3 per width tilts N by 0.8 | dark base (0.12 0.01 0.03) + Sheen (1 0.15 0.22) |
| Wool, knit | `Knit`, normal from height 0.02 | color × lerp(0.25, 1, height) + Sheen, roughness 0.5 |

**Denim**: blue lengthwise threads, white cross threads, faded where it rubs
```hlsl
float3 w = Weave(uv * 50, 3, 4, 1);
float dye = 0.6 * ValueNoise(uv * float2(50, 4)) + 0.5 * Fbm(uv * 2, 3, 0.5) - 0.15;
float3 blue = lerp(float3(0.03, 0.06, 0.16), float3(0.16, 0.24, 0.40), saturate(dye + _Fade));
baseColor = lerp(0.45, blue, w.x) * lerp(0.55, 1, w.y);
normalTS = normalize(float3(w.x * w.z, (1 - w.x) * w.z, 3));
```

**Leather**: irregular cells, dark matte pores, worn edges lighter and smoother
```hlsl
float2 q = uv * 18;                                        // 60 for fine leather
q += (float2(ValueNoise(q * 0.7), ValueNoise(q * 0.7 + 9)) - 0.5) * 0.9;
float3 v = Voronoi(q, 1);
float grain = smoothstep(0.02, 0.35, v.y - v.x);           // also the height, 0.006
baseColor = float3(0.30, 0.12, 0.05) * lerp(0.35, 1, grain) * lerp(0.7, 1.25, Fbm(uv * 3, 3, 0.5));
smoothness = lerp(0.2, 0.5, grain);
```

**Lace**: Alpha Clipping, Render Face **Both**
```hlsl
float2 g = abs(frac(float2(uv.x + uv.y, uv.x - uv.y) * 25) - 0.5), c = frac(uv * 4) - 0.5;
float r = length(c), a = atan2(c.y, c.x), petal = 0.36 * (0.72 + 0.28 * cos(6 * a));
float rib = 1 - smoothstep(0.02, 0.06, abs(frac(a * 1.9099) - 0.5) * r);
alpha = r < petal ? rib : smoothstep(0.36, 0.42, max(g.x, g.y));
alpha = max(alpha, 1 - smoothstep(0.015, 0.03, abs(r - petal)));
```

**What goes wrong**: moire far away (fade the pattern to its mean below 2 pixels per thread); silk set to Metallic; velvet bright in the middle, dark at the edge (Sheen missing). Moving cloth: [vertex work](../shader-techniques/vertex-deformation.md).

Sources: HDRP 17.7 `fabric-master-stack-reference.md`, Material Samples.
