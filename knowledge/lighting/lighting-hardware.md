# Lighting on tile GPUs, desktop GPUs and power budgets

Use target captures to choose among [lighting paths](rendering-path-selection.md), shadow kernels and bake/probe alternatives. Hardware labels are hypotheses, not acceptance results.

Tile-based GPUs can retain attachments on chip, but extra depth/normal passes, screen-space shadow resolves, incompatible renderer features and G-buffer stores can force bandwidth or tile breaks. Tile-only deferred depends on API/path/attachment compatibility. Avoid copying immediate-mode desktop conclusions onto mobile or untethered XR. Render-pass merging is useful only when the capture proves reduced external loads/stores; reuse [tile guidance](../rendering-engine/urp-tile-vrs-depth-fetch.md).

Depth compression and early depth can reduce raster work for opaque shadow casters, but benefit depends on format, clear/store state and geometry. Alpha discard, two-sided geometry and displaced silhouettes can defeat assumptions; preserve correctness while inspecting early/late depth counters. A depth prepass saves expensive overdraw only when it repays duplicate geometry/submission and memory cost. Transparent lights/glows still need an overdraw budget.

Comparison samplers exploit specialized texture units; wider kernels increase potential fetches/cache pressure. Coherent UV/light order helps locality, while random sampling/long light lists can scatter access. Bandwidth estimates count bytes/sample as an upper model, not measured DRAM traffic: caches and compression matter. Keep depth/position math precise; use lower precision only where target ISA and image tests show value.

Light/shadow shader branches can diverge within a wave/warp; occupancy depends on registers, wave size and shared memory. Unrolling a large filter/list can raise register pressure and reduce active waves. A custom compute light builder needs bounded lists and explicit synchronization, not an assumption that more threads always help. Reuse [shader hardware topics](../shaders/INDEX.md) for detailed ISA/layout rules.

Measure sustained mobile sessions after thermal stabilization; log GPU/CPU clocks, temperature/power where available, resolution, refresh rate and quality. A cold burst test does not establish a battery or sustained frame budget. XR needs both views, multiview/quad-view behavior, target refresh and compositor headroom.

Use AGI/Arm tools on supported Android devices, Xcode Metal tools on Apple, or PIX/Nsight/RenderDoc where API/device support permits. Collect pass timings, bandwidth/cache, occupancy and thermal evidence; this Windows GTX 1080 Ti run establishes none of the mobile/XR limits.

Sources: [Unity performance](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/optimize-for-better-performance), [tool/source inventory](../../research/lighting-shadow-performance/sources.md).
