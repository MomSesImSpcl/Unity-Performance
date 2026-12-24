# Algorithms and data structures

Complexity, data-structure choice, space budgets, collection internals, anti-patterns A1–A12. Open only the topics that match the task.

- [Complexity discipline](complexity-discipline.md): complexity × frequency, hidden O(N), invariants, sorting, early-outs, amortizing
- [Data structure selection table](data-structure-selection.md): by access pattern; pre-allocation rule
- [Data structure choices measured](data-structure-costs.md): sparse sets, slot-pool holes, binary search, B-trees, membership filters, priority queues, counting-sort grids, grid against octree
- [Weighted random picks measured](weighted-random-picks.md): flat scan or Fenwick tree for changing weights, prefix array or alias table for fixed weights, bags
- [Triangulation](triangulation.md): point sets and constraint edges in Burst, the cost of mesh refinement
- [Space discipline](space-discipline.md): budget tables, padding, bit packing, flyweight, sparse data, serialization
- [Cache friendliness basics](cache-friendly-layout.md): SoA, hot/cold split, branch elimination
- [Container cost per language](container-costs.md): cheap vs expensive containers on hot paths (C#, Go, C++, Java, Lua)
- [Collection internals and selection](collection-internals.md): growth, Dictionary keys, TryGetValue, HashSet, frozen sets, ring buffers and multi-producer queues, sorting
- [Iterating collections](collection-iteration.md): struct enumerators, per-element call costs of `List<T>` and interface loops, array loops
- [Collection lookup and sort costs](collection-lookup-costs.md): struct keys, scan-or-hash crossovers, hand and span-keyed hash tables, frozen tables, sort allocation and speed in Unity 6.6
- [Content hashing per backend](content-hashing.md): `Hash128` call shape, XXH64 in managed code, `xxHash3` in Burst jobs, cryptographic hash allocations
- [Anti-patterns A1–A6](antipatterns-a1-a6.md): nested lookups, Contains scans, recomputation, repeated calls, full refresh, sorting
- [Anti-patterns A7–A12](antipatterns-a7-a12.md): repeated rebuilds, polling, predicate direction, bitsets, memoization, call-chain totals
