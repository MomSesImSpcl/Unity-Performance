## Data-oriented design: data first, code as a pipeline

Source: Unity's DOTS e-book (2022 LTS edition), appendix. Cache and layout mechanics: [AoS to SoA](aos-to-soa.md), [cost model](cost-model.md).

### Design the data first
- Let the shape of the data dictate the code structure, not the reverse. Re-check the data structure before restructuring code, also when adding features later.
- Prefer simple data: flat arrays over hierarchies and graphs. Arrays are the simplest storage, and looping through them sequentially is the most efficient memory access.
- Add a link between data elements (pointer or array index) only when needed: keeping it correct costs code, and following it is a random lookup. When one is needed, an `int` index into a struct array beat a class reference past L2 on both backends (linked-list walk, one thread, fresh heap, Windows x64 Mono and IL2CPP Master players: 1.2-1.8x in random order; in allocation order 1.1x on Mono, 3.2x on IL2CPP); in L1 class nodes won only on Mono in allocation order (1.8x). For packed indices `ushort` was fastest on both; a 24-bit index read with `Unsafe.ReadUnaligned<uint>` plus a mask cost 1.1-1.2x an `int` index on IL2CPP but 5.5-6.2x on Mono (three byte loads 1.8-1.9x).

### Code as a data pipeline
Define start state and end state, then the transformation steps between them. Each step can be written, profiled and rewritten alone. Look for these gains:
- Transform data once into an intermediate form that later steps process more cheaply.
- Data several steps produce redundantly: compute and cache it once in an earlier step.
- Steps that read the same data: merge them wholly or partly, to cut repeated access.
- Elements handled one by one: process them in bulk; this tends to give better memory access, less branching and less call overhead.
- Clear data ownership per step shows which steps can run concurrently ([jobs](../jobs-burst-dots/job-system.md)).
- A few steps usually cost most of the time: profile every step, weigh cost against gain, and fix the biggest first.

### Code cache friendliness
- Code must be loaded from memory when not cached. Calling a function from few places, ideally in one loop per frame, means it is loaded at most about once per frame instead of at scattered call sites.
- Unity's default structure works against this: each MonoBehaviour event function is invoked separately, not grouped by type (1000 `Monster` objects are updated one at a time).

### Costs the e-book ties to OOP-heavy code
Costs appear when these patterns sit on a hot path; they are not universal.
- Data scattered over many small objects (poor cache use); a GameObject and its components are allocated separately.
- Layers of delegation and long call chains of tiny methods.
- Virtual calls: dispatch overhead, and normally no inlining (some JITs may inline at runtime).
- Complex lifetimes push code toward many small allocations and GC.
- Processing object by object because the code lives in the object.

### Budget early
- Late optimization is costly and risky: many optimizations get harder late, effort is unpredictable, and results may fall short.
- Re-estimate needs and set a budget from the start: memory, CPU, GPU, storage and network, per feature, game-wide and per target platform. See [frame budgets](../measurement/frame-budgets.md).

Sources: https://unity.com/resources/introduction-to-dots-ebook (p6-7, p43, p45-47)
