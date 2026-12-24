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
- AMD FSR 2 manual (GPUOpen, FidelityFX SDK): https://gpuopen.com/manuals/fidelityfx_sdk/fidelityfx_sdk-page_techniques_super-resolution-temporal/ (retrieved 2026-12-22; revision as served; licence SDK MIT, doc text AMD; status done)
- AMD FSR SDK repo docs `Kits/FidelityFX/docs/techniques/super-resolution-upscaler.md` (FSR 3.1.6): https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK (retrieved 2026-12-22; revision 7539ae8, SDK 2.4.0; licence MIT; status partial: placement, reactivity, tunables)
- AMD FidelityFX CAS manual: https://gpuopen.com/manuals/fidelityfx_sdk/fidelityfx_sdk-page_techniques_contrast-adaptive-sharpening/ (retrieved 2026-12-22; licence not stated on page; status done, thin)
- NVIDIA DLSS Programming Guide: https://github.com/NVIDIA/DLSS/blob/9981c6350dc58c0ce21f024fd65e31e851c31689/doc/DLSS_Programming_Guide_Release.pdf (retrieved 2026-12-22; revision dated 31 March 2026, commit 9981c63; licence NVIDIA proprietary, read only; status partial: sec. 2.2, 3.1, 3.5-3.7, 3.13, 3.15; execution-time table not extractable from the text layer)
- Apple MetalFX documentation: https://developer.apple.com/documentation/metalfx and the MTLFXTemporalScaler, MTLFXTemporalScalerDescriptor, MTLFXSpatialScaler pages (retrieved 2026-12-22; licence Apple, all rights reserved; status done)
- Core 17.7 vendor upscalers: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Upscaling/{DLSSIUpscaler,MetalFXTemporalUpscaler,MetalFXSpatialUpscaler,IUpscalerOptions}.cs`, `Upscaling/FSR/{FSR2,FSR3,FSR4}IUpscaler.cs`; URP `Runtime/PostProcess.cs`, `Runtime/UniversalRendererRenderGraph.cs`, `Runtime/History/*.cs` (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done)
- Jimenez, Echevarria, Sousa, Gutierrez, "SMAA: Enhanced Subpixel Morphological Antialiasing", CGF 31(2) 2012: https://www.iryoku.com/smaa/downloads/SMAA-Enhanced-Subpixel-Morphological-Antialiasing.pdf (retrieved 2026-12-22; licence paper (c) the authors, EG and Blackwell; reference code https://github.com/iryoku/smaa at 71c806a is MIT-style; status done)
- Catlike Coding, Custom SRP "FXAA": https://catlikecoding.com/unity/tutorials/custom-srp/fxaa/ (retrieved 2026-12-22; revision Unity 2022.3.5f1 update; licence code MIT-0, text CC BY-NC-SA 4.0; status done, algorithmic reference)
- Karis, "High Quality Temporal Supersampling", SIGGRAPH 2014 Advances: https://advances.realtimerendering.com/s2014/epic/TemporalAA.pptx (retrieved 2026-12-22; licence (c) Epic Games, read only; status done)
- Pedersen, "Temporal Reprojection Anti-Aliasing in INSIDE", GDC 2016, and source: https://github.com/playdeadgames/temporal (retrieved 2026-12-22; revision 4795aa0; licence MIT; status done)
- Salvi, "An Excursion in Temporal Supersampling", GDC 2016: https://developer.download.nvidia.com/gameworks/events/GDC2016/msalvi_temporal_supersampling.pdf (retrieved 2026-12-22; licence (c) NVIDIA, read only; status done)
- Unity 6.7 manual, STP and motion vectors: https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/change-resolution-scale-urp/stp-upscaler, .../stp-debug-views, https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/motion-vectors and its pages motion-vectors, shader-support, render-pass, troubleshooting (retrieved 2026-12-22; revision 6000.7 online manual; licence Unity documentation terms; status done)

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
- Verify: Frame Debugger MotionVectors draws list; RenderDoc view of `_MotionVectorTexture`.
- Evidence: E4 (source); E2 (survey sec. 6.2).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/MotionVectorRenderPass.cs:14-29`, `:57-92`; `.../Shaders/Lit.shader:528`, `:554`; `.../Shaders/Particles/ParticlesLit.shader` (no MotionVectors pass); survey sec. 6.2.
- Overlaps: gpu-load.md (TAA needs motion vectors, may ghost): agrees.

### TMP-F13: URP builds the upscaler reactive mask from Opaque Texture versus final color: one extra render-size pass plus the opaque copy
- Topics: temporal, upscaling, unity-compat, bandwidth
- Claim: for upscalers that ask for one (STP, FSR 2 and 3, MetalFX Temporal), URP renders "Upscaler Reactive Mask" by comparing the Opaque Texture (before transparents) with the color before post: an R8 texture for color-mask upscalers, or a depth-stencil target with bit 0x1 for STP. Options: scale, threshold, binary value, component max; HDR input is tonemapped first. It is skipped with a warning when Opaque Texture is off or Opaque Downsampling is not None. HDRP instead marks materials with "Exclude from Temporal Upscalers and Anti-aliasing" (stencil bit 1<<1), which its TAA reads.
- Mechanism: pixels changed by transparents are where motion vectors are wrong, so the mask tells the upscaler to trust the current frame there.
- Conditions: costs the Opaque Texture copy (if not already needed), a "Copy cameraColor for Upscalers" full-screen copy at the start of post (a new texture of the camera color format), plus one render-size pass reading two textures; worth it when particles, glass or VFX ghost. The old `StpPostProcessPass` path left the stencil unsupported; it is obsolete since 6000.3.
- Applies to: URP, HDRP; all GPUs; APIs supported by each upscaler.
- Unity 6.7: built in (URP Asset Reactive Mask with Opaque Texture on; HDRP material option).
- Implementation: enable Opaque Texture and set Opaque Downsampling None only on tiers using a temporal upscaler with Reactive Mask.
- Verify: Render Graph Viewer "Upscaler Reactive Mask" pass and its R8 or stencil target; image diff on particles in motion.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:146-152`; `.../Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs:226-262`, `:317-400`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STPIUpscaler.cs:96`, `:160-168`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/StpPostProcessPass.cs:7`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDStencilUsage.cs:27`.
- Overlaps: urp-upscaling.md (Reactive Mask needs Opaque Texture and Opaque Downsampling None): agrees. New: how the mask is built and its cost.

### TMP-F14: Dynamic resolution: URP TAA refuses it; STP keeps history only under hardware DRS; any software Render Scale change resets history
- Topics: temporal, upscaling, unity-compat
- Claim: URP TAA disables itself with a warning when the camera has Allow Dynamic Resolution ("use a constant render scale instead"), MSAA, stacking, post off, or a renderer without motion vectors. STP hashes post-upscale size, texture-array use, hardware-DRS flag and (without hardware DRS) the pre-upscale size; any change reallocates and invalidates history. Under hardware DRS the render-size history is allocated at output size with dynamic scaling, so resolution can change without a reset, and STP receives the prior frame's input size.
- Mechanism: history in render-size pixels cannot be reused after the render size changes without resampling; hardware DRS keeps the allocation fixed and changes the viewport.
- Conditions: changing Render Scale every few frames (a software dynamic-resolution loop) causes repeated history resets: aliasing pops and convergence restarts. Prefer stepping between a few fixed scales rarely, or hardware DRS on platforms that support it (see urp-upscaling).
- Applies to: URP; all GPUs; hardware DRS on Metal, Vulkan (Android), D3D12.
- Unity 6.7: built in (behaviour); no setting. URP skips every temporal upscaler when the camera has Allow Dynamic Resolution (debug-build warning: only the scaled sub-rect would update), so STP's hardware-DRS history path is reachable only outside URP (HDRP).
- Implementation: rate-limit Render Scale changes (for example at most once per second with hysteresis) when a temporal upscaler is active.
- Verify: log `resetHistory` frames; visual pop at each scale change; Frame Debugger STP texture sizes.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/TemporalAA.cs:342-390`; `.../Runtime/FrameData/UniversalCameraData.cs:477-490`; `.../Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs:50-66`, `:107-115`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STP.cs:327-342`, `:379-397`; `.../Runtime/STP/STPIUpscaler.cs:150-189`.
- Overlaps: urp-upscaling.md (temporal upscalers skipped with Allow Dynamic Resolution; hardware DRS pairs only with spatial upscalers): agrees, and the source gives the reason. New: Render Scale changes reset history.

### TMP-F15: FSR 2/3 masks: reactive lowers history weight, transparency-and-composition protects nothing; Unity feeds only the reactive mask
- Topics: upscaling, temporal, unity-compat
- Claim: AMD: the reactive mask (R8, render size, 0 to 1) tells FSR how much to trust current samples; write the blend alpha of alpha-blended objects and clamp to about 0.9 (values near 1 rarely look good). The transparency-and-composition (T&C) mask instead removes pixel locks and the luminance-instability factor (0 keeps the lock, 1 removes it), for reflections and animated textures. Auto-generation compares opaque-only with final color (FSR 2.2 starting values: threshold 0.05, scale 1.0, reactive scale 5.0, max 0.9); AMD recommends masks rendered from material data for best quality. Unity's FSR 2 and FSR 3 IUpscalers pass only the color-derived reactive mask (no T&C mask); URP defaults: pass off, scale 1.0, threshold 0.2 (off), binary value 1.0.
- Mechanism: locks (3x3 luminance test, lifetime counted in jitter-sequence lengths) keep thin features through rectification; reactivity raises the current-frame weight.
- Conditions: missing masks cause ghost trails on particles and VFX; over-reactive masks bring back aliasing and shimmer. Unity's binary value 1.0 (threshold mode) is above AMD's 0.9 guidance: start lower if particles shimmer.
- Applies to: URP; D3D11, D3D12, Vulkan on Windows (FSR 2), D3D12 (FSR 3); any vendor GPU.
- Unity 6.7: built in (Reactive Mask options in the URP Asset; needs Opaque Texture, TMP-F13); T&C mask unavailable.
- Implementation: enable threshold mode with a binary value about 0.9 when particles ghost; validate against AMD guidance on target content.
- Verify: FSR debug view (FSR SDK flag) or image diff on a particle burst during camera motion.
- Evidence: E1 (AMD documentation); E4 (Unity source defaults).
- Sources: https://gpuopen.com/manuals/fidelityfx_sdk/fidelityfx_sdk-page_techniques_super-resolution-temporal/ (reactive, T&C, lock, auto-reactive sections); FidelityFX SDK `Kits/FidelityFX/docs/techniques/super-resolution-upscaler.md` at 7539ae8 (reactivity, tunables); `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Upscaling/IUpscalerOptions.cs:92-112`; `.../Runtime/Upscaling/FSR/FSR2IUpscaler.cs:171`, `:277-303`.
- Overlaps: urp-upscaling.md (Reactive Mask cuts ghosting on transparent and animated surfaces): agrees. New: T&C mask missing, value guidance.

### TMP-F16: Vendor upscaler integration rules: jitter phases 8 x ratio^2, mip bias log2(r/d) - 1, reset on cuts, all opaque, alpha-tested and blended objects need motion vectors
- Topics: upscaling, temporal, unity-compat
- Claim: AMD FSR 2: Halton(2,3) jitter in unit pixels, `ceil(8*n^2)` phases (Quality 1.5x 18, Balanced 1.7x 23, Performance 2x 32, Ultra Performance 3x 72), never a zero vector; mip bias `log2(render/display) - 1` (-1.58, -1.76, -2.0, -2.58); motion vectors at render size, dilated internally from the 3x3 nearest depth, wanted for every opaque, alpha-tested and alpha-blended object including UV-scrolling effects; `reset` on the first frame after a cut (that frame is slightly slower). NVIDIA DLSS guide: Halton, phases `8 * (target/render)^2` with "at least 16 (32 or more preferred)" in the summary; mip bias `NativeBias + log2(render/display) - 1 + epsilon`, softer on high-frequency textures (LED screens) that flicker; motion vectors are the most common artifact cause; conservative raster of motion vectors only can help thin geometry; `InReset` on scene transitions. Unity 6.7 follows both formulas for DLSS, FSR 2, 3 and 4 (round-half-up phase count), but the default IUpscaler and STP use `log2(render/display)` without the -1.
- Mechanism: phases must cover each output pixel about 8 times; the -1 bias samples textures at display density.
- Conditions: at DLAA (ratio 1) Unity's formula gives 8 phases, below the guide summary's 16; impact unmeasured (open question). The bias costs texture bandwidth (TMP-F09).
- Applies to: URP; Windows D3D11, D3D12, Vulkan (DLSS 4, FSR 2), D3D12 (FSR 3, 4).
- Unity 6.7: built in (automatic when the vendor upscaler is active); jitter and bias are not user-tunable except Jitter Scale for TAA, STP and MetalFX.
- Implementation: none; for HDRP or custom SRP integrations copy these formulas.
- Verify: Frame Debugger `_GlobalMipBias` per upscaler; DLSS debug overlay jitter plot.
- Evidence: E1 (AMD and NVIDIA docs); E4 (Unity source).
- Sources: https://gpuopen.com/manuals/fidelityfx_sdk/fidelityfx_sdk-page_techniques_super-resolution-temporal/ (camera jitter, mip bias, motion vectors, camera jump cuts); NVIDIA DLSS Programming Guide (github.com/NVIDIA/DLSS `doc/DLSS_Programming_Guide_Release.pdf` at 9981c63, dated 31 March 2026) sec. 2.2, 3.5, 3.5.1, 3.6, 3.6.4, 3.7.1.1, 3.13; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Upscaling/DLSSIUpscaler.cs:174-181`, `:220-234`; `.../Runtime/Utilities/FSRUtils.cs:244-273`; `.../Runtime/Upscaling/IUpscaler.cs:338-354`.
- Overlaps: urp-upscaling.md (vendor upscalers, platforms): agrees. New: formulas and the STP bias difference.

### TMP-F17: Temporal upscalers replace TAA and belong at the start of post; noise, grain and lens effects go after, at display size
- Topics: upscaling, temporal, architecture, bloom-blur, dof, motion-blur
- Claim: AMD: effects before the upscaler run at render size (SSR, SSAO, denoisers, optionally exposure); after it at display size (film grain, chromatic aberration, vignette, tonemapping, bloom, DoF, motion blur); a separate TAA pass is no longer needed; noise added before the upscaler gets amplified. NVIDIA: evaluate DLSS early in post, before tonemapping. Survey: a temporal upscaler doubles as AA, so effects after it must run at the upscaled size (Unreal Engine 4 TAAU).
- Mechanism: effects after the upscaler see a stable, anti-aliased image but cost display-size pixels; effects before it are cheaper but their aliasing and noise get reconstructed or amplified.
- Conditions: on a 4K output with Render Scale 0.5, bloom, motion blur and uber post stay 4K-cost (UDC-F15). Grain and dithering must follow the upscaler; URP applies them in FinalPost or UberPost after the upscaler (URS-F19).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in (URP order fixed; UDC-F15). Custom passes injected before post are upscaled with the scene.
- Implementation: inject custom noise or grain at `AfterRenderingPostProcessing`; inject custom AO or SSR before post so the upscaler cleans them.
- Verify: Render Graph Viewer texture sizes of passes before and after the upscaler.
- Evidence: E1 (AMD, NVIDIA docs); E2 (survey sec. 7).
- Sources: FidelityFX SDK `super-resolution-upscaler.md` at 7539ae8 (placement table, TAA note); DLSS Programming Guide sec. 3.1; survey sec. 7.
- Overlaps: UDC-F15 (temporal upscalers after DoF, before bloom; spatial at the end): agrees and gives vendor reasons.

### TMP-F18: MetalFX: temporal scaler takes color, depth, motion, jitter, reset and an optional reactive mask; the spatial scaler needs anti-aliased input; both cost initialization time
- Topics: upscaling, temporal, platform, mobile
- Claim: Apple: the temporal scaler inputs are color, depth (with `isDepthReversed`), motion (`motionVectorScaleX/Y`), jitter offset, `preExposure` or an exposure texture (auto exposure optional), `reset` to discard history, and an optional reactive mask texture; descriptors set input content min and max scale for dynamic input size, and the device reports supported min and max temporal scale. Scalers take time to initialize: create them at launch or when display resolution changes, then reuse every frame. The spatial scaler takes only color, with a color processing mode (perceptual, linear or HDR input). Unity: MetalFX Temporal uses the default framework jitter (zero jitter when unsupported), the color reactive mask where the device supports it, and clamps the scale to the device's reported range; MetalFX Spatial uses no jitter.
- Mechanism: the spatial scaler cannot remove aliasing, so its input must already be anti-aliased (FXAA or SMAA before it); the temporal scaler is the AA.
- Conditions: changing output size forces scaler re-creation (a hitch); render-scale values outside the device range are clamped.
- Applies to: URP; Apple GPUs; Metal (macOS 13, iOS 16, tvOS 16 or later; spatial also visionOS per urp-upscaling).
- Unity 6.7: built in (Upscaler Priority entries MetalFX Temporal and MetalFX Spatial).
- Implementation: avoid resolution changes during gameplay on Metal when MetalFX is active.
- Verify: Xcode GPU frame capture shows the MetalFX encode; check effective render scale against the device's supported range.
- Evidence: E1 (Apple developer documentation); E4 (Unity source).
- Sources: https://developer.apple.com/documentation/metalfx, https://developer.apple.com/documentation/metalfx/mtlfxtemporalscaler, https://developer.apple.com/documentation/metalfx/mtlfxtemporalscalerdescriptor, https://developer.apple.com/documentation/metalfx/mtlfxspatialscaler (retrieved 2026-12-22); `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Upscaling/MetalFXTemporalUpscaler.cs:123-158`, `:187-198`, `:208-248`; `.../Runtime/Upscaling/MetalFXSpatialUpscaler.cs:112-132`.
- Overlaps: urp-upscaling.md (MetalFX OS floors): agrees. New: init cost, scale range, spatial needs AA input.

### TMP-F19: FSR 2 cost and memory scale with output size: 0.1 to 5.4 ms and 84 to 448 MB on AMD's tested GPUs
- Topics: upscaling, temporal, bandwidth, measurement
- Claim: AMD's FSR 2 table (DX12, no extra sharpening): 3840x2160 Quality (1.5x) 0.7 ms RX 7900 XTX, 1.2 ms RX 6800 XT, 5.4 ms RX 590; Ultra Performance (3x) 0.5, 0.9, 3.7 ms. 1920x1080 Quality 0.2, 0.3, 1.3 ms. Memory (RX 6700 XT, working set / persistent / aliasable MB): 4K Quality 448 / 354 / 93, 1080p Quality 115 / 90 / 24. History: upscaled color RGBA16F double buffered at display size, lock status RG16F and new-lock mask R8 at display size, luma history RGBA8, previous depth R32, half-res luminance R16F with mips.
- Mechanism: most work runs at display resolution, so a lower render scale saves little FSR time; older GPUs (RX 590) pay several ms at 4K.
- Conditions: on low-end GPUs and mobile-class hardware the upscaler itself can eat the savings of rendering fewer pixels; compare (render-size frame + upscaler) against native with a cheaper AA. AMD figures say nothing about Unity overhead.
- Applies to: any pipeline using FSR 2; AMD GPUs measured; DX12.
- Unity 6.7: built in (FSR 2 IUpscaler, Windows).
- Implementation: none.
- Verify: Profiler GPU module or PIX marker of the FSR pass at each quality mode on the target GPU.
- Evidence: E2 (AMD vendor measurements, GPUs, API, resolutions stated).
- Sources: https://gpuopen.com/manuals/fidelityfx_sdk/fidelityfx_sdk-page_techniques_super-resolution-temporal/ (performance and memory tables, resource list).
- Overlaps: gpu-load.md (resolution is the biggest lever) agrees in spirit; new: upscaler cost floor.

### TMP-F20: Measured 2012 reference: FXAA 0.62 ms, SMAA 1x 1.02 ms, SMAA T2x 1.32 ms, MSAA 4x 2.3 ms overhead at 1080p on a GTX 470
- Topics: antialiasing, measurement
- Claim: SMAA paper Table 1 (1080p, GeForce GTX 470, D3D10-era renderer): FXAA 3.11 0.62 ms (preset 12) and 0.83 ms (preset 39); SMAA 1x 1.02 ms (2 extra full-size targets), T2x 1.32 ms (4 extra targets), S2x 2.04 ms, 4x 2.34 ms (S2x and 4x need 2x multisampled scene, average 1.57 ms extra); Jimenez MLAA 0.98 ms. MSAA overhead over no AA in the same forward scenes: 2x 1.57 ms, 4x 2.3 ms, 8x 4.3 ms; MSAA 8x averaged 5.4 ms (7.7 ms in bandwidth-heavy games) with up to 126 MB (forward) and 316 MB (deferred). Sub-features: local contrast adaptation 0.08 ms, diagonals 0.12 ms, temporal supersampling 0.3 ms.
- Mechanism: post AA costs are fixed per output pixel; MSAA overhead grows with scene complexity and sample count, and deferred multiplies G-buffer memory.
- Conditions: 14-year-old desktop GPU: use only for relative order on similar desktop hardware; tile GPUs change MSAA economics (TMP-F01). Diagonal and corner detection (URP SMAA High) are a small fraction of SMAA cost; the pass count dominates.
- Applies to: any pipeline; desktop D3D10/11-class GPUs as measured.
- Unity 6.7: built in (FXAA, SMAA Low/Medium/High, MSAA); SMAA T2x, S2x and 4x are not shipped in URP.
- Implementation: none.
- Verify: re-measure on target hardware with the Profiler GPU module or RenderDoc timings.
- Evidence: E2 (paper measurements, GPU and resolution stated).
- Sources: Jimenez, Echevarria, Sousa, Gutierrez, "SMAA: Enhanced Subpixel Morphological Antialiasing", Computer Graphics Forum 31(2), Eurographics 2012, https://www.iryoku.com/smaa/downloads/SMAA-Enhanced-Subpixel-Morphological-Antialiasing.pdf, sec. 1, 6 and supplementary Table 1.
- Overlaps: UDC-F18 (SMAA preset cost difference "fairly small"): agrees (sub-features cost 0.01 to 0.12 ms here). URS-F18 (URP SMAA three passes).

### TMP-F21: FXAA wants perceptual luma of the final LDR image; precomputed luma in alpha saves work, green-as-luma is the cheap fallback
- Topics: antialiasing, color, uber
- Claim: FXAA runs after grading and tonemapping on LDR color and detects edges on gamma-space luma (about sqrt of linear luminance). Luma can be written to alpha by the grading pass, so every FXAA tap reads one channel; when alpha must be kept, green is the cheaper, lower-quality proxy. Pixels whose local luma range is below max(fixed threshold, relative threshold x local max) exit early (Catlike defaults 0.0833 and 0.166; URP uses 0.03 and 0.15 per URS-F17). Search presets trade step count for quality (Catlike Low 3 extra steps, High 10 extra steps, last-step guess 8).
- Mechanism: flat regions cost the detection taps only; edge pixels pay a dependent search chain. On HDR linear input, thresholds misfire and highlights alias.
- Conditions: FXAA blurs texture detail and does not fix temporal shimmer; with render scale below 1 it runs at render size before the upscale (URS-F20 ScalingSetup). URP computes luma per tap with a dot product (no luma-in-alpha prepass), so alpha stays free for camera stacking.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in (Camera FXAA, fixed preset); luma-in-alpha requires a custom FXAA.
- Implementation: a custom FXAA in a final pass can write luma to alpha in the grading or uber pass and read `.a` per tap.
- Verify: RenderDoc FinalPost or ScalingSetup instruction count; edge-pixel heat map.
- Evidence: E2 (tutorial, algorithmic reference, Unity 2022.3 custom SRP); E4 for URP behaviour via URS-F17.
- Sources: https://catlikecoding.com/unity/tutorials/custom-srp/fxaa/ (retrieved 2026-12-22; code MIT-0, text CC BY-NC-SA 4.0); SMAA paper Table 1 (FXAA presets 12 and 39).
- Overlaps: URS-F17 agrees (computed luma, preset 12); urp-settings.md (FXAA for mobile) agrees.

### TMP-F22: TAA is a firewall: data used after it must be unjittered, and wide spatial filters before it cause flicker
- Topics: temporal, architecture, dof, bloom-blur
- Claim: Karis (UE4): any non-color value used after TAA (depth, for example) still carries jitter and aliases; a spatial filter before TAA that spreads an aliased signal wider than the 3x3 clamp window flickers, because clamping sees the change as new content (DoF was the example; UE4 ran a TAA-filtered DoF setup at half resolution). Translucency is a poor fit (one history, one velocity); UE4's "Responsive AA" material flag writes stencil so TAA uses minimal feedback on small particles. Side effect: TAA denoises stochastic effects (SSR with 16 ray-march steps, SSAO) for free.
- Mechanism: rectification assumes the neighbourhood represents the pixel; a wide pre-filter of aliased input breaks that assumption every frame.
- Conditions: custom effects inserted before TAA should be low-pass at most 3x3 or be temporally stable themselves; effects that read depth after TAA (fog, outlines) see jittered depth and may shimmer at edges.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: URP fixed order Stop NaN, SMAA, DoF, temporal upscaler or TAA, motion blur, Panini, bloom, uber: DoF runs before TAA, the case Karis warns flickers (URP's Bokeh DoF is half resolution, URS-F12); HDRP has a material exclude-from-TAA flag (TMP-F13); URP has no responsive stencil for TAA (only for STP via the reactive mask).
- Implementation: inject edge or depth-based custom effects after post where possible, or sample depth with a 2x2 min to reduce jitter shimmer.
- Verify: static camera, look for edge shimmer in custom depth effects with TAA on versus off.
- Evidence: E2 (UE4 talk).
- Sources: Karis, "High Quality Temporal Supersampling", SIGGRAPH 2014 Advances in Real-Time Rendering, https://advances.realtimerendering.com/s2014/epic/TemporalAA.pptx, slides 37-41, 48-49 and notes (retrieved 2026-12-22; licence (c) Epic Games, read only); `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:154-189`.
- Overlaps: none in existing knowledge: new.

### TMP-F23: Clamp shape and anti-flicker: average the 3x3 and plus-shaped boxes, clip instead of clamp, and lower the blend factor when history is near the box edge
- Topics: temporal, antialiasing
- Claim: Karis: a plain 3x3 min/max clamp looks like low-resolution nearest filtering and collects colors in box corners; averaging the min/max of the 3x3 with that of the 5-tap plus shape rounds the box, clipping the history-to-mean segment avoids corner clustering, and a YCoCg box fits luma-dominated contrast. Flicker comes from sub-pixel features clamped out in some frames (saw-tooth); UE4 lowers the blend factor when history is near clamping, with no extra storage. Velocity is dilated with the nearest of 5 samples in an X pattern, by 2 pixels because of the wide Blackman-Harris reconstruction filter (weights computed on the CPU since every pixel shares the jitter). UE4 used 8 to 16 samples and called it fast enough for NVIDIA's K1 tablet.
- Mechanism: a few ALU and no extra fetches beyond the 3x3 for shaping and anti-flicker.
- Conditions: anti-flicker that stores variance in alpha caused ghosting and blur in UE4's first attempt; near-clamp damping is cheaper but not complete. URP Very High computes Blackman-Harris-like Gaussian weights on the CPU in the same way (`exp(-0.5/0.22 * d^2)`).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: URP partial (YCoCg, clip at Very High, CPU filter weights; no shaped box or near-clamp damping per URS-F15); HDRP has an Anti-Flicker setting (`taaAntiFlicker`, default 0.5; higher may ghost).
- Implementation: custom TAA: `k = lerp(kMin, kMax, saturate(distToBoxEdge / boxSize))` to damp the history weight change.
- Verify: static camera on thin wires or fences; frame-to-frame luma variance.
- Evidence: E2 (UE4 talk); E4 (URP weights, HDRP setting).
- Sources: Karis 2014 slides 22-25, 30-36, 42-46 and notes; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/TemporalAA.cs:264-296`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/Camera/HDAdditionalCameraData.cs:336-338`.
- Overlaps: URS-F15 agrees on URP's clamp variants.

### TMP-F24: INSIDE (Unity, MIT): luminance-difference feedback 0.88 to 0.97, center-clipped rounded 3x3, 16 Halton samples, motion-blur fallback above 2 px/frame
- Topics: temporal, antialiasing, motion-blur, unity-compat
- Claim: Pedersen (Playdead, shipped in Unity): depth rejection and velocity weighting were too fragile with many transparent layers, so INSIDE relies on neighbourhood clipping toward the AABB center of a rounded 3x3 (cheaper than a true line-box clip); velocity from the closest-depth fragment in 3x3; 16 Halton(2,3) samples with feedback about 0.9; the open-source version lerps feedback between 0.88 and 0.97 by the squared unbiased luminance difference between history and current (anti-flicker). A motion-blur fallback blends the output (not the history) toward motion-blurred input from 2 px to 15 px of motion to hide trails. History is two ping-ponged ARGB32 targets (LDR).
- Mechanism: luminance-difference feedback keeps more history where colors agree (stable) and less where they diverge (responsive); the motion-blur output hides the trail without corrupting history.
- Conditions: 8-bit LDR history suits a post-tonemap TAA; HDR pipelines need the perceptual weighting of TMP-F07 instead. The motion-blur fallback is a cheap alternative to rejection for fast motion when a motion blur look is acceptable.
- Applies to: Built-in pipeline originally (Unity 5); idea portable to URP custom passes.
- Unity 6.7: custom implementation needed; algorithm reference only (Built-in era code).
- Implementation: `k = lerp(0.88, 0.97, w*w)` with `w = 1 - abs(l0-l1)/max(l0, l1, 0.2)`.
- Verify: image diff in a scene with fast character motion; frame variance on static thin geometry.
- Evidence: E3 (shipped in an older Unity version; talk and source).
- Sources: Pedersen, "Temporal Reprojection Anti-Aliasing in INSIDE", GDC 2016, https://github.com/playdeadgames/temporal/blob/4795aa0007d464371abe60b7b28a1cf893a4e349/GDC2016_Temporal_Reprojection_AA_INSIDE.pdf; `Assets/Shaders/TemporalReprojection.shader:305-319` and `Assets/Scripts/TemporalReprojection.cs:44-45`, `:90-92` at the same commit (MIT).
- Overlaps: none: new.

### TMP-F25: Variance clipping details: gamma 1, clamp the variance box to the min/max box, and pre-filter moments for wide windows on noisy input
- Topics: temporal, antialiasing, filtering
- Claim: Salvi: build the box from the first two raw moments (mean ± gamma*sigma), gamma = 1 for good results (larger is more stable but ghosts, smaller loses integration); intersect it with the min/max box so it never grows past it. Flicker that variance clipping produces is a symptom of excessive spatial aliasing: fix the input (pre-filtering, more samples). For pixels mixing velocities, use the longest motion vector in the 3x3 to track the fastest feature. For stochastic input (stochastic alpha at 25 percent), a 3x3 window is too small; a 7x7 window reconstructs the distribution but ghosts more; moments can be pre-filtered with a separate blur pass, like variance shadow maps.
- Mechanism: moments are linear, so they can be blurred or mip-filtered once and read with one fetch per moment.
- Conditions: pre-filtered moments cost one extra pass and two moment textures but make wide windows cheap; useful for temporal denoising of SSAO, SSR or stochastic transparency, not for plain TAA. With MSAA, TAA before resolve is best quality; after resolve it needs the longest motion vector per pixel.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: URP and HDRP built in (variance box intersected with min/max, URS-F15); pre-filtered moments are custom.
- Implementation: custom denoiser: render m1 and m2 at half resolution, blur 5x5, then clip history to `m1 ± g*sqrt(m2 - m1^2)` at full resolution.
- Verify: noise and ghosting comparison on a stochastic effect between 3x3 and pre-filtered windows.
- Evidence: E2 (NVIDIA research talk).
- Sources: Salvi, "An Excursion in Temporal Supersampling", GDC 2016, https://developer.download.nvidia.com/gameworks/events/GDC2016/msalvi_temporal_supersampling.pdf, slides 21-25, 39-53 notes (retrieved 2026-12-22; licence (c) NVIDIA, read only).
- Overlaps: URS-F15 agrees (URP intersects variance and min/max boxes).

### TMP-F26: URP motion-vector cost and correctness rules: camera pass is fixed cost, object draws scale with movers, ForceNoMotion and Shader Graph motion modes draw every frame
- Topics: temporal, motion-blur, cpu, unity-compat
- Claim: Unity manual: the MotionVectors pass runs only when TAA, motion blur or a custom pass requests it, at `BeforeRenderingPostProcessing`. Camera motion is one full-screen pass from depth and the two camera matrices (fixed cost). An object gets a draw when its shader has a MotionVectors pass and it is skinned, or its model matrix changed, or the material enables the pass (Alembic Motion Vectors, Shader Graph Additional Motion Vectors Time-Based or Custom), or it is `ForceNoMotion` (a draw every frame to write zeros). Time-Based and Custom draw every frame even when stationary, unless the renderer is Camera Motion Only. Only opaque and alpha-clipped materials are supported. An object moving with a camera that follows it (a car) needs Per Object Motion, or camera motion vectors make it smear. Vectors are UV offsets; URP's upscaler input declares NDC, previous-to-current, unjittered.
- Mechanism: each object draw re-transforms the mesh with current and previous matrices (and skinning data), so many movers add draw calls and vertex work.
- Conditions: use ForceNoMotion only where needed (it is not free); keep Time-Based motion for actually animated vertices; transparents and particles need a reactive mask instead.
- Applies to: URP; all GPUs; all APIs.
- Unity 6.7: built in (Renderer Motion Vectors property, `RenderParams.motionVectorMode`, Shader Graph Additional Motion Vectors, `ScriptableRenderPassInput.Motion`).
- Implementation: custom passes that need vectors call `ConfigureInput(ScriptableRenderPassInput.Motion)` (or the Render Graph equivalent) instead of rendering their own.
- Verify: Frame Debugger MotionVectors pass draw count; RenderDoc view of `_MotionVectorTexture`; STP Shaped Absolute Input Motion view.
- Evidence: E1 (Unity 6.7 manual); E4 (URP pass queue range and upscaler IO).
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/motion-vectors/motion-vectors, .../motion-vectors/shader-support, .../motion-vectors/render-pass, .../motion-vectors/troubleshooting (retrieved 2026-12-22); `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs:100-102`.
- Overlaps: TMP-F12 (source view) agrees; gpu-load.md (TAA needs motion vectors): agrees. New: cost rules.

### TMP-F27: Sharpening after TAA: URP's TAA "Contrast Adaptive Sharpening" is RCAS in FinalPost and can add a full-screen pass; HDRP offers in-TAA, post and CAS modes
- Topics: temporal, antialiasing, upscaling, uber
- Claim: rectification and resampling soften TAA output; renderers add a sharpening pass (Laplacian, or adaptive sharpening that avoids out-of-gamut colors). URP: TAA Contrast Adaptive Sharpening > 0 runs FSR 1 RCAS (5 loads, cross) in FinalPost; it is skipped when the active upscaler sharpens itself (FSR 2/3 sharpness setting; STP sharpens internally), and it is one of the triggers that make FinalPost run (with FXAA and non-linear upscale filters). HDRP: `taaSharpenMode` LowQuality (inside TAA), PostSharpen (separate pass) or ContrastAdaptiveSharpening (separate CAS pass), plus history sharpening (default 0.35) and Ringing Reduction, which "will incur a small additional cost" when not 0. AMD CAS: low-overhead adaptive sharpening with optional upsampling, expects linear input or a declared color-space conversion (no cost figures published).
- Mechanism: in URP, if FinalPost would not otherwise run, enabling TAA sharpening adds one full-screen read and write at output size.
- Conditions: on bandwidth-bound mobile, prefer no sharpening or fold it into an existing final pass; sharpening amplifies TAA flicker and ringing on high-contrast edges.
- Applies to: URP, HDRP; all GPUs; all APIs.
- Unity 6.7: built in (URP camera TAA Contrast Adaptive Sharpening; HDRP camera TAA Sharpen Mode).
- Implementation: none.
- Verify: Frame Debugger: a FinalPost draw appears when sharpening goes from 0 to above 0 with no FXAA.
- Evidence: E4 (URP and HDRP source); E2 (survey sec. 6.1.2); E1 (AMD CAS page).
- Sources: survey sec. 6.1.2; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:268-280`; `.../Runtime/UniversalRendererRenderGraph.cs:1664-1672`; `.../Runtime/Passes/PostProcess/FinalPostProcessPass.cs:162`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/Camera/HDAdditionalCameraData.cs:284-334`; https://gpuopen.com/manuals/fidelityfx_sdk/fidelityfx_sdk-page_techniques_contrast-adaptive-sharpening/.
- Overlaps: UDC-F18 (CAS overridden by FSR or STP): agrees; URS-F19 (RCAS in FinalPost): agrees. New: the extra pass trigger.

### TMP-F28: STP configures itself per platform; its six debug views are documented, but the 6.7 IUpscaler path passes no debug target
- Topics: upscaling, temporal, measurement, mobile, unity-compat
- Claim: Unity manual: STP uses higher-quality filtering and extra deringing on PCs and consoles, cheaper filtering on mobile, with no per-platform setting; it needs Shader Model 5.0 compute and not OpenGL ES, and enables TAA implicitly. Debug views (Rendering Debugger > Rendering > Map Overlays > STP): Clipped Input Color, Log Input Depth, Reversible Tonemapped Input Color, Shaped Absolute Input Motion (motion vector errors), Motion Reprojection (ghosting and flicker), Sensitivity (green: motion STP cannot predict, red: pixels excluded from TAA). In the 17.7 source, `STPIUpscaler` sets `config.debugView = nullHandle` with a TODO, and the old `StpPostProcessPass` that wired the debug index is obsolete and not constructed.
- Mechanism: the mobile path is `STP_TAA_Q 0` and 16-bit math (URS-F16).
- Conditions: if the views show nothing in a 6.7 player or editor, diagnose with Frame Debugger and a RenderDoc capture of `_MotionVectorTexture` instead.
- Applies to: URP; compute-capable GPUs; not GLES.
- Unity 6.7: built in (STP); debug views possibly non-functional (unverified at runtime).
- Implementation: none.
- Verify: enable an STP debug view in a 6.7 project with STP active and check whether the overlay changes (probe candidate).
- Evidence: E1 (manual); E4 (source shows no debug target).
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/change-resolution-scale-urp/stp-upscaler, https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/change-resolution-scale-urp/stp-debug-views (retrieved 2026-12-22); `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STPIUpscaler.cs:170-172`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/StpPostProcessPass.cs:7-15`; `.../Runtime/StpUtils.cs:134`; `.../Runtime/Debug/DebugDisplaySettingsRendering.cs:240-246`.
- Overlaps: post-processing.md (STP needs SM 5.0, not GLES): agrees.

### TMP-F29: Spatial versus temporal upscaling: spatial needs anti-aliased input and keeps all post at render size; temporal needs motion vectors, jitter and history but is the AA
- Topics: upscaling, temporal, antialiasing, bandwidth
- Claim: spatial upscalers (bilinear, FSR 1 EASU plus RCAS, MetalFX Spatial) have no history, no motion vectors and no jitter; they run at the end of post, so every effect works on render-size pixels; their input must already be anti-aliased (URP runs FXAA in ScalingSetup before EASU) and perceptual. Temporal upscalers (STP, FSR 2 to 4, DLSS, MetalFX Temporal) reconstruct detail from jittered frames and replace TAA, but cost a display-size pass, history memory (TMP-F10, F19), correct motion vectors for every opaque object, a reactive mask for transparents, and push later post effects to display size. In URP, only spatial upscalers coexist with hardware dynamic resolution, MSAA and camera stacking.
- Mechanism: temporal reconstruction gains samples over time; spatial reconstruction only sharpens edges it can see.
- Conditions: pick spatial on low-end mobile or GLES, with MSAA forward rendering, camera stacks, or when motion vectors are unreliable; pick temporal when texture and geometry detail at low render scale matters and the frame can absorb the upscaler's fixed display-size cost.
- Applies to: URP (HDRP similar); all GPUs; temporal ones need compute.
- Unity 6.7: built in (Upscaler Priority list).
- Implementation: choose per quality tier; keep the spatial fallback in the priority list (urp-upscaling).
- Verify: Render Graph Viewer pass list and sizes per upscaler; GPU time at the same output resolution.
- Evidence: E1 (AMD, Apple); E2 (survey sec. 5 and 7); E4 (URP gates, TMP-F14, URS-F20).
- Sources: survey sec. 5, 7; FidelityFX SDK `super-resolution-upscaler.md` at 7539ae8; Apple MetalFX overview; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/FrameData/UniversalCameraData.cs:477-490`; `.../Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs:50-66`.
- Overlaps: urp-upscaling.md and UDC-F15: agree. New: decision conditions in one place.

### TMP-F30: Ghosting and flicker triage in URP: map the symptom to the input before touching TAA settings
- Topics: temporal, antialiasing, measurement
- Claim: from the sources above: ghost trail behind a moving object over detailed background (false negative): enable dilation (Quality Low or above), lower Base Blend Factor or Variance Clamp Scale, or use an upscaler with rejection; smear on a specific object: missing or wrong motion vectors (check MotionVectors pass membership, Per Object Motion for camera-attached objects, Time-Based or Custom motion for vertex animation); trails on particles and glass: reactive mask (temporal upscalers) or HDRP exclude flag, none for URP TAA; flicker on thin static geometry (false positive): raise Variance Clamp Scale, lower Jitter Scale, prefilter specular or geometry, avoid negative mip bias on high-frequency textures; ghost after a cut: `resetHistory`; blur in motion: High or Very High (bicubic history) or sharpening; aliasing pops when resolution changes: stop changing Render Scale often.
- Mechanism: false negatives come from bad motion data or too-wide boxes; false positives from aliasing the 3x3 box cannot represent (survey sec. 6.3).
- Conditions: every knob trades ghosting against flicker; fix inputs (motion vectors, masks, pre-filtered content) first because they cost nothing in the TAA pass.
- Applies to: URP primarily; HDRP equivalents named.
- Unity 6.7: built in knobs as named.
- Implementation: none.
- Verify: STP debug views where available; frame-by-frame capture; RenderDoc capture of `_MotionVectorTexture`.
- Evidence: E2 and E4 (synthesis of TMP-F02 to F14, F22 to F26; no new measurement).
- Sources: as in the findings named.
- Overlaps: gpu-load.md (TAA may ghost): agrees and extends.

### TMP-F31: Custom temporal effects in URP can request camera history through `UniversalCameraData.historyManager` instead of managing their own buffers
- Topics: temporal, render-graph, unity-compat
- Claim: URP exposes `UniversalCameraData.historyManager` (`UniversalCameraHistory`) with `RequestAccess<T>()`, `GetHistoryForRead<T>()` and `GetHistoryForWrite<T>()`; `CameraHistoryItem` subclasses own per-camera RTHandles; built-in `RawColorHistory` (pre-post linear color, MSAA resolved, XR supported) and `RawDepthHistory` are already used by URP's screen space reflections. History follows the camera lifetime and is released when no pass requests it.
- Mechanism: one shared history avoids each feature copying color into its own persistent texture.
- Conditions: requesting RawColorHistory makes URP keep and copy a full-resolution color history every frame: pay it only when a feature reads it; a custom item should double buffer to avoid a copy pass (TMP-F10). Use the TAA frame index and `resetHistory` signals so custom history resets with TAA.
- Applies to: URP; all GPUs; all APIs.
- Unity 6.7: built in (public API); custom item types are custom code.
- Implementation: in a renderer feature, `cameraData.historyManager.RequestAccess<RawColorHistory>()` during setup, read the previous frame texture in the pass.
- Verify: Render Graph Viewer imported history textures; Memory Profiler for the extra full-size targets.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/FrameData/UniversalCameraData.cs:172`; `.../Runtime/History/RawColorHistory.cs:6-14`; `.../Runtime/RendererFeatures/ScreenSpaceReflectionRendererFeature/ScreenSpaceReflectionPass.cs:339-340`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Camera/CameraHistory.cs:10-103`.
- Overlaps: none in existing knowledge: new (URR domain may hold the runtime detail).

## Rejected
- "TAA is always more expensive than SMAA" or the reverse: no source supports a fixed order; UE4 TAA at 1080p (0.14 ms, RTX 2080 Ti) and SMAA 1x (1.02 ms, GTX 470) are on different GPUs and eras (TMP-F01, F20).
- "Spatial upscalers can replace AA": they need anti-aliased input (Apple, URP ScalingSetup; TMP-F18, F29).
- DLSS per-preset execution times from the programming guide: the PDF text layer scrambles the table, so no figure is kept.
- Depth-based disocclusion as a robust fix for ghosting: the survey and INSIDE both report it brittle (misses shading changes, threshold itself ghosts); kept only as one input (TMP-F06, F24).

## Open questions
- STP debug views in 6.7: does the Rendering Debugger STP overlay show anything with the IUpscaler path, given `config.debugView = nullHandle` (TMP-F28)? Probe candidate; possible doc or bug report.
- Unity's default IUpscaler and STP mip bias is `log2(render/display)` while DLSS, FSR 2 to 4 use an extra -1 (TMP-F16): intended STP tuning or an oversight? Image and GPU-time A/B at Render Scale 0.5 would settle it.
- Unity's DLSS jitter gives 8 phases at DLAA (ratio 1), below the DLSS guide summary's "at least 16" (TMP-F16): visible effect unknown.
- Unity's reactive mask binary value default 1.0 versus AMD's recommended maximum of about 0.9 (TMP-F15): does it matter in threshold mode?
- Cost of URP TAA's Copy History pass versus a ping-pong history on tile GPUs (TMP-F10): measurable in the planned GPU probes.
- GPU cost of URP TAA per Quality level, STP, FSR 1 and SMAA on the probe GPU at 1080p and 4K (no Unity 6.7 measurement exists yet; E5 gap).

## Discovered sources
- Yang, Nehab, Sander, Sitthi-amorn, Lawrence, Hoppe, "Amortized Supersampling", SIGGRAPH Asia 2009: https://hhoppe.com/supersample.pdf (resampling blur analysis, adaptive alpha bounds; survey reference YNS09).
- Lottes, "FXAA" whitepaper (NVIDIA, 2009) and FXAA 3.11 header notes: https://developer.download.nvidia.com/assets/gamedev/files/sdk/11/FXAA_WhitePaper.pdf (preset definitions, luma-in-alpha guidance; URS covers the 3.11 code).
- Jimenez, "Filmic SMAA: Sharp Morphological and Temporal Antialiasing", SIGGRAPH 2016 Advances: https://advances.realtimerendering.com/s2016/ (5-tap Catmull-Rom history used by URP, flicker contrast tracking).
- Xu, "Temporal Antialiasing in Uncharted 4", SIGGRAPH 2016 Advances: https://advances.realtimerendering.com/s2016/ (dilated stencil masks for ghost-prone materials).
- Unity HDRP 17.7 manual, TAA and DLSS/FSR pages (HDRP exclude-from-TAA material option, anti-ghosting settings) for a later HDRP pass.
