## §2 Data structure selection table (by access pattern, not by habit)

| Access pattern | Choose | Don't choose | Notes |
|----------|-----|------|------|
| Mostly sequential iteration, insert/remove at the tail | Array / `List<T>` / `vector` / slice (with pre-allocated capacity) | Linked list | Cache contiguity beats everything; on modern CPUs a linked list is almost always wrong |
| Lookup by key, large N (> ~16) | Hash table (with estimated capacity) | Linear scan | Estimate capacity to avoid rehashing; never build a temporary table on a hot path |
| Lookup by key, small N (≤ ~8) and hot | Sorted array + binary search, or just a linear scan | Hash table | At small N a linear scan beats hashing (no hash cost, cache-friendly); between ~8 and ~16 let the data decide ([collection internals](collection-internals.md)) |
| Key is a small-range integer or enum | Direct array indexing | Hash table | `costs[(int)ItemType.Weapon]`; the fastest hash is no hash |
| Frequent insertion/removal at both ends | Ring buffer / `Deque` | Array with head insert/remove | The standard answer for network buffers and sliding windows |
| Need sorted iteration + fast lookup | Sorted array + binary search; consider a tree only when writes greatly outnumber reads | Sorting on every read | C# `SortedDictionary` / red-black trees often lose to "batch up, then sort once" |
| Membership testing (is it in there) | Bitmap / bitset (when keys map to small integers) > HashSet | List.Contains | A bitmap compresses space 64× and supports word-at-a-time batch operations |
| Priority extraction | Binary heap | Full scan or full sort each time | Timer wheels, pathfinding open lists; a fixed-capacity array heap allocates nothing |
| Multidimensional spatial queries | Uniform grid (first choice) > quadtree / KD-tree | All-pairs O(N²) | When game objects are evenly distributed a grid is simpler and more cache-friendly; don't start with a tree |
| Frequent insertion/removal + iteration | Swap-remove array, or "tombstone marking + periodic compaction" | Removing during iteration | Also solves iterator invalidation |

**[HARD RULE] Containers with predictable capacity must be pre-allocated** (`new List<T>(cap)`, `make([]T,0,cap)`, `reserve(cap)`, Java `new ArrayList<>(cap)`, reusing a Lua table). The relocation and garbage arrays produced by doubling growth are a hidden major cost common to every language.
