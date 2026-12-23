# SRA-18: Pixel, palette, dither and retro geometry

Follow [conventions](conventions.md). Distinguish low-resolution rasterization, nearest texture filtering, palette quantization and vertex/UV distortion; they recreate different cues. Material-space or fullscreen implementation determines scope.

**Controls:** `_VirtualResolution` positive Vector2 pixels, `_Palette`/`_IndexMap`, `_Levels` integer >=2, `_DitherStrength` >=0, `_SnapGrid` positive pixels and `_AffineAmount` [0,1]. These are artistic scales. UI and gameplay indicators may need a separate full-resolution path.

**Graph pixelation:** normalized screen UV → Multiply virtual resolution → Floor → Add 0.5 → Divide resolution → sample scene input. For sprites use texel-local coordinates with the [atlas contract](../shader-techniques/atlas-uv.md), not the full atlas dimensions as a sprite size. Point filtering alone does not align camera motion/geometry to a pixel grid.

**Palette HLSL:** quantize scalar/color or decode an exact index → point-sample palette texel center. An ordered threshold perturbs a quantization boundary in a declared color space; it is not automatically blue noise. Match pattern scale to the virtual pixel grid. [Color/palette encoding](../shader-techniques/color-gradients.md), [dither coverage](../shader-techniques/transparency.md).

**Vertex snap HLSL:** transform to clip, divide XY by nonzero W, quantize to a chosen NDC/pixel grid, then multiply back by W while preserving Z/W. Near-plane behavior needs guarding. Affine UV emulation can interpolate `uv*w` plus w, then divide in the fragment to undo perspective correction; test actual interpolation conventions/API. This deliberately distorts textures and is not ordinary correct perspective interpolation. Graph may need custom interpolators/function or a handwritten pass.

**Variations:** pixel art emphasizes pixel-grid camera/PPU and limited palettes; retro-console style adds vertex jitter/affine mapping/fog; low-poly uses faceted normals; VHS/CRT are [screen effects](fullscreen-stylization.md). Do not combine every retro artifact by default.

Low route: point textures and controlled low-resolution camera output; richer: explicit palette/dither, custom interpolation and mesh snapping. Runtime adjusts intended style/transition properties, not the camera projection matrix accidentally.

Verify slow camera motion, thin geometry, near-plane crossing, UI text, palette endpoints, different resolutions and atlas neighbors. Shimmer may come from geometry/camera misalignment, not texture filtering. [Existing numerical/stage rules](../shaders/shader-numerics.md).

Sources: [Book of Shaders patterns](https://thebookofshaders.com/09/), [existing 2D pipeline](../2d/2d-art-pipeline.md).
