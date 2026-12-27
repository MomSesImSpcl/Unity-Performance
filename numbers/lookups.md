# Numbers: lookups, hash tables, sorting, queues, grids, weighted picks

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Unity 6.6 Windows x64 players, i7-5930K.

## Scan or hash table

Rule: [`Dictionary` or a scan](../knowledge/coding/lookups.md#dictionary-or-a-scan).

- **Scan or hash table**: an `int` scan beat `Dictionary<int,int>` up to about 16-24 entries for hits, 12-16 at 50% misses and 8-12 at all misses on Mono, and 32-64, 12-16 and about 8 on IL2CPP Master.
- `StringComparer.Ordinal` is not faster than the default comparer (equal on Mono, 1.2x slower on IL2CPP Master).
- In Burst (`Run()`, safety checks off) `NativeHashMap<int,int>` beat an early-exit `NativeArray` scan from 4 entries: 1.5x for hits, 3.7x at 50% misses, 12-24x at 64 (6000.7.1f1, i7-5930K).

## Hand hash tables, span keys, frozen tables

Rule: [fast lookup tables](../knowledge/coding/fast-lookup-tables.md).

- **Hand hash table** for lookup-heavy hot paths: a power-of-two chained table (fmix32 hash, `ref` return) beat `Dictionary<int,int>` 1.2-1.9x on IL2CPP Master at 1k to 1M random keys and 1.2-1.5x on Mono at 1k and 64k, but was 1.1x slower on Mono at 1M keys with separate key, next and value arrays.
- **Span-keyed lookups**: 6.6 has no alternate lookup, so a `Dictionary<string,T>` needs a string per span query. A span-aware hand table (`string[]` keys, `int[]` buckets, `SequenceEqual`, `ref` return) was 2.5x (Mono) and 3.3-3.5x (IL2CPP Master) faster than a `Substring` per lookup, allocated nothing (`Substring`: 42-51 B per lookup) and cost 1.16-1.22x a lookup with a ready string; value-type id keys were faster still.
- **Frozen collections**: the shipped build targets netstandard2.0 (specialized string and integer strategies, no vector code). Lookups were 1.7-2.5x (Mono) and 1.8-4.4x (IL2CPP Master) faster than `Dictionary` for `int` keys and 1.2-2.1x for string keys on IL2CPP, but only 0.95-1.35x for string keys on Mono. A 4,096-key string table took 7.9 ms (Mono) and 3.4 ms (IL2CPP) to build, 15-27x a `Dictionary` copy.

## Sorts

Rule: [sorting](../knowledge/coding/sorting-queues.md#sorting).

- For large or frequent `int` sorts, a generic introsort over a struct comparer with `<`/`>` was 1.65-1.8x (Mono), 1.43x (IL2CPP Master) and 1.45x (IL2CPP Release) faster than `Array.Sort` at 4,096 elements; with `CompareTo` only 1.10x on IL2CPP Release.

## Ordered sets

Rule: [ordered sets](../knowledge/coding/sorting-queues.md#ordered-sets-with-frequent-inserts).

- **Ordered sets with frequent inserts**: a hand B-tree with 31-key `int` array nodes was 2.6-2.8x faster than `SortedSet<int>` and 4-5x faster than `SortedDictionary` for 50k inserts plus lookups, and 1.9-2.6x faster for lookups alone, in Mono and IL2CPP Master players.

## Priority queues

Rule: [priority queues](../knowledge/coding/sorting-queues.md#priority-queues).

- **Priority queues**: with small integer costs (grid A*) a bucket queue was 1.6-2.5x faster than a binary heap on Mono, IL2CPP and Burst. A struct array heap beat BlueRaja's `FastPriorityQueue` and `StablePriorityQueue` 2-6x on Mono and IL2CPP with incremental GC on (the 6.6 default). A 4-ary heap was 1.2-1.8x faster than a binary one for random priorities at 64k entries, but 1.2-1.5x slower on Mono and IL2CPP with monotone (Dijkstra-like) priorities. Decrease-key with a position array beat duplicate inserts 1.3-1.5x on random graphs (one or more decrease-keys per node); on grids they tie.

## Binary search

Rule: [sorted data](../knowledge/coding/lookups.md#sorted-data).

- **Binary search for exact keys**: on Mono and IL2CPP `Array.BinarySearch` and `List<T>.BinarySearch` are 2-5x slower than a hand lower-bound loop (an interface call per probe inside a try region), and a `Dictionary` beat every binary search 2-5x for exact hits at every size measured.

## Grids and trees

Rule: [spatial grids](../knowledge/coding/spatial-grids.md).

- **Moving points in a uniform grid**: with 10k and 100k roughly uniform moving points, a flat grid rebuilt each frame by counting sort beat per-cell linked lists 1.4-3.3x in managed code (Mono and IL2CPP Master players), and in Burst jobs linked lists 3.1-4.7x and `NativeParallelMultiHashMap` 3.8-6.3x.
- **Grid or tree in Burst** (6000.7.1f1 IL2CPP Master, i7-5930K, single-threaded jobs, full rebuild; Mono and CoreCLR within 6% in most rows): at 1k to 100k points a flat grid (about 2 points per cell, counting sort) beat NativeTrees 0.1.2's octree and quadtree 3.9-10x in build, 1.9-5.1x in range queries (1.6-2.7x for small boxes) and 2.8-11x in nearest queries, clustered points included. One exception: nearest queries on strongly clustered 3D points at 100k, where the octree was up to 17% faster on Mono and within noise on IL2CPP.

## Unity Collections from managed code

Rule: [what containers cost in C#](../knowledge/coding/lookups.md#what-containers-cost-in-c).

| Language | Cheap | Expensive (use with care or not at all on hot paths) |
|------|------|---------------------|
| C#, Unity Collections (Windows x64 Release players, no safety checks) | Managed indexed reads of `NativeList<int>` and `UnsafeList<int>` (2.2-3.7x faster than `List<int>` on Mono, 5.5x on IL2CPP Master); in Burst jobs `NativeList`, `UnsafeList` and `NativeArray` reads are equal | `NativeList.Add` from managed code (16-31% slower than `List.Add`); the `NativeList` wrapper in managed code, which `UnsafeList` avoids: index reads 1.29 against 0.776 ns per element on Mono (equal on IL2CPP Master), `Add` 2.86 against 0.854 ns on IL2CPP Master |

## Weighted random picks

Rule: [weighted random picks](../knowledge/coding/random-picks.md).

- **Weighted random picks with changing weights** (one update plus one pick per operation, `int` weights, random picks): scan a flat weight array up to about 64 items; above that, use a 1-based Fenwick tree of n + 1 entries with a branch-free descent in the backend's form: in Burst the shift mask `m = ~((r - v) >> 31)` (a ternary stays a branch there), on Mono and IL2CPP `m = v <= r ? -1 : 0` (compiled to `cmov`); the shift mask needs `r` and the node values non-negative and below 2^31. With that descent the tree beat the scan from 64 items on Mono and IL2CPP (MSVC) and from 32 in a Burst AVX2 job; with an `if` descent the crossover lay between 64 and 128 on all three, so scan up to about 128 there. A prefix-sum array rebuilt per update lost to the tree at every size. Not measured: X64_SSE2 and X64_SSE4 Burst targets, clang-built IL2CPP, ARM64, skewed picks.
- **Fixed weights** (table fixed after build, random picks): precompute once. A prefix-sum array with binary search and a Vose alias table were within 1.3x of each other at 5 entries; from 16 entries (Mono, Burst) or 64 (IL2CPP) the alias table won, 2.2-6x at 256. Draw the alias once (integer part = column, fraction = coin): with `System.Random` the two-draw form lost 1.2x to the prefix array at 5 entries on Mono and IL2CPP.
- **Fixed weights, hand or library** (8 to 100,000 entries, sample generation excluded, 0 B per pick): a hand alias table cost 7.6-10.9 ns per pick on IL2CPP, 12.3-25.8 on Mono and 7.7-11.1 on CoreCLR; the prefix array 6.9-110, 19-131 and 16.7-114 ns (it ties at 8 entries on IL2CPP). Library pick: [Moira](https://github.com/mackysoft/Moira) 1.0.0 (MIT) `AliasWeightedSelector`, 12.2-18.7 ns on IL2CPP. It throws on a sample of exactly 1.0, which `UnityEngine.Random.value` can return: pass `Random.value * 0.99999994f` or a `[0, 1)` generator. Check any other library's picker before per-frame use: linear scans cost 0.6-1.0 µs per pick at 1,000 entries on IL2CPP, and one allocated 32-49 B per pick.
