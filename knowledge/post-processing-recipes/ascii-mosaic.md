# PPA-07: ASCII, mosaic and stippled image construction

Follow [conventions](conventions.md). Goal: replace image regions with coherent cells/glyphs/marks. Inputs: source color/luminance, glyph or tile atlas with documented coverage order, logical grid and optional orientation data. UI may render separately for readable text.

**Properties:** `_GridSize` positive Vector2, `_GlyphCount` positive integer, `_GlyphAtlas`, `_InkColor`/`_PaperColor`, `_ColorStrength` [0,1], `_Seed`. Artistic start: cell around 8×12 output pixels for a readable glyph; tune to the atlas/display, not a universal font size.

**Graph/Custom Function:** UV × GridSize → Floor cell ID and Fraction cell-local UV. Sample source at cell center or a deliberately averaged cell value → luminance → quantized glyph index. Map local UV and index to padded atlas UV; sample glyph coverage; Lerp paper/ink or source-colored ink. HLSL uses the same integer/index/texel-center contract. Per-pixel source sampling without shared cell value makes a glyph change within its own cell.

Order glyphs by measured/authored coverage, not arbitrary character code; interpolate between cells only if intended. Atlas origin, padding/filtering and clamp policy matter. A bitmap/SDF font atlas has its own coverage/scale convention; ordinary UI text shaping is a different system. Do not assume arbitrary Unicode code points map to atlas cells.

**Mosaic:** stable cell ID → tile/color chosen from source average and optional seeded variation. Voronoi-style mosaic needs a stable cell-distance field; jitter shouldn't resample randomly each frame. **Stippling:** threshold a stable dot/noise distribution by inverse luminance; point density/size determines coverage, with appropriate filtering. A blue-noise-looking screen is not proof of blue-noise generation.

Low: pixel-grid luminance → small glyph atlas; richer: directional glyph selection, area averages, edge-aware density or authored tile libraries. Compute can build a cell-summary texture, but a separate scheduling/ownership path is required. [Compute](../post-processing-authoring/compute.md), [color/filter math](../post-processing-authoring/spatial-filters.md).

Runtime controls grid/style blend and stable event seed; preserve identity at blend 0. Verify cell-center behavior, endpoints/glyph bounds, contrasting tiny details, aspect, minification and slow camera motion. Moire/aliasing usually means marks exceed output resolution. [Existing sampling](../shaders/texture-sampling.md).

Sources: [Lettier pixelization](https://lettier.github.io/3d-game-shaders-for-beginners/pixelization.html), [Book of Shaders](https://thebookofshaders.com/).
