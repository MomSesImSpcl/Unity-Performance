# Combine distance fields and reveal masks

Unity 6.7. With compatible signed fields a and b (negative inside), union uses min(a,b), intersection max(a,b), and subtraction max(a,-b). Graph Minimum, Maximum and Negate reproduce these operations. Keep field sign and units consistent.

For a rounded polynomial union with positive smoothing width k:

`h=saturate(0.5+0.5*(b-a)/k)`;
`d=lerp(b,a,h)-k*h*(1-h)`.

Use ordinary min when k is zero rather than dividing by zero. The smooth union expands/rounds the join; it changes the silhouette. For material color blending, the same h can guide a transition, but field geometry and color blending are separate decisions. Recompute/derive normals from the combined field when it drives a surface.

**Graph reconstruction**: Subtract b-a → Divide k → Multiply .5 → Add .5 → Saturate h. Lerp from b to a using h, then Subtract k*h*(1-h). Put the result into the [distance-to-coverage](sdf-shapes.md) function. Expose k in the same units as the fields; a UI pixel width and a world-meter field need conversion.

Apply translation/rotation by transforming the query coordinate before evaluating a shape. Uniform scaling transforms both coordinates and the returned distance. Non-uniform scale, displacement and domain warping can destroy an exact/conservative distance guarantee; they remain useful implicit artistic fields, but a sphere tracer needs a safe distance bound/step policy.

Repeat shapes by mapping a point into cells and retain the cell identity for controlled variation. Inspect seams and overlapping neighbors; nearest-cell evaluation alone can fail when a large shape extends past the cell boundary.

For 2D masks, combine coverage intentionally: max for union-like opacity, multiplication for intersection, `a*(1-b)` for a subtractive alpha mask. Those operations are not the same as combining signed distances, especially around antialiased edges and stroke widths.

Applications: rounded UI silhouettes, liquid-like merges, portals, cutout windows, terrain/procedural objects and transitions. Verify topology/silhouette at k extremes and retain sufficient mesh/ray bounds. [Raymarching](raymarching.md), [existing numerics](../shaders/shader-numerics.md).

Sources: [Ronja SDF combination](https://www.ronja-tutorials.com/post/035-2d-sdf-combination/), [Quilez graphics mathematics](https://iquilezles.org/articles/) (individual field formulas require their own assumptions).
