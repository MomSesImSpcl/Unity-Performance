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
- Claim: a renderer feature generated from URP's `NewPostProcessRendererFeature.cs.txt` (Create > Scripting > URP Post-process Volume Scripts) whose `m_Material` is null at runtime throws on dispose. Player.log at quit: `NullReferenceException` at `PPTemplateFeature.Dispose(Boolean)` <- `ScriptableRendererFeature.Dispose()` <- `ScriptableRenderer.Dispose()` <- `UniversalRenderPipelineAsset.DestroyRenderers()` <- `UniversalRenderPipelineAsset.OnDisable()`.
- Mechanism: `Create` builds `m_FullScreenPass` only `if (m_Material)`; `Dispose(bool)` calls `m_FullScreenPass.Dispose()` without a null check. In the Editor `Create` refills an empty field from `FullscreenInvertColors.mat` (inside `#if UNITY_EDITOR`), so the Editor hides it; a player (or an Editor where that default material cannot load) shows it.
- Conditions: the field is `[SerializeField][HideInInspector]`, so it is empty in a player only when it was saved empty (feature created by script, or the field cleared by a tool or a missing default asset). Harmless to rendering (`AddRenderPasses` already returns early), but the exception fires on every pipeline teardown: player quit, URP Asset switch, renderer data change.
- Applies to: URP; all GPUs and APIs.
- Unity 6.7: template as shipped in 17.7.0; fix is `m_FullScreenPass?.Dispose();`.
- Verify: Player.log after quitting a Development player with the feature and an empty material field.
- Evidence: E4 (runtime: IL2CPP Development player on the rig, `templateMat=null` logged at start, exception and stack in `<scratchpad>/pp/out/chk.player.log` at quit; source L36-37, L68-72)
- Sources: URP `Editor/RendererFeatures/NewPostProcessRendererFeature.cs.txt` L28-37, L68-72
- Overlaps: bug-reports.md C1 (open) -> confirmed. Repro project `Bug Repros/22-urp-post-template-dispose-nre` verified 2026-12-23: fresh project, CoreCLR Development player, same exception and stack at quit (`<scratchpad>/pp/out/r22.player.log`).

### PRB-F02: C4 confirmed (small): Kawase bloom jumps between Scatter 0.998 and 0.999 because the blend uses the remapped Scatter
- Topics: bloom-blur, unity-compat
- Claim: with Bloom Kawase (intensity 2, threshold 0.5, Tonemapping off) the 8-bit output changes by mean 0.200 and max 4 levels (51,946 of 5,529,600 pixels by more than 2 levels) between Scatter 0.998 and 0.999, against mean 0.053, max 3 (1 pixel above 2 levels) between 0.990 and 0.998; 0.999 and 1.0 render identically. Gaussian bloom over the same steps changes by mean 0.076 and 0.089, max 3 (continuous).
- Mechanism: `FragKawase` blends the centre tap only `if (KawaseScatter < 0.999)`, but the blend weight is `Scatter` (`lerp(0.05, 0.95, scatter)`), not `KawaseScatter` (`saturate(scatter)`). At 0.998 every Kawase pass keeps about 5% of the unblurred centre; at 0.999 that drops to 0. The slider's blend range is 0.05 to 0.95 instead of the 0 to 1 the C# comment describes.
- Conditions: visible only as a slight change in bloom spread near the top of the slider; at the default 0.7 the weight differs by 0.02 from the intended one.
- Applies to: URP; all GPUs and APIs.
- Unity 6.7: built in (Bloom filter Kawase, 17.7.0); fix: use `KawaseScatter` in the lerp.
- Verify: screenshots at Scatter 0.99, 0.998, 0.999, 1.0, per-pixel difference.
- Evidence: E5 (rig, `chk` run, window 3840x1440, Render Scale 1; repeated in `chk_b2` at 1920x1080: 0.990 vs 0.998 mean 0.050 max 2, 0.998 vs 0.999 mean 0.191 max 4 (20,173 px > 2), 0.999 vs 1.0 identical, Gaussian steps 0.054 and 0.070; images `<scratchpad>/pp/out/c4_kawase_*.png`, logs `chk.txt`, `chk_b2.txt`)
- Sources: URP `Shaders/PostProcessing/Bloom.shader` L18-27, L184-202; `Runtime/Passes/PostProcess/BloomPostProcessPass.cs` L103-110
- Overlaps: bug-reports.md C4, URS-F09 -> confirmed, low impact. Isolated repro project 24, which shows the jump more clearly (max 28 levels).

### PRB-F03: C5 found inverted: Bokeh DoF keys its kernel cache on `VolumeComponent.GetHashCode()`, which no longer hashes parameters, so blade changes at runtime are ignored
- Topics: dof, unity-compat
- Claim: `depthOfField.GetHashCode()` on the DoF component stays the same over 10 static frames and after Blade Count changes from 5 to 8 (logged in both `chk` runs), so the pass's cache key never changes: the kernel is not rebuilt every frame (URR-F39's worry) but never, until the Bokeh max radius (frame height) or aspect changes. The first image check was inconclusive because its settings blur nothing (PRB-F10); the repro project shows it (Overlaps line).
- Mechanism: `DepthOfFieldBokehProcessPass` compares `depthOfField.GetHashCode()` with `m_BokehHash`. Core 17.7 moved the parameter hash to `VolumeComponent.GetStateHash()` (its doc says to use `object.GetHashCode` for stable keys), so `GetHashCode` is the object identity of the stack component: constant for the life of the stack.
- Conditions: Blade Count, Blade Curvature and Blade Rotation edits after the first Bokeh frame (Volume blending, scripted changes, Inspector edits in Play mode) take effect only after a resolution or aspect change.
- Applies to: URP; all GPUs and APIs.
- Unity 6.7: built in (Depth of Field Bokeh, 17.7.0); fix: `depthOfField.GetStateHash()`.
- Verify: screenshot before and after a blade change; then resize the window (a Render Scale change must exceed 0.05 around 1 to count).
- Evidence: E4 (source read; runtime hash check on the rig, `chk` and `chk_b2` runs, logs `<scratchpad>/pp/out/chk.txt`, `chk_b2.txt`; image check in the repro project, CoreCLR Development player).
- Sources: URP `Runtime/Passes/PostProcess/DepthOfFieldBokehProcessPass.cs` L15, L95-110; core `Runtime/Volume/VolumeComponent.cs` L345-362
- Overlaps: bug-reports.md C5 (open; it suspected a rebuild every frame) -> the opposite defect, confirmed visibly 2026-12-23 with `Bug Repros/23-urp-bokeh-blade-change-ignored` (fresh project, CoreCLR Development player, 960x540, focus 1 m, 150 mm, f/1): 3 to 9 blades changes 0 of 518,400 pixels, after a window resize 40,943; the same resize at 3 blades changes 0. Log `<scratchpad>/pp/out/r23.player.log`, images `<scratchpad>/pp/r23/Builds/blades*.png`.

### PRB-F04: no per-frame managed allocation from post-processing with Bloom and DoF on
- Topics: cpu, measurement
- Claim: Profiler counter `GC Allocated In Frame`: median 0 B, one frame of 4,864 B in 300 (repeat run: post off 2 frames, 9,958 B max), identically for camera post off, Tonemapping only, Bloom + Gaussian DoF, and Bloom + Bokeh DoF. `GC.GetAllocatedBytesForCurrentThread()` reads 0 throughout on IL2CPP (not usable there).
- Mechanism: URP 17.7 caches keyword state per material (for example `BloomPostProcessPass` sets keywords only when its parameter struct changes), so nothing allocates per frame.
- Conditions: Development IL2CPP player; the single 4,864 B frame appears in every variant, post off included, so it is not from post-processing.
- Applies to: URP; all platforms (managed side).
- Unity 6.7: built in.
- Verify: Profiler Memory counter "GC Allocated In Frame" or a `ProfilerRecorder` on it.
- Evidence: E5 (rig, `chk` run, 300 frames per variant, log lines `GC6`)
- Sources: URP `Runtime/Passes/PostProcess/BloomPostProcessPass.cs` L113-125
- Overlaps: the URR question "shaderKeywords = null every frame allocates?" -> no allocation measured.

### PRB-F05: C3 confirmed as a latent compile error: TemporalAA.hlsl fails wherever `UNITY_NO_LINEAR_COLORSPACE` is defined, but Gamma color space does not define it
- Topics: temporal, unity-compat
- Claim: `TemporalAA.shader` compiles for D3D (D3D11/D3D12 shader platform) and Vulkan, all 6 passes, vertex and fragment, with the Player in Gamma color space and with `UNITY_NO_LINEAR_COLORSPACE` passed as a keyword (which `CompileVariant` may filter because the shader does not declare it). The stray `else` is inside `#if UNITY_NO_LINEAR_COLORSPACE`, a built-in define for platforms without linear color support, not for the Gamma color space setting, so it never reaches the compiler on current platforms; Gamma color space therefore also never selects `TAA_GAMMA_SPACE_POST 1`.
- Mechanism: preprocessor: the inactive branch is skipped, so the bare token is harmless unless the define is set.
- Conditions: a wrapper that defines `UNITY_NO_LINEAR_COLORSPACE 1` before including `TemporalAA.hlsl` fails: D3D vertex and fragment "syntax error: unexpected token 'else'" (L16); Vulkan vertex the same error, Vulkan fragment compiles with warning "'TAA_GAMMA_SPACE_POST': macro redefinition" (the second `#define ... 0` wins, so the gamma branch would be off anyway). Reachable only on a platform or configuration that sets that built-in define; Gamma color space on D3D12 and Vulkan does not, so TAA there runs its linear path (`TAA_GAMMA_SPACE_POST 0`) on gamma-encoded values.
- Applies to: URP; D3D and Vulkan compiled.
- Unity 6.7: built in (TAA, 17.7.0).
- Verify: `ShaderData.Pass.CompileVariant` per pass; Gamma player screenshot with TAA.
- Evidence: E4 (Editor batch compiles on the rig: `<scratchpad>/pp/out/compile_shaders.txt` lines `TAA-*`, `compile_shaders2.txt` lines `Snip_C3`)
- Sources: URP `Shaders/PostProcessing/TemporalAA.hlsl` L13-19, L105, L114; `Shaders/PostProcessing/TemporalAA.shader`
- Overlaps: bug-reports.md C3 -> defect confirmed by compile with the define; not reachable through the Gamma color space setting on D3D12 or Vulkan. Low priority report (fix: `#else`); isolated repro project 25.

### PRB-F06: PP3 item 8: every code snippet in `knowledge/post-processing/*.md` compiles as written (one intended CS0122)
- Topics: unity-compat
- Claim: 156 snippet occurrences in 18 topics (fenced blocks and inline HLSL/C# expressions; as of commit 35a9391) went into 92 wrappers: 69 C# (one per snippet, own namespace, stubs only for undeclared locals such as `renderGraph`, `cmd`, `passData`), 21 shaders and 2 compute shaders; 43 occurrences are not compilable code (marker and pass names, shader keywords, private Unity messages, internal enum names, non-Unity API terms) and were skipped. Results: all 69 C# wrappers compile against the 6000.7.1f1 UnityEngine modules and the project's URP 17.7.0 / core 17.7.0 runtime assemblies (Roslyn from the Editor's DotNetSdk, C# 9) except `MipGenerator` (blur-backgrounds-ui.md L11): CS0122 inaccessible, which is what the topic says ("internal: copy it"). All 21 shaders compile for D3D (the D3D11/D3D12 shader platform) and Vulkan, vertex and fragment, via `ShaderData.Pass.CompileVariant`; both compute shaders import with no messages. One wrapper error (Snip_01, a redundant `SAMPLER(sampler_PointClamp)` stub added by the wrapper, not by the topic) was fixed and Snip_01 then compiles on D3D and Vulkan.
- Mechanism: n/a (compile check).
- Conditions: inline snippets were wrapped with judgement where the topic gives only a name (`Write` as `AccessFlags.Write`, `GetData` as `GraphicsBuffer.GetData`, `GenerateMips` as `RenderTexture.GenerateMips`); `SAMPLE_TEXTURE2D*` was compiled as `SAMPLE_TEXTURE2D`; `WaveActiveAllTrue` needed `#pragma require WaveVote` and DXC, which the topic names.
- Applies to: URP 17.7.0; D3D and Vulkan.
- Unity 6.7: n/a.
- Verify: `<scratchpad>/pp/snip/manifest.tsv` (file, line, kind, wrapper, stubs), logs `<scratchpad>/pp/out/compile_shaders.txt`, `compile_shaders2.txt`, `csc_snip.txt`.
- Evidence: E4 (compiler output on the rig)
- Sources: the 18 topic files; wrappers in `<scratchpad>/pp/snip/`
- Overlaps: none; no topic needs a fix from this check.

### PRB-F07: in a 17.7 player only command-buffer ProfilingScopes record GPU time; Render Graph pass samplers (all URP post passes) record none
- Topics: measurement, unity-compat
- Claim: with `ProfilerRecorder` + `ProfilerRecorderOptions.GpuRecorder` on all 207 markers flagged `SampleGPU` (plus render-named ones), only 11-12 markers ever return GPU time: `FrameTime.GPU`, `RenderSingleCameraInternal`, `ExecuteRenderGraph`, `MainLightShadow`, `Camera.RenderSkybox`, `ColorGradingLUT`, `GUITexture.Draw`. No GPU time for `Bloom`, the DoF, motion blur, SMAA, FXAA, TAA, STP, UberPost or Full Screen Pass markers, in any of 42 variants, at 1080p and 4K internal.
- Mechanism: the markers with GPU time are opened with `ProfilingScope(cmd, sampler)` inside a render function (`ColorGradingLutPass`, shadow pass); post passes pass their sampler only to `AddRasterRenderPass` / `AddUnsafePass`, and those pass-level samplers produce no GPU sample in this player.
- Conditions: IL2CPP Development player, D3D12, `SystemInfo.supportsGpuRecorder` true. Per-pass GPU cost of URP post therefore needs FrameTimingManager differences (used for PP1) or an external capture (PIX, Nsight, RenderDoc); a custom pass gets GPU time by opening its own `ProfilingScope` on the command buffer (PP2 does).
- Applies to: URP 17.7; tested D3D12 on NVIDIA.
- Unity 6.7: built in behaviour.
- Verify: `ProfilerRecorder` with `GpuRecorder` on "Bloom" and on "ColorGradingLUT" in a Development player.
- Evidence: E5 (rig, PP1 runs, `gpuMarker` lines in `<scratchpad>/pp/out/pp1_*.txt`)
- Sources: URP `Runtime/Passes/ColorGradingLutPass.cs` L123; `Runtime/Passes/PostProcess/BloomPostProcessPass.cs` L201, L285, L339
- Overlaps: contradicts PRF-F01, which says the top Bloom and DoF markers carry GPU time (only sub-stages were thought to lack it); postfx-diagnosis.md should not promise per-pass GPU time for URP post in the Profiler.

### PRB-F08: PP1 URP built-in post costs, GTX 1080 Ti, D3D12, 1080p, 1440p and 4K internal (FrameTimingManager A/B)
- Topics: measurement, bloom-blur, dof, motion-blur, antialiasing, color, uber
- Claim: GPU cost of each setting against its baseline, from FrameTimingManager `gpuFrameTime`, interleaved A/B in one process (see Verify). Costs below about 0.02 ms are within noise.

| Variant | Baseline | 1080p cost, ms (range, pairs) | 1440p cost, ms (range, pairs) | 4K cost, ms (range, pairs) |
| :------ | :------- | :---------------------------- | :----------------------------- | :------------------------- |
| post on, no active override | off | +0.033 (+0.025..+0.037, 5) | +0.013 (+0.004..+0.033, 5) | +0.022 (+0.007..+0.041, 5) |
| Tonemapping ACES only | off | +0.097 (+0.091..+0.123, 5) | +0.069 (+0.059..+0.082, 5) | +0.069 (+0.054..+0.097, 5) |
| tm + Bloom Gaussian, HQ off, Half, 6 it | tm | +0.095 (+0.084..+0.102, 5) | +0.093 (+0.086..+0.105, 6) | +0.164 (+0.098..+0.188, 8) |
| tm + Bloom Gaussian, HQ on | tm | +0.164 (-0.177..+0.182, 8) | +0.137 (+0.135..+0.151, 5) | +0.248 (+0.237..+0.259, 5) |
| tm + Bloom Dual | tm | +0.089 (+0.085..+0.111, 5) | +0.088 (+0.080..+0.096, 5) | +0.153 (+0.146..+0.161, 5) |
| tm + Bloom Kawase | tm | +0.140 (+0.122..+0.146, 5) | +0.145 (+0.136..+0.152, 5) | +0.295 (+0.229..+0.487, 8) |
| tm + Bloom Gaussian, Quarter | tm | +0.086 (+0.080..+0.119, 5) | +0.072 (+0.060..+0.077, 5) | +0.102 (+0.096..+0.111, 5) |
| tm + Bloom Gaussian, Max Iterations 3 | tm | +0.077 (+0.065..+0.091, 5) | +0.070 (+0.069..+0.084, 5) | - |
| tm + DoF Gaussian 10-30, HQ off | tm | +0.196 (+0.177..+0.203, 5) | +0.255 (+0.251..+0.262, 5) | +0.556 (+0.540..+0.589, 8) |
| tm + DoF Gaussian, HQ Sampling on | tm | +0.220 (+0.182..+0.243, 8) | +0.279 (+0.269..+0.295, 5) | - |
| tm + DoF Bokeh default (10 m, 50 mm, f/5.6) | tm | +0.306 (+0.295..+0.319, 5) | +0.359 (+0.359..+0.366, 5) | +0.781 (+0.773..+0.794, 5) |
| tm + DoF Bokeh visible (10 m, 150 mm, f/2) | tm | +0.215 (+0.202..+0.218, 5) | +0.367 (+0.364..+0.378, 5) | +0.775 (+0.754..+0.778, 5) |
| tm + DoF Bokeh f/16 | tm | +0.307 (+0.297..+0.315, 5) | +0.370 (+0.365..+0.376, 5) | - |
| tm + rotating camera (motion blur baseline) | tm | -0.001 (-0.009..+0.013, 5) | -0.007 (-0.014..+0.015, 5) | -0.007 (-0.010..+0.010, 5) |
| tm + Motion Blur Camera Only Low, rotating | rot | +0.106 (+0.098..+0.120, 5) | +0.146 (+0.140..+0.158, 5) | +0.337 (+0.333..+0.356, 5) |
| tm + Motion Blur Camera Only Medium, rotating | rot | +0.116 (+0.110..+0.130, 5) | +0.150 (+0.146..+0.152, 5) | - |
| tm + Motion Blur Camera Only High, rotating | rot | +0.118 (+0.101..+0.138, 5) | +0.161 (+0.152..+0.171, 5) | +0.367 (+0.354..+0.563, 8) |
| tm + FXAA | tm | +0.090 (+0.074..+0.104, 7) | +0.210 (+0.200..+0.217, 5) | +0.534 (+0.529..+0.539, 5) |
| tm + SMAA Low | tm | +0.163 (+0.149..+0.170, 5) | +0.181 (+0.174..+0.186, 5) | +0.366 (+0.358..+0.375, 5) |
| tm + SMAA High | tm | +0.180 (+0.174..+0.185, 5) | +0.212 (+0.201..+0.217, 5) | +0.405 (+0.357..+0.477, 7) |
| tm + TAA (quality High) | tm | +0.426 (+0.411..+0.444, 5) | +0.537 (+0.528..+0.541, 5) | +1.203 (+1.198..+1.210, 5) |
| tm + Grading LDR, LUT 32 | tm | +0.004 (-0.003..+0.008, 5) | -0.002 (-0.003..+0.008, 5) | - |
| tm + Grading HDR, LUT 32 | tm | -0.068 (-0.073..-0.048, 5) | -0.040 (-0.049..-0.037, 5) | -0.035 (-0.044..-0.021, 5) |
| tm + Grading HDR, LUT 16 | tm | -0.071 (-0.078..-0.051, 5) | -0.040 (-0.053..-0.035, 5) | - |
| tm + Grading HDR, LUT 64 | tm | -0.037 (-0.049..-0.028, 5) | -0.014 (-0.024..-0.002, 5) | -0.018 (-0.079..+0.053, 8) |
| tm + Bloom, HDR precision 32 bit | tm | +0.108 (+0.082..+0.111, 5) | +0.098 (+0.093..+0.108, 5) | - |
| tm + Bloom, HDR precision 64 bit | p32 | +0.039 (+0.031..+0.042, 5) | +0.054 (+0.043..+0.070, 5) | +0.144 (+0.132..+0.158, 7) |
| tm + Vignette 0.4 | tm | +0.002 (-0.009..+0.016, 7) | +0.012 (+0.009..+0.020, 5) | +0.004 (-0.025..+0.019, 5) |
| tm + Chromatic Aberration 0.5 | tm | +0.011 (+0.001..+0.023, 5) | +0.007 (-0.004..+0.012, 5) | - |
| tm + Film Grain Medium1 0.5 | tm | +0.014 (+0.002..+0.018, 5) | +0.004 (-0.008..+0.008, 5) | - |
| tm + Lens Distortion 0.5 | tm | +0.021 (+0.003..+0.032, 7) | +0.009 (+0.004..+0.017, 5) | - |
| tm + Panini Projection 0.5 | tm | +0.029 (+0.017..+0.040, 5) | +0.043 (+0.039..+0.057, 5) | +0.100 (+0.098..+0.106, 6) |
| tm + Opaque Texture, Downsampling None | tm | +0.027 (+0.012..+0.037, 5) | +0.032 (+0.017..+0.038, 5) | +0.080 (+0.072..+0.085, 5) |
| tm + Opaque Texture, 4x Bilinear | tm | +0.008 (+0.001..+0.020, 7) | +0.024 (+0.014..+0.030, 5) | - |
| tm + Depth Texture | tm | +0.025 (+0.014..+0.032, 5) | +0.038 (+0.036..+0.043, 5) | +0.098 (+0.091..+0.121, 5) |
| tm + Full Screen Pass, Requirements None | tm | +0.098 (+0.087..+0.122, 5) | +0.175 (+0.168..+0.180, 5) | +0.444 (+0.370..+0.453, 6) |
| tm + Full Screen Pass, Requirements Color | tm | +0.130 (+0.104..+0.165, 8) | +0.208 (+0.199..+0.216, 5) | +0.529 (+0.525..+0.530, 5) |
| tm + Full Screen Pass, Requirements Everything | tm | +0.419 (+0.400..+0.426, 5) | +0.529 (+0.521..+0.533, 5) | +1.079 (+1.061..+1.086, 5) |
| tm + `upscalingFilter = STP`, Render Scale x1 (STP did not run, PRB-F09) | tm | +0.001 (-0.003..+0.003, 5) | - | - |
| tm + `upscalingFilter = STP`, Render Scale x0.67 (STP did not run, PRB-F09) | tm | -0.141 (-0.145..-0.078, 8) | - | - |
| tm + Render Scale x0.67, Automatic filter (STP reference) | tm | -0.136 (-0.148..-0.132, 5) | - | - |

- Mechanism: (inference) full-resolution passes scale with pixel count (at 4K, 4x the pixels: TAA, SMAA, Bokeh and Full Screen Everything cost 2.2-2.8x their 1080p cost, FXAA 5.9x, Bloom Quarter 1.2x); Bloom and Bokeh DoF do part of their work at reduced size. HDR grading bakes ACES into the LUT, while LDR grading with Tonemapping runs ACES per pixel in UberPost, so HDR is cheaper here (`hdr`, `lut16`, `lut64` below the Tonemapping baseline). Full Screen Pass "Everything" adds the depth-normals prepass, motion vectors and the color copy.
- Conditions: the rig; scene `V45bHeavy` is CPU-bound (CPU main thread about 2.7 ms, GPU utilisation 30-40%, GPU clock seen 1417-1569 MHz of 1999 boost), so the GPU never runs at full clock and costs are higher than on a saturated GPU. Do not compare columns: the runs had different GPU clocks. The Tonemapping frame took about 0.97 ms at 1080p, 0.87 at 1440p and 1.23 at 4K. A second 1080p run at a higher clock (Tonemapping frame 0.74 ms, `stp_1.txt`) gave Bokeh default 0.214 and TAA High 0.314 ms instead of 0.306 and 0.426; the second 4K run repeated within 0.02 ms (0.767, 1.209). The 1080p and 4K values of the visible Bokeh row come from the second runs. 1440p = the same window with Render Scale 1.3333334 (2560x1440 internal). 4K = 1920x1080 borderless window with Render Scale 2 (3840x2160 internal, plus the final downscale pass in both A and B). Bloom intensity 1, threshold 0.9, scatter 0.7; DoF Gaussian 10-30 m; Bokeh focus 10 m, 50 mm, f/5.6 (f/16 variant); motion blur intensity 0.5, camera yaw alternating +-0.5 degrees per frame; Vignette 0.4, Chromatic Aberration 0.5, Film Grain Medium1 0.5, Lens Distortion 0.5, Panini 0.5; Full Screen Pass with a one-tap material, Fetch Color Buffer on, injection After Post-processing.
- Applies to: URP 17.7 Forward+; desktop NVIDIA Pascal, D3D12. Ratios carry over better than absolute times.
- Unity 6.7: built in.
- Verify: per variant 200 settle frames, then rounds of 300 frames alternating baseline and variant (100 settle frames after each switch), B V B V ... B, 5 to 8 pairs, stopping once both series' last-5 spread is 5% or less; cost = median over pairs of V_i - (B_i + B_i+1)/2; range = min..max of the pair costs. Logs `<scratchpad>/pp/out/pp1i_1080.txt`, `pp1i_1440.txt`, `pp1i_4k.txt` (`cost_ms` lines carry every round). A first pass with plain rounds (`pp1_1080.txt`, `pp1_4k.txt`) drifted by up to 0.15 ms between start and end baselines and is superseded.
- Evidence: E5 (rig; IL2CPP Development player `<scratchpad>/pp/b/il2cpp2`; window 1920x1080 borderless; Render Scale 1 and 2; HDR precision 32 bit unless stated; Grading LDR LUT 32 unless stated)
- Sources: measurements above
- Overlaps: color-grading-tonemapping.md L9 says HDR vs LDR time was not measured: measured here, HDR cheaper with ACES. L7 "rebuilt every frame": the `ColorGradingLUT` marker has GPU time in 300 of 300 frames with static settings (LUT 16 / 32 / 64: 0.009 / 0.010 / 0.037 ms at 1080p, 0.013 / 0.014 / 0.053 ms at 4K, first pass). bloom.md filter cost (theory: Kawase writes the most pixels): agrees, Kawase is the dearest filter at 1080p (+0.140 ms), Gaussian (+0.095) and Dual (+0.089) are within noise of each other.

### PRB-F09: the first STP rows are void: the URP Asset's `upscalingFilter` setter does not select STP at runtime in 6.7
- Topics: upscaling, unity-compat
- Claim: variants that set `UniversalRenderPipelineAsset.upscalingFilter = STP` cost the same as without it (Render Scale 1: +0.001 ms; Render Scale 0.67: -0.141 ms vs -0.136 ms for plain 0.67 bilinear), so STP never ran.
- Mechanism: 17.7 resolves the active upscaler once at pipeline creation from Scaling Mode and the Upscaler Priority list; runtime selection is `UniversalRenderPipeline.SetUpscaler("unity.stp")`. urp-upscaling.md already says this; the probe harness used the legacy setter by mistake.
- Conditions: n/a.
- Applies to: URP 17.7.
- Unity 6.7: built in.
- Verify: done with `SetUpscaler`, see PRB-F14.
- Evidence: E5 for the null result (rig, `pp1i_1080.txt` lines `stp1`, `stp067`, `rs067`)
- Sources: URP `Runtime/UniversalRenderPipeline.cs` L382-388, L498-506, L2036-2068
- Overlaps: agrees with urp-upscaling.md L5, L10. STP cost: PRB-F14.

### PRB-F10: URP Bokeh DoF blurs nothing beyond the focus plane unless the maximum circle of confusion exceeds 1/7 of its kernel; the default settings never reach it
- Topics: dof
- Claim: far blur appears only where `MaxCoC = (focalLength / aperture) * (focalLength / 1000) / (focusDistance - focalLength / 1000)` exceeds 1/7 (0.143), and near blur only where the near CoC exceeds the same value. The defaults (focus 10 m, 50 mm, f/5.6) give 0.0449: no far blur at any distance, near blur only for objects closer than 2.39 m. f/2 at 10 m, 50 mm gives 0.1256: still no far blur. The pass records and runs its full 42-tap gather either way (PRB-F08: +0.31 ms at 1080p, +0.78 ms at 4K internal with settings that blur nothing in this scene).
- Mechanism: `FragCoC` writes `(1 - FocusDist / depth) * MaxCoC`; the kernel radius is `14 / height` (above 280 px), so the CoC in source pixels is `14 * coc`. `FragComposite` blends the far field with `smoothstep(2 / height, 4 / height, coc * 14 / height)`, which is 0 up to 2 px, and `Accumulate` rejects near samples below `_BokehConstants.x = 2 / height`. 2 / 14 = 1/7, independent of resolution.
- Conditions: explains the bit-identical DoF off and on captures of PRB-F03 (`C5b`, 10 m, 50 mm, f/2): the capture was right, the settings blur nothing.
- Applies to: URP 17.7; all GPUs and APIs.
- Unity 6.7: built in.
- Verify: captures at 10 m, f/2 with 50 mm and with 150 mm (`-v45sub dof`).
- Evidence: E5 for this scene (source arithmetic, and 1920x1080 captures on the rig, CoreCLR Development player, `<scratchpad>/pp/out/dof3.txt`): DoF off vs Bokeh 10 m, f/2, 50 mm: 0 of 2,073,600 pixels differ; vs 150 mm (MaxCoC 1.14): 1,108,726 pixels differ by more than 2 levels, mean 12.6; Gaussian: 1,151,955, mean 6.7. The Depth Texture setting changes nothing
- Sources: URP `Shaders/PostProcessing/BokehDepthOfField.shader` L32-45, L133-150, L196-232; `Runtime/Passes/PostProcess/DepthOfFieldBokehProcessPass.cs` L90-125, L255-262; `Runtime/Overrides/DepthOfField.cs` L185-197
- Overlaps: corrects the open question of PRB-F03 (DoF visibility).

### PRB-F11: PP2 custom technique costs, GTX 1080 Ti, D3D12, 1080p and 4K internal
- Topics: blur, compute, formats, architecture
- Claim: GPU cost against no custom pass (camera post off), each variant including one final copy into the camera color:

| Variant | 1080p, ms (range, pairs) | 4K internal, ms (range, pairs) |
| :------ | :----------------------- | :----------------------------- |
| Gaussian sigma 2, 9 point taps per axis, full size, RGBA16F | +0.160 (+0.155..+0.171, 5) | +0.544 (+0.531..+0.545, 5) |
| same, 5 paired bilinear taps | +0.121 (+0.054..+0.127, 6) | +0.381 (+0.318..+0.396, 8) |
| 9 taps, half size, RGBA16F | +0.078 (+0.072..+0.080, 5) | +0.233 (+0.220..+0.240, 5) |
| 5 paired taps, half size | +0.073 (+0.054..+0.080, 5) | +0.204 (+0.192..+0.217, 5) |
| 9 taps, full size, B10G11R11 | +0.176 (+0.086..+0.243, 7) | +0.475 (+0.459..+0.484, 5) |
| 5 paired taps, full size, B10G11R11 | +0.125 (+0.112..+0.146, 5) | +0.330 (+0.313..+0.352, 5) |
| 9 taps, half size, B10G11R11 | +0.084 (+0.075..+0.103, 5) | +0.223 (+0.158..+0.268, 8) |
| 5 paired taps, half size, B10G11R11 | +0.065 (-0.312..+0.081, 7) | +0.182 (+0.173..+0.190, 5) |
| Background blur: 15-tap Gaussian at half size | +0.126 (+0.114..+0.129, 5) | +0.296 (+0.286..+0.308, 5) |
| Background blur: dual filter, 4 down, 4 up | +0.151 (+0.135..+0.155, 5) | +0.342 (+0.316..+0.379, 8) |
| Background blur: Kawase, 5 passes at half size | +0.145 (+0.135..+0.162, 5) | +0.379 (+0.367..+0.392, 5) |
| 15-tap Gaussian, two fragment passes, full size | +0.284 (+0.277..+0.291, 5) | +0.773 (+0.762..+0.788, 5) |
| same, compute with groupshared tile (32x8 groups) | +0.343 (+0.334..+0.348, 5) | +0.991 (+0.982..+1.003, 5) |
| same, compute, direct loads (8x8 groups) | +0.280 (+0.274..+0.289, 5) | +0.994 (+0.982..+1.002, 5) |
| 4 copies, RGBA8 | +0.130 (+0.052..+0.138, 8) | +0.360 (+0.343..+0.365, 6) |
| 4 copies, B10G11R11 | +0.123 (+0.106..+0.137, 5) | +0.373 (+0.354..+0.382, 5) |
| 4 copies, RGBA16F | +0.180 (+0.174..+0.185, 5) | +0.586 (+0.537..+0.631, 8) |
| 4 copies, RGBA32F | +0.596 (+0.593..+0.616, 5) | +2.187 (+2.179..+2.196, 5) |
| Vignette, grain, chromatic aberration as 3 passes | +0.246 (+0.230..+0.327, 7) | +0.726 (+0.719..+0.743, 5) |
| same, one fused pass | +0.120 (+0.116..+0.127, 5) | +0.331 (+0.316..+0.376, 8) |

- Reading: pairing 9 taps into 5 saved 24% (1080p) and 30% (4K) at full size, little at half size where ranges touch at 1080p. Half size cost about half or less of full size. For a background blur of roughly similar radius, the 15-tap half-size Gaussian was the cheapest of the three, dual and Kawase tie at 1080p. Compute without groupshared tied with fragment at 1080p; fragment was 22% cheaper at 4K; the groupshared version never won with 15 taps. RGBA8 and B10G11R11 tie, RGBA16F costs about 1.5x, RGBA32F about 5-6x. Fusing three per-pixel effects cost about half of three passes.
- Image checks (1080p, 8-bit): 9 vs 5 taps max 3 levels (RGBA16F), max 4 (B10G11R11); fragment, groupshared and direct compute bit-identical; Gaussian vs dual mean 8.8, vs Kawase mean 6.3 levels (similar radius, not the same image).
- Conditions: the rig; interleaved A/B as PRB-F08; the scene leaves the GPU below full clock, so costs read high. Other sessions used the CPU at the start of a run (28% at 1080p, 61% at 4K); High performance power plan. Triangle vs quad from this build is void: the quad variant drew nothing (`_BlitScaleBiasRt` unset); measured with the fixed build in PRB-F15.
- Applies to: desktop NVIDIA Pascal, D3D12; other vendors and tile-based GPUs can order these differently (compute and bandwidth above all).
- Unity 6.7: n/a (custom passes).
- Evidence: E5 (rig, `<scratchpad>/pp/b/il2cpp2`, logs `<scratchpad>/pp/out/pp2_1080.txt`, `pp2_4k.txt`, `chk2.txt`)
- Sources: measurements above
- Overlaps: none

### PRB-F12: repeat of the image checks with visible Bokeh, and TAA in a Gamma player
- Topics: dof, bloom, temporal, unity-compat
- Claim: with settings that do blur (10 m, 150 mm, f/2), Bokeh Blade Count 5 to 8, Blade Curvature 0 to 0.5 and Blade Count 3 to 9 change 0 pixels at a fixed frame size, although DoF off vs on differs by mean 14.8 levels: C5 confirmed in the probe scene too. The Kawase step at Scatter 0.998 to 0.999 repeats exactly (mean 0.191, max 4 levels). A Gamma color space player with TAA runs 120 frames without an exception, error or warning, and its image is plausible (mean RGB within 1.3 levels of no AA, FXAA the same).
- Conditions: the harness's Render Scale bounce to 0.999 did not rebuild the kernel (0 pixels), so only the window resize of repro 23 proves the late rebuild. URP treats a Render Scale within 0.05 of 1 as 1 (`UniversalRenderPipeline.cs` L2031-2035), so the bounce changed nothing.
- Applies to: URP 17.7, D3D12, 1920x1080.
- Unity 6.7: built in.
- Evidence: E5 (rig, CoreCLR Development players, `<scratchpad>/pp/out/chk3.txt`, `taa.txt`, `c3_gamma_*.png`)
- Sources: measurements above
- Overlaps: PRB-F02, F03, F05, F10

### PRB-F13: PP3 items 4 and 7 from Render Graph debug data: Full Screen Pass merging and MSAA store actions
- Topics: render-graph, custom-postfx, bandwidth, urp-pipeline
- Claim (item 4, no MSAA, Bloom on, default event After Rendering Post Processing): Fetch Color Buffer on takes the graph from 15 to 18 passes and adds two textures: "Copy Color Full Screen" merges into UberPost's native pass, FullScreen is a native pass of its own that loads the camera color, then BlitFinalToBackBuffer. Fetch Color Buffer off takes it to 17 passes and one texture: FullScreen merges into UberPost's native pass, but UberPost still writes an intermediate and BlitFinalToBackBuffer still runs. With post off, the copy merges into the opaque/transparent native pass.
- Claim (item 7, MSAA 4x): the camera color attachment gets Resolve when BlitFinalToBackBuffer (post off), UberPost or SMAA reads it first, and StoreAndResolve when Bloom or Gaussian DoF does. SMAA and DoF also store the 4x depth, because a later pass reads it. When a pass follows post, UberPost's intermediate `_CameraColorAfterPostProcessing` has 4 samples too (Resolve), unless DoF or SMAA replaced the color before it.
- Mechanism: any enqueued pass from After Rendering Post Processing up to After Rendering stops UberPost from writing the backbuffer (`UniversalRendererRenderGraph.cs` L1676, L1707); UberPost creates its target from the source descriptor without `CreateCompatibleTexture`, and a TODO in the source says so (`UberPostProcessPass.cs` L149-158).
- Conditions: Bokeh DoF, StopNaN, Motion Blur and data-driven flares not dumped. The dump shows the compiled graph, not measured bandwidth.
- Applies to: URP 17.7, Forward, HDR on, 11 cases.
- Unity 6.7: built in.
- Implementation: batch mode with a graphics device, `RenderGraphDebugSessionManager.BeginSession(RenderGraphEditorLocalDebugSession)` through reflection, four camera renders per case, `RenderGraph.DebugDataSerialization.ToJson`.
- Evidence: E5 (rig, Editor batch mode, D3D12, `<scratchpad>/pp/out/rg/*.json`)
- Sources: measurements above; com.unity.render-pipelines.universal@17.7.0 Runtime/UniversalRendererRenderGraph.cs, Runtime/Passes/PostProcess/UberPostProcessPass.cs
- Overlaps: URR-F34 (confirmed, one correction)

### PRB-F14: STP cost at 1080p output, GTX 1080 Ti, D3D12
- Topics: upscaling, temporal
- Claim: with STP selected by `SetUpscaler("unity.stp")`, output 1920x1080, cost against Tonemapping only at native resolution, one run:

| Variant | Cost, ms (range, pairs) |
| :------ | :---------------------- |
| STP, Render Scale 1 | +0.663 (+0.652..+0.670, 5) |
| STP, Render Scale 0.67 | +0.349 (+0.346..+0.350, 5) |
| Render Scale 0.67, Automatic filter | -0.115 (-0.120..-0.103, 6) |
| TAA High, Render Scale 1 | +0.314 (+0.298..+0.325, 5) |

- Reading: the lower scale saved 0.115 ms in this light scene, so STP at 0.67 still cost 0.35 ms more than native without anti-aliasing and about as much as TAA High at native. A temporal upscaler pays only where the shading it saves exceeds its own cost.
- Conditions: the rig and method of PRB-F08; the scene is light on the GPU (frame about 0.74 ms). The values recorded at Render Scale 2 (`stp_2.txt`: -0.007, -0.348) are void: above Render Scale 1 URP scales down and runs no upscaler (`UniversalRenderPipeline.cs` L2048-2051).
- Not measured: STP to a 4K output (the probe window was 1920x1080), image quality in motion.
- Applies to: URP 17.7 Forward+, desktop NVIDIA Pascal, D3D12.
- Unity 6.7: built in.
- Evidence: E5 (rig, IL2CPP Development player, `<scratchpad>/pp/out/stp_1.txt`; the log names "Spatial-Temporal Post-Processing" as the active upscaler)
- Sources: measurements above; com.unity.render-pipelines.universal@17.7.0 Runtime/UniversalRenderPipeline.cs
- Overlaps: PRB-F09 (harness error, solved), urp-upscaling.md (agrees)

### PRB-F15: full-screen triangle vs quad: no difference beyond noise for one full-size pass
- Topics: architecture
- Claim: cost against no custom pass, each variant including one final copy into the camera color:

| Shader | Size | Triangle, ms (range, pairs) | Quad, ms (range, pairs) |
| :----- | :--- | :-------------------------- | :---------------------- |
| trivial | 1080p | +0.066 (+0.059..+0.077, 6) | +0.070 (+0.058..+0.074, 5) |
| heavy | 1080p | +0.226 (+0.216..+0.235, 5) | +0.228 (+0.220..+0.233, 5) |
| trivial | 4K internal | +0.207 (+0.197..+0.219, 5) | +0.212 (+0.207..+0.214, 5) |
| heavy | 4K internal | +0.834 (+0.831..+0.856, 5) | +0.848 (+0.839..+0.853, 5) |

- Reading: the quad's median is 1-6% higher in all four pairs, but every range overlaps. The triangle stays the default: it is built in and was never slower.
- Conditions: the rig and method of PRB-F11. Both variants draw (trivial: identical images; heavy: at most 2 levels apart). Many small passes, such as a bloom pyramid, not measured.
- Applies to: desktop NVIDIA Pascal, D3D12; tile-based GPUs and other vendors not measured.
- Unity 6.7: n/a (custom passes).
- Evidence: E5 (rig, IL2CPP Development player, `<scratchpad>/pp/out/tq_1.txt`, `tq_2.txt`, `chk2_3.txt`)
- Sources: measurements above
- Overlaps: replaces the void triangle note of PRB-F11

## Measured and not measured

- Measured (E5 on the rig): PP1 at 1080p (41 variants) and 4K (27 variants; `-` in the table = not run at 4K); C4 image diff; C1 player exception; allocation per frame; C3 compiles; snippet compiles; which markers carry GPU time; PP2 at 1080p and 4K (F11); visible DoF and the Gamma player (F12); Full Screen Pass merging and MSAA store actions (F13); PP1 at 1440p (F08); STP at 1080p output (F14); triangle vs quad (F15); repros 22 to 26 (26: C2, a scripted Editor check).
- Not measured, and why: STP to a 4K output (the probe window was 1920x1080, and Render Scale above 1 switches the upscaler off, PRB-F14); C2 with an open Inspector window.
- Harness note: per-marker GPU time is unavailable for URP post passes (PRB-F07); PP2 passes open their own command-buffer scopes, so PP2 has per-pass GPU time.

## Rejected
- Using the first-pass PP1 runs (plain rounds) for costs: baselines drifted by 0.05 ms (1080p) and 0.15 ms (4K) within a process; replaced by interleaved A/B.

## Open questions
- DoF visibility in the probe captures: answered by PRB-F10 (the settings blur nothing).
- Why the GPU recorder gets nothing from Render Graph pass-level samplers in a player (PRB-F07): by design or a 17.7 bug? Check on Vulkan and in a Release player with Display Stats.

## Discovered sources
- none

## Bug report drafts

Moved to `../bug-reports.md` (C1-C6).
