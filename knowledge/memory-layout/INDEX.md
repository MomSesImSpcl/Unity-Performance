# Memory and data layout

Cost model, struct layout, AoS→SoA, false sharing, allocation strategy. Open only the topics that match the task.

- [Memory cost model](cost-model.md): allocation, GC generations, object headers, cache latency, LOH
- [Controlling struct layout](struct-layout.md): field ordering, StructLayout, padding, bool flags
- [AoS → SoA](aos-to-soa.md): the core data-oriented design move
- [False sharing](false-sharing.md): cache-line contention in multithreaded code
- [Advanced allocation strategy and verification](advanced-allocation.md): tiered buffers, structs in collections, reuse reset trap, string dedup, small block copies; verifying layout, cache and GC
- [Structure and data layout on hot paths](hotpath-structure.md): struct vs class, stackalloc, jagged arrays, SoA, no throw on hot paths
- [Data-oriented pipeline](data-oriented-pipeline.md): data first, merge and cache steps, OOP costs, budgets
