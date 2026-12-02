## §4 Cache friendliness and data layout (the last notch of squeezing)

The test: **performance comes from "sequential access over contiguous memory," not from "a cleverer single-point algorithm."** You only need this notch for per-frame batch processing of thousands of items or more. When you get here:

- **SoA instead of AoS** ([AoS → SoA](../memory-layout/aos-to-soa.md)): if a per-frame pass only touches position, put positions in their own array — don't drag a 128-byte entity struct through the cache.
- **Hot/cold separation**: split the fields read every frame (pos/vel/flags) from the occasionally read ones (name, description, callbacks) into two structs linked by index.
- **Branch elimination**: pre-bucket the `if` inside a hot loop by condition (separate lists for alive and dead objects), or use branchless arithmetic; in million-iteration loops, replace virtual dispatch with concrete-type dispatch ([SOLID in practice](../design/solid.md), hot-path exemption).
- Going deeper (SIMD, false sharing, prefetching, Burst/Jobs) → hand off to the **unity-performance** skill. This standard requires only that [complexity discipline](complexity-discipline.md), [data structure selection](data-structure-selection.md) and [space discipline](space-discipline.md) are clean before you reach this notch — 90% of "slow algorithms" die from the wrong container and allocation inside a loop, not from a lack of SIMD.
