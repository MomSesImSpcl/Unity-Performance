# Construct antialiased procedural shapes

Unity 6.7. Open for circles, rings, rounded panels, borders, glows, reticles, markers without a texture. A signed distance d is negative inside, 0 on the edge and positive outside; fill, border, glow and shadow all come from the same d.

```hlsl
float SdCircle(float2 p, float radius) { return length(p) - radius; }
float SdRoundedBox(float2 p, float2 halfSize, float radius)   // halfSize includes the corners
{
    float2 q = abs(p) - (halfSize - radius);                  // radius at most the shorter half side
    return length(max(q, 0)) + min(max(q.x, q.y), 0) - radius;
}
float SdSegment(float2 p, float2 a, float2 b, float radius)   // line with round ends
{
    float2 pa = p - a, ba = b - a;
    return length(pa - ba * saturate(dot(pa, ba) / max(dot(ba, ba), 1e-8))) - radius;
}
float SdfFill(float d) { return saturate(0.5 - d / max(fwidth(d), 1e-5)); }  // one pixel soft edge
```

The same functions are in ShaderNoise.hlsl: [templates](../shader-authoring/templates.md).

**Everything from one distance**

```hlsl
float2 p = (uv - 0.5) * _RectSize.xy;                         // UI units, pixels or meters: circles stay round
float d = SdRoundedBox(p, _RectSize.xy * 0.5 - _Glow, _Radius);  // leave room for the glow
float fill   = SdfFill(d);
float border = SdfFill(abs(d + _Border * 0.5) - _Border * 0.5);  // lies inside the edge
float glow   = pow(saturate(1 - d / _Glow), 2) * (1 - fill);     // reaches 0 at distance _Glow
float bevel  = saturate(1 + d / _Bevel) * fill;                  // 1 at the edge, 0 further inside
float shadow = saturate(0.5 - SdRoundedBox(p - float2(3, -5), _RectSize.xy * 0.5 - _Glow, _Radius) / 12);
```

Start for a panel of 200 units: radius 20, border 3, glow 16, bevel 10. Ring: `abs(SdCircle(p, r)) - halfWidth`. Border of constant width on the screen, for any field: `saturate(0.5 * widthPixels + 0.5 - abs(d) / fwidth(d))`.

**Ellipse**: `length(p / axes) - 1` is not a distance: fill it with `SdfFill`, and use the pixel-width border above, otherwise the border is thicker on the long side.

**Graph**
- The nodes **Ellipse, Rectangle, Rounded Rectangle, Polygon, Rounded Polygon** return a finished 0 to 1 mask, not a distance. Border, glow and smooth merging are impossible with them. Polygon Width 0.5 reaches the corners to a quarter of the UV square.
- Distances: sub graphs of the Shader Graph sample UGUI Shaders (folder Common, UI, SDFs): Rectangle, Pill, Star, Hexagon, Triangle. Outputs Fill, Stroke, SDF, SDFStroke; coordinates run from -1 to 1.
- Own field: put the functions into a Custom Function node. `fwidth` = **DDXY** node; there is no node named Fwidth.

**What goes wrong**
- Ovals and uneven borders: p not multiplied by the size of the rectangle.
- Glow or outline cut off in a straight line: the shape fills the quad to its edge; shrink it.
- Blurred or jagged edge: fixed smoothstep width instead of `fwidth`.
- Lines between tiles: `fwidth` jumps where `frac` or a branch cuts the coordinate; calculate it from the continuous p.
- Shape wrong after resizing: the size property was not updated. [uGUI size](../shader-authoring/ui-canvas.md).

[Stars, arcs, polygons](polygon-shapes.md), [merge and cut](sdf-composition.md).

Sources: Shader Graph 17.7 `RoundedRectangleNode.cs`, `PolygonNode.cs`, sample `UI/SDFs`; [Ronja SDF basics](https://www.ronja-tutorials.com/post/034-2d-sdf-basics/).
