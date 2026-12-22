# PRF: profiling and diagnosing post-processing (Unity 6.7, URP 17.7)

Reading only: no Unity, GPU or capture run. General tool facts (RenderDoc counters, PIX durations, Nsight PPP,
offline compilers, A/B method, recorder warm-up) are in `origin/shader-gpu-knowledge:research/shaders/findings/PRF.md`
(cited below as shader PRF-Fnn) and are not repeated. "URP" = `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal`
(17.7.0), "Core" = `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core` (17.7.0).

## Sources reviewed
- URP 17.7.0 runtime: `Runtime/URPProfilingSamplers.cs`, `Runtime/PostProcess.cs`, `Runtime/Passes/PostProcess/*.cs`, `Runtime/UniversalRenderer.cs`, `Runtime/UniversalRendererRenderGraph.cs`, `Runtime/UniversalRenderPipeline.cs`, `Runtime/Passes/{CopyColorPass,DrawObjectsPass,ColorGradingLutPass}.cs`, `Runtime/TemporalAA.cs`, `Runtime/Overrides/*.cs`, `Runtime/ValidationHandler.cs`, `Runtime/RendererFeatures/OnTilePostProcess{Feature,Pass}.cs`, `Runtime/Debug/UniversalRenderPipelineDebugDisplayStats.cs`, `ShaderLibrary/Debug/DebugViewEnums.cs` (retrieved 2026-12-22; revision URP 17.7.0 sha1 247aa70; licence Unity Companion License; status done for the parts cited)
- Core 17.7.0: `Runtime/Debugging/ProfilingScope.cs`, `Runtime/Debugging/DebugDisplayStats.cs`, `Runtime/Debugging/FrameTiming/FrameTimeBottleneck.cs`, `Runtime/RenderGraph/Compiler/{NativePassCompiler,PassesData}.cs`, `Runtime/RenderGraph/{RenderGraph,RenderGraphBuilders,RenderGraphPass}.cs`, `Runtime/RenderGraph/Debug/RenderGraphDebugParams.cs`, `Runtime/STP/STP.cs`, `Editor/BuildProcessors/CoreBuildData.cs` (retrieved 2026-12-22; revision core 17.7.0 sha1 a871c69; licence Unity Companion License; status done for the parts cited)
- Arm libGPUCounters Mali-G1 counter reference: https://arm-software.github.io/libGPUCounters/mali_g1_counter_reference.html (retrieved 2026-12-22; revision not shown; licence not shown on page (repository MIT, not checked); status partial: first 100k characters)
- Arm Learning Path, Frame Advisor render graph: https://learn.arm.com/learning-paths/mobile-graphics-and-gaming/analyze_a_frame_with_frame_advisor/analyze_render_graph/ (retrieved 2026-12-22; revision not stated; licence not stated; done)
- Android AGI memory efficiency and render passes, Android Performance Analyzer frame times: https://developer.android.com/agi/sys-trace/memory-efficiency , https://developer.android.com/agi/frame-trace/renderpasses , https://developer.android.com/android-performance-analyzer/analyze/frame-times (retrieved 2026-12-22; licence CC BY 4.0 site default, not checked per page; done)
- Apple Xcode docs: analyzing-resource-dependencies, measuring-the-gpus-use-of-memory-bandwidth, analyzing-apple-gpu-performance-using-counter-statistics, reducing-shader-bottlenecks (https://developer.apple.com/documentation/xcode/...; retrieved 2026-12-22; Apple terms of use; done)
- RenderDoc 1.47 docs: https://renderdoc.org/docs/window/texture_viewer.html , https://renderdoc.org/docs/window/resource_inspector.html (retrieved 2026-12-22; licence not stated on page; done)
- PIX timing captures: https://learn.microsoft.com/en-us/windows/win32/direct3dtools/pix/articles/timing-captures/pix-timing-captures (retrieved 2026-12-22; updated 2026-02-14; licence not stated; done)
- Nsight Graphics 2026.4 GPU Trace UI reference: https://docs.nvidia.com/nsight-graphics/UserGuide/gpu-trace-ui.html (retrieved 2026-12-22; licence not stated; done)
- RGP 2.7.1 manual index and overview windows: https://gpuopen.com/manuals/rgp_manual/rgp_manual-index/ , https://gpuopen.com/manuals/rgp_manual/overview_windows/ (retrieved 2026-12-22; licence not stated; done)
- Snapdragon Profiler tool page: https://docs.qualcomm.com/bundle/publicresource/80-80022-19/topics/graphics_developer_tools.md (retrieved 2026-12-22; published 2026-05-13; licence not stated; partial: app notes did not render, used search summaries)
- Unity 6000.7 scripting API: ExternalGPUProfiler, AsyncGPUReadback (https://docs.unity.com/en-us/engine/6000.7/script-reference/...; retrieved 2026-12-22; Unity documentation terms; done)
- Arm Mali-G615 counter guide 107775 and Performance Advisor tutorial 102478 (support.arm.com): status not usable (JavaScript-only pages)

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

### PRF-F06: Unexpected Copy Color: find the requester, then remove it or reuse the copy
- Topics: render-graph, bandwidth, measurement
- Claim: URP records `Copy Color` (or `Downsample Color` when Opaque Downsampling is not None) after the skybox when any active `ScriptableRenderPass` declared `ScriptableRenderPassInput.Color` via `ConfigureInput`, or the camera or URP Asset requests the Opaque Texture. Other copies have their own names: `Copy Color Raw History` and `Copy Color History Before Transparents` (only when camera history is requested, e.g. by VFX Graph), `Copy cameraColor for Upscalers` (temporal upscaler reactive mask).
- Mechanism: the main opaque pass's color is then read as a texture, so the native pass breaks (`NextPassReadsTexture`), stores, and transparents reload it. The copy is not culled when no shader samples `_CameraOpaqueTexture`: the transparent `DrawObjectsPass` declares `UseAllGlobalTextures(true)`, which keeps every global producer alive.
- Conditions: common requesters: Full Screen Pass Requirements Color or Fetch Color Buffer (UDC-F01), third-party features calling `ConfigureInput(Color)`, Opaque Texture left on for one refraction shader. Fix: turn off Opaque Texture on cameras that do not need it, request the copy once and reuse it, or use framebuffer fetch for per-pixel reads.
- Applies to: URP; all; costliest on tile GPUs.
- Unity 6.7: built in.
- Verify: Render Graph Viewer: `Copy Color` present, pass break reason on the preceding pass; Profiler `CopyColor` GPU ms; Frame Debugger to find which feature's pass follows.
- Evidence: E4
- Sources: URP `Runtime/UniversalRenderer.cs` 758-784, 805, 438-441; `Runtime/UniversalRendererRenderGraph.cs` 1556-1563; `Runtime/Passes/CopyColorPass.cs` 184-200; `Runtime/Passes/DrawObjectsPass.cs` 250-252; `Runtime/PostProcess.cs` 148-152
- Overlaps: render-graph-principles.md (reuse URP's Copy Color) agrees; the no-cull consequence and history copy names are new.

### PRF-F07: Unexpected depth or depth-normals prepass: the five triggers in URP 17.7
- Topics: render-graph, measurement, screen-space
- Claim: `DepthPrepass` or `DrawDepthNormalPrepass` runs when (a) any pass requests normals (always a DepthNormals prepass in Forward: forward passes cannot write normals); (b) depth is requested by a pass scheduled before `AfterRenderingOpaques`, or Copy Depth Mode is Force Prepass; (c) depth is requested but depth cannot be copied (MSAA without resolve support; MSAA depth on GLES3); (d) a Rendering Debugger mode needs it; (e) depth priming is on. Depth requesters include active DoF, Motion Blur, Base-camera TAA, data-driven lens flares, SSAO (normals in Depth Normals source), Full Screen Pass Requirements Depth/Normal.
- Mechanism: `RequirePrepassForTextures` plus `IsDepthPrimingEnabledRenderGraph`; the prepass draws all opaques in `prepassLayerMask` again, doubling opaque vertex work.
- Conditions: in 17.7 Depth Priming Mode Auto on non-mobile platforms primes (and so draws a prepass) for every non-MSAA Forward Base camera, although the API doc says Auto primes only when a prepass is already needed. Default is Disabled. Fix: request depth at or after `AfterRenderingOpaques` so URP copies instead; avoid requesting normals unless needed; check priming mode.
- Applies to: URP Forward and Forward+; all.
- Unity 6.7: built in.
- Verify: Frame Debugger or Viewer shows the prepass; temporarily remove one requester at a time; Display Stats `DepthPrepass`/`DrawDepthNormalPrepass` GPU ms.
- Evidence: E4 (source); the Auto behaviour contradicts the enum's XML doc (flagged)
- Sources: URP `Runtime/UniversalRendererRenderGraph.cs` 893-932, 1865-1876, 1885-1930; `Runtime/UniversalRenderer.cs` 26-36, 786-845, 948-965; `Runtime/UniversalRendererData.cs` 144; `Runtime/UniversalRenderPipeline.cs` 1690-1716
- Overlaps: render-graph-principles.md (Full Screen Pass Requirements add passes) agrees; urp-settings.md not re-read for priming; see Open questions.

### PRF-F08: Excessive intermediate textures: the full list of what forces URP off the backbuffer
- Topics: render-graph, bandwidth, architecture
- Claim: URP renders to an intermediate color texture (and later blits to the backbuffer) when: the Base camera has overlays; Deferred without Tile-Only; post-processing on; any pass needs the color texture; explicit MSAA resolve is needed (always in the Editor); non-default viewport; raw color history requested; Render Scale or upscaling; dynamic resolution scale not 1; HDR; non-2D target dimension; capture actions (`CameraCaptureBridge`, recorders); manual sRGB conversion.
- Mechanism: `RequiresIntermediateColorTexture`; each reason adds at least one full-screen store and the final blit.
- Conditions: on tile GPUs each also forces a store of camera color; on desktop it is one extra full-screen copy plus memory. Editor measurements always include the MSAA-resolve path, so verify on device.
- Applies to: URP; all.
- Unity 6.7: built in.
- Verify: Viewer Resource List: `_CameraTargetAttachment*` and a final `BlitFinalToBackBuffer`; remove reasons one at a time.
- Evidence: E4
- Sources: URP `Runtime/UniversalRenderer.cs` 866-930
- Overlaps: UDC-F16 and urp-tile-vrs-depth-fetch.md list store-forcing features: agree; capture actions, color history and sRGB conversion are new.

### PRF-F09: Render pass merge failures: each Viewer break reason, its post-processing cause and fix
- Topics: render-graph, bandwidth, measurement
- Claim: Core 17.7 `PassBreakReason` values and typical post-processing causes: `NonRasterPass` (next is compute or unsafe, e.g. URP Bloom is an unsafe pass, STP is compute); `TargetSizeMismatch` (size or MSAA samples differ: half-res bloom/DoF, upscaled output); `NextPassReadsTexture` (next samples this pass's output: every texture-sampling post pass); `NextPassTargetsTexture`; `DifferentDepthTextures`; `AttachmentLimitReached` (more than `RenderGraph.kMaxMRTCount` colour attachments); `SubPassLimitReached` (more than 8 subpasses); `FRStateMismatch` (foveation differs); `DifferentShadingRateImages/States`; `MultisampledShaderResolveMustBeLastPass`; `ExtendedFeatureFlagsIncompatible`; `PassMergingDisabled`; `BackbufferInMultipleRenderTargetsNotSupported`; `MixedAllDepthSlicesAndSingleDepthSlice`; `EndOfGraph`; `Merged`.
- Mechanism: the native pass compiler's `CanMerge` tests in order; a sampled texture written earlier in the same native pass breaks it unless its writer was culled.
- Conditions: only per-pixel reads through `SetInputAttachment` can merge; neighbour-reading effects must break. Fix the avoidable ones: match sizes, use raster passes, replace sampling by input attachments, keep foveation and VRS state uniform across the chain.
- Applies to: URP and any Render Graph SRP; all.
- Unity 6.7: built in.
- Verify: Viewer > Pass List > Native Render Pass Info and the break message text.
- Evidence: E4
- Sources: Core `Runtime/RenderGraph/Compiler/PassesData.cs` 600-660, 839-950, 1017-1087; `Runtime/RenderGraph/Compiler/NativePassCompiler.cs` 40, 688
- Overlaps: UDC-F09 names "Pass break reasoning"; render-graph-principles.md ("Failed to merge") agrees; the reason-to-cause map is new.

### PRF-F10: A/B the value of merging on the device: Rendering Debugger > Render Graph > Disable Pass Merging
- Topics: render-graph, measurement, mobile
- Claim: Core's Render Graph debug parameters expose Disable Pass Merging ("temporarily disable pass merging to diagnose issues or analyze performance") and Disable Pass Culling ("assess if a pass is culled"). With merging disabled every pass reports `PassMergingDisabled`.
- Mechanism: the compiler skips `CanMerge` when `disablePassMerging` is set.
- Conditions: use on the target tile GPU with fixed clocks to measure what merging saves (frame GPU time, bandwidth counters); desktop GPUs show little difference. Disable Pass Culling reveals passes that would run if something read their output (e.g. a forgotten feature). Both change the frame: never leave them on while timing the shipping path.
- Applies to: Render Graph SRPs; all.
- Unity 6.7: built in (Rendering Debugger, needs debug UI in the player).
- Verify: Viewer shows `PassMergingDisabled`; compare GPU time and external-bandwidth counters.
- Evidence: E4 (source); the size of the saving per device is unmeasured
- Sources: Core `Runtime/RenderGraph/Debug/RenderGraphDebugParams.cs` 11-29; `Runtime/RenderGraph/Compiler/NativePassCompiler.cs` 110, 688
- Overlaps: none found.

### PRF-F11: Transient textures become memoryless only if created and released inside one merged pass and not global
- Topics: render-graph, bandwidth, mobile, formats
- Claim: when `SystemInfo.supportsMemorylessTextures`, the compiler marks a non-imported texture memoryless if it is first and last used within one native render pass (and used as a fragment attachment when the native pass has one subpass), unless the pass sets it as a global texture. Imported memoryless textures used across native passes fall back to normal store and load where the platform backs memoryless on demand.
- Mechanism: `DetectMemoryLessResources`, `IsGlobalTextureInPass`, `HandleImportedMemorylessLifetimes`.
- Conditions: `SetGlobalTextureAfterPass` on an intermediate costs its memoryless status; a single break in the chain (F09) costs it too. The Viewer's Memoryless column is the check.
- Applies to: Render Graph SRPs; Metal, Vulkan (platforms with memoryless support).
- Unity 6.7: built in.
- Verify: Viewer Resource List Memoryless true; Xcode Dependencies viewer (F20) shows no store on it.
- Evidence: E4
- Sources: Core `Runtime/RenderGraph/Compiler/NativePassCompiler.cs` 50-54, 1262-1290, 1315-1375
- Overlaps: shader topics on memoryless (shader branch) give the hardware side; xr-multiview-tiles.md agrees that only memoryless stays on tile.

### PRF-F12: On-tile rendering silently falling back: two different silent paths
- Topics: mobile, bandwidth, render-graph, measurement
- Claim: (1) The On Tile Post Processing feature switches to texture sampling when Tile-Only Mode is off and names its pass `On Tile Post Processing (sampling fallback) ` (with trailing space) instead of `On Tile Post Processing`; it logs errors and skips itself when renderer Post-processing is on, the shader is unsupported, DrawProcedural is unsupported, or MSAA 8x is used. (2) With Tile-Only Mode on, the On-Tile Validation layer, which forbids `UseTexture` on camera color, depth, G-buffers or copies, exists only under `UNITY_ENABLE_CHECKS` (Editor, Debug or Checked managed code variants); Release and Instrumented players never validate, so an incompatible pass just stores to memory.
- Mechanism: `m_UseTextureReadFallback = !useTileOnlyMode`; `ValidationHandler` methods are `[Conditional("UNITY_ENABLE_CHECKS")]`.
- Conditions: validate in a Checked development player on the device, then profile Release. Check the pass name and load/store each time features change.
- Applies to: URP; tile GPUs; APIs with native render passes.
- Unity 6.7: built in.
- Verify: Frame Debugger or Viewer pass name; Viewer Load/Store view: only the backbuffer stores; F icon on the on-tile pass; external bandwidth counters (F17, F18).
- Evidence: E4
- Sources: URP `Runtime/RendererFeatures/OnTilePostProcessPass.cs` 28-29, 85, 134-171; `Runtime/RendererFeatures/OnTilePostProcessFeature.cs` 25-50, 85-110; `Runtime/ValidationHandler.cs` 9-47; Core `Editor/BuildProcessors/CoreBuildData.cs` 37-51
- Overlaps: UDC-F07/F08 and urp-tile-vrs-depth-fetch.md agree on the fallback and validation; the exact fallback pass name, the error cases and the managed-code-variant gate are new.

### PRF-F13: Expensive camera stacking: count post runs, LUT passes and stack copies per frame
- Topics: architecture, measurement, bandwidth
- Claim: in URP 17.7 every camera whose Post Processing is ticked runs its own post chain (`applyPostProcessing = cameraData.postProcessEnabled && renderer.postProcessEnabled`), including the LUT pass, the uber pass and Bloom; inside a stack, non-final cameras write post output into persistent A/B camera attachments that are cleared on first use. Any custom pass at `AfterRenderingPostProcessing`, FXAA, a spatial upscaler, TAA sharpening (CAS > 0) or capture actions add a separate final pass instead of uber writing the backbuffer.
- Mechanism: `UniversalRendererRenderGraph.cs` decides post per camera; `stackAnyPostProcessingEnabled` only drives shared setup, not deduplication.
- Conditions: symptom: several `UberPostProcess` and `ColorGradingLUT` markers per frame, or `RenderCameraStack` dominating. Fix: Post Processing only on the last camera of the stack (manual's rule, UDC-F19), one camera plus Render Objects where possible, disable idle overlays.
- Applies to: URP; all; cost doubles on tile GPUs (each camera boundary stores).
- Unity 6.7: built in behaviour.
- Verify: Frame Debugger per-camera grouping; Profiler marker counts per frame; Viewer camera dropdown.
- Evidence: E4
- Sources: URP `Runtime/UniversalRendererRenderGraph.cs` 889, 1655-1760; `Runtime/UniversalRenderPipeline.cs` 1283-1343, 1438, 1491-1494; `Runtime/URPProfilingSamplers.cs` 29
- Overlaps: UDC-F19 and cameras-stacking-capture.md agree; that each ticked camera runs its own LUT and uber pass is now confirmed in source.

### PRF-F14: Excessive compute synchronization in Render Graph: where fences come from and how to see them
- Topics: compute, render-graph, measurement
- Claim: Render Graph inserts a graphics fence after a pass whenever a later reader of its output runs on the other queue (async compute vs graphics), and the waiting pass calls `WaitOnAsyncGraphicsFence` at `SynchronisationStageFlags.PixelProcessing`. An async compute pass whose resources needed a clear on the graphics queue also gets a fence first. The Viewer shows sync-from and sync-to pass indices (yellow resource-access bar, UDC-F09). URP 17.7 runtime itself enables async compute on no pass; fences come from custom passes using `EnableAsyncCompute(true)`.
- Mechanism: `NativePassCompiler` sets `insertGraphicsFence` and `waitOnGraphicsFencePassId` per resource reader on the opposite queue.
- Conditions: ping-pong between queues on every post step serializes them and adds waits; group async work so one fence covers several consumers, or keep short post kernels on the graphics queue. Compute passes also break native render passes (`NonRasterPass`, F09). PIX captures run async work serially (shader PRF-F16), so measure overlap in a live timing capture (F23).
- Applies to: Render Graph SRPs; platforms with async compute (D3D12, Vulkan, consoles).
- Unity 6.7: built in (`IComputeRenderGraphBuilder.EnableAsyncCompute`).
- Verify: Viewer sync indices; PIX or RGP queue timeline for gaps.
- Evidence: E4 (source); the cost of a fence per GPU unmeasured
- Sources: Core `Runtime/RenderGraph/Compiler/NativePassCompiler.cs` 1043-1060, 2255-2290, 2343; `Runtime/RenderGraph/Compiler/NativePassCompiler.Debug.cs` 292-293; URP grep: no `EnableAsyncCompute` in `Runtime/`
- Overlaps: UDC-F09 (fence colours) agrees; the trigger rule is new.

### PRF-F15: Temporal ghosting: diagnose with motion vectors before touching TAA settings
- Topics: temporal, antialiasing, measurement
- Claim: URP TAA requires motion vectors (asserts when missing) and exposes Base Blend Factor (history weight, default 0.9; higher means more ghosting), Variance Clamp Scale (default 0.9; lower reduces ghosting, more flicker), Jitter Scale, Mip Bias, CAS. Rendering Debugger > Map Overlays has "Motion Vector (100x, normalized)" and an STP view.
- Mechanism: ghosting appears where history is reused with wrong or missing motion (object without a `MotionVectors` pass, transparent or particle surfaces, UV-scrolling materials) or when the clamp is too wide.
- Conditions: procedure: (1) overlay motion vectors and check the ghosting object has non-zero vectors when it moves; (2) Frame Debugger: is it drawn in `DrawMotionVectors`? Custom shaders need a MotionVectors pass; transparents never write; (3) only then lower Base Blend Factor or Variance Clamp Scale. Camera cuts need a history reset: set `UniversalAdditionalCameraData.resetHistory = true` (also resets persistent motion data). Algorithms: TMP domain.
- Applies to: URP TAA and STP; all.
- Unity 6.7: built in.
- Verify: frame-stepped capture of a moving object; image diff with Variance Clamp Scale A/B.
- Evidence: E4 (defaults, docs in source, overlay names); procedure E0
- Sources: URP `Runtime/TemporalAA.cs` 96-178, 425; `Runtime/UniversalAdditionalCameraData.cs` 890-900; `Runtime/Passes/PostProcess/TemporalAntiAliasingPostProcessPass.cs` 58; `ShaderLibrary/Debug/DebugViewEnums.cs` DebugFullScreenMode; `Runtime/Passes/MotionVectorRenderPass.cs` 14
- Overlaps: TMP findings own the algorithm; urp-upscaling.md not re-read.

### PRF-F16: Rendering Debugger A/B toggles change the frame: use them to locate cost, never for final timings
- Topics: measurement, unity-compat
- Claim: when any Rendering Debugger setting is active, URP can force MSAA to 1, HDR off (and the camera format with it) and post-processing off per camera (Rendering > Post-processing Disabled/Auto/Enabled), and a debug handler pass is injected before post. Map overlays and material or lighting debug modes also disable post-processing.
- Mechanism: `UniversalRenderPipeline.cs` 2750-2768 rewrites camera data; `DebugDisplaySettingsRendering.IsPostProcessingAllowed`.
- Conditions: quick device triage: toggle post off and compare GPU frame time to bound the whole post chain; toggle HDR to see the 64-bit or HDR intermediate cost. Then restore Auto and measure in a Release player.
- Applies to: URP; players with the Debug or Checked managed code variant.
- Unity 6.7: built in.
- Verify: Display Stats GPU frame time before and after.
- Evidence: E4
- Sources: URP `Runtime/UniversalRenderPipeline.cs` 2750-2768; `Runtime/Debug/DebugDisplaySettingsRendering.cs` 191, 705-716; `Runtime/PostProcess.cs` 124-130
- Overlaps: rendering-debug-tools.md (Debug or Checked variant) agrees.

### PRF-F17: Mali bandwidth bottleneck: read external bytes per frame, stall rates and killed tiles
- Topics: mobile, bandwidth, measurement
- Claim: Arm's counter reference (libGPUCounters, e.g. Mali-G1) defines external bus read/write bytes (`MaliExtBusRdBy`, `MaliExtBusWrBy`, from beats times bus width), bandwidth (`MaliExtBusRdBPS`/`WrBPS`), read and write stall rates (stall cycles per L2 slice per active cycle), a read-latency histogram, tiles (`MaliFragTile`, normally 32x32), tiles killed by transaction elimination (`MaliFragTileKill`), overdraw and core utilization. Arm: a small number of stalls is expected; sustained stall rates above 10% suggest more traffic than memory can take; the counters see only the GPU boundary, not system cache or DRAM. AGI's guide starts Mali analysis with "Output External Read/Write bytes" over one frame.
- Mechanism: every post pass that samples full-screen input and stores output adds roughly width x height x bytes per pixel per read and per write (theory, E0); external DRAM access is energy-expensive.
- Conditions: procedure: select one frame in Streamline or the Android system profiler, note external read+write bytes per frame, toggle post (F16) or single effects, and compute the delta per effect; compare with the theoretical full-screen traffic. Write stalls high: smaller or fewer render targets; read stalls high: smaller textures or formats. Killed tiles high on a post output means unchanged content (static UI) is being redrawn.
- Applies to: URP and any engine; Mali/Immortalis; Vulkan and GLES.
- Unity 6.7: external tool.
- Verify: counter delta per toggle at fixed clocks (shader PRF-F25).
- Evidence: E1 (vendor counter reference and Android guide); per-effect traffic E0
- Sources: https://arm-software.github.io/libGPUCounters/mali_g1_counter_reference.html ; https://developer.android.com/agi/sys-trace/memory-efficiency
- Overlaps: mobile-profiling and mobile.md name Streamline only; counter names and the 10% stall rule are new.

### PRF-F18: Adreno and AGI: GMEM load/store slices per render pass expose post-processing stores directly
- Topics: mobile, bandwidth, measurement, render-graph
- Claim: AGI's frame profiler shows each render pass with Binning, Rendering and GMEM load/store segments on Adreno; it calls out a depth/stencil GMEM store that no later pass uses as removable; it advises fewer small passes (blur, luminance, post) because switching passes costs time. The Adreno system profile starts with Read Total and Write Total bytes per second over one frame, Texture Memory Read, and % Texture Fetch Stall / % Stall on System Memory, where above roughly 5% suggests poor locality. Android Performance Analyzer is now the recommended system profiler; its Render Pass Debug Names (Experimental) layer labels passes named through `vkSetDebugUtilsObjectNameEXT`.
- Mechanism: a GMEM store per post pass is the mobile cost of a native pass break (F09).
- Conditions: map AGI passes to Unity's Render Graph native passes by order and resolution; each Unity post pass that samples the camera color appears as its own pass with a GMEM store. Whether Unity names Vulkan render passes is unverified.
- Applies to: Adreno (GMEM view), Mali (counter view); Vulkan, GLES via ANGLE.
- Unity 6.7: external tool; Vulkan player.
- Verify: count passes and GMEM stores before and after on-tile post or merging changes.
- Evidence: E1
- Sources: https://developer.android.com/agi/frame-trace/renderpasses ; https://developer.android.com/agi/sys-trace/memory-efficiency ; https://developer.android.com/android-performance-analyzer/analyze/frame-times
- Overlaps: shader PRF-F19 names AGI only; the GMEM and threshold detail is new.

### PRF-F19: Arm Frame Advisor render graph: unconsumed attachments and passes are removable work
- Topics: mobile, render-graph, measurement
- Claim: Frame Advisor draws the captured frame's render passes left to right with their attachments; it highlights output attachments no later pass reads and pass groups with no consumers, recommends clearing or invalidating unused attachments and removing consumer-less passes; clears and invalidates inside a pass show in the Frame Hierarchy view.
- Mechanism: an attachment stored but never read is pure write bandwidth.
- Conditions: on a Unity frame, a consumer-less pass usually means a feature writing a texture nobody reads (Render Graph would cull it unless culling is disabled or it uses an imported texture), and a stored-but-unread attachment matches a red Store with no reader in the Unity Viewer.
- Applies to: Mali devices; Vulkan and GLES (API list not stated on the page read).
- Unity 6.7: external tool.
- Verify: cross-check with the Unity Viewer Load/Store view.
- Evidence: E1 (Arm learning path)
- Sources: https://learn.arm.com/learning-paths/mobile-graphics-and-gaming/analyze_a_frame_with_frame_advisor/analyze_render_graph/
- Overlaps: none in knowledge/.

### PRF-F20: Xcode: Dependencies viewer for load/store actions, serialized per-pass counters, limiter counters
- Topics: platform, mobile, bandwidth, measurement
- Claim: the Metal debugger's Dependencies viewer shows, per render pass attachment, load and store action icons (for MSAA: store vs multisample resolve), solid data-flow and dashed synchronization edges, unused resources, and an Insights popover with recommendations. Bandwidth counters (GB/s) exist in the Performance timeline and Instruments. Per-pass Performance counters (Apple GPUs only) are collected with passes running without overlap. Limiters include GPU memory read/write, Last level cache, Tile memory read/write, ALU, Texture sampling, Texture filtering, Texture read cache, Texture write, Buffer read/write, Fragment shader input interpolation.
- Mechanism: Apple's guidance: load and store only the attachments a pass needs, set exact `MTLTextureUsage`; texture write limiter high: smaller formats or dimensions, fewer MSAA samples.
- Conditions: serialized counters remove overlap, so pass totals differ from live frame time (shader PRF-F19: per-pass and per-line cost). For a Unity post chain: a Load icon on a full-screen post target that is fully overwritten means a missing `WriteAll`/don't-care; Store on a transient means a merge break.
- Applies to: Metal; Apple GPUs for counters.
- Unity 6.7: external tool (Xcode capture of an iOS or macOS player).
- Verify: Dependencies viewer icons before and after; bandwidth counter delta.
- Evidence: E1
- Sources: https://developer.apple.com/documentation/xcode/analyzing-resource-dependencies ; https://developer.apple.com/documentation/xcode/measuring-the-gpus-use-of-memory-bandwidth ; https://developer.apple.com/documentation/xcode/analyzing-apple-gpu-performance-using-counter-statistics ; https://developer.apple.com/documentation/xcode/reducing-shader-bottlenecks
- Overlaps: shader PRF-F19 (Xcode per-pass and per-line cost) agrees; Dependencies viewer and limiter list are new.

### PRF-F21: Capture exactly the frame you changed: ExternalGPUProfiler.BeginGPUCapture/EndGPUCapture
- Topics: measurement, unity-compat
- Claim: `UnityEngine.Experimental.Rendering.ExternalGPUProfiler` has `BeginGPUCapture`, `EndGPUCapture` and `IsAttached` (true when a development build was launched by an external GPU profiler). Supported: PIX on Windows with D3D12 only; RenderDoc on Windows and Linux with D3D11, D3D12, Vulkan. Works in the Editor (PIX captures the whole Editor, RenderDoc the Game view) and in development players.
- Mechanism: the engine asks the attached tool to start and stop a frame capture.
- Conditions: pair with a scripted post toggle (Volume weight, keyword, quality tier) to capture A and B frames back to back; Xcode and mobile tools are not covered by this API. Development players differ from Release (shader PRF-F01 markers, F12 validation).
- Applies to: all pipelines; listed tools and APIs.
- Unity 6.7: built in (experimental namespace).
- Verify: the capture contains the toggled frame (markers from F01).
- Evidence: E1 (6.7 scripting API)
- Sources: https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/experimental/rendering/externalgpuprofiler
- Overlaps: rendering-profiler-gpu-tools.md covers manual RenderDoc capture only.

### PRF-F22: RenderDoc for post chains: who reads this intermediate, NaN overlay, pixel history
- Topics: measurement, temporal, formats
- Claim: Resource Inspector lists every texture with "Usage in Frame" (EID ranges and usage type) and "Related Resources"; the texture viewer shows name, size, mips, MSAA and format, a "NaN/Inf/-ve display" overlay, "Clear before Pass" to isolate one pass's contribution, Pixel History of a pixel up to the current event, and HDR range control with a histogram. RenderDoc 1.47 docs.
- Mechanism: replay-based inspection of one captured frame.
- Conditions: unexpected copy: open the intermediate, read Usage in Frame to find its readers (often only one feature); NaN sources: overlay on each post input instead of enabling Stop NaNs (UDC-F17); ghosting: Pixel History on a ghost pixel through the TAA history texture. Timings rank events only (shader PRF-F15).
- Applies to: D3D11, D3D12, Vulkan, OpenGL; any pipeline.
- Unity 6.7: external tool; Unity integration in rendering-profiler-gpu-tools.md.
- Verify: same capture before and after the fix.
- Evidence: E1
- Sources: https://renderdoc.org/docs/window/texture_viewer.html ; https://renderdoc.org/docs/window/resource_inspector.html
- Overlaps: shader PRF-F15 (counters) agrees; these views are new.

### PRF-F23: PIX timing captures for queue overlap, residency and VRAM pressure at high resolution
- Topics: measurement, compute, platform
- Claim: PIX timing captures (D3D12) with "GPU timings" show a lane per API queue with GPU Executions, GPU Work and PIX events; "GPU resources" tracks D3D objects, residency, demoted allocations and allocation migrations, which Microsoft calls expensive because they suspend the GPU; SysMon counters add MsUntilRenderComplete and per-engine GPU utilization. GPU captures do not overlap queues, so overlap of async compute is read only in timing captures.
- Mechanism: ETW-based live capture with low overhead.
- Conditions: 4K post cost that jumps beyond the pixel ratio together with demoted allocations or migrations means VRAM overcommit from intermediates (check F29); idle gaps between graphics and compute lanes around a fence (F14) mean serialization.
- Applies to: D3D12 on Windows (and Xbox).
- Unity 6.7: external tool; D3D12 player.
- Verify: Range Details > Residence Operations, Demoted Allocations; queue lanes.
- Evidence: E1 (page updated 2026-02-14)
- Sources: https://learn.microsoft.com/en-us/windows/win32/direct3dtools/pix/articles/timing-captures/pix-timing-captures
- Overlaps: shader PRF-F16 covers PIX GPU captures; timing-capture residency is new.

### PRF-F24: Nsight GPU Trace: wait/signal pairing, barrier overlay, trace compare for post A/B
- Topics: measurement, compute
- Claim: GPU Trace (Nsight Graphics 2026.4; D3D12, Vulkan) has a Queue Synchronization Objects row pairing Wait and Signal, Resource Barriers and Subchannel Switch overlays, per-shader warp occupancy, a Unit Throughput Summary Table, Trace Compare (two frames aligned by matching markers with metric deltas and ratios) and, on Windows with Multi-Pass Metrics, an Analysis view ranking ranges by projected frame gain.
- Mechanism: hardware throughput counters per unit and timestamps.
- Conditions: post A/B: capture before and after, Trace Compare aligned on the URP pass markers (F01); a post pass whose top unit is VRAM or L2 is bandwidth-bound (shader PRF-F21 thresholds), one dominated by barriers or waits is a sync problem (F14).
- Applies to: NVIDIA; D3D12, Vulkan.
- Unity 6.7: external tool.
- Verify: delta of the pass range in Trace Compare.
- Evidence: E1
- Sources: https://docs.nvidia.com/nsight-graphics/UserGuide/gpu-trace-ui.html
- Overlaps: shader PRF-F17/F21 (Nsight units, PPP) agree; sync rows and compare are new.

### PRF-F25: RGP: Barriers pane and Render/depth targets pane audit a post chain on AMD
- Topics: measurement, compute, bandwidth, formats
- Claim: RGP 2.7.1 (D3D12, Vulkan; RX 5000 and newer, Ryzen with Radeon graphics) Barriers pane reports barrier cost as the non-overlapped share of frame time, barriers per draw/dispatch, and per barrier: Duration, Drain time, Stalls, Layout transitions (Depth/Stencil Decompress, HiZ Range Resummarize, DCC Decompress, FMask Decompress, Fast Clear Eliminate, Init Mask RAM), Invalidated and Flushed caches, Barrier type (application or driver), Reason. Render/depth targets lists Name, Format, Width, Height, Draw calls, Compression, Sample count, Duration per target; Most expensive events gives a duration histogram.
- Mechanism: a post pass that samples a target just written needs a barrier; compressed targets may need a decompress when read as textures.
- Conditions: many DCC Decompress or Fast Clear Eliminate transitions between post passes mean each pass's output is read as a texture right away; large Drain time means serialization. The targets pane is the quickest 4K inventory of intermediate formats and sizes.
- Applies to: AMD RDNA; D3D12, Vulkan (not D3D11).
- Unity 6.7: external tool.
- Verify: barrier share before and after merging or reordering passes.
- Evidence: E1
- Sources: https://gpuopen.com/manuals/rgp_manual/rgp_manual-index/ ; https://gpuopen.com/manuals/rgp_manual/overview_windows/
- Overlaps: shader PRF-F18 (RGP availability) agrees; pane detail is new.

### PRF-F26: Snapdragon Profiler: Rendering Stages and GMEM load tracks in Trace mode
- Topics: mobile, bandwidth, measurement
- Claim: Snapdragon Profiler offers Realtime and Trace modes (OpenGL ES, Vulkan, OpenCL) and Snapshot mode (OpenGL ES, Vulkan). Per search summaries of Qualcomm app notes: Trace mode's Rendering Stages metric puts GMEM loads on their own track with their share of render time, shows per-surface rendering mode and tile count, helps confirm Vulkan subpass merging, and the Vulkan Adreno Layer flags subpasses that failed to merge.
- Mechanism: Adreno GMEM binning; each extra stored render target adds per-tile stores.
- Conditions: use as the Adreno counterpart to AGI (F18); details unverified because Qualcomm's pages did not render for fetching.
- Applies to: Adreno; Vulkan, GLES.
- Unity 6.7: external tool.
- Verify: GMEM load share before and after.
- Evidence: E1 for modes (Qualcomm doc, published 2026-05-13); the rest from search summaries only
- Sources: https://docs.qualcomm.com/bundle/publicresource/80-80022-19/topics/graphics_developer_tools.md ; app notes "Avoid GMEM Loads", "Remove Unused Render Targets" (developer.qualcomm.com, now redirecting)
- Overlaps: shader PRF-F12 (Adreno Offline Compiler) only.

### PRF-F27: Post cost growing sharply at 4K: check which passes run at output resolution
- Topics: upscaling, bandwidth, measurement
- Claim: in URP 17.7 the post order is Stop NaN, SMAA, DoF, temporal upscaler or TAA, Motion Blur, Panini, Bloom (plus flares), uber, then final post (FXAA, FSR/spatial upscaler, RCAS). After a temporal upscaler (STP) the camera resolution is updated to the output size, so Motion Blur, Panini, Bloom, Screen Space Lens Flare and uber run at output (4K) resolution even with Render Scale 0.5; with spatial upscaling or none, they run at render resolution and only FinalPost runs at output.
- Mechanism: `PostProcess.RenderPostProcessing` ordering; `UpscalerPostProcessPass` sets the post-upscale resolution.
- Conditions: procedure: record per-marker GPU ms at 1080p and 4K output; a marker scaling about 4x is pixel-bound as expected; one scaling more points to cache or VRAM pressure (F23, F29); one not scaling is fixed-size (LUT pass, bloom mips limited by Max Iterations). Fixes: Bloom Downscale Quarter, fewer full-res effects after STP, spatial upscaler where acceptable (UDC-F15).
- Applies to: URP; desktop and console GPUs mostly.
- Unity 6.7: built in behaviour.
- Verify: Viewer Resource List sizes of `_BloomMipDown0`, `CameraColorUpscaled*`, `_CameraColorAfterPostProcessing`.
- Evidence: E4 (order and resize); scaling interpretation E0
- Sources: URP `Runtime/PostProcess.cs` 133-239, 243-330; `Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs` 105, 246-280
- Overlaps: UDC-F15 (upscaler position decides resolution) agrees.

### PRF-F28: GPU stalls from readbacks and waits in post code
- Topics: measurement, cpu, compute
- Claim: URP 17.7 runtime post-processing performs no CPU readback (no `AsyncGPUReadback`, `GetData` or `ReadPixels` in `Runtime/`); stalls in a post chain come from project code or packages. Unity documents `AsyncGPUReadback` as copying GPU data to the CPU without a GPU or CPU stall but with a few frames of latency; `AsyncGPUReadback.WaitAllRequests` blocks until every request completes. Synchronous reads (`Texture2D.ReadPixels`, `ComputeBuffer.GetData`) flush and wait (community reports; Unity markers for it unverified).
- Mechanism: the CPU waits for all queued GPU work, so the GPU then idles while the CPU records the next frame.
- Conditions: symptom: main or render thread time near a readback call grows with GPU load, GPU idle gaps in PIX or GPU Trace; auto-exposure, histogram or picking features built on readbacks are usual causes. Fix: `AsyncGPUReadback.Request` and consume results 2-3 frames later, or keep the value on the GPU.
- Applies to: all pipelines; check `SystemInfo.supportsAsyncGPUReadback`.
- Unity 6.7: built in API.
- Verify: Timeline view around the call; PIX timing capture queue gaps.
- Evidence: E4 (absence in URP runtime by grep), E1 (AsyncGPUReadback page), community claims E0
- Sources: https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/rendering/asyncgpureadback ; URP and core `Runtime/` grep for AsyncGPUReadback (only core GPU-driven and debug code)
- Overlaps: cpu-vs-gpu-bound.md (wait markers) agrees.

### PRF-F29: Excessive intermediate textures: inventory with the Viewer, and the 10-frame pool lifetime
- Topics: render-graph, bandwidth, formats, measurement
- Claim: Render Graph pools textures by descriptor and frees a pooled texture only after it went unused for more than 10 frames (`kStaleResourceLifetime = 10`), to avoid churn with off-screen cameras rendered in separate calls.
- Mechanism: pooled RTs keyed by descriptor hash; any change of size, format or MSAA creates a new allocation while old ones age out.
- Conditions: resolution changing per frame through Render Scale (not ScalableBufferManager, which aliases memory) or toggling effects can hold several sets of full-screen targets alive for 10 frames: watch VRAM, not only pass count. Inventory per frame: Viewer Resource List (Size, Format, Memoryless), RGP Render/depth targets (F25), RenderDoc texture list (F22). Typical post intermediates: `_CameraTargetAttachment*`, `_BloomMipDown*/Up*`, `CameraColor<Effect>` targets (e.g. `CameraColorMotionBlur`, `CameraColorTemporalAA`), `_CameraColorAfterPostProcessing`.
- Applies to: Render Graph SRPs; all.
- Unity 6.7: built in.
- Verify: Memory Profiler render texture totals while scaling; Viewer per frame.
- Evidence: E4 (pool rule and target names); memory consequence E0
- Sources: Core `Runtime/RenderGraph/RenderGraphResourcePool.cs` 45, 197-225; URP `Runtime/UniversalRenderer.cs` 931-946; URP `Runtime/Passes/PostProcess/*PostProcessPass.cs` `k_TargetName` constants; `UberPostProcessPass.cs` 97
- Overlaps: frame-timing-manager.md (dynamic resolution keeps full-size targets) agrees; the pool lifetime is new.

## Rejected
- "Bloom sub-stage markers (BloomPrefilter, BloomDownsample, BloomUpsample) give per-stage GPU time": rejected, they are `VerbosityAdvanced` and get no `SampleGPU` (F01).
- "Depth Priming Auto only primes when a prepass is already needed" (URP enum XML doc): contradicted by 17.7 `IsDepthPrimingEnabledRenderGraph` on non-mobile platforms (F07); kept as a flagged contradiction, not as a rule.
- Unity marker names for synchronous readback stalls (`Gfx.ReadbackImage` and similar): not confirmed in any 6.7 source read; omitted (F28).
- Per-effect bandwidth figures for Unity post passes: no measured source; only theory (E0) allowed.

## Open questions
- Does the 6.7 manual describe Depth Priming Mode Auto like the enum doc or like the code (F07)? Read the Universal Renderer asset page.
- Does Unity name Vulkan render passes (`vkSetDebugUtilsObjectNameEXT`) so AGI/APA Render Pass Debug Names and Frame Advisor show URP pass names (F18, F19)?
- On which platforms is `SystemInfo.supportsGpuRecorder` true, so that Display Stats GPU columns are populated (Vulkan Android, Metal)? Unity's Display Stats warns only about tile accuracy (F02).
- Can a custom `ProfilingSampler` wrapping the TAA pass recover TAA GPU time, or does the native pass grouping prevent it (F01)?
- Size of the saving from pass merging per device (F10) and per-pass cost of a Render Graph fence (F14): needs device runs.
- Snapdragon Profiler Rendering Stages and Vulkan Adreno Layer details (F26) from Qualcomm's own pages.

## Discovered sources
- NVIDIA blog, GPU Trace advanced mode metrics: https://developer.nvidia.com/blog/optimizing-vk-vkr-and-dx12-dxr-applications-using-nsight-graphics-gpu-trace-advanced-mode-metrics (unit throughput triage with examples)
- Arm "What are render graphs?" learning path: https://learn.arm.com/learning-paths/mobile-graphics-and-gaming/render-graph-optimization/what-are-render-graphs/ (render graph optimization on Mali)
- Qualcomm app notes "Avoid GMEM Loads", "Remove Unused Render Targets", "Downscale Render Targets" (developer.qualcomm.com/software/snapdragon-profiler/app-notes/..., now redirecting to docs.qualcomm.com)
- PIX blog, critical path analysis in timing captures: https://devblogs.microsoft.com/pix/critical-path-analysis-in-timing-captures/ (CPU-GPU wait chains)
- RGP events windows manual (Wavefront occupancy, Event timing): https://gpuopen.com/manuals/rgp_manual/ (not read)

