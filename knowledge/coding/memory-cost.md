# What memory costs: object sizes, `new`, native allocations, garbage collection cycles

For estimating the memory of many objects and choosing between managed and native allocation. Budgets for pools and caches: [data layout](data-layout.md#pools-caches-and-other-memory-that-stays). Heap regions (.NET LOH and POH, Unity's Boehm heap): [heap regions](../memory-layout/heap-regions.md).

## Size of a managed object

- **Header**: 16 B minimum on 64-bit (header + method table pointer); 32-bit targets use 8-byte granules and other header sizes (not worked out).
- **Rounding**: header and fields together round up to 16-byte granules on 64-bit, so `class Point{float x,y;}` takes 32 B on 64-bit Mono and IL2CPP.
- **IL2CPP** adds a one-byte pad: it makes even a bare `object` 32 B and adds a granule to every header-plus-payload size that is an exact multiple of 16.

  | Object | Mono | IL2CPP Master |
  | --- | --- | --- |
  | `byte[0]` | 32 B | 48 B |
  | `byte[16]` | 48 B | 64 B |
  | a class with two `long`s | 32 B | 48 B |
  | a 4-char string | 32 B | 48 B |

  (Windows x64 players.)
- An array of class instances costs a dereference per element on top: [struct or class](data-layout.md#struct-or-class).

## Allocating a small object

- **No inline pointer bump** (that is CoreCLR's): on Mono and IL2CPP every `new` calls into bdwgc 7.7.0, which pops a size-class free list (16-byte granules on 64-bit) under one global allocation lock, with no thread-local allocation. Unity's cost per allocation is not measured.
- The cost is uneven (a refill can sweep a block and, in incremental mode, do marking work), and threads allocating at once serialize; then come the collection and heap fragmentation.
- **Reference stores**: with Incremental GC on (the default) every reference stored into the heap runs a write barrier, about 13 ns on Mono and 9 ns on IL2CPP ([GC strategy](../gc-allocation/gc-strategy.md)).

## Garbage collection cycles

- **Partial collection** (Incremental GC on: 19 of 20 automatic cycles): follows the roots and the pages written since the last cycle. No Gen0 or promotion: garbage that dies young goes at the next cycle; an object that dies after surviving one waits for the next full collection, 1-20 cycles later.
- **Full collection** (every 20th automatic cycle; every cycle with Incremental GC off or on Web; `GC.Collect`): follows the whole live, pointer-holding heap, marked on one core. Stacks are scanned conservatively; objects without references and arrays of unmanaged elements are allocated pointer-free and not scanned. No Gen2 and no mid-life effect; stop-the-world except automatic cycles with Incremental GC on, which are time-sliced.

## Native allocations from C#

- **Cost per allocation** (choose the allocator by lifetime, not by these figures: [allocators](jobs-containers.md#allocators)): 256 B `UnsafeUtility.Malloc` in Windows x64 Mono and IL2CPP players (no Burst): `Temp` 15-31 ns with no extra cost past 4 MB on the main thread or 256 KB in a job (which may have run on the main thread), `Persistent` 23-40 ns, `TempJob` about 140 ns; where C# `Temp` overflows is open.
- **Across threads**: Unity 6.6 players embed mimalloc 3.3 (a Memory Settings toggle; which C# allocators reach it was not traced): one heap per thread, and a free from another thread is one atomic push. Allocating on one thread and freeing on another is lock-free, but the freed memory is reused only when the owning thread allocates again in that size class.
- **Settings**: block sizes stand in Project Settings > Memory Settings or `-memorysetup-*`, tuned from the `-log-memory-performance-stats` exit report. Per Unity's docs the async-load job allocator can keep up to 512 MB.
