# Layer parallax, height tracing and interior mapping

Unity 6.7. A parallax shader changes apparent surface depth without moving the silhouette. Use tangent/host-space view direction and a declared height unit; screen mouse position alone is not geometric view direction.

**Layered artwork:** for layer depth z, `uvLayer=uv+viewTS.xy/max(abs(viewTS.z),minZ)*z*scale`, with sign chosen by the artwork depth convention. Clamp/fade grazing views instead of allowing an unbounded offset. Back-to-front composite each layer with its coverage. Keep text/borders in a stable foreground coordinate system. [Card depth](../shader-recipes/card-depth.md).

**Graph simple height:** UV → Sample numeric height → subtract chosen midlevel → multiply `_HeightScale`; View Direction Tangent XY divided by guarded Z → multiply height → Add to UV → resample material maps. All maps describing the same displaced surface should use the same displaced UV. The initial height sample is an approximation, not an actual ray intersection.

**POM:** march bounded layers through a tangent-space heightfield; detect/refine the first height crossing. Graph Parallax Occlusion Mapping: Heightmap is numeric; Amplitude is **centimeters**; set Steps, UVs, Tiling/Offset, Primitive Size in object units, LOD and LOD Threshold. Parallax UVs feed all displaced samples; Pixel Depth Offset works only with a supporting target/block. Avoid applying texture transforms twice. HLSL needs explicit LOD/derivatives, bounds and height orientation. Self-shadowing is additional work; mesh silhouette stays unchanged.

**Interior mapping:** transform a camera ray into a room/cell basis, intersect a unit box using slab intersections, choose the nearest valid exit wall, and map that wall to an atlas/cubemap. Guard zero direction components. A real geometric cube and a fake room in a facade differ at boundaries. Window frame alpha/masks must stay in the facade UV; room depth/cell IDs can vary stably per window.

Expose depth scale, pivot/midlevel, view clamp, layer order, UV crop and mask. Artistic starting depth 0.02 in normalized artwork units is not 2 cm unless the mapping says so. Low quality: two offset layers; higher: authored depth/POM or real meshes. For silhouette-changing pop-out art, use separate geometry/UI elements with explicit masks and sort order.

Verify front-on zero shift, horizontal/vertical camera movement, extreme tilt, reversed depth, cropped edges, sprite flips, Canvas scale and masked overlaps. Swimming highlights often mean material maps use different UVs. [Existing derivative/sampling rules](../shaders/texture-sampling.md).

Sources: [POM node](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Parallax-Occlusion-Mapping-Node.html), [Cyanilux holofoil](https://www.cyanilux.com/tutorials/holofoil-card-shader-breakdown/).
