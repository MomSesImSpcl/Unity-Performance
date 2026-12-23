# SRA-31: Card depth, tilt, flip and pop-out art

Follow [conventions](conventions.md). Mesh/world cards can use real transforms/tangent-space view; sprites/UI need host-appropriate geometry and a declared virtual/real view. UI Toolkit 2D element shaders do not automatically provide arbitrary perspective mesh deformation. Keep text/frame in stable foreground coordinates.

**Inputs:** color/alpha layers, optional linear depth/height map, `_DepthScale` local/UV units, `_Tilt` Vector2 radians, `_Pivot` local Vector2, `_ViewClamp` >0 and `_Phase`. Artistic start: shallow depth 0.02 UV-equivalent, tilt ±0.1 rad; these are readability choices.

**Graph layered art:** local UV plus tangent/virtual view XY divided by guarded Z × layer depth → each art sample; [back-to-front alpha composite](../shader-techniques/transparency.md); frame and text after moving art. Depth texture can drive [parallax/POM](../shader-techniques/parallax.md); declare depth direction/midlevel. Animated background uses scrolling/flipbook layers underneath the protected foreground.

**HLSL:** `uvLayer=uv+viewTS.xy/max(abs(viewTS.z),minZ)*depth*scale` with the chosen sign; sample padded art and composite premultiplied layers consistently. Correct perspective interpolation comes from real transformed geometry; a pseudo-perspective UV warp is an approximation. For a planar homography, interpolate/project homogeneous UV with a guarded denominator; don't mistake screen UV for local card UV.

**Pop-out artwork:** use separate mesh/sprite/UI child layers extending beyond the frame, explicit clip masks/sorting and a deliberate overlap policy. A fragment shader cannot draw beyond its geometry. A stencil window must distinguish card instances and respect reserved bits. **Flip:** rotate actual world mesh/card hierarchy, choose front/back textures/normals/culling; overlay UI may swap art around a controlled virtual flip. Negating UV alone mirrors text rather than flipping a physical card.

Runtime pointer/controller state → normalized card-local tilt → bounded smoothing; cache references, restore neutral state and disable input coupling for noninteractive displays. World-space Canvas has its own camera/projection; uGUI overlay needs supplied view/size. UITK layered elements can approximate depth while retaining text/clip contracts.

Low: two parallax layers; richer: depth map, real geometry and separate pop-out elements. Verify front-on zero shift, extreme tilt, borders/text, masked overlaps, card backs, Canvas scaling and negative transforms. Sliding text means its UV was warped with art; empty edges need overscan/padding or smaller depth.

Sources: [Cyanilux holofoil](https://www.cyanilux.com/tutorials/holofoil-card-shader-breakdown/), [Ilett layered cards](https://danielilett.com/2025-10-13-tut11-01-holofoil-cards/). [Existing stage constraints](../shaders/shader-stages-interpolators.md).
