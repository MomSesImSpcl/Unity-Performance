# Open questions and contradictions

Collected from the domain reports; each findings file has its own open-questions section with detail.

## Contradictions with existing knowledge (fix candidates; files may be edited on kn67-followup)

- `knowledge/platforms/console.md` L30: raise occupancy for "memory or compute" stalls. AMD (DSK) says
  occupancy hides latency only; it does not help ALU-bound work and can hurt cache-bound work.
- `knowledge/rendering-engine/startup-scene-transitions.md`: PSO marker named `GraphicsPipelineImpl`; the
  6.7 manual names `CreateGraphicsGraphicsPipelineImpl` (U67).
- `knowledge/rendering-engine/gpu-load.md`: async compute tagged [console] only; D3D12 on PC supports it
  too (U67).
- Audit problem lines (research/shaders/audit.md section 4): gpu-load.md L3-5 absolute rankings
  ("biggest lever", "number-one GPU killer", unconditional "prefer shader_feature over multi_compile"),
  xr-shaders.md L7 vs shaders-urp-hlsl.md porting step, gpu-resident-drawer-conditions.md L7 Depth Priming.

## Gaps (from reports)

- Unity 6.7 `[WaveSize]` support; wave ops outside D3D12 (DXC experimental on Vulkan and Metal) (DSK, U67).
- WebGPU shader compile path undocumented (U67).
- No documented groupshared memory limit; meaning of `SystemInfo.computeSubGroupSize` unclear (U67).
- int64 and 64-bit atomics per API unknown; mesh shaders and bindless absent from the 6.7 docs (U67).
- No current Xe2, RDNA4 or RTX 50 game optimization guide found (DSK).
- DSK web figures came through a summarizing fetch tool: recheck any figure before it enters knowledge.
- Which Vulkan buffer-layout flag Unity passes to DXC; DXC's path to Metal; Unity's shipping HLSLcc vs the
  public 2020 snapshot; the shader model Unity's DXC targets and whether it emits `WaveSize` (HLC).
- Core RP `Common.hlsl` defines `WaveReadLaneFirst` as an identity function where wave ops are off (HLC):
  check what that means for code written against it.
- No source quantifies dependent texture chains or live ranges (HLC).
- `shader-build-settings.md` DXC bullet omits that Vulkan, Metal and GL go through FXC plus HLSLcc (HLC).
- `gpu-resident-drawer-conditions.md` says GPU occlusion tests a bounding sphere; 17.7.0 defaults to an
  oriented bounding box (sphere is a "legacy" Rendering Debugger option) (UGS F17). Check the 6.7 manual.
- Possible Unity bug: the GPU Resident Drawer depth-pyramid kernel drops its groupshared barriers on
  WebGPU (UGS open questions). Confirm by a probe before any bug report.
- Not covered by UGS: HDRP compute (exposure histogram, light lists), VFX Graph sorting, GTAO internals,
  light cookies, Sub Graph and texture-node code generation, SH lighting. FastACos and FastSRGBToLinear
  have no documented error bounds (NUM).
- `authoring/shaders-recipes.md`: "alpha clip disables early depth rejection" is too strong (MOB); the
  audit also flags it as unsourced.
- `rendering-engine/urp-tile-vrs-depth-fetch.md`: "MSAA forces a store" is a Tile-Only restriction, not a
  property of tilers (MOB).
- Depth priming Auto/Forced advice in `gpu-resident-drawer-conditions.md` fits non-mobile only (MOB, audit).
- MOB gaps: unified memory; whether Unity keeps half literals in half; ASTC decode mode; GLES framebuffer
  fetch behaviour; Arm, Adreno and PowerVR PDFs only partly read.
- `measurement/profiling-tools.md` lists Intel GPA as current; Intel marks it end-of-life (2025.1 final) (PRF).
- PRF gaps: GPU Recorder support per platform and in release players (Unity's test skips Windows players,
  UUM-138158), Render Graph merged-pass timing, DXIL and compute listings, Streamline counters; the
  benchmark template is not compiled.
- Core RP `GPUSort` may give wrong results for counts that are not a power of two (ALG, source reading):
  confirm with a Unity probe before any bug report or knowledge claim.
- How HLSLcc and the Metal backend treat `globallycoherent`; hidden counter behaviour on Metal and Vulkan;
  the Decoupled Fallback paper (SPAA 2025) unread (ALG).
- More fix candidates (W1, W2, NUM): `authoring/shaders-shader-graph.md` (Branch node never skips work,
  UGS-F20; "a Boolean keyword doubles variants", UGS-F21); `platforms/xr-multiview-tiles.md` (Render Graph
  sets memoryless automatically, MOB-F03); `rendering-engine/urp-settings.md` (framebuffer fetch on D3D12
  is Windows on Arm only, U67-F22); `platforms/mobile.md` ("compute shaders, which many mobile GPUs
  lack"); `vfx/vfx-data-assets-hlsl.md` L29 (GLES 3.1 for compute, U67-F17); `gpu-load.md` "per vertex or
  via a LUT" unconditional (NUM-F32, F33); `vfx/compute-particles-baked-vertex-animation.md` XorShift seed
  needs a hash first (NUM-F07, F08); HLC-F13's `frac` fix is only partial (NUM).
- NUM gaps: Persson 2013 deck unread (bot check); Enhanced Sphere Tracing abstract only; real fp16
  transcendental rounding on GPUs; no GPU runs.
- Reviewer (4274c75): Shader Precision Model value is "Unified" on the 6.7 Player settings page while the
  16-bit manual page says "Uniform"; topics use "Unified". Outside-category lines still to fix later:
  `gpu-load.md` L5, L13, L15; `console.md` L31; `shaders-recipes.md` L28; `gpu-resident-drawer-conditions.md`
  L7; `mobile.md` L33; `vfx-data-assets-hlsl.md` L29.
- PRB (85bd260, E4/E5 on 6000.7.1f1): two Unity bug candidates now confirmed, for Mark to decide on a
  report: core RP `GPUSort` mis-sorts non-power-of-two counts above one group and odd counts (GPU run,
  GTX 1080 Ti, D3D12; PRB-F08); the GPU Resident Drawer depth-pyramid kernel has no workgroup barriers in
  its WebGPU output (PRB-F09). Unverified: `UNITY_OUT_OF_BOUNDS_BRANCH` on Vulkan (PRB-F05).
- PRB2 (f926306, E4 on 6000.7.1f1) answered: `[WaveSize]` (needs SM 6.6, only via `require
  int64bufferatomics`; Vulkan drops it), DXC Vulkan layout (`-fvk-use-dx-layout`, HLSL 2018),
  `WaveReadLaneFirst` (DXC intrinsic, FXC/HLSLcc identity), 64-bit atomics per API, OOB branch on Vulkan
  (confirmed), half literals (no difference), `computeSubGroupSize` and GPU Recorder (GTX 1080 Ti only; 0 in
  release players). Still open: other `require` features that lift SM 6.6; ASTC decode mode at runtime (player
  strings only, needs a device capture); `computeSubGroupSize` on AMD, Intel, mobile, Metal.
- PRB2-F09 (2026-12-23, E4; 6000.7.1f1 Web player, Chrome 159 headless, GTX 1080 Ti): the depth-pyramid race shows
  on WebGPU, 6 of 2000 frames wrong (mips 2 and 3); S2 and `web-graphics.md` updated. Still open: other GPUs and browsers.
