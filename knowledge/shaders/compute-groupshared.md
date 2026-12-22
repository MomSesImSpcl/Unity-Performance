# Compute groupshared: sharing, size limits, banks

Open when: threads of a group share data through groupshared memory, or a kernel's groupshared size must fit every target.

Barriers, atomics: [sync](compute-sync-atomics.md). Group size: [dispatch](compute-dispatch.md). Mali: [tile-based](gpu-tile-based-shaders.md).

- **groupshared shares results**: pays when several threads read each loaded or computed value (wide filters, scan trees). The texture cache already serves small footprints; LDS per group caps occupancy. Verify: A/B against direct loads per vendor.
- **[HARD RULE] Fit the smallest target's limit**: D3D11 and D3D12 guarantee 32 KB per group. Vulkan requires only 16 KB (some mobile devices stop there) and WebGPU defaults to 16 KB; Metal allows 16,352 B on Apple A8, 16 KB on A9 and A10, 32 KB from A11. Unity documents no limit and has no query (`SystemInfo.maxComputeWorkGroupSize` covers threads only: 512 per group on Metal A8 to A10). Over the device limit, pipeline creation or kernel load fails: keep portable kernels at 16 KB or ship a smaller-tile variant. Verify: `ComputeShader.IsSupported(kernel)` on the lowest target device.
- **Bank conflicts**: lanes hitting one bank at different addresses serialize (AMD, NVIDIA: 32 banks), as in scan trees whose stride doubles per level: pad one slot per bank count or split channels into arrays (Unity's color pyramid), as AMD and NVIDIA favour. Not when a lane reads its whole float4, which Intel advises. Verify: A/B time per vendor.

Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm, https://docs.vulkan.org/spec/latest/chapters/limits.html, https://developer.mozilla.org/en-US/docs/Web/API/GPUSupportedLimits, https://developer.apple.com/metal/Metal-Feature-Set-Tables.pdf, https://gpuopen.com/learn/rdna-performance-guide/
