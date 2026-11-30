## 4. The GC strategy itself

- **Controlling the peak matters more than the mean** (the Tencent UPA framing): Unity's Mono/Boehm memory pool only grows and never shrinks, so **the peak is the lifetime footprint** — a single concentrated allocation spike raises the memory water level permanently. On low-end devices, "healthy mean, over-budget peak" still OOMs.
- **Allocate large before small** (UPA's official anti-fragmentation strategy): the Mono pool doesn't compact, so small fragments claiming space first shatter the pool, and later large objects can't fit and force further expansion. During loading, allocate the large blocks (object pools, big arrays, resident caches) all at once first, then let small allocations fill the gaps.
- **Incremental GC** (Player Settings; on by default in modern versions): slices a single stop-the-world pause into small steps across frames. It treats the *spikes*, not the *volume* — total allocation still has to be reduced by the means above.
- Call `GC.Collect()` deliberately where a pause is imperceptible (loading screens, results screens) to pay the debt when the user isn't sensitive to it.
- `GarbageCollector.GCMode = Disabled` is only for extreme cases like racing levels, and must be paired with zero-allocation discipline and a restore point.
