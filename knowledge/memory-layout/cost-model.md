# Extreme optimization at the memory layer: GC internals, struct layout, cache friendliness

On modern CPUs a main-memory miss costs far more cycles than an L1 hit (the latencies differ by core), so in memory-bound code **time spent waiting on memory exceeds time spent on arithmetic**. Extreme optimization of memory-bound code is essentially "laying the data out the way the CPU likes it."

## 1. Cost model (establish the right intuition first)

| Operation | Order of magnitude | Implication |
|------|------|------|
| Allocating a small object | No inline pointer bump: on Mono and IL2CPP every `new` calls into bdwgc 7.7.0, which pops a size-class free list (16-byte granules on 64-bit) under one global allocation lock, with no thread-local allocation (the inline bump is CoreCLR's); Unity's cost per allocation is not measured | Uneven cost (a refill can sweep a block and, in incremental mode, do marking work) and threads allocating at once serialize; **then come the collection and heap fragmentation** |
| Partial collection (Incremental GC on: 19 of 20 automatic cycles) | Follows the roots and the pages written since the last cycle | No Gen0 or promotion: garbage that dies young goes at the next cycle; an object that dies after surviving one waits for the next full collection, 1-20 cycles later |
| Full collection (every 20th automatic cycle; every cycle with Incremental GC off or on Web; `GC.Collect`) | Follows the whole live, pointer-holding heap, marked on one core; stacks are scanned conservatively, and objects without references and arrays of unmanaged elements are allocated pointer-free and not scanned | No Gen2 and no mid-life effect; stop-the-world except automatic cycles with Incremental GC on, which are time-sliced |
| Reference type object header | 16 B minimum on 64-bit (header + method table pointer); 32-bit targets use 8-byte granules and other header sizes (not worked out) | `class Point{float x,y;}` takes 32 B on 64-bit Mono and IL2CPP (fields round up to 16-byte granules; IL2CPP's one-byte pad makes even a bare `object` 32 B and adds a granule to every header-plus-payload size that is an exact multiple of 16: Mono / IL2CPP Master, Windows x64 players, `byte[0]` 32 / 48 B, `byte[16]` 48 / 64 B, a class with two `long`s 32 / 48 B, a 4-char string 32 / 48 B), and an array of them costs a dereference per element |
| L1 / L2 / L3 / main memory access | Each level slower than the one before; latencies differ by core (Apple, other ARM and desktop cores) | Sequential access (prefetcher-friendly) beats random jumping, by an amount that depends on data size and access pattern |

Heap regions (.NET LOH and POH, Unity's Boehm heap): [heap regions](heap-regions.md).
