# Construct antialiased procedural shapes

Unity 6.7. Let p be centered 2D coordinates in equal physical/local units; signed distance d is negative inside. Supply aspect-correct dimensions first. Pixel radii and UV radii are different artistic controls.

| Shape | HLSL equation / contract |
| --- | --- |
| Circle | `d=length(p)-r`, r nonnegative |
| Ring | `d=abs(length(p)-r)-halfWidth` |
| Rounded box | `q=abs(p)-(halfSize-r)`; `d=length(max(q,0))+min(max(q.x,q.y),0)-r`; clamp r to [0,min(halfSize)] |
| Segment/capsule | Project p-a onto b-a with t clamped to [0,1]; distance to `a+t*(b-a)` minus radius. For a=b use a circle |
| Ellipse | `length(p/axes)-1` is an implicit field, not metric distance; it works for an antialiased boundary but needs care for uniform-width borders/ray steps |

**Fragment antialiasing**: `aa=max(fwidth(d),epsilon)`; `fill=saturate(0.5-d/aa)`. In Graph, use the matching math nodes and DDX/DDY/Fwidth path or a Custom Function. For a rounded box: Abs → Subtract (halfSize-radius); Maximum with 0 → Length, plus Minimum(Maximum(q.x,q.y),0), then Subtract radius. Connect the resulting fill to Alpha/mask, not directly to an opaque shader expecting transparency.

A border can use a distance band, e.g. `abs(d)-halfStrokeWidth`, with the same antialiasing. Keep width in the field's units; an arbitrary implicit field does not guarantee a metric border. Resizing UI should refresh dimensions and retain the intended radius/stroke convention.

Construct [polygons, stars, arcs and Bezier strokes](polygon-shapes.md) from declared segment/angle fields. State whether it is a true/conservative distance, approximate field or binary mask. A polar star mask is artwork, not automatically safe for sphere tracing.

Use the installed Common UI SDF/Procedural Patterns examples to inspect shape interfaces and output fill/stroke masks. Composition operations and smoothing are [separate](sdf-composition.md). Derivatives are fragment-stage operations; compute/vertex paths need another antialiasing or coverage strategy.

Applications: UI controls, minimap markers, decals, reticles, magic circles and stylized surface patterns. Test tiny/large sizes, wide/tall rectangles, zero radius, thin strokes and camera/render-scale changes. [Existing sampling constraints](../shaders/texture-sampling.md).

Sources: [Book of Shaders shapes](https://thebookofshaders.com/07/), [Ronja SDF basics](https://www.ronja-tutorials.com/post/034-2d-sdf-basics/), [17.7 UGUI samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-UGUI-Shaders.html).
