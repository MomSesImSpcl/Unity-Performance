# Sorting, ordered sets and priority queues in detail

For large or frequent sorts, sorted containers with many inserts, and priority extraction (pathfinding open lists, timers, turn order). The rules for most code: [find, store and order things](lookups.md#sorting). Figures from Unity 6.6 Windows x64 players.

## Sorting

- **Large or frequent `int` sorts**: a generic introsort over a struct comparer with `<`/`>` was at least 1.4x faster than `Array.Sort` at 4,096 elements on Mono and IL2CPP; with `CompareTo` in the comparer only 1.10x on IL2CPP Release ([numbers](../../numbers/lookups.md#sorts)).
- **`Comparison<T>` or comparer, and enums** (the default comparer boxes them): [sorting](lookups.md#sorting).
- **Many keys on the GPU**: [GPU sorting](../shaders/gpu-sorting.md).

## Ordered sets with frequent inserts

A hand B-tree with 31-key `int` array nodes was at least 2.6x faster than `SortedSet<int>` and `SortedDictionary` for 50k inserts plus lookups, and at least 1.9x faster for lookups alone, in Mono and IL2CPP Master players ([numbers](../../numbers/lookups.md#ordered-sets)). For few inserts: a sorted array, sorted once after a batch of changes.

## Priority queues

- **Default**: a binary heap in an array of structs with fixed capacity. A struct array heap beat BlueRaja's `FastPriorityQueue` and `StablePriorityQueue` at least 2x on Mono and IL2CPP with incremental GC on (the 6.6 default).
- **Small integer costs** (grid A*): a bucket queue, at least 1.6x faster than a binary heap on Mono, IL2CPP and Burst.
- A 4-ary heap was 1.2-1.8x faster than a binary one for random priorities at 64k entries, but 1.2-1.5x slower on Mono and IL2CPP with monotone (Dijkstra-like) priorities.
- **Priorities that change**: Decrease-key with a position array beat duplicate inserts 1.3-1.5x on random graphs (one or more decrease-keys per node); on grids they tie.
