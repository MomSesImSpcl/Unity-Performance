# URS: URP 17.7 and core 17.7 post-processing shaders

Shader-level facts from the version-matched packages (URP 17.7.0 sha1 247aa70, core 17.7.0 sha1 a871c69, HDRP
17.7.0). Tap counts are counted from source; they are per output pixel of the pass, which may run at reduced
resolution. All cost statements are theory unless a measurement is named; no GPU runs were made.

## Sources reviewed
- core Blit.hlsl, Blitter.cs, Common.hlsl full-screen helpers, DynamicScaling.hlsl: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl`, `.../Runtime/Utilities/Blitter.cs`, `.../ShaderLibrary/Common.hlsl` (retrieved 2026-12-22; revision core 17.7.0; licence Unity Companion License; status done)
- core Color.hlsl, ACES.hlsl, Filtering.hlsl: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/` (retrieved 2026-12-22; revision core 17.7.0; licence Unity Companion License; status done for the functions cited)
- URP UberPost.shader, PostProcessing/Common.hlsl: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/` (retrieved 2026-12-22; revision URP 17.7.0; licence Unity Companion License; status done)
- URP LutBuilderHdr.shader, LutBuilderLdr.shader, ColorGradingLutPass.cs (format choice only): same package (retrieved 2026-12-22; revision URP 17.7.0; licence Unity Companion License; status done)
- URP Bloom.shader, BloomPostProcessPass.cs (parameters and pass loop only), Overrides/Bloom.cs defaults: same package (retrieved 2026-12-22; revision URP 17.7.0; licence Unity Companion License; status done)
- URP GaussianDepthOfField.shader, BokehDepthOfField.shader, DepthOfFieldBokehProcessPass.cs (kernel only): same package (retrieved 2026-12-22; revision URP 17.7.0; licence Unity Companion License; status done)
- URP CameraMotionBlur.shader, TemporalAA.shader/.hlsl, FinalPost.shader, ScalingSetup.shader, EdgeAdaptiveSpatialUpsampling.shader, StopNaN.shader, PaniniProjection.shader, LensFlareDataDriven/ScreenSpace.shader, Runtime/RendererFeatures/OnTileUberPost.shader: same package (retrieved 2026-12-22; revision URP 17.7.0; licence Unity Companion License; status done)
- URP FXAA3_11.hlsl (NVIDIA FXAA 3.11, NVIDIA BSD-3-style licence) and SubpixelMorphologicalAntialiasing*.hlsl/.shader (SMAA core, MIT-style licence, Jimenez et al. 2013): same package (retrieved 2026-12-22; revision URP 17.7.0; status done for presets, luma, tap structure)
- core FSRCommon.hlsl (AMD FSR 1, MIT), LensFlareCommon.hlsl, LensFlareScreenSpaceCommon.hlsl: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/PostProcessing/Shaders/` (retrieved 2026-12-22; revision core 17.7.0; status partial: functions cited)
- core STP: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/` (Stp.hlsl portability layer MIT from AMD ffx_a.h, rest Unity Companion License; retrieved 2026-12-22; revision core 17.7.0; status partial: config, kernels, pass docs, not the 4558-line algorithm)
- HDRP post shaders (contrast only): `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/` UberPost.compute, LutBuilder3D.compute, BloomBlur.compute, MotionBlur.compute, DoF compute list (retrieved 2026-12-22; revision HDRP 17.7.0; licence Unity Companion License; status partial)

## Findings

### URS-F01: URP full-screen passes draw one procedural triangle, three vertex IDs, no vertex buffer
- Topics: architecture, unity-compat
- Claim: `Blitter` issues `DrawProcedural` with 3 vertices; the vertex shader builds clip positions (-1,-1), (3,-1), (-1,3) from `SV_VertexID` bit tricks, so the covered screen has no diagonal seam. Devices below shader level 3.0 fall back to a 3-vertex mesh. Quad variants (`VertQuad`, `VertQuadPadding`) exist for blits into a sub-rectangle and draw a 6-index mesh.
- Mechanism: one triangle avoids the quad's diagonal, where both triangles shade partial 2x2 quads twice (helper lanes); UV flip handled by `UNITY_UV_STARTS_AT_TOP`; Android Vulkan pre-rotation is applied in the same helper.
- Conditions: always on for URP post passes and `Blitter.BlitCameraTexture`; quads only when a scale-bias target rectangle is needed (atlas, padding, partial blit).
- Applies to: URP, HDRP (shared core); all GPUs; all APIs.
- Unity 6.7: built in (`Blit.hlsl` `Vert`, `Blitter.BlitTexture`/`BlitCameraTexture`).
- Implementation: custom passes include `Blit.hlsl` and use `#pragma vertex Vert`; never a mesh quad.
- Verify: Frame Debugger shows Draw Procedural, 3 vertices per post pass.
- Evidence: E4 (source: helper and draw call).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl:1611-1632` (triangle), `:1641-1668` (quad); `.../Runtime/Utilities/Blit.hlsl:40-53` (`Vert`), `:55-88` (`VertQuad`, `VertQuadPadding`); `.../Runtime/Utilities/Blitter.cs:213-228`, `:350-355`.
- Overlaps: none in rendering-engine; shader topic `shader-stages-interpolators` (helper lanes) agrees in principle.

### URS-F02: Dynamic-resolution scale-bias is applied to UVs in the vertex shader, not per pixel
- Topics: architecture, upscaling
- Claim: `Vert` multiplies the triangle UV by `_BlitScaleBias` through `DYNAMIC_SCALING_APPLY_SCALEBIAS`, so a source texture larger than the viewport (dynamic resolution, RTHandle scaling) is read through a vertex-interpolated UV; `Blit.hlsl` also offers point and bilinear fragment variants (`FragNearest`, `FragBilinear`) that sample with `_LOD` at `_BlitMipLevel` (no derivatives).
- Mechanism: 3 vertex invocations replace a per-pixel multiply-add; `SAMPLE_TEXTURE2D_X_LOD` avoids implicit-derivative mip selection on a non-mipped target.
- Conditions: post shaders that compute their own UVs per pixel (UberPost `SCREEN_COORD_APPLY_SCALEBIAS`, `ClampUVForBilinear`) add a few ALU per tap to stay inside the valid region; this is needed only when the source is scaled.
- Applies to: URP, HDRP; all GPUs; all APIs.
- Unity 6.7: built in.
- Implementation: in a custom full-screen pass read `input.texcoord` from `Vert` instead of recomputing UVs from `positionCS`.
- Verify: compiled fragment shader (Compile and show code) has no scale-bias multiply when using `input.texcoord`.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl:18-25`, `:46-50`, `:90-108`; `.../ShaderLibrary/DynamicScaling.hlsl:14-15`.
- Overlaps: shader topic `texture-sampling` (SampleLevel vs Sample) agrees.

### URS-F03: UberPost composites up to nine effects in one pass; its per-pixel cost is a sum of keyword-gated taps
- Topics: uber, bandwidth
- Claim: one fragment pass reads the scene color once and adds, when enabled: lens distortion (ALU only), chromatic aberration (+2 color taps), bloom (+1 tap, or +4 with HQ bicubic), lens dirt (+1), vignette (ALU), color grading (2 LUT taps, +2 for a user LUT), film grain (+1), dithering (+1), HDR UI overlay (+1). Worst case about 13 texture fetches per pixel; the default-on minimum is 3 (scene + 2 internal LUT taps).
- Mechanism: every effect that only needs the current pixel (or a few fixed offsets) is fused, so the full-resolution image is read and written once instead of once per effect.
- Conditions: helps whenever two or more of these effects are on; effects that need neighbourhoods at full resolution (DoF, motion blur, TAA, Panini) stay separate passes before UberPost.
- Applies to: URP; all GPUs; all APIs.
- Unity 6.7: built in (Hidden/Universal Render Pipeline/UberPost).
- Implementation: a custom per-pixel effect should be added in the same pass (or a Full Screen Pass after post) rather than as several blits.
- Verify: Frame Debugger UberPost draw, keyword list; RenderDoc texture bindings.
- Evidence: E4 (tap count from source; cost unmeasured).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/UberPost.shader:166-351`; `.../Shaders/PostProcessing/Common.hlsl:123-221`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl:557-570`.
- Overlaps: rendering-engine/post-processing ("use as few effects as possible") agrees; the topic does not yet say which effects are fused.

### URS-F04: UberPost keywords are all multi_compile_local_fragment; vignette and user LUT use uniform branches to save variants
- Topics: uber, cpu, unity-compat
- Claim: 13 keyword sets: `_POINT_SAMPLING`, `_DISTORTION`, `_CHROMATIC_ABERRATION`, bloom (5 states: off, LQ, HQ, LQ_DIRT, HQ_DIRT), grading/tonemap (5: none, `_HDR_GRADING`, ACES, Neutral, AgX), `_FILM_GRAIN`, `_DITHERING`, output encoding (3: none, `_GAMMA_20`, `_LINEAR_TO_SRGB_CONVERSION`), `_USE_FAST_SRGB_LINEAR_CONVERSION`, `_ENABLE_ALPHA_OUTPUT`, `HDR_INPUT`/`HDR_ENCODING` (3), plus global `DEBUG_DISPLAY`, `SCREEN_COORD_OVERRIDE` and foveated-rendering keywords; `_HDR_OVERLAY` is a `dynamic_branch_local_fragment`. Vignette (`VignetteIntensity > 0`), the user LUT (`userLutContrib > 0`) and the distortion sign are `UNITY_BRANCH` on uniforms instead of keywords. Bloom and dirt are folded into one 5-way set "to reduce the number of variants".
- Mechanism: `multi_compile` is never stripped by material use, so every combination the stripper keeps is compiled; raw product before stripping is about 1.2e5 per pass before foveated keywords (theory: 2^9 x 5 x 5 x 3 x 3). URP's shader stripping removes most; uniform branches cost one coherent branch per pixel instead of variants.
- Conditions: variant count matters for build time, memory and first-use PSO stalls (see CPU domain); the uniform branch is cheap on desktop, and the source comment admits low-end GPUs "don't like these".
- Applies to: URP; all; all.
- Unity 6.7: built in; stripping is configured in the URP Asset and Graphics settings (URR/CPU domains).
- Implementation: in a custom uber shader, merge mutually exclusive features into one `multi_compile_local` set and use uniform branches for cheap ALU-only features.
- Verify: Project Auditor or `-logShaderCompilationStats`/build report variant counts for UberPost.
- Evidence: E4 (keyword declarations; variant product is arithmetic).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/UberPost.shader:4-23`, `:39-45`, `:139-150`, `:256-270`; `.../Shaders/PostProcessing/Common.hlsl:136-137`, `:163-164`.
- Overlaps: shader topic `hlsl-control-flow` (static vs uniform branch) agrees.

### URS-F05: Color grading is a 2D strip LUT sampled twice per pixel with a manual blue-slice lerp
- Topics: color, uber
- Claim: `ApplyLut2D` scales blue to the slice index, floors it, takes two bilinear taps in adjacent slices of a `N^2 x N` strip and lerps by the fractional blue: 2 fetches per pixel for the internal LUT, 2 more for the optional user LUT. `ApplyLut3D` (1 hardware trilinear tap) exists in core but URP's uber path uses the 2D strip.
- Mechanism: a 2D strip renders with an ordinary full-screen pass (no 3D render target or compute) and works on every API; the cost is a second fetch and a few ALU per pixel.
- Conditions: LUT size N comes from the URP Asset (default 32, range 16-65); larger N costs more LUT-build pixels (N^3) but the same 2 fetches in UberPost; a smaller LUT is more cache-friendly (32x32x32 x 8 B = 256 KiB in RGBA16F, theory).
- Applies to: URP; all; all.
- Unity 6.7: built in (URP Asset > Post-processing > LUT size).
- Implementation: a custom grade can reuse `ApplyLut2D` with `(1/w, 1/h, h-1)` scale-offset.
- Verify: RenderDoc UberPost: two reads from `_InternalLut` per pixel in the disassembly.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl:547-570`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl:131-173`; `.../Runtime/Passes/ColorGradingLutPass.cs:95-98`; `.../Runtime/Data/UniversalRenderPipelineAsset.cs:611`, `:665-670`.
- Overlaps: authoring/post-processing-grading (LUT size 32 or 16, strip 1024x32) agrees.

### URS-F06: HDR grading bakes tonemapping into a LogC LUT; LDR grading tonemaps analytically per pixel before an sRGB-range LUT
- Topics: color, uber
- Claim: with Grading Mode HDR (`_HDR_GRADING`) UberPost converts color to Alexa LogC (`LinearToLogC`, float3, log10) and the LUT holds grading plus the tonemapper; with LDR the uber shader runs `ApplyTonemap` (ACES fit, Neutral or AgX) per pixel, clamps to [0,1], then samples a linear LUT that holds only grading. So in LDR mode the tonemapper ALU is paid per screen pixel, in HDR mode per LUT texel once per rebuild.
- Mechanism: LogC covers about 0 to 58.9 in [0,1], so a 32^3 FP16 LUT keeps dark precision; LDR LUT input is clamped linear, so highlights above 1 would be lost without tonemapping first.
- Conditions: HDR grading needs a float LUT format (else falls to R8G8B8A8 with banding); LDR suits 8-bit LUT and low-end GPUs but pays ACES-fit ALU per pixel when ACES is chosen. Both modes add `log10`/`pow` ALU in UberPost (LogC in HDR, sRGB encode for the user LUT).
- Applies to: URP; all; all.
- Unity 6.7: built in (URP Asset > Grading Mode).
- Implementation: none; choose mode by output and target tier.
- Verify: Frame Debugger keywords `_HDR_GRADING` vs `_TONEMAP_*` on UberPost.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl:101-177`; `.../Shaders/PostProcessing/LutBuilderHdr.shader:239-257`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl:433-455`.
- Overlaps: authoring/post-processing-grading (Grading Mode named, no cost reasoning); no contradiction.

### URS-F07: LUT builders evaluate the whole grading stack per LUT texel, all in float, with 10 curve-texture fetches
- Topics: color, cpu
- Claim: both builders run white balance (LMS), contrast in log, color filter, split toning (in gamma 2.2 via `pow`), channel mixer, shadows/midtones/highlights, lift/gamma/gain, HSV curves (4 curve fetches), saturation, master and RGB curves (6 fetches). HDR adds `LogCToLinear` at start, `FastTonemap`/`FastTonemapInvert` around the curves and the tonemapper (or HDR output mapping) at the end; LDR ends with `saturate`. Output is an `N^2 x N` target (1024x32 = 32768 texels at default size).
- Mechanism: grading cost scales with N^3, not screen size; this is why URP can expose many grading controls without per-pixel cost.
- Conditions: cheap per frame (32768 texels) but it is a pass; whether it is skipped when nothing changed is a C# question (URR/CPU domains). HDR LUT format: RGBA16F, else B10G11R11 (comment warns of low precision), else RGBA8 (banding). LDR LUT: RGBA8.
- Applies to: URP; all; all.
- Unity 6.7: built in.
- Implementation: none.
- Verify: Frame Debugger "ColorGradingLUT" pass, target size N^2 x N and format.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/LutBuilderHdr.shader:51-190`, `:192-257`; `.../Shaders/PostProcessing/LutBuilderLdr.shader:35-142`; `.../Runtime/Passes/ColorGradingLutPass.cs:43-60`.
- Overlaps: none yet.

### URS-F08: URP Gaussian bloom: 1- or 13-tap prefilter, 9-tap downsample-blur, 5-tap bilinear-paired blur, 2-tap upsample
- Topics: bloom-blur, filtering, downsampling
- Claim: prefilter at half (or quarter) resolution: 1 tap, or 13 bilinear taps (the 4+4x4 "13-tap" box pattern, weights 0.5 inner, 0.125 x4 outer) with `_BLOOM_HQ`; then a soft-knee threshold and clamp. Per mip: horizontal pass reads the previous (2x larger) mip with 9 taps at 2-texel spacing (9-tap binomial-like Gaussian, weights 0.0162-0.227), so it downsamples and blurs at once; vertical pass uses 5 bilinear taps at offsets 0, ±1.3846, ±3.2308 (the 9-tap kernel folded into texel pairs). Upsample: 1 high-mip tap plus 1 low-mip tap (bilinear) or 4-tap B-spline bicubic (HQ), lerped by scatter.
- Mechanism: bilinear pairing halves the vertical taps; downsampling in the H pass halves the work of each level; Max Iterations (default 6, 2-8) bounds the mip count.
- Conditions: total pixel work is dominated by the first level; Downscale Quarter cuts the whole chain by 4x (theory). HQ adds 12 taps on the largest level and 3 per upsample level plus 3 in UberPost.
- Applies to: URP; all; all.
- Unity 6.7: built in (Bloom override: Filter Gaussian, High Quality Filtering, Downscale, Max Iterations).
- Implementation: reuse the 5-tap paired offsets for any separable 9-tap Gaussian.
- Verify: Frame Debugger "Bloom" sub-passes and target sizes; GPU timings per marker.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Bloom.shader:67-182`; `.../Runtime/Passes/PostProcess/BloomPostProcessPass.cs:97-110`, `:165-196`, `:199-280`; `.../Runtime/Overrides/Bloom.cs:208`, `:214-226`.
- Overlaps: rendering-engine/post-processing ("disable Bloom High Quality Filtering", Downscale Quarter, lower Max Iterations) agrees and now has a tap-count reason; FLT domain covers the general filters.

### URS-F09: URP Kawase bloom runs every iteration at the bloom resolution and takes a fifth tap unless Scatter is 1
- Topics: bloom-blur, filtering
- Claim: after the prefilter, Kawase ping-pongs between two textures of the same (half or quarter) size for `mipCount` passes, each 4 diagonal bilinear taps at distance 0.5, 1.5, 2.5 ... texels (one distance repeated at mid-chain). When `KawaseScatter` (= clamped Scatter) is below 0.999 the shader takes a 5th center tap and lerps; the default Scatter 0.7 therefore runs 5 taps per pass. The lerp factor uses the Gaussian `Scatter` (lerp 0.05-0.95) instead of `KawaseScatter`, which the C# comment describes as the blend factor.
- Mechanism: Kawase keeps one full-size pyramid level, so memory is two textures, but every pass touches all bloom pixels: cost grows linearly with iterations at constant resolution, unlike the Gaussian and Dual pyramids.
- Conditions: fits low resolutions and few iterations; at high resolutions or high Max Iterations Dual or Gaussian touch fewer pixels (theory). Scatter 1.0 removes the 5th tap.
- Applies to: URP; all; all.
- Unity 6.7: built in (Bloom Filter Kawase).
- Implementation: none; for a custom Kawase, gate the extra tap on a keyword or drop it.
- Verify: RenderDoc: 5 texture reads in "Bloom Kawase" at default Scatter; image diff Scatter 0.998 vs 1.0 for the possible discontinuity.
- Evidence: E4 (source; the factor mismatch may be intended, unconfirmed).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Bloom.shader:23-27`, `:184-202`; `.../Runtime/Passes/PostProcess/BloomPostProcessPass.cs:102-110`, `:131-142`, `:283-330`.
- Overlaps: rendering-engine/post-processing ("Kawase uses the least memory and is fastest at low resolution") agrees; source adds the reason.

### URS-F10: URP Dual bloom follows the Arm dual filter: 5-tap downsample, 8-tap upsample on a halving pyramid
- Topics: bloom-blur, filtering, mobile
- Claim: Dual downsample takes the center (weight 4/8) plus 4 diagonal half-texel taps (1/8 each); Dual upsample takes 4 diagonal taps at ±0.5·s (weight 2/12) plus 4 axial at ±s (1/12), where s = lerp(0.3, 1.3, Scatter). Each level halves, as in the Gaussian chain, but with one pass per level each way instead of two plus an upsample.
- Mechanism: per level Gaussian costs 9 + 5 taps down (two passes) and 2 up; Dual costs 5 down and 8 up in single passes, so fewer render-target switches and stores, which matters on tile-based GPUs (theory).
- Conditions: blur is wider and blockier than Gaussian at the same iteration count; HQ keyword only affects the prefilter for Dual.
- Applies to: URP; tile-based GPUs benefit most (theory); all APIs.
- Unity 6.7: built in (Bloom Filter Dual).
- Implementation: none.
- Verify: Frame Debugger pass count per filter mode; Arm Performance Studio external read/write bytes.
- Evidence: E4 (source); E2 for the technique (Bjørge SIGGRAPH 2015, cited in source comments).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Bloom.shader:204-243`; `.../Runtime/Passes/PostProcess/BloomPostProcessPass.cs:106`, `:336-399`.
- Overlaps: rendering-engine/post-processing ("Dual is faster on mobile") agrees.

### URS-F11: Gaussian DoF is far-field only, with a 3-tap paired kernel at reduced resolution
- Topics: dof, filtering
- Claim: CoC pass: 1 depth `Load`, linear CoC between Start and End (far only, no near blur). Prefilter writes CoC and premultiplied color to two MRTs: 2 taps, or 10 with `_HIGH_QUALITY_SAMPLING` (5 rotated-grid color+CoC pairs). Blur H and V: 1 CoC `Load` plus 3 bilinear color and 3 CoC taps (a 5-tap Gaussian folded into 3, offsets ±1.333), radius scaled by the center CoC. Composite: 2 `Load`s plus 1 bilinear (or 4-tap bicubic in HQ) and a `UNITY_BRANCH` on `coc > 0`.
- Mechanism: separable, paired kernel and downsampled targets; the branch skips the blend for in-focus pixels.
- Conditions: cheapest URP DoF; no foreground blur and no bokeh shapes. HQ multiplies prefilter taps by 5 and composite by 4.
- Applies to: URP; all; all.
- Unity 6.7: built in (Depth of Field Mode Gaussian, High Quality Sampling).
- Implementation: none.
- Verify: Frame Debugger "Gaussian Depth Of Field" passes, MRT formats.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/GaussianDepthOfField.shader:26-62`, `:64-223`, `:243-255`.
- Overlaps: rendering-engine/post-processing ("Gaussian is faster than Bokeh; High Quality Sampling adds cost") agrees.

### URS-F12: Bokeh DoF gathers a fixed 43 taps per half-resolution pixel, independent of any quality setting
- Topics: dof, filtering
- Claim: the blur pass accumulates the center plus `SAMPLE_COUNT` 42 kernel taps (rings of 7, 14, 21 points shaped to the blade polygon on the CPU) in a `UNITY_LOOP`, each a bilinear read with near/far weights; the composite assumes a 2x downsampled DoF texture. Prefilter uses 4 `Gather` calls (R, G, B and CoC) on SM 4.5 with `PLATFORM_SUPPORT_GATHER`, else 8 bilinear taps; the SM 3.5 SubShader exists only for that fallback. A 4-tap tent post-blur follows.
- Mechanism: gather-style scatter-as-gather DoF: cost = 43 fetches x quarter-screen pixels, roughly 11 fetches per full-res pixel (theory), plus the kernel in 42 `half4` uniforms.
- Conditions: no sample-count control exists in URP, so the only cost levers are focus settings (CoC radius affects cache locality) and disabling it; Gaussian is the cheaper mode.
- Applies to: URP; all; all.
- Unity 6.7: built in (Depth of Field Mode Bokeh).
- Implementation: a custom DoF that needs fewer taps must reimplement the blur.
- Verify: RenderDoc: 43 reads per invocation in "Bokeh Depth Of Field Blur"; target size half of camera.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/BokehDepthOfField.shader:11-24`, `:47-124`, `:126-177`, `:179-230`, `:297-311`; `.../Runtime/Passes/PostProcess/DepthOfFieldBokehProcessPass.cs:203-245`.
- Overlaps: rendering-engine/post-processing agrees (Bokeh costlier); DMR domain covers the algorithm.

### URS-F13: URP motion blur is a per-pixel gather of 4, 6 or 8 point taps with no tile classification or early-out
- Topics: motion-blur, filtering
- Claim: Quality Low/Medium/High compile 2/3/4 iterations, each taking 2 point-sampled color taps (backward and forward along the velocity, offset by interleaved gradient noise), so 4/6/8 color fetches per full-resolution pixel. Camera Only mode reads depth (1 tap) and reconstructs velocity with two 4x4 matrix multiplies; Camera and Objects reads 1 motion-vector tap. Every pixel pays the full loop even when its velocity is zero; there is no tile-max, neighbourhood or depth-aware separation.
- Mechanism: point taps along a short vector stay in cache when motion is small; cost is fixed per pixel by the Quality pass index.
- Conditions: the only GPU levers are Quality (taps) and disabling the effect; Clamp limits vector length (cache spread), not tap count. Static scenes still pay. Foreground/background bleeding is possible because no depth test weights samples.
- Applies to: URP; all; all.
- Unity 6.7: built in (Motion Blur override: Mode, Quality, Intensity, Clamp).
- Implementation: a custom version can early-out on tile max velocity (as HDRP does, F33).
- Verify: Frame Debugger pass name shows the quality; RenderDoc tap count.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/CameraMotionBlur.shader:55-135`, `:144-228`.
- Overlaps: rendering-engine/post-processing (Camera Only cheaper; lower Quality and Clamp) agrees on mode; Camera Only saves the motion-vector pass, while in this shader it adds matrix ALU instead of a texture tap.

### URS-F14: URP TAA quality levels map to fixed tap budgets of about 7 to 24 fetches per pixel
- Topics: temporal, antialiasing
- Claim: `DoTemporalAA(clamp, motion, history, centralFiltering)` per pass: Very Low (0,0,0,0) RGB, 5-tap cross min/max, 1 motion tap, bilinear history: about 7 fetches. Low (0,1,1,0) RGB, adds 5 depth taps for closest-depth motion dilation and off-screen history rejection: about 12. Medium (2,2,1,0) YCoCg, 3x3 min/max plus variance, 9 depth taps: about 20. High (2,2,2,0) adds 5-tap bicubic history: about 24. Very High (3,2,2,1) clips to the AABB center instead of clamping and filters the center with 9 weights (same 9 texels; whether the compiler merges the duplicate point fetches is unverified); with `TAA_LOW_PRECISION_SOURCE` it falls back to clamp to avoid flicker.
- Mechanism: neighbourhood, dilation and history fetches dominate; Very Low and Low skip YCoCg conversion "for better perf. on low-end devices".
- Conditions: TAA runs at full render resolution; quality changes taps, not resolution. A separate "Copy History" pass exists (extra full-screen copy when the runtime needs it, URR domain).
- Applies to: URP; all except GLES2 (`exclude_renderers gles`); GLES3 not excluded.
- Unity 6.7: built in (Camera > Anti-aliasing TAA, Quality).
- Implementation: none.
- Verify: Frame Debugger pass name "TemporalAA - Accumulate - Quality ..."; RenderDoc fetch count.
- Evidence: E4 (tap counts derived from source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/TemporalAA.shader:4`, `:18-118`; `.../Shaders/PostProcessing/TemporalAA.hlsl:271-373`.
- Overlaps: TMP domain covers TAA theory; no existing topic gives tap counts.

### URS-F15: URP TAA clamps in YCoCg with variance, samples history with 5-tap Catmull-Rom, blends in a reversible perceptual space, all in half
- Topics: temporal, antialiasing, color
- Claim: neighbourhood box from 5 or 9 point taps; variance box (mean ± scale·stdDev) intersected with min/max; Very High clips toward the box center (Playdead method). History: bilinear or Filmic-SMAA 5-tap Catmull-Rom (c = 0.5, corner taps dropped). Blend: `lerp` after weighting by 1/(1+luma), undone by 1/(1-luma). Rejection: only off-screen history (full frame influence); no depth or velocity disocclusion test. Motion: one bilinear motion tap at the closest-depth neighbour (depth in half; source comment accepts banding). No sharpening in the TAA pass; sharpening, when used, is the RCAS variant of FinalPost (F19).
- Mechanism: clamp plus perceptual weighting limits ghosting and firefly flicker cheaply; YCoCg tightens the box around chroma.
- Conditions: half math with `HALF_MIN` extents; a source comment warns that small color boxes flicker in YCoCg with R11G11B10 sources, hence the low-precision keyword. Ghosting on disocclusion is not addressed beyond clamping.
- Applies to: URP; all; all but GLES2.
- Unity 6.7: built in.
- Implementation: none; a latent typo, `else` without `#` in the `TAA_GAMMA_SPACE_POST` block, only matters where `UNITY_NO_LINEAR_COLORSPACE` is defined.
- Verify: image diff between Medium and Very High on moving edges; RenderDoc history texture format.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/TemporalAA.hlsl:13-19`, `:39-60`, `:72-100`, `:156-174`, `:176-248`, `:316-363`; `.../Shaders/PostProcessing/TemporalAA.shader:87-98`.
- Overlaps: TMP domain; shader topic `hlsl-precision` (keep depth float) partly disagrees with TAA's half depth for dilation, which the source justifies for edge selection only.

### URS-F16: STP is three compute passes (Setup and Pre-TAA at render size, TAA at output size) with an explicit 16-bit path and a simpler mobile TAA
- Topics: upscaling, temporal, compute, mobile
- Claim: StpSetup reads color, depth, motion (optional stencil "responsive" input) and writes intermediate color, packed depth-motion (uint), luma and convergence; StpPreTaa (dilation and spatial AA, "GEAA") computes blend weights and a 4x4-reduced convergence texture; StpTaa runs at output resolution and the C# doc calls it the most expensive pass. Groups are 64 threads (8x8) or 128 (8x16) on Qualcomm "to maximize FP16 ALU efficiency"; lanes are remapped to 8x16 tiles; fetches are mostly `Gather`. `STP_16BIT` with native 16-bit support, implicit medium precision when `real` is half; `STP_TAA_Q 0` on mobile and Switch; grain disabled; tuned for pre-tonemap input.
- Mechanism: compute lets STP share work per tile and write several outputs per pass; Gather cuts fetch instructions.
- Conditions: `only_renderers` excludes GLES (needs compute); it does include glcore and webgpu. Output-size TAA means STP cost grows with display resolution, not render scale.
- Applies to: URP, HDRP; desktop, console, mobile Vulkan/Metal; not GLES.
- Unity 6.7: built in (URP Asset Upscaling Filter STP; HDRP dynamic resolution).
- Implementation: none.
- Verify: GPU markers StpSetup, StpPreTaa, StpTaa; compare at two output resolutions.
- Evidence: E4 (source and C# doc comments).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/StpCommon.hlsl:29-83`; `.../Runtime/STP/StpSetup.compute:1-60`; `.../Runtime/STP/StpPreTaa.compute:1-63`; `.../Runtime/STP/StpTaa.compute:1-46`; `.../Runtime/STP/Stp.hlsl:1913`, `:2681`, `:2877`, `:3893`; `.../Runtime/STP/STP.cs:348-352`, `:939-957`, `:1109-1121`.
- Overlaps: rendering-engine/post-processing and urp-upscaling ("STP needs SM 5.0 compute, not GLES") agree; the source adds glcore and webgpu as allowed renderers.

### URS-F17: URP FXAA is NVIDIA FXAA 3.11 Quality preset 12, computed luma, no Gather, with an early exit after 4 taps
- Topics: antialiasing, filtering
- Claim: `FXAA_PC 1`, `FXAA_QUALITY__PRESET 12` (5 search steps, offsets 1, 1.5, 2, 4, 12), `FXAA_GREEN_AS_LUMA 0` but Unity changed `FxaaLuma` to a Rec.601 dot product (no luma-in-alpha prepass), `FXAA_GATHER4_ALPHA 0` (Gather lines commented out). Per pixel: center passed in, 4 cross taps, early exit when local contrast is below the thresholds (0.15 relative, 0.03 absolute); edge pixels add 4 diagonal taps, up to 8 dependent endpoint-search taps and 1 final tap (about 17). PS5 and Switch 2 with HDR input switch to the console variant.
- Mechanism: flat regions cost 5 fetches; edge cost is a dependent read chain with divergent `if(!doneN)`.
- Conditions: cheap, single pass, blurs texture detail; it runs in FinalPost (or ScalingSetup before upscaling), so enabling FXAA can add a full-screen pass (URR domain).
- Applies to: URP; all; all.
- Unity 6.7: built in (Camera Anti-aliasing FXAA).
- Implementation: none.
- Verify: RenderDoc FinalPost with `_FXAA`; heat map of edge pixels.
- Evidence: E4 (source); E2 for the algorithm (NVIDIA).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl:7-37`, `:223-276`; `.../Shaders/PostProcessing/FXAA3_11.hlsl:459-466`, `:721-730`, `:740-752`, `:967-998`, `:1060-1110`, `:1289`.
- Overlaps: TMP domain.

### URS-F18: URP SMAA is three passes with stencil-limited blend-weight pass; presets change search steps, not pass count
- Topics: antialiasing
- Claim: edge detection (color, 3 point taps then `discard` on non-edges, else 7 taps; Unity applies `pow(x, 1/2.2)` per channel per tap to approximate gamma) writes stencil; the blend-weight pass runs only where stencil equals the edge ref (early stencil rejection) and walks area and search textures; neighbourhood blending runs on every pixel. Low: threshold 0.15, 4 steps, no diagonal/corner; Medium: 0.1, 8 steps, no diagonal/corner; High: 0.1, 16 steps, 8 diagonal. Offsets are precomputed in the vertex shader (3 float4 interpolators).
- Mechanism: sparse processing via stencil keeps the expensive search on edge pixels only; three passes mean three full-screen writes.
- Conditions: on tile-based GPUs the extra passes and the stencil buffer cost bandwidth (theory); predication and temporal reprojection are off.
- Applies to: URP; all; all.
- Unity 6.7: built in (Camera Anti-aliasing SMAA, Quality).
- Implementation: none.
- Verify: Frame Debugger three SMAA draws; RenderDoc stencil.
- Evidence: E4 (source); licence of the SMAA core is MIT-style (Jimenez et al. 2013).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/SubpixelMorphologicalAntialiasing.shader:10`, `:18-75`; `.../Shaders/PostProcessing/SubpixelMorphologicalAntialiasingBridge.hlsl:34-38`, `:53-139`; `.../Shaders/PostProcessing/SubpixelMorphologicalAntialiasing.hlsl:304-318`, `:769-835`.
- Overlaps: TMP domain.

### URS-F19: FinalPost is a second full-screen pass that hosts FXAA, RCAS sharpening, grain, dithering, sRGB and HDR encoding
- Topics: uber, antialiasing, upscaling
- Claim: keywords `_POINT_SAMPLING | _RCAS | _EASU_RCAS_AND_HDR_INPUT`, `_FXAA`, `_FILM_GRAIN`, `_DITHERING`, `_LINEAR_TO_SRGB_CONVERSION`, alpha, HDR (4 states) plus `_HDR_OVERLAY` dynamic branch. RCAS is FSR 1 RCAS (5 `Load`s, cross pattern); the FSR SubShader needs SM 4.5. Grain and dithering exist in both UberPost and FinalPost, so whichever pass is last applies them.
- Mechanism: effects that must see the final, possibly upscaled or anti-aliased image cannot live in UberPost.
- Conditions: when FinalPost runs, the frame pays an extra full-screen read and write; the conditions that trigger it (FXAA, upscaling, sharpening) are runtime decisions (URR domain).
- Applies to: URP; all; all.
- Unity 6.7: built in.
- Implementation: none.
- Verify: Frame Debugger: presence of a FinalPost draw after UberPost.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/FinalPost.shader:4-14`, `:51-59`, `:61-156`, `:160-191`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/PostProcessing/Shaders/FSRCommon.hlsl:190-250`.
- Overlaps: urp-upscaling (FSR named); no contradiction.

### URS-F20: FSR 1 EASU uses 12 Gathers per output pixel, FP16 except on D3D11; FXAA must run before it in ScalingSetup
- Topics: upscaling, filtering, formats
- Claim: EASU fetches R, G, B with `GATHER_*_TEXTURE2D_X` at 4 positions (12 gathers) and needs SM 4.5; FSRCommon picks the 16-bit FSR path when `real` is half, except D3D11 "due to known issues ... with math approximation functions". ScalingSetup runs before scaling: point sample, optional FXAA (FXAA cannot handle mismatched sizes) and encode to gamma 2.0 (with `FastTonemap` in HDR) because EASU expects perceptual input; EASU then decodes back to linear for RCAS.
- Mechanism: Gather returns 4 texels of one channel per instruction, so a 12-texel footprint costs 12 instructions instead of 36 single-channel or 12 RGBA point loads plus shuffles.
- Conditions: adds two passes (ScalingSetup, EASU) plus RCAS in FinalPost; HDR output needs the FastTonemap round trip.
- Applies to: URP; SM 4.5 GPUs; not GLES2.
- Unity 6.7: built in (URP Asset Upscaling Filter FSR).
- Implementation: none.
- Verify: Frame Debugger passes ScalingSetup, EASU, FinalPost.
- Evidence: E4 (source); FSR 1 code is MIT (AMD).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/EdgeAdaptiveSpatialUpsampling.shader:16-64`; `.../Shaders/PostProcessing/ScalingSetup.shader:23-82`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/PostProcessing/Shaders/FSRCommon.hlsl:32-42`, `:108-130`.
- Overlaps: urp-upscaling agrees in scope.

### URS-F21: NaN handling is local clamps in each shader plus an optional Stop NaN full-screen pass
- Topics: color, architecture
- Claim: Stop NaN is a separate pass: 1 point tap, bit-pattern NaN/Inf test (`asuint` masks, because `isnan` needs FXC `/Gic`), outputs black. Inline guards: bloom prefilter `max(color, 0)` before an optional sqrt; dithering `max(color, 0)` so negative values do not feed back through FP16; TAA output `max(..., 0)`; Neutral tonemap clamps input to 435.19 when `real` is half to avoid FP16 overflow; distortion adds `HALF_MIN` to avoid 1/0.
- Mechanism: one NaN spreads through blur and temporal passes; bit tests survive fast-math compilers.
- Conditions: Stop NaN costs a full read and write of the camera target every frame it is on; prefer fixing the producing shader.
- Applies to: URP (core helpers shared); all; all.
- Unity 6.7: built in (Camera Stop NaNs).
- Implementation: in custom passes, clamp once at the producer; use `AnyIsNaN` for debugging only.
- Verify: Frame Debugger "Stop NaN" draw.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/StopNaN.shader:11-21`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl:606-640`; `.../ShaderLibrary/Color.hlsl:603-628`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Bloom.shader:115-116`; `.../Shaders/PostProcessing/UberPost.shader:143`, `:300-302`.
- Overlaps: shader topic `shader-correctness` (NaN) likely agrees; not compared line by line.

### URS-F22: Panini projection is its own full-screen pass with one dependent tap; lens distortion is fused into UberPost
- Topics: uber, bandwidth
- Claim: Panini computes a remapped UV (sqrt, divides; `_GENERIC` or `_UNIT_DISTANCE` variant) and takes 1 bilinear tap in a separate pass, so its cost is mainly one extra full-resolution read and write. Lens distortion (`_DISTORTION`) runs inside UberPost as ALU (tan or atan) but makes the main fetch, both chromatic-aberration taps and bloom UVs dependent on it; it is never enabled with XR.
- Mechanism: a UV warp of the whole image could be fused into the next pass's fetch, as lens distortion is; Panini is not.
- Conditions: Panini cost scales with resolution, not with its settings.
- Applies to: URP; all; all.
- Unity 6.7: built in (Panini Projection, Lens Distortion overrides).
- Implementation: a custom warp should be applied to the UV of an existing pass.
- Verify: Frame Debugger extra "Panini Projection" draw.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/PaniniProjection.shader:4`, `:95-110`; `.../Shaders/PostProcessing/UberPost.shader:130-155`, `:171-200`.
- Overlaps: rendering-engine/post-processing ("Panini costs more", "Lens Distortion less intensive") agrees and gains the reason.

### URS-F23: Chromatic aberration in UberPost is 2 extra taps with a hard-coded spectrum; HDRP uses a spectral LUT
- Topics: uber, filtering
- Claim: URP keeps the scene red, then fetches green at 1/3 and blue at 2/3 of a radial offset (2 extra bilinear taps, each through `DistortUV` and UV clamping); the comment calls it the "very fast version" of HDRP's for low-end GPUs. HDRP's compute uber samples a spectral LUT per step instead.
- Mechanism: fixed 3-sample spectrum avoids a loop and a LUT.
- Conditions: artefacts at large intensities (three discrete fringes).
- Applies to: URP; all; all.
- Unity 6.7: built in (Chromatic Aberration override).
- Implementation: none.
- Verify: RenderDoc: 3 `_BlitTexture` reads in UberPost with `_CHROMATIC_ABERRATION`.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/UberPost.shader:190-204`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/UberPost.compute:30`, `:151`.
- Overlaps: rendering-engine/post-processing ("Chromatic Aberration less intensive") agrees.

### URS-F24: Vignette, film grain and dithering are ALU-light, one-tap-or-less additions inside the uber pass
- Topics: uber, color
- Claim: vignette: `pow(saturate(1 - d·d), smoothness)` under a uniform branch, no fetch. Film grain: 1 tap of a tiling grain texture (repeat sampler), luminance response with one sqrt. Dithering: 1 point tap of blue noise, triangular remap with sqrt, then an sRGB encode-add-decode round trip (exact `pow` per channel unless fast sRGB is on; always exact in HDR because the fast version clamps).
- Mechanism: per-pixel cost is a few ALU and at most one cache-friendly small texture tap.
- Conditions: in UberPost these do not add passes; when FinalPost runs they move there (F19).
- Applies to: URP; all; all.
- Unity 6.7: built in (Vignette, Film Grain overrides; Camera Dithering).
- Implementation: none.
- Verify: RenderDoc instruction count with and without `_FILM_GRAIN`.
- Evidence: E4 (source; cost unmeasured).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl:91-99`, `:184-221`; `.../Shaders/PostProcessing/UberPost.shader:256-281`, `:297-304`.
- Overlaps: rendering-engine/post-processing says Film Grain "costs more"; the shader shows only 1 tap and a few ALU in the existing pass. Not contradicted by measurement, but the claim has no shader-level support; flag for verification.

### URS-F25: `_USE_FAST_SRGB_LINEAR_CONVERSION` swaps exact sRGB for a cubic and a clamped pow, and changes HDR behaviour
- Topics: color, mobile
- Claim: `FastSRGBToLinear` is a 3-term polynomial (no branch, no pow); `FastLinearToSRGB` is `saturate(1.055·pow(c, 0.4167) - 0.055)` and clamps to [0,1]. The exact versions use a per-channel select between a linear segment and `PositivePow(..., 2.4)`. The keyword affects UberPost, BokehDoF and helpers in PostProcessing/Common.hlsl; dithering in HDR deliberately uses the exact pair.
- Mechanism: replaces per-channel log2/exp2 pairs and selects with FMAs; source marks the fit "To verify and refit".
- Conditions: helps ALU-bound low-end GPUs in Gamma color space or with user LUTs/sRGB output; hurts precision in darks and clamps values above 1 (unsafe on HDR data).
- Applies to: URP; all; all.
- Unity 6.7: built in (URP Asset Post-processing "Fast sRGB/Linear conversions").
- Implementation: none.
- Verify: image diff of a gradient with and without the option.
- Evidence: E4 (source; error of the fit not quantified here).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl:77-121`, `:125-162`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl:51-85`, `:209-218`; `.../Shaders/PostProcessing/UberPost.shader:12`.
- Overlaps: shader topic `hlsl-approximations` should hold the error bound; not checked.

### URS-F26: `half` in post shaders is 16-bit only on mobile, Switch or the unified precision model; color math is half, LUT and log math stay float
- Topics: color, formats, mobile
- Claim: `REAL_IS_HALF` is set only for `SHADER_API_MOBILE`, Switch or `UNITY_UNIFIED_SHADER_PRECISION_MODEL`. UberPost and Bloom keep colors in `half`; `ApplyLut2D` takes float3 coordinates; `LinearToLogC` is float3 "to avoid precision artefact when using ACES"; LUT builders are float throughout except the LDR curve result; Bokeh DoF declares `_SourceSize`, `_CoCParams` and its 42-entry kernel as `half4`; camera motion blur reads scene depth into `half` before reconstructing world position; TAA keeps all neighbourhood math in half.
- Mechanism: half doubles ALU throughput and halves registers on mobile; values that index textures or encode depth need float.
- Conditions: risky cases on 16-bit hardware: Bokeh `half` sizes (integers exact only to 2048; odd widths above that round) and motion-blur `half` depth (velocity error at distance; theory, unverified).
- Applies to: URP; mobile and Switch for real 16-bit; desktop runs 32-bit.
- Unity 6.7: built in.
- Implementation: keep UVs, sizes and depth in float in custom post shaders.
- Verify: compile for Vulkan/Metal mobile and inspect `mediump`/16-bit types; image diff on device.
- Evidence: E4 (declarations); effect on image E0.
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl:123-138`; `.../ShaderLibrary/Color.hlsl:443-455`, `:557`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/BokehDepthOfField.shader:21-25`; `.../Shaders/PostProcessing/CameraMotionBlur.shader:69-90`; `.../Shaders/PostProcessing/TemporalAA.hlsl:156-174`.
- Overlaps: shader topic `hlsl-precision` ("keep float for depth, UVs above about 1024") agrees; URP's own Bokeh and motion-blur declarations deviate from it.

### URS-F27: On-tile uber post reads the pixel by framebuffer fetch and so carries only per-pixel effects
- Topics: uber, mobile, architecture
- Claim: OnTileUberPost has grading/tonemap, grain, dithering, output encoding, fast sRGB and alpha keywords (no bloom, CA, distortion). Its main pass reads the color with `LOAD_FRAMEBUFFER_X_INPUT` (half); an MSAA pass (`_MSAA_2`, `_MSAA_4`, target 5.0) loads each sample and averages them before grading (software resolve, "faster but not as correct"); a `TextureSample` pass samples `_BlitTexture` as fallback; XR visibility-mesh versions exist. It shares `ApplyVignette`, `ApplyColorGrading`, `ApplyGrain`, `ApplyDithering` with UberPost (the Common.hlsl comment forbids neighbour reads in them).
- Mechanism: framebuffer fetch reads tile memory, avoiding the store and reload of the camera target.
- Conditions: any effect needing neighbours (bloom, DoF, AA) cannot run on this path; the fallback pass gives the same image without the saving.
- Applies to: URP; tile-based GPUs (Vulkan, Metal); other APIs use the fallback.
- Unity 6.7: built in (On Tile Post Processing renderer feature).
- Implementation: custom per-pixel effects can follow the same `FRAMEBUFFER_INPUT_X_HALF` pattern.
- Verify: RenderDoc/Xcode: subpass input instead of texture read; Frame Debugger pass name.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/OnTileUberPost.shader:4-9`, `:103-163`, `:175-260`; `.../Shaders/PostProcessing/Common.hlsl:87-89`.
- Overlaps: rendering-engine/post-processing (On Tile Post Processing) agrees; shader topics on framebuffer fetch apply.

### URS-F28: In XR, UberPost and FinalPost draw the visibility mesh with depth test to skip pixels outside the lens area
- Topics: xr, uber
- Claim: both shaders have an XR pass using `VertVisibilityMeshXR` with `ZTest LEqual` instead of the full-screen triangle; UberPost applies per-eye vignette centers and quad-view UV remaps.
- Mechanism: pixels hidden by the HMD lens mask are never shaded, cutting fragment work by the masked fraction.
- Conditions: needs the visibility mesh and depth from the XR display; bloom and other pre-uber passes still run full-screen.
- Applies to: URP; XR devices; APIs with XR support.
- Unity 6.7: built in.
- Implementation: custom XR post passes can use the same helper.
- Verify: RenderDoc on an XR capture: mesh draw instead of 3-vertex triangle.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/UberPost.shader:66-70`, `:177-183`, `:263-267`, `:373-386`; `.../Shaders/PostProcessing/FinalPost.shader:178-191`.
- Overlaps: platforms/xr-resolution-foveation; not compared in detail.

### URS-F29: Data-driven lens flares are additive quads with a separate occlusion pass; GL3/GLCore recompute occlusion per vertex
- Topics: architecture, screen-space
- Claim: each flare element is a quad drawn with `Blend One One` (or a screen/max blend pass); occlusion is `OcclusionSampleCount` depth loads in a disk around the light, computed once per flare in `vertOcclusion` into an occlusion texture, except with `FLARE_OPENGL3_OR_OPENGLCORE`, where every flare vertex reruns the loop. Screen-space lens flares sample the bloom mip and a streak texture; their chromatic loop takes between 3 and the user Chroma Sample count, scaled by screen distance.
- Mechanism: cost is overdraw of flare quads plus a few depth loads per flare, not a full-screen pass (data-driven); screen-space flares add passes at bloom resolution.
- Conditions: many large flare elements mean blended overdraw; on GL the per-vertex occlusion multiplies loads by 4.
- Applies to: URP, HDRP; all; all.
- Unity 6.7: built in (Lens Flare (SRP) component; Screen Space Lens Flare override).
- Implementation: none.
- Verify: Frame Debugger flare draws; overdraw view.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/LensFlareDataDriven.shader:8-31`, `:52-62`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/PostProcessing/Shaders/LensFlareCommon.hlsl:173-200`, `:227-335`; `.../Runtime/PostProcessing/Shaders/LensFlareScreenSpaceCommon.hlsl:121-170`.
- Overlaps: authoring/post-processing-grading (flares) has no cost content.

### URS-F30: HDRP's post is compute-based with LDS, 3D LUTs, tile classification and wave early-out; URP's is raster without them
- Topics: compute, architecture, motion-blur, dof
- Claim: HDRP UberPost is an 8x8 compute kernel with keywords for vignette and lens distortion and a 3D LUT (1 trilinear tap; LUT built by a 4x4x4 compute kernel). HDRP bloom blur caches a downsampled 8x8 tile in groupshared memory, packing two FP16 pixels per uint, and blurs H then V from LDS. HDRP motion blur builds tile max and neighbourhood tiles, early-outs tiles below a threshold with `WaveActiveAllTrue`, and has a fast path; HDRP DoF classifies slow tiles and uses indirect dispatch arguments. URP has none of these: raster passes, 2D strip LUT, per-pixel motion blur.
- Mechanism: compute allows shared-memory reuse and sparse work but needs typed UAV stores and loses framebuffer compression or tile-memory paths on some GPUs (ARC domain).
- Conditions: the HDRP pattern suits desktop and console; URP's raster design suits tile-based GPUs and GLES. Not a ranking: either can win depending on GPU and resolution.
- Applies to: HDRP vs URP; desktop/console vs all.
- Unity 6.7: built in per pipeline; a URP custom pass would need its own implementation.
- Implementation: borrow HDRP's tile-max motion-blur early-out if a URP project needs motion blur on mostly static views.
- Verify: compare GPU markers per pass in each pipeline.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/UberPost.compute:12-31`, `:123-125`; `.../Shaders/LutBuilder3D.compute:21-22`, `:292`, `:323`; `.../Shaders/BloomBlur.compute:25-63`, `:102-141`; `.../Shaders/MotionBlur.compute:207-263`; `.../Shaders/DoFComputeSlowTiles.compute:9`, `:37`; `.../Shaders/DepthOfFieldClearIndirectArgs.compute`.
- Overlaps: shader topics compute-groupshared, wave-intrinsics agree in general; FLT and DMR domains.

### URS-F31: Cost traps found at shader level
- Topics: uber, bloom-blur, dof, motion-blur, measurement
- Claim: (1) Kawase bloom takes 5 taps instead of 4 whenever Scatter < 0.999 (default 0.7), F09. (2) Bloom High Quality Filtering costs in three places (13-tap prefilter, bicubic per upsample level, bicubic in UberPost), F08. (3) Bokeh DoF is 43 taps per half-res pixel with no quality knob, F12. (4) Motion blur pays its full loop on static pixels, F13. (5) UberPost's vignette and user-LUT paths are uniform branches, cheap on desktop but noted as disliked by low-end GPUs. (6) Lens distortion makes every UberPost fetch dependent on ALU, F22. (7) FXAA and upscaling move grain and dithering into an extra FinalPost pass, F19. (8) HDR grading falling back to R8G8B8A8 when no float LUT format exists causes banding, F07. (9) SMAA edge detection adds `pow` per channel on 7 taps, F18.
- Mechanism: see the referenced findings.
- Conditions: each trap depends on the setting named.
- Applies to: URP; all; all.
- Unity 6.7: built in.
- Implementation: check these settings first when a post pass is unexpectedly expensive.
- Verify: per-pass GPU markers before and after each change.
- Evidence: E4 (source); costs E0.
- Sources: as in the referenced findings.
- Overlaps: PRF domain should turn this into diagnostics.

## Rejected
- "UberPost applies a 3D LUT with one trilinear tap": rejected for URP; `ApplyLut3D` exists in core but URP UberPost uses `ApplyLut2D` (2 taps). HDRP does use a 3D LUT (F30).
- "URP TAA sharpens in the accumulation pass": rejected; no sharpening code in TemporalAA.hlsl. Sharpening is RCAS in FinalPost.
- "Bloom HQ upsample uses Catmull-Rom": rejected; `SampleTexture2DBicubic` is a cubic B-spline (smoothing) via 4 bilinear taps. Catmull-Rom (5-tap) is used only for TAA history.

## Open questions
- Does the compiler merge TAA Very High's duplicate point fetches (central filter and neighbourhood box use the same 9 texels)? Needs compiled output (PRB).
- Kawase lerp uses `Scatter` (0.05-0.95) while the condition and C# comment use `KawaseScatter`: intended or a bug? Visible discontinuity between Scatter 0.998 and 1.0? Candidate for bug-reports.md after a probe.
- TemporalAA.hlsl line 16 `else` without `#`: harmless unless `UNITY_NO_LINEAR_COLORSPACE` is defined; which current platforms define it?
- `#pragma rendertarget_format_hint MRT0 R8_UNorm, R16_UNorm, R16_SFloat` in the Gaussian DoF prefilter: what does it do in 6.7 (format hint for PSO pre-compilation?) and is it documented?
- Bokeh `half4 _SourceSize` and motion-blur `half` depth on true 16-bit mobile: measurable error at 1440p+ widths or far depths? Needs a device probe.
- Existing claim "Film Grain costs more": source shows 1 tap; is the cost from the FinalPost pass or from texture size? Needs measurement.
- LUT rebuild frequency (every frame or only on change) is C#: URR/CPU domains.

## Discovered sources
- Jimenez, "Filmic SMAA" (SIGGRAPH 2016), cited for TAA's 5-tap bicubic: slides are a deck, not fetched; URL not verified (relevant for history filtering theory).
- Pedersen, "Temporal Reprojection Anti-Aliasing in INSIDE" (GDC 2016, Playdead), cited for clip-to-AABB-center: https://github.com/playdeadgames/temporal (MIT; code is HTML-browsable) and the GDC deck (not fetched).
- Sousa, "CryEngine 3 Graphics Gems" (SIGGRAPH 2013), cited for Gaussian DoF blend and Bokeh N-gon kernel: deck, not fetched.
- Lorach, "High Quality Antialiasing" (2007), cited for rotated-grid DoF prefilter: PDF, not fetched.
- AMD FidelityFX Super Resolution 1 (EASU, RCAS): https://github.com/GPUOpen-Effects/FidelityFX-FSR (MIT).
- NVIDIA FXAA 3.11 source referenced in FXAA3_11.hlsl header (BSD-3-style NVIDIA licence).
