# Shader review checklist

Open when: reviewing a shader, Shader Graph or compute kernel for correctness and GPU cost.

Order of optimization work: [GPU ladder](gpu-optimization-ladder.md). Variant and build settings: [shader build settings](../rendering-engine/shader-build-settings.md).

Review in this order: an earlier step can make a later finding moot. Each finding names the step, the bottleneck it addresses and how it was verified.

1. **Correctness**: undefined reads (out of bounds, uninitialized, implicit derivatives in divergent flow), races and missing barriers, NaN and Inf sources, CPU-GPU layout mismatches. [correctness](shader-correctness.md), [memory layout](gpu-memory-layout.md)
2. **Compatibility**: compiles and runs on every target API; optional features (`#pragma require`, DXC keywords, geometry, tessellation) have a fallback; `#pragma target` fits the weakest device. [compatibility](unity-shader-compatibility.md)
3. **Unnecessary work**: overdraw, blending on opaques, `discard` that costs early depth, unused passes, interpolators, nodes and channels, per-pixel work that is constant per draw. [render state](shaderlab-render-state.md), [Shader Graph](shader-graph-performance.md)
4. **Algorithm and placement**: per-object, per-vertex, per-pixel or compute placement; pass count; a cheaper algorithm for the same result. [stages](shader-stages-interpolators.md), [algorithms](gpu-parallel-algorithms.md)
5. **Memory access**: bytes per pixel or thread, formats and compression, packing, coherent buffer access, fetch type and filtering, attachment loads and stores on tilers. [memory layout](gpu-memory-layout.md), [sampling](texture-sampling.md), [tile-based](gpu-tile-based.md)
6. **Arithmetic**: precision chosen per value, special functions in hot paths, terms that could be precomputed. [precision](hlsl-precision.md), [arithmetic](hlsl-arithmetic.md)
7. **Control flow**: branch coherence, variant or dynamic branch, loop attributes and unrolling. [control flow](hlsl-control-flow.md)
8. **GPU execution**: registers and spills, occupancy only where latency-bound, group size, groupshared use and barriers, wave operations with a fallback. [desktop GPUs](gpu-desktop-architectures.md), [dispatch](compute-dispatch.md), [sync](compute-sync-atomics.md), [waves](wave-intrinsics.md)
9. **Architecture-specific**: a per-vendor variant or trick justified by a measurement on that GPU family, tile-based and immediate-mode targets both checked. [desktop GPUs](gpu-desktop-architectures.md), [tile-based](gpu-tile-based.md)
10. **Measurement**: GPU-bound confirmed, bound unit named, A/A then interleaved A/B, per-pass GPU time, image or numeric diff beside the time. [verification](shader-verification.md), [code inspection](shader-code-inspection.md)
