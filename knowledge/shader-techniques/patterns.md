# Repetition, curves and procedural patterns

Unity 6.7. Open for stripes, grids, tiles, bricks, hexagons, checkerboards, spirals, and for pulse and easing curves. p = position × repetitions; [mapping](mapping.md) chooses UV, object or world position.

```hlsl
float LineMask(float dist, float width) { return saturate((width - dist) / max(fwidth(dist), 1e-5) + 0.5); }

// distance to the nearest cell border, 0 at the border, 0.5 in the middle
float GridEdge(float2 p) { float2 f = abs(frac(p) - 0.5); return 0.5 - max(f.x, f.y); }

// checkerboard 0 or 1, also for negative p
float Checker(float2 p) { return frac(dot(floor(p), 0.5)) * 2; }

// bricks: every second row shifted by half a brick; p.x counts bricks, p.y rows
float2 BrickUV(float2 p) { p.x += frac(floor(p.y) * 0.5); return p; }

// hexagons with a flat distance of 1; xy = center of the cell (identifies it), z = distance to its border
float3 HexCell(float2 p)
{
    const float2 s = float2(1, 1.7320508);
    float2 a = round(p / s) * s, b = (floor(p / s) + 0.5) * s;
    float2 c = dot(p - a, p - a) < dot(p - b, p - b) ? a : b;
    float2 d = abs(p - c);
    return float3(c, 0.5 - max(d.x, dot(d, float2(0.5, 0.8660254))));
}
```

| Pattern | Expression |
| --- | --- |
| Stripes, share w | `abs(frac(dot(p, dir)) - 0.5) < w * 0.5`; soft: LineMask |
| Dots | `SdfFill(length(frac(p) - 0.5) - 0.3)` |
| Hexagon shield | `LineMask(HexCell(uv * 12).z, 0.04)`, cell brightness from a hash of the center |
| Bricks | `LineMask(GridEdge(BrickUV(uv * float2(4, 8))), 0.05)` = mortar; for even mortar multiply the x distance by the brick's width/height |
| Truchet pipes | mirror x in half of the cells (hash), then `abs(length(f) - 0.5)` and `abs(length(f - 1) - 0.5)`, smaller one |
| Spiral arms | `frac(arms * turns - radius * density + time)`, arms a whole number, turns from [polar](mapping.md) |
| Sun rays | `frac(turns * rays)` with noise on the radius |

Give each cell its own look: hash of `floor(p)` for brightness ±10 %, rotation in steps of 90 degrees, or a time offset. Equal cells look artificial; a second pattern at another scale hides the tiling.

**Curves**

| Purpose | Expression, x 0 to 1 |
| --- | --- |
| Remap | `saturate((x - a) / (b - a))` |
| Ease in and out | `x * x * (3 - 2 * x)` |
| Up and down | `1 - abs(2 * frac(t) - 1)` |
| Heartbeat | `exp(-6 * frac(t))`; quick rise, slow fall |
| Blink with pause | `smoothstep(0, 0.1, x) * (1 - smoothstep(0.2, 0.5, x))` |
| n equal steps from 0 to 1 | `min(floor(x * n), n - 1) / (n - 1)` |

The **Posterize** node is `floor(x * Steps) / Steps`: it never reaches 1.

**Graph**: UV → Multiply → Fraction = position in the cell; the same product → Floor = cell number. Never Floor after Fraction. The sample Procedural Patterns contains Brick, Dots, Grid, Herringbone, Hex Lattice, Houndstooth, Spiral, Stripes, Truchet, Whirl, Zig Zag; sub graph HexGrid in Feature Examples returns Grid, EdgeDistance, TileID.

**What goes wrong**
- Flicker and moiré in the distance: fade to the average before a cell is smaller than 2 pixels: `lerp(pattern, average, saturate(fwidth(p.x) * 2 - 0.5))`.
- Lines run through the middle of the cells: `abs(frac(p) - 0.5)` used directly as edge distance.
- Dashed lines of uneven width: fixed threshold instead of `fwidth`.
- Mirrored or doubled column at 0: truncation instead of `floor` for negative p.

[Shapes](sdf-shapes.md), [noise](noise.md).

Sources: [Book of Shaders patterns](https://thebookofshaders.com/09/); Shader Graph 17.7 `PosterizeNode.cs`, sample Procedural Patterns; hexagon cell checked against a brute-force search.
