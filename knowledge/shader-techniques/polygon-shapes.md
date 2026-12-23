# Stars, polygons, arcs and curves

Unity 6.7. Open for stars, badges, gems, hexagons, arrows, radial progress, magic circles, curved lines. All functions return a distance in the unit of p, negative inside; border, glow and antialiasing come from [shapes](sdf-shapes.md). p is centered and has the aspect ratio removed.

```hlsl
// star with a tip at the top; inner = radius of the notches
float SdStar(float2 p, float outer, float inner, float points)
{
    float sector = PI / points;
    float angle = abs(frac(atan2(p.x, p.y) / (2 * sector) + 0.5) - 0.5) * 2 * sector; // fold to one edge
    float2 q = length(p) * float2(sin(angle), cos(angle)) - float2(0, outer);
    float2 e = inner * float2(sin(sector), cos(sector)) - float2(0, outer);
    float dist = length(q - e * saturate(dot(q, e) / dot(e, e)));
    return q.y * e.x - q.x * e.y > 0 ? dist : -dist;
}
// ring segment, symmetric around the top; halfAngle 0 to PI, round ends
float SdArc(float2 p, float halfAngle, float radius, float halfWidth)
{
    p.x = abs(p.x);
    float2 e = float2(sin(halfAngle), cos(halfAngle));
    return (e.y * p.x > e.x * p.y ? length(p - e * radius) : abs(length(p) - radius)) - halfWidth;
}
```

| Shape | Call, for a size of 1 |
| --- | --- |
| Five-point star | `SdStar(p, 0.45, 0.19, 5)`: 0.17 is the classic pentagram, 0.25 is chubby |
| Regular polygon | `inner = outer * cos(PI / points)`: triangle 3, hexagon 6, tip at the top |
| Badge, saw blade | 16 to 24 points, inner = 0.85 × outer |
| Rounded corners | subtract 0.02 to 0.05 from the result |
| Turn | rotate p first. [UV transforms](uv-transform.md) |

**Radial progress**, clockwise from the top: `turn = frac(atan2(p.x, p.y) / TWO_PI)`; filled where `turn < _Fill`. Smooth edge: `saturate((_Fill - turn) / fwidth(length(p)) * TWO_PI * length(p))`; multiply with the ring's `SdfFill`. At 1 test `_Fill >= 1` on its own, otherwise a hairline stays at the top. Graph: Arctangent2 with A = X, B = Y.

**Any polygon** with ordered corners:

```hlsl
float SdPolygon(float2 p, float2 v[8], int count)
{
    float best = 1e10; bool inside = false;
    for (int i = 0; i < count; i++)
    {
        float2 a = v[i], b = v[(uint)(i + 1) % (uint)count], e = b - a, w = p - a;
        float2 r = w - e * saturate(dot(w, e) / dot(e, e));
        best = min(best, dot(r, r));
        if ((a.y > p.y) != (b.y > p.y) && w.x < w.y * e.x / e.y) inside = !inside;
    }
    return sqrt(best) * (inside ? -1 : 1);
}
```

**Curved line** (quadratic Bezier from a over c to b): `(1-t)*(1-t)*a + 2*(1-t)*t*c + t*t*b` at 16 values of t; take the minimum of `SdSegment` between neighbors. Taper it by mixing the radius with t; a running light is `exp(-abs(t - head) * 12)` with the t of the nearest segment.

**Magic circle**: two rings (radius 0.45 and 0.38, half width 0.005), a hexagon star (0.38, 0.22, 6), a second one turned by 30 degrees, 24 ticks `SdSegment` in repeated sectors, symbols on the ring from a texture with [polar UV](mapping.md). Turn the parts in opposite directions.

**What goes wrong**
- Points are rounded in the glow but sharp in the fill: normal for distances outside a corner.
- Star lies on its side: atan2 arguments; here x comes first, so 0 is at the top.
- Border thins out at the tips: a radial mask `length(p) < r(angle)` was used instead of a distance.
- Graph **Polygon** node: returns a mask, no distance.

[Merge and cut](sdf-composition.md), [patterns](patterns.md).

Sources: formulas checked numerically against sampled outlines; [Ronja SDF](https://www.ronja-tutorials.com/post/034-2d-sdf-basics/).
