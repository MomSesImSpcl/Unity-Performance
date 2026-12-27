# Find, store and order things: Dictionary, HashSet, List, Queue, sorting, sets, registries, inventories

Read this whole page before you write the code. It applies when code looks something up, keeps many things or puts them in order: inventories, item and config tables, registries of units by id, caches, message and command queues, turn order, target priorities, pathfinding open lists, high scores, "is it in there" tests. API names: `Dictionary`, `TryGetValue`, `HashSet`, `List.Contains`, `IndexOf`, `Queue<T>`, `SortedDictionary`, `Array.Sort`, `BinarySearch`, `FrozenDictionary`, `NativeHashMap`. A lookup inside a loop: read [loops](loops.md) too. The figures are from Unity 6.6 Windows x64 players unless stated.

## Which structure, by access pattern

By access pattern, not by habit:

| Access pattern | Choose | Don't choose | Notes |
|----------|-----|------|------|
| Mostly sequential iteration, insert/remove at the tail | Array / `List<T>` / `vector` / slice (with pre-allocated capacity) | Linked list | Cache contiguity beats everything; on modern CPUs a node-allocated linked list (`LinkedList<T>`) is almost always wrong; array-backed index lists are fine |
| Lookup by key, N above the scan crossover | Hash table (with estimated capacity) | Linear scan | Estimate capacity to avoid rehashing; never build a temporary table on a hot path. The crossover depends on key type and backend ([crossovers](#dictionary-or-a-scan)); small integer handles (entity ids, pool slots) look up faster in a sparse set or slot pool ([measured](fast-lookup-tables.md#entity-ids-and-pool-slots)) |
| Lookup by key, small N and hot | A linear scan for small `int` key sets in managed code (in Burst `NativeHashMap` from 4 keys); string keys: [crossovers](#dictionary-or-a-scan) | Sorted array + binary search for exact keys | At small N a linear scan beats hashing (no hash cost, cache-friendly); let the data decide ([crossovers](#dictionary-or-a-scan)). `Array.BinarySearch` loses to a hand loop and to a `Dictionary` ([measured](#sorted-data)) |
| Key is a small-range integer or enum | Direct array indexing | Hash table | `costs[(int)ItemType.Weapon]`; the fastest hash is no hash. Default for dense non-negative contiguous values |
| Frequent insertion/removal at both ends | Hand-written ring buffer (no `Deque` in C# or Collections) | Array with head insert/remove | The standard answer for network buffers and sliding windows |
| Need sorted iteration + fast lookup | Sorted array + binary search; consider a tree only when writes greatly outnumber reads | Sorting on every read | C# `SortedDictionary` / red-black trees often lose to "batch up, then sort once"; for frequent inserts into a large ordered set, a hand B-tree ([measured](sorting-queues.md#ordered-sets-with-frequent-inserts)) |
| Membership testing (is it in there) | Bitmap / bitset (when keys map to small integers) > HashSet | `List.Contains` above the [scan crossover](#dictionary-or-a-scan) | A bitmap takes 1 bit per key (64× less than a `ulong` per key, 8× less than `bool[]`) and supports word-at-a-time batch operations; in front of an expensive lookup over a static key set, an approximate membership filter ([measured](fast-lookup-tables.md#filters-in-front-of-an-expensive-lookup)) |
| Priority extraction | Binary heap | Full scan or full sort each time | Timer wheels, pathfinding open lists; a fixed-capacity array heap allocates nothing; small integer costs: bucket queue ([measured](sorting-queues.md#priority-queues)) |
| Multidimensional spatial queries | Uniform grid (first choice) > quadtree / KD-tree | All-pairs O(N²) | In Burst a flat grid rebuilt each frame by counting sort beat an octree and a quadtree, clustered points included; a tree only for nearest queries on strongly clustered 3D points from 100k ([measured](spatial-grids.md)) |
| Frequent insertion/removal + iteration | Swap-remove array, or "tombstone marking + periodic compaction" | Removing during iteration | Also solves iterator invalidation. Holes keep indices stable; swap-remove iterates faster ([measured](fast-lookup-tables.md#entity-ids-and-pool-slots)) |

## Capacity

**[HARD RULE] Containers with predictable capacity must be pre-allocated** (`new List<T>(cap)`, `make([]T,0,cap)`, `reserve(cap)`, Java `new ArrayList<>(cap)`, reusing a Lua table). The relocation and garbage arrays produced by doubling growth are a hidden major cost common to every language.

- Growth of a `List` or `Dictionary` is a new array plus a full copy (doubling). **Whenever capacity is predictable, pass it to the constructor** — the cheapest optimization there is, one line.
- **`StringBuilder`** (a chunk list in Unity 6.6) grows by allocating a new chunk (a builder object plus an array) without copying, and the first `Clear()` of a grown builder allocates one array of the whole capacity: give it a capacity too.

## `Dictionary` or a scan

Below a crossover a linear scan is faster than a lookup in a `Dictionary` or `HashSet` (cache-friendly, no hashing). It depends on key type, backend and misses, so state the key type and backend with each threshold. With `int` keys a scan beat `Dictionary<int,int>` up to about this many entries:

| Backend | All lookups hit | Half of them miss | All miss |
| --- | --- | --- | --- |
| Mono | 16-24 | 12-16 | 8-12 |
| IL2CPP Master | 32-64 | 12-16 | 8 |

The scan was a loop over an `int[]`; at the second number of each range the `Dictionary` already won.

- For string keys on Mono the default `Dictionary` won from 2 entries against a `==` scan, and a scan with a length check plus `string.CompareOrdinal` won up to about 4 (2 at all misses, 8 for hits); on IL2CPP Master a `==` scan won up to about 8 keys for hits and about 4 with misses.
- **In Burst use a hash map from 4 entries**: `NativeHashMap<int,int>` beat an early-exit `NativeArray` scan from there on, for hits and at 50% misses (`Run()`, safety checks off; 6000.7.1f1; [numbers](../../numbers/lookups.md#scan-or-hash-table)). The table and the string figures above are for managed code only.
- **`HashSet<T>`** makes two interface calls per probe on Mono and IL2CPP whatever the key type ([membership tests in loops](loops.md#lookups-and-pairs-inside-the-loop)).
- **A key that may be absent**: `dict[key]` throws, `TryGetValue` does one lookup. `CollectionsMarshal.GetValueRefOrNullRef` does not exist in Unity 6.6 (only inaccessible internal copies); `FrozenDictionary.GetValueRefOrNullRef` compiles but serves only frozen tables.
- **Sets of small integers** (slots, tags, flags): a bitset instead of either ([when and how](loops.md#lookups-and-pairs-inside-the-loop)).

## Keys

- **Small-range integers and enums**: index an array directly, `costs[(int)ItemType.Weapon]`.
- **`int` or enum keys for hot-path dictionaries** (enum keys do not box on Mono or IL2CPP).
- **String keys** hash on every lookup: consider pre-hashing or switching to IDs. The hash is not randomized on Unity's Mono and IL2CPP; it is randomized per process in the CoreCLR player, where `new Dictionary<string,T>()` still starts on a non-randomized comparer ([CoreCLR player](coreclr-player.md)). `StringComparer.Ordinal` is not faster than the default comparer (equal on Mono, 1.2x slower on IL2CPP Master). On Mono a comparer that tests `a.Length == b.Length && string.CompareOrdinal(a, b) == 0` is faster, on IL2CPP not ([compare strings](text.md#compare-and-search-strings)).
- **Struct keys**: implement `IEquatable<T>` plus the `Equals(object)` and `GetHashCode` overrides; otherwise the default `ValueType` hash and equality box, and the argument is boxed for every hash-matching entry. On IL2CPP each compared entry still costs one virtual call, so a good hash matters more than the comparer kind. With the same hash, a custom `IEqualityComparer<T>` cost 2-15% (Mono) and 3-22% (IL2CPP Master) more per lookup than the default comparer for 2- and 3-int keys (it makes the hash and each `Equals` an interface call): construct the dictionary without one unless it replaces a weak hash. [How the default hash fails](boxing.md#structs-as-keys-default-equality), [hashes for grid coordinates](data-layout.md#grids-2d-arrays-and-sparse-data).
- **Handles to entities and pool slots** (small integers): a sparse set or slot pool instead of a dictionary: [below](#handles-double-buffers-and-reused-containers).
- **A key you have only as a `Span<char>`**: a `Dictionary<string,T>` needs a new string per query in 6.6; a hand table avoids it ([span keys](fast-lookup-tables.md#keys-that-are-spans)).

## Tables that never change

`FrozenDictionary` / `FrozenSet` for read-only hot lookup tables (since Unity 6.5 every compilation references System.Collections.Immutable 8.0, no package needed): slow to build, so build once at startup; faster to look up than `Dictionary` for `int` keys on Mono and IL2CPP and for string keys on IL2CPP, while string keys on Mono ran at 0.95-1.35x the speed of `Dictionary`, so there it can also be slower ([figures](fast-lookup-tables.md#frozen-collections)).

## Queues and ring buffers

- **`Queue<T>`** already is an array ring buffer. For thousands of items per frame a hand ring buffer with a power-of-two mask was about 2x faster per `Enqueue`/`Dequeue` pair on Mono, which calls a non-inlined `MoveNext` helper on each of them, and 1.1-1.9x on IL2CPP Release (Windows x64 player runtimes run outside a player, i7-5930K).
- **Both ends**: there is no `Deque` in C# or Collections, so write a ring buffer by hand; never insert or remove at the head of a list.
- **Several producers**: `ConcurrentQueue<T>` plus signalling or `BlockingCollection<T>` (`System.Threading.Channels` is missing in Unity 6.6), in jobs `NativeQueue<T>.ParallelWriter`.
- **Clear slots that hold references** when they leave use, or they keep their objects alive: [slots that hold references](collection-pools.md#slots-that-hold-references).
- **Priorities**: a binary heap in an array of structs with fixed capacity allocates nothing. Small integer costs (grid A*): a bucket queue ([priority queues](sorting-queues.md#priority-queues)).

## Sorting

- **`Array.Sort` and `List<T>.Sort`** sort in place. Pass a cached `Comparison<T>`, which allocates nothing: the parameterless and `IComparer<T>` overloads allocate a delegate per call (127 B on Mono, 145 B on IL2CPP) and invoke it per comparison ([code](delegates.md)). `Span<T>.Sort` does not compile in Unity 6.6; Collections' native sort is a scalar introsort.
- Enum elements sorted or binary-searched with the default comparer box both operands per comparison (`Comparer<TEnum>.Default` is `ObjectComparer<T>`: 1,664 against 70 ns per element for 4,096 enums, Mono x64): sort with a cached `Comparison<T>` over the underlying integer, and give a binary search a struct or cached comparer over it.
- **Not `OrderBy`**: it allocates a whole LINQ pipeline.
- **Only the best K**: use a heap for top-K rather than a full sort. When a sort per frame is justified, and incremental sorting: [sorting and picking the best](loops.md#sorting-and-picking-the-best).
- **Large or frequent `int` sorts**: a generic introsort over a struct comparer is faster than `Array.Sort`: [sorting in detail](sorting-queues.md#sorting).

## Sorted data

- **Exact keys**: not `Array.BinarySearch` or `List<T>.BinarySearch`. On Mono and IL2CPP they are 2-5x slower than a hand lower-bound loop, and for exact hits a `Dictionary` beat every binary search at every size measured. Where a sorted array stays (memory, range queries), use a hand loop or the span `BinarySearch` with a struct comparer.
- **Sorted iteration plus lookups**: batch the changes up, then sort once; `SortedDictionary` often loses to that. For frequent inserts into a large ordered set: [a hand B-tree](sorting-queues.md#ordered-sets-with-frequent-inserts).

## Handles, double buffers and reused containers

- **SoA struct arrays + generation IDs**: replace object references to entities with `(index, generation)` — this avoids lifetime entanglement (a dangling reference becomes an invalid ID) and keeps data contiguous so it can go into Job/Burst (the same source as the L2 layout gains in the [optimization ladder](optimization-ladder.md)).
- **Sparse set or slot pool for such handles**: both answered random lookups at least 2x as fast as `Dictionary<int,T>` on Mono and IL2CPP. A sparse set costs 4 B per possible id. Free slots cost iteration: a packed (swap-removed) array iterates faster ([which one](fast-lookup-tables.md#entity-ids-and-pool-slots)).
- **Double buffer**: read last frame's results while writing this frame's, then swap references — zero copy, zero allocation. This eliminates the temporary collections spawned by "modifying while iterating."
- **NativeArray/NativeList reuse**: data at the Job boundary is allocated once as Persistent and reused after Clear; TempJob is strictly disposed within 4 frames. Allocators and their limits: [native containers](jobs-containers.md).

## What containers cost in C#

- **Cheap**: arrays, pre-allocated `List<T>`, `Span<T>`, struct enumerators.
- **Expensive on hot paths**: LINQ chains, `foreach` over an interface-typed collection (enumerator boxing), building a temporary `Dictionary`, string concatenation. Per element in hot loops: `List<T>` access on Mono and IL2CPP Release (a `get_Item` or `MoveNext` call with its own range check plus the array's; IL2CPP Master inlines it and keeps the checks: [arrays, lists and spans](loops.md#arrays-lists-and-spans)) and `Span<T>` indexing on Mono ([spans](managed-loops.md#spans)).
- **Unity Collections from managed code** (Release players, no safety checks): indexed reads of `NativeList<int>` and `UnsafeList<int>` were at least 2.2x faster than `List<int>` on Mono and 5.5x on IL2CPP Master, but `NativeList.Add` was 16-31% slower than `List.Add`. The `NativeList` wrapper costs extra there, which `UnsafeList` avoids: for index reads on Mono, for `Add` on IL2CPP Master ([numbers](../../numbers/lookups.md#unity-collections-from-managed-code)). In Burst jobs `NativeList`, `UnsafeList` and `NativeArray` reads are equal.

## Open only if

- a lookup is among your hottest code, keys are spans, or the table never changes: [fast lookup tables](fast-lookup-tables.md)
- you sort large arrays, or write a priority queue or an ordered set: [sorting and priority queues](sorting-queues.md)
- objects look for neighbours or the nearest target among many: [spatial grids](spatial-grids.md)
- you pick by weight or chance (loot, spawns, cards): [weighted random picks](random-picks.md)
- the code is Go, C++, Java or Lua: [container costs in other languages](../other-languages/container-costs.md)
