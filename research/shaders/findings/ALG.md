# ALG: GPU parallel algorithms for Unity compute shaders

Scope: task file sections 3.L, 4.H and 4.I, retargeted to Unity 6.7 (6000.7, Editor 6000.7.1f1). Reading only:
no shader was compiled, run or timed by this research. Third-party figures keep their hardware, API and
conditions. Unity facts reused from U67, UGS, HLC and DSK are cited by finding id instead of repeated.

## Sources reviewed
- Unity 6.7 Graphics packages 17.7.0 bundled with Editor 6000.7.1f1: `com.unity.render-pipelines.core` `Runtime/Utilities/GPUSort/*.cs`, `Runtime/Utilities/GPUPrefixSum/*.cs`, `Runtime/UnifiedRayTracing/Compute/RadeonRays/{RadixSort.cs,Scan.cs,kernels/*.compute,kernels/bvh2il.hlsl}`; `com.unity.render-pipelines.high-definition` `Runtime/Utilities/GPUSort/GPUSort.compute`, `Runtime/Utilities/GPUPrefixSum/GPUPrefixSum.compute`, `Runtime/RenderPipeline/LineRendering/**` (callers); `com.unity.visualeffectgraph` `Shaders/Sort.compute`, `Shaders/VFXPrefixSum.compute`, `CHANGELOG.md` (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License, RadeonRays kernels carry AMD copyright with MIT or zlib-style permissive headers; status done for the files named)
- Unity 6.7 Scripting API, offline copy in Editor 6000.7.1f1 (`GraphicsBuffer.CopyCount`, `GraphicsBuffer.SetCounterValue`, `GraphicsBuffer.Target.Append`, `.Counter`, `.IndirectArguments`, `ComputeShader.DispatchIndirect`, `Rendering.CommandBuffer.CopyCounterValue`, `ComputeBufferType.Counter`): https://docs.unity3d.com/6000.7/Documentation/ScriptReference/GraphicsBuffer.CopyCount.html (retrieved 2026-12-22; revision 6000.7 LTS; licence Unity Documentation Terms of Use; status done)
- Direct3D 11.3 functional specification (local copy from HLC): https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm (retrieved 2026-12-22; revision archived 11.3; licence not stated, Microsoft; status partial: §5.3.10 append and count buffers, §18.6.13 iterative DispatchIndirect example, constants table)
- GPU Gems 3 ch. 39, Parallel Prefix Sum (Scan) with CUDA: https://developer.nvidia.com/gpugems/gpugems3/part-vi-gpu-computing/chapter-39-parallel-prefix-sum-scan-cuda (retrieved 2026-12-22; revision 2007 book, free online; licence not stated; status done)
- Raph Levien, Prefix sum on portable compute shaders: https://raphlinus.github.io/gpu/2021/11/17/prefix-sum-portable.html (retrieved 2026-12-22; revision 2021-11-17; licence not stated; status done)
- Merrill and Garland, Single-pass Parallel Prefix Scan with Decoupled Look-back, NVIDIA NVR-2016-002: https://research.nvidia.com/publication/2016-03_single-pass-parallel-prefix-scan-decoupled-look-back (retrieved 2026-12-22; revision 2016-03; licence not stated; status done, PDF text via pdftotext)
- b0nes164 GPUPrefixSums: https://github.com/b0nes164/GPUPrefixSums/tree/98d93a4e9ed2f3c8353119515bf9be90a2e137ad (retrieved 2026-12-22; revision 98d93a4; licence MIT; status done for README and `GPUPrefixSumsUnity`)
- b0nes164 GPUSorting: https://github.com/b0nes164/GPUSorting/tree/09a6081d964b682bbb58838b83ab75aebe7f4e05 (retrieved 2026-12-22; revision 09a6081; licence MIT; status done for README and `GPUSortingUnity` shaders; benchmark charts are images and were not read)
- AMD FidelityFX SDK Parallel Sort: https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/tree/c6efa6bf7f2027b3ec94f28578bb5965eabb9e55/sdk/include/FidelityFX/gpu/parallelsort (retrieved 2026-12-22; revision v1.1.4, c6efa6b, clone shared with DSK; licence MIT; status partial: constants, indirect setup, host scheduling)
- Meister, Yoshimura, Kao, GPU Programming Primitives for Computer Graphics, SIGGRAPH Asia 2023 course notes: https://gpuopen.com/download/publications/GPU_Programming_Primitives_for_Computer_Graphics.pdf (retrieved 2026-12-22; revision 2023, doi 10.1145/3610538.3614632; licence © the authors, ACM personal and classroom use; status partial: atomics, ballot scans, output offsets, tree counters, waterfall, persistent threads, linear probing)
- GPU Gems 2 ch. 46, Improved GPU Sorting: https://developer.nvidia.com/gpugems/gpugems2/part-vi-simulation-and-numerical-algorithms/chapter-46-improved-gpu-sorting (retrieved 2026-12-22; revision 2005 book; licence © 2005 NVIDIA, all rights reserved; status done)
- HDRP 17.7.0 line rendering work queue: `<Unity install>/.../com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/LineRendering/Kernels/StageWorkQueue.compute` (retrieved 2026-12-22; licence Unity Companion License; status done)
- Vello compute stages (portability only): https://github.com/linebender/vello/tree/b14c41d4efb5aa1127c8509366185559cbd08720/research/vello_shaders/shader (retrieved 2026-12-22; revision b14c41d; licence Apache-2.0 OR MIT OR Unlicense; status partial: stage list, `shared/bump.wgsl`, `path_count_setup.wgsl`)
- NVIDIA CCCL CUB `block_load.cuh` (concepts only): https://github.com/NVIDIA/cccl/blob/88352debe9e15ef71628bf2006661a01b882f61f/cub/cub/block/block_load.cuh (retrieved 2026-12-22; revision 88352de; licence per-component Apache-2.0 / BSD-style per repository LICENSE; status partial: load algorithm notes)
- Crossref metadata for Sorensen et al. OOPSLA 2021 and Smith, Levien, Owens SPAA 2025 (retrieved 2026-12-22; status metadata and abstract only, see Discovered sources)

## Findings

### ALG-F01: Pick the device-wide scan by its memory traffic: ~4n, ~3n or ~2n
- Topics: algorithms, compute, memory-layout
- Claim: Merrill and Garland count global data movement for scans of n items: scan-then-propagate (recursive block scans plus a uniform add, the GPU Gems 3 design) ~4n; reduce-then-scan (reduce tiles, scan the tile totals, rescan tiles seeded by those totals) ~3n (2n read, n written); chained scan and decoupled look-back ~2n. A large scan is memory-bound, so the in-group scan only has to be cheap enough to hide behind memory.
- Mechanism: each extra pass over the input costs another n reads; inner levels are negligible.
- Conditions: matters for large n (millions); for a few thousand items one group-sized dispatch wins and pass count dominates.
- Applies to: all GPUs; all compute APIs; compute stage.
- Unity 6.7: reduce-then-scan and scan-then-propagate are portable multi-dispatch designs; ~2n designs need cross-group waiting (F03, F04).
- Implementation: kernel 1 writes one total per tile, kernel 2 scans the totals in one group, kernel 3 rescans tiles adding the tile's prefix.
- Correctness: tile totals must use the same tile boundaries in kernels 1 and 3.
- Verify: GPU capture bytes read/written per dispatch; compare with a copy of the same buffer.
- Evidence: E2 (paper §3.2 and Figs. 3-5; CUDA on Tesla M40, K40, C2050).
- Sources: https://research.nvidia.com/publication/2016-03_single-pass-parallel-prefix-scan-decoupled-look-back
- Overlaps: none.

### ALG-F02: In-group scans: Hillis-Steele/Kogge-Stone is O(n log n) work, Blelloch O(n); barriers decide in groupshared
- Topics: algorithms, compute, correctness
- Claim: the naive scan does n log2 n adds and is wrong in place across warps unless double-buffered; Blelloch's up-sweep/down-sweep does 2(n-1) adds and n-1 swaps over 2 log2 n levels with a barrier per level. Unity's own GPUPrefixSum uses Hillis-Steele on 128 lanes with two barriers per step (read, barrier, add, barrier); RadeonRays `BlockScanAdd` uses Blelloch on 256 (UGS-F31).
- Mechanism: in groupshared the cost is barrier count and bank conflicts, not adds; tree strides doubling per level produce up to 16-way conflicts on 16-bank hardware.
- Conditions: Hillis-Steele is fine for group-sized n where depth matters; Blelloch saves work when each thread holds many items. Padding (one slot per bank count) removes tree-stride conflicts at the cost of LDS.
- Applies to: all compute GPUs; compute.
- Unity 6.7: available as is (groupshared, `GroupMemoryBarrierWithGroupSync`); core RP `Threading.hlsl` gives `Group` prefix sums with the same tree (UGS-F04).
- Implementation: read neighbour into a register, barrier, then write; never read and write the same LDS slot between two barriers.
- Correctness: a missing barrier between the read and the write gives silently wrong sums only on some GPUs.
- Verify: CPU reference with all-ones and random input (F14).
- Evidence: E2 (GPU Gems 3 ch. 39, GeForce 8 Series context); E1 (core RP and HDRP 17.7.0 `GPUPrefixSum.compute` `MainPrefixSumOnGroupCommon`).
- Sources: https://developer.nvidia.com/gpugems/gpugems3/part-vi-gpu-computing/chapter-39-parallel-prefix-sum-scan-cuda
- Overlaps: DSK-F13 (bank conflicts) agrees.

### ALG-F03: Decoupled look-back: how it reaches ~2n and what it assumes
- Topics: algorithms, compute, correctness
- Claim: each tile publishes a descriptor: flag X (nothing), A (tile aggregate ready) or P (inclusive prefix ready). A tile sums predecessors' aggregates backwards until it meets a P, so one late tile does not serialize the chain. Tile indices come from an atomic counter, not `SV_GroupID`, so every predecessor has already started; value and flag are written with a fence between them, or packed into one word so one store publishes both. Look-back can be spread over a wave (one predecessor per lane).
- Mechanism: chained scan is bound by inter-core signal latency (paper's example: 490M inputs/s versus an 18B inputs/s memory limit on a Tesla C2050); look-back hides it with redundant reads of aggregates.
- Conditions: safe only with forward progress for running groups and device-scope coherence (F04).
- Applies to: NVIDIA (designed and shipped in CUB); others per F04; compute.
- Unity 6.7: expressible in HLSL (`globallycoherent`, `InterlockedAdd`, `InterlockedExchange`), but GPUPrefixSums' Unity port needs `#pragma use_dxc` plus wave pragmas, so D3D12 only in production (U67-F02).
- Implementation: `InterlockedAdd(_TileCounter[0], 1, tile)` by thread 0; publish `(sum << 2) | FLAG` with one `InterlockedExchange`.
- Correctness: a packed word limits the payload (30 bits for a 2-bit flag); flags must be cleared by a separate dispatch before each scan.
- Verify: stress with many tiles on every target GPU; compare with reduce-then-scan output.
- Evidence: E2 (paper §4; CUB 1.5.2 near memcpy throughput on Tesla M40, ECC off, 32-bit sums; harmonic-mean speedup over Thrust 1.8.2 2.27x across M40, K40, C2050).
- Sources: https://research.nvidia.com/publication/2016-03_single-pass-parallel-prefix-scan-decoupled-look-back
- Overlaps: HLC-F18 (memory model, `globallycoherent`) agrees.

### ALG-F04: Inter-group spin waits are not portable: no forward-progress guarantee, missing device-scope ordering
- Topics: algorithms, correctness, platform
- Claim: the Vulkan specification makes no forward-progress guarantee; Sorensen's group found Apple and Arm GPUs failing it, so it cannot be a core Vulkan property. Metal's `threadgroup_barrier(mem_device)` has workgroup scope and Metal lacks acquire/release atomics, so look-back on Metal works only if the payload fits in one 32-bit word; WebGPU inherits this. On an AMD RX 5700 XT (Windows, Vulkan) the atomics-based variants failed while a barrier-and-coherent-buffer variant ran at about 48 G elements/s (memcpy speed). FXC's uniformity analysis rejected a DX12 shader with uniform control flow.
- Mechanism: a group spinning on a flag can occupy the slots the producing group needs; without device-scope release/acquire the flag can be seen before the data.
- Conditions: any loop that waits for another group's write: decoupled look-back, OneSweep, persistent-thread queues, global barriers.
- Applies to: Apple, Arm Mali (failures reported), mobile generally, WebGPU, Metal; desktop D3D12/Vulkan usually works but driver bugs exist.
- Unity 6.7: Unity's own RadeonRays kernels `#define globallycoherent` away on Metal, PSSL and WebGPU (F11); treat spin waits as unsupported in shipping cross-platform code.
- Implementation: multi-dispatch (F01) or a bounded spin with fallback (F05).
- Correctness: failure modes are a GPU hang (TDR, device lost) or silently wrong output, often on one vendor only.
- Verify: run the kernel with many more groups than fit on the GPU, on Apple and Android devices.
- Evidence: E2 (Levien's tests; Sorensen et al. cited there); E1 (Unity 17.7.0 RadeonRays source).
- Sources: https://raphlinus.github.io/gpu/2021/11/17/prefix-sum-portable.html
- Overlaps: HLC-F18 flags the deadlock risk; agrees.

### ALG-F05: Decoupled fallback bounds the spin and recomputes the stalled predecessor
- Topics: algorithms, correctness, compute
- Claim: GPUPrefixSums' "decoupled fallback" spins a fixed count (4 polls in the Unity port), then the waiting group reduces the stalled predecessor's tile from the input itself and publishes it with `InterlockedMax`, so several fallback groups agree on one value (flag order X < A < P makes max safe). The author reports promising results on Apple M GPUs and says current work moved to Vello. GPUSorting's OneSweep has no fallback; its experimental ForwardSweep adds one.
- Mechanism: progress no longer depends on the scheduler running the predecessor; it costs redundant reads.
- Conditions: helps where look-back would hang; on a stalling GPU each fallback rereads a tile, so throughput can fall below reduce-then-scan.
- Applies to: wave-capable GPUs (the port uses wave ops); tested on wave sizes 4, 16, 32 and 64 only.
- Unity 6.7: the port requires `#pragma use_dxc`, `#pragma require wavebasic` and `waveballot`: D3D12 in production, experimental elsewhere (U67-F02).
- Implementation: transferable principle: never wait unboundedly; after N polls, do the predecessor's work.
- Correctness: experimental; no conformance data across mobile drivers.
- Verify: compare with reduce-then-scan on each target; count fallbacks in a debug counter.
- Evidence: E1 (source read at 98d93a4); E0 for portability (author's claim, not measured here).
- Sources: https://github.com/b0nes164/GPUPrefixSums/tree/98d93a4e9ed2f3c8353119515bf9be90a2e137ad (MIT)
- Overlaps: none.

### ALG-F06: Unity ships GPUPrefixSum: hierarchical scan with GPU-generated indirect args
- Topics: algorithms, compute, unity-compat
- Claim: core RP 17.7.0 `UnityEngine.Rendering.GPUPrefixSum` scans `uint` inclusively or exclusively, with a CPU count (`DispatchDirect`) or a count read from a GPU buffer (`DispatchIndirect`). A 1-thread kernel computes level offsets and writes per-level dispatch args; then each level runs a 128-thread Hillis-Steele group scan, extracts group totals, and resolves parents downward, all by `DispatchCompute(..., argsBuffer, offset)`. Kernels live in HDRP (`GPUPrefixSum.compute`), `#pragma only_renderers d3d11 playstation xboxone xboxseries vulkan metal switch switch2`: no GLES3, GLCore or WebGPU. HDRP line rendering is the only caller.
- Mechanism: scan-then-propagate (~4n, F01); unused levels get zero-size dispatches, so the command list is fixed while n stays on the GPU.
- Conditions: convenient where HDRP is installed; URP projects must supply the compute asset themselves.
- Applies to: listed renderers; compute.
- Unity 6.7: available as is (public API; `SystemResources.computeAsset`).
- Implementation: model for any GPU-sized workload: write args on the GPU, dispatch indirectly, let empty levels no-op.
- Correctness: a source comment says a ternary that read invalid indices crashed some GPUs, so guarded reads use `if` (UGS-F32 macro covers Metal).
- Verify: compare with a CPU scan for counts around multiples of 128.
- Evidence: E1 (core RP 17.7.0 `GPUPrefixSum.cs`, `GPUPrefixSum.Data.cs`; HDRP 17.7.0 `GPUPrefixSum.compute`).
- Sources: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Utilities/GPUPrefixSum/GPUPrefixSum.cs`
- Overlaps: DSK-F17 noted the utility exists; none for the design.

### ALG-F07: Unity ships GPUSort: a bitonic key-value sort with O(log² n) dispatches
- Topics: algorithms, compute, unity-compat
- Claim: core RP 17.7.0 `UnityEngine.Rendering.GPUSort` sorts `uint` key-value pairs with a bitonic merge sort: one 1024-thread group sorts 2048 pairs in groupshared (16 KB), then each doubling of the merge height runs a global flip dispatch plus global disperse dispatches until the step fits a group, then one local disperse. Stage selection uses four local keywords set per dispatch. Order is descending (swap when `key0 < key1`). Kernel in HDRP, same `only_renderers` list as F06.
- Mechanism: data-independent compare network; each global step reads and writes every pair once.
- Conditions: fine for tens of thousands of keys; global passes grow with log² n, so large n favours radix sort (F09).
- Applies to: GPUs with 1024-thread groups; listed renderers; compute.
- Unity 6.7: available as is; check `SystemInfo.maxComputeWorkGroupSize` before relying on 1024 threads.
- Implementation: pad to a power of two with sentinel keys (0 sorts last in descending order).
- Correctness: read from source, not run: the in-group bounds test uses the thread index without the group offset and odd counts zero the last element; treat non-power-of-two counts as unsupported until tested.
- Verify: CPU sort reference for n = 2047, 2048, 2049, 3000 and powers of two.
- Evidence: E1 (core RP 17.7.0 `GPUSort.cs`; HDRP 17.7.0 `GPUSort.compute`); E0 for the bounds caveat.
- Sources: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/Utilities/GPUSort/GPUSort.compute`
- Overlaps: none.

### ALG-F08: VFX Graph's particle sort: LDS bitonic blocks, then merge passes by binary search; runs on GLES3 and WebGPU
- Topics: algorithms, compute, platform
- Claim: VFX Graph 17.7.0 `Sort.compute` sorts float keys with uint values: kernels sort 128 to 4096 elements per group in groupshared with a bitonic network, then `MergePass` kernels (64 threads) merge pairs of sorted runs, each thread finding its output element by a binary search over the two runs (O(log run length)). Ties break on value, so output is deterministic. `only_renderers` includes glcore, gles3 and webgpu. On Metal it uses an alternate bitonic network because the 128 kernel misbehaved (cause not identified; changelog case 1126095).
- Mechanism: merge by co-rank search needs no atomics or cross-group waits; one dispatch per doubling.
- Conditions: suits capacities up to a few tens of thousands; deeper merges add dispatches.
- Applies to: all Unity compute targets; compute.
- Unity 6.7: available as is (internal to VFX Graph); the pattern is reusable.
- Implementation: sort fixed blocks in LDS, then merge; give every key a unique tie-breaker.
- Correctness: identical keys without a tie-breaker make merge outputs depend on search details; keep the value tie-break.
- Verify: CPU reference sort on random and duplicate-heavy keys.
- Evidence: E1 (VFX Graph 17.7.0 `Shaders/Sort.compute`, `CHANGELOG.md`).
- Sources: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.visualeffectgraph/Shaders/Sort.compute`
- Overlaps: `vfx/compute-particles-baked-vertex-animation.md` has no sorting; none.

### ALG-F09: Radix sort: reduce-then-scan per digit is the portable form; OneSweep trades portability for passes
- Topics: algorithms, compute, platform
- Claim: per digit pass, reduce-then-scan sorts (FidelityFX, RadeonRays in Unity, GPUSorting `DeviceRadixSort`) count digits per tile, scan the counts, then reread keys to rank and scatter. OneSweep builds all digit histograms in one pass, then each pass ranks and scatters once using a chained scan with look-back over 256 bins. The author: OneSweep "tends to run on anything that is not mobile, a software rasterizer, or Apple"; use DeviceRadixSort when portability matters. Digit width trades passes for LDS: 4 bits (16 bins, 8 passes for 32-bit keys; FidelityFX, RadeonRays) or 8 bits (256 bins, 4 passes; GPUSorting, 15 keys per thread, 3840 per tile).
- Mechanism: fewer key reads per pass; wider digits mean bigger per-wave histograms.
- Conditions: radix wins for large n of fixed-width keys; small n pays fixed per-pass dispatch cost.
- Applies to: wave-capable GPUs for GPUSorting (use_dxc); groupshared-only for RadeonRays/FidelityFX-style.
- Unity 6.7: RadeonRays radix sort is internal (excluded on WebGPU); no public radix sort; GPUSorting's Unity port needs DXC (D3D12).
- Implementation: start from a 4-bit reduce-then-scan with groupshared histograms; ping-pong two buffers.
- Correctness: OneSweep's look-back loop is unbounded (F04).
- Verify: CPU sort reference; GPU time per pass.
- Evidence: E1 (source at 09a6081, c6efa6b; Unity 17.7.0 `RadixSort.cs`); E0 for the OneSweep portability rule (author's statement).
- Sources: https://github.com/b0nes164/GPUSorting/tree/09a6081d964b682bbb58838b83ab75aebe7f4e05 (MIT)
- Overlaps: DSK-F17 (FidelityFX structure), UGS-F31 (RadeonRays) agree.

### ALG-F10: Sort floats and signed ints as uints with an order-preserving bit flip
- Topics: algorithms, correctness
- Claim: radix and integer compare networks sort IEEE floats correctly after flipping all bits of negatives and only the sign bit of positives; signed ints after flipping the sign bit. GPUSorting applies this on load and undoes it on store (credited to Herf).
- Mechanism: two's-complement-like ordering of the float bit pattern.
- Conditions: needed whenever keys can be negative; free (one xor).
- Applies to: all; any stage.
- Unity 6.7: available as is (`asuint`, `asfloat`).
- Implementation: `uint k = asuint(f); k ^= (k >> 31) ? 0xFFFFFFFFu : 0x80000000u;`
- Correctness: -0 sorts before +0; NaNs sort beyond the infinities by payload; for depth sorting, NaN keys usually mean a bug upstream.
- Verify: CPU sort of the same floats including -0, denormals and infinities.
- Evidence: E1 (GPUSorting `SortCommon.hlsl` `FloatToUint`, `IntToUint`).
- Sources: https://github.com/b0nes164/GPUSorting/tree/09a6081d964b682bbb58838b83ab75aebe7f4e05 (MIT)
- Overlaps: none.

### ALG-F11: Cross-group data without spinning: last arriver continues, atomics replace `globallycoherent` on Metal
- Topics: algorithms, correctness, platform
- Claim: Unity's RadeonRays BVH build refits bottom-up with no waiting: each thread that finishes a node does `InterlockedExchange(flag, 1)` on its parent; the first arriver stops, the second (seeing 1) computes the parent and climbs. On PSSL, Metal and WebGPU the kernels `#define globallycoherent` to nothing ("not supported", a TODO says the shader may fail) and, in `build_hlbvh`, switch to atomics for the shared data: writes by `InterlockedExchange`, reads by `InterlockedAdd(x, 0, out)`. A comment says an `AllMemoryBarrier` that should be redundant is needed because Unity's compiler otherwise removes code.
- Mechanism: atomics are always device-coherent (HLC-F18); plain loads may hit a stale per-group cache.
- Conditions: last-arriver needs no forward progress, so it is safe everywhere; atomic reads cost more than loads, so use them only for the handoff data.
- Applies to: all compute GPUs; Metal, PSSL, WebGPU need the atomic form.
- Unity 6.7: available as is (HLSL atomics); `globallycoherent` unreliable off D3D (unverified through HLSLcc, HLC-F18).
- Implementation: same "last group done" counter for single-dispatch reductions (F12).
- Correctness: the handoff data must be written before the flag atomic; read it after.
- Verify: Metal and Vulkan runs against a CPU-built reference.
- Evidence: E1 (core RP 17.7.0 `build_hlbvh.compute` lines 19-22 and 518-521, `restructure_bvh.compute` lines 53-56, `bvh2il.hlsl` `GetNodeAabbSync`, `SetNodeAabbsSync`).
- Sources: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/build_hlbvh.compute`
- Overlaps: HLC-F18 agrees and leaves HLSLcc behaviour open; this adds Unity's own workaround.

### ALG-F12: Reductions: many items per thread, LDS tree, one atomic or a last-group pass
- Topics: algorithms, compute, wave-ops
- Claim: a reduction is memory-bound: load several items per thread (vector loads, grid-stride over a fixed group count such as FidelityFX's 800), reduce in registers, then across the group in LDS (or with `WaveActiveSum` per wave plus LDS for wave totals), then combine groups by a second dispatch, an integer `InterlockedAdd` per group, or a last-group pass (atomic counter; the group that sees count-1 reduces the partials). GPU Gems 3 reports float4 loads with eight elements per thread more than doubled scan speed on its hardware.
- Mechanism: per-item work stays in registers; global atomics drop to one per group.
- Conditions: atomic combine suits integers; float sums need the two-pass form (no float `InterlockedAdd` in SM5 HLSL) and change with summation order.
- Applies to: all compute GPUs; compute.
- Unity 6.7: groupshared form everywhere; wave form behind `UNITY_DEVICE_SUPPORTS_WAVE_*` (U67-F05) or `Threading.hlsl` (UGS-F04).
- Implementation: `[numthreads(256,1,1)]`, `for (i = id; i < n; i += 256 * groups) acc += buf[i];` then group tree.
- Correctness: float results differ between wave sizes and group counts; compare with a tolerance.
- Verify: CPU double-precision reference; GPU time against a buffer copy of the same size.
- Evidence: E2 (GPU Gems 3 ch. 39, GeForce 8800); E1 (FidelityFX `FFX_PARALLELSORT_MAX_THREADGROUPS_TO_RUN 800`, comment that the best value is hardware-class specific).
- Sources: https://developer.nvidia.com/gpugems/gpugems3/part-vi-gpu-computing/chapter-39-parallel-prefix-sum-scan-cuda
- Overlaps: HLC-F25 and DSK-F10 (per-wave atomic aggregation) agree.

### ALG-F13: Wave-size independence: read the width at runtime and size LDS for the smallest
- Topics: wave-ops, correctness, algorithms
- Claim: GPUPrefixSums and GPUSorting choose wave-specialized paths at runtime, not by compile defines: LDS for per-wave totals is sized `BLOCK_DIM / 4` (minimum wave 4), the spine scan iterates in steps of log2(width), and GPUSorting keeps separate paths for widths below 16 (packed 16-bit histogram halves) and up to 128 lanes (ballots as `uint4`). On Vulkan the prefix-sum port derives the width from `countbits(WaveActiveBallot(true))` after a barrier instead of `WaveGetLaneCount()`. Both compute the wave index as `gtid / width`, valid only for 1D groups. Tested widths: 4, 16, 32, 64.
- Mechanism: one variant serves Intel SIMD8-32, NVIDIA 32, AMD 32/64.
- Conditions: avoids variant explosion; costs a few runtime branches.
- Applies to: wave-capable GPUs; compute.
- Unity 6.7: `UNITY_DEVICE_SUPPORTS_WAVE_ANY` gives one variant with runtime width (U67-F05).
- Implementation: never assume `UNITY_HW_WAVE_SIZE` without a sized keyword; loop when per-wave partials exceed the lane count (DSK-F09).
- Correctness: the lane-to-group-index mapping is not promised by HLSL (DSK-F08); the Vulkan ballot workaround's reason is not stated in source.
- Verify: run on GPUs with different native widths and with `THREADING_FORCE_WAVE_EMULATION`.
- Evidence: E1 (source at 98d93a4 `ScanCommon.hlsl`; 09a6081 `SortCommon.hlsl`).
- Sources: https://github.com/b0nes164/GPUPrefixSums/tree/98d93a4e9ed2f3c8353119515bf9be90a2e137ad (MIT)
- Overlaps: DSK-F08, DSK-F09, HLC-F05, HLC-F33 agree.

### ALG-F14: Correctness harness for scans and sorts: cheap closed-form inputs, boundary sizes, GPU-side error count
- Topics: correctness, measurement, algorithms
- Claim: GPUPrefixSums tests with an all-ones input (inclusive result at i must be i+1), then random input checked against a reference, and counts mismatches with an `InterlockedAdd` into one error counter, so only 4 bytes are read back; sizes go up to 2^28 elements.
- Mechanism: closed-form expectations catch ordering and carry bugs without a CPU copy of the data.
- Conditions: always, before any optimization; rerun per platform and per variant (wave on/off).
- Applies to: all; compute.
- Unity 6.7: AsyncGPUReadback of the counter (U67-F12); WebGPU has no synchronous readback.
- Implementation: test n = 0, 1, tile-1, tile, tile+1, non-power-of-two, more than 65,535 groups (F16); compare against a Burst or managed reference for random data.
- Correctness: a pass on one desktop GPU is not proof of portability (task file 3.L).
- Verify: same harness on D3D12, Vulkan Android, Metal.
- Evidence: E1 (GPUPrefixSumsUnity `Runtime/Tests.cs`, `Shaders/Utility.compute`).
- Sources: https://github.com/b0nes164/GPUPrefixSums/tree/98d93a4e9ed2f3c8353119515bf9be90a2e137ad (MIT)
- Overlaps: none.

### ALG-F15: Append, consume and counter buffers: unordered, unclamped, one direction per shader
- Topics: compute, correctness, unity-compat
- Claim: `GraphicsBuffer.Target.Append` maps to `AppendStructuredBuffer`/`ConsumeStructuredBuffer`, `Target.Counter` adds `IncrementCounter`/`DecrementCounter`; stride must match the HLSL struct, be a multiple of 4 and below 2048. Reset with `SetCounterValue` (not while bound with `SetRandomWriteTarget`); copy the count with `GraphicsBuffer.CopyCount` or `CommandBuffer.CopyCounterValue`. D3D11.3: the hidden counter has no overflow or underflow clamping and gives no feedback; a shader may not both append and consume on one UAV; append records may be reordered and entries past the count become undefined when rebound.
- Mechanism: one hidden 32-bit atomic per view.
- Conditions: append suits unordered output (culling lists, particle spawn); order-preserving compaction needs a scan (F17).
- Applies to: all compute APIs; Metal and Vulkan use a hidden extra buffer that counts toward bind limits (U67-F12).
- Unity 6.7: available as is.
- Implementation: allocate for the worst case and clamp the count before using it as dispatch or draw args (F16).
- Correctness: appending past capacity writes out of bounds on non-D3D APIs (U67-F18); consume on an empty buffer wraps.
- Verify: debug readback of the count against capacity.
- Evidence: E1 (Unity 6.7 API pages listed in sources; D3D11.3 §5.3.10).
- Sources: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/GraphicsBuffer.Target.Append.html , https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm
- Overlaps: none.

### ALG-F16: Indirect dispatch: write args on the GPU, clamp them, and keep the 65,535-group limit
- Topics: compute, unity-compat, correctness
- Claim: `ComputeShader.DispatchIndirect` and `CommandBuffer.DispatchCompute(cs, k, args, offset)` read three uint group counts from a `Target.IndirectArguments` buffer (at least 12 bytes); `CopyCount` into it needs `Raw` or `IndirectArguments` on D3D11/12. A count from `CopyCount` is an item count, not a group count, so a 1-thread kernel must convert it (`(n + T - 1) / T`), clamp to capacity and to 65,535 groups per dimension (D3D11 limit), and spill into Y if needed. FidelityFX Parallel Sort and Unity's GPUPrefixSum both run such a setup kernel. D3D11.3 shows iterative GPU loops by queueing a fixed maximum of `DispatchIndirect` calls whose args drop to 0 when done.
- Mechanism: removes CPU readback latency (frames, U67-F12) from GPU-sized work.
- Conditions: each queued empty dispatch still costs a command and a barrier.
- Applies to: all compute APIs where `SystemInfo.supportsIndirectArgumentsBuffer`.
- Unity 6.7: available as is (U67-F26).
- Implementation: `args[0] = min((n + 63) / 64, 65535u); args[1] = 1; args[2] = 1;` and keep `if (id >= n) return;` in the consumer with `n` read from the same buffer.
- Correctness: unclamped args from an overflowing append counter launch out-of-range work.
- Verify: GPU capture of the args buffer; Frame Debugger shows the indirect dispatch.
- Evidence: E1 (Unity 6.7 API `ComputeShader.DispatchIndirect`, `GraphicsBuffer.Target.IndirectArguments`, `GraphicsBuffer.CopyCount`; D3D11.3 constants `D3D11_CS_DISPATCH_MAX_THREAD_GROUPS_PER_DIMENSION` 65535 and §18.6.13; GPUPrefixSums `SplitDispatch`).
- Sources: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ComputeShader.DispatchIndirect.html
- Overlaps: U67-F26 and `rendering-engine/instancing-gpu-driven.md` (dispatch sizing, ignore `>= count`) agree.

### ALG-F17: Stream compaction: scan-and-scatter keeps order, atomic append does not
- Topics: algorithms, compute, correctness
- Claim: compaction (culling lists, alive particles) scans a 0/1 predicate and scatters kept items to their scanned offsets: stable, ~3n with reduce-then-scan, ~2n single-pass (which can even compact in place, because every predecessor has read its input). The cheap alternative takes one offset per wave or group (count kept items with a ballot or groupshared scan, one `InterlockedAdd`, then local offsets): unordered between groups, one atomic per wave instead of per item. A naive `InterlockedAdd` per kept item serializes on one address.
- Mechanism: the scan gives each item a unique, ordered slot; aggregated atomics give unique slots in arbitrary group order.
- Conditions: use the aggregated append when order does not matter (draw lists sorted later, sets); use the scan when order must be stable or reproducible.
- Applies to: all compute GPUs; compute.
- Unity 6.7: groupshared form everywhere; wave form via `Threading::Wave` (`CountBits`, `IsFirstLane`, prefix sums; UGS-F04) or DXC keywords; HDRP's `StageWorkQueue.compute` counts active bins with `wave.CountBits` plus one atomic per wave. Without wave ops the emulation splits the group into virtual waves of `THREADING_WAVE_SIZE` lanes (default 32, consecutive group indices), so the same code issues one atomic per 32 threads (`ThreadingEmuImpl.hlsl`).
- Implementation: `uint n = WaveActiveCountBits(keep); uint base; if (WaveIsFirstLane()) InterlockedAdd(_Count[0], n, base); base = WaveReadLaneFirst(base); slot = base + WavePrefixCountBits(keep);`
- Correctness: wave ops must run in uniform control flow (HLC-F17); the fallback needs a group barrier, so every thread must reach it.
- Verify: CPU reference of the kept set (sorted, if the GPU order is unordered).
- Evidence: E2 (Merrill and Garland §4.4 in-place compaction; CUB select_if results, 32M inputs, several NVIDIA GPUs); E1 (GPUOpen course slides on warp-wise offsets; HDRP 17.7.0 `StageWorkQueue.compute`).
- Sources: https://gpuopen.com/download/publications/GPU_Programming_Primitives_for_Computer_Graphics.pdf
- Overlaps: HLC-F25, DSK-F10 agree.

### ALG-F18: Histograms: privatize per wave or group, merge once; contention follows the data
- Topics: algorithms, compute
- Claim: GPU histograms count into private copies first: RadeonRays in Unity keeps a 16-bin LDS histogram per 256-thread group and writes 16 values per group (UGS-F31); GPUSorting keeps one 256-bin histogram per wave in LDS (4096 uints of groupshared), with packed 16-bit halves when waves are narrower than 16 lanes; FidelityFX packs four 8-bit counters in a uint for its local 2-bit sort (DSK-F17). GPUSorting ranks keys by matching digits across the wave with one ballot per digit bit, so the lowest lane of each equal-digit set does a single LDS add for all of them.
- Mechanism: LDS atomics are cheaper than global ones, and per-wave copies avoid inter-wave conflicts; matching turns k same-bin atomics into one.
- Conditions: skewed data (many items in few bins: sky depth, cleared values) makes shared-bin atomics serialize; more private copies cost LDS and occupancy (DSK-F05).
- Applies to: all compute GPUs; ballot matching needs wave ops.
- Unity 6.7: groupshared `InterlockedAdd` everywhere; ballot matching via `#pragma require waveballot` on DXC (U67-F05).
- Implementation: zero LDS bins, barrier, `InterlockedAdd(gs_Bins[b], 1)`, barrier, one global `InterlockedAdd` per non-zero bin.
- Correctness: clear bins every dispatch; 8-bit packed counters cap a group at 255 items per bin.
- Verify: CPU histogram; GPU time on uniform versus constant input (worst-case contention).
- Evidence: E1 (Unity 17.7.0 `bit_histogram.compute`; GPUSorting `SortCommon.hlsl` `WarpLevelMultiSplitWGE16`, `D_TOTAL_SMEM 4096`).
- Sources: https://github.com/b0nes164/GPUSorting/tree/09a6081d964b682bbb58838b83ab75aebe7f4e05 (MIT)
- Overlaps: UGS-F31, DSK-F17 agree.

### ALG-F19: Uniform grids and spatial hashing: counting sort by cell, or a linear-probing table
- Topics: algorithms, compute
- Claim: a GPU uniform grid is a counting sort: (1) each item computes its cell (or a hash of it modulo table size) and does `InterlockedAdd(count[cell], 1, rank)`; (2) an exclusive scan of the counts gives cell starts; (3) each item writes itself to `start[cell] + rank`. Neighbour queries then read contiguous ranges. A sparse key set can instead use an open-addressing table: hash to a home slot, claim it with compare-and-swap, step to the next slot on collision.
- Mechanism: two passes over items plus one scan over cells; no linked lists, so reads are contiguous.
- Conditions: counting sort fits bounded cell counts (cells comparable to items); very sparse or unbounded domains need hashing or a radix sort of cell keys. Atomic ranks make the order inside a cell nondeterministic.
- Applies to: all compute GPUs; compute.
- Unity 6.7: available as is (`InterlockedAdd`, `InterlockedCompareExchange`, F01 or F06 for the scan); 64-bit keys need `#pragma require int64bufferatomics` (HLC-F33), so pack keys into 32 bits where possible.
- Implementation: reserve an empty sentinel (`0xFFFFFFFF`); `InterlockedCompareExchange(_Keys[s], EMPTY, key, prev); if (prev == EMPTY || prev == key) done; else s = (s + 1) & mask;`
- Correctness: the table must never fill (keep load well below 1 and cap probe loops); no deletion without tombstones.
- Verify: CPU-built grid comparison per cell (as sets).
- Evidence: E1 (GPUOpen course: linear probing with atomic CAS, counter-based tree reduction); E0 for the assembled grid pipeline (composed from F01 and F18, not measured).
- Sources: https://gpuopen.com/download/publications/GPU_Programming_Primitives_for_Computer_Graphics.pdf
- Overlaps: `algorithms/data-structure-costs.md` (CPU: counting-sort grid beat linked lists and multi-hash maps in Burst) agrees in principle; GPU figures not covered there.

### ALG-F20: Work queues in Unity: multi-pass with GPU-written args; no persistent threads
- Topics: compute, algorithms, unity-compat
- Claim: portable GPU work queues run as a chain of dispatches: a producer appends items (aggregated atomics, F17), a 1-thread kernel turns the count into dispatch args (F16), the consumer runs by `DispatchIndirect`. HDRP's line renderer does exactly this (`WorkQueueBuildArgs`, `BuildFineRasterArgs` with `max(1, n)` groups); Vello has a `*_setup` kernel before each variable-size stage. Iterative loops queue a fixed maximum of indirect dispatches that become no-ops at zero (D3D11.3 §18.6.13). Persistent threads (launch exactly the resident group count, then spin on a global queue or barrier) need an occupancy query and forward progress; Unity exposes neither.
- Mechanism: separate dispatches are an implicit global barrier; Unity inserts the resource barriers (DSK-F28).
- Conditions: each stage costs a dispatch and barrier; merge stages only where no cross-group dependency exists.
- Applies to: all compute APIs.
- Unity 6.7: available as is (indirect dispatch, append and counter buffers); persistent threads unsupported.
- Implementation: queue buffer sized for the worst case plus a counter; args kernel clamps; consumer bounds-checks against the counter.
- Correctness: a fused kernel with a global barrier deadlocks when not all groups are resident (GPUOpen course).
- Verify: GPU capture of the dispatch chain and args.
- Evidence: E1 (HDRP 17.7.0 `LineRendering/Kernels/StageWorkQueue.compute`; GPUOpen course slides on persistent threads; D3D11.3 §18.6.13).
- Sources: https://gpuopen.com/download/publications/GPU_Programming_Primitives_for_Computer_Graphics.pdf
- Overlaps: none.

### ALG-F21: Fixed-capacity GPU allocation: record overflow on the GPU, skip downstream, grow next frame
- Topics: compute, correctness, algorithms
- Claim: Vello's bump allocators keep one atomic per pool plus a `failed` bitmask with one bit per stage; each setup kernel writes zero dispatch args when any earlier stage failed, so later stages do no out-of-bounds work, and the host reads the mask back asynchronously and enlarges buffers for later frames.
- Mechanism: GPU work sizes are unknown when commands are recorded; the failure flag turns overflow into a skipped frame part instead of corruption.
- Conditions: suits variable-output pipelines (tiling, binning, culling lists); costs one readback per frame of a few bytes, frames late.
- Applies to: all compute APIs.
- Unity 6.7: available as is (atomics, args kernels, `AsyncGPUReadback.Request` on the flag buffer, U67-F12).
- Implementation: `uint i; InterlockedAdd(_Bump[POOL], n, i); if (i + n > _Capacity) InterlockedOr(_Bump[FAILED], STAGE_BIT);`
- Correctness: consumers must also bound-check, because items past capacity were never written.
- Verify: force tiny capacities and check that frames degrade, not corrupt.
- Evidence: E1 (Vello `research/vello_shaders/shader/shared/bump.wgsl`, `path_count_setup.wgsl` at b14c41d).
- Sources: https://github.com/linebender/vello/tree/b14c41d4efb5aa1127c8509366185559cbd08720/research/vello_shaders/shader (Apache-2.0 OR MIT OR Unlicense)
- Overlaps: none.

### ALG-F22: Sorting networks: bitonic sorts fast but cannot be split across frames; odd-even merge can
- Topics: algorithms, compute
- Claim: bitonic and odd-even merge sort are data-independent networks with O(n log² n) compares and a fixed pass count (a million keys took 210 passes in the chapter's odd-even setup). Bitonic was faster on the chapter's GPU, but its intermediate stages keep no global order; odd-even merge sort leaves the array nearly sorted between passes, so passes can be spread over frames, at log n extra passes. On a GeForce 6800 Ultra (16-bit keys, fragment shaders) against `std::sort` on a 3.0 GHz Pentium 4, the GPU won only at 256² keys.
- Mechanism: fixed comparison pattern means no divergence and no atomics, but every pass touches every key.
- Conditions: small n or keys already in LDS favour networks; amortized sorting suits particles whose order changes slowly; large n favours radix (F09).
- Applies to: all GPUs; compute today (the chapter used pixel shaders).
- Unity 6.7: available as is (F07, F08 are Unity's own networks).
- Implementation: run k passes per frame of a fixed schedule; draw with whatever order the buffer holds.
- Correctness: amortized order is approximate; transparency artifacts until the schedule completes.
- Verify: count inversions against a CPU sort per frame.
- Evidence: E2 (GPU Gems 2 ch. 46; 2005 hardware: keep the principle, not the figures).
- Sources: https://developer.nvidia.com/gpugems/gpugems2/part-vi-simulation-and-numerical-algorithms/chapter-46-improved-gpu-sorting
- Overlaps: none.

### ALG-F23: Segmented work: batch many small sorts or scans in one dispatch, one segment per group or slice
- Topics: algorithms, compute
- Claim: VFX Graph sorts every effect instance in one dispatch, each instance in its own `SV_GroupID.z` slice with its own count and offset; segments that fit in LDS (up to 4096 elements) never leave the group. Merrill and Garland's parallel look-back uses a segmented reduction (head flags mark tiles with an inclusive prefix). GPUSorting's experimental SplitSort is a radix-merge hybrid for segmented sort (proof of concept, author's benchmarks on Ubuntu).
- Mechanism: one dispatch amortizes launch and barrier cost over many small problems; head flags make one scan serve many segments.
- Conditions: helps many small segments; one huge segment needs the device-wide algorithms instead; unequal segment sizes leave groups idle.
- Applies to: all compute GPUs; compute.
- Unity 6.7: available as is (3D dispatch, groupshared).
- Implementation: segmented scan op on pairs `(flag, value)`: `(fa | fb, fb ? vb : va + vb)`.
- Correctness: the segmented operator is associative but not commutative; keep operand order.
- Verify: CPU per-segment reference.
- Evidence: E1 (VFX Graph 17.7.0 `Sort.compute` instancing macros); E2 (paper §4.4).
- Sources: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.visualeffectgraph/Shaders/Sort.compute`
- Overlaps: none.

### ALG-F24: Memory-bound primitives need coalesced, vectorized loads; transpose through LDS when a thread owns a run
- Topics: memory-layout, algorithms, compute
- Claim: CUB names the arrangements: blocked (each thread owns consecutive items) coalesces worse as items per thread grow; striped (item i of thread t at t + i·threads) coalesces at any count; vectorized loads keep blocked data coalesced until the stride grows, and fall back when the base is not aligned to the vector width; transposing through shared memory gives coalesced global access plus blocked registers at the cost of LDS and latency. GPUPrefixSums loads `uint4` per lane in a wave-striped pattern (3 per thread, 3,072 values per 256-thread tile). GPU Gems 3: float4 loads with eight elements per thread more than doubled its scan.
- Mechanism: a wave's addresses should fall in as few cache lines as possible (DSK-F14).
- Conditions: helps bandwidth-bound passes (scan, sort scatter, copy); irrelevant when ALU-bound.
- Applies to: all GPUs; compute.
- Unity 6.7: `StructuredBuffer<uint4>`, `ByteAddressBuffer.Load4` (16-byte aligned offsets); buffer-type speed differs by vendor (DSK-F29).
- Implementation: load striped, scan per thread in registers after an LDS transpose, store striped.
- Correctness: element count must be padded or tail-guarded to the vector width.
- Verify: GPU capture memory throughput versus a plain copy.
- Evidence: E1 (CCCL `cub/block/block_load.cuh` at 88352de; GPUPrefixSums `ScanCommon.hlsl`); E2 (GPU Gems 3, GeForce 8800).
- Sources: https://github.com/NVIDIA/cccl/blob/88352debe9e15ef71628bf2006661a01b882f61f/cub/cub/block/block_load.cuh
- Overlaps: DSK-F14 agrees.

### ALG-F25: Where Unity's shipped algorithm kernels run, and what that says about reuse
- Topics: unity-compat, platform, compute
- Claim: `GPUSort`, `GPUPrefixSum` and HDRP `StageWorkQueue` compile only for `d3d11 playstation xboxone xboxseries vulkan metal switch switch2` (no GLES3, GLCore, WebGPU); VFX Graph `Sort.compute` adds glcore, gles3 and webgpu; RadeonRays histogram, scan and BVH kernels exclude WebGPU for its "extremely strict uniformity requirements"; the GPUPrefixSums and GPUSorting Unity ports require `#pragma use_dxc`. HDRP notes that an explicit `uint` cast is needed for the non-DXC path to compute a modulo correctly.
- Mechanism: WebGPU requires barriers in uniform control flow (U67-F18); FXC lacks signed integer divide (HLC-F14); `use_dxc` is production only on D3D12 (U67-F02).
- Conditions: before reusing or porting a kernel, check its renderer list against the project's targets.
- Applies to: Unity 6.7 targets.
- Unity 6.7: as listed; `ComputeShader.IsSupported(kernel)` reports per-device support (GPUSorting's ports check it).
- Implementation: keep barriers outside data-dependent branches; use `uint` for index math.
- Correctness: a kernel missing on a platform fails at dispatch time, not build time, unless checked.
- Verify: build for each target; check `IsSupported` at startup.
- Evidence: E1 (Unity 17.7.0 sources named in F06-F08, F11; HDRP `StageWorkQueue.compute` comment).
- Sources: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/LineRendering/Kernels/StageWorkQueue.compute`
- Overlaps: UGS-F31 (WebGPU exclusion) agrees.

### ALG-F26: Determinism: atomics, append buffers and float reductions change order between runs
- Topics: correctness, algorithms
- Claim: atomic ranks, aggregated appends and D3D append buffers (which may reorder records) produce different orders each run; float sums change with group count and wave width. Reproducible pipelines use scan-based compaction (F17), sorts with a unique tie-breaker (VFX Graph breaks key ties by value), or integer accumulation in fixed point.
- Mechanism: group scheduling order is not defined by any API.
- Conditions: matters for lockstep simulation, replays, tests that compare buffers, and visible flicker when draw order of equal-depth items swaps.
- Applies to: all GPUs and APIs.
- Unity 6.7: available as is.
- Implementation: fixed point for sums: `InterlockedAdd(_Sum[0], (int)round(v * 1024.0))` with a range check.
- Correctness: fixed point overflows silently; choose the scale from the worst case.
- Verify: run the same input twice and compare buffers bitwise.
- Evidence: E1 (D3D11.3 §5.3.10; VFX Graph 17.7.0 `Sort.compute` `CompareKVP`).
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm
- Overlaps: none.

### ALG-F27: GPU or Burst: decide by where the data lives and when the result is needed
- Topics: algorithms, measurement, platform
- Claim: GPU primitives pay off when input and consumer are both on the GPU (culling feeding indirect draws, particle sorts feeding rendering). When the CPU needs the result, AsyncGPUReadback adds frames of latency and `GetData` stalls both processors (U67-F12); when the input starts on the CPU, upload and dispatch overhead dominate small n. Old data point only: GPU Gems 2's GPU bitonic sort lost to `std::sort` from 512² keys up on 2005 hardware, which shows the crossover is hardware-specific and must be measured.
- Mechanism: transfer and synchronization cost, not compute rate, decides small and CPU-consumed workloads.
- Conditions: keep gameplay queries, small sorts and anything needed this frame on the CPU (Burst jobs, `algorithms/` rules); move to GPU when n is large and the output stays on the GPU.
- Applies to: all platforms; worst where readback is async-only (WebGPU) or bandwidth is shared (mobile).
- Unity 6.7: AsyncGPUReadback, indirect args (F16).
- Implementation: prototype both, time with the Profiler (CPU) and GPU capture (GPU) on the weakest target.
- Correctness: CPU logic acting on read-back GPU data acts on a frame-old state.
- Verify: Profiler markers for readback waits; frame time on target devices.
- Evidence: E1 (U67-F12 readback semantics); E2 (GPU Gems 2 ch. 46 table, 2005 hardware); E0 for the decision rule.
- Sources: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Rendering.AsyncGPUReadback.html
- Overlaps: `algorithms/` category (CPU rules) is complementary; not repeated here.

## Rejected
- Persistent threads with spin queues or a fused global barrier for Unity: no occupancy query in Unity and no cross-API forward-progress guarantee (F04, F20).
- OneSweep or decoupled look-back as the default scan or sort for cross-platform Unity: fails or hangs on Apple and Arm per the cited tests; keep for D3D12-only paths with a reduce-then-scan fallback.
- Levien's "about 1.5x faster than tree reduction": no hardware or size stated; kept only qualitatively.
- GPU Gems 2 and 3 timings as current guidance: GeForce 6 and 8 era hardware and APIs; principles kept, figures not.
- b0nes164 benchmark charts (GPUSorting vs CUB and FidelityFX): images not read; no figures taken.
- Decoupled Fallback paper claims (near memcpy on Apple M1 Max and M3 under Dawn): seen only through a search-result summary; not used until the paper is read.

## Open questions
- `GPUSort` with counts that are not a power of two: the source suggests wrong results (F07); needs a Unity probe.
- Does Unity's HLSLcc (Vulkan, GLES) or Metal backend honour `globallycoherent` and device-scope ordering of `DeviceMemoryBarrier`? Unity's own kernels assume not on Metal (F11); HLC left it open.
- Why GPUPrefixSums derives the lane count from a ballot on Vulkan instead of `WaveGetLaneCount()`.
- Append and counter buffers on Metal and Vulkan: does Unity's hidden-counter emulation clamp or wrap like D3D?
- Groupshared budget: D3D11 guarantees 32 KB per group; Unity documents none (U67-F17); Unity's GPUSort uses 16 KB and GPUSorting 16 KB, which may be too much for some mobile GPUs (MOB).

## Discovered sources
- Smith, Levien, Owens, "Decoupled Fallback: A Portable Single-Pass GPU Scan", SPAA 2025: https://doi.org/10.1145/3694906.3743326 (portable single-pass scan; abstract not yet read)
- Sorensen et al., "Specifying and testing GPU workgroup progress models", OOPSLA 2021: https://doi.org/10.1145/3485508 (483 progress litmus tests, 8 GPUs, 5 vendors; Apple and Arm do not support the linear occupancy-bound model)
- Sorensen, Evrard, Donaldson, "GPU Schedulers: How Fair Is Fair Enough?", CONCUR 2018: https://www.doc.ic.ac.uk/~afd/papers/2017/CONCUR.pdf (scheduler fairness models behind look-back safety)
- Adinets and Merrill, "Onesweep: A Faster Least Significant Digit Radix Sort for GPUs": https://arxiv.org/abs/2206.01784 (OneSweep design)
- Green, McColl, Bader, "GPU merge path", ICS 2012: https://doi.org/10.1145/2304576.2304621 (merge by co-rank search, as in VFX Graph's merge pass)
- Raph Levien, "Prefix sum on Vulkan" (2020): https://raphlinus.github.io/ (earlier measurements of look-back on Vulkan)
