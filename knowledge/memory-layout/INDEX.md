# Memory and data layout

Cost model, struct layout, AoS→SoA, false sharing, allocation strategy. Open only the topics that match the task.

- [Memory cost model](cost-model.md): allocation, GC generations, object headers, cache latency, LOH
- [Controlling struct layout](struct-layout.md): field ordering, StructLayout, padding, bool flags
- [AoS → SoA](aos-to-soa.md): the core data-oriented design move
- [False sharing](false-sharing.md): cache-line contention in multithreaded code, cost per write kind, statics and small objects
- [Advanced allocation strategy](advanced-allocation.md): tiered buffers, structs in collections, reuse reset trap, string dedup, small block copies, array copy, clear and fill per backend
- [Verification methods](layout-verification.md): verifying layout, cache and GC
- [Structure and data layout on hot paths](hotpath-structure.md): stackalloc, jagged arrays, power-of-two distances and strides, SoA, no throw on hot paths
- [Struct passing and copies](struct-passing-copies.md): struct vs class, by-value limits per ABI, `in`, struct returns, copies in loops and operators
- [Data-oriented pipeline](data-oriented-pipeline.md): data first, merge and cache steps, when merging pays, budgets
- [Code cache and OOP costs](oop-costs.md): code cache friendliness, scattered objects, virtual call cost per backend
- [Random access](random-access.md): batched independent lookups, `Common.Prefetch` in Burst and when it paid
