# Numbers: loops, iteration, division, `Vector3`, branches

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Each section names its setup.

## Iterating collections

Rule: [arrays, lists and spans](../knowledge/coding/loops.md#arrays-lists-and-spans). Unity 6.6.

| Fact | Optimization |
|------|---------|
| Struct enumerators: `foreach` over List/Dictionary/HashSet allocates nothing; **boxes once upcast to an interface reference**. Allocation-free is not cost-free: a `List<T>` costs a call per element (`get_Item` in `for`, `Enumerator.MoveNext` in `foreach`) on Mono and in IL2CPP Release (no `/GL`), while IL2CPP Master (`/LTCG`) inlines both and keeps their checks. Sums over 4,096 `int`s in Windows x64 players, against an array loop: `List<int>` `for` 3.5-3.7x on Mono, 4.5-4.7x in IL2CPP Release, 1.35-1.5x in Master; `foreach` 4.6x, 6x and 2.6x; `IList<int>` and `IEnumerable<int>` loops 7.7-10.5x on Mono and 13-21x on IL2CPP; a 2-stage struct-functor pipeline with force-inlined members still cost 2-8x a hand loop on Mono and IL2CPP. NDK clang at `-O2` without LTO also calls per element (Android Master ThinLTO not checked) | Don't widen a collection to `IEnumerable<T>` before iterating on a hot path. In hot loops iterate an array or your own array plus count (`for` and `foreach` over a local array give the same code); where a `List<T>` stays, keep `Count` in a local (4-11% faster on Mono, IL2CPP Master and Release). In Burst, `foreach` over native containers inlines fully |

- Over a `Span<T>`, `foreach` is the faster loop form: 4,096-element `int` sums in Windows x64 players took 0.858 ns per element with span `foreach` against 0.984 for a span index loop on Mono, and 0.333 against 0.476 in IL2CPP Master, where it also beat the `int[]` loop (0.462; likely its loop shape, not isolated).

## Dirty lists

Rule: [results that can be reused](../knowledge/coding/loops.md#results-that-can-be-reused).

- Across frames, cache derived results and refresh them by change rate (Windows x64 Mono and IL2CPP Master players, IL2CPP Release not timed; changes at random indices, the result read once per frame).
- With cheap work per element (one multiply-add) a dirty list of changed indices beat recomputing everything at 1% changed (21-32x in cache, 2.0-3.1x over a 4-million-element array) and at 10% in cache (2.3-3.4x); recomputing everything won from 10% changed over the large array (2.1-5.5x) and from 50% in cache (1.3-2.8x).
- With expensive work (33-183 ns per element) the list won at every fraction below 100%.

## Loop transforms

Rules: [managed loops](../knowledge/coding/managed-loops.md), [division](../knowledge/coding/division.md). Timings: Unity 6.6 Windows x64 players (i7-5930K), Mono and IL2CPP Master and Release (MSVC 14.52), 4,096 elements in L1; other IL2CPP targets not built.

- Unchecked IL2CPP loops (MSVC): With no check left (raw pointers, `[Il2CppSetOption]` checks off) it unrolls `int` reductions 2x with two accumulators and `float` reductions 4-8x into one serial accumulator, fully unrolls a constant 8-trip loop and unswitches an invariant `bool` test (not a `switch`), with no vector instructions. There a hand unroll gains little for `int` reductions (1.11x for 2x, 1.20x for 4x over MSVC's 2x unroll) but 1.99x and 2.96x for `float` reductions with 2 and 4 accumulators (MSVC never splits an accumulator), Master and Release within 1%.
- **Unswitching**: where a mode test in a hot loop matters, write one loop per mode. On bounds-checked loops it ran 1.22x faster on Mono and 1.25x on IL2CPP with an `int` add body, 1.14x and no faster with a square-and-add body. Unchecked IL2CPP loops still gain with reduction bodies or `switch` tests, not store bodies: 1.29-1.32x for a `bool` test with an add body (MSVC's split leaves it rolled), 1.00-1.37x square, 1.48-2.07x for a 4-way `switch`.
- A 4x hand unroll with a remainder loop gained 1.22-1.25x on IL2CPP for an `int` sum and a store loop, and on Mono 1.1x for the sum (1.3x with four accumulators) and nothing for the store loop: measure per body.
- **Several accumulators**: one accumulator is one loop-carried chain, and neither Mono nor IL2CPP vectorized or reassociated a `float` sum. 2, 4 and 8 scalar accumulators combined pairwise after the loop ran it 2.0x, 2.5-2.6x and 2.6x faster on IL2CPP (Master and Release) with bounds checks, 2.0x and 3.0x (2 and 4) without, and 2.0x, 3.2x and 3.5x on Mono, whose JIT kept the single accumulator in memory and added in double. The last bits of the result change with the accumulator count.
- **Division and modulo**: a run-time `%` or `/` is a hardware divide per element on both backends: `(idx + 1) % n` about 7.1-7.2 ns per element, `int / d` 2.8 ns, `long / d` 8.3-8.5 ns. Wrap a ring index with `idx++; if (idx == n) idx = 0;` (5.5-8.4x faster; on IL2CPP MSVC turns the reset into a `cmov` chain), keep a modular sum with a conditional subtract (3.4-6.5x) or in a `long` reduced once after the loop (10-16x). Constant 32-bit divisors become a multiply and shift on both backends (`int / 1000` 1.1-1.2 ns), but Mono leaves a 64-bit constant divisor as a hardware divide (`long / 1000` 8.47 ns on Mono, 1.05 ns on IL2CPP). Newer cores divide faster than Haswell-E, so these ratios shrink there.

## `Vector3` operators

- **`Vector3` operators per backend**: Unity's Mono inlines the `AggressiveInlining` operators but keeps the struct temporaries the inliner creates, so per-component writes (`b[i].x = a[i].x * 5f;` ...) were 1.6x (one multiply) and 2.6x (a chain) faster than the operators in a Windows x64 Mono player (i7-5930K). il2cpp copies the operators into the caller's generated C++ as force-inline functions, so IL2CPP Master and Release both inline them and MSVC removes the temporaries; there per-component writes into a preallocated array were 8-22% slower than the operators (each `a[i].x` indexes the array again: 6 bounds checks per element against 2), and `var v = a[i]; b[i] = new Vector3(v.x * 5f, v.y * 5f, v.z * 5f);` was 1.3-1.5x faster than the operators (Windows x64 IL2CPP Master and Release players, i7-5930K). Hand-expand only measured Mono hot loops, or move them to Burst with `float3`; for code that runs on both backends the constructor from a local copy was the only form not slower than the operators on either, except a single multiply on Mono (4% slower). Expanding a chain into one expression changed the last bits of 7,712 of 50,000 results on Mono.

## Branches

Rules: [branches](../knowledge/coding/branches.md).

- **Predictors per core**: Apple Firestorm and first-generation Qualcomm Oryon predict with about 44K- and 40K-entry TAGE tables and the last 100 taken branches of path history, against about 6K entries on Skylake, so misprediction rates measured on an M-series Mac or a Snapdragon X laptop understate an Intel desktop's (simulated MPKI over 20% higher on Skylake): measure branch-heavy systems on the target with the smallest predictor. A mispredict costs 11-18 cycles on AMD Zen 1 to 5. Code placement alone moved a branchy binary search 2-7% on Oryon, Cascade Lake and Firestorm, so differences of that size in branchy code are unproven until they survive a rebuild with shifted code.

Test notes on branchless code and on arm order:

```csharp
// Unity's Mono x64 if-converts only a diamond whose arms are single integer instructions (float selects and
// multi-instruction arms stay branches; ARM64 Mono never emits a conditional select). Burst, clang and MSVC
// (IL2CPP) already turn a ternary into a conditional move or andps, though Burst's x86 backend turns most
// branchless lower-bound shapes back into a branch. So bit-mask forms of abs, min, max and sign pay only on
// Mono with unpredictable data (a float sort-key xor mask ran 4.3 times faster than the ternary with random
// signs, Mono x64). A conditional move is not always faster: in a Windows x64 IL2CPP Master player MSVC put
// the range check (uint)(x - 'a') <= 25u as a cmov into the loop-carried counter chain, and counting the
// lowercase letters of predictable text ran 19% slower than the two-branch form (0.945 against 0.791 ns per
// char), while on Mono the unsigned form was faster (0.838 against 0.905 ns); random input not measured.

// 2. Arm order: Mono and IL2CPP have no layout hint, and C# arm order is not a portable one. IL2CPP
//    (MSVC, Master and Release) puts the last-written arm (the else, the code after a guard's return, a
//    chain's final else) on the fall-through path, Mono the first arm; the body of an if without else
//    falls through on both (Windows x64 machine code). Timed on an i7-5930K, arm order moved time by at
//    most about one cycle per predictable decision, with no sign that holds across Mono, IL2CPP Master
//    and Release, so order arms for readability.
```
