# Underwater view, caustics and light shafts

Unity 6.7 / URP 17.7. Underwater = color that disappears with distance, light patterns on the ground, shafts from above, slow particles.

- **HDRP** Water Surface: **Underwater** and **Caustics**, a collider as Volume Bounds.
- **URP**: Shader Graph sample Production Ready Shaders: `DecalWaterCaustics` (needs the renderer feature **Decal**) and the full-screen graph `PostProcessUnderwater`.

**Caustics**: decal over the pool, or in the ground material. **World** XZ, 1.5 to 3 cells per meter.

```hlsl
float Caustics(float2 p, float time)                    // p = posWS.xz * 2
{
    float2 w = float2(GradientNoise(p * 0.8 + time * 0.25), GradientNoise(p * 0.8 + 7 - time * 0.2)) - 0.5;
    float a = Voronoi(p + w * 0.7 + time * float2(0.10, 0.06), 1).x;
    float b = Voronoi(p * 1.13 - w * 0.7 - time * float2(0.07, 0.11) + 3.3, 1).x;
    return pow(saturate(min(a, b) * 1.25), 4);
}
```

Emission += pattern × light color × ground color × 1.5 × `saturate(depth * 4)` × `exp(-0.5 * depth)` × `saturate(normalWS.y)`. Depth = water level minus point height.

**Water fog**: full-screen pass, scene position from [depth](../shader-techniques/depth.md). Only the part of the view ray **inside** the water counts.

```hlsl
float MetersInWater(float3 cameraWS, float3 pointWS, float level)
{
    float a = cameraWS.y - level, b = pointWS.y - level;
    float low = min(a, b), high = max(a, b);
    return distance(cameraWS, pointWS) * (high <= 0 ? 1 : low >= 0 ? 0 : -low / (high - low));
}
float3 Underwater(float3 scene, float3 cameraWS, float3 pointWS, float level, float2 pixel, float3 L, float time)
{
    float m = MetersInWater(cameraWS, pointWS, level);
    float3 through = exp(-_Density.rgb * m), dir = normalize(pointWS - cameraWS);
    float3 fog = _FogColor.rgb * exp(-0.08 * max(level - cameraWS.y, 0)) * (0.7 + 0.5 * dir.y);
    float shaft = 0, jitter = InterleavedGradientNoise(pixel, 0);
    for (int i = 0; i < 12; i++)
    {
        float t = (i + jitter) / 12 * min(m, 20);
        float3 p = cameraWS + dir * t;
        float2 top = p.xz - L.xz / L.y * (p.y - level);             // where this light came through the surface
        shaft += smoothstep(0.5, 0.8, GradientNoise(top * 1.2 + time * 0.1)) * exp(-0.12 * t);
    }
    return scene * through + fog * (1 - through) + fog * shaft / 12 * _Shafts * saturate(m);
}
```

| Water | _Density per meter | _FogColor |
| --- | --- | --- |
| Tropical | 0.35 0.07 0.04 | 0.02 0.28 0.34 |
| Lake | 0.45 0.15 0.22 | 0.03 0.14 0.10 |
| Murky | 1.2 0.8 0.9 | 0.08 0.10 0.05 |

`_Shafts` 3 to 5, 0 for a camera above the water; L points to the light.

**Distortion**: screen UV + noise × 0.01 to 0.02, 3 waves over the screen, 0.3 per second. **Waterline** with the camera half in the water: the near-plane point of each pixel decides, `under = step(nearPointWS.y, level + wave)`, plus a dark band 2 % high at the edge.

**What goes wrong**
- Uniform blue tint: distance missing. Red must go first.
- Sky stays clear from below: the far plane counts as distance; do not skip empty pixels.
- Pattern slides with the camera: object or screen position instead of world position.

[Water](water.md), [full-screen pass](../shader-authoring/fullscreen.md).

Sources: Shader Graph 17.7 Production Ready Shaders; HDRP 17.7 `water-underwater-view.md`, `water-caustics-in-the-water-system.md`.
