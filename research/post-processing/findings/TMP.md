# TMP: Anti-aliasing, temporal reconstruction and upscaling

Shader-level tap counts of URP TAA, STP, FXAA, SMAA, FinalPost and EASU are in URS-F14 to URS-F20; manual
statements on camera AA settings and upscaler order are in UDC-F14, UDC-F15 and UDC-F18. This file adds the
algorithms behind them, the URP and HDRP C# side (jitter, mip bias, history formats, reset, reactive masks,
motion vectors) and vendor upscaler rules.

## Sources reviewed
- Yang, Liu, Salvi, "A Survey of Temporal Antialiasing Techniques", Computer Graphics Forum 39(2), Eurographics 2020: https://www.leiy.cc/publications/TAA/TemporalAA.pdf (retrieved 2026-12-22; revision author-hosted final PDF; licence (c) 2020 the authors, CGF, EG and Wiley, all rights reserved, read only; status done)
- URP 17.7 TAA C#: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/TemporalAA.cs` and callers (`UniversalAdditionalCameraData.cs`, `UniversalRenderPipeline.cs`, `ScriptableRenderer.cs`, `ShaderLibrary/Core.hlsl`, `Passes/MotionVectorRenderPass.cs`) (retrieved 2026-12-22; revision URP 17.7.0 sha1 247aa70; licence Unity Companion License; status done)
- Core 17.7 STP and upscaler framework: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STP.cs`, `STP/STPIUpscaler.cs`, `Upscaling/IUpscaler.cs`, `Utilities/FSRUtils.cs`, `Common/DynamicResolutionHandler.cs`, URP `Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs` (retrieved 2026-12-22; revision core 17.7.0 sha1 a871c69; licence Unity Companion License; status done)
- HDRP 17.7 TAA settings and shader: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/Camera/HDAdditionalCameraData.cs`, `Runtime/RenderPipeline/Camera/HDCamera.cs`, `Runtime/PostProcessing/Shaders/TemporalAntiAliasing.shader`, `Runtime/RenderPipeline/HDStencilUsage.cs` (retrieved 2026-12-22; revision HDRP 17.7.0; licence Unity Companion License; status partial: settings and keywords only)

## Findings

### TMP-F01: AA methods differ in what they cost and where the cost scales; there is no fixed ranking
- Topics: antialiasing, temporal, mobile, architecture
- Claim: post AA (FXAA, SMAA, TAA, temporal upscalers) costs scale with output pixels and are nearly scene-independent (plus the motion-vector pass for TAA); MSAA cost lives in the forward pass and scales with geometry density, depth complexity, sample count and hardware. The survey states MSAA is often cheaper than TAA on lower-end and tile-based mobile GPUs and is sometimes preferred on forward renderers. Measured reference (paper, Unreal Engine 4, RTX 2080 Ti): TAA pass 0.14 / 0.24 / 0.52 ms at 1080p / 1440p / 4K output; TAAU (2x per axis upsampling) 0.15 / 0.24 / 0.50 ms at the same outputs.
- Mechanism: inputs differ: FXAA needs only the LDR color (one pass); SMAA needs color (or luma/depth for predication) and two lookup textures (three passes); TAA needs depth, motion vectors and a persistent history; MSAA needs multisampled targets and a resolve.
- Conditions: TAA cost tracks output resolution, so it is the stable choice for a fixed frame budget; MSAA does not smooth shader aliasing (specular, alpha test) and in URP blocks TAA and temporal upscalers; FXAA and SMAA do not fix temporal shimmer. The UE4 numbers are one engine on one GPU: no claim for Unity or mobile.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in (Camera > Anti-aliasing: None, FXAA, SMAA, TAA; URP Asset MSAA).
- Implementation: pick per tier by measurement; see TMP-F25 for URP incompatibilities.
- Verify: GPU time of each AA pass at the target output resolution (Frame Debugger markers, Profiler GPU module, RenderDoc); image diff in motion.
- Evidence: E2 (survey section 7 and Table 1; UE4 on RTX 2080 Ti, resolutions stated, API not stated).
- Sources: survey sec. 7 "Performance", Table 1.
- Overlaps: gpu-load.md "AA cost has no fixed ranking": agrees; urp-settings.md "MSAA cheaper on tile GPUs": agrees. URS-F14 to F18 give per-pass tap counts.

### TMP-F02: Exponential history blending caps the effective sample count; alpha 0.1 reaches about 19 samples at best
- Topics: temporal, antialiasing
- Claim: TAA blends `out = a*new + (1-a)*history`. With a fixed a = 0.1, 5 frames equal about 2.2 uniformly weighted samples, 10 frames 5.1, 15 frames 9.8, and the steady state about 19. Storing a per-pixel sample count N in history alpha and using a = 1/N gives optimal convergence after disocclusion at the cost of one channel. A lower bound on a (raised with motion speed in CryEngine 3 and UE4) limits resampling blur and temporal lag.
- Mechanism: a fixed a weights older samples geometrically less, which helps with stale data but wastes variance reduction.
- Conditions: lower a (more history) means smoother edges but more ghosting and lag; higher a means faster response but more shimmer. URP stores frame influence 0.1 (Base Blend Factor 0.9) by default; HDRP Base Blend Factor default 0.875. On a camera cut or history reset URP sets frame influence to 1 for that frame.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in (URP `TemporalAA.Settings.baseBlendFactor`, HDRP `HDAdditionalCameraData.taaBaseBlendFactor`); per-pixel 1/N accumulation is custom.
- Implementation: custom temporal effects (AO, SSR, volumetrics) can store N in an alpha or spare channel and clamp `a = max(1/N, aMin)`.
- Verify: count frames to converge after a cut; image diff against a 64-sample reference.
- Evidence: E2 (survey sec. 3.3, Fig. 4, numbers from Yang et al. 2009); E4 (URP and HDRP defaults).
- Sources: survey sec. 3.3; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/TemporalAA.cs:111-118`, `:165-180`, `:425`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/Camera/HDAdditionalCameraData.cs:348-350`.
- Overlaps: UDC-F18 (Base Blend Factor higher means more ghosting): agrees.

### TMP-F03: History rectification trades ghosting against flicker; min/max AABB, YCoCg and variance clipping are cheap approximations of a convex hull
- Topics: temporal, antialiasing, color
- Claim: the ideal test clips history toward the current sample against the convex hull of the 3x3 neighbourhood; practical TAA uses an axis-aligned box from min/max (clamp, or clip along the line to the current color), in YCoCg for a tighter box (luma decorrelated from chroma), or variance clipping: box = mean ± gamma*stdDev with gamma typically 0.75 to 1.25, which ignores outliers that inflate a min/max box.
- Mechanism: false positives (valid history rejected) cause blur and flicker; false negatives (stale history kept) cause ghosting and lag. High-contrast neighbourhoods (grass, foliage) make boxes large, so ghosts pass; thin sub-pixel features missing from the current frame get clamped away ("rectification blur").
- Conditions: cost per pixel is the neighbourhood fetches (5-tap cross versus 3x3) plus a few ALU for YCoCg and moments; URP picks this by Quality (URS-F14). Lower variance scale cuts ghosting but flickers more (URP Variance Clamp Scale default 0.9, range 0.001-10). With low-precision history (R11G11B10, 8-bit) URP drops YCoCg clipping to avoid flicker (TMP-F10).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in (URP Quality and `varianceClampScale`; HDRP Quality levels map to MINMAX or VARIANCE with YCoCg).
- Implementation: custom temporal passes reuse the same pattern: compute m1, m2 over the cross or 3x3, `box = m1 ± g*sqrt(max(m2 - m1*m1, 0))`, clip history to the box.
- Verify: moving character over foliage (ghost trail) and a static moire area (flicker), image diff between Quality levels.
- Evidence: E2 (survey sec. 4.2, 6.1.2, 6.2, 6.3); E4 (URP and HDRP keyword mapping).
- Sources: survey sec. 4.2 and Fig. 6; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/TemporalAA.cs:139-148`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/TemporalAntiAliasing.shader:38-92`.
- Overlaps: URS-F15 (URP uses YCoCg plus variance and clips at Very High): agrees.

### TMP-F04: Bilinear history sampling accumulates blur; a 5-fetch Catmull-Rom approximation keeps detail at 5x the history fetches
- Topics: temporal, filtering, antialiasing
- Claim: reprojected history lands at fractional positions every frame; bilinear resampling blurs and the blur compounds over frames. Cubic Catmull-Rom (UE4 TAA, SMAA T2x) built from 5 bilinear fetches (corners dropped) or BFECC largely removes the accumulated softness; generalized quasi-interpolators are near lossless after 100 resamplings but need an extra recursive filter pass.
- Mechanism: blur depends on the fractional motion; Catmull-Rom has negative lobes that restore high frequencies (and can ring, which clipping then bounds).
- Conditions: helps on slow pans and steady motion where blur is visible; costs 5 history fetches instead of 1, which matters on bandwidth-bound mobile GPUs. URP uses bilinear at Very Low to Medium and 5-tap bicubic at High and Very High; HDRP bilinear at Low and 5-tap bicubic above, with a `FORCE_BILINEAR_HISTORY` keyword.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in (Quality level); custom temporal effects need their own.
- Implementation: in a custom temporal blur of a low-frequency signal (AO, fog), bilinear history is enough; use Catmull-Rom only for color with fine detail.
- Verify: slow camera pan, compare sharpness after 2 s between URP Medium and High; RenderDoc fetch count.
- Evidence: E2 (survey sec. 6.1.1, Fig. 8); E4 (keyword mapping, URS-F14).
- Sources: survey sec. 6.1.1; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/TemporalAntiAliasing.shader:13`, `:39`, `:53`.
- Overlaps: URS-F15 agrees (URP 5-tap Catmull-Rom from Filmic SMAA).

### TMP-F05: Motion vectors are aliased; dilate to the closest-depth neighbour so moving edges reproject with the object
- Topics: temporal, antialiasing, screen-space
- Claim: motion vectors cannot be anti-aliased, so edge pixels of a moving object pick up the background motion and re-alias. Sampling the motion vector at the closest-depth pixel of a small window (usually 4 or 5 taps; 3x3 in some) makes boundary pixels follow the foreground. Static-geometry motion can be reconstructed from depth and the previous view-projection matrix, which is what URP's camera motion vectors do.
- Mechanism: one extra depth tap per window sample and one dependent motion fetch.
- Conditions: helps on moving silhouettes; costs 4 to 9 depth fetches per pixel (URP Low uses 5, Medium and up 9). Without it, a fast object shows stair-steps along its edge in motion.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in (URP TAA Low and above; STP and vendor upscalers dilate internally).
- Implementation: custom temporal effects that read `_MotionVectorTexture` should dilate the same way or accept edge ghosting.
- Verify: fast-moving object over a contrasting background; compare URP Very Low (no dilation) with Low.
- Evidence: E2 (survey sec. 3.2); E4 (URP tap counts in URS-F14).
- Sources: survey sec. 3.2; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/MotionVectorRenderPass.cs:76-92`.
- Overlaps: URS-F14 and F15 agree.

### TMP-F06: URP TAA rejects history only off-screen; HDRP adds an optional motion-vector rejection at High quality
- Topics: temporal, antialiasing, unity-compat
- Claim: depth or object-ID comparison detects disocclusion but is brittle (geometry misses lighting changes and re-aliases smooth edges); color comparison catches lighting changes but needs filtering. URP TAA has no depth or velocity disocclusion test, so disoccluded regions rely on clamping alone. HDRP exposes `taaMotionVectorRejection` (0-1): rejects history where the current and reprojected motion vectors differ; the `ENABLE_MV_REJECTION` keyword is compiled only into the High and upsample variants (forced off at Low and Medium).
- Mechanism: velocity rejection compares this frame's motion with the previous frame's stored motion (an extra buffer read).
- Conditions: raising HDRP rejection cuts ghosting behind fast objects but brings back aliasing there; it costs only at High. In URP, ghosting behind characters over high-contrast backgrounds has no built-in rejection knob other than Variance Clamp Scale and frame influence.
- Applies to: URP, HDRP; all GPUs; all APIs.
- Unity 6.7: HDRP built in (Camera > TAA > Motion Vector Rejection); URP needs a custom TAA or an upscaler with its own rejection (STP, FSR, DLSS).
- Implementation: none for URP; a custom TAA can store previous depth and test `abs(prevDepth - reprojDepth) > eps*depth`.
- Verify: character running across grass; image diff with and without HDRP rejection.
- Evidence: E2 (survey sec. 4.1); E4 (HDRP setting and keyword mapping; URP behaviour from URS-F15).
- Sources: survey sec. 4.1; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/Camera/HDAdditionalCameraData.cs:340-343`; `.../Runtime/PostProcessing/Shaders/TemporalAntiAliasing.shader:14`, `:45`, `:60`, `:75`.
- Overlaps: URS-F15 agrees (URP off-screen rejection only).

### TMP-F07: Accumulate in a tonemapped-like space (weight 1/(1+luma)) so HDR fireflies do not dominate edges
- Topics: temporal, antialiasing, color
- Claim: TAA sits before bloom and tonemapping so effects see anti-aliased HDR, but filtering is visually correct after tonemapping. The workaround tonemaps samples with an invertible operator (Reinhard 1/(1+x) or luma weight 1/(1+L)) before blending and inverts after. This suppresses very bright single-pixel samples ("fireflies") that otherwise flicker and feed bloom.
- Mechanism: a few ALU per sample; no extra fetches.
- Conditions: always cheap; omitting it on HDR input gives dark halos and flickering highlights. Custom temporal effects on HDR data need the same weighting.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in (URP TAA, HDRP `PERCEPTUAL_SPACE` at Medium and above).
- Implementation: `w = 1/(1+Luminance(c))` on both history and current before lerp; divide by the summed weight after.
- Verify: bright specular glints in motion; compare HDRP Low (no perceptual space) with Medium.
- Evidence: E2 (survey sec. 3.3.1, Karis 2013/2014); E4 (HDRP keyword map; URP in URS-F15).
- Sources: survey sec. 3.3.1 eq. 4; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/TemporalAntiAliasing.shader:46`, `:61`.
- Overlaps: URS-F15 agrees.

### TMP-F08: Jitter sequences: URP TAA cycles Halton(2,3) over 1024 frames, FSR-style upscalers use 8 x ratio^2 phases, STP and the default upscaler use unbounded Halton
- Topics: temporal, antialiasing, upscaling
- Claim: a jitter sequence must be well distributed for any sub-sequence because accumulation restarts at any index after disocclusion; Halton and Sobol qualify. Published lengths: UE4 8 samples Halton(2,3), INSIDE 16 Halton(2,3), SMAA T2x 2 (quincunx). URP TAA: Halton(2,3) at index `(frameIndex & 1023) + 1` minus 0.5 (index 0 skipped because it destabilised shadow maps), scaled by Jitter Scale. FSR 2 in core: phase count `floor(8 * ratio^2 + 0.5)` (ratio = display/render width) with Halton index `frame % phases + 1`, Jitter Scale ignored. Default IUpscaler and STP: negated Halton(2,3) at the raw frame index, Jitter Scale ignored. MetalFX falls back to zero jitter when the temporal scaler is unsupported.
- Mechanism: the jitter matrix is a clip-space translate of `jitter * 2 / renderWidth`, in render-target pixels.
- Conditions: more phases suit larger upscale ratios (each output pixel needs samples from every phase); a short sequence converges faster but leaves fixed-pattern residue. Jitter Scale below 1 reduces visible flicker but weakens AA (URP API doc).
- Applies to: URP, HDRP; all GPUs; all APIs.
- Unity 6.7: built in (`TemporalAA.Settings.jitterScale`); the jitter delegate is internal: a custom sequence needs a custom pipeline change.
- Implementation: custom stochastic effects that rely on TAA to denoise should index their noise by the same frame index (`Time.frameCount`) so patterns decorrelate per frame.
- Verify: Frame Debugger projection matrix per frame; RenderDoc pixel history over 8 to 16 frames.
- Evidence: E2 (survey sec. 3.1); E4 (URP and core source).
- Sources: survey sec. 3.1; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/TemporalAA.cs:193-242`; `.../Runtime/UniversalRenderPipeline.cs:2198-2216`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Utilities/FSRUtils.cs:244-262`; `.../Runtime/Upscaling/IUpscaler.cs:338-342`; `.../Runtime/STP/STP.cs:41-48`; `.../Runtime/Upscaling/MetalFXTemporalUpscaler.cs:187-198`.
- Overlaps: UDC-F18 (Jitter Scale trade-off): agrees. New: sequence lengths and per-upscaler rules.

### TMP-F09: Texture mip bias under TAA and upscaling: URP applies it automatically, but only through its sampling macros
- Topics: temporal, upscaling, filtering, bandwidth
- Claim: the survey's rule: mip bias = -0.5*log2(effective samples per input pixel) (4 samples per pixel gives -1); a milder bias is often chosen to protect temporal stability and texture-cache efficiency. URP sets `_GlobalMipBias`: with a temporal upscaler the upscaler's own value (default and STP `log2(render/display)` on the smaller axis; FSR 2 that minus 1); otherwise `min(log2(render/display), 0)` combined with the TAA Mip Bias setting (-1 to 0, default 0). The bias reaches only shaders that sample through URP's `SAMPLE_TEXTURE2D*` macros where the platform defines `PLATFORM_SAMPLE_TEXTURE2D_BIAS`; raw `tex2D` or `Texture.Sample` calls in custom shaders do not get it.
- Mechanism: a negative bias selects finer mips, so each jittered sample carries new detail; finer mips touch more memory and miss the texture cache more.
- Conditions: helps texture sharpness at low render scale; hurts bandwidth-bound GPUs (Unity: negative Mip Bias "has a negative impact on performance") and can shimmer on high-frequency textures. URP never applies a positive bias when supersampling.
- Applies to: URP (HDRP uses its own DRS mip-bias option); all GPUs; APIs with sample-bias support.
- Unity 6.7: built in (automatic with scaling; TAA Mip Bias on the camera); custom shaders must use the URP macros.
- Implementation: in custom HLSL use `SAMPLE_TEXTURE2D(tex, sampler, uv)` from URP Core.hlsl, not `tex.Sample(...)`.
- Verify: Frame Debugger shows `_GlobalMipBias`; RenderDoc texture LOD in a custom shader at Render Scale 0.5.
- Evidence: E2 (survey sec. 3.1); E4 (URP and core source).
- Sources: survey sec. 3.1; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/ScriptableRenderer.cs:298-317`; `.../ShaderLibrary/Core.hlsl:190-214`; `.../Runtime/TemporalAA.cs:129-137`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Upscaling/IUpscaler.cs:344-354`; `.../Runtime/Utilities/FSRUtils.cs:267-273`.
- Overlaps: UDC-F18 (Mip Bias costs performance): agrees. New: automatic bias and the macro limitation.

### TMP-F10: History formats: URP TAA keeps one history in the camera color format plus a copy pass; STP double-buffers a 32-bit feedback at output size
- Topics: temporal, formats, bandwidth, memory
- Claim: URP TAA history uses the camera color format (falls back through RGBA16F, R11G11B10, RGBA8, BGRA8 if not renderable). With R11G11B10 or 8-bit history it enables `TAA_LOW_PRECISION_SOURCE` to avoid YCoCg precision flicker. It keeps a single accumulation texture and runs a "Copy History" full-screen pass each new frame (the source notes double buffering would cost more memory). STP allocates two sets: Feedback A2B10G10R10 UNorm at output size, plus DepthMotion R32_UInt, Luma R8G8 and a reduced Convergence R8 at render size (at output size under hardware DRS).
- Mechanism: theory (E0): per output pixel URP TAA holds 4 or 8 bytes of history and pays an extra read and write per frame; STP holds 8 bytes of feedback per output pixel plus about 12 bytes per render pixel across both sets, without a copy pass.
- Conditions: RGBA16F history is safest for HDR (no banding, YCoCg works) but doubles memory and copy bandwidth versus R11G11B10; R11G11B10 has no alpha and loses blue precision. The copy pass is a full-screen bandwidth cost on tile GPUs.
- Applies to: URP; all GPUs; all APIs.
- Unity 6.7: built in (format follows URP Asset HDR Precision; no separate history format setting).
- Implementation: custom temporal effects should ping-pong two RTHandles (or Render Graph history via `UniversalCameraHistory`) instead of copying, when memory allows.
- Verify: RenderDoc resource list (history format and size); Frame Debugger "Temporal Anti-aliasing Copy History"; Memory Profiler render textures.
- Evidence: E4 (source); E0 (byte figures are theory).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/TemporalAA.cs:298-340`, `:478-489`, `:510-536`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STP.cs:379-465`.
- Overlaps: URS-F15 (low-precision keyword): agrees. New: copy pass, STP formats.

### TMP-F11: Reset history on camera cuts: URP `UniversalAdditionalCameraData.resetHistory`, HDRP `HDCamera.Reset()`; Unity also resets on reallocation
- Topics: temporal, upscaling, unity-compat, cpu
- Claim: setting `resetHistory = true` on the URP camera data counts a reset frame for TAA (frame influence 1), STP (`hasValidHistory = false`), every IUpscaler (`io.resetHistory`) and clears motion-vector persistent data (previous matrices). URP adds reset frames itself when history textures are (re)allocated (2 frames in XR multipass). Re-rendering the same frame (pause, preview, render requests) does not reset: URP feeds a black motion texture so history is not smeared. HDRP: `HDCamera.Reset()` sets `resetPostProcessingHistory`.
- Mechanism: without a reset, the first frame after a cut reprojects unrelated history and clamping removes it only gradually (a ghosted cross-fade).
- Conditions: call on hard cuts, teleports and large FOV jumps; after a reset the first frames look aliased (survey sec. 6.4) until history builds; do not reset on every frame (that disables TAA).
- Applies to: URP, HDRP; all GPUs; all APIs.
- Unity 6.7: built in (`UniversalAdditionalCameraData.resetHistory`, `HDCamera.Reset()`).
- Implementation: `cam.GetUniversalAdditionalCameraData().resetHistory = true;` in the frame of the cut (before rendering).
- Verify: frame capture of the cut frame: TAA output equals the current frame.
- Evidence: E4 (source); E2 (survey sec. 6.4 for post-cut aliasing).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalAdditionalCameraData.cs:890-902`; `.../Runtime/UniversalRenderPipeline.cs:2544`, `:2550-2575`; `.../Runtime/TemporalAA.cs:420-443`; `.../Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs:193`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STPIUpscaler.cs:189`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/Camera/HDCamera.cs:293-298`.
- Overlaps: none in existing knowledge: new.

### TMP-F12: URP motion vectors cover opaque renderers with a MotionVectors pass; transparents, URP particles and procedural motion without previous positions get none
- Topics: temporal, screen-space, unity-compat
- Claim: URP's motion vector pass draws camera motion for all pixels from depth (one procedural triangle), then per-object vectors only for the opaque queue (`RenderQueueRange.opaque`) and shaders with a `MotionVectors` LightMode pass. URP Lit, SimpleLit, Unlit and BakedLit have it (with `_ADD_PRECOMPUTED_VELOCITY` for Alembic-style precomputed motion); ParticlesLit, ParticlesUnlit, TerrainLit and the URP SpeedTree8 shader file do not. The survey names transparency, particles and reflections as the usual sources of wrong motion vectors and ghosting.
- Mechanism: a transparent or particle pixel inherits the motion of the opaque surface behind it, so its history is fetched from the wrong place and clamping is the only defence.
- Conditions: vertex-animated or procedural meshes need a MotionVectors pass that computes the previous position, or they smear; static terrain is fine with camera motion. Screen-space UI composited after post is unaffected; world-space UI drawn in the transparent queue is.
- Applies to: URP; all GPUs; all APIs.
- Unity 6.7: built in for the listed shaders; custom shaders and Shader Graph need their motion vector pass (UDC or URR domain to confirm Shader Graph settings).
- Implementation: for transparents and particles use a reactive mask (TMP-F13) or HDRP's exclude-from-TAA flag.
- Verify: Rendering Debugger motion vector view; Frame Debugger MotionVectors draws list.
- Evidence: E4 (source); E2 (survey sec. 6.2).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/MotionVectorRenderPass.cs:14-29`, `:57-92`; `.../Shaders/Lit.shader:528`, `:554`; `.../Shaders/Particles/ParticlesLit.shader` (no MotionVectors pass); survey sec. 6.2.
- Overlaps: gpu-load.md (TAA needs motion vectors, may ghost): agrees.

### TMP-F13: URP builds the upscaler reactive mask from Opaque Texture versus final color: one extra render-size pass plus the opaque copy
- Topics: temporal, upscaling, unity-compat, bandwidth
- Claim: for upscalers that ask for one (STP, FSR 2 and 3, MetalFX Temporal), URP renders "Upscaler Reactive Mask" by comparing the Opaque Texture (before transparents) with the color before post: an R8 texture for color-mask upscalers, or a depth-stencil target with bit 0x1 for STP. Options: scale, threshold, binary value, component max; HDR input is tonemapped first. It is skipped with a warning when Opaque Texture is off or Opaque Downsampling is not None. HDRP instead marks materials with "Exclude from Temporal Upscalers and Anti-aliasing" (stencil bit 1<<1), which its TAA reads.
- Mechanism: pixels changed by transparents are where motion vectors are wrong, so the mask tells the upscaler to trust the current frame there.
- Conditions: costs the Opaque Texture copy (if not already needed) plus one render-size pass reading two textures; worth it when particles, glass or VFX ghost. The old `StpPostProcessPass` path left the stencil unsupported; it is obsolete since 6000.3.
- Applies to: URP, HDRP; all GPUs; APIs supported by each upscaler.
- Unity 6.7: built in (URP Asset Reactive Mask with Opaque Texture on; HDRP material option).
- Implementation: enable Opaque Texture and set Opaque Downsampling None only on tiers using a temporal upscaler with Reactive Mask.
- Verify: Render Graph Viewer "Upscaler Reactive Mask" pass and its R8 or stencil target; image diff on particles in motion.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs:226-262`, `:317-400`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STPIUpscaler.cs:96`, `:160-168`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/StpPostProcessPass.cs:7`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDStencilUsage.cs:27`.
- Overlaps: urp-upscaling.md (Reactive Mask needs Opaque Texture and Opaque Downsampling None): agrees. New: how the mask is built and its cost.

### TMP-F14: Dynamic resolution: URP TAA refuses it; STP keeps history only under hardware DRS; any software Render Scale change resets history
- Topics: temporal, upscaling, unity-compat
- Claim: URP TAA disables itself with a warning when the camera has Allow Dynamic Resolution ("use a constant render scale instead"), MSAA, stacking, post off, or a renderer without motion vectors. STP hashes post-upscale size, texture-array use, hardware-DRS flag and (without hardware DRS) the pre-upscale size; any change reallocates and invalidates history. Under hardware DRS the render-size history is allocated at output size with dynamic scaling, so resolution can change without a reset, and STP receives the prior frame's input size.
- Mechanism: history in render-size pixels cannot be reused after the render size changes without resampling; hardware DRS keeps the allocation fixed and changes the viewport.
- Conditions: changing Render Scale every few frames (a software dynamic-resolution loop) causes repeated history resets: aliasing pops and convergence restarts. Prefer stepping between a few fixed scales rarely, or hardware DRS on platforms that support it (see urp-upscaling).
- Applies to: URP; all GPUs; hardware DRS on Metal, Vulkan (Android), D3D12.
- Unity 6.7: built in (behaviour); no setting.
- Implementation: rate-limit Render Scale changes (for example at most once per second with hysteresis) when a temporal upscaler is active.
- Verify: log `resetHistory` frames; visual pop at each scale change; Frame Debugger STP texture sizes.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/TemporalAA.cs:342-390`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STP.cs:327-342`, `:379-397`; `.../Runtime/STP/STPIUpscaler.cs:150-189`.
- Overlaps: urp-upscaling.md (temporal upscalers skipped with Allow Dynamic Resolution; hardware DRS pairs only with spatial upscalers) partly conflicts: STP code supports hardware DRS (useHwDrs) in the IUpscaler path. Open question whether URP ever passes `DynamicResolutionType.Hardware` to STP.

## Rejected

## Open questions
- Does URP 17.7 ever set `io.dynamicResolution = Hardware` for STP, given URP TAA refuses Allow Dynamic Resolution (TMP-F14)? Needs URR source check or a probe.

## Discovered sources
