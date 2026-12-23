# PPA-28: Vintage film, VHS, retro console and pixel art

Follow [conventions](conventions.md). Goal: coherent era/media cues. These families differ in asset design, rasterization, palette and display artifacts; combine only the cues intended by the art direction.

| Variation | Prerequisite / tone-palette / stack |
| --- | --- |
| Vintage film | Motivated photographic light/composition and an intended film reference; designed contrast/black level/highlight roll-off, restrained warm/sepia or faded palette; optional grain/halation/scratches/leaks |
| VHS | Video-like palette/chroma treatment, stable readable values; tracking/row offsets, color bleed/dropouts/noise, optional display CRT; not mandatory affine geometry |
| Retro console | Low-poly/material/texture/camera choices and logical render size first; limited palette/fog/dither, optional vertex snap/affine mapping in material/vertex stages; presentation upscale/CRT afterward if requested |
| Pixel art | Authored pixel silhouettes/palette and camera/PPU/grid alignment; exact palette/point filtering/logical resolution contract; restrained effects aligned to that grid and readable UI |

**Artistic starts:** neutral exposure and output transform first; choose a logical resolution from the artwork, reduce decorative effects to zero, then add mild grain/scanline/grade. A fixed “240p + VHS + wobble” preset is not generally appropriate. Warm/cold balance, shadow detail and saturation follow the actual reference/media rather than an arbitrary sepia matrix.

Implementation links: [film](cinema-film.md), [CRT/VHS](crt-vhs.md), [pixel/palette/dither](pixel-palette.md). Graph/HLSL follows the same source-grid, channel, mask and filtering contracts; shader/geometry work supplies vertex/UV distortion that post cannot recreate from a completed image. [2D/orthographic](../post-processing-authoring/2d-orthographic.md).

Ordering: logical world image/palette treatment, chosen image grade and display simulation, then intentionally sharp or simulated UI. Actual built-in pass order is fixed; custom stages/capture must match that intention. Runtime controls style blend/bounded phases and recreates capture/history on descriptor changes.

Low: coherent art/camera with one palette or grain cue; richer: distinct logical/output grids, media-specific chroma/temporal treatment and material-stage artifacts. Verify slow pans, tiny text, diagonal lines, palette endpoints, minification/moire, aspect and resize. Grain/filtering can introduce unwanted colors into an exact palette path; post tonemapping can do the same.

Sources: [Lettier pixelization](https://lettier.github.io/3d-game-shaders-for-beginners/pixelization.html), [Cyanilux CRT](https://github.com/Cyanilux/URP_RetroCRTShader), [existing per-pixel authority](../post-processing/per-pixel-effects.md).
