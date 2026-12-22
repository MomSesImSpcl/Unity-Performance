# GPU optimization ladder

Open when: a shader or GPU pass is the measured bottleneck.

CPU: [C# ladder](../compiler-runtime/optimization-ladder.md). First split: [CPU-bound vs GPU-bound](../measurement/cpu-vs-gpu-bound.md).

- **Confirm GPU-bound, then name the bound unit** ([causes](../rendering-engine/render-bottleneck-causes.md): ALU, texture, bandwidth, render-target writes, vertex, compute scaling) by per-pass time, one-input tests or counters ([verification](shader-verification.md)). Work on another unit gains nothing or moves load elsewhere.

| Layer | Direction | Typical gain | Open |
| :- | :- | :- | :- |
| G0 Correctness, compatibility | Defined results on every target API, fallbacks, matching CPU-GPU layouts | None in speed; wrong or unloadable on one API is a regression | [compatibility](unity-shader-compatibility.md), [correctness](shader-correctness.md) |
| G1 Remove work | Fewer shaded pixels, layers, passes; early depth kept; keywords for skippable features | The work removed from the bound unit | [render state](shaderlab-render-state.md), [Shader Graph](shader-graph-performance.md) |
| G2 Algorithms, placement | Better algorithm; CPU, vertex, pixel or compute placement; fewer passes; precomputation | Can change how cost grows with resolution or count | [stages](shader-stages-interpolators.md), [algorithms](gpu-parallel-algorithms.md) |
| G3 Memory, layout | Fewer bytes per pixel or thread: formats, compression, packing, coherent access, on-tile passes | The bytes removed, when texture- or bandwidth-bound | [layout](gpu-memory-layout.md), [sampling](texture-sampling.md), [tile-based](gpu-tile-based.md) |
| G4 Arithmetic, control flow | Precision per value, cheaper functions, branch or select, loop shape | Only when ALU- or issue-bound | [precision](hlsl-precision.md), [arithmetic](hlsl-arithmetic.md), [control flow](hlsl-control-flow.md) |
| G5 GPU execution | Registers, spills, occupancy, group size, groupshared, barriers, waves | Latency-bound work (AMD: occupancy does not help ALU-bound work, can thrash caches) | [dispatch](compute-dispatch.md), [sync](compute-sync-atomics.md), [waves](wave-intrinsics.md) |
| G6 Architecture-specific | Vendor ISA, hardware counters, per-vendor variants | One GPU family; can lose on others | [inspection](shader-code-inspection.md) |

- **[DEFAULT] Work the layers in order** on an existing shader; each can change the bound unit, so re-measure before the next. Exceptions: G0 is never skipped, even if a fix costs time; writing habits (`half` colours on mobile, minimal depth and shadow passes, one full-screen triangle) do not wait; on tile-based GPUs the render pass is the unit of cost, so attachment loads, stores and merging come early; a measured lower-layer cause (a spill in a latency-bound pass) goes first.
- **Moving work shifts the bottleneck**: a LUT trades ALU for texture traffic, vertex placement fragment ALU for interpolators, compute fixed-function paths for memory writes. Re-measure after each step; compare output too.
- **Leave scalar optimizations to the compilers**: FXC, DXC, spirv-opt and drivers already fold constants, merge common subexpressions and hoist invariants. Effort pays where they lack facts: value ranges, precision, layout, placement, divergence, access patterns.

Sources: https://gpuopen.com/learn/occupancy-explained/, https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/sl-shader-performance, https://docs.vulkan.org/guide/latest/tile_based_rendering_best_practices.html, https://docs.mesa3d.org/nir/index.html
