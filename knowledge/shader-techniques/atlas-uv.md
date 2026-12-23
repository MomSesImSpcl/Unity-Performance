# Keep local effects separate from packed sampling UVs

Unity 6.7. Use local coordinates for a sprite/card/atlas cell's effect, and atlas coordinates for its texture lookup. The coordinate mapping must describe actual packing, trimming, rotation and geometry. [Sprite integration](../shader-authoring/sprites-atlases.md).

For a deliberately non-rotated rectangular cell with positive size s and offset o:

`local=(atlasUV-o)/s`; `atlasUV=o+local*s`.

**Graph**: Subtract offset → Divide size produces local UV. Run masks, gradients or distortion there, then Multiply size → Add offset to sample the source. Expose one explicit rect vector and guard zero dimensions. This simplified rect mapping is not a general solution for tightly/rotationally packed sprites.

For a general affine UV mapping, establish a nondegenerate basis from actual mesh position/UV correspondence, then apply its inverse for local coordinates. A custom mesh can carry local UV separately. Bounds inferred from world axis-aligned Renderer.bounds do not rotate with the object and lose pivot/flip semantics; dynamic batching can also change the meaning of object-space input. Keep the project's measured renderer behavior in view.

**Neighbor lookup guard**: test a candidate coordinate against the sprite's valid sampling region and return transparent outside it. Clamp only within the intended padded region if that is the desired art behavior; clamping the whole atlas allows neighboring content. With bilinear/mip filtering, a center-only coordinate test is insufficient without valid padding/extrusion. Rotated/tight cells need their actual domain rather than an invented axis-aligned box.

An outer outline or displacement may require geometry outside the original visible silhouette. Tight geometry can remove those fragments before the shader samples anything. Supply suitable full-rect/expanded geometry or a separate effect draw; do not repair a geometry boundary by increasing a sample radius indefinitely.

C# metadata must update when the sprite/frame/loaded atlas changes. For an explicitly constrained packing route, record which packing options are disabled. Keep texture dimensions/texel size, pivot and local-unit definition alongside the mapping.

Verify with strongly contrasting neighboring sprites, edge pixels, bilinear and mip sampling, flips, pivot changes, rotated/trimmed packing and animation swaps. [Outline recipe](../shader-recipes/sprite-outlines.md), [existing atlas guidance](../2d/2d-renderer-asset-atlases.md).

Sources: [Cyanilux sprite-local UV study](https://www.cyanilux.com/tutorials/sprite-local-uv/) (version/packing assumptions qualified), [Sprite](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Sprite.html).
