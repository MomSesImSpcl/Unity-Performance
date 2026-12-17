# Merged findings: algorithms-collections

Status: done (ID check passed: 92 of 92 homed IDs placed exactly once, 91 in candidate Evidence lines, 0 in Dropped, 1 in Re-home; none missing, none duplicated, no ID outside the homed list homed here).
Inputs: research/findings at commit 76e4fcb (unchanged at HEAD f7192ea); research/merged/homes.md; 92 homed findings read in full; tagged findings cited only (those cited were read); research/fixes.md; knowledge/ at origin/main 3a16532; 2026-12-12.

Reading notes: each homed ID has exactly one home: one candidate's Evidence line (or its evidence table), Dropped or Re-home. IDs written as "(homed in X)" have their home in another merge file or in another ALGO candidate of this file. Rule, Conflicts, Verify and Also relevant lines may mention any ID. Knowledge line numbers refer to origin/main (3a16532). Each Evidence ID carries its own levels in parentheses. E5 timings come from the single test machine (Intel i7-5930K, Haswell-E, Windows 10) unless the finding names other hardware.

## Candidates

### ALGO-01: Pre-size managed collections from a known count and reuse one instance with Clear
- Class: default
- Rule: When the final or typical count is known, pass it to the `List<T>`, `Dictionary`, `HashSet` (capacity constructor new in netstandard 2.1) or `Queue<T>` constructor, or set `List<T>.Capacity`; 6.6 has `EnsureCapacity` only on `Dictionary`, `HashSet` and `StringBuilder`, not on `List<T>`, `Stack<T>` or `Queue<T>`. For per-frame temporaries keep one instance in a field and `Clear()` it instead of allocating a new one. Fill from an array or list with `AddRange` (one copy) rather than an `Add` loop.
- Do not apply when: the collection is cold and its count unknown (growth is amortized O(1)); over-sizing would hold memory for the owner's lifetime (Unity's heap never compacts); a reused collection just hit a rare peak (trim with `Capacity` or `TrimExcess` afterwards); the element type holds references and the list is huge (then `Clear` is O(Count), not free).
- Backends: Mono and IL2CPP (same `List<T>` IL in unityjit and unityaot mscorlib; fills timed on Mono x64 and IL2CPP Release x64); API surface is netstandard 2.1.
- Mechanism: `List<T>` starts at 4 and doubles through `EnsureCapacity` with a full copy, leaving every old array to the GC, so an unsized fill to n elements produces about n elements of garbage. `Clear` only resets the count when `RuntimeHelpers.IsReferenceOrContainsReferences<T>()` is false (a JIT-time constant), else clears the used slots; capacity is kept. Doubled `int` capacities of 1,024 and more land just past a 4 KB Boehm block (32-byte array header); capacities that fill whole blocks are `(k*4096-32)/sizeof(T)` on Mono and `(k*4096-33)/sizeof(T)` on IL2CPP (one-byte pad, ALLOC-08). `AddRange` from an `ICollection<T>` grows once and calls `CopyTo`; other sources insert one by one through the enumerator.
- Evidence: F01-F05 (E5, E4, E1: 1,024-int fill unsized 9.5-21.9 ns per element on Mono and 10.8-13.1 on IL2CPP with 14,889/15,012 B, pre-sized 5.6-6.0 and 6.0-6.7 ns with 8,253 B, reused with `Clear` 2.0-2.2 and 2.2-3.9 ns with 0 B); K03-F15 (E0, E4: growth from 4 by doubling in both profiles); A09-F12 (E1, E4: `Clear` O(1) for reference-free T, capacity kept); C02-F05 (E1, E4: constructor capacities and the missing `List<T>.EnsureCapacity`); A13-F10 (E4, E1: `HashSet(int)` and `HashSet.EnsureCapacity` new in 2.1; `ConcurrentDictionary.GetOrAdd<TArg>` passes its argument without a closure).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/data-structure-selection.md:16 (agrees); rules/unity-csharp-core.md:14 (agrees; fixes.md: rules/unity-csharp-core.md L14); knowledge/algorithms/collection-internals.md:5 (contradicts in part; fixes.md: algorithms/collection-internals.md L5).
- Verify: ARM64 timings of the fills; whether the block-filling capacities pay off outside large lists allocated often (pooling matters more, D08-F10).
- Verify result (2026-12-17, class D (ARM64 part) and C, deferred (block-filling capacities): ARM64 fill timings need an ARM64 player; the rule states the x64 numbers. Whether the block-filling capacities pay off outside large lists is C, deferred: no rule change, the Rule text only says pre-size and reuse, and pooling stays the advice for large lists (F01-F05, D08-F10, E5).
- Also relevant: ALLOC-41 (keep one collection and `Clear` it), ALLOC-08 (4 KB blocks), N05-F05 (homed in ALGO-03: `AddRange` from an `ICollection<T>` copies once).

### ALGO-02: Remove and insert without shifting: swap-remove, one compaction pass, or a queue
- Class: default
- Rule: Never call `RemoveAt(0)`, `Insert(0, x)` or `Remove(item)` in a loop over a growing list. When order does not matter, swap the last element into the hole and remove the last; when order matters, remove many elements in one compaction pass (a hand loop, or `RemoveAll` with a cached or non-capturing predicate); for FIFO use `Queue<T>` or a ring buffer (ALGO-23). Avoid linear scans inside loops; pick a structure whose lookups fit the access pattern, and check data structures, caches and locks at the largest expected count.
- Do not apply when: the list is tiny and cold; order must be kept and only one element is removed (one `RemoveAt` is fine).
- Backends: Mono and IL2CPP (timed x64); any backend for the complexity argument.
- Mechanism: `RemoveAt` and `Insert` move the tail with `Array.Copy`, which carries a fixed call cost (argument checks plus an internal call) even for a 16-element list; at 1,024 elements a 4 KB move is added. A loop of front removals is O(n²). `List<T>.Insert` into a full list copies twice (grow, then shift) in Unity (E08-F14). `RemoveAll` invokes its `Predicate<T>` once per element.
- Evidence: C02-F09 (E1, E4: scans in loops and repeated `RemoveAt` as O(n²) patterns; `RemoveAll` present in 6.6; swap-remove O(1)).
- Conflicts: none.
- Knowledge target: knowledge/csharp-rules/write-algorithms.md:4 (agrees; fixes.md: csharp-rules/write-algorithms.md L4); knowledge/algorithms/complexity-discipline.md:8 (agrees); knowledge/algorithms/data-structure-selection.md:14 (agrees).
- Verify: nothing new; the timings sit in F01-F05.
- Verify result (2026-12-17, class A: no open part; the timings sit in F01-F05 (F01-F05, E5).
- Also relevant: F01-F05 (homed in ALGO-01: `RemoveAt(0)` on 16 ints 40-60 ns on Mono and 19-23 ns on IL2CPP Release, 93-178 and 70-74 ns at 1,024 elements; `RemoveAt(last)` 8.4-13.7 ns on Mono); Z031-F03 (homed in ALGO-23); E09-F14 (homed in ALGO-26).

### ALGO-03: Do one hash lookup per operation, on the concrete Dictionary or HashSet type
- Class: default
- Rule: Use `TryGetValue` instead of `ContainsKey` plus the indexer, `TryAdd` instead of `ContainsKey` plus `Add`, the indexer store for add-or-replace, `Remove(key, out value)` instead of `TryGetValue` plus `Remove`, and `HashSet.Add`/`Remove` without a `Contains` first. Call them on a variable typed `Dictionary<,>` or `HashSet<>`, not `IDictionary<,>`. Treat `GetValueOrDefault` as readability only.
- Do not apply when: the dictionary is reached only through an interface you do not own and the path is cold.
- Backends: Mono and IL2CPP (IL of 6.6 mscorlib and Unity's csc at C# 9); Burst `NativeHashMap` has the same `TryGetValue`/`TryAdd` shape but no analyzer covers it.
- Mechanism: every extra call hashes the key and walks a bucket chain again; on IL2CPP each compared entry also pays a virtual `EqualityComparer<T>.Default` call even for `int` keys (D12-F03), so the second lookup is no cheaper than on CoreCLR. Through `IDictionary<,>` the `CollectionExtensions` helpers (`TryAdd`, `Remove(key, out)`, `GetValueOrDefault`) are written as two lookups or add an interface call. A read-modify-write of a value still needs two lookups because `CollectionsMarshal` is missing (ALGO-24).
- Evidence: D01-F13 (E1, E4: CA1853, CA1854, CA1864, CA1868, CA1841 hold on Unity; the APIs exist in netstandard 2.1); C12-F12 (E1, E4: `TryGetValue` and enumerating an `IEnumerable<T>` once, with Unity's per-lookup comparer costs); N01-F10 (E1, E4: the single-lookup fixes hold on `Dictionary<,>`, not through `IDictionary<,>`; `GetValueOrDefault` adds an interface call); N05-F05 (E4, E1: RCS1235's dictionary rewrite to one indexer store, `foreach`/`Add` to `AddRange`, and `AddRange` copying an `ICollection<T>` without a temporary array).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md:7 (agrees on `TryGetValue`; contradicts on `GetValueRefOrNullRef`, fixes.md: algorithms/collection-internals.md L7); fixes.md: algorithms/collection-internals.md gap item 3 (the double-lookup rule; now backed by D01-F13 and C12-F12); knowledge/memory-layout/hotpath-structure.md:7 (agrees).
- Verify: an IL2CPP timing of one lookup against two (the claim "about half" is CoreCLR arithmetic).
- Verify result (2026-12-17, class C, deferred: no rule change; the Rule states no ratio, and the IL2CPP per-entry comparer call (D12-F03) only makes the second lookup no cheaper than on CoreCLR, so one lookup stays the rule (D12-F03, C12-F12, E1/E4).

### ALGO-04: Give struct keys IEquatable<T> plus both overrides, and keep the default comparer
- Class: default
- Rule: A struct used as a `Dictionary`/`HashSet` key, or compared through `EqualityComparer<T>.Default`, implements `IEquatable<T>`, overrides `Equals(object)` and `GetHashCode` (allocation-free), preferably as a `readonly struct`. Construct the dictionary without a comparer. Enum keys need nothing: in 6.6 they do not box on either backend, and a custom comparer for them only adds interface calls. Nullable keys or elements (`TEnum?`, `int?` over a non-`IEquatable` struct) box both operands on every `Equals`: use a sentinel value or a custom comparer. Write a custom `IEqualityComparer<T>` only for keys you cannot change or to replace a weak hash (ALGO-10).
- Do not apply when: the key is a primitive, string or enum (already handled); the collection is cold.
- Backends: Mono (JIT devirtualizes the default comparer only for `IEquatable<T>` keys) and IL2CPP (one virtual call per compared entry for every key kind); CoreCLR numbers are direction only.
- Mechanism: Unity's corefx `Dictionary` drops an explicit default comparer and keeps `_comparer` null; it then hashes with a constrained `key.GetHashCode()` and, for value-type keys, calls `EqualityComparer<TKey>.Default.Equals` per hash-equal entry. Without `IEquatable<T>` that comparer is `ObjectEqualityComparer<T>`, which boxes. For enums Mono redirects the constrained `GetHashCode` to the underlying primitive and il2cpp shares the enum's instantiation with its underlying type. `HashSet<T>` calls its comparer through an interface on both backends whatever the key. `EqualityComparer<T>.CreateComparer` checks `Nullable<U>` only when `U : IEquatable<U>` and does not see `Nullable<TEnum>` as an enum, so it falls back to `ObjectEqualityComparer<T>`.
- Evidence: D12-F03 (E1, E4: how `Dictionary` and `HashSet` reach key equality per key kind and backend; a custom comparer trades one cost for another); D12-F05 (E1, E4: enum keys and enum comparers do not box in 6.6 on either backend); C02-F06 (E1, E4: struct keys need `IEquatable<T>` and `GetHashCode`; Collections hash maps require `IEquatable<TKey>` and use the raw hash); E05-F12 (E2, E1: `DayOfWeek?` default equality boxes in Unity's referencesource comparer, the case .NET 7 fixed; small enum lookups faster as linear scans on CoreCLR).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md:6 (agrees; fixes.md: algorithms/collection-internals.md L6); knowledge/gc-allocation/boxing.md:17 and :23-25 (outdated for enum keys; fixes.md: gc-allocation/boxing.md L17); knowledge/gc-allocation/boxing.md:22 (fixes.md: gc-allocation/boxing.md L22); knowledge/algorithms/antipatterns-a1-a6.md:9 (agrees; fixes.md: algorithms/antipatterns-a1-a6.md L9); knowledge/algorithms/space-discipline.md:7 (fixes.md: algorithms/space-discipline.md L7).
- Verify: a 6.6 timing of a nullable-enum `IndexOf` or key lookup on Mono and IL2CPP (E05-F12's 421 ns against 5.5 ns is CoreCLR); IL2CPP cost of a custom comparer against the default for struct keys (D12-F03 not timed).
- Verify result (2026-12-17, class C, deferred (nullable-enum timing): no rule change, the boxing per `Equals` is read in IL and the Rule already says use a sentinel or comparer (E05-F12, D12-F03, E1/E4). C kept (custom comparer against the default for struct keys): probe to build: "managed player" `Dictionary<struct,int>` lookups with the default `IEquatable<T>` comparer against a custom `IEqualityComparer<T>`, Mono and IL2CPP, int-pair and 3-int keys; changes: Rule "construct the dictionary without a comparer" and "write a custom comparer only for keys you cannot change" and the Mechanism sentence on IL2CPP per-entry calls (D12-F03, E4).
- Also relevant: D01-F09 and Z680-F01 (homed in csharp-general: default struct equality); D12-F04 (homed in compiler); D12-F02 (homed in numerics: NaN keys); COMP-26 (do not read `EqualityComparer<T>.Default` per element); NUMERICS-07 (`IEquatable` for float-field keys).

### ALGO-05: Never sort, binary-search or key a sorted collection by an enum with the default comparer
- Class: hard
- Rule: For enum elements or keys (and any struct without `IComparable<T>`), never call `Array.Sort`, `List<T>.Sort()`, `Array.BinarySearch`/`List<T>.BinarySearch` without a comparer, or build `SortedDictionary`/`SortedList`/`SortedSet` without one. Pass a `readonly struct` comparer that compares the underlying integers (to span `Sort`/`BinarySearch` overloads that take a generic comparer, or a cached instance elsewhere), or sort the integer values. For string keys pass `StringComparer.Ordinal`.
- Do not apply when: the elements are primitives or implement `IComparable<T>` (then `GenericComparer<T>` is used, still one interface call per compare, ALGO-13).
- Backends: Mono and IL2CPP (same referencesource comparer in both profiles; timed on Mono x64).
- Mechanism: Unity's `Comparer<T>.CreateComparer` picks `GenericComparer<T>` for `IComparable<T>`, `NullableComparer<U>` for nullables and otherwise `ObjectComparer<T>`. An enum implements only the non-generic `IComparable`, so every comparison boxes both values and goes through `Comparer.Default.Compare(object, object)` with type tests.
- Evidence: F01-F02 (E5, E4, E1: `Array.BinarySearch` over 8 enum values 471 ns and 127 B against 45 ns with an int comparer; sorting 4,096 enums 1,664 ns per element against 70 ns; `SortedDictionary<TEnum,int>.TryGetValue` 594 ns and 128 B).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md:12 (missing: the enum default comparer boxes per comparison); knowledge/gc-allocation/boxing.md:17 (missing: enum keys no longer box for hashing, but enum sorting and ordered keys still do).
- Verify: an IL2CPP timing (the comparer selection is the same IL; cost not measured).
- Verify result (2026-12-17, class C, deferred: no rule change; the comparer selection is the same IL on both backends and the boxing per compare is certain from the IL, so "never" holds whatever the IL2CPP timing (F01-F02, E5 on Mono, E4 for the IL2CPP part).
- Also relevant: E04-F02 (homed in compiler); COMP-26; M03-F05 (homed in ALGO-21: enum priorities box through `Comparer<T>.Default`).

### ALGO-06: Do not mutate a Dictionary or HashSet during foreach, and do not Clear a large-capacity Dictionary per frame
- Class: hard (correctness) (enumeration); default (Clear cost)
- Rule: In Unity 6.6, removing a key or assigning to an existing key inside `foreach` over the same `Dictionary` throws, and so does removing from a `HashSet` during its `foreach`; collect the keys into a reused list first, or keep a dense array plus an index map. For dictionaries reused per frame, size the capacity to the typical count, call `TrimExcess()` after a burst, or remove the few known keys instead of `Clear` when the count is small and the capacity large. A custom hash table, pool or ring buffer skips its slot clearing when `RuntimeHelpers.IsReferenceOrContainsReferences<Entry>()` is false.
- Do not apply when: the code targets modern .NET only (there `Remove` during enumeration is allowed); the dictionary is small or cleared rarely.
- Backends: Mono and IL2CPP (same corefx IL; behaviour and timings on Mono x64 and IL2CPP Release x64).
- Mechanism: Unity's `Dictionary` bumps `_version` in `Remove` and at the start of `TryInsert` (so also on overwrite); the enumerator checks it. `Clear` resets the buckets and then clears the used entry range with `Array.Clear` even for reference-free entries, so its cost follows the high-water mark of the capacity, not the count.
- Evidence: F01-F04 (E5, E4, E1: the throws confirmed by probe; 8 adds plus `Clear` 23,295 ns at capacity 100,000 against 183 ns at 16); F03-F07 (E4, E2: `Dictionary.Clear` and `HashSet.Clear` always zero the used range in Unity; .NET 11 PRs skip it for reference-free entries).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md (missing: the enumeration rule and the O(capacity) `Clear`); knowledge/algorithms/data-structure-selection.md:14 (agrees on swap-remove and tombstones).
- Verify: ARM64 timings; IL2CPP Master timing of `Clear` at large capacity.
- Verify result (2026-12-17, class D (ARM64 part) and C, deferred (IL2CPP Master `Clear` at large capacity): ARM64 needs an ARM64 player, the rule states the limit; the Rule states no `Clear` timing and the O(capacity) cost is read in IL, so a Master number changes no rule text (F01-F04, F03-F07, E5/E4).
- Also relevant: CONC-10 (`ConcurrentDictionary.Clear` reallocates 31 buckets); E08-F14 (homed in ALGO-08).

### ALGO-07: For lookup-heavy hot paths, measure Unity's Dictionary against a power-of-two hand table or NativeHashMap in Burst
- Class: benchmark-dependent; backend-specific (IL2CPP virtual comparer calls)
- Rule: Unity's `Dictionary` is the pre-.NET 5 shape: on each lookup it divides by a prime, returns an index and reads the entry again with a bounds check, and on IL2CPP calls the comparer virtually. When a profile shows lookups dominating (thousands per frame), try a hand table with a power-of-two bucket count and a mixing hash (or `% prime` replaced by fastmod) and a lookup that returns a `ref` to the value; in Burst use `NativeHashMap` (ALGO-35). Keep `Dictionary` everywhere else.
- Do not apply when: lookups are not in the profile; the keys come from untrusted input (a hand table has no flooding defence, ALGO-11); a power-of-two mask is used with a weak hash (ALGO-10).
- Backends: Mono and IL2CPP (6.6 IL read); IL2CPP 2022.3 timed by a third party (E3); Burst for `NativeHashMap`.
- Mechanism: `FindEntry` computes `GetHashCode() & 0x7FFFFFFF`, a `rem` by the prime bucket count, walks the chain with `ldelema`, and returns an index that `TryGetValue` and the indexer use to index `_entries` again. .NET 5 replaced this with ref returns and Lemire's fastmod (one multiply chain instead of a divide); Collections' `UnsafeHashMap` masks a power-of-two bucket count instead. `HashSet<T>` always calls its comparer through an interface.
- Evidence: E03-F17 (E4, E2, E1: Unity's `Dictionary`, `HashSet` and `ConcurrentDictionary` IL against the .NET 5 changes); E05-F08 (E2, E1: fastmod in .NET, `hashCode % _buckets.Length` on every Unity lookup, insert and resize); K10-F10 (E3: IL2CPP 2022.3 player, `Dictionary<int,int>` 9.5-9.6 ns per lookup against 2.0 ns for a comparer-free clone, dense sequential keys only; `List<int>` indexer 2.1x an array walk; an array-backed linked list 2.3-5.6x faster to traverse than `LinkedList<T>`).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md:6 (extends: the per-lookup divide, the second entry access and the IL2CPP comparer call); new file knowledge/algorithms/hashing.md.
- Verify: a 6.6 Mono and IL2CPP timing of `Dictionary<int,int>` against a power-of-two hand table on random keys with misses (K10-F10 measured dense sequential keys on 2022.3 only).
- Verify result (2026-12-17, class A (Mono and IL2CPP, power-of-two masked int table against `Dictionary`) and C kept (a managed hand table): A part: `NativeHashMap<int,V>` from managed code (power-of-two mask, int keys) beat `Dictionary<int,V>` on random hits, misses and churn up to 4x at 1k and about equal at 1M on Mono, with dense and 16x sparser ids (Z794-F06, E5, i7-5930K). C kept: probe to build: "managed player" a managed power-of-two hand table with a mixing hash and `ref` return against `Dictionary<int,int>`, random keys with misses, 1k, 64k and 1M, Mono and IL2CPP; changes: Rule "try a hand table" and its Backends line (K10-F10 is E3, 2022.3, dense keys) (Z794-F06, K10-F10, E5/E3).
- Also relevant: NUMERICS-25 (fastmod); I06-F01 and I06-F07 (homed in numerics); B14-F10 (homed in ALGO-35); LOOPS-05 (`List<T>` per-element call cost).

### ALGO-08: Index dense small-integer and enum keys directly, and keep membership in a bitset
- Class: default
- Rule: For keys that are small non-negative integers or enums over a dense range, store values in an array indexed by the key, and store membership in a `ulong[]` bitset (or `UnsafeBitArray`/`BitField64` in Burst) rather than a `HashSet<int>` or a sorted id list. Do not build `BitArray` from `bool[]` in hot code: pack 8 bools with one multiply (`(v * 0x0102040810204080) >> 56` over 8 bytes read as a `ulong`) or 16 with a Burst movemask. Ids that must be unique across tables carry a type tag in their top bits.
- Do not apply when: the key domain is much larger than the member count (a hash set or sorted array is smaller); iteration over members dominates (a bitset scan costs the whole domain; skip zero words and find bits with `math.tzcnt`).
- Backends: Mono and IL2CPP for the array and bitset shapes; Burst for movemask and `UnsafeBitArray`.
- Mechanism: an array index is one bounds-checked load with no hashing; a bitset answers membership with a shift and a mask and is 8 to 32 times smaller than an id list. Unity's `BitArray` is the scalar mono/corefx source backed by `int[]`, building from `bool[]` one element per iteration. The multiply moves byte i's low bit to bit i of the top byte without overlapping partial products.
- Evidence: I02-F30 (E2, E4: a bitset over a small domain against a sorted id list, type tags in the top bits, Collections' `UnsafeBitArray` names); E03-F18 (E1, E4, E2: `new BitArray(bool[])` per-bool loop in Unity; the multiply identity checked over 1,000 random inputs); E08-F14 (E2, E4, E1: .NET 10's array-backed `FrozenDictionary` for dense integer and enum keys, `BitArray` over `byte[]`, single-copy `List.Insert` and `ConcurrentDictionary.Clear` keeping capacity, all absent in Unity, each with a hand-written C# 9 shape).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/data-structure-selection.md:8 (agrees; fixes.md: algorithms/data-structure-selection.md L8); knowledge/algorithms/data-structure-selection.md:11 (fixes.md: algorithms/data-structure-selection.md L11); knowledge/algorithms/antipatterns-a7-a12.md:8 (fixes.md: algorithms/antipatterns-a7-a12.md L8); knowledge/algorithms/space-discipline.md:5 (fixes.md: algorithms/space-discipline.md L5).
- Verify: a Unity timing of array indexing against `Dictionary<int,T>` for dense keys and of the 8-bool multiply against `BitArray(bool[])` (none measured on Unity).
- Verify result (2026-12-17, class A (array indexing against `Dictionary<int,T>`) and C kept (8-bool multiply): A part: array-indexed slot pool 1.5-10.5 ns against `Dictionary<int,T>` 26-137 ns per lookup on Mono and IL2CPP, dense and sparse ids, at 1k, 64k and 1M (Z794-F06, Z795-F07, E5, i7-5930K). C kept: probe to build: "managed player" `(v * 0x0102040810204080) >> 56` packing of 8 bools against `new BitArray(bool[])`, Mono and IL2CPP; changes: Rule "do not build `BitArray` from `bool[]` in hot code: pack 8 bools with one multiply" (Z794-F06, E03-F18, E5/E1).
- Also relevant: NUMERICS-29, NUMERICS-30, NUMERICS-31 (bit functions); CONC-10.

### ALGO-09: Choose between a linear scan and a hash table for small lookups by key type, measured on the target
- Class: benchmark-dependent
- Rule: For small lookup sets on Mono x64, a linear scan over `int` keys beat `Dictionary<int,int>` up to about 12 entries; for string keys the default `Dictionary` won from 2 entries, a scan with a length check plus `string.CompareOrdinal` won up to about 4, and a `Dictionary` built with `StringComparer.Ordinal` was 1.85x faster than the default one. Prefer interned, enum or int keys in hot code. Low per-item cost can beat better complexity, so measure the crossover on the target before switching structures.
- Do not apply when: the target is IL2CPP (not measured) or ARM; lookups miss often (a full scan per miss moves the crossover down); keys differ in length (the length check rejects them in a few ns, which helps the scan).
- Backends: Mono x64 player timed; IL2CPP and Burst not measured.
- Mechanism: a scan pays one cheap compare per entry and no hashing; a `Dictionary` pays a hash, a divide and a comparer call per lookup (ALGO-07). String `==` compares lengths and then characters, while the default string comparer in a `Dictionary` hashes the whole string; equal-length keys with a shared prefix are the scan's worst case.
- Evidence: M06-F08 (E5, E2: int scan against `Dictionary<int,int>` crossover about 12 entries; string keys with `==` lose from 2 entries; ordinal comparer 73-83 ns down to 40-44 ns); B13-F05 (E0: weigh complexity against per-item cost; brute force wins for small n or cache-resident data).
- Conflicts: knowledge's "HashSet above n about 16, linear at 8 or fewer" against M06-F08's 12 for ints and 2-4 for strings (see Conflicts; New errors).
- Knowledge target: knowledge/algorithms/collection-internals.md:8 (contradicts: the crossover depends on key type; see New errors); knowledge/algorithms/data-structure-selection.md:6-7 (contradicts for string keys and for "sorted array + binary search" at small n; see New errors); knowledge/algorithms/antipatterns-a1-a6.md:10 (fixes.md: algorithms/antipatterns-a1-a6.md L10).
- Verify: the same probe on IL2CPP Master and on ARM64; the miss-heavy case.
- Verify result (2026-12-17, class C kept (IL2CPP and miss-heavy) and D (ARM64): probe to build: "managed player" M06-F08's int and string linear scan against `Dictionary` crossover on IL2CPP Master with a 0%, 50% and 100% miss mix, plus the Mono miss-heavy case; changes: Rule "For small lookup sets on Mono x64 ... about 12" and 2-4 string numbers, the "Do not apply when: the target is IL2CPP (not measured)" condition, the Backends line and Conflicts crossover entry. The ARM64 timing is class D: hardware-limited (ARM64 player); the rule states the limit (M06-F08, E5).
- Also relevant: E05-F12 (homed in ALGO-04: linear beats binary below about 32 on CoreCLR); STR-10 (Mono string equality); STR-12 (map string keys to ints; `switch` beats a small `Dictionary`); M06-F05 (homed in loops: a plain array loop is the fastest search on Mono).

### ALGO-10: Hash grid, tile and position keys with a mixing finalizer, never with the default vector or tuple hash
- Class: default
- Rule: For hash-map keys that are grid cells, tiles or positions, quantize float positions to integer cells first, then hash with a per-field multiply-add by odd constants followed by MurmurHash3's `fmix32` (or `fmix32(math.hash(intN))` for integer vectors), about 10 instructions. Never key a `NativeHashMap`/`NativeHashSet` by raw `float3`/`int3` (`math.hash` and their `GetHashCode` have no final mixing, and the map masks the low bits). Never key a managed `Dictionary` over a large signed grid by `Vector3Int`, `Vector3` or `ValueTuple` with the default hash; wrap the key or pass an `IEqualityComparer<T>` with the mixing hash. A one-multiply hand hash such as `(uint)x * 0x9E3779B1 ^ y` is fine only for non-negative coordinates. `HashCode.Combine` is uniform but is a call (never inlined on Mono), costs several times a hand hash and is seeded per process.
- Do not apply when: the grid is small and non-negative, or the key is `Vector2Int` (Z555-F02: the default cost nothing measurable there); keys come from an attacker (no fast hash defends, ALGO-11); keys are over 16 bytes or of variable layout (use `math.hash(&key, size)`, xxHash32, minding padding bytes).
- Backends: hash values are identical on Mono, IL2CPP and Burst (same formulas); lookup cost timed on Mono x64 (Z555-F02) and on Mono and IL2CPP Release x64 (F01-F06); Burst asm read.
- Mechanism: `math.hash(floatN/intN)` multiplies each component by an odd constant and sums, with no avalanche; float bit patterns of small whole or quarter values have zero low bits, so a power-of-two mask (`UnsafeHashMap.GetBucket` is `hash & (bucketCount - 1)`) sees one bucket. `Vector3.GetHashCode` xors shifted float bits; `Vector3Int` xors `y` and `z` shifted by 4 and 28 into `x`, so small coordinates overlap and a negative field flips high bits for every `x`; xor-combining a sign-extended negative field erases what the multiply spread. `Dictionary`'s prime modulus uses all bits, which hides weak low bits but not equal hash values. `fmix32` (xor-shift 16, multiply, xor-shift 13, multiply, xor-shift 16) is a bijection with full avalanche, but it cannot separate inputs that already share a hash, so mix or quantize before combining.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | all three (hash values) | E4 | Z555-F01 (E4) | on the real 6.6 assemblies: `float3` grid 0..15 gives 1 bucket at every mask; `Vector3Int` on signed tiles -32..31 gives 4 keys per hash value (16 at -128..127); `ValueTuple` and the one-multiply hand hash lose half to three quarters on signed grids; xxHash32, `xxHash3` and `HashCode.Combine` uniform |
  | Burst, Collections | E1, E4 | B15-F17 (E1, E4), Z069-F07 (E1, E4) | `math.hash` of vectors has no mixing (8 AVX2 instructions); `fmix32` over `math.hash(float3)` is not enough for float keys, quantize first; one `fmix32` over `math.hash(intN)` is uniform |
  | Mono x64 | E5 | Z555-F02 (E5) | `Dictionary<Vector3Int,T>` over 256 x 256 signed tiles 252-308 ns per lookup against 114-176 ns with a mixing comparer; whole-number `Vector3` keys 177-221 against 77-103 ns; small non-negative grids and `Vector2Int` no gain |
  | Mono and IL2CPP Release x64 | E5, E4, E1 | F01-F06 (E5, E4, E1) | `HashCode.Combine(int,int)` 6-11 ns on Mono and 9-12.5 ns on IL2CPP, never inlined on Mono; a hand hash 1.4-3.9 ns; the hand hash made `Dictionary` lookups 20-25% faster for small integer keys on both backends |

- Conflicts: F01-F06's one-multiply hand hash against Z555-F01 (settled: valid only for non-negative coordinates); B15-F17's "wrap with `fmix32`" against Z069-F07 (settled: not enough for float keys; quantize first). See Conflicts.
- Knowledge target: fixes.md: algorithms/collection-internals.md gap item 1 (key-hash quality; Z555-F01); knowledge/algorithms/space-discipline.md:7 (agrees on `IEquatable`; fixes.md: algorithms/space-discipline.md L7 already names the grid-safe hash); new file knowledge/algorithms/hashing.md.
- Verify: IL2CPP timing of the grid-key lookups (hash values identical; per-call cost differs); a Burst timing of `NativeHashMap` with raw `float3` keys against the quantized and mixed key.
- Verify result (2026-12-17, class C, deferred (IL2CPP grid-key lookups; Burst raw `float3` against quantized key): no rule change; hash values are identical on all backends (Z555-F01, E4) and the Rule's "never key by raw `float3`/`int3`" rests on the bucket collapse to 1 bucket, which no timing can undo; the Rule cites no IL2CPP or Burst time for this (Z555-F01, Z555-F02, F01-F06, E4/E5).
- Also relevant: NUMERICS-46 (canonicalize float bits before hashing; -0 and +0 compare equal but hash differently); B14-F10 (homed in ALGO-35); N01-F13 (homed in allocation-gc: `HashCode.Combine` against tuple hashing as a quality choice).

### ALGO-11: Never persist, send or share across managed code and Burst a HashCode, GetHashCode or math.hash value
- Class: hard (correctness)
- Rule: A hash that leaves the process (save files, asset or content IDs, network message IDs, replay checks) or crosses between managed code and Burst must be a defined, stable algorithm: 64-bit XXH64 or `xxHash3.Hash64` over a canonical serialized form, or another documented stable format. Never use `System.HashCode`, `ValueTuple.GetHashCode`, CommunityToolkit's `HashCode<T>`, or any `GetHashCode` built on them: managed `HashCode` is seeded from OS random bytes per process, and Burst compiles it with seed 0, so the same inputs hash differently in a job and on the main thread. Never use a 32-bit hash (`GetHashCode`, `math.hash`, XXH32) as a unique ID beyond a few thousand items. For in-memory tables keyed by untrusted input (chat, user-made names on a server, mod data), cap key count and length or use a per-process random seed, because Unity's `Dictionary` has no flooding defence.
- Do not apply when: the hash stays inside one process and one compilation mode (managed-only or Burst-only) as a bucket index.
- Backends: Mono and IL2CPP (6.6 mscorlib IL, both profiles); Burst (asm of `HashCode.Combine`); CommunityToolkit span helpers timed on Mono and IL2CPP.
- Mechanism: `HashCode` is xxHash32 rounds over a static seed from `GenerateGlobalSeed`; Burst cannot read the managed seed and folds 0 in (the constant 374761401 is PRIME32_5 + 0). Unity's `String.GetHashCode` is `GetLegacyNonRandomizedHashCode` with no per-process seed, and the randomized comparers do not exist, so `Dictionary<string,T>` never switches to a randomized comparer; deterministic hashes let an attacker precompute collisions and degrade a table to O(n²). A b-bit well-distributed hash reaches a 50% chance of some collision at about 1.18 x 2^(b/2) keys: about 77,000 for 32 bits, about 5.1 billion for 64 bits.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Mono and IL2CPP | E1, E4 | C10-F11 (E1, E4) | deterministic string hash, no flooding fallback in `Dictionary`, `HashCode` seeded per process |
  | Burst | E1, E4 | B03-F24 (E1, E4) | `HashCode` works in Burst with seed 0, so results differ from managed code; the comparer overload is unsupported |
  | Mono and IL2CPP (library) | E5, E1 | J09-F05 (E5, E1) | `HashCode<T>.Combine(span)` returned a different value in every process (4.25 ns per element on Mono, 0.57 on IL2CPP); `GetDjb2HashCode` was stable across both backends |
  | format, any backend | E1 | J15-F02 (E1) | xxHash outputs are endian- and release-stable (XXH3 since v0.8.0); not attack-resistant |
  | native C reference | E2 | Z555-F03 (E2) | collision arithmetic: 32-bit IDs fail at tens of thousands of keys; XXH64 and XXH3 are bijections at 8 bytes; on 32-bit targets prefer XXH32 in managed code |

- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md:6 (missing: string hash determinism and the absent flooding defence; fixes.md: algorithms/collection-internals.md L6 lists this as unverified, now backed by C10-F11); new file knowledge/algorithms/hashing.md; knowledge/networking/latency-prediction.md:18-21 (missing: hashes compared across machines must be stable formats).
- Verify: whether `String.GetHashCode` stays identical across Unity versions and between Mono and IL2CPP players (same IL read in both profiles; not run cross-version); whether `Hash128.Compute` output is stable across Unity versions (J15-F05 gives SpookyHash V2, no stability statement).
- Verify result (2026-12-17, class E: Mark must run or allow a run of `String.GetHashCode` and `Hash128.Compute` on fixed inputs in the installed Unity 6000.4.1f1, 6000.3.22f1 and 6000.1.3f1 editors (and a Mono against IL2CPP player in each) and compare with 6.6; not settled by reading, the 6.6 Manual states no `Hash128.Compute` stability, and J15-F05 gives SpookyHash V2 only (C10-F11, J15-F05, E4).
- Also relevant: F03-F09 (homed in strings-serialization: the legacy string hash stops at `'\0'`); J15-F05 (homed in ALGO-12); NUMERICS-46.

### ALGO-12: Pick a content-hash implementation per backend: XXH64 by pointer in managed code, xxHash3 only inside Burst
- Class: benchmark-dependent; backend-specific (Mono/IL2CPP/Burst)
- Rule: For content hashes of byte buffers in managed code (asset or save checksums, cache keys, message IDs), use XXH64 over a pointer (K4os.Hash.xxHash or a hand C# 9 port), the fastest stable choice on both backends. Avoid the auto-referenced `System.IO.Hashing` on Mono (Editor and Mono players), where it is 8-22x slower for inputs of 64 bytes or more. Do not call Collections `xxHash3` from managed code for short keys (20 ns on IL2CPP and 57-82 ns on Mono per call before any hashing); call it inside Burst jobs. On 32-bit targets (ARMv7 Android, Web) prefer XXH32 or `math.hash(void*)` in managed code. Call `UnityEngine.Hash128.Compute`/`Append` once over a contiguous buffer, not per small value: every buffer overload is a native engine call. For dictionary keys made of a few fields, hash the fields directly (ALGO-10) rather than any byte hash. `FixedString`/`FixedList` keys hash with djb2 per byte; for long fixed-string keys in heavy maps store a precomputed hash next to the key.
- Do not apply when: the hash is computed once per load and is not in a profile; attack resistance is needed (none of these is cryptographic).
- Backends: Mono x64 and IL2CPP Release x64 timed (Editor Mono 6000.6.11f1; il2cpp with player-default checks); Burst read from source and asm, not timed.
- Mechanism: XXH32/XXH64 run four independent multiply-rotate chains per stripe; XXH3 dispatches by length and needs a 64x64-to-128 multiply on every short path, which managed C# 9 must emulate (6.6 has no `Math.BigMul(ulong, ulong, out ulong)`). `System.IO.Hashing` 8.0 in Unity is the scalar .NET Standard build and slices spans per lane, which Mono does not reduce to loads. Collections `xxHash3` from managed code pins a 192-byte secret and calls `Common.umul128` across an assembly per call; inputs over 240 bytes go to Burst-compiled code with AVX2 where available. `math.hash(void*, int, uint)` is xxHash32 with a proper finalizer (an Android branch avoids unaligned loads) and hashes padding bytes. `Hash128` is SpookyHash V2; only its `int`/`float` overloads and `HashUnsafeUtilities.ComputeHash128` run managed.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Mono and IL2CPP x64 | E5, E4 | J15-F04 (E5, E4) | K4os XXH32/XXH64 2.4-3.6 GB/s on Mono and 3.3-6.3 GB/s on IL2CPP at 1-16 KB; `System.IO.Hashing` 8-22x slower on Mono, 1.7-8x on IL2CPP; managed `xxHash3` 20-80 ns even for 4-byte keys |
  | managed, all targets | E1, E4, E2 | J15-F01 (E1, E4, E2), E06-F12 (E4, E1, E2) | xxHash cost structure; the 128-bit multiply emulation; Unity ships `System.IO.Hashing` 8.0 as a scalar build, Collections `xxHash3` has an AVX2 path in Burst |
  | Burst and managed (Mathematics) | E4, E1 | B15-F18 (E4, E1) | `math.hash(void*)` is xxHash32 with an Android variant; padding is hashed |
  | Collections | E4 | B14-F17 (E4) | fixed strings and fixed lists hash with djb2 over the used bytes |
  | engine (native) | E4 | J15-F05 (E4) | every buffer overload of `Hash128.Compute`/`Append` is an internal call; not timed |

- Conflicts: none.
- Knowledge target: new file knowledge/algorithms/hashing.md (no existing knowledge line covers content hashing).
- Verify: Burst timing of `xxHash3` short and long keys inside a job; `Hash128.Compute` cost in a player; ARM64 and 32-bit timings.
- Verify result (2026-12-17, class C kept (two probes) and D: probe to build: "Burst job" `xxHash3.Hash64` on 4-, 16-, 64-, 256-byte and 4 KB keys inside a job against K4os-style XXH64 by pointer in Burst; changes: Rule "call it inside Burst jobs", its Backends line (Burst read, not timed). Probe to build: "managed player" `Hash128.Compute` of one 4 KB buffer against many small `Append` calls, Mono and IL2CPP; changes: Rule "call `Hash128.Compute`/`Append` once over a contiguous buffer" (currently an internal-call count, not timed). The ARM64 and 32-bit timings are class D: hardware-limited (ARM64, 32-bit ARM); the rule states the limit (J15-F04, J15-F05, B14-F17, E5/E4).
- Also relevant: Z555-F03 (homed in ALGO-11: native bandwidth tables are not Unity evidence); J15-F03 (homed in unity-compat: K4os on Unity).

### ALGO-13: Sort managed arrays with a cached Comparison<T>; for large or frequent sorts use an introsort over a struct comparer
- Class: benchmark-dependent; backend-specific (IL2CPP C++ configuration)
- Rule: In per-frame code, never call `Array.Sort(T[])`, `Array.Sort(T[], IComparer<T>)` or `List<T>.Sort()`/`Sort(IComparer<T>)`: each call allocates a delegate (126-146 B) and invokes it per comparison. Pass a cached `Comparison<T>` instead (a `static readonly` field or a non-capturing lambda, 0 B). For large or frequent sorts, a generic introsort over a struct comparer (`where TCmp : struct, IComparer<T>`) is 1.5-3x faster than `Array.Sort` for `int` on Mono and IL2CPP Master; on IL2CPP Release only when the comparer uses `<`/`>` rather than `CompareTo`. Such a sort needs introsort's depth limit with a heapsort fallback, and float keys need NaN filtered first (operator comparisons leave NaN unordered). Compare with `<`/`>`, never by subtracting (`a.cost - b.cost` overflows). Never sort through a variable of static type `Array` (the non-generic `Array.Sort(Array)` boxes every element).
- Do not apply when: a few small arrays are sorted per frame (any variant is cheap; only the allocation matters); the data is in a `NativeArray` or `UnsafeList` (ALGO-14); the order must be stable (introsort is not; add the original index to the key).
- Backends: Mono x64, IL2CPP Release x64 and IL2CPP Master x64 (standalone `GameAssembly.dll`, not a player); ARM64 not timed.
- Mechanism: Unity's `ArraySortHelper<T>` is the pre-.NET 5 introsort: the parameterless and `IComparer` overloads wrap the comparer's `Compare` into a new `Comparison<T>` per call and invoke that delegate per comparison; neither Mono (no inlining through delegates) nor IL2CPP inlines it. The `Comparison<T>` overloads use the caller's delegate as is. A struct comparer lets the backend specialize the sort per comparer so the comparison inlines; IL2CPP Release (no `/GL`) cannot inline `int.CompareTo` from another C++ file, which operator comparisons avoid. .NET 5's specialized managed primitive sort and NaN pre-pass are absent.
- Evidence: F01-F07 (E5, E4: at 4,096 `int` per element, `Array.Sort` 113-155 ns on Mono, 82-125 on IL2CPP Release, 69-113 on Master, against 66-77, 58-63 and 47-49 ns for the operator struct comparer; with 16-byte structs the operator comparer 189-212, 81-100 and 65-68 ns against 225-245, 97-121 and 90-136; allocation per call 126-146 B, 0 B with a cached `Comparison`); E03-F02 (E4, E1, E2: Unity's sort IL, the per-call delegate, the boxing non-generic path, and the absent .NET 5 sort).
- Conflicts: the open fixes.md conflict on whether `List<T>.Sort(Comparison<T>)` allocates per call is settled: it does not when the delegate is cached; the allocating overloads are the parameterless and `IComparer` ones (see Conflicts).
- Knowledge target: knowledge/algorithms/collection-internals.md:12 (contradicts in part; fixes.md: algorithms/collection-internals.md L12, whose audit clause is backwards, see New errors); knowledge/gc-allocation/closures-delegates.md:6 (fixes.md: gc-allocation/closures-delegates.md L6 and its Conflict entry); knowledge/gc-allocation/closures-delegates.md:9 (fixes.md: gc-allocation/closures-delegates.md L9, overflow).
- Verify: `List<T>.Sort(Comparison<T>)` itself was not probed separately (same helper as the `Array.Sort` overload, read in IL); an ARM64 IL2CPP timing; a player build instead of a standalone `GameAssembly.dll`.
- Verify result (2026-12-17, class A (`List<T>.Sort(Comparison<T>)`), D (ARM64) and C kept (player build): A: settled in Conflicts, the `Comparison<T>` overloads pass the caller's delegate (0 B cached), read in IL (E03-F02, F01-F07, E4/E5). D: ARM64 IL2CPP timing is hardware-limited (ARM64 player); the rule states the limit. C kept: probe to build: "managed player" `Array.Sort`, `List<T>.Sort(Comparison<T>)` and the struct-comparer introsort at 4,096 `int` in an IL2CPP Master player and a Release player (not a standalone `GameAssembly.dll`); changes: Rule's "1.5-3x faster ... on Mono and IL2CPP Master" numbers and the Backends line "standalone GameAssembly.dll, not a player" (F01-F07, E5).
- Also relevant: ALLOC-22 (method-group delegates); A09-F07 (homed in allocation-gc); H01-F08 (homed in compiler: Master enables `/GL` plus `/LTCG`); ALGO-05 (enum elements).

### ALGO-14: Sort unmanaged data with Collections' Sort and a readonly struct comparer; sort large arrays inside one Burst job, not with SortJob
- Class: default; benchmark-dependent (the `SortJob` size limit)
- Rule: For `NativeArray`, `NativeList` or `UnsafeList` data, call the Collections `Sort<T, U>` extension with a `readonly struct` comparer (or the default, which calls `IComparable<T>.CompareTo`); in Burst the comparison inlines. The sort is not stable. Use `SortJob` for a few thousand elements; for hundreds of thousands, run the synchronous sort inside one Burst job or write a parallel merge, because `SortJob` merges its 1,024-element segments on one worker by scanning every segment per output element.
- Do not apply when: the data lives in managed arrays (ALGO-13); stability is required.
- Backends: Burst (Collections 6.6.0 source read); managed callers get the same algorithm without Burst's inlining.
- Mechanism: `NativeSortExtension` is an introsort (depth limit 2 x log2 n, heapsort fallback, insertion sort at 16 or fewer) generic over the comparer struct, the shape .NET 11's `Span<T>.Sort<T, TComparer>` only now gets. `SortJob` sorts segments in parallel and then merges about n/1,024 segments with a linear scan per element, about a billion comparisons at 1M elements.
- Evidence: B14-F18 (E4: `IntroSort`, `SortJob.SegmentSortMerge`, `SortJob.Schedule` in 6.6.0 source); E09-F12 (E1, E2: the struct-comparer sort shape; Unity's `Array.Sort` boxes or uses a delegate; Collections already ships the unboxed shape).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md:12 (contradicts: `Span<T>.Sort` does not compile in 6.6; fixes.md: algorithms/collection-internals.md L12); new file knowledge/algorithms/sorting-searching.md.
- Verify: time `SortJob` against one Burst job running `Sort` at 10k, 100k and 1M elements.
- Verify result (2026-12-17, class C kept: probe to build: "Burst job" `SortJob` against one job calling `NativeSortExtension.Sort` on `NativeArray<int>` at 10k, 100k and 1M elements (random keys); changes: Rule "Use `SortJob` for a few thousand elements; for hundreds of thousands, run the synchronous sort inside one Burst job" and the Mechanism's "about a billion comparisons at 1M" (B14-F18, E4).

### ALGO-15: Sort large records through a packed 64-bit key plus an index; use LSD radix sort for many fixed-width keys
- Class: benchmark-dependent
- Rule: To sort many records larger than a few bytes by one or more fields, build a "bit-sortable" 64-bit key per record (signed values offset by `int.MinValue`, floats with the sign-dependent xor mask, descending fields inverted, the original position in the low bits when ties must stay stable) and sort keys plus an `int` index with `Array.Sort(ulong[], int[])`, then permute. For many keys, an LSD radix sort with 8-bit digits, all histograms counted in one read pass and scratch buffers kept between sorts is faster again.
- Do not apply when: the array is small (below thousands of keys a comparison sort's constant factors win; not measured on Unity); the fields do not fit 64 bits; the extra memory (one key and one index array, 12 MB at 1M records) is not acceptable.
- Backends: Mono x64 timed; IL2CPP and Burst not timed (in Burst the packed key sorts with `NativeSortExtension.Sort` without a custom comparer).
- Mechanism: comparing a packed `ulong` is one instruction and moves 12 bytes per element instead of a 64-byte record through an interface comparer. Radix sort has no comparisons: 8 passes of counting and scattering; 16-bit digits need 4 passes but their histograms leave the cache.
- Evidence: M02-F02 (E5, E2: 1M 64-byte records, `Array.Sort(Rec[], IComparer<Rec>)` 622 ms against 221 ms for key build plus `Array.Sort(ulong[], int[])`); M02-F03 (E5, E2: LSD radix 78 ms with 8-bit digits, 111 ms with 16-bit).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/complexity-discipline.md:10 (agrees on radix; fixes.md: algorithms/complexity-discipline.md L10 adds the conditions); new file knowledge/algorithms/sorting-searching.md.
- Verify: IL2CPP timings; the radix crossover against `Array.Sort` below 1M keys; skipping passes whose histogram has one bucket.
- Verify result (2026-12-17, class C kept: probe to build: "managed player" LSD radix (8-bit digits, one histogram pass, pass skipping when one bucket holds all keys) against `Array.Sort(ulong[], int[])` at 1k, 10k, 100k and 1M keys on IL2CPP Master and Mono; changes: Rule "for many keys, an LSD radix sort ... is faster again", the "below thousands of keys ... not measured on Unity" condition and the Backends line (M02-F02, M02-F03, E5).
- Also relevant: NUMERICS-46 (canonical float bits); I02-F21 (homed in ALGO-16); F01-F07 (homed in ALGO-13: stacks with key packing).

### ALGO-16: Before sorting, ask whether order is needed, then pick the sort by key kind and size
- Class: default
- Rule: Skip the sort when only membership, a minimum or a top-k is needed. Split into buckets first when sub-groups never interleave (opaque and blended draws). For a known small key range use a counting sort; for discrete keys over many items, radix sort; for continuous values, an introsort; for top-k, partial selection or a bounded heap; for nearly sorted data, insertion sort; for small fixed sizes, sorting networks. Remove elements without keeping order when order does not matter.
- Do not apply when: a profile shows the sort is negligible.
- Backends: any.
- Mechanism: sorting touches every element several times; a counting or radix sort replaces comparisons with passes over memory; partial selection does O(n) work instead of O(n log n).
- Evidence: I02-F21 (E2: the chapter's sorting choices; Unity API facts from E03-F02 (homed in ALGO-13) and B14-F18 (homed in ALGO-14)).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/complexity-discipline.md:10 (agrees; fixes.md: algorithms/complexity-discipline.md L10); knowledge/algorithms/antipatterns-a1-a6.md:14 (agrees; fixes.md: algorithms/antipatterns-a1-a6.md L14).
- Verify: nothing; the timed shapes are ALGO-13 and ALGO-15.
- Verify result (2026-12-17, class A: no open part; the timed shapes sit in ALGO-13 and ALGO-15 (F01-F07, M02-F02, E5).

### ALGO-17: Write a vectorized quicksort only as a Burst job for single primitive or packed keys from about 1,000 keys
- Class: backend-specific (Burst); architecture-specific (AVX2/SSE4 against ARM64/SSE2)
- Rule: Collections' sort is a scalar introsort. When a profile shows a large sort of plain `int`/`float` keys or packed key-index `ulong`s in Burst, a vector partition (compress each vector's lanes to both ends, loading from the side with less free space) can be about 3x faster than a scalar introsort from about 1,000 keys. Use it only on targets where the compress is table-driven: `math.compress` pairs are table-driven on SSE4 and AVX2 (23-26 instructions per 4 keys, about half the branch-free scalar loop) but branchy on ARM64 and SSE2, so guard with `IsAvx2Supported` and keep a separate ARM64 path (Neon `tbl`) or the scalar sort. Keep permutation tables byte-packed (2 KB instead of 8 KB), tune the small-sort cutoff by measurement (around 32-48), keep the predictable side-selection branch, and add no prefetches.
- Do not apply when: the keys are not single primitives or packed `ulong`s; fewer than about 1,000 keys; Mono or IL2CPP code (no SIMD there; use ALGO-13 or ALGO-15).
- Backends: Burst 2.0.0 asm of `math.compress` on SSE2, SSE4, AVX2 and ARM64; the speed-ups are CoreCLR and native C numbers (E2); no Unity port written or timed.
- Mechanism: the partition becomes a compare, a movemask, a table lookup and a permute per vector, removing the data-dependent branch of scalar partitioning; the table form exists only where a variable permute is cheap.
- Evidence: Z092-F07 (E2, E1, E4: vqsort design; `math.compress` codegen per target; Collections' sort is scalar); Z118-F07 (E2: AVX2 tuning lessons, 2 KB table, cutoff near 40, about 3x from about 1,000 keys).
- Conflicts: none.
- Knowledge target: new file knowledge/algorithms/sorting-searching.md; knowledge/span-simd-concurrency/simd.md (missing: Burst compress-based partitioning).
- Verify: a Burst port timed against `NativeSortExtension.Sort` on AVX2, SSE4 and ARM64.
- Verify result (2026-12-17, class C kept (x64) and D (ARM64): probe to build: "Burst job" a vector-partition quicksort for `int` and packed `ulong` keys with a 2 KB byte-packed table against `NativeSortExtension.Sort` at 1k, 10k and 1M keys, forced AVX2 and forced SSE4; changes: Rule "can be about 3x faster ... from about 1,000 keys", the cutoff 32-48 and the Backends line (all speed-ups are CoreCLR and native C numbers). The ARM64 port and timing is class D: hardware-limited (ARM64); the rule states the limit (Z092-F07, Z118-F07, E2/E4).

### ALGO-18: Never call Array.BinarySearch or List<T>.BinarySearch on a hot path; use the span overload or a hand loop
- Class: default
- Rule: For sorted `T[]` or `List<T>` data searched per frame, call `span.BinarySearch(value)` (C# binds it to the generic `TComparable` overload, so the comparison is specialized and the value is not boxed) or write a hand lower-bound loop with `<`. For keys that need custom order, pass a `readonly struct` comparer to the span overload. In Burst use Collections' `BinarySearch<T, U>` on native containers with a struct comparer.
- Do not apply when: searches are rare; exact-match lookups dominate and memory is not tight (a `Dictionary` was 2-5x faster than any binary search at every size in Z483-F10).
- Backends: Mono x64 and IL2CPP Release and Master x64 timed.
- Mechanism: `Array.BinarySearch<T>` validates its arguments, replaces a null comparer with `Comparer<T>.Default`, and runs the loop inside a try/catch with one `IComparer<T>` interface call per probe; `List<T>.BinarySearch` forwards to it. The span overload is an aggressive-inlining wrapper over an `Unsafe.Add` loop with a constrained `CompareTo`. On IL2CPP Release `int.CompareTo` and the generic body sit in different C++ files, so each probe stays a call; the hand loop avoids it.
- Evidence: F01-F01 (E5, E4, E1: 1,024 sorted `int`, Mono `Array.BinarySearch` 128 ns, `List<int>.BinarySearch` 133, span 82, hand loop 66; IL2CPP Master 105-145, 116-128, 53-54 and 33-34 ns; none allocates).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/data-structure-selection.md:7 (contradicts: "sorted array + binary search" for small hot N, see New errors); knowledge/algorithms/data-structure-selection.md:10 (agrees on sorted arrays; missing: which binary search).
- Verify: ARM64 timings.
- Verify result (2026-12-17, class D: hardware-limited (ARM64 timings); the rule states the limit (F01-F01, E5 on x64).
- Also relevant: Z483-F10 (homed in loops: branch-free search 2x branchy up to 32K keys on IL2CPP, 1.2x on Mono, Mono loses from 131K); I01-F18 (homed in loops: Burst x86 turns most branchless lower-bound forms back into branches); M06-F05 and E02-F10 (homed in loops: linear search shapes); ALGO-05 (enum keys); ALGO-19 (layouts for bulk queries).

### ALGO-19: For static sorted data queried in bulk, change the layout: Eytzinger while it fits in cache, S+ tree or prefetching Eytzinger beyond
- Class: benchmark-dependent; backend-specific (Mono/IL2CPP/Burst)
- Rule: For sorted keys that rarely change and are searched many times per frame: on Mono and IL2CPP, store them in Eytzinger (breadth-first) order while the array fits in L2/L3 (up to roughly 100k ints on the test machine); beyond that use a "touch-ahead" Eytzinger loop or a 16-key S+ tree. In Burst, build an S+ tree (16 keys per 64-byte node, child index = count of keys less than x, written as a plain counting loop with a constant 16 that Burst vectorizes) at every size; if the extra 1/16 index is unwanted, use Eytzinger with `Common.Prefetch(e + 16L * k, ...)`. Never add prefetches to a branchless pointer-form binary search in Burst on x86 (the select becomes a branch again). Allocate with 64-byte alignment (`NativeArray` or `UnsafeUtility.Malloc(size, 64, ...)`), never a pinned managed array (16-byte aligned). Check branch-freedom in the Burst Inspector.
- Do not apply when: the data changes between queries (the layouts are rebuilt on change); queries are few; latency-bound query chains (one query depends on the previous) gain less.
- Backends: Mono x64 and IL2CPP x64 timed; Burst 2.0.0 AVX2 and SSE4 timed through native DLLs; ARM64 asm read, not timed.
- Mechanism: Eytzinger order packs the top levels that every query touches into the first cache lines and makes the descent `k = 2k + (t[k] < x)` with no branch; one prefetch of `16k` covers four levels ahead. A B-tree layout with 16-key nodes cuts cache-line fetches from log2 n to log17 n. In RAM a branchless binary search waits on every dependent load while a branchy one overlaps some speculatively, which prefetching or wider nodes restore.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Mono and IL2CPP x64 | E5, E2 | Z326-F01 (E5, E2) | Eytzinger 1.6-2x branchy on Mono and 1.3-1.4x on IL2CPP in cache; in RAM only touch-ahead Eytzinger and the S+ tree stay at or below branchy; `Array.BinarySearch` 2-5x slower than a hand loop |
  | Burst AVX2 and SSE4 | E5, E4 | Z326-F02 (E5, E4) | S+ tree 2.4-4.6x branchy at every size (28 against 148 ns at 1M on AVX2); Eytzinger with prefetch 2.1x in RAM; prefetch added to the pointer form loses |
  | Burst (asm, x64 and ARM64) | E4, E2 | I01-F19 (E4, E2), I01-F20 (E4, E2) | branch-free Eytzinger descent and its prefetch; the 16-key node count loop vectorizes on SSE4, AVX2 and ARMv8 |

- Conflicts: none.
- Knowledge target: knowledge/algorithms/cache-friendly-layout.md:8 (extends; fixes.md: algorithms/cache-friendly-layout.md gap on prefetch); new file knowledge/algorithms/sorting-searching.md.
- Verify: ARM64 timings on all three backends; a latency-bound (dependent) query chain in Burst.
- Verify result (2026-12-17, class D (ARM64 on all three backends) and C kept (dependent chain in Burst): D: hardware-limited (ARM64 player and Burst ARM64); the rule states the limit. C kept: probe to build: "Burst job" a dependent query chain (next key = previous result) on the S+ tree, Eytzinger with prefetch and branchy binary search at 64k and 1M keys; changes: Rule's "Do not apply when ... latency-bound query chains gain less" (may turn into "lose") and the S+ tree "at every size" claim (Z326-F02, I01-F19, E5/E4).
- Also relevant: B14-F04 (homed in allocation-gc: Collections allocations are 64-byte aligned); I01-F18 (homed in loops).

### ALGO-20: Do not foreach SortedSet or SortedDictionary per frame; choose the ordered structure by change rate
- Class: default
- Rule: Iterating `SortedSet<T>` or `SortedDictionary<TKey,TValue>` with `foreach` allocates a `Stack<Node>` and its array per loop; `SortedList`'s `GetEnumerator` boxes. In per-frame code iterate `SortedList` with `for` over `Keys[i]`/`Values[i]` (allocation-free), or keep a sorted array plus span `BinarySearch`. Pick by change rate: mostly-read ordered data as a sorted array; moderate inserts as `SortedList` (O(n) insert, array lookups); frequent inserts into a large ordered set as a B-tree with 16-32-key array nodes and `int` child indices (hand-written; Unity's sorted collections are red-black trees of heap nodes or flat arrays, and Collections has no ordered tree). Keep a small maintained best-k set instead of re-sorting for nearest-of queries; use a hash for mixed writes and reads, a perfect hash for constant data, a Bloom or fuse filter for existence checks (ALGO-29).
- Do not apply when: the ordered collection is iterated rarely; lookups only (`Contains`, `TryGetValue`, `Min`/`Max` do not allocate).
- Backends: Mono x64 timed; IL2CPP same IL; B-tree numbers are native (E2).
- Mechanism: the `SortedSet<T>.Enumerator` constructor allocates `new Stack<Node>(2 * Log2(Count + 1))` (modern .NET still does); every insert allocates a `Node`; key lookups go through `KeyValuePairComparer` and an interface comparer. `SortedList` keeps separate key and value arrays, so its binary search touches only keys.
- Evidence: F01-F03 (E5, E4, E1: 64 items, `foreach` over `SortedSet` 1,969 ns and about 190 B, `SortedDictionary` 3,077 ns and about 190 B, `SortedList` 946 ns and 48 B, `LinkedList<int>` 266 ns and 0 B; lookups 60-99 ns, 0 B); I01-F21 (E2: B-tree with 32-key array nodes several times faster than pointer trees); I02-F22 (E2, E4: search structure by change rate; `SortedList` stores key and value arrays separately).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/data-structure-selection.md:10 (agrees on sorted arrays over `SortedDictionary`; extends with the enumeration allocation and the B-tree option).
- Verify: IL2CPP timing of the sorted collections; a Unity B-tree port.
- Verify result (2026-12-17, class C, deferred (IL2CPP timing of the sorted collections): no rule change, the allocations are IL-level and the same on both backends, and the Rule cites no IL2CPP time. C kept (Unity B-tree port): probe to build: "managed player" a hand B-tree with 32-key array nodes against `SortedSet`, `SortedDictionary` and `SortedList` for 100k mixed inserts and lookups, Mono and IL2CPP; changes: Rule "frequent inserts into a large ordered set as a B-tree with 16-32-key array nodes" and the Backends line "B-tree numbers are native (E2)" (F01-F03, I01-F21, I02-F22, E5/E2).

### ALGO-21: Write a fixed-capacity binary heap with direct priority compares; Unity 6.6 has no PriorityQueue
- Class: default
- Rule: For priority order (path search frontiers, event scheduling, top-k), write a fixed-capacity binary min-heap over parallel arrays (node ids and `int`/`float` priorities) that compares priorities with `<` directly, never through `Comparer<T>.Default` (an interface call in Unity, and boxing for enum priorities). Do not implement decrease-key: push a duplicate with the better priority and skip stale entries when popped. Build a heap from a batch with one O(n) bottom-up heapify, not n pushes. Keep the binary layout: a 4-ary heap (.NET's `PriorityQueue` layout) showed no reliable gain on Mono. In Burst write the same heap over a `NativeList`; Collections has no heap type.
- Do not apply when: the queue holds a handful of items (a linear scan for the minimum is fine); priorities are small integers within a known range (a bucket queue, ALGO-22).
- Backends: Mono x64 timed (inconclusive between arities); IL2CPP and Burst not measured.
- Mechanism: sift-up compares with parents only, sift-down with two children per level for a binary heap or four for a 4-ary one; the 4-ary layout halves the depth but adds compares per level, so the gain depends on memory latency against compare cost.
- Evidence: M03-F05 (E5, E2: .NET's 4-ary heap layout; Mono push plus pop of 65,536 nodes 261-563 ns per pair binary against 248-659 ns 4-ary, at 1M 588-848 against 526-877 ns, no consistent winner across four noisy runs).
- Conflicts: binary against 4-ary arity: unresolved (see Conflicts).
- Knowledge target: knowledge/algorithms/data-structure-selection.md:12 (agrees on a fixed-capacity array heap); fixes.md: algorithms/data-structure-selection.md gap item 1 (PriorityQueue missing; A11-F01).
- Verify: binary against 4-ary heap on IL2CPP Master and in Burst, quiet machine.
- Phase 2 (2026-12-13, Z813-F15, E5, i7-5930K): "IL2CPP and Burst not measured" (Backends line) is now measured for IL2CPP: the struct heap beats BlueRaja's `FastPriorityQueue` and `StablePriorityQueue` 2-6x on Mono and IL2CPP with incremental GC on (the 6.6 default; write barriers). Binary against 4-ary is still open (Z809.md Follow-ups).
- Timing pass T3 (2026-12-17, Z812-F17, Z812-F18, E5, i7-5930K; IL2CPP Master/LTCG): Verify answered with conditions, and the 4-ary conflict settled by them. 4-ary is 1.2-1.8x faster for random priorities at 64k on Mono, IL2CPP and Burst, and 1.3-1.5x faster in Burst with monotone priorities; it is 1.2-1.5x slower on Mono and IL2CPP with monotone (Dijkstra-like) priorities up to 64k and 1.4x slower in Burst at 1k random; at 1M the ratio stays 0.81-1.15 (Z812-F17). So the Rule's "binary" holds only for managed code with a monotone frontier. "Do not implement decrease-key" is wrong as a speed rule when D/n is about 1 or more: on random graphs (D/n 0.80 at out-degree 8, 4.57 at 400) decrease-key with a position array won 1.3-1.5x at 16k-64k nodes on all three backends and tied at 1M (Z812-F18); grids stay a tie (Z812-F16).
- Verify result (2026-12-17, class A: answered by the Timing pass T3 line below and Z812-F17: 4-ary is 1.2-1.8x faster for random priorities at 64k on Mono, IL2CPP and Burst, 1.2-1.5x slower with monotone priorities up to 64k in managed code, ratio 0.81-1.15 at 1M; candidate text wrong: the Rule's "Keep the binary layout ... no reliable gain", "Do not implement decrease-key" (wrong for D/n about 1 or more, Z812-F18) and the Backends line "IL2CPP and Burst not measured" (Z812-F17, Z812-F18, Z813-F15, E5, i7-5930K).
- Also relevant: E04-F24 (homed in ALGO-24: `PriorityQueue` absent); ALGO-05 (enum priorities box); E07-F32 (homed in ALGO-26: heapify once, skip it when all keys are equal).

### ALGO-22: Run grid BFS, Dijkstra and A* on flat arrays indexed by cell id, with a hand heap and lazy reset
- Class: default
- Rule: On grids, use an `int` cell id (`y * width + x`) into flat arrays (`int[] cameFrom`, `int[]` or `float[] costSoFar`, a `ulong[]` bitset or `bool[]` for walls and reached) instead of `Dictionary`/`HashSet` keyed by a location struct. Frontier: the hand binary heap with duplicates (ALGO-21) for Dijkstra and A*; for BFS a power-of-two ring buffer or two alternating per-layer lists. Generate neighbours from a static offset table (4 or 8 deltas plus an x-bounds check for row wrap) or into a reused buffer, never through a `yield return` method. Reset per-search state lazily: keep a list of touched cells, or a per-cell search stamp where a stale stamp means unvisited. With small integer edge costs, a bucket queue (Dial's: a ring of maximum weight + 1 buckets) gives O(1) push and pop. Use `int` costs when costs are integral. Never copy a sample's own `PriorityQueue` placeholder class: in Unity it compiles without a name clash and dequeues in O(n).
- Do not apply when: the graph is not a grid or the node count is unbounded (then tables keyed by node with `IEquatable` keys, ALGO-04); NavMesh pathfinding (out of scope).
- Backends: Mono, IL2CPP and Burst (same arrays as `NativeArray`s in a job); no end-to-end timing in Unity.
- Mechanism: search cost is nodes expanded times (neighbour generation + table lookups + queue operations); integer cell ids turn every table into direct indexing, leaving the frontier as the only log-time structure; `yield return` allocates an iterator and pays interface calls per step; clearing per-search arrays costs O(cells) per query.
- Evidence: Z796-F07 (E1; Unity facts at E4 and E5 through the findings it cites: absent `PriorityQueue`, M03-F05 (homed in ALGO-21) heap timing, Z031-F03 (homed in ALGO-23) queue timing).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/data-structure-selection.md:12 (agrees); knowledge/algorithms/data-structure-selection.md:8 (agrees: direct indexing); new file knowledge/algorithms/specialized-structures.md.
- Verify: Z796-F07's proposed probe: 256 x 256 grid A* with random walls, dictionary-and-placeholder shape against flat arrays plus a binary heap, and a binary heap against a bucket queue with `int` costs, in Mono, IL2CPP and Burst players.
- Phase 2 (2026-12-13, Z796-F08, Z812-F16, E5, i7-5930K): answered. Flat arrays plus the struct heap take 2.1-2.9 ms per 256 x 256 search on IL2CPP and Burst, 4.2-4.8 ms on Mono; int-keyed dictionaries cost 1.5-2.2x that; add the bucket queue for small integer costs (1.6-2.5x faster than the heap). On grids duplicate insert and decrease-key tie within about 7%; Z812-F08's 1.4x figure holds for sparse random graphs, not grids. IL2CPP trap: default struct `GetHashCode` is a per-type constant XOR the fields, so an `(x, y)` key on a 256 grid has only 256 distinct hashes (Red Blob A* sample 400-600x slower per node).
- Timing pass T3 (2026-12-17, Z812-F18, E5, i7-5930K): the Phase 2 line's "Z812-F08's 1.4x figure holds for sparse random graphs" does not hold in Unity: on random graphs of out-degree 8 and 400 decrease-key beat duplicate insert 1.3-1.5x on Mono, IL2CPP and Burst (tie at 1M nodes); duplicates stay the default for grids only.
- Verify result (2026-12-17, class A: answered by the Phase 2 and Timing pass T3 lines below: the 256 x 256 shapes and the bucket queue are timed on Mono, IL2CPP and Burst (Z796-F08, Z812-F16, E5, i7-5930K); candidate text wrong: the Rule's duplicate-insert default is right for grids only, decrease-key with a position array won 1.3-1.5x on random graphs (Z812-F18, E5).
- Also relevant: I02-F30 (homed in ALGO-08: bitsets); B14-F14 (homed in ALGO-37: `NativeQueue` is built for parallel enqueue).

### ALGO-23: Use Queue<T> for tens of items per frame and a power-of-two ring buffer for thousands
- Class: benchmark-dependent
- Rule: `Queue<T>` (presized through its capacity constructor; it has no `EnsureCapacity` in 6.6) is fine for queues that move tens of items per frame. For queues that move thousands of items per frame on one thread (BFS, flood fill, event or command queues), write a ring buffer over a power-of-two array: wrap with `(i + 1) & mask`, `AggressiveInlining` on enqueue and dequeue, growth in a separate no-inlining method, and slot clearing only when `RuntimeHelpers.IsReferenceOrContainsReferences<T>()` is true. Enumerate a queue with its struct enumerator, not through `IEnumerable<T>`. Call `Array.Reverse` on a typed array, not through a variable of type `Array` (the non-generic overload boxes).
- Do not apply when: the queue is shared across threads (`ConcurrentQueue<T>`, CONC-11; `NativeQueue<T>` in Burst, ALGO-37); a mask's power-of-two capacity wastes too much memory (compare-and-reset wraps any capacity at the cost of a branch).
- Backends: Mono x64 and IL2CPP x64 timed.
- Mechanism: Unity's `Queue<T>` has corefx#26087's shape (locals for head and array, a compare-and-reset `MoveNext` helper, guarded clears), but Mono inlines only bodies under 20 IL bytes unless marked, so `MoveNext` stays a call and an enqueue-dequeue pair makes four calls. `Enqueue` grows to max(2 x length, length + 4) through a 64-bit multiply and divide.
- Evidence: Z031-F03 (E5, E4, E2, E1: 16-item queue, enqueue plus dequeue `Queue<int>` 13.1-14.3 ns on Mono and 10.4-12.2 on IL2CPP against 6.0-8.0 and 6.4-7.0 ns for the hand ring; `List<int>.Add` plus `RemoveAt(0)` 43.8-49.0 and 19.0-22.7 ns; no steady-state allocation); E01-F19 (E1, E4: `Array.Reverse<T>`, LINQ `SequenceEqual` over `IList<T>`, `ArrayPool` trimming and `Queue<T>` carry the .NET Core 2.1 code in Unity; the non-generic `Array.Reverse(Array)` boxes).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md:11 (agrees that `Queue<T>` is a ring buffer; contradicts on `Channel<T>`; fixes.md: algorithms/collection-internals.md L11); knowledge/algorithms/data-structure-selection.md:9 (fixes.md: algorithms/data-structure-selection.md L9).
- Verify: ARM64 timings; IL2CPP Master.
- Verify result (2026-12-17, class D (ARM64 part) and C, deferred (IL2CPP Master): ARM64 timing is hardware-limited (ARM64 player); the rule states the limit. IL2CPP Master changes no rule text, the Rule cites no queue time and the ring against `Queue<T>` gap holds on IL2CPP Release (Z031-F03, E5).
- Also relevant: NUMERICS-26 (ring-buffer wrap); CONC-11.

### ALGO-24: Write the C# 9 shapes of the .NET 6+ collection APIs that Unity 6.6 lacks
- Class: default
- Rule: Unity 6.6's class library has no `CollectionsMarshal` (no `GetValueRefOrNullRef`, `GetValueRefOrAddDefault`, `AsSpan`, `SetCount`), no `PriorityQueue`, no `EnsureCapacity` on `List<T>`/`Stack<T>`/`Queue<T>`, no span `AddRange`/`InsertRange`, no `Enumerable.Order`, `MinBy`, `Chunk` or `TryGetNonEnumeratedCount`, and no shared empty enumerators. Substitutes: keep large struct values in a `T[]` (or a hand array-plus-count list) and map keys to indices with `Dictionary<TKey, int>`, then work on `ref array[index]`; set `List<T>.Capacity`; write a hand heap (ALGO-21). Never enumerate a collection through `IEnumerable<T>` in hot code, even when it is empty. Call span helpers explicitly with `.AsSpan()` (`a.AsSpan().SequenceEqual(b)`, `a.AsSpan().IndexOf(v) >= 0` instead of `Contains`). Copying a `Dictionary` through its `IDictionary` constructor rehashes every entry in Unity. If Unity ever raises the language version to C# 14, review array `Reverse()` calls: they rebind to the in-place span `Reverse`.
- Do not apply when: the API is in the 6.6 surface (`Dictionary.TryAdd`, `Remove(key, out value)`, `EnsureCapacity` on `Dictionary`/`HashSet`, `HashSet.TryGetValue`, `ToHashSet` compile).
- Backends: Mono and IL2CPP (unityjit and unityaot IL; Unity's Roslyn at C# 9); Roslyn 5.12 at C# 13 and 14 for the rebinding.
- Mechanism: the class library is corefx-era (netstandard 2.1); the missing members need no runtime support, so each has a short C# 9 equivalent. At C# 14 the compiler's implicit span conversions make `MemoryExtensions` overloads better matches for arrays than `Enumerable` ones.
- Evidence: E04-F24 (E4, E1, E2: `CollectionsMarshal` ref access, `EnsureCapacity` on `List`/`Stack`/`Queue`, `PriorityQueue` and the bucket-copying dictionary clone are absent); C02-F14 (E1, E4: `CollectionsMarshal` and `ValueListBuilder` unavailable; index-map and stack-first substitutes); E06-F14 (E4, E1, E2: .NET 8's empty-enumerator singletons, span `List<T>` growth and LINQ additions absent; the compile probe of what is present); A14-F33 (E2, E4: C# 14 rebinds array `SequenceEqual` to the span version and `Reverse()` to an in-place reverse).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/span-family.md:24-25 (contradicts; fixes.md: span-simd-concurrency/span-family.md L24); knowledge/algorithms/collection-internals.md:7 (contradicts; fixes.md: algorithms/collection-internals.md L7).
- Verify: nothing for 6.6; recheck when Unity ships a newer class library or C# version.
- Verify result (2026-12-17, class A: no open part for 6.6; the class library is fixed (netstandard 2.1), recheck when Unity ships a newer class library or C# version needs a new Unity release, not a probe now (E04-F24, C02-F14, E06-F14, E4/E1).
- Also relevant: COMPAT-07 (no modern APIs); COMPAT-10 (BCL extensions); COMPAT-27 (do not fake `List<T>` layout for span access); A11-F01 (homed in unity-compat).

### ALGO-25: Look up span or byte keys without allocating through value-type keys or a span-aware hand table
- Class: default
- Rule: 6.6 has no alternate lookups (`GetAlternateLookup`, `IAlternateEqualityComparer`, `HashCode.AddBytes`), and a span cannot be a generic argument in C# 9, so a `Dictionary<string, T>` cannot be queried with a `ReadOnlySpan<char>` without allocating a string. In hot parsing paths, map text to value-type keys (ids, enums, packed ints) once at load, intern the strings once, or write a small table (`string[]` keys, `TValue[]` values, `int[]` buckets) whose hash is computed the same way for a string and a span, compare with `SequenceEqual`, and return the value by `ref`.
- Do not apply when: the lookup is cold; the key set is tiny (a `switch` or scan, STR-12).
- Backends: Mono and IL2CPP (API absence in the netstandard 2.1 reference and unityjit mscorlib); the hand table is plain C# 9.
- Mechanism: the .NET 9 design hashes the span form and the stored form identically and materializes a key only on insert; the hand table does the same with its own hash.
- Evidence: E07-F31 (E2: alternate lookups need C# 13 `allows ref struct` and .NET 9 types; the hand-table shape); M02-F17 (E2, E4: span lookups absent in 6.6; value-type keys or a span-aware hand map instead).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md:6 (extends: allocation-free span-keyed lookup).
- Verify: a Unity timing of a span-aware hand table against `Dictionary<string,T>` with a string allocated per lookup.
- Verify result (2026-12-17, class C kept: probe to build: "managed player" a span-aware hand table (`string[]` keys, `int[]` buckets, `ref` return) against `Dictionary<string,T>` with a string allocated per lookup (`Substring` of a char buffer), Mono and IL2CPP, 8 and 200 keys, with GC allocation; changes: Rule's advice order (hand table against value-type keys or interning) and its "default" class (E07-F31, M02-F17, E2).
- Also relevant: STR-12 (map string keys to ints); ALGO-11 (the hash must not be persisted).

### ALGO-26: Copy sets with the copy constructor, decide set relations by count first, and skip work the data already settles
- Class: default
- Rule: Copy a set with `new HashSet<T>(source, source.Comparer)` (Unity's constructor clones the storage when the comparers match), not an empty set plus `UnionWith` (re-adds every element). In hand-written set relations compare counts first (a larger set cannot be a subset; equal counts plus subset means equality) and stop at the first decisive element; for two sorted sequences with the same order, equal counts plus one lock-step walk decide equality without a temporary set. Build a hand heap from a batch with one heapify, and skip it when all keys are equal. For read-mostly string sets, test a `ulong` bitmap of present key lengths (bit `min(len, 63)`) before hashing. For results that are usually tiny, fill a `stackalloc` buffer first or count in a first pass and allocate the exact array. Copy contiguous data with `Array.Copy`/`Span<T>.CopyTo`, not an element loop. Operate on bit sets a word at a time.
- Do not apply when: the comparers differ (the copy constructor then re-inserts, which is correct); sets are tiny and cold.
- Backends: any; Unity's `HashSet<T>` (corefx 5b4edb9b) read.
- Mechanism: each shortcut removes hashing or comparisons the data already settles; Unity's `HashSet<T>.SetEquals` and related operations already take a count-plus-membership fast path for same-comparer sets, but `UnionWith` never clones.
- Evidence: E09-F14 (E1, E4, E2: .NET 11 collection changes reduced to rules a Unity project applies by hand; Unity's `HashSet` constructor already clones a same-comparer source); E07-F32 (E2: early exits in set relations, skipped heapify, two copies instead of three in `List.Insert`, a length bitmap before string lookups; not timed on Unity).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/complexity-discipline.md:11 (agrees: early-outs); knowledge/algorithms/antipatterns-a7-a12.md:8 (agrees: word-at-a-time bit sets).
- Verify: Unity timings of the copy constructor against `UnionWith` and of the length-bitmap pre-filter.
- Verify result (2026-12-17, class C, deferred (copy constructor against `UnionWith`): no rule change, the clone against re-add is read in Unity's `HashSet` source (E09-F14, E4). C kept (length-bitmap pre-filter): probe to build: "managed player" `ulong` length bitmap before `HashSet<string>.Contains` on mostly-missing keys against the lookup alone, Mono and IL2CPP; changes: Rule sentence "For read-mostly string sets, test a `ulong` bitmap of present key lengths" (E07-F32, E2).
- Also relevant: ALGO-03 (single lookups, E09-F14's rule 2); ALGO-01 (pre-sizing, its rule 3); ALGO-02 (never drain a list from the front).

### ALGO-27: Use FrozenDictionary and FrozenSet only for build-once tables, and only after measuring them on Unity
- Class: benchmark-dependent
- Rule: `FrozenDictionary`/`FrozenSet` are available in 6.6 without a package (System.Collections.Immutable 8.0 is a BCL extension), but the runtime copy is the netstandard 2.0 build: it has the specialized string and integer strategies but no vector code, and its speed on Mono and IL2CPP is unmeasured. Consider them only for tables built once at load and read many times, measure against a pre-sized `Dictionary` with a good comparer first, and never use them for a table that changes after construction. .NET 10's array-backed strategy for dense integer and enum keys is absent; use direct indexing there (ALGO-08).
- Do not apply when: the table is mutated after construction; build time matters (frozen construction does extra analysis).
- Backends: Mono and IL2CPP (API present, speed unmeasured); IL2CPP dispatch cost inferred, not read.
- Mechanism: construction analyses the keys once and picks a specialized lookup (for strings, by length buckets and distinguishing character ranges); lookups go through an abstract class, which on IL2CPP is a virtual call (E0 inference).
- Evidence: C12-F14 (E4, E2, E0: present in 6.6 as the netstandard 2.0 build with string and integer strategies and no vector code; about 50% faster than `Dictionary` on .NET 8; Unity speed unmeasured).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md:10 (outdated: "needs .NET 8+"; fixes.md: algorithms/collection-internals.md L10).
- Verify: a Mono and IL2CPP timing of `FrozenDictionary<string,T>` and `<int,T>` against `Dictionary` with an ordinal comparer.
- Verify result (2026-12-17, class C kept: probe to build: "managed player" `FrozenDictionary<string,T>` and `<int,T>` against a pre-sized `Dictionary` with `StringComparer.Ordinal`, Mono and IL2CPP, 16 and 4,096 keys, hits and misses; changes: Rule "consider them only for tables built once" and the Backends "speed unmeasured" line (C12-F14, E4/E2).
- Also relevant: A02-F11 (homed in unity-compat); E08-F14 (homed in ALGO-08).

### ALGO-28: Search for many characters or substrings with a set built once, never one search per needle
- Class: default
- Rule: Unity 6.6 has no `SearchValues`. For a set of characters, build it once as two `ulong` masks for chars 0-127 (or a `static readonly` bit array for wider ranges) and scan with a plain loop; a range test beats any table when the set is one or two ranges. For 2 to about 10 short ASCII needles, prefilter with a first-character set (both cases) or a `switch` on `(char)(c | 0x20)` when all first characters are letters, then confirm with an ordinal comparison. For many needles (word filters, tag lists), build an Aho-Corasick automaton once into flat arrays (`int[] next` indexed `state * alphabet + symbol`, `int[] fail`, `int[] outputs`), so the search is one load per character. For equal-length needles, Rabin-Karp with a set of needle hashes. In Burst over bytes, use the two-table nibble lookup (`pshufb` on x86, `tbl` on ARM64) followed by a movemask scan. Never run one full search per needle.
- Do not apply when: one needle (use the string or span search, STR-13); the text is short and cold.
- Backends: Mono and IL2CPP for the scalar shapes; Burst for nibble tables (not compiled or timed here).
- Mechanism: `string.IndexOfAny(char[])` rebuilds a probabilistic map on every call and the span overload with more than 3 values is O(n*m) in Unity; precomputing the set moves the analysis out of the loop; an automaton visits each character once regardless of needle count.
- Evidence: E06-F11 (E2, E4, E0: .NET's `SearchValues` strategies, absent in 6.6; precomputed bitmap and Burst nibble-table rules); E07-F25 (E2: multi-string search algorithms and their C# 9 hand shapes; not timed on Unity).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/string-parsing.md (missing: multi-needle search); new file knowledge/algorithms/specialized-structures.md.
- Verify: Unity timings of the first-character prefilter and of an Aho-Corasick table against repeated `IndexOf`.
- Verify result (2026-12-17, class C kept: probe to build: "managed player" first-character prefilter and an Aho-Corasick flat-array automaton against one `IndexOf` per needle over 4 KB text with 4, 16 and 100 needles, Mono and IL2CPP; changes: Rule's needle-count thresholds ("2 to about 10", "many needles") and "never run one full search per needle" (E06-F11, E07-F25, E2/E4).
- Also relevant: STR-13, STR-14 (substring and char-set search); E01-F11 (homed in strings-serialization).

### ALGO-29: Put an approximate membership filter in front of expensive lookups over a static key set
- Class: benchmark-dependent
- Rule: When most queries against a large, static key set miss and the real lookup is expensive (disk, network, a large table), test a binary fuse 8 filter first (about 9-10 bits per key, 0.39% false positives, immutable, built at load or offline with seed retries) or a word-aligned Bloom filter (12 bits per key, about 1%, supports incremental `Add`). Both answered in about 10-17 ns on x64 Mono, 2-10x faster than `HashSet<ulong>.Contains` and 20x smaller. Use 16-bit fingerprints for a 1/65,536 rate at twice the size; a 4-wise fuse saves about 5% space for about 30% slower queries; xor+ is superseded. Port with plain 64-bit arithmetic (both port to C# 9 and Burst); do not adopt FastIndex as is: its delegate indexers cost 2-4x and its source carries "All Rights Reserved" against a GitHub MIT label.
- Do not apply when: the set changes often (fuse filters are immutable); false positives are not acceptable without a confirming lookup; the set is small enough that a `HashSet` fits in cache.
- Backends: Mono x64 timed; Burst asm read on three targets; native C++ numbers for the variants (E2).
- Mechanism: a fuse filter stores one fingerprint per about 1.13 keys and answers with three loads and an XOR; construction peels a hypergraph and retries on failure. A word-aligned Bloom filter reads one 64-bit word and tests 5 bits.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Mono x64 and Burst asm | E1, E2, E4, E5 | Z092-F06 (E1, E2, E4, E5) | C# 9 ports of fuse 8 and word-aligned Bloom: 10-17 ns per query, 2-10x faster than `HashSet<ulong>`, 20x smaller |
  | Mono x64 (library) | E5, E2 | Z555-F11 (E5, E2) | FastIndex `Contains` beat `HashSet<ulong>` 2.4-4x on hits, but `Index` cost 2-4x `Contains` and ranged from slower to faster than `Dictionary<ulong,int>`; contradictory license text |
  | native C++ | E2, E0 | Z083-F07 (E2, E0) | 4-wise fuse, 16-bit fingerprints, xor+ trade-offs; segment pre-sort speeds construction |

- Conflicts: none.
- Knowledge target: knowledge/algorithms/data-structure-selection.md:11 (extends: approximate membership beside exact bitmaps); new file knowledge/algorithms/specialized-structures.md.
- Verify: IL2CPP and Burst timings of the fuse filter; construction time with the segment pre-sort.
- Verify result (2026-12-17, class C kept (IL2CPP and Burst) and C, deferred (segment pre-sort): probe to build: "managed player" the fuse 8 filter and word-aligned Bloom query against `HashSet<ulong>` on IL2CPP, plus "Burst job" the same queries inside a job; changes: Rule "Both answered in about 10-17 ns on x64 Mono, 2-10x faster than `HashSet<ulong>.Contains`" and the Backends line. Construction time with the segment pre-sort is C, deferred: no rule change, the Rule states no construction time (Z092-F06, Z083-F07, E5/E2).

### ALGO-30: Pick a weighted random item by linear scan up to about 128 items and with a Fenwick tree above
- Class: benchmark-dependent
- Rule: For weighted picks where weights change between picks (loot tables, AI utility selection, spawn weights): keep a flat weight array and scan up to about 128 items; from a few hundred items, or when picks dominate, use a 1-based Fenwick tree of n + 1 entries. Never rebuild a prefix-sum array per update when every pick follows an update (it lost to both at every size); a prefix array plus binary search fits only weights that change rarely (not timed). Prefer `int` weights (exact sums); float weights accumulate rounding in Fenwick nodes, so rebuild periodically. In Burst, build prefix-tree predicates with masks (`s += t[k] & -(k & 1)`), not ternaries on loaded values, which kept a branch.
- Do not apply when: weights never change (precompute an alias table or a prefix array once).
- Backends: Mono x64 and IL2CPP x64 timed; Burst asm on SSE4 and ARMv8 read.
- Mechanism: the scan costs O(n) per pick and O(1) per update; the Fenwick tree costs O(log n) for both. Pointer and recursion removal and mask predicates let prefix-tree node loads overlap.
- Evidence: Z326-F04 (E5, E2: one update plus one pick per operation; Mono n=128 linear 76 ns, Fenwick 92; n=512 252-254 against 111-112; n=16,384 7,602-8,349 against 160-162; IL2CPP n=512 174-184 against 72, n=16,384 5,107-6,283 against 108-109; prefix array slowest throughout); I01-F22 (E4, E2: segment and Fenwick tree layouts; the ternary form kept a branch in Burst, the mask form did not).
- Conflicts: none.
- Knowledge target: new file knowledge/algorithms/specialized-structures.md.
- Verify: Burst timings; ARM64.
- Verify result (2026-12-17, class D (ARM64 part) and C kept (Burst): ARM64 is hardware-limited (ARM64 player); the rule states the limit. Probe to build: "Burst job" linear scan against Fenwick pick-and-update at 128, 512 and 16,384 `int` weights, mask-form tree; changes: Rule "scan up to about 128 items, Fenwick above" for Burst (the Backends line times Mono and IL2CPP only) (Z326-F04, I01-F22, E5/E4).

### ALGO-31: Start spatial partitioning with a flat uniform grid rebuilt by counting sort
- Class: default
- Rule: For proximity queries over many moving objects, start with a flat uniform grid: rebuild it each frame by counting sort (cell index per element, prefix sum of counts, scatter the element indices or the elements themselves into one contiguous array), which needs no removal logic and scans each cell contiguously; avoid per-cell linked lists of objects. Move to hierarchical or adaptive structures only for clumped or sparse worlds. When cells are keys of a hash map, mix the packed cell key (ALGO-10).
- Do not apply when: n is small (all-pairs is cheaper); the world is mostly empty or heavily clumped (a flat grid then costs memory or degrades to all-pairs per cell).
- Backends: any; no Unity numbers.
- Mechanism: storing objects by position turns all-pairs O(n²) checks into checks against neighbouring cells; moving objects must be re-filed, which a per-frame rebuild does in two linear passes.
- Evidence: I02-F25 (E2: spatial partition trade-offs; flat grid first; non-spatial axes partition the same way).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/data-structure-selection.md:13 (agrees; fixes.md: algorithms/data-structure-selection.md gap item 2).
- Verify: a Unity timing of a counting-sorted grid against per-cell lists and against `NativeParallelMultiHashMap` in Burst.
- Verify result (2026-12-17, class C kept: probe to build: "Burst job" a counting-sorted flat grid against per-cell lists and `NativeParallelMultiHashMap` for 10k and 100k moving points (rebuild plus neighbour query), plus the managed counting sort in a "managed player"; changes: Rule "start with a flat uniform grid rebuilt by counting sort" and "avoid per-cell linked lists" (I02-F25, E2; no Unity numbers).
- Also relevant: I01-F10 (homed in memory-layout: pointer chasing per unit).

### ALGO-32: Precompute at build or load time, prefer tables to long case lists, and run staleness-tolerant work less often
- Class: default
- Rule: Move constant work before the program runs (Entities bakers, ScriptableObject or asset post-processing, `const` and `static readonly` data); in hot interpreter-like code prefer lookup tables to long `case` lists; cache results across frames with explicit invalidation; run work that tolerates staleness (NPC path finding, sensing) at a lower rate and stagger it across frames so it does not spike every Nth frame. `ReadOnlySpan<byte>` over a constant initializer is static data without allocation; Burst evaluates `static readonly` arrays from initializers at compile time.
- Do not apply when: the cache's memory or invalidation logic costs more than the work; reduced frequency causes visible pops the design cannot accept.
- Backends: any; Burst compile-time evaluation per the Burst manual.
- Mechanism: precomputation and caching remove repeated work; rate reduction trades accuracy for time; a dense integer `switch` already compiles to a jump table.
- Evidence: B13-F06 (E0: build-time work, caching, intermittent execution, staggering); C02-F31 (E1, E4: precomputed metadata and tables over case lists; Unity's static data and Burst facts).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/complexity-discipline.md:12 (agrees: amortize); knowledge/algorithms/antipatterns-a1-a6.md:11 (agrees: cache plus dirty flag); knowledge/algorithms/antipatterns-a7-a12.md:6 (agrees: polling tick).
- Verify: nothing.
- Verify result (2026-12-17, class A: no open part; nothing to verify (B13-F06, C02-F31, E0/E1).
- Also relevant: COMP-35 (small lookup tables on IL2CPP); COMP-44 (switch).

### ALGO-33: Use Collections containers for data Burst touches; keep managed-only data in BCL collections
- Class: benchmark-dependent; backend-specific (Burst against managed code)
- Rule: Put data that Burst jobs read or write in Collections containers. For data that only managed (non-Burst) code touches, keep `List<T>`, `Dictionary`, `Queue<T>`: in managed code with safety checks on (the Editor), Native containers are often slower than their BCL equivalents. Do not judge a Native container's cost from Editor profiling of managed code, since the checks run only in the Editor. A `NativeList` is a pointer to a separately allocated `UnsafeList` header plus a safety handle: creating one makes two allocations, and every element access loads the header before the data pointer; prefer the `Unsafe*` twin only where that extra load shows in a Burst profile or for containers nested inside other containers (Native containers cannot nest), accepting the lost safety checks. Treat the package's benchmark pages as direction only.
- Do not apply when: managed code passes the data to jobs every frame (converting between BCL and native containers costs more than either); safety checks matter more than the load (keep `Native*`, the knowledge default).
- Backends: Burst (safety off: Native and Unsafe close); managed code in the Editor (safety on: large gaps); players have no safety checks but keep the header indirection.
- Mechanism: `NativeList<T>` holds only a pointer to an `UnsafeList<T>` header plus, in checked builds, an `AtomicSafetyHandle` and an index hint; structural operations bump the handle's secondary version, invalidating `AsArray()` views. A value-type `UnsafeList<T>` keeps the data pointer, length, capacity and allocator inline in one allocation.
- Evidence: B14-F03 (E4, E3, E1: Native container layout from 6.6.0 source; 100k `Add` calls in managed code with safety on `UnsafeList` 0.166 ms against `NativeList` 0.400 ms on the package page); B14-F20 (E3: package pages, i9-9900KS, Unity 2022.3.6f1 Editor: managed with checks `NativeList` 0.4-0.7x of `List<T>` and queues about 0.6x; Burst with checks off `NativeList` foreach 6.5-10x, `NativeHashMap` lookups 4-7x at 10k-100k entries; hash map growth by insertion about 0.6x and enumeration about 0.5x even under Burst).
- Conflicts: the package documentation says Native and Unsafe do not differ significantly with checks off; its own benchmarks agree for Burst but show large gaps in managed code with checks on (not a conflict once the condition is stated).
- Knowledge target: knowledge/jobs-burst-dots/job-system.md:37 (agrees on `Native*` by default; extends with the header indirection; fixes.md: jobs-burst-dots/job-system.md L37); knowledge/zero-gc/library-selection.md:12 (agrees); fixes.md: algorithms/container-costs.md gap item 1 (native containers and the Editor safety-check cost; now backed at E3 and E4); new file knowledge/algorithms/native-containers.md.
- Verify: a 6.6 player timing (no checks) of `List<T>`, `NativeList` and `UnsafeList` in managed code and in Burst, on the test machine (the package numbers are 2022.3 Editor on another CPU).
- Verify result (2026-12-17, class C kept: probe to build: "managed player" and "Burst job" `List<T>`, `NativeList<T>` and `UnsafeList<T>` indexed read, sum and `Add` of 100k ints in a Mono and IL2CPP Release player (no checks) and inside a Burst job; changes: Rule "For data that only managed (non-Burst) code touches, keep `List<T>`, `Dictionary`, `Queue<T>`" and the Backends line (the package numbers are E3, 2022.3 Editor, another CPU) (B14-F03, B14-F20, E4/E3).
- Also relevant: MEAS-17 (do not cite the package performance pages as rule evidence; Z059-F02 homed in measurement); B14-F02 (homed in burst-jobs: checks only in the Editor).

### ALGO-34: Pre-size NativeList and UnsafeList; growth is always allocate, copy, free, and capacities round up
- Class: default
- Rule: Pass the expected capacity to the constructor or call `SetCapacity` when the final size is known; every growth allocates a new buffer, copies the live elements and frees the old one. Expect rounding: capacity becomes at least one cache line of elements, then the next power of two (a list created with capacity 1 holds 16 `int`s; a capacity of 1,000 `int`s allocates 1,024), and `Add` beyond capacity doubles; `TrimExcess` resizes to exactly `Length`. Do not rely on `UnsafeList.Length = n` producing zeros: unlike `NativeList.Length`, it grows without clearing, and `Resize` leaves new elements uninitialized by default. Use `RemoveAtSwapBack` (O(1)) when order does not matter; `RemoveAt` shifts the tail with a scalar loop, while `RemoveRange` and `InsertRange` use block copies.
- Do not apply when: the list stays small and short-lived (each still costs 64 bytes plus the header).
- Backends: all (Collections 6.6.0 source); Burst and managed code alike.
- Mechanism: the built-in allocators report realloc as unsupported, and `UnsafeList.ResizeExact` does not ask for it; hash maps resize the same way and then rehash (ALGO-35). With power-of-two growth the copies are amortized, but each can be a visible spike for large lists.
- Evidence: B14-F05 (E4: `AllocatorManager.TryLegacy`, `UnsafeList.ResizeExact`, `HashMapHelper.ResizeExact`); B14-F06 (E4: `SetCapacity`, `Resize`, `Length` setters, `RemoveAt`).
- Conflicts: none.
- Knowledge target: knowledge/algorithms/data-structure-selection.md:16 (agrees: pre-allocate); new file knowledge/algorithms/native-containers.md.
- Verify: the cost of a growth spike for large lists in a player (not timed).
- Verify result (2026-12-17, class C, deferred: no rule change; the Rule already says pre-size, and growth is allocate, copy, free (read in B14-F05), so a spike timing changes no rule text or number it cites (B14-F05, B14-F06, E4).

### ALGO-35: Pre-size NativeHashMap, give its keys well-mixed low hash bits, and do not enumerate it per frame
- Class: default
- Rule: `NativeHashMap`/`NativeHashSet` (and their `Unsafe` twins) take the bucket as the key's raw `GetHashCode()` masked to a power-of-two bucket count, so custom keys need a hash with well-mixed low bits (ALGO-10). Every map allocates at least 256 entries plus 512 buckets (about 5 KB for `int` to `int`), so avoid many small maps. Pre-size: growth allocates a new block and re-inserts every key. Enumeration walks every bucket, proportional to capacity, not count; keep a separate dense list of keys when you iterate every frame.
- Do not apply when: several job threads write concurrently (ALGO-36).
- Backends: Burst (Burst 2.0.0 disassembly of a lookup loop) and managed callers (same source).
- Mechanism: values, keys, a `next` index array and buckets sit as consecutive arrays in one allocation; buckets are chains of entry indices; the bucket count is twice the entry capacity, rounded to a power of two; removal pushes the entry on a free list.
- Evidence: B14-F10 (E4, E3: `UnsafeHashMap.cs` `HashMapHelper` in 6.6.0; package benchmarks for lookup, growth and enumeration).
- Conflicts: none.
- Knowledge target: new file knowledge/algorithms/native-containers.md; knowledge/zero-gc/library-selection.md:12 (agrees).
- Verify: a Burst timing of lookups with raw `int3` keys against mixed keys (bucket counts are computed in Z555-F01; time not measured).
- Phase 2 (2026-12-13, Z794-F06, E5, i7-5930K): enumeration visits bucket order, so out of cache each entry is a miss (Burst 2.2 ns per item at 1k, 22 ns at 1M); B14-F10's "enumeration 0.5x `Dictionary`" holds only at 1M.
- Verify result (2026-12-17, class A (raw int keys) and C, deferred (`int3`): raw `int` keys in `NativeHashMap` were timed in Burst: sparse ids hit 4.0 ns against 1.6 ns dense at 1k and miss 4.4 against 0.6 ns (Z794-F06, E5, i7-5930K). `int3` timing is C, deferred: no rule change, the Rule says custom keys need mixed low bits and Z555-F01 computed the bucket counts (Z555-F01, B14-F10, E4).
- Also relevant: Z555-F01 (homed in ALGO-10); E05-F08 (homed in ALGO-07: masking against Unity's `Dictionary` prime modulus).

### ALGO-36: Use NativeParallelHashMap only for parallel writers, sized before the job
- Class: default
- Rule: Choose `NativeParallelHashMap`/`NativeParallelHashSet` only when several job threads insert concurrently through `ParallelWriter`; size the capacity before scheduling, because the parallel writer cannot grow the map and throws when every entry is used. Single-threaded code uses `NativeHashMap` (no per-thread header and no atomics). The writer needs the job thread index (`[NativeSetThreadIndex]` or the `threadIndexOverride` overloads).
- Do not apply when: writes happen on one thread.
- Backends: Burst (Burst 2.0.0 disassembly of a `ParallelWriter.TryAdd` job) and Collections 6.6.0 source.
- Mechanism: the header holds one free-list head per job thread on its own cache line; a writer grabs 16 unused entries with one atomic add, steals from other threads' lists with compare-exchange when both run out, and links each new entry into its bucket with a compare-exchange on the bucket head after a lookup, re-checking for a concurrent insert of the same key.
- Evidence: B14-F11 (E4, E3: `UnsafeParallelHashMap.cs` `AllocEntry`, `TryAddAtomic`, `AllocateHashMap`; package page: the parallel map far ahead of `ConcurrentDictionary` for insert and growth).
- Conflicts: none.
- Knowledge target: new file knowledge/algorithms/native-containers.md.
- Verify: nothing beyond the package numbers (E3, 2022.3).
- Verify result (2026-12-17, class A: nothing beyond the package numbers (E3, 2022.3) is open; a 6.6 player timing of the parallel map would not change the Rule's "only for parallel writers, sized before the job" (B14-F11, E4/E3).
- Also relevant: CONC-10 (concurrent managed collections).

### ALGO-37: Know NativeQueue and NativeStream block costs: 16 KB per queue, Count walks blocks, streams give a deterministic order
- Class: default
- Rule: `NativeQueue`/`UnsafeQueue` keep items in a linked list of 16 KB blocks with one current write block per job thread, built for parallel enqueue: a queue holding one item still owns a 16 KB block, and `Count`/`IsEmpty` walk the block list, so do not poll them in a loop. For a bounded single-threaded queue use `NativeRingQueue` (fixed capacity, no blocks). Use `NativeStream` when output written by parallel jobs must be read in a reproducible order.
- Do not apply when: many threads enqueue concurrently (that is what `NativeQueue` is for).
- Backends: Collections 6.6.0 source; package benchmarks (2022.3).
- Mechanism: parallel enqueues touch shared state only when a block fills (an atomic exchange of the last-block pointer); dequeue frees drained blocks. Streams keep per-thread lists of 4 KB blocks plus one range record per `ForEach` index; writers append without atomics, and reading by index restores a deterministic order.
- Evidence: B14-F14 (E4, E3, E1: `UnsafeQueue.cs`, `UnsafeStream.cs`; package page: queue `Count`/`IsEmpty` slower than BCL `Queue`, parallel enqueue far ahead of `ConcurrentQueue`; package manual on determinism).
- Conflicts: none.
- Knowledge target: new file knowledge/algorithms/native-containers.md.
- Verify: a Burst timing of a single-threaded BFS frontier in `NativeQueue` against `NativeRingQueue` or a `NativeList` ring (Z796-F07 left it unmeasured).
- Verify result (2026-12-17, class C kept: probe to build: "Burst job" a single-threaded BFS frontier in `NativeQueue`, `NativeRingQueue` and a `NativeList` ring over a 256 x 256 grid; changes: Rule "For a bounded single-threaded queue use `NativeRingQueue`" and the `Count`/`IsEmpty` polling advice (B14-F14, Z796-F07, E4).
- Also relevant: CONC-11 (managed producer-consumer queues).

### ALGO-38: Use ConditionalWeakTable only for rare lookups of state attached to objects you cannot change
- Class: default
- Rule: `ConditionalWeakTable` takes a lock on every operation, lookups included; use it to attach state to objects you cannot change, looked up rarely. In per-frame code with many lookups, store the data in a field of the owner or in a `Dictionary` keyed by an id with explicit removal. Never use it as a churning cache: `Remove` leaves tombstones, so add-then-remove use grows and rehashes it, each rehash allocating and registering a new ephemeron array. Keep the number of live tables and slots small, since each collection scans them.
- Do not apply when: the lookup is rare (event rate or less).
- Backends: Mono x64 and IL2CPP x64 timed.
- Mechanism: an open-addressed ephemeron array (initial 13 slots, load factor 0.7, linear probing from the identity hash modulo the length) under a private lock; IL2CPP attaches and detaches a monitor record on each uncontended lock; the GC walks every ephemeron slot of every live table at the end of each collection.
- Evidence: Z010-F06 (E1, E5: `TryGetValue` hit 48.1-48.7 ns on Mono and 105.2-107.5 ns on IL2CPP, miss 50.4-50.8 and 103.4-104.6 ns, against a `Dictionary` hit at 23.7-25.4 ns; `Add` plus `Remove` 98 and 207-214 ns).
- Conflicts: none.
- Knowledge target: fixes.md Gaps entry "`GCHandle` and `ConditionalWeakTable` cost" (gap; this candidate supplies the `ConditionalWeakTable` part).
- Verify: cost with incremental GC on IL2CPP; ARM64.
- Verify result (2026-12-17, class C, deferred (incremental GC on IL2CPP): no rule change, the Rule cites no GC-mode number (Z010-F06, E5); the GC walk of ephemeron slots is the mechanism, not a rule threshold. D (ARM64 part): hardware-limited (ARM64 player); the rule states the limit (Z010-F06, L08-F11, E5/E4).
- Also relevant: C11-F08 (homed in concurrency: uncontended lock cost on each backend); CONC-10.

### ALGO-39: Use ObservableCollections for UI and model binding at event rates, not as the per-frame store of simulation data
- Class: default
- Rule: ObservableCollections 3.3.4 (NuGet) takes a lock on every member, reads and enumeration included, runs `CollectionChanged` handlers inside that lock, and its `foreach` allocates an iterator (82 B) that holds the lock for the whole loop. Use it for UI and model binding at tens to hundreds of changes per frame; read hot data from a plain `List<T>` or array, or copy it out under one lock. A worker thread that writes blocks while the main thread enumerates.
- Do not apply when: changes are rare and the collection is small.
- Backends: Mono x64 and IL2CPP x64 timed (NuGet DLL built with C# 14, consumable from C# 9).
- Mechanism: each member body is `lock (SyncRoot) { ... }`; event args are a `readonly ref struct` passed by `in` (no per-event allocation); `GetEnumerator` is a C# iterator with `yield return` inside the lock, calling through `IEnumerator<T>` per item.
- Evidence: Z483-F07 (E4, E1: `Add` with one handler 89 ns on Mono and 108 ns on IL2CPP against 5.5 and 3.6 ns for `List<int>.Add`; indexer read 45 and 94 ns; `foreach` over 1,000 items 11,722 and 11,376 ns with 82 B against 3,274 and 2,705 ns with 0 B).
- Conflicts: none.
- Knowledge target: knowledge/zero-gc/library-selection-more.md:8 (missing condition: the lock on every member and the allocating, lock-holding `foreach`; see New errors).
- Verify: nothing.
- Verify result (2026-12-17, class A: no open part; nothing to verify (Z483-F07, E4/E1).

### ALGO-40: Follow MasterMemory v4's setup, not v3's, for read-only master data tables
- Class: default
- Rule: MasterMemory 4.0.0 (2026-12-04) runs on MessagePack v4: IL2CPP needs no `MasterMemoryResolver` setup any more (the default formatter factory is source-generated and the same on JIT and IL2CPP), keys may sit in a base class, and lookups are constrained-generic binary searches (a struct key comparer as a type argument, no delegate or `IComparer`) with a branch-free variant for small tables. It needs Unity 2022.3.12f1 or newer, NuGetForUnity, an assembly-level generator namespace attribute and an `IsExternalInit` polyfill. Each row is one managed object plus interned strings, so large tables raise the live object count every Boehm collection scans.
- Do not apply when: the data changes at runtime (MasterMemory tables are built once); the project pins MessagePack v3.
- Backends: Mono and IL2CPP (the release notes list Unity 2022.3.12f1 Editor and IL2CPP as verified); not timed here beyond Z483-F10.
- Mechanism: struct comparers as type arguments give per-key-type specialized search loops; the mask form replaces each step's unpredictable branch with a data dependency.
- Evidence: Z483-F09 (E1: README and source of v4).
- Conflicts: the IL2CPP `DefaultAot` roots question already sits in fixes.md (zero-gc/library-selection-more.md L10); not re-derived here.
- Knowledge target: knowledge/zero-gc/library-selection-more.md:10 (outdated: describes v3; fixes.md: zero-gc/library-selection-more.md L10).
- Verify: per fixes.md L10.
- Verify result (2026-12-17, class C kept (not settled by reading): probe to build: "managed player" (IL2CPP, Windows x64 Release) a MasterMemory 4.0.0 table with MessagePack v4 and no extra `DefaultAot` roots, built, run and looked up; needs the NuGetForUnity packages, so Mark must agree to the downloads first; changes: Rule "IL2CPP needs no `MasterMemoryResolver` setup any more" and the Backends line; settles the J05 against Z483-F09 conflict named in fixes.md L10 (Z483-F09, J05-F08, E1).
- Also relevant: Z483-F10 (homed in loops: timings of both search shapes on Mono and IL2CPP); J05-F08 (homed in unity-compat: MessagePack v4).

## Conflicts

- Settled: does `List<T>.Sort(Comparison<T>)` allocate per call (fixes.md: gc-allocation/closures-delegates.md Conflict, and the open check in fixes.md)? E03-F02 (E4: Unity's `Comparison<T>` overloads pass the caller's delegate through; the parameterless and `IComparer<T>` overloads wrap the comparer in a new delegate per call) and F01-F07 (E5: a cached `Comparison<int>` allocates 0 B; `Array.Sort(int[])`, the `IComparer` overload and `List<int>.Sort()` allocate 126-146 B per call on Mono and IL2CPP). A cached `Comparison<T>` does not allocate; a lambda that captures does, per creation. The `List<T>.Sort(Comparison<T>)` overload was read in IL but not timed on its own (ALGO-13 Verify).
- Settled: F01-F06's one-multiply hand hash for small integer keys against Z555-F01 (ALGO-10). The hash keeps every value for non-negative coordinates but loses about half on signed grids (2,112 distinct values for 4,096 keys at -32..31); valid only for non-negative coordinates, otherwise add a finalizer.
- Settled: B15-F17's advice to wrap `math.hash(float3)` in `fmix32` against Z069-F07 (ALGO-10). `fmix32` is a bijection and cannot separate keys that already share a hash; Z555-F01 reproduced the shortfall on the runtime (936 / 1,904 / 2,197 buckets against the uniform 1,005 / 2,589 / 3,223). Quantize first or mix per component.
- Settled by stating the condition: the Collections documentation (no significant Native/Unsafe difference with checks off) against its own benchmarks (large gaps in managed code with checks on), B14-F03 (ALGO-33). Both hold; they measure different conditions.
- Partly settled: the small-lookup crossover (ALGO-09). Knowledge says hash tables above about 16 and linear scans at 8 or fewer; M06-F08 measured about 12 for `int` keys and 2 to 4 for string keys on Mono x64; E05-F12 (CoreCLR) puts linear above binary search up to about 32 enum values. Settled for Mono x64 only; settle IL2CPP and ARM64 by rerunning M06-F08's probe on IL2CPP Master and an ARM64 player, with a miss-heavy variant.
- Unresolved: binary against 4-ary heap (ALGO-21). .NET chose arity 4; M03-F05 found no consistent winner on Mono under noise. Settle with quiet-machine runs on Mono, IL2CPP Master and Burst at 64k and 1M nodes.
  - Settled by stating the condition (2026-12-17, Z812-F17): the winner depends on priority order and backend (ALGO-21 Timing pass T3 line).

## Dropped

None.

## Re-home

- J02-F18 | csharp-general | ZLinq.Unity hierarchy traversal (native calls per step, the descendants stack pool, the quadratic scene-root sibling path) is a LINQ-to-tree library finding; homes.md sends the other ZLinq findings (J02-F08, J02-F12, J02-F16) to csharp-general as LINQ scope.

## New errors

- knowledge/algorithms/collection-internals.md:8 "Switch membership tests to HashSet above n ≈ 16; but at very small n (≤8), a List linear scan is faster" — missing condition: the crossover depends on key type and backend. On Mono x64 an `int` scan beat `Dictionary<int,int>` up to about 12 entries, while for string keys the default `Dictionary` won from 2 entries (a scan with a length check plus `CompareOrdinal` up to about 4), and an ordinal comparer made the dictionary 1.85x faster; misses move the crossover down; IL2CPP not measured. Findings: M06-F08 (E5, E2), B13-F05 (E0).
- knowledge/algorithms/data-structure-selection.md:7 "Lookup by key, small N (≤ ~8) and hot | Sorted array + binary search, or just a linear scan" — contradicts in part: on Mono and IL2CPP `Array.BinarySearch`/`List<T>.BinarySearch` are 2-5x slower than a hand loop (F01-F01, Z326-F01), a `Dictionary` beat every binary search 2-5x for exact hits at every size measured (Z483-F10, homed in loops), and for string keys a hash table wins from 2 entries (M06-F08). The same thresholds at :6 ("large N (> ~16)") need the key-type condition. Findings: M06-F08 (E5, E2), F01-F01 (E5, E4, E1), Z326-F01 (E5, E2).
- knowledge/algorithms/collection-internals.md:12 "`Span.Sort` / `Array.Sort` sort in place; avoid OrderBy" — missing conditions beyond fixes.md L12: `Array.Sort(T[])`, the `IComparer<T>` overloads and `List<T>.Sort()` allocate a delegate (126-146 B) per call and invoke it per comparison (pass a cached `Comparison<T>`), and enum elements sorted or binary-searched with the default comparer box both operands per comparison (`Comparer<TEnum>.Default` is `ObjectComparer<T>`: 1,664 ns per element for 4,096 enums against 70 ns). Findings: E03-F02 (E4, E1, E2), F01-F07 (E5, E4), F01-F02 (E5, E4, E1).
- research/fixes.md:81 (entry for knowledge/algorithms/collection-internals.md L12) "a `Comparison<T>` delegate comparer can allocate" — backwards: the per-call allocation comes from the parameterless and `IComparer<T>` overloads; a cached `Comparison<T>` allocates nothing. Findings: E03-F02 (E4, E1, E2), F01-F07 (E5, E4).
- knowledge/zero-gc/library-selection-more.md:8 ObservableCollections "Generic change events with `readonly ref struct` args; views built once" — missing condition: every member, reads and enumeration included, takes a lock, handlers run inside it, and `foreach` allocates an 82 B iterator that holds the lock for the whole loop (enumeration about 3.6-4.2x a `List<int>` on Mono and IL2CPP); fit for UI binding at event rates, not for per-frame simulation data. Findings: Z483-F07 (E4, E1).
- knowledge/jobs-burst-dots/job-system.md:37 "[DEFAULT] `Native*` collections over their `Unsafe*` twins" — missing condition beyond fixes.md L37: the `Native*` wrapper keeps its cost in players, where the checks are gone: creating one makes two allocations (header, then buffer) and every element access loads the header pointer first; in managed code in the Editor the package's own numbers (i9-9900KS, Unity 2022.3) show `NativeList` at about 0.4x the speed of `UnsafeList`. Findings: B14-F03 (E4, E3, E1), B14-F20 (E3).
- knowledge/algorithms/collection-internals.md (no line; nearest :6) — missing: in Unity 6.6, removing a key or overwriting an existing key during `foreach` over a `Dictionary` throws (allowed on modern .NET), and `Dictionary.Clear`/`HashSet.Clear` cost O(capacity), zeroing entries even without references (8 adds plus `Clear` 23,295 ns at capacity 100,000 against 183 ns at 16). Findings: F01-F04 (E5, E4, E1), F03-F07 (E4, E2).

## Coverage

Findings tagged algorithms-collections but homed in another topic (research/merged/homes.md; appended by merge-coverage.cjs):

- allocation-gc: A09-F06, A09-F13, A13-F05, A14-F12, A14-F27, A17-F07, B19-F07, B19-F08, C09-F02, C12-F15, E08-F20, I02-F08, I02-F09, J02-F15, J05-F04, J06-F03, J06-F11, J06-F26, J09-F14, J09-F15, K04-F01, K12-F03, L01-F10, L01-F12, N01-F05, N01-F13, N04-F10, Z031-F02, Z031-F05, Z118-F01
- burst-jobs: B16-F23
- compiler: A06-F05, A08-F17, A14-F14, A16-F17, A18-F02, D01-F14, D12-F04, E01-F01, E04-F02, E04-F10, E08-F02, F03-F06, F05-F02, I15-F10, J02-F11, J02-F13, J02-F14, J09-F13, Z031-F01, Z555-F05, Z771-F09, Z782-F06
- concurrency: B14-F07, C02-F37, C10-F09, D14-F11, D14-F12, D14-F13, D14-F14, D14-F16, E01-F07, E02-F15, E07-F19, E08-F18, E09-F08, E10-F05, F07-F09, I02-F17, J06-F12, J06-F24, J06-F30, J06-F31, J15-F08, Z031-F04, Z031-F06, Z084-F04, Z484-F02, Z484-F03
- cpu-architecture: G04-F10, G11-F01, Z031-F07
- csharp-general: A06-F06, A15-F11, C06-F08, D01-F09, D12-F01, E02-F21, E03-F19, E04-F25, E05-F17, E07-F30, E08-F13, J02-F08, J02-F12, J02-F16, K04-F11, K04-F12, K04-F13, M05-F02, M05-F11, N01-F06, N01-F07, N01-F08, N01-F12, N05-F03, N05-F04, N05-F11, N05-F12, Z555-F06, Z680-F01, Z771-F04, Z771-F06, Z771-F07, Z771-F08, Z782-F04, Z782-F05
- dod: B13-F04, B13-F24, B16-F09, I02-F02, I02-F05, I02-F11, I02-F12, I02-F13, I02-F15, I02-F23, I02-F24, I02-F29, Z094-F09, Z794-F05, Z795-F06
- interop-unsafe: K04-F21
- loops: A18-F07, E02-F04, E02-F05, E02-F10, E02-F16, E06-F05, E08-F11, H02-F05, I01-F02, I01-F18, I01-F24, I01-F31, I15-F09, I16-F05, I17-F12, K04-F05, K04-F06, K07-F12, K08-F02, M06-F05, Z069-F02, Z326-F03, Z341-F07, Z483-F10
- measurement: C09-F05, N01-F02, N04-F08, N05-F15, O05-F03, O05-F11, O05-F12, Z059-F02, Z163-F03
- memory-layout: B13-F09, B14-F15, F03-F05, I01-F11, I01-F13, I02-F19
- numerics: A07-F07, B15-F12, B15-F15, D12-F02, E03-F10, E04-F15, E07-F23, E09-F09, F02-F09, I01-F04, I01-F26, I01-F34, I01-F38, I01-F39, I01-F40, I06-F01, I06-F03, I06-F07, I06-F11, I17-F16, Z083-F02, Z092-F05, Z118-F08, Z131-F07, Z326-F05
- simd: C07-F18, C07-F27, E09-F13, E09-F15, I01-F05, I01-F23, I06-F10, I08-F03, I08-F07, I11-F03, I11-F08, I11-F10, I17-F13, Z131-F08, Z771-F03, Z771-F10
- strings-serialization: A01-F42, C12-F08, E01-F11, E02-F09, E03-F16, E05-F04, E07-F20, E07-F26, E07-F27, E08-F09, E08-F15, E09-F11, F02-F01, F02-F02, F02-F03, F02-F12, F03-F08, F03-F09, F03-F10, I06-F09, I06-F13, I08-F01, I08-F02, I08-F09, J05-F13, K04-F09, Z040-F01, Z092-F02, Z092-F08, Z131-F02, Z131-F05, Z131-F09, Z483-F03, Z484-F10, Z555-F10, Z771-F05
- unity-compat: A01-F06, A01-F07, A01-F08, A02-F10, A02-F11, A04-F02, A05-F14, A09-F22, A09-F24, A10-F06, A11-F01, A11-F03, A11-F04, B19-F03, E02-F01, F01-F08, F10-F03, J02-F07, J02-F10, J09-F11, J09-F12, J15-F03, N04-F09, Z083-F05, Z555-F04, Z771-F01
