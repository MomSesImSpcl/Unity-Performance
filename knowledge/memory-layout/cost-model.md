# Extreme optimization at the memory layer: GC internals, struct layout, cache friendliness

On modern CPUs, **time spent waiting on memory vastly exceeds time spent on arithmetic**: an L1 hit is ~4 cycles, a main-memory miss ~200+. Extreme optimization of memory-bound code is essentially "laying the data out the way the CPU likes it."

## 1. Cost model (establish the right intuition first)

| Operation | Order of magnitude | Implication |
|------|------|------|
| Allocating a small object (GC fast path) | ~10 ns, a pointer bump | Allocation itself isn't expensive; **the cost is the collection afterwards and heap fragmentation** |
| Gen0 collection | Proportional to the **number of surviving objects** | Objects allocated in bulk that die immediately are relatively cheap; the poison is objects that survive a round and get promoted |
| Gen2 / full GC | Millisecond-scale pauses | Middle-aged objects (caches and event closures that live a few seconds) hurt most: promoted and then dying, over and over |
| Reference type object header | 16 B minimum on 64-bit (header + method table pointer) | `class Point{float x,y;}` is really 24 B+, and an array of them costs a dereference per element |
| L1 / L2 / main memory access | 4 / 12 / 200+ cycles | Sequential access (prefetcher-friendly) is an order of magnitude faster than random jumping |

Heap regions specific to .NET (applicable to servers and toolchains):

- **LOH (Large Object Heap)**: arrays ≥85 KB go straight to the LOH, which isn't compacted and is only collected in Gen2 → repeatedly `new`ing large arrays inevitably fragments it. Fix: rent from ArrayPool, or allocate once and reuse.
- **POH (Pinned Object Heap, .NET 5+)**: for buffers that need long-term pinning use `GC.AllocateArray<T>(pinned: true)`, so you don't pin ordinary heap objects and block compaction.
- **Unity (Boehm GC)**: no generations, no compaction, and once the heap grows it almost never returns memory to the OS → controlling the **peak** matters even more. The generational intuition ("short-lived objects are cheap") does not apply in Unity, but the zero-allocation discipline works on both. Incremental GC (on by default since 2019.1) only amortizes the pause; it doesn't reduce the volume.
