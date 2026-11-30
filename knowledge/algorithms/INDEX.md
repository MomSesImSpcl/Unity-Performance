# Algorithms and data structures

Complexity, data-structure choice, space budgets, collection internals, anti-patterns A1–A12. Open only the topics that match the task.

- [Complexity discipline](complexity-discipline.md): complexity × frequency, hidden O(N), invariants, sorting, early-outs, amortizing
- [Data structure selection table](data-structure-selection.md): by access pattern; pre-allocation rule
- [Space discipline](space-discipline.md): budget tables, padding, bit packing, flyweight, sparse data, serialization
- [Cache friendliness basics](cache-friendly-layout.md): SoA, hot/cold split, branch elimination
- [Container cost per language](container-costs.md): cheap vs expensive containers on hot paths (C#, Go, C++, Java, Lua)
- [Collection internals and selection](collection-internals.md): growth, Dictionary keys, TryGetValue, HashSet, struct enumerators, frozen sets, ring buffers, sorting
- [Anti-patterns A1–A6](antipatterns-a1-a6.md): nested lookups, Contains scans, recomputation, repeated calls, full refresh, sorting
- [Anti-patterns A7–A12](antipatterns-a7-a12.md): repeated rebuilds, polling, predicate direction, bitsets, memoization, call-chain totals
