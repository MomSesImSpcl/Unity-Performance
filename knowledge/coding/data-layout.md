# Structs, arrays and the data a loop runs over: struct or class, AoS or SoA, copies, grids

Read this whole page before you write the code. It applies when you define a struct, a `[Flags]` enum, an array or list of structs, a grid, tile map or table, the data of many units, projectiles, particles, buffs or agents, or a pool, cache or buffer; when a struct is the key of a dictionary; and when you pass, copy or return structs (`readonly struct`, `in`, `ref`, `foreach`, `Span<T>`, `stackalloc`, `[StructLayout]`). It also covers what data-oriented design asks for: few cache misses, little padding, data split by use.

The test: **performance comes from "sequential access over contiguous memory," not from "a cleverer single-point algorithm."** It matters for per-frame passes over many items; the item count is a heuristic, not a threshold: what decides is whether the working set leaves the cache or a pass repeats, and how much of each fetched line the loop uses. A main-memory miss costs far more cycles than an L1 hit, so in memory-bound code time spent waiting on memory exceeds time spent on arithmetic. Sequential access (prefetcher-friendly) beats random jumping, by an amount that depends on data size and access pattern. The right algorithm and container and no allocation inside the loop come first: [less work](loops.md#do-less-work-first), [which data structure](lookups.md#which-structure-by-access-pattern). Unless a line says otherwise, the figures are from Windows x64 players.

## Plan the data before the code

- Let the shape of the data dictate the code structure, not the reverse. Re-check the data structure before restructuring code, also when adding features later.
- Prefer simple data: flat arrays over hierarchies and graphs. Arrays are the simplest storage, and looping through them sequentially is the most efficient memory access.
- **Links between elements**: Add a link between data elements (pointer or array index) only when needed: keeping it correct costs code, and following it is a random lookup. When one is needed, use an `int` index into a struct array, not a class reference: past L2 the index was 1.1-3.2x faster on Mono and IL2CPP; in L1 class nodes won only on Mono in allocation order ([smaller index types, Apple](memory-access.md#links-between-elements-index-or-reference)).
- Re-estimate needs and set a budget from the start: memory, CPU, GPU, storage and network, per feature, game-wide and per target platform. See [frame budgets](../measurement/frame-budgets.md). Many optimizations get harder late, effort is unpredictable, and results may fall short.

## Struct or class

- **Struct** for small, short-lived data processed in groups (no GC + cache friendly). In Unity a `T[]` of structs stores values inline, a `T[]` of classes references separate heap objects. That jump to each object alone made a sum at least 1.15x slower at 100 elements, 2.5x at 4 million and 18x after the references were shuffled (Windows x64 Mono and IL2CPP Master players; [numbers](../../numbers/data-layout.md#objects-references-and-virtual-calls)).
- **Many entities updated in bulk**: one struct array per type and one loop per type, with direct calls ([hot paths: concrete types](systems.md#hot-paths-concrete-types-instead-of-abstractions)). In the same players, with small components ([numbers](../../numbers/data-layout.md#objects-references-and-virtual-calls)):
  - Entity objects that hold references to component objects, with a virtual `Update`, were about 2x slower already at 1,000 entities in cache. At a million they were at least 2.7x slower in allocation order, and at least 38x once the entity order no longer matched the heap.
  - One base-class array with virtual calls was at least 1.6x slower in allocation order, also at 1,000 elements in cache, and at least 3x with mixed type order.
- **Entities package**: it stores many entities this way for you, with one array per component type in each chunk: [ECS / DOTS](ecs.md#when-entities-is-the-better-choice-and-when-not).
- **What makes object-heavy code slow on a hot path** (these costs are not universal): data scattered over many small objects (poor cache use; a GameObject and its components are allocated separately), layers of delegation and long call chains of tiny methods, virtual calls, complex lifetimes that push code toward many small allocations and GC, and processing object by object because the code lives in the object.
- **Many MonoBehaviours of one type**: Unity invokes each event function separately, not grouped by type (1000 `Monster` objects are updated one at a time). Update them from one [manager loop](timers-events.md#many-objects-that-update-every-frame).
- **Structs behind an interface**: hot calls on struct implementations use a generic constraint (`where T : IEffect`), not an interface-typed parameter, which boxes the struct on every call (32 B and more than 80 ns). Each value-type instantiation of the constrained generic gets its own code, so the call is direct and inlinable. On IL2CPP this holds only for value types (reference types share code with run-time lookups), under Code Generation = OptimizeSpeed (the default) and up to a generic depth of 6: [code and limits](method-calls.md#virtual-and-interface-calls).
- **Classes**: Mark classes `sealed` when not designed for inheritance, as a design marker: in Unity 6.6 it does not make override calls direct on Mono or IL2CPP (for a direct call in an inner loop call a non-virtual method, or a struct through a generic constraint). It makes IL2CPP type tests and reference stores into arrays of the class cheaper ([what `sealed` does](method-calls.md#virtual-and-interface-calls)).

## Define the struct

```csharp
// ✗ Unordered fields: wasted padding (structs are Sequential by default and neither Mono nor IL2CPP reorders them)
struct Bad  { byte a; double b; byte c; int d; }   // 24 B (7 B after a, 3 B after c)
// ✓ Ordered by size, descending
struct Good { double b; int d; byte a; byte c; }   // 16 B — 33% less memory; saves bandwidth only when a loop streams
                                                   //   whole elements and is bandwidth-bound
```

- **[DEFAULT] Order fields by size to compress padding** (C#/C++ structs): under 8-byte alignment put doubles and references first and cluster bools/bytes at the end. For structs declaration order is the layout on Mono and IL2CPP, so this works as written; for classes Mono already moves reference fields first while IL2CPP keeps declaration order, so order the value fields by alignment yourself, and a class's heap size rounds to 16-byte granules on 64-bit, so saving 8 B may not shrink the allocation. Write the `sizeof` of hot structs into a comment and re-check it when fields change. For structs held in arrays (tens of thousands+), this alone can save an entire cache line.
- **[DEFAULT] Pack enums and flags into bits**: a group of bools becomes a `[Flags]` enum / bitfield / bitset, tested with `(f & F) != 0`, not `Enum.HasFlag` (it boxes on Mono unless the flag is a constant; IL2CPP removes the boxing); byte and short fields promote to `int` in arithmetic, so the gain is storage only; state fields use the smallest sufficient type (short/byte) — but **don't micro-optimize a single local**. Space discipline applies to "structs copied N times" and "resident collections," not to stack temporaries.
- `readonly struct` is the default form [DEFAULT]: a non-readonly member called through `in` copies the struct first (always on Mono and IL2CPP, in Burst when the member is not inlined). Never use mutable structs as dictionary values or return them from properties.
- **Used as a key** of a `Dictionary` or `HashSet`: it needs `IEquatable<T>`, both overrides and a good hash ([sparse data](#grids-2d-arrays-and-sparse-data)).
- **Bytes fixed by a file, a packet, native code or `Interlocked`** (`Pack`, `LayoutKind.Explicit`, unions): read [struct layout](struct-layout.md) first. Mono and IL2CPP accept two mistakes without a message: a reference field that overlaps a value field, which leaves the GC a forged reference, and misaligned fields used with `Interlocked`, which lose their atomicity and fault on ARM64.

## Pass, read and change structs without copies

- **Parameters: `in` from the size below, in calls that are not inlined.** Struct passing depends on ABI and backend and matters only for calls that are not inlined.
  - Mono and IL2CPP follow the platform ABI: Windows x64 copies every struct that is not 1, 2, 4 or 8 B, so `in` saves a copy from 12 B (`Vector3`, `float3`, `Quaternion`); System V x64 and ARM64 copy above 16 B, and ARM64 keeps a four-float HFA (`Vector4`, `float4`) in registers. In Windows x64 players on Mono `in` pays from 16 B, with `float` fields already from 8 B (at least 2.4x faster per call); on IL2CPP Master and Release by value and `in` cost the same up to 32 B, and `in` pays only at 64 B with all fields read; ARM64 not timed ([numbers](../../numbers/struct-copies.md#parameters), [larger structs](../../numbers/garbage.md#structs-by-in)).
  - Burst passes up to 16 B by value for free on x64; on ARM64 structs over 12 B and every `float3`/`float4`/`int4` go through memory, on ARMv7 everything over 8 B.
  - Use `in` with a `readonly struct` (which eliminates defensive copies).
- **Elements of arrays and lists**: Avoid copying large mutable structs around: `foreach` over an array and the `List<T>` indexer and `foreach` hand out element copies, so in hot loops read and update through `ref var e = ref arr[i]` or `foreach (ref readonly var e in span)`. `CollectionsMarshal.AsSpan` is missing in Unity 6.6, so keep large structs in your own array plus count. With 32-byte structs, reads through copies took at least 1.6x as long as a `ref` loop on Mono; on IL2CPP they were not slower (array `foreach`). Updates through copies took 4.2x as long on Mono and 1.45x on IL2CPP, through a `List<T>` on IL2CPP 2.4x in Master and 13x in Release ([more](struct-copies.md#elements-of-arrays-and-lists)).
- **Operator copies**: for large structs updated in loops, accumulate in place with a mutating instance method (`a.Add(in b)`) instead of `a = a + b`, which takes both operands by value and copies a new struct back. In a loop that sums structs the operator took at least 3.6x as long on Mono from 32 B on (the smallest size tested); on IL2CPP Master it cost nothing at 32 B and at least 1.6x at 64 and 128 B. The accumulating struct is then not a `readonly struct` ([more](struct-copies.md#operators-on-large-structs)).
- **Return values**: on IL2CPP on Windows x64 a method that is not inlined returns a struct over 8 B, `float3` and `float4` included, through a hidden buffer that the caller waits for (read in the machine code, not timed). Burst does so only above 16 B (a 24 B return cost 3.7x a `ref` destination), so return at most 16 B there. In hot loops pass the destination by `ref` or `out` (the callee writes it in place) or let the method inline; only calls that do not inline are affected (large methods, virtual, interface and delegate calls, and in IL2CPP Release calls into another generated .cpp file). The cost on Apple ARM64 is not measured, so `ref` or `out` stays the portable default ([more](struct-copies.md#returning-structs)).
- **One slot of a large struct array**: return it by `ref` ([`ref` returns](function-pointers.md#large-structs-without-copies-ref-returns-and-in)).

## Array of structs or one array per field (AoS, SoA)

When it applies: **bulk, homogeneous, column-processed** data (units, particles, orders, market quotes). Don't SoA scattered business objects — the readability cost isn't worth it.

- **Hot/cold separation**: split the fields read every frame (pos/vel/flags) from the occasionally read ones (name, description, callbacks) into two structs linked by index. The smaller the hot struct, the more elements fit in a cache line. The split pays mostly once the walked array leaves L2: at least 1.5x on IL2CPP and in Burst, at most 1.33x on Mono, and 1.0-1.25x inside L2 (an update of all hot fields, a 64-byte record against its 24-byte hot half; [numbers](../../numbers/data-layout.md#hot-and-cold-fields)).
- **Burst loops: one array per field (SoA)**, x, y and z apart, each array a field of the job. On one thread a pass over all fields ran at least 1.4x faster than over an array of structs with `float3`; with 6 parallel jobs over DRAM-sized data SoA and a struct with only the hot fields came within 6% of each other, while splitting off the cold fields still gave 2.6x. A pass over 1 or 2 of 6 fields ran, on one thread, at least 3x faster than over a struct with only the hot fields and at least 8x faster than over a 64-byte record. Arrays in a struct passed by `ref` to a static `[BurstCompile]` method get an overlap check for every array pair and vectorize only from 20-32 elements ([more](aos-soa.md#soa-arrays-in-burst-job-fields)). What else the loop needs: [SIMD conditions](burst-jobs.md#simd-loops-that-burst-can-vectorize).
- **Managed loops (Mono, IL2CPP): an array of a lean struct** that holds only the hot fields. A pass over all its fields ran 1.2-1.9x slower as SoA. SoA paid only for passes over 1 or 2 of 6 fields, and only on IL2CPP (at most 2.3x: [table](aos-soa.md#per-backend-and-fields-used)); on Mono it was never faster than the lean struct. A big record is a different case: if a per-frame pass only touches position, put positions in their own array — don't drag a 128-byte entity struct through the cache.
- **Which fields to split**: SoA is a per-access-pattern choice: split fields processed apart or searched (keep search keys such as times or ids in their own array); keep fields always used together (x, y, z) in one struct unless the loop vectorizes across elements, since splitting them costs three cache lines per element; data with frequent insertion and deletion fits plain SoA poorly. On Mono, splitting a lean struct further gained nothing even for a pass over one field.
- **Whole elements read in random order**: an array of structs; when the same data also needs SIMD, [blocks of 4 (AoSoA)](aos-soa.md#blocks-aosoa).
- **Dead or inactive elements**: keep the live ones packed, or keep separate lists for alive and dead, when a sizable share is dead or the array is DRAM-sized. Against an alive flag tested per element, in Mono and IL2CPP loops with dead slots at random places: no clear gain at 10% dead in cache, at least 1.15x at 10% dead over 128 MB, 1.8x at 50% and 3.4x at 90%, before the cost of the swaps that keep the array packed, which was not measured ([numbers](../../numbers/data-layout.md#dead-elements)). [Branchless code](branches.md#branchless-code) instead pays only for unpredictable branches.

### Example: lean struct for managed loops, SoA for a Burst job

```csharp
// ✗ One object per unit with everything in it: an object header and a pointer hop per element, and every pass loads all fields
class Unit { public Vector3 pos; public float hp; public int state; public string name; }

// ✓ Managed loops: hot fields in a lean struct, cold fields in a second array, linked by the same index
struct UnitHot  { public Vector3 pos; public Vector3 vel; }
struct UnitCold { public float hp; public int state; public string name; }   // holds a reference: the GC marks through the whole _cold array
UnitHot[] _hot; UnitCold[] _cold; int _count;

for (int i = 0; i < count; i++) { ref var u = ref hot[i]; u.pos.x += u.vel.x * dt; /* y, z */ }   // hot, count, dt: locals

// ✓ Burst: one array per field, as fields of the job
[BurstCompile]
struct MoveJob : IJobFor {
    public NativeArray<float> PosX, PosY, PosZ;
    [ReadOnly] public NativeArray<float> VelX, VelY, VelZ;
    public float Dt;
    public void Execute(int i) { PosX[i] += VelX[i] * Dt; PosY[i] += VelY[i] * Dt; PosZ[i] += VelZ[i] * Dt; }
}
```

Only arrays with unmanaged elements are pointer-free and skipped by the GC, so keep strings and other references out of the hot struct. The `NativeArray`s need an allocator and `Dispose`; outside the Editor and Development players a leak shows nothing: [data and safety](burst-jobs.md#data-and-safety), [schedule and complete](burst-jobs.md#schedule-and-complete).

## Grids, 2D arrays and sparse data

- **Jagged vs multidimensional arrays**: flatten `T[,]` into a `T[]` indexed `row * width + col` with the row offset in a local. `T[,]` checks every index against its own bound, and under IL2CPP `GetLength` is a call (inlined by `/LTCG` in Master, a call in Release). Flat was at least 2x faster on Mono and 1.1-1.3x on IL2CPP for an `int` sum; a `T[,,]` cost 6.2x flat on Mono and at least 1.7x on IL2CPP ([numbers](../../numbers/data-layout.md#2d-arrays)). In jobs: a flat `NativeArray<T>` ([allocate and dispose](burst-jobs.md#data-and-safety)).
- **`GetLength`**: read it into locals before the loop. In a loop condition it cost about 17 ns per evaluation on Mono and more than tripled the time per element in IL2CPP Release.
- Jagged `T[][]` with the row in a local cost within 4% of flat on IL2CPP and less than flat on Mono for rows of 16 to 64 elements, but 14-21% more with 8-element rows, so jagged or flat for long rows, flat for short ones.
- For a 2D view type (`Span2D<T>`) loop over its row spans, not its element indexer (3-4x a flat loop on Mono and IL2CPP x64).
- **Loops that go down a column**: they step by the row width, so go along the rows where the order is free. Down a column a power-of-two width cost up to 4x while the touched lines would fit L1 or L2: pad it to a width that is not a power of two (257 instead of 256 `int`s in the test; [strides](memory-access.md#power-of-two-strides-and-row-widths)).
- **[DEFAULT] Sparse data uses sparse structures**: a 10,000-cell map with a few dozen entities uses `Dictionary<coord, entity>`, not a 2-D array. The coordinate key needs `IEquatable<T>` and both overrides (otherwise boxing per hash and per compared entry on Mono and IL2CPP) and a hash that survives grid keys: Unity's `Vector3`, `Vector3Int` and `ValueTuple` default hashes lose half to three quarters of their distinct values on signed or float grids, so pass an `IEqualityComparer<T>` with a multiply-add plus finalizer, or use `HashCode.Combine` (uniform, slower, seeded per process). Conversely, never use a dictionary to hold what is really an array of dense data. Use `TryGetValue` on a dictionary rather than catching KeyNotFound.

## Several steps over the same data

Define start state and end state, then the transformation steps between them. Each step can be written, profiled and rewritten alone. Look for these gains:

- Transform data once into an intermediate form that later steps process more cheaply.
- Data several steps produce redundantly: compute and cache it once in an earlier step.
- **Steps that re-read the same records**: merge them wholly or partly, by hand; neither Burst 2.0 nor Mono nor IL2CPP fuses loops (the last two not probed; [numbers](../../numbers/data-layout.md#passes-merged-or-split)).
  - Array of structs, Mono and IL2CPP: merge when the array exceeds the cache (three steps over 128 MB: at least 1.7x faster on IL2CPP Master, 1.1x on Mono). In cache merged and split were within 10%.
  - Array of structs in one Burst job: merging paid in cache too, at least 1.5x.
  - Steps over different SoA arrays: leave them apart. Split ran at least 1.14x faster in DRAM on Mono and IL2CPP; in Burst both were within 5%.
  - Keep a separate pass when an intermediate is reused by many outputs or the next step needs a global result first (reduction, prefix sum); split a loop-carried recurrence from independent work so the independent part can vectorize.
- Elements handled one by one: process them in bulk; this tends to give better memory access, less branching and less call overhead.
- Clear data ownership per step shows which steps can run concurrently ([jobs](burst-jobs.md)).
- A few steps usually cost most of the time: weigh cost against gain, and fix the biggest first.
- **One place per frame that runs the code**: calling a function from few places, ideally in one loop per frame, means its code is loaded at most about once per frame instead of at scattered call sites ([code cache](memory-access.md#code-cache)).
- **Many independent random lookups per frame** (hash probes, tree descents, grid queries for many agents) over data beyond L2, in Burst: advance 16 queries one step each per iteration instead of finishing one after the other, at least 1.75x faster ([batched lookups](memory-access.md#many-independent-random-lookups-in-burst)).

## Temporary buffers, copies and clears

- **Span<T> / stackalloc**: for small temporary buffers use `Span<byte> tmp = stackalloc byte[64]` — zero heap allocation. At most 512 B and never inside a loop body; larger or longer-lived buffers: [three tiers](buffers.md). For slicing and parsing (network packets, strings) use `ReadOnlySpan<char>` + `slice` instead of Substring. Both IL2CPP and modern Mono support it. `stackalloc` zero-initializes the buffer; skipping that needs a self-declared `SkipLocalsInitAttribute` ([per backend](function-pointers.md#skip-zeroing-a-stackalloc-buffer-skiplocalsinit)).
- **Copy, clear and fill arrays**: `Span<T>.CopyTo` or `Buffer.BlockCopy` (not `Array.Copy`) for copies that do not overlap, span `Clear()`, span `Fill` (not `Array.Fill`). They have a fixed cost per call: at 16 `int`s a hand loop beat every API on Mono, from 256 elements every built-in copy beat the loop ([small blocks, per backend](block-copies.md)).

## Pools, caches and other memory that stays

- **[HARD RULE] Large resident memory needs a budget table**: for pools, caches, and pre-allocated buffers, write down who owns each, what the cap is, and the over-limit policy (LRU eviction / rejection / alerting). "Over-pooling trades GC pressure for a resident-memory explosion" is a real risk ([allocation inventory](../workflows/allocation-inventory.md)).
- **[DEFAULT] Share the immutable, externalize the mutable** (flyweight): config data lives once globally as a read-only reference, and instances hold only the differences; when strings repeat heavily, use a string table (protocol field names and event names especially): a `Dictionary` dedup table is as fast or faster to read and can be cleared or scoped, while `string.Intern` entries are process-wide and never released on Mono or IL2CPP.
- **Many small objects**: a class instance costs at least 16 B of header on 64-bit, and its size rounds up to 16-byte granules: `class Point{float x,y;}` takes 32 B ([memory cost](memory-cost.md)).

## Open only if

- you write `[StructLayout]`, `Pack`, `FieldOffset`, a union, a struct that is read from or written to bytes, or depend on the field order of a class: [struct layout](struct-layout.md)
- structs over 16 B are summed, returned or updated in a hot loop, or a hot loop writes small fields and reads them back as one wider value: [struct copies](struct-copies.md)
- you choose between AoS, SoA and blocks for a hot loop and want the result per backend and fields used: [AoS, SoA, AoSoA](aos-soa.md)
- a loop jumps through memory (lookups, linked elements, columns), or reads one buffer and writes another in step: [memory access](memory-access.md)
- you copy or clear blocks of 16 B to a few KB in hot code: [block copies](block-copies.md)
- you estimate the memory of many objects, or allocate native memory from C#: [memory cost](memory-cost.md)
- an array of structs must stay in a Burst loop: [which fields](burst-vectorize.md#array-of-structs-which-fields)
- several threads write next to each other: [false sharing](false-sharing.md)
- you turn points or outlines into triangles: [triangulation](triangulation.md)
