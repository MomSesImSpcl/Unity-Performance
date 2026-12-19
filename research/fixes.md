# Fix list for existing knowledge (rules phase input)

Status: done

One section per knowledge file that needs a fix, sorted by path, then the open conflicts, then errors that no existing file covers. Line numbers and quotes are from `origin/main` at 3a16532 (the commit the audit read; `knowledge/` and `rules/` on this branch are identical to it). Rule PRs are made later from `origin/main`; this file edits nothing in `knowledge/`.

- Sources: `HANDOFF.md` section "Errors found in existing knowledge" (every entry, including the later Z762, Z771 (partial and continuation), Z782, Z386 (unblocked rows), Z792 (27b), Z790 (27a) and probe batch V01, V02, V03, V04, V05, V06, V07, V08, V09, V10, V11, V12, V13, V14, V15 and V16 entries), the per-file "Issues:" lists in `audit.md`, and every knowledge target, knowledge contradiction and conflict in `merged/loops.md` and `merged/numerics.md` (2026-12-12), and the topic merges' New errors (`merged/*.md`: the HANDOFF "Merge" entries for unity-compat, measurement, concurrency, strings-serialization, compiler, allocation-gc, algorithms-collections, interop-unsafe, csharp-general, burst-jobs, dod and simd, the Strings addendum, and the memory-layout and cpu-architecture New errors in the State paragraph), and the HANDOFF "Phase 2 T1" to "T4" timing entries (2026-12-13, folded into existing entries plus new entries data-structure-selection.md L12, L14 and optimization-ladder.md L9), and the HANDOFF build-pass entries "Build pass Z790 probes" and "Build pass Z821" (2026-12-17, folded into existing entries plus the new entry inlining.md L8 "The cost of calling a small function"), and the HANDOFF "Timing pass T3, Z809" entry (2026-12-17, folded into data-structure-selection.md L12), and the HANDOFF build-pass entries "Build pass Z792 probes" and "Build pass Z804" (2026-12-17, folded into existing entries plus the new entry web.md L17 "Less exception code and fewer runtime checks"), and the HANDOFF "Timing pass T5, Z804" entry (2026-12-17, folded into devirtualization.md L13 and library-selection.md L8), and the HANDOFF "Timing pass T4, Z793" entry (2026-12-17, folded into aos-to-soa.md L20 and optimization-ladder.md L9). Each entry from a topic merge names its merged candidate at the end of its Findings line, for example "(COMP-12)". Where a later finding backs an audit claim, the entry cites it and keeps "Unverified" only for the unbacked part. Errors in research files that touch no knowledge file (Z782's harness label, Z386's discovered-source line, the LOOPS-26 Web condition already fixed in `merged/loops.md`, the simd merge's NUMERICS-29 and numerics Coverage items already fixed in the pilot files) are not listed, nor are errors in Unity's own documentation (the Entities sync-point and buffer-growth pages, the Manual's `movemask_ps` example, the G14-F03 Burst bug). Audit issues that are only form (missing Sources line, heading level or numbering, hash-locked lines, duplicates or overlaps, labels, budget) are not listed. Audit claims no finding backs are marked "Unverified:" and their Findings line says so.
- Kinds: wrong, outdated for 6.6, missing condition, missing backend split, gap, stale: line gone, stale: already fixed. Evidence levels are copied from each finding's Evidence line (E0 to E5, see `README.md`); none were raised.
- Finding-to-finding corrections recorded in `HANDOFF.md` (for example A07-F08 corrected by F05, A15-F04 by D17 and Z016) are applied inside the entries that rely on them and are not repeated as entries.
- Mono timings: HANDOFF line 224 warns that the Editor's command-line Mono is 32-bit x86; Mono numbers taken with it may not hold for x64 players. Entries copy each finding's stated runtime; check it before a number goes into a rule.
- Entries marked "(Extra: ...)" were not in HANDOFF or the audit; they were noticed while reading a cited finding.
- Hash-locked lines: most knowledge lines are recorded in `evals/content-preservation.json`; a reworded line needs its hash replaced in the same PR (see `audit.md` contentPreservation).

Files with fixes: 150. Entries by kind: wrong 107, outdated for 6.6 29, missing condition 320, missing backend split 48, gap 116, stale: line gone 1, stale: already fixed 2 (623 in all).

## knowledge/algorithms/antipatterns-a1-a6.md

- L9 "Build a Dictionary/HashSet index on one side, dropping to O(n)" — **missing condition**
  - Fix: Applies to A1 and A2 (L10). Struct keys need `IEquatable<T>` plus `Equals(object)` and `GetHashCode` overrides. Without them, Unity 6.6's default `ValueType.Equals`/`GetHashCode` box fields into a new `object[]` on Mono and IL2CPP, and a key without `IEquatable<T>` boxes the argument for every hash-matching entry.
  - Findings: D01-F09 (E4), refined by D12-F03 (E1, E4)
- L10 "Switch to HashSet/Dictionary above n ≈ 16; or maintain sorted order and binary-search" — **missing condition**
  - Closed (except the unverified clause): applied in PR #47 (59c7426); origin/main at 24762d8 L10 reads "Switch to HashSet/Dictionary above the crossover, which depends on key type and backend: on Mono x64 an `int` scan beat `Dictionary<int,int>` up to about 12 entries", so this line needs no further change for the measured part; the quote above is from ea77fae. The audit clause (comparer and cache residency move the crossover) is not applied: unverified.
  - Fix: Line and quote from origin/main at ea77fae. `HashSet<T>` makes two interface calls per probe on both Mono and IL2CPP whatever the key type. The n ≈ 16 crossover depends on key type and backend: on Mono x64 an `int` scan beat `Dictionary<int,int>` up to about 12 entries, while for string keys the default `Dictionary` won from 2 entries (a scan with a length check plus `CompareOrdinal` up to about 4); missing-key lookups move the crossover down; on IL2CPP Master the `int` crossover was about 32-64 entries for hits and about 8 at all misses, and a string `==` scan won up to about 8 keys for hits (Windows x64 players; see collection-internals.md L8). Unverified (audit): comparer and cache residency move it too; measure on the target backend.
  - Findings: D12-F03 (E1, E4) for the HashSet call cost; M06-F08 (E5, E2), V03-F04 (E5) for the crossover; comparer and cache part: audit claim, unverified (ALGO-09)
- L13 "Incremental update: process only what changed (a dirty list, or events carrying the change set)" — **missing condition**
  - Fix: Line and quote from origin/main at c96bc9a. Same fix as knowledge/csharp-rules/write-algorithms.md L7: processing only what changed pays at a small changed fraction or with expensive per-element work; with one multiply-add per element recompute-all won from 10% changed over a DRAM-sized array and from 50% in cache (Windows x64 Mono and IL2CPP Master players, changes in random order). Events carrying the change set were not measured.
  - Findings: V09-F06 (E5) (DOD-16)
- L14 "Top-1 is a linear scan; top-K uses a heap" — **missing condition**
  - Fix: Unverified: a heap wins only when K is much smaller than N; for unordered top-K, O(n) selection (quickselect or introselect) is the alternative.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: a heap wins when K is small against N and selection is the unordered alternative (I02-F21, I02-F22, E2, E4).

## knowledge/algorithms/antipatterns-a7-a12.md

- L8 "`Span<ulong>` in segments for larger" — **missing condition**
  - Fix: Unverified: `Span<ulong>` is a ref struct and cannot be stored in a field; a persistent set over 64 values needs a `ulong[]` or a Unity.Collections type (`NativeBitArray`, `UnsafeBitArray`, `BitField64`).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: `Span<T>` is a ref struct and cannot be a field, and `NativeBitArray`, `UnsafeBitArray` and `BitField64` all exist in the Unity 6.6 Collections package (BuiltInPackages/com.unity.collections/Unity.Collections/BitField.cs, NativeBitArray.cs, UnsafeBitArray.cs, E1).
- L8 "use `uint` for a domain ≤32" — **missing condition**
  - Fix: Unverified: on 64-bit targets `uint` saves storage only, not time.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class C, deferred: no rule change: no finding measures `uint` against `ulong` arithmetic time on 64-bit targets; word the Fix as a condition (storage first, speed only if measured) (E03-F18 and E04-F27 cover bool packing and `uint` widening only).
- L— — **gap**
  - Home (Mark, 2026-12-19, item 1): the new topic `knowledge/span-simd-concurrency/simd-patterns.md` (bitset iteration and the `math.tzcnt(ulong)` cost), as SIMD-20 proposed; item 2 unchanged.
  - Home (Mark, 2026-12-19, V16 fold questions, item 1; replaces the item 1 home above): the managed `math.lzcnt` and `math.countbits` cost (V16-F04) goes with the bitset iteration into the new topic `knowledge/compiler-runtime/bit-operations.md` (NUMERICS-29's proposed home), split from `knowledge/span-simd-concurrency/simd-patterns.md`, whose L7 bitset item moves there; item 2 unchanged.
  - Fix: (1) Bit counting and scanning for A10: `System.Numerics.BitOperations` is missing in Unity 6.6 (an internal copy exists but is inaccessible, CS0122); use `Unity.Mathematics` `math.countbits`, `math.tzcnt`, `math.lzcnt` (public in 6.6). Outside Burst `math.lzcnt` and `math.countbits` need no hand form: in Windows x64 Mono, IL2CPP Master and IL2CPP Release players (i7-5930K, 4,096-element arrays) `math.lzcnt` beat a De Bruijn table 1.6-1.8x for `uint` and 1.2-1.3x for `ulong`, `math.countbits` equalled hand SWAR on IL2CPP and took 8-11% less time on Mono, and a 256-entry byte table was 1.2-3.0x slower; IL2CPP Master and Release inline both and emit no `lzcnt`, `bsr` or `popcnt` (SSE2 baseline). Checked against origin/main at 91839b6: `span-simd-concurrency/simd-patterns.md` L7 (this item's bitset part, applied in PR #57) gives no managed cost of `math.lzcnt` or `math.countbits`. Checked against origin/main at ef5b53c: A10 (L8) gives no way to iterate a bitset's members. Emit the set bits' positions with "base plus trailing-zero count, then `m &= m - 1`", never by testing every bit position; outside Burst `math.tzcnt(ulong)` runs its managed fallback (a conversion through a double), so there a 64-bit De Bruijn table (`t[((m & (0 - m)) * 0x03F79D71B4CB0A89) >> 58]`, a 64-entry `byte` table) is faster. Per set bit, decoding 1,024 words at about 2, 8 and 25 set bits per word in Windows x64 players (i7-5930K): the table was 1.9-2.1x faster than `math.tzcnt(ulong)` on Mono, 1.5-1.6x on IL2CPP Master and 2.3-2.4x on IL2CPP Release (Release does not inline the fallback: a call per set bit), and testing every position was 1.9-12x slower than the `math.tzcnt` loop and 3.9-18x slower than the table. In Burst keep `math.tzcnt` (one instruction, or `rep bsf` on X64_SSE4). (2) Unverified: A8 gives no advice to stagger or time-slice unavoidable polling ticks across frames to avoid spikes.
  - Findings: A11-F01 (E4), A02-F10 (E4); V14-F02 (E5, E4), I06-F10 (E2, E4, indicative Mono timing) for the bitset iteration and the `math.tzcnt(ulong)` cost (SIMD-20); V16-F04 (E5, E4) for the managed cost of `math.lzcnt` and `math.countbits` (NUMERICS-29); item 2: none (audit claim, unverified)

## knowledge/algorithms/cache-friendly-layout.md

- L3 "You only need this notch for per-frame batch processing of thousands of items or more" — **missing condition**
  - Fix: Layout also matters at smaller N when the working set exceeds the cache or the pass repeats: the useful work per cache miss depends on how much of each fetched line the loop uses, so the item count is a heuristic, not a threshold. In Unity a `T[]` of structs stores values inline, a `T[]` of classes is an array of references to separate heap objects. Mark 2026-12-18: state the in-cache case with measured figures, not as "layout hardly matters": at 1,000 entities (cache-resident, Windows x64 Mono and IL2CPP Master players, three small components each) entity objects holding component references with a virtual `Update` were 1.9x (Mono) and 2.0x (IL2CPP) slower than per-type struct arrays, and references alone (sealed classes, non-virtual calls) 1.25x and 1.16x; at 1,000,000 entities 2.7x and 4.6x in allocation order, 38x and 77x once the entity order no longer matched the heap.
  - Findings: I02-F01 (E2, E1); V09-F03 (E5) for the in-cache and DRAM figures (DOD-05)
- L7 "or use branchless arithmetic" — **missing condition**
  - Fix: Unverified: branchless code pays only for unpredictable branches (the condition compiler-runtime/branch-optimization.md states); the C++ compiler behind IL2CPP may already emit cmov or csel.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: branchless pays on unpredictable branches only, and the C++/LLVM side already speculates cheap conditions while Mono if-converts only simple integer ternaries on x64 (E06-F04 E4, G02-F08 E1/E4, B15-F10 E4).
- L7 "pre-bucket the `if` inside a hot loop by condition (separate lists for alive and dead objects)" — **missing condition**
  - Fix: Line and quote from origin/main at c96bc9a. Separate alive and dead lists pay with a sizable dead fraction or a DRAM-sized array: a per-element alive flag loop against a packed `[0, count)` loop (32-byte against 28-byte particles, dead slots at random positions, Windows x64 Mono and IL2CPP Master players) was within 7% either way at 10% dead in cache (4,096 slots) and 1.15-1.19x slower at 10% dead over 128 MB; at 50% dead the packed loop was 1.8-2.7x faster and at 90% dead 3.4-7.2x; the swaps that keep the array packed come on top and were not measured. The same line's "replace virtual dispatch with concrete-type dispatch" holds in those players: per-type struct arrays of small components were 1.6-2.2x faster than one base-class array with virtual calls in allocation order (1.6-1.8x already at 1,000 elements in cache) and 3-16x with mixed type order; dispatch alone cost 1.1-1.5x.
  - Findings: V09-F04 (E5) for the alive and dead lists (DOD-07); V09-F03 (E5) for virtual dispatch (DOD-09)
- L— — **gap**
  - Fix: L8 hands prefetching off, but no knowledge topic covers it. Burst 2.0 has `Unity.Burst.Intrinsics.Common.Prefetch(pointer, ReadWrite, Locality)`: on X64_SSE4 and AVX2 it compiles to `prefetcht0`/`t1`/`t2`/`nta` by locality (the write hint gives the same instructions as a read, never `prefetchw`), on ARM64 to `prfm`; which cache level each hint fills differs by microarchitecture, so keep a prefetch only if measured. Unverified (audit): managed C# on Mono and IL2CPP has no prefetch intrinsic.
  - Findings: G07-F12 (E1, E2, E4), I16-F05 (E2, E4); Mono and IL2CPP part: audit claim, unverified (CPU-13)

## knowledge/algorithms/collection-internals.md

- L5 "List/Dictionary/StringBuilder growth = a new array + a full copy (doubling)" — **wrong**
  - Fix: Unity 6.6's `StringBuilder` (the corefx chunk list) grows by allocating a new chunk (a builder object plus an array) without copying, and the first `Clear()` of a grown builder allocates one array of the whole capacity; pass the expected capacity so neither happens. Unverified (audit): a `Dictionary` resize rebuckets into the next prime of at least twice the size, which is more than a copy.
  - Findings: F02-F04 (E1, E4, E5), K04-F09 (E1, E3); Dictionary part: audit claim, unverified (ALGO-01, STR-03)
- L6 "string keys hash on every lookup" — **missing condition**
  - Closed: applied in PR #47 (59c7426); origin/main at 24762d8 L6 reads "string keys hash on every lookup (Unity's Mono and IL2CPP string hash is not randomized, unlike CoreCLR's Marvin hash, so CoreCLR cost figures do not transfer)", so this line needs no further change; the quote above is from 3a16532.
  - Fix: Unverified: string hashing cost differs by runtime (CoreCLR uses randomized Marvin hashing, Unity's Mono and IL2CPP a non-randomized hash), so CoreCLR cost figures do not transfer.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: Unity's default string hash is deterministic and non-randomized (C10-F11 E1/E4, F03-F09 E4), so CoreCLR Marvin figures do not transfer; only the `OrdinalIgnoreCase` hash uses Marvin with a constant seed (F02-F01).
- L6 "Prefer int/enum keys for hot-path dictionaries" — **missing condition**
  - Closed: applied in PR #47 (59c7426); origin/main at 24762d8 L6 reads "Prefer int/enum keys for hot-path dictionaries (enum keys do not box on Mono or IL2CPP)" with the struct-key and comparer conditions (`algorithms/collection-lookup-costs.md` holds the detail), so this line needs no further change; the quote above is from ea77fae.
  - Fix: Line and quote from origin/main at ea77fae. Enum keys do not box in Unity 6.6 on Mono or IL2CPP. Struct keys need `IEquatable<T>` and both overrides, used with the default comparer; otherwise the default `ValueType` hash and equality box, and the argument is boxed for every hash-matching entry. On IL2CPP each compared entry still costs one virtual call, so a good hash matters more than the comparer kind. With the same hash, a custom `IEqualityComparer<T>` cost 2-15% (Mono) and 3-22% (IL2CPP Master) more per lookup than the default comparer for 2- and 3-int struct keys in Windows x64 players (it makes the hash and each `Equals` an interface call), so construct the dictionary without one unless it replaces a weak hash.
  - Findings: D12-F05 (E1, E4), D01-F09 (E4), refined by D12-F03 (E1, E4), V03-F01 (E5, E4) (ALGO-04)
- L7 "for "look up then modify," GetValueRefOrNullRef avoids the second" — **wrong**
  - Fix: `CollectionsMarshal`, and with it `GetValueRefOrNullRef` for `Dictionary`, does not exist in Unity 6.6 (does not compile; only inaccessible internal copies exist). `FrozenDictionary.GetValueRefOrNullRef(key)` compiles but serves only frozen tables. Unverified (audit): the row gives no Unity fallback.
  - Findings: A11-F01 (E4)
- L8 "Switch membership tests to HashSet above n ≈ 16; but at very small n (≤8), a List linear scan is faster" — **missing condition**
  - Closed: applied in PR #47 (59c7426); origin/main at 24762d8 L8 reads "it depends on key type, backend and misses: `int` keys about 8-24 entries on Mono and 8-64 on IL2CPP Master, string keys 2-8", so this line needs no further change; the quote above is from ea77fae.
  - Fix: Line and quote from origin/main at ea77fae. The crossover depends on key type and backend. On Mono x64 an `int` scan beat `Dictionary<int,int>` up to about 12 entries; in Windows x64 players it was about 16-24 entries for hits, 12-16 at 50% misses and 8-12 at all misses on Mono, and 32-64, 12-16 and about 8 on IL2CPP Master. For string keys on Mono the default `Dictionary` won from 2 entries against a `==` scan, and a scan with a length check plus `CompareOrdinal` won up to about 4 (2 at all misses, 8 for hits); on IL2CPP Master a `==` scan won up to about 8 keys for hits and about 4 with misses. Do not recommend `StringComparer.Ordinal` for speed: M06-F08's 1.85x on Mono x64 did not reproduce in 6.6 players (equal on Mono, 1.2x slower on IL2CPP). State the key type and backend with each threshold and measure on the target backend.
  - Findings: M06-F08 (E5, E2), B13-F05 (E0), V03-F04 (E5) (ALGO-09)
- L9 "`foreach` over List/Dictionary/HashSet allocates nothing" — **missing condition**
  - Fix: Line and quote from origin/main at 24762d8. Allocation-free is not cost-free in hot loops. A `List<T>` costs a non-inlined call per element on Mono and in IL2CPP builds without whole-program optimization: `for` calls `get_Item` (its own range check plus the array's), `foreach` calls `Enumerator.MoveNext` (version check, inside a `try`/`finally`); IL2CPP Windows Master (`/LTCG`) inlines both but keeps their checks. Sums over 4,096 `int`s in Windows x64 players: a `List<int>` `for` loop cost 3.5-3.7x an array loop on Mono, 4.5-4.7x in IL2CPP Release (no `/GL`) and 1.35-1.5x in IL2CPP Master, `foreach` 4.6x, 6x and 2.6x (NDK clang at `-O2` without LTO also calls per element; Android Master ThinLTO not built). An `IEnumerable<T>`-typed source adds two interface calls per element besides the boxed enumerator (`IList<int>` and `IEnumerable<int>` loops cost 7.7-10.5x an array loop on Mono and 13-21x in IL2CPP Master and Release), and a 2-stage struct-functor pipeline still cost 2-8 times a hand loop. In hot loops iterate an array or your own array plus count (`for` and `foreach` over a local array give the same code); where a `List<T>` stays, keep `Count` in a local (4-11% faster on all three builds). In Burst, `foreach` over native containers inlines fully.
  - Findings: K08-F02 (E4, E3), K08-F03 (E4, E3), A18-F07 (E4), Z040-F04 (E5, E4, E2), A16-F07 (E1, E4), E08-F11 (E2, E4), B03-F17 (E1, E4), K07-F12 (E3, E4), V07-F02 (E4, E5) (LOOPS-05)
  - Conflict: K04-F05 (book: cache `List<T>.Count` in a local) versus K07-F12 (6.6 Mono inlines the 7-byte `get_Count`, so caching saves at most a field load); IL2CPP is unread: K08-F02 probed an uncached `for`, but not the 6.6 cost of `get_Count` per iteration. Settle by reading that loop's C++ and assembly from a 6.6 IL2CPP build. Settled by V07-F02 (E4/E5): il2cpp copies `get_Count` inline into the caller, and caching `Count` gained 5% on Mono, 11% in IL2CPP Master and 4% in IL2CPP Release (Windows x64 players), a small gain on every build (see Conflicts).
- L10 "Read-only hot lookup tables (.NET 8+)" — **outdated for 6.6**
  - Closed: applied in PR #47 (59c7426); origin/main at 24762d8 L10 reads "Read-only hot lookup tables (since Unity 6.5 every compilation references System.Collections.Immutable 8.0, no package needed)", so this line needs no further change; the quote above is from ea77fae.
  - Fix: Line and quote from origin/main at ea77fae. Since Unity 6.5 every compilation references System.Collections.Immutable 8.0, so `FrozenDictionary`/`FrozenSet` are available in 6.6 without a package. The shipped build targets netstandard2.0: specialized string and integer strategies, no vector code. "faster to look up than Dictionary" holds in Windows x64 players for `int` keys on both backends (1.7-2.5x on Mono, 1.8-4.4x on IL2CPP Master) and for string keys on IL2CPP (1.2-2.1x), but string keys on Mono gained only 0.95-1.35x; "slow to build" holds: a 4,096-key string table took 7.9 ms (Mono) and 3.4 ms (IL2CPP), 15-27x a `Dictionary` copy. Measure string tables on Mono before switching.
  - Findings: C12-F14 (E4, E2, E0), A02-F11 (E4, E1), V03-F12 (E5) (ALGO-27)
  - Conflict: the audit says Frozen collections come only through the NuGet System.Collections.Immutable package (an external dependency); A02-F11 says Unity 6.5+ references it in every compilation; settled by A02-F11 (E4: rsp files, reference metadata, compile probe).
- L11 "A ring buffer (array + head/tail pointers) instead of `Queue<T>`" — **missing condition**
  - Fix: Unity's `Queue<T>` already is an array ring buffer, but Unity's Mono calls a non-inlined `MoveNext` helper on every `Enqueue` and `Dequeue`. A hand ring buffer with a power-of-two mask was about 2x faster per enqueue/dequeue pair on Mono x64 and 1.1 to 1.9x on IL2CPP x64 Release. State that reason and those numbers.
  - Findings: Z031-F03 (E5, E4, E2, E1)
- L11 "for multiple producers use `Channel<T>`" — **wrong**
  - Fix: `System.Threading.Channels` is missing in Unity 6.6, also from the BCL extensions. For multiple producers use `ConcurrentQueue<T>` plus signalling or `BlockingCollection<T>`, or `NativeQueue<T>.ParallelWriter` in jobs.
  - Findings: A11-F01 (E4)
- L12 "`Span.Sort` / `Array.Sort` sort in place" — **wrong**
  - Closed (except the unverified alternatives clause): applied in PR #47 (59c7426); origin/main at 24762d8 L12 reads "`Array.Sort` sorts in place (`Span<T>.Sort` does not compile in Unity 6.6; Collections' native sort is a scalar introsort); pass a cached `Comparison<T>`, and for enums a comparer over the underlying integer", so this line needs no further change for the measured part; the quote above is from ea77fae. The audit clause (the alternative sort APIs and that they are unstable) is not applied: unverified.
  - Fix: Line and quote from origin/main at ea77fae. `Span<T>.Sort` does not compile in Unity 6.6 (CS1061); use `Array.Sort`. Collections' native sort is a scalar introsort. Unverified (audit): the alternatives are `Array.Sort(array, index, length)`, `List<T>.Sort` and the Collections `NativeArray`/`NativeList` sorts; these sorts are unstable. Allocation (corrected; the audit clause had it backwards): the parameterless and `IComparer<T>` overloads of `Array.Sort` and `List<T>.Sort` allocate a delegate (126-146 B; 127 B on Mono and 145 B on IL2CPP in 6.6 Windows x64 players) per call and invoke it per comparison; a cached `Comparison<T>` allocates nothing, so pass one. For large or frequent sorts of `int`, a generic introsort over a struct comparer with `<`/`>` was about 1.4-1.8x faster than `Array.Sort` (4,096 elements: 1.65-1.8x Mono, 1.43x IL2CPP Master, 1.45x IL2CPP Release; with `CompareTo` only 1.10x on IL2CPP Release). Enum elements sorted or binary-searched with the default comparer box both operands per comparison (`Comparer<TEnum>.Default` is `ObjectComparer<T>`: 1,664 ns per element for 4,096 enums against 70 ns); pass a struct or cached comparer over the underlying integer.
  - Findings: E03-F21 (E4), Z092-F07 (E2, E1, E4), E03-F02 (E4, E1, E2), F01-F07 (E5, E4), V03-F07 (E5), F01-F02 (E5, E4, E1); alternatives part: none (audit claim, unverified) (ALGO-13, ALGO-05)
- L— — **gap**
  - Closed (items 5 and 6): applied in PR #47 (59c7426); origin/main at 24762d8 `knowledge/algorithms/collection-lookup-costs.md` L7 reads "a power-of-two chained table (fmix32 hash, `ref` return) beat `Dictionary<int,int>` 1.2-1.9x on IL2CPP Master" and `knowledge/algorithms/collection-lookup-costs.md` L8 reads "6.6 has no alternate lookup, so a `Dictionary<string,T>` needs a string per span query", so items 5 and 6 need no further change. Items 1, 2 and 4 are not on origin/main (no knowledge line at 24762d8 covers grid-key hash quality, NaN struct keys or `Dictionary` mutation during `foreach`) and stay open; item 3 is unverified.
  - Fix: (1) No key-hash quality rule. On signed or float grid keys, Unity's `Vector3`, `Vector3Int` and `ValueTuple` hashes and raw `math.hash(floatN)` lose half to three quarters of their distinct values; xxHash32 (`math.hash(void*)`), Collections `xxHash3` and `HashCode.Combine` stay uniform. For managed `Dictionary`/`HashSet` grid keys, pass an `IEqualityComparer<T>` with a multiply-add plus finalizer; `HashCode.Combine` is uniform but slower and seeded per process. Hash values are the same on Mono, IL2CPP and Burst. (2) No float-key rule: default struct equality treats a NaN field as equal to itself on Mono and as unequal on IL2CPP, so an IL2CPP dictionary stores a NaN key twice and `ContainsKey` returns false, and Editor tests do not show it; a struct key with `float` or `double` fields needs `IEquatable<T>` with `float.Equals` semantics. (3) Unverified: the ContainsKey-then-indexer double lookup anti-pattern is missing. (4) Near L6: in Unity 6.6, removing a key or overwriting an existing key during `foreach` over a `Dictionary` throws `InvalidOperationException` (allowed on modern .NET), as does removing from a `HashSet` during `foreach`; collect keys into a reused list first. `Dictionary.Clear` and `HashSet.Clear` cost O(capacity), zeroing entries even without references (8 adds plus `Clear` 23,295 ns at capacity 100,000 against 183 ns at 16): size capacity to the typical count or remove the few known keys. (5) Near L6 (items 5 and 6 checked against origin/main at ea77fae: no line covers them), for lookup-heavy hot paths: a power-of-two chained hand table (fmix32 hash, `ref` return) beat `Dictionary<int,int>` 1.2-1.9x on IL2CPP Master at 1k to 1M random keys and 1.2-1.5x on Mono at 1k and 64k, but was 1.1x slower on Mono at 1M keys with separate key, next and value arrays (Windows x64 players). (6) Near L6, span-keyed lookups: 6.6 has no alternate lookup, so a `Dictionary<string,T>` needs a string per span query; a span-aware hand table (`string[]` keys, `int[]` buckets, `SequenceEqual`, `ref` return) was 2.5x (Mono) and 3.3-3.5x (IL2CPP Master) faster than a `Substring` per lookup, allocated nothing (`Substring`: 42-51 B per lookup) and cost 1.16-1.22x a lookup with a ready string; value-type id keys were faster still.
  - Findings: Z555-F01 (E4); item 2: D12-F02 (E1, E2), confirmed at run time by Z680-F01 (E5, E1); item 3: none (audit claim, unverified); item 4: F01-F04 (E5, E4, E1), F03-F07 (E4, E2) (ALGO-06); item 5: V03-F02 (E5), E03-F17 (E4, E2, E1) (ALGO-07); item 6: V03-F10 (E5), M02-F17 (E2, E4) (ALGO-25)

## knowledge/algorithms/complexity-discipline.md

- L7 "an O(N) call inside a per-frame path is O(N×60)/second" — **missing condition**
  - Fix: Unverified: the factor 60 assumes 60 FPS; the frame rate is project and platform dependent (30, 90, 120, XR).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): remove or soften (Mark 2026-12-18): the factor 60 is an unsourced figure; state the cost as N times calls per second at the project's frame rate and use 60 only as an example.
- L10 "insertion sort is O(N) on nearly-sorted data; bucket/radix by key distribution" — **missing condition**
  - Fix: Unverified: insertion sort is O(N) only when the number of inversions is O(N); radix sort needs fixed-width integer keys and a scratch buffer (an allocation to budget).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): the inversion condition for insertion sort is standard complexity analysis with no repo source; the radix scratch buffer is real and M02-F03 measured the reused-buffer form (E4/E5 level not re-read).
- L11 "compare distances squared — no `sqrt` on hot paths" — **missing condition**
  - Fix: Unverified: squared compares need overflow and precision care (an int delta above 46,340 overflows when squared; float precision drops at large magnitudes). sqrt is one hardware instruction on x64 and ARM64, so the gain must be measured; normalization still needs sqrt or rsqrt (`math.rsqrt` under Burst).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: sqrt is a hardware instruction but not free (a float divide costs 6 to 10 multiplies of throughput on big cores, G04-F09 E1), so measuring is right; `math.rsqrt` is an estimate only under `FloatMode.Fast` and not on ARM64 (I01-F29 E4), so name that condition; the 46,340 overflow bound is arithmetic (46,341 squared exceeds `int.MaxValue`).

## knowledge/algorithms/container-costs.md

- L— — **gap**
  - Closed (item 1, players part): applied in PR #47 (59c7426); origin/main at 24762d8 L6 reads "C#, Unity Collections (Windows x64 Release players, no safety checks)" with the `NativeList`/`UnsafeList` read, `Add` and Burst figures, so that part needs no further change. Item 1's Editor part is unverified and item 2 stays open.
  - Fix: (1) Checked against origin/main at ea77fae: the C# row lacks Unity-native containers (`NativeArray`, `NativeList`, `NativeHashMap`, `UnsafeList`, `FixedList*Bytes`, `FixedString`) and their cost by context. In Windows x64 Release players (no safety checks) managed indexed reads of `NativeList<int>` and `UnsafeList<int>` were 2.2-3.7x (Mono) and 5.5x (IL2CPP Master) faster than `List<int>`, `NativeList.Add` was 16-31% slower than `List.Add`, and inside Burst jobs `NativeList`, `UnsafeList` and `NativeArray` reads were equal. In managed player code `UnsafeList` avoids the `NativeList` wrapper cost: index reads 1.29 against 0.776 ns per element on Mono (equal on IL2CPP Master), `Add` 2.86 against 0.854 ns on IL2CPP Master (Mark 2026-12-18). Unverified (audit): the Editor safety-check cost compared with players (the package's own numbers are E3). (2) It lacks the per-element access cost (checked against origin/main at 24762d8: the L5 C# row still names none): a `List<T>` indexer is a non-inlined call with its own range check plus the array's on Mono and in IL2CPP builds without whole-program optimization (Windows Release; IL2CPP Windows Master inlines it and keeps the checks), and `foreach` over it a `MoveNext` call (see collection-internals.md L9 for the per-build timings); the `Span<T>` comparison is in bounds-check-elimination.md L14.
  - Findings: item 1: V03-F16 (E5) for players and Burst jobs; Editor part: audit claim, unverified (ALGO-33); item 2: K08-F02 (E4, E3), Z040-F03 (E5, E4), F05-F04 (E1, E4), V07-F02 (E4, E5) (LOOPS-05)

## knowledge/algorithms/data-structure-selection.md

- L5 "on modern CPUs a linked list is almost always wrong" — **missing condition**
  - Fix: Unverified: the verdict applies to node-allocated linked lists; index-based intrusive lists and free lists inside arrays are cache-friendly.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: an array-backed linked list traverses 2.3-5.6x and fills 2.4-11.8x faster than `LinkedList<T>` on IL2CPP (K10-F10, E3, timings historical), so the verdict is for node-allocated lists.
- L6 "Lookup by key, large N (> ~16) | Hash table (with estimated capacity)" — **missing condition**
  - Closed: applied in PR #47 (59c7426); origin/main at 24762d8 L6 reads "Lookup by key, N above the scan crossover" and "The crossover depends on key type and backend", so this line needs no further change; the quote above is from ea77fae.
  - Fix: Line and quote from origin/main at ea77fae. The thresholds need the key type and backend: for string keys the default `Dictionary` beat a linear scan from 2 entries on Mono x64, for `int` keys a scan won up to about 12; in Windows x64 players an `int` scan won up to about 16-24 entries for hits on Mono and 32-64 on IL2CPP Master (8-12 and about 8 at all misses), and on IL2CPP a string `==` scan won up to about 8 keys for hits; see collection-internals.md L8. Exception for small integer handles (entity ids, pool slots): a sparse set (2.1-11x) or generation-handle slot pool (10-13x at 1M) answered random lookups faster than `Dictionary<int,T>` on Mono and IL2CPP (i7-5930K), also with ids spread over 16x the live count; there the limit is memory (4 B per possible id), not speed.
  - Findings: M06-F08 (E5, E2), V03-F04 (E5) (ALGO-09); Z794-F06 (E5), Z795-F07 (E5) (DOD-11)
- L12 "Priority extraction | Binary heap" — **missing condition**
  - Fix: For small integer costs (grid pathfinding), a bucket queue was 1.6-2.5x faster than a binary heap (i7-5930K, Mono, IL2CPP and Burst players). A struct array heap was 2-6x faster than BlueRaja's `FastPriorityQueue` and `StablePriorityQueue` on Mono and IL2CPP with incremental GC on (the 6.6 default; write barriers). Binary vs 4-ary depends on priority order and backend: 4-ary was 1.2-1.8x faster for random priorities at 64k (Mono, IL2CPP, Burst) and in Burst with monotone priorities, but 1.2-1.5x slower in Mono and IL2CPP with monotone (Dijkstra-like) priorities. For graph search with many decrease-keys (D/n about 1 or more, e.g. random graphs) a heap with a position array and decrease-key was 1.3-1.5x faster than duplicate inserts; on grids they tie.
  - Findings: Z796-F08 (E5), Z813-F15 (E5), Z812-F17 (E5), Z812-F18 (E5) (ALGO-21, ALGO-22)
- L14 "Swap-remove array, or \"tombstone marking + periodic compaction\"" — **missing condition**
  - Fix: The two are not equal for iteration: a slot array with 11% scattered free slots iterated at 1.7-2.9x the cost of a packed (swap-removed) array in managed code (i7-5930K), and more holes cost proportionally more. State the trade: holes keep indices stable, swap-remove iterates faster.
  - Findings: Z795-F07 (E5) (DOD-11)
- L7 "Lookup by key, small N (≤ ~8) and hot | Sorted array + binary search, or just a linear scan" — **wrong**
  - Closed: applied in PR #47 (59c7426); origin/main at 24762d8 L7 reads "A linear scan for small `int` key sets; for string keys a hash table on Mono from 2 entries" and lists "Sorted array + binary search for exact keys" as the thing to avoid, so this line needs no further change; the quote above is from ea77fae.
  - Fix: Line and quote from origin/main at ea77fae. Not "Sorted array + binary search" for exact-key lookups: on Mono and IL2CPP `Array.BinarySearch`/`List<T>.BinarySearch` are 2-5x slower than a hand lower-bound loop (an interface call per probe inside a try region), a `Dictionary` beat every binary search 2-5x for exact hits at every size measured, and for string keys a hash table wins from 2 entries on Mono (on IL2CPP Master a `==` scan won up to about 8 keys for hits and about 4 with misses). Keep "a linear scan" for small `int` keys; where a sorted array stays (memory, range queries), use a hand loop or the span `BinarySearch` with a struct comparer.
  - Findings: M06-F08 (E5, E2), V03-F04 (E5), F01-F01 (E5, E4, E1), Z326-F01 (E5, E2), Z483-F10 (E4) (ALGO-18, ALGO-09)
- L8 "`costs[(int)ItemType.Weapon]`; the fastest hash is no hash" — **missing condition**
  - Fix: Unverified: direct indexing assumes dense, non-negative, contiguous enum values.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): dense, non-negative, contiguous enum values is a precondition of any array index, not a Unity fact.
- L9 "Ring buffer / `Deque`" — **missing condition**
  - Fix: Unverified: the C# class library has no `Deque`; in C# this means a hand-written ring buffer.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: there is no `Deque` in the C# class library and none in the Unity 6.6 Collections package (text search of BuiltInPackages/com.unity.collections finds no `Deque`, E1); I02-F24 already recommends a hand-written ring buffer of value records.
- L11 "A bitmap compresses space 64× and supports word-at-a-time batch operations" — **missing condition**
  - Fix: Unverified: 64x holds against one 64-bit value per element; against `bool[]` it is 8x, against `HashSet<int>` more. State the baseline.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: 64x is against one 64-bit value per element, 8x against `bool[]` (one byte per `bool`, arithmetic); E03-F18 notes Unity's `BitArray` packs bools in a per-bool loop, so state the baseline.
- L— — **gap**
  - Closed (items 2 to 4, measured parts): applied in PR #47 (59c7426); origin/main at 24762d8 L13 reads "Rebuild a grid of moving points each frame by counting sort", L11 reads "in front of an expensive lookup over a static key set, an approximate membership filter" and L10 reads "for frequent inserts into a large ordered set, a hand B-tree", so those parts need no further change. Item 1 (`PriorityQueue` missing in 6.6) is not on origin/main and stays open; item 2's spatial-hashing, Morton, sort-and-sweep and jobified-grid part is unverified.
  - Fix: (1) The BCL `PriorityQueue` is missing in Unity 6.6, so the binary heap of L12 must be hand-written; say so. (2) Unverified: the spatial row lacks spatial hashing for unbounded worlds, Morton (Z-order) sorting, sort-and-sweep, and jobified grids (`NativeParallelMultiHashMap`). Measured for L13's grid: with 10k and 100k roughly uniform moving points, a flat grid rebuilt each frame by counting sort beat per-cell linked lists 1.4-3.3x in managed code (Mono and IL2CPP Master Windows x64 players), and in Burst jobs linked lists 3.1-4.7x and `NativeParallelMultiHashMap` 3.8-6.3x: the counting-sorted grid won in managed code and in Burst. Items 3 and 4 checked against origin/main at ea77fae (no line covers them): (3) L11 lacks approximate membership: in front of an expensive lookup over a static key set, a binary fuse 8 or a 12-bit word-aligned Bloom filter answered in 13-30 ns on Mono and 6-11 ns on IL2CPP Master (1.1-3.7x and 3.1-7.7x faster than `HashSet<ulong>`) at 10k and 1M keys; inside Burst jobs they beat `NativeHashSet` only at 1M keys (2.9-7.3x), at 10k `NativeHashSet` was equal or faster. (4) L10 lacks the B-tree option for frequent inserts into a large ordered set: a hand B-tree with 31-key `int` array nodes was 2.6-2.8x faster than `SortedSet<int>` and 4-5x faster than `SortedDictionary` for 50k inserts plus lookups, and 1.9-2.6x faster for lookups alone, on Mono and IL2CPP Master.
  - Findings: A11-F01 (E4); item 2: none (audit claim, unverified), the counting-sort grid: V03-F15 (E5) (ALGO-31); item 3: V03-F14 (E5), Z092-F06 (E1, E2, E4, E5) (ALGO-29); item 4: V03-F09 (E5), I01-F21 (E2) (ALGO-20)

## knowledge/algorithms/space-discipline.md

- L4 "under 8-byte alignment put doubles and references first and cluster bools/bytes at the end" — **missing condition**
  - Fix: For structs, declaration order is the layout on both Mono and IL2CPP, so the rule works as written. For classes, Mono already moves reference fields first and IL2CPP keeps declaration order, so order the value fields by alignment yourself; a class's heap size rounds to 16-byte granules on 64-bit, so saving 8 B may not shrink the allocation. Unverified (audit): on 32-bit targets (Web wasm32, ARMv7) references are 4 B, so the best order differs, and "saves an entire cache line" holds only for some sizes.
  - Findings: Z016-F01 (E4, E1), A16-F24 (E4, E1), L08-F03 (E1); 32-bit and cache-line part: none (audit claim, unverified)
- L5 "a group of bools becomes a `[Flags]` enum / bitfield / bitset" — **missing condition**
  - Fix: Unverified: test flags with bitwise operations, not `Enum.HasFlag` (boxes on Mono; IL2CPP unverified); byte and short fields promote to int in arithmetic, so the gain is storage only.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): wrong in part: `Enum.HasFlag` boxes both operands in IL; IL2CPP removes it for constant and variable flags (A16-F15 E4), Mono only for a constant flag (A16-F15 E1), so the Fix should say IL2CPP verified instead of unverified; byte and short promote to int is C# arithmetic.
- L6 "when strings repeat heavily, use interning or a string table" — **missing condition**
  - Fix: Unverified: `string.Intern` is process-wide and its strings are never collected (only advanced-allocation.md says so); a load-time dedup table avoids that.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `string.Intern` is process-wide and its entries are never released on either backend (M05-F06 E4/E5), and a `Dictionary` dedup table is as fast or faster on reads and can be cleared or scoped.
- L7 "uses `Dictionary<coord, entity>`, not a 2-D array" — **missing condition**
  - Fix: The coordinate key needs `IEquatable<T>` and both overrides (otherwise boxing per hash and per compared entry on Mono and IL2CPP) and a hash that survives grid keys: Unity's `Vector3`, `Vector3Int` and `ValueTuple` default hashes lose half to three quarters of their distinct values on signed or float grids. Pass an `IEqualityComparer<T>` with a multiply-add plus finalizer, or use `HashCode.Combine` (uniform, slower, seeded per process).
  - Findings: D01-F09 (E4), refined by D12-F03 (E1, E4); Z555-F01 (E4)
- L8 "use varints for fields" — **missing condition**
  - Fix: Varints suit small non-negative values. A negative `int32`/`int64` varint always takes 10 bytes, so signed fields that can go negative need zigzag (`sint32`/`sint64`), and hashes, ids and floats-as-bits need fixed width (`fixed32`/`fixed64`); the same applies to hand-rolled LEB128 writers. Unverified (audit): varints trade CPU time for size.
  - Findings: Z484-F10 (E1); CPU trade-off: none (audit claim, unverified)

## knowledge/authoring/debugging-testing.md

- L8 "It only compiles where `UNITY_ASSERTIONS` is defined (Editor and development builds)" — **missing condition**
  - Fix: `UNITY_ASSERTIONS` is also defined in players built with the Checked or Debug managed code variant, not only in the Editor and Development players. In 6000.6.11f1 the Development Build flag itself adds it (together with `DEBUG`, `TRACE`, `DEVELOPMENT_BUILD`, `ENABLE_PROFILER`); the Manual calls that Development part temporary.
  - Findings: Z001-F01 (E4, E1), J06-F17 (E4)
- L11 "`#if DEVELOPMENT_BUILD || UNITY_EDITOR` strips the code instead." — **outdated for 6.6**
  - Fix: `DEVELOPMENT_BUILD` is deprecated in 6.6 (analyzer warning UAC0009, an error under warnings-as-errors; no longer emitted in 6.8). Gate on the symbol for the intent: `UNITY_ASSERTIONS` (asserts), `UNITY_ENABLE_CHECKS` (validation), `UNITY_INCLUDE_INSTRUMENTATION` (markers, diagnostic logs). All three are defined in the Editor, so `UNITY_EDITOR ||` is redundant. A Development player on the Release variant defines `UNITY_ASSERTIONS` but neither `UNITY_ENABLE_CHECKS` nor `UNITY_INCLUDE_INSTRUMENTATION`. For "is this a development player" use the runtime `Debug.isDebugBuild` (a call and a branch per use; the code stays in the build).
  - Findings: A05-F02 (E1), Z001-F01 (E4, E1)
- L— — **gap**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L12 reads "`UNITY_64` is deprecated in 6.6 (warning UAC0008) and was never defined on iOS, Android, UWP, QNX or Embedded Linux.", so this gap needs no further change.
  - Fix: Checked against origin/main at 49c1d84: no knowledge line names `UNITY_64` or its replacement. `UNITY_64` is deprecated in 6.6 (analyzer warning UAC0008) and was never defined on iOS, Android, UWP, QNX or Embedded Linux; test bitness at run time with `sizeof(IntPtr) == 8` (unsafe context), which folds to a constant on Mono and in IL2CPP Windows x64 Master and Release builds, or read `IntPtr.Size` into a local before hot loops: Mono and IL2CPP Master (`/LTCG`) fold `IntPtr.Size == 8` too, but an IL2CPP Windows Release build (no `/GL`) calls its getter and compares on every iteration (38 against 25 loop instructions); clang builds not read. Merged COMP-02 targets this file (L11 gives the symbol replacements for `DEVELOPMENT_BUILD`). Home: this file (Mark 2026-12-18, V06 fold questions).
  - Findings: A05-F07 (E1, E0), A05-F02 (E1), Z011-F03 (E3, E4), V06-F01 (E4, E5) (COMP-02)

## knowledge/compiler-runtime/aot-prohibitions.md

- L3 "an outright crash or a fall back to the interpreter" — **missing condition**
  - Fix: Say which API does what under AOT (IL2CPP, the `unityaot` profile). `Reflection.Emit` compiles for every backend, but the `DynamicMethod` constructors and `CreateDelegate` only throw `PlatformNotSupportedException`; `Expression.Compile()` builds a delegate on the LINQ expression interpreter (the profile has no expression compiler), which works but walks interpreter instructions on every call (cost not measured). Branch on `RuntimeFeature.IsDynamicCodeCompiled` (constant per profile) to give IL2CPP a precomputed path.
  - Findings: A06-F04 (E4), A06-F05 (E4) (COMPAT-14, COMP-11)
- L4 "replace hot-path reflective access with a source generator, or cache a `delegate*`" — **missing condition**
  - Fix: Unverified: there is no clean reflection route to a `delegate*` in Unity (`MethodHandle.GetFunctionPointer` under IL2CPP is unverified). Name `Delegate.CreateDelegate` as the standard way to cache a delegate at startup.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds in part: under IL2CPP `RuntimeMethodHandle.GetFunctionPointer` returns the `MethodInfo*` (libil2cpp icalls/mscorlib/System/RuntimeMethodHandle.cpp, E1), which is what a managed `delegate*` call loads (A15-F03, E4), so the route exists on IL2CPP; Mono not checked and still unverified, `Delegate.CreateDelegate` is the portable start-up cache.
- L— — **gap**
  - Fix: The source-generator advice lacks Unity's setup: a DLL targeting netstandard2.0, built against Microsoft.CodeAnalysis.CSharp 4.3 (the host compiler is Roslyn 4.10; newer APIs may load but are outside Unity's contract), labeled `RoslynAnalyzer` with all plugin platforms cleared and scoped by asmdef placement. Unity does not run MSBuild, so import every dependency DLL as an extra analyzer and pass options as `build_property.*` lines in the assembly's `is_global` `.globalconfig`; generated code must compile at C# 9.
  - Findings: Z126-F12 (E4, E1), A01-F23 (E1, E4), A03-F11 (E4, E1), A05-F20 (E1, E4) (COMPAT-25, COMP-09)

## knowledge/compiler-runtime/bounds-check-elimination.md

- L3 "Every index into a managed array implies `if (i >= arr.Length) throw`" — **wrong**
  - Fix: Unverified: the real check is one unsigned compare (`(uint)i >= (uint)arr.Length`), which also catches negative indexes.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: IL2CPP emits one unsigned compare, `((uint32_t)(index)) >= ((uint32_t)length)` (IL2CPP_ARRAY_BOUNDS_CHECK in il2cpp/libil2cpp/codegen/il2cpp-codegen.h, E1); Mono's compare form is not stated in A07-F09, so word the Fix as "on IL2CPP" or "one compare and branch" (A07-F09 E1).
- L6 "Eliminable: a forward for over 0..Length that doesn't reassign arr inside the loop" — **missing backend split**
  - Fix: The eliminable shapes, and L11's "newer JITs handle some cases", describe CoreCLR's RyuJIT only. Unity 6.6 Mono (x64 player) removes no bounds check: every element keeps its check, and instance fields, statics, a field-held array and its `Length` are reloaded every iteration; a `try` around the loop moves the accumulator to the stack. On Mono only `fixed`/unsafe pointers avoid the check; cache `Length` in a local and accept one check per element otherwise.
  - Findings: Z118-F02 (E4, E2, E0 for timings), A07-F03 (E1, E4), F05-F04 (E1, E4)
- L14 "Fix: slice a Span first to fix the range, then iterate in the standard shape" — **missing backend split**
  - Fix: Line and quote from origin/main at 24762d8 (same line at 49c1d84). On Unity's Mono (x64) the slice removes no check and a span index loop runs about 1.5 times an array loop (Z040-F03's loop; other shapes in Windows x64 players ran 1.19 times, V05-F14, and 1.38 times for a 4,096-element `int` sum, V07-F01), so prefer the array (or pointers) in Mono-only hot loops. In a linked IL2CPP build span indexing is an il2cpp intrinsic, `il2cpp_span_get_item` (one unsigned compare plus pointer index), timed equal to array indexing (Release x64, Z040-F03; 1.03 times in a Windows x64 Master player, V07-F01). `Il2CppSetOption(ArrayBoundsChecks, false)` does not strip span checks: il2cpp emits the same checked helper with or without it, for span reads, stores and `foreach`, and the Windows x64 Master and Release machine code is identical (V07-F01), so on IL2CPP a check-free loop needs the backing array under the attribute or a pointer.
  - Findings: F05-F04 (E1, E4), Z040-F03 (E5, E4), V05-F14 (E5) for the Mono ratio of another loop shape (UNSAFE-41), V07-F01 (E4, E5) (LOOPS-02, LOOPS-03)
  - Conflict: A08-F03 and D08-F06 say IL2CPP span indexing runs the C# indexer with a generic-context lookup; Z040-F03 shows an il2cpp intrinsic in a linked build (MSVC x64) and says A08's probe ran without UnityLinker. Settle by reading the span loop's C++ from a linked 6.6 player build on clang and MSVC (research/merged/loops.md LOOPS-02). V05-F14 and V06-F08 add data without settling it. Settled for MSVC by V07-F01 (E4/E5): a linked 6.6 Windows x64 player build (Master and Release) emits the inline helper, not the C# body; clang builds not read (see Conflicts).
- L19 "generates its own checks, and relying on shape-based elimination is unreliable there" — **missing backend split**
  - Fix: Split by C++ compiler. MSVC 14.52 Release (Windows x64 IL2CPP) removes no bounds check: in read loops it hoists the field, null test and `Length` and folds the check into the loop compare; store loops reload a field array and `Length` every iteration. NDK clang removes the check only in simple read loops; K08-F01's "and vectorizes" holds only at `-O2` without LTO or with full LTO, not in shipped Android Release (`-Os`) or Master (ThinLTO). Unverified (audit): Burst emits checks only with safety checks on (normally Editor or development builds).
  - Findings: Z118-F03 (E4), K08-F01 (E4, E3), corrected by Z341-F02 (E4, E1)
- L— — **gap**
  - Fix: Add loop facts the file lacks: field-held arrays and `Length` are re-read every iteration on Mono (all loops) and on MSVC IL2CPP (store loops), so copy them to locals. Also missing (audit; now backed elsewhere): jagged versus multidimensional arrays (see memory-layout/hotpath-structure.md L5) and `List<T>` indexer cost (see algorithms/collection-internals.md L9).
  - Findings: Z118-F02 (E4, E2, E0 for timings), Z118-F03 (E4); other items: see the entries named

## knowledge/compiler-runtime/branch-optimization.md

- L5 "the JIT usually already emits cmov; read the assembly before acting" — **missing backend split**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L6 reads "// Unity's Mono x64 if-converts only a diamond whose arms are single integer instructions (float selects and" and L11 reads "A conditional move is not always faster", so this line needs no further change; the quote above is from 3a16532.
  - Fix: That is RyuJIT. Unity's Mono x64 if-converts only a diamond whose arms are single integer instructions; float selects and multi-instruction arms stay branches, and ARM64 Mono never emits a conditional select. Burst, clang and MSVC (IL2CPP) already turn a ternary into a conditional move or `andps`, though Burst's x86 backend turns most branchless lower-bound shapes back into a branch. So bit-mask forms of abs, min, max and sign pay only on Mono with unpredictable data (a float sort-key xor mask ran 4.3 times faster than the ternary with random signs, Mono x64); elsewhere read the generated code. A conditional move is not always faster (line and quote from origin/main at 49c1d84): in a Windows x64 IL2CPP Master player MSVC compiled the unsigned range check `(uint)(x - 'a') <= 25u` into a `cmov` inside the loop-carried counter chain, which counted lowercase letters of predictable text 19% slower than the two-branch form (0.945 against 0.791 ns per char), while on Mono the unsigned form was faster (0.838 against 0.905 ns); random input not measured. Read the code and time it on the shipping backend.
  - Findings: E06-F04 (E4, E1, E2), I15-F07 (E4), I01-F18 (E4, E2), M02-F04 (E5, E2, E4), K07-F14 (E3), V06-F11 (E5, E4) (COMP-44)
- L6 "manual bit tricks: only when you've proven cmov wasn't emitted" — **missing condition**
  - Fix: Unverified: `(x - threshold) >> 31` gives a wrong mask when `x - threshold` overflows `int`; state the range precondition and show how the mask is applied.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): `(x - threshold) >> 31` overflowing `int` is arithmetic; state the range precondition and the mask use, no repo finding needed.
- L7 "Use the BCL versions of Math.Min/Max/Clamp (already optimal and vectorizable)" — **wrong**
  - Fix: Each min/max form has its own NaN rule and cost per ISA. In Burst 2.0.0 (x64 and ARM64) `Math.Min(float)` and `MathF.Min` are the slowest forms; the ternary and `Mathf.Min` are one `minss` on x86 but two instructions on ARM64; `math.min` is one `fminnm` on ARM64 but four to six on x86. `math.clamp`/`math.saturate` turn NaN into the upper bound, `Mathf.Clamp` returns NaN. Signed zeros differ too: no min/max form is commutative on -0 and +0, and `math.min`/`max`/`clamp`/`saturate` give different zero signs in managed code, Burst x86 and Burst ARM64 (canonicalize before hashing results). Pick by the NaN and zero contract, then by target. Instruction counts, not timed. In Burst loops, a float min or max reduction vectorizes with `math.min`/`math.max` in the default float mode (a ternary does not; under `FloatMode.Fast` it stayed scalar), and a float argmin vectorizes in the value-plus-index form (`float4`/`int4` pairs with `math.select`, 4-5 times scalar). Unverified (audit): scalar BCL calls are not vectorized.
  - Findings: Z162-F01 (E4, E2, E1), Z680-F05 (E5, E4, E1), B03-F22 (E1, E4), B15-F09 (E1, E4), I16-F02 (E4), Z326-F03 (E5, E4, E2)
- L9 "Make branches predictable (more often useful than eliminating them): pre-sort or bucket" — **missing condition**
  - Fix: Unverified: the sort or bucketing cost must be amortized over the work it speeds up; the "toward 99%" hit rate on L11 is uncited.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): remove or soften (Mark 2026-12-18): "toward 99%" is an unsourced figure; amortizing the sort or bucket cost is a design condition, keep it as a recommended default.
- L16 "Hot/cold separation: extract the heavy code of exception, logging, and rare branches" — **missing backend split**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L28 reads "//    IL2CPP does no hot/cold splitting: throw and check paths already sit after the return as cold blocks." and L32 reads "in a Windows Release build (no /GL) it stays a", so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84 (L13 at 3a16532). IL2CPP does no hot/cold splitting; throw and check paths already sit after the return as cold blocks. A `NoInlining` cold helper helps only when the C++ compiler sees it never returns (same generated .cpp file, full LTO, or MSVC `/LTCG` in Windows Master builds). A helper in another assembly makes the calling loop save callee-saved registers and reload memory each iteration (33 against 25 ARM64 instructions at `-O2`), and Android Master's default ThinLTO does not fix that; in a Windows Release build (no `/GL`) it stays a call in the loop's slow path with a second bounds compare, while Windows Master gives it the same loop as a same-class helper. Keep rare non-throwing calls out of hot loops.
  - Findings: H01-F13 (E4, E1), Z341-F04 (E1, E4), V06-F06 (E4) (COMP-30)
- L— — **gap**
  - Fix: Add Burst branch hints: `Hint.Likely`/`Hint.Unlikely` only change block layout (the cold path leaves the loop's fall-through); `Hint.Assume` removes sign fix-ups, null checks, loop guards and remainder loops, and a false assumption is undefined behavior. Add predictor context per core: Apple Firestorm and first-generation Qualcomm Oryon predict with about 44K- and 40K-entry TAGE tables and the last 100 taken branches of path history, against about 6K entries on Skylake, so misprediction rates measured on an M-series Mac or a Snapdragon X laptop understate an Intel desktop's (simulated MPKI over 20% higher on Skylake): measure branch-heavy systems on the smallest-predictor target. Code placement alone moved a branchy binary search 2-7% on Oryon, Cascade Lake and Firestorm, so differences of that size in branchy code are unproven until they survive a rebuild with shifted code. Misprediction cost per CPU: Zen figures in G11-F08; Firestorm and Oryon still unsourced.
  - Findings: B06-F10 (E4, E1), B06-F11 (E4, E1), Z821-F06 (E2; Unity mapping E0), G11-F08 (E1)
- L— — **gap**
  - Held (Mark, 2026-12-19, HANDOFF Decision ~04:45): not part of the V15 knowledge PR; held for a probe of more `if`/`else` shapes on Mono and IL2CPP Master and Release (the reading below rests on 2 loops, not timed), and its result decides this fix.
  - Fix: Checked against origin/main at 0c176bf: no knowledge line says how Mono and IL2CPP lay out an `if`/`else`; L26-34 cover hot/cold separation only, and L28 ("IL2CPP does no hot/cold splitting: throw and check paths already sit after the return as cold blocks.") agrees with V15-F03. Add `if`/`else` arm order: Mono and IL2CPP have no branch hint, and C# arm order does not put the frequent case on the fall-through path portably. Unity's Mono x64 JIT keeps source order (the `if` arm falls through and jumps over the `else` arm), while IL2CPP's MSVC (Windows x64, Master and Release) put the `else` arm on the fall-through path in both loops read, so the same C# lands the taken branch on opposite arms. Inside a loop every path through an `if`/`else` takes 2 taken branches per iteration (arm jump plus backedge) on both backends, whichever arm runs. What does move a rare path out of the hot path: ending it in a `NoInlining` helper that always throws, on IL2CPP only and only when MSVC sees the helper never returns (L29-34; MSVC put it after the `ret`), while Mono keeps the call in line behind a taken jump; and putting the frequent work in the body of an `if` without `else`, whose body falls through on both backends (layout of the probed triangle, whose body was the rare store; the frequent-body case not timed). Read in Windows x64 players (6000.6.11f1, MSVC 14.52), not timed: whether the extra taken branch costs a cycle on Haswell-E is unmeasured; the arm-order reading rests on 2 loops; clang IL2CPP targets not checked; Burst has `Hint.Likely`/`Hint.Unlikely` (entry above).
  - Findings: V15-F03 (E4) (CPU-10)

## knowledge/compiler-runtime/devirtualization.md

- L3 "Virtual and interface calls can't be inlined and add an indirect jump" — **missing backend split**
  - Fix: In Unity 6.6, Mono and IL2CPP keep a virtual call even when the receiver's exact type is known (`new SCow().Speak()` included); IL2CPP interface calls go through `InterfaceFuncInvoker`. Calls become direct only for non-virtual methods, implicit interface implementations called through the class type, constrained calls on a struct type argument, and a rare generic-virtual shape (Z011-F01). CoreCLR devirtualizes from the receiver's type.
  - Findings: K04-F17 (E4, E3), Z011-F01 (E4, E3), F03-F01 (E4, E1), F05-F03 (E1, E4), A08-F08 (E4)
  - Conflict: audit says JITs and IL2CPP devirtualize when the exact type is known; K04-F17 and F03-F01 show Unity 6.6 IL2CPP and Mono do not; settled for 6.6 by their E4 generated code (the audit statement holds for CoreCLR only); recheck generated code after Unity upgrades.
- L7 "both the JIT and IL2CPP can turn a virtual call into a direct one" — **wrong**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L7 reads "// 1. Non-virtual targets: in Unity 6.6 `sealed` does not make override calls direct on IL2CPP or Mono (Roslyn", so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84. In Unity 6.6 `sealed` does not make override calls direct on IL2CPP (with or without UnityLinker, which never seals classes) or on Unity's Mono, because Roslyn puts the base method's token in the IL and both backends decide from it; the C++ compiler does not devirtualize either, also under MSVC `/LTCG` (Windows x64 Master: a one-implementation interface, a one-subclass abstract method and a `sealed override` all stayed indirect calls through the runtime's vtable and interface tables). `sealed` still turns an IL2CPP type test against the class into one pointer compare. Rule 3's concrete-type branch gives a direct call only when the method is non-virtual or an implicit interface implementation. For a direct call: make the hot method non-virtual, call an implicit interface implementation through the class type, or use a struct type argument with an interface constraint.
  - Findings: A08-F08 (E4), K04-F17 (E4, E3), Z011-F01 (E4, E3), F03-F01 (E4, E1), F05-F03 (E1, E4), V06-F04 (E4) (COMP-22); A07-F08 (E1), corrected by F03-F01 and F05-F03 (K04-F17's Mono remark relies on A07-F08)
- L9 "it only turns an IL2CPP type test against the class into one pointer compare" — **missing condition**
  - Fix: Line and quote from origin/main at e21e084. Sealing also removes IL2CPP's array store check: IL2CPP emits `ArrayElementTypeCheck` only for unsealed element types, so a reference store into an array of a sealed class cost 0.63 against 4.6 ns (unsealed, same class; 8.7 ns for a derived instance) in a Windows x64 IL2CPP Master player with Incremental GC off, and 9.5 against 12.7 ns with it on (the write barrier comes on top). On Mono sealing makes the store check cheaper (2.9 against 3.7 ns), not free. Same fact as csharp-rules/write-data-types.md L4 (the `sealed` entry).
  - Findings: V10-F05 (E5, E4) (CSG-27)
- L13 "when T is a struct: zero virtual calls, inlinable, no boxing" — **missing condition**
  - Fix: L15's "IL2CPP (AOT specialization)" holds only under IL2CPP Code Generation = OptimizeSpeed (the default), for instantiations known at build time, and for a generic depth of at most 6 (depth is 1 plus the deepest generic argument, and a generic method counts its own level, so in `Sum<T>` the struct `T` may be at most 5 deep). Deeper nesting silently compiles as fully shared `_fshared` code, and each shared level adds its own cost: about 10 ns (one-argument wrapper) to 15 ns (two-argument wrapper with a struct functor) per element on IL2CPP (i7-5930K), so struct types 7 and 16 deep under a generic terminal method ran 2.4-4.1 and 8.7-16 times the raised-limit build, and at 16 deep 2.5-4.2 times Mono (an 8-level pipeline of another shape ran 3-6 times Mono); no warning or error up to depth 64; the Editor never raises the depth limit, `--maximum-recursive-generic-depth=N` through `PlayerSettings.SetAdditionalIl2CppArgs` does, experimental and project-wide (no measurable clean-build time for one-line bodies: 7 to 70 for a depth-64 program, +0.64% generated C++). Under OptimizeSize every value-type instantiation shares one body and the constrained call becomes a runtime lookup plus an indirect call.
  - Findings: Z040-F05 (E5, E4), A08-F10 (E4), Z804-F02 (E4, E1), Z804-F06 (E5, E4), Z804-F07 (E5, E4)
- L19 "if (handler is FastPath fp) { for (…) fp.Handle(x); }" — **missing condition**
  - Fix: In Unity 6.6 the type test gives a direct call only when `FastPath.Handle` is non-virtual or an implicit interface implementation called through the class type; if it overrides a virtual method, Mono and IL2CPP keep the vtable call after the test. It also pays only when one receiver type dominates the call site. Show a non-virtual `Handle` in the example.
  - Findings: F03-F01 (E4, E1), Z011-F01 (E4, E3), C10-F04 (E1, E2, E4, E0) (COMP-24)
- L— — **gap**
  - Fix: Unverified: no Mono column and no Burst note (Burst has no virtual calls; constrained struct calls are its pattern).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds in part: Burst has no managed virtual calls and managed function pointers do not compile there (B03-F26), Mono devirtualizes only sealed or final targets (A07-F08 E1, C02-F33), IL2CPP did not devirtualize sealed overrides in the probe (A08-F08); the Fix is right to ask for a Mono column and a Burst note.

## knowledge/compiler-runtime/function-pointers.md

- L4 "a call is just a call — the ultimate form for hot callback tables" — **missing condition**
  - Closed: applied in PR #48 (49c1d84); origin/main at 24762d8 L4 reads "// delegate*: no object header, no closure; an indirect call whose target is never inlined — for hot callback tables" and L11 reads "// Mono: each &M evaluation is a runtime helper call (43 ns per loop iteration in a Windows x64 player)", so this line needs no further change; the quote above is from 59c7426.
  - Fix: Line and quote from origin/main at 59c7426. Holds on IL2CPP and for a pointer taken once on Mono, not for `&M` evaluated per call on Mono: in Windows x64 players a loop that takes `&M` and calls it cost 43.4 ns per iteration on Mono against 1.94 ns with the pointer hoisted and 1.93 ns for a direct call, while on IL2CPP Master taking `&M` inside the loop cost nothing extra (1.67 ns, the same as a direct call; hoisted 1.39 ns). Per backend (Mark 2026-12-18): the per-evaluation cost of `&M` is a Mono effect; taking `&M` once, after the target has run, into a `static readonly` field or a startup table stays the default because it costs nothing on either backend (see L6).
  - Findings: V05-F08 (E5, E4), Z016-F02 (E5, E1), A15-F02 (E1), A15-F03 (E4) (UNSAFE-24)
- L5 "unsafe delegate*<int, int, int> op = &Add;" — **wrong**
  - Closed: applied in PR #48 (49c1d84); origin/main at 24762d8 L5 reads "unsafe {                                         // an unsafe block or method; needs Allow 'unsafe' Code or the asmdef's allowUnsafeCode", so this line needs no further change; the quote above is from 3a16532.
  - Fix: Unverified: `unsafe` is not a local-declaration modifier; the line needs an `unsafe` block or method, and Unity needs Allow 'unsafe' Code (or asmdef `allowUnsafeCode`).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `unsafe delegate*<...> op = &Add;` is not valid as a local declaration (the modifier is not allowed there; use an `unsafe` block or method) and function pointers need Allow 'unsafe' Code or `allowUnsafeCode` per asmdef (A03-F07 E1/E4, A05-F17 E1/E4).
- L6 "≈ a direct call" — **missing condition**
  - Closed: applied in PR #48 (49c1d84); origin/main at 24762d8 L7 reads "// Mono and IL2CPP (Unity 2021.2+): ≈ a direct call with the pointer taken once" and L12 reads "the target's first call keeps a jump trampoline and differs from a later one", so this line needs no further change; the quote above is from 59c7426.
  - Fix: Line and quote from origin/main at 59c7426. A call through `delegate*` is an indirect `calli`; the target is never inlined. On Unity's Mono (x64 player) evaluating `&M` is a runtime helper call each time (about 43 ns); a pointer taken once after the target was compiled costs the same as a direct call to a non-inlined method; one taken before the target's first call keeps a jump trampoline (+0.9 ns per call). On IL2CPP the pointer is a MethodInfo pointer: each call loads the code address, then calls indirectly; in a Windows x64 Master player that cost about a direct call (pointer hoisted 1.39 ns, `&M` taken inside the loop 1.67 ns, direct call 1.67 ns per iteration), and pointers taken before and after the target's first call were equal. So "≈ a direct call" holds on IL2CPP and for a hoisted pointer on Mono (1.94 against 1.93 ns in a Mono Windows x64 player), not for `&M` evaluated per call on Mono (43.4 ns): a missing condition, not wrong (Mark 2026-12-18). State it per backend: the per-evaluation cost and the identity problem are Mono only (on Mono an early pointer differs from a later one, so do not compare them for identity there; on IL2CPP `&M` is free and pointers taken before and after the first call are equal); taking pointers once into a `static readonly` field or startup table stays the default because it costs nothing on either backend. L4's "a call is just a call": own entry above.
  - Findings: A15-F01 (E1, E4), A15-F02 (E1), A15-F03 (E4), Z016-F02 (E5, E1), V05-F08 (E5, E4) (UNSAFE-24)
- L6 "with limited support for unmanaged calling conventions" — **missing condition**
  - Closed: applied in PR #48 (49c1d84); origin/main at 24762d8 L14 reads "// Unmanaged calling conventions: managed and explicit Cdecl/Stdcall/Thiscall/Fastcall compile; extensible ones are not" and L15 reads "[UnmanagedCallersOnly] needs a self-declared attribute type; verified in Windows x64 Mono and", so this line needs no further change; the quote above is from 59c7426.
  - Fix: Line and quote from origin/main at 59c7426. Per the 6000.6 Manual, unmanaged function pointers are supported and extensible calling conventions are not; probes compile only managed and explicit `Cdecl`/`Stdcall`/`Thiscall`/`Fastcall` conventions, and `UnmanagedCallersOnly` needs a self-declared attribute type. Function pointers need Allow 'unsafe' Code. A self-declared `[UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]` static method ran in Windows x64 Mono and IL2CPP Master players (6000.6.11f1): a native DLL called it through the pointer from `&M`, managed code called it through the `delegate* unmanaged[Cdecl]`, and two `&M` gave the same pointer; never call it directly from managed code: IL2CPP throws `ExecutionEngineException`, also through `MethodInfo.Invoke` and a delegate from `Delegate.CreateDelegate`, while the Mono player ran it through both. A native loop calling it cost 4.58 ns per call on IL2CPP and 10.4 ns on Mono, 6% and 13% less than a `[MonoPInvokeCallback]` delegate pointer. Android ARM64, iOS, Web and Mono ARM64 are unverified.
  - Findings: A02-F06 (E4, E1), V05-F09 (E5) (UNSAFE-25)
- L9 "skips zeroing a large stackalloc (initlocals memsets it by default)" — **missing condition**
  - Fix: Default zeroing is not complete everywhere: on Windows x64 Mono (Editor, play mode, Mono players) a `stackalloc` of 4080 B or more is zeroed only for the size modulo 4096, so whole 4 KB pages keep stale stack data even with `localsinit`; clear such buffers yourself or keep zero-dependent buffers under 4080 B. IL2CPP zeroes the full size; Mono ARM64 always zeroes `localloc`. HANDOFF marks the rule as an open decision.
  - Findings: Z007-F01 (E4, E1), A19-F10 (E1, E4)
- L10 "Unity managed code has no such attribute" — **wrong**
  - Fix: The BCL type is missing from Unity's profiles (CS0234), but a self-declared `System.Runtime.CompilerServices.SkipLocalsInitAttribute` compiles and works: IL2CPP 6.6 drops the `memset` after `alloca`, and Unity's Mono x64 drops the `stackalloc` clear (256 B: 18.1 to 2.5 ns per call). Ordinary and struct locals stay zeroed on both backends; Mono ARM64 always zeroes `localloc`. Unity's docs list the feature as unsupported; a skipped buffer must be fully written before it is read. In Burst use `Unity.Burst.CompilerServices.SkipLocalsInitAttribute`.
  - Findings: A02-F04 (E4, E0 for runtime effect), A15-F07 (E4, E1), Z007-F02 (E4, E1), A03-F08 (E1, E4), A19-F10 (E1, E4); A11-F08 (E1, E4), corrected by Z007-F02 (its "no Mono effect" holds for ordinary locals, not `stackalloc`)
  - Conflict: audit (from the 6000.6 Manual) says suppressing `localsinit` is unsupported and a compile error, so show the sample only in Burst; A02-F04, A15-F07 and Z007-F02 show the error comes from the missing type and a self-declared attribute works on both backends; settle by Mark deciding whether knowledge may recommend a route the Manual lists as unsupported.
- L18 "(note that `in` on a non-readonly struct is actually slower)" — **missing condition**
  - Fix: The defensive copy happens only when a non-readonly member is called on the `in` parameter (field reads do not copy, per the audit). Mono and IL2CPP always emit that copy; in Burst 2.0.0 it survives only when the called member is not inlined, and a `readonly` member removes it. Mark structs or members `readonly`.
  - Findings: D08-F03 (E4), refined by Z059-F09 (E4, E2)

## knowledge/compiler-runtime/il2cpp-check-stripping.md

- L7 "[Il2CppSetOption(Option.ArrayBoundsChecks, false)]" — **missing condition**
  - Fix: Line and quote from origin/main at 24762d8. State the reach: the attribute removes il2cpp's per-access null checks and array bounds checks only; checks inside `List<T>`, `Dictionary` and other library code stay, and so do `Span<T>`/`ReadOnlySpan<T>` checks: il2cpp emits span reads, stores and `foreach` as the always-checked `il2cpp_span_get_item` with or without the attribute, and the Windows x64 Master and Release machine code is identical (to drop span checks, iterate the backing array under the attribute or use a pointer). It changes code only in some loops: on NDK clang a single-array read loop already loses its checks (the attribute removes one hoisted null test), while a loop that also writes a second array becomes a vectorized copy only with both options off; on MSVC (Windows x64 Master) it made a 4,096-element `int[]` sum 1.26x faster (0.462 to 0.368 ns per element) and the span loops not at all. It has no effect in Mono players (every timed pair equal). Unverified (audit): no effect in the Editor.
  - Findings: A08-F03 (E4), K08-F06 (E4, E3), A08-F02 (E4), A06-F11 (E1), V07-F01 (E4, E5) for spans, the MSVC gain and Mono players (LOOPS-03); Editor part: audit claim, unverified
- L8 "[Il2CppSetOption(Option.DivideByZeroChecks, false)]" — **wrong**
  - Fix: DivideByZeroChecks is already off by default (il2cpp-generics-limits.md L12), so the line strips nothing and implies the check is on. Add the consequence: with it off, an integer division by zero or `MinValue / -1` is plain C++ division with undefined behaviour; Burst never checks either, even with safety checks forced on (x64 faults, ARM64 `sdiv` returns 0, and the optimizer deletes a check placed after the division). Check every run-time divisor before dividing.
  - Findings: A02-F17 (E4), A08-F04 (E4, E2), H03-F16 (E4, E1), B03-F05 (E1, E4); audit claim agrees
- L— — **gap**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L19 reads "**Class-init tests (IL2CPP)**: `Math.Min`/`Max`/`Abs` call sites get a method prologue plus a `Math` class-init test" and L20 reads "**Static fields in loops**: il2cpp 6000.6.11f1 runs the class-init test and call at most once per method call", so this gap needs no further change.
  - Fix: Missing the class-init cost: on IL2CPP, `Math.Min`/`Max`/`Abs` call sites get a method prologue plus a `Math` class-init test (`Math.Min` stays a call), and a static method that reads a `static readonly` field gets the prologue and test in the caller and again in the inlined callee, while `const` folds away. `Mathf`, `Vector2`, `Vector3`, `Quaternion` and `Matrix4x4` call sites carry no test. Use `const` for numeric constants in hot IL2CPP code. Static fields in loops (checked against origin/main at 49c1d84: the file has no line on class-init checks or static fields): il2cpp 6000.6.11f1 runs the class-init test and call at most once per method call (`CHECKED_LOCAL`; later accesses test a flag register), but MSVC (Windows x64 Master and Release) reloads the static-fields pointer and the fields on every iteration, and `[Il2CppEagerStaticClassConstruction]` removes only the init test, not the reloads: a 4,096-element loop `s += a[i] * X.A + X.B` cost 0.945 ns per element (field initializers or an explicit static constructor), 0.859 ns (eager), 0.883 ns (fields copied into locals before the loop) in a Master player, so copy hot statics into locals. On Mono a class with an explicit static constructor keeps an init check and an init-trampoline call at every access (1.57 against 1.13 ns per element for field initializers, locals 0.895 ns), so use field initializers there.
  - Findings: K08-F08 (E4, E3), A02-F13 (E4), A01-F12 (E4), V06-F07 (E4, E5) (COMP-32)

## knowledge/compiler-runtime/il2cpp-compile-time.md

- L3 "faster than Mono, and the only choice on iOS); set C++ Compiler Configuration to Master" — **missing condition**
  - Fix: Android ARM64 also needs IL2CPP (the 6.6 Manual; Android has no ARM64 Mono), as do tvOS, visionOS, Web, consoles, Linux ARM64, Embedded Linux and QNX. "Faster than Mono" holds for JIT warm-up and native optimization, not per access (see L7). Unverified (audit): Master costs build time and is not only for release builds.
  - Findings: F05-F10 (E4, E1), A06-F01 (E1), K03-F25 (E0, E1, E4), A01-F10 (E1, E4); Master part: audit claim, unverified (COMP-11, COMPAT-15)
- L5 "Sealed classes (`sealed`) help IL2CPP devirtualize; avoid interface and virtual calls" — **wrong**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L5 reads "In Unity 6.6 `sealed` does not make IL2CPP override calls direct; it only makes type tests against the class one pointer compare", so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84. In Unity 6.6 IL2CPP `sealed` does not make override calls direct; it only makes type tests against the class one pointer compare. Virtual and interface calls stay indirect except for non-virtual methods, implicit interface implementations called through the class type and constrained struct calls (see devirtualization.md); Windows Master's whole-program optimization (`/LTCG`) does not change that.
  - Findings: A08-F08 (E4), K04-F17 (E4, E3), Z011-F01 (E4, E3), V06-F04 (E4) (COMP-22)
- L5 "it only makes type tests against the class one pointer compare" — **missing condition**
  - Fix: Line and quote from origin/main at e21e084. Same fix as devirtualization.md L9: sealing also removes IL2CPP's array store check (a reference store into an array of a sealed class 0.63 against 4.6 ns with Incremental GC off, 9.5 against 12.7 ns with it on, Windows x64 IL2CPP Master player).
  - Findings: V10-F05 (E5, E4) (CSG-27)
- L6 "Generic value-type arguments generate specialized code (fast) while reference types share code (no inherent slowdown)" — **wrong**
  - Fix: Value-type specialization holds only under IL2CPP Code Generation = OptimizeSpeed and for generic nesting of at most 6 levels; deeper nesting silently becomes fully shared code (3-6 times slower in the probe), and OptimizeSize shares every value-type instantiation. "No inherent slowdown" is wrong for type-dependent operations: shared reference-type bodies fetch type data at run time (IL2CPP RGCTX lookups; on Mono an rgctx trampoline call emitted per use and not hoisted out of loops, and a per-site `is T` cache costing about 70 ns per check when object types alternate), and Mono does not inline a callee that needs such a lookup. On IL2CPP enum arguments share one body per underlying type. In hot generic code hoist type-dependent reads out of loops or use struct type arguments.
  - Findings: Z040-F05 (E5, E4), A08-F10 (E4), A08-F09 (E4), F03-F06 (E4, E5, E1), C10-F08 (E1, E0), E07-F13 (E2, E1, E4) (COMP-18, COMP-21)
- L7 "IL2CPP converts IL to C++ and runs faster but builds slower" — **missing condition**
  - Fix: Same condition as L3: IL2CPP wins on warm-up (no JIT) and native optimization, but is not uniformly faster per operation: null checks on every access unless stripped, interface calls that scan the receiver's interface table, a locked hash lookup per generic virtual call, class-init checks on static access, shared generic code with run-time lookups. Measure hot paths on each backend that ships.
  - Findings: K03-F25 (E0, E1, E4), A01-F10 (E1, E4) (COMP-11)
- L— — **gap**
  - Fix: Add the LTO mode per target in 6000.6.11f1 Master builds: Android Master defaults to ThinLTO (`-O2 -flto=thin`; Android shows an IL2CPP LTO Mode setting the Manual documents only for Linux), Linux Master full LTO, macOS Master always full, iOS none. Z011-F04's Android "-flto=full" is only the standalone il2cpp default. The mode decides inlining and noreturn inference across generated .cpp files.
  - Findings: Z341-F01 (E4, E1), Z341-F04 (E1, E4)

## knowledge/compiler-runtime/il2cpp-generics-limits.md

- L5 "some generic virtual calls" — **missing condition**
  - Fix: Generic virtual calls appear only as a fallback case; missing that every IL2CPP call to a generic virtual or generic interface method (a method with its own type parameters) does a hashed lookup under a shared reader lock (`GenericVirtualFuncInvoker`, `GenericInterfaceFuncInvoker`). Keep them off hot paths, above all when several threads call them: put the type parameter on the class or interface (`IHandler<T>` with a non-generic `Handle(T)`). Serializers that dispatch nested values through such a method (MemoryPack on netstandard) pay it per nested object. Cost against a plain virtual call not measured. Which generic virtual calls fall back: a generic virtual or generic interface method that wraps its argument and dispatches again gets specialized code for only `--generic-virtual-method-iterations` levels (default 1: only the outermost call site's instantiation); deeper levels run fully shared code without warning or error (6.6 OptimizeSpeed; the option adds one level per pass, up to the depth limit).
  - Findings: C11-F06 (E1, E4), J05-F06 (E1, E4), Z804-F03 (E4, E1) (COMP-25)
- L— — **gap**
  - Closed: item 1 and item 2's code-size cross product applied in PR #43 (8716927), the 6.6 System.Linq per-site figures in PR #49 (24762d8); origin/main at 24762d8 `knowledge/compiler-runtime/il2cpp-generic-virtual-depth.md` L7 reads "Builds stay correct up to depth 64." and `knowledge/compiler-runtime/il2cpp-generic-virtual-depth.md` L9 reads "**Linear code size per site**", so this gap needs no further change (COMP-20's ZLinq half is a pending probe, not part of this Fix).
  - Fix: (1) The fallback list on L5 lacks the depth limit: under OptimizeSpeed, IL2CPP silently compiles generic types nested more than 6 levels deep as fully shared code (an 8-level struct pipeline ran 3-6 times slower than on Mono), with no warning, and the Editor never raises the limit. Depth is 1 plus the deepest generic argument and a generic method counts its own instantiation, so the terminal call of a chain whose type is 6 deep already runs shared; builds stay correct up to depth 64 (no error since the 2018 `NotSupportedException`). `--maximum-recursive-generic-depth=N` through `PlayerSettings.SetAdditionalIl2CppArgs` (experimental, project-wide) specializes depths below N. (2) L5 treats generic virtual methods only as a run-time fallback; it lacks their code-size cross product. IL2CPP emits every instantiation of a generic method declared on an interface for every type that implements it, so a library whose interfaces declare generic methods and are implemented by many structs grows `GameAssembly.dll` with the square of its call sites: Cistern.ValueLinq 0.0.11 measured 6.1 MB at 8 sites and 17.1 MB (2.2 GB of C++) at 40, while `--generics-option=EnableFullSharing` (OptimizeSize) made it linear at 2,176 B per site (run-time cost not measured). For comparison, bytes per `Where/Select/Sum` site over a struct (Conservative stripping, MSVC x64): hand loop 864, LinqFaster 1,984, LinqAF 3,856, System.Linq 12,912. In 6.6 Windows x64 IL2CPP Release player builds (Minimal stripping; checked against origin/main at 49c1d84: L5 has no size figures) System.Linq cost 13,936 B per site with an `int` result and 27,904 B with a distinct struct result type per site (`Select` into the struct, then `Sum` with a selector, one operator more), linear from 8 to 40 sites: count result types as well as element and functor types. Review rule: search a library's IL for generic methods on interfaces and build it at two or three call-site counts before adopting it.
  - Findings: item 1: Z040-F05 (E5, E4), Z804-F02 (E4, E1, E3); item 2: Z771-F09 (E5, E4), V06-F03 (E5) (COMP-20; its ZLinq half not run)
- L— — **gap**
  - Closed: applied in PR #48 (49c1d84); origin/main at 24762d8 L12 reads "**Callbacks from native threads**: IL2CPP attaches and detaches a native thread it does not know around every callback; Mono attaches it once.", so this gap needs no further change.
  - Fix: Checked against origin/main at 59c7426: L11 (native callbacks: `static` plus `[MonoPInvokeCallback]`, one attribute per specialization) agrees and lacks native threads. IL2CPP attaches and detaches a native thread it does not know around every callback, Mono attaches it once. In Windows x64 players (6000.6.11f1) a callback from a new native thread cost 5,949 ns on IL2CPP Master against 4.63 ns on the managed main thread, and 4.76 ns after the thread called the exported `il2cpp_thread_attach(il2cpp_domain_get())` once (from the plug-in, through `GetProcAddress`); Mono cost 52.0 ns from a native thread and 11.8 ns on the main thread with no attach call; a self-declared `[UnmanagedCallersOnly]` export behaved the same (5,938, 4.45 and 4.51 ns on IL2CPP). For frequent callbacks from native worker threads (audio, networking, decoders) attach each worker thread once and detach it before it exits, or queue results natively and drain them from a managed thread. Merged UNSAFE-34 also proposes a new file `compiler-runtime/native-interop.md`.
  - Findings: V05-F13 (E5), D17-F12 (E4, E1), A02-F18 (E4) (UNSAFE-34)

## knowledge/compiler-runtime/inlining-mono-il2cpp.md

- L— — **gap**
  - Fix: Checked against origin/main at c96bc9a: the file says when Mono and IL2CPP inline but not what a one-field wrapper struct costs per call. Mark 2026-12-18: this file is the home, not zero-gc/frame-data-structures.md (whose L4 replaces references with `(index, generation)` but says nothing about the handle's type). A one-`int` `readonly struct` handle (index in the low bits, generation in the high bits) is free on IL2CPP Master but not on Mono: a generation-checked lookup through it cost 10.2-10.4 ns against 3.6-3.7 ns for a bare `int` in a Mono Windows x64 player (2.8x; the JIT inlined neither form by default), 3.10 against 2.15 ns with `[MethodImpl(MethodImplOptions.AggressiveInlining)]` on the lookup (1.44x), and 1.77 against 1.76 ns in IL2CPP Master. In code that also runs on Mono (the Editor, Mono players), mark the handle lookup `AggressiveInlining` or accept 6.6-6.8 ns more per lookup, which matters only in loops of thousands of lookups per frame. The Mono cause (likely the struct copied through stack memory and its field reloaded) is not isolated; two-`int` handles were not measured.
  - Findings: V09-F05 (E5); Z810-F13 (E4) for IL2CPP's identical C++ (DOD-10)

## knowledge/compiler-runtime/inlining.md

- L8 "the call **blocks cross-function optimization**" — **missing backend split**
  - Fix: Line and quote from origin/main at 0886944. Inlining brings that optimization only where the compiler optimizes across the inlined body. Unity's Mono inlines the `Vector3` operators (marked `AggressiveInlining`) but keeps the struct temporaries the inliner creates, so `Vector3` math written per component was still 1.4-2.8 times faster than the operators (6.6 Mono x64 player runtime, two runs on a loaded machine; 1.6x for one multiply and 2.6x for a chain in a Windows x64 Mono player, pinned on a quiet machine). IL2CPP removes them, now measured: il2cpp copies the operators into the caller's generated file as force-inline functions, so Release (no `/LTCG`) inlines them as well as Master, and MSVC compiles `b[i] = a[i] * 5f` to three `mulss` with no call; there per-component writes were 8-22% slower than the operators (each `b[i].x` or `a[i].x` indexes the array again: 6 bounds checks per element against 2), and a `new Vector3(...)` built from a local copy of the element was 1.3-1.5x faster than the operators (Windows x64 IL2CPP Master and Release players, i7-5930K). Hand-expand only measured Mono hot loops, or move them to Burst with `float3`; for code that runs on both backends the constructor-from-a-local form was the only one not slower than the operators on either, except a single multiply on Mono (4% slower). Expanding a chain into one expression can change the last bits of the result on Mono (7,712 of 50,000 elements).
  - Findings: Z762-F02 (E5, E4, E3), A07-F07 (E4, E1), V13-F01 (E5, E4) for the Mono player and IL2CPP figures (NUMERICS-19)
- L8 "The cost of calling a small function isn't the `call` itself" — **missing condition**
  - Fix: The call itself is not free: an empty, predicted call and return costs about 3.3 cycles on Haswell and 4.25 on Sandy Bridge to Ivy Bridge (native x86 measurements), and Sandy Bridge to Haswell keep at most 14-15 calls in flight, so a non-inlined call every 13 or fewer instructions can cap overlap in miss-bound loops (inferred, not measured in Unity). Name this per-call floor next to the lost cross-function optimization; it applies to per-element getters, comparers and interface calls in Mono and IL2CPP hot loops.
  - Findings: Z821-F04 (E2, E0)
- L13 "a hint, not a command; the JIT still refuses when the body is too large" — **missing backend split**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L13 reads "// CoreCLR: a hint, not a command; the JIT still refuses when the body is too large or too branchy (dotnet/runtime#41692); IL2CPP and Mono differ (below)" and `knowledge/compiler-runtime/inlining-mono-il2cpp.md` L5 reads "`AggressiveInlining` makes il2cpp emit a force-inline copy: a real force on clang targets (Android, iOS, Web), a hint on MSVC", so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84. That is CoreCLR. On IL2CPP 6.6 the attribute makes il2cpp emit a force-inline copy: a real force on clang targets (Android, iOS, Web), a hint on MSVC (Windows, Xbox; plain C++ `inline`, which in Windows x64 Release and Master builds left a 20-statement same-file helper inlined either way and pulled in a 60-statement helper that MSVC otherwise called per element). On Unity's Mono it lifts the 20-IL-byte limit, but not for methods with exception handlers, virtual calls, `stackalloc`, or a `throw new` of a non-corlib exception.
  - Findings: K04-F18 (E4, E1, E3), F05-F06 (E1, E4), Z007-F03 (E4, E1), V06-F05 (E4) (COMP-29)
- L20 "translated to a C++ inline hint, usually more aggressive" — **wrong**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L20 reads "IL2CPP: a force on clang targets, a hint on MSVC; plain methods are left to the C++ compiler", so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84. IL2CPP: `AggressiveInlining` is a force on clang and a hint on MSVC; plain methods get no marker and are left to the C++ compiler. On Android Release (`-Os`) a plain callee inlines only up to cost 75 (337 at `-O2`), and nothing inlines across generated .cpp files (other assemblies, shared Generics files) without LTO. On Windows x64 MSVC (Release and Master) the hint mattered only for the larger of two helpers probed: a 20-statement helper inlined without it, a 60-statement helper only with it. Mono: plain callees inline only up to 20 IL bytes; the attribute lifts that, with the exceptions above.
  - Findings: K04-F18 (E4, E1, E3), H01-F14 (E4, E1), F05-F06 (E1, E4), V06-F05 (E4) (COMP-29)
- L20 "Mono ⚠️ weak" — **missing condition**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L20 reads "and many math calls never inline" and `knowledge/compiler-runtime/inlining-mono-il2cpp.md` L7 reads "**Math calls that never inline on Mono**: `MathF.*` and float overloads such as `Math.Abs(float)` are icalls behind a ~300-byte managed-to-native wrapper", so this line needs no further change (Mark 2026-12-18: COMP-46 may refine the list later); the quote above is from 3a16532.
  - Fix: Name the math calls that never inline on Unity's Mono: `MathF.*` and float overloads such as `Math.Abs(float)` are icalls behind a ~300-byte managed-to-native wrapper (`Mathf.Abs` about 9 ns, `Mathf.Approximately` about 120 ns on the x64 player runtime); `Mathf`'s trig wrappers call icalls and `Mathf` has no `AggressiveInlining`; many UnityEngine math methods (`Quaternion.Euler`, `Slerp`, `LookRotation`, `Matrix4x4.inverse`, `TRS`, `Bounds.Contains` and others) are native calls. The double `Math.Sqrt`/`Abs`/`Floor` inline on x64; on ARM64 Mono no math call is an intrinsic. Keep these out of Mono hot loops, write own `AggressiveInlining` helpers, or move the loop to Burst. Measured in Windows x64 players (line and quote from origin/main at 49c1d84): `Math.Sin` 15.4 ns per call on Mono against 8.26 ns on IL2CPP (about 7 ns of Mono wrapper around the `sin` itself), `MathF.Sin` 29.7 ns on Mono (2x `Math.Sin`) against 6.83 ns on IL2CPP.
  - Findings: Z326-F06 (E5, E4), F02-F10 (E4, E5), F03-F04 (E4, E1), B19-F15 (E4), A07-F07 (E4, E1), A07-F18 (E1), V05-F10 (E5) (UNSAFE-26)
- L21 "The JIT almost never inlines a method containing a `throw`" — **missing backend split**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L21 reads "CoreCLR's JIT almost never inlines a method containing a `throw`" and "On Mono and IL2CPP the helper pays only under conditions", with the detail in `knowledge/compiler-runtime/inlining-mono-il2cpp.md` L9, so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84. That is CoreCLR's inliner. Unity's Mono: an inline `throw new` of a non-corlib exception blocks inlining even with `AggressiveInlining` (corlib exceptions built with string arguments do not); without the attribute neither the inline-throw nor the helper form inlines, with it only the helper form can. IL2CPP: the inline throw is already a cold block after the return; a `NoInlining` helper in the same class shrinks the function (25 against 42 ARM64 instructions at `-O2`), but one in another assembly adds register saves and loop reloads (33) unless the build uses full LTO; ThinLTO (Android Master default) does not help. Windows x64 (MSVC 14.52): Master (`/LTCG`) gives the cross-assembly helper the same 6-instruction loop as a same-class one (known not to return); Release (no `/GL`) keeps it as a call in the loop's slow path followed by a second bounds compare.
  - Findings: C02-F01 (E4, E1), F05-F06 (E1, E4), H01-F13 (E4, E1), Z341-F04 (E1, E4), V06-F06 (E4) (COMP-30)
- L22 "use BenchmarkDotNet's DisassemblyDiagnoser to see whether the `call` disappeared" — **wrong**
  - Fix: DisassemblyDiagnoser shows RyuJIT code for CoreCLR jobs, or for Mono jobs a `mono --compile` listing that ignores Unity's class library and runtime options; it never shows IL2CPP or Burst code. For Unity, read the IL2CPP-generated C++ and its native disassembly, or the Burst Inspector (audit).
  - Findings: O10-F10 (E1, E4), C02-F24 (E1; BenchmarkDotNet hosts its own .NET process, never a Unity runtime)
- L— — **gap**
  - Fix: Add Burst: `AggressiveInlining` becomes `alwaysinline`, plain methods `inlinehint`. Add the cost side: force-inlining large methods grows code and compile time. Unverified (audit): add the condition to inline only where a measurement shows the call matters.
  - Findings: F05-F06 (E1, E4), K04-F18 (E4, E1, E3)

## knowledge/compiler-runtime/loop-transforms.md

- L5 "MSVC neither unswitches nor unrolls il2cpp loops (Master and Release)" — **missing condition**
  - Held (Mark, 2026-12-19, HANDOFF Decision ~02:15): not part of the V11 knowledge PR; L5 stays unchanged until a probe of more loop shapes, IL2CPP Master and Release, has run, and its result decides this fix.
  - Fix: Line and quote from origin/main at ab010d1. Holds for the array loops measured (V07-F10: rolled sum and map loops ran one element per iteration), but not for every loop: in a Windows x64 IL2CPP Master player MSVC compiled the sunk `s += i * i` kernel (no array access; a `[MethodImpl(NoInlining)]` method called with the constant argument 16,384) as a 2x unrolled `imul`/`add` loop (`dumpbin`). State the claim for the bounds-checked array loops it was measured on; Release not checked for this kernel.
  - Findings: V11-F05 (E4), V07-F10 (E4, E5) (MEAS-11, LOOPS-24)

## knowledge/compiler-runtime/optimization-ladder.md

- L5 "Typical gain" — **missing condition**
  - Fix: Unverified (audit): the gains (10–1000x, 2–10x, 2–20x, 1.2–3x, 4–16x, 1.1–2x) carry no source, backend, architecture or workload; L11 mixes SIMD with multicore, and memory-bound loops gain little. L11's 4–16x assumes up to 16 float lanes: in Unity 6.6 vector code has at most 8 float lanes, only on the Burst AVX2 target (4 on SSE and Neon); Burst has no AVX-512 target and Unity has no `Vector512` route. State conditions or drop the numbers.
  - Findings: C07-F01 (E1, E4), G11-F06 (E1, E2, E4), C07-F02 (E1, E4) for the lane count; rest: audit claim, unverified (SIMD-03, SIMD-15)
- L9 "SoA, struct field ordering, sequential access, false-sharing elimination | 2–20×" — **missing backend split**
  - Fix: Measured for SoA on i7-5930K release players: the 2-20x held only in Burst; in Mono and IL2CPP managed loops SoA gave 0.66-1.22x against AoS. For passes over 1 or 2 of 6 fields SoA against a lean 24-byte struct gave 3-12x in Burst (8-20x against a 64-byte record), at most 2.3x on IL2CPP (one-field read 1.3-2.3x; two-field update 1.8x only in DRAM) and 0.61-1.01x on Mono. With 6 parallel Burst jobs over DRAM-sized data SoA beat the lean struct and blocks by at most 1.06x (shared memory bandwidth binds at about 3 cores), while dropping cold fields (64-byte record to 24-byte struct) still gave 2.6x. State backend, fields per pass and thread count with the number.
  - Findings: Z793-F07 (E5), Z793-F09 (E5), Z793-F11 (E5) (LAYOUT-14, LAYOUT-11)
- L14 "Work the layers in order." — **missing condition**
  - Fix: Unverified: the absolute order conflicts with the core HARD RULE to apply every fitting layer while writing; cheap L3 habits such as a throw helper do not wait for L2.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): that cheap L3 habits do not wait for L2 is a design choice reconciling this ladder with the core hard rule, not a checkable fact.
- L14 "For benchmarking method, see [benchmarking methodology]" — **missing backend split**
  - Fix: BenchmarkDotNet measures CoreCLR (and Unity's Mono only outside the engine); it cannot measure IL2CPP, Burst, the Editor or players, and its MemoryDiagnoser reads 0 on Unity's Mono. Point Unity measurement to the Performance Testing package as well.
  - Findings: O10-F10 (E1, E4)
- L— — **gap**
  - Fix: The ladder has no loop-level layer and L3 (L10) lists no loop transforms, although which compiler does them differs by backend. Burst (LLVM 21) hoists invariant arithmetic, unswitches invariant `bool` and `switch` mode tests into separate loops, and fully unrolls constant trip counts up to about 56 short iterations, but does no partial or runtime unrolling of scalar loops; IL2CPP gets loop transforms from the platform C++ compiler, and MSVC 14.52 (Windows x64 Master and Release, checked against origin/main at 24762d8: L10 still lists none) neither unswitches nor unrolls il2cpp loops; Unity's Mono applies none. On Mono and IL2CPP hoist invariant work by hand and, where a mode test in a measured hot loop matters, write one loop per mode: in Windows x64 players a hand-unswitched loop over 4,096 `int`s ran 1.22x faster on Mono and 1.25x on IL2CPP (Master and Release) when the body was a plain add, and for a square-and-add body 1.14x on Mono and not faster on IL2CPP. Do not hand-unroll by default: unrolling a loop-carried chain gains nothing in Burst (use independent accumulators); a 4x hand unroll gained 1.22-1.25x on IL2CPP Master and Release for an `int` sum and a store loop, and on Mono 1.1x for the sum (1.3x with four accumulators) and nothing for the store loop, so measure per body. Hot loop bodies should stay within the micro-op cache (about 1.5K to 6K ops depending on core, halved under SMT). research/merged/loops.md proposes a new file, knowledge/compiler-runtime/loop-optimization.md; home (Mark 2026-12-18, V07 fold questions): this file, as a row in the ladder (a companion topic if it is full), together with the Gaps entry "Division and modulo in managed loops".
  - Findings: H03-F05 (E4, E1), H03-F17 (E4), H03-F06 (E4, E2, E1), G04-F05 (E1, E4), G11-F07 (E1, E4), V07-F09 (E4, E5) (LOOPS-21), V07-F10 (E4, E5) (LOOPS-24; its Burst part not run)

## knowledge/compiler-runtime/runtime-compatibility.md

- L4 "hot-update framework (HybridCLR, ILRuntime, xLua)" — **wrong**
  - Fix: Unverified: xLua is a Lua binding, not a C# assembly interpreter; do not list it with HybridCLR and ILRuntime.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B, web reading per Mark 2026-12-18): holds in part: xLua is a Lua scripting binding for C# (Lua scripts that call and are called by C#), not a C# assembly interpreter like HybridCLR or ILRuntime; its hotfix feature replaces C# method bodies with Lua functions after build-time IL injection (HOTFIX_ENABLE symbol, XLua/Generate Code, types listed in a [Hotfix] config), only for code under Assets, not static constructors, generic types per closed instantiation (github.com/Tencent/xLua README and Assets/XLua/Doc/hotfix.md, master, read 2026-12-18, E1).
- L8 "Constrained by `allowUnsafeCode`" — **wrong**
  - Fix: Unverified: since C# 7.2, `Span` and `stackalloc` into a `Span` are safe code; only pointer-typed `stackalloc` needs unsafe.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `Span<T>` with `stackalloc` is safe code since C# 7.2 and compiles without `/unsafe` against Unity's references at C# 9; only pointer-typed `stackalloc` needs unsafe (A05-F17, E1/E4).
- L9 "AggressiveInlining / sealed devirtualization" — **wrong**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L9 reads "inlining ✅ (a force on clang, a hint on MSVC:" and "sealed ❌: override calls stay virtual, also under MSVC `/LTCG`", so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84. Sealed devirtualization does not happen on either Unity backend in 6.6 (override calls stay virtual, also under MSVC `/LTCG`; see devirtualization.md). `AggressiveInlining`: IL2CPP forces inlining on clang targets and hints on MSVC (plain C++ `inline`: on Windows x64 a 20-statement helper inlined with or without it, a 60-statement one only with it); Mono honors it past its 20-IL-byte limit, with exceptions (exception handlers, virtual calls, `stackalloc`, non-corlib `throw new`).
  - Findings: Z011-F01 (E4, E3), F03-F01 (E4, E1), K04-F18 (E4, E1, E3), F05-F06 (E1, E4), V06-F04 (E4) (COMP-22), V06-F05 (E4) (COMP-29)
- L10 "SIMD: hardware intrinsics" — **missing condition**
  - Fix: The "not available" cells hold for .NET `System.Runtime.Intrinsics` (not in .NET Standard 2.1, per the audit). Unity's `Unity.Burst.Intrinsics` (X86 up to AVX2, Arm Neon) compile under Mono and IL2CPP but accelerate only under Burst; outside Burst every `IsXXXSupported` is false, x86 intrinsics run slow C# reference code and Neon intrinsics throw.
  - Findings: B06-F01 (E4, E1), B06-F05 (E4, E1)
- L12 "Function pointers `delegate*`" — **missing condition**
  - Fix: Add that function pointers need Allow 'unsafe' Code, and that only managed and explicit classic calling conventions work; extensible calling conventions are unsupported (6000.6 Manual).
  - Findings: A02-F06 (E4, E1)
- L13 "Dynamic codegen (Emit / expression trees)" — **missing condition**
  - Fix: The Mono cell depends on the platform having a Mono backend (Android ARM64 needs IL2CPP). The IL2CPP cell is wrong for expression trees: under AOT `Expression.Compile` runs on the expression interpreter (slow, not forbidden), while `Reflection.Emit` compiles but throws `PlatformNotSupportedException` at run time (see aot-prohibitions.md L3). Unverified (audit): it also depends on the API Compatibility Level.
  - Findings: F05-F10 (E4, E1), A06-F05 (E4), A06-F04 (E4); API level part: audit claim, unverified (COMP-11, COMPAT-14)
- L14 "New value-type generic instantiation | ✅ | ⚠️ needs AOT manifest" — **wrong**
  - Fix: An instantiation IL2CPP did not find at build time does not fail: it runs silently on the fully shared fallback, which works for any type argument but is slower (size and reference/value kind unknown at compile time). Making the instantiation statically visible (never-called code naming it, or a `UsedOnlyForAOTCodeGeneration` method) is needed for speed, not for it to run.
  - Findings: A06-F07 (E1), A01-F16 (E1), Z040-F05 (E5, E4) (COMP-18, COMP-21)
- L16 "If you know a newer version has lifted one of these limits, go with" — **wrong**
  - Fix: Unverified: this contradicts the evidence and never-guess policy; the matrix carries no Unity version or date. Pin it to Unity 6.6 and cite each cell.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): the Fix follows the repo's never-guess rule (AGENTS.md rule 1); pinning the matrix to Unity 6.6 and citing each cell is policy, not a Unity fact.
- L— — **gap**
  - Fix: Add a Burst column and a Unity 6.6 baseline row (C# 9; .NET Standard 2.1 or .NET Framework API level; Mono class library). Add rows: `Vector<T>` (not accelerated on Mono or IL2CPP), `CollectionsMarshal` (missing in 6.6), `SkipLocalsInit` (Manual: unsupported; a self-declared attribute works, see function-pointers.md and its conflict). Unverified (audit): rows for `Unsafe`, `MemoryMarshal`, interpolated string handlers (C# 10), static abstract members and generic math, ref fields (C# 11), init-only setters and covariant returns (unsupported in 6.6).
  - Findings: D06-F01 (E4, E1), D06-F03 (E4), A11-F01 (E4), A15-F07 (E4, E1), Z007-F02 (E4, E1)

## knowledge/compiler-runtime/unsafe.md

- L7 "ReadOnlySpan<Quote> quotes = MemoryMarshal.Cast<byte, Quote>(packetBytes);" — **missing condition**
  - Closed (except the unverified preconditions): applied in PR #48 (49c1d84); origin/main at 24762d8 L10 reads "// Cast throws if either type is or contains a reference, and silently drops a tail shorter than one Quote: check that" and L12 reads "// Never read a bool field of Quote: validate the raw byte first", so the `bool` part and the class B parts need no further change; the quote above is from 3a16532. `StructLayout`/`Pack`, wire endianness and ARMv7 alignment are not applied: unverified.
  - Fix: Unverified: state the preconditions: an unmanaged type without references, `StructLayout` and `Pack`, wire endianness, alignment on ARMv7, and a byte length divisible by the element size. Measured (line and quote from origin/main at 59c7426): a `bool` field reinterpreted from a byte other than 0 or 1 reads differently per backend and per site, so validate the raw byte (`raw != 0`, or reject anything but 0 and 1) before a `bool` exists and never read the `bool` field of a reinterpreted struct: in Windows x64 players a byte of 2 took `if (b)` but compared unequal to `true` on Mono and in IL2CPP fields and array elements, an IL2CPP `bool` parameter turned `b ? 1 : 0` into 2 (MSVC 14.52; other C++ compilers may differ), and Burst read a `NativeArray<bool>` element or a `bool` argument of 2 as `false`.
  - Findings: V05-F01 (E5, E4) for the `bool` part (UNSAFE-12); rest: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds in part: Unity 6.6 `MemoryMarshal.Cast<TFrom,TTo>` throws (`ThrowInvalidTypeWithPointersNotSupported`) when either type is or contains a reference, and computes the result length as `length * sizeof(TFrom) / sizeof(TTo)` with unsigned division, so a byte length that is not a whole number of elements silently drops the tail; `StructLayout`/`Pack`, wire endianness and ARMv7 alignment are properties of the packet type and target, not of `Cast`, and were not checked here (MonoBleedingEdge/lib/mono/unityjit-win32/mscorlib.dll IL of `System.Runtime.InteropServices.MemoryMarshal.Cast`, read with ikdasm, E4).
- L17 "Toolbox: Unsafe.As / Unsafe.Add / MemoryMarshal.GetReference / GetArrayDataReference" — **wrong**
  - Closed: applied in PR #48 (49c1d84); origin/main at 24762d8 L26 reads "// Toolbox: Unsafe.As / Unsafe.Add / MemoryMarshal.GetReference (MemoryMarshal.GetArrayDataReference is missing in" and L27 reads "Unity 6.6: use MemoryMarshal.GetReference(array.AsSpan()) or fixed)", so this line needs no further change; the quote above is from 3a16532.
  - Fix: `MemoryMarshal.GetArrayDataReference` (.NET 5+) is missing in Unity 6.6; use `MemoryMarshal.GetReference(array.AsSpan())` or `fixed`. `Unsafe.As` is available.
  - Findings: A11-F01 (E4)
- L33 "in 90% of cases the safe API is already the same speed" — **missing backend split**
  - Fix: Line and quote from origin/main at 24762d8, same line at 49c1d84 (L22 at 59c7426; PR #48 added the bit-converter and `BinaryPrimitives` figures to the line, not the span part). Holds on linked IL2CPP builds, where span indexing was timed equal to array indexing (Release x64; 1.03 times for a 4,096-element `int` sum in a Windows x64 Master player, V07-F01, where span indexing is the inline `il2cpp_span_get_item` check). On Unity's Mono a span index loop runs about 1.5 times an array loop (Z040-F03's loop; 1.19 times for another shape in a Windows x64 player, V05-F14, where IL2CPP Master ran the span loop in about half the `int[]` loop's time; 1.38 times for a 4,096-element `int` sum, V07-F01) and only pointers avoid bounds checks, so in Mono-only hot loops the array or pointer form is faster. Per API, in Windows x64 players: the safe bit converters (`BitConverter.SingleToInt32Bits` and the reverse) cost the same as `Unsafe.As` on a local or a pointer cast on both backends (Mono 1.10 ns per element, IL2CPP Master 0.64 ns); `BinaryPrimitives.ReadInt32LittleEndian` cost 1.2x `Unsafe.As<byte, int>` on IL2CPP (0.68 against 0.55 ns per read) but 18x on Mono (15.8 against 0.86 ns), so for binary reads on Mono the safe API is not the same speed (serialization-packets.md L3).
  - Findings: Z040-F03 (E5, E4), F05-F04 (E1, E4), V05-F03 (E5, E4), V05-F02 (E5, E4) (UNSAFE-02, UNSAFE-18), V05-F14 (E5) (UNSAFE-41), V07-F01 (E4, E5) (LOOPS-02)
  - Conflict: same as bounds-check-elimination.md L14 (IL2CPP span indexing: A08-F03 and D08-F06 versus Z040-F03; settled for MSVC by V07-F01; clang builds not read; see Conflicts).
- L— — **gap**
  - Closed (except the Burst notes and `PinGCArrayAndGetDataAddress`): applied in PR #48 (49c1d84); origin/main at 24762d8 L5 reads "Pointers, `fixed`, pointer `stackalloc` and function pointers need an unsafe context, enabled per assembly", L17 reads "// pin once outside the loop", L28 reads "// Unity-native: UnsafeUtility.As / AsRef / AddressOf / ReadArrayElement / MemCpy; NativeArray: GetUnsafePtr (NativeArrayUnsafeUtility)" and L30 reads "without unsafe code: FixedString and FixedList (Collections package)", so those parts need no further change. The Burst pointer and `[NoAlias]` notes are unverified (not covered by the Verify result); `UnsafeUtility.PinGCArrayAndGetDataAddress` is left out because 6000.6.11f1 marks it `[Obsolete]` (use `GCHandle`).
  - Fix: Unverified: missing the Allow 'unsafe' Code / `allowUnsafeCode` requirement; Unity-native equivalents (`UnsafeUtility.As`, `AsRef`, `AddressOf`, `ReadArrayElement`, `MemCpy`, `PinGCArrayAndGetDataAddress`; `NativeArray` `GetUnsafePtr`); `FixedString` and `FixedList` as alternatives to fixed buffers; Burst pointer and `[NoAlias]` notes; pinning cost. Pinning cost now measured (checked against origin/main at 59c7426; L11 shows a `fixed` pointer scan and agrees): in Windows x64 players a pin inside a loop cost 0.3-2.1 ns per iteration on Mono (the span form 2.1 ns, `&arr[0]` the cheapest) and 0-0.65 ns on IL2CPP Master over one pin outside the loop, and per non-inlined call the span forms cost Mono 1.2-1.4 ns more than reading the span without a pin, so pin once outside hot loops. `fixed (T* p = arr)` gives a null pointer for a null or empty array and the span form for an empty span, while `fixed (T* p = &arr[0])` throws `IndexOutOfRangeException` on an empty array (both backends).
  - Findings: pinning cost: V05-F04 (E5, E4) (UNSAFE-10); rest: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: `UnsafeUtility.As`, `AsRef`, `AddressOf`, `ReadArrayElement`, `MemCpy` and `PinGCArrayAndGetDataAddress` are documented in Unity 6.6 (Documentation/en/ScriptReference/Unity.Collections.LowLevel.Unsafe.UnsafeUtility.*.html), `NativeArrayUnsafeUtility.GetUnsafePtr` too, and `FixedString` and `FixedList` ship in the Collections package (Unity.Collections/FixedString.gen.cs, FixedList.gen.cs); Allow 'unsafe' Code is A03-F07 (E1).
- L— — **gap**
  - Closed: applied in PR #48 (49c1d84); origin/main at 24762d8 L35 reads "**Never write read-only data through unsafe code** (`static readonly` fields, string literals, RVA static data): the result differs per backend.", so this gap needs no further change.
  - Fix: Checked against origin/main at 59c7426: no knowledge line forbids writing read-only data through unsafe code. Writing a `static readonly` field through `Unsafe.AsRef` or a pointer gives three results, run in one program in Windows x64 players (6000.6.11f1, Burst 2.0.0): after `Unsafe.AsRef(in V) = 7` on `static readonly int V = 42`, Mono returned 42 from a method compiled before the write and 7 from one first compiled after it, IL2CPP returned 7 from both, and a Burst job 42; an element of a `static readonly` array written at run time was seen by Mono and IL2CPP and not by Burst. Never write `static readonly` data, string literals or RVA static data through pointers; data that changes after initialization is plain `static`, `SharedStatic<T>` for Burst, or a `NativeArray`. Merged UNSAFE-11 proposes a new file `compiler-runtime/unsafe-correctness.md`.
  - Findings: V05-F05 (E5), D04-F09 (E1), A07-F14 (E1), A06-F12 (E1, E0), B03-F06 (E1, E4) (UNSAFE-11)
- L— — **gap**
  - Fix: Checked against origin/main at 3029854: L29-L30 name `fixed` buffers and, without unsafe code, `FixedString` and `FixedList`; no line says that `[InlineArray(N)]` fails with CS9171 in Unity 6.6 or names the C# 9 substitute for unmanaged element types a `fixed` buffer cannot hold (such as `Vector3`): a sequential struct of N fields of that type exposed through a static `AsSpan(ref T b) => MemoryMarshal.CreateSpan(ref b.e0, N)` (a struct instance method cannot return a span over `this` at C# 9). Executed in Windows x64 Mono and IL2CPP Master players with eight `Vector3` fields and with five 6-byte fields: contiguous fields at the element size (96 and 30 bytes, no padding between elements), every span element at its field's address, writes visible both ways, struct copies independent, a range check per span index (`IndexOutOfRangeException` past N), also as a class field after `GC.Collect()` and as an array element. The span's lifetime is not compiler-checked beyond the `ref` parameter: never let it outlive the struct. Assert the size with `UnsafeUtility.SizeOf<T>()`. Burst vectorization of loops over such spans not checked.
  - Findings: V08-F02 (E5), A17-F06 (E1, E4), A14-F28 (E2, E4) and A05-F12 (E4) for CS9171, A17-F05 (E4, E1) for the lifetime caveat (LAYOUT-05)

## knowledge/csharp-rules/csharp-language-rules.md

- L9 "use the three-tier buffer strategy: `stackalloc` ≤512 B" — **missing condition**
  - Fix: Add: Unity's Mono never inlines a method that contains `stackalloc`, so keep it out of tiny hot helpers; Mono on ARM64 always zeroes the block, so skipping `localsinit` saves nothing there. The 512 B cap stays below the 4080 B size from which Mono on Windows x64 leaves the buffer partly unzeroed (clear such buffers yourself).
  - Findings: A19-F10 (E1, E4), Z007-F01 (E4, E1)
- L9 "ArrayPool/ListPool" — **missing condition**
  - Fix: Same fix as write-zero-alloc-strings-closures-buffers.md L6 (`ArrayPool<T>.Shared` limits on Unity 6.6); this line repeats that recommendation. The IL2CPP trim is settled: Unity's Mono re-allocates `Shared` arrays after every GC, IL2CPP players kept 1024-element and 64K-`char` arrays but re-allocated a 64 KB `byte[]` after most forced and some automatic collections (V01-F14, V02-F18); state the Mono re-allocation and the 1,048,576-element limit and keep per-frame buffers resident.
  - Findings: D08-F10 (E4), Z031-F02 (E5, E4, E1), D04-F20 (E1), V01-F14 (E5)
- L9 "an enum used as a dictionary key on legacy Mono" — **outdated for 6.6**
  - Fix: Unverified: the legacy Mono runtime does not ship with Unity 6.6, and the repo's gc-allocation/boxing.md says Unity 6.6's Mono and IL2CPP do not box enum dictionary keys; drop the item or restate it for 6.6.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: enum dictionary keys and enum comparers do not box in Unity 6.6 on either backend (D12-F05), and legacy Mono is not in 6.6, so the item is outdated and the fix is right.
- L9 "`params`" — **wrong**
  - Fix: Unverified: a `params` call allocates its argument array for any element type; boxing happens only when value types are passed as `object` (for example into `params object[]`). List `params` as an array allocation, not as boxing.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: a `params` call builds an argument array, and boxing adds only when value types go to `params object[]` (J06-F21 measured 68 bytes for the array plus a boxed `int`; A09-F09 lists the boxing sources).
- L10 "structs larger than 16 B are passed with `in`" — **missing backend split**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L10 reads "**[HARD RULE] Struct parameter passing**: structs go by `in` from the size given per backend in", linking `write-data-types.md`, so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84. Same fix as write-data-types.md L3; this line repeats that rule (including the Windows x64 timings: on Mono `in` pays from 8 B, on IL2CPP Master no difference up to 16 B).
  - Findings: Z162-F03 (E4), Z162-F04 (E1, E4), D08-F03 (E4), V06-F10 (E5, E4) (COMP-39)
- L11 "use the NonAlloc physics family" — **missing condition**
  - Fix: Same fix as write-unity-api.md L4 (NonAlloc only for 3D; Physics2D NonAlloc methods are obsolete); this line repeats that rule.
  - Findings: B19-F19 (E4), B19-F17 (E4)
- L14 "`try`/`catch` on a hot path is acceptable; `throw` is not." — **missing backend split**
  - Fix: The entry cost of a `try` is small, but on Mono any exception clause (try/catch, try/finally, `using`, `lock`, and the try/finally that `foreach` over `List<T>` creates) stops the method from inlining and keeps handler-live locals in memory: keep the `try` in an outer, non-hot method and use an indexed `for` in tiny hot helpers. IL2CPP emits C++ `try` blocks; in Burst `finally` does not run on the exception path and a throw aborts in players. Effect size not measured. Unverified (audit): the Web "Enable Exceptions" setting also changes the cost.
  - Findings: C10-F06 (E1, E4, E0 for the size of the effect), A07-F05 (E1); Web part: audit claim, unverified
- L15 "everything else is `async UniTask/Task`" — **missing condition**
  - Fix: Unverified: `Task` allocates per call; name Unity 6's `Awaitable` alongside UniTask as the default, as write-zero-alloc-pools-boxing-logging.md L7 does.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `Awaitable` instances are pooled and do not allocate a box per call, unlike `Task` (A01-F26, A09-F18).

## knowledge/csharp-rules/documentation.md

- L6 "Overrides and interface implementations get no comment (they inherit the base docs)" — **missing condition**
  - Fix: Unverified: when XML documentation output is enabled, undocumented public overrides can raise CS1591; state that condition (xml-doc-tags.md explains the `<inheritdoc/>` trade-off).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class C): probe to build: Editor-only: compile an assembly with XML documentation output on and one undocumented public override, read whether CS1591 is reported; changes documentation.md L6 (the condition on the no-comment rule).
- L— — **gap**
  - Fix: Unverified: the `<returns>` exemption (L7) lists `void`, `Task` and `UniTask` but not the non-generic `Awaitable` (Unity 6) or `ValueTask`.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: `Awaitable` is a documented Unity 6.6 type (Documentation/en/ScriptReference/Awaitable.html) and non-generic `Awaitable` and `ValueTask` carry no result, so the `<returns>` exemption list is incomplete.

## knowledge/csharp-rules/five-goals.md

- L7 "what can be event-driven isn't polled" — **missing condition**
  - Fix: Unverified: events are not always cheaper: `event +=` reallocates the invocation list and event-driven progression needs the signal-trust audit (universal rule 10); polling can be cheaper for values that change every frame.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: events are not free (the `+=` allocation question is the probe for allocation-free-events.md L3), and polling can be cheaper for per-frame values; signal-trust audit is the repo's own rule 10, so the condition is a wording addition, keep worded as a recommended default (Mark 2026-12-18).

## knowledge/csharp-rules/precedence-and-applicability.md

- L9 "The cold-path exemption covers only editor tooling, one-off scripts, and initialization code." — **missing condition**
  - Fix: Unverified: initialization is cold only outside play; spawn peaks are hot, and loading work such as pool warm-up causes load hitches that this rule does not address.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): that initialization during play and loading hitches fall outside the cold-path exemption is a design default, not a checkable fact.

## knowledge/csharp-rules/static-reset-no-domain-reload.md

- L5 "Unity 6.6 manual: domain reload is off by default on Play" — **missing condition**
  - Fix: Domain reload on entering Play mode is off by default from Unity 6.5. Unverified (audit): this is the default of new projects; upgraded projects keep their Enter Play Mode setting.
  - Findings: A01-F21 (E1); new-versus-upgraded part: audit claim, unverified
- L6 "`[OnEnteringPlayMode]` / `[OnExitingPlayMode]` on static methods" — **missing condition**
  - Fix: `[OnEnteringPlayMode]`, `[OnExitingPlayMode]`, `[AutoStaticsCleanup]`/`[NoAutoStaticsCleanup]` and the UAL analyzers exist from Unity 6000.5. Unverified (audit): older projects reset statics with `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.
  - Findings: A01-F21 (E1); older-version fallback: audit claim, unverified
- L7 "(UAL warnings)" — **wrong**
  - Fix: UAL0010 to UAL0013 are compile errors in 6.6, not warnings: with the analysis on, a class with unannotated mutable statics fails the Editor compile (`static readonly` arrays and constants are not reported). The Manual's table also says warnings; the probe disagrees.
  - Findings: Z126-F08 (E4)
- L7 "enable with `build_property.UnityEnableAutoStaticsCleanupAnalysis = true` in a `.globalconfig` next to the `.asmdef`" — **missing condition**
  - Fix: The file needs `is_global = true`, otherwise Unity passes it but its lines have no effect (the 6.6 Manual says `is_global` can be omitted; the probe disagrees). Unity passes exactly one `.globalconfig` per assembly: `<asmdef name>.globalconfig` beside the asmdef, else `Default.globalconfig`; nothing is merged, so repeat shared lines in each file.
  - Findings: Z126-F08 (E4), Z126-F06 (E4)
- L— — **gap**
  - Fix: Add: domain reload settings affect only Editor Play mode; players start with fresh statics. The `[AutoStaticsCleanup]` generator's reset registration has no `UNITY_EDITOR` guard and compiles into players: once per cleaned type at type initialization it creates a delegate and a cleanup object, takes a lock, inserts into a list and adds a static constructor (on IL2CPP that brings class-initialization checks on static access from other types). Not measured; small unless hundreds of types are annotated or the static constructor first runs inside a hot loop. This corrects A01-F21's "Editor only".
  - Findings: Z126-F08 (E4), A01-F21 (E1) corrected by Z126-F08
- L— — **gap**
  - Fix: Line from origin/main at e21e084: L9 "**Initializer traps**" covers static constructors, but no knowledge file covers C# 9 module initializers (a self-declared `ModuleInitializerAttribute` compiles; Unity lists them as unsupported). Add: a module initializer runs at a different moment per backend. Source-only, not for a PR yet: it runs once per domain (spec and Mono source), so with domain reload off it would not run again for the next Play session; not executed in the Editor (COMPAT-03's Editor probe is open). In Windows x64 players IL2CPP Master ran every module initializer, of assemblies used or not, inside runtime start-up, 88-95 ms before the first `[RuntimeInitializeOnLoadMethod]` callback (`SubsystemRegistration`); Mono ran an assembly's initializer right before its first `SubsystemRegistration` callback, and that of an assembly without callbacks only at its first called method, after the first frame (order identical in 5 of 5 runs; on Mono a small static method the JIT inlined into another assembly does not trigger it). So put setup in `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`, not in a module initializer, and test a library that registers through one (MessagePack v4) in both backends. Whether Unity APIs work inside an IL2CPP module initializer, which runs before engine start-up, was not tested.
  - Findings: V10-F06 (E5), J05-F11 (E5, E1), Z016-F05 (E4, E1), A02-F05 (E4), A15-F10 (E1, E4, E0) (CSG-29, COMPAT-03); once-per-domain part: source only, Editor unexecuted (COMPAT-03)

## knowledge/csharp-rules/universal-hard-rules-1-7.md

- L— — **gap**
  - Fix: Unverified: rule 7 rejects bare cross-thread sharing but names no allowed primitive (`lock`, `Interlocked`, immutable data).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): naming `lock`, `Interlocked` or immutable data as the allowed primitives is a design default (the primitives exist in the Mono and IL2CPP class libraries, A01-F07).

## knowledge/csharp-rules/universal-hard-rules-8-11.md

- L— — **gap**
  - Fix: Unverified: rule 9 bans `?.` on `UnityEngine.Object` but not `??`, which write-lifecycle.md and the core rule also ban.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `??` bypasses Unity's overloaded null operator the same way `?.` does (A09-F01), so rule 9 should list it.

## knowledge/csharp-rules/write-algorithms.md

- L3 "An O(N) call per frame is O(60N) per second." — **missing condition**
  - Fix: Unverified: the figure assumes 60 fps; 30, 90 or 120 Hz targets differ, and big-O drops constant factors. State it as N times the frame rate per second.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): the 60 fps figure is an assumption; stating it as N times the frame rate is arithmetic, not a measurement.
- L4 "No hidden O(N) inside loops: `List.Contains`/`Remove(item)`/`IndexOf`" — **missing condition**
  - Fix: Unverified: for small N a linear scan over a contiguous array can beat hashing, and hash sets cost memory; give an N condition. Swap-remove changes element order; say so.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: an int linear scan beats `Dictionary<int,int>` up to about 12 entries on Unity's Mono (M06-F08), so an N condition is supported, but that figure is a Mono measurement and not a general threshold; swap-remove changes element order by construction.
- L5 "Hoist invariants out of loops (`GetComponent`, config lookups)" — **missing condition**
  - Fix: Hoisting must also cover instance fields, statics, field-held arrays and their counts, and values read through `ref`, `in` or pointers: copy them into locals before a hot loop, keep sums, counters, output cursors and found flags in locals and write them back once after it, and take SoA member spans once per loop instead of a property per element (10-30 times slower on Mono and IL2CPP). Unity's x64 Mono JIT hoists nothing and reloads fields, statics, field-held arrays and `Length` every iteration; IL2CPP's C++ is built with `-fno-strict-aliasing`, so MSVC store loops reload a field array and `Length` each iteration (its read loops already hoist them); Burst does not hoist a conditional load through a `ref` or pointer parameter, nor keep a conditionally written pointer target in a register. Only when nothing (another thread, a called method, an aliasing store) changes those values during the loop.
  - Findings: Z118-F02 (E4, E2, E0 for timings), A07-F03 (E1, E4), Z118-F03 (E4), K10-F08 (E3), Z483-F06 (E4), B08-F05 (E4), H03-F11 (E4, E2, E1), G04-F03 (E1)
- L5 "Across frames use a cache plus a dirty flag. [HARD RULE]" — **missing condition**
  - Fix: Line and quote from origin/main at c96bc9a (the clause now ends the hoisting line). Mark 2026-12-18: drop the `[HARD RULE]` tag and give the clause the condition below. A dirty flag pays only when the source changes more often than the result is read and recomputation is expensive. If per-element work is cheap or most elements change, recompute everything (a predictable loop that Burst can vectorize); if the result can be updated incrementally, keep a running total; if few elements change and the work is expensive, keep a dirty list of indices instead of a per-element flag. Now measured (Windows x64 Mono and IL2CPP Master players, changes at random indices in random order, the result read once per frame): with one multiply-add per element a dirty list won at 1% changed (21-32x over recompute-all in cache, 2-3x over a DRAM-sized array of 4 million elements) and at 10% in cache (2.3-3.4x), and recompute-all won from 50% changed in cache (1.3-2.8x over the list) and from 10% over the DRAM-sized array (2.1-5.5x); with 32 dependent multiply-adds per element (33-183 ns) the list won at every fraction below 100% (about 90-100x at 1%) and all three were within 8% at 100%; a per-element flag scanned every frame never won clearly. Not measured: the lazy, read-on-demand use of a flag, a sorted list or changes arriving in index order (cheaper in DRAM), Burst.
  - Findings: I02-F23 (E2); V09-F06 (E5) for the measured choice (DOD-16)
- L7 "update incrementally instead of in full" — **missing condition**
  - Fix: Line and quote from origin/main at c96bc9a (L6 at 3a16532). Incremental update pays only when few elements change or the per-element work is expensive: recomputing only the changed elements (a dirty list) against recomputing all of them, in Windows x64 Mono and IL2CPP Master players with changes in random order, won at 1% changed with one multiply-add per element but lost from 10% changed over a DRAM-sized array and from 50% in cache, while with expensive work (33-183 ns per element) it won at every fraction below 100%; figures in the L5 dirty-flag entry. Running totals were not measured.
  - Findings: V09-F06 (E5) (DOD-16)
- L7 "compare `sqrMagnitude`, never `sqrt`/`magnitude`, on hot paths." — **missing condition**
  - Fix: Unverified: applies to comparisons only; true distance is still needed for normalization and falloff, and sqrt latency is hardware-dependent. In Burst code the equivalents are `math.distancesq` and `math.lengthsq`.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: squared length was about 2x faster than length on Mono, IL2CPP and Burst for a whole-body loop and the comparison form is the actionable one (K10-F03); `math.lengthsq` and `math.distancesq` are the Burst forms (merged/numerics.md Rule at L514); sqrt latency on other hardware is not measured.
- L— — **gap**
  - Fix: Checked against origin/main at 24762d8: the file still has no loop-level rule on spans or bounds checks. No loop-level rules: `for` versus `foreach` over `Span<T>`; bounds-check elimination. Now measured (`for` against `foreach` over a `Span<int>`, 4,096-element sums in Windows x64 players, ns per element Mono / IL2CPP Master): index loop 0.984 / 0.476, `foreach` 0.858 / 0.333, against 0.711 / 0.462 for an `int[]` loop, so the span `foreach` was the faster span form on both backends and the fastest form on IL2CPP Master (why there, its loop shape, is likely, not isolated); bounds-check elimination: see bounds-check-elimination.md L6, L14 and L19. Now backed elsewhere: copying fields and `Length` into locals (L5 entry), and `List<T>` against array loops (collection-internals.md L9).
  - Findings: V07-F01 (E5, E4) for the span timings (LOOPS-02); for the parts backed elsewhere see those entries
  - Verify result (2026-12-18, class A): holds: Mono has no array bounds-check elimination, even for canonical `for (i < a.Length)` loops, and `Span<T>` indexing does its own check (A07-F09, E1); on Unity's default Android Master build (ThinLTO) plain `for` and `foreach` array loops stay scalar while a `Span<T>` loop over the same array is vectorized, and IL2CPP LTO Mode Full vectorizes the array loops too (Z341-F02, E4; corrected 2026-12-18, the first wording said both stay scalar), so the rule should say what each backend removes.

## knowledge/csharp-rules/write-data-types.md

- L3 "Structs over 16 B are passed with `in`; `readonly struct` is the default form" — **missing backend split**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L3 reads "Struct passing depends on ABI and backend and matters only for calls that are not inlined. Mono and IL2CPP follow the platform ABI: Windows x64 copies every struct that is not 1, 2, 4 or 8 B", so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84. The threshold depends on ABI and backend and matters only for calls that are not inlined (code shape; timed on Windows x64 only, see the end). IL2CPP and Mono follow the platform ABI: Windows x64 copies every struct that is not 1, 2, 4 or 8 B, so `in` saves a copy from 12 B (`Vector3`, `float3`, `Quaternion`); System V x64 and ARM64 copy above 16 B, and ARM64 keeps a four-float HFA (`Vector4`, `float4`) in registers. Burst: by value is free up to 16 B on x64; on ARM64 and ARMv7 pass structs over 8 B and every `float3`/`float4`/`int4` by `in`. Tie `in` to `readonly`: a non-readonly member called through `in` copies the struct first, always on Mono and IL2CPP, in Burst when the member is not inlined. Timed in Windows x64 players (non-inlined call per element over 8-, 12- and 16-byte `float` structs read from an array): on Mono by value cost 14.2-15.7 ns against 5.9 ns for `in` at every size, so on Mono `in` pays from 8 B; on IL2CPP Master by value and `in` cost the same at every size (1.69, 1.97-1.98 and 1.97 ns; the ABI stack copy is real but cheap), so the 12 B boundary is no time boundary there; above 16 B and on ARM64 not timed.
  - Findings: Z162-F03 (E4), Z162-F04 (E1, E4), D08-F03 (E4), V06-F10 (E5, E4) (COMP-39)
- L4 "Mark classes `sealed` when not designed for inheritance" — **missing condition**
  - Fix: Line and quote from origin/main at e21e084. Keep `sealed` as a design marker, but it does not make override calls direct in Unity 6.6: IL2CPP 6000.6 and Unity's Mono both keep a virtual call through a sealed-class receiver. It does turn IL2CPP type tests against the class into one compare. For a direct call in an inner loop, call a non-virtual method or a struct through a generic constraint. The audit's premise that IL2CPP emits direct calls for sealed classes is wrong. Sealing also makes reference stores into arrays of the class cheaper: in Windows x64 players with Incremental GC off a store cost 2.9 against 3.7 ns on Mono (the check helper is called directly) and 0.63 against 4.6 ns on IL2CPP Master (no store check emitted; 8.7 ns for a derived instance in an unsealed array); with Incremental GC on (the default) the write barrier, about 13 ns (Mono) and 9 ns (IL2CPP) per reference store, leaves 4% (Mono) and 25% (IL2CPP) for sealing.
  - Findings: A08-F08 (E4), K04-F17 (E4; book E3; its "sealed pays on Mono" rests on A07-F08, corrected by F05-F03), F05-F03 (E1, E4); V10-F05 (E5, E4) for array stores (CSG-27)
- L4 "Hot calls on struct implementations use a generic constraint (`where T : IEffect`)" — **missing backend split**
  - Fix: Line and quote from origin/main at e21e084. The constraint is what makes struct calls cheap: a struct passed as the interface is boxed on every call (71 ns and a 32-byte box per call on Unity's Mono), while the constrained generic call is specialized and inlined (0.4 ns). On IL2CPP only value-type instantiations get specialized code; reference-type instantiations share code with run-time lookups, and the fully shared fallback is slower (compiler-runtime/il2cpp-generics-limits.md). Both backends now timed in Windows x64 players: a struct to an interface parameter 91 ns (Mono) and 83 ns (IL2CPP Master) and 32 B per call, through a constrained generic 0.51 and 0.29 ns (inlined in the loop), a class through the interface 2.0 and 2.3 ns (IL2CPP OptimizeSize not measured).
  - Findings: M01-F06 (E5, E4, E2), A08-F09 (E4) (CSG-25); V10-F04 (E5) for the IL2CPP timing (CSG-25)

## knowledge/csharp-rules/write-lifecycle.md

- L6 "the Play default in Unity 6.6, version-dependent" — **missing condition**
  - Fix: Same fix as static-reset-no-domain-reload.md L5 (off by default from 6.5; new versus upgraded projects unverified).
  - Findings: A01-F21 (E1); new-versus-upgraded part: audit claim, unverified
- L— — **gap**
  - Fix: No caveat that C# 9 `is null` / `is not null` also bypass `UnityEngine.Object`'s overloaded `==`: like `?.` and `??` they compile to a plain reference test, so a destroyed object reads as not null; L5 bans only `?.` and `??`. Use `== null` or the implicit bool conversion where destroyed objects must count as null.
  - Findings: A09-F01 (E1, E4) (CSG-13)

## knowledge/csharp-rules/write-scope.md

- L5 "Cold paths (editor tools, one-off scripts, initialization) put readability first." — **missing condition**
  - Fix: Same fix as precedence-and-applicability.md L9 (unverified: initialization during play and loading hitches).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): same as precedence-and-applicability.md L9.

## knowledge/csharp-rules/write-unity-api.md

- L3 "Cache `GetComponent`, `Camera.main`, `Transform` and other references outside loops" — **missing condition**
  - Fix: Keep caching `Camera.main` where it is read per object or per loop iteration: in 6.6 it has no managed cache, and each access is a native `FindMainCamera` call, about 20-50 ns in Mono and IL2CPP release players on Windows x64 (below `GetComponent<Transform>()` at 70-190 ns, and not growing with MainCamera-tagged objects), so one read per frame is negligible. Add: refresh the cached camera when the main camera can change (scene loads, camera swaps), and check it with `==` where it can be destroyed.
  - Findings: B19-F16 (E4, E1), Z094-F05 (E5) (UNSAFE-39)
  - Conflict: the audit says `Camera.main` is cached internally since 2020.2, so the HARD rationale is outdated; B19-F16 says each access is still a native lookup; settled by Z094-F05's player timings: no managed cache, but a cheap lookup worth caching only per object or per iteration.
- L3 "never `Find*`, `FindObjectOfType` or `SendMessage` on hot paths" — **outdated for 6.6**
  - Fix: Unverified: `FindObjectOfType` is obsolete since Unity 2023.1; name `FindFirstObjectByType`, `FindAnyObjectByType` and `FindObjectsByType`.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: `Object.FindObjectOfType` is marked obsolete in 6.6 with "Use Object.FindAnyObjectByType instead" (Documentation/en/ScriptReference/Object.FindObjectOfType.html; N02); the sort-mode overloads of `FindObjectsByType` are obsolete too (A09-F24), so name the no-sort overloads.
- L4 "Use the NonAlloc physics family with pre-allocated buffers" — **missing condition**
  - Fix: Scope NonAlloc to 3D physics, where it is current in 6.6. The `Physics2D` `*NonAlloc` methods exist but are `[Obsolete]` (warning) and hidden; use the `ContactFilter2D` overloads with a reused array or `List<T>`. `PhysicsScene2D` also has `NativeArray` overloads (native memory per call, dispose unless `Temp`). For many queries, batched `RaycastCommand`/`OverlapSphereCommand` jobs exist. The audit's premise that Physics2D has no NonAlloc methods is wrong.
  - Findings: B19-F19 (E4), B19-F17 (E4)
- L4 "`CompareTag`, and `Input.GetTouch(i)`" — **missing condition**
  - Fix: Unverified: `Input.GetTouch` is the legacy Input Manager API and works only with Active Input Handling set to Input Manager or Both; the Input System equivalent is EnhancedTouch.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds in part: `Input.GetTouch` is documented as part of the legacy Input Manager, with the Input System package as the recommended replacement (Documentation/en/ScriptReference/Input.GetTouch.html); the Active Input Handling setting condition and the EnhancedTouch name are not checked offline.
- L5 "set per-renderer values with `MaterialPropertyBlock` instead of `renderer.material`" — **missing condition**
  - Fix: Unverified (audit): in URP/HDRP (the Unity 6.6 template default) a `MaterialPropertyBlock` breaks SRP Batcher and GPU Resident Drawer compatibility; scope it to the Built-in RP or explicit instancing and name Material Variants for SRP, as the core rule (L15) and rendering-engine/draw-call-method-choice.md already do. Also on L5, "Hash ... once into `static readonly int`" lacks a condition: on IL2CPP a read of a `static readonly int` in a class with a static initializer can carry a class-initialization check, so hot loops copy the id into a local first.
  - Findings: `MaterialPropertyBlock` part: none (audit claim, unverified); `static readonly int` part: K04-F24 (E3, E4 via A08-F05) (STR-23)
- L— — **gap**
  - Fix: Missing: (1) `GameObject.TryGetComponent<T>` is one fast-path call like `GetComponent<T>`, and per the ScriptReference does not allocate in the Editor when the component is missing (that part E1 only). (2) Why `.tag`/`.name` reads are avoided: each read builds a new managed string. (3) Unverified: `UnityEngine.Pool` has no prewarm API (`defaultCapacity` only sizes the internal store); warm a pool by calling `Get` N times, then `Release` N times.
  - Findings: B19-F06 (E4, E1), B19-F04 (E4); item 3: audit claim, unverified

## knowledge/csharp-rules/write-zero-alloc-pools-boxing-logging.md

- L6 "enum dictionary keys on legacy Mono" — **outdated for 6.6**
  - Fix: Same fix as csharp-language-rules.md L9 (unverified: legacy Mono is not in 6.6; enum keys reportedly do not box on 6.6 Mono and IL2CPP).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: enum dictionary keys do not box in Unity 6.6 on either backend (D12-F05); legacy Mono is not in 6.6.
- L6 "`foreach` over an interface-typed collection, `Transform` or any non-generic `IEnumerable`" — **wrong**
  - Fix: `foreach` over a `Transform` is not boxing: it allocates one `Transform.Enumerator` object (a class) per loop and makes two native calls per child. A `for` loop over a cached `childCount` with `GetChild(i)` allocates nothing and makes one native call per child, provided children are not added or removed during the loop. Unverified (audit): a non-generic `IEnumerable` likewise allocates an enumerator object, plus boxing of value-type elements.
  - Findings: B19-F12 (E4); non-generic `IEnumerable` part: audit claim, unverified
- L6 "`Debug.Log(value)`" — **missing condition**
  - Fix: `Debug.Log` allocates on every call (an `object[]` and a formatted string) even for a string literal, is not `[Conditional]` so it runs in release players, and collects a stack trace unless disabled; boxing a value argument is only part of its cost.
  - Findings: B19-F22 (E4)
- L7 "cache `WaitForSeconds` and other yield objects" — **missing condition**
  - Fix: Unverified: `WaitForSecondsRealtime` keeps internal timing state, so one cached instance must not be shared by coroutines that wait at the same time (verify per version).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `WaitForSecondsRealtime` keeps per-wait state (`m_WaitUntilTime`), so one cached instance must not be shared by concurrent coroutines; `WaitForSeconds` itself is shareable in 6.6 (N04-F05).
- L8 "hot-path logs go through a `[Conditional]` method that is stripped in Release" — **missing condition**
  - Fix: Name the symbol and the build type: in 6000.6.11f1 every Development player defines `DEBUG`, `TRACE`, `DEVELOPMENT_BUILD`, `UNITY_ASSERTIONS` and `ENABLE_PROFILER`, and the Debug variant also defines `DEBUG`, so a `[Conditional("DEBUG")]` log is stripped only from non-development players on the other variants. Unverified (audit): `[Conditional]` is resolved where the call compiles, so the symbol must be undefined in every calling assembly (asmdef defines included).
  - Findings: Z001-F01 (E4, E1), J06-F17 (E4); call-site part: audit claim, unverified

## knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md

- L3 "Compare with `StringComparison.Ordinal`." — **missing backend split**
  - Closed: applied in PR #46 (ea77fae); origin/main at 24762d8 L3 reads "for hot equality and dictionary comparers on Mono use `a.Length == b.Length && string.CompareOrdinal(a, b) == 0` (4-11x faster than `==` at 9-65 chars in a Windows x64 Mono player), not on IL2CPP, where it is slower up to 23 chars", so this line needs no further change; the quote above is from 036dce4.
  - Fix: Line and quote from origin/main at 036dce4. Ordinal semantics stay right, but on Unity's Mono (x64 player) `string ==` and `string.Equals(a, b, StringComparison.Ordinal)` cost about 51 ns for two different 9-char strings and 258 ns at 65 chars, while `a.Length == b.Length && string.CompareOrdinal(a, b) == 0` takes 14 and 23 ns (a quiet Windows x64 Mono player: 49 and 253 against 12 and 22 ns); use that form, or a comparer built on it for dictionaries (64 keys of 23 chars: 61 against 136 ns for the default), on hot Mono paths. Not on IL2CPP: there `==` took 2.5 ns at 9 chars and 10.4 ns at 65 against 6.8 and 9.6 ns for the `CompareOrdinal` form (slower up to 23 chars), and the comparer cost 45 against 36.7 ns for the default (23% more).
  - Findings: M06-F07 (E5, E4), E01-F10 (E2, E1, E4 via A06-F19), V02-F05 (E5) (STR-10)
  - Conflict: settled by V02-F05 for Mono and IL2CPP (see group list, Settled); ARM64 is untimed (hardware-limited) and Mono's JIT output for `SpanHelpers.SequenceEqual` (the mechanism) stays open (see group list, Open).
- L5 "lambdas that capture allocate every call" — **missing condition**
  - Fix: The closure (display class) is allocated on entry to the scope that declares the captured variable, even on paths where the lambda is never used: a `TryGetValue` guard in the same method still allocated it (Z031-F05, `ConcurrentDictionary.GetOrAdd`, 160-178 B per call). Use the `TArg` overload with a static lambda.
  - Findings: Z031-F05 (E5, E4, E2)
- L5 "so does converting a method group to a delegate" — **missing condition**
  - Fix: Unverified: true for C# 9 (Unity 6.6); C# 11 and later cache static method-group conversions, while instance method groups always allocate. State the language version.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: under Unity 6.6's C# 9 compiler a method group converts to a new delegate on every evaluation, while non-capturing lambdas are cached; C# 11 method-group caching is unavailable (A09-F07, A08-F13).
- L6 "`stackalloc` + `Span<T>` for ≤512 B in the current frame" — **missing condition**
  - Fix: "Current frame" means the current method: `stackalloc` memory is freed when the method returns, so the span must not outlive it. Unity's Mono never inlines a method that contains `stackalloc`; Mono on ARM64 always zeroes the block. The 512 B cap stays below the 4080 B size from which Mono on Windows x64 leaves the buffer partly unzeroed. Unverified (audit): no stack-size or platform condition is given for 512 B.
  - Findings: A19-F10 (E1, E4), Z007-F01 (E4, E1); stack-size part: audit claim, unverified
- L6 "`ArrayPool<T>.Shared`, `ListPool<T>` and the other `UnityEngine.Pool` collection pools" — **missing condition**
  - Fix: On Unity 6.6, `ArrayPool<T>.Shared` trims after every GC (a stub always reports high memory pressure; run on Mono, same IL on IL2CPP), so a buffer rented and returned each frame is re-allocated after each collection. Arrays over 1,048,576 elements are never pooled. Only the first array of a size per thread is lock-free; each further one held at once costs two monitor pairs, and a miss locks every stack (0.85-0.99 µs Mono, 1.5-1.9 µs IL2CPP, x64). For per-frame main-thread scratch keep a resident buffer or a single-thread hand pool (4-6x faster); `Create()` does not trim but is slower than `Shared`. `Rent` can return a longer array with old contents: track the length and clear when needed.
  - Findings: D08-F10 (E4), Z031-F02 (E5, E4, E1), D04-F20 (E1)
- L6 "always return them in `finally`/`using`" — **missing condition**
  - Fix: Return in `finally` only when nothing else (a job, a callback, pending async I/O, a span or pointer) can still hold the buffer: after `Return` the pool can hand it out at once, causing silent corruption. Otherwise let a managed array be collected, or return or dispose it after the consumer completes. The same applies to `UnityEngine.Pool` pools and to `NativeArray.Dispose` while a job still reads it.
  - Findings: D04-F21 (E1)
- L8 "it trims after every GC (Mono; IL2CPP unconfirmed), so a buffer rented and returned each frame is re-allocated after each collection" — **missing backend split**
  - Fix: Line and quote from origin/main at 9c7758b (bullet added in PR #41 with the hedge). The IL2CPP part is settled: in Windows x64 players a per-frame `ArrayPool<byte>.Shared` `Rent(1024)`/`Return` was re-allocated after each forced collection on Mono (10 of 10; at most once per frame with automatic collections) and took one new array in 10 forced and none in about 1,400 automatic collections on IL2CPP. State the trim and the per-frame re-allocation for Mono and the measured IL2CPP cases (V02-F18): 1024-element and 64K-`char` arrays at most one new array in 10 forced collections and none with automatic ones, a 64 KB `byte[]` re-allocated after most forced and some automatic collections; the rest of the bullet stands.
  - Findings: V01-F14 (E5), D08-F10 (E4), J09-F16 (E5, E4)
- L— — **gap**
  - Closed: applied in PR #48 (49c1d84); origin/main at 24762d8 L4 reads "**Enums as text:** `Enum.ToString`, `IsDefined` and `TryParse` allocate and cost hundreds of ns per call" and `knowledge/csharp-rules/enum-text.md` L5 reads "**Keep `Enum.ToString`, `Enum.IsDefined` and `Enum.TryParse` out of per-frame code.**", so this gap needs no further change.
  - Fix: Checked against origin/main at 59c7426: no knowledge line covers converting enums to and from text (`unity-api/serialization.md` L16 covers serialized enums only). In Windows x64 players (8-member enum, Mono / IL2CPP) `Enum.ToString` cost 639 / 457 ns and 63 / 32 B per call, `Enum.IsDefined` 752 / 789 ns and 64 B, `Enum.TryParse` 841 / 535 ns and 111 / 112 B, against 1.4-32 ns and 0 B for a `switch` returning literals, a range test or a string `switch`; `Enum.TryParse` also throws and catches internally for inputs such as `"-Foo"`. Keep them out of per-frame code; where a switch is impractical, fill a `Dictionary<string, TEnum>` with an ordinal comparer at load. Burst cannot call `Enum` methods. The optional NetEscapades.EnumGenerators 1.0.0-beta21 (a beta) generates such methods and imports in a 6.6 Editor if its attributes DLL is also labelled `RoslynAnalyzer` beside the generator (else CS8784); its methods cost 0 B in those players: `ToStringFast` 4.3 / 3.3 ns against 3.5 / 3.3 ns for a hand `switch`, `IsDefined` 1.4-1.9x a range test, `TryParse(string)` 2.1x / 3.6x a hand string `switch` and 12-24x faster than `Enum.TryParse`; its span overloads need `NETESCAPADES_ENUMGENERATORS_SYSTEM_MEMORY` and were 2-2.5x slower than the string overloads. Home: new topic `csharp-rules/enum-text.md`, linked from this file and the category INDEX (Mark 2026-12-18, V04 fold placement).
  - Findings: V02-F03 (E5), V04-F01 (E5), M03-F02 (E5, E4, E2, E1), D12-F07 (E1), Z126-F10 (E4) (STR-08)

## knowledge/csharp-rules/xml-doc-tags.md

- L3 "The compiler checks every `cref` and `<param>` name and warns when one does not resolve" — **missing condition**
  - Fix: Unverified: only when XML documentation output is enabled (`GenerateDocumentationFile`, or `-doc` in csc.rsp); Unity does not enable it by default (to verify); IDEs such as Rider flag these independently.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class C): probe to build: Editor-only: compile with and without XML documentation output and a misspelled `cref` and `<param>` name, read the warnings; changes xml-doc-tags.md L3 (the condition on the compiler check).

- L9 "`<returns>` | Every return value except `void`, `Task`, `UniTask`" — **missing condition**
  - Fix: the same gap as documentation.md L7: also exempt the non-generic `ValueTask` and `Awaitable` (Unity 6), so both files list the same types.
  - Findings: none (twin of the documentation.md L7 audit claim, found 2026-12-18 while building PR #41)
  - Verify result (2026-12-18, class B): holds for the same reason as documentation.md L7: `Awaitable` is a documented Unity 6.6 type and the non-generic `Awaitable` and `ValueTask` carry no result (E1).

## knowledge/design/cohesion.md

- L15 "Package them into a struct/record, and pull the functions that only operate on that clump" — **missing condition**
  - Fix: Unverified: say when to use a struct or a class. In C# 9 (Unity 6.6) `record` is a heap-allocated class, and `record struct` needs C# 10, which Unity 6.6 lacks. On hot paths a class or record clump can add an allocation per instance, so use a struct there.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: in C# 9 a `record` is a heap class with virtual calls and per-field comparer calls, and `record struct` does not exist there, so a hot-path clump must be a struct (A03-F09, A17-F02, E4).

## knowledge/design/coupling.md

- L13 "if you're going to iterate, take `IEnumerable` / `span` / a slice" — **missing condition**
  - Fix: Unverified: `IEnumerable<T>` as the minimum parameter type is fine only off hot paths. A `foreach` over `IEnumerable<T>` boxes a struct enumerator and calls through the interface (this conflicts with B2). On hot paths take `ReadOnlySpan<T>`, an indexed `IReadOnlyList<T>` or a concrete `List<T>`. Write `ReadOnlySpan<T>` instead of the ambiguous lowercase "span".
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: a `foreach` over a `List<T>` typed as `IEnumerable<T>` allocates a 48-byte boxed enumerator per loop on Unity's Mono and makes two interface calls per element (M03-F04, K08-F03, E4), but an indexed `IReadOnlyList<T>` still costs an interface call per element (E08-F02), so the Fix should rank `ReadOnlySpan<T>` or the concrete type above it.

## knowledge/design/patterns-architecture.md

- L4 "large entity counts (thousands+) with per-frame batch processing" — **missing condition**
  - Fix: The "thousands+" threshold for ECS/DoD depends on how much work each entity does and on the target platform; state those conditions instead of a fixed count. 6.6 data for the decision: an `Update` callback costs about 95-200 ns per behaviour per frame in desktop release players against 2-7 ns per object in a managed manager loop (10,000 behaviours about 1-2 ms before any work), Burst jobs with Collections and Mathematics can be adopted without entities, and entities are the wrong structure for hierarchies, fine-grained data such as vertices and data with complex relations.
  - Findings: Z094-F09 (E1, E5 via Z094-F04), Z094-F04 (E5, E3) (DOD-19)
- L11 "refreshing immediately on every assignment is banned" — **missing condition**
  - Fix: Line and quote from origin/main at c96bc9a. A dirty flag pays only when the source changes more often than the result is read and recomputing is expensive. Exceptions: if the per-element work is tiny or most elements change, recompute everything, because a per-element flag test is an unpredictable branch. If the result can be updated incrementally, keep a running total. If few expensive elements change, keep a dirty list of indices. Drop the absolute ban (Mark 2026-12-18 dropped the `[HARD RULE]` tag on the same advice in csharp-rules/write-algorithms.md L5). The exceptions are now measured for recompute-all, a scanned flag and a dirty list in Windows x64 Mono and IL2CPP Master players (figures in csharp-rules/write-algorithms.md L5); the deferred, read-on-demand refresh this line describes was not measured.
  - Findings: I02-F23 (E2); also an audit claim (the ban is absolute); V09-F06 (E5) for the exceptions (DOD-16)

## knowledge/design/patterns-branching.md

- L12 "C# interface calls may box or dispatch virtually" — **wrong**
  - Fix: Unverified: a call through an interface reference never boxes. Boxing happens only when a struct is converted to the interface type. Say that, and keep "dispatch virtually" as the cost of the call.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: converting a struct to an interface type boxes, while the call through the interface reference does not box and keeps the dispatch cost (F03-F03, K03-F13, E4).
- L12 "a `switch` over sealed types or an enum is actually the right answer" — **missing condition**
  - Fix: A switch over sealed types is a chain of type tests. On IL2CPP a type test against a sealed class is one pointer compare. A virtual call through a sealed type stays virtual on Unity 6.6 IL2CPP and Mono. For a direct call, make the hot method non-virtual or use a struct type argument with an interface constraint. Nobody has measured whether a type-test switch beats one virtual call.
  - Findings: A08-F11 (E4, E1), K04-F17 (E4, E3), A08-F08 (E4), Z011-F01 (E4, E3), F05-F03 (E1, E4; corrects A07-F08); also an audit claim (no generic-constraint alternative)
  - Conflict: the audit says IL2CPP devirtualizes sealed targets. A08-F08, K04-F17 and Z011-F01 (IL2CPP generated C++) and F05-F03 (Mono JIT disassembly) say `sealed` alone gives no direct call in 6.6. Their E4 evidence already settles it; no probe needed.

## knowledge/design/patterns-creation.md

- L5 "The default for game clients and high-QPS servers" — **missing condition**
  - Fix: Unverified: a pool as "the default" needs its trade-offs stated here: pooled objects stay resident in memory, and they can carry stale state into reuse. Today these trade-offs are only in workflows/finding-validation.md.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): pooling as the default and the resident-memory and stale-state trade-offs are a design default, not a checkable fact.

## knowledge/design/patterns-state-command.md

- L22 "it is slower than a C# event" — **missing condition**
  - Fix: Say where the cost comes from (not timed). Listeners on a UnityEngine.Object get a liveness check on every call. Inspector listeners are built by reflection on the first invoke and after any change, which can cause a hitch. Inspector listeners with a static argument box value types on every invoke. AddListener and RemoveListener allocate and rebuild the list. The cost matters for many invokes per frame or for listener sets that change often.
  - Findings: B19-F23 (E4)
- L22 "Code-to-code events use `event Action` / `Action<T>`, not custom delegate types" — **missing condition**
  - Fix: Unverified: `Action<T>` cannot take `Span<T>` or other ref struct type arguments, nor ref/in/out parameters. Those signatures need a custom delegate type, so state that exception.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: a ref struct such as `Span<T>` cannot be boxed or captured (A17-F03) and a custom delegate with an `in` parameter compiles (D08-F04), so a signature `Action<T>` cannot express needs a custom delegate type (E4).

## knowledge/design/scriptableobjects-patterns.md

- L21 "Membership is a `HashSet` (O(1)), not `List.Contains` before `Add`" — **missing condition**
  - Fix: Unverified: state that the iteration order of `HashSet<T>` is unspecified, so members come back in no guaranteed order. When order matters, use the List form the same line describes.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `HashSet<T>` enumeration order is not part of its contract, and Unity's `HashSet` is the pre-.NET 5 entries-array shape (E03-F17, F01-F04); no finding measures the order, so state it as unspecified only (E4).

## knowledge/design/scriptableobjects-runtime.md

- L29 "reading an SO asset is faster than parsing text and allocates no parse garbage" — **missing condition**
  - Closed: applied in PR #46 (ea77fae); origin/main at 24762d8 L29 reads "as a recommended default, convert it to SO assets at build time. Loading an SO asset avoids the temporary objects of text parsing, but deserialization still allocates the asset's managed arrays and strings, once per load" with the 11.8 KB per load figure (the unmeasured "faster than parsing text" is removed), so this line needs no further change; the quote above is from 036dce4.
  - Fix: Line and quote from origin/main at 036dce4. Loading an SO asset avoids the temporary objects of text parsing, but deserialization still allocates the managed objects for the asset's fields, once per load: a `Resources.Load` of an SO holding a `string[100]` of 16-char ASCII strings and a `List<int>(1000)` allocated about 11.8 KB of managed memory per load (11,674-11,878 B, 28-38 µs) in Mono and IL2CPP Windows x64 players at Minimal, Medium and High stripping, all at load (reading fields afterwards added 0 B), and an SO with one `int` stayed under the probe's 100 B resolution; an asset unloaded and loaded again is deserialized again. Do not claim that loading allocates nothing; say it allocates the asset's managed arrays and strings once per load. "Faster than parsing text" was not measured.
  - Findings: V02-F17 (E5); originally an audit claim
  - Verify result (2026-12-18, class C): probe to build: managed player: `Resources.Load` a ScriptableObject asset holding a `string[]` and a `List<int>`, read the `GC.GetTotalMemory` delta around the load (K04-F25 and STR-25 show inline deserialization allocates, no finding measures an SO load); changes scriptableobjects-runtime.md L29 Fix text (the "allocates the managed objects" statement and a byte figure).
  - Verify result (2026-12-18, class C probed): holds: about 11.8 KB per `Resources.Load` of that asset on both backends, paid at load, not per field access (V02-F17, E5).

## knowledge/design/solid.md

- L13 "C# 8 default interface members (they compile on Unity 6.6; running them in Mono and IL2CPP players is not yet verified)" — **missing condition**
  - Fix: Line and quote from origin/main at e21e084 (L11 at 3a16532 read "C# 8 default interface members can share a little behaviour without a base class"; the original Fix, "Unverified: default interface members need runtime support, which Unity has from 2021.2 (so Unity 6.6 has it). Add that version condition.", is applied as the 6.6 statement). Now verified in Windows x64 Mono and IL2CPP Master players: default interface methods run on both, and through a class the call is interface dispatch, 1.7 ns (Mono) and 2.9 ns (IL2CPP), the same for a default and an overriding method. The same line's "On a struct a default member runs on a boxed copy of `this`" needs a backend condition: called on a struct through a constrained generic, a default method the struct does not implement boxed the struct per call (32 B) always on Mono (93-96 ns per call) and on IL2CPP only when the default body uses `this` (78-79 ns); its advice to implement the member in hot struct code holds. Versioning: a class compiled against an older interface version that lacks a later abstract member fails differently per backend: Mono throws `TypeLoadException` when the class is created; IL2CPP creates it, runs its other members (default ones included) and throws `EntryPointNotFoundException` only when the missing member is called.
  - Findings: V10-F03 (E5, E4) (CSG-22); A02-F07 (E4) and C06-F15 (E2) through the Verify result below; originally an audit claim
  - Verify result (2026-12-18, class A): holds in part: default interface members compile and run on Unity 6.6 (`RuntimeFeature.DefaultImplementationsOfInterfaces` present, A02-F07, E4); a default method on a struct runs on a boxed `this` (C06-F15). The "from 2021.2" version is outside the findings, so the Fix should name 6.6 and the boxing cost.
- L— — **gap**
  - Fix: The hot-path exemption (L9) should name ways to keep an abstraction with static dispatch. Make the hot methods non-virtual. Use generic code over `where T : struct, IInterface`, which Burst, Mono's JIT and IL2CPP with OptimizeSpeed specialize per struct type (IL2CPP OptimizeSize, full generic sharing, loses this). Use per-type struct arrays with direct calls. `sealed` alone gives no direct call on Unity 6.6 IL2CPP or Mono.
  - Findings: I02-F04 (E2, E1), F05-F03 (E1, E4), A08-F08 (E4), Z011-F01 (E4, E3); also an audit claim (it names `sealed` and struct generic constraints)
  - Conflict: the audit lists `sealed` as a zero-cost abstraction option. A08-F08, Z011-F01 and F05-F03 say `sealed` alone does not devirtualize in 6.6 (IL2CPP and Mono). Their E4 generated code and disassembly already settle it.

## knowledge/design/style-clauses.md

- L7 "`out`/`ref` only when that output is the method's single purpose" — **missing condition**
  - Fix: Unverified: add perf exceptions for passing large structs with `in` or `ref`, and for a caller-provided `Span<T>` destination buffer. When a by-value struct argument becomes a memory copy depends on the ABI. Windows x64 copies every struct that is not 1, 2, 4 or 8 bytes. System V copies structs over 16 bytes. Burst's internal boundary is 16 B on x64, 12 B on ARM64 and 8 B on ARMv7.
  - Findings: Z162-F03 (E4), Z162-F04 (E1, E4) for the ABI sizes; the exception itself is an audit claim (unverified)

## knowledge/gc-allocation/boxing.md

- L15 "string s = "hp:" + 10;                  // int boxed, then ToString" — **wrong**
  - Fix: Under Unity 6.6's compiler (Roslyn 4.10, C# 9) `"x" + i` with an `int` compiles to `Int32.ToString()` plus `String.Concat(string, string)`: no box, but still a temporary string per call. The boxing case is C# 9 interpolation: `$"{i}"` lowers to `String.Format` with a boxed argument.
  - Findings: Z126-F02 (E4); audit claim agrees
- L17 "on old Mono runtimes the default comparer for enum keys boxes" — **outdated for 6.6**
  - Fix: Same claim at L23-25. In Unity 6.6 enum dictionary keys and `EqualityComparer<TEnum>.Default` do not box on Mono or IL2CPP. Drop the "old Mono"/"legacy projects" condition and the custom `IEqualityComparer<TEnum>` advice: it is not needed for allocation and adds interface calls per probe. Other enum members still box: `Equals(object)`, `CompareTo`, and on Mono `HasFlag` with a non-constant argument and `ToString`.
  - Findings: D12-F05 (E1, E4), D12-F03 (E1, E4); audit claim agrees
- L18 "// a struct instance calling a non-overridden Equals/GetHashCode → boxes through the object base class" — **missing backend split**
  - Closed: applied in PR #45 (036dce4); origin/main at e21e084 L18 reads "allocates on the ValueType base path, except IL2CPP's GetHashCode on all-int fields (GetHashCode: Mono 32 B, IL2CPP 0 B; with a long field Mono 112 B, IL2CPP 80 B)", so this line needs no further change; the quote above is from 9c7758b. V10-F04 confirms the all-`int` split for a constrained call in Windows x64 players (two-`int` struct without overrides: `GetHashCode` Mono 32 B, 146 ns, IL2CPP Master 0 B, 9.74 ns against 0.243 ns with an override) and adds `ToString` (Mono 32 B, 148 ns; IL2CPP 0 B, 50.6 ns against 0.573 ns with an override); `Equals` was not tested.
  - Fix: Line and quote from origin/main at 9c7758b. Both calls allocate on both backends, but not alike: Mono boxes the receiver (and the `Equals` argument); IL2CPP spares the receiver with a stack fake box but boxes the `Equals(object)` argument; on both, fields such as `long`, `float`, enums and nested structs come back boxed in a new `object[]`. Per `GetHashCode`: an all-`int` struct 32 B on Mono and 0 B on IL2CPP, a `{ int; long }` struct 111-112 B and 80 B, `float` fields 144 B and 128 B (V02-F20 reran the all-`int` and `long` cases in players: Mono boxes every call, 32 B and 112 B; IL2CPP 0 B and 80 B). Say it allocates on both backends, except IL2CPP `GetHashCode` on an all-`int` struct.
  - Findings: V01-F10 (E5), V02-F20 (E5), Z680-F01 (E5, E1), D01-F09 (E4); V10-F04 (E5) for the constrained call and `ToString` (CSG-25)
- L19 "IEnumerable ie = someList;              // List<T> converted to a non-generic interface" — **wrong**
  - Fix: Unverified: assigning a `List<T>` (a class) to `IEnumerable` is a reference conversion and does not box; the allocation is the boxed enumerator when `foreach` runs over the interface.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: a `List<T>` to `IEnumerable` is a reference conversion (no box); the allocation is the boxed struct enumerator when `foreach` or LINQ runs over the interface, as the Fix says (A16-F07, E03-F19, E4, E1).
- L22 "// Generic APIs / concrete types; use a cache or StringBuilder for strings;" — **missing condition**
  - Fix: Generic APIs avoid boxing only when constrained: an unconstrained `T.Equals(T)` binds to `Object.Equals(object)` and boxes the argument for every value type, `int` included, on Mono and IL2CPP; `where T : IEquatable<T>` makes it a direct call with no box. Under IL2CPP OptimizeSize the shared body also pays runtime generic lookups.
  - Findings: K04-F03 (E4, E3)
- L— — **gap**
  - Fix: Add (1) default struct equality cost in Unity 6.6 (x64 Mono and IL2CPP): 30-2,400 ns and 0-176 B per `Equals`/`GetHashCode` call (Mono boxes receiver and argument, IL2CPP the argument; fields such as `long`, `float`, enums and nested structs come back boxed in a new `object[]` on both backends: a `{ int; long }` struct's `GetHashCode` allocated 111 B on Mono and 80 B on IL2CPP, an all-`int` one 32 B and 0 B) against 1-23 ns and 0 B with `IEquatable<T>`; the hash XORs all fields, so swapped or equal values collide (coordinate key sets collapsed to 32 or 79 distinct hashes, dictionary hits about 100-1,800x slower; on IL2CPP the hash is a per-type constant XOR the fields (libil2cpp `ValueType.cpp`), so an `(x, y)` key on a 256 x 256 grid has only 256 distinct hashes and the Red Blob A* sample ran 400-600x slower per node, i7-5930K), and its seed is a runtime address, so never persist it. Fix: `IEquatable<T>`, `Equals(object)` and a mixing `GetHashCode` (`System.HashCode.Combine`). (2) Struct keys without `IEquatable<T>` in `Dictionary`: hashing bypasses the comparer and the argument box happens per hash-matching entry; a key with only `Equals(object)` boxes per compared entry. (3) A cast of a generic value to an interface (`value is IFoo f`, `(IFoo)(object)value`, IL `box !T` followed by `isinst` or `castclass`) allocates on every call on Mono and IL2CPP even when the type argument is a struct (Cistern.ValueLinq 0.0.11's struct-function overloads: 32-64 B and 99-226 ns per element); call through a constrained type parameter instead (`where TFunc : struct, IFunc<T>`), which does not box. `typeof(T) == typeof(int)` tests with a `(T)(object)` round trip back to the same type are folded and do not box. (4) Unverified (audit): boxing through `string.Format`/`params object[]`, `Enum.HasFlag`/`ToString`, a struct passed as an interface-typed parameter.
  - Findings: Z680-F01 (E5, E1), V01-F10 (E5) for the `long` field, Z796-F08 (E5) for the IL2CPP grid case, D01-F09 (E4), D12-F01 (E2, E1, E4), D12-F03 (E1, E4); item 3: Z771-F02 (E5, E4), J09-F13 (E5, E4, E1) for the constrained form, A18-F06 (E4, E1) for the fold; item 4 audit claim, unverified

## knowledge/gc-allocation/closures-delegates.md

- L6 "list.Sort((a, b) => a.cost - b.cost);               // called per frame means allocated per frame" — **wrong**
  - Closed: applied in PR #31 (24d6490); origin/main at ea77fae L14 reads "list.Sort((a, b) => a.cost.CompareTo(b.cost));      // no capture → cached in a static field after the first call (in generic methods, once per instantiation); Sort(Comparison<T>) uses it as is, 0 B per call" and L11 reads "list.Sort() and Sort(IComparer<T>) (Array.Sort too) wrap the comparer in a new delegate on every call (126-146 B)", so this line needs no further change; the quote above is from 3a16532.
  - Fix: The lambda captures nothing, so Unity 6.6's C# 9 compiler caches it in a static field after the first call (inside generic methods too, once per instantiation); no delegate is allocated per call. Keep "allocates every call" for the capturing example only. The `Comparison<T>` overloads of `List<T>.Sort` and `Array.Sort` use the passed delegate as is and allocate nothing per call; the per-call delegate (126-146 B) comes from the parameterless and `IComparer<T>` overloads, so the audit's advice to switch to `Sort(IComparer<T>)` is backwards (corrected; it was an unverified audit sentence here).
  - Findings: A09-F07 (E1, E4), Z083-F06 (E4, E5), E03-F02 (E4, E1, E2), F01-F07 (E5, E4) (ALGO-13)
  - Conflict: audit says Unity's `List<T>.Sort(Comparison<T>)` wraps the delegate in a new comparer per call; A09-F07 quotes the 6.6 Manual calling a non-capturing lambda passed to `List.Sort` garbage-free; settled by E03-F02 (E4, the sort IL) and F01-F07 (E5, 0 B per call with a cached `Comparison`): no per-call allocation with a cached delegate. `List<T>.Sort(Comparison<T>)` itself was read in IL (same helper as `Array.Sort`) and then probed separately by V03-F07 (E5): 0 B per call with a cached delegate in Mono, IL2CPP Master and IL2CPP Release Windows x64 players, against 127 B (Mono) and 145 B (IL2CPP) for `List<int>.Sort()`.
- L9 "static readonly Comparison<Item> s_ByCost = (a, b) => a.cost - b.cost;" — **missing condition**
  - Fix: Unverified: `a.cost - b.cost` is a correct comparer only while the difference cannot overflow (small non-negative values); use `a.cost.CompareTo(b.cost)` in the example.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: int `a - b` is unchecked by default and wraps on overflow, so `CompareTo` is the safe form in the example; checked arithmetic exists only with `-checked+` or `checked(...)` (A03-F04, E4).
- L— — **gap**
  - Closed (except the unverified sentence): the C# 9 delegate rules were already on origin/main and the invoke cost was applied in PR #49 (24762d8); origin/main at 24762d8 L6 reads "// The closure is allocated at entry to the scope that declares the captured variable (a captured parameter:", L10 reads "a new delegate on every conversion: caching static method groups is C# 11, Unity compiles C# 9" and L17 reads "// Invoke cost of a cached Func<int, int> in Windows x64 players, ns per call: IL2CPP Master non-capturing lambda", so this gap needs no further change. The "Unverified (audit)" sentence (`this`-only captures, static local functions) is not applied.
  - Fix: Add the C# 9 delegate rules: a method group converted to a delegate allocates a new delegate on every conversion (static method-group caching is C# 11, unavailable), so cache it in a `static readonly` field; a capturing lambda allocates its display class at entry to the scope that declares the captured variable (a captured parameter: at method entry, even on paths that never create the delegate), so move capturing code into a separate method. Unverified (audit): a lambda that captures only `this` allocates a delegate but no display class; static local functions (C# 8) do not allocate when not converted to a delegate. Invoke cost of a cached delegate per shape (checked against origin/main at 49c1d84: no line gives it), `Func<int, int>` in Windows x64 players, ns per call: IL2CPP Master cached non-capturing lambda 1.41, closed instance method 1.70, open static method group 2.25 (direct `NoInlining` call 1.69); Mono 2.23-2.25 for every shape (direct 1.67). So for hot delegates on IL2CPP cache a lambda rather than a static method group; on Mono the shape does not matter.
  - Findings: A09-F07 (E1, E4), Z126-F02 (E4); invoke cost: V06-F12 (E5), A15-F06 (E4, E3, E1), Z016-F03 (E5, E1) (COMP-50); the "Unverified (audit)" sentence: audit claim, unverified

## knowledge/gc-allocation/coroutine-cost-lifetime.md

- L5 "plus a compiler-generated heap object for locals that survive a `yield`" — **wrong**
  - Fix: Unverified: the iterator object is allocated on every call of the iterator method, whatever its locals; locals that survive a `yield` only become its fields.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: an iterator method allocates one object per call, whatever its locals; every local becomes a field of it (A16-F11, E1, E4).
- L9 "a coroutine stops when its GameObject becomes inactive (`activeSelf` false)" — **missing condition**
  - Fix: Unverified: deactivating a parent (`activeInHierarchy` false) also stops it through the OnDisable path; widen the condition after a check.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class C): probe to build: Editor-only: coroutine on a child GameObject, `SetActive(false)` on its parent, check whether it stops and whether it resumes on reactivation; changes coroutine-cost-lifetime.md L9 condition (the Manual only says `activeSelf` false and that `enabled = false` does not stop it: Documentation/en/Manual/Coroutines.html, E1).
- L11 "**Mono backend**: Unity APIs are generally not thread-safe (main thread only)" — **wrong**
  - Fix: Unverified: the main-thread-only rule and the `Awaitable`-over-`Task` advice apply to IL2CPP as well; drop the "Mono backend" label.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: the main-thread-only rule is not tied to Mono; A09-F17 lists "Mono and IL2CPP"; drop the "Mono backend" label (A09-F17, E1, E4).
- L— — **gap**
  - Fix: Unverified: add that `Awaitable` instances are pooled, so never await one twice or keep it after completion.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `Awaitable` instances are pooled and returned to the pool once awaited, so awaiting twice or keeping one is undefined (A09-F18, A01-F26, Documentation/en/Manual/async-awaitable-examples.html, E1, E4).

## knowledge/gc-allocation/coroutines-async.md

- L8 "// Frontier options (pick one, don't mix):" — **missing condition**
  - Fix: Unverified: "pick one, don't mix" is an unconditional opinion; state the trade-off or present it as a project-convention default.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds, wording: the Manual says you can safely `yield return` an `Awaitable` from an iterator coroutine (only `Awaitable<T>` is not allowed), so "don't mix" is not a technical rule; the Fix should present it as a project convention or give the real limits (Documentation/en/Manual/async-awaitable-introduction.html, E1).
- L9 "Awaitable — officially pooled async/await replacing coroutines, with" — **missing condition**
  - Fix: Pooling removes the per-await object, not every cost (Mono x64, IL2CPP same IL): a cancellable token adds 48 B per await; `NextFrameAsync`/`EndOfFrameAsync` cost about 1.2-1.6 µs of managed work per await; each cancel of a pending `NextFrameAsync` scans the frame queue and allocates 656 B, so mass cancellation is quadratic (100,000 pending `WaitForSecondsAsync` cancelled at once took 99-248 s on both backends); `CancellationTokenSource` registration slows with live registrations (0.5 µs with a few, 82 µs at 30,000). Unverified (audit): coroutines are not deprecated, so "replacing coroutines" overstates it.
  - Findings: Z484-F01 (E4, E1), Z484-F02 (E4, E1), Z484-F03 (E4, E1), J06-F24 (E5, E1); last sentence audit claim, unverified
- L10 "Awaitable.NextFrameAsync() and Awaitable.BackgroundThreadAsync() to move heavy" — **wrong**
  - Closed: applied in PR #31 (24d6490); origin/main at 1fb7df3 L11 reads "Awaitable.BackgroundThreadAsync() (not pooled) to move coarse work", L12 "Awaitable.MainThreadAsync() to return to the main thread" and L23 "each switch from the main thread is a `Task.Run` that copies the main-thread context, 816 B on Mono x64 (IL2CPP same IL, not measured); `MainThreadAsync()` back costs 0 B", so this entry needs no further change; the IL2CPP figure is the L23 entry below.
  - Fix: `BackgroundThreadAsync()` is not pooled: each switch from the main thread is a `Task.Run` that copies the main-thread context, 816 B on Mono x64 (IL2CPP same IL, not measured); `MainThreadAsync()` back costs 0 B. An `async Awaitable` that ends on a worker makes the main thread allocate a new box and `MoveNext` delegate (72 + 128 B) per call; switch back before the method ends. Fine for coarse work; for frequent switches use jobs or a minimal thread-pool awaiter. Unverified (audit): name `MainThreadAsync` as the return path.
  - Findings: Z084-F03 (E4); last sentence audit claim, unverified
- L12 "Unity 2021+, universal: UniTask (Cysharp) — allocation-free async/await driven by the" — **wrong**
  - Fix: Unverified: the "Unity 2021+" floor is unsourced and the audit says UniTask's README states an older minimum; use the README's figure.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: the UniTask 2.5.11 `package.json` declares `"unity": "2018.4"`, so the "2021+" floor is wrong; the README's own wording was not read (no web) (J06-F10, E1).
- L12 "Unity 2021+, universal: UniTask (Cysharp) — allocation-free async/await driven by the" — **missing condition**
  - Fix: 0 B holds for awaited calls in steady state: a dropped (never awaited) `async UniTask` allocates 240 B per call on Mono, 376 B on IL2CPP (deferred runner return); pools have no size limit by default (`TaskPool.SetMaxPoolSize`), so a burst stays resident (10,000 objects held); a cancellation awaited in `try/catch` costs 288 B and 3-4 µs on the Mono host, 288/368 B and 6.4/15.4 µs in Mono/IL2CPP players (`SuppressCancellationThrow`: 304 B, 1.3 µs); the 33 injected PlayerLoop systems cost about 20-26 µs (Mono) and 10 µs (IL2CPP) per idle frame, 2-3 µs with the Minimum set.
  - Findings: J06-F01 (E4), J06-F03 (E4, E1), J06-F05 (E4, E1), J06-F22 (E5), J06-F25 (E5); audit claim agrees
- L14 "// Both solve coroutines' two big pains: per-frame enumerator overhead, and the lack of" — **wrong**
  - Fix: Per-frame waits are not cheaper with `Awaitable`: in 6.6 Mono and IL2CPP players `Awaitable.NextFrameAsync` costs 2-5x a coroutine `yield return null`, UniTask `NextFrame`/`DelayFrame` about the same as the coroutine, `UniTask.Yield` least; all 0 B in steady state. For long waits a pending `Awaitable.WaitForSecondsAsync` or `WaitForSeconds` costs nothing measurable per frame, a pending `UniTask.Delay` about 40-50 ns.
  - Findings: J06-F23 (E5), J06-F24 (E5, E1)
- L23 "816 B on Mono x64 (IL2CPP same IL, not measured)" — **missing condition**
  - Fix: Line and quote from origin/main at 1fb7df3 (applied from the L10 entry in PR #31). IL2CPP is now measured, in heap bytes (`GC.GetTotalMemory` over all threads, allocator rounding included): in Windows x64 players a `BackgroundThreadAsync()` + `MainThreadAsync()` round trip costs 1,085 B on Mono and 1,028 B on IL2CPP Master, the same as a `Task.Run` from the main thread including the pool thread (1,099 / 1,033 B), so `MainThreadAsync()` back adds about nothing (i7-5930K); 816 B is the Mono object size (Z084-F03). Say "about 1.0-1.1 kB per round trip on Mono and IL2CPP"; L11's "(not pooled)" already holds.
  - Findings: V12-F04 (E5), V12-F02 (E5), Z084-F03 (E4) (CONC-16)
- L24 "its pools have no size limit by default (`TaskPool.SetMaxPoolSize`)" — **missing condition**
  - Fix: Line and quote from origin/main at 9c7758b (applied from the L12 entry in PR #31). The burst clause left out of PRs #31 and #36 is measured: in Windows x64 players UniTask 2.5.11 kept one pooled runner per peak concurrent call (10,000 after a 10,000-call burst, used heap +3.3 MB on Mono and +5.4 MB on IL2CPP) until `TaskPool.SetMaxPoolSize` capped it, and a cap set later trims that method's pool at its next burst. Say that a burst's peak stays pooled until capped.
  - Findings: V01-F15 (E5), J06-F03 (E4, E1)
- L24 "**UniTask** (players): a dropped `async UniTask` (never awaited, no `Forget()`) allocates 240 B per call on Mono, 376 B on IL2CPP" — **missing condition**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L24 reads "awaited calls cost 0 B in steady state, except on IL2CPP with the shipped deferred-runner workaround", so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84. Mark 2026-12-18 (V06 fold questions): add that UniTask's 0 B for awaited calls in steady state does not hold on IL2CPP with the shipped deferred-runner workaround for awaited calls that complete within one frame: each takes a new runner, which returns to its pool only at the next PlayerLoop step, and the pool then keeps every one of them. UniTask 2.5.11 in Windows x64 IL2CPP Development players (6000.6.11f1): 471-1,332 B per call for same-frame patterns (nested `async UniTask<int>` levels, `WhenAll`, a caught exception after an await, generic `async UniTask<T>`), 0 B with the workaround compiled out (a package edit); `UniTask.Yield` 0 B either way. Bytes are from Development players (`#if DEBUG` paths and Unity checks included): say so. ARM64 and other IL2CPP targets not measured.
  - Findings: V06-F14 (E5), J06-F03 (E4, E1), J06-F19 (E5, E4, E1)
- L— — **gap**
  - Fix: Unverified: add the single-await rule for pooled `Awaitable` (never await one twice or keep it after completion).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: same as the Awaitable entry above; add the single-await rule (A09-F18, A01-F26, E1, E4).

## knowledge/gc-allocation/enumerator-boxing-coverage.md

- L— — **gap**
  - Fix: Unverified: add the Transform fix: iterate children with `childCount` and `GetChild(i)` instead of `foreach`.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `foreach` over a `Transform` allocates an enumerator object and makes two native calls per child; `for` over a cached `childCount` with `GetChild(i)` allocates nothing (B19-F12, A15-F13, E4).

## knowledge/gc-allocation/extension-methods-hot-paths.md

- L5 "Use a generic constraint: `static void Foo<T>(this T s) where T : struct, IShape`" — **missing backend split**
  - Fix: Unverified: on IL2CPP each value-type instantiation is fully specialized C++, so every struct type adds code size; state that cost.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: IL2CPP gives each value-type instantiation its own specialized code, so every struct type adds code size (A06-F07, A07-F15, E1).
- L6 "**Large structs by `in`** (`this in PathNode node`) to avoid copies" — **missing condition**
  - Fix: Unverified: give the size threshold (other topics use more than 16 B) and the trade-off that `in` on small structs adds an indirection and saves no copy.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class C): probe to build: managed player (Mono and IL2CPP, x64 Release): readonly struct of 8, 16, 24, 32, 64 bytes passed by value against `in`, hot loop, no non-readonly member calls; changes extension-methods-hot-paths.md L6 (the size threshold; the defensive-copy mechanism is A16-F02, E4, but no finding measures the by-value against `in` crossover).
  - Verify result (2026-12-18, class C probed): partly: 8-, 12- and 16-byte `float` structs (not readonly-specific, not extension methods) passed by value against `in` to a non-inlined method in Windows x64 players: on Mono `in` was faster at every size (5.9 against 14.2-15.7 ns per call), on IL2CPP Master equal at every size (1.69-1.98 ns); the 24-, 32- and 64-byte sizes were not run, so the threshold above 16 B on IL2CPP stays open and the line's "Large structs" condition needs a per-backend size (V06-F10, E5).

## knowledge/gc-allocation/gc-modes-heap-behavior.md

- L5 "If collecting does not free enough, the heap grows." — **wrong**
  - Fix: A collection is triggered by allocation volume since the last collection against a threshold derived from the live heap, not by "the allocation does not fit". In Mono and IL2CPP Windows x64 players the garbage per automatic collection was 77-85% of the source formula: about two thirds of the live pointer-holding bytes with Incremental GC off and one third with it on; pointer-free live data such as `byte[]` raises it far less (8-9x more collections per MB than pointer-holding data with Incremental GC on, 3-6x off). When the heap grows it adds about a third of its size per step, 256 KB rising to a 16 MB cap (measured on both backends and modes). The source's "collect first, then grow only with Incremental GC off" showed no difference for a burst of live objects (same steps on and off, more collections on), so do not state it as a measured contrast; a garbage burst never grew an empty heap in either mode, and over 64 MB of live data it grew the heap less with Incremental GC on (16-32 MB, 11 collections) than off (48-64 MB, 5 collections), so the "grows instead of collecting first" claim stays out (V02-F19).
  - Findings: L01-F02 (E1), L01-F08 (E1, E4), V01-F01 (E5), V01-F03 (E5), V02-F19 (E5)
- L9 "**Incremental costs**: write barriers add overhead whenever references change." — **missing backend split**
  - Fix: Line and quote from origin/main at e21e084. The barrier is paid per reference store into the heap (also stores through `ref`, even into stack locals), allocation or not: about 14 ns per store on Mono players, where the JIT emits it when the runtime starts in incremental mode, and 9.5-10 ns on IL2CPP x64, where it is compiled in only with Incremental GC on (null stores pay too). 100,000 stores per frame cost about 1 ms (IL2CPP) to 1.5 ms (Mono) on the test CPU; code that writes only values pays nothing. Confirmed in Windows x64 Mono and IL2CPP Master players: an array reference store cost about 13 ns (Mono) and 9 ns (IL2CPP) more with Incremental GC on than off, literal `null` and struct-field stores included, while an `int` store cost the same (0.6 ns).
  - Findings: J06-F34 (E5, E4), Z010-F05 (E4, E5), L01-F06 (E1, E4); V10-F05 (E5) for the Master players (CSG-27)
- L11 "`System.GC.Collect()` (full, blocking) and `GarbageCollector.CollectIncremental` still work" — **missing condition**
  - Fix: Line and quote from origin/main at 9c7758b. `CollectIncremental` works only with Incremental GC on: with it off one call returns false at once and collects nothing. In Manual mode its slices keep to a non-zero budget except the first slice of a cycle, which overran by about 3.5 ms in Mono and IL2CPP Windows x64 players (1, 3 and 10 ms budgets).
  - Findings: V01-F06 (E5), D20-F03 (E4, E1)
- L— — **gap**
  - Fix: Name the API behind L8's "pass it to the GC API yourself": without VSync or a target frame rate the GC advances only in the allocation slow path or through `GarbageCollector.CollectIncremental`. Unverified (audit): also name `GarbageCollector.incrementalTimeSliceNanoseconds`.
  - Findings: L01-F06 (E1, E4); last sentence audit claim, unverified

## knowledge/gc-allocation/gc-strategy.md

- L3 "Unity's Mono/Boehm memory pool only grows and never shrinks" — **wrong**
  - Fix: The heap's address range never shrinks, but resident (committed) memory does on some targets: free heap blocks unused for 6 collections are decommitted on IL2CPP everywhere except Web and on Mono for Android, Linux and macOS; never on Windows Mono (Editor included) or Web. Only whole free blocks qualify, `GC.Collect` does not force it, and an allocation-free steady state runs few collections, so the post-spike footprint can stay; keeping the peak down still matters.
  - Findings: K12-F01 (E1, E4), L01-F03 (E1, E4)
- L4 "small fragments claiming space first shatter the pool, and later large objects can't fit" — **missing condition**
  - Fix: Holds for large objects only. Boehm serves objects up to about 2 KB (header included) from 4 KB blocks dedicated to one size class, so small allocations never fill gaps between large objects and do not shatter space for them; small-object fragmentation is half-empty blocks of one size, caused by a changing mix of object sizes. Keep "allocate long-lived large arrays early" for objects over about 2 KB and drop "then let small allocations fill the gaps".
  - Findings: L01-F04 (E1), C11-F03 (E1), L08-F03 (E1) (ALLOC-08)
- L5 "it adds write barriers to some C# calls, up to ~1 ms per frame" — **wrong**
  - Fix: Barriers apply to reference stores, not calls: about 14 ns per heap reference store on Mono players and 9.5-10 ns on IL2CPP x64, compiled into IL2CPP builds only with Incremental GC on. The cost scales with the store count (100,000 stores per frame is about 1 ms IL2CPP, 1.5 ms Mono on the test CPU), so "~1 ms" is the Manual's figure without device or workload, not a ceiling. Async and event code ran 1.3-4x slower on Mono players with it on.
  - Findings: L01-F06 (E1, E4), L01-F08 (E1, E4), J06-F34 (E5, E4), Z010-F05 (E4, E5); audit claim agrees ("~1 ms" unsourced)
- L6 "Call `GC.Collect()` deliberately where a pause is imperceptible" — **missing condition**
  - Fix: Unverified: `GC.Collect()` is a full blocking collection even in incremental mode; name `GarbageCollector.CollectIncremental` as the sliced alternative.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: every `GC.Collect` overload is one full blocking collection on Mono and IL2CPP; `GarbageCollector.CollectIncremental(ulong)` exists as the time-sliced call (D20-F03, A11-F06, E4, E1).
- L6 "`GarbageCollector.CollectIncremental(ulong nanoseconds)` is the time-sliced call" — **missing condition**
  - Fix: Line and quote from origin/main at 9c7758b (applied from the L6 entry above). Same condition as gc-modes-heap-behavior.md L11: the call works only with Incremental GC on (off: it returns false and collects nothing).
  - Findings: V01-F06 (E5)

## knowledge/gc-allocation/linq-iterators.md

- L3 "(`Where/Select/Any/First/ToList` all allocate enumerators, delegates, or result containers)" — **missing condition**
  - Fix: Line and quote from origin/main at e21e084. Not every call allocates. Unity 6.6 ships the pre-.NET 5 System.Linq: `Count()` returns `ICollection<T>.Count` without enumerating, `First()`/`Last()`/`ElementAt()` take the `IList<T>` path without allocating, and non-capturing predicates are cached delegates (closures-delegates.md L6). But `Any()` always allocates an enumerator, also on a `List<T>` or array (not on an empty array, which returns a cached enumerator), so replacing it with `Count`/`Length` is a real allocation fix (Roslynator RCS1080, off by default). Keep the ban but state it as a policy. Now measured in Windows x64 Mono and IL2CPP Master players, sources held as `IEnumerable<int>`: `Count()`, `First()`, `Last()` and `ElementAt()` allocated 0 B on a `List<int>` and an `int[]` (`Count()` also on a `HashSet<int>`); `Any()` allocated one enumerator per call on a non-empty collection, 48 B for a `List<int>` or `HashSet<int>` and 32 B (Mono) or 48 B (IL2CPP) for an `int[]`, at 126-174 ns per call, and 0 B on an empty array; `Any(p)`, `First(p)`, `Count(p)` allocated one 32-48 B enumerator per call and the `Where(p).Any()/First()/Count()` forms one 48-80 B iterator. So `First` in the list is wrong for collections without a predicate; `Where`, `Any` on a non-empty collection and the predicate overloads do allocate.
  - Findings: N01-F06 (E1, E4), N05-F04 (E4, E1), E03-F19 (E4, E2), A09-F07 (E1, E4) (CSG-03, CSG-02); V10-F01 (E5) and V10-F02 (E5) for bytes and time per call (CSG-03, CSG-04)
- L— — **gap**
  - Fix: Unverified: add the struct enumerators of `Queue`/`Stack`/`HashSet`/`LinkedList`, `foreach` over `NativeArray` and `Span`, and the delegate costs of `List<T>.ForEach`/`RemoveAll`/`Find`.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: `HashSet<T>`, `LinkedList<T>`, `Queue<T>`, `Stack<T>` and `NativeArray<T>` enumerators are public nested structs in Unity 6.6, so `foreach` over the concrete type does not box; `Span<T>` foreach is an index loop (Managed/UnityEngine/UnityEngine.CoreModule.dll, MonoBleedingEdge/lib/mono/unityjit-win32/mscorlib.dll and System.dll metadata, A16-F07, E4); delegate cost of `ForEach`/`RemoveAll`/`Find`: one delegate call per element, allocation only for capturing lambdas and method groups (A09-F07, C02-F03, E4).

## knowledge/gc-allocation/managed-allocation-checklist.md

- L7 "over 10,000 elements the GC may treat them as long pointer lists to check" — **wrong**
  - Fix: No element-count threshold exists: arrays of pointer-free elements are never scanned at any length, arrays of references are scanned word by word at every length (unused capacity included), and arrays of structs that contain references are marked per element by bitmap. Keep bulk data in pointer-free element types or `NativeArray`. Read from IL2CPP's source and measured in Mono and IL2CPP Windows x64 players: a full collection over 1M structs took 0.27/0.18 ms without a reference field and 7.6/7.5 ms with one `object` field (V01-F05).
  - Findings: L08-F06 (E1), V01-F05 (E5); audit claim agrees
- L8 "**`params`**: each call allocates an array." — **missing condition**
  - Fix: An empty `params` call passes `Array.Empty<T>()` under Unity's compiler and allocates nothing; any call with arguments allocates. C# 13 `params` span and collections are unavailable at C# 9 and would still build a heap array per call on Unity's profile.
  - Findings: Z126-F02 (E4), A14-F30 (E2); audit claim agrees
- L9 "Compilers and IDEs do not warn." — **missing condition**
  - Fix: True only without allocation analyzers: PerformanceSensitiveAnalyzers (HAA rules) report boxing and other allocations in Unity 6.6's own compile inside members marked `[PerformanceSensitive]` (see zero-gc/analyzer-severity.md).
  - Findings: Z126-F01 (E4); audit claim agrees
- L— — **gap**
  - Fix: Unverified: name `Array.Empty<T>()` as the preallocated empty array in the returned-arrays bullet.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `Array.Empty<T>()` is in the 6.6 netstandard 2.1 surface and is what the compiler passes for a zero-argument `params` call (A11-F01, A09-F08, E4).

## knowledge/gc-allocation/pooling.md

- L14 "defaultCapacity: 32, maxSize: 256);" — **wrong**
  - Fix: `defaultCapacity` only sizes the pool's internal list and creates no objects; warm-up is a load-time loop of `Get` followed by `Release`. Say so beside the sample, since the acceptance line requires warm-up.
  - Findings: I02-F08 (E2, E4); audit claim agrees
- L17 "using (ListPool<Enemy>.Get(out var tmp)) { /* tmp is returned automatically when done */ }" — **missing condition**
  - Fix: Returning at the end of `using`/`finally` is safe only when nothing else (a job, a callback, a pending async operation) still holds the pooled object; after `Release`/`Return` the pool can hand it out again at once. HANDOFF quotes an "always return in finally" rule for this file; no such line exists, this `using` line is the nearest.
  - Findings: D04-F21 (E1)
- L18 "for byte[] and similar use System.Buffers.ArrayPool<T>.Shared" — **missing condition**
  - Fix: Unity 6.6's `ArrayPool<T>.Shared` trims its per-thread arrays after every GC on Mono (a `GetMemoryInfo` stub reads pressure as High), so steady rent/return re-allocates after collections there; IL2CPP players kept 1024-element and 64K-`char` arrays (at most one new array in 10 forced and none in about 1,400 automatic collections) but re-allocated a 64 KB `byte[]` after most forced and some automatic collections (V02-F18); arrays over 1,048,576 elements are never pooled; only the first array of a size per thread is lock-free (each further one held costs two monitor pairs; a miss locks every per-core stack, 0.85-0.99 µs Mono, 1.5-1.9 µs IL2CPP); `Create()` does not trim but is not faster. For per-frame main-thread scratch keep a resident buffer or a hand pool (4-6x faster). For reference-type arrays clear the used slots before `Return` (default `clearArray: false`), or they keep object graphs alive.
  - Findings: D08-F10 (E4), Z031-F02 (E5, E4, E1), K12-F03 (E1), V01-F14 (E5); audit claim agrees (max length)
- L21 "+ a cap (so a peak doesn't blow it up)" — **missing condition**
  - Fix: `maxSize` caps only the inactive objects `Release` keeps (the surplus goes to `actionOnDestroy`); `Get` creates without limit, so live objects are unbounded. A refuse or evict policy needs its own `CountActive` check before `Get`.
  - Findings: I02-F08 (E2, E4)
- L25 "(on in the Editor and development builds, off in release builds)" — **wrong**
  - Fix: The double-release check exists only in the Editor: no player CoreModule, development or release, contains it, so `collectionCheck: Debug.isDebugBuild` costs and catches nothing in development players; the O(n) scan per `Release` is Editor-only. Add an own debug-only check if players must detect double releases.
  - Findings: A09-F13 (E1, E4), L01-F12 (E1, E4)
- L— — **gap**
  - Fix: Add: `UnityEngine.Pool` (ObjectPool and the collection pools) is not thread-safe, main thread only; `LinkedPool<T>` follows the same pattern.
  - Findings: A09-F13 (E1, E4); audit claim agrees

## knowledge/gc-allocation/strings.md

- L6 "_sb.Append("Gold: ").Append(gold); label.SetText(_sb); }" — **wrong**
  - Fix: In Unity's class library (Mono and IL2CPP) the numeric `StringBuilder.Append` overloads call `IFormattable.ToString` (current culture) and append the temporary string, so `.Append(gold)` allocates per call. Allocation-free: `gold.TryFormat` into a `stackalloc` `Span<char>`, then `Append(ReadOnlySpan<char>)`, or TMP `SetText` with numeric arguments.
  - Findings: E01-F14 (E2, E1, E4), D01-F10 (E4)
- L7 "label.SetText("Gold: {0}", gold);  // TMP's built-in formatting produces no string" — **missing condition**
  - Fix: Unverified: the numeric overload takes `float`, so an `int` above 2^24 (16,777,216) loses precision; state the range.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: every `TMP_Text.SetText` overload with arguments takes `float` parameters, so an `int` above 16,777,216 loses precision (com.unity.ugui/Runtime/TMP/TMP_Text.cs L2675-2787 under Resources/PackageManager/BuiltInPackages, E4).
- L8 "adopt the ZString library (Cysharp — an allocation-free StringBuilder)" — **missing condition**
  - Fix: ZString's default `CreateStringBuilder()` rents 64 KB from `ArrayPool<char>.Shared` and gets a new array after each GC (the shared pool trims every collection; 40 of 40 in the probe), so it allocates per GC per thread; `CreateStringBuilder(true)` uses one thread-static buffer instead. Builders are mutable structs: a copy disposed twice returns one array twice. "Allocation-free" holds for integers only: ZString formats floats through Unity's current-culture `ToString` (lossy `G7`/`G15`, 555-759 ns on Mono x64), its UTF-8 builder allocates two strings per float and throws `NotSupportedException` for `'G'` with a precision, custom structs box unless registered with `RegisterTryFormat`, enum format strings are ignored and `[Flags]` combinations allocate.
  - Findings: J02-F02 (E1, E5), J02-F03 (E1, E5), J02-F05 (E1, E4, E5), J02-F04 (E1, E5), J02-F19 (E1, E5) (STR-05)
- L12 "Compare with string.Equals(a, b, StringComparison.Ordinal) to avoid culture-sensitive comparison cost" — **wrong**
  - Closed: applied in PR #46 (ea77fae); origin/main at 24762d8 L12 reads "// == and string.Equals(a, b) are already ordinal; Compare, StartsWith, EndsWith and IndexOf(string) default to culture:" and L14 reads "// Mono only: a.Length == b.Length && string.CompareOrdinal(a, b) == 0", so this line needs no further change; the quote above is from 036dce4.
  - Fix: Line and quote from origin/main at 036dce4 (L9 at 3a16532). `==` and `string.Equals(a, b)` are already ordinal; culture cost applies to `Compare`, `StartsWith`, `EndsWith` and `IndexOf(string)` (3.4-76x ordinal on Mono, 5-270x on IL2CPP, Windows x64 players). Ordinal equality is not cheap on Unity's Mono: about 51 ns for two different equal-length 9-char strings and 258 ns at 65 chars on the x64 player runtime (49 and 253 ns in a quiet Mono player), against 14 and 23 ns (12 and 22) for `a.Length == b.Length && string.CompareOrdinal(a, b) == 0`. On IL2CPP `==` is already fast (2.5 ns at 9 chars, 10.4 at 65) and the `CompareOrdinal` form is slower up to 23 chars: keep that advice Mono-only.
  - Findings: M06-F07 (E5, E4), E01-F10 (E2, E1, E4), F02-F02 (E4, E5), C12-F10 (E4, E2), V02-F04 (E5, E4), V02-F05 (E5) (STR-09, STR-10)
  - Conflict: the cost is settled by V02-F05 for Mono and IL2CPP (see group list, Settled). The Mono mechanism stays open: F02-F02 (4-13x slower than `CompareOrdinal` at 23-100 chars) blames `Unsafe.ReadUnaligned`, which Mono splits into byte copies, M06-F07 the out-of-line `UIntPtr` operator calls; settle by a Mono JIT disassembly of `SpanHelpers.SequenceEqual` (no rule change).
- L15 "which Unity trims at every GC (Mono; IL2CPP unconfirmed), so it allocates again after each collection, per thread" — **missing backend split**
  - Fix: Line and quote from origin/main at 9c7758b. Same result as csharp-rules/write-zero-alloc-strings-closures-buffers.md L8: Unity's Mono trims the shared pool after every GC; ZString's 64K-`char` buffer is now probed (V02-F18): Mono re-allocated it after each of 10 forced collections and up to every frame under steady garbage, IL2CPP once in 10 forced and never in about 1,460 automatic collections (a 64 KB `byte[]`, by contrast, after most forced and some automatic ones). State the Mono trim and the measured IL2CPP rate.
  - Findings: V01-F14 (E5), D08-F10 (E4), J09-F16 (E5, E4)
- L— — **gap**
  - Fix: Add the C# 9 fact: `$"{i}"` with a value-type hole lowers to `String.Format` with boxed arguments (interpolated string handlers are C# 10). Add span routes: `int.TryFormat(Span<char>)` with `StringBuilder.Append(ReadOnlySpan<char>)`; unverified (audit): `string.Create`, TMP `SetCharArray`.
  - Findings: Z126-F02 (E4), D01-F10 (E4); last items audit claim, unverified

## knowledge/gc-allocation/unity-api-allocations.md

- L5 "`Physics.RaycastAll` / `OverlapSphere` | Returns a new array each call" — **outdated for 6.6**
  - Fix: Unverified: Physics2D `*NonAlloc` methods are deprecated in recent Unity (use the overloads that take a results array or List); separate 2D from 3D and name batched `RaycastCommand`.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: Physics2D `*NonAlloc` methods exist but are `[Obsolete]` and hidden in 6.6; the replacements take `ContactFilter2D` plus an array, a list or a `NativeArray` (B19-F19, N02-F06, E4); the 3D `Physics.RaycastNonAlloc` family is current (Documentation/en/ScriptReference/Physics.RaycastNonAlloc.html, E1).
- L11 "`material.SetColor("_Color", c)` | Same as above + material instantiation" — **wrong**
  - Fix: Unverified: the material instance comes from reading `renderer.material`, not from `SetColor` on a shared material.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: the instance comes from reading `renderer.material`/`materials`; `Material.SetColor` on a shared material does not instantiate (B19-F21, Documentation/en/ScriptReference/Renderer-material.html, E4, E1).
- L11 "`Shader.PropertyToID` + MaterialPropertyBlock" — **outdated for 6.6**
  - Fix: Unverified: in URP/HDRP a `MaterialPropertyBlock` breaks SRP Batcher and GPU Resident Drawer compatibility; limit MPB advice to the Built-in RP or explicit instancing, as rules/unity-csharp-core.md does.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: a `MaterialPropertyBlock` makes a renderer incompatible with the SRP Batcher (Manual SRPBatcher-Incompatible.html, SRPBatcher-Materials.html, E1); the GPU Resident Drawer excludes renderers with a custom MPB (profiler counter `Excl: Custom MaterialPropertyBlock` in com.unity.render-pipelines.core/Runtime/GPUDriven/Debug/GRDProfilerCounters.cs, E4, exclusion semantics inferred from the counter name).
- L— — **gap**
  - Fix: Unverified: add Unity 6 APIs: `CompareTag(TagHandle)`, `FindObjectsByType` (`FindObjectsOfType` obsolete), `TryGetComponent` (Editor null `GetComponent` allocates).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds, with a correction: `CompareTag(TagHandle)` exists and "can be faster" (B19-F05, E4, E1); `TryGetComponent` only avoids the Editor allocation when the component is missing (Component.TryGetComponent.html, E1); `FindObjectsOfType` is obsolete, and in 6.6 the `FindObjectsByType` overloads that take a `FindObjectsSortMode` are obsolete too, so name `FindObjectsByType<T>()` and `FindObjectsByType(Type, FindObjectsInactive)` (Documentation/en/ScriptReference/Object.FindObjectsByType.html, Object.FindObjectsOfType.html, E1).

## knowledge/guides/project-settings-checklist.md

- L17 "iOS and consoles require IL2CPP" — **missing condition**
  - Fix: Incomplete for 6.6: Android ARM64, tvOS, visionOS, Web, Linux ARM64, Embedded Linux and QNX are IL2CPP-only too; Mono runs only on Windows, macOS, Linux x64 and Android ARMv7. Rules for mobile, Web or console targets must be stated and verified for IL2CPP.
  - Findings: A06-F01 (E1) (COMPAT-15)
- L22 "Spreads GC spikes; up to ~1 ms/frame barrier cost" — **missing condition**
  - Fix: The barrier cost scales with reference stores, not up to a fixed ceiling: about 14 ns per heap reference store on Mono and 9.5-10 ns on IL2CPP (compiled out of IL2CPP builds with the setting off); 100,000 stores per frame is about 1 ms (IL2CPP) to 1.5 ms (Mono) on the test CPU. "~1 ms" is the Manual's figure without device or workload. Turning it off trades this for full stop-the-world collections; compare both builds on device.
  - Findings: J06-F34 (E5, E4), Z010-F05 (E4, E5), L01-F06 (E1, E4), L01-F08 (E1, E4)

## knowledge/jobs-burst-dots/batch-job-apis.md

- L5 "Dozens to hundreds of rays per frame (vision, bullets, landing points)" — **missing condition**
  - Fix: Unverified: the threshold is unsourced; add the settings that decide the gain, `minCommandsPerJob` and `QueryParameters` (maxHits).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds in part: `minCommandsPerJob` and `maxHits` are `RaycastCommand.ScheduleBatch` parameters, while `QueryParameters` holds only `hitTriggers`, `hitBackfaces`, `hitMultipleFaces` and `layerMask`; the Fix should name `minCommandsPerJob` and `maxHits`, not `QueryParameters`; the "dozens to hundreds" threshold has no source: remove or soften (Mark 2026-12-18) (ScriptReference/RaycastCommand.ScheduleBatch.html, ScriptReference/QueryParameters.html, E1).
- L7 "`NavMeshQuery` (experimental) | Synchronous pathfinding | Batched pathfinding" — **outdated for 6.6**
  - Fix: Unverified: `Experimental.AI.NavMeshQuery` is documented as deprecated without replacement (seen on the 6000.3 Script Reference); verify for 6.6 and drop or mark the row.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds in part: 6.6 marks `Experimental.AI.NavMeshQuery` Obsolete with "Use NavWorld instead" (`Unity.AI.Navigation.LowLevel.NavWorld` exists), so it is deprecated with a replacement, not without one; the Fix should say replace the row with NavWorld (ScriptReference/Experimental.AI.NavMeshQuery.html, ScriptReference/Unity.AI.Navigation.LowLevel.NavWorld.html, E1).
- L8 "Physics multithreaded solver | — | Turn it on directly in Project Settings" — **wrong**
  - Fix: Unverified: no setting of that name exists; 3D PhysX already runs multithreaded and 2D physics has its own multithreading options. Verify for 6.6 and name the real setting.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the 3D Physics settings page has no multithreading setting and no "multithreaded solver" entry, and 2D physics has its own Multithreading group; the "3D PhysX already runs multithreaded" half has no source in the 6.6 docs, so the Fix should drop the row or say only that 2D has a Multithreading settings group (Manual/class-PhysicsManager.html, Manual/class-Physics2DSettings.html, E1).
- L— — **gap**
  - Fix: Unverified: "and friends" should name SpherecastCommand, BoxcastCommand, CapsulecastCommand and ClosestPointCommand; other engine batch APIs are missing: Mesh.MeshData jobs, IJobParticleSystem, Animation C# jobs, AsyncGPUReadback, Texture2D.GetPixelData/GetRawTextureData as NativeArray.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: `SpherecastCommand`, `BoxcastCommand`, `CapsulecastCommand` and `ClosestPointCommand`, `Mesh.AllocateWritableMeshData`, `ParticleSystemJobs.IJobParticleSystem`, `Animations.IAnimationJob`, `Rendering.AsyncGPUReadback` and `Texture2D.GetPixelData` all exist in the 6.6 Script Reference, so the list is right (ScriptReference pages of those names, E1).

## knowledge/jobs-burst-dots/burst.md

- L3 "commonly giving **10–100×** on math-heavy code" — **missing condition**
  - Fix: The 10-100x (and 2-5x over IL2CPP) figure is an unmeasured rule of thumb. The gain depends on whether loops vectorize, on aliasing, on IL2CPP settings (C++ compiler configuration, null and bounds check stripping) and on where it is measured: the Editor runs Mono with Burst safety checks On by default, so Editor ratios differ from player ratios. Branchy scalar code with random memory access gains far less. State the baseline backend and re-measure per workload on the target backend.
  - Findings: B13-F14 (E0, E1)
- L3 "takes 342.9 ms on Mono and 1.4 ms as a Burst-compiled job, ~245×" — **missing condition**
  - Fix: The e-book example is Editor Mono main-thread code against a Burst-compiled job, one historical Editor measurement; treat it as such, not as a Burst-versus-Mono codegen ratio. Unverified (audit): the job side also gains from parallelism, which the ratio mixes in.
  - Findings: Z094-F08 (E5, E1, E4 via Z001-F03 and Z059-F12); parallelism part: audit claim, unverified
- L3 "LLVM compiles the IL into vectorized native code targeting the CPU" — **missing condition**
  - Fix: Burst vectorizes only some loops: it needs a unit-step counter over a count known before the loop, no conditional loads on SSE4 and NEON, visible sizes for early-exit searches, and several accumulators (or `FloatMode.Fast`) for float reductions; may-alias pointers add runtime overlap checks, `float3` array-of-struct loops do not vectorize across elements, `FloatMode.Deterministic` turns loop vectorization off and the Web target has no SIMD. Details and findings in simd.md L33.
  - Findings: H02-F07 (E1, E4), H02-F04 (E1, E4), H02-F05 (E1, E4), refined by Z069-F02 (E1, E4), D06-F09 (E4, E2), B08-F03 (E4, E1), H02-F09 (E1, E4), B01-F09 (E1, E4), B06-F16 (E4, E1)
- L3 "targeting the CPU ... it works on mobile too (ARM NEON)" — **missing condition**
  - Fix: Name the target instruction sets and their conditions. `IsXXXSupported` folds to a constant per compiled target, and AOT builds compile once per selected target CPU. x64 levels stop at AVX2 (no AVX-512 target); a project with default Burst AOT settings builds X64_SSE2 and AVX2, not the Manual's SSE2 and SSE4 (a saved `BurstAotSettings_<platform>.json` keeps its selection), so every x64 CPU without AVX2, SSE4.2-only ones included, runs the SSE2 code. On Arm the default ARMV8A target (Android Arm64; the only Arm64 level for iOS, tvOS and visionOS) has no dot-product, crypto, CRC32, RDM or FP16 path: those intrinsics fail to compile there even inside `IsNeonSupported` and need ARMV8A_AARCH64_HALFFP, which the macOS Apple-silicon slice always uses, so one job compiles to different code on an iPhone and on a Mac. The Web (WASM32) target emits no SIMD.
  - Findings: B06-F02 (E4, E1), G14-F02 (E4, E1), G14-F09 (E4, E1), G11-F06 (E1, E2, E4), B06-F16 (E4, E1), Z793-F05 (E4, E1) (SIMD-06, SIMD-07)
- L7 "**Not allowed**: managed objects, classes, strings, ordinary arrays, boxing, or `throw` (restricted)." — **wrong**
  - Fix: Burst rejects managed objects, `new` of classes or arrays, boxing and non-readonly statics, but `static readonly` primitive and struct arrays compile and fold to constant data (index and `Length` in place only; never pass, write or nest them). Strings work only as literals or interpolation for `Debug.Log`, FixedString and exception messages; reading a `static readonly string` compiles silently into a bogus pointer. Simple `throw` compiles: the Editor catches and logs it, players abort, `finally` does not run on that path, `catch` is unsupported (BC1006). Guard throws with `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]`, otherwise warning BC1370 and an abort in players.
  - Findings: B03-F01 (E1, E4), B03-F02 (E1, E4), B03-F04 (E1, E4), B03-F06 (E1, E4), B03-F08 (E1, E4), B03-F09 (E4), B03-F11 (E1, E4)
- L8 "Prefer `Unity.Mathematics` (`math.xxx`, `float3`) over `Mathf` / `Vector3` for math" — **missing condition**
  - Fix: Give the reason and the limit. In Burst, `Mathf` and `System.Math` calls compile to double-precision kernels (half the vector lanes) and `Matrix4x4 *` stays an out-of-line call, while `math.*` runs float kernels and the `float4` types are native SIMD types; batch transcendental calls (`sin`, `exp`, `log`, `pow`) over arrays so they vectorize (scalar calls go to SLEEF). Outside Burst, `math` transcendentals and rounding call `System.Math` in double and `float4x4` products run scalar (memcpy plus scalar math on Mono, scalar C++ on IL2CPP), so switching from `Mathf` gains nothing there; in Mono every `float3`/`float4` operator is a struct-returning call evaluated in double, about 9 ns per operator (i7-5930K), so managed loops over them ran 3-5x slower and the preference is Burst only (Z793-F07, E5; mechanism A07-F04, F02-F10). Conversions between UnityEngine and Mathematics types are inlined field copies: convert at the job boundary.
  - Findings: B15-F03 (E4), B15-F04 (E4), D06-F04 (E4), B03-F21 (E1, E4), B15-F02 (E4, E1), I17-F15 (E4, E1), B15-F19 (E1), K07-F08 (E3)
- L8 "they are slower in some cases and vectorize worse" — **wrong**
  - Fix: Wrong for array-of-struct loops: Burst vectorizes loops over plain `float` fields and over `UnityEngine.Vector3` as interleaved groups, while loops over `float3` fields stay one element per iteration (Burst reads a `float3` as a 3-lane vector, which the loop vectorizer rejects). For full width store x, y and z as separate arrays or `float4` packs (see memory-layout/aos-to-soa.md L16).
  - Findings: H02-F09 (E1, E4), B15-F14 (E4)
- L9 "Use `Unity.Mathematics.Random` for random numbers (a value type, reproducible, one instance per thread)" — **missing condition**
  - Fix: Add how and the pitfalls. In jobs create one generator per index with `Random.CreateFromIndex(index)` (a generator copied into parallel jobs repeats one sequence; the job-copy behaviour is not tested). It is xorshift32: a zero state returns 0 forever (the Editor throws on a zero seed, players do not check), small consecutive seeds give near-zero first draws (hash the seed), and it fails BigCrush and PractRand (splitmix64 or pcg32 cost about the same in C# where quality matters). On Mono keep the generator struct in a local inside the loop. A `System.Random` shared by several threads on Mono collapses to returning 0 permanently, and Unity's `System.Random` is the Knuth subtractive generator behind virtual calls: keep it out of hot code.
  - Findings: B15-F16 (E1, E0 for the job copy), B15-F15 (E1, E4), I06-F11 (E2, E1, E4), Z069-F08 (E1), M03-F03 (E5, E2), E04-F15 (E4, E2)
- L10 "Jobs > Burst > Inspector shows the generated assembly" — **missing condition**
  - Fix: Add the compile-time check: `Loop.ExpectVectorized()` called unconditionally in a hot Burst loop's body fails compilation (BC1321) when the loop stops vectorizing. Do not put it inside an `if` (6000.6.11f1 reported BC1321 there, although the Manual says it gives no error); it is no width guard for float sums, because on ARMV8A an in-order float reduction counts as vectorized; and the Web (WASM32) target emits no SIMD, so the call fails Web builds: keep it out of code compiled for the Web. Read the Inspector with Burst safety checks off: with them On (the Editor default) `NativeArray` and `NativeList.AsArray()` loops compile to scalar code with per-element checks while `UnsafeList` and `FixedList` loops keep their vector code, so the Inspector understates what players (checks off) get.
  - Findings: B06-F13 (E4, E1), H02-F10 (E1, E4), B06-F16 (E4, E1), B08-F18 (E4), B14-F22 (E4), B01-F07 (E1, E4) (BURST-17)
- L10 "`[BurstCompile(CompileSynchronously = true)]` guarantees the first call already runs the optimized version" — **missing condition**
  - Fix: The flag matters in the Editor, where Play mode compiles Burst asynchronously and runs the managed version until compilation finishes. Players load Burst code compiled ahead of time into one native library, so it has no effect there.
  - Findings: B13-F15 (E0, E1, E4), B01-F01 (E1, E4) (BURST-13)
- L11 "a `[BurstCompile]` static method plus a function pointer (`BurstCompiler.CompileFunctionPointer`) is a good way" — **missing condition**
  - Fix: Line from origin/main at 91839b6: the quote is now L13. In 6.6 managed code can call a `[BurstCompile]` static method directly (static, non-generic, in a non-generic `[BurstCompile]` type; anything else silently stays managed); IL post-processing turns the call into a function-pointer call. Each read of `FunctionPointer<T>.Invoke` creates a new delegate (in Windows x64 players 160 B per read on Mono and 146 B on IL2CPP Master and Release), so cache it in a static field. A small function can be slower than plain C# because of the interop transition: pass a batch per call, never one element. Prefer jobs: in the manual's sqrt kernel a plain `IJobParallelFor` beat a batched function pointer 1.26x and an unbatched one 1.93x. Call `BurstCompiler.CompileFunctionPointer` once per method into a `static readonly` field: each call repeats reflection and, with Burst disabled, pins the delegate with a `GCHandle` that is never freed.
  - Findings: B03-F14 (E1, E4), B03-F27 (E1, E4), B19-F24 (E4, E1), B19-F25 (E4), V16-F01 (E5) (BURST-10)
- L— — **gap**
  - Fix: Missing: (1) FloatMode guidance. `FloatMode.Fast` allows reciprocals, reassociation and FMA contraction, folds `math.isfinite`, `math.isinf` and `x != x` to constants (`math.isnan` survives), deletes Kahan compensation and reassociates hand-written polynomials and range reductions: use it only where results may change and are tested with a tolerance. `FloatMode.Deterministic` sets flush-to-zero around each entry point, disables loop vectorization (integer loops too), ignores `FloatPrecision.Low`, rejects intrinsics (BC1305), and on ARMv7 sets no flush-to-zero without any diagnostic. FloatPrecision and default targets: see the Gaps entry "Burst float mode and default targets". (2) Aliasing: a may-alias affine loop still vectorizes behind runtime overlap checks that run on every loop entry, and each may-alias pointer pair raises the trip count below which the scalar loop runs; values reloaded from memory the loop may write block vectorization outright. Mark written raw pointers `[NoAlias]` when they cannot overlap and copy pointers and bounds held in a struct passed by `ref` into locals. (3) Types: `decimal` (16-byte software arithmetic) is documented as unsupported and only partly compiles; use `char` only as a 16-bit integer. (4) Safety-check settings: Jobs > Burst > Enable Safety Checks offers Off, On (the Editor default; back to On after an Editor restart) and Force On (ignores `DisableSafetyChecks = true`); players compile with checks off unless a Development build sets `UNITY_BURST_ENABLE_SAFETY_CHECKS_IN_PLAYER_BUILD`. Burst intrinsics (simd.md L29 covers part): X86 up to AVX2 with FMA, F16C, BMI1/2 and POPCNT, `Arm.Neon` v8.0-v8.2 on ARM64 only (loads and stores only `vld1`/`vst1`, one-register table lookups), typeless `v64`/`v128`/`v256`; every intrinsic and every helper that uses one needs its own `IsXXXSupported` guard (BC1200 otherwise), never a cached flag; write the ladder newest to oldest with a 128-bit tier below AVX2, ending in plain C#; immediates must be literals or `const` (BC1304); outside Burst every flag is false, x86 intrinsics run slow reference code and Neon intrinsics throw. Unverified (audit): OptimizeFor and the Unity.Burst.CompilerServices hints (hints partly covered in branch-optimization.md).
  - Findings: item 1: B01-F08 (E1, E4), B15-F06 (E4, E1), B15-F07 (E4), I01-F32 (E4, E2), I17-F09 (E4), B01-F09 (E1, E4), Z059-F04 (E4), Z059-F05 (E4, E1); item 2: B08-F03 (E4, E1), B08-F04 (E4), B08-F05 (E4), Z069-F03 (E1, E4); item 3: B03-F18 (E1, E4); item 4: B01-F07 (E1, E4), B06-F01 (E4, E1), G14-F01 (E4, E1), B06-F03 (E4, E1), B06-F04 (E4, E1), C07-F03 (E1, E4), M06-F02 (E4, E2), Z092-F01 (E1, E4), B06-F05 (E4, E1); OptimizeFor and hints: audit claim, unverified (BURST-17, SIMD-05, SIMD-09, SIMD-10, SIMD-11)

## knowledge/jobs-burst-dots/dots-2022-lts-ecosystem.md

- L3 "Status text below is from the e-book written in spring 2024 for Unity 2022 LTS" — **outdated for 6.6**
  - Fix: Unverified: the notes were never re-checked against the Unity 6.6 package set; verify each package statement for 6.6 or mark it historical.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: the file is dated to the 2022 LTS e-book and its own header says to check each package in Unity 6; the package set is Entities, Entities Graphics and Physics 6.6.0 core packages (A10-F01, E4), so mark it historical until each statement is re-checked.
- L18 "the default backend is deterministic (same inputs, same results)" — **missing condition**
  - Fix: Unverified: determinism holds only for the same build, platform and CPU architecture; it does not imply cross-platform determinism.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class D): hardware-limited: cross-platform determinism of Unity Physics needs the same simulation run on different CPU architectures (x64 and ARM64); the 6.6 package docs say "completely deterministic" with no platform condition (BuiltInPackages/com.unity.physics/Documentation~/design.md, index.md).

## knowledge/jobs-burst-dots/ecs-dots.md

- L1 "## 3. ECS / DOTS (Entities 1.x) — the ultimate move at maximum scale" — **outdated for 6.6**
  - Fix: In Unity 6.6 Entities is the editor-locked core package 6.6.0 (core since 6.4; the last registry version was 1.4.2); drop "Entities 1.x".
  - Findings: A10-F01 (E4, E1), A10-F08 (E1, E4) (COMPAT-17)
- L20 "not managed components (less efficient, may be phased out)" — **outdated for 6.6**
  - Fix: Managed `IComponentData` and managed shared components are deprecated in Entities 6.6 (managed shared components raise analyzer warning EA0017); say so instead of "may be phased out". Add that `UnityObjectRef<T>.Value` is a managed lookup on every access (faster in 6.6 than before) and cannot be Burst-compiled: keep `Value` reads on the main thread and out of inner loops.
  - Findings: B16-F20 (E1, E4), B16-F04 (E1, E4) (DOD-28)

## knowledge/jobs-burst-dots/ecs-systems.md

- L1 "## ECS systems and data (Entities 1.x)" — **outdated for 6.6**
  - Fix: Relabel for Entities 6.6 (the core package 6.6.0). The 128-entity cap at L7 holds: chunks are 16 KiB with 16,320 bytes of component data, capacity is that area divided by the summed per-entity size (the 8-byte `Entity` included), lowered for 64-byte array alignment and clamped to 128, so an entity of 127 bytes or less reaches the cap. Unverified (audit): the API names against Entities 6.6.
  - Findings: A10-F01 (E4, E1), A10-F08 (E1, E4), B16-F01 (E4); API part: audit claim, unverified (COMPAT-17, DOD-20)
- L29 "Entities don't need pooling: creating and destroying them is cheap" — **missing condition**
  - Fix: Holds for batched creation and destruction: create from the final archetype (or a prefab) in one call and use the `ComponentTypeSet` and `EntityQuery` overloads (6.6 docs: adding one component to one million entities takes 3.5 ms by query against 35 ms by `NativeArray<Entity>`, and enabling an enableable component 0.03 ms). Adding components one at a time creates intermediate archetypes that stay for the run, and per-entity structural changes inside loops are costly, as the file's own L9 rule says.
  - Findings: B13-F23 (E0, E1, E4), B16-F15 (E1) (DOD-24)
- L— — **gap**
  - Fix: Missing: (1) enableable components (`IEnableableComponent`) as the alternative to add/remove for often-toggled state: a toggle flips a bit (no structural change), all-on and all-off chunks take fast paths, mixed chunks pay a per-entity bit walk, and a disabled component still costs its size; each independent tag doubles the possible archetypes. (2) Shared-component fragmentation: entities with different shared values never share a chunk, so shared components pay only for few distinct values processed per group; every distinct archetype costs at least one 16 KiB chunk. (3) Change filters work per chunk, fire on any read-write access and OR at most two types. (4) `ComponentLookup` random access is a chain of dependent loads: fine by the hundreds per frame, a problem by the thousands. (5) EntityCommandBuffer playback is Burst-compiled but single-threaded on the main thread; record with batch overloads and one buffer per job.
  - Findings: B16-F03 (E1), B16-F05 (E4, E1), B16-F02 (E1), B16-F04 (E1, E4), B16-F08 (E4, E1), B13-F25 (E0, E4, E1), B16-F13 (E4, E1) (DOD-22, DOD-23, DOD-25, DOD-26, BURST-33)

## knowledge/jobs-burst-dots/INDEX.md

- L7 "[The Burst compiler](burst.md): SIMD and GC-free native code" — **missing condition**
  - Fix: Unverified: vectorization is conditional; describe Burst as native code that vectorizes suitable loops, not as SIMD code in general.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: Burst vectorizes conditionally: aliasing blocks it (B08-F04), safety checks on stop NativeArray loops vectorizing (B08-F18), `FloatMode.Deterministic` and `OptimizeFor.Size` turn it off (B01-F09, B01-F04), Web emits no SIMD (B06-F16) (E4).
- L8 "[ECS / DOTS (Entities 1.x)](ecs-dots.md): adoption test, hybrid GameObject + ECS mode" — **outdated for 6.6**
  - Fix: Unverified: the Entities package documented for Unity 6.6 is version 6.6.0, so "Entities 1.x" is stale (same label in ecs-dots.md L1 and ecs-systems.md L1). L12's "2022 LTS" label matches its file's own dating and changes only if that file is re-verified.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: Entities is core package 6.6.0 in 6.6, so "Entities 1.x" is stale (A10-F01, A10-F08, E4).

## knowledge/jobs-burst-dots/job-rules-and-scaling.md

- L6 "keeps one worker thread per extra core (8 cores: 1 main + 7 workers)" — **wrong**
  - Fix: The default worker count is logical processors minus one: 12 logical processors (6 cores with SMT) gave `JobsUtility.JobWorkerCount` 11 in Mono and IL2CPP release players on Windows x64; other platforms and big.LITTLE were not checked. Unverified (audit): platforms cap the count and JobWorkerCount is configurable.
  - Findings: Z094-F08 (E5, E1, E4 via Z001-F03 and Z059-F12); caps and configurability: audit claim, unverified
- L6 "a started job runs to completion and is never preempted." — **missing condition**
  - Fix: Unverified: only the job scheduler never preempts a running job; the OS can still preempt worker threads.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: the job scheduler never preempts a started job (A01-F32), but the OS still schedules worker threads, moves them between cores and can take performance cores away (G14-F04, G14-F07, E1, E2).
- L12 "`Native*` types run safety checks ... `Unsafe*` types run no checks" — **wrong**
  - Fix: Native* safety checks (dispose tracking, job-conflict errors) exist only where `ENABLE_UNITY_COLLECTIONS_CHECKS` is defined, which is the Editor; in players Native* and Unsafe* run the same unchecked code. Unsafe* lack safety handles but keep the bounds and capacity checks wherever `ENABLE_UNITY_COLLECTIONS_CHECKS` or `UNITY_DOTS_DEBUG` is defined; in Burst these also follow Burst's safety-check setting. Unverified (audit): an undisposed container is reported by leak detection, not thrown.
  - Findings: B14-F02 (E4), Z001-F03 (E4), Z094-F08 (E5, E1, E4 via Z001-F03 and Z059-F12); throw-vs-log part: audit claim, unverified
  - Conflict: audit says the checks run in Editor and development builds; Z001-F03 found no 6.6 player build (Development, Checked and Debug included) defines `ENABLE_UNITY_COLLECTIONS_CHECKS`; settle by building a Development player that leaks and double-schedules a NativeArray and checking for any report.

## knowledge/jobs-burst-dots/job-system.md

- L3 "consider it only when the main-thread cost exceeds 0.5 ms" — **missing backend split**
  - Fix: Unverified: the 0.5 ms break-even is unsourced and the same for every backend; Mono, IL2CPP and Burst move it, so state it as a rule of thumb to re-measure on the shipping backend.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): remove or soften (Mark 2026-12-18): the 0.5 ms break-even has no source; state it as a rule of thumb to re-measure on the shipping backend, or drop the number.
- L25 "JobHandle h = job.Schedule(pos.Length, 64);" — **missing condition**
  - Fix: Unverified: add guidance for choosing innerloopBatchCount: small batches for heavy per-item work, larger batches for light work.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: the 6.6 Manual procedure is to start `innerloopBatchCount` at 1 and raise it until the gain is negligible (low values spread work evenly, high values cut per-batch overhead), and several batches per worker let faster cores steal the tail (A01-F32, G14-F04, E1).
- L32 "**you must Dispose when done** (leaks are reported by the safety checks)" — **missing condition**
  - Fix: Leak reports come from the Collections safety checks, which exist only where `ENABLE_UNITY_COLLECTIONS_CHECKS` is defined: the Editor. No 6.6 player build defines it, Development and Checked included, so leaks in players go unreported.
  - Findings: Z001-F03 (E4), Z094-F08 (E5, E1, E4 via Z001-F03 and Z059-F12)
  - Conflict: audit says leak reporting holds in Editor and development builds with collections checks on; Z001-F03 says no player build defines the symbol; settle by a Development player that leaks a NativeArray and checking the log.
- L33 "chain dependencies with `JobHandle` (`job2.Schedule(dep: h1)`)" — **wrong**
  - Fix: Unverified: the parameter is named `dependsOn`, so the named argument `dep:` does not compile; write `dependsOn: h1`.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: `IJobExtensions.Schedule` and `IJobParallelForExtensions.Schedule` name the parameter `dependsOn`, so `dep:` does not compile and the Fix is right (ScriptReference/Unity.Jobs.IJobExtensions.Schedule.html, ScriptReference/Unity.Jobs.IJobParallelForExtensions.Schedule.html, E1).
- L34 "**Don't Complete on the same frame**: ... collect the result in LateUpdate" — **missing condition**
  - Fix: LateUpdate is the same frame, so the rule contradicts itself. State the condition: when the result is needed this frame, schedule as soon as the inputs are ready and complete as late as possible (for example in LateUpdate). In 6.6 `Schedule` only queues the job locally: workers see it after `JobHandle.ScheduleBatchedJobs()` or when something completes it, so "let it run in parallel" needs a `ScheduleBatchedJobs()` after scheduling a group and before long main-thread work (not after every job in a loop). Unverified (audit): when deferring to a later frame, respect the TempJob 4-frame limit.
  - Findings: B13-F18 (E0, E1), A01-F32 (E1); TempJob part: audit claim, unverified (CONC-22)
- L35 "For bulk Transform operations use `IJobParallelForTransform` + `TransformAccessArray`." — **missing condition**
  - Fix: `Schedule` sorts by hierarchy and runs transforms that share a root on one thread, so parallelism needs separate root hierarchies. `ScheduleReadOnly` skips sorting and filtering, so a read-only job must check `TransformAccess.isValid`. Every TransformAccess property access is a native call; use the combined Get/SetPositionAndRotation.
  - Findings: B19-F14 (E4, E1)
- L37 "only `Native*` run the disposal and thread-safety checks." — **missing condition**
  - Closed: applied in PR #47 (59c7426); origin/main at 24762d8 L37 reads "only `Native*` run the disposal and thread-safety checks (in the Editor only). Use the `Unsafe*` twin where the `Native*` wrapper cost shows in a Burst profile or in managed player code" and "not free in Burst" (detail in `jobs-burst-dots/native-containers.md`), so this line needs no further change; the quote above is from ea77fae.
  - Fix: Line and quote from origin/main at ea77fae. Correct for safety handles, but Unsafe* containers still run the same bounds and capacity checks when `ENABLE_UNITY_COLLECTIONS_CHECKS` or `UNITY_DOTS_DEBUG` is defined. All of these checks exist only in the Editor (no player defines either symbol), and in Burst they also follow Burst's safety-check setting. The `Native*` wrapper also costs where the checks are gone: creating one makes two allocations (header, then buffer), and every element access loads the header pointer first; the package's own managed-code numbers (Editor with checks on, i9-9900KS, Unity 2022.3) put `NativeList` at about 0.4x the speed of `UnsafeList`, while Burst code with checks off shows no significant gap. Windows x64 Release players (6.6) confirm the Burst side (`NativeList`, `UnsafeList` and `NativeArray` reads and `Add` equal in jobs), while managed player code still paid for the wrapper in places: `NativeList` index reads 1.29 against 0.776 ns per element for `UnsafeList` on Mono (equal on IL2CPP Master), `NativeList.Add` 2.86 against 0.854 ns on IL2CPP Master (2.41 against 2.28 on Mono). So the line keeps `Native*` as the default and names the `Unsafe*` twin for where the wrapper cost shows: in a Burst profile, or in managed player code (the figures above; Mark 2026-12-18), accepting the lost safety checks. Also on L37, "`Allocator.Temp` (very cheap ...)" lacks a condition: in Burst a Temp `NativeArray` is still an engine allocate call, a clear (unless `NativeArrayOptions.UninitializedMemory`) and a free call; allocate once per job, not per element or chunk, and put small bounded buffers on the stack (`stackalloc` or a `FixedList`).
  - Findings: B14-F02 (E4), Z001-F03 (E4), B14-F03 (E4, E3, E1), B14-F20 (E3), V03-F16 (E5), Z059-F11 (E4, E0), B14-F23 (E4) (ALGO-33, BURST-29)
- L— — **gap**
  - Fix: Missing: IJobFor and ScheduleParallel, JobHandle.ScheduleBatchedJobs, CombineDependencies, ParallelWriter, `[WriteOnly]`, `[NativeDisableParallelForRestriction]` (the attribute for writing any index from a parallel job; the Unity 6 e-book wrongly names `[NativeDisableContainerSafetyRestriction]`), NativeArrayOptions.UninitializedMemory, Dispose(JobHandle).
  - Findings: Z094-F12 (E1, E4 via the named findings) for the attribute; rest: audit claim, unverified

## knowledge/jobs-burst-dots/main-thread-scheduling.md

- L10 "if (Time.realtimeSinceStartupAsDouble - t > 0.004) {" — **missing condition**
  - Fix: Unverified: derive the slice from the frame budget (frame-budgets.md) instead of a fixed 4 ms, and note that reading the clock per item has its own cost when items are cheap.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): keep, worded as a recommended default (Mark 2026-12-18): deriving the slice from the frame budget is a design default; a clock read per item is an engine call, so it matters only when items are cheap.
- L18 "can be thrown onto the thread pool with `Task.Run` or Unity 6's `Awaitable.BackgroundThreadAsync()`" — **missing condition**
  - Closed: applied in PR #35 (ea83aba); origin/main at 1fb7df3 L21 reads "each `BackgroundThreadAsync()` switch is an unpooled `Task.Run` that copies the main-thread context (816 B; `MainThreadAsync()` back costs nothing), and `Task.Run` copies the execution and synchronization context (about 670 B more than with flow suppressed)" and L22 "On Web there are no managed threads and `Task.Run` causes an unrecoverable browser hang", so this entry needs no further change; the IL2CPP figures and the corrected 670 B are the L21 entry below.
  - Fix: Neither route is free from the main thread: `Awaitable.BackgroundThreadAsync()` is not pooled, each switch is a `Task.Run` that copies the main-thread context (816 B per switch on Mono x64; `MainThreadAsync()` back costs nothing), and `Task.Run` from the main thread copies the execution and synchronization context (about 670 B). Fine for coarse work (one switch per load or request); for per-frame or per-item work use jobs, or queue with `ThreadPool.UnsafeQueueUserWorkItem` or inside `ExecutionContext.SuppressFlow()`. On Web there are no managed threads and `Task.Run` causes an unrecoverable browser hang [web]: use `Awaitable` without parallelism or Burst jobs.
  - Findings: Z084-F03 (E4), F07-F03 (E4, E1), F07-F06 (E4), A01-F27 (E1) (CONC-13, CONC-16, COMPAT-16)
- L18 "pure computation (touching no UnityEngine API)" — **missing condition**
  - Fix: Unverified: too absolute; some UnityEngine APIs are thread-safe. State the rule as "no main-thread-only API".
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: most `UnityEngine` APIs are main-thread only, not all, so "no main-thread-only API" is the accurate wording (A09-F17, E1, E4).
- L18 "thrown onto the thread pool with `Task.Run`" — **missing condition**
  - Fix: Unverified: thread-pool work competes with the job worker threads for the same cores; say so, in line with concurrency-async.md's advice to prefer the Job System.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: Unity's thread pool sizes itself to every core and ignores the job workers, so `Task.Run` work competes with them (D14-F04, E1, E4).
- L21 "Neither route is free from the main thread (measured on Mono x64; IL2CPP runs the same IL, not measured)" — **missing condition**
  - Fix: Line and quote from origin/main at 1fb7df3 (applied from the first L18 entry in PR #35). IL2CPP is now measured, and the figures are heap bytes in Windows x64 players (i7-5930K): a `BackgroundThreadAsync()` + `MainThreadAsync()` round trip costs 1,085 B on Mono and 1,028 B on IL2CPP Master, a `Task.Run` from the main thread 1,099 / 1,033 B including the pool thread (240 / 257 B with flow suppressed), so the context copy adds about 860 B (Mono) and 780 B (IL2CPP), not "about 670 B"; `MainThreadAsync()` back adds about nothing. Say "about 1.0-1.1 kB per switch from the main thread on Mono and IL2CPP". The line's "for per-frame or per-item work use jobs" is now measured: 1,000 `Task.Run` units took 4.1x (Mono) and 7.9x (IL2CPP Master) as long as 1,000 managed (non-Burst) jobs scheduled and completed one by one, 17x and 36x as a batch, 12x and 21x as a dependency chain, and each task from the main thread allocated about 1.1 kB where a job allocated 0 B (12 logical CPUs, 11 job workers; Burst jobs not measured).
  - Findings: V12-F02 (E5, E4), V12-F04 (E5), V12-F05 (E5), Z084-F03 (E4), F07-F06 (E4) (CONC-13, CONC-16, CONC-20)

## knowledge/measurement/benchmarkdotnet.md

- L3 "tiered JIT compilation ... This file specifies the only trustworthy way to measure." — **wrong**
  - Fix: Tiered JIT is CoreCLR's: Unity's Mono compiles each method once at first call, IL2CPP and Burst have no JIT tiers. BenchmarkDotNet cannot measure IL2CPP, Burst, the Editor or players, and covers Unity's Mono only as a standalone runtime outside the engine, so for Unity it is not "the only trustworthy way"; its CoreCLR results do not transfer to Unity's backends.
  - Findings: O10-F10 (E1, E4), O10-F01 (E4, E1), O10-F05 (E1, E0), C02-F24 (E1, E4/E1 via A10-F10 and A02-F16)
- L5 "## 1. On the .NET side: BenchmarkDotNet (the single standard)" — **missing backend split**
  - Fix: The standard for CoreCLR, but a CoreCLR BDN result is not Unity evidence; say so. BDN's stock MonoJob targets stock Mono; it can run on Unity 6.6's standalone Mono with the unityjit class library (0.15.8 from a .NET Framework host with a custom Mono path and MonoBclPath, in process inside the hosted runtime, or a 0.16-preview host on Unity's Mono), never inside the Editor or a player.
  - Findings: O10-F10 (E1, E4), O10-F01 (E4, E1)
- L11 "// always on: emits the Allocated column (bytes per call)" — **wrong**
  - Fix: MemoryDiagnoser is opt-in (the default config adds no diagnosers) and reports managed bytes per operation (divided by OperationsPerInvoke), all threads on .NET Core 3.0+. On Unity's Mono it reads 0 for allocating code (`GC.GetAllocatedBytesForCurrentThread` returns 0) and its Gen columns are one Boehm collection count. In Unity use `Is.Not.AllocatingGCMemory()` or the Profiler's GC.Alloc samples.
  - Findings: O10-F10 (E1, E4), O10-F02 (E4, E1)
- L12 "// optional: emits the JIT's assembly, to verify inlining/vectorization" — **missing backend split**
  - Fix: It shows RyuJIT code (through ClrMD) for CoreCLR and .NET Framework jobs. For Mono jobs it shells out to `mono --compile` and GNU binutils, ignoring MONO_PATH, Unity's class library and runtime options, so the listing does not match the measured Unity run. It never shows IL2CPP or Burst code (read the generated C++ and the Burst Inspector), is rejected with InProcessNoEmitToolchain, and crashes on Linux.
  - Findings: O10-F10 (E1, E4), O10-F03 (E4, E1), C02-F24 (E1, E4/E1 via A10-F10 and A02-F16)
- L37 "If the error column (StdDev) exceeds the difference itself, the conclusion is invalid." — **wrong**
  - Fix: Error and StdDev are different columns (Error is half the 99.9% confidence interval), and the stated test is neither BDN's nor sound: compare the intervals, RatioSD or `--statisticalTest` with a threshold. The Allocated column is unusable on Unity's Mono (reads 0).
  - Findings: O10-F10 (E1, E4), O10-F09 (E1, E4), O10-F02 (E4, E1)
- L38 "**The return value must be consumed** (returned or passed to `Consume`)" — **wrong**
  - Fix: Returning the value is enough, since BDN sinks it; `Consume` is an extension on IEnumerable/IQueryable that takes a Consumer, meant for lazy sequences. A near-zero result is not only dead-code elimination: under 0.15.8's default overhead subtraction an empty method that was not removed read 0.04 to 0.12 ns on Unity's Mono.
  - Findings: O10-F10 (E1, E4), O10-F04 (E1, E4)
- L40 "did it inline (the `callq` disappears), did it vectorize (`vmovups` / `vpaddd`" — **wrong**
  - Fix: BDN prints CoreCLR listings in MASM (`call`); `callq` is AT&T syntax from the Mono/objdump route. `vmovups`/`vpaddd` are AVX forms, so SSE (`movups`/`paddd`) and ARM64 NEON listings would be misread as not vectorized. A `cmp` + `jae` pair also closes ordinary loops; the bounds-check sign is a jump to a range-check-failure throw helper. All three describe RyuJIT, not Mono (no bounds-check elimination), IL2CPP (explicit C++ checks) or Burst (LLVM).
  - Findings: O10-F10 (E1, E4)
- L— — **stale: line gone**
  - Fix: HANDOFF says the file claims BDN subtracts its overhead; no line of the file mentions overhead or subtraction, so there is nothing to correct. The version-dependent default belongs to the gap entry below.
  - Findings: O05-F01 (E1), O10-F04 (E1, E4)
- L— — **gap**
  - Fix: Missing: the version-dependent overhead default (stable 0.15.8 subtracts a measured empty-method overhead and calls the benchmark through a delegate; 0.16 previews and master do neither, PR #3007, 2026-02-16), and the route for running BDN on Unity's standalone Mono (custom Mono path and MonoBclPath, or in process).
  - Findings: O10-F10 (E1, E4), O10-F04 (E1, E4), O10-F01 (E4, E1), O05-F01 (E1)

## knowledge/measurement/capture-procedure.md

- L3 "Build with **on-device + Development Build**" — **missing condition**
  - Fix: State the overhead a Development capture carries: a different native engine binary, scripts compiled with `DEBUG` in 6000.6.11f1, and marker costs of 13 to 45 ns per pair while idle (55 to 200 ns while recording; Windows x64, one machine). Use such captures to localize; take shipping timings from a non-Development player. The audit's "safety checks" part does not hold: Collections checks never reach players (Z001-F03).
  - Findings: O01-F05 (E4, E1), O01-F09 (E5, E4, E1), Z001-F03 (E4)
- L12 "Find GC.Alloc callers with the Profiler's Call Stacks toggle" — **missing condition**
  - Fix: Stacks start with the next recorded frame, and capturing them adds work per allocation, so the timing of allocation-heavy frames recorded with Call Stacks on is inflated: record timings and allocation sites in separate captures. A stack entry's link opens the method's first line, not the allocating line.
  - Findings: O01-F02 (E1; E0 for the timing inflation, not measured) (MEAS-18)
- L15 "visible as the `Profiler.CollectGlobalStats` marker" — **wrong**
  - Fix: Unverified which name 6.6 shows: the 6.6 Manual names the module-statistics marker `Profiler.CollectEditorStats` (an Editor-only marker), and neither string was found by a byte search of the 6000.6.11f1 Editor and player binaries. Check the name in a 6.6 capture before keeping or replacing it.
  - Findings: O01-F04 (E1), Z386-F04 (E1; lists the name as not checked) (MEAS-02)
- L16 "The `Others` marker is profiler overhead; it is absent from final builds, ignore it." — **wrong**
  - Fix: Wrong for Play mode: there Editor work is grouped under `EditorLoop` and counted as Others in the CPU chart, so Others is not only profiler overhead. Play-mode numbers at most locate cost (see L3).
  - Findings: O01-F03 (E1), Z386-F04 (E1) (MEAS-18, MEAS-01)
- L17 "Frame Count up to 2000 for longer captures (costs Editor memory)" — **outdated for 6.6**
  - Fix: (Extra: not in HANDOFF or audit; noticed while reading the cited finding.) In 6.6 Preferences > Analysis > Profiler > Frame Count ranges from 600 to 4,000 frames (Editor memory cost; data is discarded under memory pressure). Replace "up to 2000" and recheck the stated 300-frame default against that range.
  - Findings: O01-F08 (E1)

## knowledge/measurement/cpu-vs-gpu-bound.md

- L14 "Quick corroboration: halve the render resolution (`Screen.SetResolution`, or URP Render Scale = 0.5)." — **missing condition**
  - Fix: Unverified: the test detects only fragment- or bandwidth-bound GPUs; a vertex- or geometry-bound GPU reads as CPU-bound, and with VSync on mobile the frame rate moves in refresh-rate steps.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the Manual lists fill rate (resolution-dependent), memory bandwidth and vertex processing as separate GPU limits, and a lower resolution only cuts the first, so a vertex-bound GPU shows almost no change and reads as CPU-bound; VSync steps are already in frame-budgets.md (Documentation/en/Manual/OptimizingGraphicsPerformance.html, E1).
- L18 "shows CPU vs. GPU against the target frame time on all platforms" — **missing condition**
  - Fix: The Highlights module exists in 6000.6 but is off by default: activate it in the Profiler's module list. Its CPU Active Time is the longer of main and render thread after subtracting wait markers, so it can exceed the CPU time shown in Timeline. Unverified (audit): Highlights uses FrameTiming, and GPU frame time is unsupported on Linux OpenGL and WebGL and missing on some XR setups (frame-timing-manager.md L9); drop "on all platforms".
  - Findings: B13-F01 (E0, E1); platform part: audit claim, unverified (MEAS-33)

## knowledge/measurement/deep-profiling.md

- L11 "Leaving the support flag on costs nothing until the toggle is on." — **wrong**
  - Fix: A Deep Profiling Support build is slower even when nobody profiles: Mono adds about 20 ns to every managed call and stops inlining (22.4 ns against 2.0 ns per call), IL2CPP about 4 ns (6.6 against 2.5 ns); recording then deep-profiles every call without the toggle. Never time anything in such a build and do not leave the flag on for ordinary captures (6000.6.11f1 Development players, Windows x64, one machine). The line likely comes from Unity's 2022 profiling e-book, which says the same; drop it rather than cite the e-book.
  - Findings: O01-F11 (E5, E4, E1), Z386-F04 (E1; E5/E4 through O01-F11)
- L12 "add `-deepprofiling` to the player's arguments" — **wrong**
  - Fix: Not the switch in 6000.6.11f1 players: a Deep Profiling Support player deep-profiles every call as soon as recording starts, with or without `-deepprofiling` (Mono Development player: about 99 ns per call recording without the argument, 106 ns with it). For automation, build with Deep Profiling Support and start recording. Same origin as L11 (2022 profiling e-book).
  - Findings: O01-F11 (E5, E4, E1), Z386-F04 (E1; E5/E4 through O01-F11)
- L12 "adb shell am start -n <package>/com.unity3d.player.UnityPlayerActivity" — **outdated for 6.6**
  - Fix: Unverified: Unity 6 Android projects default to GameActivity (UnityPlayerGameActivity), so the activity name may be wrong; verify for 6.6.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: GameActivity is the default application entry point for new 6.6 projects and the manifest can hold one activity per selected entry point, so `UnityPlayerActivity` may not exist; the name is `com.unity3d.player.UnityPlayerGameActivity` or `com.unity3d.player.UnityPlayerActivity` depending on the Application Entry Point setting (Documentation/en/Manual/android-application-entries-game-activity.html, android-application-entries-set.html, E1).
- L13 "default 128 MB in players, 512 MB in the Editor" — **stale: already fixed**
  - Fix: No change: the file already gives 128 MB, which O01 read in 6000.6.11f1 Windows Development players; the Manual's command-line page (16 MB players, 256 MB Editor) is the wrong source.
  - Findings: O01-F08 (E1), O01-F10 (E5, E1)

## knowledge/measurement/diagnosis-tree.md

- L13 "Periodic spikes ... nine times out of ten it's GC.Collect" — **missing condition**
  - Fix: Unverified: the ratio is unsourced and ignores incremental GC (on by default); other periodic causes are FixedUpdate catch-up, asset loads, shader compilation and UnloadUnusedAssets.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the Manual says incremental GC is on by default and spreads collection over several frames, and nothing offline gives a nine-in-ten ratio (Documentation/en/Manual/performance-incremental-garbage-collection.html, E1).

## knowledge/measurement/five-iron-rules.md

- L5 "Take evidence with the Profiler (on device + Development Build) before optimizing, and re-measure the same scene after" — **missing condition**
  - Fix: A Development player is right for locating and attributing cost, but the before-and-after timing belongs in a non-development player of the shipping backend with the Release managed code variant: a Development player runs a different native engine binary, compiles scripts with `DEBUG` in 6000.6.11f1 and pays marker costs.
  - Findings: O01-F05 (E4, E1), O01-F12 (E5, E1) (MEAS-01)
- L6 "The editor adds its own overhead, and Mono and IL2CPP behave differently." — **missing backend split**
  - Fix: Unverified: name Burst as the third code generator; Burst code differs from both Mono and IL2CPP.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: Burst is a third code generator (LLVM-based, its own float mode, JIT in the Editor and AOT in players), not covered by "Mono and IL2CPP behave differently" (A10-F04, B01-F14, A06-F20, E1, E4).
- L6 "Editor numbers don't count." — **missing condition**
  - Fix: Unverified: Editor and Play mode numbers serve iteration and reproduction (as profiler-practice.md L21 says) but never conclusions; state that split instead of the absolute.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the Manual presents Play mode profiling as the quick way to test changes and notes Editor-only work (EditorLoop markers) and window overhead, so Editor numbers serve iteration and reproduction, with conclusions confirmed on a player (Documentation/en/Manual/profiling-play-mode.html, E1).

## knowledge/measurement/frame-budgets.md

- L6 "hard to hold, drains battery twice as fast as 30 FPS" — **missing condition**
  - Fix: Unverified: the 2x is unsourced and unconditional; battery drain depends on device, content and thermal state.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the Manual says only that a lower rendering frame rate saves power, prolongs battery life and avoids heat throttling; no source offline gives the 2x figure (Documentation/en/Manual/OptimizingGraphicsPerformance.html, E1).
- L16 "Safari caps web at 60 FPS **[web]**" — **missing condition**
  - Fix: Unverified: may not hold on high-refresh (ProMotion) displays; verify against current Safari or state the condition.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class D): hardware-limited: whether Safari caps web at 60 FPS on high-refresh (ProMotion) displays needs a browser on such a display; the Manual states no cap (webgl-browsercompatibility.html, web-build-settings.html), so the rule states the condition.
- L— — **gap**
  - Fix: Unverified: no rows for 120/144 Hz PC targets or 40 FPS modes.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: 1000/144 = 6.94 ms and 1000/40 = 25 ms are not in the table (the 120 FPS row, 8.33 ms, is); arithmetic only, no source needed.

## knowledge/measurement/measurement-traps-more.md

- L9 "`Sleep(1)` took 3-30 ms" — **missing condition**
  - Fix: Line and quote from origin/main at 1fb7df3 (the row moved from measurement-traps.md in PR #54). The 3-30 ms came from a loaded machine at a 1 ms timer resolution (Z091-F07); on a quiet machine at the same resolution `Thread.Sleep(1)` took 1.25 ms (Mono), 1.81 ms (IL2CPP Master) and 1.73 ms (IL2CPP Release) in Windows x64 players, 1.19-2.05 ms across run medians (i7-5930K). It lasts one system timer period: about 15.6 ms at the Windows default resolution (not measured), less while any process has raised it. Give the figure with its conditions (timer resolution, machine load).
  - Findings: V12-F01 (E5, E4), Z091-F07 (E5, E1) (CONC-08, MEAS-03)

## knowledge/measurement/measurement-traps.md

- L5 "Every conclusion is void (no optimization, all bounds checks on)" — **wrong**
  - Fix: Unverified: bounds checks are not a Debug-only cost; they stay in Release unless the compiler proves them removable. What Debug removes is optimization.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: bounds checks stay in Release: the player build program sets array bounds checks on whatever the configuration, and Mono does no bounds-check elimination; Debug (`/optimize-`) removes optimization, not the checks (A08-F01, A01-F14, A07-F09, A03-F05, E1, E4).
- L5 "Release / IL2CPP Master" — **missing condition**
  - Fix: Unverified: explain the IL2CPP Master versus Release trade-off (build time, link-time optimization) and measure the configuration that ships.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the Manual says Master enables all optimizations (link-time code generation on MSVC, LTO Full or Thin on Linux/QNX), takes significantly longer to compile than Release, and is recommended for shipping builds if the build time is acceptable (Documentation/en/Manual/PlayerSettings-linux.html, E1).
- L6 "The first iteration includes JIT and a cold cache" — **missing backend split**
  - Fix: Warm-up is not only JIT: Mono compiles at first call, IL2CPP has no JIT but initializes metadata on first use, Burst compiles in the background in Editor runs, and every backend has cold caches and lazy static initialization; every backend needs at least one untimed pass.
  - Findings: O05-F01 (E1), B13-F15 (E0, E1, E4)
- L7 "Dead code elimination | Absurdly fast (nanosecond scale) | Consume the return value" — **missing condition**
  - Fix: Line and quote from origin/main at ab010d1. Consuming the value is not enough on IL2CPP Master (MSVC with `/LTCG` knows across functions which calls are pure): a pure 0.01-100 ms spin whose result was stored to a static field between two timestamp reads was moved in front of the start read (0-1 µs measured), and a sunk `[MethodImpl(NoInlining)]` pure call whose argument was a constant was called once before the repetition loop and its result multiplied by the repetition count. Keep the timed code behind a `NoInlining` call or a delegate (as in `Measure.Method`), or read its input from a mutable field after the start stamp, and give a repeated call varying or field-read inputs (a `NoInlining` wrapper and a field-read input both kept the spin between the reads). What an unsunk loop loses differs by backend: Burst deleted it whole (an empty function), IL2CPP Master deleted its loads and arithmetic but kept the loop for its bounds check, and Mono's JIT deleted nothing (Windows x64 players, i7-5930K; IL2CPP Release not checked).
  - Findings: V11-F05 (E5, E4), V11-F03 (E5) (MEAS-11)
- L8 "Constant folding | The input is a compile-time constant and the whole thing is precomputed | Take the input from a field or parameter, not a literal" — **missing condition**
  - Fix: Line and quote from origin/main at ab010d1. A parameter is not enough on IL2CPP Master when its caller passes a constant: MSVC with `/LTCG` treated a `[MethodImpl(NoInlining)]` pure method called with the constant 16,384 as invariant and hoisted the call out of the repetition loop (0 ns measured per element). Take the input from a mutable (non-readonly) field, or vary it per call (Windows x64 IL2CPP Master player, `dumpbin`; IL2CPP Release not checked).
  - Findings: V11-F05 (E5, E4) (MEAS-11)
- L10 "Take statistics over many runs; ... use the high-performance power plan" — **missing condition**
  - Fix: Back-to-back samples share machine state: on a desktop without frequency control one Editor case shifted up to 2x between rounds of one launch while each round's spread stayed tight. Interleave A and B, use the round or process launch as the sample unit, compare per-round medians, and record CPU, power plan and (mobile) thermal state. Unverified (audit): the power-plan advice is Windows-only.
  - Findings: Z091-F05 (E5); power plan: audit claim, unverified
- L12 "In the Editor, Burst jobs and direct calls run as Mono code without error while Enable Compilation is off, a per-user preference shared by all projects" — **missing condition**
  - Fix: Line and quote from origin/main at ab010d1. The row holds for the Editor, and the preference stops there: a Windows x64 Mono player built with Enable Compilation off (set by the build script around `BuildPipeline.BuildPlayer`, also after deleting `Library/Bee` and `Library/BurstCache`) shipped `lib_burst_generated.dll`, reported `BurstCompiler.IsEnabled` true and ran every job as Burst code at the preference-on speed (IL2CPP not built with it off). In a player harness check instead that `lib_burst_generated.dll` shipped (stale `Library` caches once shipped a Mono player without it, V03) and that the `[BurstDiscard]` marker stayed unset, and record `BurstCompiler.IsEnabled`.
  - Findings: V11-F02 (E5, E4) (MEAS-06, BURST-13)
- L— — **gap**
  - Closed (items 1 to 4): applied in PR #33 (7a521e8); origin/main at ab010d1 L12 reads "Burst silently off | In the Editor, Burst jobs and direct calls run as Mono code without error while Enable Compilation is off, a per-user preference shared by all projects | Assert `BurstCompiler.IsEnabled` and run a `[BurstDiscard]` marker", L13 reads "Mixed `[MethodImpl(NoOptimization)]` | Burst compiles a marked method unoptimized, Mono only stops inlining it | Never compare marked with unmarked methods", L14 reads "`DateTime.UtcNow`/`Now`, `Environment.TickCount` and `Thread.Sleep` are no timers" and "Time with `Stopwatch.GetTimestamp`", and L15 reads "loop-head alignment differs (Burst x64 16 bytes, Mono x64 8, ARM64 none, IL2CPP MSVC only some loops), and on Skylake-family Intel the unmitigated JCC erratum hits about 7-10% of jumps in Burst and IL2CPP code", so items 1 to 4 need no further change. Item 5 is unverified and stays open.
  - Fix: Missing rows: (1) Burst silently off: Enable Compilation is a per-user EditorPref shared by all projects, and when off Burst jobs and direct calls run as Mono code without error; assert `BurstCompiler.IsEnabled` and run a `[BurstDiscard]` marker before timing. (2) Mixed `[MethodImpl(NoOptimization)]`: Burst compiles a marked method unoptimized, Mono only stops inlining it; never compare marked with unmarked methods, keep results in a sink instead. (3) `DateTime.UtcNow`/`Now`, `Environment.TickCount` and `Thread.Sleep` are not timers (on Windows resolution follows the timer period, 15.625 ms by default; TickCount steps 15-16 ms; Sleep(1) took 3-30 ms); use `Stopwatch.GetTimestamp`. (4) Code placement: loop-head alignment differs (Burst x64 16 bytes, Mono x64 8, ARM64 none, IL2CPP MSVC only some loops) and on Skylake-family Intel the unmitigated JCC erratum hits about 7-10% of jumps in Burst and IL2CPP code, so a few-percent change after an unrelated edit can be placement; confirm across builds or on an unaffected CPU. (5) Unverified (audit): Unity debug sources (Editor Code Optimization Debug, Development Build, Script Debugging, Burst safety checks, Jobs leak detection, IL2CPP C++ Debug) and a statistics method (intervals, outliers, min versus median).
  - Findings: Z091-F04 (E5, E4), Z091-F01 (E4, E1), Z091-F07 (E5, E1), Z162-F06 (E1, E4), E04-F07 (E4, E1, E2), Z118-F06 (E4, E1, E2); item 5: audit claim, unverified
- L— — **gap**
  - Fix: Line from origin/main at ab010d1: no row covers allocation-heavy cases. Add: an allocation loop's cost depends on the heap it runs on. In Windows x64 Mono and IL2CPP Master players 14 million `new byte[16]` cost 45-330 ns each and caused 4 to 10,520 collections across heap content and incremental mode: without incremental GC a pointer-containing live set (64-256 MB of nodes holding references) raised the cost 2.7-4.9x over an empty heap (171-330 against 64-71 ns), a pointer-free ballast lowered it (45-47 ns); with Unity's default incremental GC an empty heap collected every 62-67 KB (115-142 ns per allocation). Report allocation timings with heap size, live set (pointer-free or pointer-containing) and incremental mode, and run allocating cases in their own launch, because Boehm never compacts and a `GC.Collect` cannot restore the earlier heap (i7-5930K; IL2CPP Release not timed).
  - Findings: V11-F04 (E5, E4), M01-F10 (E5, E2) (MEAS-10)

## knowledge/measurement/memory-budgets.md

- L13 "**Untracked** memory (native plugins, drivers) is invisible to Unity" — **missing condition**
  - Fix: Not for plug-ins that use Unity's memory manager: allocations made through `IUnityMemoryManager` (named allocators, one virtual call per allocation) appear in the Memory Profiler's All Of Memory view; only plug-in memory allocated outside that interface is untracked. For plug-ins you control, allocate large blocks through it and sub-allocate inside them.
  - Findings: A01-F31 (E1) (UNSAFE-35)
- L17 "**GC Allocated In Frame** should be ~0 most frames" — **missing condition**
  - Fix: The counter exists only in the Editor and Development players, and in Play mode it counts all threads plus Editor-only samples and `EditorLoop` code, so it can exceed the CPU module's `GC.Alloc` number. Read it in a Development player.
  - Findings: O01-F10 (E5, E1), A01-F38 (E1) (MEAS-09, MEAS-07)

## knowledge/measurement/memory-leak-snapshots.md

- L5 "For managed leaks read **Path to Root** (who is holding on to it)" — **outdated for 6.6**
  - Fix: Unverified: "Path to Root" may be Memory Profiler 0.x wording; check it against the Memory Profiler 1.2.0 bundled with 6000.6.11f1 (References panel).
  - Findings: Z177-F10 (E1, E4) for the bundled version only; terminology: audit claim, unverified
- L7 "the Mono/IL2CPP heap growing and never returning memory to the OS is normal behavior" — **missing backend split**
  - Fix: Depends on backend and platform. IL2CPP (every platform except Web; Switch excluded) and Mono on Android, Linux and macOS decommit heap blocks that stayed free for 6 collections (`GC_unmap_old`), so resident memory can shrink; Mono on Windows (Editor included) and IL2CPP on Web never return memory. Address space never shrinks, only whole free blocks are released (fragmentation limits it), and `GC.Collect` does not force it. Editor measurements show the Windows Mono behaviour, not the device's.
  - Findings: K12-F01 (E1, E4), L01-F03 (E1, E4), Z177-F10 (E1, E4)

## knowledge/measurement/perf-acceptance-criteria.md

- L12 "measured frame rate, PSS peak, and thermals on the target low-end device" — **missing condition**
  - Fix: Unverified: PSS is an Android metric; name the equivalent per platform (iOS phys_footprint, a PC measure) or tag it as Android.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds, in part: PSS is an Android measure (the Scripting API exposes it only as `Android.IApplicationExitInfo.pss`), and the offline Manual names no iOS equivalent, so the `phys_footprint` name needs an Apple source; the cross-platform counter is Profiler `System Used Memory` (Documentation/en/ScriptReference/Android.IApplicationExitInfo-pss.html, Manual/profiler-counters-reference.html, E1).

## knowledge/measurement/perf-regression-guardrails.md

- L5 "(a BenchmarkDotNet project / a Unity Performance Test)" — **missing backend split**
  - Fix: A BenchmarkDotNet project measures CoreCLR, or Unity's Mono only as a standalone runtime outside the engine; it cannot measure IL2CPP, Burst, the Editor or players. Guard Unity hot paths with Performance Testing tests in a player of the shipping backend.
  - Findings: O10-F01 (E4, E1), O10-F05 (E1, E0)
- L6 "compare against the baseline, and alert when regression exceeds a threshold (say 15%)" — **missing condition**
  - Fix: A fixed percentage against a mean baseline (L7 records "mean X ns") is weaker than an interval test. Use independent sample units (rounds or process launches, A and B interleaved on the same device, Editor changeset and settings), compare medians with a rank-based interval against a relative threshold plus an absolute noise floor, and flag multimodal samples. Perfolizer's Mann-Whitney and equivalence tests are obsolete upstream; Pragmastat `Compare2` replaces them (Greater, Less or Inconclusive; at least 7 samples per side at its default misrate), run in CI tooling outside Unity.
  - Findings: C09-F12 (E1, E4), Z091-F05 (E5), Z091-F08 (E1)
- L— — **gap**
  - Fix: Missing a numeric-equivalence step: an optimization that can change precision, rounding, exception behaviour or evaluation order (float reassociation, `FloatMode.Fast`, a reciprocal multiply, another math library) ships only with a test that compares old and new results under a stated tolerance; changes that are exact by construction need none.
  - Findings: C06-F16 (E1)

## knowledge/measurement/profiler-marker.md

- L3 "it costs nothing (automatically stripped in Release)" — **missing condition**
  - Fix: Free only in release players with the Release managed code variant, except `using Auto()` on Mono (about 4 ns; IL2CPP within noise). A release player with the Instrumented variant (ENABLE_PROFILER without Development Build) still pays about 12 to 32 ns per pair and records nothing (6000.6.11f1, Windows x64, one machine).
  - Findings: O01-F09 (E5, E4, E1)
- L19 "Paired with `ProfilerRecorder` you can read metrics at runtime (frame time, GC, DrawCalls)" — **missing condition**
  - Fix: A recorder on the `GC.Alloc` marker gives nanoseconds (time in the allocation samples) and a call count, never bytes; bytes come from the `GC Allocated In Frame` counter, one frame late (`LastValue`) and only in Development players. Script markers record only in the Editor and Development players; release players offer only the counters marked available there (filter `ProfilerRecorderHandle.GetAvailable` by `AvailabilityNonDevelopment`, for example `GC Used Memory`, `System Used Memory`), and recorders that are not valid read 0 silently, so check `Valid` first.
  - Findings: O01-F06 (E1), O01-F10 (E5, E1), Z386-F07 (E1; E5 through O01-F09/F10) (MEAS-08, MEAS-07)
- L21 "In Development builds each marker costs about 10 ns (platform-dependent)" — **wrong**
  - Fix: Too low. Idle Development players: Mono 19 to 30 ns per Begin/End pair (Auto 22 to 26, BeginSample(string) 38 to 45), IL2CPP 13 to 14 ns (BeginSample 24); with a ProfilerRecorder attached about 72 to 81 ns Mono, 65 ns IL2CPP; while recording about 55 to 200 ns. A marked block must run several microseconds to keep marker cost under a few percent (Windows x64, one machine; compare within one run).
  - Findings: O01-F09 (E5, E4, E1)
- L— — **gap**
  - Fix: Missing that markers work inside Burst jobs (Profiling Core's parameterized markers are built for Burst), and ProfilerMarker metadata and ProfilerCounter.
  - Findings: Z177-F12 (E1, E4) for the Burst part; rest: audit claim, unverified
- L— — **gap**
  - Fix: Line from origin/main at ab010d1: the file covers markers and recorders but not `ProfilerUnsafeUtility.Timestamp`. Add: in Windows x64 Mono and IL2CPP Master release players it returns real 100 ns ticks (convert with `TimestampToNanosecondsConversionRatio`, 1,000,000,000 / 10,000,000 there) on the main thread, in managed jobs and inside Burst jobs, agrees with `Stopwatch` within 0.1% from 1 ms up, and is the cheaper read (20.7 against 30.8 ns on Mono, 17.0 against 20.7 ns on IL2CPP Master, i7-5930K). It reads the same clock as IL2CPP's `Stopwatch`, but Mono's `Stopwatch` counts from process start while `Timestamp` counts from boot, so never subtract a value of one from a value of the other. To time a job across frames, store it at `Schedule` and read it when `IsCompleted` turns true: for Burst jobs of 4-45 ms that measured 1.001-1.006 times the in-job time, adding a 14-29 µs start delay and a 10-17 µs poll delay (one batch-mode frame), so use it for jobs of milliseconds, not microseconds (IL2CPP Release not timed).
  - Findings: V11-F03 (E5, E4) (MEAS-08, MEAS-03)

## knowledge/measurement/profiler-practice.md

- L15 "Sampling profilers (Windows Performance Analyzer + ETW, Instruments, Android Studio) have low, constant overhead" — **missing condition**
  - Fix: Sampling overhead is not constant: it grows with shorter sampling periods and more events (several percent; averages up to about 12-14% with 16 events, plus a step once the events exceed the free hardware counters and multiplex), while counting mode is near free. Compare sampled timings only between runs with the same events and periods, and use counting mode for A/B comparisons of two builds (Ivy Bridge and Linux 3.11 data).
  - Findings: Z386-F03 (E2) (MEAS-26)
- L27 "**Depth filter 4** isolates your MonoBehaviour scripts from engine levels" — **missing condition**
  - Fix: Unverified: script marker depth depends on the player loop and differs between Editor and player captures; find the depth per capture instead of assuming 4.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class C): probe to build: managed player: capture the same scene in Play mode and in a Mono and an IL2CPP development player, read the depth of the `MonoBehaviour.Update` marker under the player loop in each; changes profiler-practice.md L27 (the number 4 and the Editor/player condition); the Manual and the Profile Analyzer package (not shipped offline) give no depth figure (E0).
- L— — **gap**
  - Fix: Missing: Profile Analyzer 1.4.2, bundled with 6000.6.11f1, counts the first selected frame twice in its Thread Summary, which skews thread medians and quartiles (fixed in 1.5.0). Marker statistics cover only frames where the marker occurs, take the lower-middle element as median and include no significance test. Upgrade to 1.5.0 when offered before reading thread medians, and compare marker frame counts as well as medians. (HANDOFF also names capture-procedure.md, which does not cover Profile Analyzer.)
  - Findings: Z177-F11 (E4, E1), Z177-F15 (as in the findings cited)

## knowledge/measurement/profiling-cadence.md

- L13 "Convert `.raw` to CSV with ProfileReader" — **missing condition**
  - Fix: Unverified: ProfileReader is a third-party UTJ tool and its compatibility with Unity 6.6 `.raw` captures is unverified; say so.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class C): probe to build: Editor-only: run `UTJ.ProfilerReader.CUIInterface.ProfilerToCsv` in batch mode on a 6.6 `.raw` written by `-profiler-log-file` (the third-party tool is not shipped offline and needs a download); changes profiling-cadence.md L13 (whether the unverified-compatibility caveat stays); the Manual says only that `.raw` can be imported into the Profiler (Documentation/en/Manual/profiler-command-line-arguments.html, ProfilerWindow.html, E1).

## knowledge/measurement/profiling-tools.md

- L15 "Project Auditor (package) | Unity 6.1+" — **outdated for 6.6**
  - Fix: (Extra: not in HANDOFF or audit; noticed while reading the cited finding.) In 6.6 Project Auditor is built into the Editor; only its code-analysis rules come as a package (`com.unity.project-auditor-rules`): the 1.0.1 copy bundled with 6000.6.11f1 silently breaks code analysis, 3.2.0 from the registry works. Same correction as project-auditor.md L3.
  - Findings: Z762-F03 (E4, E2)
- L26 "Intel VTune and GPA (Intel only)" — **wrong**
  - Fix: Too strict for VTune: its user-mode Hotspots runs on compatible non-Intel CPUs; only hardware event-based sampling (counters, top-down, memory access) needs a genuine Intel CPU. VTune hosts are Windows and Linux.
  - Findings: O13-F05 (E1, E4 via O13-F01/F03/F04), O13-F11 (E1)
- L— — **gap**
  - Fix: Missing: (1) Linux perf and Android simpleperf (free counter tools on any CPU vendor; simpleperf ships in the Editor's Android NDK r27c), Tracy (needs a native plug-in for Unity markers), on Windows WPR/WPA, PerfView and ultra, and Perfetto. (2) A hardware-counter method (cache misses, branch mispredicts, IPC) and which tool gives counters per CPU vendor and OS. (3) Symbols: IL2CPP `GameAssembly.pdb` from BackUpThisFolder plus the Editor's engine PDBs; C# lines only with `--emit-source-mapping`; Burst names need Force Debug Information or a Development build. (4) Mono JIT frames: players cannot emit a perf map or jitdump, so Linux and Android tools never name them; on Windows ETW tools (Superluminal, WPA, PerfView; ultra expected, not run) name them, and VTune does in Windows Development Mono players started with `-profiler-enable-vtune-markers`, where VTune, PIX and Superluminal also receive Unity markers without a plug-in.
  - Findings: O13-F01 (E4, E1), O13-F02 (E4, E1), O13-F03 (E1, E4), corrected by Z177-F03 (E4, E1, E3); O13-F04 (E4, E1); O13-F07 (E1, E0), corrected by Z177-F03 for VTune, PIX and Superluminal; O13-F08 (E1, E4); O13-F09 (E1); O13-F11 (E1); Z177-F02 (E1, E4); Z177-F04 (E4, E1); Z177-F06 (E1, E4 via Z177-F01); Z177-F07 (E1); Z177-F15 (as in the findings cited); Perfetto and the counter method also audit claims

## knowledge/measurement/project-auditor.md

- L3 "Package from Unity 6.1." — **outdated for 6.6**
  - Fix: In 6.6 Project Auditor is built into the Editor (`UnityEditor.ProjectAuditorModule.dll` plus the empty shim package `com.unity.project-auditor` 2.0.0); only the rules come as a package, `com.unity.project-auditor-rules`. The copy bundled with 6000.6.11f1 (1.0.1) lacks `ObsoleteDatabase.json` and silently aborts code analysis (4 issues instead of 80); install 3.2.0 from the registry and pin it.
  - Findings: Z762-F03 (E4, E2)
- L5 "to list every line that causes a managed allocation" — **missing condition**
  - Fix: The IL allocation and boxing rules (PAC2000 to PAC2006) report mostly real issues, with false positives (cached non-capturing lambdas, constant `HasFlag`, `T == null`) and false negatives (boxing through a constrained `T`, `foreach` over an interface-typed list, `ToString`); review those patterns by hand.
  - Findings: Z762-F05 (E4, E2)
- L5 "Fix Major issues first, especially in per-frame paths such as `Update`." — **wrong**
  - Fix: Hot-path context never raises severity in 6.6 (allocations stay Info, boxing Moderate), contrary to the Manual; filter on the critical-context column. Its roots are ten MonoBehaviour messages followed through direct calls only: coroutines and ECS system updates (both listed as hot in the 6.6 Manual; the module has no root for either), physics stay callbacks, `OnGUI`, interface and generic callees are never marked; review those by hand.
  - Findings: Z762-F04 (E4, E2)
- L7 "**Custom rules** for project-specific checks (texture settings, sizes, or more complex rules)." — **missing condition**
  - Fix: Projects can add asset and settings rules (and Roslyn analyzers) but no IL code rules: the code-rule base class is internal.
  - Findings: Z762-F10 (E4, E2)
- L8 "**[DEFAULT] Run it in CI or the build** and fail the check" — **missing condition**
  - Fix: The built-in fail-build options (FailBuildOnIssues, the "Log issues as Errors" preference) only log one message after a build and never fail it. A CI gate needs your own `-batchmode -executeMethod` script that audits, filters by ID, severity and critical context, compares with a saved baseline report and exits with `EditorApplication.Exit(1)`; pin the rules package version.
  - Findings: Z762-F10 (E4, E2), Z762-F03 (E4, E2)
- L9 "Fix all listed issues, then disable Domain Reload." — **outdated for 6.6**
  - Fix: Domain Reload is off by default from Unity 6.5 and static reset is generator-based, so the "then disable Domain Reload" order predates 6.6; rewrite the advice for projects where it is already off.
  - Findings: A01-F21 (E1)
- L— — **gap**
  - Fix: Missing: PAC0058 (`OnGUI`) never fires because `OnGUI` is absent from the module's message list; PAC2001 (empty message) lists `OnAnimatorMove`, whose empty body still disables root motion, so removing it changes behaviour.
  - Findings: Z762-F06 (E4, E2), Z762-F08 (E4, E2)

## knowledge/measurement/unity-performance-testing.md

- L3 "BenchmarkDotNet can't run inside Unity; the standard substitute:" — **missing condition**
  - Fix: True for the Editor and players. BDN does run on Unity 6.6's standalone Mono with the unityjit class library (0.15.8 from a .NET Framework host with a custom Mono path and MonoBclPath, in process inside the hosted x64 runtime, or a 0.16-preview host on Unity's Mono); there MemoryDiagnoser reads 0, the Gen columns are one Boehm counter, and DisassemblyDiagnoser needs binutils and ignores MONO_PATH. IL2CPP and Burst cannot be measured with it.
  - Findings: O10-F01 (E4, E1), O10-F05 (E1, E0), O10-F10 (E1, E4), M01-F10 (E5, E2), corrected by O10-F01
- L11 "// warm-up: skip JIT and first-time cache misses" — **missing backend split**
  - Fix: Warm-up is needed on every backend for different reasons: first-call JIT on Mono, metadata initialization on IL2CPP (no JIT), Burst compilation in Editor runs, plus caches and lazy static initialization.
  - Findings: O05-F01 (E1)
- L11 ".WarmupCount(10)" — **missing condition**
  - Fix: Keep WarmupCount and say why: with an explicit MeasurementCount the 6.6.0 package runs zero warm-up unless WarmupCount is set (the documented default warm-up happens only on the probing path), and WarmupCount without MeasurementCount throws.
  - Findings: C09-F08 (E1, E4), K10-F01 (E1)
- L13 ".IterationsPerMeasurement(100)" — **missing condition**
  - Fix: With MeasurementCount set, each sample is the total time of all 100 calls, not a per-call time; divide yourself and compare only results taken with identical settings. A fixed 100 can still give sub-millisecond samples; aim for samples of at least 1 ms, preferably 10 to 100 ms, since the timer counts in 100 ns steps.
  - Findings: C09-F08 (E1, E4), O02-F13 (E0), K10-F01 (E1)
- L14 "// record GC allocation per iteration" — **wrong**
  - Fix: `.GC()` records a ProfilerRecorder on GC.Alloc for the current thread only: a count of allocation calls, not bytes, integer-divided by the call count (amortized allocations can read 0), and it forces a blocking `GC.Collect()` before each timed region, so timings with and without it are not comparable. Check allocations in a separate test (`Is.Not.AllocatingGCMemory()`) in the Editor or a Development player, where the GC.Alloc stream exists (release players can read 0 and pass), and take timings in a release player.
  - Findings: C09-F15 (E1, E4), O02-F08 (E4, E1, E0), O02-F13 (E0); V11-F01 (E5) for the release-player false pass of `Is.Not.AllocatingGCMemory()` (MEAS-07)
- L19 "The conclusion must come from an **IL2CPP on-device Player**" — **missing backend split**
  - Fix: Line and quote from origin/main at ab010d1. Timing must come from the shipping backend on the target device (IL2CPP, plus Mono if Mono ships). Burst code is compiled by Burst under either backend (the audit's unverified clause, now checked in Windows x64 players: Mono and IL2CPP Master players both shipped `lib_burst_generated.dll`, reported `BurstCompiler.IsEnabled` true, left a `[BurstDiscard]` marker unset in Burst jobs, and ran the same Burst jobs within 3% of each other).
  - Findings: O02-F13 (E0); Burst part: V11-F02 (E5, E4), V11-F05 (E5) (originally an audit claim)
- L19 "In CI this doubles as a performance-regression gate (threshold assertions)." — **missing condition**
  - Fix: Line and quote from origin/main at ab010d1. Test Runner players are always Development builds (Test Framework 1.1.33 and 6.6's 1.8.0 add `BuildOptions.Development`), so their timings are not shipping timings. Release-like numbers need an `ITestPlayerBuildModifier` that clears Development (and ConnectToHost, which requires it), with the player saving its own NUnit XML, or a scripted non-Development build. The modifier route is now run (Windows x64, Test Framework 1.8.0, Performance Testing 6.6.0): a modifier that clears `Development`, `ConnectToHost` and `AutoRunPlayer`, keeps `IncludeTestAssemblies` and sets the output path, a `[PostBuildCleanup]` that exits the Editor, and a player-side `[assembly: TestRunCallback]` that writes `result.ToXml(true)` and calls `Application.Quit` ran every test kind (`[UnityTest]` and `Measure.Method` included) in non-development Mono and IL2CPP Master players and saved the NUnit XML in 3 of 3 runs each. In those players `Is.Not.AllocatingGCMemory()` passed an allocating canary (the Development control failed it), so allocation assertions stay in the Editor and Development players.
  - Findings: K10-F01 (E1) (HANDOFF cites it as K10-F06, which is a different finding), O02-F09 (E4, E1, E0); V11-F01 (E5, E4) for the run route and the false pass (MEAS-06, MEAS-07)
- L20 "wrap the old and new implementations in a `ProfilerMarker`, run each tens of thousands of times" — **missing condition**
  - Fix: Markers record only in the Editor and Development players and cost 13-45 ns per Begin/End pair idle and up to about 200 ns while recording (Windows x64, one machine), so a marker around each short call measures the marker: wrap the whole batch in one marker. More than 512K samples per thread per frame are dropped silently, so spread passes over frames.
  - Findings: O01-F09 (E5, E4, E1), O01-F08 (E1) (MEAS-19)
- L21 "When benchmarking Burst code, set `CompileSynchronously = true`" — **missing condition**
  - Fix: Applies to Editor runs, where Play mode compiles Burst asynchronously and runs managed code until compilation finishes. Players load Burst code compiled ahead of time and never run the managed fallback for a compiled method, so the flag has no effect there; scope it to Editor screening, which L19's player-only rule otherwise excludes.
  - Findings: B13-F15 (E0, E1, E4), B01-F01 (E1, E4) (BURST-13, MEAS-02)
- L— — **gap**
  - Fix: Missing: the Performance Testing 6.6.0 shipped in 6000.6.11f1 differs from what the online changelogs list for 6.6.0, so identify runs by Editor version and changeset, re-baseline when the Editor patch changes, and read the `@6.6` or local docs, never `@latest`. Unverified (audit): only Measure.Method is shown; Measure.Frames, Measure.Scope and Measure.ProfilerMarkers are missing.
  - Findings: O02-F01 (E1, E4); Measure.* part: audit claim, unverified

## knowledge/memory-layout/advanced-allocation.md

- L3 "≤512 B uses `stackalloc`" — **missing condition**
  - Fix: (Extra: not in HANDOFF; Z799-F01 names this line next to three-tier-buffers.md L7.) Same fix as knowledge/zero-gc/three-tier-buffers.md L7 (512 B stays a sound default; bound larger buffers and recursion by the thread's stack: job workers 1 MB on Windows x64 and unknown elsewhere, Web 512 KB with silent overflow, IL2CPP threads on Android, Linux and macOS ignore `maxStackSize`); this line repeats that tier.
  - Findings: Z799-F01 (E4, E1), Z799-F03 (E4)
- L3 "medium uses `ArrayPool<T>.Shared` rent/return" — **missing condition**
  - Fix: In Unity 6.6, `ArrayPool<T>.Shared` (the .NET Core 3.0 pool) trims its per-thread arrays after every GC, so steady rent/return re-allocates after each collection on Mono; IL2CPP players kept 1024-element and 64K-`char` arrays (at most one new array in 10 forced and none in about 1,400 automatic collections) but re-allocated a 64 KB `byte[]` after most forced and some automatic collections (V02-F18). Only the first array of a size per thread is lock-free; each further one held at once costs two monitor operations; a miss locks every per-core stack; arrays over 1,048,576 elements are never pooled; a single-thread hand pool was 4 to 6x faster (Mono x64, IL2CPP x64 Release). For per-frame main-thread scratch keep a resident buffer or a small owned pool; `ArrayPool<T>.Create()` does not trim but is not faster.
  - Findings: D08-F10 (E4), Z031-F02 (E5, E4, E1), V01-F14 (E5)
- L3 "Write it as a single utility method so the team doesn't decide anew each time." — **wrong**
  - Fix: Unverified: `stackalloc` memory cannot leave the method that allocates it (CS8352), so the stackalloc tier cannot sit in a shared utility method; the caller must allocate. stackalloc needs an unmanaged T, is not allowed in async or iterator methods, grows the stack inside loops, and a safe size limit depends on the thread's stack (job worker threads).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `stackalloc` memory lives until the method returns and cannot be passed out as an escaping span, not allowed in async or iterator methods, and the stack is 1 MB on job worker threads on Windows (C02-F21, Z799-F03, merged/memory-layout.md LAYOUT-21, E1, E4); the CS8352 code itself is not in a finding.
- L4 "use `CollectionsMarshal.AsSpan(list)[i].Field = x` (.NET 5+) or an array" — **wrong**
  - Fix: `CollectionsMarshal` does not exist in Unity 6.6 (does not compile). Use an array or an own array-plus-count list. Unverified (audit): `NativeList<T>` ref access is another option, and no `Add` or `Remove` may run while a span over the list is held.
  - Findings: A11-F01 (E4)
- L11 "BenchmarkDotNet's `[HardwareCounters(CacheMisses)]` (Windows, requires administrator)" — **missing condition**
  - Fix: BenchmarkDotNet cannot measure IL2CPP, Burst, the Editor or players and covers Unity's Mono only outside the engine, so its results are not Unity evidence. `HardwareCounters` also runs only out of process (BDN 0.15.8); it was not tried with a Mono job, and Mono JIT frames would not be symbolized. Unverified (audit): for IL2CPP builds use platform profilers (VTune, AMD uProf, Xcode Instruments, simpleperf, Arm Streamline).
  - Findings: O10-F10 (E1, E4); profiler list: none (audit claim, unverified)
- L11 "BenchmarkDotNet's `[HardwareCounters(CacheMisses)]`" — **wrong**
  - Fix: Unverified: the attribute syntax is `[HardwareCounters(HardwareCounter.CacheMisses)]`.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: BenchmarkDotNet's hardware-counter diagnoser is Windows, administrator and out-of-process only (M01-F11, O10-F01, E1) and BDN cannot measure IL2CPP, Burst or players (O10-F05); the attribute spelling `HardwareCounter.CacheMisses` is not in any finding, so the Fix cannot be confirmed offline here and the line should say BDN does not apply to Unity players.
- L11 "if 4× the data takes more than 4× the time, you've fallen out of cache" — **missing condition**
  - Fix: Unverified: the scaling test is confounded by TLB, algorithmic and branch effects, so a superlinear time does not by itself show cache misses.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: scaling time against data size is confounded by TLB reach (I01-F14) and by branch and algorithmic effects, so superlinear time alone does not show cache misses; cache-miss-bound claims need profiling evidence (I02-F06, E1).
- L12 "assert zero allocation from the before-and-after delta of `GC.GetAllocatedBytesForCurrentThread()`" — **wrong**
  - Fix: `GC.GetAllocatedBytesForCurrentThread()` always returns 0 on Unity's Mono (Editor) and IL2CPP, so the test passes for every input. Use Test Framework `Is.Not.AllocatingGCMemory()`, the Performance Testing package's GC sample group, or a `ProfilerRecorder` on the "GC.Alloc" marker.
  - Findings: A12-F04 (E4, E1)
- L12 "**GC behavior**: `dotnet-counters`" — **wrong**
  - Fix: The .NET diagnostics stack (dotnet-counters, EventPipe) does not work with Unity's Mono or IL2CPP players or the Editor. Use `ProfilerRecorder` on built-in counters, the Unity Profiler, or `GC.CollectionCount(0)` for a collection count.
  - Findings: D20-F10 (E1, E4)

## knowledge/memory-layout/aos-to-soa.md

- L4 "AoS (array of structs): batch-processing one attribute drags every unrelated field into cache" — **wrong**
  - Fix: Unverified: the example is a `List` of classes (an array of references plus object headers), which mixes AoS with pointer chasing; a true AoS baseline is an array of structs. The pointer-chasing part measured (line and quote from origin/main at 3029854): summing `Tuple<int,int>[]` against `ValueTuple<int,int>[]` in Windows x64 Mono and IL2CPP Master players cost 1.15-1.2x at 100 elements, 2.5-3.0x at 4 million in allocation order and 18-23x after shuffling the references.
  - Findings: none (audit claim, unverified); V08-F05 (E5) for the pointer-chasing cost (LAYOUT-09)
  - Verify result (2026-12-18, class A): holds: the example is a `List<Unit>` of a class (an object header and a pointer hop per element, as the file's own comment says), which mixes AoS with pointer chasing; a true AoS baseline is an array of structs (I01-F10, I01-F16, Z793-F07, E4).
- L13 "cold data isolated, not polluting cache" — **missing condition**
  - Fix: A `string[]` column is still a reference array that the GC scans during marking; only arrays of unmanaged element types are pointer-free and skipped.
  - Findings: C11-F02 (E1, E4)
- L15 "100% cache-line utilization plus the elimination of pointer hops" — **missing condition**
  - Fix: The gain holds when a pass reads the touched columns element by element; a pass or random access that uses the whole record favors AoS. Unverified (audit): many simultaneous columns add prefetch streams and TLB pressure.
  - Findings: I02-F14 (E2, E4); prefetch and TLB part: none (audit claim, unverified)
- L16 "it is also the prerequisite for SIMD (L4)." — **missing backend split**
  - Fix: SIMD across elements needs the same field of several elements per vector: per-component float arrays or AoSoA blocks, not `Vector3[]`. In Burst, separate x, y, z float arrays vectorized 8 per iteration on AVX2, `float3`/`float4` AoS loops stayed one element per iteration, and plain-float-field structs or `Vector3` AoS vectorize as interleaved groups (shuffles on x86). Mono does not auto-vectorize; IL2CPP does only through clang (not MSVC) once null and bounds checks are gone.
  - Findings: B15-F14 (E4), H02-F09 (E1, E4), I02-F14 (E2, E4), H02-F13 (E1; E4 via K08-F01/F06)
- L20 "When it applies: **bulk, homogeneous, column-processed** data" — **missing condition**
  - Fix: SoA is a per-access-pattern choice. Split fields that are processed apart or searched (keep search keys such as times or ids in their own array). Keep fields always used together (x, y, z) in one struct unless the loop vectorizes across elements, because splitting them costs three cache lines per element. Data with frequent insertion and deletion fits plain SoA poorly. "Particles" as an SoA example needs the backend: in Mono and IL2CPP players a full-field pass was faster over a lean struct (SoA 1.2-1.75x slower; IL2CPP SoA pays 7 null and bounds checks per particle against 1), while in Burst SoA was 1.4-4.5x faster than AoS `float3` (i7-5930K). Column-processed passes over 1 or 2 of 6 fields are where SoA pays, by backend: in Burst 3-12x over the lean struct and 8-20x over a 64-byte record; on IL2CPP only for such passes, at most 2.3x (one-field read 1.3-2.3x at every size, two-field update 1.8x in DRAM and within 15% in cache, where pointer blocks of 4 were faster still); on Mono never against the lean struct (two-field update about 6 ns per particle in every layout, one-field read 0.61-1.0x the lean struct's speed). L22: hot/cold splitting gained only beyond L2 (1.5-2.2x) on one thread; with 6 parallel Burst jobs over DRAM-sized data, where SoA, the lean struct and blocks converged within 6%, it still gave 2.6x (bytes per element decide once memory bandwidth binds).
  - Findings: I02-F14 (E2, E4), Z793-F07 (E5), Z793-F09 (E5), Z793-F11 (E5) (LAYOUT-14, LAYOUT-11)
- L— — **gap**
  - Fix: Hybrid AoSoA layouts (blocks of 4 or 8 elements per field, for example `float4` x/y/z blocks) and the Entities chunk layout (SoA per component type within 16 KiB chunks) are missing. Burst asm per layout (6000.6.11f1; X64_SSE2, X64_SSE4, AVX2, ARMV8A): `fixed float[8]` blocks per field are unrolled and vectorized to 8 elements per iteration, one 256-bit op per field on AVX2; `float4` blocks stay at 4 (128-bit, also on AVX2); AoS `float3` handles one element per iteration on every target; SoA arrays reached through a struct passed by `ref` to a static Burst method pay checks for every array pair and vectorize only from 20-32 elements, unlike job fields.
  - Findings: I02-F14 (E2, E4), Z793-F06 (E4)

## knowledge/memory-layout/cost-model.md

- L9 "~10 ns, a pointer bump" — **wrong**
  - Fix: Unity 6.6 has no inline pointer-bump path. On Mono and IL2CPP every `new` calls into bdwgc 7.7.0, which pops a size-class free list (16-byte granules on 64-bit) under one global allocation lock, with no thread-local allocation on any platform; a refill can sweep a block and, in incremental mode, do marking work. The ~10 ns figure is CoreCLR's; Unity's per-allocation cost is unmeasured.
  - Findings: C11-F02 (E1, E4), L08-F01 (E4, E1)
- L10 "Proportional to the **number of surviving objects**" — **wrong**
  - Fix: Unity has no Gen0 and no promotion. With Incremental GC on (the default; not available on Web), 19 of 20 automatic collections are partial sticky-mark cycles that trace from roots and pages dirtied since the last cycle and reclaim mostly objects allocated since then. Full collections (every 20th, `GC.Collect`, incremental off, Web) mark the whole live, pointer-containing heap. Measured in Mono and IL2CPP Windows x64 players: young garbage went at the next cycle; objects that died after surviving a collection went 1-20 cycles later, at collection numbers exactly 20 apart (V01-F02).
  - Findings: C11-F01 (E1), refined by D20-F02 (E1), V01-F02 (E5)
  - Conflict: settled by V01-F02 (see group list, Settled).
- L11 "Middle-aged objects (caches and event closures that live a few seconds) hurt most" — **wrong**
  - Fix: Unity has no Gen2, no promotion and no mid-life effect. A full collection marks the whole live, pointer-containing heap on one core (no parallel marking), so its cost follows the live heap; it is stop-the-world with Incremental GC off, on Web and for `GC.Collect`, and time-sliced otherwise.
  - Findings: C11-F01 (E1), D20-F02 (E1), L08-F01 (E4, E1), V01-F02 (E5)
- L12 "`class Point{float x,y;}` is really 24 B+" — **missing condition**
  - Fix: On 64-bit Mono and IL2CPP the object occupies 32 B: a 16 B header plus 8 B of fields, rounded up to whole 16-byte granules (measured in Windows x64 players on both backends; IL2CPP's one-byte pad makes even a bare `object` 32 B, Mono 16 B). On 32-bit targets the object header is 8 B (granule sizes there are not worked out). Checked against origin/main at 3029854: L12 already reads "`class Point{float x,y;}` takes 32 B on 64-bit Mono and IL2CPP", but has no array or string sizes; measured per type in Windows x64 players (bytes per live object, Mono / IL2CPP Master): `byte[0]` 32 / 48, `byte[8]` 48 / 48, `byte[16]` 48 / 64, `byte[32]` 64 / 80, a class with two `long`s 32 / 48, a 4-char string 32 / 48, so on IL2CPP every header-plus-payload size that is an exact multiple of 16 gains a granule.
  - Findings: L08-F03 (E1), C11-F03 (E1), V01-F04 (E5), V08-F03 (E5) for arrays, strings and the IL2CPP granule (LAYOUT-08)
  - Conflict: settled by V01-F04 (see group list, Settled).
- L13 "L1 / L2 / main memory access | 4 / 12 / 200+ cycles" — **missing condition**
  - Fix: Unverified: cache and memory latencies depend on architecture and device (mobile ARM cores differ; L3 is omitted). The same figures appear in L3 of the file.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): remove or soften (Mark 2026-12-18): the 12 and 200+ cycle figures have no source in the findings; they differ by core (Z790-F03 measures 4-cycle loads on Apple cores, Z790-F10 per-core L2 and L3 throughput), so state them as a typical desktop order of magnitude with L3 added, or drop them (E4).
- L17 "arrays ≥85 KB go straight to the LOH" — **missing condition**
  - Fix: The line is CoreCLR only (85,000 bytes). Unity 6.6 has no LOH: bdwgc treats objects over half a 4 KB block (2,048 B including the header on 64-bit; one byte lower on IL2CPP and non-Windows Mono, which add a one-byte pad) as large and rounds them up to whole 4 KB blocks, so `byte[4096]` takes 8 KB. "Allocate long-lived large buffers once" still holds because Boehm does not compact.
  - Findings: C11-F01 (E1), C11-F03 (E1), refined by L08-F03 (E1) and L08-F01 (E4, E1)
- L17 "Fix: rent from ArrayPool, or allocate once and reuse." — **missing condition**
  - Fix: Unity's `ArrayPool<T>.Shared` never pools arrays over 1,048,576 elements, so for those renting does nothing; keep such buffers resident.
  - Findings: Z031-F02 (E5, E4, E1)
- L18 "for buffers that need long-term pinning use `GC.AllocateArray<T>(pinned: true)`" — **missing condition**
  - Fix: State that this is CoreCLR only: `GC.AllocateArray` does not exist in Unity 6.6, and pinning blocks no compaction there because Mono and IL2CPP never move objects. In Unity, pinning matters only for lifetime; code shared with .NET must still follow the relocation rules.
  - Findings: D04-F01 (E4, E1), A11-F01 (E4)
- L19 "The generational intuition ("short-lived objects are cheap") does not apply in Unity" — **missing condition**
  - Fix: "No generations" holds only with Incremental GC off, on Web and for `GC.Collect`. In the default incremental mode, 19 of 20 automatic collections are partial sticky-mark cycles, so garbage that dies young is reclaimed cheaply, while there is still no promotion and no compaction (measured in Mono and IL2CPP players: an object that dies after surviving a collection waits for the next full one, 1-20 cycles later, V01-F02).
  - Findings: D20-F02 (E1), V01-F02 (E5)
  - Conflict: settled by V01-F02 (see group list, Settled).
- L19 "once the heap grows it almost never returns memory to the OS" — **missing backend split**
  - Fix: Free heap blocks unused for 6 collections are decommitted (`GC_unmap_old`) on IL2CPP on every platform except Web, and on Mono for Android, Linux and macOS; never on Windows Mono (Editor included) or on Web. Resident memory shrinks; address space does not. No setting controls it, and `GC.Collect` does not shortcut the count.
  - Findings: K12-F01 (E1, E4), L01-F03 (E1, E4)
- L19 "Incremental GC (on by default since 2019.1) only amortizes the pause" — **missing condition**
  - Fix: Web has no incremental GC. Unverified (audit): the "since 2019.1" version history, and the write-barrier cost of incremental mode is omitted.
  - Findings: D20-F02 (E1), L08-F01 (E4, E1); version and write-barrier part: none (audit claim, unverified)
- L— — **gap**
  - Fix: Unity-side facts with layout consequences are missing: a full collection marks the whole live, pointer-containing heap on one core, scanning stacks conservatively; objects without references and arrays of unmanaged element types are allocated pointer-free and not scanned during marking, which lowers mark cost.
  - Findings: C11-F01 (E1), C11-F02 (E1, E4), L08-F01 (E4, E1)

## knowledge/memory-layout/data-oriented-pipeline.md

- L8 "Add a link between data elements (pointer or array index) only when needed" — **missing condition**
  - Fix: Line and quote from origin/main at 3029854. When a link is needed, a reference and an array index differ in cost by backend and cache level: a linked-list walk over struct nodes `{ int Next; int Val; }` in one array against class nodes linked by references (Windows x64 players) was 1.2-1.8x faster in random order and 1.1x (Mono) to 3.2x (IL2CPP Master) faster in allocation order past L2; in L1 class nodes won only on Mono in allocation order (1.8x), while on IL2CPP Master indices won there too (1.46x). For packed indices `ushort` was fastest on both backends, and a 24-bit index read through `Unsafe.ReadUnaligned<uint>` plus a mask cost 1.1-1.2x an `int` index on IL2CPP Master but 5.5-6.2x on Mono, where three byte loads cost 1.8-1.9x. One thread, a fresh heap (class nodes in allocation order stream; a long-lived heap scatters them); Burst not timed.
  - Findings: V08-F07 (E5) (LAYOUT-10)
- L14 "Steps that read the same data: merge them wholly or partly" — **missing condition**
  - Fix: Line and quote from origin/main at c96bc9a. State who merges and when not to: Burst (LLVM 21.1.3) runs no loop fusion, distribution, interchange or unroll-and-jam, and Mono and IL2CPP do not fuse either (not probed), so the merge is written by hand. Keep a separate pass when an intermediate is reused by many outputs or the next step needs a global result first (reduction, prefix sum), and split a loop-carried recurrence from independent work so the independent part can vectorize. Merging pays when the steps re-read the same records and the array exceeds the cache: three steps over a 128 MB array of structs ran 1.7x (16-byte record) and 2.2x (64-byte record) faster fused on IL2CPP Master and 1.1x and 1.6x on Mono (Windows x64 players); in cache (64 KB) split and fused were within 10% on both backends, and steps over disjoint SoA arrays ran 1.1-1.2x faster split in DRAM. Burst not timed. Unverified (audit): merging can also raise register pressure.
  - Findings: H03-F01 (E1, E4), H03-F14 (E4), I17-F12 (E1, E4), I16-F03 (E2); register pressure: audit claim, unverified; V09-F01 (E5) for when merging pays (DOD-02)
- L20 "it is loaded at most about once per frame instead of at scattered call sites" — **missing condition**
  - Fix: Unverified: this simplifies instruction-cache and ITLB behavior; the code-size and inlining trade-off and how to measure it are missing.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: the claim simplifies instruction-cache and decoded-µop-cache behaviour (G04-F05); code size versus instruction cache is measured for generated code in H01-F15 and forced inlining trades code size (K07-F05), so the Fix should add the code-size and inlining trade-off and say to measure it (E4).
- L27 "Virtual calls: dispatch overhead, and normally no inlining (some JITs may inline at runtime)." — **missing backend split**
  - Fix: Line and quote from origin/main at c96bc9a. In Unity 6.6 a virtual call stays virtual on both Mono and IL2CPP, even through a sealed-class receiver, so it is not inlined; "some JITs may inline" describes CoreCLR, which devirtualizes from the receiver type. The dispatch overhead measured (Windows x64 Mono and IL2CPP Master players, small update bodies): a virtual call against a direct call to the same sealed-class objects in the same order cost 1.46x at 1,000 elements and 1.09-1.22x at a million, and a mixed type order adds a mispredicted indirect call, about 6 ns per call on both backends. Unverified (audit): Burst has no managed virtual calls.
  - Findings: F05-F03 (E1, E4), A08-F08 (E4), K04-F17 (E4, E3); A07-F08 (E1), corrected by F05-F03; Burst part: none (audit claim, unverified); V09-F03 (E5) for the dispatch cost (DOD-09)
  - Conflict: the audit says IL2CPP devirtualizes sealed calls; A08-F08, K04-F17 and F05-F03 say it does not; settled by their E4 generated code.

## knowledge/memory-layout/false-sharing.md

- L3 "write **different variables within the same 64-byte cache line**" — **missing condition**
  - Fix: 64 B is the false-sharing unit on current Intel cores and the value of `JobsUtility.CacheLineSize` on every platform. Apple ARM64 (iOS, macOS) has 128-byte lines, so the 64-byte padding of L11 can still false-share there. On x86, padding to 128 B is a hedge against the L2 spatial prefetcher's pair-line traffic, not Intel's rule. Use a 128-byte stride for hot per-thread slots where measured to matter. The slowdown is not unconditional and is stated per case (Mark 2026-12-18, V08 fold questions): on Mono and IL2CPP x64 (i7-5930K, threads pinned to different cores) a shared line of instance slots multiplied `Interlocked.Increment` cost 1.8-3.4x and IL2CPP `Volatile.Write` about 2x, but barely changed plain stores and Mono volatile stores, and threads on hyper-thread siblings showed no effect; two static fields of one class multiplied `Interlocked.Increment` cost 5.1-5.6x and IL2CPP `Volatile.Write` 5.9x, Mono volatile stores again unchanged (Windows x64 Mono and IL2CPP Master players; Gaps entry "Small objects and statics share cache lines"). Pad slots written with `Interlocked` on any backend or with `Volatile.Write` on IL2CPP. Lines 6-8 (parallel slower than serial) hold only for atomics or fences: plain `counts[i]++` counters on a shared line cost 1.1-1.5x, and Burst folds that loop away (i7-5930K, Mono and IL2CPP release players).
  - Findings: D14-F18 (E4, E1, E0), corrected by Z162-F05 (E1), J15-F07 (E5), Z083-F09 (E5) (LAYOUT-19), V08-F10 (E5, E4) for statics (LAYOUT-20)
- L11 "[StructLayout(LayoutKind.Explicit, Size = 64)]" — **missing condition**
  - Fix: Padding pays only for data written by different threads at high rates (per-thread counters, queue indices, per-worker accumulators); elsewhere it wastes memory and cache. Per-thread accumulation merged once avoids the problem. On Haswell-E (i7-5930K) a 64-byte stride was enough; the 128-byte hedge (L3 entry) gained nothing there and matters only for Apple ARM64 (not measured, hardware-limited).
  - Findings: D14-F18 (E4, E1, E0), Z083-F09 (E5)
- L11 "[StructLayout(LayoutKind.Explicit, Size = 64)]" — **missing condition**
  - Fix: Padding fixes the stride, not the alignment: on 64-bit Mono and IL2CPP array data starts 32 B after the object and is only 16-byte aligned, so 64-byte elements can straddle two lines. For line alignment allocate with `UnsafeUtility.Malloc(size, alignment, allocator)`.
  - Findings: D04-F11 (E4, E1)
- L— — **gap**
  - Fix: Unverified (audit): the example uses `Parallel.For`, while Unity's route is the Job System; the Unity variants are missing (`[NativeSetThreadIndex]` per-thread slots, `JobsUtility.CacheLineSize`, `NativeStream`, `ParallelWriter`). `JobsUtility.CacheLineSize` is the literal 64 in 6.6.
  - Findings: D14-F18 (E4, E1, E0) for the constant; rest: none (audit claim, unverified)

## knowledge/memory-layout/hotpath-structure.md

- L3 "pass by value at ≤16 B, and above that use an `in` parameter" — **missing backend split**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L3 reads "the 16 B by-value boundary holds only for System V x64 and Burst's internal x64 calls. Windows x64 (Mono, and IL2CPP with MSVC) passes every struct that is not 1, 2, 4 or 8 B as a hidden copy in memory", so this part needs no further change; the quote above is from 49c1d84. The other L3 entry below (large-struct copies, V07-F03) stays open.
  - Fix: Line and quote from origin/main at 49c1d84. The 16 B boundary holds only for System V x64 calls and Burst's internal x64 calls. Windows x64 (IL2CPP with MSVC, and Mono) passes every struct that is not 1, 2, 4 or 8 bytes as a hidden copy in memory, so `Vector3`, `float3` and `Vector4` are already stack copies. Burst's internal by-value limit is 12 B on ARM64 (every `float3`/`float4`/`int4` through memory) and 8 B on ARMv7. In time (Windows x64 players, non-inlined calls, 8-16 B `float` structs): on Mono `in` was 2.4-2.7 times faster than by value already at 8 B (5.9 against 14.2-15.7 ns per call); on IL2CPP Master by value and `in` were equal up to 16 B (see write-data-types.md L3).
  - Findings: Z162-F04 (E1, E4), Z162-F03 (E4), C11-F11 (E1, E4), V06-F10 (E5, E4) (COMP-39)
- L3 "Avoid copying large mutable structs around." — **missing condition**
  - Closed: applied in PR #50 (3029854); origin/main at 3029854 L3 reads "Over 4,096 32-byte structs in Windows x64 players, copies cost 1.6-1.8x a `ref` loop for reads and 4.2x for updates on Mono", so this line needs no further change; the quote above is from 24762d8. The operator-copy L3 entry below (V08-F04) stays open.
  - Fix: Name the loop copies: `foreach` over an array and the `List<T>` indexer and `foreach` hand out element copies. For structs over about 16 B in hot loops read and update through `ref var e = ref arr[i]` or `foreach (ref readonly var e in span)`: on Unity's Mono `foreach` over a `List<T>` of 32-byte structs ran about 10 times slower than a `ref` loop over an array, and a `ref` local update 4.1 times faster than copy-in/copy-out. In Windows x64 players over 4,096 32-byte structs (line and quote from origin/main at 24762d8): on Mono copies cost 1.6-1.8x a `ref` loop for reads and 4.2x for updates; on IL2CPP (MSVC, Master and Release) a copying `foreach` over an array loads only the fields the body reads and cost no more than a `ref` loop (one field 0.572 against 0.575 ns, all four 1.02 against 1.35 ns in Master), while copy-modify-write-back cost 1.45x a `ref` update and a `List<T>` get-modify-set 2.4x in Master and 13x in Release, so on IL2CPP the `ref` form pays for updates and `List<T>` access, not for array reads. `CollectionsMarshal.AsSpan` is missing in Unity 6.6, so keep large structs in your own array plus count.
  - Findings: M02-F01 (E5, E4, E2), M01-F08 (E5, E1, E2), A16-F05 (E1, E4), A11-F01 (E4), V07-F03 (E5, E4) (LOOPS-06)
- L3 "Avoid copying large mutable structs around" — **missing condition**
  - Fix: Line and quote from origin/main at 3029854 (the line names the loop copies, not operator copies). Name the operator copy: for large structs updated in loops, accumulate in place with a mutating instance method (`a.Add(in b)`) instead of `a = a + b`, which takes both operands by value and copies a new struct back. Summing a 256-element struct array into a local accumulator in Windows x64 players, the operator cost 3.6x (32 B), 4.4x (64 B) and 12x (128 B) the instance form on Mono, and 1.0x, 2.8x and 1.6x on IL2CPP Master (no form allocated); a static `Add(ref a, in b)` was 1.2-1.6x slower than the instance form at 64-128 B on both backends and no faster than the operator at 128 B on IL2CPP Master. C# 14's user-defined `+=` does this by itself but is unavailable at C# 9. IL2CPP Release not timed.
  - Findings: V08-F04 (E5) (LAYOUT-07); A14-F34 (E2) for the C# 14 `+=` lowering
- L5 "`T[][]` or a flattened 1-D array is faster than `T[,]`" — **missing condition**
  - Fix: Line and quote from origin/main at 24762d8. `T[,]` is slower on both backends: a flat loop took 1.53 (Mono) and 0.58 (IL2CPP) ns per element against 3.03 and 1.04 for `int[,]` (x64), because under IL2CPP `GetLength` is a call (inlined by `/LTCG` in Windows Master, a call in Release) and every `a[i, j]` reads the bounds block and checks both indices, and the loop is not vectorized. In Windows x64 players (4,096 `int`s) flat beat `T[,]` 2-2.3x on Mono and 1.1-1.3x on IL2CPP Master and Release, and rank 3 (`int[,,]`) 6.2x on Mono, 1.7x in IL2CPP Master and 3x in Release, where `GetAt(i, j, k)` stays a call per element. Flatten to `T[]` indexed `row * width + col` with the row offset in a local; read `GetLength` into locals before the loop (in a loop condition it cost about 17 ns per evaluation on Mono and raised IL2CPP Release from 0.874 to 3.00 ns per element); for a 2D view type (`Span2D<T>`) loop over row spans, not its element indexer (2-3 times a flat loop). Jagged equals flat only for long rows: with the row in a local, jagged cost 2-4% more than flat on IL2CPP Master and Release and less than flat on Mono for rows of 16 to 64 elements, and 14-21% more with 8-element rows (one null and length load per row), so "jagged or flat" holds for long rows and flat for short rows. Unverified (audit): jagged arrays lose row locality (the timings ran in L1).
  - Findings: J09-F03 (E5, E1), K08-F04 (E4), E05-F05 (E2, E1), D01-F18 (E1, E4 via A07-F09), N02-F15 (source; E4 via D01-F18), V07-F04 (E5, E4) (LOOPS-07); row-locality part: audit claim, unverified
  - Conflict: D01-F18 says flatten instead of going jagged; K08-F04 and N02-F15 accept jagged or flat. No 6.6 timing compares jagged with flat; settle by timing both on Mono and IL2CPP (research/merged/loops.md LOOPS-07). Settled by V07-F04 (E5): jagged with the row in a local is within 4% of flat on IL2CPP and faster on Mono for rows of 16 to 64 elements, 14-21% slower with 8-element rows (see Conflicts).
- L6 "plus sequential iteration is an order of magnitude faster than jumping randomly" — **missing condition**
  - Fix: Unverified: "an order of magnitude" holds only for some data sizes and access patterns; state the conditions or drop the figure.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): remove or soften (Mark 2026-12-18): measured ratios depend on size and backend: Burst SoA against AoS `float3` 1.4 to 4.5 times across L2, L3 and DRAM, 3 to 12 times against a 24-byte struct for a pass over 1 or 2 of 6 fields, and managed SoA is not always fastest (Z793-F07, Z793-F09, E5); "an order of magnitude" holds only for few-field passes over large data.
- L7 "try/catch itself is free, but `throw` is extremely expensive" — **missing backend split**
  - Fix: On Unity's Mono a method with any exception clause (including the try/finally of `foreach` over `List<T>`) is never inlined and keeps handler-live locals in memory, so keep the `try` in an outer, non-hot method. IL2CPP emits C++ `try` blocks; in Burst `finally` does not run on the exception path and throws abort in players. `throw` is expensive everywhere. Unverified (audit): Web/wasm exception modes add overhead to try regions.
  - Findings: C10-F06 (E1, E4, E0), A07-F05 (E1); Web part: none (audit claim, unverified)
- L— — **gap**
  - Fix: `stackalloc` zero-initializes its buffer, and `SkipLocalsInitAttribute` is missing in Unity 6.6: a self-declared copy compiles and works (IL2CPP drops the `memset`, Unity's Mono x64 drops the `stackalloc` clear; Mono ARM64 always zeroes); see function-pointers.md L10 and its conflict. (Extra: corrected while folding in later entries; the earlier text said Mono ignores the attribute, which Z007-F02 corrects.)
  - Findings: A11-F01 (E4), A11-F08 (E1, E4), corrected by Z007-F02 (E4, E1); A19-F10 (E1, E4)

## knowledge/memory-layout/struct-layout.md

- L4 "Auto layout + unordered fields: wasted padding" — **wrong**
  - Fix: The struct is 24 B because C# structs are Sequential by default and neither Mono nor IL2CPP reorders their fields; it is declaration order, not auto layout, that wastes the padding.
  - Findings: A16-F24 (E4, E1), Z016-F01 (E4, E1)
- L7 "saves 33% of memory bandwidth in array scenarios" — **missing condition**
  - Fix: Unverified: the saving holds only for bandwidth-bound streaming of whole elements.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: 24 B to 16 B is the 33% by arithmetic; the bandwidth saving shows only when the loop streams whole elements and is bandwidth-bound (I01-F09, Z793-F11: in DRAM every layout stops scaling at about 3 threads), so the Fix should state that condition (E4, E5).
- L9 "explicit control; mandatory for network/file binary layouts" — **missing condition**
  - Closed (read-cost part only): applied in PR #48 (49c1d84) as a new bullet; origin/main at 24762d8 L21 reads "**Reading network/file binary layouts per backend** (Windows x64 players): `BinaryPrimitives.ReadInt32LittleEndian` cost 15.8 ns per read on Mono against 0.86 ns for `Unsafe.As<byte, int>`", so that part needs no further change; L9 itself is unchanged. The Pack and ARM64 atomics sentence stays open; "Pack is not mandatory" and the endianness and ARMv7 advice are unverified.
  - Fix: Pack below natural alignment creates unaligned fields, and misaligned atomics fault on ARM64. Unverified (audit): Pack is not mandatory for wire formats; write them explicitly with a defined endianness (`BinaryPrimitives`, available in 6.6), and unaligned fields fault for some ARMv7 instructions and cost time elsewhere. Cost of that route per backend (measured, Windows x64 players; line and quote from origin/main at 59c7426): `BinaryPrimitives.ReadInt32LittleEndian` 15.8 ns per read on Mono against 0.86 ns for `Unsafe.As<byte, int>` after one record check, 0.68 against 0.55 ns on IL2CPP Master; keep it out of Mono hot loops (serialization-packets.md L3).
  - Findings: D04-F11 (E4, E1), A11-F01 (E4), V05-F02 (E5, E4) for the read cost (UNSAFE-18); rest: none (audit claim, unverified)
- L18 "`bool` occupies 1 B but often induces padding" — **missing condition**
  - Fix: Unverified: `bool` is 1 B in managed memory but 4 B (Win32 BOOL) when marshaled.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `bool` is 1 B in managed memory and a 4-byte BOOL under default marshalling on both backends, which is why `bool` is not blittable (D17-F02, C02-F15, E4).
- L19 "Auto layout (classes, and structs by default) may be reordered by the runtime" — **wrong**
  - Fix: In Unity 6.6 struct fields are never reordered: Roslyn emits structs as Sequential and neither backend reorders them. Auto-layout classes keep declaration order on IL2CPP; Mono puts reference fields first (GC-aware layout, always on), each group in declaration order without size sorting. Class layout therefore differs between backends: never rely on it for interop or unsafe offsets, and mark such classes Sequential (which also turns Mono's grouping off).
  - Findings: A16-F24 (E4, E1), Z016-F01 (E4, E1), V01-F05 (E4, E5: IL2CPP declaration order in the generated C++ and in a player)
- L20 "`LayoutKind.Explicit` + `FieldOffset` can build a union" — **missing condition**
  - Fix: Line and quote from origin/main at 3029854. Warn that an Explicit union must never overlap a reference field with a value field (the spec forbids it and the GC would misread it) and that no Unity backend rejects it: Unity's Mono compiles that check only under `ENABLE_NETCORE` (it checks only that references are pointer-aligned), so the type loads, and IL2CPP loads it too: in Windows x64 Mono and IL2CPP Master players a struct whose `object` field is overlapped by an `int` loads, the GC keeps objects referenced only through that field alive, and one `int` write leaves a forged reference that the GC scans and later reads would follow (Burst not tested). (Corrected: the earlier unverified fix said such a type fails with TypeLoadException, which does not hold for Unity's Mono.) Keep explicit-layout fields naturally aligned when the struct is shared between threads or used with `Interlocked`: IL2CPP accepts misaligned offsets, which lose the atomicity guarantee. Unverified (audit): in Burst and Unity.Mathematics, `math.asint`/`math.asfloat` do the float/int reinterpretation.
  - Findings: A19-F09 (E1, E4), V08-F01 (E5, E4) for IL2CPP; `math.asint` part: audit claim, unverified (LAYOUT-03)
- L— — **gap**
  - Fix: Unverified: `Marshal.SizeOf` returns the marshaled size, not the managed one (no warning in the file); Unity's own `UnsafeUtility.SizeOf<T>()` is not mentioned.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `Marshal.SizeOf` returns the marshalled size (4 for `bool`), `sizeof` is a constant on IL2CPP, and `UnsafeUtility.SizeOf<T>()` or `Unsafe.SizeOf<T>()` give the managed size (C02-F15, E3, UNSAFE-21 in merged/interop-unsafe.md).

## knowledge/networking/float-determinism.md

- L7 "which payload survives `a + b` depends on operand order" — **missing condition**
  - Fix: Line and quote from origin/main at 0886944 (the line came from the networking/latency-prediction.md L20 entry in PR #50). The payload also depends on what each backend's compiler did to the code: in Windows x64 players the same inline `p1 + p2` of two quiet NaNs (`7FC00001`, `7FC00002`) kept `p1`'s payload on Mono and `p2`'s on IL2CPP Master, IL2CPP Release and Burst (MSVC compiled `p1 + p2` and `p2 + p1` to the same instruction; Burst computed both operand orders in one vector and gave `p1 * p2` and `p2 * p1` one shared result), and only non-inlined adds kept the first operand on every backend. The line's other bits hold and can name more backends: a computed NaN (`0/0`, `inf - inf`, `0 * inf`, `math.sqrt(-1)`) was `FFC00000` on Mono, IL2CPP Master, IL2CPP Release and Burst x64, not only on Mono x64; `float.NaN` (and a `0f / 0f` folded by the C# compiler) is `FFC00000` on Mono and in Burst and `7FC00000` on IL2CPP, and Burst folds a local `z / z` to `7FC00000`. Say "which payload survives `a + b` depends on operand order and on each backend's compiler". ARM64 not run (stays from the Arm rules).
  - Findings: V13-F04 (E5, E4), Z386-F01 (E5, E4, E1) (NUMERICS-46)

## knowledge/networking/latency-prediction.md

- L20 "**[HARD RULE] True rollback, re-simulation and lag compensation need a deterministic simulation**" — **missing condition**
  - Closed: applied in PR #50 (3029854); origin/main at 0886944 L20 reads "Plain `float` math is not reproducible across backends or machines: keep matching state in fixed-point integers or in Burst with `FloatMode.Deterministic`, and canonicalize NaN and signed zeros before hashing raw float bits ([float determinism](float-determinism.md))", and the per-backend facts are in `networking/float-determinism.md` (L5 "Unity's Mono x64 added `float`s in double precision", L6 "on ARMv7 it sets no flush-to-zero", L7 "`float.NaN` is `FFC00000` on Mono and `7FC00000` on IL2CPP"), so this entry needs no further change; L7's NaN payload clause has its own entry under `networking/float-determinism.md`.
  - Fix: Add the float facts per backend. Plain float math on Mono and IL2CPP is not reproducible across backends or machines: on Unity's Mono x64 a float add ran in double precision (V07-F05, a `float` sum loop; other float operations not read; the cause, likely the `-O=-float32` option A07-F04 reads in Unity's binaries, is not isolated; see Conflict), IL2CPP maps `Mathf` functions to each platform's C library, and conversion and FMA rules differ (Gaps entry "Float conversion and FMA differ per backend"). For state that must match, use fixed-point integers (bit-identical on every backend; a Q16.16 multiply vectorizes in Burst) or Burst with `FloatMode.Deterministic` on every entry point that computes it (it turns loop vectorization off, and on ARMv7 it sets no flush-to-zero, so it is not reproducible there). Before hashing, comparing or serializing raw float bits, canonicalize NaN and signed zeros: `float.NaN` is `FFC00000` on Mono and `7FC00000` on IL2CPP, a computed NaN `FFC00000` on x64 and `7FC00000` on ARM64, which payload survives `a + b` depends on operand order, `Math.Pow(1, NaN)`, `Math.Pow(NaN, 0)` and `Math.Pow(-1, ±∞)` return NaN on IL2CPP but 1 on Mono, and `math.min`/`max`/`clamp`/`saturate` give different zero signs in managed code, Burst x86 and Burst ARM64. Only "the value is NaN" is portable.
  - Findings: A07-F04 (E4, E1), A02-F13 (E4), I01-F36 (E4, E2), B01-F09 (E1, E4), Z059-F05 (E4, E1), Z386-F01 (E5, E4, E1), Z680-F05 (E5, E4, E1), V07-F05 (E4) for the double-precision add on Mono (LOOPS-14)
  - Conflict (settled 2026-12-18, Mark, V07 fold questions): A16-F19 says Unity's Mono keeps float arithmetic in single precision; A07-F04 reads `-O=-float32` in the 6000.6.11f1 Unity.dll and UnityPlayer.dll strings (E4), and K10-F02's Mono timings (float slower than double, E3) fit A07-F04. The named check is done: V07-F05 (E4, Windows x64 Mono player JIT machine code) shows a one-accumulator `float` sum loop converting the accumulator to double (`cvtss2sd`), adding with `addsd` and converting back (`cvtsd2ss`) for every element, so A16-F19 does not hold for that code. Why (likely Mono's `float32` option being off) is not isolated, and other float operations were not read.
- L— — **gap**
  - Closed: applied in PR #47 (59c7426); origin/main at 24762d8 L21 reads "**[HARD RULE] Hashes compared across processes or machines** (state checksums, replay checks, message IDs) **use a defined, stable algorithm**", so this gap needs no further change.
  - Fix: Checked against origin/main at ea77fae: the Determinism section (L18-L21) does not say that hashes compared across processes or machines (state checksums, replay checks, message IDs) must use a defined, stable algorithm. `System.HashCode`, `HashCode.Combine` and `ValueTuple.GetHashCode` took a different value in every process (22 Windows x64 player processes, Unity 6000.1.3f1 to 6000.6.11f1, Mono and IL2CPP Master), and Burst compiles `HashCode` with seed 0, so a job and the main thread disagree. `string.GetHashCode` and `Hash128` gave identical values across those versions, backends and processes, but that stability is not documented; use XXH64 or `xxHash3.Hash64` over a canonical serialized form.
  - Findings: V03-F17 (E5), C10-F11 (E1, E4), B03-F24 (E1, E4) (ALGO-11)

## knowledge/packages/dots-performance.md

- L8 "[`com.unity.mathematics`](https://docs.unity3d.com/Packages/com.unity.mathematics@1.3/manual/index.html)" — **outdated for 6.6**
  - Fix: The link points at the 1.3 package docs. In 6.6 Unity.Mathematics is the built-in MathematicsModule (package 1.4.0 is empty, the `@latest` docs link resolves to 1.3, and mathematics@1.4 docs do not exist): link the 6.6 Manual page `scripting/programming-math/unity-mathematics` and the Scripting API `Unity.Mathematics` namespace.
  - Findings: A10-F05 (E4, E1), A10-F13 (E1) (COMPAT-17)

## knowledge/physics/physics-colliders-2d.md

- L10 "`Physics2D` has no `NonAlloc` methods" — **wrong**
  - Fix: In 6.6 the `Physics2D` `*NonAlloc` methods (`RaycastNonAlloc`, `LinecastNonAlloc`, `CircleCastNonAlloc` and others) exist but are `[Obsolete]` (warning, not error) and hidden from IntelliSense; one `RaycastNonAlloc` overload stays un-obsoleted for XR Interaction Toolkit. The recommended `ContactFilter2D` overloads with a reused array or `List<T>` are right; `PhysicsScene2D` also has `NativeArray` overloads that allocate native memory per call (dispose unless `Temp`).
  - Findings: B19-F19 (E4)

## knowledge/physics/physics.md

- L11 "prefer contact arrays (`Physics.ContactEvent`): contiguous contact data, faster than callbacks" — **missing condition**
  - Fix: `ContactEvent` is cheaper than `OnCollision*` callbacks only with `Physics.invokeCollisionCallbacks = false` (a global switch that stops every `OnCollision*` message); with the default the managed dispatcher still messages both sides of every reported pair, so mixing pays for both. Per pair above baseline (PhysX, Mono and IL2CPP release players, Windows x64): `ContactEvent` with callbacks off about 0.4-0.6 µs, callbacks with reuse 0.6-2 µs, without reuse 3-5 µs. The array is valid only during the callback; set scripts and `providesContacts` before bodies touch.
  - Findings: Z094-F15 (E5, E4)

## knowledge/platforms/android-runtime.md

- L— — **gap**
  - Fix: Unverified: the file has no note on reading or setting the worker count at run time (`JobsUtility.JobWorkerCount`) and none on how big.LITTLE cores affect job scheduling.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `JobsUtility.JobWorkerCount` changes at run time on Android when the OS reports a core change, setting it by hand stops that until `ResetJobWorkerCount()`, and big.LITTLE cores make the slowest batch decide a parallel job; the file should say so (G14-F04, E1).

## knowledge/platforms/console.md

- L27 "mode **Split** (Player > Other Settings > Graphics Jobs Mode; DX12 and Vulkan)" — **missing condition**
  - Fix: Unverified: PlayStation uses neither DX12 nor Vulkan, so the Split recommendation needs a platform condition: say which consoles and graphics APIs it applies to.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class D): hardware-limited: console player settings and graphics APIs need the console SDKs and devkits, which are not in the offline docs or PlaybackEngines; the Manual lists Graphics Jobs Mode only for Vulkan and DX12 on desktop and Android, so the Split recommendation needs a platform condition (Manual/configure-graphics-jobs-mode.html, Manual/PlayerSettings-linux.html).

## knowledge/platforms/mobile-build-size.md

- L13 "API Compatibility Level **.NET Standard**" — **missing condition**
  - Fix: The level alone does not shrink a build. For the same code, .NET Standard and .NET Framework gave the same player size on Win64 Mono (stripping Disabled) and a bit-identical `GameAssembly.dll` on Win64 IL2CPP (stripping Minimal). .NET Standard helps only by blocking references to Framework-only assemblies, which would then ship. Managed Stripping Level and removing unused packages decide size. Only one minimal Win64 project was built; iOS not measured.
  - Findings: A04-F11 (E5, E4, E1)
- L13 "script call optimization **Fast but no exceptions**" — **missing condition**
  - Fix: Unverified: state the risk: with Fast but no exceptions, any exception crashes the app.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class D): hardware-limited: what an exception does under Fast but no exceptions needs an iOS device build; the Manual says only "disable exception handling" and "limited compatibility", so the Fix should say that wording, not "any exception crashes the app" (Manual/class-PlayerSettingsiOS.html, ScriptReference/ScriptCallOptimizationLevel.html).
- L13 "avoid generic containers with value types" — **missing condition**
  - Fix: Unverified: this is a size trade-off only when the build is size-bound; stated unconditionally it conflicts with the boxing and zero-GC guidance. Mention IL2CPP Code Generation "Faster (smaller) builds" (full generic sharing) and state the rule conditionally, as `compiler-runtime/aot-prohibitions.md` does.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: full generic sharing (IL2CPP Code Generation OptimizeSize) makes value-type generic code smaller but a hand loop over `List<int>` 3-5x slower, so the rule is a size trade-off to state conditionally (A08-F10, J02-F14, E4, E5).

## knowledge/platforms/mobile.md

- L7 "**Spend about 65% of the frame time** and leave ~35% idle" — **missing condition**
  - Fix: Unverified: the 65% figure comes from an e-book and is stated without source or conditions (devices, workload); cite it and state the conditions.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): remove or soften (Mark 2026-12-18): the 65% figure has no source in the 6.6 docs and no finding; drop the number or state it as a rule of thumb to re-measure per device.
- L16 "Each enabled camera can cost **up to ~1 ms of CPU** on low-end mobile" — **missing condition**
  - Fix: Unverified: the ~1 ms per camera figure comes from an e-book and is stated without source or measurement conditions; cite it and state them.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): remove or soften (Mark 2026-12-18): the ~1 ms per camera figure has no source in the 6.6 docs and no finding; drop the number or state it as a rule of thumb to re-measure per device.
- L25 "The 2024 mobile e-book says it works only on Samsung devices; that may be outdated" — **outdated for 6.6**
  - Fix: Unverified: the Samsung-only statement is likely outdated (the file flags this itself); replace it with the Adaptive Performance providers available for 6.6 once checked.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: Adaptive Performance is a built-in 6.6 module with Android, Apple and Basic providers, so "Samsung only" is outdated (G14-F04, E1).
- L— — **gap**
  - Fix: The native tool list lacks simpleperf, which ships with Unity's bundled NDK r27c and, like Linux perf, gives free hardware counters on any CPU vendor; and Tracy (free, sampling and counters on Android, no maintained Unity integration). It should say that these name IL2CPP and Burst code, while Mono JIT frames stay unnamed on Android players (the perf map has no player switch, jitdump is compiled out). Unverified (audit): no CPU-side rules (big.LITTLE, ARM64, IL2CPP).
  - Findings: O13-F08 (E1, E4), O13-F07 (E1; integration cost E0), O13-F03 (E1, E4), O13-F11 (E1); CPU-side items: audit claim, unverified

## knowledge/platforms/pc.md

- L11 "Intel VTune (Intel CPUs only)" — **missing condition**
  - Fix: VTune is free; general operation and user-mode Hotspots also run on compatible non-Intel CPUs. Only hardware event-based sampling (Microarchitecture Exploration, Memory Access) needs a genuine Intel CPU. It names IL2CPP and Burst frames from PDBs. It names Mono JIT code only in Windows Development players started with the undocumented `-profiler-enable-vtune-markers` flag (which also forwards Unity markers), not in release Mono players.
  - Findings: O13-F05 (E1; Unity side E4 via O13-F01/F03/F04), O13-F11 (E1), Z177-F03 (E4, E1, E3; corrects O13-F05 for Development players)
- L— — **gap**
  - Fix: Missing: (1) Tracy (free, samples on Windows and Linux; Unity markers need a native plug-in) and Linux perf (free counters on any CPU vendor; IL2CPP and Burst only). (2) Symbol setup: IL2CPP `GameAssembly.pdb` from the BackUpThisFolder folder plus the Editor's engine PDBs; C# line mapping only with `--emit-source-mapping`; readable Burst names need Force Debug Information or a Development build. (3) Which tools name Mono JIT frames: on Windows only ETW-based tools (WPR/WPA, PerfView, Superluminal; `UNITY_DISABLE_ETW_PROFILING=1` removes the providers) and VTune with the Development-player flag; no tool on Linux players. Unverified (audit): no CPU ISA guidance (SSE/AVX2 baseline, Burst target selection, Apple silicon ARM64).
  - Findings: O13-F01 (E4, E1), O13-F02 (E4, E1), O13-F03 (E1, E4), O13-F04 (E4, E1), O13-F07 (E1; integration cost E0), O13-F08 (E1, E4), O13-F11 (E1), Z177-F01 (E4, E1), Z177-F02 (E1, E4), Z177-F03 (E4, E1, E3), Z177-F04 (E4, E1), Z177-F06 (E1; Unity side E4 via Z177-F01); ISA items: audit claim, unverified

## knowledge/platforms/web-memory-loading.md

- L6 "The Unity heap is one contiguous block that grows up to 16 GB" — **missing condition**
  - Fix: Unverified: the 16 GB limit, and the over-4 GB note on L8, need a Unity version condition; older Unity Web versions capped the heap lower.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: in 6.6 the heap grows up to the Maximum Memory Size (default 2048 MB, up to 16384 MB with known Firefox and Chrome bugs above 2048 MB), and WebAssembly64 is needed only above 4 GB; the older-version caps are not in the 6.6 docs, so state the limits for 6.6 only (L01-F09, L01-F10, E1, E4).
- L13 "Burst jobs and `NativeArray<T>` (Temp allocator) bypass the GC." — **wrong**
  - Fix: Unverified: native containers bypass the GC with every allocator, not only Temp; the "(Temp allocator)" qualifier wrongly suggests the others are collected.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: native containers hold unmanaged memory the GC never frees under any allocator, so the "(Temp allocator)" qualifier is wrong (L01-F01, L01-F10, E1).
- L24 "Burst jobs (Burst 1.8.26+, Native C/C++ Multithreading on) use workers" — **outdated for 6.6**
  - Fix: (Extra: not in HANDOFF or audit; noticed while reading the cited finding.) In 6.6 Burst is a built-in engine module (`com.unity.burst` 2.0.0 is only a type-forwarding shim), so a Burst package version is no condition; keep the Native C/C++ Multithreading condition.
  - Findings: A10-F02 (E4, E1), Z094-F12 (E1, E4)

## knowledge/platforms/web.md

- L17 "Less exception code and fewer runtime checks" — **missing condition**
  - Fix: "Fewer runtime checks" is no reason to leave the default: with the default Enable Exceptions "Explicitly Thrown Exceptions Only", 6000.6.11f1 Web builds already emit C# array access without bounds or null checks (`GetAtUnchecked`, no `NullCheck` in the generated C++). State only the exception-code size as the reason for None (not measured); what None removes beyond that was not checked, and the Full modes were not built.
  - Findings: Z792-F03 (E4)
- L18 "**On** if you can require Firefox ≥ 89, Chrome ≥ 91, Safari ≥ 16.4" — **wrong**
  - Fix: WebAssembly 2023 is on by default in new 6.6 projects; present it as the default, and turning it off as the choice for browsers older than Firefox 89, Chrome 91 or Safari 16.4. Besides smaller code it brings native Wasm exceptions and SIMD with auto-vectorization, but the SIMD reaches only code Emscripten compiles (IL2CPP output, engine, plug-ins built from source): Burst code on Web stays scalar (see the gap entry).
  - Findings: Z094-F12 (E1; E4 via the findings it names), Z792-F02 (E1; E4 for Burst via B06-F16)
- L19 "**Disk Size with LTO** for release builds (LTO builds are very slow)" — **missing condition**
  - Fix: Disk Size with LTO is a size choice, not the fastest CPU code; Code Optimization also offers Runtime Speed with LTO. The 6.6 Manual recommends Disk Size where mobile browsers limit Wasm size. When scripts are the bottleneck, measure Runtime Speed with LTO against Disk Size with LTO: Disk Size with LTO compiles at `-Oz`, which runs no loop vectorizer, so it also drops the SIMD128 auto-vectorization. Built 6000.6.11f1 Web players confirm it: with Disk Size with LTO only `float4` struct math keeps SIMD128 (SLP), and every IL2CPP loop that Runtime Speed with LTO vectorized (`int` sum, `int` min/max, a `Span<float>` saxpy) stays scalar, for about 3.2 MB (24%) less uncompressed wasm.
  - Findings: Z094-F12 (E1; E4 via the findings it names), Z792-F02 (E1), Z792-F03 (E4)
- L— — **gap**
  - Fix: Add the Web SIMD facts. Wasm SIMD128 is one fixed 128-bit width; Emscripten maps SSE up to SSE4.2 and NEON headers onto it, and only lane-wise 128-bit forms are native (variable shifts, gathers, float-to-int conversions and most 64-bit NEON forms are slow or scalar). The 6.6 Web toolchain compiles IL2CPP output and the engine with `-msimd128 -msse4.2` only when Target WebAssembly 2023 is on (default for new projects) or implied by wasm64 (Maximum Memory Size over 4 GB). Burst has no SIMD128 option, so Burst code on Web is scalar under every setting. Built 6000.6.11f1 Web players confirm it (`wasm-dis` counts): with WebAssembly 2023 on and Runtime Speed with LTO clang vectorizes IL2CPP reductions (`int` sum, `int` min/max), a `Span<float>` saxpy and `float4` math, but not array store loops (the array length is reloaded after every store under `-fno-strict-aliasing`, so iterate a `Span<T>`) or an early-exit byte search; with WebAssembly 2023 off no code gets SIMD128. Burst's Web output is a finished WASM32 object without SIMD128 that Emscripten's LTO cannot re-optimize, and it is linked only with WebAssembly 2023 on; with it off a Burst job runs as IL2CPP code. Managed C# threads are unavailable on Web: `System.Collections.Concurrent` synchronization is replaced by empty functions, `Interlocked` and `Volatile` have real effect only inside Burst jobs, `Monitor` and most wait handles do nothing, `Task.Run`, `TaskFactory.StartNew`, async file I/O, `HttpClient` and `WebClient` cause an unrecoverable browser hang, and `System.Timers.Timer` never fires; use `Awaitable`, `UnityWebRequest` and Burst jobs (multithreaded since 6.4 with Enable Native C/C++ Multithreading and the cross-origin isolation headers). Unverified (audit): the cost of i64 and pointer operations under Wasm64.
  - Findings: Z792-F03 (E4), Z792-F02 (E1; E4 for Burst via B06-F16), Z792-F01 (E1), B06-F16 (E4, E1); threads: A01-F27 (E1), A01-F40 (E1), A06-F24 (E1) (COMPAT-16); Wasm64 part: audit claim, unverified (file issue plus the audit Gaps list)

## knowledge/platforms/xr.md

- L— — **gap**
  - Fix: Unverified: the CPU-side guidance is limited to the frame budget.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the 6.6 XR Manual pages cover rendering and GPU only (untethered device and Meta Quest graphics optimization), so no XR-specific CPU guidance exists in the offline sources; keep the gap open and add CPU advice only from the general job and frame-budget rules (Manual/xr-untethered-device-optimization.html, Manual/xr-meta-quest-graphics-optimization.html, E1).

## knowledge/span-simd-concurrency/concurrency-async.md

- L5 "faster than lock, but cache-line ping-pong is still costly under contention" — **stale: already fixed**
  - Fix: The audit asks for a contention condition on "Interlocked faster than lock"; the line already states the contention cost. No change.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: no change; `Interlocked` instead of `lock` for single-word state holds on every Unity backend and the line already names the contention cost (D14-F01, Z798-F01, E4).
- L9 "lock (Monitor) is already good (it spins then escalates)" — **wrong**
  - Fix: Spin-then-inflate is CoreCLR. On Unity's Mono and IL2CPP a contended `lock` never spins: the waiter blocks (condition variable or semaphore), so even a lock held for nanoseconds costs a kernel block and wake-up. IL2CPP also attaches and detaches a monitor record on every uncontended `lock` (several atomics plus an internal lock). Measured on i7-5930K release players: at saturation a contended `lock` gave 3-6x less throughput than `SpinLock`; on IL2CPP all monitors share one process-wide free list, so splitting into 16 striped locks topped out at 3.4-4.4 M/s like one lock (Mono 20 M/s).
  - Findings: C11-F08 (E1, E4), F07-F02 (E1, E4), Z798-F01 (E2, E5), Z798-F02 (E5), Z798-F03 (E5; E4 mechanism; E0 causation) (CONC-07)
- L10 "use SpinLock only for extremely short critical sections and only when measurement proves it wins" — **missing condition**
  - Fix: Unity's `SpinLock` is the .NET Framework version: owner tracking is on by default, and its contended path can spin for millions of spin units before it yields. If used at all: construct it with `false`, keep it in a non-`readonly` field (a `readonly` field gives every call a defensive copy, so nothing is locked) and pass it by `ref`. "Only for extremely short sections" is backwards for throughput on Unity: `SpinLock` beat `lock` most at long holds (i7-5930K); its cost is CPU burned while waiting.
  - Findings: D14-F08 (E1, E4, E0), Z798-F02 (E5), N01-F19 (E1; E4 via the findings it names) (CONC-08)
- L11 "Read-heavy: ReaderWriterLockSlim often loses to lock — measure first" — **missing condition**
  - Fix: Line and quote from origin/main at 1fb7df3. Add why on Unity: its `ReaderWriterLockSlim` (referencesource) and `SpinWait.SpinOnce()` still fall back to `Thread.Sleep(1)` under contention, and a contended wait pays a thread-id read, an internal CAS lock, a thread-static list walk and kernel events. `SpinOnce` spins and yields for its first 20 calls (1.8-19 µs in total in Windows x64 Mono, IL2CPP Master and IL2CPP Release players) and then sleeps on every call for one system timer period: about 15.6 ms at the Windows default resolution (not measured), 1.1-2.0 ms measured while another process held the resolution at 1 ms (i7-5930K). It pays only for long read sections with real concurrent readers and rare writers; otherwise use `lock` or an immutable snapshot (L12).
  - Findings: E05-F10 (E2, E1), D14-F10 (E1, E4, E0), V12-F01 (E5, E4) (CONC-08)
- L12 "an immutable snapshot (replacing a volatile reference wholesale) is frequently the faster answer" — **missing condition**
  - Fix: Add memory-model rules for every backend: publish with `Volatile.Write` (or `volatile`, `Interlocked`, `lock`) and read once with `Volatile.Read` into a local. IL2CPP gives plain reference stores no release, so fence-free publication and double-checked locking on a plain field are not guaranteed on ARM64; a polling loop on a plain field is deleted by clang, becomes endless under MSVC and compiles to nothing in Burst, while the Editor (Mono) hides it. IL2CPP volatile accesses are full fences. Add the hardware-ordering rule: data published through a plain `int`/`bool` "ready" flag breaks on Mono ARM64 too (Mono's barrier comes only before reference stores), and on IL2CPP and Burst ARM64; publishing an object through a plain reference works on Mono ARM64 only by accident; a store-then-load handshake (set mine, read yours) can fail on x86 as on ARM unless `Thread.MemoryBarrier()` sits between the store and the load, and `Volatile` alone is not enough. Code tested only in the Editor or an x64 IL2CPP player proves nothing for an ARM64 IL2CPP player.
  - Findings: Z055-F01 (E1, E4), Z055-F02 (E4, E1), Z055-F03 (E4, E1, E0 for an observed failure), H03-F10 (E4, E2, E1), Z791-F01 (E2, E1, E4 via A19-F01, A19-F03, A08-F14, Z163-F07)
- L14 "The correct form of a parallel loop:" — **missing condition**
  - Fix: In Unity, `Parallel.For` runs part of the loop on the calling thread (called from the main thread it blocks the frame, and main-thread-only APIs or waits on the main thread fail or deadlock), allocates per call, competes with the job workers and hangs on the Web. Per-frame data-parallel work belongs in `IJobFor`/`IJobParallelFor` with Burst; keep `Parallel` for editor tools or offline work, with `MaxDegreeOfParallelism` and `localInit`/`localFinally`.
  - Findings: D14-F05 (E1, E4, E0 for timing)
- L22 "use ValueTask<T> for high-frequency interfaces that usually complete synchronously" — **missing condition**
  - Fix: Line and quote from origin/main at 1fb7df3. In Unity `async ValueTask<T>` saves only the synchronous-completion allocation (0 B against about 80 B for `async Task<T>` on Mono and 97 heap bytes on IL2CPP Master; in Windows x64 players 163 against 324 ns on Mono and 107 against 292 ns on IL2CPP Master, i7-5930K); once it suspends it allocates like `async Task<T>`, because Unity's builder has no pooling and a pooling builder needs C# 10's method-level attribute. Add the non-async wrapper: check `IsCompletedSuccessfully` and call an async local function only on the slow path (47 ns per call in the Mono player, 25 ns on IL2CPP Master; M02's 76, 207 and 27 ns came from a Mono host outside a player). `ValueTask.CompletedTask` and `ValueTask.FromResult` are missing in 6.6: use `default` and `new ValueTask<T>(value)`.
  - Findings: E10-F01 (E1, E2, E4), M02-F07 (E5, E2), M02-F08 (E5, E2), E04-F13 (E4, E1, E2), V12-F03 (E5) for the player figures (CONC-15)
- L24 "The limit: pooling with IValueTaskSource (see Kestrel); in Unity just use UniTask/Awaitable" — **missing condition**
  - Fix: Line and quote from origin/main at 1fb7df3. A hand-written pooled `IValueTaskSource` over Unity's `ManualResetValueTaskSourceCore<T>` (the .NET Core 3.0 code) posts a new `Tuple` per captured-context completion on the main thread; allocation-free needs completion on the main thread, consumed by an `async Awaitable` method with `ConfigureAwait(false)`. UniTask and `Awaitable` both suspend for 0 B but differ: a synchronous completion costs 13-21 ns with UniTask and several hundred ns with `Awaitable` (520-580 ns on Mono and 740-900 ns on IL2CPP Master in Windows x64 players, i7-5930K), and a dropped result costs 104 B of objects (`Awaitable`; 114 heap bytes on both backends in those players) or 240 B (`UniTask`).
  - Findings: E10-F03 (E1, E2, E4), J06-F09 (E4, E1), F07-F08 (E4, E1), V12-F04 (E5) for the `Awaitable` player figures (CONC-15, CONC-16)
- L26 "A Span inside an async method won't compile" — **missing condition**
  - Fix: Unverified: true up to C# 12, which includes Unity 6.6's C# 9; C# 13 relaxed it. State the version.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: a `Span<T>` cannot be kept across `await` because the ref-struct contract is compiler-enforced (A17-F03); Unity 6.6 pins C# 9 and its compiler stops at C# 12 (A17-F02), so a version note ("C# 13 relaxed it") is unreachable for 6.6 and the line is right as written (E4).
- L30 "parallelism for CPU-bound work equals the physical core count" — **missing condition**
  - Fix: Unverified: the rule ignores big.LITTLE cores, SMT, memory-bound work and Unity's own job worker count (likely logical cores minus 1, verify).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: job workers are one per logical processor minus one on 6.6 (Z094-F08, E4), core counts mislead on big.LITTLE (K03-F02), AMD's guidance is physical cores only on 8-core-and-up Ryzen (Z163-F05) and Android adapts the worker count (G14-F04), so "physical core count" needs those conditions.

## knowledge/span-simd-concurrency/INDEX.md

- L6 "portable Vector, hardware intrinsics" — **missing condition**
  - Fix: Neither route runs accelerated in Unity 6.6 managed code (`Vector<T>` is scalar on Mono and IL2CPP; .NET intrinsics are absent); name Burst as the Unity route in the entry.
  - Findings: D06-F01 (E4, E1), D06-F03 (E4)

## knowledge/span-simd-concurrency/simd-patterns.md

- L5 "`Array.IndexOf<byte>` and a `ulong` SWAR loop beat the plain loop on all three" — **missing condition**
  - Home (Mark, 2026-12-19, V16 fold questions): stays in `knowledge/span-simd-concurrency/simd-patterns.md` L5 (the byte-search paragraph; the file's L7 bitset item moves to the new `knowledge/compiler-runtime/bit-operations.md`). State both SWAR forms: the `fixed` `ulong*` loop first, the safe `MemoryMarshal.Cast<byte, ulong>` form as the fallback with its costs (2.4x the plain loop at 16 B on Mono, about 1.3x the pointer form at 256 B on Mono and IL2CPP Master, equal from 4 KB on IL2CPP).
  - Fix: Line and quote from origin/main at 91839b6 (the V07-F06 text of the simd.md L25 entry, applied in PR #50 and moved here in PR #57). The line's search figures are for 4,096 elements; the result depends on size. Searching a `byte[]` for a hit at index n-3 (Windows x64 players, i7-5930K, Mono / IL2CPP Master / IL2CPP Release): a SWAR loop over a `fixed` `ulong*` was the fastest form from 256 B to 64 KB on all three (2.5-3.8x the plain loop on Mono, 4.7-5.0x on IL2CPP) and still beat the plain loop at 16 B (1.2x on Mono, 1.5-1.6x on IL2CPP), but at 16 B `Array.IndexOf<byte>` was 1.2-2.1x slower than the plain loop on all three, and span `IndexOf(byte)` was the fastest form in IL2CPP Master only (1.5-1.7x faster than the SWAR loop), slower than the plain loop on Mono and 3.0x slower in Release (also at 256 B; the line's "3.5-5x slower in Release" is the 4,096-element figure: 3.5x for `byte`, 5x for `int`). Only the lowest flag of the SWAR zero-byte test is exact: locate the hit from it (`math.tzcnt(mask) >> 3` or a bytewise scan of the hit word, within 10% of each other either way). The `MemoryMarshal.Cast<byte, ulong>` form cost 2.4x the plain loop at 16 B on Mono and about 1.3x the pointer form at 256 B on Mono and IL2CPP Master. Sizes below 16 B and early hits not timed.
  - Findings: V16-F03 (E5) (Extends LOOPS-18, LOOPS-18); V07-F06 (E5, E4) for the 4,096-element figures

## knowledge/span-simd-concurrency/simd.md

- L3 "One instruction computes 4/8/16 values." — **missing condition**
  - Fix: The lane count depends on element width and target: in Unity 6.6 `float4`/`int4` are 128-bit (4 floats) on every target and Mathematics has no 8-wide type; 8 float lanes come only from auto-vectorized loops on the Burst AVX2 target or `v256` intrinsics, and no Unity route has 16 (no AVX-512 target, no `Vector512`). Unverified (audit): gather overhead does not always eat the gain (an AoS `float4` xyzw vectorizes horizontally).
  - Findings: C07-F01 (E1, E4), C07-F02 (E1, E4), G11-F06 (E1, E2, E4); gather part: audit claim, unverified (SIMD-03, SIMD-15)
- L10 "width follows the hardware (AVX2 = 8×float, NEON = 4×float)" — **wrong**
  - Moved (Mark, 2026-12-19): the verified part of this entry (`Vector<T>` not accelerated in Unity, the `System.Numerics.Vector4` exception with its measured gain on Mono and cost on IL2CPP, libraries that skip the `IsHardwareAccelerated` check, Route A for CoreCLR only) is now the L35 entry below (the Route C prose), not this Route A code comment.
  - Fix: Line and quote from origin/main at ef5b53c. Unverified (audit): the `Vector<T>(ReadOnlySpan<T>)` constructor's availability in .NET Standard 2.1.
  - Findings: none (audit claim, unverified); the moved part's findings are under L35
- L13 "var acc = Vector<float>.Zero;" — **missing condition**
  - Fix: A float sum needs several independent vector accumulators combined pairwise; one accumulator, or unrolling into one, keeps a single dependency chain, and Burst does not reassociate or unroll it (hand-written intrinsic loops included). On Mono and IL2CPP, where `Vector<T>` is not accelerated (L10), the same holds for scalar accumulators (line and quote from origin/main at 24762d8): neither backend vectorized or reassociated a float sum, and 2, 4 and 8 scalar accumulators ran a 4,096-element `float` sum 2.0x, 2.5x and 2.6x faster in IL2CPP Master and Release and 2.0x, 3.2x and 3.5x faster on Mono (Windows x64 players), whose JIT kept the single accumulator in a stack slot and added in double (about 15 cycles per element); the result's last bits changed with the accumulator count. Unverified (audit): reordering a float sum affects determinism.
  - Findings: D06-F09 (E4, E2), B06-F07 (E4), V07-F05 (E5, E4) for Mono and IL2CPP and the changed last bits (LOOPS-14); determinism part: audit claim, unverified
- L17 "float sum = Vector.Dot(acc, Vector<float>.One);" — **missing condition**
  - Fix: In Unity this is Burst work (`Vector<T>` is not accelerated on Mono or IL2CPP, L10): do the horizontal step once after the loop as a shuffle tree. `math.csum` is one; `math.cmin`/`math.cmax` on a `float4` are a serial chain of three dependent steps, so write min and max as a tree (`math.min(v.xy, v.zw)`, then the two lanes); for 256-bit data add the halves first (x86 horizontal adds work per 128-bit half); compute dot products with a multiply plus shuffles, not `dpps`.
  - Findings: D06-F11 (E4), I11-F05 (E1, E2, E4), E09-F07 (E2, E1; E4 via C07-F21, D06-F11) (SIMD-17)
- L21 ".NET 7+ gives finer control: the cross-platform Vector128/256/512<T> APIs" — **wrong**
  - Fix: `Vector512<T>` arrived in .NET 8, not .NET 7 (`Vector64/128/256` arrived in .NET 7); none of them exists in Unity 6.6.
  - Findings: C07-F01 (E1, E4), E06-F02 (E2) (SIMD-03)
- L25 "Check the BCL first: `Span.IndexOf` / `SequenceEqual` / `Fill`, and `TensorPrimitives`" — **missing backend split**
  - Closed: applied in PR #46 (ea77fae); origin/main at 24762d8 L25 reads "On CoreCLR, check the BCL first" and "Unity's class library runs the scalar paths (string and span equality 8 bytes per step, `IndexOf(char)` a 4-way unrolled loop, span `IndexOf(span)` a one-character filter) and has no `TensorPrimitives`" with the player figures, so this line needs no further change; the quote above is from 036dce4. The second L25 entry below (search per IL2CPP build, V07-F06) stays open.
  - Fix: Line and quote from origin/main at 036dce4. "BCL already vectorized" holds for CoreCLR. Unity's class library runs the scalar paths (string and span equality 8 bytes per step, `IndexOf(char)` a 4-way unrolled loop); `span.IndexOf(span)` is a one-character filter that a hand SWAR first-and-last filter beat 2.3x over bytes in both Mono and IL2CPP Windows x64 players (64 KB: 26.8 against 62.2 µs on Mono, 11.4 against 26.1 µs on IL2CPP) and 3.2x (Mono) and 5.2x (IL2CPP) over chars (Z131-F05: 2-8 times on Mono x64, another text); for a 4-char token `span.SequenceEqual` took 28.4 ns (Mono) and 2.0 ns (IL2CPP) against 1.6 and 1.3 ns for four char compares; for a 5-char set a pointer-walked `bool[128]` table scanned 7.5x (Mono) and 22.5x (IL2CPP) faster than a span `IndexOfAny(values)` slice loop on warm data (65,536 chars, about one in six a member); `TensorPrimitives` is absent in Unity. Time the hand loop against the class-library call per backend.
  - Findings: E01-F10 (E2, E1, E4 via A06-F19), Z131-F05 (E5, E2), E07-F24 (E2, E1), V02-F07 (E5), V02-F08 (E5), V02-F09 (E5) (STR-13, STR-14, STR-15)
- L25 "Time the hand loop against the class-library call per backend." — **missing condition**
  - Fix: Line and quote from origin/main at 24762d8 (the line carries the L25 fix above, applied in PR #46 at ea77fae). On IL2CPP the class library's span search also depends on the C++ configuration, so time per backend and per IL2CPP build. Searching 4,096 elements for a value near the end (Windows x64 players, ns per element Mono / IL2CPP Master / IL2CPP Release), `AsSpan().IndexOf` took 0.841 / 0.178 / 2.20 for `int` and 0.497 / 0.178 / 1.47 for `byte`, against 0.566 / 0.427 / 0.428 and 0.566 / 0.426 / 0.426 for a plain loop: 2.4x faster than the loop in Master (`/LTCG` inlines the helper's small generic calls), 3.5-5x slower in Release (out-of-line `Int32.Equals` and `IntPtr.op_Addition` calls, and `Vector<T>` helpers and class-init checks in the byte path), 1.5x slower for `int` on Mono; `Array.IndexOf<byte>` (0.304 / 0.194 / 0.194) and a `ulong` SWAR loop (0.183 / 0.089 / 0.089) beat the plain loop everywhere. The line's IL2CPP figures (V02) come from Master players; Release was not timed for them, and the same holds for workflows/perf-review-method.md L63. Short searches not timed; other IL2CPP targets not built.
  - Findings: V07-F06 (E5, E4) (LOOPS-18); V02-F07, V02-F08, V02-F09 (E5) for the build of the line's figures
- L29 "Not available under IL2CPP/Mono." — **missing condition**
  - Fix: True for .NET intrinsics only. Unity's Burst intrinsics (X86 up to AVX2 with FMA, F16C, BMI1/2, POPCNT; Arm Neon v8.0-v8.2) compile everywhere but accelerate only under Burst. In Burst, each intrinsic, and each helper method that uses one, needs its own `IsXXXSupported` guard (else BC1200); write the dispatch as a ladder ending in plain C#. Unverified (audit): .NET dispatch uses `Sse2.IsSupported`/`AdvSimd.IsSupported`, not `Vector128.IsHardwareAccelerated`.
  - Findings: B06-F01 (E4, E1), B06-F03 (E4, E1), B06-F04 (E4, E1), B06-F05 (E4, E1), Z131-F06 (E4, E2)
- L33 "Burst vectorizes automatically with per-platform SIMD (including NEON)" — **missing condition**
  - Fix: Not on the Web: the WASM32 target emits no SIMD (every `IsXXXSupported` false, loops not vectorized). `Loop.ExpectVectorized` turns vectorization into a compile check (BC1321) besides the Inspector (see burst.md L10 for its limits). Auto-vectorization also needs: (1) a unit-step `int` counter bounded by a count computed before the loop (`i += 2`, `i += 3` and `while (p < end)` pointer walks stay scalar; a short fixed inner loop inside a per-element loop blocks the outer loop until written out); (2) no aliasing doubt: may-alias pointer pairs add runtime overlap checks (mark written pointers `[NoAlias]`, copy struct-held pointers into locals); (3) early-exit searches vectorize only when LLVM sees the memory size and a constant maximum bound (`static readonly` arrays, `math.min(n, C)`-capped stack buffers), otherwise write multi-vector compares with `math.any` by hand; (4) float reductions stay one serial chain in the default float mode on x86 (an in-order reduction on ARM): use several `float4` accumulators or `FloatMode.Fast` where the order may change; integer reductions are split automatically only in loops Burst vectorizes (a `math.countbits` sum on X64_SSE4 stays one `popcnt` chain; four accumulators ran 2 times faster). `FloatMode.Deterministic` disables loop vectorization. (5) A loop that builds a bit mask from bytes (`m |= (ulong)(p[i] == c ? 1u : 0u) << i`) vectorizes into long widening and shift code (a 27-instruction loop run 16 times per 64 bytes on SSE4, about 100 instructions on AVX2, about 200 on ARMv8), never into `pmovmskb`: write byte masks with compare and movemask intrinsics. The Burst Inspector check also needs Burst safety checks off: with them On (the Editor default) `NativeArray` loops show scalar code with per-element checks (see burst.md L10).
  - Findings: B06-F16 (E4, E1), B06-F13 (E4, E1), H02-F07 (E1, E4), H03-F08 (E4, E1), H03-F09 (E4, E1), G02-F09 (E1, E4), B08-F03 (E4, E1), B08-F04 (E4), Z069-F03 (E1, E4), H02-F05 (E1, E4), refined by Z069-F02 (E1, E4), I01-F01 (E4, E2), M06-F01 (E5, E4, E2), D06-F09 (E4, E2), B06-F07 (E4), H02-F10 (E1, E4), I01-F08 (E4, E2), refined by Z326-F08 (E5, E4, E2), I01-F30 (E4, E2), B01-F09 (E1, E4), I08-F06 (E4), B08-F18 (E4), B14-F22 (E4) (SIMD-18, BURST-17)
- L33 "keep the inner loop branch-free or use `math.select`" — **missing condition**
  - Fix: The select-store form (load inputs unconditionally, write `o[i] = c ? a[i] : o[i]` or `math.select`) needs the whole range to be valid memory and no other thread writing those elements, because it rewrites every element. Conditional loads block vectorization on SSE4 and NEON (ARMV8A is the default Arm64 target; the 6.6 default x64 targets are X64_SSE2 and AVX2, and SSE2 was not probed) and conditional stores become a branch and a scalar store per lane there; on AVX2 they become masked stores, which are microcode (about 12 cycles each) on AMD Zen 1 to Zen 4. Where stores are rare the per-lane branch form can win; byte and short data get no masked store even on AVX2.
  - Findings: H02-F03 (E1, E4), H02-F04 (E1, E4), G11-F02 (E4, E1, E2), G07-F11 (E1, E4), Z793-F05 (E4)
- L35 "Hand-written `Vector<T>` in Unity managed code essentially never vectorizes." — **missing condition**
  - Fix: Line and quote from origin/main at ef5b53c (moved from the L10 entry, Mark 2026-12-19: the `Vector4` exception belongs in the Route C prose). In Unity 6.6 `Vector<T>` is a fixed 16-byte type and is not accelerated: on Mono `IsHardwareAccelerated` is false and only `System.Numerics.Vector4` lane-wise operations use SIMD (x86/x64 only); IL2CPP maps no `System.Numerics` operation to SIMD. Measured in Windows x64 players (i7-5930K): on Mono, loops made only of lane-wise `Vector4` operations (multiply-add, a `Min`/`Max` clamp, a per-lane square root) ran 5-49x faster than the same loops over `UnityEngine.Vector4`, `float4` or a plain struct, while `Dot` gained nothing; on IL2CPP, where MSVC keeps the `Vector4` C++ scalar (Master `/LTCG` and Release, x64 SSE2 baseline), the same loops ran as fast as or up to 1.8x slower than `UnityEngine.Vector4` in Master and 2.0-4.2x slower in Release; a per-field dot was the fastest dot on every backend. So do not port Unity math to `System.Numerics` for speed; keep `Vector4` only in code that runs on Mono x86-64 alone. Libraries that use `Vector<T>` without checking `IsHardwareAccelerated` ran 3-10 times slower than a scalar loop on both backends. Route A (L5) applies to CoreCLR only.
  - Findings: D06-F01 (E4, E1), D06-F03 (E4), Z771-F03 (E5, E4); A06-F19 (E4, E1), corrected by D06-F01 (Vector4 is accelerated on Mono x64); V14-F01 (E5, E4) for the measured `Vector4` gain on Mono and its cost on IL2CPP (SIMD-02)
- L— — **gap**
  - Fix: Add C++-compiler vectorization of IL2CPP code: MSVC (Windows IL2CPP, 14.52 Release `/Ox`) never auto-vectorizes a C# loop, because il2cpp emits loops as `goto` blocks, even with checks off or `fixed` pointers. NDK clang in Unity's Android Master (ThinLTO) leaves array `for`/`foreach` sums scalar but vectorizes the `Span<T>` loop (LTO Mode Full restores array loops); Release (`-Os`) vectorizes none. Burst intrinsic and hint content is also missing (B06; see L29, L33). Also missing: loop tails (the Route A example at L10-23 shows only a scalar tail). In order of preference: pad data to a multiple of the vector width; re-process an overlapping last vector for idempotent out-of-place work (search, contains, `dst = f(src)`); mask the overlapped lanes to the identity for reductions; a scalar remainder loop last. On X64_SSE4 and ARMV8A a 32-bit loop needs 8 elements before any vector code runs and has no vector epilogue, and below 16 iterations a loop vectorizes only if no scalar tail is needed (AVX2 folds the tail into one masked operation), so size small fixed arrays in multiples of 4 (SSE4, NEON) or 8 (AVX2). Test the small-input case first, check the length before unsigned `length - width` arithmetic, and take start references with `MemoryMarshal.GetReference` (safe for empty buffers). Masked loads and stores are native only on AVX2 (32/64-bit lanes); on SSE and Neon they are emulated.
  - Findings: Z118-F04 (E4, E5), Z341-F02 (E4, E1); tails: I11-F01 (E1, E4), H02-F02 (E1, E4), H02-F08 (E1, E4), D06-F10 (E4, E1), C07-F11 (E1, E4), C07-F12 (E1, E4), C07-F05 (E1, E4), I11-F02 (E1, E2, E4), C07-F10 (E1, E4 via A11)

## knowledge/span-simd-concurrency/span-family.md

- L14 "int id = int.Parse(line[..comma]);" — **missing condition**
  - Closed (except the unverified audit sentence): applied in PR #46 (ea77fae); origin/main at 24762d8 L14 reads "int id = int.Parse(line[..comma], NumberStyles.Integer, CultureInfo.InvariantCulture);" and L15 reads "// InvariantCulture for protocol text: correctness, not speed.", so this line needs no further change for the measured part; the quote above is from 036dce4. The audit sentence (`line[..comma]` throws when `IndexOf` returns -1) is not applied: unverified.
  - Fix: Line and quote from origin/main at 036dce4. Pass `CultureInfo.InvariantCulture` (or `NumberFormatInfo.InvariantInfo`) for protocol text; it also skips the current-culture lookup on Unity's integer fast path. That is a correctness choice, not a speed one: when formatting integers in Mono and IL2CPP Windows x64 players, `ToString()` and `TryFormat` took the same time with and without `InvariantCulture` (parsing was not compared). For UTF-8 input `Utf8Parser.TryParse` was 1.9x (Mono) and 1.3x (IL2CPP) faster than `int.TryParse(chars, NumberStyles.Integer, InvariantCulture)` per eight-digit field. Unverified (audit): `line[..comma]` throws when `IndexOf` returns -1; check first.
  - Findings: E02-F13 (E2, E1), V02-F01 (E5), V02-F02 (E5) (STR-06, STR-07)
- L18 "value.TryFormat(buf, out int written);" — **missing condition**
  - Closed: applied in PR #46 (ea77fae); origin/main at 24762d8 L20 reads "value.TryFormat(buf, out int written);                 // int, float, double → characters, 0 B (Unity's DateTime.TryFormat allocates)" and L21 gives the `int` timings, so this line needs no further change; the quote above is from 036dce4.
  - Fix: Line and quote from origin/main at 036dce4. "Zero allocation" holds for `int.TryFormat` into a `char` span in Mono and IL2CPP Windows x64 players (0 B; 1-10 digits 46 ns on Mono and 22 ns on IL2CPP, the same with or without `InvariantCulture`, against 172 / 95 ns and 39 / 44 B for `int.ToString()`), and was measured for `float.TryFormat(Span<char>, …, "G9", InvariantCulture)` (0 B, 0.57 µs, Mono x64; IL2CPP not run). J06-F35 states `double.TryFormat` into a `char` span is allocation-free (Z484 did not test `double`); Unity's `DateTime.TryFormat(Span<char>)` allocates a temporary string. Name the types the rule covers.
  - Findings: Z484-F08 (E4, E1, E2), J06-F35 (E4, E1), V02-F01 (E5) (STR-06)
- L21 "string s = string.Create(len, state, (span, st)" — **missing condition**
  - Fix: Pass data through `state` so the lambda captures nothing and stays a cached delegate (C# 9 `static` lambdas enforce that). `string.Create` allocates exactly once, but on Unity's Mono x64 it was not faster than `string.Join` or a cached `StringBuilder` (5 parts: 328 against 241 and 254 ns; 100 parts: 4,672 against 3,420 and 3,439 ns): use it for the single allocation, not for speed.
  - Findings: M02-F12 (E5, E2) (STR-02)
- L24 "Span<int> sl = CollectionsMarshal.AsSpan(list);" — **wrong**
  - Fix: `CollectionsMarshal` (`AsSpan`, `GetValueRefOrNullRef`, L24-L25) is missing in Unity 6.6. Mark both lines CoreCLR-only; L28's "requires a matching .NET version" should say unavailable in Unity 6.6, use an array instead of `List<T>`.
  - Findings: A11-F01 (E4)
- L— — **gap**
  - Fix: Add span cost per backend: on linked IL2CPP builds span indexing is timed equal to array indexing; on Unity's Mono a span index loop is about 1.5 times an array loop and slicing removes no check. Add the other ref struct limits in C# 9: no boxing or conversion to an interface, no use as a type argument, tuple element or array element, no fields outside another ref struct, no capture in lambdas, no locals across `await` or `yield` (move span work into a synchronous helper; the C# 13 relaxation is unavailable); to keep span data beyond a call, store the owner (array, `Memory<T>`, pointer plus length) and recreate the span. Unverified (audit): Unity interop (`NativeArray.AsSpan`/`AsReadOnlySpan`, `NativeSlice`).
  - Findings: Z040-F03 (E5, E4), F05-F04 (E1, E4), A17-F03 (E1, E4) (CSG-19); Unity interop part: audit claim, unverified

## knowledge/span-simd-concurrency/string-parsing.md

- L3 "Use `ReadOnlySpan<char>` / `Utf8Parser` end to end" — **missing condition**
  - Fix: Unity's `double.Parse`, `float.Parse` and `Utf8Parser.TryParse(double)` are not correctly rounded (up to 9,765 of 20k halfway cases wrong); `double.Parse` throws on overflow and parses "-0" as +0; `Utf8JsonReader.GetDouble` inherits the `Utf8Parser` errors. For exact float text, csFastFloat 4.1.6 (netstandard2.0, MIT) loads on Unity's Mono, was exact, allocates nothing and parsed 1.2-3.5 times faster (Mono x64).
  - Findings: Z131-F01 (E5, E2, E1), Z131-F07 (E5, E4, E2)
- L3 "on .NET 8+ you can use `ISpanParsable<T>`" — **wrong**
  - Fix: `ISpanParsable<T>` is .NET 7+ and does not exist in Unity 6.6.
  - Findings: none (HANDOFF line 263 states it under Z131 without a finding ID; the audit claim agrees)
- L4 "write directly into a buffer with `IBufferWriter<byte>` + `Utf8Formatter`" — **missing condition**
  - Fix: Unity's `Utf8Formatter.TryFormat` is allocation-free only for integers and `DateTime`; for `float` and `double` it allocates temporary strings, 52-72 B per call depending on the formatted length (Mono measured; IL2CPP uses the same class library, not measured). For floats, `float.TryFormat(Span<char>, …, "G9", InvariantCulture)` allocated 0 B; `double` was not tested there.
  - Findings: E02-F13 (E2, E1), corrected by J06-F35 (E4, E1) and Z484-F08 (E4, E1, E2)
- L4 "Interpolated strings have a handler optimization in .NET 6+" — **missing condition**
  - Fix: Unverified: interpolated string handlers need C# 10; Unity 6.6 compiles C# 9, so they are unavailable there.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: interpolated string handlers need C# 10 (CS8773 at C# 9, J06-F14) and Unity 6.6 pins C# 9 (A17-F02, N05-F07); they compile only with a self-declared handler and a language-version override, which Unity does not support (A14-F16, E4).
- L4 "hot paths should still prefer TryFormat into a pooled buffer" — **missing condition**
  - Fix: Line and quote from origin/main at 0886944. Add the float text rules. Default `ToString()` is G7 (float) or G15 (double) and loses precision; text that must parse back uses `"G9"` (or `"R"`) for float and `"G17"` for double, not `"R"`: double `"R"` text failed to parse back to the same value for 3-4 per million doubles in ±1000 with Unity's own parser and about 90 per million with an exact parser (as other runtimes, tools and servers use), while `"G17"`, float `"R"` and `"G9"` never failed (Windows x64 Mono, IL2CPP Master and IL2CPP Release players, byte-identical text on all three), always with `CultureInfo.InvariantCulture`. Unity formats every float and double through the C runtime: Windows players (Mono and IL2CPP) generate the digits with one `_ecvt_s` call per attempt through the `RuntimeImports._ecvt_s` icall (`"R"` formats 15 digits (float: 7), parses them back and retries with 17 (9)), other platforms with `snprintf("%.40e")` and a re-parse of its text (untimed); 0.4-1.2 µs per call on x64 Mono, which `TryFormat` does not remove: never format floats per frame. For shortest exact output at speed, a C# port of Cox's algorithm printed 4-30 times faster than `double.ToString("R")` on Mono.
  - Findings: F02-F06 (E4, E5, E2), Z083-F01 (E1, E5), E01-F16 (E2, E1; corrected by F10-F04 (E4): `_ecvt_s` on Windows, not `snprintf`), Z680-F03 (E5, E4, E1, E2), V13-F03 (E5, E4) for the round-trip failure rates and the IL2CPP players (NUMERICS-38)
  - Formatting path (2026-12-19): no longer blocked: merged NUMERICS-38's Rule now gives the platform condition (Windows players `_ecvt_s` through the `RuntimeImports._ecvt_s` icall, libil2cpp under `IL2CPP_TARGET_WINDOWS`; other platforms `snprintf`), from F02-F06 (E4) and F10-F04 (E4), instead of `snprintf("%.40e")` on every platform.
  - Conflict (settled 2026-12-19, V13-F03): same as the Gaps entry "Shortest round-trip float text" (double "R" round trip: F02-F06 versus Z083-F01): over the same inputs double "R" failed for 3-4 per million in ±1000 with Unity's parser and about 90 per million with an exact parser, and both cited examples reproduced, so each finding was right about its own example; `"G17"` is safe under both.
- L5 "the default culture-sensitive comparison is an order of magnitude slower" — **wrong**
  - Closed: applied in PR #46 (ea77fae); origin/main at 24762d8 L5 reads "`==` and `string.Equals` are already ordinal; `Compare`, `CompareTo`, `StartsWith(string)`, `EndsWith(string)`, `IndexOf(string)` and sorts without a comparer use the current culture, which runs Mono's managed `SimpleCollator` in Mono and IL2CPP players alike" with the measured ranges, so this line needs no further change; the quote above is from 036dce4.
  - Fix: Line and quote from origin/main at 036dce4. `string.Equals` and `==` are already ordinal; culture-sensitive defaults apply to `Compare`, `CompareTo`, `StartsWith(string)`, `EndsWith(string)`, `IndexOf(string)` and sorts without a comparer, and in Mono and IL2CPP players alike they run Mono's managed `SimpleCollator`. Replace "an order of magnitude" with the measured range: 23-char ASCII strings in Windows x64 players (Mono / IL2CPP), culture against ordinal: `Compare` 735 / 626 against 16 / 7.9 ns, `StartsWith` 347 / 284 against 35 / 3.9 ns, `EndsWith` 2,585 / 1,764 against 34 / 6.5 ns, `IndexOf(string)` 145 / 124 against 42 / 25 ns, `Array.Sort` of 1,000 words 5.5 / 4.75 against 0.23 / 0.11 ms: 3.4-76x on Mono, 5-270x on IL2CPP. Ordinal equality: on Mono `==` costs 49 / 93 / 253 / 370 ns for equal-length strings of 9 / 23 / 65 / 100 chars against 12 / 16 / 22 / 29 ns for `a.Length == b.Length && string.CompareOrdinal(a, b) == 0`; on IL2CPP `==` is already fast (2.5-15 ns) and that form slower up to 23 chars, so the `CompareOrdinal` advice is Mono-only. "`OrdinalIgnoreCase` beats lowercasing" holds: 64-key dictionary, upper-case queries: `ToLowerInvariant()` per lookup plus an ordinal dictionary 561 / 260 ns and 79 B per lookup against 465 / 254 ns and 0 B with the `OrdinalIgnoreCase` comparer, and a hand ASCII-folding comparer 114 / 92 ns.
  - Findings: M06-F07 (E5, E4), E01-F10 (E2, E1, E4 via A06-F19), F02-F03 (E4, E5), C12-F10 (E4, E2), F02-F02 (E4, E5), V02-F04 (E5, E4), V02-F05 (E5), V02-F06 (E5) (STR-09, STR-10, STR-11)
  - Conflict: settled by V02-F05 (see group list, Settled).
- L6 "consider an interning table or converting `string` to an `int` ID" — **missing condition**
  - Fix: Unverified: `string.Intern` never frees memory; use your own table when strings come and go.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: interned strings are never released on either backend, and `string.Intern` hits cost about the same as a `Dictionary<string,string>` table on Mono (100-150 against 88-119 ns) and 1.5 to 3 times more on IL2CPP (M05-F06, E5).
- L— — **gap**
  - Closed: applied in PR #47 (59c7426); origin/main at 24762d8 L7 reads "Searching for many substrings: Unity 6.6 has no `SearchValues`. Build an Aho-Corasick automaton once into flat arrays", without the prefilter (as the Fix says), so this gap needs no further change.
  - Fix: Checked against origin/main at ea77fae: no line covers searching for many substrings, and Unity 6.6 has no `SearchValues`. Over 4 KB of lowercase words, a flat-array Aho-Corasick automaton took 9-17 µs per scan for 4 to 100 needles and beat one `IndexOf` per needle from 4 needles on IL2CPP Master and from about 16 on Mono (Windows x64 players); a first-character prefilter plus `CompareOrdinal` was slower than one `IndexOf` per needle at 4 needles (2.3x on Mono, 1.5x on IL2CPP) because most positions of lowercase text pass it. Leave the prefilter out of the line (Mark 2026-12-18): whether it helps when the first characters are rare in the text is not measured, probe pending. From about 16 needles, never run one full search per needle.
  - Findings: V03-F13 (E5), E06-F11 (E2, E4, E0), E07-F25 (E2) (ALGO-28)

## knowledge/unity-api/antipatterns-b1-b9.md

- L7 "`GetComponent` / `Camera.main` (older versions) / `FindObjectOfType` inside Update" — **wrong**
  - Fix: "(older versions)" understates 6.6: `Camera.main` has no managed cache, and every read is one native `FindMainCamera` lookup. The lookup is cheap: about 20-50 ns per read in Mono and IL2CPP release players on Windows x64, below `GetComponent<Transform>()` (70-190 ns), and it does not grow with the number of MainCamera-tagged objects. Cache it on hot paths.
  - Findings: B19-F16 (E4, E1), Z094-F05 (E5)
- L7 "Cache the reference in Awake/Start; lookup APIs are only permitted during initialization" — **missing condition**
  - Fix: Unverified: the rule is absolute; limit it to hot paths (per-frame or per-event lookups).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: a `Camera.main` read costs about 20-50 ns against 70-190 ns for `GetComponent<Transform>()`, and caching saves 10-40 ns per read, so it matters only for reads per object or per loop iteration; limit the rule to hot paths (Z094-F05, B19-F16, E5, E4).
- L8 "for loops over a List/array; LINQ only off hot paths" — **missing condition**
  - Fix: Unverified: `foreach` over a concrete `List<T>` or array does not allocate; the allocation comes from interface-typed or non-generic collections. The fix should not push `for` loops for concrete lists and arrays.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `foreach` over a concrete `List<T>` or array binds the struct enumerator and does not allocate; the allocation is the boxed enumerator of an interface-typed collection (the row's own first half). On IL2CPP `foreach` over a `List<T>` costs an out-of-line `MoveNext` per element, so a `for` loop is a speed choice there, not an allocation fix (A16-F07, K04-F05, K07-F10, E4).
- L10 "Cache the delegate; use static lambdas; avoid subscribing/unsubscribing on hot paths" — **missing condition**
  - Fix: `static` lambdas only forbid capture: Unity 6.6's C# 9 compiler already caches a non-capturing lambda, so `static` saves nothing by itself. What allocates: a closure (display class at scope entry) and a method group converted to a delegate, on every conversion (C# 11 method-group caching is unavailable). Cache method-group delegates in a field.
  - Findings: A09-F07 (E1, E4), K04-F02 (E3, E4 via A09-F07, A14-F20, A15-F06)
- L11 "non-generic containers, concatenating an int into a string" — **wrong**
  - Fix: Unverified: with a modern Roslyn, `"a" + i` compiles to `i.ToString()` plus `string.Concat` (a string allocation, no box), while C# 9 `$"{i}"` lowers to `string.Format(object)` and boxes. Check the IL from 6.6's compiler before keeping int concatenation as a boxing example.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `"a" + i` calls `i.ToString()` and `string.Concat` (one string allocation, no box); `$"{i}"` lowers to `string.Format` with one box per value hole, so the boxing example is the interpolation or an `object` parameter, not `+` (A16-F16, A18-F04, K04-F10, E4).
- L13 "NonAlloc overloads / a pre-allocated buffer / batched RaycastCommand" — **missing condition**
  - Fix: The NonAlloc fix holds for 3D physics, where `*NonAlloc` is current in 6.6. For Physics2D the `*NonAlloc` methods are obsolete (warning) and hidden, except one `RaycastNonAlloc` overload; use the overloads that take `ContactFilter2D` plus an array or `List<T>`, or the `PhysicsScene2D` queries that return a `NativeArray`.
  - Findings: B19-F19 (E4), B19-F17 (E4); the audit's "no NonAlloc in Unity 6" is corrected by B19-F19
- L— — **gap**
  - Fix: Unverified: B3's "allocation-free APIs" are unnamed; name them, for example TextMeshPro `SetText` and `int.TryFormat(Span<char>)` (.NET Standard 2.1).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: TMP `SetText` (6.6 adds a `ReadOnlySpan<char>` overload, per the What's New page) and `int.TryFormat(Span<char>, ...)` are present in 6.6's netstandard 2.1 surface and avoid the string (A11-F01, A05-F13, Documentation/en/Manual/WhatsNewUnity66.html, E1, E4).

## knowledge/unity-api/antipatterns-b10-b17.md

- L6 "`Vector3.Distance` used only for comparison | A wasted square root" — **missing condition**
  - Fix: Unverified: the square root cost matters only in large inner loops; state that condition.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `sqrMagnitude` over `magnitude` was about 2x faster in a loop whose body is only the length (Mono 65 against 36 us for 10,000 vectors, about 3 ns per vector), and the saving shrinks inside a larger body, so it matters only in large inner loops (K10-F03, E3, 2022.3 numbers).
- L11 "Put `[Conditional("MACRO")]` on the log method (the whole call, argument evaluation included, is stripped" — **missing condition**
  - Fix: Unverified: `[Conditional]` works only on methods that return void; the symbol is evaluated in the calling assembly (its asmdef or assembly defines), not in the log method's assembly; and calls made through a delegate are not stripped.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds, in part: Roslyn rejects `[Conditional]` on a non-void method (ERR_ConditionalMustReturnVoid), the symbol is tested at the call site's compilation (A09-F19), but the delegate half is imprecise: creating a delegate to a conditional method is a compile error (ERR_DelegateOnConditional, "Cannot create delegate ... has a Conditional attribute"), not an unstripped call (Roslyn 4.10 resources in DotNetSdk/sdk/8.0.318/Roslyn/bincore/Microsoft.CodeAnalysis.CSharp.dll, A09-F19, E1, E4).
- L12 "cache a delegate at startup or use a source generator" — **missing backend split**
  - Fix: Unverified: under IL2CPP (AOT, no JIT) build the cached delegate with `Delegate.CreateDelegate`, not `Expression.Compile` (interpreter fallback) or Reflection.Emit. Reflected members need `link.xml` or `[Preserve]` to survive stripping. Source generators need Unity 2021.2 or later.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: IL2CPP interprets expression trees (no `LambdaCompiler`) and `Reflection.Emit` throws, so a cached delegate should come from `Delegate.CreateDelegate`; reflected members need `[Preserve]` or `link.xml` against stripping; the "2021.2" source generator floor is moot for 6.6, whose Manual states the analyzer and generator requirements (A06-F05, A06-F04, A05-F19, A01-F23, E1, E4).

## knowledge/unity-api/antipatterns-b18-b20.md

- L5 "exceptions from async void have no receiver" — **wrong**
  - Fix: Unverified (audit): an exception escaping an `async void` method is rethrown on Unity's `UnitySynchronizationContext` and logged; what is missing is a caller that can catch it. Also on L5, `Task.Delay` costs more than drift: in Unity `Task.Delay(1)` busy-spins a core, longer delays round up to the OS timer period (at the Windows default 2-16 ms delays took about 16 ms, 20 ms took 31 ms), and every timer firing re-sorts all live timers under one lock (24 ms per firing with 10,000 live timers). Use `Awaitable.WaitForSecondsAsync`/`NextFrameAsync` or a frame-driven schedule.
  - Findings: `async void` part: none (audit claim, unverified); `Task.Delay` part: Z084-F04 (E4, E2), E01-F07 (E2, E1, E4) (CONC-19)

## knowledge/unity-api/antipatterns-b23-b24.md

- L6 "the Mono heap only rises" — **missing backend split**
  - Fix: Name both backends: Mono and IL2CPP both use the Boehm collector (audit, unverified). "Only rises" is too strong: bdwgc unmaps whole free blocks unused for 6 collections where it is built with `USE_MUNMAP` (read in IL2CPP's bdwgc source). Say the heap rarely shrinks, and only by whole free blocks.
  - Findings: Z177-F10 (E1, E4); backend part: audit claim, unverified

## knowledge/unity-api/code-hygiene-logging-async.md

- L10 "create one `static readonly Regex` (with `RegexOptions.Compiled` where the runtime supports it)" — **wrong**
  - Closed: applied in PR #46 (ea77fae); origin/main at 24762d8 L10 reads "Unity 6.6 has no `[GeneratedRegex]`, `NonBacktracking` or span overloads, and by default `RegexOptions.Compiled` buys nothing on any backend", so this line needs no further change; the quote above is from 036dce4.
  - Fix: Line and quote from origin/main at 036dce4 (the code-hygiene.md L21 entry, moved with its line when the Regex section was split out of code-hygiene.md). Do not count on `RegexOptions.Compiled` in players: by default it buys nothing on any 6.6 backend. IL2CPP ignores it silently and runs the interpreter (no IL compiler in the AOT profile), even with `MONO_REGEX_COMPILED_ENABLE` set. Mono players and the Editor compile only when that environment variable is set: without it no compiled runner is created and matching takes the interpreter's time (Mono player 2,663 against 2,696 ns); with it construction cost 210 µs and 38 KB per instance (43.7 µs and 7.8 KB without) and matching was 1.5x faster (Windows x64 players). 6.6 has no `[GeneratedRegex]`, `NonBacktracking` or span overloads. Keep `static readonly Regex` off hot paths; the static helpers re-parse beyond a 15-entry cache.
  - Findings: E03-F16 (E4, E1, E2), V02-F11 (E5, E4), E05-F16 (E2, E1), C12-F11 (E4, E1; corrected by E03-F16 for Mono); the audit agrees on IL2CPP (STR-19)
  - Conflict: settled by V02-F11 (see group list, Settled).

## knowledge/unity-api/code-hygiene.md

- L5 "**Delete empty Unity callbacks** (`Update`, `LateUpdate`, `FixedUpdate`, ...)" — **missing condition**
  - Fix: Deletion is safe for per-frame messages and empty `Start`/`Awake`, but some messages change engine behaviour by existing: an empty `OnAnimatorMove` suppresses root motion (`Animator.applyRootMotion` has no effect while a script implements it), so deleting it changes behaviour. Check message semantics before bulk-applying Rider's `Unity.RedundantEventFunction` quick fix.
  - Findings: N02-F13 (E1), K04-F19 (E3; E1 via A09-F14 and N02-F13) (CSG-32)
- L6 "**No `AddComponent` at runtime**: Unity checks for duplicate and required components on every call" — **missing condition**
  - Fix: The rule is absolute but the cost is modest: `new GameObject` plus three `AddComponent` calls cost about 1.2x `Instantiate` of a template with the same components (2-4 µs more per object; Mono and IL2CPP release players, Windows x64; mobile not measured). Adding components at setup or occasionally is fine; per-frame spawning should come from a pool or template.
  - Findings: Z094-F13 (E5, E4)
- L10 "**Set parent and pose when instantiating**: `Instantiate(prefab, parent)`" — **missing condition**
  - Fix: The rule holds, but it saves only about 2-7 µs per instantiated object (roughly 10-30%) in Mono and IL2CPP release players on Windows x64, so it matters at hundreds of spawns per frame. Treat the gain as likely, not certain (one probe version showed the opposite). Pooling, which removes the instantiation, is the larger lever.
  - Findings: Z094-F13 (E5, E4)
- L11 "instead of setting `position` and `rotation` separately: one transform update instead of two" — **missing condition**
  - Fix: The rule holds; it saves tens of nanoseconds per write. The combined call costs one single write plus 3-17 ns; two separate writes cost one single write plus 13-45 ns on a leaf and 47-105 ns on a transform with 20 children (Mono and IL2CPP release players, Windows x64). It matters at hundreds of writes per frame. `SetLocalPositionAndRotation` behaves the same.
  - Findings: Z094-F13 (E5, E4)
- L12 "deep hierarchies also cost extra transform computation and GC" — **wrong**
  - Fix: Drop "and GC": hierarchy shape does not change GC cost. A collection pays for live managed wrappers (about 5-12 ns per GameObject-plus-Transform pair) and MonoBehaviours (12-20 ns each, one run 45 ns) per full collection, measured in Mono and IL2CPP release players on Windows x64. Deep hierarchies cost CPU: a write to a transform with 20 children costs about twice a leaf write, and transform jobs parallelize per root.
  - Findings: Z094-F14 (E5), Z094-F13 (E5, E4); the audit flags the same line as dubious
- L17 "**Release builds: set Stack Trace to None** for the log types you keep" — **missing backend split**
  - Fix: (Extra: not in HANDOFF or audit; noticed while reading the cited finding.) New 6.6 projects default every log type to ScriptOnly. Per `Debug.Log`, ScriptOnly adds about 50-110 µs on IL2CPP release players and nothing on Mono release players (no trace is written); Full adds about 20-30 µs on both. Full stack traces on IL2CPP also write the build machine's local source paths into player logs (HANDOFF line 272). Changes need a rebuild.
  - Findings: Z094-F07 (E5, E4, E1)
- L25 "Pass `destroyCancellationToken` (Unity 2022.2+; `Awaitable` needs 2023.1+ / Unity 6) to every await that belongs to a MonoBehaviour" — **missing condition**
  - Fix: A token adds 48 B per `Awaitable` frame await, and one token passed to many pending awaits makes each cancellation scan every pending wait (a capturing `RemoveAll` plus an exception per cancelled await), so cancelling them together is O(n²): milliseconds with a few hundred, seconds with tens of thousands. Pass the token only where cancellation must interrupt the wait; otherwise check `destroyCancellationToken.IsCancellationRequested` after the await (about 6 ns on Mono), and keep the awaits few (one loop per system rather than one per object).
  - Findings: Z484-F02 (E4, E1), J06-F24 (E5, E1), Z484-F01 (E4, E1) (CONC-16, CONC-19)

## knowledge/unity-api/serialization.md

- L— — **gap**
  - Closed: applied in PR #46 (ea77fae); origin/main at 24762d8 L4 reads "It costs more than inline fields: managed references are written by `rid` with a type triple (`class`, `ns`, `asm`)" with the `Instantiate` and `JsonUtility` costs, so this gap needs no further change.
  - Fix: Checked against origin/main at 036dce4: the `[SerializeReference]` bullet (L4, "**Polymorphic data**") still gives no cost. Add it: in Mono and IL2CPP Windows x64 players `Instantiate` plus `DestroyImmediate` of a component with 16 `[SerializeReference]` items cost 3.5-3.7x the same items inline (48,340 against 13,025 ns on Mono, 32,277 against 9,144 ns on IL2CPP; 871 / 1,185 B against 815 / 1,086 B), a `JsonUtility` round trip of one such item 3-4x inline (`ToJson` 4,926 against 1,320 ns on Mono, 4,188 against 1,091 ns on IL2CPP), and every `FromJsonOverwrite` re-creates the `[SerializeReference]` objects (16 items: 50,803 against 8,668 ns and 573 against 0 B on Mono, 39,071 against 8,745 ns and 765 against 0 B on IL2CPP). Managed references are written by `rid` with a type triple (`class`, `ns`, `asm`) in a `references` block and re-created on read; `JsonUtility` restores subclasses and null in players and the Editor. Value-type item data, a quarter of the items a second subclass; asset load cost was not measured.
  - Findings: V02-F12 (E5) (STR-25, STR-26); originally an audit claim
  - Verify result (2026-12-18, class C): probe to build: managed player: time and GC-delta `Instantiate` and a `JsonUtility` round trip of a class with a polymorphic `[SerializeReference]` field against the same data as inline fields, on Mono and IL2CPP; changes serialization.md (the gap note on its cost); the offline Manual has no cost statement for it, and merged/strings-serialization.md already queues the Editor-only JsonUtility round trip (E1).
  - Verify result (2026-12-18, class C probed): holds: `[SerializeReference]` costs 3.5-3.7x inline in `Instantiate` and 3-4x in a `JsonUtility` round trip, and `FromJsonOverwrite` re-creates its objects on every call, in Mono and IL2CPP Windows x64 players; the format and type restore also hold in the Editor (V02-F12, E5).

## knowledge/unity-api/time-delta-handling.md

- L— — **gap**
  - Fix: Missing the float precision limit (the file covers caps and smoothing only): a float holds integers exactly only up to 2^24 (16,777,216) and its spacing grows with magnitude, so frame counters, ticks and long-running time belong in `int`, `long` or `double` (`Time.timeAsDouble`), not `float`. `Mathf.Epsilon` is the smallest denormal, not machine epsilon: never use it as a comparison tolerance; `Mathf.Approximately`'s relative tolerance fails near zero, so pick a tolerance for the value's scale.
  - Findings: I01-F33 (E1, E2)

## knowledge/unity-api/update-architecture.md

- L3 "call overhead alone eats several milliseconds (regardless of the function body)" — **missing condition**
  - Fix: State the measured cost and its conditions: an `Update` callback costs about 95-200 ns per behaviour per frame in Mono and IL2CPP release players on Windows x64 (about 0.1-0.2 ms per 1,000 behaviours), 20-80 times a manager loop's 2-7 ns per object. Several milliseconds takes roughly 15,000-30,000 behaviours on that desktop; mobile was not measured.
  - Findings: Z094-F04 (E5, E3); the audit flags the same line as unconditional
- L— — **gap**
  - Fix: Checked against origin/main at c96bc9a: the file names no GameObject or Transform batch API. Mark 2026-12-18: this file is the home, not jobs-burst-dots/batch-job-apis.md (these are not job APIs). Add the 6.6 `Transform` span methods (`TransformPoints`, `InverseTransformPoints`, `TransformDirections`, `InverseTransformDirections`, `TransformVectors`, `InverseTransformVectors`, each with input and output spans or one span converted in place): in Windows x64 Mono and IL2CPP Master players `TransformPoints` was 3.9-5.3x faster than per-point `TransformPoint` at 10 points and 8.6-46x from 100 points (more for a transform 8 levels deep), and 1.1-6.5x faster than a loop over a cached `localToWorldMatrix`, with no size threshold and no allocation. Do not present `GameObject.SetGameObjectsActive` (`ReadOnlySpan<EntityId>` or `NativeArray<EntityId>`) as a speed-up: it was 2-6% faster than a `SetActive` loop on Mono and not faster on IL2CPP Master at 10 to 10,000 objects (280-300 ns per toggle on Mono, about 650 ns on IL2CPP for empty objects), because the per-object native activation dominates; `InstantiateGameObjects` was not timed.
  - Findings: V09-F02 (E5); B19-F09 (E4), B19-F13 (E4) for the 6.6 overloads (DOD-03)

## knowledge/workflows/allocation-inventory.md

- L5 "closures and method-group delegates, coroutines and Tasks, hot-path JSON" — **missing condition**
  - Fix: Unverified: tie method-group delegate allocation to the C# version. Unity 6.6 compiles C# 9, where each method-group conversion to a delegate allocates. C# 11's method-group caching is not available there. The same applies to the mention at L15.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: under Unity 6.6's C# 9 compiler a method group converts to a new delegate on every evaluation, C# 11's static method-group caching is unavailable (A09-F07, A14-F20, E4).
- L34 "a deliberate GC.Collect on the loading screen" — **missing condition**
  - Fix: Unverified: state the conditions. Unity's Boehm GC is non-compacting. With incremental GC on, a collection runs in slices. On Web the GC runs only at the end of a frame.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: on Web the garbage collector runs only at the end of each program frame and only when no managed code executes (Documentation/en/Manual/webgl-memory.html, E1); Boehm is non-compacting (C11-F01) and incremental mode splits the work over frames (A02-F15, L01-F02, E1).

## knowledge/workflows/device-acceptance.md

- L— — **gap**
  - Fix: Unverified: L10 names only PerfDog/WeTest and Bugly/CrashSight. Add alternatives: Android vitals, Firebase Crashlytics, Backtrace, Unity Diagnostics and Xcode Organizer. L10 also cites "the BigJank definition", but no knowledge file defines BigJank. Define it or link the definition.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds in part: "BigJank" is used in device-acceptance.md L10, startup-scene-transitions.md L14 and antipatterns-b10-b17.md L10 and no knowledge file defines it (knowledge tree searched at 3a16532, E1); the added alternatives (Android vitals, Crashlytics, Backtrace, Unity Diagnostics, Xcode Organizer) are not in any finding, so keep them worded as a recommended default (Mark 2026-12-18).

## knowledge/workflows/finding-validation.md

- L13 "TMP's `text` setter already early-outs on an equal value" — **missing condition**
  - Fix: Unverified: this early-out depends on the TextMeshPro version (TMP vs uGUI 2.0). State the version, or check the installed package source before treating a dirty check as redundant.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the `TMP_Text.text` setter in uGUI 2.6.0 (the TextMeshPro runtime in 6000.6.11f1) returns early when the backing string is clean and the new value equals the old one (Runtime/TMP/TMP_Text.cs L117-L131, E1); the setter is virtual and the file has no override, but other TMP versions are unchecked, so state "uGUI 2.6.0".
- L14 "`SetActive` with the same value already early-outs." — **missing condition**
  - Fix: Engine methods backed by native code make an internal call on every access, with nothing cached on the managed side. So a same-value `SetActive` still pays a managed-to-native call before its early-out. Say so, so that a managed state check is not dismissed as redundant.
  - Findings: B19-F02 (E4); that SetActive is such a native-backed call is an audit claim (unverified)

## knowledge/workflows/perf-reporting.md

- L— — **gap**
  - Fix: Unverified: the verification at L11 compares only frame time, GC Alloc, DrawCalls and PerfDog metrics. Add CPU-level evidence: profiler markers per function, timing in an IL2CPP release player, and variance and warm-up. Also require measuring on the shipping backend (IL2CPP), not only Editor Mono.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: before-and-after timing belongs in a non-development player of the shipping backend (O01-F05, MEAS-01); BenchmarkDotNet cannot measure IL2CPP, Burst or players (O10-F05) and an Editor Mono result is not IL2CPP evidence (M01-F11); the CPU-level evidence list is a design default, keep worded as a recommended default (Mark 2026-12-18).

## knowledge/workflows/perf-review-method.md

- L46 "should be introduced proactively where they fit, with the selection rationale stated" — **missing condition**
  - Fix: Unverified: the library list (UniTask, ZString, ZLinq, MemoryPack, LitMotion) has no versions and no AOT/IL2CPP compatibility condition in this file. Add those conditions, or link the library selection table.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: each library has its own conditions: ZString package shape and TMP route (J02-F01, J02-F06), ZLinq on IL2CPP (J02-F12), ZLogger and source-generated logging need C# 10 or 11 (J06-F14, J06-F28), MemoryPack nested serialize on IL2CPP (J05-F06); no finding covers LitMotion, so link the library table or name the conditions per library (E4).
- L63 "without unsafe, Span and stackalloc are off the table entirely" — **wrong**
  - Closed: applied in PR #40 (d48c64c); origin/main at ea77fae L63 reads "pointers, `fixed`, pointer-typed `stackalloc` and function pointers are off the table, while `Span<T>`, `ReadOnlySpan<T>` and `stackalloc` assigned to a span are safe code that needs no unsafe", so this part needs no further change; the quote above is from 3a16532.
  - Fix: `Span<T>`, `ReadOnlySpan<T>` and `stackalloc` assigned to a span are safe code since C# 7.2. They compile without `/unsafe` at Unity's C# 9. Only pointers, `fixed`, pointer-typed `stackalloc` and function pointers need Allow 'unsafe' Code (Player settings, or `allowUnsafeCode` per asmdef).
  - Findings: A05-F17 (E1, E4); also an audit claim
- L63 "hand-rolled loops replacing the BCL can be a regression under an interpreter" — **missing backend split**
  - Closed: applied in PR #46 (ea77fae); origin/main at ea77fae L63 reads "hand-rolled loops replacing the BCL can be a regression under an interpreter, and on Mono and IL2CPP the outcome depends on the routine, the data and the backend" with the player figures for the SWAR search, the `bool[128]` table and the two-`ulong` bitmap, the `UTF8Encoding` validator and "measure per routine and backend" (the Mono x64 standalone 4x figure is left out; the player figures stand for it), so this part needs no further change; the quote above is from 036dce4.
  - Fix: Line and quote from origin/main at 036dce4. Add the Mono and IL2CPP cases; the interpreter is not the only one that matters. In Unity 6.6 Mono and IL2CPP Windows x64 players a hand SWAR loop beat span `IndexOf(span)` over bytes 2.3x on 64 KB (Mono 26.8 against 62.2 µs, IL2CPP 11.4 against 26.1 µs; Z131-F05 measured 2-8x on Mono x64 on another text), but all methods tie on short haystacks or early hits. A pointer-walked `bool[128]` table beat `string.IndexOfAny(char[])` about 4x on Mono x64 (Z131-F09) and 7x (Mono) and 9x (IL2CPP) in players, and a two-`ulong` bitmap 1.3x and 2.6x on warm data, while on cold memory the bitmap won (1.07x Mono, 1.5x IL2CPP). The strict `UTF8Encoding` was still the fastest validator for non-ASCII text (Mono x64). Measure per routine and backend.
  - Findings: Z131-F05 (E5, E2), Z131-F09 (E5, E4, E1), Z131-F02 (E5, E1), V02-F07 (E5), V02-F08 (E5); also an audit claim (STR-13, STR-14)
  - Conflict: settled by V02-F07 (see group list, Settled).
- L— — **gap**
  - Fix: Unverified: the execution premises at L63 list backend, unsafe, C# version and graphics API. They omit CPU architecture (ARM64, x64, Wasm), Burst availability and version, IL2CPP Code Generation mode, managed stripping level, incremental GC and API compatibility level. The audit also flags this from perf-review.md, which delegates its premises to this file.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: the omitted premises change results: Burst targets (X64_SSE2 and AVX2 in a Windows player, Z793-F05), ARM64 reordering and core differences (Z791-F01, Z790-F01), incremental GC default (A02-F15), IL2CPP code-generation and size modes (H01-F15) and Master versus Release (Z341-F02); the premise list is a design default, keep worded as a recommended default (Mark 2026-12-18).

## knowledge/workflows/zero-gc-plan.md

- L18 "strings, LINQ, closures, Instantiate, and missing NonAlloc overloads" — **missing condition**
  - Fix: Limit "missing NonAlloc overloads" to 3D physics, where the NonAlloc variants are current in 6.6. Physics2D's NonAlloc methods exist but are obsolete (a warning) and hidden. Use the `ContactFilter2D` overloads that fill an array or `List<T>`, or the `PhysicsScene2D` overloads that return a `NativeArray`. That array is native memory and must be disposed unless it uses Temp.
  - Findings: B19-F17 (E4), B19-F19 (E4); also an audit claim
  - Conflict: the audit says Physics2D has no NonAlloc methods in Unity 6. B19-F19 says they exist but are obsolete and hidden. B19-F19's reading of the 6.6 source and player IL already settles it.

## knowledge/workflows/zero-gc-reporting.md

- L6 "the delta in GC.CollectionCount over an N-minute soak" — **missing condition**
  - Fix: Qualify the delta for incremental GC (collections run in slices) and, unverified, for Web (collections only at frame end). Incremental part measured: `GC.CollectionCount` counted every incremental cycle in Mono and IL2CPP Windows x64 players, and with Incremental GC on the same allocation ran 1.8-1.95x as many collections as with it off, so compare deltas only within one GC mode. On Unity's Boehm Mono (x64, both GC modes), `GC.CollectionCount` counts incremental cycles, but the `MONO_LOG_MASK=gc` log skips them. So use the count, not the log.
  - Findings: Z118-F10 (E4, E2), V01-F01 (E5), V01-F02 (E5); the Web qualification is an audit claim (unverified)

## knowledge/zero-gc/allocation-free-events.md

- L3 "multicast allocates a new delegate array on every `+=` / `-=`" — **wrong**
  - Fix: Unverified: the first subscription stores the delegate without `Combine`, and removing down to zero or one target builds no new list; other `+=`/`-=` allocate.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class C): probe to build: managed player: read `GC.GetAllocatedBytesForCurrentThread` around the first `+=`, a second `+=`, a `-=` down to one target and a `-=` down to zero; changes allocation-free-events.md L3 (which `+=`/`-=` forms allocate).
- L9 "// struct events pass by `in` for zero copying." — **missing condition**
  - Fix: Unverified: `in` gains nothing for small structs; state the size condition.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class C): probe to build: Burst job: time a job passing a struct of 8, 16, 32 and 64 bytes by value and by `in`, read the Burst IL for the copy; changes allocation-free-events.md L9 (the size condition for `in`); the only finding (K12) is the 2020 Burst blog, no 6.6 check.
- L14 "public static class Channel<T> where T : struct {" — **missing condition**
  - Fix: Unverified: the static listener list survives Play sessions when domain reload is off; it needs a reset (link csharp-rules/static-reset-no-domain-reload.md).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: with Enter Play Mode domain reload disabled, statics keep their values across Play sessions, so a static listener list needs a reset (Documentation/en/Manual/configurable-enter-play-mode.html, domain-reloading.html).
- L— — **gap**
  - Fix: Unverified: Pattern C needs a generic struct queue to store a deferred `(TState, TArg)` call without boxing; add UnityEvent costs and a thread-safety note.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class C): probe to build: managed player: allocation and per-invoke cost of `UnityEvent<T>.Invoke` against a cached delegate and a generic struct queue; changes allocation-free-events.md gap (UnityEvent cost note, thread-safety note).

## knowledge/zero-gc/analyzer-severity.md

- L7 "shipped with the VS / VSCode Unity plugin ... Enable it project-wide." — **missing condition**
  - Fix: Unity's own compile never runs Microsoft.Unity.Analyzers: the IDE packages add it only to the generated `.csproj`. To get its rules in builds and the Console, copy the DLL (1.28.0 references Roslyn 3.11 and loads under Unity's 4.10) into the project with the `RoslynAnalyzer` label and no platforms, and raise the wanted UNT IDs in the assembly's `.globalconfig` or ruleset: at default severity almost every rule is Info and never reaches the Console. Its suppressors (CA1822 and IDE false positives on Unity messages and serialized fields) then also act in Unity's compile.
  - Findings: N04-F03 (E4), N04-F12 (E4, E1) (COMPAT-21)
- L8 "**Heap allocation analyzers** (Heap Allocation Analyzer / ClrHeapAllocationAnalyzer family)" — **outdated for 6.6**
  - Fix: RoslynClrHeapAllocationAnalyzer is archived (last release 3.0.0, 2020); it still loads in 6.6 and reports in every method. Its maintained form, Microsoft.CodeAnalysis.PerformanceSensitiveAnalyzers, keeps the HAA IDs, loads in 6.6 up to 3.11.0-beta1.26226.5 (3.12 and 5.0 drop out silently, CS8032), reports only inside members marked with a hand-declared `Roslyn.Utilities.PerformanceSensitiveAttribute`, and ignores the attribute's `Allow*` flags. Attaching both duplicates every diagnostic.
  - Findings: Z126-F01 (E4), Z126-F03 (E4, E1), Z126-F05 (E4); audit claim agrees
- L8 "This is the single most important tool for making allocation *visible*." — **missing condition**
  - Fix: Unverified: unconditional ranking; state it as the authoring-time check among the three guardrails.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class E): needs Mark: no source ranks the analyzer above the other two guardrails; whether the sentence states it as the authoring-time check is a wording choice.
- L9 "**Tiering strategy (EditorConfig per directory)**" — **wrong**
  - Fix: Unity 6.6 passes no `.editorconfig` to its compiles, so per-directory EditorConfig tiers and the L11-17 example reach only IDEs. Use one `<asmdef>.globalconfig` with `is_global = true` beside each asmdef (the most specific file replaces `Default.globalconfig`, nothing merges): tiers are per assembly. `error` blocks the build only if the analyzer is attached to that assembly's compile (an analyzer in a plain `Assets` subfolder attaches to every assembly). Info-severity rules never reach the Console (no `/errorlog`): raise them to warning.
  - Findings: Z126-F06 (E4), Z126-F04 (E4), D01-F03 (E4, E1; its open `.editorconfig` question settled by Z126-F06); audit claim agrees

## knowledge/zero-gc/ci-allocation-assertions.md

- L11 "long before = GC.GetAllocatedBytesForCurrentThread();" — **wrong**
  - Fix: `GC.GetAllocatedBytesForCurrentThread()` returns 0 on Unity's Mono and IL2CPP, so this template passes for every input and never fails (same at L13). Use the Test Framework's `Is.Not.AllocatingGCMemory()` or a `ProfilerRecorder` on `GC.Alloc` read as a sample count (calls, not bytes). Both read 0 and pass when the recorder is invalid (release players) and miss worker-thread allocations, so keep the canary.
  - Findings: A12-F04 (E4, E1), O02-F08 (E4, E1, E0), O01-F10 (E5, E1); audit claim agrees
- L27 "// Sample GC() from com.unity.test-framework.performance and assert the GC.Alloc SampleGroup == 0" — **wrong**
  - Fix: `Measure.Scope` has no allocation option; the package's only allocation measurement is `Measure.Method(...).GC()`, which counts `GC.Alloc` calls on the current thread. `Measure.Scope` itself boxes into a static list and its string overload allocates a `SampleGroup`, so an allocation check around it sees the harness. Unverified (audit): the sample is a placeholder, not runnable.
  - Findings: O02-F04 (E4), O02-F08 (E4, E1, E0); last sentence audit claim, unverified
- L30 "// Or the plain version: record GC.CollectionCount(0), run 600 frames, assert it didn't increase" — **missing condition**
  - Fix: Unverified: allocations need not trigger a collection within 600 frames (heap headroom), so this can pass while the path allocates; use it only as a soak check beside a real allocation assertion.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: 14 million 48-byte allocations caused 1,794 collections on a small heap but 17 after a 256 MB pointer-free ballast, so a collection count can stay flat while a path allocates; use the count only as a soak check (M01 Probe M).
- L34 "**Count after warm-up** — the one-time allocation from lazy initialization on the first frame is allowed" — **missing condition**
  - Fix: On Mono, Unity's `ArrayPool<T>.Shared` empties its thread-local slots after every collection, so code that rents and returns per frame re-allocates after each GC (IL2CPP players re-allocated a 64 KB `byte[]` after some collections too, but kept 1024-element and 64K-`char` arrays, V02-F18); a warmed-up test with no collection inside the measured window passes while gameplay allocates. Force a collection after warm-up and inside the window, or keep such buffers resident (or pass an `ArrayPool<T>.Create()` pool).
  - Findings: D08-F10 (E4), J09-F06 (E5, E1), J09-F15 (E5), V01-F14 (E5) (ALLOC-42)
- L37 "Assertion tests must run against an **IL2CPP CI target** at least daily" — **missing condition**
  - Fix: Line and quote from origin/main at ab010d1. The IL2CPP target must be a Development player (Test Runner players are Development by default): `GC.Alloc` recorders and `GC Allocated In Frame` are invalid in release players and read 0, so checks pass there. Now run: in non-development Mono and IL2CPP Master Windows x64 test players (Test Runner modifier route) `Is.Not.AllocatingGCMemory()` passed an allocating canary in 3 of 3 runs each, while the same test failed in a Development Mono control. Unverified (audit): EditMode runs the Editor's Mono JIT (code optimization mode, Editor-only allocations), so Editor results need player confirmation.
  - Findings: O01-F10 (E5, E1), O02-F08 (E4, E1, E0), O02-F09 (E4, E1); V11-F01 (E5, E4) for the false pass in release test players (MEAS-07, MEAS-06); last sentence audit claim, unverified

## knowledge/zero-gc/commitment-tiers.md

- L3 "(Span, ref struct, params collections, interceptors, source generators, and whatever is newer)" — **wrong**
  - Fix: Unity 6.6 compiles C# 9: `params` collections (C# 13) and interceptors (C# 12 preview, generator-only) are unavailable, and even under an unsupported language-version override `params ReadOnlySpan<T>` builds a heap array per call on Unity's profile. List only features usable at C# 9.
  - Findings: A14-F01 (E4, E2, E1), A14-F30 (E2); audit claim agrees
- L11 "PerfDog PSS peak passes; steps in the Mono Reserved curve appear only on loading frames" — **missing condition**
  - Fix: Unverified: PerfDog PSS is a third-party, Android-centric metric; name equivalents for iOS and desktop.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the Manual's player memory counters (profiler-memory-counters-players) give `ProfilerRecorder`-readable equivalents on every platform (System Used Memory, Total Reserved Memory, GC Reserved Memory), so the rule can name them besides PSS (D20, K03).
- L11 "PerfDog PSS peak passes; steps in the Mono Reserved curve appear only on loading frames" — **outdated for 6.6**
  - Fix: Unverified: "Mono Reserved" is old Profiler naming; Unity 6 uses the GC Reserved Memory and GC Used Memory counters.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: Unity 6.6 exposes the GC Reserved Memory and GC Used Memory counters, read through `ProfilerRecorder` in release players (D20, K03).
- L15 "L2 and L3 differ by an order of magnitude in cost" — **missing condition**
  - Fix: Unverified: unsourced estimate; state it as an estimate with its basis (third-party libraries and SDKs must also be allocation-free).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class E): needs Mark: the order-of-magnitude figure has no source in the findings; whether to keep it as a stated estimate is his call.

## knowledge/zero-gc/frame-data-structures.md

- L6 "The rule: hot-path async must complete synchronously most of the time" — **missing condition**
  - Closed: applied in PR #38 (457bf8a); origin/main at 1fb7df3 L6 reads "a suspending `async Task` allocates on every call: 480 B on Unity's main thread, measured on Mono x64" and "`async UniTask` and `Awaitable` suspend for 0 B in steady state (pooled; the `Awaitable` figure measured on Mono only), so with them a suspending path is not an allocation by itself; dropped results, cancellations and pool growth still cost", so this entry needs no further change; the IL2CPP figures are the next L6 entry.
  - Fix: The rule fits `Task`: on Unity's main thread a suspending `async Task` allocates 480 B per call, while `async UniTask` and `Awaitable` suspend for 0 B in steady state (pooled; the `Awaitable` comparison measured on Mono only), so with them a suspending path is not an allocation by itself (dropped results, cancellations and pool growth still cost; see gc-allocation/coroutines-async.md).
  - Findings: J06-F01 (E4), J06-F09 (E4, E1); audit claim agrees
- L6 "480 B on Unity's main thread, measured on Mono x64" — **missing condition**
  - Fix: Line and quote from origin/main at 1fb7df3 (applied from the L6 entry above in PR #38). Both backend clauses now have IL2CPP Master figures from Windows x64 players (heap bytes, i7-5930K): a suspending `async Task` awaited by an `async Task` on the main thread costs 495 B on Mono and 546 B on IL2CPP per call (480 B is the Mono object size, Z084-F01; 303 / 354 B when the result is dropped), and a suspending `async Awaitable` costs 0 B on both backends, so "the `Awaitable` figure measured on Mono only" can go.
  - Findings: V12-F02 (E5), V12-F04 (E5), Z084-F01 (E4) (CONC-13, CONC-16)
- L— — **gap**
  - Fix: Unverified: add that `Task<T>` allocates even on synchronous completion except for cached results, and the `Awaitable` pooling rule (await once).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: `Awaitable` instances are pooled, so awaiting one instance twice is undefined, which supports the "await once" rule (A01-F26); the `Task<T>` synchronous-completion allocation half has no finding and stays a .NET reference fact.

## knowledge/zero-gc/library-adoption.md

- L6 "A source-generator approach (compile-time generation) is the marker of AOT friendliness." — **missing condition**
  - Fix: Unverified: state it as a heuristic; a source generator alone does not prove IL2CPP compatibility.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the Manual's IL2CPP page lists the AOT limits (no `Reflection.Emit`, generics need compile-time instantiation); a generator avoids reflection but does not prove compatibility, so the rule states a heuristic.
- L8 "run a **minimal benchmark** to verify the claimed zero allocation actually holds" — **wrong**
  - Fix: BenchmarkDotNet cannot verify this: its MemoryDiagnoser reports 0 B for allocating code on Unity's Mono, it runs only on Unity's standalone Mono runtime outside the Editor and players, and it cannot measure IL2CPP or Burst. Verify zero allocation with Test Framework/Performance Testing allocation checks in the Editor and in a Development IL2CPP player (ci-allocation-assertions.md).
  - Findings: O10-F10 (E1, E4), O10-F02 (E4, E1), O10-F05 (E1, E0)

## knowledge/zero-gc/library-combinations.md

- L3 "UniTask + ZString + UnityEngine.Pool + ArrayPool — these four cover 90% of allocation sources" — **missing condition**
  - Fix: `ArrayPool<T>.Shared`, and ZString's default builder that rents from it, re-allocate after every GC in Unity 6.6 (the shared pool trims each collection); arrays over 1,048,576 elements are never pooled and a second array of a size held per thread costs locks. For per-frame main-thread buffers prefer a resident buffer or a hand pool (pooling.md).
  - Findings: D08-F10 (E4), Z031-F02 (E5, E4, E1), J02-F02 (E1, E5)
- L3 "these four cover 90% of allocation sources" — **missing condition**
  - Fix: Unverified: the 90% figure is unsourced; drop it or state its basis.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class E): needs Mark: no finding sources the 90% figure; drop it or state its basis.
- L3 "re-allocate after every GC (Unity trims the shared pool at each collection; Mono, IL2CPP unconfirmed)" — **missing backend split**
  - Fix: Line and quote from origin/main at 9c7758b (applied from the L3 entries in PR #38). Same result as csharp-rules/write-zero-alloc-strings-closures-buffers.md L8: Unity's Mono trims the shared pool after every GC; ZString's 64K-`char` buffer is now probed (V02-F18): Mono re-allocated it after each of 10 forced collections and up to every frame under steady garbage, IL2CPP once in 10 forced and never in about 1,460 automatic collections (a 64 KB `byte[]`, by contrast, after most forced and some automatic ones). State the Mono trim and the measured IL2CPP rate.
  - Findings: V01-F14 (E5), D08-F10 (E4), J09-F16 (E5, E4)
- L10 "(its source generator requires it; 2022.3 or newer is advisable)" — **wrong**
  - Fix: MemoryPack's README states Unity 2022.3.12f1 as a hard minimum, and MessagePack for C# v4 states the same; "2022.3 or newer is advisable" admits 2022.3 releases below .12f1.
  - Findings: J05-F07 (E1), J05-F08 (E1); audit claim agrees

## knowledge/zero-gc/library-selection-costs.md

- L5 "pools have no size limit by default (`TaskPool.SetMaxPoolSize`)" — **missing condition**
  - Fix: Line and quote from origin/main at 9c7758b (topic split out of library-selection.md in PR #36). The burst clause left out of PRs #31 and #36 is measured: in Windows x64 players UniTask 2.5.11 kept one pooled runner per peak concurrent call (10,000 after a 10,000-call burst, used heap +3.3 MB on Mono and +5.4 MB on IL2CPP) until `TaskPool.SetMaxPoolSize` capped it, and a cap set later trims that method's pool at its next burst. Say that a burst's peak stays pooled until capped.
  - Findings: V01-F15 (E5), J06-F03 (E4, E1)
- L5 "**UniTask**: 0 B holds for awaited calls in steady state." — **missing condition**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 L5 reads "0 B holds for awaited calls in steady state, except on IL2CPP with the shipped workaround for calls that complete within one frame (a new runner each, 471-1,332 B per call in Development players)", so this line needs no further change; the quote above is from 49c1d84.
  - Fix: Line and quote from origin/main at 49c1d84. Mark 2026-12-18 (V06 fold questions): same condition as gc-allocation/coroutines-async.md L24: on IL2CPP with UniTask's shipped deferred-runner workaround, awaited calls that complete within one frame each take a new runner, returned to the pool only at the next PlayerLoop step, so they allocate (471-1,332 B per call in Windows x64 IL2CPP Development players, UniTask 2.5.11, 6000.6.11f1; 0 B with the workaround compiled out) and the pool keeps all of them. Say the bytes are from Development players.
  - Findings: V06-F14 (E5), J06-F03 (E4, E1), J06-F19 (E5, E4, E1)
- L6 "`BackgroundThreadAsync()` is not pooled (816 B per switch from the main thread on Mono x64)" — **missing condition**
  - Fix: Line and quote from origin/main at 1fb7df3 (applied from library-selection.md L6 in PR #36). Same as gc-allocation/coroutines-async.md L23: in Windows x64 players a `BackgroundThreadAsync()` + `MainThreadAsync()` round trip costs 1,085 heap bytes on Mono and 1,028 on IL2CPP Master including the pool thread (816 B is the Mono object size, Z084-F03; i7-5930K). The token's 48 B per await stays unmeasured on IL2CPP.
  - Findings: V12-F04 (E5), Z084-F03 (E4) (CONC-16)
- L7 "which Unity trims after every GC (Mono; IL2CPP unconfirmed), so it takes a new array after each collection" — **missing backend split**
  - Fix: Line and quote from origin/main at 9c7758b. Same result as csharp-rules/write-zero-alloc-strings-closures-buffers.md L8: Unity's Mono trims the shared pool after every GC; ZString's 64K-`char` buffer is now probed (V02-F18): Mono re-allocated it after each of 10 forced collections and up to every frame under steady garbage, IL2CPP once in 10 forced and never in about 1,460 automatic collections (a 64 KB `byte[]`, by contrast, after most forced and some automatic ones). State the Mono trim and the measured IL2CPP rate.
  - Findings: V01-F14 (E5), D08-F10 (E4), J09-F16 (E5, E4)
- L11 "Unity trims its per-thread arrays after every GC (Mono; IL2CPP unconfirmed)" — **missing backend split**
  - Fix: Line and quote from origin/main at 9c7758b. Same result as csharp-rules/write-zero-alloc-strings-closures-buffers.md L8: in Windows x64 players a per-frame `ArrayPool<byte>.Shared` `Rent(1024)`/`Return` was re-allocated after each forced collection on Mono (10 of 10; at most once per frame with automatic collections) and took one new array in 10 forced and none in about 1,400 automatic collections on IL2CPP; V02-F18 adds a 64K-`char` buffer (IL2CPP once in 10 forced, never in about 1,460 automatic collections) and a 64 KB `byte[]`, which IL2CPP re-allocated after most forced and some automatic collections. State the trim for Mono and the measured IL2CPP cases per array.
  - Findings: V01-F14 (E5), D08-F10 (E4), J09-F16 (E5, E4)

## knowledge/zero-gc/library-selection-more.md

- L7 "Faster than a C# event; 0 B per publish" — **wrong**
  - Fix: Publish allocates nothing but costs 2.4-4x a C# event with one handler: 17-22 vs 6-9 ns on Mono, 25-26 vs 6.5-8 ns on IL2CPP; keyed publish 85-180 ns; subscribing allocates.
  - Findings: Z483-F02 (E4)
- L8 "Generic change events with `readonly ref struct` args; views built once" — **missing condition**
  - Fix: Every member, reads and enumeration included, takes a lock and runs handlers inside it, and `foreach` allocates an 82 B iterator that holds the lock for the whole loop (enumeration about 3.6-4.2x a `List<int>` on Mono and IL2CPP). Fit for UI and model binding at event rates, not for per-frame simulation data: read hot data from a plain `List<T>` or array.
  - Findings: Z483-F07 (E4, E1) (ALGO-39)
- L9 "0 B logging, writes UTF-8 directly (Utf8StringInterpolation)" — **wrong**
  - Fix: Not 0 B on Unity: the enabled path allocates 96 B per call on Mono and 32 B on IL2CPP (boxed log-state struct), the Unity sink builds a `string` per message for `Debug.Log`, and on netstandard each enabled call hashes the literal text for its template lookup; the disabled path is free. The API is interpolated-string handlers only, so every calling assembly needs C# 10 (CS8773 at C# 9), which `csc.rsp` `-langVersion:10` gives only as an unsupported override (audit). "Hot-path dev logs stay stripped" holds only in non-development players, because Development players define `DEBUG`. Also: with its default `PrettyStacktrace = true` the Unity sink builds a `StackTrace` per message (63-333 µs on Mono, 66 µs on IL2CPP, about 3.8 KB), because it reads Unity's stack-trace settings once at startup; Utf8StringInterpolation allocates per `double`, `float`, `DateTime` or enum hole (64-88 B) and throws on custom numeric formats; `[ZLoggerMessage]` methods need C# 11 and allocate 224 B per call on Mono.
  - Findings: J06-F14 (E4, E1), J06-F15 (E1), J06-F16 (E1, E4), J06-F21 (E5, E4, E1), Z001-F01 (E4, E1), J06-F17 (E4), J06-F29 (E5, E1, E4), J06-F35 (E4, E1), J06-F28 (E4, E1); audit claim agrees (STR-22)
- L10 "IL2CPP: add `MasterMemoryResolver` to MessagePack's resolver; no inheritance" — **outdated for 6.6**
  - Closed: applied in PR #48 (49c1d84); origin/main at 24762d8 L10 reads "4.0.0 on MessagePack v4, 2022.3.12f1+; IL2CPP: no resolver setup", with the install and limits in `zero-gc/library-selection-more-costs.md`, so this line needs no further change; the quote above is from 59c7426.
  - Fix: Line and quote from origin/main at 59c7426. The row describes v3. MasterMemory 4.0.0 (2026-12-04) runs on MessagePack v4 with `DefaultAot` as its default formatter factory, so the IL2CPP resolver step is gone; keys may sit in a base class; the README now says 1900x (not 4700x) faster than SQLite, a .NET measurement. Unity 2022.3.12f1+; "NuGetForUnity only" is wrong: NuGetForUnity or a hand install (four DLLs as plugins, `MasterMemory.dll`, `MessagePack.dll`, `SerializerFoundation.dll`, `System.IO.Pipelines.dll`, plus the three generator and analyzer DLLs labelled `RoslynAnalyzer`) both work. Measured in Mono and IL2CPP Master Windows x64 players (6000.6.11f1, Minimal stripping, MessagePack 4.0.0): a 10,000-row table with its key in a base class built, loaded and looked up with no resolver setup, no extra roots and no `link.xml`; `FindById` 88.9 ns on Mono and 44.8 ns on IL2CPP, 0 B per query.
  - Findings: Z483-F09 (E1), J05-F08 (E1), V04-F04 (E5); audit claim agrees (undated README numbers) (ALGO-40)
  - Conflict: the J05 batch in HANDOFF says MasterMemory on IL2CPP needs MessagePack v4 `DefaultAot` plus `[MessagePackSerializable]` roots; Z483-F09 says v4.0.0 defaults to `DefaultAot` and needs no resolver setup; settle by an IL2CPP build of a MasterMemory 4.0.0 table without extra roots. Settled by V04-F04 (E5): a 4.0.0 table on MessagePack 4.0.0 built and ran in an IL2CPP Master Windows x64 player with no `MasterMemoryResolver`, no `StaticCompositeResolver` registration, no extra roots and no `link.xml` (Minimal stripping; Medium and High not tried), so Z483-F09 holds.
- L11 "`NewUlid()` faster than `Guid.NewGuid()`; 0 B parse, hash, equals, compare" — **missing backend split**
  - Fix: `NewUlid` costs the same as `Guid.NewGuid` on Mono and half on IL2CPP; parsing is 3-4.5x faster than `Guid.Parse` and allocation-free; equality and dictionary lookups on Mono cost 2-3x a Guid's.
  - Findings: Z483-F03 (E4, E1)
- L12 "NuGetForUnity; win-arm64, linux-arm64, android-arm, android-x64, ios-x64 need the README's runtime settings file" — **missing condition**
  - Fix: Add that there is no Web (WebAssembly) native library and none for consoles (build `lz4`/`libzstd` from the pinned versions with the platform toolchain); for Web a managed codec is the only route.
  - Findings: Z483-F12 (E1, E4) (COMPAT-26)
- L13 "README example: 2x, 10x with SIMD" — **wrong**
  - Fix: The 2x/10x figures are CoreCLR `Vector<T>` results. On Unity's backends the layout gain measured about 1.0-1.4x (one 12-byte struct, 65,536 elements), there is no Burst path, members are packed into one `byte[]` without alignment padding, and per-element member property access rebuilds the span (10-30x slower): take each member span once per loop.
  - Findings: Z483-F06 (E4), Z483-F05 (E1, E4)
- L14 "needs System.Memory, System.Buffers, Unsafe DLLs" — **wrong**
  - Fix: System.Memory and System.Buffers are built into Unity since 2021.2 and System.Runtime.CompilerServices.Unsafe since 6.5; shipping those DLLs breaks the build or is dropped. NativeMemoryArray needs no extra DLLs; do not import the three its 1.2.2 `.unitypackage` puts into Assets/Plugins. Its `long` indexer costs 2.4x an `int[]` loop on Mono: take a span once in hot loops.
  - Findings: A12-F07 (E1, E4), Z483-F08 (E4, E1)
- L15 "UTF-8 lines without strings; faster `ReadToEnd`" — **missing condition**
  - Closed: applied in PR #46 (ea77fae); origin/main at 24762d8 L15 reads "Measured: UTF-8 lines 3.6x (Mono) and 1.6x (IL2CPP) faster than `ReadLine`, 0 B per line; `ReadToEnd` only 1.3-1.4x and allocates more" and names the 64 KB `ArrayPool<byte>.Shared` rent, so this line needs no further change; the quote above is from 036dce4.
  - Fix: Line and quote from origin/main at 036dce4. UTF-8 line reading is 3.6x (Mono) and 1.6x (IL2CPP) faster than `StreamReader.ReadLine` with no per-line allocation; `ReadToEnd` is only 1.3-1.4x faster and allocates more; the char-line reader is slower than `StreamReader` on Mono. Each reader rents 64 KB from `ArrayPool<byte>.Shared`, which on Mono re-allocates it after every collection (up to once per frame under steady garbage); IL2CPP Windows x64 players re-allocated a 64 KB `byte[]` after most forced collections (6 arrays in 400 frames with 10 forced collections, the first rent counted) and some automatic ones (54-58 arrays in about 1,500 collections with Incremental GC on, 63-225 in 449 with it off).
  - Findings: Z483-F11 (E4, E1), V02-F18 (E5) (ALLOC-42)
- L17 "`readonly struct` value objects: type-safe, arithmetic and serialization generated" — **missing condition**
  - Fix: The generated `==` goes through `EqualityComparer<T>.Default` and costs 9.5x (Mono) to 19x (IL2CPP) a raw `int` compare; `Equals(T)` and `AsPrimitive()` stay near raw cost, so use those on hot paths.
  - Findings: Z483-F04 (E4, E1)

## knowledge/zero-gc/library-selection.md

- L1 "(mostly the Cysharp family — all MIT, source-generator-based, Unity-supported)" — **wrong**
  - Fix: Unverified: UniTask and R3 are not source-generator-based, LitMotion is not Cysharp, and Unity.Collections uses the Unity Companion License, not MIT; narrow the header.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class E): needs Mark: the licence and generator claims about UniTask, R3, LitMotion and Unity.Collections concern third-party repositories not shipped offline; the package LICENSE.md files in the findings give the Unity Companion License for Unity packages only.
  - Verify result (2026-12-18, class B, web reading allowed by Mark 2026-12-18): partly wrong: UniTask and R3 are Cysharp and MIT, but LitMotion is by annulusgames (MIT, copyright Yusuke Nakada), not Cysharp; none of the three READMEs mentions source generators (UniTask uses a struct `UniTask<T>` with a custom AsyncMethodBuilder; the R3 README was read only in part); Unity floors: UniTask 2018.4 and R3 2021.3 (package.json `unity`), LitMotion 2021.3 (README; no `unity` field) (github.com/Cysharp/UniTask, github.com/Cysharp/R3, github.com/annulusgames/LitMotion; package.json UniTask 2.5.11, R3 1.3.1, LitMotion 2.0.2; read 2026-12-18, E1).
- L5 "struct-based awaiter + IValueTaskSource pooling; 0 B end to end" — **missing condition**
  - Fix: 0 B holds for awaited calls in steady state: a dropped `async UniTask` costs 240 B (Mono) or 376 B (IL2CPP), pools are unbounded by default so bursts stay resident, a thrown cancellation costs 288-368 B and 6-15 µs in players, and the 33 injected PlayerLoop systems cost 10-26 µs per idle frame (details in gc-allocation/coroutines-async.md).
  - Findings: J06-F01 (E4), J06-F03 (E4, E1), J06-F22 (E5), J06-F25 (E5); audit claim agrees
- L6 "Officially pooled awaitable + background-thread switching APIs" — **missing condition**
  - Closed: applied in PR #36 (1f091f6); origin/main at 1fb7df3 L6 reads "Pooled awaitable (not `BackgroundThreadAsync`) + background-thread switching APIs", and the split-out `zero-gc/library-selection-costs.md` L6 reads "`BackgroundThreadAsync()` is not pooled (816 B per switch from the main thread on Mono x64) and a cancellable token adds 48 B per await" with "Details for both: [coroutines and async](../gc-allocation/coroutines-async.md)", so this entry needs no further change; the IL2CPP figure is the library-selection-costs.md L6 entry.
  - Fix: `BackgroundThreadAsync` is not pooled (816 B per switch from the main thread on Mono x64) and a cancellable token adds 48 B per await; details in gc-allocation/coroutines-async.md.
  - Findings: Z084-F03 (E4), Z484-F01 (E4, E1)
- L7 "Struct builder writing into a pooled UTF-16/UTF-8 buffer" — **missing condition**
  - Fix: The pooled buffer is `ArrayPool<char>.Shared`, which trims after every GC in Unity, so `CreateStringBuilder()` takes a new 64 KB array after each collection (40 of 40); `CreateStringBuilder(true)` uses a thread-static buffer. The builder is a mutable struct: a copy disposed twice hands one array to two builders, and an undisposed `notNested` builder makes later `ZString.Format`/`Concat`/`Join` on that thread throw. "With TryFormat writing directly" holds for integers only: floats go through Unity's lossy current-culture `ToString` (555-759 ns on Mono x64), the UTF-8 builder allocates two strings per float and throws for `'G'` with a precision, custom structs box unless registered with `RegisterTryFormat`, and enum format strings are ignored (see gc-allocation/strings.md L8).
  - Findings: J02-F02 (E1, E5), J02-F03 (E1, E5), D08-F10 (E4), J02-F05 (E1, E4, E5), J02-F04 (E1, E5), J02-F19 (E1, E5) (STR-05, STR-04)
- L8 "0 B no matter how long the chain; includes LINQ to Span/SIMD/Tree" — **wrong**
  - Fix: Unity gets ZLinq's netstandard2.1 build: no ref-struct, span or SIMD paths, and a delegate call per element. With `static` lambdas (a capturing lambda allocates): Mono 0 B, 1.2-3x faster than System.Linq, 2-5x slower than a loop; IL2CPP (OptimizeSpeed) 0 B, 2-4x faster than System.Linq, about 3x slower than a loop; `Contains`/`Max` pay a full fence per element (`EqualityComparer<T>.Default` read). OptimizeSize (full sharing) makes chains 5-9x slower. "No matter how long the chain" needs an IL2CPP depth caveat: past 5 operators over a non-generic source the chain falls back to fully shared code (the terminal method counts one more nesting level; COMP-18) and can run slower than System.Linq: 0 B still holds there, but each level past the limit adds about 10-15 ns per element on IL2CPP (probe struct chains, not ZLinq), so 10 levels past it ran 2.5-4.2x Mono's time; the Mono gain over System.Linq was measured on a 2-operator chain, 3 or more operators gained only 1.02-1.1x (i7-5930K). The drop-in source generator needs Unity 2022.3.12f1+ per its README (not checked).
  - Findings: J02-F07 (E1, E4), J02-F08 (E5, E1), J02-F12 (E5), J02-F13 (E1, E4, E5), J02-F14 (E5, E4), Z804-F04 (E5), Z804-F05 (E5), Z804-F06 (E5, E4); audit claim agrees (version floor)
- L9 "so serialization ≈ memcpy" — **missing condition**
  - Fix: One memcpy holds only for unmanaged structs and arrays of them, not for object graphs or strings; on Unity's netstandard build every nested serialize call is a generic virtual call (a locked hash lookup per call on IL2CPP). Binaries are portable only for structs with a fixed layout: Unity lays out `LayoutKind.Auto` structs (`DateTimeOffset`, `ValueTuple`) differently from CoreCLR.
  - Findings: J05-F01 (E1), J05-F02 (E1, E4), J05-F06 (E1, E4); audit claim agrees
- L11 "a rewritten Observable that greatly reduces allocation and timing bugs" — **missing condition**
  - Fix: R3 allocates per subscription, not per event (Mono and IL2CPP players): 112 B per plain subscription, 272 B for `Where.Select.Subscribe`, 0 B per event; frame-provider subscription is O(n) in live subscriptions (tens of µs per new one at 10,000-30,000); `RegisterTo`/`AddTo(this)` cost 720-728 B per registration on the main thread because the netstandard shim captures the execution context (48 B inside `ExecutionContext.SuppressFlow`).
  - Findings: J06-F26 (E5, E4, E1), J06-F20 (E5), J06-F13 (E1, E4)
- L13 "**System.Buffers** (built in) | `new byte[]` | ArrayPool rent/return" — **missing condition**
  - Fix: Add Unity's `ArrayPool<T>.Shared` limits: trims per-thread arrays after every GC, never pools arrays over 1,048,576 elements, a second array of a size held per thread costs two monitor pairs; `Create()` does not trim but is slower. For per-frame main-thread buffers keep a resident buffer or a hand pool (pooling.md).
  - Findings: D08-F10 (E4), Z031-F02 (E5, E4, E1); audit claim agrees (max length)

## knowledge/zero-gc/mopping-up-spikes.md

- L5 "over an N-minute soak the `GC.CollectionCount(0)` delta is 0" — **missing condition**
  - Fix: Unverified: under `GCMode.Disabled` the count never increases, so it passes trivially; in the GC-off window only the flat-memory criterion is meaningful.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: under `GCMode.Disabled` no collection runs, so the `GC.CollectionCount(0)` delta is 0 trivially and only the flat-memory criterion is meaningful in the GC-off window (A06, A14).

## knowledge/zero-gc/pool-family.md

- L7 "Only one pool API is permitted project-wide" — **missing condition**
  - Fix: Unverified: unconditional; limit it to hot paths and present it as a default that yields to project conventions.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class E): needs Mark: whether one pool API project-wide is a default that yields to project conventions is a design choice.
- L10 "public static class Pools" — **missing condition**
  - Fix: Unverified: a static facade keeps its pools across Play sessions when domain reload is off; it needs a reset (link csharp-rules/static-reset-no-domain-reload.md).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: with domain reload disabled a static facade keeps its pools across Play sessions and needs a reset (Documentation/en/Manual/configurable-enter-play-mode.html, domain-reloading.html).
- L14 "// Byte pools: ArrayPool<byte>.Shared (network / IO)" — **missing condition**
  - Fix: Add Unity's `ArrayPool<T>.Shared` limits: trims after every GC (steady rent/return re-allocates after collections), no pooling above 1,048,576 elements, locks for a second array of a size held per thread; use a resident buffer or a hand pool for per-frame main-thread use.
  - Findings: D08-F10 (E4), Z031-F02 (E5, E4, E1)
- L15 "// Custom struct pools: ring buffer (fixed capacity, overwrite, no return needed" — **missing condition**
  - Fix: If slots hold references (or structs containing them), a vacated slot keeps its object graph alive under Boehm until overwritten; clear slots when they leave use (`slot = default`, bulk `Array.Clear`), and skip it for unmanaged element types. L22 already covers reference fields of pooled objects.
  - Findings: K12-F03 (E1)
- L21 "**Always set a cap**: `maxSize` prevents a peak from inflating the pool" — **missing condition**
  - Fix: `maxSize` bounds only the inactive objects `Release` keeps; `Get` creates without limit, so a peak still raises the live count. Refuse or evict policies need a `CountActive` budget check before `Get`.
  - Findings: I02-F08 (E2, E4)
- L25 "keyed by the prefab's `GetInstanceID()`" — **outdated for 6.6**
  - Fix: Unverified: check the key against Unity 6.x EntityId changes; keying by the prefab reference is simpler.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: `Object.GetInstanceID` is obsolete in 6.6 with the note "Use GetEntityId instead" (Documentation/en/ScriptReference/Object.GetInstanceID.html), so the key should be the prefab reference or the entity id.
- L26 "so pooling them is never really necessary **[DOTS]**" — **missing condition**
  - Fix: Unverified: structural changes and sync points cost; state when enableable components or entity reuse are the better choice.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class E): needs Mark: the Entities package documentation is not shipped offline; when enableable components or entity reuse beat structural changes is a design choice.
  - Verify result (2026-12-18, class B, web reading allowed by Mark 2026-12-18): holds: the Entities docs say structural changes (creating or destroying entities, adding or removing components) "can be resource-intensive" and can create sync points when made from jobs, and recommend enableable components for state that changes often; they do not name entity reuse as an alternative, and nothing supports "cheap" in the original line (docs.unity3d.com/Packages/com.unity.entities@1.4 manual concepts-structural-changes and components-enableable, com.unity.entities 1.4.8; version shipped for 6.6 not checked, E1).
- L26 "it trims after every GC (Mono; IL2CPP unconfirmed), so steady rent/return re-allocates after collections" — **missing backend split**
  - Fix: Line and quote from origin/main at 9c7758b (bullet added in PR #38; the L26 entry above uses the older numbering). Same result as csharp-rules/write-zero-alloc-strings-closures-buffers.md L8: in Windows x64 players a per-frame `ArrayPool<byte>.Shared` `Rent(1024)`/`Return` was re-allocated after each forced collection on Mono (10 of 10; at most once per frame with automatic collections) and took one new array in 10 forced and none in about 1,400 automatic collections on IL2CPP; V02-F18 adds a 64K-`char` buffer (IL2CPP once in 10 forced, never in about 1,460 automatic collections) and a 64 KB `byte[]`, which IL2CPP re-allocated after most forced and some automatic collections. State the trim for Mono and the measured IL2CPP cases per array.
  - Findings: V01-F14 (E5), D08-F10 (E4), J09-F16 (E5, E4)

## knowledge/zero-gc/pr-checklist.md

- L7 "Is an enum used as a dictionary key (on older runtimes)?" — **outdated for 6.6**
  - Fix: Enum keys do not box in Unity 6.6 on Mono or IL2CPP; drop the enum-key question.
  - Findings: D12-F05 (E1, E4); audit claim agrees
- L11 "(checking once is enough — record it)?" — **missing condition**
  - Fix: Unverified: re-check after each SDK version change.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class E): needs Mark: the re-check cadence is process, not a checkable fact; he decides whether to name SDK version changes.
- L— — **gap**
  - Fix: Add method-group-to-delegate conversion (item 2 or 8): under C# 9 each conversion allocates a new delegate; cache it in a `static readonly` field.
  - Findings: A09-F07 (E1, E4); audit claim agrees

## knowledge/zero-gc/runtime-water-level.md

- L3 "aggregate and report the delta from `ProfilerRecorder("GC.Alloc")` or `GC.GetAllocatedBytesForCurrentThread`" — **wrong**
  - Fix: `ProfilerRecorder("GC.Alloc")` gives nanoseconds plus a call count, never bytes; bytes come from the `GC Allocated In Frame` counter (`LastValue`, previous frame, all threads), only in Development players: release recorders are created without error but are not `Valid` and return 0, so a non-development beta build reports nothing. `GC.GetAllocatedBytesForCurrentThread` returns 0 on Unity. Check `Valid` first.
  - Findings: O01-F10 (E5, E1), A12-F04 (E4, E1); audit claim agrees
- L5 "and the Mono peak" — **outdated for 6.6**
  - Fix: Unverified: "Mono peak" is old naming; use the GC Reserved/Used Memory counters (`GC Used Memory` is valid in release players, O01-F10).
  - Findings: O01-F10 (E5, E1) for the release-player counter; rest audit claim, unverified

## knowledge/zero-gc/serialization-packets.md

- L3 "map structured data straight onto structs with `MemoryMarshal.Cast/Read` — **zero copy, zero parse**" — **missing condition**
  - Closed: applied in PR #48 (49c1d84); origin/main at 24762d8 L3 reads "map structured data straight onto structs with `MemoryMarshal.Cast/Read` — **zero copy, zero parse** — only for unmanaged structs" and L4 reads "**Validate on the byte**", with the read costs on L5 and `decimal` on L6, so this line needs no further change; the quote above is from 59c7426.
  - Fix: Line and quote from origin/main at 59c7426 (unchanged since 036dce4). Holds only for unmanaged structs with a fixed sequential layout of fixed-size primitives, in the wire's byte order (Unity targets are little-endian), with validated input: check enum and length fields from untrusted bytes after the read, and validate each `bool` on its byte (`raw != 0`, or reject anything but 0 and 1) before a `bool` exists, never through the `bool` field of a struct mapped onto the bytes: a byte of 2 reads differently per backend and site (Windows x64 players: true for `if (b)` but unequal to `true` on Mono and in IL2CPP fields and array elements, `b ? 1 : 0` = 2 for an IL2CPP `bool` parameter with MSVC 14.52, `false` for a `NativeArray<bool>` element in Burst); writes leak padding. Cost differs by backend: on Mono `BinaryPrimitives` costs about 13-18 ns per value and `ReadUnaligned` about 6 ns against under 1 ns for a typed `Unsafe.As` load; in IL2CPP Windows x64 players typed reads cost 0.86 ns, `ReadUnaligned` 1.12 ns, pointer reads 0.25 ns and `BinaryPrimitives` 0.84 ns per read on a hoisted span, but a write through `AsSpan(offset)` rebuilt per value 7.9 ns (a misaligned typed access is undefined in IL2CPP's C++). J05-F12's Mono numbers came from the Editor runtime host (HANDOFF: possibly 32-bit); F02-F11 measured 16-18 ns on the x64 player runtime, and a Mono player gave typed 0.91, `ReadUnaligned` 5.9 and `BinaryPrimitives` 16 ns per read (V02-F14; J05-F12's standalone IL2CPP build gave `BinaryPrimitives` 2.2-2.5 ns). Also missing on L3: a `decimal` has no allocation-free bits API in 6.6: `decimal.GetBits` allocates a 4-element `int[]` per call (124 ns and 47.5 B on Mono, 106 ns and 63.5 B on IL2CPP, Windows x64 players), so read a `decimal` with the scalar constructor `decimal(int lo, int mid, int hi, bool isNegative, byte scale)` and keep `GetBits` out of hot write loops; `MemoryMarshal.Cast<decimal, int>` over a one-element span reads the 16 bytes as `flags, hi, lo, mid` without allocating and round-trips on both backends (27.9 ns on Mono, 0.84 ns on IL2CPP), but that order is a class-library detail, not an API promise (merged/strings-addendum.md, Extends STR-28). Read forms in a loop of 1,024 reads over a `byte[]` (offset sliced per read), ns per 4-byte read Mono / IL2CPP Master (Windows x64 players): `BinaryPrimitives.ReadInt32LittleEndian` 15.8 / 0.68, `MemoryMarshal.Read<int>` 14.2 / 0.68, `BitConverter.ToInt32` 6.7 / 0.67, `Unsafe.ReadUnaligned<int>` 5.6 / 0.55, `Unsafe.As<byte, int>` 0.86 / 0.55, a `fixed` pointer 0.84 / 0.25, a shift-and-or of four bytes 2.6 / 1.95: so `BinaryPrimitives` (and L3's `MemoryMarshal.Read`) is fine for IL2CPP-only and cold code (1.2x `Unsafe.As`), but costs about 18x `Unsafe.As` on Mono; Mono hot loops read typed through `Unsafe.As` after one bounds check per record, or through a `fixed` pointer. The UNSAFE-12 and UNSAFE-18 probes have run (V05-F01, V05-F02): no longer blocked.
  - Findings: J05-F02 (E1, E4), D04-F13 (E1), J05-F12 (E5), F02-F11 (E4, E5), V02-F14 (E5), V05-F01 (E5, E4), V05-F02 (E5, E4) (UNSAFE-12, UNSAFE-18); audit claim agrees
- L5 "`byte[]` exists only inside pools" — **missing condition**
  - Fix: Unverified: unconditional; state when a resident buffer or a one-off array is acceptable.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class E): needs Mark: when a resident buffer or one-off array is acceptable is a design choice.
- L— — **gap**
  - Fix: L4 bans JSON on hot paths (agrees, STR-27). Missing for JSON off hot paths in Unity 6.6 (System.Text.Json 8.0.18 as referenced by 6000.6.11f1): `[JsonSerializable]` generated contexts with the `JsonTypeInfo<T>` overloads and a reused `Utf8JsonWriter`, and cached `JsonSerializerOptions` (in Mono and IL2CPP Windows x64 players a new options object per call was slower and allocated more). On IL2CPP the reflection path silently writes `{}` from Medium stripping for a type no generated context covers, so IL2CPP builds need a generated context for every serialized type (hard rule, Mark 2026-12-18; `link.xml` or `[Preserve]` not tested).
  - Findings: V02-F13 (E5), M02-F20 (E5)

## knowledge/zero-gc/string-system.md

- L1 "(the single largest source of GC)" — **missing condition**
  - Fix: Unverified: unsourced universal ranking; say strings are often a large source and to measure.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class E): needs Mark: no finding ranks strings as the largest GC source; whether to soften to "often a large source, measure" is a wording choice.
- L6 "e.g. `string[] numberCache = ["0".."9999"]`" — **wrong**
  - Fix: Unverified: pseudo-syntax that does not compile in C# 9; show a startup loop that fills the array and state the resident memory of 10,000 strings.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `["0".."9999"]` is not valid C# in any version, and 6.6 compiles C# 9 (A14-A17), so the fix shows a startup loop plus the resident memory of 10,000 strings.
- L6 "values outside that range go through TMP's built-in formatting `SetText("{0}", n)`" — **missing condition**
  - Fix: Unverified: TMP's numeric `SetText` takes `float`, so integers above 2^24 (16,777,216) lose precision.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: the TMP numeric `SetText` overloads take `float` (`SetText(string sourceText, float arg0)` in com.unity.ugui Runtime/TMP/TMP_Text.cs), and a float holds 24 mantissa bits, so integers above 16,777,216 lose precision.
- L7 "a template plus ZString writing into a pooled buffer" — **missing condition**
  - Fix: ZString's default builder rents from `ArrayPool<char>.Shared`, which trims after every GC in Unity, so it re-allocates 64 KB per GC per thread; use `CreateStringBuilder(true)` (thread-static buffer) or one long-lived builder per producer.
  - Findings: J02-F02 (E1, E5), D08-F10 (E4)
- L7 "which Unity trims after every GC (Mono; IL2CPP unconfirmed), so it re-allocates per GC per thread" — **missing backend split**
  - Fix: Line and quote from origin/main at 9c7758b (applied from the L7 entry above). Same result as csharp-rules/write-zero-alloc-strings-closures-buffers.md L8: Unity's Mono trims the shared pool after every GC; ZString's 64K-`char` buffer is now probed (V02-F18): Mono re-allocated it after each of 10 forced collections and up to every frame under steady garbage, IL2CPP once in 10 forced and never in about 1,460 automatic collections (a 64 KB `byte[]`, by contrast, after most forced and some automatic ones). State the Mono trim and the measured IL2CPP rate.
  - Findings: V01-F14 (E5), D08-F10 (E4), J09-F16 (E5, E4)
- L8 "hot-path logs must be stripped at compile time in Release (`[Conditional("DEBUG")]`)" — **missing condition**
  - Fix: Unity 6.6 Development players compile scripts with `DEBUG` (and `TRACE`, `DEVELOPMENT_BUILD`, `UNITY_ASSERTIONS`, `ENABLE_PROFILER`), contrary to the Manual, so `[Conditional("DEBUG")]` strips only in non-development players and profiling a Development build still shows the log allocations. Unverified (audit): a project-owned symbol gives a gate the project controls.
  - Findings: Z001-F01 (E4, E1), J06-F17 (E4); last sentence audit claim, unverified
- L8 "`if (log) Log($"{x}")` is not enough, because the interpolation runs before the check" — **wrong**
  - Fix: Unverified: in `if (log) Log($"{x}")` the interpolation runs only when `log` is true; the trap is interpolating at the call site of a `Log` that checks the level inside.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: in `if (log) Log($"{x}")` C# evaluates the interpolation only when `log` is true; the cost is interpolating at the call site of a `Log` that checks its level inside (A05).

## knowledge/zero-gc/three-tier-buffers.md

- L7 "≤512 B, consumed within the current stack frame" — **missing condition**
  - Fix: 512 B is far below every known thread stack in Unity 6.6 and stays a sound default; state the stack-size condition for larger buffers and recursion. Main thread: 1 MB on Windows (every player exe and Unity.exe reserve 1 MB) and iOS, 8 MB on macOS. Managed threads: 1 MB on Windows and iOS IL2CPP, 2 MB on Mono macOS and Linux; IL2CPP on Android, Linux and macOS ignores `maxStackSize` and uses the OS default (bionic 1 MiB minus 32 KiB, Apple secondary threads 512 KB, glibc the stack rlimit). Web: emscripten `STACK_SIZE` 512 KB for the whole call chain, and an overflow corrupts memory silently. Job worker stacks: 1 MB on Windows x64 like every engine thread (main, workers, render thread, thread pool; Mono, IL2CPP and the Editor), unknown on other platforms. A requested `maxStackSize` below 1 MB is real only in IL2CPP Windows players (Mono and the Editor give at least 1 MB), so a small thread stack that works in the Editor can overflow in an IL2CPP player. `RuntimeHelpers.EnsureSufficientExecutionStack` and `TryEnsureSufficientExecutionStack` are no recursion guard: always true under IL2CPP, false at half the stack under Mono. The Manual's "Main Thread Block Size" (4 MB) and "Job Worker Block Size" (256 KB) are `Allocator.Temp` blocks, not stack sizes. Bound `stackalloc` lengths by a small constant and recursion depth, above all on job workers, the Web and 512 KB Apple secondary threads.
  - Findings: Z799-F01 (E4, E1); K03-F04 (E0, E1; its 1 MB figure corrected by Z799-F01); Z799-F03 (E4), Z799-F04 (E4, E1), Z799-F02 (E4, E1)
- L7 "Don't repeatedly stackalloc large amounts inside a loop" — **wrong**
  - Fix: `stackalloc` memory is freed only when the method returns, on every Unity backend, so never `stackalloc` inside a loop body, whatever the size; allocate once before the loop and reuse the span.
  - Findings: C12-F07 (E1; E4 via A15-F07); audit claim agrees
- L8 "`ArrayPool<T>.Shared` rent/return, or a collection pool | KB–MB scale" — **missing condition**
  - Fix: Unity's `ArrayPool<T>.Shared` never pools arrays over 1,048,576 elements (the MB end of "KB–MB" for byte arrays), trims its per-thread arrays after every GC on Mono (re-allocation after collections; IL2CPP players re-allocated a 64 KB `byte[]` after some collections but kept 1024-element and 64K-`char` arrays, V02-F18), and costs two monitor pairs for each further array of a size held per thread; `Create()` does not trim but is slower. "`finally` must return it" is safe only when nothing else (job, callback, pending async I/O) still holds the buffer.
  - Findings: D08-F10 (E4), Z031-F02 (E5, E4, E1), D04-F21 (E1), V01-F14 (E5); audit claim agrees (max length)

## rules/unity-csharp-core.md

- L12 "No hidden O(N) in loops (`List.Contains`/`Remove(item)`/`IndexOf`)" — **missing condition**
  - Fix: Same fix as knowledge/csharp-rules/write-algorithms.md L4 (unverified small-N condition).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds in part: an int linear scan beats `Dictionary<int,int>` up to about 12 entries on Unity's Mono (M06-F08), so an N condition is supported, but that figure is a Mono measurement and not a general threshold; same result as knowledge/csharp-rules/write-algorithms.md L4.
- L12 "hoist invariants" — **missing condition**
  - Fix: Same fix as knowledge/csharp-rules/write-algorithms.md L5 (also hoist fields, statics, field-held arrays and counts, `ref`/pointer targets, and keep accumulators in locals); this line repeats that rule.
  - Findings: Z118-F02 (E4, E2, E0 for timings), Z118-F03 (E4), B08-F05 (E4), H03-F11 (E4, E2, E1); full list in that entry
- L12 "cache plus dirty flag across frames" — **missing condition**
  - Fix: Same fix as knowledge/csharp-rules/write-algorithms.md L5; this line repeats that rule. Mark 2026-12-18 dropped `[HARD RULE]` from the dirty flag there, so here the clause must not stay under this line's `[HARD RULE]` tag without its condition: state the condition in brief (a dirty list when few elements change, recompute everything when many do or the per-element work is cheap) or move the clause out of the hard-rule line.
  - Findings: I02-F23 (E2); V09-F06 (E5) for the measured choice (DOD-16)
- L14 "no capturing lambdas or method-group-to-delegate conversions" — **missing condition**
  - Fix: Same fix as knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md L5 (method groups: C# version condition, unverified).
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: under Unity 6.6's C# 9 compiler a method group converts to a new delegate on every evaluation and C# 11's caching is unavailable (A09-F07, A08-F13); same result as knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md L5.
- L14 "`foreach` over interface-typed collections or `Transform`" — **wrong**
  - Fix: Same fix as knowledge/csharp-rules/write-zero-alloc-pools-boxing-logging.md L6 (`Transform` enumerator allocation, not boxing). Unverified (audit): `params T[]` allocates its array for any element type, not only `params object[]`.
  - Findings: B19-F12 (E4); `params` part: audit claim, unverified
- L14 "temporary memory via `stackalloc` + `Span<T>` (≤512 B)" — **missing condition**
  - Fix: Same fix as knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md L6 (`stackalloc`). `stackalloc` inside a loop grows the stack until the method returns on every Unity backend, so never inside a loop body (as zero-gc/three-tier-buffers.md L7). Unverified (audit): the zero-init cost and `[SkipLocalsInit]` (self-declared under .NET Standard 2.1, needs `unsafe`) are not mentioned.
  - Findings: A19-F10 (E1, E4), Z007-F01 (E4, E1), C12-F07 (E1; E4 via A15-F07); SkipLocalsInit part: audit claim, unverified
- L14 "or pools returned in `finally`/`using`" — **missing condition**
  - Fix: Same fix as knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md L6 (return in `finally` only when nothing can still hold the buffer); this line repeats that rule.
  - Findings: D04-F21 (E1)
- L15 "Cache `GetComponent`/`Camera.main`" — **missing condition**
  - Fix: Same fix as knowledge/csharp-rules/write-unity-api.md L3 (keep caching; refresh on scene loads or camera swaps).
  - Findings: B19-F16 (E4, E1), Z094-F05 (E5) (UNSAFE-39)
  - Conflict: same as write-unity-api.md L3 (audit "cached since 2020.2" versus B19-F16 per-access native lookup); settled by Z094-F05's player timings.
- L15 "NonAlloc physics" — **missing condition**
  - Fix: Same fix as knowledge/csharp-rules/write-unity-api.md L4 (3D only; Physics2D NonAlloc methods are obsolete, use the `ContactFilter2D` overloads).
  - Findings: B19-F19 (E4), B19-F17 (E4)
- L17 "With domain reload off (the Play default in Unity 6.6; version-dependent)" — **missing condition**
  - Fix: Same fix as knowledge/csharp-rules/static-reset-no-domain-reload.md L5.
  - Findings: A01-F21 (E1); new-versus-upgraded part: audit claim, unverified
- L20 "end each line with `<br/>` (IDE hovers merge plain line breaks)" — **wrong**
  - Fix: Unverified: documentation.md puts `<br/>` at the end of the line it ends, and its example's last summary line has none; say "end every line but the last with `<br/>`".
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class B): holds: documentation.md puts `<br/>` at the end of the line it ends and its example's last summary line has none (knowledge/csharp-rules/documentation.md L10 and its example, E1), so the rule text should read "end every line but the last with `<br/>`".
- L21 "`in` for structs over 16 B, `readonly struct`" — **missing backend split**
  - Fix: Same fix as knowledge/csharp-rules/write-data-types.md L3; this line repeats that rule.
  - Findings: Z162-F03 (E4), Z162-F04 (E1, E4), D08-F03 (E4)
- L— — **gap**
  - Fix: Unverified: C# 9 `is null` / `is not null` also bypass `UnityEngine.Object`'s overloaded `==`; the liveness rule (L17) bans only `?.` and `??`.
  - Findings: none (audit claim, unverified)
  - Verify result (2026-12-18, class A): holds: `is null` and `is not null` bypass the overloaded `==` of `UnityEngine.Object` like `?.` and `??`, and run in under 1 ns against 4 to 8 ns for `== null` (C02-F34, Z094-F03, E4); the liveness rule bans only `?.` and `??`.

## Conflicts

Each conflict is also written on its entry. Open conflicts need the named check before the rule PR states the fact; settled ones are listed so the rule PR does not reopen them.

Open:
- Mechanism of slow ordinal string equality on Mono (`gc-allocation/strings.md` L12, `csharp-rules/write-zero-alloc-strings-closures-buffers.md` L3): F02-F02 (E4, E5) blames `Unsafe.ReadUnaligned`, which Mono splits into byte copies, M06-F07 the out-of-line `UIntPtr` operator calls (merged/strings-serialization.md STR-10). No rule change; settle by Mono's JIT output for `SpanHelpers.SequenceEqual`. The cost part is settled (see Settled).
- Burst optimization remarks (Gaps): H02-F01 says Burst has no remark switch; H03 says `--dump=IRPassAnalysis` shows pass remarks. Settle by compiling a non-vectorizing loop with that option in bcl 6000.6.11f1.
- `[SkipLocalsInit]` route (`compiler-runtime/function-pointers.md` L10 and the `runtime-compatibility.md` row): the audit and the 6000.6 Manual call suppressing `localsinit` unsupported; A02-F04, A15-F07 and Z007-F02 show a self-declared attribute compiles and works on IL2CPP and Mono x64. Not a fact conflict: Mark decides whether knowledge may recommend a route the Manual lists as unsupported.
- IL2CPP span indexing, clang half (`compiler-runtime/bounds-check-elimination.md` L14, `compiler-runtime/unsafe.md` L33, L22 at 59c7426): A08-F03 and D08-F06 say the indexer runs the C# body with a generic-context lookup; Z040-F03 (E5, E4) shows an il2cpp intrinsic timed equal to arrays in a linked MSVC build and says A08's probe ran without UnityLinker. The MSVC half is settled (see Settled in `merged/loops.md`, V07-F01); il2cpp emits the same C++ helper on every target, but no clang machine code was built. Settle by reading the span loop's machine code from a linked 6.6 player build on clang (merged/loops.md LOOPS-02). Recorded before V07 (other shapes): V05-F14 (E5, Windows x64 players, summing 1,048,576 ints, loop locals copied from the closure) timed `Span<int>` over the array at 348 against 687 µs per pass for the `int[]` loop on IL2CPP Master and 876 against 738 µs on Mono (1.19x, against the "about 1.5 times" of Z040-F03's loop shape); V06-F08 (E4, MSVC 14.52 Master and Release player builds) saw `il2cpp_span_get_item` compile to a plain load for a constant-data `ReadOnlySpan<byte>` indexed provably in range (no loop); clang builds still not read.

Settled (an E4 or E5 finding outranks an unverified audit claim; keep the finding's version):
- Collections safety checks in players (`jobs-burst-dots/job-rules-and-scaling.md` L12, `jobs-burst-dots/job-system.md` L32): no 6.6 player build, Development included, defines `ENABLE_UNITY_COLLECTIONS_CHECKS` (Z001-F03, E4). A Development-player leak probe would add runtime confirmation.
- `sealed` and exact-type devirtualization (`compiler-runtime/devirtualization.md` L3, `design/patterns-branching.md` L12, `design/solid.md` L—, `memory-layout/data-oriented-pipeline.md` L27): `sealed` alone gives no direct call on 6.6 IL2CPP or Mono (A08-F08, K04-F17, Z011-F01, F03-F01, F05-F03, E4). Recheck after Unity upgrades.
- Physics2D NonAlloc (`workflows/zero-gc-plan.md` L18): the methods exist but are obsolete and hidden (B19-F19, E4).
- Frozen collections (`algorithms/collection-internals.md` L10): referenced by default from Unity 6.5, no NuGet package needed (A02-F11, E4).
- `List<T>.Sort(Comparison<T>)` allocation (`gc-allocation/closures-delegates.md` L6): the audit said Unity wraps the delegate in a new comparer per call; the `Comparison<T>` overloads use the delegate as is and allocate nothing with a cached delegate, and the parameterless and `IComparer<T>` overloads are the ones that allocate (E03-F02, E4; F01-F07, E5); V03-F07 (E5) probed `List<T>.Sort(Comparison<T>)` on its own in Windows x64 players: 0 B per call with a cached delegate.
- `Camera.main` cost (`csharp-rules/write-unity-api.md` L3, `rules/unity-csharp-core.md` L15): the audit said it is cached internally since 2020.2; in 6.6 each access is a native `FindMainCamera` call (B19-F16, E4) costing about 20-50 ns in Mono and IL2CPP release players (Z094-F05, E5): cache it per object or per loop, not for one read per frame.
- Sticky-mark partial collections (`memory-layout/cost-model.md` L19, also L10, L11): D20-F02 holds in Mono and IL2CPP Windows x64 players with Incremental GC on (V01-F02, E5): objects that died after surviving a collection were reclaimed only at collection numbers 20 apart, young ones at the next cycle; C11-F01 and the Manual hold for Incremental GC off. The growth-triggered full cycle is not probed.
- `class Point` size (`memory-layout/cost-model.md` L12): 32 B on Windows Mono and IL2CPP players (V01-F04, E5), so L08-F03's size-class rule holds without the pad; IL2CPP's pad shows on a bare `object` (32 B against Mono's 16 B).
- Ordinal string equality cost (`gc-allocation/strings.md` L12, `csharp-rules/write-zero-alloc-strings-closures-buffers.md` L3, `span-simd-concurrency/string-parsing.md` L5): E01-F10 (from source) calls Unity's ordinal equality reasonable; M06-F07 measured it slow on x64 Mono. Settled per backend by V02-F05 (E5, Windows x64 players): on Mono M06-F07 holds (`==` 49 ns at 9 chars and 253 ns at 65 against 12 and 22 ns for the length test plus `CompareOrdinal`), on IL2CPP `==` is fast (2.5-15 ns at 9-100 chars) and the `CompareOrdinal` form slower up to 23 chars, so that advice is Mono-only. ARM64 is untimed (hardware-limited); the Mono mechanism stays open (see Open).
- `RegexOptions.Compiled` on Mono (`unity-api/code-hygiene-logging-async.md` L10, formerly `unity-api/code-hygiene.md` L21): E03-F16 holds (V02-F11, E5, E4 reflection): without `MONO_REGEX_COMPILED_ENABLE` Mono players and the Editor create no compiled runner and match at interpreter speed; with it Mono compiles (210 µs and 38 KB per construction, matching 1.5x faster), which is what E05-F16 and C12-F11 describe; IL2CPP ignores the option even with the variable.
- Hand loops versus BCL span helpers on IL2CPP (`workflows/perf-review-method.md` L63, also `span-simd-concurrency/simd.md` L25): the SWAR first-and-last filter beat span `IndexOf(span)` over bytes 2.3x on 64 KB in IL2CPP as in Mono Windows x64 players (V02-F07, E5); Z131-F05 (E5) had settled Mono x64. The hand loop did not lose on either backend; all methods tie on short haystacks or early hits.
- MasterMemory setup on IL2CPP (`zero-gc/library-selection-more.md` L10): the J05 line in HANDOFF said v4 needs MessagePack `DefaultAot` plus `[MessagePackSerializable]` roots; Z483-F09 said 4.0.0 defaults to `DefaultAot` and needs no setup. Z483-F09 holds: a MasterMemory 4.0.0 table on MessagePack 4.0.0 built, loaded and looked up in an IL2CPP Master Windows x64 player with no resolver setup, no extra roots and no `link.xml` (V04-F04, E5; Minimal stripping, Medium and High not tried).

Settled in `merged/loops.md` and `merged/numerics.md` (finding against finding, by a condition or by generated code; each entry uses the settled version):
- NDK clang vectorizing a plain array loop (`compiler-runtime/bounds-check-elimination.md` L19): K08-F01 holds only at `-O2` without LTO or with full LTO, not in Android Master ThinLTO or Release (Z341-F02).
- IL2CPP span indexing on MSVC (`compiler-runtime/bounds-check-elimination.md` L14, `compiler-runtime/unsafe.md` L33; open until 2026-12-18; the clang half stays in Open): Z040-F03 holds and A08-F03 and D08-F06 do not for a 6.6 player build: in Windows x64 Master and Release builds (MSVC 14.52) span indexing is the inline, always-checked `il2cpp_span_get_item` (one unsigned compare, folded into the loop compare), costing 1.03x array indexing in IL2CPP Master, and `ArrayBoundsChecks` false does not reach it (V07-F01, E4/E5; LOOPS-02, LOOPS-03).
- Jagged against flat arrays (`memory-layout/hotpath-structure.md` L5; open until 2026-12-18): D01-F18 (flatten only) holds for short rows, K08-F04 and N02-F15 (jagged or flat) for long rows: with the row in a local, jagged was within 4% of flat on IL2CPP Master and Release and faster on Mono for rows of 16 to 64 elements, 14-21% slower with 8-element rows (V07-F04, E5; LOOPS-07).
- `List<T>.Count` caching (`algorithms/collection-internals.md` L9; open until 2026-12-18): K04-F05's advice holds as a small gain: il2cpp copies `get_Count` inline, and caching it gained 5% on Mono, 11% in IL2CPP Master and 4% in IL2CPP Release, Windows x64 (V07-F02, E4/E5; LOOPS-05); caching saves one field load and compare per element.
- Burst splitting integer reductions (`span-simd-concurrency/simd.md` L33): I01-F08 holds only for loops Burst vectorizes (Z326-F08).
- Mono float32 mode (`networking/latency-prediction.md` L20; open until 2026-12-18, settled by Mark 2026-12-18 on the named check): A07-F04 (E4, `-O=-float32` in the 6000.6.11f1 binaries) and K10-F02 (E3) hold and A16-F19 does not: V07-F05 (E4, Windows x64 Mono player JIT machine code) shows a one-accumulator `float` sum loop converting the accumulator to double (`cvtss2sd`), adding with `addsd` and converting back (`cvtsd2ss`) for every element. Why (likely Mono's `float32` option being off) is not isolated, and other float operations were not read (merged/numerics.md Conflicts).
- Float argmin in Burst (`compiler-runtime/branch-optimization.md` L7): I01-F24's block form stays scalar for floats; Z326-F03's value-plus-index form vectorizes and is faster (I01-F24's form stays the int alternative).
- Early-exit vectorization (`span-simd-concurrency/simd.md` L33, `jobs-burst-dots/burst.md` L3): H02-F05's "constant-size local buffers only" is refined by Z069-F02 (also `static readonly` arrays and `math.min`-capped buffers).
- IL2CPP float-to-int on ARM64 (Gaps entry "Float conversion and FMA differ per backend"): A16-F19's x86 emulation holds only for MSVC ARM64; clang ARM64 saturates (Z163-F04).
- `FloatPrecision.Low` scope (Gaps entry "Burst float mode and default targets"): only `sin`, `cos`, `pow`, `exp10` and `fmod` change (Z069-F06), not most transcendentals (B15-F08, I17-F03, I17-F07).
- Utf8Parser for floats (`span-simd-concurrency/string-parsing.md` L3): E08-F09's recommendation holds for speed only; Z131-F01 shows it is not correctly rounded.
- Default x64 Burst targets (Gaps entry "Burst float mode and default targets", `jobs-burst-dots/burst.md` L3, `span-simd-concurrency/simd.md` L33; open until 2026-12-17): B15-F05 and B01-F11 (E1, E4) follow the 6.6 Manual (SSE2 plus SSE4); Z059-F06 (E4) reads SSE2 plus AVX2 in the 6000.6.11f1 Editor IL. Settled by Z793-F05 (E4): a default 6000.6.11f1 Windows x64 player builds X64_SSE2 and AVX2, no X64_SSE4; projects with a saved `BurstAotSettings_<platform>.json` keep their selection (merged/numerics.md Conflicts).
- Double "R" round-trip failures (Gaps entry "Shortest round-trip float text", `span-simd-concurrency/string-parsing.md` L4; open until 2026-12-19): F02-F06 reported 6 per million in ±1000 with both Unity's and an exact parser; Z083 found 0 of 196,622 with Unity's parser and about 76 per million with exact parsers. Settled by V13-F03 (E5, E4): over the same inputs in Windows x64 Mono, IL2CPP Master and IL2CPP Release players (byte-identical text) double "R" failed for 3-4 per million in ±1000 with Unity's parser and about 90 per million with an exact parser, and both cited examples reproduced, so each finding was right about its own example; `"G17"` never failed (merged/numerics.md Conflicts, NUMERICS-38).

## Gaps: no file covers this

Errors and checks from `HANDOFF.md` that name no knowledge file and that no file section above absorbed. "Closest file" is where a rule PR would most likely put the fact; it is a suggestion, not a placement. New-rule facts in the HANDOFF entries that contradict no knowledge line (for example Z092 number formatting, Z326 Mathf and search costs, Z069 vectorizer limits, Z131 Base64, Z040 string switch) are not repeated here; they stay in their findings for the rules phase.

- Sweep "unconstrained generic `Equals(T)`" (HANDOFF line 183) — **gap**
  - Fix: No knowledge file recommends unconstrained generic equality (grep for `Equals(T`, `IEquatable`, `EqualityComparer` finds only the enum-key note in `gc-allocation/boxing.md`, handled there). The rule itself is missing: an unconstrained generic `Equals(T)` boxes the argument for every value type, `int` included; add `where T : IEquatable<T>`. Closest file: `gc-allocation/boxing.md`.
  - Findings: K04-F03 (E4)
- Sweep "`new T()`, finalizers and leak tests" (HANDOFF line 241) — **gap**
  - Fix: No knowledge file covers these. `new T()` for a struct costs about 750-1,040 ns on IL2CPP (reflection call plus box) against about 0.6 ns on Mono; for a class 4-6x a direct `new` on both. A finalizable allocation costs 8-17x a plain one (about 3x even with `GC.SuppressFinalize` in the constructor); 100,000 live finalizable objects make a full collection about 3x slower, 100,000 `WeakReference`s 6-14x, incremental mode does not help. Boehm keeps dead and nulled locals alive on both backends, so `WeakReference`-based leak tests are unreliable. An undisposed `System.Threading.Timer` is never collected (static scheduler list). With Incremental GC on, a finalizable object that dies after surviving a collection is finalized only at the next full collection, 1-20 cycles later, and keeps its graph alive that long; a young one at the next cycle (Mono and IL2CPP players). Closest files: `gc-allocation/managed-allocation-checklist.md`, `measurement/memory-leak-snapshots.md`.
  - Findings: M05-F05 (E5, E4, E2), M05-F07 (E5, E2), M05-F08 (E5, E4, E2), M05-F12 (E5, E1), M05-F13 (E5, E1), L08-F11 (E1), V01-F07 (E5)
- IL2CPP clang store loops over managed arrays (HANDOFF line 221) — **gap**
  - Fix: Under IL2CPP's clang flags (`-fno-strict-aliasing`), a store loop over a managed array re-reads `Length` every iteration and does not vectorize; the same loop over `Span<T>` or a `fixed` pointer does. `fixed` on a null array is undefined behavior that clang deletes, so its player behavior is untested. Applies to clang targets (Android, iOS, Web), not MSVC (see `span-simd-concurrency/simd.md` for Z118-F04). Closest files: `compiler-runtime/bounds-check-elimination.md`, `span-simd-concurrency/simd.md`.
  - Findings: H01-F03 (E4)
- `Volatile` and `Interlocked` cost per backend (HANDOFF lines 225, 236, 251, 253, 269) — **gap**
  - Fix: No file gives the per-backend mapping. IL2CPP: `Volatile.*` and `Interlocked.CompareExchange`/`Exchange` inline; `Increment`, `Add`, `Read` and `Thread.Volatile*` are runtime calls; every volatile access carries a full fence, which on Windows x64 is a locked instruction called out of line in Release and inlined only in Master. Burst ARMV8A `Interlocked` uses `ldaxr`/`stlxr` with no `dmb`, so it is not a full fence. A misaligned `Interlocked` faults on ARM64 on both backends, except on LSE2 cores, where one inside a 16-byte block runs and one crossing a 16-byte boundary may fault or run (the Arm ARM leaves it CONSTRAINED UNPREDICTABLE; the fault Z163-F08 reports is QEMU's choice): align atomics naturally. Timed in IL2CPP Master (checked against origin/main at 3029854: no knowledge line gives a volatile cost): one thread on a `long` static in Windows x64 players, ns per operation Mono / IL2CPP Master: a `Volatile.Read` loop 0.279 / 5.42, `Volatile.Write(ref x, x + 1)` 1.83 / 5.45, `Interlocked.Increment` 5.35 / 5.52, so in Master a volatile access costs about one `Interlocked.Increment`, 19x a Mono `Volatile.Read`, and fenced volatile accesses to a shared line false-share like atomics (see "Small objects and statics share cache lines"). With the fence called out of line, IL2CPP x64 `Volatile.Read` and `Volatile.Write` cost 17.6 and 21.0 ns against 0.61 on Mono, 17-21x a plain read over four runs. Closest file: `span-simd-concurrency/concurrency-async.md` (its L12 entry covers only publication and ordering rules). Home (Mark 2026-12-18, V08 fold questions): `span-simd-concurrency/concurrency-async.md` (a companion topic if it is full).
  - Findings: F07-F01 (E4, E1), Z011-F05 (E1, E4, E2), Z011-F12 (E4), Z163-F07 (E1, E4), Z055-F06 (E2, E1, E4, E0), Z163-F08 (E1), refined by Z386-F05 (E1; E4 through Z163-F07), V08-F10 (E5, E4) for the Master timing (CONC-04, LAYOUT-20), J15-F06 (E5, E4) for the out-of-line fence cost (CONC-04)
- `ConcurrentDictionary` and timer costs in Unity's class library (HANDOFF lines 254, 256) — **gap**
  - Fix: No file covers them. `TryRemove` takes the stripe lock on a miss (guard with `TryGetValue`); struct value updates allocate a node; a capturing `GetOrAdd` lambda allocates 160-178 B per call, hits included (use the `TArg` overload with a static lambda); the factory can run several times per key under contention (use `Lazy<T>` when it must run once). `Task.Delay(1)` keeps the timer thread spinning and each timer firing re-sorts all live timers (24 ms per firing at 10,000). Closest files: `span-simd-concurrency/concurrency-async.md`, `unity-api/antipatterns-b18-b20.md` (B18 names `Task.Delay`).
  - Findings: Z031-F04 (E5, E4, E2), Z031-F05 (E5, E4, E2), Z031-F06 (E5, E4, E2), Z084-F04 (E4)
- P/Invoke marshaling and `CharSet.Auto` (HANDOFF lines 236, 251) — **gap**
  - Closed: applied in PR #49 (24762d8) as `compiler-runtime/function-pointers-interop.md` (Mark's placement, companion topic); origin/main at 24762d8 `knowledge/compiler-runtime/function-pointers-interop.md` L5 reads "**Marshaling differs per backend**: `CharSet.Auto` passes UTF-16 on every IL2CPP platform and UTF-8 on Mono outside Windows", so this gap needs no further change.
  - Fix: No file covers interop marshaling. `CharSet.Auto` passes UTF-16 on every IL2CPP platform and UTF-8 on Mono outside Windows (parameters, `char[]`, struct fields); a `LayoutKind.Auto` struct throws on every P/Invoke; IL2CPP marshals a plain array field in a struct as a COM SAFEARRAY, which fails outside Windows desktop; on Unity's Mono every native call goes through a non-inlined wrapper (6-9 ns) with no GC transition, so `[SuppressGCTransition]` does nothing. Call costs in Windows x64 players (6000.6.11f1), ns per call Mono / IL2CPP Master: non-inlined managed call 1.67 / 1.38, `[DllImport]` of a trivial C function 5.57 / 2.65, `delegate* unmanaged[Cdecl]` 5.63 / 1.65, `[DllImport("__Internal")]` to an IL2CPP C++ source plug-in 0.55 (inlined by MSVC link-time code generation); `Math.Sin` 15.4 / 8.26 against 8.2 for `sin` in a native loop, so on Mono the wrapper costs about as much as cheap work and batching pays more than on IL2CPP. A default `bool` return reads a 4-byte `BOOL` on IL2CPP, so a 1-byte native `bool` returning false read `true` 1,000 times of 1,000 (MSVC `setl al`, garbage above AL), while the Windows x64 Mono player reads the low byte only; declare `[return: MarshalAs(UnmanagedType.U1)]` or return `byte`/`int`. A default `char` parameter reaches native code truncated to 8 bits on IL2CPP only (0x141 arrives as 0x41): declare `CharSet.Unicode` or pass `ushort`. Mono copies a non-blittable array argument (`bool[]`, structs with `bool`) onto the calling thread's stack: at 1 MB of native copy on the main thread (1 MB reserve) it threw `StackOverflowException`, while IL2CPP copied 128 MB through the heap; pass blittable arrays or a `fixed` pointer. Home: `compiler-runtime/function-pointers.md`, or a companion topic if it is full (Mark 2026-12-18, V05 Gaps placement: state as measured on Windows x64 Mono and IL2CPP, Burst and ARM64 not measured); merged UNSAFE-26 to UNSAFE-30 proposed a new file `compiler-runtime/native-interop.md`.
  - Findings: Z011-F07 (E4), Z011-F09 (E4, E1), Z011-F10 (E4, E1), Z011-F06 (E4), Z011-F11 (E4, E1), Z016-F04 (E4, E5, E1), V05-F10 (E5, E4), V05-F11 (E5, E4), V05-F12 (E5) (UNSAFE-26, UNSAFE-28, UNSAFE-30)
- `GCHandle` and `ConditionalWeakTable` cost (HANDOFF lines 237, 238) — **gap**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 `knowledge/gc-allocation/managed-allocation-checklist.md` L12 reads "**`GCHandle` and weak references** (Mono x64 player runtime and Windows x64 IL2CPP players; Burst and ARM64 not measured)", so this gap needs no further change.
  - Fix: A strong (Normal or Pinned) `GCHandle.Target` is an inline load or store with no lock on both backends (about 1.5 ns get, 2.1 ns set, 15.5 ns set under incremental GC on the Mono player runtime; IL2CPP Windows x64 player: get 1.4-1.6 ns, set 3.0 ns, 9.8 ns with Incremental GC); weak handles take a lock (69-134 ns on the Mono player runtime; in Windows x64 players weak get 65-66 ns on Mono and 35-38 ns on IL2CPP, weak set 101-125 ns on Mono and 121-125 ns on IL2CPP, `WeakReference.Target` 67-68 and 36-37 ns). `ConditionalWeakTable` locks on every lookup (48 ns hit on Mono, 105 ns on IL2CPP, against about 24 ns for a `Dictionary`). The GCHandle fix of PR #2257 is backported to 6000.3 and 6000.7 but not 6000.6 (as of 2026-12-11). This corrects C11-F09 for strong handles. Home: `gc-allocation/managed-allocation-checklist.md`, or a companion topic if it is full (Mark 2026-12-18, V05 Gaps placement: state as measured on Windows x64 Mono and IL2CPP, Burst and ARM64 not measured).
  - Findings: Z007-F05 (E4, E1), C11-F09 (E1, E0; corrected by Z007-F05), Z010-F06 (E1, E5), A07-F22 (E3), V05-F07 (E5) (UNSAFE-23)
- Mono JIT facts used by inlining and static rules (HANDOFF line 238) — **gap**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 `knowledge/compiler-runtime/inlining-mono-il2cpp.md` L6 reads "but not for methods with exception handlers, virtual calls, `stackalloc`", `knowledge/compiler-runtime/inlining-mono-il2cpp.md` L8 reads "**`static readonly` on Mono**: the JIT folds `static readonly` fields of a `beforefieldinit` class" and `knowledge/compiler-runtime/il2cpp-check-stripping.md` L20 reads "On Mono a class with an explicit static constructor keeps an init check and an init-trampoline call at every access", so this gap needs no further change.
  - Fix: A method containing `stackalloc` never inlines on Mono, `[AggressiveInlining]` included. `static readonly` fields of a `beforefieldinit` class fold on Mono even before the class is initialized (the JIT runs the cctor at compile time); a class with an explicit static constructor gets an init check instead; AOT `--compile` never folds. In a Windows x64 Mono player that check stays inside loops on every static field access (an initialized-bit test plus an init-trampoline call): 1.57 against 1.13 ns per element for a `beforefieldinit` class in a 4,096-element loop. Closest files: `compiler-runtime/inlining.md`, `compiler-runtime/aot-prohibitions.md`. Home (Mark 2026-12-18, V06 fold questions: closest existing topics): `compiler-runtime/inlining.md` (the `stackalloc` part is already in its L13 entry; the `static readonly` folding goes there); the init check in loops goes with the static-fields part of the `compiler-runtime/il2cpp-check-stripping.md` gap entry, which states it.
  - Findings: Z007-F03 (E4, E1), Z007-F04 (E4, E1), V06-F07 (E4, E5) (COMP-32)
- Block copy and clear costs (HANDOFF line 240) — **gap**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 `knowledge/memory-layout/advanced-allocation.md` L7 reads "**Small block copies and clears** (Mono x64 player runtime and Windows x64 IL2CPP Master players, 6000.6.11f1; Burst and ARM64 not measured)", so this gap needs no further change.
  - Fix: On x64 Mono, `Span<T>.Clear` uses native memset from 512 B; `Unsafe.InitBlock` is a managed 4-byte loop (295 ns per 4 KB); for 16-64 B a struct-typed pointer copy is 6-40x faster than `Unsafe.CopyBlock`, `Buffer.MemoryCopy` or `Span.CopyTo`. On IL2CPP (Windows x64 Master player, MSVC 14.52) constant-size `Unsafe.CopyBlock` and `InitBlock` up to 64 B compile to inline SSE moves and cost the same as a struct assignment (1.10 and 1.59 ns for a 16- and 64-byte copy, loop of 0.69 ns included), and from 512 B they call `memcpy`/`memset` (4 KB copy 37.9 ns, clear 36.2 ns); `Buffer.MemoryCopy`, `Span<byte>.CopyTo` and `Span<byte>.Clear` stay calls (4-12 ns at 16-64 B), and `Span.Clear` keeps its step (511 B 18.4 ns, 512 B 6.65 ns). So the small-block advice (struct assignment, or constant-size `CopyBlock`) holds on both backends; other C++ compilers may expand other sizes. Burst not measured. Home: `memory-layout/advanced-allocation.md`, or a companion topic if it is full (Mark 2026-12-18, V05 Gaps placement: state as measured on Windows x64 Mono and IL2CPP, Burst and ARM64 not measured).
  - Findings: Z016-F06 (E5, E1), A19-F06 (E1), V05-F06 (E5, E4) (UNSAFE-19)
- Native allocator in players (HANDOFF line 251) — **gap**
  - Fix: Unity 6.6 players ship mimalloc 3.3. A free from another thread is one atomic push; the memory is reused only when the owning thread allocates again in that size class, so "threads allocate and free without shared locks" (A01-F35) is incomplete: cross-thread frees can hold memory until the owner allocates. In 6.6 Windows x64 players (no Burst) a 256 B allocation cost about 15-31 ns with C# `Allocator.Temp` (no extra cost past the 4 MB main-thread or 256 KB job block; the allocator stats showed no overflow), 23-40 ns with Persistent and about 140 ns with TempJob, so the 2019 Temp-overflow figures do not hold; where C# Temp overflows stays open. Closest file: `memory-layout/cost-model.md`.
  - Findings: Z011-F08 (E4, E1), A01-F35 (E1; refined by Z011-F08), V01-F08 (E5, E4)
- Measuring the GC in the Editor and by counters (HANDOFF lines 237, 275) — **gap**
  - Fix: Editor scripts run in Mono's "Unity Child Domain", where every object holding a reference is scanned conservatively (mark about 2.5x longer), so GC retention and mark time measured in the Editor do not carry over to players. `GC.GetTotalMemory` and the used-heap counters move in 4 KB block steps and miss reuse of freed slots (corrects D20-F04). Under incremental GC, `MONO_LOG_MASK=gc` logs only stop-the-world collections while `GC.CollectionCount` counts incremental cycles too. Closest file: `measurement/measurement-traps.md`.
  - Findings: Z010-F02 (E1, E4, E5), Z010-F03 (E1, E4), Z118-F10 (E4, E2)
- Burst float mode and default targets (HANDOFF lines 252, 255) — **gap**
  - Fix: Float mode belongs to the entry point: a Deterministic helper called from Burst code in another mode compiles in the caller's mode without a warning; under Deterministic, `FloatPrecision.Low` is ignored. `FloatPrecision.Low` changes only `sin`, `cos`, `pow`, `exp10` and `fmod` (Low `fmod` is wrong once |x/y| reaches 2^31; Low `pow` drops NaN and infinity rules). A 6000.6.11f1 project with default settings builds X64_SSE2 and AVX2 Burst code, not the Manual's SSE2 + SSE4 (Editor IL and a built player agree; a saved `BurstAotSettings_<platform>.json` keeps its selection). Closest file: `jobs-burst-dots/burst.md` (its gap entry lists FloatMode/FloatPrecision as missing).
  - Findings: Z059-F03 (E4), Z059-F04 (E4), Z069-F06 (E4, E1), Z059-F06 (E4, E1), Z793-F05 (E4, E1)
  - Conflict: B15-F05 (E1 from the Manual, E4 for the per-target code) gives SSE2 plus SSE4 as the default x64 targets; Z059-F06 reads SSE2 plus AVX2 in the 6000.6.11f1 Editor IL. Settled by Z793-F05 (E4): a default 6000.6.11f1 Windows x64 player's `lib_burst_generated.txt` lists X64_SSE2 and AVX2 only.
- Float conversion and FMA differ per backend (HANDOFF line 269) — **gap**
  - Fix: `(uint)` of a negative float is 0 on ARM64 IL2CPP (saturating `fcvtzu`) and wraps on x64; IL2CPP ARM64 does not fuse multiply-add, Burst fuses only under `FloatMode.Fast`. Matters for cross-platform determinism. Closest file: `networking/latency-prediction.md` (its Determinism section; its L20 entry points here); research/merged/numerics.md proposes a new numerics file.
  - Findings: Z163-F04 (E2, E4, E1)
- Small objects and statics share cache lines (HANDOFF lines 270, 262) — **gap**
  - Fix: Unity's Boehm heap hands out small objects 32 bytes apart, also when two threads allocate at the same moment, so allocating counters as separate objects does not separate their cache lines (Toub's .NET fix does not carry over). Mono and IL2CPP keep a class's statics in one small block next to other runtime allocations, so a static written by one thread can false-share. Timed for statics (checked against origin/main at 3029854: false-sharing.md has no line on objects or statics), Windows x64 Mono and IL2CPP Master players, two threads on different physical cores, ns per contended operation: two `Interlocked` counters in one class 27.1 (Mono) and 30.2 (IL2CPP) against 5.32 and 5.39 in separate holder classes whose static is a padded explicit-layout struct (size 128, value at offset 64); IL2CPP places the static blocks of small classes 16 bytes apart in one line, so separate unpadded holder classes cost as much as one class (30.3), while Mono's separate classes happened to land on separate lines (5.32; placement not guaranteed). On IL2CPP `Volatile.Write` and `Volatile.Read` plus a store false-share too (29.7-32.2 against 5.39-5.40 padded), on Mono they do not (about 2.0 in every layout). A `Volatile.Read` loop beside a contended counter in the same class slowed 5.3x on Mono and 3.8x on IL2CPP. Pad explicitly: one holder class per written static, its static the padded struct. Closest file: `memory-layout/false-sharing.md`. Home (Mark 2026-12-18, V08 fold questions): `memory-layout/false-sharing.md`, with its L3 cost stated per case (instance slots, statics).
  - Findings: Z083-F04 (E4, E2, E0), Z326-F09 (E4, E2), V08-F10 (E5, E4) (LAYOUT-20)
- Pre-JIT warm-up does nothing (HANDOFF line 273) — **gap**
  - Fix: `RuntimeHelpers.PrepareMethod` is an empty stub in both Unity class libraries. To warm up Mono, call the method, or call `MethodHandle.GetFunctionPointer()` behind `#if ENABLE_MONO`. Closest file: `measurement/measurement-traps.md` (warm-up) or `compiler-runtime/il2cpp-compile-time.md`.
  - Findings: Z083-F08 (E2, E4, E5)
- Exception cost per backend (HANDOFF line 275) — **gap**
  - Fix: A throw caught one frame up costs about 5.4-7.4 µs on x64 IL2CPP plus about 0.3 µs per extra frame, and 3.5-4.6 µs plus 1.2-1.8 µs per frame on Mono. A cached exception object keeps a stale stack trace on IL2CPP. Closest file: `csharp-rules/csharp-language-rules.md` (rule 6, try/catch).
  - Findings: Z118-F05 (E5, E4, E2)
- Shortest round-trip float text (HANDOFF line 270) — **gap**
  - Fix: Unity's float and double `ToString` does not print shortest round-trip text: double "R" prints 17 digits where 16 suffice for 39-57% of values, float "R" 9 where 8 suffice for 49-58%. No file covers float text output for save or network formats.
  - Findings: Z083-F01 (E1, E5)
  - Conflict (settled 2026-12-19, V13-F03 (E5, E4)): F02-F06 says double "R" fails to round-trip for 6 per million in ±1000 with both Unity's parser and an exact one; Z083 found Unity's parser never failed (0 of 196,622) and exact parsers failed about 76 per million. F02 gives no bit pattern; settle by rerunning both probes on the same inputs and recording the failing bit patterns. Rerun in Windows x64 Mono, IL2CPP Master and IL2CPP Release players with the failing bit patterns logged: double "R" failed for 3-4 per million in ±1000 with Unity's parser and about 90 per million with an exact parser (2 and 130 of 200,000 random bit patterns); F02-F06's example (`40847DA401177B48`) fails with both parsers and Z083-F01's (`C08F0FB4620F9F68`) only with the exact one, so each finding was right about its own example; `"G17"`, float "R" and `"G9"` never failed. Doubles need `"G17"` for any round trip.
- Burst optimization remarks (HANDOFF line 250) — **gap**
  - Fix: No file says how to see why Burst did not vectorize or inline. Agreed so far: Burst exposes none of LLVM's vectorizer controls; its decisions can be read from block labels and loop metadata in the generated IR. For IL2CPP C++, `-Rpass` flags go through il2cpp's `--compiler-flags`, and with ThinLTO the vectorizer runs at link time. On Windows, MSVC remarks work only without `/GL`: in an IL2CPP Windows x64 Release build `PlayerSettings.SetAdditionalIl2CppArgs("--compiler-flags=\"/Qvec-report:2\"")` writes C5001 (vectorized) and C5002 (not vectorized, with a reason code) lines with the generated .cpp file and line into the Editor log, most of them from libil2cpp and the class libraries, so filter by the method's line range; Master (`/GL`) prints none. Closest file: `jobs-burst-dots/burst.md`.
  - Findings: H02-F01 (E1, E4), H03-F01 (E1, E4), H01-F09 (E4, E1), V06-F02 (E4) and Z341-F03 (E4, E2, E1) for MSVC (COMP-17)
  - Conflict: H02-F01 says Burst has no optimization-remark switch; H03 says `--dump=IRPassAnalysis` shows pass remarks. Settle by compiling one non-vectorizing loop with that dump option in bcl 6000.6.11f1 and checking whether vectorizer remarks appear.
- Managed stripping and very large generic libraries (HANDOFF line 281) — **gap**
  - Fix: Managed Stripping Level Minimal leaves plugin DLLs unstripped. A very large generic library then makes IL2CPP builds impractical (LinqAF's 26 MB DLL: il2cpp.exe reached 24 GB with no output); Conservative stripped it to 13 KB. Check plugin DLL size and the stripping level before adopting a generic-heavy library. Closest files: `compiler-runtime/il2cpp-compile-time.md`, `zero-gc/library-selection.md`.
  - Findings: Z771-F06 (E5, E4)
- Division cost on Apple cores (HANDOFF Z790 entry) — **gap**
  - Fix: No file covers division cost per core, and G04-F09's x86 rules (keep run-time-divisor division in `int`, not `long`; a float divide costs 6-19 multiplies) do not transfer to Apple cores. Firestorm (P core): `sdiv`/`udiv` 7-9 cycles at one per 2 cycles, 64-bit about as fast as 32-bit; a vector float divide 8 cycles at one per cycle, so hoisting `1f / d` saves less than on Skylake, and an estimate-plus-Newton reciprocal (`frecpe` plus two `frecps` steps) is slower in latency than one `fdiv`. Icestorm (E core): integer division is not pipelined, up to 21 cycles for 64-bit slow cases, so a hash `% length` in a job is several times dearer there; power-of-two masks stay the portable fix. Hardware tables, not measured in Unity. Closest: research/merged/numerics.md NUMERICS-24 (states the Skylake 4-14x gap without this condition) and NUMERICS-33 (reciprocal estimates), both proposing new files.
  - Findings: Z790-F02 (E1), G04-F09 (E1, E4; holds for x86 cores)
- Content hashing per backend (merged ALGO-12, probe batch V03) — **gap**
  - Closed: applied in PR #48 (49c1d84) as `algorithms/content-hashing.md`; origin/main at 24762d8 `knowledge/algorithms/content-hashing.md` L5 reads "**`UnityEngine.Hash128`** (SpookyHash V2): every buffer overload of `Compute`/`Append` is a native engine call, so call it once over a contiguous buffer, through the pointer overload.", so this gap needs no further change.
  - Fix: Checked against origin/main at ea77fae: no knowledge line covers content hashes of byte buffers (asset or save checksums, cache keys, message IDs); merged/algorithms-collections.md ALGO-12 proposes a new file; home: new topic `algorithms/content-hashing.md` (Mark 2026-12-18, V04 fold placement). Measured in Windows x64 players: one `Hash128.Compute(void*, 4096)` took 0.33 µs on Mono and IL2CPP Master, the same 4 KB in 16-256-byte `Append` chunks 2.5-19x as long and per `int` 33-160x, and `Compute(byte[])` 1.6-1.8x the pointer form, so call it once over a contiguous buffer through the pointer overload; inside Burst jobs Collections `xxHash3.Hash64` was 1.4-1.6x faster than an XXH64 pointer port for 64-byte and 4 KB keys and 6-10% slower for 4- and 16-byte keys. The managed-code choice per backend (XXH64 by pointer; `System.IO.Hashing` and managed `xxHash3` slow) is in ALGO-12.
  - Findings: V03-F05 (E5), V03-F06 (E5), J15-F04 (E5, E4), J15-F05 (E4) (ALGO-12)
- FlatSharp deserialization modes and `UnityNativeArray` vectors (merged STR-31, probe batch V04) — **gap**
  - Closed: applied in PR #48 (49c1d84) in the companion topic `zero-gc/serialization-packets-libraries.md` (Mark accepted the split); origin/main at 24762d8 `knowledge/zero-gc/serialization-packets-libraries.md` L5 reads "**FlatSharp** (7.9.0): run its compiler outside Unity and commit the generated C#" and `knowledge/zero-gc/serialization-packets-libraries.md` L6 reads "**FlatSharp `UnityNativeArray` vectors** need a pinned input and a shim", so this gap needs no further change.
  - Fix: Checked against origin/main at 59c7426: no knowledge line names FlatSharp. FlatSharp 7.9.0 (compiler run outside Unity, generated C# committed, netstandard2.1 runtime) compiled in the 6.6 Editor and both players. In Mono and IL2CPP Master Windows x64 players (64-entity message): for one pass over every field Lazy was fastest (Greedy took 1.3x as long on Mono and 1.75x on IL2CPP, Progressive 1.5x and 2.3x); Progressive beat Lazy on repeated reads of part of a message only on Mono (1.5x; on IL2CPP Lazy was 1.2x faster); Greedy paid off only from about the second full read of the same parsed message. A Lazy scalar read cost 66 ns on Mono and 7.6 ns on IL2CPP, against 1.7-3.0 ns for a field Progressive or Greedy has cached. The `UnityNativeArray` vector needs a shim for the missing `NativeArrayUnsafeUtilityEx` (over `NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray`) and a pinned input; Lazy then aliases the input, while Greedy, and any copy of a parsed object, allocates one `Allocator.Persistent` NativeArray per vector that leaks (112 B each) unless disposed. Lazy and Progressive throw on truncated input at field access, Greedy at parse, so parse untrusted input with Greedy. Home: `zero-gc/serialization-packets.md` (§5) (Mark 2026-12-18, V04 fold placement); merged STR-32 proposed a new file `zero-gc/serialization-formats.md` for STR-29 to STR-31.
  - Findings: V04-F02 (E5, E4), J05-F18 (E1), J05-F19 (E1), J05-F20 (E1, E4) (STR-31)
- protobuf-net on IL2CPP (merged COMPAT-26, probe batch V04) — **gap**
  - Closed: applied in PR #48 (49c1d84) in the companion topic `zero-gc/serialization-packets-libraries.md` (Mark accepted the split); origin/main at 24762d8 `knowledge/zero-gc/serialization-packets-libraries.md` L7 reads "**protobuf-net on IL2CPP** (3.4.51 runtime model; its build-time generator cannot run at C# 9)" and `knowledge/zero-gc/serialization-packets-libraries.md` L8 reads "do not ship a newer Immutable DLL: it is ignored", so this gap needs no further change.
  - Fix: Checked against origin/main at 59c7426: knowledge names protobuf-net only as a format MemoryPack replaces (`zero-gc/library-selection.md` L9) and has no rule for using it in Unity. protobuf-net 3.4.51's build-time generator cannot run at C# 9, so Unity gets the runtime model. In an IL2CPP Master Windows x64 player (6000.6.11f1, Minimal stripping) that model threw `NotSupportedException` (`RuntimeParameterInfo::GetTypeModifiers`) at the first `Serialize` of a contract with a `List<T>` member (`List<int>` and `List<message>` tried) and afterwards wrote the message without that member and without throwing (a 64-item list message became 5 bytes against 1,918 on Mono; read back, the list was null), so a caught failure becomes silent data loss; int fields and properties, nested messages, arrays of messages and Immutable collections round-tripped, and Mono passed every shape. On IL2CPP use arrays or hand-written `ISerializer<T>` code, or test every contract shape in an IL2CPP player. Its System.Collections.Immutable 10.0.0.0 reference binds to Unity's 8.0.0.0 in the Editor and both players with no message (Assembly Version Validation off, the project default), and a 10.0.13 copy is ignored, so do not ship one. Home: `zero-gc/serialization-packets.md` (Mark 2026-12-18, V04 fold placement); merged COMPAT-26 proposed a new file `packages/third-party-compat.md`. V04's open point (does the first call throw?) is settled: in a fresh IL2CPP Master player process the first `Serialize` of such a contract throws with 0 bytes written and later calls write the message without the list (5 bytes for the 64-item message, 0 bytes for a list-only contract; 5 of 5 runs), so the failure shows once per process and the loss is silent once that exception is caught. origin/main at 49c1d84 `zero-gc/serialization-packets-libraries.md` L7 (added in PR #48) reads "a contract with a `List<T>` member throws `NotSupportedException` at the first `Serialize`, and later calls write the message without that member and without throwing", which holds.
  - Findings: V04-F03 (E5), V06-F13 (E5), J05-F15 (E1, E4), J05-F21 (E5) (COMPAT-26)
- Small lookup tables on IL2CPP (merged COMP-35, probe batch V06) — **gap**
  - Closed: applied in PR #49 (24762d8); origin/main at 24762d8 `knowledge/compiler-runtime/il2cpp-check-stripping.md` L21 reads "**Small lookup tables**: a `static readonly byte[]` table lookup carries a method-metadata test, a class-init test and a null and a bounds check", so this gap needs no further change.
  - Fix: Checked against origin/main at 49c1d84: no knowledge line gives the cost of a small lookup table on IL2CPP. A `static readonly byte[]` table lookup carries a method-metadata test, a class-init test and a null and a bounds check (35 instructions in a Windows x64 IL2CPP Master player, MSVC 14.52); a `static ReadOnlySpan<byte> T => new byte[] { ... }` property has no null or bounds check when the index is provably below the constant length, but a class-init test of its declaring class (here one with a static constructor) plus a metadata test for the data blob, and was still slower; an arithmetic form has no tests. De Bruijn trailing-zero lookup, ns per call Mono / IL2CPP Master (Windows x64 players): array 2.26 / 2.54, span property 13.1 / 3.10, SWAR arithmetic 2.81 / 2.27. So on IL2CPP prefer the arithmetic form (or Burst) for hot bit tricks; on Mono the array table was fastest and the span property about 6 times slower. Which test costs the span form its time was not isolated. Closest files: `compiler-runtime/il2cpp-check-stripping.md`, `compiler-runtime/unsafe.md`. Home (Mark 2026-12-18, V06 fold questions: closest existing topic): `compiler-runtime/il2cpp-check-stripping.md` (its checks are the cost; `unsafe.md` is near the 3,584 B limit).
  - Findings: V06-F08 (E4, E5), I15-F10 (E4) (COMP-35)
- Division and modulo in managed loops (merged LOOPS-19, probe batch V07) — **gap**
  - Fix: Checked against origin/main at 24762d8: no knowledge line covers division or modulo in loops (merged/loops.md LOOPS-19 proposes knowledge/compiler-runtime/loop-optimization.md). In Windows x64 players (4,096 `int`s, divisors and moduli as run-time arguments unless stated; Mono, IL2CPP Master and IL2CPP Release alike unless stated) a run-time `%` or `/` per element is a hardware divide: ring index `(idx + 1) % n` 7.1-7.2 ns per element, `int / d` 2.8 ns, `long / d` 8.3-8.5 ns. The compare-and-reset wrap `idx++; if (idx == n) idx = 0;` ran 5.5-8.4x faster (0.853 ns on Mono, 1.28 ns on IL2CPP, where MSVC turns it into a `cmov` chain), a conditional-subtract modular sum 3.4-6.5x and a `long` accumulator reduced once after the loop 10-16x. Constant 32-bit divisors become multiply and shift on both backends (`int / 1000` 1.1-1.2 ns), but Mono's JIT leaves a 64-bit constant divisor as a hardware divide (`long / 1000` 8.47 ns on Mono against 1.05 ns on IL2CPP). Haswell-E divider; newer cores divide faster, so the ratios shrink there. Closest: the proposed loop-optimization.md; the Gaps entry "Division cost on Apple cores" gives the per-core hardware side. Home (Mark 2026-12-18, V07 fold questions): `compiler-runtime/optimization-ladder.md`, with the loop transforms of its gap entry (a companion topic if it is full).
  - Findings: V07-F07 (E5, E4) (LOOPS-19)
- Power-of-two distances between buffers and strides (merged LAYOUT-18, probe batch V08) — **gap**
  - Fix: Checked against origin/main at 3029854: no knowledge line covers 4K aliasing or cache-set conflicts from power-of-two strides (merged/memory-layout.md LAYOUT-18 proposes knowledge/memory-layout/alignment-and-cache-sets.md; closest existing line `memory-layout/hotpath-structure.md` L5, for the row width of a flattened 2D array walked by column). Measured in Windows x64 Mono and IL2CPP Master players on an i7-5930K (Haswell-E; 32 KB L1D, 256 KB L2): Unity's allocators put equal-size buffers at equal offsets modulo 4 KB (`float[1024]` arrays all at offset 32, 8 KB apart; `UnsafeUtility.Malloc(4096)` and `NativeArray` Persistent and Temp at offset 0, 4 KB apart; TempJob not), but a forward `dst[i] = f(src[i])` loop paid 4K aliasing only when the destination sat 4-16 bytes after the source modulo 4 KB (12-14% slower on Mono, 12-20% on IL2CPP), not at equal offsets and not at 64 bytes or more: a cache-line offset guards against small offsets, and equal offsets cost nothing in that loop shape (read-two-write-one, backward and Burst loops not timed). Haswell (4 KB period) joins the 4K-aliasing cores G04-F07 names. Power-of-two strides cost while the touched lines would fit a cache level: incrementing every 256th against every 257th `int` cost 3.4-4x over 512 lines (32 KB), 1.8x over 2,048 lines (128 KB) and nothing over 8,160 lines (past L2 either way); binary search over 2^20 elements cost 1.10-1.15x 2^20 + 123 (the book's 10x and 1.2x are Zen 2, 512 KB L2). So pad row and chunk strides walked across rows when the touched lines fit L1 or L2. Home (Mark 2026-12-18, V08 fold questions: closest existing): `memory-layout/hotpath-structure.md` L5.
  - Findings: V08-F06 (E5) (LAYOUT-18); G04-F07 (E1) for the cores and periods, I01-F13 (E2) for the book's Zen 2 figures
- Array copy, clear and fill APIs per backend (merged LAYOUT-23 and LAYOUT-24, probe batch V08) — **gap**
  - Fix: Checked against origin/main at 3029854: no knowledge line compares `Array.Copy`, `Span<T>.CopyTo`, `Buffer.BlockCopy`, `Array.Clear`, span `Clear`, span `Fill` and `Array.Fill` for arrays (`memory-layout/advanced-allocation.md` L7 covers 16-64 B block copies and says to clear with `Span<T>.Clear`; merged/memory-layout.md LAYOUT-23 and LAYOUT-24 propose knowledge/memory-layout/copy-clear-fill.md). `int[]` in Windows x64 Mono and IL2CPP Master players: every built-in copy beat a `for` loop 1.6-15x from 256 elements, but at 16 elements a loop beat every API on Mono (0.96 against 1.6-2.4 ns per element; fixed costs about 26-39 ns per call on Mono, 10-18 ns on IL2CPP). For disjoint copies prefer `Span<T>.CopyTo` (or `Buffer.BlockCopy` for primitives): `Array.Copy` cost 1.5-3x them on Mono at 256-65,536 elements (Mono's disjoint blittable `Array.Copy` takes an aligned word loop) and 1.5-1.8x on IL2CPP up to 256 elements (the same from 4,096); overlapping shifts cost the same through all three. Clear with span `Clear()`: it beat `Array.Clear(a, 0, n)` at every size on Mono (1.3x at 16, 3.6x at 4,096 elements), equalled it on IL2CPP from 256 elements and beat `Fill(0)` from 256 elements (3-10x Mono, 1.4-4.2x IL2CPP); below about 16 elements a hand loop (Mono) or span `Fill(0)` (IL2CPP, 3.2x faster than span `Clear`) was fastest. Fill with span `Fill` (1.4-1.5x `Array.Fill` on Mono from 256 elements, 1.1-2x on IL2CPP); `Array.Fill` is a checked loop and was no faster than a hand loop on Mono. IL2CPP Release and reference-type arrays not timed. Home (Mark 2026-12-18, V08 fold questions: closest existing): `memory-layout/advanced-allocation.md`.
  - Findings: V08-F08 (E5), V08-F09 (E5) (LAYOUT-23, LAYOUT-24); F03-F05 (E5, E4) for Mono's word loop, E04-F17 (E4, E2) for `Array.Fill` and span `Clear`
- Subnormal floats in decaying loops (merged NUMERICS-32, probe batch V13) — **gap**
  - Home (Mark, 2026-12-19): `knowledge/networking/float-determinism.md`, the closest existing topic, not a new `jobs-burst-dots/burst-float-modes.md`.
  - Fix: Checked against origin/main at 0886944: no knowledge line covers subnormal (denormal) floats or a snap to zero in decaying loops (merged/numerics.md NUMERICS-32 proposed knowledge/jobs-burst-dots/burst-float-modes.md before Mark's home decision; `networking/float-determinism.md` L6 names flush-to-zero only for `FloatMode.Deterministic` on ARMv7). In Windows x64 players on a Haswell-E i7-5930K each subnormal element of a float multiply loop added about 36 ns on Mono and 40 ns on IL2CPP Master and Release (about 130 and 140 cycles at about 3.57 GHz), linear in the subnormal share: 10% subnormal inputs made a 4,096-float multiply loop 3.6x (Mono) to 5.7x (IL2CPP) slower. A value decaying by `*= 0.9f` from 1.0 never reaches zero: it enters the subnormal range at step 829 and sticks at 4 ulps (5.6e-45) for good (with round to nearest a factor above 0.5 cannot round to zero), so without a snap every later step pays; the snap is required, not optional. Snap the result before it can become subnormal (a threshold well above 1.2e-38; `1e-30f` tested, which fired at step 656): per element-step a two-compare snap (`v < t && v > -t`) cost 4.19 ns on Mono and 0.95-0.96 ns on IL2CPP against 7.53-7.55 ns without a snap on both backends; a `Math.Abs(v) < t` snap cost 10.5 ns on Mono (a call, with conversions to double and back) and 1.16-1.24 ns on IL2CPP, and on Mono a snap that tests values that are already subnormal cost 111-190 ns per element. Unity's Mono and IL2CPP players run with FTZ and DAZ off; a Burst job read MXCSR `1FB2` on the main thread and `1F80`/`1FA0` on a worker (FTZ and DAZ clear). Zen and newer Intel cores not run; which of Mono's two conversions pays the assist not isolated.
  - Findings: V13-F02 (E5, E4) (NUMERICS-32)
- UTF-8 validation and ASCII skips in managed code (merged SIMD-23, probe batch V14) — **gap**
  - Home (Mark, 2026-12-19): the new topic `knowledge/span-simd-concurrency/simd-patterns.md`, as SIMD-23 proposed.
  - Fix: Checked against origin/main at ef5b53c: no knowledge line covers UTF-8 validation or a word-at-a-time ASCII skip in managed code (`span-simd-concurrency/string-parsing.md` L3 covers parsing bytes with `Utf8Parser`; merged/simd.md SIMD-23 proposes knowledge/span-simd-concurrency/simd-patterns.md). For plain validation use a strict `new UTF8Encoding(false, true)` (`GetCharCount` throws `DecoderFallbackException` on invalid input): over 16 KB inputs in Windows x64 Mono, IL2CPP Master and IL2CPP Release players (i7-5930K) it was 1.5-2.2x faster than a hand-written strict scalar validator with an 8-byte SWAR ASCII skip on all-ASCII, 1% non-ASCII and Cyrillic text, and allocated nothing for valid input. In a hand-written scanner or validator the class library does not provide, test 8 bytes per step on mostly-ASCII text (`(*(ulong*)(p + i) & 0x8080808080808080) == 0`, then a byte tail): finding the first non-ASCII byte in ASCII text was 6.0x (Mono) and 7.9-8.0x (IL2CPP) faster than a byte loop, and two words ORed per 16 bytes 8.0x (Mono) and 15.5x (IL2CPP); the skip made a scalar validator 3.7-5.2x faster on ASCII and 2.4-2.6x at 1% non-ASCII characters, but gained nothing on Cyrillic text (0.83x on Mono, 0.99-1.04x on IL2CPP), where the word test runs only on spaces. The scans and validators read had no packed arithmetic or compare (Mono JIT; MSVC Master and Release at the x64 SSE2 baseline). Not checked: the decoder's exception cost on invalid input, other IL2CPP platforms; the Burst SIMD validator is SIMD-23's open Burst part.
  - Findings: V14-F03 (E5, E4) (SIMD-23)
- Narrow stores read back wide: struct returns on IL2CPP and Mono (merged CPU-01, probe batch V15) — **gap**
  - Home (Mark, 2026-12-19): `knowledge/memory-layout/struct-passing-copies.md`, not a new `cpu-architecture/store-forwarding.md` topic.
  - Fix: Checked against origin/main at 0c176bf: no knowledge line covers store forwarding or struct returns (`memory-layout/struct-passing-copies.md` L5, "Windows x64 (Mono, and IL2CPP with MSVC) passes every struct that is not 1, 2, 4 or 8 B as a hidden copy in memory", and `csharp-rules/write-data-types.md` L3, "Windows x64 copies every struct that is not 1, 2, 4 or 8 B", cover passing only; merged/cpu-architecture.md CPU-01 proposes knowledge/cpu-architecture/store-forwarding.md). A load that spans more than one just-written store cannot be forwarded and waits for the stores to commit (G04-F02; cost on Haswell-E not measured). On IL2CPP Windows x64 (MSVC 14.52, Master and Release identical) a non-inlined method returning a struct larger than 8 bytes, `float3` and `float4` included, writes it field by field into a hidden buffer that the caller reloads with wider loads on every call (24 bytes: six 4-byte stores, reloaded `movups` 16 + `movsd` 8; `float4`: 4 `movss`, one `movups`; `float3`: 3 `movss`, `movsd` + 4-byte load); an 8-byte struct returns in `rax`. In a hot loop pass the destination by `ref` or `out` (the callee writes it directly, no copy) or let the method inline. A `stackalloc` or fixed buffer filled per element and read as `float4`, and two `int` fields of an explicit-layout union read as `long`, keep the shape; a local `float4` filled per field or with `new float4(...)` is written straight to its destination. On Mono x64 structs with 4-byte fields are copied one 4-byte field at a time (no width mismatch, but 2-3 copies per return); the shape appears there only for an 8-byte struct return (two 4-byte stores, one `qword` load) and the union. Burst removes the round trip for a visible local buffer and keeps it across non-inlined struct returns through a hidden buffer (G04-F02). Applies only to non-inlined calls (in practice large methods, virtual, interface and delegate calls, and in IL2CPP Release calls into another generated .cpp file, V14-F01). Machine code read in Windows x64 players (6000.6.11f1), not timed; clang IL2CPP targets (Android and iOS ARM64) not probed.
  - Findings: V15-F01 (E4); G04-F02 (E1 for the forwarding rule, E4 for Burst) (CPU-01)
- SSE/AVX transitions: Mono and IL2CPP code is legacy SSE (merged CPU-02, probe batch V15) — **gap**
  - Home (Mark, 2026-12-19): the Route B section of `knowledge/span-simd-concurrency/simd.md`, not a new `cpu-architecture/x86-vector-isa-costs.md` topic.
  - Fix: Checked against origin/main at 0c176bf: no knowledge line covers `vzeroupper` or SSE/AVX transitions (`span-simd-concurrency/simd.md` L35 names the IL2CPP baseline only in passing, "(MSVC, x64 SSE2 baseline)"; `platforms/pc.md` L13 covers Burst CPU targets; merged/cpu-architecture.md CPU-02 proposes knowledge/cpu-architecture/x86-vector-isa-costs.md and an addition to simd.md Route B). IL2CPP Windows x64 players are compiled with no `/arch` switch (SSE2 baseline) in Master and Release, so il2cpp-generated code uses legacy SSE encodings only; the VEX and ymm code in `GameAssembly.dll` comes only from runtime-dispatched MSVC runtime, STL and Boehm GC routines, and each routine that uses ymm contains `vzeroupper`. Unity's Mono x64 JIT emits legacy SSE/SSE2 and x87 only (no VEX, no ymm; `Math.Sqrt` as x87 `fsqrt`). So both are the SSE code that pays an SSE/AVX transition (about 70 cycles per transition on Haswell, G04-F06, not measured here) when a native plug-in built with AVX returns without `vzeroupper`; Burst's AVX2 target emits `vzeroupper` itself (CPU-02, G07-F01), so write no `mm256_zeroupper()` by hand. MSVC auto-vectorization of il2cpp-generated loops, where it happens, is SSE2-only; wider ISA needs Burst. Read in Windows x64 players (6000.6.11f1, MSVC 14.52), not timed; clang IL2CPP targets, `UnityPlayer.dll` and the Mono runtime DLL not checked.
  - Findings: V15-F02 (E4); G04-F06 (E1, E4) for the transition cost, G07-F01 (E1, E2, E4) for Burst's `vzeroupper` (CPU-02)
- Cryptographic hash allocations in Unity's class library (merged STR-36, probe batches V02 and V16) — **gap**
  - Home (Mark, 2026-12-19, V16 fold questions): `knowledge/algorithms/content-hashing.md`, a short section, with its L3 ("None of these hashes is cryptographic") adjusted; not a new `knowledge/algorithms/hashing.md`.
  - Fix: Checked against origin/main at 91839b6: no knowledge line covers cryptographic hashing (no `IncrementalHash`, `HashAlgorithm`, `ComputeHash`, SHA or MD5 in knowledge/; `algorithms/content-hashing.md` L3 covers non-cryptographic hashes only, "None of these hashes is cryptographic"; merged/strings-addendum.md STR-36 proposes a new knowledge/algorithms/hashing.md). In Unity 6.6 the span overloads of `IncrementalHash` and `HashAlgorithm` are base-class fallbacks that copy: `AppendData(ReadOnlySpan<byte>)` allocated the input's size per call (48 / 64 B at 16 B, 69,632 B at 64 KB, Mono / IL2CPP), so feed one reused `byte[]` through `AppendData(buffer, 0, n)`. Every finalization allocates more than the digest; per 16-byte hash in Windows x64 players (Mono, IL2CPP Master and IL2CPP Release; append plus `GetHashAndReset` / `ComputeHash` / `TryComputeHash`): SHA-256 390-496 / 204-257 / 140-176 B, SHA-1 188-191 / 126-127 / 62 B, MD5 197-304 / 192-240 / 144-176 B, SHA-384 545-645 / 305-354 / 225-257 B, SHA-512 631-728 / 340-387 / 241-274 B; `TryComputeHash`'s pooled input copy is re-allocated after collections. Where the hash is no security boundary, use a non-cryptographic hash (`algorithms/content-hashing.md`).
  - Findings: E08-F20 (E4, E1), V02-F16 (E5), V16-F02 (E5) (STR-36)
