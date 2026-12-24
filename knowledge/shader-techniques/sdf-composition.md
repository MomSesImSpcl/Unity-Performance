# Merge, cut, morph and repeat shapes

Unity 6.7. Open for liquid merging, cut-out windows, icons made of parts, shape transitions, repeated shapes. Inputs are signed distances in the same unit, negative inside: [shapes](sdf-shapes.md), [stars and polygons](polygon-shapes.md).

```hlsl
float d1 = min(dA, dB);              // union
float d2 = max(dA, dB);              // only where both are
float d3 = max(dA, -dB);             // A with B cut out
float d4 = abs(dA) - _Width * 0.5;   // line along the edge of A
float d5 = lerp(dA, dB, _Morph);     // A turns into B, 0 to 1
float d6 = dA - _Round;              // grow and round the corners
```

**Soft joint**, k = width of the joint in the unit of the distances:

```hlsl
float SmoothUnion(float a, float b, float k)
{
    float h = max(k - abs(a - b), 0) / max(k, 1e-5);
    return min(a, b) - 0.25 * k * h * h;                       // at most k / 4 fatter
}
float SmoothCut(float a, float b, float k) { return -SmoothUnion(-a, b, k); }
float SmoothBoth(float a, float b, float k) { return -SmoothUnion(-a, -b, k); }
```

Start: k = 0.3 to 0.5 of the smaller shape for drops that melt together, 0.05 to 0.1 for a soft weld. Blend the colors of the two parts with the same transition: `saturate(0.5 + 0.5 * (dB - dA) / k)` is 1 in A and 0 in B.

**Morph**: the edges stay correct, but between 0 and 1 the result is no exact distance, so border and glow change their width a little. Hide that with the pixel-width border from [shapes](sdf-shapes.md), or let the shapes shrink and grow into each other with SmoothUnion.

**Repeat**

```hlsl
float2 id = round(p / _Cell);          // number of the copy
float2 q = p - _Cell * id;             // position inside the copy, 0 in its middle
float dots = length(q) - _Radius * (0.6 + 0.4 * sin(_Time.y * 2 + id.x + id.y));
```

Keep the shape smaller than half the cell, otherwise it is cut at the border. Finite rows: `id = clamp(round(p / _Cell), -n, n)`. Mirror: `p.x = abs(p.x)`. Around a circle: fold the angle as in the star function.

**Move, turn, scale**: apply the opposite to p before calling the shape. Scale by s: `Shape(p / s) * s`; without the last factor the border is scaled too. Stretching one axis or wobbling p with [noise](noise.md) (0.02 to 0.05) gives hand-drawn edges; the value is then only roughly a distance.

**Coverage instead of distance** (finished masks, textures, Shape nodes): `max(a, b)`, `a * b`, `a * (1 - b)`. Soft joints and borders need distances.

**Graph**: Minimum, Maximum, Negate, Lerp. The sample UGUI Shaders contains **SDF Unite, SDF Intersect, SDF Subtract** with a Blend input and the outputs Precise and Smooth. Feed them distances (the SDF output), not the result of a Shape node.

**Drops that melt together**: 3 to 6 circles whose centers move on slow sines, SmoothUnion one after the other, then fill, a dark rim from `d` and a highlight from the gradient `normalize(float2(ddx(d), ddy(d)))`.

**What goes wrong**
- Nothing merges: k is in pixels while p is in 0 to 1.
- Shape gets fatter when parts meet: that is the k / 4; reduce the radius or k.
- Cut has the wrong side: sign of B.
- Thin line where two filled parts touch: combine the distances first, then fill once.
- Holes in a ray-marched object: morph, stretch and noise break the distance; shorten the steps. [Ray marching](raymarching.md).

Sources: Shader Graph 17.7 sample `UI/SDFs/Operators`; [Ronja SDF combination](https://www.ronja-tutorials.com/post/035-2d-sdf-combination/).
