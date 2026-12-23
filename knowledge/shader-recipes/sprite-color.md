# SRA-27: Sprite palettes, hit flashes and color states

Follow [conventions](conventions.md), using the actual [sprite target](../shader-authoring/sprites-atlases.md). Preserve source alpha × renderer tint alpha, SpriteMask and sorting; atlas UV samples the source while local UV drives gradients.

**Properties/assets:** `_Palette` color texture, `_IndexMap` linear lossless point-filtered texture when indexed, `_FlashColor`, `_FlashAmount` [0,1], `_GrayAmount` [0,1], `_GradientTop`/`_GradientBottom`, `_Transition` [0,1]. Suggested flash 1 for 0.06 s is an artistic timing start, not a universal damage cadence.

**Graph:** source sample RGB → palette/recolor path → Lerp FlashColor by FlashAmount → apply intended renderer tint → output color; original alpha × tint alpha → Alpha. For a vertical gradient use local UV Y → Lerp bottom/top → multiply or mask blend. Grayscale uses a declared luminance transform; selective color derives a smooth hue/color tolerance mask and blends grayscale/original.

**HLSL indexed palette:** recover integer index from the explicit stored encoding, sample `(index+0.5)/paletteWidth` with point filtering; preserve source coverage. Do not compare compressed/gamma-decoded RGB for exact index equality. [Color/palette contract](../shader-techniques/color-gradients.md). Texture transitions Lerp colors/coverage in a matching premultiplied/straight convention; blending RGB independently of coverage can create fringes.

**Variations:** hit/damage flash lerps toward a designed color; invincibility uses a bounded on/off/pulse envelope with readable gameplay timing; palette swapping changes palette row/texture; grayscale/selective color uses masks; emission regions use a distinct mask/intensity. A source outline/normal map should not be recolored as if it were diffuse art. Color replacement tolerances are artistic and can change with import/compression.

Runtime sends state through cached IDs and the renderer-compatible per-object/material route; don't create a new material per flash. Per-sprite data and batching consequences follow the existing measured guidance, not an old tutorial assumption. Low: tint/flash; richer: indexed palette, multiple controlled regions and animated gradient.

Verify exact palette endpoints/rows, alpha over black/white, sprite replacement/atlas repack, flip, Canvas-like opacity assumptions (SpriteRenderer is separate), and tiny pixel art. Pixel-perfect output additionally needs camera/PPU/resolution alignment; point sampling alone is insufficient. [Retro recipe](retro.md).

Sources: [Book of Shaders color](https://thebookofshaders.com/06/), [sprite local UV](https://www.cyanilux.com/tutorials/sprite-local-uv/). [Existing sampling](../shaders/texture-sampling.md).
