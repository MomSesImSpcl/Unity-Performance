# Desktop GPUs: NVIDIA, AMD, Intel

Open when: tuning shaders for PC or console-class GPUs.

Tools: [GPU profiling](../measurement/rendering-profiler-gpu-tools.md).

- **Occupancy only hides latency**: more resident waves help load-compute-store shaders, do nothing when ALU-bound and can thrash caches when memory-bound (AMD); lower occupancy without spills can win. No Unity occupancy control: change registers or group size and time it.
- **Registers set occupancy in steps**: peak live registers per lane, rounded up to allocation blocks, bound resident waves; a saving short of the next step gains nothing, and one heavy branch sets the shader's count. Shorten live ranges. Verify: RGA live VGPRs, RGP occupancy.
- **Spills add memory traffic**: compilers may spill rather than drop waves, which can cost more than fewer waves; Intel drops SIMD width (32, 16, 8) or spills. Use fewer temporaries, less unroll. Verify: RGP, Intel GPA spill count.
- **Wave width varies**: NVIDIA 32; AMD GCN 64, RDNA 32 or 64 per shader (driver); Intel 8, 16 or 32 per shader (compiler). [HARD RULE] Never hard-code it; size LDS for the narrowest; a two-level reduction assuming 16+ lanes fails at SIMD8. `SystemInfo.computeSubGroupSize` is one device value.
- **Group size**: NVIDIA 2 to 8 warps; AMD multiples of 64; Intel 8x8 or 64x1, 256+ can hurt occupancy; 64 suits all three to start. Registers, LDS and wave slots are placed per group, so 1024-thread groups can cap occupancy: only when sharing needs it. `[numthreads]` is compile time: two kernels or a keyword, timed per GPU.
- **AMD scalar registers**: wave-uniform values (group ID, cbuffer data, `WaveReadLaneFirst`) use scalar registers; structured or raw loads of uniform data can stay scalar, typed loads cannot. Helps register-limited AMD shaders; little effect elsewhere. Verify: RGA SGPR/VGPR counts.
- **LDS banks**: AMD and NVIDIA have 32 banks of 32 bits; lanes hitting one bank at different addresses serialize (fixes per vendor: [memory layout](gpu-memory-layout.md)). LDS tiles pay for wide filters reusing texels, not for tiny kernels. Verify: A/B time.
- **FP16 depends on the GPU**: Ampere runs it at FP32 rate (conversions can lose); Turing, Vega+ and Intel Xe issue it faster; RDNA saves VGPRs. One precision per chain. Desktop `half` is `float` unless Shader Precision Model is Uniform; true 16-bit: `UNITY_DEVICE_SUPPORTS_NATIVE_16BIT`. Verify: 16-bit ISA ops, GPU time.
- **Async compute** [D3D12]: pays only when overlapped passes load different units (AMD: depth prepass, shadows, post); two cache- or bandwidth-heavy passes collide. Unity: `Graphics.ExecuteCommandBufferAsync` if `SystemInfo.supportsAsyncCompute`; keep measured wins.
- **L2 swizzle**: when VRAM is the top unit, L2 hits are low and neighbouring groups overlap (wide filters), remap `SV_GroupID` so in-flight groups walk tiles N groups wide (NVIDIA measured a gain). Else no gain; keep it a bijection. Verify: L2 hit rate.

Sources: https://gpuopen.com/learn/occupancy-explained/, https://gpuopen.com/learn/rdna-performance-guide/, https://gpuopen.com/learn/optimizing-gpu-occupancy-resource-usage-large-thread-groups/, https://developer.nvidia.com/blog/advanced-api-performance-shaders/, https://developer.nvidia.com/blog/optimizing-compute-shaders-for-l2-locality-using-thread-group-id-swizzling/, https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html, https://www.intel.com/content/www/us/en/developer/articles/guide/arc-a-series-gaming-api-developer-optimization.html
