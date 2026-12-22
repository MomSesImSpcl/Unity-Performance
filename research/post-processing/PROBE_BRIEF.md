# Brief for post-processing probe agents (PP1, PP2)

You measure GPU costs of post-processing for the Unity-Performance plugin. Mark approved both batches
(2026-12-22 ~22:00Z). You write one findings file; the coordinator turns results into knowledge.

## Rules (read in full first)

1. `C:\Users\herdt\AppData\Local\Temp\claude\s\570657354667\scratchpad\checkpoint-rules.md`, all of it; the LAST
   section "Lock v2, adaptive rounds, no Mono players" replaces the older lock sections. Timed blocks (GPU timer
   queries included) take the exclusive `cpu.lock` and wait for build seats to empty; builds, imports and shader
   compiles take `build1.lock` or `build2.lock`; 20 s gap after any release. Your progress file task id: `postfx-PP`.
2. Unity slot: the coordinator tells you a slot is yours. Add your line to
   `C:\Users\herdt\AppData\Local\Temp\claude\s\570657354667\scratchpad\probes67\slots.md`
   (`- postfx session: PP1/PP2 post-processing GPU probes (since <UTC>)`) and remove it when you stop.
3. `research/post-processing/README.md` for evidence levels and findings format.
4. Usage: check `mcp__ccd_session_mgmt__get_usage` before each build and timed block; at 95% of the 5-hour window
   save, commit, release locks, kill your processes and stop with a resumable report.

## Setup

- Editor `C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe`, URP 17.7.0. Players: IL2CPP Development
  (never Mono), Windows x64, Direct3D 12, windowed. Never touch Retro Store or other real projects.
- Project: copy `C:\Users\herdt\AppData\Local\Temp\claude\s\570657354667\scratchpad\probes67\v45b\pa` (Assets,
  Packages, ProjectSettings only; its `V45bHeavy.unity` is the Forward+ scene with 3,600 lit objects and its
  `V45bGpu.cs` / `V45bGpuBuild.cs` are the proven harness) into a new folder
  `C:\Users\herdt\AppData\Local\Temp\claude\s\322460757910\scratchpad\pp\proj`. Reimport under a build lock.
  In repo text write `<scratchpad>/pp/...`.
- Timing method (V45-F15): per variant settle 200 frames, then adaptive runs of 300 frames of `FrameTimingManager`
  GPU frame time (median of run medians; stop early once the spread is tight per the rules), then 300 frames of GPU
  time per render marker with `ProfilerRecorder` and `ProfilerRecorderOptions.GpuRecorder` (check
  `SystemInfo.supportsGpuRecorder`). Find the URP 17.7 post pass marker names in the local source
  (`...\BuiltInPackages\com.unity.render-pipelines.universal`, `ProfilingSampler` / `URPProfileId` / pass names).
  PRF-F01: the TAA marker and the Bloom/DoF sub-stage markers are VerbosityAdvanced and record no GPU time:
  time Bloom and DoF by their top markers, and TAA (and anything without a GPU marker) by the FrameTimingManager
  difference against the same process's baseline. Log GPU name, driver (`SystemInfo.graphicsDeviceVersion`), API, resolution, Render Scale, HDR precision, load
  before each block, exceptions. Variants switch by script (Volume overrides, URP Asset copies, camera settings) in
  one process where possible; keep a no-post baseline in every process.
- Resolutions: 1920x1080, 2560x1440 and 3840x2160 internal pixels. If the monitor cannot hold the window, use a
  smaller window and Render Scale (supersampling), and record both window size and Render Scale.

## PP1: URP built-in effect costs

Per resolution, GPU frame time and each post marker:
- Baselines: camera post-processing off; on with no active override; on with Tonemapping only.
- Bloom: Gaussian with High Quality Filtering off and on; Dual; Kawase; Downscale Half and Quarter; Max Iterations
  default and lower.
- Depth of Field: Gaussian (High Quality Sampling off, on); Bokeh default and a cheaper setting.
- Motion Blur: Camera Only at Low, Medium, High (rotate the camera so it blurs).
- Anti-aliasing: FXAA, SMAA Low and High, TAA; STP (Scaling Mode Upscaling, Render Scale 1 and 0.67).
- Color: Grading Mode Low and High Dynamic Range; LUT size 16, 32, 64; whether the LUT pass runs every frame.
- HDR Precision 32 vs 64 bit with Bloom plus Tonemapping on.
- UberPost extras one at a time: Vignette, Chromatic Aberration, Film Grain, Lens Distortion; Panini Projection.
- Opaque Texture on (Copy Color) with Opaque Downsampling None and 4x Bilinear; Depth Texture on (Copy Depth).
- Full Screen Pass Renderer Feature with a trivial material: Requirements None, Color, Everything.

## PP2: custom technique A/B (custom renderer feature, own shaders)

Write small original shaders and one Render Graph renderer feature. Same timing method, 1080p and 4K:
1. Separable Gaussian of matched sigma: 9 discrete taps per axis vs 5 bilinear-paired taps per axis; full and half
   resolution; RGBA16F vs B10G11R11 intermediate. Check the images match (max abs difference).
2. Background blur of similar visual radius: separable Gaussian at half resolution vs dual filter (4 down, 4 up)
   vs Kawase (5 passes).
3. Compute vs fragment: a 15-tap separable Gaussian as two fragment passes vs two compute passes with a
   groupshared tile and halo vs compute without groupshared.
4. Full-screen triangle (`DrawProcedural`, 3 vertices) vs a two-triangle quad, for a trivial and a heavy pass.
5. Format chain: four copy passes at 4K in RGBA8, B10G11R11, RGBA16F and RGBA32F.
6. Fusion: vignette, grain and chromatic aberration as three passes vs one fused pass.

## PP3: behaviour and compile checks (possible bugs; no timing)

1. Kawase bloom: the blend uses `Scatter` while the fifth-tap condition uses `KawaseScatter` (URS open question).
   Image diff at Scatter 0.998 vs 1.0: is there a visible discontinuity?
2. `TemporalAA.hlsl` line 14 has `else` without `#` inside `#if UNITY_NO_LINEAR_COLORSPACE`: build a player in
   Gamma color space with TAA on; does the shader compile, and what does TAA render?
3. URP custom post-processing template (`NewPostProcessRendererFeature.cs.txt`): with no material assigned, does
   disposing the feature (domain reload, renderer data change, player quit) throw a NullReferenceException?
4. Full Screen Pass Renderer Feature with Fetch Color Buffer on: in the Render Graph Viewer, does "Copy Color Full
   Screen" merge with the full-screen pass, and how many passes and textures does it add?
5. Bokeh DoF rebuilds its kernel only when a GetHashCode-based key changes (URR-F39): change blade count and
   curvature at runtime; does the image follow?
6. Does setting shaderKeywords = null on post materials every frame allocate managed memory (URR)? Read
   GC.GetAllocatedBytesForCurrentThread around one rendered frame with post on, Bloom and DoF active.
7. MSAA 4x with Bloom or DoF on: in the Render Graph Viewer, are the MSAA color samples stored (Store) or only
   resolved (Resolve) before post (URR-F09 compiler logic)?
8. Compile every code snippet in `knowledge/post-processing/*.md` as it stands when you reach this item (fenced blocks and inline HLSL or C# expressions, e.g. the `TAP` macro in separable-gaussian.md, `SAMPLE_TEXTURE2D_LOD(...)` in blur-backgrounds-ui.md, `resetHistory` in temporal-aa-upscaling.md): wrap each in the smallest shader or script that includes the URP 17.7 headers it needs, compile for D3D12 (and Vulkan if the Editor has the module), and record file, snippet, result and any fix needed. Do not edit the topics.
Bug candidates C1-C5 are listed in `research/post-processing/bug-reports.md`. A confirmed one gets an isolated repro project in `C:\Unity Projects\Bug Repros\` at the next free number (22 onward; only Assets, Packages, ProjectSettings; steps in `Assets/README.txt`), built from a fresh project, not from `pp\proj`. Write the draft report text into findings/PRB.md; the coordinator moves it to bug-reports.md.

## Output

- `research/post-processing/findings/PRB.md` in this worktree, findings format, IDs `PRB-F<nn>`, evidence E5 with
  hardware, driver, API, resolutions, versions and settings named. Commit it by path after each finished variant
  group (`git commit -q -m "research(postfx): PRB progress" -- research/post-processing/findings/PRB.md`). Raw logs
  stay in `<scratchpad>/pp/out/`.
- A Unity bug you hit: stop that line, describe it in PRB.md and tell the coordinator in your report; the coordinator
  decides on an isolated repro.
- Report (at most 300 words): results table, surprises, anything not measured and why, last commit hash.
