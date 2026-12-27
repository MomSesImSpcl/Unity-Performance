# Loops over many things: every frame, large arrays, lists, grids

Read this whole page before you write the code. For hot paths (frame loop, combat resolution, network send/receive, high-QPS endpoints, bulk data processing): managers that update all enemies, units, projectiles or effects; tile and cell grids; area damage and nearest-target searches; inventory, stat and quest refreshes; sorting and top-K lists; any lookup, check or calculation that repeats in `Update`, `FixedUpdate` or `LateUpdate`. On cold paths, write whatever is clearest. Picking the right data structure and complexity the first time is free; fixing a wrong one later costs ten times as much.

## Burst or a managed loop

- **Only numbers, many elements** (grids, simulations, positions of a crowd, mesh or image data): write a Burst job or a direct Burst call instead of a managed loop: [heavy calculations](burst-jobs.md), which also says which form fits small amounts of work. Burst can vectorize such loops, hoists invariant arithmetic and splits a loop per invariant mode test; Unity's Mono applies no loop transforms, and neither Mono nor IL2CPP vectorized a `float` sum (Windows x64 players). Burst code cannot use managed objects.
- **Components, classes, `List<T>`, strings, or a project without Burst**: a managed loop with the rules below.
- **What holds in Burst too**: [Do less work first](#do-less-work-first) and [copying values into locals](#before-the-loop-copy-values-into-locals). The crossovers (A2) and the dirty-list figures (A5) are from managed code; A2 and the early exits name what differs in Burst. [Arrays, lists and spans](#arrays-lists-and-spans) and [In the loop body](#in-the-loop-body) are for managed loops, and a bullet names Burst where it differs; the full Burst loop rules are in [heavy calculations](burst-jobs.md#simd-loops-that-burst-can-vectorize).

## Do less work first

Usually the largest gain at scale: it changes how the cost grows with input size. The numbers A1 to A12 are for reviews, which can cite them. The list is a floor, not a ceiling: whenever you meet heavy computation, you must model it yourself and look for better solutions beyond the list ([review method](../workflows/perf-review-method.md)).

### Cost of the whole thing

- **[HARD RULE] Compute complexity × frequency together**: an O(N) call inside a per-frame path costs O(N) × the frame rate per second (for example O(60N) at 60 FPS). What a review looks at is the triple product "per-call complexity × call frequency × upper bound of N." If any of the three is unclear, ask before merging.
- **Count the whole call chain (A12)**: a heavy function's single-call cost hides a multiplier when refreshes nest (A calls B, B ends by calling C, and C runs A again inside): one user action actually runs the heavy function 5–8 times. Audit with "one user action" as the unit: trace every entry point and nesting relationship of the heavy function and compute the total execution count for one action. The fix is to converge the cascading refresh onto a single entry point (dirty-flag driven) so one action executes it at most once.
- **Hard rule for helper structures**: auxiliary structures introduced by an algorithmic optimization (index dictionaries, cache tables, heaps) must be pre-allocated, reused, and capped. You may not fix an "O(n²) problem" by creating a "new Dictionary every frame" problem — accept on both columns, time and GC Alloc.

### Lookups and pairs inside the loop

- **[HARD RULE] No hidden O(N) inside loops**: `list.Contains` / `Remove(item)`, string `Find`, `table.remove(t,1)` (Lua head removal), `vector::erase` in the middle — inside a loop these are O(N²). Fixes: switch to a hash/set, mark in bulk then compact once, or swap-remove (when order doesn't matter).
- **Pairing or looking up in a second list (A1)**: iterating all of b for each a is O(n²) and collapses as soon as the scale grows. Build a Dictionary/HashSet index on one side, dropping to O(n). Struct keys (here and in A2) need `IEquatable<T>` plus `Equals(object)` and `GetHashCode` overrides: without them Unity 6.6's default `ValueType.Equals`/`GetHashCode` box fields into a new `object[]` on Mono and IL2CPP, and a key without `IEquatable<T>` boxes the argument for every hash-matching entry. Pre-allocate and reuse the index container.
- **Membership test (A2)**: `List.Contains`, `Find` or `IndexOf` on a hot path is an O(n) linear scan × the number of calls. Switch to HashSet/Dictionary above the crossover; below it the scan is faster. The crossover depends on key type, backend and misses (Windows x64 players; [crossovers](lookups.md#dictionary-or-a-scan)):
  - Managed code, `int` keys: up to 16-24 entries on Mono and 32-64 on IL2CPP Master when every lookup hits, 12-16 on both at 50% misses, about 8-12 on Mono and 8 on IL2CPP Master when all miss.
  - Managed code, string keys: on Mono the default `Dictionary` won from 2 entries against a `==` scan (a scan with a length check plus `CompareOrdinal` won up to about 4, 2 at all misses, 8 for hits); on IL2CPP Master a `==` scan won up to about 8 keys for hits and about 4 with misses.
  - Burst: use a hash map already from 4 entries: `NativeHashMap<int,int>` beat an early-exit `NativeArray` scan from there on, for hits and at 50% misses (`Run()`, safety checks off).
  - Missing-key lookups move it down. `HashSet<T>` makes two interface calls per probe on Mono and IL2CPP whatever the key type. Where the data has to stay sorted anyway: a hand binary search ([sorted data](lookups.md#sorted-data)).
- **Reverse the iteration direction (A9)**: calling a predicate once for every x against all y runs it n×m times. Precompute the feasible set once into a HashSet or bitset, then the x side is an O(1) lookup; mark the feasible set dirty and recompute when the source data changes.
- **Sets of small integers (A10)** (hand cards, slots, index markers, domain ≤64): a bitset instead of a List or HashSet, which cost allocation and hashing. Use `ulong` bit operations for intersection/union/difference/containment — all O(1), zero allocation (use `uint` for a domain ≤32 to halve storage: on x64 Mono and IL2CPP it costs no time against `ulong`, ARM64 not measured; for larger domains a `ulong[]` or the Collections package's `NativeBitArray` or `UnsafeBitArray`: `Span<ulong>` is a ref struct and cannot be stored in a field). Visit the set bits, never every position: [bitset iteration](bit-operations.md#bitset-iteration).

### Results that can be reused

- **[HARD RULE] No recomputing invariants on hot paths**: hoist calls whose result doesn't change (`GetComponent`, config table lookups, `strlen`-style length queries) out of the loop; for values invariant across frames, use a cache plus a [dirty flag](timers-events.md#dirty-flag-recompute-once-after-many-changes).
- **Same result several times in one frame (A4)** (repeated `GetComponent`, repeated sorting, repeated distance computation): cache within the frame (a local variable or a frame-number stamp); pass the result down the call chain instead of each site computing its own.
- **Invariant result recomputed every frame (A3)** (paths, stat totals, strings, layout): cache + dirty flag: if the inputs haven't changed, use last time's result. Invalidate on events; don't poll and compare. That nothing else changes the source must be proven by auditing the full call surface, or the cache gets an explicit invalidation API.
- **Small change, full refresh (A5)** (one item changes, the whole inventory refreshes): process only what changed, with a dirty list of changed indices or events carrying the change set. Which way is faster depends on the share of changed elements and the work per element ([numbers](../../numbers/loops.md#dirty-lists)):
  - Expensive work per element (33-183 ns in the test): the dirty list won at every fraction below 100%.
  - Cheap work (one multiply-add): the dirty list won at 1% changed, and at 10% while the data fits the cache. Recomputing everything won from 10% changed over a DRAM-sized array and from 50% in cache.
  - A per-element dirty flag scanned every frame never won clearly. Not measured: IL2CPP Release, a flag read on demand, changes in index order, Burst (Windows x64 players).
- **Identical content rebuilt (A7)** (same-argument strings, same result sets, same queries): a result dedup table (key → cache), reused on hit — with a capacity cap and an invalidation policy.
- **Polling a low-frequency event (A8)** (checking "is the quest done" every frame): switch to event/callback driven; where polling is unavoidable, lower the rate (a 0.2–0.5 s tick).
- **Heavy search (A11)** (backtracking, exhaustive), re-run independently from multiple entry points: memoize subproblem results and prune with upper/lower bounds; hang the overall result cache off the single choke point where the data is modified (funnel all inserts/updates/deletes through one entry) so multiple callers share one result.
- **[DEFAULT] Think in amortized terms**: a one-time large cost can be amortized (pre-sort to enable binary search, pre-build an index to enable O(1) lookup); write the amortized cost into a comment (when it's rebuilt, who triggers it).

### Sorting and picking the best

- **[DEFAULT] Sorting on a hot path with growable N must be justified**: full per-frame sorting is rejected; switch to incremental maintenance (insertion sort is O(N) on nearly-sorted data, that is while the number of out-of-order pairs stays O(N); bucket/radix by key distribution, radix only for fixed-width integer keys and with a reused scratch buffer, an allocation to budget; or maintain only a top-K heap).
- **Maximum or top K instead of a full sort (A6)**: top-1 is a linear scan; top-K uses a heap when K is much smaller than N, and an unordered top-K can use O(n) selection (quickselect or introselect) instead.
- **Where you do sort**: pass a cached `Comparison<T>`, which allocates nothing. The parameterless and `IComparer<T>` overloads of `Array.Sort` and `List<T>.Sort` allocate a delegate per call, and `OrderBy` allocates a whole LINQ pipeline ([sort costs](lookups.md#sorting)).

### Early exits and distances

- **[DEFAULT] Design early-outs and pruning explicitly**: break as soon as you find it; spatial queries do a coarse pass first (grid / bounding box / squared distance) then the precise computation. In Burst a search loop with an early exit vectorizes only when LLVM sees the memory size and a constant maximum bound; otherwise it stays scalar and needs multi-vector compares with `math.any` ([early exits](burst-jobs.md#simd-loops-that-burst-can-vectorize)).
- **[DEFAULT] Compare squared distances**: `sqrMagnitude`, never `sqrt`/`magnitude`, on hot paths (`math.lengthsq`/`math.distancesq` in Burst). `sqrt` is one hardware instruction but slower than a multiply. Squared `int` deltas overflow above 46,340 and float precision drops at large magnitudes. This covers comparisons only: normalization and falloff still need the true length. Normalizing still needs `sqrt`, or `math.rsqrt` in Burst: a hardware estimate only under `FloatMode.Fast` on x64, a square root plus a divide otherwise and on ARM64.

## Arrays, lists and spans

For managed loops on Mono and IL2CPP; two bullets name Burst.

- **In hot loops iterate an array or your own array plus count** (`for` and `foreach` over a local array give the same code). A `List<T>` costs a call per element (`get_Item` in `for`, `Enumerator.MoveNext` in `foreach`) on Mono and in IL2CPP Release, while IL2CPP Master inlines both and keeps their checks (Windows x64 players). Against an array loop an `int` sum over a `List<int>` with `for` took at least 3.5x as long on Mono and in IL2CPP Release and 1.35-1.5x in Master ([numbers](../../numbers/loops.md#iterating-collections)). NDK clang at `-O2` without LTO also calls per element (Android Master ThinLTO not checked).
- **Where a `List<T>` stays**: `for` with `Count` in a local (4-11% faster on Mono, IL2CPP Master and Release); `foreach` over the list was slower than `for` on every backend in the same test.
- **Never widen a collection to `IEnumerable<T>` or `IList<T>` before iterating on a hot path**: `foreach` over List/Dictionary/HashSet allocates nothing, but the struct enumerator boxes once upcast to an interface reference, and `IList<int>` and `IEnumerable<int>` loops took more than 7x as long as the array loop. An `IReadOnlyList<T>` property that such a loop reads by index costs an interface call per element too: give the hot caller the `List<T>` or array ([numbers](../../numbers/ui.md#ugui-scrolling-lists)).
- **Write the loop by hand**: no LINQ on hot paths ([LINQ and iterators](linq-foreach.md)); a 2-stage struct-functor pipeline with force-inlined members still cost 2-8x a hand loop on Mono and IL2CPP.
- **Over a `Span<T>`** use `foreach`: faster than a span index loop on Mono and in IL2CPP Master, where it also beat the `int[]` loop (an `int` sum; [numbers](../../numbers/loops.md#iterating-collections)). On Mono a span index loop is slower than an array loop, so prefer the array or pointers in Mono-only hot loops ([spans](managed-loops.md#spans)).
- **Native containers in Burst**: `foreach` inlines fully.
- **Grids**: a flat `T[]` indexed `row * width + col`, with the row offset in a local, instead of `T[,]` ([array shapes](data-layout.md#grids-2d-arrays-and-sparse-data)).
- **One array per field (SoA)**: the gain depends on the backend, the fields per pass and the threads. Particles with 6 hot fields, one thread, Windows x64 players: in Burst SoA was 1.4-4.5x faster than an array of structs for a pass over all fields and 3-20x for a pass over 1 or 2 fields. In managed loops, against a struct that holds only the hot fields, SoA was 1.2-1.9x slower for a pass over all fields; for a pass over 1 or 2 fields it was at most 2.3x faster on IL2CPP and never faster on Mono ([per backend and fields used](aos-soa.md#per-backend-and-fields-used)).

## Before the loop: copy values into locals

For managed loops and Burst.

- **[HARD RULE]** Before a hot loop, copy instance fields, statics, field-held arrays and their counts, and values read through `ref`, `in` or pointers into locals; keep sums, counters, output cursors and found flags in locals and write them back once after the loop; take SoA member spans once per loop, not a property per element (10-30 times slower on Mono and IL2CPP). Do this only when nothing (another thread, a called method, an aliasing store) changes those values during the loop.
- Unity's x64 Mono JIT hoists nothing and reloads fields, statics, field-held arrays and `Length` every iteration; IL2CPP MSVC store loops reload a field array and `Length` each iteration (its read loops already hoist them); Burst does not hoist a conditional load through a `ref` or pointer parameter, nor keep a conditionally written pointer target in a register.
- On Mono a static field of a class with an explicit static constructor also keeps an init check inside the loop: [static fields](method-calls.md#static-fields-on-mono).

## In the loop body

For managed loops; a bullet names Burst where it differs.

### Mode tests, division, sums, vectors

- **Mode test that does not change during the loop** (`bool`, `switch`): where it matters, write one loop per mode. With one `int` add as the body that ran about 1.2x faster on Mono and IL2CPP, with a square-and-add body 1.14x on Mono and no faster on IL2CPP ([more](managed-loops.md#one-loop-per-mode)). Burst does it itself.
- **`%` and `/` by a run-time value**: a hardware divide per element on every backend. Wrap a ring index with `idx++; if (idx == n) idx = 0;` (5.5-8.4x faster on a Haswell-E core), keep a modular sum with a conditional subtract (3.4-6.5x) or in a `long` reduced once after the loop (10-16x); newer cores divide faster, so the ratios shrink there. Constant 32-bit divisors are cheap on Mono and IL2CPP, 64-bit ones not on Mono: [division](division.md).
- **`float` sums**: one accumulator is one loop-carried chain, and neither Mono nor IL2CPP splits it (Windows x64 players). Sum into 2 or 4 local accumulators and combine them pairwise after the loop: about 2x faster with 2, at least 2.5x with 4. The last bits of the result change with the accumulator count. In Burst: several `float4` accumulators or `FloatMode.Fast` ([reductions](burst-jobs.md#simd-loops-that-burst-can-vectorize)). Other hand unrolling: [not by default](managed-loops.md#unrolling).
- **`Vector3` arithmetic**: copy the element into a local and build the result with the constructor: `var v = a[i]; b[i] = new Vector3(v.x * 5f, v.y * 5f, v.z * 5f);`. It was 1.3-1.5x faster than the operators on IL2CPP and the only form not slower than them on either backend, except a single multiply on Mono (4% slower; Windows x64 players). Expanding a chain of operators into one expression changes the last bits of some results on Mono. In Burst: [x, y and z as separate arrays](burst-jobs.md#simd-loops-that-burst-can-vectorize). [Mono-only loops](managed-loops.md#vector3-operators).
- **Decaying `float` values** (filters, damping, audio) never round to zero on their own and get stuck at a slow subnormal: snap them to zero first ([subnormal floats in decaying loops](../networking/float-determinism.md)).

### Calls, branches, failures

- **Small helper methods**: Mono inlines plain methods only up to 20 IL bytes. `[MethodImpl(MethodImplOptions.AggressiveInlining)]` lifts that, but not for methods with exception handlers, virtual calls, `stackalloc`, or a `throw new` of a non-corlib exception: move that throw into a separate `NoInlining` method of the same class. [IL2CPP, Burst and throw helpers](method-calls.md).
- **Virtual and interface calls**: Unity 6.6 Mono and IL2CPP keep a virtual call even when the exact type is known, and `sealed` does not change that. In the loop call a non-virtual method, an interface method through the class type that implements it implicitly, or a method of a struct type argument (`where T : struct, IOp`; on IL2CPP only under Code Generation = OptimizeSpeed, the default, and up to a generic depth of 6). Burst has no managed virtual calls: the struct type argument is its pattern. A 2-stage pipeline of such structs still cost 2-8x a hand loop on Mono and IL2CPP, so use one to replace an interface call, not to chain steps: [code](method-calls.md#virtual-and-interface-calls).
- **Math calls on Mono**: `MathF.*`, `Math.Abs(float)`, `Mathf.Abs`, `Mathf.Approximately`, `Mathf`'s trigonometry and native calls such as `Quaternion.Euler`, `Slerp`, `LookRotation`, `Matrix4x4.inverse`, `TRS` and `Bounds.Contains` never inline there; the timed ones cost about 19 to 120 ns per call. Keep these out of Mono hot loops, write your own `AggressiveInlining` helpers, or move the loop to Burst. [Which ones](method-calls.md#math-calls-that-never-inline-on-mono).
- **Unpredictable branches**: pre-sort or bucket the data so similar elements are processed consecutively, when that cost is paid back by the work it speeds up. Hand-written bit tricks for abs, min, max and sign pay only on Mono with unpredictable data. In Burst keep the loop body branch-free or use `math.select`. More: [branches](branches.md).
- **Failures**: no `throw` as control flow; use the `TryXxx` form. A throw caught one frame up cost at least 3.5 µs, `int.TryParse` about 0.1 µs; in Burst a `throw` aborts the player ([exceptions](method-calls.md#exceptions)).

## Open only if

- you want to go through a hot path layer by layer, or decide what to improve first: [optimization ladder L0 to L5](optimization-ladder.md)
- a managed loop is among your hottest code and Burst cannot take it (bounds checks, spans, unrolling, what Mono, MSVC and NDK clang do with a loop): [managed loops](managed-loops.md)
- you divide, use `%`, `math.rcp` or `math.rsqrt` per element: [division](division.md)
- the loop calls helpers, interface or virtual methods, or methods that can throw: [method calls](method-calls.md)
- the loop has random branches, or you write `min`, `max`, `clamp` or Burst's `Hint`: [branches](branches.md)
- you count, scan or iterate bits, or use a small lookup table: [bit operations](bit-operations.md)
