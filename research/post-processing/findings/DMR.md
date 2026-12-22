# DMR: depth of field, motion blur, AO, SSR and other screen-space effects

## Sources reviewed
- AMD FidelityFX Depth of Field 1.1 technical design: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/depth-of-field/ (retrieved 2026-12-22; revision DoF 1.1; licence not stated on page, SDK is MIT per its License page link; status done)
- Intel XeGTAO README: https://github.com/GameTechDev/XeGTAO (retrieved 2026-12-22; revision archived 2024-04-22, 29 commits; licence MIT; status done)

## Findings

### DMR-F01: CoC is one multiply-add on raw depth: |z * CocScale + CocBias|, constants folded on the CPU
- Topics: dof
- Claim: FidelityFX DoF derives the thin-lens CoC radius, substitutes the z-buffer to view-depth mapping, and reduces it to `abs(z * scale + bias)`; scale and bias come from the projection matrix and lens (aperture, focal length, focus distance) via CPU helpers. Sign separates fields (negative far, positive near); radius is in half-resolution pixels and clamped by a limit factor of image height that can also restrict the effect to near- or far-only.
- Mechanism: for a perspective z-buffer, view depth is 1/(a*z+b), and the thin-lens CoC is linear in 1/depth, so the whole chain is linear in raw z; no linearize, no divide per pixel.
- Conditions: helps any CoC pass (ALU, not bandwidth). Not valid for orthographic projection (depth already linear; formula differs). Reverse-Z flips the sign convention only in the tiling pass.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: URP Gaussian uses a linear Start/End ramp, Bokeh a physical CoC (URS-F11, F12); the folded form is a custom implementation.
- Implementation: `half coc = abs(rawDepth * _CocScale + _CocBias);` with `_CocScale/_CocBias` set once per camera.
- Verify: image diff against a linearize-then-thin-lens reference; ALU count in the CoC pass.
- Evidence: E1 (vendor technique documentation, derivation shown).
- Sources: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/depth-of-field/ (section Circle of Confusion).
- Overlaps: URS-F11/F12 describe Unity's CoC passes; no existing knowledge topic covers CoC math.

### DMR-F02: Tile min/max CoC, dilation and per-tile classification skip work for in-focus and single-field tiles
- Topics: dof, compute
- Claim: FidelityFX DoF builds a tile map of min and max CoC plus the global max radius, dilates it (scatter-as-gather, kernel = global max), and classifies tiles at the start of the blur: tiles with radius below half a half-res pixel are copied straight through; tiles in one field skip the other field's code; tiles with a small near/far spread use equal weights.
- Mechanism: blur cost scales with kernel area; most of a frame is usually in focus or far-only, so per-tile branching removes the expensive gather where it cannot change the result. Dilation is needed because a large near CoC bleeds into neighbouring tiles.
- Conditions: gain depends on how much of the screen is in focus; a wide-open aperture over the whole view gives little. Tile classification needs a branch that is coherent per wave (tile = thread group) to pay off.
- Applies to: all pipelines; desktop, console; compute (CS 6.2+, Vulkan GLSL 4.50 for the SDK).
- Unity 6.7: HDRP DoF classifies tiles with indirect dispatch (URS-F30); URP Gaussian and Bokeh have no tile classification (URS-F11, F12): custom implementation needed in URP.
- Implementation: 16x16 tile reduction of min/max CoC into an RG16F texture, a dilation pass, then branch per thread group in the blur.
- Verify: GPU time of the blur pass with the focus plane covering the whole screen vs a shallow focus; RenderDoc thread-group occupancy.
- Evidence: E1 (vendor technique documentation; no timings published).
- Sources: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/depth-of-field/ (Pass list: tile map creation, dilation, classification).
- Overlaps: URS-F30 agrees for HDRP; shader topic compute-dispatch (shader-gpu-knowledge branch) for indirect dispatch.

### DMR-F03: Near field by scatter-as-gather with hole fill; far field by outside-in ring gather; both at half resolution
- Topics: dof, filtering, downsampling
- Claim: FidelityFX DoF separates fields by CoC sign. Near field is a scatter-as-gather weighted by normalized inverse CoC with opacity in alpha; background samples accumulate as a fill colour that patches holes behind blurred foreground. Far field gathers rings from the outside in (Abadie 2018) into a current and a previous-rings bucket. The whole blur runs on a bilaterally downsampled half-resolution MIP chain (4 MIPs); the 2x2 downsample zero-weights pixels whose CoC differs by more than one pixel from the top-left one.
- Mechanism: scatter (one sprite per pixel) is bandwidth and blend heavy; gather reads a neighbourhood instead, and the dilated tile CoC bounds the gather radius. Separate layers prevent a sharp background from leaking into a blurred foreground and the reverse.
- Conditions: half resolution cuts blur cost to about a quarter (theory, pixel count); costs thin-edge accuracy, fixed by the combine pass (DMR-F04). Single depth per pixel: transparents and volumetrics are not handled.
- Applies to: all pipelines; all GPUs; compute.
- Unity 6.7: URP Bokeh is a single-layer 43-tap half-res gather with near/far weights (URS-F12); HDRP has separate near/far passes. A two-layer URP DoF is custom.
- Implementation: write near RGBA (alpha = coverage) and far RGB + weight to two half-res targets.
- Verify: image diff at foreground silhouettes over a sharp background; GPU time per pass.
- Evidence: E1.
- Sources: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/depth-of-field/ (Near-field blur, Far-field blur, Bilateral downsampling).
- Overlaps: URS-F12 (Bokeh weights near/far in one pass) consistent; FLT covers bilateral downsampling in general.

### DMR-F04: Large-kernel DoF stays affordable by sampling inner rings from coarser MIPs and fixing small CoC at full resolution
- Topics: dof, downsampling, filtering
- Claim: FidelityFX DoF quality sets the maximum ring count (sample count grows roughly quadratically with it); in flat regions it merges rings, taking inner rings from higher MIP levels so fewer samples cover the same circular kernel (higher merge levels give blocky artifacts). The combine pass median-filters near and far (3x3, luminance), upsamples bilinearly with far validity renormalised, and applies a fixed full-resolution 3x3 blur only where CoC is 0.5-2 pixels, suppressed when near opacity exceeds 0.3.
- Mechanism: kernel area grows with radius squared; MIP sampling keeps tap count bounded while bandwidth per tap stays low. Small CoC is cheaper and sharper done at full resolution than via the half-res layer.
- Conditions: ring merge only where the region is flat (similar CoC), else halos; the median costs 9 taps x 2 layers at half-res.
- Applies to: all pipelines; all GPUs; compute.
- Unity 6.7: custom implementation needed (URP Bokeh has a fixed kernel, URS-F12).
- Implementation: expose ring count as the quality knob; compute ring count per tile from its dilated max CoC.
- Verify: count taps per pixel in RenderDoc at max CoC; check blockiness in flat bokeh areas.
- Evidence: E1.
- Sources: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/depth-of-field/ (Quality settings, Ring merging, Combination pass).
- Overlaps: none in knowledge/; URS-F12 (no URP sample-count control) agrees.

### DMR-F05: XeGTAO: 3 slices x 6 steps at full resolution measured 0.56 ms at 1080p on RTX 2060; bent normals add about 25%
- Topics: screen-space, compute, formats
- Claim: XeGTAO (MIT, archived 2024) runs three compute passes: PrefilterDepths (view-space depth in a 16-bit float MIP chain), MainPass (GTAO, outputs raw AO plus packed edges) and a 5x5 depth-aware spatial denoise. High preset = 3 slices x 6 samples (18 per pixel); a lower preset = 2 x 4 (8). Stated timings, High preset: about 0.56 ms at 1920x1080 on RTX 2060, 1.4 ms at 3840x2160 on RTX 3070, 2.39 ms at 1920x1080 on Intel i7-1195G7 integrated graphics. Bent normals (RGBA8, AO in alpha) add roughly 25%. Full resolution by default (the original GTAO paper used half). Spatial denoise only; with TAA it adds temporal noise offsets and lets TAA accumulate.
- Mechanism: the depth MIP chain keeps far samples cache-friendly; 16-bit view depth halves fetch bandwidth; edges are stored so the denoiser does not refetch depth.
- Conditions: relying on TAA for accumulation means noise or ghosting follows TAA's history; without TAA, more slices or a heavier denoise are needed. iGPU cost is about 4x a mid desktop GPU at equal resolution (vendor figures).
- Applies to: all pipelines; desktop and integrated; D3D12 compute (sample).
- Unity 6.7: URP SSAO Volume Override Mode GTAO and HDRP Ambient Occlusion are built in (see DMR-F12); XeGTAO itself is custom.
- Verify: GPU marker per AO pass; compare against Unity's GTAO at the same resolution.
- Evidence: E2 (vendor sample README timings; drivers not stated).
- Sources: https://github.com/GameTechDev/XeGTAO (README: presets, timings, FAQ).
- Overlaps: urp-ao-ssr.md (GTAO 1.8-1.9x SSAO, GTX 1080 Ti) agrees in direction: GTAO is affordable but not free.

## Rejected

## Open questions

## Discovered sources
