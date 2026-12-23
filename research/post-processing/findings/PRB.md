# PRB: post-processing probes (PP1 URP effect costs, PP2 custom techniques, PP3 behaviour and compile checks)

Probe agent postfx-PP, 2026-12-22/23. Brief: `research/post-processing/PROBE_BRIEF.md`. Raw logs and images:
`<scratchpad>/pp/out/`; project `<scratchpad>/pp/proj` (copy of the V45b harness project plus `Assets/PP`,
`Assets/V45/PPRun.cs`, `Assets/V45/PP2Feature.cs`, `Assets/Editor/PPBuild.cs`).

Environment for every figure unless a finding says otherwise (called "the rig" below): NVIDIA GeForce GTX 1080 Ti
(11 GB, driver 576.40), Intel i7-5930K, Windows 10 19045; `SystemInfo.graphicsDeviceVersion` "Direct3D 12 [level
12.1]"; Unity 6000.7.1f1, URP 17.7.0 and core 17.7.0; IL2CPP Development player, Windows x64, Direct3D 12 only,
Linear color space, Forward+; URP Asset: HDR on, HDR precision 32 bit, Grading Mode LDR, LUT 32, MSAA off, 4 sun
cascades 4096, shadow distance 150; scene `V45bHeavy` (3,600 lit objects, 32 point lights, one camera);
`stripUnusedPostProcessingVariants` off. Monitor 1920x1080: a 3840x2160 window request was clamped to 3840x1440,
so 1440p and 4K internal resolutions use a 1920x1080 borderless window (`-popupwindow`) and Render Scale.

## Sources reviewed
- URP 17.7.0 and core 17.7.0 package source: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.universal` and `...core` (retrieved 2026-12-22; revision 17.7.0 as shipped with 6000.7.1f1; licence Unity Companion License; status partial: the files named in the findings)

## Findings

### PRB-F01: C1 confirmed: the URP post-processing template feature throws NullReferenceException on pipeline dispose when its material is empty
- Topics: unity-compat, cpu
- Claim: a renderer feature generated from URP's `NewPostProcessRendererFeature.cs.txt` (Create > Rendering > URP Post-processing Effect) whose `m_Material` is null at runtime throws on dispose. Player.log at quit: `NullReferenceException` at `PPTemplateFeature.Dispose(Boolean)` <- `ScriptableRendererFeature.Dispose()` <- `ScriptableRenderer.Dispose()` <- `UniversalRenderPipelineAsset.DestroyRenderers()` <- `UniversalRenderPipelineAsset.OnDisable()`.
- Mechanism: `Create` builds `m_FullScreenPass` only `if (m_Material)`; `Dispose(bool)` calls `m_FullScreenPass.Dispose()` without a null check. In the Editor `Create` refills an empty field from `FullscreenInvertColors.mat` (inside `#if UNITY_EDITOR`), so the Editor hides it; a player (or an Editor where that default material cannot load) shows it.
- Conditions: the field is `[SerializeField][HideInInspector]`, so it is empty in a player only when it was saved empty (feature created by script, or the field cleared by a tool or a missing default asset). Harmless to rendering (`AddRenderPasses` already returns early), but the exception fires on every pipeline teardown: player quit, URP Asset switch, renderer data change.
- Applies to: URP; all GPUs and APIs.
- Unity 6.7: template as shipped in 17.7.0; fix is `m_FullScreenPass?.Dispose();`.
- Verify: Player.log after quitting a Development player with the feature and an empty material field.
- Evidence: E4 (runtime: IL2CPP Development player on the rig, `templateMat=null` logged at start, exception and stack in `<scratchpad>/pp/out/chk.player.log` at quit; source L36-37, L68-72)
- Sources: URP `Editor/RendererFeatures/NewPostProcessRendererFeature.cs.txt` L28-37, L68-72
- Overlaps: bug-reports.md C1 (open) -> confirmed. Draft report text at the end of this file.

### PRB-F02: C4 confirmed (small): Kawase bloom jumps between Scatter 0.998 and 0.999 because the blend uses the remapped Scatter
- Topics: bloom-blur, unity-compat
- Claim: with Bloom Kawase (intensity 2, threshold 0.5, Tonemapping off) the 8-bit output changes by mean 0.200 and max 4 levels (51,946 of 5,529,600 pixels by more than 2 levels) between Scatter 0.998 and 0.999, against mean 0.053, max 3 (1 pixel above 2 levels) between 0.990 and 0.998; 0.999 and 1.0 render identically. Gaussian bloom over the same steps changes by mean 0.076 and 0.089, max 3 (continuous).
- Mechanism: `FragKawase` blends the centre tap only `if (KawaseScatter < 0.999)`, but the blend weight is `Scatter` (`lerp(0.05, 0.95, scatter)`), not `KawaseScatter` (`saturate(scatter)`). At 0.998 every Kawase pass keeps about 5% of the unblurred centre; at 0.999 that drops to 0. The slider's blend range is 0.05 to 0.95 instead of the 0 to 1 the C# comment describes.
- Conditions: visible only as a slight change in bloom spread near the top of the slider; at the default 0.7 the weight differs by 0.02 from the intended one.
- Applies to: URP; all GPUs and APIs.
- Unity 6.7: built in (Bloom filter Kawase, 17.7.0); fix: use `KawaseScatter` in the lerp.
- Verify: screenshots at Scatter 0.99, 0.998, 0.999, 1.0, per-pixel difference.
- Evidence: E5 (rig, `chk` run, window 3840x1440, Render Scale 1; images `<scratchpad>/pp/out/c4_kawase_*.png`, log `chk.txt`)
- Sources: URP `Shaders/PostProcessing/Bloom.shader` L18-27, L184-202; `Runtime/Passes/PostProcess/BloomPostProcessPass.cs` L103-110
- Overlaps: bug-reports.md C4, URS-F09 -> confirmed, low impact. Draft report text at the end of this file.

### PRB-F03: C5 found inverted: Bokeh DoF keys its kernel cache on `VolumeComponent.GetHashCode()`, which no longer hashes parameters, so blade changes at runtime are ignored
- Topics: dof, unity-compat
- Claim: changing Bokeh Blade Count (5 to 8) or Blade Curvature (0 to 0.5) at runtime leaves the image bit-identical (mean and max difference 0); `depthOfField.GetHashCode()` stays the same after the change and over 10 static frames. The kernel is not rebuilt every frame (URR-F39's worry) but never, until the Bokeh max radius or aspect changes.
- Mechanism: `DepthOfFieldBokehProcessPass` compares `depthOfField.GetHashCode()` with `m_BokehHash`. Core 17.7 moved the parameter hash to `VolumeComponent.GetStateHash()` (its doc says to use `object.GetHashCode` for stable keys), so `GetHashCode` is the object identity of the stack component: constant for the life of the stack.
- Conditions: Blade Count, Blade Curvature and Blade Rotation edits after the first Bokeh frame (Volume blending, scripted changes, Inspector edits in Play mode) take effect only after a resolution or aspect change.
- Applies to: URP; all GPUs and APIs.
- Unity 6.7: built in (Depth of Field Bokeh, 17.7.0); fix: `depthOfField.GetStateHash()`.
- Verify: screenshot before and after a blade change; then change Render Scale and back, which rebuilds the kernel.
- Evidence: E4 (runtime on the rig, `chk` run, window 3840x1440; source read). Whether Bokeh was visible in that frame is checked in the PP2 build (`C5b` lines below).
- Sources: URP `Runtime/Passes/PostProcess/DepthOfFieldBokehProcessPass.cs` L15, L95-110; core `Runtime/Volume/VolumeComponent.cs` L345-362
- Overlaps: bug-reports.md C5 (open; it suspected a rebuild every frame) -> the opposite defect.

### PRB-F04: no per-frame managed allocation from post-processing with Bloom and DoF on
- Topics: cpu, measurement
- Claim: Profiler counter `GC Allocated In Frame`: median 0 B, one frame of 4,864 B in 300, identically for camera post off, Tonemapping only, Bloom + Gaussian DoF, and Bloom + Bokeh DoF. `GC.GetAllocatedBytesForCurrentThread()` reads 0 throughout on IL2CPP (not usable there).
- Mechanism: URP 17.7 caches keyword state per material (for example `BloomPostProcessPass` sets keywords only when its parameter struct changes), so nothing allocates per frame.
- Conditions: Development IL2CPP player; the single 4,864 B frame appears in every variant, post off included, so it is not from post-processing.
- Applies to: URP; all platforms (managed side).
- Unity 6.7: built in.
- Verify: Profiler Memory counter "GC Allocated In Frame" or a `ProfilerRecorder` on it.
- Evidence: E5 (rig, `chk` run, 300 frames per variant, log lines `GC6`)
- Sources: URP `Runtime/Passes/PostProcess/BloomPostProcessPass.cs` L113-125
- Overlaps: the URR question "shaderKeywords = null every frame allocates?" -> no allocation measured.

### PRB-F05: C3 not a compile error in Gamma color space: the stray `else` sits under a platform define Unity no longer sets
- Topics: temporal, unity-compat
- Claim: `TemporalAA.shader` compiles for D3D (D3D11/D3D12 shader platform) and Vulkan, all 6 passes, vertex and fragment, with the Player in Gamma color space and with `UNITY_NO_LINEAR_COLORSPACE` passed as a keyword (which `CompileVariant` may filter because the shader does not declare it). The stray `else` is inside `#if UNITY_NO_LINEAR_COLORSPACE`, a built-in define for platforms without linear color support, not for the Gamma color space setting, so it never reaches the compiler on current platforms; Gamma color space therefore also never selects `TAA_GAMMA_SPACE_POST 1`.
- Mechanism: preprocessor: the inactive branch is skipped, so the bare token is harmless unless the define is set.
- Conditions: pending: explicit-define compile (`Snip_C3`) and a Gamma player with TAA (image) in later runs.
- Applies to: URP; D3D and Vulkan compiled.
- Unity 6.7: built in (TAA, 17.7.0).
- Verify: `ShaderData.Pass.CompileVariant` per pass; Gamma player screenshot with TAA.
- Evidence: E4 (Editor batch compile on the rig, log `<scratchpad>/pp/out/compile_shaders.txt` lines `TAA-*`)
- Sources: URP `Shaders/PostProcessing/TemporalAA.hlsl` L13-19, L105, L114; `Shaders/PostProcessing/TemporalAA.shader`
- Overlaps: bug-reports.md C3 (open) -> source defect real, no compile failure on D3D or Vulkan.

## Rejected

## Open questions

## Bug report drafts (for the coordinator to move to bug-reports.md)
