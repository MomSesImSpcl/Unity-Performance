# Polygon, star and curve fields

Unity 6.7. Complement [basic SDF shapes](sdf-shapes.md) with a reconstructible polygon boundary. Work in aspect-correct local units. A simple polygon must have ordered vertices, at least three nondegenerate edges and no self-intersections for the usual inside/outside interpretation.

**Polygon distance algorithm (Graph Custom Function or HLSL):** initialize squared minimum distance to a large finite domain bound and inside=false. For every closed edge a→b:

1. `e=b-a`; `t=saturate(dot(p-a,e)/dot(e,e))` for a nonzero edge.
2. Update minimum with `dot(p-a-t*e,p-a-t*e)`.
3. If `(a.y>p.y)!=(b.y>p.y)`, compute crossing X on that edge at p.y; toggle inside if p.x is left of the crossing. The condition ensures a nonzero vertical denominator; skip horizontal edges for this test.
4. Return `sqrt(minimum)*(inside?-1:1)`. Fragment antialiasing uses fwidth of this field. Boundary equality needs a consistent policy.

This gives Euclidean distance to the finite polygon edges and a parity sign. It is not the same as a radial threshold field. Keep edge/vertex count bounded and account for degenerate repeated points before running it.

**Regular shapes:** generate vertex i at `radius*float2(cos(angle),sin(angle))` with `angle=rotation+2*pi*i/n`, n>=3. n=3 triangle, n=6 hexagon. For a simple concave star use 2*n alternating inner/outer radii (0<inner<outer), then the same segment/parity algorithm. A pentagram crossing itself needs a defined fill rule instead. Graph Polygon node is an alternative regular-polygon construction; inspect its radius/orientation/distance convention before using its output for width-sensitive borders.

**Arcs/pies:** combine circle/ring coverage with a wrapped angular interval; explicit 0/full-turn endpoints avoid a zero-span ambiguity. Arc caps can be circles at the endpoint directions. Radius/angle are different units. **Bezier stroke:** evaluate quadratic `(1-t)^2*a+2*(1-t)*t*b+t*t*c` (or cubic equivalent) at bounded t intervals and take minimum capsule/segment distance. It is a polyline approximation; raise segmentation or use a tested analytic solver for tight curvature/thin strokes.

For UI/runes blend fill/stroke colors by these masks and keep the host's alpha/clip behavior. For sphere tracing a minimum segment distance with correct sign is useful, but arbitrary morphing/warping can destroy a conservative bound. [Composition](sdf-composition.md), [ray tracing limits](raymarching.md).

Verify corners, concave regions, horizontal edges, vertex hits, degenerate input and different scales. Baked SDF artwork is a simpler alternative. [Existing procedural math](../shaders/hlsl-procedural-math.md).

Sources: [Book of Shaders shapes](https://thebookofshaders.com/07/), [Ronja SDF](https://www.ronja-tutorials.com/post/034-2d-sdf-basics/).
