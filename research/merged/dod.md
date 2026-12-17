# Merged findings: dod

Status: done (ID check passed: 48 of 48 homed IDs placed exactly once, all in candidate Evidence lines or evidence tables; 0 missing, 0 duplicates, 0 IDs from other topics homed here, 0 dropped, 0 re-homed; every "(homed in X)" citation passes research/merge-cites.cjs). 28 candidates, 3 with a hard class, each hard in part (DOD-01, DOD-10, DOD-14); 3 conflicts, all settled.
Inputs: findings frozen at commit 76e4fcb; homes from research/merged/homes.md (dod, 48 IDs, all read in full); tagged list (35 IDs) cited only; research/fixes.md cited per knowledge target; layout mechanics from research/merged/memory-layout.md (LAYOUT candidates); knowledge/ at origin/main 3a16532; 2026-12-12.

Reading notes: each input finding ID has exactly one home, either in one candidate's Evidence line, in Dropped or in Re-home. Rule, Conflicts, Verify and Also relevant lines may mention IDs homed elsewhere. Knowledge line numbers refer to origin/main. Scope: data-oriented design as a way to organise Unity code: per-object callbacks against managers and batch passes, packed arrays, hot/cold splitting, state as membership, handles, event and dirty handling, when DOD is not worth it, and Entities data design as far as the findings go. Layout mechanics (struct against class arrays, AoS against SoA, cache lines, struct field order) are LAYOUT-01 to LAYOUT-24 in memory-layout.md and are only cited here; job scheduling is CONC-22 to CONC-25; Entities job iteration, EntityCommandBuffers and handles are BURST-32 to BURST-34. Most findings in this topic are design texts without numbers (E2) or Entities 6.6.0 source and docs (E4, E1); no rule here ranks designs universally. Only one test machine exists (i7-5930K, Haswell-E, 6 cores, 12 logical processors, Windows 10 x64): every timing below names it or says that the source did not name its machine.

## Candidates

### DOD-01: Replace per-object `Update` callbacks with one manager loop over the active instances once they number in the hundreds
- Class: default (performance); hard (correctness: a manager takes over the liveness checks and lifetime handling that Unity's callback dispatch did)
- Rule: When hundreds or more MonoBehaviours run the same per-frame logic, move it into one manager (or a custom PlayerLoop system) that loops over exactly the instances that have work: register in `OnEnable` or when work starts, unregister in `OnDisable` or when it ends, and keep the per-instance data in a packed struct array (or a `TransformAccessArray` or `NativeArray<TransformHandle>` for transforms, BURST-31) rather than a `List<MonoBehaviour>` called through an interface, so the same loop can later move into a Burst job. The manager drops Unity's per-call checks, so it must handle disabled and destroyed objects itself; register and unregister in O(1) (an index stored in each subscriber with swap-remove, DOD-07, or deferred add and remove buffers) instead of the Manual sample's `List.Contains`/`List.Remove`, and never let registration change a `List` that a `foreach` is walking (it throws). A manager kept in a static must survive Single-mode scene loads (`DontDestroyOnLoad` or a PlayerLoop system) and be reset when entering Play Mode with domain reload off (COMPAT-19). Below about a hundred instances plain `Update` costs microseconds and is fine.
- Do not apply when: a few dozen behaviours; per-object work so heavy that the dispatch is a small share (the gain then falls toward the share measured in Z762-F01).
- Backends: Mono and IL2CPP players; all platforms (mobile not timed).
- Mechanism: Unity keeps a list per event function and calls each enabled behaviour from native code: list walk, validity checks (active, enabled, started, not destroyed), invocation setup and the native-to-managed transition, about 100-200 ns per behaviour before the user's code runs; a manager pays that once and then a managed call or plain loop per object. An `if (!condition) return;` inside `Update` still pays the full dispatch.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Mono and IL2CPP release players, Windows x64 (i7-5930K) | E5, E3 | Z094-F04 | median of 300 frames inside `ScriptRunBehaviourUpdate`: empty `Update` 133-200 ns (Mono) and 94-165 ns (IL2CPP) per behaviour, run-to-run noise up to about 2x; 1,000 `Update`s on one GameObject cost the same as on 1,000; manager loop with an interface call 2.2-3.3 ns (Mono) and 3.9-7.5 ns (IL2CPP) per object, direct call to a sealed class method 1.8-2.8 ns; so 10,000 behaviours cost about 1-2 ms per frame before any work, 100 about 10-20 µs; the 2015 blog (Unity 5.2, iOS) named the same cost parts (E3) |
  | Mono and IL2CPP Development players, Unity 2019.4.2f1, CPU not stated | E3 | Z762-F01 | thesis benchmark, 9,999 movers each reading and writing `transform.position`: 5.79 against 2.97 ms (Mono) and 3.94 against 1.84 ms (IL2CPP), about 210-280 ns saved per behaviour; the sample's defects (unordered `HashSet`, manager destroyed by scene loads, static not reset with domain reload off) |
  | Mono and IL2CPP, all platforms | E1, E0 | A09-F14 | 6.6 Manual: per-call native-to-managed overhead at hundreds to thousands of components, also in prefab instantiation (`Awake`/`OnEnable` per component); PlayerLoop insertion as the lowest-risk loop change; own analysis of the Manual sample: `foreach` throws on registration during the update, `Contains`/`Remove` are O(n), the `static event Action` variant reallocates the invocation list per `+=`/`-=` (E0) |
  | general managed, Burst, Entities | E2 | I02-F26 | Nystrom and Fabian: update by component type, not by object; a separate collection of only live objects pays more the more inactive objects exist; a missed row on removal processes stale data instead of crashing; Entities systems are this pattern by construction |

- Conflicts: Z762-F01's "about 2x faster" against Z094-F04's 20-80x; settled (Conflicts: both hold for their per-object work).
- Knowledge target: knowledge/unity-api/update-architecture.md:3 (fixes.md: unity-api/update-architecture.md L3 already corrects "several milliseconds" with Z094-F04); knowledge/unity-api/update-architecture.md:6 (extends: a packed struct array instead of `List<Unit>`, so the loop can move into a job); knowledge/unity-api/event-function-cost.md:6-8 (agrees on hundreds to thousands and on subscribing only while work is needed; extends: O(1) registration, the `foreach` exception, scene-load and domain-reload lifetime); knowledge/memory-layout/data-oriented-pipeline.md:21 (agrees).
- Verify: the per-behaviour cost on an Android ARM64 device (not measured; no hardware here).
- Also relevant: K04-F19 (homed in csharp-general) for the manager pattern's call costs; J06-F25 (homed in concurrency, CONC-17) for the per-frame cost of each inserted PlayerLoop system; A01-F21 (homed in unity-compat, COMPAT-19) for resetting statics.

### DOD-02: Run each expensive step over all instances in its own pass instead of all steps per object; fuse passes only where a profile shows it
- Class: default; benchmark-dependent (split or fuse)
- Rule: Organise per-frame work as one pass per step over all instances (all path finding, then all AI, then all collision) instead of one method per object that runs every step: the step's code and shared data (a navmesh, a target point) stay in cache across elements, a step can batch its own queries (many line-of-sight checks to one point), each step appears as its own Profiler marker, and steps that touch disjoint data can become separate jobs. Start with split passes and fuse two only when a profile shows the extra traversal costs more: fusion wins when the per-element record is large and the array exceeds cache, separate passes win when each step reads a different subset of fields (SoA). The fusion is written by hand; no Unity compiler fuses loops (LOOPS-23).
- Do not apply when: a few objects; steps that depend per object on the previous step's result in the same frame (then a pass needs the whole previous pass first, which is still possible but changes timing).
- Backends: Mono, IL2CPP, Burst; all architectures.
- Mechanism: instruction and data cache reuse across elements; small uniform loop bodies are what Burst's vectorizer and the job system need; in Unity also one native-to-managed callback per pass instead of per MonoBehaviour (DOD-01).
- Evidence: general E0 B13-F03 (article reasoning, no numbers).
- Conflicts: none.
- Knowledge target: knowledge/memory-layout/data-oriented-pipeline.md:14-15 (agrees on merging steps and bulk processing; fixes.md: memory-layout/data-oriented-pipeline.md L14 adds who merges and when not to); knowledge/unity-api/update-architecture.md:3 (agrees).
- Verify: a split-against-fused timing on the i7-5930K for a large and a small record (none in the findings).

### DOD-03: Use Unity's span and native-array batch APIs when many GameObjects or points change at once
- Class: default
- Rule: When toggling, spawning or converting many objects or points at once, use the 6.6 batch overloads: `GameObject.SetGameObjectsActive(ReadOnlySpan<EntityId> or NativeArray<EntityId>, bool)`, `GameObject.InstantiateGameObjects(EntityId, int, NativeArray<EntityId>, NativeArray<EntityId>, Scene)` and the `Transform` span methods (`TransformPoints`, `InverseTransformPoints`, `TransformDirections`, `InverseTransformDirections`, `TransformVectors`, `InverseTransformVectors`, each with input and output spans or one span converted in place). Keep the `EntityId`s from spawn time in an array so the batch call needs no per-object lookup, and give the span methods a stack or pooled buffer so they stay allocation-free. The `int` instance-id overloads are obsolete as errors.
- Do not apply when: a handful of objects; the per-object native work (activation callbacks, `Awake`, `OnEnable`) dominates, since the batch call shrinks only the managed loop and the transitions.
- Backends: Mono and IL2CPP; all architectures.
- Mechanism: each overload is one binding that receives a pointer and a length, so the managed loop, the per-object wrappers and the per-object transitions disappear; the span methods throw when input and output lengths differ.
- Evidence: E4 B19-F09 (6.6 source; not measured); E4 B19-F13 (6.6 source; not measured).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/batch-job-apis.md (missing: the GameObject and Transform batch overloads); knowledge/unity-api/update-architecture.md (missing).
- Verify: a timing of `SetGameObjectsActive` and `TransformPoints` against per-object loops at 1,000 objects on the i7-5930K.
- Also relevant: B19-F02 and B19-F10 (homed in interop-unsafe) for the cost of per-object `Transform` and component calls.

### DOD-04: Tick many objects from one owner loop over a typed array, not one framework tickable per object or a loop over `IReadOnlyList<T>`
- Class: default; benchmark-dependent
- Rule: A system that ticks many objects should register one entry point (one `ITickable` in VContainer, one PlayerLoop system, one `MonoBehaviour`) and loop over its own typed array, rather than registering every object with a framework's tick list. Write hot loops against the concrete array or `List<T>`, not against `IReadOnlyList<T>` or `IList<T>` that happens to hold an array: every `Count` and indexer access then goes through the runtime's generic array-interface implementation. Know what a framework adds when it is first used: VContainer's first `LifetimeScope` inserts 10 PlayerLoop systems for the app's lifetime, 8 of them per frame, even with no entry points.
- Do not apply when: a few dozen tickables or a frame with work far above microseconds; code outside hot loops.
- Backends: Mono x64 and IL2CPP x64 (timed); PlayerLoop insertion on every platform.
- Mechanism: an interface call on an array through `IReadOnlyList<T>` cannot be inlined on either backend; each inserted PlayerLoop system is a managed delegate called from native code every frame.
- Evidence: E1, E5 Z782-F03 (VContainer source at bfb6c362; probe on the i7-5930K, 100 tickables, minimum of 3 runs, ns per tickable, Mono / IL2CPP: VContainer shape 10.0-16.3 / 17.7, `IReadOnlyList<T>` loop 9.9-10.4 / 15.2, array with try/catch 3.0-3.1 / 3.6, plain `ITick[]` loop 2.3 / 2.7, 0 B in all; 1,000 tickables add about 8 µs (Mono) and 15 µs (IL2CPP) per frame over a hand-written loop; idle PlayerLoop cost about 0.6-3 µs per frame derived from J06-F25 (homed in concurrency, CONC-17), not measured).
- Conflicts: none.
- Knowledge target: knowledge/unity-api/event-function-cost.md:13 (extends: idle cost of systems a library inserts).
- Verify: none.

### DOD-05: Keep each hot component type in one packed array of values owned by its system; let the entity object keep only indices
- Class: default; conditional (many elements per frame and a working set that does not stay in L1/L2 between frames)
- Rule: For per-frame loops over many entities, store each component type's hot data as one packed array of values (a struct `T[]`, a `NativeArray<T>`, or what Entities already keeps per chunk) owned by the system that updates it, and walk it in order with `ref var c = ref arr[i]` so the struct is updated in place. The entity object can stay, holding indices into the arrays for code that wants a whole entity, but the hot loop bypasses it. A visible symptom of the opposite shape is the number of indirections in the hot loop: an array of entity references, each holding references to its components, updated with a virtual call per component. MonoBehaviour `Update` per object is Unity's form of that shape; a manager owning the struct array is the managed fix (DOD-01) and an `IJobFor` over a `NativeArray` the Burst fix. How to lay out each array (struct against class elements, AoS against SoA) is LAYOUT-09 and LAYOUT-14.
- Do not apply when: a few dozen elements (all cached after the first frame, so layout hardly matters); loops that touch few elements per frame; code where readability outweighs a loop that is not hot.
- Backends: Mono, IL2CPP, Burst, Entities; all ISAs (64-byte lines on current x86-64 and most ARM64 cores, 128 bytes in Apple M-series L2; not verified here).
- Mechanism: sequential access over contiguous memory uses every fetched byte and lets the prefetcher run ahead, while a chain of dependent loads (array slot, object, component) pays full latency per element. Two Unity specifics make the reference shape worse than in a compacting runtime: Boehm never moves objects, so scattering from churn is never repaired, and each Boehm heap block holds objects of one size and kind, so an entity class and its component classes of different sizes can never be neighbours. Arrays of reference-free structs are allocated pointer-free and never scanned (ALLOC-09), and storing values or indices into them needs no write barrier (ALLOC-10).
- Evidence: general managed, Burst and Entities E2, E1 I02-F01 (book I03, the author's C++ test without machine or sizes: about 50x for per-type value arrays over the reference baseline; bdwgc source shipped with 6000.6.11f1, `gc_priv.h` `hb_sz` and `new_hblk.c` `GC_build_fl`; Entities 6.6.0 `Chunk.cs`, `TypeManager.cs` and `concepts-archetypes.md`).
- Conflicts: none (the 50x is a C++ figure; LAYOUT-09 measured 1.0 against 1.4 to 27.5 ns per element on Mono x64 on the i7-5930K, depending on where the allocator placed the objects).
- Knowledge target: knowledge/memory-layout/data-oriented-pipeline.md:7 (agrees: flat arrays, sequential loops); knowledge/memory-layout/aos-to-soa.md:4-6 (fixes.md: memory-layout/aos-to-soa.md L4); knowledge/algorithms/cache-friendly-layout.md:3 (fixes.md: algorithms/cache-friendly-layout.md L3 is unverified; I02-F01's condition, a working set beyond L1/L2 rather than an item count, backs it).
- Verify: a Unity 6.6 timing of the book's shape (entity classes with component references and virtual updates against per-type struct arrays) on Mono and IL2CPP on the i7-5930K.
- Also relevant: C11-F01 and C11-F03 (homed in allocation-gc) for the non-moving heap and object headers; A09-F10 (homed in allocation-gc, ALLOC-09); B13-F08 (homed in memory-layout, LAYOUT-11).

### DOD-06: Split cold fields out of the hot record; in managed Unity code use a parallel array at the same index, not a reference from the hot struct
- Class: conditional (large arrays walked by loops that read few of the fields)
- Rule: Move fields the hot loop does not read (loot tables, names, configuration, debug data) out of the record it walks. In managed Unity code put the cold part in a parallel array indexed by the same `i` (struct or class elements), not behind a reference field in the hot struct: that field adds 8 bytes per element, makes the hot array reference-containing so the GC traces it, and makes every store of the field pay a write barrier under incremental GC (ALLOC-09, ALLOC-10). When elements move (swap-remove, DOD-07) swap both arrays together. In Burst hot and cold are two `NativeArray`s at the same index; in Entities a cold field goes into its own component type, and very large or rarely used data leaves the chunk (a separate entity or a blob asset). Which fields are hot can depend on game mode or level; settle the split once by profile instead of tuning it endlessly.
- Do not apply when: small arrays; loops that read every field; random access that needs whole records (LAYOUT-14).
- Backends: Mono, IL2CPP, Burst, Entities; all ISAs.
- Mechanism: a loop pays for the bytes per element it streams; cold bytes cost bandwidth and cache capacity on every pass without being used.
- Evidence: general managed, Burst and Entities E2, E1 I02-F03 (book I03, no numbers; Entities 6.6.0 `performance-chunk-allocations.md`; GC and barrier consequences from A09-F10, A07-F11 and A08-F15 (homed in allocation-gc, ALLOC-09 and ALLOC-10)).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/cache-friendly-layout.md:6 (agrees: two structs linked by index; extends: why a parallel array beats a reference in managed Unity code); knowledge/memory-layout/aos-to-soa.md:22 (agrees).
- Verify: a Unity 6.6 timing of a hot/cold split (LAYOUT-11 lists the same gap).
- Phase 2 (2026-12-13, Z793-F07, E5, i7-5930K): answered. Hot/cold splitting gained only beyond L2 (1.5-2.2x).
- Timing pass T4 (2026-12-17, Z793-F11, E5, i7-5930K): the split holds under parallel load. With the full update split over 6 Burst jobs (one per physical core) on DRAM-sized data, where SoA, the lean struct and blocks converged within 6% because shared memory bandwidth binds at about 3 cores, the 64-byte record with cold fields still took 2.6x the 24-byte hot struct's time; in L3, where every layout scaled 4.8-5.8x, 1.7x.
- Also relevant: LAYOUT-11 for cold-field splitting as a layout rule, with C11-F12 (homed in memory-layout, LAYOUT-11).

### DOD-07: Keep live elements packed at the front of the array and swap on activate and deactivate, instead of testing an active flag per element
- Class: default; conditional (large arrays with a sizable dead fraction)
- Rule: For collections whose elements become active and inactive (particles, projectiles, effects), keep `[0, count)` live: activate by swapping the element into the first free slot and incrementing `count`, deactivate by swapping it with the last live element and decrementing. The loop runs `for (i < count)` with no test and the flag field disappears. Positions change on every swap, so outside code holds handles (DOD-10) or the owner does all spawning and killing itself. Managed shape: a struct array plus an `int count` (not `List<T>.RemoveAt`, which shifts the tail); Collections: `RemoveAtSwapBack` on `NativeList<T>` or `UnsafeList<T>`; Entities does the same inside a chunk, and its enableable components trade the move for a mask test (DOD-23). In parallel jobs collect deaths into a list and compact afterwards on one thread.
- Do not apply when: nearly all elements are live (the flag test then predicts well and the gain is only the smaller record); element order matters.
- Backends: Mono, IL2CPP, Burst; all ISAs.
- Mechanism: no line fills for dead records, no data-dependent branch, a smaller element; swap-removal is O(1) and touches two records.
- Evidence: general managed and Burst E2, E1 I02-F02 (book I03 and its MIT sample `data-locality.h`, no numbers for this step; Entities 6.6.0 `concepts-archetypes.md`).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/cache-friendly-layout.md:7 (agrees: separate alive and dead lists); knowledge/zero-gc/frame-data-structures.md:4 (agrees: generation ids for outside references).
- Verify: a flag-test against packed-loop timing at several dead fractions on the i7-5930K (none).
- Also relevant: I02-F07 (homed in allocation-gc) for pools.

### DOD-08: Represent rare states as membership in a table of only the affected entities, and replace control-flow enums in hot loops with one table per value
- Class: conditional (a state rare relative to the population, or expensive per-state work)
- Rule: When a state applies to a small part of the population (damaged and regenerating, burning, dead), keep a table (a packed array, or a list of indices) holding only the entities in that state and update it with no per-entity condition, instead of a `bool` or nullable field tested on every entity every frame. Do the same for an enum that drives a `switch` in a hot loop: one table per value, each case body a loop over its table; a state change is a move between tables, and an entity can sit in several tables. Time-triggered states go into a list sorted by due time, popped until the first row not yet due. Tables can update at different rates. Keep a flag or enum when most entities are in the state most of the time, when it flips nearly every frame (the moves then cost more than the test), when values are already grouped so the branch predicts well (LOOPS-20), and for enums that do not drive control flow (key bindings, colours, return codes). "Which state is X in" needs a back-index or a lookup per table. Shapes: managed, packed struct arrays or `List<int>` per state, swap-removed on exit; Burst, a `NativeList<T>` per state filled by a filter pass (DOD-12); Entities, a tag component is a state table and an enableable component the choice for frequent toggles (DOD-23).
- Do not apply when: as stated in the rule.
- Backends: Mono, IL2CPP, Burst, Entities; all ISAs.
- Mechanism: cost follows the number of rows in the state, not the population; no data-dependent branch or mispredicted indirect jump per element; the flag stops taking bytes in every record.
- Evidence: general managed, Burst and Entities E2 I02-F11 (Fabian's book I02, "Existential Processing", no numbers); E2 I02-F12 (I02, enums as tables, no numbers; MIT companion code `FSM_TableState.h` with one vector per state and swap-removal on transition).
- Conflicts: B16-F18 (Unity's 6.6 state-machine page: one job over an enum is the simplest, other designs must be profiled) against the table-per-state design here; settled by conditions (Conflicts).
- Knowledge target: knowledge/algorithms/cache-friendly-layout.md:7 (agrees: pre-bucket by condition); knowledge/design/patterns-state-command.md:11 (agrees: few states, enum and `switch`; missing: tables per state for many entities in a hot loop).
- Verify: none.
- Also relevant: I02-F20 (homed in loops, LOOPS-20) for branches over grouped values; B13-F07 (homed in loops, LOOPS-23) for rare cases in a separate pass.

### DOD-09: Give polymorphic hot data one homogeneous array per concrete type with direct calls; keep base-class reference arrays for few or heavy objects
- Class: default; conditional (many small per-element updates per frame)
- Rule: When many small objects need different behaviour in a hot loop, keep one struct array per concrete type and call its update directly, or move the variation into data (a Type Object, or a type tag with a `switch`), instead of one array of base-class references called virtually. Generic code over `where T : struct, IInterface` gets static dispatch per struct type from Mono's JIT, from IL2CPP with the default OptimizeSpeed code generation and from Burst, so one generic system can process every `TComponent[]`; IL2CPP OptimizeSize (full generic sharing) shares one body for value types and loses that. Burst has no managed virtual calls: per-type arrays, a type tag with a `switch`, or `FunctionPointer<T>` for an open set. The price: the code must know every type and keep one collection per type.
- Do not apply when: a few hundred heavyweight objects with large virtual methods (dispatch is noise); open-ended extension outside hot loops.
- Backends: Mono, IL2CPP, Burst; all ISAs.
- Mechanism: a `Base[]` costs a dependent load per element plus a virtual or interface call (Mono resolves interfaces through a 19-slot IMT; IL2CPP scans the interface table and devirtualizes neither single-implementation interfaces nor sealed overrides); a per-type array removes both and lets the compiler inline and, for simple bodies, vectorize.
- Evidence: general managed and Burst E2 I02-F04 (book I03, design trade-offs without numbers; dispatch costs from C11-F04 and C11-F05 (homed in compiler); generic specialization from B03-F17 (homed in loops, LOOPS-05), A08-F09 and A08-F10 (homed in compiler)).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/cache-friendly-layout.md:7 (agrees: concrete-type dispatch in million-iteration loops); knowledge/memory-layout/data-oriented-pipeline.md:27 (fixes.md: memory-layout/data-oriented-pipeline.md L27: virtual calls stay virtual on Mono and IL2CPP); knowledge/design/solid.md (hot-path exemption; agrees).
- Verify: a timing of a `Base[]` with virtual updates against per-type struct arrays on Mono and IL2CPP on the i7-5930K (none).
- Also relevant: K04-F17 (homed in compiler) for sealed overrides staying virtual on IL2CPP.

### DOD-10: Refer to elements of packed arrays by index-plus-generation handles; take `ref`s and pointers from a pool only inside one block
- Class: default; hard (correctness: a `ref` or pointer into a growable pool is valid only until the next growth)
- Rule: Refer to elements of packed or pooled arrays by integer handles, not by object references or stored `ref`s or pointers: a handle survives moves and reallocation because only the owner holds the base address, and a generation in the handle turns a stale handle into a detectable mismatch. Managed shape: a `readonly struct` around one `int` (index in the low bits, generation in the high bits) or two `int`s (Entities' `Entity` is an index plus a version, 8 bytes); arrays of handles are pointer-free (not scanned, no write barrier, ALLOC-09 and ALLOC-10), and 32-bit handles fit twice as many links per line as references (LAYOUT-10). The checked lookup is: index in range, slot in use, stored generation equal. When a slot's generation would wrap, retire the slot instead of wrapping (re-enable retired slots at a safe point such as a level change), or use two-`int` handles; reuse freed slots FIFO when catching stale handles matters, LIFO when cache-warm reuse matters. Reserve index 0 (or the default value) as null, so a default handle field means "no reference". Keep each kind of data in its own `NativeList`/`UnsafeList` (or array) with `int` handles: 6.6 has no public reserve/commit virtual-memory API, so growth reallocates, which invalidates pointers but not indices; reserve capacity when the maximum is known, and use arena allocators (`Allocator.Temp`, `RewindableAllocator`) for reset-all lifetimes. Never hold a `ref` or pointer across a call that may add items: a `ref` into a managed `T[]` that has since been replaced writes into the abandoned copy (a silent lost update), and a `ref` from `NativeList<T>.ElementAt` or an `UnsafeList` pointer dangles after a growing `Add` (undefined behaviour in Burst; the safety system catches only what its handles cover, in the Editor). Use the entity id as the index into every component array only when every entity has every component and no array needs its own order.
- Do not apply when: data with one owner that never moves; tiny structures that stay in L1, where plain pointers were slightly faster (LAYOUT-10).
- Backends: Mono, IL2CPP, Burst, Entities; all ISAs.
- Mechanism: the table that maps a handle is updated on every move, a raw reference is not; the generation check costs one compare (and one more line if generations live in their own array).
- Evidence: general managed, Burst and Entities E2, E1 I02-F05 (book I03, design trade-offs without numbers; the Entities lookup chain as in DOD-26); E2, E4 Z795-F06 (Weissflog's article, experience-based without numbers; Collections 6.6.0 `NativeList.ElementAt` returns a `ref` into the buffer; GC facts via M02-F11 (homed in allocation-gc) and I01-F10 (homed in memory-layout, LAYOUT-10)); E2, E1 M06-F11 (a native compiler's per-kind arenas with 32-bit indices, record sizes from its author; no public virtual-memory API in the 6.6 CoreModule; Collections facts via B13-F11 and B14-F09 (homed in allocation-gc)).
- Conflicts: none.
- Knowledge target: knowledge/zero-gc/frame-data-structures.md:4 (agrees: `(index, generation)` instead of references; extends: retirement on wrap, `ref` lifetime, reuse order); knowledge/memory-layout/data-oriented-pipeline.md:8 (agrees: a link costs upkeep and a random lookup); new file knowledge/memory-layout/handles-and-sparse-sets.md.
- Verify: whether a one-`int` wrapper struct costs anything over a bare `int` on Mono and IL2CPP (Z795-F06's proposed probe: Mono and IL2CPP disassembly of a `Get(Handle)` call).

### DOD-11: Use a sparse set for small dense ids with frequent add and remove; use a hash map for wide id ranges
- Class: conditional (id range, add and remove rate, number of components joined)
- Rule: When one component or flag set gets added and removed often and needs O(1) insert, remove and membership plus packed iteration over small dense integer ids, use a sparse set: an `int[] sparse` sized to the id range, an `int[] dense` of present ids, a parallel value array and a count. An id is present when `sparse[id] < count && dense[sparse[id]] == id`, so stale sparse entries are harmless: the sparse array needs no clearing (in Burst it may be allocated with `NativeArrayOptions.UninitializedMemory`) and clearing the set is `count = 0`. Remove by swapping with the last packed element; iteration order is therefore not stable, and packed indices must not be kept across removals. Against a hash map: iteration walks only the packed array, and a lookup is two dependent loads instead of a hash, a bucket load and a chain walk; but for ids spread over a large range (64-bit ids, hashed keys, instance ids) the sparse array is mostly empty memory, so use a hash map there. Against Entities archetypes: add and remove are O(1) in one pool instead of moving the entity's whole row, but loops over several components pay a probe per entity per extra component unless the pools are grouped (an owning group orders the arrays so members sit at the front; each pool has one order). Collections 6.6.0 has no sparse-set type: build it from `NativeArray<int>` and `NativeList<T>`.
- Do not apply when: wide or sparse id ranges; loops that join many components, which archetype chunks already serve without probes.
- Backends: Mono, IL2CPP, Burst; all ISAs (on Mono each of the three array accesses carries a bounds check).
- Mechanism: packed arrays are count-proportional; the sparse array follows the id range; the back-pointer confirms presence.
- Evidence: general managed and Burst E2, E4 Z794-F05 (Caini's design posts, no numbers; the Collections 6.6.0 source has no sparse-set type; Collections facts via B14-F06 and B14-F10 (homed in algorithms-collections, ALGO-34 and ALGO-35)).
- Conflicts: none.
- Knowledge target: knowledge/zero-gc/frame-data-structures.md:4 (extends); knowledge/algorithms/data-structure-selection.md (missing: sparse sets); new file knowledge/memory-layout/handles-and-sparse-sets.md.
- Verify: Z794-F05's proposed probe: sparse-set lookup and iteration against `Dictionary<int,T>` and `NativeHashMap<int,T>` at 1k, 64k and 1M ids, dense and sparse ranges, in Mono, IL2CPP and Burst players on the i7-5930K.
- Phase 2 (2026-12-13, Z794-F06, Z795-F07, E5, i7-5930K): done. The Rule's "for ids spread over a large range ... use a hash map" is wrong as a speed rule: a sparse set still beat `Dictionary<int,T>` on every operation at ids spread over 16x the live count; the limit is memory (4 B per possible id), so the hash map is for ranges hundreds of times larger, 64-bit or hashed keys. A generation-handle slot pool gave the fastest lookups (10-13x `Dictionary` at 1M) but iterates at 1.7-2.9x a packed array with 11% free slots.
- Also relevant: ALGO-08 (dense keys indexed directly; bitsets for membership only).
- Timing pass T3 (2026-12-17, Z809-F19, E5, i7-5930K; gap, Z809-F03 and Z809-F19 homed nowhere): paging is not in the Rule. In Burst, 4,096-slot pages from `UnsafeUtility.Malloc` (allocated on first touch) cost 1.5-1.8x flat lookups at 1k, 1.2-1.4x at 64k and 1.04-1.3x at 1M, churn 0.92-1.16x; with clustered ids they cut sparse-array memory 4-7.5x (8.9 MB against 67 MB at 1M) and make misses outside the clusters 1.7-3.6x faster from 64k; uniform ids save nothing. Add: page the sparse array only for clustered id ranges.

### DOD-12: Classify each batch pass as mutation, filter, emission or generator; the class fixes the output buffer and how the pass runs in parallel
- Class: default
- Rule: Before writing a batch pass, decide its kind. A mutation produces one output per input: write in place or into a same-length array, each index writing only its own element (`IJobFor.ScheduleParallel`, `IJobParallelFor`). A filter produces zero or one: output up to the input length; run it in parallel with per-batch results (`IJobParallelForBatch`) or appends through `NativeList<T>.ParallelWriter` (one shared atomic counter, cannot grow), since `IJobFilter` runs on one thread. An emission produces zero to many: `NativeStream` or per-thread `NativeQueue` blocks, then concatenate. A generator produces output from constants: `UnsafeUtility.MemClear`/`MemSet` or a trivially vectorized loop. Stateless passes over homogeneous data parallelize without locks; accumulators need per-thread partials (CONC-24). Managed code uses the same classes with `T[]` plus a count. Branches inside a kernel are fine: Burst lowers `c ? a : b` to `select`, `cmov` or `csel`, while Mono's JIT emits integer cmov but not float cmov, so write the branchless form where a backend may not (LOOPS-20).
- Do not apply when: none for the classification; the parallel forms pay only above the job overhead (CONC-22).
- Backends: Mono, IL2CPP, Burst; all ISAs.
- Mechanism: an output of known size can be preallocated and written by index from any thread; unknown sizes need per-thread buffers or a shared counter.
- Evidence: general managed and Burst E2 I02-F13 (Fabian's book I02, "Types of processing", no numbers; Unity mappings from B14-F24 (homed in loops, LOOPS-25), B14-F07 (homed in concurrency), B14-F14 (homed in algorithms-collections), I01-F05 (homed in simd), I01-F01 and A07-F03 (homed in loops)).
- Conflicts: none.
- Knowledge target: knowledge/memory-layout/data-oriented-pipeline.md:11 (extends: code as a pipeline; missing the pass kinds and their output buffers); knowledge/jobs-burst-dots/job-system.md (missing).
- Verify: none.

### DOD-13: Join tables sorted on the same key with one merge pass; use nested loops only for tiny tables and keep secondary indexes with a chosen upkeep policy
- Class: conditional (table sizes, key density, write rate)
- Rule: To process related rows of two tables together, sort both on the join key and zip them in one two-index pass. Nested loops (every row of one table for each row of the other) are quadratic and acceptable only for tiny tables that stay in L1. Otherwise join by lookup: a dense `int[]` from id to row when ids are small integers (cheapest), else `Dictionary<int,int>` or `NativeHashMap`. Where a second traversal order is needed often, keep an explicit secondary index (join cache) and choose its upkeep per table: sort on write (rare writes), sort on first read after a burst of writes, or discard on modification. A join need not build a table: it can feed the next transform directly. Sort with `Array.Sort` or `NativeArray<T>.Sort`/`SortJob` (its merge step is single-threaded). In Entities the components of one entity share a chunk row, so joins inside one archetype are free and `ComponentLookup<T>` is a lookup join (DOD-26).
- Do not apply when: tiny tables (a nested loop is cheaper than sorting); keys that change every frame, where re-sorting costs more than the join.
- Backends: Mono, IL2CPP, Burst; all ISAs.
- Mechanism: a merge join reads both inputs sequentially, without hashing; nested loops cost O(n*m) and win only when both inputs fit in L1.
- Evidence: general managed and Burst E2 I02-F15 (Fabian's book I02, "Tables" and "Joins as intersections", no numbers; Unity mappings via B14-F18 (homed in algorithms-collections) and B14-F10 (homed in algorithms-collections, ALGO-35)).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/data-structure-selection.md (missing: merge joins and join caches).
- Verify: none.
- Also relevant: ALGO-16 (choosing a sort).

### DOD-14: Record events as value rows during a pass and react once after it; give fixed-size event queues an explicit overflow policy
- Class: default; hard (correctness: `NativeRingQueue<T>.Enqueue` on a full queue drops the value silently in players)
- Rule: When a hot pass produces events (kills, hits, sound requests), append them as value records to a list or ring buffer during the pass and run the reactions once after it, instead of invoking a C# `event` or `Action` per event inside the loop: a scorer then reads and writes its state once per batch, and the record list also works from jobs, which cannot call managed delegates (Entities' EntityCommandBuffer is the same deferral for structural changes). Events must carry the data they need, because the world may have changed by the time they are processed, and their order if it matters; handlers that enqueue further events can create loops. Merge duplicates (two plays of one sound) at enqueue, by scan or a hash on the request id, or at drain. Queue shapes: managed, a struct array with head and count holding ids or indices (pointer-free, so not scanned), not a class message per event (one GC allocation each); Burst, Collections 6.6.0 `NativeRingQueue<T>`/`UnsafeRingQueue<T>`, fixed-capacity circular buffers without a parallel writer whose `Enqueue` throws on a full queue only when `ENABLE_UNITY_COLLECTIONS_CHECKS` or `UNITY_DOTS_DEBUG` is defined, which no player does (BURST-18), and otherwise drops the value silently: call `TryEnqueue` and pick a policy (drop oldest, drop newest, merge or grow). Producers on several job threads need `NativeQueue<T>.ParallelWriter` or `NativeStream`.
- Do not apply when: a reaction must happen inside the pass; a handful of events per frame.
- Backends: Mono, IL2CPP, Burst; all ISAs.
- Mechanism: one dispatch per batch instead of per event, with the subscriber's state kept in registers; a ring buffer reuses contiguous slots with no allocation per message.
- Evidence: general managed and Burst E2 I02-F18 (Fabian's book I02, "Data-driven techniques", no numbers); E2, E4 I02-F24 (Nystrom, "Event Queue"; Collections 6.6.0 `UnsafeRingQueue.cs`: `Enqueue` calls a `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS"), Conditional("UNITY_DOTS_DEBUG")]` throw helper when `TryEnqueueInternal` fails).
- Conflicts: none.
- Knowledge target: knowledge/design/patterns-state-command.md:23 (agrees: event queue; extends: value records, overflow policy); knowledge/zero-gc/allocation-free-events.md (missing: batching reactions after the pass and the silent drop of `NativeRingQueue.Enqueue` in players).
- Verify: none.
- Also relevant: B14-F14 (homed in algorithms-collections) for `NativeQueue` and `NativeStream`; D14-F12 (homed in concurrency) for `ConcurrentQueue<T>`.

### DOD-15: Double-buffer state that many updates or jobs read while it is being written, and swap by exchanging references, never by copying
- Class: conditional (readers that must see one consistent snapshot)
- Rule: When every object's update must see the same snapshot (no update-order effects) or several jobs read the state while it is being written, keep the previous state (read) and the next state (written) in two buffers and swap them by exchanging the variables. Managed: two arrays, swap the references. Burst: a job reads the previous `NativeArray` marked `[ReadOnly]` and writes the next one; swap the two `NativeArray` structs before the next schedule, which also lets several jobs read the previous state in parallel and tells Burst the arrays do not alias. Never copy the buffer every frame (`CopyFrom`): that is a full memory pass, the case the pattern exists to avoid. If only a few elements change per step, a change list applied afterwards moves less memory than a second buffer (CONC-23). Entities: store last frame's value in a separate component. The cost is twice the memory.
- Do not apply when: one owner updates the state once per frame with no readers in between; only a few elements change per step (change list).
- Backends: Mono, IL2CPP, Burst, Entities; all ISAs.
- Mechanism: reads and writes go to different memory, so there is no ordering dependency and no aliasing between input and output.
- Evidence: general managed, Burst and Entities E2 I02-F28 (Nystrom, "Double Buffer", no numbers).
- Conflicts: none.
- Knowledge target: knowledge/zero-gc/frame-data-structures.md:3 (agrees: swap references, zero copy; extends: the Burst form and the per-frame copy trap).
- Verify: none.
- Also relevant: B13-F21 (homed in concurrency, CONC-23) for side buffers against a full second buffer.

### DOD-16: Choose between recompute-all, a dirty list and a dirty flag by change rate, read rate and recompute cost
- Class: conditional (change fraction, read frequency, recompute cost)
- Rule: Recompute everything each frame when most elements change or the per-element work is tiny: a predictable pass that Burst can vectorize, where a per-element dirty test would be an unpredictable branch on just-loaded data. Keep a dirty list of indices (de-duplicated by a per-element queued bit or a hash set) when few elements change and the work is expensive; updating an element can append its dependants. Use a per-element flag only when reads are rare and arbitrary, and a running total when the result can be updated incrementally. A deferred result can land as a hitch at the moment it is read, every write path must set the flag, and the clean-up point (on demand, at checkpoints, on a timer) is a choice. Unity cases: `Transform.hasChanged` is a dirty flag the user must reset, and each access is an internal call; Entities change filters are per chunk and fire on any read-write access (DOD-25); uGUI's Canvas rebuild is a dirty flag with whole-canvas granularity.
- Do not apply when: none.
- Backends: Mono, IL2CPP, Burst, Entities; all ISAs.
- Mechanism: a flag costs a load and a branch per element on every pass; a dirty list costs work only for changed elements; recompute-all costs a predictable, vectorizable pass.
- Evidence: general managed, Burst and Entities E2 I02-F23 (Nystrom, "Dirty Flag", no numbers; Fabian's book I02 quoting Albrecht's 2009 slides, a 12-cycle calculation cheaper than a 23-24-cycle mispredict on PS3-era hardware; Unity facts via B19-F10 (homed in interop-unsafe)).
- Conflicts: none.
- Knowledge target: knowledge/csharp-rules/write-algorithms.md:5 (fixes.md: csharp-rules/write-algorithms.md L5, the dirty-flag entry, already cites I02-F23); knowledge/design/patterns-architecture.md:11 (fixes.md: design/patterns-architecture.md L11 already cites I02-F23).
- Verify: recompute-all against dirty flag against dirty list at several changed fractions on the i7-5930K (the cycle figures are PS3-era).
- Also relevant: LAYOUT-12 (cached answers in lines loaded anyway).

### DOD-17: Apply level of detail to simulation: lower update rates, collapse groups into one row and keep unperceived entities out of existence
- Class: conditional (large worlds where most entities are far from the player's attention)
- Rule: Scale simulation work with what the player can perceive: update distant or unattended entities at lower rates (every Nth frame, round-robin slices of a large table), represent a group as one row with a count until it matters (a wave standing for its squadrons), and do not create entities that cannot be perceived. When detail drops, keep a small memento (lossy state such as damage and rough positions) to rebuild it later, or regenerate it deterministically from a seed derived from a stable attribute: hash the attribute first (for example `math.hash`), because `Unity.Mathematics.Random` rejects a zero seed and gives correlated first values for similar seeds. Measure LOD by the share of the player's perception or attention, not distance alone; making state a function of that axis avoids transition bugs where one direction of a change is not undone. Spawn promoted entities from pools. Costs: transitions (spawn, despawn, memento packing), visible pops, and mementos that grow without bound unless capped or decayed.
- Do not apply when: small worlds where everything is relevant every frame.
- Backends: Mono, IL2CPP, Burst, Entities.
- Mechanism: work and memory scale with the number of entities at each detail level, not with the world population; seeded generation trades memory for recomputation.
- Evidence: general managed, Burst and Entities E2 I02-F29 (Fabian's book I02, "Hierarchical Level of Detail", no numbers; seeding facts via B15-F15 (homed in numerics); pools via I02-F07 (homed in allocation-gc)).
- Conflicts: none.
- Knowledge target: knowledge/unity-api/update-architecture.md:7 and :11 (agrees: spread across frames, rate-reduce by distance, time-slice; extends: collective LOD and mementos); knowledge/rendering-engine/lod-mesh-lod-lod-group.md (mesh LOD only; missing: simulation LOD).
- Verify: none.

### DOD-18: Choose core data structures for the frequent, large-scale cases early; restructure later only where a profile shows a cache-miss-bound hot loop
- Class: conditional
- Rule: When features pull a design apart, shape the key data structures around what runs often and at scale, and decide it early with real or estimated frequencies, because assumptions baked into core structures are expensive to change later. After that, restructure existing code for locality only where a profile shows a hot loop whose cost comes from cache misses; elsewhere the result is more complex and less flexible for nothing. Unity's Profiler and `ProfilerRecorder` report times, not cache misses: confirm the cause with a scaling test (time per element jumps when the working set leaves a cache level) or hardware counters from a native profiler on an IL2CPP player (VTune or AMD uProf on Windows x64, Instruments on Apple, Simpleperf or Arm Streamline on Android; Cachegrind only on Linux players). Locality assumes one thread: data written by different threads belongs on different lines; give each worker its own output range or padded slot (LAYOUT-19).
- Do not apply when: none.
- Backends: Mono, IL2CPP, Burst; all ISAs.
- Mechanism: total cost is frequency times unit cost; a write by another core moves line ownership (false sharing), so adjacency that helps one thread hurts several.
- Evidence: general managed and Burst E2 I02-F06 (book I03 guidance, no numbers); general E0 B13-F04 (article).
- Conflicts: none.
- Knowledge target: knowledge/memory-layout/data-oriented-pipeline.md:6 and :17 (agrees: design the data first, profile every step); knowledge/memory-layout/advanced-allocation.md:11 (agrees: corroborate cache behaviour by scaling); knowledge/memory-layout/false-sharing.md:3 (agrees).
- Verify: none.
- Also relevant: B14-F11 and B14-F14 (homed in algorithms-collections) for Collections' per-thread padding.

### DOD-19: Adopt Burst jobs with native containers before entities, decide on entities early, and keep data that does not fit entities in other structures
- Class: conditional (entity count, work per entity, team and retrofit cost)
- Rule: Burst jobs with Collections and Mathematics need no entities and retrofit into a GameObject project by copying data into and out of native containers, while moving a GameObject codebase to entities is invasive: take the jobs step first, and decide on entities at the start of a project rather than late. Entities are not the right container for every kind of data: hierarchies and ordered relationships are neither convenient nor efficient as entities, fine-grained data such as mesh vertices belongs in packed arrays, and data with complex relations fits trees, hash maps, lists or graphs hung off an entity (BlobAsset, DynamicBuffer, `UnityObjectRef`). Entities beat GameObjects not only through cache layout but through cheaper batched creation and destruction (no pooling), no GC involvement, Burst access and batch queries; with dozens or hundreds of things those other factors dominate. GameObjects in the tens or hundreds next to an entity simulation are fine; syncing transforms and animation state for hundreds or thousands of characters is the cost to watch. What makes GameObjects expensive at scale: every component access is a native call, every `Update` a native-to-managed call (DOD-01), and virtual and interface calls are not devirtualized by IL2CPP, even for sealed overrides. Budget performance from the start and prefer specific solutions over speculative abstractions.
- Do not apply when: none.
- Backends: general design; the Entities parts only where Entities 6.6.0 is used.
- Mechanism: GameObject components are managed wrappers over native objects; entities are unmanaged rows in chunks reachable from Burst.
- Evidence: general E1, E5 Z094-F09 (Unity 6 DOTS e-book Appendix I and III, pp. 40-46 and 52-58, checked against 6.6; no measurements beyond the tutorial; per-call figures from DOD-01's probe on the i7-5930K); Entities E0 B13-F24 (article, defers to the same appendix).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-dots.md:5-12 (agrees: adoption test, retrofit cost; extends with the reasons beyond layout); knowledge/jobs-burst-dots/ecs-dots.md:18 (agrees: GameObject sync cost grows with count); knowledge/jobs-burst-dots/ecs-systems.md:28 (agrees: not everything fits entities); knowledge/design/patterns-architecture.md:4 (fixes.md: design/patterns-architecture.md L4 is unverified; Z094-F09 supplies the conditions, work per entity and costs beyond layout, in place of a fixed count).
- Verify: the cost of syncing transforms from entities to hundreds and thousands of GameObjects in a 6.6 release player on the i7-5930K (none).
- Also relevant: B19-F02 (homed in interop-unsafe) for per-access native calls; K04-F17 (homed in compiler) for sealed overrides on IL2CPP.

### DOD-20: Size archetypes against the chunk: 128 entities per chunk at 127 bytes or less, and dynamic buffers that reserve their internal capacity in every entity
- Class: default (Entities)
- Rule: A 16 KiB chunk holds 16,320 bytes of component data; its capacity is that area divided by the summed per-entity bytes (the 8-byte `Entity` included, tags free, each component array rounded up to a 64-byte line), capped at 128 (`TypeManager.MaximumChunkCapacity`) or a lower `[MaximumChunkCapacity]`. An entity of 127 bytes or less already gets 128 per chunk, so shrinking it further gains no capacity (it can still help the loop's cache use); above that, capacity falls roughly in inverse proportion to entity size: more chunks, more chunk-level overhead, shorter runs. Large components push an entity over: big structs, enableable components that stay present while disabled (DOD-23), and dynamic buffers, whose default internal capacity (128 bytes divided by the element size, plus a 16-byte header) reserves up to 144 bytes per entity even when empty. Set `[InternalBufferCapacity(0)]` or a small value for buffers whose sizes vary widely or usually overflow: a buffer that outgrows its internal capacity moves to an `Allocator.Persistent` block, grows by doubling (at least 8 elements), never moves back, and leaves its in-chunk space reserved but unused. A small internal capacity is right when most entities hold a few elements and need them in the chunk. A lower `[MaximumChunkCapacity]` is a deliberate trade: smaller units of work, more chunks.
- Do not apply when: archetypes with few entities, where capacity is not the constraint.
- Backends: all backends; Entities 6.6.0.
- Mechanism: 16,320 / 128 = 127.5, and 128 times any whole size is a multiple of 64, so at capacity 128 nothing is lost to alignment; component arrays sit in a stable internal order, not declaration order. `TypeManager` sizes a buffer's in-chunk part as `sizeof(BufferHeader)` plus capacity; `BufferHeader.EnsureCapacity` takes the maximum of 8, twice the capacity and the request.
- Evidence: Entities E4 B16-F01 (`Chunk.cs` `kChunkSize = 16*1024` and `kBufferOffset = 64`; `TypeManager.cs:705`; capacity loop and cache-line rounding in `EntityComponentStore.cs` around lines 2290 and 2455-2475; the 127-byte threshold derived from those constants, not stated by Unity); E4, E1 B16-F14 (`TypeManager.cs` lines 3621-3625, `DynamicBuffer.cs`, `BufferHeader.cs:38`; buffer capacity docs).
- Conflicts: B16-F14's source reading (doubling growth) against the 6.6 docs (growth by one element); settled by the source (Conflicts).
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:7 (agrees on up to 128; extends with the 127-byte threshold; fixes.md: jobs-burst-dots/ecs-systems.md L1 asks to verify the 128-entity cap, which B16-F01 does); knowledge/jobs-burst-dots/ecs-systems.md:28 (`DynamicBuffer` as a data shape only; missing: internal capacity); new file knowledge/jobs-burst-dots/ecs-chunk-design.md.
- Verify: none.
- Also relevant: LAYOUT-14 (chunks as blocked SoA).

### DOD-21: Strip baking-only data and let `TransformUsageFlags` drop transform components from static content
- Class: default (Entities)
- Rule: Keep authoring-time data out of runtime chunks: mark baking-only components `[BakingType]` or `[TemporaryBakingType]` and baking-only entities `BakingOnlyEntity`, so they are removed from the baked output. Bake static renderables with only `TransformUsageFlags.Renderable`: they collapse to a world-space `LocalToWorld` without `LocalTransform` or `Parent`, so they are smaller and the transform systems skip them. Anything that moves needs `Dynamic`, and prefabs are always baked dynamic. Avoid nested `LinkedEntityGroup`s, and destroy through a query only when the query covers whole groups.
- Do not apply when: content that moves at run time (collapsed transforms cannot move).
- Backends: baked content, all backends; Entities 6.6.0.
- Mechanism: fewer components per entity raise chunk capacity (DOD-20) and remove the transform systems' work on static data.
- Evidence: Entities E1 B16-F24 (`transforms-usage-flags.md`, `baking-filter-output.md`, `linked-entity-group.md`).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:21-22 (agrees: precompute in bakers, `TransformUsageFlags.None`; extends with `Renderable` and baking-only types).
- Verify: none.
- Also relevant: B13-F06 (homed in algorithms-collections, ALGO-32) for precomputing at build time.

### DOD-22: Count archetypes and shared-value combinations as memory; use shared components only for a few groups processed one group at a time
- Class: default (Entities); conditional (entities per archetype)
- Rule: Every distinct archetype and every distinct shared-value combination costs at least one 16 KiB chunk (100,000 entities with unique archetypes need more than 1.5 GB), every prefab has its own archetype through the `Prefab` tag, and partly filled chunks add chunk-level overhead and misses per entity. Diagnose chunk waste by its three causes: entities too large (split them by the system groups that use them; move read-only shared data to blob assets), archetypes fragmented by shared values or tag combinations, and too many archetypes. Keep components used together in one component even when some fields go unused, and hold short-lived data in a dynamic buffer instead of adding and removing components. Use a shared component only when there are few distinct values, the work really runs per group, and storing the value once saves more than the chunk loss (500 values mean at least 500 chunks; several shared types multiply); implement `IEquatable` with Burst-compiled `Equals` and `GetHashCode`, prefer unmanaged shared components (managed ones are deprecated in 6.6, analyzer EA0017), and remember that setting a shared value is a structural change (DOD-24). For per-chunk summaries such as bounds use chunk components: one value per chunk without splitting chunks; setting the value is not structural, adding or removing the component is, and equal values are not deduplicated. The B18 Boids per-group pattern (`GetAllUniqueSharedComponents`, then per value a shared-component filter, a count and a job chain, with containers from the world update allocator and the default value at index 0 skipped by an empty-count check) fits a handful of self-contained groups; with many values the per-group scheduling and counting dominate, and one pass with the group as a field is simpler.
- Do not apply when: few archetypes holding many entities each (fragmentation is then negligible).
- Backends: all backends; Entities 6.6.0 (the Boids sample targets Entities 1.4.3 and Unity 6000.2.10f1; the APIs it uses exist in 6.6.0).
- Mechanism: a chunk belongs to exactly one archetype and one set of shared values; chunk component values live on the chunk's meta entity and are reached through the entity store, not a column in the chunk.
- Evidence: Entities E1 B16-F02 (`performance-chunk-allocations.md`, `concepts-archetypes.md`; arithmetic check by the research: 100,000 x 16 KiB is about 1.6 GB); E1, E4 B16-F04 (shared and chunk component docs and upgrade guide; `Chunk.metaChunkEntity`, `ArchetypeChunkArray.cs` around line 1289); E1, E4 B16-F21 (official sample `BoidSystem.cs` at commit 5f77d4d2, no timings; API existence checked in 6.6 source).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:10 (agrees: a stable set of archetypes; fixes.md: jobs-burst-dots/ecs-systems.md L— gap lists shared-component fragmentation as unverified, which B16-F02 and B16-F04 back); new file knowledge/jobs-burst-dots/ecs-chunk-design.md.
- Verify: none.
- Also relevant: LAYOUT-10 (per-kind tables; it cites B16-F04).

### DOD-23: Pick tag, enableable component or value field for entity state by toggle frequency and by how many entities each system touches
- Class: conditional (toggle frequency, clustering by chunk, share of entities processed)
- Rule: Use a tag (add and remove) for rare, long-lived states that most systems should never see: queries skip those chunks without any per-entity test, but every flip is a structural change (DOD-24) and each independent tag doubles the archetypes a base entity can occupy. Use an enableable component for frequent or unpredictable toggles: a flip is a bit change, not a structural change, cheapest through `EnabledRefRW` during iteration, while random-access `SetComponentEnabled` pays a lookup per call; the component keeps its full size in every entity while disabled (DOD-20), and every system that wants only the enabled subset re-walks the bits in mixed chunks, so keep enabled states clustered by chunk (toggle in contiguous blocks) to keep chunks all-on or all-off and generated IJobEntity code on its dense or range loops. Use a value field or enum read by one job when every entity is touched each frame anyway; Unity's 6.6 state-machine page calls this the simplest design and says the others must be profiled to justify themselves. Weigh the other costs it lists: data fetched for skipped entities (branching and enum, worst when most entities idle), repeated passes over the same entities (one job per state), job overhead growing with the number of states, and reactive systems woken because read-write access bumps versions (DOD-25).
- Do not apply when: none.
- Backends: all backends; Burst-compiled IJobEntity for the generated loops; Entities 6.6.0.
- Mechanism: enabled bits are stored per archetype as one `v128` per component per chunk next to a per-chunk count of disabled entities, which classifies whole chunks without scanning; the generated job runs a dense loop when no mask is needed, iterates contiguous enabled ranges when the mask has 4 or fewer edges (mask XOR its shift), and otherwise tests entities bit by bit; all three paths are emitted for every IJobEntity.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Entities 6.6.0, all backends | E1 | B16-F03 | each independent tag doubles the possible archetypes; docs: enableables for frequent or unpredictable flips, tags for rare long-lived state |
  | Entities 6.6.0, all backends | E4, E1 | B16-F05 | `ArchetypeChunkData.cs` storage (128-bit enabled mask and disabled count per component per chunk; change versions as one `uint` per type per chunk); fast paths for all-enabled and all-disabled chunks; enableable docs |
  | Burst IJobEntity, Entities 6.6.0 generators | E4 | B16-F06 | `JobEntityIndentedTextWriterExtensions.cs` lines 117-120 and `JobEntityDescriptionSourceFactory.cs:13`: three loops chosen per chunk by edge count; whether Burst vectorizes the dense or range loop depends on the body (E0) |
  | Entities 6.6.0, all backends | E1 | B16-F18 | `state-machine.md`: per-state clustering, per-state branching and a per-FSM enum mapped to their costs; the single-job enum the simplest |
  | Entities 1.4.3 sample (Unity 6000.2.10f1) | E1 | B16-F22 | HelloCube StateChange: value, tag-through-ECB and enableable modes timed by an Editor-only Profiler module with forced completes; no numbers published; not run on 6.6 |

- Conflicts: B16-F18's single-job enum against the table-per-state design of DOD-08; settled by conditions (Conflicts).
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:9 (agrees: avoid add and remove every frame; fixes.md: jobs-burst-dots/ecs-systems.md L— gap lists enableable components as unverified, which B16-F03 and B16-F05 back); new file knowledge/jobs-burst-dots/ecs-chunk-design.md.
- Verify: the HelloCube StateChange modes timed in a 6.6 release player on the i7-5930K (B16-F22 publishes no numbers and times only in the Editor).

### DOD-24: Batch structural changes: whole-query overloads, `ComponentTypeSet`, creation from the final archetype, and sync points grouped in one place
- Class: default (Entities)
- Rule: Structural changes (create, destroy, add or remove a component, set a shared value) are fine in the dozens or hundreds per frame and add up in the thousands, so batch them. Add or remove several types at once with the `ComponentTypeSet` overloads (one move instead of one per type). Change all matching entities with the `EntityQuery` overloads: when the old and new archetypes are layout-compatible (tags, shared values; same capacity and same non-zero-size types) whole chunks are relabelled in place without copying any entity, which is where most of the gap in the doc figures below comes from; adding a component with data always copies, in batches. Create entities from their final archetype or a prefab with one batched call (`Instantiate(Entity, NativeArray<Entity>)`, an `EntityArchetype`) instead of adding components one by one: every intermediate archetype is created, kept for the rest of the run and matched against every query. Every `EntityManager` structural change is a sync point that waits for all scheduled jobs, so even one at a bad point idles the workers: group them in ECB systems (BURST-33). Enabling a disabled enableable component is the cheapest toggle (DOD-23). Order arrays of entities by chunk. Query chunk caches are rebuilt lazily when matching archetypes gain or lose chunks, so worlds that keep allocating and freeing chunks or creating archetypes pay that every frame; steady-state worlds do not.
- Do not apply when: baked entities, which already have their final archetype; a few changes per frame at a point where no jobs are running.
- Backends: all backends; Entities 6.6.0.
- Mechanism: an archetype change copies the entity's components into a chunk of the new archetype and swap-removes it from the old one; `ChangeArchetypeInPlace` relabels a whole chunk when `ChunkDataUtility.AreLayoutCompatible` holds; partial chunks under enableable filtering move in contiguous ranges; a new archetype is tested against every query with a bloom-filter fast reject.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Entities 6.6.0, all backends | E0, E1, E4 | B13-F23 | 6.6 `optimize-structural-changes.md`, adding one component to one million entities, hardware not stated: enabling a disabled enableable 0.03 ms; `EntityManager` with a query 3.5 ms, with a `NativeArray<Entity>` 35 ms; ECB with a query captured at playback 3.5 ms, with a `NativeArray` 35 ms, from `IJobChunk` 17 ms, from `IJobEntity` one entity at a time 170 ms; sync points and permanent archetypes from the sync-point and archetype pages; overloads verified in `EntityManager.cs` |
  | Entities 6.6.0, all backends | E4 | B16-F12 | `EntityComponentStoreChangeArchetype.cs` lines 719-737 and `AreLayoutCompatible` around line 771: in-place relabelling for whole-chunk changes |
  | Entities 6.6.0, all backends | E1 | B16-F15 | `concepts-archetypes.md`, `performance-chunk-allocations.md`, `optimize-structural-changes.md`: create from the final archetype, in batches |
  | Entities 6.6.0, all backends | E4 | B16-F09 | `EntityQuery.cs` around line 2062, `EntityQueryManager.cs` around line 1588: lazy chunk-cache rebuild; every new archetype matched against all queries |

- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:8-10 (agrees; extends with the batch APIs, in-place relabelling, sync points and the doc figures); knowledge/jobs-burst-dots/ecs-systems.md:29 (fixes.md: jobs-burst-dots/ecs-systems.md L29 is unverified: holds for batched creation and destruction; B13-F23 and B16-F15 back it).
- Verify: the doc figures in a 6.6 release player on the i7-5930K (the docs name no hardware).
- Also relevant: BURST-33 (recording and playing back EntityCommandBuffers).

### DOD-25: Treat change filters as per-chunk hints; keep read-write access to what a system really writes so reactive systems stay quiet
- Class: default (Entities)
- Rule: A change filter passes a whole chunk when the chunk's version for at least one listed type (at most two; OR, not AND) is newer than the system's last run; it says nothing about which entities changed or whether values changed, and any read-write access bumps the version even without a write (`GetSingletonRW` bumps it, `GetSingleton` does not). Request read-only access wherever possible; split rarely written fields into their own component so writers of the hot fields do not wake readers of the cold ones; in an IJobEntity with `IJobEntityChunkBeginEnd`, return false from `OnChunkBegin` to skip a chunk before its read-write pointers are fetched, so its version is not bumped. Never call another system's `Update()` by hand: it breaks the version bookkeeping. Filters pay only when few chunks change per frame; with one changed entity in every chunk they filter nothing.
- Do not apply when: systems without change filters downstream (the bump then costs nothing).
- Backends: all backends; Entities 6.6.0.
- Mechanism: one `uint` version per component per chunk; fetching a read-write pointer (`GetComponentDataWithTypeRW`) writes the current global system version; the compare is a wrap-safe subtraction.
- Evidence: Entities E4, E1 B16-F08 (`EntityQueryFilter.cs` `ChangedFilter` capacity 2; `EntityQueryManager.cs:1373` `ChunkMatchesFilter`; generated IJobEntity calls `OnChunkBegin` before `GetRequiredComponentDataPtrRW`; filter, version-number, data-granularity and singleton docs).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:16 (agrees: declare access precisely; extends: why read-write access wakes other systems); fixes.md: jobs-burst-dots/ecs-systems.md L— gap (lists change filters as unverified; B16-F08 backs it).
- Verify: none.
- Also relevant: B13-F20 (homed in burst-jobs, BURST-36) for lookup writes stamping chunk versions.

### DOD-26: Keep random lookups by `Entity` to what relationships need: each is a chain of dependent loads
- Class: conditional (lookups per frame and how scattered their targets are)
- Rule: Prefer query iteration and limit random access by `Entity` (`ComponentLookup<T>`, `BufferLookup<T>`, `EntityStorageInfoLookup`, `SystemAPI.GetComponent<T>(Entity)`) to relationships that need it (a monster chasing a villager): one lookup is nothing, dozens to hundreds per frame are probably fine, thousands to tens of thousands may be a problem. Use read-only lookups where the job only reads (BURST-36), and when building a list of entities to process, sort it by chunk so the lookups become near-sequential. The 6.6 `performance-sync-points.md` page still names the removed `GetComponentDataFromEntity`; the current type is `ComponentLookup<T>`.
- Do not apply when: none.
- Backends: all backends and Burst; Entities 6.6.0.
- Mechanism: a read goes through `EntityComponentStore.GetComponentDataWithTypeRO`: entity index to block pointer in the global entity store (a `SharedStatic`), the block's allocated bitmask, the `EntityInChunk` record, the chunk's archetype and the component's offset (a per-lookup `LookupCache` remembers the last archetype), then the data; several loads depend on each other, so their misses serialize.
- Evidence: Entities E0, E4, E1 B13-F25 (article; `EntityComponentStore.cs`, `EntityComponentStoreEntities.cs`, `ComponentLookup.cs`; `systems-looking-up-data.md`).
- Conflicts: none.
- Knowledge target: knowledge/memory-layout/data-oriented-pipeline.md:8 (agrees: following a link is a random lookup); fixes.md: jobs-burst-dots/ecs-systems.md L— gap (lists the random-access cost of `ComponentLookup` as unverified; B13-F25 backs it).
- Verify: a timing of lookups per frame against scatter on the i7-5930K (the article's thresholds are estimates).

### DOD-27: Count each Entities system's fixed per-update cost; stop idle systems with `RequireForUpdate` or `Enabled`, not by removing components
- Class: default (Entities)
- Rule: Every system pays a fixed cost per update, whether or not any entity matches: copying type handles, updating lookups and combining its `Dependency`, so many tiny systems add up. Prefer ISystem with Burst over SystemBase. Put a cheap check at the top of `OnUpdate` for systems that usually run, and keep `[RequireMatchingQueriesForUpdate]` for systems that rarely run (it still evaluates its queries every frame). Stop a system's work with `RequireForUpdate` or `Enabled = false` rather than by removing a component from all entities. Place systems that make structural changes next to each other so they share one sync point, unless the first one schedules jobs. Merging systems trades this overhead against clarity and dependency granularity (CONC-23).
- Do not apply when: a few systems in one world.
- Backends: all backends; Entities 6.6.0.
- Mechanism: per-system overhead is independent of entity count; a structural-change sync point completes all outstanding jobs, so a second one right after has nothing left to wait for.
- Evidence: Entities E1 B16-F16 (`systems-optimizing.md`, `systems-comparison.md`, `performance-sync-points.md`, `systems-isystem.md`).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:14 (agrees: ISystem with `[BurstCompile]`; extends: per-system cost and how to idle systems).
- Verify: the per-system cost in a 6.6 release player on the i7-5930K (the docs give no figure).
- Also relevant: B13-F17 (homed in concurrency, CONC-23) for dependency granularity.

### DOD-28: Do not write managed components in Entities 6.6; reference Unity objects through `UnityObjectRef<T>` and read its `Value` outside inner loops
- Class: default (Entities)
- Rule: Managed `IComponentData` and managed shared components are deprecated in Entities 6.6 (analyzer EA0017): reference Unity objects with `UnityObjectRef<T>` fields, strings with `FixedString` types, and managed collections with dynamic buffers or blob assets. `UnityObjectRef<T>.Value` resolves the stored `EntityId` through `Resources.EntityIdToObject` on every access, a managed engine call that Burst cannot compile: read it on the main thread and outside inner loops, and keep the hot simulation data unmanaged so Burst jobs never need it. `UnityObjectRef<T>` is not supported inside blob data.
- Do not apply when: none.
- Backends: main-thread managed code (Mono, IL2CPP); Entities 6.6.0.
- Mechanism: the reference stores an `EntityId`; each `Value` read is a lookup through the engine's object table.
- Evidence: Entities E1, E4 B16-F20 (upgrade guide, `reference-unity-objects.md`; `Serialization/UnityObjectRef.cs` around line 431; keeping `Value` out of inner loops is the research's inference from the per-access lookup, E0).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-dots.md:20 ("may be phased out": outdated for 6.6, see New errors); knowledge/jobs-burst-dots/ecs-systems.md:28 (agrees on `UnityObjectRef` fields; missing: the per-access lookup and that Burst cannot compile it).
- Verify: the cost of one `UnityObjectRef<T>.Value` read in a release player (not measured).

## Conflicts

- Size of the update-manager gain (DOD-01): Z762-F01 reports the manager about 2x faster (2019.4 Development players, movers doing three to four engine calls each); Z094-F04 measured 20-80x for empty or trivial updates (6.6 release players, i7-5930K). Settled: the per-behaviour dispatch cost has the same order in both (about 210-280 ns against 95-200 ns), and the relative gain follows how much other work each object does.
- Dynamic buffer growth (DOD-20): the 6.6 buffer docs say a buffer grows by one element; B16-F14 read `BufferHeader.EnsureCapacity` (the maximum of 8, twice the capacity and the request). Settled by the source (E4); the doc text is wrong.
- State representation (DOD-08, DOD-23): B16-F18 (Unity's 6.6 state-machine page) calls one job over an enum the simplest and asks to profile anything else; I02-F11 and I02-F12 recommend one table per state. Settled by the conditions both state: tables (or tags) for states that are rare relative to the population or expensive per state, an enum when every entity is touched each frame, enableable components for frequent toggles in Entities.

## Dropped

None.

## Re-home

None.

## New errors

- knowledge/jobs-burst-dots/ecs-dots.md:20 ("Reference managed objects through `UnityObjectRef` fields, not managed components (less efficient, may be phased out)"): outdated for 6.6. Managed `IComponentData` and managed shared components are deprecated in Entities 6.6 (analyzer EA0017); also missing that `UnityObjectRef<T>.Value` is a managed lookup on every access and cannot be Burst-compiled. Findings B16-F20 (E1, E4), B16-F04 (E1). fixes.md has only the L1 entry for this file.
- fixes.md entries marked unverified that findings here now back, so they can drop "Unverified": jobs-burst-dots/ecs-systems.md L1 (verify the 128-entity cap: B16-F01, E4); jobs-burst-dots/ecs-systems.md L29 (holds for batched creation and destruction: B13-F23, B16-F15); jobs-burst-dots/ecs-systems.md L— gap (enableable components B16-F03 and B16-F05; shared-component fragmentation B16-F02 and B16-F04; change filters B16-F08; `ComponentLookup` random-access cost B13-F25; ECB playback B16-F13, homed in burst-jobs); algorithms/cache-friendly-layout.md L3 (working set rather than item count: I02-F01, E2); design/patterns-architecture.md L4 (conditions instead of "thousands+": Z094-F09, E1, with Z094-F04, E5).
- Unity 6.6 Entities documentation (not knowledge/): `performance-sync-points.md` still names the removed `GetComponentDataFromEntity` (B13-F25); the dynamic buffer pages say buffers grow by one element, while the source doubles (B16-F14).

## Coverage

Findings tagged dod but homed in another topic (research/merged/homes.md; appended by merge-coverage.cjs):

- algorithms-collections: B13-F06, I02-F21, I02-F22, I02-F25, I02-F30
- allocation-gc: I02-F07, I02-F09, I02-F10, M02-F11
- burst-jobs: A09-F15
- compiler: I02-F31
- concurrency: B13-F17, B13-F21, I02-F16, I02-F17
- loops: B13-F07, B15-F14, I02-F20, Z483-F06
- memory-layout: C02-F30, C11-F12, I01-F10, I01-F13, I01-F16, I02-F14, I02-F19, I02-F27, K07-F13, M01-F05, Z483-F05, Z793-F03
- simd: E07-F24, G14-F08, I11-F09
- unity-compat: A10-F08
