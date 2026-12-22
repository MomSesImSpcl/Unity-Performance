# DSK: desktop GPU architecture and shader optimization (NVIDIA, AMD, Intel)

No shader was compiled or timed. Vendor figures apply only to the hardware named.

## Sources reviewed
- NVIDIA Advanced API Performance: Shaders: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ (retrieved 2026-12-22; revision 2023-09-01; licence not stated; status done)
- NVIDIA Advanced API Performance: Async Compute and Overlap: https://developer.nvidia.com/blog/advanced-api-performance-async-compute-and-overlap/ (retrieved 2026-12-22; revision 2021-10-22; licence not stated; status done)
- NVIDIA Advanced API Performance: Barriers: https://developer.nvidia.com/blog/advanced-api-performance-barriers/ (retrieved 2026-12-22; revision 2021-10-22; licence not stated; status done)
- NVIDIA Peak-Performance-Percentage method: https://developer.nvidia.com/blog/the-peak-performance-analysis-method-for-optimizing-any-gpu-workload/ (retrieved 2026-12-22; revision 2019-06-21; licence not stated; status done)
- NVIDIA thread-group ID swizzling: https://developer.nvidia.com/blog/optimizing-compute-shaders-for-l2-locality-using-thread-group-id-swizzling/ (retrieved 2026-12-22; revision 2020-07-16; licence not stated; status done)
- CUDA C++ Best Practices Guide (coalescing, banks, occupancy sections): https://docs.nvidia.com/cuda/pdf/CUDA_C_Best_Practices_Guide.pdf (retrieved 2026-12-22; revision release 13.5; licence NVIDIA terms; status partial)
- AMD RDNA Performance Guide: https://gpuopen.com/learn/rdna-performance-guide/ (retrieved 2026-12-22; revision 2023-03-22, RDNA3 update; licence not stated; status done)
- AMD Occupancy explained: https://gpuopen.com/learn/occupancy-explained/ (retrieved 2026-12-22; revision updated 2024-06-26; licence not stated; status done)
- GPC 2024 occupancy slides (partial text): https://gpuopen.com/download/GPC24_Occupancy_explained.pdf (retrieved 2026-12-22; revision 2024; licence not stated; status partial)
- AMD large thread groups (S. Aaltonen): https://gpuopen.com/learn/optimizing-gpu-occupancy-resource-usage-large-thread-groups/ (retrieved 2026-12-22; revision 2017-05-24; licence not stated; status done)
- FidelityFX-SDK SPD and Parallel Sort: https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/tree/c6efa6bf7f2027b3ec94f28578bb5965eabb9e55/sdk/include/FidelityFX/gpu (retrieved 2026-12-22; revision v1.1.4, c6efa6b; licence MIT; status done)
- Intel Xe-LP guide: https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html (retrieved 2026-12-22; revision updated 2023-03-31; licence not stated; status done)
- Intel Arc A-series (Xe-HPG) guide: https://www.intel.com/content/www/us/en/developer/articles/guide/arc-a-series-gaming-api-developer-optimization.html (retrieved 2026-12-22; revision 2022-06-20; licence not stated; status done)
- Intel GPA Optimize Shaders: https://www.intel.com/content/www/us/en/docs/gpa/user-guide/2023-2/optimize-shaders.html (retrieved 2026-12-22; revision 2023.2; licence not stated; status done)
- Intel GPA Optimize Shader Execution: https://www.intel.com/content/www/us/en/docs/gpa/cookbook/2024-4/optimize-shader-execution.html (retrieved 2026-12-22; revision 2024-12-12; licence not stated; status done)
- Intel oneAPI GRF modes: https://www.intel.com/content/www/us/en/docs/oneapi/optimization-guide-gpu/current/small-register-mode-vs-large-register-mode.html (retrieved 2026-12-22; revision current; licence not stated; status done)
- Unity 6.7 manual: DXC, pragma require; SystemInfo.computeSubGroupSize: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/reference/sl-pragma-require (retrieved 2026-12-22; revision 6000.7; licence Unity docs terms; status done)
- SRP Core 17.7.0 occluder pyramid, STP: <Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.core (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done)

Web pages were read through a summarizing fetch tool; recheck exact figures before quoting.

## Findings

### DSK-F01: Diagnose the limiting unit before changing shader code (peak-performance-percentage)
- Topics: measurement
- Claim: Per expensive GPU range read throughput of each unit as % of peak. Top unit >80%: give it less work. <60%: find the stall or starvation. 60-80%: both. L1/L2 hit <70% is poor, >90% good.
- Mechanism: Achieved throughput against hardware peak separates saturation from stalls.
- Conditions: Thresholds are NVIDIA's (2019, GTX 10-series examples, Nsight Range Profiler); transferable idea, not portable numbers. Disable async compute/copy queues while measuring.
- Applies to: NVIDIA; D3D11/D3D12 in the article; any stage
- Unity 6.7: method only. Nsight Graphics (free) on a player build; Unity markers give the ranges.
- Implementation: SM top with low active-cycle throughput (<60%): cut registers/LDS/stalls; >80%: fewer instructions. TEX/L2/VRAM top: fix access pattern or format. CROP/ZROP: smaller formats. PD: 16-bit indices. VAF: fewer attributes.
- Correctness: none
- Verify: Re-capture the same range after one change.
- Evidence: E1 (vendor method with worked examples)
- Sources: https://developer.nvidia.com/blog/the-peak-performance-analysis-method-for-optimizing-any-gpu-workload/
- Overlaps: measurement/cpu-vs-gpu-bound, rendering-profiler-gpu-tools: complementary

### DSK-F02: Occupancy helps only latency-bound shaders
- Topics: gpu-architecture, compute
- Claim: More resident waves hide memory latency; they do nothing for ALU-bound work and can thrash caches in heavily bandwidth/memory-bound shaders. Lower theoretical occupancy can be faster if nothing spills.
- Mechanism: Scheduler switches to another wave while one waits; all share the register file and caches.
- Conditions: Helps: load, then ALU, then store. Neutral: ALU-bound. Harmful: cache-thrashing memory-bound.
- Applies to: RDNA (article); same trade on NVIDIA, Intel; all APIs and stages
- Unity 6.7: available as principle; no Unity occupancy control (WaveSize unverified).
- Implementation: Do not chase 100% occupancy; change registers or group size, then time it.
- Correctness: none
- Verify: RGP theoretical and measured occupancy; Nsight warp occupancy; frame time decides.
- Evidence: E1
- Sources: https://gpuopen.com/learn/occupancy-explained/ https://gpuopen.com/download/GPC24_Occupancy_explained.pdf
- Overlaps: platforms/console.md:30 says raise occupancy when stalls come from memory or compute: the 'compute' (ALU-bound) half is contradicted

### DSK-F03: Live registers set occupancy, in allocation steps
- Topics: gpu-architecture, compute
- Claim: Peak live registers per lane bound waves per SIMD, and allocation is rounded in blocks, so a saving below the next step gains nothing. A spike in one branch raises the whole shader's allocation.
- Mechanism: Fixed register file per SIMD/SM, shared by resident waves. RX 7900 XTX: 1536 VGPR per SIMD, 16 wave slots (RDNA2/3; RDNA1 20). Wave64 needs about twice per wave. NVIDIA rounds up per warp (CUDA guide: 256-register steps).
- Conditions: Helps register-limited, latency-bound shaders. Not useful if LDS or group size is the limiter.
- Applies to: all desktop; all APIs
- Unity 6.7: available as is (code shaping).
- Implementation: Declare near first use, narrow vectors, load late, move common code out of branches, use half only where 16-bit is real.
- Correctness: none
- Verify: RGA (free, offline) live VGPR per line; RGP 'registers to save for one more wave'; Intel/NVIDIA tools for spills.
- Evidence: E1
- Sources: https://gpuopen.com/learn/occupancy-explained/ https://docs.nvidia.com/cuda/pdf/CUDA_C_Best_Practices_Guide.pdf https://developer.nvidia.com/blog/advanced-api-performance-shaders/
- Overlaps: none found

### DSK-F04: Spilling to memory is worse than losing occupancy; on Intel it can also lower SIMD width
- Topics: gpu-architecture
- Claim: Compilers may spill registers instead of launching fewer waves. Intel: high pressure lowers dispatch width (SIMD32/16/8) or spills; aim at about 16 temporaries or fewer and check spill count.
- Mechanism: Spill/fill is memory traffic; Intel picks SIMD width per shader by register fit.
- Conditions: Always check when GPR-limited at low occupancy.
- Applies to: AMD RDNA, Intel Xe-LP/Xe-HPG; NVIDIA
- Unity 6.7: available (inspect compiled code).
- Implementation: Shorten lifetimes; reduce unroll; split a kernel that carries much state across a phase boundary (costs extra memory passes).
- Correctness: none
- Verify: RGP pipeline tab (spill), Intel GPA ISA view (spill-count).
- Evidence: E1
- Sources: https://gpuopen.com/learn/occupancy-explained/ https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html https://www.intel.com/content/www/us/en/developer/articles/guide/arc-a-series-gaming-api-developer-optimization.html
- Overlaps: none found

### DSK-F05: Large thread groups can cap occupancy through LDS and register allocation per group
- Topics: compute
- Claim: A group's registers, LDS and wave slots are allocated together. On GCN two 1024-thread groups need <=32 VGPR per thread; 40 VGPR leaves one group, about 40% occupancy, and group barriers then stall all waves together. CUDA shows the same on cc7.0: 37 registers gave 75% with 128-thread blocks, 63% with 320.
- Mechanism: Whole groups are the placement unit.
- Conditions: Without LDS prefer 64-256 threads; use 1024 only when sharing needs it. Larger groups do cut LDS filter border overhead (F12).
- Applies to: GCN (2017 article), NVIDIA; D3D11 SM5 caps 1024 threads, 32 KiB groupshared
- Unity 6.7: available ([numthreads]); Unity 6.7 per-platform limits are U67's.
- Implementation: Offer 2 kernels or a keyword for group size and time both.
- Correctness: Barrier placement must hold for every size.
- Verify: RGP 'limiting resource'; PIX WaveOccupancyLimiters.
- Evidence: E1
- Sources: https://gpuopen.com/learn/optimizing-gpu-occupancy-resource-usage-large-thread-groups/ https://docs.nvidia.com/cuda/pdf/CUDA_C_Best_Practices_Guide.pdf
- Overlaps: none found

### DSK-F06: Group size start points differ by vendor: multiple of the widest wave, 64 as portable default
- Topics: compute, platform
- Claim: NVIDIA (warp 32): 2-8 warps, e.g. 8x8 or 16x16. AMD: multiple of 64 (GCN wave64, RDNA wave32). Intel: 8x8 usually good, multiple of 32, 64x1x1 for linear data, 256+ can hurt occupancy.
- Mechanism: Groups that are not a wave multiple leave lanes masked.
- Conditions: 64 (8x8 or 64x1) fits all three. Exception: cheap early-out dispatches may prefer larger groups to launch fewer (NVIDIA). PPP article suggests 32 or 64 when occupancy-limited.
- Applies to: NVIDIA, AMD GCN/RDNA, Intel; D3D11/12, Vulkan
- Unity 6.7: available. Group size is compile time in HLSL (no specialization constants): use kernels/keywords; read ComputeShader.GetKernelThreadGroupSizes.
- Implementation: [numthreads(8,8,1)]; dispatch = ceil(size/8); discard out-of-range ids.
- Correctness: Edge threads must be bounds-checked.
- Verify: Time each size on each target GPU.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ https://gpuopen.com/learn/rdna-performance-guide/ https://www.intel.com/content/www/us/en/developer/articles/guide/arc-a-series-gaming-api-developer-optimization.html
- Overlaps: rendering-engine/instancing-gpu-driven (dispatch rounding): agrees

### DSK-F07: One-wave groups for highly variable loops
- Topics: compute, control-flow
- Claim: Dispatches with very uneven per-thread cost (ray marching) do better with groups of a single wave, so finished groups free resources early.
- Mechanism: A group retires only when its last lane finishes; LDS-less single-wave groups also need no cross-wave barrier.
- Conditions: Variable iteration counts. Not for LDS-sharing kernels.
- Applies to: GCN (64); on RDNA/NVIDIA the wave is 32, Intel 8-32
- Unity 6.7: available.
- Implementation: [numthreads(8,8,1)] for marchers; compact active rays first for long tails.
- Correctness: none
- Verify: Wavefront occupancy tail in RGP.
- Evidence: E1
- Sources: https://gpuopen.com/learn/optimizing-gpu-occupancy-resource-usage-large-thread-groups/
- Overlaps: authoring/shaders-raymarch-noise: no group-size claim

### DSK-F08: Wave width is not a constant: 4 to 128 by spec, 32/64/8-32 on desktop
- Topics: wave-ops, platform, correctness
- Claim: NVIDIA 32, GCN 64, RDNA 32 or 64 chosen by driver per shader, Intel 8/16/32 chosen by compiler per shader. Never hard-code it; size LDS arrays for the smallest width supported.
- Mechanism: Compiler/driver heuristics (register pressure, stage).
- Conditions: Any algorithm indexing by lane or wave count.
- Applies to: all desktop; SM6.0
- Unity 6.7: SystemInfo.computeSubGroupSize (one device value, not per compiled kernel); WaveGetLaneCount() in shader under DXC.
- Implementation: waveIndex = SV_GroupIndex / WaveGetLaneCount() is only valid if lanes map to consecutive group indices; HLSL does not promise that.
- Correctness: Partial waves and helper/inactive lanes change results of wave ops.
- Verify: Test on 2 vendors.
- Evidence: E1 (vendor guides); E0 for the lane-mapping caveat (from the HLSL model, verify in HLC)
- Sources: https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html https://www.intel.com/content/www/us/en/developer/articles/guide/arc-a-series-gaming-api-developer-optimization.html https://gpuopen.com/learn/occupancy-explained/
- Overlaps: none found

### DSK-F09: FidelityFX Parallel Sort's two-level wave reduction assumes lanes >= 16
- Topics: wave-ops, algorithms, correctness
- Claim: With 128-thread groups it writes one partial per wave to LDS and lets wave 0 combine them with a second wave op, which only sees as many partials as it has lanes. At SIMD8 there are 16 partials for 8 lanes.
- Mechanism: Second level is a single wave, not a loop.
- Conditions: Fine at wave32/64; wrong on an 8-lane compile. Same trap in any hand-written two-level reduction.
- Applies to: Intel SIMD8, other narrow-wave GPUs
- Unity 6.7: applies to any port.
- Implementation: Loop or multi-level when GROUP/lanes > lanes, or require lanes >= sqrt(group size).
- Correctness: Silently wrong sums.
- Verify: Force a narrow-wave target, compare with CPU prefix sum.
- Evidence: E0 (read from source at the pinned commit; not run)
- Sources: https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/tree/c6efa6bf7f2027b3ec94f28578bb5965eabb9e55/sdk/include/FidelityFX/gpu/parallelsort/ffx_parallelsort.h (MIT)
- Overlaps: none found

### DSK-F10: Wave intrinsics beat groupshared for in-wave sharing, but need SM6 and a fallback
- Topics: wave-ops, compute, unity-compat
- Claim: Use WaveActive*/WavePrefix*/quad reads for reductions and lane exchange: no barrier, less LDS and memory traffic. Aggregate per wave before an Interlocked op.
- Mechanism: Values already sit in registers; one atomic per wave instead of per lane.
- Conditions: Reductions, compaction, histograms, mip generation. Not where the API lacks them.
- Applies to: NVIDIA, AMD, Intel; D3D12 (DXC); not D3D11/FXC, not Unity WebGPU
- Unity 6.7: needs `#pragma use_dxc` (production on Windows D3D12 only; DXC on Vulkan/Metal is experimental) plus `#pragma require wavebasic` / `wavemath` / `waveballot` / `quadshuffle` / `waveshuffle`; ship a groupshared fallback kernel.
- Implementation: if (WaveIsFirstLane()) InterlockedAdd(c, total, base); slot = base + WavePrefixSum(n); (total = WaveActiveSum(n), broadcast base with WaveReadLaneFirst)
- Correctness: Wave ops see only active lanes; float sum order varies by width.
- Verify: Compare output of both paths; GPU time.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reducing/shader-dxc-compiler https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/reference/sl-pragma-require
- Overlaps: platforms/web-graphics.md:7 (no wave intrinsics on WebGPU): agrees

### DSK-F11: Unity's occluder depth pyramid shows the no-wave-ops pattern
- Topics: compute, algorithms, unity-compat
- Claim: SRP Core downsamples with a 64-thread group, assigns threads to pixels in a Morton-like order inside the 8x8 tile, and merges depths pairwise through a 32-entry groupshared array with group barriers (barriers compiled out on WebGPU).
- Mechanism: Morton order puts 2x2 and 4x4 neighbours at consecutive thread indices, so software 'subgroup' merges work without wave ops.
- Conditions: Small reductions on targets without waves; barriers cost more than quad ops.
- Applies to: all compute targets Unity lists for the file
- Unity 6.7: available as is (code pattern).
- Implementation: x = (i&1)|((i>>2)&6); y = ((i>>1)&3)|((i>>3)&4) maps index to tile coord (write own version).
- Correctness: Barrier removal is platform-specific; do not copy to other targets.
- Verify: Frame Debugger kernel; timing.
- Evidence: E4 candidate: source read in 17.7.0, not run (E1)
- Sources: <Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/OccluderDepthPyramidKernels.compute (Unity Companion License)
- Overlaps: rendering-engine/gpu-resident-drawer-analysis: not contradicted

### DSK-F12: Use groupshared for neighbourhood reuse; border overhead shrinks with group size
- Topics: compute, memory-layout
- Claim: Loading each texel once into LDS helps wide filters (>30% on some in AMD's 2017 GCN article). With a 1-texel border an 8x8 group loads 100 texels for 64 outputs, 16x16 loads 324 for 256.
- Mechanism: LDS is faster than re-fetching through L1; border texels are fetched by both neighbours.
- Conditions: Helps when each texel is read several times and fetches miss cache. Neutral/harmful for tiny kernels, where the texture cache already serves reuse and LDS adds barriers. Intel: >73 bytes SLM per lane can drop SIMD width (Xe-LP; 4672 B for 8x8, 18688 B for 16x16).
- Applies to: all desktop; cs_5_0+
- Unity 6.7: available.
- Implementation: groupshared cache[(N+2R)*(N+2R)]; one GroupMemoryBarrierWithGroupSync after fill.
- Correctness: Race without the barrier.
- Verify: Time LDS vs direct-sample variants per vendor.
- Evidence: E1
- Sources: https://gpuopen.com/learn/optimizing-gpu-occupancy-resource-usage-large-thread-groups/ https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html
- Overlaps: none found

### DSK-F13: Avoid groupshared bank conflicts: SoA or stride padding
- Topics: compute, memory-layout
- Claim: LDS has 32 banks of 32 bits (AMD GCN/RDNA; NVIDIA warp 32, 32 banks). Lanes hitting one bank at different addresses serialize. Reading .x from a float4 array gave 8 conflicts versus 2 for a float array (AMD).
- Mechanism: One 32-bit access per bank per cycle; same-address reads broadcast free on NVIDIA.
- Conditions: Strided LDS access in hot loops. Irrelevant if a lane reads the whole float4. Intel advises the opposite default: keep float4 together rather than four float arrays.
- Applies to: AMD, NVIDIA; Intel differs
- Unity 6.7: available.
- Implementation: groupshared float r[N], g[N]; or odd stride padding.
- Correctness: none
- Verify: RGP instruction timing; A/B time.
- Evidence: E1
- Sources: https://gpuopen.com/learn/rdna-performance-guide/ https://docs.nvidia.com/cuda/pdf/CUDA_C_Best_Practices_Guide.pdf https://www.intel.com/content/www/us/en/developer/articles/guide/arc-a-series-gaming-api-developer-optimization.html
- Overlaps: none found

### DSK-F14: Buffer and texture access order: make a wave touch contiguous aligned memory
- Topics: memory-layout, compute
- Claim: NVIDIA (CUDA, cc>=6.0) transfers 32-byte sectors per warp: aligned consecutive 4-byte loads need 4, misaligned 5 (V100: about 9/10 of aligned bandwidth in a copy kernel), stride 2 wastes half. Intel Xe-LP: fill whole 64-byte lines per thread group of writes. AMD: 8x8 group writing 8x8 blocks of 256 B.
- Mechanism: Sector/cache-line granularity.
- Conditions: Bandwidth-bound passes. Random access patterns gain nothing from layout of the struct alone.
- Applies to: all
- Unity 6.7: available.
- Implementation: index by SV_DispatchThreadID linear; split cold fields of a StructuredBuffer into another buffer.
- Correctness: CUDA figure is not an HLSL guarantee.
- Verify: Nsight/RGP memory counters.
- Evidence: E1
- Sources: https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html https://gpuopen.com/learn/rdna-performance-guide/ https://docs.nvidia.com/cuda/pdf/CUDA_C_Best_Practices_Guide.pdf
- Overlaps: none found

### DSK-F15: Thread-group ID swizzling for L2 locality
- Topics: compute, memory-layout
- Claim: Remap SV_GroupID so concurrently launched groups walk vertical tiles N groups wide instead of full rows. RTX 2080, 1440p, Battlefield V denoiser, N=16: pass about 47% faster, L2 read hit 63% to 86% (GDC 2019).
- Mechanism: Row-major launch spreads in-flight groups across distant texels, so wide footprints miss L2.
- Conditions: Only when VRAM is the top unit, L2 load hit well below 80% and footprints of neighbour groups overlap (wide filters). No gain otherwise; author found it better than Morton.
- Applies to: NVIDIA measured; principle for any cache; D3D12 in source
- Unity 6.7: available as is.
- Implementation: t = group.y*W+group.x; tile = t/(H*N); remap x inside tile; handle last partial tile.
- Correctness: Must stay a bijection over all groups.
- Verify: L2 hit rate before and after.
- Evidence: E2
- Sources: https://developer.nvidia.com/blog/optimizing-compute-shaders-for-l2-locality-using-thread-group-id-swizzling/
- Overlaps: none found

### DSK-F16: Single-pass downsampling (SPD) replaces per-mip dispatches
- Topics: compute, algorithms
- Claim: One dispatch builds up to 12 mips: each group handles 64x64 source texels, first levels via quad ops or LDS, mid mip written to a globallycoherent UAV, and an InterlockedAdd counter lets only the last group produce the tail mips.
- Mechanism: Removes per-mip barriers and re-reads; no group waits on another.
- Conditions: Full chains of depth/luminance/colour. Little gain for 1-3 mips. Needs many UAVs bound.
- Applies to: all SM6 desktop; LDS path works without wave ops
- Unity 6.7: needs equivalent: port by hand (RWTexture2D per mip, globallycoherent); check UAV count per target. Unity pyramid (F11) is an in-engine alternative.
- Implementation: Original rewrite of the structure; packed FP16 path optional.
- Correctness: globallycoherent and atomic exit are required, else stale reads; NPOT and filter choice (min/max/avg) change results.
- Verify: Compare mips with a reference chain; barrier count in RenderDoc/PIX.
- Evidence: E2 (production MIT source read, not run)
- Sources: https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/tree/c6efa6bf7f2027b3ec94f28578bb5965eabb9e55/sdk/include/FidelityFX/gpu/spd/ffx_spd.h (MIT) https://gpuopen.com/fidelityfx-spd/
- Overlaps: none found

### DSK-F17: GPU radix sort structure (FidelityFX Parallel Sort)
- Topics: compute, algorithms, wave-ops
- Claim: 4 bits per pass in count, reduce, scan, scan-add, scatter kernels (plus indirect-args setup); 128-thread groups, 4 keys per thread, at most 800 groups. Scatter first pre-sorts the group locally 2 bits at a time using four 8-bit counters packed in one uint, then writes runs of equal digits together.
- Mechanism: Per-group histograms then a global prefix; local pre-sort makes global writes coherent; packed counters run one prefix scan for four buckets.
- Conditions: Large key counts on GPU. Overhead dominates small arrays. 8-bit packed counters require group size <= 255.
- Applies to: SM6 (wave sum/prefix)
- Unity 6.7: needs equivalent: Unity SRP Core ships Runtime/Utilities/GPUSort and GPUPrefixSum (public API not checked; ALG/UGS).
- Implementation: Reuse the packed-counter idea for any 4-bucket scan.
- Correctness: See F09 for lane assumption; scatter uses groupshared and many barriers.
- Verify: Compare with CPU sort.
- Evidence: E2 (source read)
- Sources: https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/tree/c6efa6bf7f2027b3ec94f28578bb5965eabb9e55/sdk/include/FidelityFX/gpu/parallelsort (MIT)
- Overlaps: none found

### DSK-F18: Scalarize: keep wave-uniform data in scalar registers
- Topics: gpu-architecture, wave-ops
- Claim: Values identical across a wave (group id, cbuffer data, WaveReadLaneFirst results) cost SGPRs, not VGPRs; load uniform data through StructuredBuffer/ByteAddressBuffer rather than typed buffers/textures (a 4x4 matrix via typed buffer took 16 VGPRs on GCN).
- Mechanism: AMD has a scalar unit and register file; typed loads return per-lane.
- Conditions: Register-limited AMD shaders with per-tile data (light lists). Little effect on NVIDIA/Intel registers.
- Applies to: AMD GCN/RDNA; SM6 for wave ops
- Unity 6.7: partly: compiler does this automatically for provably uniform values; explicit loop needs DXC.
- Implementation: loop { id = WaveReadLaneFirst(i); if (id == i) { use uniform id; break; } }
- Correctness: Non-uniform resource indices need NonUniformResourceIndex when not scalarized.
- Verify: RGA VGPR/SGPR counts.
- Evidence: E1
- Sources: https://gpuopen.com/learn/optimizing-gpu-occupancy-resource-usage-large-thread-groups/ https://gpuopen.com/learn/rdna-performance-guide/
- Overlaps: none found

### DSK-F19: Read constant buffers uniformly; divergent lookups belong in SRV buffers
- Topics: memory-layout
- Claim: On NVIDIA warp-divergent cbuffer or immediate-constant-array reads are slow; skinning palettes and tables go in StructuredBuffer. Intel: prefer compile-time offsets and keep hot constants together.
- Mechanism: Constant path is optimised for one address per warp.
- Conditions: Per-lane indexed tables. Uniform index: cbuffer fine.
- Applies to: NVIDIA, Intel; all APIs
- Unity 6.7: available (StructuredBuffer).
- Implementation: StructuredBuffer<float3x4> _Bones;
- Correctness: SRV vertex access may be unavailable on low-end targets (MOB/U67).
- Verify: SM/memory throughput in Nsight.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html
- Overlaps: none found

### DSK-F20: Pack fields manually in buffers and groupshared
- Topics: memory-layout, precision
- Claim: Use smallest type that covers the range and bit-pack (f32tof16, bit fields) to cut bandwidth, LDS and registers. Bools are cheap on AMD; do not emulate them with float.
- Mechanism: Fewer bytes per element; f16tof32/f32tof16 full rate on GCN.
- Conditions: Bandwidth/LDS-bound. Pure ALU-bound shaders pay unpack cost. 16-bit min16/half in buffers still 32-bit without native 16-bit.
- Applies to: all
- Unity 6.7: available.
- Implementation: uint p = f32tof16(a) | (f32tof16(b) << 16);
- Correctness: Quantization error; range checks.
- Verify: Buffer size, bandwidth counters.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ https://gpuopen.com/learn/optimizing-gpu-occupancy-resource-usage-large-thread-groups/
- Overlaps: rendering-engine/shader-graph-compile-log:10 (half in buffer takes 32 bits): agrees

### DSK-F21: FP16 gain depends on the GPU; on some it is zero or negative
- Topics: precision, platform
- Claim: NVIDIA Ampere runs FP16 and FP32 at equal rate (conversions can make FP16 a net loss); Turing can issue FP16 at 2x. AMD Vega+ does packed FP16 at 2x and RDNA saves VGPRs. Intel Xe-LP/HPG: double-rate FP16; mixing precisions adds conversions.
- Mechanism: Rate and register packing are per architecture.
- Conditions: Register- or ALU-bound on Turing/Vega/RDNA/Xe; keep whole expression chains in one precision.
- Applies to: as above; native 16-bit needs SM6.2 + DXC (-enable-16bit-types)
- Unity 6.7: `#pragma require native16bit` for true 16-bit; otherwise half is float on non-mobile targets unless Shader Precision Model is Unified (min16float, driver may ignore).
- Implementation: Do not mix half/float inside loops.
- Correctness: Range +-65504, 11-bit mantissa; positions and UVs of large textures stay float.
- Verify: Check ISA for 16-bit ops; time.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ https://gpuopen.com/learn/rdna-performance-guide/ https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html
- Overlaps: rendering-engine/gpu-load:13 and shader-graph-compile-log:10: agree; add that desktop rate gain is architecture-dependent

### DSK-F22: Transcendentals and arc functions are slower-rate on RDNA and Intel
- Topics: arithmetic
- Claim: RDNA: sin/cos/sqrt/log/rcp at quarter rate, tan is three of them, atan/acos can exceed 100 cycles. Xe-HPG table: FMA/add/mul 8 ops/clk per vector engine, rcp/sqrt/rsqrt/log/exp/trig 2, pow and fdiv 1, idiv 1/6 to 1.33 as printed.
- Mechanism: Special-function units are narrower than FMA lanes.
- Conditions: ALU-bound shaders only. A table lookup trades ALU for memory and can lose when bandwidth-bound.
- Applies to: AMD RDNA, Intel Xe-HPG
- Unity 6.7: available.
- Implementation: Precompute in cbuffer, polynomial approximations (NUM domain).
- Correctness: State error bound for each approximation.
- Verify: ISA instruction count; time.
- Evidence: E1
- Sources: https://gpuopen.com/learn/rdna-performance-guide/ https://www.intel.com/content/www/us/en/developer/articles/guide/arc-a-series-gaming-api-developer-optimization.html
- Overlaps: rendering-engine/gpu-load: no conflicting rate claim

### DSK-F23: Gather for single-channel 2x2 fetches
- Topics: texture-sampling
- Claim: Gather returns four texels in one instruction; NVIDIA states almost 4x lower latency than 4 samples, AMD less TEX traffic and fewer address registers (8 to 2 in its example).
- Mechanism: One texture instruction, one footprint.
- Conditions: Depth/AO/shadow filters reading one channel. No use when all channels are needed.
- Applies to: all SM4.1+
- Unity 6.7: available: GATHER_TEXTURE2D / .GatherRed (platform support via SystemInfo.supportsGatherRendering or target).
- Implementation: float4 d = tex.GatherRed(s, uv);
- Correctness: Component order and half-texel offsets.
- Verify: Image diff; TEX counters.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ https://gpuopen.com/learn/rdna-performance-guide/
- Overlaps: none found

### DSK-F24: Point sampling when filtering adds nothing
- Topics: texture-sampling
- Claim: NVIDIA: point filtering can take a fast TEX path, up to 2x, for native-resolution reads or low-res data where nearest is accurate.
- Mechanism: Cheaper filter path.
- Conditions: Only if output is identical or acceptable.
- Applies to: NVIDIA
- Unity 6.7: available (sampler_PointClamp, Load).
- Implementation: SAMPLE_TEXTURE2D(t, sampler_PointClamp, uv) at 1:1.
- Correctness: Aliasing if not 1:1.
- Verify: Image diff.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-shaders/
- Overlaps: none found

### DSK-F25: Disassembled branch hints: [branch] vs [flatten], and all-resources-bound
- Topics: control-flow
- Claim: [branch] keeps expensive work (texture fetches) from being hoisted and executed by all lanes; [flatten] for tiny cheap arms. NVIDIA also suggests DXC -all-resources-bound.
- Mechanism: Flattened code runs both sides; divergence still runs both on mixed waves.
- Conditions: [branch] pays when the skipped path is expensive and waves are mostly coherent.
- Applies to: all
- Unity 6.7: [branch]/[flatten] available; -all-resources-bound flag exposure unverified.
- Implementation: [branch] if (w > 0) c += SampleLevelExpensive();
- Correctness: Derivative-using samples inside dynamic branches need explicit LOD/grad.
- Verify: ISA view.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html
- Overlaps: none found

### DSK-F26: Prefer pixel-kill avoidance and compute for divergent full-screen work
- Topics: shader-stages
- Claim: discard/clip with depth write, pixel depth output and UAV writes disable early-Z; AMD: use depth-equal after a prepass for long shaders. AMD pre-RDNA3: divergent full-screen work goes to compute (pixel waves can block on export); compute also avoids helper lanes (up to about 2%).
- Mechanism: Early depth rejects 16x16 tiles to pixels before shading.
- Conditions: Compute loses when fixed-function compression/VRS/tile memory matter (mobile: MOB).
- Applies to: NVIDIA, AMD desktop
- Unity 6.7: available.
- Implementation: Prefer SetRenderTarget depth test over in-shader rejection.
- Correctness: Compute output needs UAV-capable format.
- Verify: GPU time per pass.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ https://gpuopen.com/learn/rdna-performance-guide/
- Overlaps: rendering-engine/overdraw-render-queue: consistent

### DSK-F27: Async compute pays only when workloads load different units
- Topics: compute, measurement
- Claim: Overlap candidates should both be low on their top unit and use different datapaths; do not stack two L1/L2/VRAM-heavy passes, small dispatches may be better on the graphics queue, long async jobs must finish before the graphics dependency. AMD: avoid overlapping with export-bound draws; good partners are depth prepass, shadows, post.
- Mechanism: Queues share SMs/CUs, caches and bandwidth; fences serialize.
- Conditions: More gain on larger GPUs and lower resolutions (more idle SMs). Can lose outright.
- Applies to: NVIDIA, AMD (Ampere: compute-compute efficient); D3D12/Vulkan; Intel: profile first
- Unity 6.7: available: RenderGraph EnableAsyncCompute / Graphics.ExecuteCommandBufferAsync, gated by SystemInfo.supportsAsyncCompute; not WebGPU.
- Implementation: Toggle per pass and keep only measured wins.
- Correctness: Fences required; no shared read/write resource.
- Verify: Whole-frame average time on each tier.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-async-compute-and-overlap/ https://gpuopen.com/learn/rdna-performance-guide/ https://www.intel.com/content/www/us/en/developer/articles/guide/arc-a-series-gaming-api-developer-optimization.html
- Overlaps: platforms/console.md:31 and gpu-load:15 ([console]): agree, desktop applies too

### DSK-F28: Barriers: fewer, batched, narrow, no read-to-read
- Topics: compute, platform
- Claim: All three vendors: each barrier can flush or stall; transition once to the full read state, batch, split where possible.
- Mechanism: Cache flush and wait-for-idle.
- Conditions: Many small passes/dispatches. Unity tracks states itself.
- Applies to: D3D12/Vulkan
- Unity 6.7: partial: Unity/RenderGraph issues barriers; user control is pass merging and not alternating read/write use between dispatches.
- Implementation: Order dispatches that read a resource together; merge dispatches.
- Correctness: Missing sync corrupts results.
- Verify: PIX/Nsight barrier list.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-barriers/ https://gpuopen.com/learn/rdna-performance-guide/ https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html
- Overlaps: rendering-engine/render-graph-principles: check, not contradicted

### DSK-F29: ByteAddress vs structured vs typed: vendors differ
- Topics: memory-layout
- Claim: NVIDIA prefers StructuredBuffer to raw (alignment). Intel Xe-LP: ByteAddressBuffer consecutive loads are optimised. AMD: structured/raw allow scalar loads, typed do not.
- Mechanism: Different load instructions per driver.
- Conditions: No universal pick; structured is a safe default for fixed layouts.
- Applies to: all
- Unity 6.7: available (WebGPU: no RWBuffer).
- Implementation: StructuredBuffer with 16-byte-aligned stride.
- Correctness: Stride rules differ per API (HLC/U67).
- Verify: A/B on target.
- Evidence: E1
- Sources: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html https://gpuopen.com/learn/optimizing-gpu-occupancy-resource-usage-large-thread-groups/
- Overlaps: platforms/web-graphics.md:7: consistent

### DSK-F30: Vendor-selected group size is a real Unity pattern (STP)
- Topics: platform, compute
- Claim: SRP Core's STP compiles 8x8 by default and 8x16 (ENABLE_LARGE_KERNEL) on Qualcomm, commented as needed for peak FP16 ALU efficiency.
- Mechanism: Group size affects FP16 issue on some GPUs.
- Conditions: Choose by measurement, not for desktop vendors by default.
- Applies to: Qualcomm in this case; pattern is general
- Unity 6.7: available as is: multi_compile keyword + SystemInfo.graphicsDeviceVendorID.
- Implementation: #pragma multi_compile _ LARGE_KERNEL
- Correctness: Dispatch count must follow the variant.
- Verify: Time per variant.
- Evidence: E1 (source comment, 17.7.0)
- Sources: <Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STP.cs
- Overlaps: none found

### DSK-F31: Free tools per vendor; which methods port
- Topics: measurement
- Claim: Nsight Graphics (PPP/GPU Trace), Radeon GPU Profiler/Analyzer/PIX AMD plugin (occupancy, limiter, live registers), Intel GPA (EU/XVE active, ISA, spill, shader profiler). PPP ports to Unity users with these; occupancy analysis ports via RGP (AMD GPUs only); RGA works offline on any host.
- Mechanism: Vendor counters need vendor hardware.
- Conditions: Intel GPA shader profiler page covers Gen9/Gen11 drivers (2023.2); newer support unverified.
- Applies to: per vendor; D3D12/Vulkan (GPA also D3D11)
- Unity 6.7: compile with `#pragma enable_d3d11_debug_symbols` for source mapping (U67/PRF to confirm).
- Implementation: One capture per question.
- Correctness: Counters perturb timing.
- Verify: -
- Evidence: E1
- Sources: https://gpuopen.com/learn/occupancy-explained/ https://www.intel.com/content/www/us/en/docs/gpa/user-guide/2023-2/optimize-shaders.html https://www.intel.com/content/www/us/en/docs/gpa/cookbook/2024-4/optimize-shader-execution.html
- Overlaps: measurement/rendering-profiler-gpu-tools, native-profilers: extends

### DSK-F32: Intel GRF modes are a compute-runtime choice, not an HLSL one
- Topics: gpu-architecture, platform
- Claim: Data Center Max: 128 registers x 8 threads or 256 x 4 per vector engine; large mode trades threads for no spills.
- Mechanism: 64 KB register file split two ways.
- Conditions: Relevant only as occupancy-vs-registers illustration; the flag documents only pvc.
- Applies to: Intel Xe-HPC
- Unity 6.7: unavailable.
- Implementation: Reduce pressure in code instead.
- Correctness: none
- Verify: -
- Evidence: E1
- Sources: https://www.intel.com/content/www/us/en/docs/oneapi/optimization-guide-gpu/current/small-register-mode-vs-large-register-mode.html
- Overlaps: none found

## Rejected

- "FP16 is always faster": contradicted by NVIDIA for Ampere (F21).
- "Always maximize occupancy": contradicted by AMD for ALU-bound and cache-thrashing work (F02).
- One best thread-group size: vendors differ (F06).
- CUDA-only items (persistent L2 hints, asynchronous copy, register cap flag, CUDA occupancy API): no HLSL equivalent.
- Root signature, descriptor, heap and ResourceBarrier-flag advice: engine-owned in Unity; not user rules.
- Vertex NaN culling, fast geometry path, mesh shaders, ROV: out of this domain's Unity evidence (U67).
- Intel "keep SLM below 73 B per lane" as a general limit: Xe-LP only (kept conditional in F12).
- AMD 50% speedup from 48 to 32 VGPRs: platform unnamed in source.
- Intel GPA cookbook CPU-side tips (normalize on CPU, drop attenuation): content change, not a shader rule.

## Open questions

- Does Unity 6.7 pass `[WaveSize]` through DXC, and which wave width does D3D12 report per kernel?
- Which platforms besides D3D12 accept `#pragma require wave*` in 6.7 (consoles, Vulkan, Metal)?
- Do Unity GPUSort/GPUPrefixSum offer a public API, and do they handle narrow waves?
- Battlemage/Xe2 and RDNA4 (dynamic VGPR), RTX 50 guidance: no current game-oriented guide found.
- RDNA4 wave32 VGPR granularity numbers, for an occupancy step table.
- Roofline or top-down GPU analysis with free tools: not covered by these sources; only PPP and occupancy are supported here.
- NVIDIA descriptor and constant-buffer "Advanced API Performance" posts: not read.

## Discovered sources

- GPUOpen GPC 2024 occupancy slides: full read for a granularity table.
- Intel oneAPI GPU optimization guide, thread mapping and occupancy: SIMD/thread arithmetic.
- https://asawicki.info/news_1734_which_values_are_scalar_in_a_shader: scalarization (independent).
- https://chipsandcheese.com/p/dynamic-register-allocation-on-amds: RDNA4 register allocation.
