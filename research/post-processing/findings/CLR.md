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

- HDRP 17.7 LutBuilder3D.compute, GlobalPostProcessSettings.cs, LUT hash in HDRenderPipeline.PostProcess.cs (retrieved 2026-12-22; HDRP 17.7.0; Unity Companion License; done)
- Unity 6.7 manual: Color Lookup, URP Asset reference (Post-processing, Volumes, HDR Precision), HDR Output in URP: manual/post-processing-and-full-screen-effects/urp/effect-list/color-lookup, manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset, manual/materials-and-shaders/graphics-color/hdr/hdr-in-urp/hdr-output (retrieved 2026-12-22; 6000.7; Unity docs terms; done; Tonemapping and other grading override pages left to UDC, which covers them)
- Catlike Coding, Custom SRP "Color Grading": https://catlikecoding.com/unity/tutorials/custom-srp/color-grading/ (retrieved 2026-12-22; Unity 2019.4 to 2022.3.5f1; licence on the site's licence page, not stated on the page; done)
- Krzysztof Narkowicz, "ACES Filmic Tone Mapping Curve": https://knarkowicz.wordpress.com/2016/01/06/aces-filmic-tone-mapping-curve/ (retrieved 2026-12-22; 2016 post with updates; code CC0 or MIT; done)
- Stephen Hill ACES fit in MJP BakingLab: https://github.com/TheRealMJP/BakingLab/blob/master/BakingLab/ACES.hlsl (retrieved 2026-12-22; master; MIT; done)
- ampas/aces-core: https://github.com/ampas/aces-core (retrieved 2026-12-22; main, ACES 2.x era; Apache-2.0; partial: README only) and ACES output transforms implementer notes https://docs.acescentral.com/system-components/output-transforms/implementer-notes/ (CC BY 4.0; done)
- Google Filament `ColorGrading.cpp`: https://github.com/google/filament/blob/main/filament/src/details/ColorGrading.cpp (retrieved 2026-12-22; main; Apache-2.0; partial: page truncated before the per-texel function) and Filament documentation https://google.github.io/filament/main/filament.html (retrieved 2026-12-22; main; Apache-2.0 repository; partial: 5.2.6 read, 8.1 auto exposure not reached, 8.3 is a stub)
- Mikkel Gjøl, "Banding in Games: A Noisy Rant", GDC 2016 deck with hindsight notes: http://loopit.dk/banding_in_games.pdf (retrieved 2026-12-22; PDF, text extracted in scratchpad, read only; licence not stated; done)
- Bruno Opsenica, "Automatic Exposure Using a Luminance Histogram": https://bruop.github.io/exposure/ (retrieved 2026-12-22; 2021; licence not stated; done)
- Microsoft, "Use DirectX with Advanced Color on high/standard dynamic range displays": https://learn.microsoft.com/windows/win32/direct3darticles/high-dynamic-range (retrieved 2026-12-22 via search summary; licence Microsoft docs terms; partial)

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

### CLR-F15: URP's fast sRGB pair crushes darks by up to about 5 display codes on the dithering and user-LUT round trips
- Topics: color, mobile
- Claim: computed from the 17.7 formulas (offline, double precision, 8-bit codes): `FastSRGBToLinear` (cubic) is off by up to 4.97 codes (worst at code 12; relative linear error 80% at code 1); `FastLinearToSRGB` (pow without the linear toe) by up to 2.74 codes near black. On the LDR dithering path (`GetSRGBToLinear(GetLinearToSRGB(x) + noise)`) with the option on, code 2 becomes 0, 10 becomes about 5, 20 about 16; mid and high codes stay within 0.3. The user-LUT lookup uses the same round trip.
- Mechanism: the cubic undershoots in the toe; the fast encode lacks the linear segment.
- Conditions: visible as black crush and lost shadow detail in LDR linear projects with Dithering or a Color Lookup and Fast sRGB on; harmless where neither runs (then only the final encode, at most 2.7 codes in deep blacks). HDR-input dithering always uses the exact pair, and FinalPost has no fast-sRGB keyword, so when FinalPost runs (FXAA, upscaling) its dithering and encode are exact; Bokeh DoF also honours the option. The option is off by default; when on, the build keeps only the fast variants (`ShaderKeywordFilter.SelectOrRemove`). Real half-precision GPU results add their own error (not computed).
- Applies to: URP; all; all.
- Unity 6.7: built in (URP Asset > Post-processing > Fast sRGB/Linear conversions).
- Implementation: leave it off when dithering or a user LUT is active, or accept darker shadows.
- Verify: render a 0-32 code ramp with Dithering on, option on vs off; compare output codes in RenderDoc.
- Evidence: E4 (formulas and call sites); error figures are offline arithmetic (theory, not a GPU measurement).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl:77-165`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl:51-85`, `:141-167`, `:206-222`; `.../Runtime/Passes/PostProcess/UberPostProcessPass.cs:278-279`; `.../Shaders/PostProcessing/FinalPost.shader:4-14`, `:109-117`; `.../Runtime/Data/UniversalRenderPipelineAsset.cs:617-619`; `.../Runtime/Passes/PostProcess/DepthOfFieldBokehProcessPass.cs:161`.
- Overlaps: urp-settings-checklist recommends "Fast sRGB/Linear conversion: On" unconditionally: contradicted for projects that dither or use a user LUT. URS-F25 left the error unquantified; this fills it.

### CLR-F16: Dither right before each quantization, in the space being quantized, with triangular noise of +-1 LSB
- Topics: color, formats
- Claim: Gjøl (INSIDE, GDC 2016, with later hindsight notes): truncation biases 0.5 LSB darker; uniform noise removes bias but its visible strength varies with the signal (noise modulation); triangular noise does not, Gaussian brings nothing over it. GPUs round, so the triangular range is [-1, 1) LSB. Dither in the quantized space (encode to sRGB, add noise, decode for an auto-converting sRGB target), per channel, varying per frame; high-pass (blue) noise is less visible. Near 0 and 1, clamping breaks the symmetry, so blend to 1 LSB uniform noise at the ends. Blending multiplies LSB size, so dither each translucent layer with a different seed.
- Mechanism: triangular PDF makes the error's mean and variance independent of the signal.
- Conditions: needed for every 8-bit store of a smooth signal (backbuffer, RGBA8 intermediates, LDR LUT output); on FP16 intermediates it is wasted. URP matches the core rules (F09) but clamps at 0 without the end blend: pure black gets +1-code sparkle and a bias of about 1/6 LSB (theory).
- Applies to: all pipelines; all; all.
- Unity 6.7: built in for the final output (Camera Dithering); custom for intermediates and transparent layers.
- Implementation: custom RGBA8 passes: add `(n.x + n.y - 1) / 255` from a blue-noise texture after encoding, before output.
- Verify: zoomed gradient on device; output-code histogram.
- Evidence: E2 (talk demonstrations, no timings).
- Sources: Mikkel Gjøl, "Banding in Games: A Noisy Rant", GDC 2016, http://loopit.dk/banding_in_games.pdf (licence not stated); https://computergraphics.stackexchange.com/questions/5904/whats-a-proper-way-toclamp-dither-noise/5952#5952.
- Overlaps: none on dithering theory.

### CLR-F17: Output dithering or film grain cannot remove bands made upstream by low-precision targets
- Topics: color, formats, bandwidth
- Claim: Gjøl: grain added at the end only hides banding if the signal is still high precision (fine at tonemapping time in HDR, useless on an already banded LDR image). URP sources of upstream bands: HDR Precision 32 bit (B10G11R11, no alpha; the manual says 64 bit avoids banding at more bandwidth and slower sampling), the RGBA8 LDR LUT (F03), the B10G11R11 or RGBA8 HDR-LUT fallbacks, and RGBA8 intermediates in custom passes.
- Mechanism (format facts, E1): B10G11R11 floats have 6-bit (R, G) and 5-bit (B) mantissas, about 1.6% and 3.1% relative steps; one 8-bit sRGB code is about 1.7% at code 128 and 1% near white, so R and G roughly match the display step and B is coarser above about code 65; contrast or exposure gain in grading amplifies the steps (theory). Smooth skies can band and shift hue before grading.
- Conditions: 64-bit camera color doubles color-target bandwidth (8 vs 4 B/px, theory): use it where skies and fog gradients band, not by default on mobile. URP's grain and dithering run in UberPost on the float intermediate, the correct place.
- Applies to: URP (HDR Precision), all pipelines in principle; all; all.
- Unity 6.7: built in (URP Asset > Quality > HDR Precision).
- Implementation: fix the band at its source format; dithering stays for the final 8-bit store.
- Verify: Frame Debugger target formats; capture the camera color before UberPost and inspect a gradient.
- Evidence: E1 (manual, format definition); E2 (talk).
- Sources: manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset (Quality > HDR Precision); http://loopit.dk/banding_in_games.pdf.
- Overlaps: urp-settings-checklist "HDR Off, or HDR Precision 32 Bit": agrees for cost, should note the banding trade.

### CLR-F18: Histogram exposure: LDS-atomic binning per tile plus one small reduction group; prefer it over a mip-chain average
- Topics: exposure, compute
- Claim: Opsenica's sample builds a 256-bin log2-luminance histogram (bin 0 for near-black) with 16x16 groups, one thread per pixel, shared-memory atomics, then a global merge; a 256-thread tree reduction gives the weighted average, blended with the previous value for adaptation. A histogram allows outlier rejection and percentiles, which a downsampled geometric mean cannot. HDRP does the same at half resolution with 128 bins and percentile clipping (F08).
- Mechanism: per-group LDS atomics avoid global contention; the result stays on the GPU as a 1x1 texture.
- Conditions: cost scales with sampled pixels: sample at half or quarter resolution, or from an existing low mip (bloom prefilter), since exposure needs no detail. Needs compute; on GLES 3.0 or WebGL 2 fall back to a log-luminance mip reduction. Adaptation makes the latency intentional; reset on camera cuts.
- Applies to: custom SRP, URP custom, HDRP (built in); compute-capable GPUs; D3D11+, Vulkan, Metal.
- Unity 6.7: URP: custom implementation needed (F07); HDRP: built in.
- Implementation: two compute dispatches into a 1x1 RG texture; UberPost or a custom pass reads it as a post-exposure multiplier.
- Verify: GPU markers for both dispatches; exposure value stability over a static scene.
- Evidence: E2 (sample on DX11 via bgfx; no timings stated).
- Sources: Bruno Opsenica, "Automatic Exposure Using a Luminance Histogram", https://bruop.github.io/exposure/ (2021; licence not stated).
- Overlaps: shader topics on groupshared and compute dispatch (origin/shader-gpu-knowledge).

### CLR-F19: Pre-exposing each light keeps shading in half; URP instead widens its light sums to float
- Topics: exposure, mobile
- Claim: Filament multiplies every light's intensity by the camera exposure (directional lights and IBL on the CPU, punctual lights and emissive on the GPU) so all shading can run in fp16 while only intensity and exposure stay float. URP 17.7 `_EXPOSURE` keeps light inputs unexposed and promotes the accumulator to float until the exposure multiply (F07).
- Mechanism: physical light values (sunlight illuminance) overflow fp16 unless scaled before shading.
- Conditions: the Filament way costs nothing per pixel; URP's costs float registers in lit shaders on fast-half GPUs. Only matters for physical light units; with conventional intensities neither is needed.
- Applies to: Filament (pattern); URP (current behaviour); mobile GPUs.
- Unity 6.7: URP behaviour built in; per-light pre-exposure would be a custom pipeline change.
- Implementation: in URP keep Use Exposure off unless light units demand it.
- Verify: compare register counts as in F07.
- Evidence: E1 (Filament documentation 5.2.6); E4 (URP source).
- Sources: https://google.github.io/filament/main/filament.html section 5.2.6 (Apache-2.0 repository); `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/ShaderLibrary/ExposureFunctions.hlsl:24-35`.
- Overlaps: rendering-engine/post-processing (Use Exposure) agrees.

### CLR-F20: HDR swapchains: FP16 scRGB is linear and costs twice the bytes of 10-bit PQ; Unity supports both encodings
- Topics: color, bandwidth, platform
- Claim: Windows composes HDR in FP16 scRGB (Microsoft); a 10-bit PQ backbuffer (R10G10B10A2) is 4 B/px, FP16 scRGB 8 B/px (theory). Unity's OETF handles `HDRENCODING_LINEAR` (scRGB: divide nits by 80, 100 on Metal) and `HDRENCODING_PQ` (fitted PQ), plus gamma 2.2 and sRGB encodings; `PlayerSettings.hdrBitDepth` selects 10 or 16 bit where the platform allows.
- Mechanism: scRGB needs no PQ math per pixel but doubles final-pass write and scan-out traffic; PQ spends a `pow` per channel (F06) to halve it.
- Conditions: bandwidth-bound or high-resolution targets favor 10-bit PQ; FP16 avoids PQ quantization and suits heavy overlay blending. Vendor-specific driver conversions reported in forums are unverified.
- Applies to: URP, HDRP; HDR displays; D3D11/12, Vulkan, Metal.
- Unity 6.7: built in (Player Settings HDR bit depth; HDROutputSettings).
- Implementation: none; choose bit depth per platform and measure.
- Verify: GPU capture of backbuffer format; final pass time 10 vs 16 bit.
- Evidence: E1 (Microsoft docs); E4 (Unity encodings); bandwidth figures theory.
- Sources: https://learn.microsoft.com/windows/win32/direct3darticles/high-dynamic-range; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/HDROutput.hlsl:450-505`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs:449`.
- Overlaps: UDC-F24 (platform list) agrees.

### CLR-F21: Only position-independent, per-pixel color functions fold into a LUT
- Topics: color, uber
- Claim: anything that maps one RGB value to another the same way for every pixel can be baked: white balance, contrast, color filter, channel mixer, split toning, shadows/midtones/highlights, lift/gamma/gain, hue and saturation curves, tonemapping, HDR display mapping, gamut rotation, a static exposure offset. Not foldable: effects depending on position or neighbors (vignette, grain, dithering, bloom, chromatic aberration, distortion), per-frame-varying exposure if the LUT should not rebuild, and anything that must see the scene value beyond the LUT's input range. URP keeps post exposure outside the LUT (one multiply per pixel) and applies the Color Lookup texture as a second LUT (2 more taps) instead of folding it into the internal LUT.
- Mechanism: a 3D LUT is a sampled function of RGB only.
- Conditions: folding the user LUT into the internal builder (sample the user LUT per texel at the right point of the chain) would save 2 taps and an sRGB round trip per pixel (E0 proposal; needs matching input encodings and costs nothing extra while URP rebuilds every frame anyway).
- Applies to: all pipelines; all; all.
- Unity 6.7: built in folding of the parametric overrides; user-LUT folding is custom.
- Implementation: for custom grading, compose all color-only steps in one builder; keep spatial ones in the uber pass.
- Verify: image diff folded vs separate; RenderDoc tap count.
- Evidence: E4 (URP structure); E0 (folding proposal).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl:122-177`; `.../Shaders/PostProcessing/LutBuilderHdr.shader:192-257`.
- Overlaps: authoring/post-processing-grading ("blur or local edits cannot live in a LUT") agrees.

### CLR-F22: 2D strip vs 3D LUT: two taps and a shader lerp vs one trilinear tap; same memory; the choice is about write support
- Topics: color, formats, filtering
- Claim: URP's strip needs 2 bilinear taps plus a float lerp over blue and can be written by any raster pass; HDRP's 3D LUT needs one hardware trilinear tap but a writable 3D texture (compute UAV in HDRP). Both hold N^3 texels: N 16 / 32 / 64 = 4,096 / 32,768 / 262,144 texels, i.e. 32 KiB / 256 KiB / 2 MiB in RGBA16F, half that in RGBA8 or RGB10A2 (theory).
- Mechanism: the strip emulates the third axis in ALU; strip neighbors in blue are N texels apart in x, so the 2 taps touch two separated cache regions.
- Conditions: strip suits GLES and raster-only paths; 3D suits compute pipelines. Hardware filter weights have limited fixed-point precision on many GPUs while the strip's blue lerp is float (open question: not verified per vendor). Size beyond 32 mainly reduces interpolation error for strong grades (F14) at 8x the build work.
- Applies to: URP (strip), HDRP (3D), custom; all; all.
- Unity 6.7: built in; core has both `ApplyLut2D` and `ApplyLut3D`.
- Implementation: custom passes reuse core `ApplyLut2D` / `ApplyLut3D`.
- Verify: RenderDoc tap count and texture cache hit rate where the tool exposes it.
- Evidence: E4 (source); memory figures theory.
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl:547-570`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs:262-268`.
- Overlaps: URS-F05 (strip sampling) agrees; shader topic on texture sampling holds general cache rules.

### CLR-F23: With on-tile post the LUT is baked before the frame, as its own small pass
- Topics: color, mobile, architecture
- Claim: the On Tile Post Processing feature enqueues `ColorGradingLutPass` at Before Rendering Prepasses; the pass's own comment says it cannot run alongside post because on-tile grading needs the LUT in advance. The default renderer uses the same event.
- Mechanism: on-tile uber post reads the LUT as a normal texture while the camera color stays in tile memory (URS-F27).
- Conditions: the LUT pass is a separate render pass with its own load/store of an N^2 x N target (tiny next to the screen); nothing to optimize except N.
- Applies to: URP; tile-based GPUs; Vulkan, Metal.
- Unity 6.7: built in.
- Implementation: none.
- Verify: Render Graph Viewer: LUT pass before the opaque pass, not merged.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ColorGradingLutPass.cs:7-8`; `.../Runtime/RendererFeatures/OnTilePostProcessFeature.cs:68`, `:101-107`; `.../Runtime/UniversalRenderer.cs:451`.
- Overlaps: rendering-engine/post-processing (on-tile post lists color grading) agrees.

### CLR-F24: Volume Update Mode "Via Scripting" saves Volume blending on the CPU but not the per-frame LUT build
- Topics: color, cpu
- Claim: the manual describes Via Scripting as updating Volumes only when a script asks; the LUT pass still reads the (now static) stack and redraws the LUT every frame (F01).
- Mechanism: the two are independent: Volume update is CPU blending; the LUT pass is recorded by the renderer whenever post is on.
- Conditions: combine Via Scripting (CPU) with a small LUT size (GPU); neither removes the other's cost.
- Applies to: URP; all; all.
- Unity 6.7: built in (URP Asset > Volumes > Volume Update Mode; camera override).
- Implementation: call `VolumeManager.instance.Update` only on change when using Via Scripting.
- Verify: Profiler CPU marker for Volume update vs GPU marker `ColorGradingLUT` on a static scene.
- Evidence: E1 (manual) + E4 (LUT pass source).
- Sources: manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset (Volumes); `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ColorGradingLutPass.cs:127-136`, `:308`.
- Overlaps: CPU domain owns Volume update cost; authoring/post-processing-grading (override caching) agrees.

### CLR-F25: ACES in HDR grading silently becomes Neutral on GLES 3.0 Adreno 3xx; LDR grading still runs ACES per pixel
- Topics: color, mobile, platform
- Claim: `ColorGradingLutPass` disables ACES in the HDR LUT when the device is GLES3 with minimum GLES 3.0 and its name starts with "Adreno (TM) 3", enabling the Neutral keyword instead. The LDR path in UberPost has no such check.
- Mechanism: device-name check in the pass constructor; the manual states only that ACES HDR tonemapping is unsupported on Adreno 300 series.
- Conditions: the look differs on those devices (Neutral vs ACES) without a warning; if ACES matters there, test LDR grading or accept Neutral.
- Applies to: URP; Adreno 3xx; OpenGL ES 3.0.
- Unity 6.7: built in.
- Implementation: none; test on device.
- Verify: Frame Debugger keyword on LutBuilderHdr on such a device.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ColorGradingLutPass.cs:62-63`, `:215-218`.
- Overlaps: UDC-F23 (manual statement) agrees; this adds the fallback behaviour.

## Rejected
- Gaussian-PDF dither noise as an improvement over triangular: Gjøl found no benefit; triangular already removes noise modulation.
- "Add film grain at the end of the frame to remove banding": works only if the signal is still high precision when grain is added (F17).
- scRGB "costs a couple of percent more GPU" and NVIDIA "double conversion" with HDR10: forum anecdotes without hardware or method.
- Narkowicz fit as a drop-in for URP's ACES: different look (over-saturated brights) and no gain where tonemapping is in the LUT.

## Open questions
- Measured cost of the URP LUT pass at N = 16, 32, 64 on a low-end Mali or Adreno device (F01): a probe candidate.
- Measured UberPost cost of LDR + ACES vs HDR grading (F04) on a mobile GPU.
- Does an overlay camera with Post Processing on record its own LUT pass inside a stack, or does only the base camera (F01)? Not traced.
- Hardware trilinear filter weight precision per vendor vs the strip's float blue lerp (F22).
- Visibility of URP's fixed 1/255 dither amplitude on 10-bit and PQ output (F09).
- ACES 2.0 support in a later Unity release; Unity 6.7 ships ACES 1.x fits and RRT/ODT only (F13).

## Discovered sources
- Lipshitz, Wannamaker, Vanderkooy, "Quantization and Dither: A Theoretical Survey" (1992), cited by Gjøl: theory behind triangular PDF dither.
- Bart Wronski's dithering posts (cited by Gjøl): blue noise and noise shaping for games.
- ACES Central, ACES 2.0 implementation and optimization threads: https://community.acescentral.com/t/aces-2-0-implementation-optimization-meeting-march-12th-2025/5739 (shader vs LUT accuracy of ACES output transforms).
- OpenColorIO 2.4 release notes: https://opencolorio.readthedocs.io/en/latest/releases/ocio_2_4.html (GPU fixed-function ACES 2.0 output transform).
- Filament ColorGrading API docs and `ColorGrading.h` (quality levels, LUT formats) in https://github.com/google/filament.
