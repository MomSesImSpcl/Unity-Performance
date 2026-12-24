# Shaders, HLSL and GPU

ShaderLab, HLSL, compute and GPU execution for Unity 6.7. Confirm the frame is GPU-bound first ([CPU vs GPU bound](../measurement/cpu-vs-gpu-bound.md)). Open only the topics that match the task.

- [GPU optimization ladder G0-G6](gpu-optimization-ladder.md): layer order, bound unit first
- [Shader review checklist](shader-review-checklist.md): ten steps, a topic each
- [Compile path and pragmas](unity-shader-compatibility.md): FXC, DXC, HLSLcc per API, `#pragma require`, keywords
- [Shader feature support](unity-shader-features.md): wave ops, 16-bit, async compute, indirect, stages
- [Correctness](shader-correctness.md): out-of-bounds, races, layout, derivatives
- [Numerics](shader-numerics.md): NaN, Inf, zero division, precision loss
- [ShaderLab render state](shaderlab-render-state.md): passes, depth, early-Z, blending, queues
- [Precision](hlsl-precision.md): half, min16float, native 16-bit, ranges
- [Arithmetic](hlsl-arithmetic.md): folding, division, transcendentals, packing
- [Approximations](hlsl-approximations.md): fast functions, error bounds, special values
- [Procedural math](hlsl-procedural-math.md): hashes, coordinates, time, smooth min
- [Control flow](hlsl-control-flow.md): branch kinds, hints, loops, specialization
- [Memory layout](gpu-memory-layout.md): cbuffers, buffer layouts, C# structs, access patterns
- [Texture sampling](texture-sampling.md): Sample, Load, Gather, mips, LUT vs math
- [Stages and interpolators](shader-stages-interpolators.md): vertex vs fragment, quads, tessellation
- [Compute dispatch](compute-dispatch.md): group size, indirect, async compute, readback
- [Groupshared](compute-groupshared.md): sharing, limits, banks
- [Compute sync and atomics](compute-sync-atomics.md): barriers, atomics, forward progress
- [Wave intrinsics](wave-intrinsics.md): keywords, fallback, wave size, divergence
- [Parallel algorithms](gpu-parallel-algorithms.md): reduction, scan, compaction, histograms
- [GPU sorting](gpu-sorting.md): radix, bitonic, counting-sort grids
- [Desktop GPUs](gpu-desktop-architectures.md): NVIDIA, AMD, Intel occupancy, groups
- [Tile-based passes](gpu-tile-based.md): on-tile attachments, load/store, MSAA
- [Tile-based shaders](gpu-tile-based-shaders.md): framebuffer fetch, discard, half, varyings
- [Shader Graph performance](shader-graph-performance.md): Branch node, keywords, precision
- [Verification](shader-verification.md): A/B method, GPU timing, thermals
- [Code inspection](shader-code-inspection.md): compiled listings, offline compilers
