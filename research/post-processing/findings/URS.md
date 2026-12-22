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
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Bloom.shader:67-182`; `.../Runtime/Passes/PostProcess/BloomPostProcessPass.cs:97-110`, `:177-196`, `:229-275`; `.../Runtime/Overrides/Bloom.cs:208`, `:214-226`.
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

## Rejected

## Open questions

## Discovered sources
