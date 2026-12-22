# CLR: color grading, tone mapping, exposure, HDR output, dithering

Shader-level LUT facts already recorded by URS (URS-F05 2D strip sampling, URS-F06 HDR vs LDR grading, URS-F07
LUT builder stack, URS-F24 dithering ALU, URS-F25 fast sRGB, URS-F26 half precision) are not repeated here; this
file adds the C# rebuild behaviour, precision analysis, exposure, HDR output, external algorithms and literature.
Package source: Unity Companion License (`com.unity.render-pipelines.*/LICENSE.md`). No code copied.

## Sources reviewed
- URP 17.7 ColorGradingLutPass, UberPostProcessPass, PostProcess, PostProcessUtils, ColorLookup, ExposurePass, ExposureVolume, URPExposureSettings, ForwardLights, ShaderBuildPreprocessor: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/...` (retrieved 2026-12-22; revision URP 17.7.0 sha1 247aa70; licence Unity Companion License; status done)
- URP 17.7 shaders LutBuilderLdr, LutBuilderHdr, UberPost, FinalPost, PostProcessing/Common.hlsl, ShaderLibrary/ExposureFunctions.hlsl: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/...` (retrieved 2026-12-22; URP 17.7.0; Unity Companion License; done)
- Core 17.7 Color.hlsl, ACES.hlsl, HDROutput.hlsl, VolumeParameter.cs: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/...` (retrieved 2026-12-22; core 17.7.0 sha1 a871c69; Unity Companion License; done)
- HDRP 17.7 HistogramExposure.compute, HistogramExposureCommon.hlsl, HDRenderPipeline.PostProcess.cs (exposure): `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/...` (retrieved 2026-12-22; HDRP 17.7.0; Unity Companion License; done)

## Findings

### CLR-F01: URP rebuilds the internal grading LUT every frame for every camera with post-processing, with no dirty check
- Topics: color, cpu, render-graph
- Claim: `ColorGradingLutPass` is recorded whenever `cameraData.postProcessEnabled && renderer.postProcessEnabled`; it creates a transient Render Graph texture (`_InternalColorGradingLut`), sets `AllowPassCulling(false)`, reads all eight grading Volume components, sets about 16 vectors and 8 curve textures, and draws the full `N^2 x N` strip. Nothing caches the LUT between frames or skips it when parameters are unchanged. The only reuse is XR quad views (outer pass bakes, inner pass imports a persistent handle).
- Mechanism: the LUT is cheap enough that Unity rebuilds it rather than hashing the Volume stack; Render Graph transient textures cannot persist across frames anyway.
- Conditions: cost per camera per frame = N^3 fragment invocations of the full grading stack (16: 4,096; 32: 32,768; 64: 262,144; 65: 274,625; theory). Negligible at 1080p+ on desktop, measurable on low-end mobile only at large N. Every extra post-enabled camera (split screen, render-texture cameras, overlay cameras with post on) pays it again. Size 65 gives a 4,225-px-wide strip, above a 4,096 max-texture limit (theory: check `SystemInfo.maxTextureSize`).
- Applies to: URP (Universal and 2D renderer, on-tile feature); all GPUs; all APIs.
- Unity 6.7: built in; no API to freeze or reuse the LUT. Levers: LUT size (URP Asset), Post Processing off on cameras that do not need it.
- Implementation: keep N at 32 or 16; disable post on secondary cameras; a custom renderer would need its own persistent RTHandle plus a hash of the grading parameters to skip rebuilds.
- Verify: Frame Debugger / Render Graph Viewer: "Blit Color LUT" pass present every frame per camera; GPU marker `ColorGradingLUT`.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ColorGradingLutPass.cs:117-249`, `:252-317`; `.../Runtime/UniversalRendererRenderGraph.cs:1092-1096`; `.../Runtime/2D/Rendergraph/Renderer2DRendergraph.cs:1130-1136`; `.../Runtime/Data/UniversalRenderPipelineAsset.cs:611`, `:665-670`, `:1711-1714`.
- Overlaps: audit.md "check when the LUT pass runs": answered (every frame). urp-settings-checklist "LUT size lowest acceptable" agrees; the reason is per-frame N^3 build plus a smaller texture in UberPost.

### CLR-F02: In URP color grading cannot be switched off while post-processing is on
- Topics: color, uber
- Claim: UberPost applies `ApplyColorGrading` unconditionally ("always enabled when post-processing/uber is active"): post-exposure multiply, then LogC + 2 LUT taps (HDR grading) or tonemap + 2 LUT taps (LDR grading). A camera that only wants, say, Vignette still pays the LUT build (F01) and the LUT taps.
- Mechanism: grading has no keyword; only tonemapping and HDR grading select variants.
- Conditions: for an effect that needs no grading, a Full Screen Pass or custom pass with Post Processing off on the camera avoids both the LUT pass and UberPost (but then loses fusion with other built-in effects; URS-F03).
- Applies to: URP; all; all.
- Unity 6.7: built in (no toggle).
- Implementation: none in URP; custom pass if grading is unwanted.
- Verify: Frame Debugger: UberPost samples `_InternalLut` with no grading override in any Volume.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/UberPost.shader:272-275`; `.../Shaders/PostProcessing/Common.hlsl:122-177`.
- Overlaps: rendering-engine/post-processing calls Color Grading "less intensive"; agrees, but it is not optional.

### CLR-F03: LDR grading indexes the LUT with linear color and stores linear values in RGBA8, so darks get few LUT cells and coarse codes
- Topics: color, formats, mobile
- Claim: in LDR mode the builder derives the texel's input color linearly (`GetLutStripValue`) and writes linear output to an `R8G8B8A8_UNorm` target; UberPost samples it with the clamped linear color.
- Mechanism (theory, E0 arithmetic): with N = 32 the first cell spans linear 0 to 1/31 (about sRGB 0 to 0.19, roughly the darkest 50 of 255 display codes), so any non-linear grade there (contrast, gamma, lift, curves) is reduced to one straight segment; and an 8-bit linear code step of 1/255 near linear 0.01 is about 3 sRGB codes. HDR mode avoids both with LogC input and FP16 storage.
- Conditions: neutral or gentle grades look fine; strong shadow grades in LDR mode band or lose shape in darks, worst at N = 16. Raising N helps the cell issue, not the 8-bit storage.
- Applies to: URP; all; all.
- Unity 6.7: built in (Grading Mode LDR).
- Implementation: on capable hardware prefer HDR grading for shadow-heavy looks; in LDR keep shadow adjustments subtle or do them in the user LUT (indexed in sRGB, F05).
- Verify: grade a dark ramp with strong Lift/Gamma in LDR vs HDR mode; image diff and visual banding check.
- Evidence: E4 (code path); E0 (visibility analysis).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/LutBuilderLdr.shader:41-128`; `.../Runtime/Passes/ColorGradingLutPass.cs:60`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl:572-590`.
- Overlaps: urp-settings-checklist "Grading Mode Low Dynamic Range" (performance) does not mention this quality cost; add the caveat.

### CLR-F04: LDR grading with ACES or AgX moves the tonemapper from the LUT into every screen pixel
- Topics: color, uber, mobile
- Claim: HDR grading bakes the tonemapper into the LUT (paid N^3 per frame); LDR grading runs `ApplyTonemap` in UberPost per pixel. URP's ACES path is a fitted RRT+ODT (glow module with sigmoid, red modifier with an `atan2` hue, AP0 to AP1, desaturation, a rational curve, dim-surround gamma, three 3x3 matrices); Neutral is one rational per channel; AgX is two 3x3 matrices, a `pow` toe and a rational shoulder.
- Mechanism: per-pixel ALU vs per-LUT-texel ALU; at 1080p there are about 63x more pixels than 32^3 texels.
- Conditions: on ALU-bound mobile GPUs, LDR + ACES can cost more in UberPost than HDR grading's LogC (3 `log10`) + same 2 taps; LDR + None or Neutral stays cheap. HDR grading needs a float LUT format and HDR on the camera.
- Applies to: URP; all; all.
- Unity 6.7: built in (Grading Mode + Tonemapping Mode).
- Implementation: on low-end LDR projects prefer Neutral or None; if ACES look is required, measure both grading modes.
- Verify: RenderDoc / Mali Offline Compiler instruction count of UberPost with `_TONEMAP_ACES` vs `_HDR_GRADING`.
- Evidence: E4 (source; cost unmeasured).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl:103-116`, `:154-176`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl:608-633`, `:708-786`, `:810-864`; `.../ShaderLibrary/ACES.hlsl:358-367`.
- Overlaps: urp-settings-checklist recommends LDR for performance without this condition; flag. UDC-F23 assumed mode choice does not change uber cost: true only for HDR grading.

### CLR-F05: Color Lookup textures snap between Volumes, must match the URP LUT size exactly, and add 2 taps plus an sRGB round trip
- Topics: color, cpu, uber
- Claim: `ColorLookup.texture` is a `TextureParameter`, which has no interpolation override: during Volume blending it switches to the incoming texture as soon as the weight is above 0, while `contribution` lerps. `IsActive` requires contribution > 0 and a texture whose height equals the URP Asset LUT size, width N^2, non-sRGB; otherwise the override is silently ignored. When active, UberPost encodes to sRGB, takes 2 more LUT taps, lerps by contribution and decodes (in HDR output it also rotates gamut and divides by paper white).
- Mechanism: core `VolumeParameter<T>.Interp` default is "t > 0 ? to : from".
- Conditions: crossfading two LUT Volumes pops at the start of the blend; parametric grading (Color Adjustments etc.) blends smoothly because its floats lerp and the internal LUT is rebuilt each frame (F01).
- Applies to: URP; all; all.
- Unity 6.7: built in.
- Implementation: blend looks with parametric overrides, or fade one LUT's contribution to 0 before swapping the texture.
- Verify: Volume weight scrub in Play mode; Frame Debugger `_UserLut` binding.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Overrides/ColorLookup.cs:104-151`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeParameter.cs:225-229`, `:1513-1560`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl:135-169`.
- Overlaps: authoring/post-processing-grading says "Volumes blend LUTs only if sizes match": partly contradicted. Textures never blend; a size mismatch disables the LUT entirely.

### CLR-F06: URP HDR output bakes range reduction, gamut rotation and paper white into the LUT; per pixel only the OETF remains
- Topics: color, platform
- Claim: with HDR output active the HDR LUT builder (`HDR_COLORSPACE_CONVERSION`) applies the tonemapper's HDR form (ACES RRT + 1000/2000/4000-nit ODT, Neutral via BT.2390 EETF luma range reduction, or AgX retargeted to MaxNits/PaperWhite), rotates to the output gamut and scales by paper white, storing nits (OETF skipped). UberPost or FinalPost then applies the OETF per pixel: PQ through the Uchimura-Suzuki (Gran Turismo Sport) rational fit with one `pow` per channel, or scRGB as a divide by 80 (100 on Metal), plus optional UI composition from an offscreen UI texture.
- Mechanism: expensive display mapping moves to N^3 texels; the remaining per-pixel work is a few ALU per channel.
- Conditions: HDR output needs HDR grading (FP16 LUT; LogC input caps scene values near 58.9, so very bright highlights clip before the display mapping). LUT rebuilds also reflect display metadata changes for free (F01). PQ inverse (used when reading back) uses the exact curve.
- Applies to: URP; HDR displays (D3D11/12, Vulkan, Metal, consoles); all.
- Unity 6.7: built in (Player > HDR output, Tonemapping HDR settings).
- Implementation: custom passes after post must do their own OETF (UDC-F24).
- Verify: Frame Debugger keywords `HDR_COLORSPACE_CONVERSION` on LutBuilderHdr and `HDR_ENCODING` on UberPost/FinalPost.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/LutBuilderHdr.shader:4-12`, `:192-257`; `.../Shaders/PostProcessing/UberPost.shader:17-28`, `:306-333`; `.../Shaders/PostProcessing/FinalPost.shader:12-20`, `:121-136`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/HDROutput.hlsl:440-530`, `:777-858`; `.../Runtime/Passes/ColorGradingLutPass.cs:227-240`.
- Overlaps: UDC-F24 (where custom passes go) agrees; no existing topic on HDR output cost.

### CLR-F07: URP "Use Exposure" is fixed pre-exposure only; its cost is a global keyword that promotes lit-shader light sums to float
- Topics: exposure, color, mobile, unity-compat
- Claim: URP 17.7 adds an Exposure Volume whose only mode is Fixed (EV, clamped ±126). With Graphics > URP > Lighting > Use Exposure on (default), an `ExposurePass` clears a 1x1 `R32G32_SFloat` texture to (2^-EV, 2^EV) and binds `_ExposureMultiplierTexture`; `ForwardLights` sets the global `_EXPOSURE` keyword. Under it Lit, SimpleLit, BakedLit, particles, terrain, SpeedTree, fog and the skybox read the 1x1 texture and accumulate light in `float` instead of `half` (`URP_LIGHT_ACCUM3`). When off, the build strips `_EXPOSURE` variants. There is no automatic or histogram exposure in URP 17.7.
- Mechanism: pre-exposure keeps physical-unit light sums inside FP16 range; float accumulators cost ALU and registers on GPUs with fast half (mobile).
- Conditions: helps only with physical light units or intensities far above 1; for SDR-intensity content it is pure cost (registers, one texture load, a doubled Lit variant set).
- Applies to: URP; mobile and other fast-FP16 GPUs; all APIs.
- Unity 6.7: built in (`URPExposureSettings.UseExposure`, Exposure Volume).
- Implementation: turn Use Exposure off unless light units need it; auto exposure needs a custom pass (F08 pattern).
- Verify: Frame Debugger keyword `_EXPOSURE`; Mali Offline Compiler register count of Lit with and without it; build variant count.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Settings/URPExposureSettings.cs:18-30`; `.../Runtime/Overrides/ExposureVolume.cs:17-45`; `.../Runtime/Passes/ExposurePass.cs:17-69`; `.../Runtime/ForwardLights.cs:618-619`; `.../ShaderLibrary/ExposureFunctions.hlsl:6-35`; `.../Shaders/Lit.shader:165`; `.../Editor/ShaderBuildPreprocessor.cs:385-388`.
- Overlaps: rendering-engine/post-processing ("Use Exposure might reduce performance on lower-end platforms") agrees; this adds the mechanism and the "Fixed only" fact.

### CLR-F08: HDRP auto exposure is compute: average mode downsamples to 1024^2 then reduces; histogram mode bins half-res samples into 128 LDS bins; result applies next frame
- Topics: exposure, compute
- Claim: Automatic (average) dispatches a preparation kernel writing log luminance to a 1024x1024 target (undoing the previous pre-exposure), then reductions 1024 to 32 and 32 to 1 with adaptation. Automatic Histogram samples every second pixel in x and y, bins luminance into 128 groupshared bins with `InterlockedAdd` (weights packed as uint x2048), merges into a global buffer, then one 128-thread group sums (wave intrinsics where available) and thread 0 walks the bins serially to drop the low/high percentiles, adapts and clamps. Both write a 1x1 RG texture (multiplier, EV100) that the next frame uses as pre-exposure; Fixed and Physical Camera skip all of it.
- Mechanism: local LDS histograms avoid global atomic contention; 128 bins keep the final reduction to one group; one frame of latency lets lighting pre-expose without a GPU-to-CPU readback.
- Conditions: cost is a fraction of a full-screen pass (quarter-pixel sampling) plus two tiny dispatches; exposure lags one frame, and on history reset HDRP uses a neutral texture for that frame. Needs compute (not GLES 3.0, WebGL 2).
- Applies to: HDRP; desktop and console compute-capable; D3D11/12, Vulkan, Metal, consoles (`only_renderers` list).
- Unity 6.7: built in (HDRP Exposure override); URP: custom implementation needed.
- Implementation: URP custom: compute histogram at reduced resolution (or from a bloom mip), 1x1 result texture read by UberPost as a post-exposure multiplier, adapt over time in the reduce kernel.
- Verify: HDRP Rendering Debugger exposure views; GPU markers for Dynamic Exposure.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/HistogramExposure.compute:10-62`, `:145-190`; `.../Shaders/HistogramExposureCommon.hlsl:3`, `:34-44`; `.../Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs:1480-1505`, `:1748-1800`.
- Overlaps: shader topics on groupshared and wave intrinsics (origin/shader-gpu-knowledge) hold the general rules; not repeated.

### CLR-F09: URP dithering cycles 32 blue-noise tiles with a random offset, triangular-shaped, at a fixed 1/255 sRGB amplitude, in whichever pass is last
- Topics: color, uber, formats
- Claim: each frame URP picks the next of 32 16x16 blue-noise textures (`blueNoise16LTex`) with a random tiling offset; the shader reshapes the uniform value into a triangular distribution on [-1, 1] and adds noise/255 in sRGB space (gamma color space: directly), then clamps to >= 0. With HDR output it divides by paper white, dithers in exact sRGB and multiplies back, still at 1/255. It runs in UberPost or, when FinalPost exists, there (URS-F19).
- Mechanism: triangular noise of +-1 LSB removes the error-signal correlation that makes quantization bands visible; per-frame variation lets the eye or TAA average it.
- Conditions: tuned for 8-bit UNorm output. On 10-bit swapchains or PQ output the 1/255 amplitude is larger than one output step (visible grain in flat darks, theory); on an FP16 intermediate that is quantized later it adds noise too early (theory). Camera Dithering is a per-camera flag.
- Applies to: URP; all; all.
- Unity 6.7: built in (Camera > Rendering > Dithering).
- Implementation: custom: scale amplitude to the target's LSB (1/1023 for 10-bit).
- Verify: zoom a dark gradient on device; histogram of output codes; RenderDoc `_DITHERING` keyword location.
- Evidence: E4 (source); E0 (10-bit visibility).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:107-122`; `.../Runtime/PostProcessUtils.cs:136-159`, `:215-226`; `.../Runtime/Data/PostProcessData.cs:234-238`; `.../Shaders/PostProcessing/Common.hlsl:206-222`; `.../Shaders/PostProcessing/UberPost.shader:297-304`.
- Overlaps: URS-F24 (ALU cost) agrees; no existing topic on dither amplitude.

### CLR-F10: URP forces the grading mode: HDR off means LDR grading, HDR output means HDR grading
- Topics: color, unity-compat
- Claim: `CreatePostProcessingData` uses the asset's Grading Mode only if the URP Asset supports HDR; otherwise LDR. If the last camera of the stack outputs to an HDR display, grading becomes HDR regardless of the asset setting.
- Mechanism: an LDR camera target cannot carry values above 1 into a LogC LUT; HDR output needs the tonemapper and display mapping baked into the HDR LUT (F06).
- Conditions: a project that sets LDR grading for low-end cost (F03, F04) silently runs HDR grading on HDR-output devices; per-tier URP Assets are where the choice really lives.
- Applies to: URP; all; all.
- Unity 6.7: built in.
- Implementation: set Grading Mode per quality-tier URP Asset; test both paths.
- Verify: Frame Debugger: `_HDR_GRADING` on UberPost with HDR output active.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:2438-2451`.
- Overlaps: urp-settings-checklist (Grading Mode LDR) does not mention the override; add.

### CLR-F11: HDRP caches its 3D grading LUT behind a hash of the grading components; any overridden Curves defeats the cache
- Topics: color, cpu, compute
- Claim: HDRP keeps one persistent 3D LUT (`RTHandles.Alloc` Tex3D, random write, size 16-65, default 32, format R11G11B10 / RGBA16F default / RGBA32F) built by a compute kernel (4x4x4 threads, LogC input). Each frame it hashes the state of Tonemapping, White Balance, Color Adjustments, Channel Mixer, Split Toning, Lift Gamma Gain, Shadows Midtones Highlights, Curves (state only) and frame settings / HDR output; if the hash matches and no Curves property is overridden, the build is skipped. UberPost samples it with one hardware trilinear tap.
- Mechanism: curve textures are not hashed (the comment says hashing them would cost more than the pass), so any overridden curve rebuilds every frame. There is one hash per pipeline, so cameras with different grading invalidate each other (E0 inference from the single `m_LutHash`).
- Conditions: the URP equivalent would need a persistent RTHandle per camera and a parameter hash (F01); worth it only where N^3 is large or the GPU very weak.
- Applies to: HDRP; compute-capable GPUs; D3D11/12, Vulkan, Metal, consoles.
- Unity 6.7: built in (HDRP); URP: custom implementation needed.
- Implementation: in HDRP avoid overriding Color Curves unless needed; keep one grading setup across cameras.
- Verify: HDRP GPU marker `ColorGradingLUTBuilder` absent on static frames.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs:68-69`, `:262-268`, `:431-454`, `:5458-5472`; `.../Runtime/PostProcessing/GlobalPostProcessSettings.cs:11-26`, `:56-97`; `.../Runtime/PostProcessing/Shaders/LutBuilder3D.compute:1-12`, `:323-356`.
- Overlaps: none.

### CLR-F12: Filament bakes its grading LUT on the CPU once per grading object, and uses a 1D LUT when no 3D operation is needed
- Topics: color, mobile, formats
- Claim: Filament's `ColorGrading` generates the LUT on the CPU when the immutable grading object is built (NEON paths, job-parallel only above 32^3). Size 16-64, default 32. Formats: integer quality RGB10_A2 with the output transfer function baked in (values quantized to 1/1023 after encoding), float quality RGBA16F (RGB16F not universally supported). Quality presets: low 16 integer, medium 32 integer, high 32 float, ultra 64 float. With no grading adjustments, no custom LUT and a per-channel tonemapper, it builds a 512-entry R16F 1D LUT instead. Input is LogC-encoded. A source comment reports a 64^3 LUT build on a Pixel 8 dropping from about 112 ms to 40 ms with jobs.
- Mechanism: grading changes rarely, so cost moves to load or change time; storing display-encoded output makes 10-bit integer storage sufficient; a 1D LUT is one small cache-resident fetch per channel.
- Conditions: CPU baking suits static looks; animated grading would re-bake on the CPU each change (tens of ms at 64^3 on mobile per the comment). Display-encoded LUT output is only valid when the LUT is the last color step.
- Applies to: Filament (not Unity); mobile and desktop; GLES, Vulkan, Metal.
- Unity 6.7: unavailable as such; URP rebuilds on the GPU each frame (F01).
- Implementation: custom URP pass could bake a persistent LUT only on change; storing sRGB-encoded output in RGB10A2 or RGBA8 is the cheap-format route (F03).
- Verify: n/a in Unity; image diff integer vs float LUT.
- Evidence: E2 (Filament source and its comment; Pixel 8 figure is a single-device code comment, conditions otherwise unstated).
- Sources: https://github.com/google/filament/blob/main/filament/src/details/ColorGrading.cpp (Apache-2.0).
- Overlaps: none.

### CLR-F13: Fitted ACES curves trade accuracy for ALU; once tonemapping lives in a LUT, the fit's cost no longer matters
- Topics: color
- Claim: Narkowicz's fit is a single per-channel rational with a clamp, pre-exposed (input 1 maps to about 0.8; scale input by 0.6 for the original curve), maximum fit error 0.0138 tuned for shadows, and over-saturates bright values (CC0 or MIT). Hill's fit (BakingLab, MIT) adds an input and an output 3x3 matrix around a per-channel rational RRT+ODT fit. URP's fit starts from Hill's rational and adds the RRT glow module, red modifier (an `atan2` hue), desaturation and dim-surround gamma (F04); `TONEMAPPING_USE_FULL_ACES` and HDRP's ACES Full evaluate the reference RRT and ODT. ACES 2.0 (aces-core, Apache-2.0, a CAM-based output transform) is not in Unity 6.7; ACES guidance prefers porting the core algorithm over baked preset LUTs.
- Mechanism: per-channel curves shift hue and saturation on bright saturated colors; matrices and hue terms reduce that at more ALU.
- Conditions: per-pixel (LDR grading, custom uber shaders, on-tile post without a LUT): the cheapest fit that meets the look. In a LUT: use the most accurate transform, since cost is N^3 per rebuild.
- Applies to: all pipelines; all; all.
- Unity 6.7: built in (ACES approximation in URP; HDRP ACES Approximation / Full); ACES 2.0 custom implementation needed.
- Implementation: custom full-screen shaders that tonemap per pixel can use a Narkowicz-style rational; keep the result clamped to [0,1].
- Verify: image diff against URP ACES on a saturated HDR ramp.
- Evidence: E1 (author statements, docs); E4 (Unity source).
- Sources: https://knarkowicz.wordpress.com/2016/01/06/aces-filmic-tone-mapping-curve/; https://github.com/TheRealMJP/BakingLab/blob/master/BakingLab/ACES.hlsl; https://github.com/ampas/aces-core; https://docs.acescentral.com/system-components/output-transforms/implementer-notes/ (CC BY 4.0); `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl:698-786`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/LutBuilder3D.compute:3-10`.
- Overlaps: none.

### CLR-F14: LogC LUT input pays off only for HDR input with tonemapping; for clamped [0,1] input it wastes about half the cells
- Topics: color, formats
- Claim: Catlike Coding's custom-SRP grading (Unity 2019.4 to 2022.3) uses a strip LUT of 16, 32 or 64, the default HDR render-texture format and bilinear filtering, bakes everything including post exposure, and enables LogC input only when HDR and tonemapping are both on, because LogC spends nearly half its range above 1. It reports that bilinear LUT interpolation shows linear banding in extreme HDR gradients, reduced at 64, separate from 8-bit framebuffer banding, which dithering addresses. The LUT is rebuilt every camera render, as in URP and HDRP; caching was judged complicated by per-camera settings and blending.
- Mechanism: in LogC (El 1000) mid-grey 0.18 sits near code 0.39, so about 60% of the cells cover values above mid-grey up to about 58.9 (arithmetic from the LogC constants, theory).
- Conditions: LDR projects should index linearly or in sRGB (better darks, F03); HDR projects need LogC or a similar log shaper; size 64 only where interpolation banding is visible.
- Applies to: custom SRP, URP, HDRP; all; all.
- Unity 6.7: URP picks the encoding by Grading Mode (built in); custom SRPs choose.
- Implementation: choose the LUT shaper by input range: none for [0,1], sRGB-style for LDR, log for HDR.
- Verify: point-sample the LUT temporarily to expose cell boundaries on an HDR ramp.
- Evidence: E3 (demonstrated in Unity 2022.3 custom SRP; banding observation visual, not measured).
- Sources: https://catlikecoding.com/unity/tutorials/custom-srp/color-grading/ (licence page linked from the site, terms not on the page); `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl:410-455`.
- Overlaps: authoring/post-processing-grading (LUT size 32 or 16) agrees.

## Rejected

## Open questions

## Discovered sources
