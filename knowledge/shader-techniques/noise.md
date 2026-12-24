# Choose and combine noise fields

Unity 6.7. Open for clouds, smoke, fire, marble, rust, cracks, organic motion. Copy-ready functions (`ValueNoise`, `GradientNoise`, `Voronoi`, `Fbm`, `HashInt2`; input = position in cells, output 0 to 1) are in ShaderNoise.hlsl: [templates](../shader-authoring/templates.md). Hash rules: [procedural math](../shaders/hlsl-procedural-math.md); `frac(sin(...))` differs between GPUs.

| Look | Field |
| --- | --- |
| Soft blobs, stains, fog | Value or Gradient, 3 to 5 octaves |
| Cells, scales, pebbles, foam | Voronoi F1 (distance to the nearest point) |
| Cracks, veins, leaf ribs | Voronoi F2 - F1: `1 - smoothstep(0, 0.06, v.y - v.x)` |
| Lightning, ridges, marble veins | `pow(1 - abs(2 * n - 1), 4)` |
| Smoke, liquid, wood | domain warp |
| Swirling motion of UVs or particles | curl |

**Octaves** (each one twice as fine, half as strong). Divide by the sum of the weights, otherwise three octaves with 0.5, 0.25, 0.125 end at 0.875 and thresholds shift with the octave count.

```hlsl
float FbmNoise(float2 p, int octaves)
{
    float sum = 0, total = 0, weight = 1;
    for (int i = 0; i < octaves; i++)
    {
        sum += weight * ValueNoise(p); total += weight; weight *= 0.5;
        p = float2(1.6 * p.x - 1.2 * p.y, 1.2 * p.x + 1.6 * p.y) + 17.3;  // x2 and turned: hides the grid
    }
    return sum / total;                                                    // 0..1, most values 0.2 to 0.8
}

float Warped(float2 p, float strength)          // 0 plain, 1 smoke, 3 marble
{
    float2 w = float2(FbmNoise(p, 3), FbmNoise(p + 5.2, 3)) - 0.5;
    return FbmNoise(p + w * strength, 4);
}

float2 Curl(float2 p)                           // flow without sources: swirls, never piles up
{
    float e = 0.05;
    return float2(ValueNoise(p + float2(0, e)) - ValueNoise(p - float2(0, e)),
                  ValueNoise(p - float2(e, 0)) - ValueNoise(p + float2(e, 0))) / (2 * e);
}
```

**Stretch before use**: octaves average out, so black and white never appear. `saturate((n - 0.25) / 0.5)`, or `smoothstep(0.4, 0.6, n)` for clear shapes.

**Graph nodes: scale and real range**

| Node | Scale | Values | Remap In Min Max |
| --- | --- | --- | --- |
| Simple Noise | already 3 octaves; largest blobs = Scale / 4 per UV. Default 500 is far too fine, start 20 to 40 | maximum 0.875, 98 % in 0.17 to 0.70 | (0.15, 0.75) |
| Gradient Noise | cells per UV, default 10 | -0.08 to 1.07, 98 % in 0.05 to 0.96 | (0.1, 0.9), Saturate |
| Voronoi | Cell Density 5; Angle Offset 2 | Out: F1, 0 to about 0.9 | (0, 0.8) |

Voronoi has no border output; its Cells output is a flat value per cell, at Angle Offset 2 only 0.5 to 1. For cracks use the HLSL function. 3D noise in a graph needs a Custom Function.

**Animation**: adding time to both axes only slides the picture. Changing in place: 3D noise `ValueNoise(float3(p, time * 0.3))`, or two layers moving in different directions and multiplied. Voronoi: animate Angle Offset.

**Seamless tile**: take the lattice cell modulo the period before hashing. `frac` of the input shows a cut.

**What goes wrong**: gray soup (stretch missing); square grid visible (one octave, no turn); flicker in the distance (noise finer than 2 pixels, fade it); stored noise too dark (texture imported as sRGB).

[Masks](masks.md), [erosion](erosion.md), [normals from noise](normals.md).

Sources: Shader Graph 17.7 `SimpleNoiseNode.cs`, `GradientNoiseNode.cs`, `VoronoiNode.cs` (ranges evaluated from their code); [fBm](https://thebookofshaders.com/13/).
