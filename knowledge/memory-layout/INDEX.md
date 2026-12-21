# Memory and data layout

Cost model, struct layout, AoS→SoA, false sharing, allocation strategy. Open only the topics that match the task.

- [Memory cost model](cost-model.md): allocation, GC generations, object headers, cache latency
- [Heap regions](heap-regions.md): .NET LOH and POH against Unity's Boehm heap, large objects, pinning, memory returned to the OS
- [Controlling struct layout](struct-layout.md): field ordering, StructLayout, padding, bool flags
- [AoS → SoA](aos-to-soa.md): the core data-oriented design move, hybrid AoSoA blocks
- [When SoA pays](soa-when-it-pays.md): per access pattern and backend, hot/cold splits
- [False sharing](false-sharing.md): cache-line contention in multithreaded code, cost per write kind, when padding pays
- [False sharing of statics and small objects](false-sharing-statics.md): heap spacing, static blocks, padded holder classes
- [Advanced allocation strategy](advanced-allocation.md): tiered buffers and stack bounds, structs in collections, reuse reset trap, string dedup
- [Block copies, clears and fills](copy-clear-fill.md): small block copies, array copy, clear and fill APIs per backend
- [Verification methods](layout-verification.md): verifying layout, cache and GC
- [Structure and data layout on hot paths](hotpath-structure.md): stackalloc, jagged arrays, power-of-two distances and strides, SoA, no throw on hot paths
- [Struct passing and copies](struct-passing-copies.md): struct vs class, by-value limits per ABI, `in`, copies in loops and operators
- [Struct returns](struct-returns.md): hidden return buffers, store forwarding per CPU, Burst's 16 B limit
- [Data-oriented pipeline](data-oriented-pipeline.md): data first, merge and cache steps, when merging pays, budgets
- [Code cache and OOP costs](oop-costs.md): code cache friendliness, scattered objects, virtual call cost per backend
- [Random access](random-access.md): batched independent lookups, `Common.Prefetch` in Burst and when it paid
