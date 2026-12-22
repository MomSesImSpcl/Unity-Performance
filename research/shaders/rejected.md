# Rejected and unsupported techniques and claims

Left out of the knowledge files, with the reason and the findings domain (details in `findings/<ID>.md`).

## Universal claims

- "Use `half` instead of `float`" / "`half` is faster": `half` is `float` on desktop unless Shader Precision Model is Uniform; gain only where the driver honours min precision or native 16-bit is on (U67, HLC).
- "FP16 is always faster": NVIDIA states equal FP16 and FP32 rate on Ampere, where conversions can lose (DSK).
- "Avoid `sqrt`, `log`, `exp`, `sin`, `cos`": cost depends on the GPU's special-function throughput; keep only as an ALU-bound remedy (U67).
- "Use a uniform buffer instead of a structured buffer": helps same-address access; divergent indexing can serialize on some GPUs (U67).
- "Always maximize occupancy" / "higher occupancy is always better": not for ALU-bound or cache-thrashing work, nor an issue-limited SM (DSK, PRF).
- One best thread-group size: vendors differ (DSK).
- "Never use more than 64 threads": Arm-only guidance (MOB).
- "`[unroll]` is always faster": drivers apply cost limits; forced unrolling raises register pressure (HLC).
- "Branchless / `[flatten]` is always faster": depends on coherence and side length; if-conversion turns guarded reads into real ones (HLC).
- "Polynomial approximations are always faster than the intrinsic": modest gain at best in Lagarde's counts, and many shaders are not ALU-bound (NUM).
- "Use `precise` everywhere to be safe": blocks fusion and reordering and costs instructions; use it for invariance only (HLC).
- "Manual front-to-back sorting is unnecessary": only newer Mali prepass and PowerVR HSR (MOB).
- "Replace `x / y` with `x * rcp(y)` for speed": fast math already permits the reciprocal, `rcp` has a lax tolerance, no consistent gain shown (HLC).
- "Repeated squaring is more precise than `pow`": the reverse in half at y = 64 in CPU emulation; keep only the cost argument (NUM).
- "Lower offline-compiler cycle or instruction count means a faster frame": ignores the bound unit, caches, overdraw and clocks (PRF).
- FPS as the A/B metric: non-linear and capped by VSync; use GPU ms (PRF).

## Source tweaks the compiler already does

- Writing `mad()` by hand: compilers contract `a*b+c` under fast math; it matters only in `precise` code (HLC).
- Hoisting invariants, folding constants, removing common subexpressions by hand: FXC/DXC, spirv-opt and Mesa NIR do it (HLC).

## Wrong or unsafe assumptions about Unity and APIs

- `#pragma target 6.x`: not a valid value in 6.7; SM6 features come from `require` and `UNITY_DEVICE_SUPPORTS_*` keywords (U67).
- Wave intrinsics in vertex or fragment shaders through core RP: enabled in compute only; raw intrinsics elsewhere are outside the supported path, unverified (U67).
- DXC for Vulkan or Metal in production: the 6.7 manual calls it experimental (U67).
- `GraphicsFence` for CPU-GPU synchronization: `CPUSynchronisation` is not supported; use `AsyncGPUReadback` (U67).
- "`UNITY_CAN_COMPILE_TESSELLATION` is D3D11 only": stale manual wording; it says the syntax compiles, not that the device runs it (U67).
- "Shader Graph's Switch node skips unused cases because it emits `[branch]`": cases are computed before the call (UGS).
- "Unity ships wave reductions in its URP/core kernels by default": not in 17.7.0 (UGS).
- "`frac(t * f)` fixes long-running time precision": keeps `sin` in range but does not restore bits lost in `t * f` (NUM).
- "Omit group barriers when the group fits one wave": non-portable, minor gain (HLC).
- "Compile and show code gives the instruction count the GPU runs": the driver recompiles DXBC or SPIR-V (PRF).

## CUDA-only

- Persistent L2 hints, asynchronous copy, register cap flag, CUDA occupancy API: no HLSL equivalent (DSK).

## API-only or engine-owned: Unity does not expose it

- Root signature, descriptor, heap and ResourceBarrier-flag advice: engine-owned, not user rules (DSK).
- Vertex NaN culling, fast geometry path, mesh shaders, ROV: no Unity evidence in that domain (DSK).
- Long vectors, Linear Algebra Matrix, cooperative vectors/matrix, work graphs, `ResourceDescriptorHeap`: proposal or D3D12-only, no Unity 6.7 API (HLC).
- Qualcomm combined-image-sampler 2-5% fill-rate figure: a Vulkan API choice (MOB).

## Unportable algorithms

- Persistent threads with spin queues or a fused global barrier: no occupancy query, no cross-API forward-progress guarantee (ALG).
- OneSweep or decoupled look-back as the default scan or sort: fails or hangs on Apple and Arm in the cited tests; D3D12-only with a reduce-then-scan fallback (ALG).
- Copying Meta Quest-only light math as a general rule: Unity marks it verified on Quest only; kept as a conditional principle (UGS).

## Outdated or not targeted

- "Add a depth prepass to cut overdraw" carried over to mobile: contradicts Arm and PowerVR (MOB).
- "Do not use lowp/fixed": lowp is FP16 on Mali, Rogue and Volcanic; no separate Unity benefit; SGX-only advice (MOB).
- PowerVR Series5 half-rate, swizzle and branch-to-texture-read penalties: hardware not targeted (MOB).
- Arm's "vectorise for Midgard" as general: Bifrost and later are scalar; only the FP16 pairing note kept (MOB).
- Intel GPA as a current tool: end-of-life (PRF).
- GPU Gems 2 and 3 timings as current guidance: 2005-2007 hardware; principles kept, figures not (ALG).
- Intel GPA cookbook CPU-side tips (normalize on CPU, drop attenuation): content change, not a shader rule (DSK).

## Unsupported or wrong figures

- Intel "keep SLM below 73 B per lane" as a general limit: Xe-LP only, kept conditional (DSK).
- AMD 50% speedup from 48 to 32 VGPRs: platform unnamed (DSK).
- "D24S8 instead of D32S8 saves 20% memory" (Android page): varies by GPU (MOB).
- Unity optimize-shaders "mobile notes" returned by a fetch summariser: not page text (MOB).
- Levien's "about 1.5x faster than tree reduction": no hardware or size (ALG).
- GPUSorting benchmark charts: images not read, no figures taken (ALG).
- Decoupled Fallback paper claims (Apple M1 Max, M3 under Dawn): seen only in a search summary (ALG).
- Drobot header errors for `fastRcpNR0-2` and `fastSqrtNR0`: measured maxima 6-13x larger in CPU emulation; rsqrt figures stand (NUM).
- Drobot `atanFast4` "about 7e-5 rad": measured 1.5e-3 (NUM).
- Unity `FastATanPos` "max absolute error 1.3e-3": approximate only; measured 1.35e-3 (NUM).
- Persson 2013 deck beyond its recap in the 2014 deck: not opened (NUM).

## Unavailable in Unity 6.7

As a findings file marks them; absence claims rest on the docs or source searched.

- Mesh and amplification shaders, bindless resources: no manual page, pragma or `SystemInfo` query (U67-F27).
- Occupancy or wave-size control from HLSL, Intel GRF mode (DSK-F02, DSK-F32).
- Persistent-thread work queues and forward-progress-dependent spin waits (ALG-F04, ALG-F20).
- Metal raster order groups, imageblocks, tile shaders; `VK_EXT_shader_tile_image`, rasterization-order attachment access, explicit subpass dependencies, per-tile dispatch, user function or specialisation constants (MOB-F38, MOB-F26).
- Forcing Adreno binned or direct mode: only workload shape (MOB-F34).
- URP on-tile rendering (Tile-Only Mode) on WebGL (MOB-F39).
- Wave ops, native 16-bit and other SM6 features on the FXC path, D3D11 and WebGPU (U67-F01, U67-F19).
- Async compute outside D3D12 and consoles (U67-F09); CPU-side `GraphicsFence` synchronization (U67-F10).
- `#pragma target 6.x` (U67-F03).
