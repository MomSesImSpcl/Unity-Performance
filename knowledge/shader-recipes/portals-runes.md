# SRA-20: Portals, magic circles and animated runes

Follow [conventions](conventions.md). Unlit/emissive mesh, decal-like plane or UI target; use transparent/additive blend or explicit clipping. A portal picture and a view into another scene are different systems: the latter needs a camera/render texture, transform mapping and clipping/occlusion design.

**Controls/assets:** `_RuneMap` color/linear mask by contract, `_Color` HDR, `_Radius`, `_RingWidth` in local units, `_Spin` radians/sec, `_Phase`, `_Distortion` UV units and optional destination RenderTexture. Artistic start: ring width 0.03 of a unit-radius circle, spin 0.2 rad/s.

**Graph:** aspect-correct local UV → centered p → [polar mapping](../shader-techniques/mapping.md); angle + bounded spin phase → repeating rune/noise texture; radius → circle/ring [SDF](../shader-techniques/sdf-shapes.md). Multiply rune/ring masks by HDR color/envelope → unlit color/Emission; shape × source alpha → Alpha. A portal window samples destination art/texture through the interior mask, with border rendered in a deliberate layer order.

**HLSL:** `r=length(p); a=atan2(p.y,p.x)/(2*pi)+0.5`; sample at `(a+phase,r*scale)`; ring field `abs(r-radius)-halfWidth`, antialias with derivatives. Warp p by a bounded flow/noise field before mapping for a vortex. Center/seam singularities need a fade/padded source. A screen-refraction portal uses the [scene-copy contract](../shader-techniques/reflection-refraction.md), not a destination view.

**Variations:** summoning/healing circles use concentric layers/pulse; runes use angle/symbol atlas indices; teleportation combines a window/scan with [erosion](dissolve-burning.md); spell projectiles/orbs use a mesh core plus [particle trails](particle-trails.md); soul effects use flowing ribbons. Ice magic can combine crystal fragments and blue-white runes; lightning magic uses [beam paths](beams-cosmic.md).

Runtime owns active state, destination camera/texture where used, bounded animation phase and effect envelope; clear resources on teardown. Stencil windows require reserved bits and multi-portal/card overlap tests. Low route: animated texture circle; richer: parallax/real destination view, nested masks and supporting geometry.

Verify circle aspect, center/seam, reversed spin, destination perspective, overlap/occlusion, text/symbol readability and pause/reset. A hole showing the ordinary background is not a functional scene portal. [Existing render-state context](../shaders/shaderlab-render-state.md).

Sources: [Book of Shaders shapes](https://thebookofshaders.com/07/), [portal study](https://danielilett.com/2020-06-14-tut5-8-urp-vfx-portal/).
