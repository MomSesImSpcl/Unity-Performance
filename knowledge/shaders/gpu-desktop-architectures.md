# Desktop GPUs: NVIDIA, AMD, Intel

Open when: tuning shaders for PC or console-class GPUs.

Tools: [GPU profiling](../measurement/rendering-profiler-gpu-tools.md).

- **Occupancy only hides latency**: more resident waves help load-compute-store shaders, do nothing when ALU-bound and can thrash caches when memory-bound (AMD); lower occupancy without spills can win. No Unity occupancy control: change registers or group size and time it.
- **Registers set occupancy in steps**: peak live registers per lane, rounded up to allocation blocks, bound resident waves; a saving short of the next step gains nothing, and one heavy branch sets the shader's count. Shorten live ranges. Verify: RGA live VGPRs, RGP occupancy.
- **Spills add memory traffic**: compilers may spill rather than drop waves, which can cost more than fewer waves; Intel drops SIMD width (32, 16, 8) or spills. Use fewer temporaries, less unroll. Verify: RGP, Intel GPA spill count.
- **Wave width varies**: NVIDIA 32; AMD GCN 64, RDNA 32 or 64 per shader (driver); Intel 8, 16 or 32 per shader (compiler), so a two-level reduction assuming 16+ lanes fails at SIMD8. Sizing rules: [wave intrinsics](wave-intrinsics.md).
- **Group size**: a multiple of the widest wave (AMD GCN: 64); 64 (8x8, 64x1) is a start NVIDIA, AMD and Intel guides support; then time per GPU. Per-group allocation, kernel variants: [dispatch](compute-dispatch.md).
- **AMD scalar registers**: structured or raw loads of wave-uniform data can stay scalar, typed loads cannot; when scalarizing pays: [waves](wave-intrinsics.md). Verify: RGA SGPR/VGPR counts.
- **LDS**: AMD and NVIDIA have 32 banks of 32 bits; conflicts, padding and when tiles pay: [groupshared](compute-groupshared.md).
- **FP16 depends on the GPU**: Ampere runs it at FP32 rate (conversions can lose); Turing, Vega+ and Intel Xe issue it faster; RDNA saves VGPRs. One precision per chain. Desktop `half` is 32-bit unless Shader Precision Model is Unified and Core RP `Common.hlsl` is included (WebGPU: never), or the native 16-bit DXC variant runs; D3D12 compiles with FXC by default ([precision](hlsl-precision.md)). Verify: 16-bit ISA ops, GPU time.
- **Async compute** [D3D12]: pays only when overlapped passes load different units (AMD: depth prepass, shadows, post); two cache- or bandwidth-heavy passes collide. Unity: `Graphics.ExecuteCommandBufferAsync` if `SystemInfo.supportsAsyncCompute`; keep measured wins.
- **L2 swizzle**: when VRAM is the top unit, L2 hits are low and neighbouring groups overlap (wide filters), remap `SV_GroupID` so in-flight groups walk tiles N groups wide (NVIDIA measured a gain). Else no gain; keep it a bijection. Verify: L2 hit rate.

Sources: https://gpuopen.com/learn/occupancy-explained/, https://gpuopen.com/learn/rdna-performance-guide/, https://gpuopen.com/learn/optimizing-gpu-occupancy-resource-usage-large-thread-groups/, https://developer.nvidia.com/blog/advanced-api-performance-shaders/, https://developer.nvidia.com/blog/optimizing-compute-shaders-for-l2-locality-using-thread-group-id-swizzling/, https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html, https://www.intel.com/content/www/us/en/developer/articles/guide/arc-a-series-gaming-api-developer-optimization.html
