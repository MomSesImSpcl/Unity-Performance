# Fractals, infinite grids, SDF scenes, interiors, landscapes

Unity 6.7. Open for pictures and places made from formulas. Planets, galaxies, stars: [space scenes](space-scenes.md).

**Start from**: quad with UrpUnlit in [templates](../shader-authoring/templates.md), `return half4(col, 1)` in `EffectColor`; `pos` is its `positionWS`. Shipped graphs: `BlockoutGrid` (Production Ready Shaders) for grids, `InteriorCubemapping` (Feature Examples) for rooms, Procedural Patterns for tiles.

**Fractal**: Mandelbrot, and Julia, the same loop with a fixed c

```hlsl
float3 Fractal(float2 p, float2 c, bool julia, float t)                  // Mandelbrot: p = (uv - 0.5) * 2.6 - float2(0.6, 0)
{
    float2 z = julia ? p : 0; if (!julia) c = p; int i = 0;              // Julia: p = (uv - 0.5) * 3, c = (-0.8, 0.156)
    [loop] for (; i < 96 && dot(z, z) < 256; i++) z = float2(z.x * z.x - z.y * z.y, 2 * z.x * z.y) + c;
    if (i == 96) return 0;
    float m = i - log2(log2(dot(z, z)) * 0.5);                           // fraction between two steps
    float3 col = 0.5 + 0.5 * cos(6.2832 * (m * 0.035 + t * 0.05 + float3(0, 0.1, 0.25)) + 3);
    return col * col;
}
```

Limit 256, not 4: with 4 the bands show steps. `float` ends the zoom at a width of about 0.001. Animate Julia: `c = 0.7885 * float2(cos(t * 0.2), sin(t * 0.2))`.

**Infinite grid**: pos = world position, dist = distance to the camera

```hlsl
float GridLine(float2 p, float width)                                    // one line per unit of p
{
    float2 w = max(fwidth(p), 1e-5), d = abs(frac(p - 0.5) - 0.5);
    float2 l = saturate((width * 0.5 + w - d) / w) * saturate(width / w);   // under a pixel: fades
    return max(l.x, l.y);
}
float grid = max(GridLine(pos.xz, 0.02) * 0.45, GridLine(pos.xz / 10, 0.004)) * exp(-dist * 0.035);   // 1 m and 10 m
```

Without a plane: `rd` = view direction, `dist = camera.y / -rd.y`, `pos = camera + rd * dist`, only where rd.y < 0. Retro sunset: magenta lines × 2, dark blue floor, `pos.z + t * 3`.

**SDF scene**: setup, loop, normals in [ray marching](../shader-techniques/raymarching.md), joints in [composition](../shader-techniques/sdf-composition.md). Shadow and contact make the picture:

```hlsl
float shade = 1;                                                         // soft shadow, L to the light
for (float s = 0.03; s < 4;) { float h = Scene(p + L * s); shade = min(shade, 10 * h / s); if (h < 0.002) break; s += max(h, 0.02); }
float ao = saturate(Scene(p + n * 0.2) / 0.2);                           // dark corners
float3 col = albedo * (saturate(dot(n, L)) * saturate(shade) * sun + sky * ao);
```

Sun (1.3, 1.2, 1), sky (0.15, 0.2, 0.3). One large, two medium, a few small forms; material = the form with the smallest distance.

**Rooms behind windows**: `InteriorDir` in [parallax](../shader-techniques/parallax.md). Per room, from the hash of `floor(roomUV)`: wall color, light on in 60 % of the rooms (× 1.4, others × 0.12), curtain. Glass reflection on top (at least 0.1), frame from the plain UV.

**Landscape**: grid mesh with 1 m cells, `h = saturate(Fbm(xz * 0.01, 6, 0.5) * 1.8 - 0.4)`, height `h * h * 60` m: flat valleys, steep peaks. Colors by height and slope: [terrain](terrain-weather.md). Ridges: `1 - abs(2 * h - 1)`. Colliders need the same heights in C#.

**Kaleidoscope**: five times `p = abs(p) - 0.5`, turned by 30 degrees; then `exp(-abs(length(p) - 0.3) * 20)` × the cosine palette above.

**What goes wrong**: moiré at the horizon (no fade by line width); holes in SDF forms (step × 0.6).

Code rendered outside Unity.
