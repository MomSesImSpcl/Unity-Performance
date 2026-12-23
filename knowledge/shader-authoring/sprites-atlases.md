# Sprite shaders and atlas-safe coordinates

Unity 6.7. Use the actual 2D Renderer and appropriate Sprite Lit/Unlit/Custom Lit target. Keep SpriteRenderer tint/alpha, flips, Sprite Mask behavior and secondary texture names. 3D lights do not replace 2D lighting's renderer inputs.

Distinguish three coordinates: **atlas UV** samples the packed image; **sprite-local UV** describes a logical 0–1 sprite rectangle; **object/world position** describes geometry and can behave differently under batching, pivot changes or transforms. [Existing measured 2D guidance](../2d/2d-rendering.md) takes precedence over older tutorials' batching assumptions.

For a deliberately axis-aligned rectangular, non-rotated/non-tight packed sprite, a known atlas rect `(offset,size)` gives `localUV=(atlasUV-offset)/size`. Recover sample UV as `offset+localUV*size`. Guard zero size and refresh the metadata when the sprite or loaded atlas changes. `sprite.textureRect` can be unsuitable or fail for tightly packed sprites; a simple rect does not encode every packing rotation/trim/flip.

For general packing, use actual sprite vertices/UV correspondence to establish a valid affine mapping, or author a custom mesh with a separate local-coordinate channel. Preserve the pivot and trimmed bounds explicitly. Do not assume Position(Object)+0.5 works for every sprite, nor that Renderer.bounds yields coordinates rotating with the sprite.

**Outline/glow sampling**: measure offsets in atlas texels using the actual texture dimensions. Neighbor samples must be constrained to this sprite's valid region; texture Clamp only clamps the whole atlas. Padding/extrusion, bilinear filtering and mip levels matter. Tight sprite geometry can clip a desired external outline before the fragment runs; use suitable full-rect/expanded geometry or a separate draw. [Outline family](../shader-recipes/sprite-outlines.md).

Normal/mask secondary textures require the expected atlas names and matching packing. Use the Sprite Lit/Custom Lit integration for 2D lights, then add recolor/dissolve/gradient math to its surface inputs. A material preview cannot prove normal maps, sorting, Sprite Mask or atlas isolation.

Verify neighboring sprites with contrasting opaque colors, rotated/flipped sprites, multiple pivots, trimmed/full-rect meshes, runtime atlas loading and animation frame changes. A metadata/property assignment is not evidence that the atlas render is correct.

Sources: [sprite-local UV source study](https://www.cyanilux.com/tutorials/sprite-local-uv/) (2024 assumptions qualified above), [6.7 Sprite Custom Lit](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/built-in/shaders-in-universalrp/prebuilt-shader-graphs-urp/sprite-custom-lit), [atlas engine guidance](../2d/2d-renderer-asset-atlases.md).
