# Audit: post-processing coverage before this work

Read 2026-12-22 at origin/main 6c4b177 (2.17.10) and origin/shader-gpu-knowledge (PR #103, not merged).

## What exists

| Topic | Bytes | Holds | Room |
| :---- | ----: | :---- | :--- |
| rendering-engine/post-processing.md | 3,318 | Volume evaluation cost, Volume Update Mode, Unity's cheap vs costly effect list, Bloom filter and DoF mode settings, motion blur modes, STP limits, HDRP SSR, Use Exposure, On Tile Post Processing feature | 266 B |
| rendering-engine/urp-ao-ssr.md | 2,900 | AO override defaults, GTAO vs SSAO (V45-F15 measured 1.8-1.9x), presets, SSR presets, custom shader keywords | 684 B |
| rendering-engine/render-graph-principles.md | 3,532 | handles, culling, lifetimes, imported history, merging and framebuffer fetch, raster vs unsafe vs compute passes, Copy Color reuse, Full Screen Pass requirements, Viewer on players | full |
| rendering-engine/urp-tile-vrs-depth-fetch.md | 3,439 (3,543 in #103) | Tile-Only Mode and what forces a store, VRS, depth input attachment | full in #103 |
| rendering-engine/urp-upscaling.md | 3,550 | Scaling Mode, upscaler list, skip conditions, reactive mask, runtime switch, hardware dynamic resolution | full |
| rendering-engine/urp-settings.md | 3,562 (3,570 in #103) | framebuffer fetch in features, Opaque Downsampling vs merging, HDR 64-bit cost, mobile AA | full |
| rendering-engine/urp-settings-checklist.md | 2,830 | LUT size lowest, Grading Mode LDR, Fast sRGB, HDR 32-bit, Opaque Downsampling | 754 B |
| rendering-engine/gpu-load.md | 3,582 (3,575 in #103) | resolution, post item by item, AA has no fixed ranking | full |
| authoring/post-processing-grading.md | 3,569 | Volume setup, profile vs sharedProfile, override caching, LUT authoring, AO, flares, motion blur | full |
| authoring/shaders-urp-features.md | 3,567 | Full Screen Pass feature, Render Graph feature skeleton (AddBlitPass, swap cameraColor) | full |
| authoring/cameras-stacking-capture.md | 3,532 | post only on the last stacked camera, Render Objects instead of a second camera | full |
| platforms/xr-resolution-foveation.md | 3,531 | 6.7 skips foveation on post and final blit (Quest, OpenXR 1.19+) | full |
| ui/ui-gpu-cost.md | 1,602 | full-screen fake-blur backdrops are costly overdraw | room |
| shaders/* (#103) | - | tile passes (load/store, memoryless, framebuffer fetch, MSAA resolve on tile, tile storage and B10G11R11), "post: fragment first" on Mali and Adreno, Gather, explicit mips, compute dispatch, groupshared and banks, wave intrinsics, precision, approximations, verification | new |

## Gaps (what the task needs and nothing covers)

- Post architecture: full-screen triangle, injection points, shader-level fusion vs Render Graph merging, ping-pong and target reuse, final blit, backbuffer, URP's own pass order and which effects UberPost fuses.
- Bandwidth arithmetic: bytes per pixel, traffic per pass at 1080p, 1440p, 4K, mobile and stereo, labelled as theory; format choice for HDR and single-channel intermediates.
- Filtering math: separable kernels, bilinear sample pairing, normalization, downsample and upsample filters (box, tent, 13-tap, Kawase, dual), mip chains, single-pass downsampling, bilateral and depth-aware upsampling.
- Effect-by-effect costs and alternatives (about 38 effects), beyond the URP settings already listed.
- Compute vs raster for full-screen work, tile classification, halo loading (general compute rules live in #103).
- Temporal: TAA internals, clamping, history rejection, jitter, reactive masks, motion vector correctness, ghosting.
- Color: LUT building and when URP rebuilds it, 2D strip vs 3D, analytic vs LUT tone mapping, exposure, dithering.
- CPU side: Volume stack cost, profile access, material and keyword lifecycle, pass registration, skipping inactive effects, variants, warm-up.
- Platform differences for post (desktop, integrated, Mali, Adreno, Apple, console, XR, web, 2D Renderer, high-DPI).
- A diagnosis table for post symptoms (Bloom costs ms, 4K blow-up, unexpected Copy Color or prepasses, failed merges, on-tile fallback, ghosting).

## To verify (possibly outdated or unconditioned)

- post-processing.md: "Disable Bloom High Quality Filtering" and the Gaussian / Dual / Kawase cost statements come from the manual: check against URP 17.7 Bloom source and a measurement.
- post-processing.md and gpu-load.md: Unity's "less intensive" effect list has no figures; keep it as Unity's statement, add measured conditions where probes allow.
- urp-settings-checklist.md "LUT size lowest acceptable": check when the LUT pass runs (every frame or on change) in 17.7 source.

## Placement

The rendering-engine INDEX (2,544 of 2,560 B) and most related topics are full. Proposed: a new category
`knowledge/post-processing/` (own INDEX, on demand like `shaders/`), existing topics kept and linked, edits
to files #103 also touches kept to a line or two. Pending the owner's decision (PROGRESS.md).
