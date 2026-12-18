# Extreme optimization at the memory layer: GC internals, struct layout, cache friendliness

On modern CPUs, **time spent waiting on memory vastly exceeds time spent on arithmetic**: an L1 hit is ~4 cycles, a main-memory miss ~200+. Extreme optimization of memory-bound code is essentially "laying the data out the way the CPU likes it."

## 1. Cost model (establish the right intuition first)

| Operation | Order of magnitude | Implication |
|------|------|------|
| Allocating a small object (GC fast path) | ~10 ns, a pointer bump | Allocation itself isn't expensive; **the cost is the collection afterwards and heap fragmentation** |
| Partial collection (Incremental GC on: 19 of 20 automatic cycles) | Follows the roots and the pages written since the last cycle | No Gen0 or promotion: garbage that dies young goes at the next cycle; an object that dies after surviving one waits for the next full collection, 1-20 cycles later |
| Full collection (every 20th automatic cycle; every cycle with Incremental GC off or on Web; `GC.Collect`) | Follows the whole live, pointer-holding heap, marked on one core | No Gen2 and no mid-life effect; stop-the-world except automatic cycles with Incremental GC on, which are time-sliced |
| Reference type object header | 16 B minimum on 64-bit (header + method table pointer) | `class Point{float x,y;}` takes 32 B on 64-bit Mono and IL2CPP (fields round up to 16-byte granules; IL2CPP's one-byte pad makes even a bare `object` 32 B and adds a granule to every header-plus-payload size that is an exact multiple of 16: Mono / IL2CPP Master, Windows x64 players, `byte[0]` 32 / 48 B, `byte[16]` 48 / 64 B, a class with two `long`s 32 / 48 B, a 4-char string 32 / 48 B), and an array of them costs a dereference per element |
| L1 / L2 / main memory access | 4 / 12 / 200+ cycles | Sequential access (prefetcher-friendly) is an order of magnitude faster than random jumping |

Heap regions specific to .NET (applicable to servers and toolchains):

- **LOH (Large Object Heap)**: arrays ≥85 KB go straight to the LOH, which isn't compacted and is only collected in Gen2 → repeatedly `new`ing large arrays inevitably fragments it. Fix: rent from ArrayPool, or allocate once and reuse.
- **POH (Pinned Object Heap, .NET 5+)**: for buffers that need long-term pinning use `GC.AllocateArray<T>(pinned: true)`, so you don't pin ordinary heap objects and block compaction.
- **Unity (Boehm GC)**: no generations or promotion, no compaction, and the heap's address range never shrinks; resident memory comes back only on IL2CPP (not Web) and on Mono for Android, Linux and macOS, from heap blocks free for 6 collections → controlling the **peak** matters even more. The generational intuition ("short-lived objects are cheap") holds only in part: with Incremental GC on (not on Web) most automatic cycles are partial and reclaim young garbage cheaply, but an object that dies after surviving a cycle waits for the next full one; with it off every cycle marks the whole heap. The zero-allocation discipline works on both. Incremental GC (on by default since 2019.1) only amortizes the pause; it doesn't reduce the volume.
