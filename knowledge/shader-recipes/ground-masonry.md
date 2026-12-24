# Brick, concrete, asphalt, sand and mud

Unity 6.7. Lit, Metallic 0, Smoothness 0.1 to 0.2 when dry. The formulas give color, smoothness and `height`; without the normal from the height they look like printed paper ([normals](../shader-techniques/normals.md)). `uv` 1 = 1 m, `height` in meters, colors linear. Functions: ShaderNoise.hlsl ([templates](../shader-authoring/templates.md)).

**Ready patterns**: Shader Graph sample **Procedural Patterns** has sub graphs Brick, Herringbone, Hex Lattice, Grid, Truchet. They give only the mask; the look comes from the variation per brick below.

**Brick**

```hlsl
float2 q = uv * float2(4, 12);                              // 4 bricks and 12 rows per meter
q.x += 0.5 * floor(q.y);
float2 f = abs(frac(q) - 0.5);
float n = Fbm(uv * 20, 3, 0.5);
float inside = min((0.5 - f.x) * 3, 0.5 - f.y);             // 3 = width / height of a brick
float brick = smoothstep(0.05, 0.10, inside + 0.05 * (n - 0.5));
float id = HashInt2(int2(floor(q))).x;
float3 clay = lerp(float3(0.28, 0.07, 0.04), float3(0.50, 0.20, 0.12), id) * lerp(0.7, 1.2, n);
baseColor = lerp(float3(0.42, 0.40, 0.36) * lerp(0.8, 1.1, n), clay, brick);
height = 0.012 * brick + 0.004 * n;
```

One brick in twenty much darker (`id > 0.95`) makes the wall real. Mortar must be lighter **and** lower.

**Concrete**: large pale stains, few small holes, fine grain only in the normal

```hlsl
float n = Fbm(uv * 3, 5, 0.5);
float3 v = Voronoi(uv * 14, 1);
float pit = v.z > 0.7 ? 1 - smoothstep(0.10, 0.16, v.x) : 0;
baseColor = float3(0.40, 0.39, 0.37) * lerp(0.7, 1.25, n) * (1 - 0.6 * pit);
height = 0.01 * n - 0.012 * pit + 0.0015 * ValueNoise(uv * 90);
```

Cast wall: joints every 1.2 m, four round anchor holes per panel, dark streaks below them.

**Asphalt**: black binder, stones of different gray

```hlsl
float3 v = Voronoi(uv * 60, 1);
float stone = 1 - smoothstep(0.30, 0.45, v.x);
baseColor = lerp(0.02, lerp(0.05, 0.22, v.z * v.z), stone);
smoothness = lerp(0.35, 0.2, stone);  height = 0.004 * stone * (0.4 + v.z);
```

**Sand**: ripples with a long and a steep side

```hlsl
float t = frac(uv.y * 7 + 1.6 * Fbm(uv * 3, 3, 0.5));
float ripple = smoothstep(0, 1, t < 0.7 ? t / 0.7 : (1 - t) / 0.3);
float grain = HashInt2(int2(floor(uv * 260))).x;
baseColor = float3(0.62, 0.46, 0.28) * lerp(0.82, 1.05, ripple) * lerp(0.85, 1.12, grain);
height = 0.012 * ripple;                                    // fade the grain far away
```

**Mud**, dry with cracks, and wet with water in the low spots

```hlsl
float3 v = Voronoi(uv * 5 + 0.5 * Fbm(uv * 6, 3, 0.5), 1);
float crack = smoothstep(0, 0.07, v.y - v.x);
float3 dry = float3(0.36, 0.27, 0.19) * lerp(0.25, 1, crack) * lerp(0.85, 1.1, v.z);     // height 0.02 * crack
float h = Fbm(uv * 4, 5, 0.5) + 0.12 * Fbm(uv * 20, 3, 0.5);
float water = 1 - smoothstep(0.50, 0.56, h);
float3 wet = float3(0.17, 0.10, 0.06) * lerp(1, 0.4, water);
smoothness = lerp(0.25, 0.95, water);  height = 0.08 * max(h, 0.53);                      // flat water level
```

Ruts, footprints: [interaction](../shader-techniques/interaction-fields.md). Rain, puddles: [weathering](terrain-weather.md).

**What goes wrong**: repeats visible from afar (add stains 5 to 10 m wide, × 0.8 to 1.15); shimmer (grain below two pixels).

Sources: `com.unity.shadergraph` 17.7, sample Procedural Patterns.
