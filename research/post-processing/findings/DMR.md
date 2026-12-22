# DMR: depth of field, motion blur, AO, SSR and other screen-space effects

## Sources reviewed
- AMD FidelityFX Depth of Field 1.1 technical design: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/depth-of-field/ (retrieved 2026-12-22; revision DoF 1.1; licence not stated on page, SDK is MIT per its License page link; status done)
- Intel XeGTAO README: https://github.com/GameTechDev/XeGTAO (retrieved 2026-12-22; revision archived 2024-04-22, 29 commits; licence MIT; status done)
- AMD FidelityFX CACAO 1.4 technical design: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/combined-adaptive-compute-ambient-occlusion/ (retrieved 2026-12-22; revision CACAO 1.4; licence not stated on page (SDK MIT); status partial, last 10% of page and timings not read)
- AMD FidelityFX SSSR 1.5 technical design: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/stochastic-screen-space-reflections/ (retrieved 2026-12-22; revision SSSR 1.5; licence not stated on page (SDK MIT); status partial, traversal and denoiser sections truncated)
- McGuire, Hennessy, Bukowski, Osman, "A Reconstruction Filter for Plausible Motion Blur", I3D 2012: https://casual-effects.com/research/McGuire2012Blur/McGuire12Blur.pdf (retrieved 2026-12-22 as PDF into a scratchpad folder, text extracted, nothing executed; revision as published; licence author-hosted copy, copyright ACM/authors; status done)
- Unity URP 17.7 SSR renderer feature: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/ScreenSpaceReflectionRendererFeature/`, `ShaderLibrary/ComputeScreenSpaceReflection.hlsl`, `ShaderLibrary/GlobalIllumination.hlsl` (retrieved 2026-12-22; revision 17.7.0 sha1 247aa70; licence Unity Companion License; status done)
- Unity HDRP 17.7 motion blur and depth of field: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/MotionBlur*.compute`, `DoF*.compute`, `Runtime/PostProcessing/Components/DepthOfField.cs`, `Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs` (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done)
- Unity URP 17.7 SSAO/GTAO: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ScreenSpaceAmbientOcclusion/GTAOPass.cs`, `Runtime/Overrides/ScreenSpaceAmbientOcclusionVolumeOverride.cs` (retrieved 2026-12-22; revision 17.7.0 sha1 247aa70; licence Unity Companion License; status done)
- Bend Studio, "Inside Bend: Screen Space Shadows": https://www.bendstudio.com/blog/inside-bend-screen-space-shadows/ (retrieved 2026-12-22; revision page as of retrieval; licence not stated on page; status done, high-level only)
- Bend Studio screen space shadow GPU header `bend_sss_gpu.h`, read from the copy in ezEngine: https://github.com/ezEngine/ezEngine/blob/dev/Data/Base/Shaders/Pipeline/bend_sss/bend_sss_gpu.h (retrieved 2026-12-22 via GitHub API; revision as vendored there, header "Copyright 2023 Sony Interactive Entertainment"; licence Apache-2.0; status done)
- Unity HDRP 17.7 contact shadows: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/Lighting/Shadow/ContactShadows.compute`, `ContactShadows.cs` (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done)
- Unity URP 17.7 volumetric fog renderer feature: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/Fog/` (retrieved 2026-12-22; revision 17.7.0 sha1 247aa70; licence Unity Companion License; status done)
- Mitchell, "Volumetric Light Scattering as a Post-Process", GPU Gems 3 ch. 13: https://developer.nvidia.com/gpugems/gpugems3/part-ii-light-and-shadows/chapter-13-volumetric-light-scattering-post-process (retrieved 2026-12-22; revision online edition; licence not stated (book free online); status done)
- Jump flooding algorithm: https://en.wikipedia.org/wiki/Jump_flooding_algorithm and Rong and Tan project page https://www.comp.nus.edu.sg/~tants/jfa.html (retrieved 2026-12-22; licence CC BY-SA (Wikipedia), "(c) NUS" (project page); status done)
- Unity HDRP 17.7 distortion and URP opaque texture downsampling: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDRenderPipeline.RenderGraph.cs`, `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Data/UniversalRenderPipelineAsset.cs` (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done)
- McGuire and Mara, "Efficient GPU Screen-Space Ray Tracing", JCGT 3(4) 2014: https://jcgt.org/published/0003/04/04/paper.pdf (retrieved 2026-12-22 as PDF into a scratchpad folder, text extracted, nothing executed; revision as published; licence CC BY-ND 3.0; status done)
- Unity URP 17.7 decals and fog include: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/DecalRendererFeature.cs`, `ShaderLibrary/Fog.hlsl` (retrieved 2026-12-22; revision 17.7.0 sha1 247aa70; licence Unity Companion License; status done)
- NVIDIA nvpro-samples gl_ssao (HBAO classic vs cache-aware deinterleaved): https://github.com/nvpro-samples/gl_ssao (retrieved 2026-12-22; revision default branch README; licence Apache-2.0; status done)
- Unity URP 17.7 AO shaders and HDRP 17.7 SSR: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/Utils/GTAO.compute`, `ShaderLibrary/SSAOCommon.hlsl`, `ShaderLibrary/SSAO.hlsl`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/Lighting/ScreenSpaceLighting/ScreenSpaceReflections.compute` (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done)
- NVIDIA GraphicsSamples (task source): https://github.com/NVIDIAGameWorks/GraphicsSamples (retrieved 2026-12-22; HTTP 404, repository no longer public; status not available)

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

### DMR-F06: SSSR traces only where it pays: roughness threshold, per-quad ray budget, variance-guided extra rays, environment fallback
- Topics: screen-space, temporal, compute
- Claim: FidelityFX SSSR classifies tiles before tracing: pixels rougher than `roughnessThreshold` skip the trace and take the prefiltered environment map (with a BRDF LUT); `samplesPerQuad` sets the minimum rays per 2x2 quad, and with temporal variance guidance a quad traces up to four rays when last frame's luminance variance exceeded `varianceThreshold`. Rays and denoise tiles are appended to lists (R32_UINT) with a counter for indirect dispatch. Traversal walks a 7-level R32_FLOAT Hi-Z pyramid built in one pass (SPD); the step rate falls from full for mirrors to quarter for glossy surfaces. Rays that miss also fall back to the environment map. Radiance is RGBA16F; variance history R16F.
- Mechanism: ray cost is per traced pixel, so culling rough pixels and sharing rays across a quad cuts work in proportion; indirect dispatch avoids idle threads. The denoiser (temporal plus spatial) recovers quality from sparse rays.
- Conditions: helps scenes with few glossy surfaces; a wet, mirror-like floor covering the screen pays nearly full cost. Sparse rays plus temporal denoise ghost on disocclusion and need good motion vectors.
- Applies to: all pipelines; desktop and console; D3D12 CS 6.2+, Vulkan.
- Unity 6.7: HDRP SSR (PBR accumulation mode) is built in; URP SSR has a Minimum Smoothness cut but no ray lists (DMR-F07); SSSR itself is custom.
- Verify: ray counter readback or GPU time vs the share of glossy pixels; image diff at roughness threshold edges.
- Evidence: E1 (vendor technique documentation; no timings in the read part).
- Sources: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/stochastic-screen-space-reflections/ (classification, hierarchical depth, resources).
- Overlaps: urp-ao-ssr.md (higher Minimum Smoothness so fewer materials trace) agrees.

### DMR-F07: URP 6.7 SSR: raster main pass on a min-depth pyramid, optional temporal filter, and a coverage alpha that skips probe sampling
- Topics: screen-space, temporal, formats, unity-compat
- Claim: presets Fastest (quarter res, bilinear upscale, Linear, 16 steps, 3 refinement steps), Balanced (half, bilinear, Linear, 32), High Quality (half, bilateral upscale, Hierarchical, 64) and Best Quality (full res, bilateral, Hierarchical, 64). Hierarchical builds a min-depth pyramid every frame ("SSR - Depth Pyramid", depth copy R16 or R32 float by depth bits). The main pass is a raster pass; an "SSR - Temporal Filtering" pass uses SSR colour history. When not After Opaque, rays sample last frame's colour (raw or before-transparents history), reprojected with motion vectors. Box Blur roughness uses auto-generated mips; Gaussian builds a blur pyramid. Colour is RGBA16F for HDR, else RGBA8. The result alpha is a fade (view-cone toward camera, ray length unless Hi-Z, screen-edge fade, strength); the lit shader lerps SSR over the probe and skips probe sampling where SSR covers the pixel fully.
- Mechanism: confidence in alpha lets a cheap probe fill misses; the pyramid lets Hi-Z rays skip empty space at the cost of a pyramid build per frame.
- Conditions: Hi-Z pays when rays are long and step counts high; for short rays at low resolution Linear with 16-32 steps can be cheaper because it skips the pyramid (Fastest/Balanced presets do so). Edge fade hides screen-border misses; no off-screen data exists.
- Applies to: URP; all; all URP graphics APIs.
- Unity 6.7: built in (Screen Space Reflection renderer feature and Volume Override).
- Verify: Frame Debugger or Render Graph Viewer passes "SSR - Depth Pyramid", "SSR - Main Pass", "SSR - Temporal Filtering"; GPU time per preset.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/ScreenSpaceReflectionRendererFeature/ScreenSpaceReflectionVolumeSettings.cs:95-150`; `.../ScreenSpaceReflectionPass.cs:251-260`, `:324-345`, `:484`, `:538`, `:692-725`, `:768-774`; `.../ShaderLibrary/ComputeScreenSpaceReflection.hlsl:519-556`; `.../ShaderLibrary/GlobalIllumination.hlsl:550-556`.
- Overlaps: urp-ao-ssr.md (presets, Gaussian slowest, Hierarchical builds a pyramid) agrees; Best Quality (full res) and the temporal filter and probe skip are new.

### DMR-F08: CACAO: deinterleaved quarter-size depth, adaptive importance-driven samples, edge-aware blur, optional downsampled mode
- Topics: screen-space, compute, formats, downsampling
- Claim: FidelityFX CACAO (an optimised port of Intel ASSAO) has five presets, LOWEST to HIGHEST, with HIGHEST adaptive. Prepare splits depth and normals into four half-resolution deinterleaved buffers (LOWEST keeps two, discarding half the input); MEDIUM and up build a depth MIP chain with SPD. A base pass writes obscurance (R) and 2-bit-per-direction edges (G) to RG8; on HIGHEST an importance map adds samples up to `AdaptiveSampleCountLimit`. An edge-aware blur runs 4 passes (2 at LOWEST). Depth is R16F, normals RGBA8 SNORM. It runs at native or downsampled resolution, the latter with a bilateral upsample.
- Mechanism: deinterleaving makes each sub-image's random taps cache-coherent (neighbouring threads read neighbouring texels of a smaller texture); adaptive sampling spends taps only where the base result has high variance.
- Conditions: deinterleaving helps large AO radii that thrash the texture cache; for tiny radii the extra prepare pass may not pay. LOWEST's 50% input drop shows as aliasing on thin geometry.
- Applies to: all pipelines; desktop, console; D3D12, Vulkan compute.
- Unity 6.7: custom implementation needed (URP SSAO and GTAO do not deinterleave; see DMR-F12).
- Verify: L1/texture cache hit rate in Nsight or RGP for the AO pass with and without deinterleaving.
- Evidence: E1 (vendor documentation; timings not in the read part).
- Sources: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/combined-adaptive-compute-ambient-occlusion/ (quality presets, prepare, adaptive pass, resources).
- Overlaps: none in knowledge/.

### DMR-F09: Tile-max / neighbour-max motion blur gathers along the dominant local velocity and returns early where it is below half a pixel
- Topics: motion-blur, filtering, downsampling
- Claim: McGuire et al. 2012: pass 1 TileMax takes the largest velocity per k x k tile (k = max blur radius in pixels); pass 2 NeighborMax takes the largest of the 3x3 neighbouring tiles; pass 3, at full resolution, returns the pixel unchanged if the neighbourhood max is under 0.5 pixel, else takes S taps along that dominant vector, weighting each by depth order and velocity spread (foreground blurs over background, background seen through blurry foreground, mutual blur), order-independent. Reported: 3 ms at 1280x720 on GeForce 480 with camera motion blurring every pixel; 6.2 ms at k = 31, 3.0 at 15, 2.8 at 7, 2.7 at 5; Xbox 360 1.5 ms at k = 5; S = 15 at 720p.
- Mechanism: a bounded scatter becomes a gather over a known direction and length, so cost is S taps per blurred pixel plus two tiny tile passes; the early-out makes static regions nearly free.
- Conditions: a single dominant direction per neighbourhood misblurs crossing motions (rotating wheels over a panning background); too-low S shows banding, masked with per-pixel jitter.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: HDRP Motion Blur uses tile max and neighbourhood tiles (DMR-F10); URP Motion Blur has no tiles and no early-out (URS-F13): custom implementation needed in URP.
- Verify: GPU time with a static camera vs a fast pan; the early-out should drop static frames to the tile passes.
- Evidence: E2 (paper measurements, 2012 hardware, driver not stated).
- Sources: McGuire12Blur.pdf, section 3 (algorithm, listing 1) and section 5 (timings).
- Overlaps: URS-F13 and URS-F30 agree; post-processing.md motion blur bullet (lower Quality) unaffected.

### DMR-F10: HDRP motion blur: 32-px tiles (16 with scattering), neighbourhood max, wave-uniform early-out and a fast path
- Topics: motion-blur, compute, unity-compat
- Claim: HDRP builds motion-vector tiles (TILE_SIZE 32, or 16 with the SCATTERING keyword), merges and dilates them over the neighbourhood, then in the gather kernel: early-out when the neighbourhood max is at or below `_MinMotionVecThreshold`; a fast path (plain point taps both ways along the vector, no depth weighting) when the max is under a third of the screen magnitude and the min/max ratio shows uniform motion; otherwise the full depth-aware slow path. On platforms with wave intrinsics both decisions are made uniform per wave with `WaveActiveAllTrue`.
- Mechanism: per-wave uniform branches avoid divergence; uniform-motion tiles (pure camera pans) skip the expensive depth classification.
- Conditions: early-out pays on static or slow views; a camera spin puts every tile on the fast path; mixed object motion forces the slow path. Very wide blurs fall back to slow path on purpose (gathered min vs scattered max mismatch).
- Applies to: HDRP; desktop, console; compute with wave intrinsics where supported.
- Unity 6.7: built in (HDRP Motion Blur; Minimum Velocity drives the early-out threshold per UDC-F29). URP lacks it (URS-F13).
- Implementation: in a URP custom pass, an 8x8 group can read its tile's neighbourhood max and `return` uniformly before any color fetch.
- Verify: HDRP debug define `DEBUG_EXECUTION` modes (force slow or fast path) in a local package copy; GPU time vs camera motion.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/MotionBlurTileCommon.hlsl:5-8`; `.../MotionBlur.compute:137-145`, `:225-249`, `:283-288`; `.../MotionBlurNeighborhoodTilePass.compute:2-8`.
- Overlaps: URS-F30 agrees; post-processing.md HDRP bullet (raise Minimum Velocity) consistent.

### DMR-F11: HDRP physically based DoF: min/max CoC tiles dilated by ceil(maxCoC / tile), slow tiles blurred separately, half or quarter resolution
- Topics: dof, compute, unity-compat
- Claim: HDRP DoF computes min/max CoC tiles, dilates them in ceil(CoC limit / tile size) iterations, builds the aperture shape buffer, and runs a separate "ComputeSlowTiles" kernel (8x8 groups) only for tiles mixing in-focus and defocused pixels, so bilinear upsampling at tile borders reads blurred data. Resolution is Quarter or Half (enum `DepthOfFieldResolution`); near and far ring counts and an adaptive sampling weight come from the quality level. Physically Based mode adds a second TAA pass (UDC-F29).
- Mechanism: dilation iterations grow with the maximum CoC, so a large CoC limit costs extra passes; slow-tile separation keeps the common case (uniform tiles) on a cheap path.
- Conditions: lowering the max CoC radius cuts dilation passes and gather radius; Quarter resolution suits 4K output, softens fine bokeh.
- Applies to: HDRP; desktop, console (shader `only_renderers` list excludes GLES and WebGPU); compute.
- Unity 6.7: built in (HDRP Depth of Field, Physically Based, Resolution, Near/Far Sample Count).
- Verify: HDRP profiler markers DepthOfFieldComputeSlowTiles and the dilation dispatch count vs CoC limit.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/DoFComputeSlowTiles.compute:1-30`; `.../Runtime/PostProcessing/Components/DepthOfField.cs:34-46`, `:238-273`; `.../Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs:3540-3610`.
- Overlaps: URS-F30 agrees; UDC-F29 (sample counts, second TAA pass) agrees.

### DMR-F12: URP 6.7 AO presets: GTAO directions x steps 1x2 / 2x4 / 4x6, compute passes with optional temporal filter; Medium also downsamples
- Topics: screen-space, compute, temporal, unity-compat
- Claim: the SSAO Volume Override quality presets map Low/Medium/High to GTAO direction count 1/2/4 and step count 2/4/6, SSAO sample count 4/8/12, blur Low/Medium/High, depth source Depth/DepthNormals/DepthNormals, and Downsample true/true/false. The GTAO path is compute: "GTAO Depth Prefilter" (downsample 2 when Downsample is on), "GTAO Compute", bilateral blur H and V kernels, "GTAO Temporal" (needs motion vectors; 4 temporal offsets and 6 rotations cycled) and "GTAO FinalBlit"; After Opaque uses a raster blit. A fragment GTAO fallback exists (2/8/16 iterations per the enum comment). The override is active only when Intensity, Radius and Falloff Distance are all above 0.
- Mechanism: per-frame rotation and offset spread few directions over time, the temporal pass accumulates them; downsample quarters the pixel count before the bilateral upsample.
- Conditions: temporal filtering needs motion vectors (adds the motion-vector pass if nothing else requested it) and ghosts on disocclusion; Downsample blurs thin contact shadows.
- Applies to: URP; compute-capable GPUs for the GTAO compute path; all URP APIs otherwise.
- Unity 6.7: built in (SSAO renderer feature + Screen Space Ambient Occlusion Volume Override).
- Verify: Render Graph Viewer pass list; GPU time per preset at the target resolution.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Overrides/ScreenSpaceAmbientOcclusionVolumeOverride.cs:44-60`, `:452-486`, `:530-580`; `.../Runtime/Passes/ScreenSpaceAmbientOcclusion/GTAOPass.cs:32`, `:76`, `:641`, `:721-1011`.
- Overlaps: urp-ao-ssr.md says "Low turns on Downsample"; source shows Medium (the default quality) also downsamples: partial contradiction, flag for the coordinator. GTAO always running the depth-normals prepass is consistent with Medium and High depth source DepthNormals; Low uses Depth.

### DMR-F13: Bend screen space shadows: one 64-thread wave marches 60 samples per pixel through a shared depth strip, with per-wave early-out
- Topics: screen-space, compute
- Claim: the Bend Studio technique (Days Gone, PS4, first used for sun shadows; Apache-2.0 sample) projects the light into screen space and dispatches waves (WAVE_SIZE 64, numthreads 64x1) along lines radiating from the light's screen position. Each wave loads its strip of depth into groupshared memory once: texture reads per thread = (SAMPLE_COUNT / WAVE_SIZE + 2) x 2, so SAMPLE_COUNT 60 (recommended start) costs 4 reads per thread, 64 costs 6. HARD_SHADOW_SAMPLES (4) give hard contact near the caster, FADE_OUT_SAMPLES (8) fade the far end. Parameters: SurfaceThickness 0.005 (non-linear depth fraction), BilinearThreshold 0.02 for depth-edge point filtering. Optional early-out against light depth bounds (e.g. skip sky) uses wave intrinsics, so DX11 needs edits.
- Mechanism: neighbouring pixels along a light ray share almost all their samples; loading once into LDS turns 60 texture reads per pixel into about 4.
- Conditions: helps fine contact detail that shadow maps miss (distance, small props); screen-space only, so off-screen and back-facing casters are lost and thin objects need the thickness guess. Not tested with wave sizes other than 64.
- Applies to: all pipelines; desktop, console (PS5, DX12 DXC); compute with wave intrinsics for early-out.
- Unity 6.7: custom implementation needed (URP has no contact or screen-space ray-marched shadows; HDRP Contact Shadows use a per-pixel march, DMR-F14).
- Verify: GPU time vs SAMPLE_COUNT; RGP/Nsight LDS usage; image diff of contact areas vs shadow-map only.
- Evidence: E2 (production source with stated read counts; no timings published on the blog).
- Sources: `bend_sss_gpu.h` lines 3-15 (licence), 25-54 (macros, read count), 80-130 (parameters, early-out), 231-235 (groupshared), 309, 394-424; https://www.bendstudio.com/blog/inside-bend-screen-space-shadows/.
- Overlaps: shader topic compute-groupshared (shader-gpu-knowledge branch) for the LDS pattern; nothing in rendering-engine/.

### DMR-F14: HDRP Contact Shadows: one 8x8 compute pass marching 10 samples (4-64) per pixel per light; URP 6.7 has none
- Topics: screen-space, compute, unity-compat
- Claim: HDRP Contact Shadows run one compute kernel on 8x8 tiles that, per pixel, marches `_SampleCount` steps (Volume default 10, range 4-64) along each light's direction over Length (default 0.15 m, optionally scaled by distance) up to Max Distance (default 50 m), looping over directional and punctual lights that have contact shadows on, and writes a packed contact shadow texture. Each step is a depth fetch at the target resolution; there is no shared-memory reuse.
- Mechanism: cost is pixels x lights with contact shadows x samples; short rays keep fetches cache-local.
- Conditions: limit the number of lights with contact shadows and the sample count; lower Max Distance skips far pixels. Thin geometry and off-screen casters fail as in every screen-space shadow.
- Applies to: HDRP; desktop, console; compute.
- Unity 6.7: built in for HDRP (Contact Shadows override plus per-light toggle); URP 6.7 runtime has no contact shadow code (grep of `Runtime/` finds none): custom implementation needed.
- Verify: HDRP profiler marker for contact shadows vs sample count and lights enabled.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/Lighting/Shadow/ContactShadows.compute:36`, `:90-109`, `:180-304`; `.../ContactShadows.cs:28-43`, `:69-87`.
- Overlaps: none in knowledge/.

### DMR-F15: URP 6.7 ships froxel volumetric fog: V-buffer at 12.5% of screen x 64 slices to 64 m, analytic fog beyond, reprojection denoise
- Topics: screen-space, compute, temporal, unity-compat
- Claim: the URP Volumetric Fog renderer feature voxelizes fog volumes into a V-buffer (RGBA16F), lights it in compute, filters it and applies it with an R8 opacity target. Volume defaults: Screen Resolution Percentage 12.5 (range 6.25-50), Volume Slice Count 64 (1-512), Cutoff Distance 64 m (past it, analytic height fog), Slice Distribution Uniformity 0.75, Denoising Mode Reprojection (None, Reprojection, Gaussian, Both), Light Filter All Lights (Directional Only strips point and spot lights by keyword), Enable Light Cookies on, Volumetric Lighting Density Cutoff 0 (skips the light loop for near-empty voxels), Multiple Scattering Intensity 0 (above 0 samples a Gaussian colour pyramid). A max-Z mask pass (R32F, downsample, mask, dilate) bounds the work behind opaque geometry.
- Mechanism: cost scales with froxel count (XY percentage squared x slices) x lights per voxel, not with screen pixels; temporal reprojection lets a coarse grid look smooth.
- Conditions: lower the percentage and slices first; Directional Only and a density cutoff help sparse or sun-only fog; reprojection ghosts behind fast movers; low XY resolution shows blocky light shafts at sharp shadow edges.
- Applies to: URP; compute-capable GPUs; compute APIs.
- Unity 6.7: built in (Volumetric Fog renderer feature plus Fog Volume override); HDRP has its own volumetric fog.
- Verify: Render Graph Viewer passes for the fog feature; GPU time vs percentage and slice count.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/Fog/FogVolumeComponent.cs:17-121`, `:293-303`; `.../Fog/Shaders/GenerateMaxZ.compute:1-3`; `.../Fog/Passes/ApplyVolumetricFogPass.cs:62`; `.../Fog/Passes/GenerateMaxZMaskPass.cs:122-142`; `.../Fog/Passes/VolumeVoxelizationPass.cs:98`.
- Overlaps: none in knowledge/ (new 6.7 feature; UDC should confirm the manual page).

### DMR-F16: Radial-blur light shafts: N taps toward the light's screen position on a downsampled occlusion buffer; skip when the light is off screen or behind
- Topics: screen-space, bloom-blur, downsampling
- Claim: GPU Gems 3 ch. 13 marches each pixel toward the light's screen position, summing samples of an occlusion image (occluders drawn black) with weight, exponential decay, density (spacing) and exposure; the source image may be downsampled to save bandwidth. Limits: shafts from the background can draw over near foreground; occluders crossing the screen edge flicker; when facing away the light position tends to infinity and must be clamped or faded.
- Mechanism: cost = taps x pixels of the shaft buffer; downsampling the occlusion and shaft buffers to half or quarter divides it by 4 or 16 (theory, pixel count); taps converge on one point so cache hit rate is high near the light.
- Conditions: cheap single-light approximation; wrong for lights behind the camera, multiple lights or volumes; low tap counts streak (masked by per-pixel jitter plus a blur, or by TAA). Skip the passes entirely when the light's screen position plus shaft length is off screen or the dot product with the view is below zero. A froxel fog (DMR-F15) handles any number of lights and occlusion in depth at higher fixed cost.
- Applies to: all pipelines; all GPUs incl. mobile; all APIs.
- Unity 6.7: custom implementation needed (no radial light-shaft effect in URP or HDRP; URP Volumetric Fog and HDRP volumetrics are the built-in ray-marched alternative).
- Verify: GPU time at full vs quarter resolution; image diff for streaking at the chosen tap count.
- Evidence: E1 (book chapter; no timings).
- Sources: https://developer.nvidia.com/gpugems/gpugems3/part-ii-light-and-shadows/chapter-13-volumetric-light-scattering-post-process (sections 13.4-13.6).
- Overlaps: FLT domain (radial blur as a filter); none in knowledge/.

### DMR-F17: Outlines: cost of a sampled disc grows with width squared; jump flood costs log2(width) passes of 9 taps, independent of width
- Topics: screen-space, filtering
- Claim: a brute-force outline tests every texel within radius r (about pi r^2 taps per pixel); a separable or dilating approach cuts it to about 2r per pass but changes the shape. The jump flood algorithm runs log2(N) passes with steps N/2 ... 1, each reading 9 positions, producing an approximate nearest-seed (distance) field; JFA+1 (one extra step-1 pass) reduces its rare errors. For an outline of width W only steps from the next power of two above W down to 1 are needed: ceil(log2 W) passes (derived, theory). Edge detection for toon or post outlines (Sobel or Roberts cross on depth and normals) reads 9 or 4 taps per buffer at one pass.
- Mechanism: JFA trades per-pixel taps for passes; each pass is a full-screen read-write of an RG16 seed-coordinate target, so it is bandwidth bound.
- Conditions: thin outlines (1-3 px): a single Sobel or 4-tap cross pass is cheaper than any multi-pass method. Wide outlines (tens of pixels): JFA wins in theory; restrict the passes to the selected objects' screen bounds. Depth/normal edge detection needs the depth and normals textures: in URP a Normal requirement adds the DepthNormals prepass, a geometry pass whose cost scales with scene draw calls, not pixels.
- Applies to: all pipelines; all GPUs (JFA's many passes hurt tile-based GPUs, each pass a store and reload); all APIs.
- Unity 6.7: custom implementation needed (no outline or edge-detection effect in URP or HDRP; Full Screen Pass Renderer Feature or a Render Graph pass hosts it).
- Verify: GPU time vs outline width for both methods; Frame Debugger pass count.
- Evidence: E1 (algorithm reference) and E0 (cost formulas are theory).
- Sources: https://en.wikipedia.org/wiki/Jump_flooding_algorithm; https://www.comp.nus.edu.sg/~tants/jfa.html.
- Overlaps: UDC-F02 (Full Screen Pass requirements trigger URP prepasses) agrees.

### DMR-F18: Distortion and heat haze: draw offsets into a buffer, then one refraction pass; URP reads the downsampled opaque texture
- Topics: screen-space, downsampling, unity-compat
- Claim: HDRP draws distortion renderers into a full-size distortion buffer ("Accumulate Distortion", cleared, depth-tested read-only), builds a pre-refraction colour pyramid for rough (blurred) distortion and applies the offsets in one full-screen pass. URP has no distortion pass: heat haze shaders sample `_CameraOpaqueTexture`, made by a copy after opaques whose Opaque Downsampling default is 2x Bilinear (None, 2x Bilinear, 4x Box, 4x Bilinear).
- Mechanism: offsets are rendered only where distortion objects cover the screen, then a single dependent-read pass applies them; the opaque copy is a full-screen read and write paid once whoever samples it.
- Conditions: a low-resolution offset buffer (half or quarter) is enough for smooth haze and cuts its fill (theory); shimmering on edges appears if offsets pull foreground colour into background. Transparent objects behind the haze are not in the opaque texture. On tile-based GPUs the opaque copy forces a store and reload; skip the effect when no distortion object is visible.
- Applies to: HDRP built in; URP via custom shader or Shader Graph Scene Color node; all GPUs.
- Unity 6.7: HDRP Distortion built in; URP needs a custom shader plus Opaque Texture on.
- Verify: Frame Debugger "Accumulate Distortion" (HDRP) or "Copy Color" (URP) pass cost; image diff at edges.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDRenderPipeline.RenderGraph.cs:296-323`, `:2229-2238`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Data/UniversalRenderPipelineAsset.cs:207-218`, `:452`.
- Overlaps: urp-tile-vrs-depth-fetch.md (opaque texture forces a store on Tile-Only) agrees.

### DMR-F19: Screen-space ray marching: a perspective-correct 2D DDA visits each pixel once; cost is linear in iterations until hit or max distance
- Topics: screen-space
- Claim: McGuire and Mara 2014 march the reflected ray as a thin line rasterized in screen space (perspective-correct interpolation of depth), so samples land on unique adjacent pixels instead of clumping near the camera or skipping far pixels as uniform 3D steps do. Quality levers: stride (skip pixels; recommended above 1 only for rough surfaces), jitter (hides stride banding), maxSteps (worst-case bound), maxDistance (camera-space), thickness. Measured at 1920x1080, a diagonal ray for 25 loop iterations at every pixel: 1.2 ms on GeForce Titan, 6.4 ms on GeForce 650M (laptop); reflections in ripply water 2 ms at 1080p on 650M. 25 rays per pixel for AO/GI cost about 30 ms: one ray per pixel is the real-time budget.
- Mechanism: each iteration is one dependent depth fetch, so cost = pixels x iterations; Hi-Z traversal (DMR-F06, F07) reduces iterations on long rays at the price of building a depth pyramid.
- Conditions: limit tracing to pixels that need it (smoothness threshold, DMR-F06) and run at half resolution; short maxDistance and maxSteps bound the worst case but cut long reflections (fade them, DMR-F07). Thickness too small misses thin objects, too large gives false hits.
- Applies to: all pipelines; all GPUs; all APIs (paper code GLSL).
- Unity 6.7: URP SSR Linear marching and HDRP SSR are built in; the DDA variant is custom.
- Verify: GPU time vs Max Ray Steps and resolution; image diff at grazing angles.
- Evidence: E2 (paper measurements; 2014 hardware, driver not stated).
- Sources: McGuire and Mara 2014, sections 2-4 (algorithm, listing parameters) and section 5 (results, timings).
- Overlaps: urp-ao-ssr.md (fewer steps, lower resolution presets) agrees.

### DMR-F20: Screen space decals: URP picks DBuffer on desktop and console, Screen Space on mobile and GL; normal reconstruction costs 1, 5 or 9 depth taps
- Topics: screen-space, unity-compat, mobile
- Claim: URP Decal renderer feature with Technique Automatic chooses: OpenGL/GLES -> Screen Space (Forward) or GBuffer (Deferred); non-mobile shader API and not WebGL -> DBuffer; else Screen Space or GBuffer. DBuffer needs 4 MRTs and is invalid on OpenGL; it renders decals into extra targets after the depth-normals prepass that lit shaders then read. Screen Space draws decals after opaques reconstructing position from depth; its Normal Blend Low/Medium/High reconstructs normals from 1/5/9 depth samples (default Low).
- Mechanism: DBuffer adds a prepass and 3-4 full-screen targets (bandwidth) but decals modify material inputs before lighting; Screen Space blends on the lit colour with no extra targets, cheaper on tile-based GPUs.
- Conditions: DBuffer forces the depth-normals prepass and costs bandwidth on mobile; Screen Space cannot change lighting inputs fully (normals blend only approximately). Higher Normal Blend multiplies depth taps per decal pixel; overlapping decals multiply overdraw.
- Applies to: URP; desktop vs mobile; all APIs except DBuffer on OpenGL.
- Unity 6.7: built in (Decal renderer feature: Technique, Normal Blend; Decal Projector).
- Verify: Frame Debugger for DBuffer render pass and target count; GPU time vs Normal Blend.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/DecalRendererFeature.cs:31-67`, `:226-251`, `:300-350`, `:362-373`.
- Overlaps: authoring/shaders-urp-features (if it lists decals) to be checked by the coordinator.

### DMR-F21: Temporal accumulation lets screen-space effects take 1/4 to 1/16 of the samples per frame; its costs are a history target, motion vectors and ghosting
- Topics: temporal, screen-space
- Claim: Unity 6.7's screen-space effects pair sparse per-frame sampling with a history: URP GTAO rotates directions over 6 angles and 4 offsets and accumulates in "GTAO Temporal" (motion vectors required; history length and ghost rejection exposed), URP SSR has "SSR - Temporal Filtering" with a colour history, URP Volumetric Fog uses reprojection by default, FidelityFX SSSR spends more rays only where temporal variance is high, XeGTAO relies on the engine's TAA. Each adds a persistent history target per camera (per eye in XR multipass), a reprojection pass and a dependency on correct motion vectors.
- Mechanism: noise averages over N frames, so 1 sample per frame approximates N samples once converged; history rejection (neighbourhood clamp, depth or normal test) trades ghosting for noise.
- Conditions: helps steady cameras and 60+ fps; hurts after cuts and disocclusion (noisy for a few frames), on fast-moving thin objects (ghost trails) and at low frame rates (slow convergence visible). Without motion vectors for an object, its AO or reflection smears; animated textures need a reactive mask or lower history weight.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in per effect (URP SSAO Temporal Filter, URP SSR temporal pass, URP fog Denoising Mode, HDRP AO/SSR/volumetric temporal options).
- Verify: toggle the temporal option and compare sample counts needed for equal noise; capture a disocclusion with RenderDoc or frame stepping.
- Evidence: E4 (Unity source as cited in F07, F12, F15) and E1 (vendor docs F05, F06).
- Sources: see DMR-F05, F06, F07, F12, F15.
- Overlaps: TMP domain (TAA history and clamping) holds the general rules; this finding is the per-effect view.

### DMR-F22: Half- or quarter-resolution screen-space effects need an edge-aware upsample; bilinear is cheaper but leaks across depth edges
- Topics: downsampling, screen-space, filtering
- Claim: Unity 6.7 exposes the trade per effect: URP SSR Upscaling Method Bilinear ("cheaper, more blurry") vs Bilateral ("more expensive, sharper"), presets Fastest/Balanced use bilinear at quarter/half; URP SSAO Downsample (half on both axes, on for Low and Medium) followed by bilateral blurs; CACAO's downsampled mode adds a bilateral upsample; FidelityFX DoF bilaterally downsamples by CoC and renormalises validity on upsample; URP Volumetric Fog runs at 12.5% XY and dilates a max-Z mask.
- Mechanism: cost of the effect drops with pixel count (4x half, 16x quarter, theory); a bilateral upsample reads 4 low-res depth and colour taps plus the full-res depth and weights by depth similarity, so it costs a fraction of the effect but not zero.
- Conditions: low-frequency effects (AO, fog, rough reflections, far DoF) tolerate reduced resolution; sharp ones (mirror SSR, contact shadows, near DoF edges) show halos or stair-steps at depth edges. With upscalers (STP, FSR) the effect already runs at render resolution, so a further halving compounds.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in where named; custom effects need their own bilateral upsample.
- Verify: image diff at silhouettes; GPU time of effect plus upsample vs full-res effect.
- Evidence: E4 (Unity source F07, F12, F15) and E1 (F03, F08).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/ScreenSpaceReflectionRendererFeature/ScreenSpaceReflectionVolumeSettings.cs:28-38`; see DMR-F03, F07, F08, F12, F15.
- Overlaps: FLT domain (bilateral upsampling filter details) should hold the filter math; urp-ao-ssr.md downsample statement partly contradicted (F12).

### DMR-F23: Radial, zoom and directional blur are fixed-tap gathers along a per-pixel direction; they need no motion vectors and no tiles
- Topics: motion-blur, bloom-blur
- Claim (theory): a directional blur samples N taps along one constant screen vector; zoom (radial) blur samples toward or away from a centre with length proportional to distance from it; spin blur samples along the tangent. Cost is N taps x pixels in every case; the direction is ALU, not a texture read, so they are cheaper than per-object motion blur (no velocity fetch, no motion-vector pass) but identical in bandwidth for equal N.
- Mechanism: taps along a short vector stay in cache; long vectors (strong zoom at the screen edge) scatter reads across cache lines and cost more per tap. Running at half resolution and blending by a mask (zoom strength rises with distance from centre) cuts cost by about 4 where the centre stays sharp.
- Conditions: use for speed-boost, hit or transition effects; skip the pass when strength is 0 (no Unity gate does it for custom passes, UDC-F03). Low N bands along the blur direction: add per-pixel jitter (interleaved gradient noise) and let TAA resolve, or use a two-pass approach (N taps, then N taps at N-times spacing) for N^2 effective taps. Not a replacement for per-object motion blur (no depth separation).
- Applies to: all pipelines; all GPUs incl. mobile; all APIs.
- Unity 6.7: custom implementation needed (no radial, zoom or directional blur effect in URP or HDRP; URP Motion Blur Camera Only derives blur from camera motion only, URS-F13).
- Verify: GPU time vs N and resolution; image diff for banding.
- Evidence: E0 (theory; no measured source found).
- Sources: none beyond the general gather analysis in DMR-F09 and URS-F13.
- Overlaps: FLT domain (stochastic and multi-pass blur); UDC-F03 (Full Screen Pass has no activity gate) agrees.

### DMR-F24: Fog in URP is in-shader per fragment (keywords or dynamic branch); a screen-space fog pass trades overdraw-scaled ALU for one depth-texture pass
- Topics: screen-space, uber
- Claim: URP applies Linear, Exp or Exp2 fog inside each lit and unlit shader (`multi_compile_fog`, or `dynamic_branch` when the URP config sets USE_DYNAMIC_BRANCH_FOG_KEYWORD). A post-process fog needs the camera depth texture and one full-screen pass that reconstructs view distance (and height for height fog) per pixel, then blends.
- Mechanism (theory): in-shader fog costs a few ALU ops per shaded fragment, so its total scales with overdraw and is free of bandwidth; a full-screen pass costs one depth read plus one colour read and write per pixel, and on tile-based GPUs the depth texture copy and the extra pass force stores.
- Conditions: in-shader fog suits mobile and forward rendering with low overdraw; a post fog suits deferred or when fog needs data the materials lack (height, noise, light scattering), and it can be folded into an existing full-screen pass (uber) to avoid a separate read-write. Transparents rendered after a post fog are unfogged unless their shaders fog themselves.
- Applies to: URP (in-shader) and all pipelines (post); all GPUs; all APIs.
- Unity 6.7: built in (Lighting window Fog, in-shader); URP Volumetric Fog feature for analytic and volumetric (F15); a plain screen-space fog pass is custom.
- Verify: GPU time with fog on vs off in a high-overdraw scene; Frame Debugger for a depth copy.
- Evidence: E4 for the URP keyword wiring (source); E0 for the cost comparison.
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl:5-9`; `.../ShaderLibrary/Fog.deprecated.hlsl:45`, `:213-219`.
- Overlaps: URS-F03 (UberPost composition) for folding; ARC domain for tile stores.

### DMR-F25: Deinterleaved AO halved the HBAO pass at 1080p on a Quadro M6000 (2434 to 1264 us); the gain grows with radius and resolution
- Topics: screen-space, bandwidth, downsampling
- Claim: NVIDIA's gl_ssao sample (Apache-2.0) stores linear depth in 16 quarter-resolution layers, one per direction of the 4x4 jitter pattern, runs HBAO per layer, then reinterleaves. GL timer queries at 1920x1080, no MSAA, Quadro M6000: classic total 2434 us (AO calc 2177, blur 198) vs cache-aware 1264 us (deinterleave 93, view normals 76, AO calc 762, reinterleave 100, blur 167). The sample states the technique pays off on larger AO radii or higher resolutions; at its 720p default the difference is smaller. HBAO+ uses the same interleaved idea without a random texture.
- Mechanism: a random-rotation kernel makes neighbouring threads fetch far-apart texels (cache thrash); within one layer all threads share one rotation, so fetches are coherent. The extra deinterleave and reinterleave passes are cheap full-screen copies.
- Conditions: helps large-radius, sample-heavy AO on desktop GPUs; small radii or low resolution may not repay the two extra passes; on tile-based GPUs each extra pass is a store and reload (ARC domain).
- Applies to: all pipelines; desktop (measured on NVIDIA workstation GPU); OpenGL (sample), any API in principle.
- Unity 6.7: custom implementation needed (URP and HDRP AO do not deinterleave; F08 for CACAO).
- Verify: GPU time of the AO pass with and without deinterleaving at the target radius and resolution; cache hit rate counters.
- Evidence: E2 (vendor sample measurements; driver not stated).
- Sources: https://github.com/nvpro-samples/gl_ssao (README, performance table).
- Overlaps: shader topic texture-sampling (shader-gpu-knowledge branch) on cache locality; none in rendering-engine/.

### DMR-F26: Cheapest work is skipped work: sky, distance, stencil and depth-bounds early-outs in Unity's screen-space passes
- Topics: screen-space, compute, unity-compat
- Claim: URP GTAO and SSAO skip a pixel (write no occlusion) when its depth is the far plane or sky, or its eye depth exceeds Falloff Distance, and ignore sky samples; the bilateral blur kernels return early outside the downsampled size. HDRP SSR tests a per-pixel stencil bit marking surfaces that receive SSR and skips the rest (a coarse per-tile HTILE stencil path exists but is compiled off, `USE_COARSE_STENCIL 0`). Bend SSS culls pixels outside the light's depth bounds per wave; HDRP motion blur early-outs per wave (F10); FidelityFX DoF copies in-focus tiles (F02).
- Mechanism: per-pixel branches save ALU and fetches but not the wave's slot unless the whole wave agrees; tile-level or wave-uniform decisions (WaveActiveAllTrue, tile lists plus indirect dispatch) turn skipped pixels into skipped waves.
- Conditions: early-outs pay most where large coherent regions qualify (sky, distant terrain, matte floors); scattered qualifying pixels give divergence and little gain. Lowering URP AO Falloff Distance therefore cuts cost in open scenes with distant geometry.
- Applies to: URP, HDRP; all GPUs; wave intrinsics where noted.
- Unity 6.7: built in as listed; custom passes should add sky and distance tests themselves.
- Verify: GPU time with the camera facing the sky vs a wall; RGP or Nsight wave occupancy.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/ShaderLibrary/SSAOCommon.hlsl:208-211`; `.../Shaders/Utils/GTAO.compute:8-15`, `:155-190`, `:213-217`; `.../ShaderLibrary/SSAO.hlsl:365-368`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/Lighting/ScreenSpaceLighting/ScreenSpaceReflections.compute:96-109`, `:324-353`.
- Overlaps: urp-ao-ssr.md (lower Radius and Falloff Distance) agrees and gains the reason.

### DMR-F27: HDRP SSR: stencil-gated 8x8 trace on a Hi-Z mip chain, hit colour from the previous frame's colour pyramid, approximate or accumulated (PBR) mode
- Topics: screen-space, temporal, unity-compat
- Claim: HDRP SSR traces in an 8x8 compute kernel only where the SSR stencil bit is set, samples hits from last frame's colour pyramid at a mip chosen by roughness (reprojected UV), and has two modes: `SSR_APPROX` (single sample, roughness via mip blur) and PBR accumulation (reprojection plus accumulation kernels with world-speed rejection variants: none, hard threshold, smooth).
- Mechanism: reusing the previous frame's colour pyramid avoids a separate blur of the current frame; accumulation converges stochastic rays over frames.
- Conditions: accumulation ghosts on moving reflectors (speed rejection trades ghosting for noise); approximation is cheaper and stable but less accurate for rough surfaces. Reflections of the current frame's changes lag one frame.
- Applies to: HDRP; desktop, console; compute.
- Unity 6.7: built in (HDRP Screen Space Reflection override: Tracing mode, Minimum Smoothness, Max Ray Steps, accumulation settings).
- Verify: HDRP profiler markers for SSR tracing, reprojection and accumulation; image diff of moving reflectors per rejection mode.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/Lighting/ScreenSpaceLighting/ScreenSpaceReflections.compute:8-32`, `:269-276`, `:324-353`.
- Overlaps: post-processing.md HDRP SSR bullet (Minimum Smoothness, Max Ray Steps) agrees.

### DMR-F28: When to skip a screen-space effect entirely (per-effect gates)
- Topics: screen-space, dof, motion-blur, cpu
- Claim (synthesis of the findings above): DoF: skip when the CoC limit is under half a pixel everywhere (F01-F02) or no focus change is wanted; near-only or far-only via the CoC limit. Motion blur: skip when camera and object velocities stay below 0.5 px (F09-F10), and on cuts. AO: Intensity, Radius or Falloff Distance 0 makes the URP override inactive (F12); skip on unlit or baked-AO-heavy views. SSR: skip when no visible material is above Minimum Smoothness (F06-F07); reflection probes cover the rest. Contact or screen-space shadows: skip lights whose screen footprint is tiny; skip at low quality tiers. Light shafts: skip when the light is off screen or behind the camera (F16). Distortion: skip when no distortion renderer is visible (F18). Outlines: skip when nothing is selected (F17).
- Mechanism: a skipped pass removes its targets, copies and prepasses (depth-normals, motion vectors, opaque copy) as well as its ALU; Render Graph culls passes whose outputs nobody reads.
- Conditions: gates need hysteresis to avoid popping (fade intensity before disabling); custom URP passes are not gated automatically (UDC-F03, UDC-F04).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built-in gates where named (Volume IsActive, Render Graph culling); custom checks otherwise.
- Verify: Render Graph Viewer shows the pass and its prepass gone; GPU frame time.
- Evidence: E0 (synthesis), built on E1-E4 findings cited.
- Sources: DMR-F01 to F18; UDC-F03, UDC-F04.
- Overlaps: post-processing.md ("use as few effects as possible") agrees and gains concrete gates.

## Rejected
- NVIDIA GraphicsSamples as a source: repository returns HTTP 404 (also NVIDIAGameWorks/D3DSamples); replaced by nvpro-samples gl_ssao (F25).
- Golus, "The Quest for Very Wide Outlines" figure "10 px brute-force outline about 2.7 ms at 1080p on an RTX 2080 Super": seen only in a search-engine summary; the article (bgolus.medium.com) returned HTTP 403, so the figure is not recorded as a finding.
- "Low turns on SSAO Downsample" (urp-ao-ssr.md) as a complete statement: source shows Medium also downsamples (F12).

## Open questions
- URP AO: does the shipped Medium preset (Downsample on) match the 6.7 manual's preset table? UDC should check; if the manual says only Low, one of them is wrong (candidate for bug-reports.md).
- URP SSR Hierarchical vs Linear at equal steps: at which resolution and ray length does the per-frame depth pyramid pay off? Needs a PRB probe (GTX 1080 Ti, D3D12) at Balanced vs High Quality.
- URP Volumetric Fog cost per froxel setting (12.5% x 64 slices vs 25% x 128) and with Directional Only: PRB probe candidate.
- Does URP GTAO "Low" depth source Depth (no DepthNormals) really avoid the depth-normals prepass in GTAO mode? The existing topic says GTAO always runs it; verify in GTAOPass.cs renderer input requirements or the Render Graph Viewer.
- HDRP SSR `USE_COARSE_STENCIL 0`: why is the per-tile HTILE path off (correctness or platform)? Not documented.
- Jimenez 2014 DoF and motion blur specifics (scatter-as-you-gather, tile sizes, timings on console) remain unread: the only hosted file is a 407.8 MB PPTX.

## Discovered sources
- Jimenez, "Next Generation Post Processing in Call of Duty: Advanced Warfare", SIGGRAPH 2014: https://www.iryoku.com/downloads/Next-Generation-Post-Processing-in-Call-of-Duty-Advanced-Warfare-v18.pptx (407.8 MB PPTX, not fetched because of size; awaiting coordinator approval; DoF and motion blur scatter-as-you-gather, transparency handling)
- Guertin, McGuire, Nowrouzezahrai, "A Fast and Stable Feature-Aware Motion Blur Filter", HPG 2014 (follow-up to F09; not fetched; URL not verified)
- Abadie, "A Life of a Bokeh", SIGGRAPH 2018 Advances (cited by FidelityFX DoF for the far-field ring gather; deck not fetched; URL not verified)
- Stachowiak, "Stochastic Screen-Space Reflections", SIGGRAPH 2015 Advances (Frostbite; basis of SSSR; deck not fetched; URL not verified)
- Sousa, "CryEngine 3 Graphics Gems", SIGGRAPH 2013 (DoF and motion blur; deck not fetched; also listed by URS)
- Uludag, "Hi-Z Screen-Space Cone-Traced Reflections", GPU Pro 5 (book chapter, not freely hosted)
- Intel ASSAO article: https://www.intel.com/content/www/us/en/developer/articles/technical/adaptive-screen-space-ambient-occlusion.html (basis of CACAO; not fetched)
- NVIDIA Deinterleaved Texturing sample page: https://docs.nvidia.com/gameworks/content/gameworkslibrary/graphicssamples/d3d_samples/deinterleavedtexturingsample.htm (whitepaper link; not fetched)
