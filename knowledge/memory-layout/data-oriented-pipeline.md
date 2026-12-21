## Data-oriented design: data first, code as a pipeline

Source: Unity's DOTS e-book (2022 LTS edition), appendix. Cache and layout mechanics: [AoS to SoA](aos-to-soa.md), [cost model](cost-model.md).

### Design the data first
- Let the shape of the data dictate the code structure, not the reverse. Re-check the data structure before restructuring code, also when adding features later.
- Prefer simple data: flat arrays over hierarchies and graphs. Arrays are the simplest storage, and looping through them sequentially is the most efficient memory access.
- Add a link between data elements (pointer or array index) only when needed: keeping it correct costs code, and following it is a random lookup. When one is needed, an `int` index into a struct array beat a class reference past L2 on both backends (linked-list walk, one thread, fresh heap, Windows x64 Mono and IL2CPP Master players: 1.2-1.8x in random order; in allocation order 1.1x on Mono, 3.2x on IL2CPP); in L1 class nodes won only on Mono in allocation order (1.8x). Apple chases pointers faster than indices (untimed): in cache the gap may shrink. For packed indices `ushort` was fastest on both; a 24-bit index read with `Unsafe.ReadUnaligned<uint>` plus a mask cost 1.1-1.2x an `int` index on IL2CPP but 5.5-6.2x on Mono (three byte loads 1.8-1.9x).

### Code as a data pipeline
Define start state and end state, then the transformation steps between them. Each step can be written, profiled and rewritten alone. Look for these gains:
- Transform data once into an intermediate form that later steps process more cheaply.
- Data several steps produce redundantly: compute and cache it once in an earlier step.
- Steps that re-read the same records: merge them wholly or partly, by hand (Burst 2.0 runs no loop fusion, distribution, interchange or unroll-and-jam; Mono and IL2CPP do not fuse either, not probed); in Mono and IL2CPP code when the array exceeds the cache. Three steps over a 128 MB array of structs ran 1.7x (16-byte record) and 2.2x (64-byte) faster fused on IL2CPP Master and 1.1x and 1.6x on Mono (Windows x64 players; IL2CPP Release not timed); in cache (64 KB) split and fused were within 10%, and steps over disjoint SoA arrays ran 1.14-1.19x faster split in DRAM. In one Burst job fusing paid in cache too: 1.5-1.6x at 64 KB, 2.4-2.7x at 128 MB, disjoint SoA arrays within 5% (Burst 2.0.0, AVX2, Windows x64 Mono player, i7-5930K; IL2CPP Master within 4% at 64 KB). Keep a separate pass when an intermediate is reused by many outputs or the next step needs a global result first (reduction, prefix sum); split a loop-carried recurrence from independent work so the independent part can vectorize.
- Elements handled one by one: process them in bulk; this tends to give better memory access, less branching and less call overhead.
- Clear data ownership per step shows which steps can run concurrently ([jobs](../jobs-burst-dots/job-system.md)).
- A few steps usually cost most of the time: profile every step, weigh cost against gain, and fix the biggest first.

Code cache friendliness and the costs of OOP-heavy code: [code cache and OOP costs](oop-costs.md).

### Budget early
- Late optimization is costly and risky: many optimizations get harder late, effort is unpredictable, and results may fall short.
- Re-estimate needs and set a budget from the start: memory, CPU, GPU, storage and network, per feature, game-wide and per target platform. See [frame budgets](../measurement/frame-budgets.md).

Sources: https://unity.com/resources/introduction-to-dots-ebook (p6-7, p43, p45-47)
