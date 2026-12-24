# Wood, marble, granite and rock

Unity 6.7. Lit, Metallic 0. Brick, concrete, asphalt, sand, mud: [ground and masonry](ground-masonry.md).

**Start with a sample**: Package Manager > Shader Graph > Samples > **Production Ready Shaders**, graph **Rock**: large color projection, macro and micro detail, moss from above. For your own textures begin there. The formulas below need no texture; bake them to a texture if they cover much of the screen.

**In this order**
1. **Space**: a movable prop uses the object position × scale (Position node, Space Object), a cliff the world position. Curved or unwrapped shapes: [triplanar](../shader-techniques/mapping.md). Grain that swims when the object moves = world position on a prop.
2. **Large shapes** (rings, veins, cracks: 2 to 5 per object width) at full contrast, then grain at 0.2.
3. **Height** to the normal ([normals](../shader-techniques/normals.md)); the same height darkens recesses.
4. **Smoothness**: polished 0.85 to 0.9 flat, raw 0.15 to 0.3.

Noise functions: ShaderNoise.hlsl ([templates](../shader-authoring/templates.md)). `uv` 1 = object width; colors are linear.

**Wood**: rings around the trunk axis, cut lengthwise. `p` = object position, trunk along y, the plank slightly off the axis; end grain appears by itself where the cut runs across.

```hlsl
float3 q = float3(p.x + 0.35, p.y, p.z + p.x * 0.25);
float r = length(q.xz) * 14 + 2.2 * Fbm(float2(q.x * 3, q.y * 0.6), 3, 0.5);     // 14 rings per unit
float t = frac(r), ring = t < 0.8 ? t / 0.8 : (1 - t) / 0.2;                       // slow rise, hard edge
float fiber = ValueNoise(float2(p.x + p.z, p.y) * float2(160, 5));
baseColor = lerp(float3(0.55, 0.33, 0.16), float3(0.25, 0.12, 0.05), 0.8 * ring * ring) * lerp(0.8, 1.1, fiber);
smoothness = lerp(0.45, 0.25, fiber);
```

A sine instead of the uneven ramp looks like a zebra. Dark wood: both colors × (0.5 0.4 0.35). Planks: add `HashInt1(plankIndex) * 10` to `p`, dark gap 0.01 wide. Varnish: [clear coat](coated-materials.md) 1 / 0.9.

**Marble**: thin veins that are strong in some places and vanish in others

```hlsl
float w = Fbm(uv * 3, 4, 0.5);
float vein = 1.4 * w * pow(1 - abs(2 * GradientNoise(uv * 2.5 + w * 3) - 1), 12);
float fine = 0.4 * w * pow(1 - abs(2 * GradientNoise(uv * 6 + w * 5 + 9) - 1), 20);
baseColor = lerp(float3(0.80, 0.79, 0.77), float3(0.22, 0.23, 0.27), saturate(vein + fine));  smoothness = 0.9;
```

Black marble: swap the colors, vein (0.7 0.6 0.4). Soft light: [wax and jade](dielectrics.md), scatter 0.25.

**Granite**: grains with hard edges in three minerals, no blur

```hlsl
float3 a = Voronoi(uv * 22, 1), b = Voronoi(uv * 60 + 7, 1);
float3 mineral = a.z < 0.45 ? float3(0.55, 0.40, 0.35) : a.z < 0.8 ? 0.45 : 0.03;
baseColor = (b.z < 0.25 ? 0.04 : mineral) * lerp(0.85, 1.15, b.z);  smoothness = 0.85;
```

**Rough rock**: soft mass plus sharp ridges

```hlsl
float w = Fbm(uv * 2, 3, 0.5);
float ridge = pow(1 - abs(2 * GradientNoise(uv * 3 + w * 1.5) - 1), 3);
height = 0.5 * Fbm(uv * 5 + w * 2, 5, 0.5) + 0.5 * ridge;                          // × 0.1 of the object width
baseColor = lerp(float3(0.13, 0.12, 0.11), float3(0.42, 0.39, 0.35), smoothstep(0.2, 0.8, height));
```

Layered stone: add `0.3 * ValueNoise(float2(uv.x * 2, uv.y * 14))`. Moss, snow, wetness: [weathering](terrain-weather.md).

Sources: `com.unity.shadergraph` 17.7, sample Production Ready Shaders.
