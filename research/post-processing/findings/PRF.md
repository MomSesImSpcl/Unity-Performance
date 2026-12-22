# PRF: profiling and diagnosing post-processing (Unity 6.7, URP 17.7)

Reading only: no Unity, GPU or capture run. General tool facts (RenderDoc counters, PIX durations, Nsight PPP,
offline compilers, A/B method, recorder warm-up) are in `origin/shader-gpu-knowledge:research/shaders/findings/PRF.md`
(cited below as shader PRF-Fnn) and are not repeated. "URP" = `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal`
(17.7.0), "Core" = `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core` (17.7.0).

## Sources reviewed
- URP 17.7.0 runtime: `Runtime/URPProfilingSamplers.cs`, `Runtime/PostProcess.cs`, `Runtime/Passes/PostProcess/*.cs`, `Runtime/UniversalRenderer.cs`, `Runtime/UniversalRendererRenderGraph.cs`, `Runtime/UniversalRenderPipeline.cs`, `Runtime/Passes/{CopyColorPass,DrawObjectsPass,ColorGradingLutPass}.cs`, `Runtime/TemporalAA.cs`, `Runtime/Overrides/*.cs`, `Runtime/ValidationHandler.cs`, `Runtime/RendererFeatures/OnTilePostProcess{Feature,Pass}.cs`, `Runtime/Debug/UniversalRenderPipelineDebugDisplayStats.cs`, `ShaderLibrary/Debug/DebugViewEnums.cs` (retrieved 2026-12-22; revision URP 17.7.0 sha1 247aa70; licence Unity Companion License; status done for the parts cited)
- Core 17.7.0: `Runtime/Debugging/ProfilingScope.cs`, `Runtime/Debugging/DebugDisplayStats.cs`, `Runtime/Debugging/FrameTiming/FrameTimeBottleneck.cs`, `Runtime/RenderGraph/Compiler/{NativePassCompiler,PassesData}.cs`, `Runtime/RenderGraph/{RenderGraph,RenderGraphBuilders,RenderGraphPass}.cs`, `Runtime/RenderGraph/Debug/RenderGraphDebugParams.cs`, `Runtime/STP/STP.cs`, `Editor/BuildProcessors/CoreBuildData.cs` (retrieved 2026-12-22; revision core 17.7.0 sha1 a871c69; licence Unity Companion License; status done for the parts cited)

## Findings

### PRF-F01: URP 17.7 post-processing pass names and GPU markers, and which ones carry GPU time
- Topics: measurement, unity-compat
- Claim: Render Graph pass name (Frame Debugger, Render Graph Viewer) / Profiler marker per post step: Stop NaN `StopNaNs`; SMAA `Blit SMAA Edge Detection`/`SMAAEdgeDetection`, `Blit SMAA Blend Weights`/`SMAABlendWeight`, `SMAANeighborhoodBlend`; DoF `GaussianDepthOfField` or `BokehDepthOfField`; TAA `Temporal Anti-aliasing` and `Temporal Anti-aliasing Copy History` (markers `TAA`, `TAACopyHistory`); STP compute `STP Setup`/`StpSetup`, `STP Pre-TAA`/`StpPreTaa`, `STP TAA`/`StpTaa`; `MotionBlur`; `PaniniProjection`; Bloom Gaussian `Bloom`, Kawase `Blit Bloom Mipmaps (Kawase)`, Dual `Blit Bloom Mipmaps (Dual)`; `LensFlareScreenSpace`; data-driven flares `Blit Lens Flare Occlusion` and `LensFlareDataDriven`; `UberPostProcess`; `Setup Final Post Processing` (FXAA or FSR setup when scaling); `Blit FSR Upscaling`; `Upscaler Reactive Mask` and `Copy cameraColor for Upscalers`; LUT `ColorGradingLUT`; final copy `BlitFinalToBackBuffer`.
- Mechanism: samplers created with `MarkerFlags.Default` get `SampleGPU` added; any `Verbosity*` flag suppresses it (`ProfilingScope.cs` 135-137). TAA, TAACopyHistory and all Bloom/DoF sub-stage markers (`BloomPrefilter`, `BloomDownsample`, `BloomUpsample`, `DOFBlurBokeh`, ...) are `VerbosityAdvanced`.
- Conditions: TAA and the Bloom/DoF sub-stages have no Unity GPU timing; time Bloom and DoF as a whole, and TAA only with an external capture or a wrapping custom marker. Named passes without a sampler get a GPU-timed default sampler only with `UNITY_INCLUDE_INSTRUMENTATION` (Debug, Checked, Instrumented code variants; `RenderGraph.cs` 1688-1704).
- Applies to: URP; all GPUs; APIs where `SystemInfo.supportsGpuRecorder`.
- Unity 6.7: built in.
- Verify: Profiler Hierarchy GPU column or Display Stats (F02) for the names above.
- Evidence: E4 (17.7 source: names and flags read directly)
- Sources: URP `Runtime/URPProfilingSamplers.cs` 17-308; `Runtime/Passes/PostProcess/BloomPostProcessPass.cs` 29-35, 285, 339; `SmaaPostProcessPass.cs` 20-21; `LensFlareDataDrivenPostProcessPass.cs` 11; `ScalingSetupPostProcessPass.cs` 18; `Fsr1UpscalePostProcessPass.cs` 18; `UpscalerPostProcessPass.cs` 349; `Runtime/PostProcess.cs` 151; `Runtime/TemporalAA.cs` 445, 513; Core `Runtime/STP/STP.cs` 944-959, 1115-1281; Core `Runtime/Debugging/ProfilingScope.cs` 130-137
- Overlaps: shader PRF-F01 states the Verbosity rule generally; the per-post-pass map and the TAA gap are new. rendering-debug-tools.md (markers need Debug/Checked/Instrumented) agrees.

### PRF-F02: Rendering Debugger Display Stats gives per-URP-pass GPU ms in a player, with a tile-GPU warning and a bottleneck verdict
- Topics: measurement, mobile, unity-compat
- Claim: URP's Display Stats enables recording on every `URPProfilingSamplers` field not marked `[HideInDebugUI]` and lists CPU, inline CPU and GPU time per scope under Detailed Stats > Profiling Scopes, optionally averaged over one second, with "Hide empty scopes". On Android, iOS and tvOS it shows a warning that GPU timings may be inaccurate on tile-based GPUs. The bottleneck histogram calls a frame GPU-bound when GPU time exceeds 80% of full frame time while both CPU threads stay below it; Present Limited when present wait exceeds 0.5 ms and nothing is near the frame time.
- Mechanism: `ProfilingSampler.enableRecording` opens CPU and GPU `ProfilerRecorder`s per sampler.
- Conditions: TAA and sub-stage samplers are hidden (F01). Custom renderer feature passes are not in this list; use the Profiler or own recorders. Needs Debug or Checked managed code variant and debug shaders not stripped (rendering-debug-tools.md).
- Applies to: URP; GPUs and APIs with GPU recorder support.
- Unity 6.7: built in.
- Verify: compare Bloom, UberPostProcess, CopyColor, DepthPrepass, DrawDepthNormalPrepass GPU ms before and after a change on the device.
- Evidence: E4 (source)
- Sources: URP `Runtime/Debug/UniversalRenderPipelineDebugDisplayStats.cs` 10-39; Core `Runtime/Debugging/DebugDisplayStats.cs` 17-25, 81-94, 145-166; Core `Runtime/Debugging/FrameTiming/FrameTimeBottleneck.cs` 91-123
- Overlaps: rendering-debug-tools.md covers enabling Display Stats; per-scope GPU list, the tile warning and the 80% rule are new.

### PRF-F03: Bloom costing several ms: check iterations, resolution, format, filter and HQ first
- Topics: bloom-blur, measurement, bandwidth, formats
- Claim: URP Bloom allocates a down and an up texture per mip in the camera color format, starting at half (Downscale Half) or quarter resolution; mip count = clamp(floor(log2(max(w,h)) - 1), 1, Max Iterations), default Max Iterations 6 (range 2-8). The Gaussian path is one unsafe pass containing all mips; Kawase runs every iteration at the first mip size.
- Mechanism: cost scales with bloom-resolution pixels times taps times bytes per texel. With HDR precision 64-bit the pyramid is RGBA16F (bloom mips inherit `colorFormat` of camera color), twice the bytes of B10G11R11.
- Conditions: procedure: (1) Profiler or Display Stats `Bloom` GPU ms; (2) Render Graph Viewer Resource List: `_BloomMipDown0..n`/`_BloomMipUp0..n` sizes and Format; (3) Volume: High Quality Filtering (`_BLOOM_HQ` keyword, 13-tap prefilter per URS), Filter, Downscale, Max Iterations; (4) A/B: Downscale Quarter, Max Iterations lower, HQ off, Dual on mobile. Kawase at large first-mip sizes does all iterations at that size (URS-F09), so it is not cheaper at 4K.
- Applies to: URP; all GPUs; bandwidth matters most on mobile and integrated GPUs.
- Unity 6.7: built in (Bloom override, URP Asset HDR Precision).
- Verify: `Bloom` GPU ms and Resource List format; image diff for halo shape.
- Evidence: E4 (allocation, mip formula, format inheritance); cost ratios E0 (theory)
- Sources: URP `Runtime/Passes/PostProcess/BloomPostProcessPass.cs` 87-95, 160-200, 455-480; `Runtime/Overrides/Bloom.cs` 220-245
- Overlaps: post-processing.md (Bloom filter choice, HQ off, Quarter) agrees; format inheritance and the mip formula are new; URS-F08/F09 cover taps.

### PRF-F04: An inactive-looking Bloom still runs when Screen Space Lens Flare is active
- Topics: bloom-blur, measurement, uber
- Claim: when Bloom intensity is 0 but Screen Space Lens Flare is active, URP runs the full Bloom pass as a dependency (`bloomRequiredByFlares`), because the flare reads a bloom mip, and composites it at the flare intensity.
- Mechanism: `PostProcess.cs` calls `m_BloomPass.Setup(bloomRequiredByFlares)`; the pass skips only when `!bloom.IsActive() && !m_IsDependency`.
- Conditions: a `Bloom` marker with Bloom "off" in the Volume means a flare override somewhere in the stack. Fix by disabling the flare or accepting the bloom cost; the flare's own cost comes on top (UDC-F21).
- Applies to: URP; all.
- Unity 6.7: built in behaviour.
- Verify: Frame Debugger shows `Bloom` plus `LensFlareScreenSpace` with Bloom intensity 0.
- Evidence: E4
- Sources: URP `Runtime/PostProcess.cs` 177-207; `Runtime/Passes/PostProcess/BloomPostProcessPass.cs` 76
- Overlaps: UDC-F21 says the flare reuses Bloom's buffer; the forced Bloom run is new.

### PRF-F05: "Inactive" effects that still cost: activity is decided by values, and some effects add prepasses
- Topics: measurement, cpu, unity-compat
- Claim: URP effects run when `IsActive()` is true on the blended stack: Bloom, Motion Blur, Chromatic Aberration, Vignette intensity > 0; Panini distance > 0; Tonemapping mode not None; Color Curves always true; DoF whenever mode is not Off (no focus test). Active DoF, active Motion Blur, Base-camera TAA, or any registered data-driven Lens Flare (with URP Asset support on) make post-processing require the depth texture. Motion Blur Camera and Objects mode, and TAA, also require motion vectors.
- Mechanism: `CheckPostProcessForDepth` and `AddRequirementsOfInternalFeatures` add depth/motion requirements; the uber pass and the LUT pass run on every camera with post-processing enabled, whatever the overrides.
- Conditions: a tiny non-zero intensity left in a profile pays full cost; a DoF with focus set so nothing blurs still runs all DoF passes; a single Lens Flare (SRP) component in the scene adds a depth texture. Fix: zero the value or disable the override per quality tier; disable camera Post Processing on cameras that need none.
- Applies to: URP; all.
- Unity 6.7: built in behaviour.
- Verify: Frame Debugger pass list against the Volume values; Rendering Debugger Volume panel for the blended values.
- Evidence: E4
- Sources: URP `Runtime/Overrides/{Bloom,MotionBlur,PaniniProjection,Tonemapping,ColorCurves,DepthOfField}.cs` IsActive lines (Bloom 245, MotionBlur 172, PaniniProjection 114, Tonemapping 261, ColorCurves 168, DepthOfField 221-226); `Runtime/UniversalRenderPipeline.cs` 1690-1716; `Runtime/UniversalRenderer.cs` 786-845; `Runtime/UniversalRendererRenderGraph.cs` 1092-1095
- Overlaps: UDC-F04 (template skips when inactive) agrees; the forced depth via Lens Flare and the DoF activity rule are new.
