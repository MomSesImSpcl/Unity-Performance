# PPA-05: Pixelation, palettes, posterization and dithering

Follow [conventions](conventions.md). Goal: a coherent logical pixel/palette style, not merely a low-resolution screenshot. Define camera/PPU alignment, source/output resolutions, filter and exact palette encoding. [2D/orthographic](../post-processing-authoring/2d-orthographic.md).

**Controls:** `_LogicalSize` positive integer Vector2, `_Levels` >=2, `_Palette`/`_IndexMap`, `_DitherStrength` and grid origin. Artistic start: choose a reference logical height (e.g. 180 or 240) from art/UI needs, then preserve integer scaling when required; no single resolution fits all games.

**Graph pixelation:** normalized UV → Multiply LogicalSize → Floor → Add 0.5 → Divide LogicalSize → source sample. HLSL `uv=(floor(uv*size)+0.5)/size`. This samples cell centers; actual low-res rasterization additionally changes geometry coverage/AA. Nearest upscale and fractional viewport/camera movement need a deliberate policy.

**Palette:** a linear lossless point-filtered index map → recover integer ID → palette texel center. Ordinary final RGB needs an explicit nearest-palette/quantization comparison domain; a scene-lit pixel is not an exact source index. Posterize bounded signal with `floor(x*(n-1)+0.5)/(n-1)` after declaring clamp/range. [Color math](../post-processing-authoring/color-math.md).

**Dither:** ordered/Bayer threshold matrix `(rank+0.5)/count` at logical-pixel coordinates; perturb quantization boundary by strength with explicit endpoint policy. A 2×2 rank example is [[0,2],[3,1]]. Blue-noise dithering uses an actual suitable distribution/texture, not a renamed sin hash. Temporal seed changes interact with AA/history and may flicker. Don't let final tonemapping invent colors if exact palette output is required; choose the stage accordingly.

Variations: monochrome/duotone/limited-palette, retro console low-res display, pixelated transition, palette fades. Geometry vertex snapping/affine mapping requires material/vertex work and isn't achieved by post alone. [CRT/VHS](crt-vhs.md) can be a later display layer. Low: pixel center sample; richer: integrated logical camera/palette/dither and sharp later UI.

Verify exact palette bins/endpoints, pixel grid under slow motion, aspect/resize, thin geometry, UI/text and stable dither. Moire means unresolved frequencies or mismatched grids; point filtering alone doesn't ensure pixel-perfect output. [Existing per-pixel/sampling rules](../post-processing/per-pixel-effects.md).

Sources: [Lettier pixelization](https://lettier.github.io/3d-game-shaders-for-beginners/pixelization.html), [existing 2D art pipeline](../2d/2d-art-pipeline.md).
