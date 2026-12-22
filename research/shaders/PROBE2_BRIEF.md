# Brief for the round-2 probe agent (PR2)

Owner request (2026-12-22): run probes for the questions left open in PR #103. Write
`research/shaders/findings/PRB2.md` in the findings format of `research/shaders/README.md` (IDs PRB2-F01 ...),
one finding per probe below: confirmed, refuted or inconclusive, with the evidence level (E4 generated code,
E5 measured or run on this machine) and the exact Unity version, API, compiler and GPU (from `SystemInfo`).
Keep a short progress section at the top and commit after each probe so a fresh agent can resume.

Context to read first: `research/shaders/findings/PRB.md` (method, the internal compile API that worked in
6.7, the PRB project), `research/shaders/findings/GAP.md` (the "needs probe" rows and the findings they cite).

## Shared machine rules (mandatory)

Same as `research/shaders/PROBE_BRIEF.md` "Shared machine rules", with your own slot line text
`- shader session: PR2 round-2 probes (since <UTC>)` (the coordinator adds it; remove exactly that line when
done or stopped) and your own project folder
`C:\Users\herdt\AppData\Local\Temp\claude\s\891347701769\scratchpad\prb2\Project` (you may copy scripts
from the PRB project; do not change the PRB project). CPU lock with the fairness rule for every Editor run
and every player build. Check `get_usage` before each block; stop cleanly at 95% of the 5-hour window.
Commit only `research/shaders/findings/PRB2.md` (`-- research/shaders/findings/PRB2.md`), never push. Kill
only processes you started, by id.

## A. Compile-only (Editor, generated code)

1. `[WaveSize(32)]` on a compute kernel with `#pragma use_dxc` (and with a `UNITY_DEVICE_SUPPORTS_WAVE_*`
   keyword): does it compile for D3D12, Vulkan, Metal; DXIL shader model and wave-size metadata; error text
   where rejected.
2. DXC Vulkan buffer layout: a cbuffer and a StructuredBuffer whose layouts differ between DX layout and
   relaxed std430 (for example `float2 a; float3 b;`, `float3 a; float b;` in a cbuffer, `float c[4];` in a
   cbuffer) under `use_dxc` for Vulkan: member offsets and array strides in the SPIR-V. Name which layout
   rule Unity's arguments produce. Also one HLSL 2021 construct (a template function) under `use_dxc`:
   accepted or error.
3. With Core RP `Common.hlsl` included and a wave keyword on under DXC: does `WaveReadLaneFirst(x)` compile
   to the wave intrinsic (DXIL `waveReadLaneFirst`, SPIR-V `OpGroupNonUniformBroadcastFirst`) or to Core RP's
   identity function?
4. 64-bit atomics: `InterlockedAdd`/`InterlockedMax` on `RWStructuredBuffer<uint64_t>` and on a
   `RWByteAddressBuffer` 64-bit method, with the matching `#pragma require` if one exists, under `use_dxc`
   for D3D12, Vulkan, Metal: accepted, the generated instruction, or the error.
5. `UNITY_OUT_OF_BOUNDS_BRANCH` on Vulkan: expansion and whether the guarded read stays inside a branch in
   the SPIR-V (HLSLcc path and `use_dxc` path).
6. Half literals on mobile targets (GLES3, Vulkan Android, Metal iOS) with Core RP included: `half x = 0.5h`,
   `half x = 0.5`, `(half)0.5`: precision qualifiers in the output, and any float-to-half conversion added.

## B. Runtime on this machine (Editor batch mode with a graphics device, then Windows players)

7. Per graphics API (`-force-d3d11`, `-force-d3d12`, `-force-vulkan`): `SystemInfo.computeSubGroupSize`,
   `supportsGpuRecorder`, `supportsAsyncCompute`, `supportsComputeShaders`, plus `WaveGetLaneCount()` read
   back from a kernel where wave ops compile. Then one Windows development player and one release player
   (D3D12): `supportsGpuRecorder` and whether a `Recorder` with GPU timing returns non-zero GPU time.

## C. Binary scan (read-only, installed Editor files)

8. ASTC decode mode: scan the 6000.7.1f1 Android player libraries under the Editor's
   `PlaybackEngines\AndroidPlayer` for the strings `VK_EXT_astc_decode_mode`,
   `GL_EXT_texture_compression_astc_decode_mode` and related names. Report it as presence of the strings
   only (E2-style evidence), not runtime use; no Android device is available.

## D. WebGPU run, time-boxed to 60 minutes of agent time after A-C

9. Whether the missing barriers in the GPU Resident Drawer depth-pyramid kernel (PRB-F09) give a wrong result
   on a real WebGPU device: a Web player (WebGPU graphics API) that dispatches a copy of
   `OccluderDepthPyramidKernels.compute` kernel `OccluderDepthDownscale` (copy only inside your scratch
   project) on a known depth pattern, reads it back and compares with a CPU reference; run many frames.
   Serve the build locally from a scratch folder and open it in the built-in browser if it supports WebGPU
   (check `navigator.gpu` first); otherwise inconclusive. A run with no difference is "not observed in N runs",
   never "no race". If a wrong result is shown, also add one line to the S2 entry in
   `research/shaders/bug-reports.md` (and commit that file too).

Report in at most 200 words: per probe the result and evidence level, and your last commit hash.

## Rule change (Mark, 2026-12-22, during PR2)

The "Lock v2, adaptive rounds, no Mono players" section of `checkpoint-rules.md` replaces the CPU lock and
lock fairness rules: compiles and builds take `build1.lock` or `build2.lock` while `cpu.lock` is absent;
timed blocks take `cpu.lock` and wait for both build locks to clear; 20 s gap after any release. Windows
players for probe 7 are IL2CPP (no Mono players). Unity slots are 4.
