# Tencent field optimization handbook (integrating UPA / WeTest / Bugly official practice)

This file collects the **specific optimization criteria, methods, and cases** published officially by Tencent WeTest (UPA deep performance analysis) and Bugly. Its relationship to the other references in this skill: this is the "field criteria library in Tencent's terms" — once it identifies a problem, the details of the fix flow back to the corresponding reference file. Sources: the official interpretation guide for UPA deep performance reports, the 2018 Unite talk "Optimizing Projects with the UPA Tool," and the Bugly Professional documentation. Older entries are annotated with their modern equivalents.

## §1 Memory: reading UPA's three-way split, with an optimization checklist

UPA breaks memory into three parts, each with its own criteria and actions:

### 1.1 Mono Reserved (script memory) — "only rises, never falls; control the peak strictly"

- **Official criterion**: the Mono memory pool only grows and never shrinks (a Boehm characteristic — expansion is never returned), so **the peak is the lifetime footprint**. Every step upward in the report's green line (Reserved) is permanent. Frames dense with the red line mean the pool is expanding frequently, usually during a concentrated allocation period.
- **Fragmentation mechanism**: Mono is a non-compacting memory pool, so allocating many small fragments fragments it — the pool looks large (high Unused) yet can't fit a new large object, and expands further.
- **Official allocation strategy**: **"allocate large memory first, then small."** During loading, allocate the large blocks (pools, big arrays, resident caches) all at once first, then let small allocations fill the gaps; doing it the other way (small fragments claiming space first) shatters the pool.
- **Leak localization**: a steadily climbing Mono line → compare two snapshots to find the growing objects (the procedure is in [memory leak localization](../measurement/memory-leak-snapshots.md)). Common root causes: static collections accumulating, event subscriptions never removed, and pool Release not clearing reference fields ([advanced allocation strategy](../memory-layout/advanced-allocation.md)).
- **Companion C# discipline**: controlling the peak matters more than the mean. A high GC frequency (the talk's case: 9.42 collections during the sampling period) = small fragment allocation every frame → zero it out per [GC allocation sources](../gc-allocation/INDEX.md).
