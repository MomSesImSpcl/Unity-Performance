# SRA-26: Sprite outlines, glow and drop shadows

Follow [conventions](conventions.md) and [sprite/atlas contract](../shader-authoring/sprites-atlases.md). Use Sprite Lit/Unlit-compatible target for the actual renderer; preserve tint, flip, mask, alpha and sorting behavior. An ordinary quad shader is not automatically SpriteRenderer-compatible.

**Properties:** `_OutlineColor`, `_WidthTexels` >=0 sprite texels, `_GlowStrength`, `_ShadowOffset` local texels and per-sprite atlas/local mapping. Artistic start: 1 texel outline. Padding geometry/texture is required for an outer effect; fragments cannot draw outside the sprite mesh.

**Graph:** atlas sample alpha a; local UV → offset ±X/±Y (optionally diagonals) by width/sprite pixel size → remap each to atlas, reject out-of-rect/polygon samples → sample alpha → max neighbor m. Outer mask `max(m-a,0)`; inner uses `max(a-minNeighbor,0)`. Blend color/coverage with the source in the chosen alpha convention. [Atlas remapping](../shader-techniques/atlas-uv.md) handles rotation/tight packing limits.

**HLSL:** implement a bounded alpha sampling function that returns 0 outside the sprite region and clamps filter footprint to safe padding; do not sample adjacent atlas art. For simple unrotated rectangular packing `atlasUV=rectMin+localUV*rectSize`; rotated/tight sprites need actual mapping/mesh assumptions, not a guessed rect. Runtime refreshes metadata on sprite/atlas changes. The original validation fixture tests only a constrained point-filtered unrotated rect.

Glow uses a wider filtered distance/blur mask; a few fixed neighbors are a directional dilation approximation, not a circular Euclidean stroke. Drop shadow samples displaced source alpha, composites behind it and needs mesh margin. SDF sprite assets can produce smooth variable-width bands with a defined distance encoding. Inner glow stays inside original coverage.

Low route: padded sprite/baked outline; richer: SDF or owned mask/dilation pass. Enlarging vertices alone without remapping sampling stretches the artwork. Pixel-width and world-width outlines are different controls. [Existing sprite performance authority](../2d/2d-art-pipeline.md) remains unchanged.

Verify a contrasting atlas neighbor, rotated/tight packing, animated sprite replacement, flip X/Y, SpriteMask, sliced/tiled modes if supported, corners and minification. Bleed at distance needs mip/filter gutters, not only a UV clamp. Missing outer pixels need geometry margin. [Existing sampling](../shaders/texture-sampling.md).

Sources: [Cyanilux sprite local UV](https://www.cyanilux.com/tutorials/sprite-local-uv/), [outline graph study](https://github.com/keijiro/SpriteOutlineSample) (no asset redistribution).
