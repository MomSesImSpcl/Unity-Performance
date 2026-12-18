# Merged findings: loops

Status: done (ID check passed: 186 of 186 input IDs placed exactly once, 143 in candidate Evidence lines, 5 in Dropped, 38 in Coverage; none missing, none duplicated, no unknown IDs). 2026-12-12 cross-pilot check: I06-F02, I01-F28 and I01-F38 were homed in both LOOPS-19 and numerics.md; they now stay homed in numerics and LOOPS-19 cites them.
Inputs: 186 findings read (every finding in research/findings/*.md whose Topics line includes `loops`, including Z782-F03, which appeared during the run), plus the loop-related entries of research/HANDOFF.md "Errors found in existing knowledge"; 2026-12-12.

Reading notes: each input finding ID has exactly one home, either in one candidate's Evidence line, in Dropped or in Coverage. Rule, Conflicts and Verify lines may mention IDs homed elsewhere. Knowledge line numbers refer to origin/main.

## Candidates

### LOOPS-01: Copy fields, statics and pointer targets into locals before a hot loop; write running values back once
- Class: default (extends the existing [HARD RULE] "hoist invariants out of loops")
- Rule: In a hot loop, copy instance fields, statics, field-held arrays and their counts, and values read through `ref`, `in` or pointers into locals before the loop; keep sums, counters, output cursors and found flags in locals and write them back once after the loop; take SoA member spans once per loop instead of calling a property per element. Only when nothing (another thread, a called method, an aliasing store) changes those values during the loop.
- Do not apply when: the loop must observe writes made while it runs; IL2CPP with MSVC read loops bounded by the same array's `Length` already hoist the field, null test and `Length`, so a copy changes nothing there (not a reason to rewrite such code).
- Backends: Mono x64 (ARM64 Mono not checked); IL2CPP MSVC 14.52 x64 and NDK clang 18 ARM64; Burst 2.0.0 (X64_SSE4, AVX2, ARMV8A_AARCH64); C# 9.
- Mechanism: Unity's Mono JIT runs no loop-invariant code motion and keeps float and struct locals in memory; IL2CPP C++ is built with `-fno-strict-aliasing`, so any store may change a field; Burst emits `ref`/pointer parameters without `dereferenceable`, so a conditional load through them is not hoisted and a conditionally written pointer target is not kept in a register; a loop-carried value in memory adds a 4 to 9 cycle store-forwarding round trip per iteration.
- Evidence: Mono E4 Z118-F02, A07-F03; IL2CPP MSVC E4 Z118-F03; IL2CPP MSVC E3 K10-F08 (static read in loop about 3x a const, Unity 2022.3); Mono and IL2CPP E4 Z483-F06 (per-element property access 10-30x slower than hoisted member spans); Burst E4 B08-F05, H03-F11; hardware E1 G04-F03.
- Conflicts: none (Z118-F03 limits the gain on MSVC read loops; H01-F03 shows locals alone do not make clang store loops vectorize, see LOOPS-04).
- Knowledge target: knowledge/csharp-rules/write-algorithms.md:5 (agrees, but names only `GetComponent` and config lookups; missing fields, statics, field-held arrays, `ref`/pointer targets and accumulators); rules/unity-csharp-core.md:12 (same gap); knowledge/compiler-runtime/bounds-check-elimination.md (missing: Unity's Mono hoists no field, static or `Length`).
- Verify: ARM64 Mono codegen; Mono timing of the field-reload cost with real loop bodies (Z118-F02 timings are E0); K10-F08's static-read gap on a 6.6 IL2CPP build.
- Verify result (2026-12-17, class D (ARM64 Mono), class A (6.6 IL2CPP MSVC read loops hoist the field, null test and `Length`; Z118-F03 is code reading, the 2022.3 static-read timing K10-F08 stays untimed on 6.6) and class C, deferred: no rule change (Mono timing with real loop bodies would only size a gain the rule already states as a store-forwarding cost, and the do-not-apply line already covers MSVC): ARM64 Mono codegen is hardware-limited, the rule states the limit (Z118-F02, Z118-F03, K10-F08, E4/E3).

### LOOPS-02: On Mono no loop shape removes bounds checks; validate once, then use a pointer loop only where measured
- Class: backend-specific (Mono); benchmark-dependent for the pointer step
- Rule: Do not reshape Mono loops (`i < arr.Length`, `(uint)` guards, span slicing, Span instead of array) to remove bounds checks: Unity's Mono removes none. Where a measured Mono-hot loop needs the check gone, validate the range once before the loop and iterate a `fixed` pointer (or `ref` plus `Unsafe.Add`) inside a small method whose signature stays safe (array or Span, no pointers); on Mono index an array rather than a Span in hot loops (span indexing measured 17 to 50 percent slower). Use the `(uint)i >= (uint)len` idiom for hand-written guards (one compare instead of two).
- Do not apply when: the loop is not measured hot; the same code runs mainly on IL2CPP or Burst, where `Il2CppSetOption` (LOOPS-03) or Burst removes checks without pointers; the range cannot be validated up front (a pointer turns an out-of-range index into memory corruption); the assembly does not allow unsafe code.
- Backends: Mono (Editor and Mono players; x64 probed); IL2CPP for the span-versus-array comparison (span indexing costs the same as array indexing there); C# 9 with `unsafe`.
- Mechanism: Unity's Mono default pass set has no SSA and no ABCREM, so every `ldelem`/`stelem` and span `get_Item` keeps a compare and branch and loop tests reload `Length`; only pointer access drops the check. CoreCLR's range proofs and loop cloning exist in no Unity backend.
- Evidence: Mono and IL2CPP E5 Z040-F03 (Mono span about 1.5x array; IL2CPP span equal to array); Mono E5 M01-F09; Mono E4 F05-F04, C02-F16; Mono E1 A07-F09, D04-F18, C06-F04; IL2CPP E4 D08-F06; CoreCLR E2 E04-F06, E05-F03, E07-F04 (the loop cloning and range proofs the hand-validated loop replaces).
- Conflicts: D08-F06 (and A08-F03, homed in LOOPS-03) say IL2CPP span indexing runs the C# body with a generic-context lookup; Z040-F03 shows an il2cpp intrinsic (one unsigned compare) timed equal to arrays and says A08's probe ran without UnityLinker. Settle by reading the span loop C++ from a linked 6.6 player build on clang and MSVC.
- Knowledge target: knowledge/compiler-runtime/bounds-check-elimination.md:6-7 contradicts (the `i < arr.Length` loop is eliminable only on CoreCLR); :14-16 contradicts (slicing a Span first removes no check on Mono or IL2CPP); :19 missing (Mono removes none; IL2CPP detail per LOOPS-03 and LOOPS-04); knowledge/compiler-runtime/unsafe.md:22 contradicts for Mono ("safe API already the same speed"); unsafe.md:9-15 agrees; unsafe.md:17 lists `GetArrayDataReference`, which Unity 6.6 lacks (C07-F10).
- Verify: ARM64 Mono; pointer versus array timing with real loop bodies; whether `Il2CppSetOption(Option.ArrayBoundsChecks, false)` reaches the span intrinsic's check.
- Verify result (2026-12-17, class D (ARM64 Mono: hardware-limited, the rule states the limit), class B (the il2cpp span `get_Item` intrinsic in libil2cpp `intrinsics/System.Private.CoreLib/System/Span_1.h:19-23` calls `IL2CPP_ARRAY_BOUNDS_CHECK` unconditionally, and `codegen/il2cpp-codegen.h:1072-1075` defines it as a plain unsigned compare with no option test; whether il2cpp.exe emits the intrinsic or an unchecked form when `ArrayBoundsChecks` is false is not in the shipped source), class C: probe to build: "managed player" IL2CPP Windows x64 Release build of a method with `Span<int>` indexing with and without `[Il2CppSetOption(Option.ArrayBoundsChecks, false)]`, read the generated C++ (no run needed); changes: LOOPS-03 reach text ("span untested") and the LOOPS-02 span-versus-array conflict, and class C, deferred: no rule change (pointer versus array timing with real loop bodies: the rule already says use a pointer loop only where measured) (E1 for the header reading, Span_1.h and il2cpp-codegen.h; Z040-F03, D08-F06, A08-F03, E4).
- Verify result (2026-12-18, class C probed): the span-versus-array conflict is settled for MSVC: in a 6.6 player build span indexing is the inline `il2cpp_span_get_item` helper (one unsigned compare, folded into the loop compare), not the C# body with a generic-context lookup, and costs the same as array indexing on IL2CPP Master (0.476 against 0.462 ns per element, Windows x64); `ArrayBoundsChecks` false does not reach it (identical machine code in Master and Release), so on IL2CPP a check-free loop needs the backing array under the attribute or a pointer; on Mono span indexing measured 1.38x the array loop and span `foreach` 1.21x, inside the Rule's 17 to 50 percent (V07-F01, E4/E5).

### LOOPS-03: Strip IL2CPP checks only on validated hot array loops, knowing what the attribute reaches
- Class: backend-specific (IL2CPP)
- Rule: Put `[Il2CppSetOption(Option.NullChecks, false)]` and `[Il2CppSetOption(Option.ArrayBoundsChecks, false)]` only on narrow methods whose indices and references are validated before the loop, and only where generated code shows a gain: the attribute removes per-access `NullCheck` and array `GetAt` checks, not checks inside `List<T>`, `Dictionary` or other library code. On NDK clang a single-array read loop already loses its checks (only one hoisted null test goes), while a loop that also writes a second array becomes a vectorized copy; on MSVC a read loop runs about 1.6x faster (LOOPS-04). `DivideByZeroChecks` is off by default, so setting it to false changes nothing.
- Do not apply when: indices or references are not proven valid (an exception becomes memory corruption); the hot accesses go through `List<T>` or `Dictionary`; the loop can move to Burst.
- Backends: IL2CPP on all platforms (attribute matched by name; copy `Il2CppSetOptionAttribute.cs` from the editor's il2cpp folder into the project); codegen effect checked on NDK clang 18 ARM64 `-O2` and MSVC 14.52 x64.
- Mechanism: il2cpp emits `NullCheck` before each field, call and array access and a `GetAt` (unsigned compare, then raise) per element, and leaves merging them to the C++ compiler; the attribute switches the scope to `GetAtUnchecked` and drops `NullCheck` for array opcodes.
- Evidence: IL2CPP clang E4 K08-F06; IL2CPP E4 A02-F17, A08-F02, A08-F03; IL2CPP E1 A06-F11.
- Conflicts: A08-F03 versus Z040-F03 on span indexing (listed under LOOPS-02).
- Knowledge target: knowledge/compiler-runtime/il2cpp-check-stripping.md:8 (example sets `DivideByZeroChecks` false: redundant, default off); :15 agrees (narrow hotspots, prefer Burst); missing: reach (arrays only, not `List<T>`/`Dictionary`, span untested) and when it changes codegen (clang read loops no, store and two-array loops yes; MSVC read loops yes).
- Verify: the option's effect on the span intrinsic; single-array read loops under Android Master ThinLTO; iOS Xcode clang.
- Verify result (2026-12-17, class C: probe to build: "managed player" the same span-intrinsic probe as the LOOPS-02 Verify result (generated C++ of `Span<T>` indexing under `ArrayBoundsChecks` false, IL2CPP Windows x64 Release); changes: LOOPS-03 reach text ("span untested") and its Knowledge-target gap; class A (single-array read loops under Android Master ThinLTO: the real Master link was read, and an edited-C++ recompile with checks off restored vectorization; the attribute itself was not compiled through il2cpp) and class D (iOS Xcode clang: hardware and toolchain limited, the rule states the limit) (Z341-F02, Z341-F01, H01-F06, E4).
- Verify result (2026-12-18, class C probed): reach text: the attribute removes checks from array accesses only; `Span<T>` and `ReadOnlySpan<T>` reads, stores and `foreach` keep their check, because il2cpp emits the always-checked `il2cpp_span_get_item` helper with or without it (Master and Release machine code identical), so "span untested" becomes "spans keep their check"; on IL2CPP Master (MSVC, Windows x64) the attribute made an `int[]` sum 1.26x faster (0.462 to 0.368 ns per element) and the span sums not at all (V07-F01, E4/E5).

### LOOPS-04: Do not count on IL2CPP auto-vectorization; on Android iterate a Span in hot loops and move SIMD work to Burst
- Class: backend-specific (IL2CPP; depends on C++ toolchain and build configuration)
- Rule: Assume IL2CPP C# loops run scalar. MSVC (Windows players) vectorizes no il2cpp loop. NDK clang vectorizes only some read loops and only in some configurations: in the default Android Master build (ThinLTO) a `Span<T>` sum vectorizes but array `for`/`foreach` does not; Release (`-Os`) vectorizes nothing; array store loops never vectorize under `-fno-strict-aliasing` (Span or `fixed` pointer loops do at `-O2`); early-exit searches, find-last and float min/max stay scalar. For hot Android loops iterate a `Span<T>` over the array (free on IL2CPP, LOOPS-02) and put real SIMD work in Burst; check the shipped configuration.
- Do not apply when: the loop already runs in Burst; the target is a clang platform with full LTO in Master (iOS, Linux; not probed for these shapes); the hot path also runs on Mono, where span indexing is slower (LOOPS-02).
- Backends: IL2CPP MSVC 14.52 x64 (`/Ox`); IL2CPP Android NDK r27c clang 18.0.3 ARM64 (Master `-O2` ThinLTO, Release `-Os`); iOS Xcode clang not checked.
- Mechanism: il2cpp writes every C# loop as `goto` blocks, which MSVC's vectorizer rejects (reasons 506, 1100, 501); clang needs hoisted null and bounds checks and a computable trip count, which ThinLTO and `-fno-strict-aliasing` prevent for array loops (the array length may alias the stored elements); clang 18 has no early-exit or find-last vectorization and il2cpp passes no fast-math.
- Evidence: IL2CPP MSVC E5 Z118-F04; IL2CPP clang E4 Z341-F02, H01-F03, H01-F04, K08-F01, Z341-F07; IL2CPP clang E1 H02-F13.
- Conflicts: K08-F01 (NDK clang hoists the checks and vectorizes the simple array loop) versus Z341-F02 (not in Android Master ThinLTO or Release); settled by configuration (K08-F01 compiled at `-O2` without LTO), so keep K08-F01 only with that condition.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:31-33 (Route C; missing: MSVC IL2CPP never vectorizes, Android clang only Span loops in Master); knowledge/compiler-runtime/il2cpp-compile-time.md:3 (ship Master; missing LTO mode and Release `-Os` effect on loops); knowledge/compiler-runtime/bounds-check-elimination.md:19 (missing: MSVC folds the read-loop check into the loop compare and removes none; clang removes it in read loops only).
- Verify: iOS Xcode clang and Linux full LTO; timed Span versus array sum in an Android Master build; whether Unity exposes a full-LTO Player setting and its build-time cost (Z341-F02 recompiled with `-flto=full`).
- Build pass (2026-12-12, Z792-F03, E4; folded 2026-12-17): Web is a clang target the Rule does not name: in 6000.6.11f1 Release Web builds with WebAssembly 2023 on and Runtime Speed with LTO (`-O3 -flto=full`), clang vectorizes IL2CPP read loops (`int` sum, `int` min/max), a `Span<float>` saxpy and `float4` math to SIMD128, while the array-store saxpy (length reloaded after each store under `-fno-strict-aliasing`, the H01-F03 mechanism) and an early-exit byte search stay scalar; Disk Size with LTO (`-Oz`) or WebAssembly 2023 off vectorizes no loop (only `float4` struct math keeps SIMD128 at Disk Size; SIMD-31). The Span advice holds on Web too. Web C++ under the default Enable Exceptions (Explicitly Thrown Exceptions Only) has no bounds or null checks on array access (fixes.md: platforms/web.md L17, L19).
- Verify result (2026-12-17, class D (iOS Xcode clang and Linux full LTO vectorization, and a timed Span versus array sum in an Android Master build: ARM64 and Linux hardware-limited, the rule states the limit) and class A (Unity exposes IL2CPP LTO Mode on Android Master, default ThinLTO, and Full restores array-loop vectorization; Unity measured +30 to 35% build time and +18.7% `libil2cpp.so` for -2.3% main-thread CPU time with ThinLTO; the full-LTO build-time figure itself is not measured) (Z341-F01, Z341-F02, K12-F05, H01-F06, E4/E1).

### LOOPS-05: Iterate arrays (or your own array plus count) in hot loops, never interface-typed collections
- Class: default
- Rule: In hot loops iterate an array (`for` or `foreach` over a local give the same code) or your own array plus count. A `List<T>` costs a non-inlined call per element on Mono and IL2CPP (indexer: a call plus two range checks; `foreach`: `MoveNext` with a version check inside `try`/`finally`, which on Mono also blocks inlining of the enclosing method), and an `IEnumerable<T>`/`IList<T>`-typed source adds a boxed enumerator and two interface calls per element. Keep parameters typed as the concrete collection; keep LINQ, iterator methods and struct-functor pipelines (2 to 8 times a hand loop) out of hot loops. In Burst, `foreach` over native containers and interface-constrained generics inline fully.
- Do not apply when: the loop is cold or in editor/tooling code; a `List<T>` must stay (then `for` over the list with the count in a local); Burst code over native containers.
- Backends: Mono (x64 timed) and IL2CPP (ARM64 clang probed; MSVC not read); Burst for native containers; Roslyn 4.10 at C# 9; 6.6 unityaot/unityjit mscorlib enumerator shapes.
- Mechanism: Roslyn lowers `foreach` per collection kind (array: index loop over a local copy; `List<T>`: struct enumerator in `try`/`finally`; interface: `GetEnumerator` through the interface, boxed); Unity 6.6 ships the pre-.NET 10 enumerators, has no PGO or escape analysis, and il2cpp does not inline `List<T>.get_Item` or `MoveNext`.
- Evidence: IL2CPP clang E4 K08-F02, K08-F03; IL2CPP E4 A18-F07 (`foreach` over a string calls `String.get_Chars` out of line per char); Mono and IL2CPP E5 Z040-F04; general E4 A16-F07, E08-F11, F11-F05; Burst E4 B03-F17; historical E3 K04-F05, K04-F06, K07-F12; tooling E1 N01-F09.
- Conflicts: K04-F05 (book: cache `List<T>.Count` in a local) versus K07-F12 (6.6 Mono inlines the 7-byte `get_Count`, so caching saves at most a field load); IL2CPP not settled: K08-F02 probed an uncached `for`, the 6.6 cost of `get_Count` per iteration needs a reading of its C++.
- Knowledge target: knowledge/algorithms/collection-internals.md:9 (agrees on boxing once upcast; missing the per-element call cost of `List<T>` in hot loops on Mono and IL2CPP); knowledge/algorithms/container-costs.md:5 (agrees); rules/unity-csharp-core.md:14 (agrees).
- Verify: whether Android Master ThinLTO inlines `List<T>.get_Item` (K08-F02 left open); a 6.6 IL2CPP timing of `List<T>` versus array; string iteration over `AsSpan()` on IL2CPP (A18-F07 not probed).
- Verify result (2026-12-17, class D (Android Master ThinLTO inlining of `List<T>.get_Item`: Android hardware and toolchain, the rule states the limit; Z341-F04 only shows ThinLTO imports callees under 100 IR instructions), class C: probe to build: "managed player" IL2CPP Windows x64 Release timing of a `List<T>` indexer loop, `foreach` and an array loop plus the generated C++ of `get_Item`; changes: LOOPS-05 Backends line ("MSVC not read") and the per-element-call claim for IL2CPP, and class C, deferred: no rule change (string iteration over `AsSpan()`: the rule's string case is a parenthetical on A18-F07) (K08-F02, A18-F07, Z341-F04, E4).
- Verify result (2026-12-18, class C probed): Backends gains "MSVC read and timed" and the per-element-call claim needs a build condition: in IL2CPP Windows Master (`/LTCG`) `List<T>.get_Item` and `Enumerator.MoveNext` are inlined (a `List<int>` `for` loop 1.35-1.5x an array loop, `foreach` 2.6x), in IL2CPP Release (no `/GL`) they stay a call per element (4.5x and 6x), on Mono 3.5x and 4.6x; `IList<T>`/`IEnumerable<T>` loops cost 12-21x on all three; caching `Count` gains 4-11% on all three, which settles K04-F05 versus K07-F12 as a small gain (Windows x64, i7-5930K; V07-F02, E4/E5).

### LOOPS-06: Iterate and update large struct elements by reference, not by copy
- Class: default (complements the [DEFAULT] `in` for structs above 16 B)
- Rule: For struct elements larger than about 16 B in hot loops, read and update through `ref var e = ref arr[i]` or `foreach (ref readonly var e in span)` instead of `foreach (var e in arr)`, a `List<T>` indexer (returns a copy) or copy-modify-write-back. Keep a `List<T>` of large structs out of hot loops or expose its storage through your own array plus count (`CollectionsMarshal.AsSpan` is missing in Unity 6.6).
- Do not apply when: the struct is small (16 B or less); the loop needs a private copy of the element.
- Backends: Mono x64 (timed); IL2CPP not timed (the C++ compiler may drop copies of unread fields); C# 7.3+ `ref` foreach, available at C# 9.
- Mechanism: `foreach` over an array of structs emits `ldelem` (a full copy) per element and a `List<T>` indexer returns a copy; `ref` locals use `ldelema` and work in place.
- Evidence: Mono E5 M02-F01 (32-byte structs: `List<T>` foreach about 10x a `ref` loop over an array), M01-F08 (`ref` local 4 to 5x copy-in/copy-out); general E4 A16-F05.
- Conflicts: none.
- Knowledge target: knowledge/memory-layout/hotpath-structure.md:3 (agrees on `in` above 16 B; missing loop iteration copies); knowledge/compiler-runtime/function-pointers.md:15-16 (agrees: `ref` locals avoid the copy).
- Verify: IL2CPP timing of the same loops.
- Verify result (2026-12-17, class C: probe to build: "managed player" IL2CPP and Mono Windows x64 Release timing of `foreach (var e in arr)`, `ref var` loop and `List<T>` indexer over 32-byte structs; changes: LOOPS-06 Backends line ("IL2CPP not timed") and the Mechanism sentence that the C++ compiler may drop unread-field copies (M02-F01, M01-F08, E5).
- Verify result (2026-12-18, class C probed): Backends gains IL2CPP timed (Master and Release); the Mechanism sentence holds for MSVC (a copying `foreach` loads only the fields read, so for array reads it costs the same as a `ref` loop, and less when all four fields of a 32-byte struct are read: 1.02 against 1.35 ns); the `ref` form pays on IL2CPP for updates (copy-modify-write-back 1.45x) and `List<T>` updates (2.4x Master, 13x Release), and on Mono everywhere (1.6-1.8x reads, 4.2x updates); the Rule holds as written (Windows x64, i7-5930K; V07-F03, E4/E5).

### LOOPS-07: Flatten multidimensional arrays in hot loops
- Class: default
- Rule: Replace `T[,]` (and higher ranks) in hot loops with a flat `T[]` indexed by `row * width + col`, with the row offset kept in a local; when a 2D view type is needed (`Span2D<T>`), loop over its row spans, not its element indexer.
- Do not apply when: the array is not on a hot path; Burst code (it rejects `T[,]` anyway).
- Backends: Mono and IL2CPP (x64 timed; IL2CPP ARM64 code read); C# 9.
- Mechanism: on Mono `T[,]` access subtracts lower bounds and checks both indices (rank 3+ calls a helper per access); on IL2CPP `GetLength` is a call and every `a[i, j]` reads the bounds block and checks both indices.
- Evidence: Mono and IL2CPP E5 J09-F03 (flat loop 1.53/0.58 ns per element against `int[,]` 3.03/1.04 and `Span2D` indexer 4.76/2.35; row spans 1.76/0.69); IL2CPP E4 K08-F04, N02-F15 (Rider inspection; Unity cost cited from the Mono findings); Mono E1 D01-F18, E05-F05.
- Conflicts: D01-F18 says flatten instead of going jagged; K08-F04 and N02-F15 accept jagged or flat. No 6.6 timing of jagged against flat; settle by timing both on Mono and IL2CPP.
- Knowledge target: knowledge/memory-layout/hotpath-structure.md:5 (agrees that `T[,]` is slower; treats jagged and flat as equal, which the conflict leaves open).
- Verify: jagged versus flat timing on both backends; rank 3+ on IL2CPP.
- Verify result (2026-12-17, class C: probe to build: "managed player" Mono and IL2CPP Windows x64 Release timing of `int[,]`, jagged and flat sums, plus a rank-3 array on IL2CPP; changes: LOOPS-07 Conflicts line (D01-F18 versus K08-F04 and N02-F15), the Rule's flat-over-jagged choice and hotpath-structure.md:5 (J09-F03, K08-F04, N02-F15, D01-F18, E5/E4).
- Verify result (2026-12-18, class C probed): flat beats `T[,]` on both backends (rank 2: 2-2.3x on Mono, 1.1-1.3x on IL2CPP; rank 3: 6.2x Mono, 1.7x IL2CPP Master, 3x IL2CPP Release, where `GetAt(i, j, k)` stays a call per element); `GetLength` in a loop condition costs about 17 ns per evaluation on Mono (3 ns per element in IL2CPP Release), so the Rule should also say to read lengths before the loop; Conflicts settled: a jagged array with the row in a local costs 2-4% more than flat on IL2CPP and 10-11% less on Mono for rows of 16 to 64 elements, and 14-21% more with 8-element rows, so the Rule's flat-over-jagged choice holds for short rows only and hotpath-structure.md:5 (jagged equal to flat) for long rows only (Windows x64, i7-5930K; V07-F04, E4/E5).

### LOOPS-08: On Mono keep hot loops out of try regions and keep loop state in plain int locals
- Class: backend-specific (Mono)
- Rule: In Mono-hot code put the loop in its own method and call it from inside any `try`, since a `try` around (or inside) the loop moves loop variables to the stack; keep counters and indices as plain `int` locals not passed by `ref`, and expect every `float`/`double` accumulator to be stored and reloaded each iteration (more independent accumulators help, LOOPS-14). More than about 5 to 8 live integer locals spill.
- Do not apply when: the code runs only on IL2CPP (a `try` around the loop costs little on MSVC x64) or in Burst.
- Backends: Mono x64 and ARM64 (source); x64 machine code probed.
- Mechanism: Mono's global linear-scan allocator only takes register-sized integer, pointer and reference locals that are not address-taken or volatile; variables used in or across exception clauses become volatile.
- Evidence: Mono E1 A07-F12 (the E4 machine-code probe of the `try` placement is homed in LOOPS-01).
- Conflicts: none.
- Knowledge target: knowledge/csharp-rules/csharp-language-rules.md:14 contradicts for Mono ("`try`/`catch` on a hot path is acceptable"); knowledge/memory-layout/hotpath-structure.md:7 contradicts for Mono ("try/catch itself is free"); HANDOFF also records that `foreach` over `List<T>` (an implicit `try`/`finally`) stops inlining on Mono.
- Verify: timing of the `try` placement on Mono with a real loop body; ARM64 Mono.
- Verify result (2026-12-17, class C, deferred: no rule change (the placement advice rests on the machine-code reading that a `try` makes the variables volatile; a timing would only size the gain) and class D (ARM64 Mono: hardware-limited, the rule states the limit) (A07-F12, Z118-F02, E1/E4).

### LOOPS-09: Write Burst vector-candidate loops as unit-step int loops over a count computed before the loop
- Class: backend-specific (Burst)
- Rule: For loops that should auto-vectorize in Burst, use a unit-step `int` counter bounded by a count computed before the loop and derive other indices from it (count elements, not `i += 2` or `i += 3`; no `while (p < end)` pointer walks; float positions as `start + i * step`); write a short fixed inner loop inside a per-element loop as straight-line code. Leave strength reduction and pointer walking to LLVM (index type and pointer increments produce the same scalar loop). Use `Hint.Assume` or `[AssumeRange]` only for facts guaranteed by a check, since a false assumption is undefined behaviour.
- Do not apply when: the loop is a scalar recurrence that cannot vectorize anyway (shape is then free); Mono and IL2CPP were not checked for the stepped-loop shape.
- Backends: Burst 2.0.0 (LLVM 21.1.3) on X64_SSE4, AVX2, ARMV8A_AARCH64.
- Mechanism: a stepped counter is a wrapping `add` without `nsw`, so LLVM cannot compute the trip count ("Cannot vectorize uncountable loop"); a constant inner loop inside the per-element loop blocks vectorization of the outer one; induction-variable simplification widens `int` indices itself.
- Evidence: Burst E4 H02-F07, H03-F08, H03-F09, M06-F04, G02-F09, B06-F11; CoreCLR E2 E07-F03 (the RyuJIT loop work Burst's LLVM already does).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:31-33 (Route C says Burst "vectorizes automatically"; missing the loop-shape conditions); knowledge/jobs-burst-dots/burst.md:3 (states vectorization unconditionally; overstated); proposed new file knowledge/compiler-runtime/loop-optimization.md (missing).
- Verify: a timing that the unit-step rewrite of an AoS walk is faster in a real job; Mono and IL2CPP behaviour for the same shapes.
- Verify result (2026-12-17, class C, deferred: no rule change (the unit-step shape rests on LLVM trip-count asm E4; Z793-F06 and Z793-F07 time AoS against SoA but not the rewrite, and a timing would only size a gain; the do-not-apply line already says Mono and IL2CPP were not checked for the stepped shape) (H02-F07, H03-F08, Z793-F06, Z793-F07, E4).

### LOOPS-10: Mark written pointers [NoAlias] in raw-pointer Burst loops and copy struct-held pointers into locals
- Class: backend-specific (Burst)
- Rule: In Burst loops over raw pointers, `UnsafeList`-style buffers or function-pointer kernels (no job-container aliasing facts), mark every written pointer `[NoAlias]` when it cannot overlap the inputs, and copy a pointer and bound held in a struct passed by `ref` into locals before the loop. Each may-alias pointer pair adds a runtime overlap check that runs on every loop entry and raises the trip count below which the scalar loop runs.
- Do not apply when: the buffers can overlap (then `[NoAlias]` is a correctness bug); the loop indexes indirectly (`a[idx[i]]`), which stays scalar or an emulated gather either way.
- Backends: Burst 2.0.0 (LLVM 21.1.3) on X64_SSE4, AVX2, ARMV8A_AARCH64.
- Mechanism: LLVM 21 versions may-alias affine loops behind runtime checks (no 8-check limit, cap 128, minimum trip count grows per check); it cannot version when the bound or base pointer lives in memory the loop may write.
- Evidence: Burst E4 B08-F03, B08-F04, Z069-F03.
- Conflicts: none between findings (Z069-F03 extends B08-F03 with the trip-count effect); B08-F03 contradicts the Unity Manual's "fully scalar, about 32x slower" example for LLVM 21.
- Knowledge target: knowledge/jobs-burst-dots/burst.md (missing aliasing and `[NoAlias]`); proposed knowledge/compiler-runtime/loop-optimization.md.
- Verify: timing of a short, often-called loop with and without `[NoAlias]` (the check cost was not measured).
- Verify result (2026-12-17, class A: timed on a Haswell-E Burst static method with six pointer parameters, `[NoAlias]` saves 37 ns per call at 16 elements, about 10 ns at 64 and nothing at 4,096; the checks cost shows as a higher trip-count threshold (Z793-F08, Z793-F06, B08-F03, E5).

### LOOPS-11: In Burst, write conditional updates as unconditional loads plus select-stores over memory the job owns
- Class: backend-specific (Burst; outcome differs by ISA and CPU)
- Rule: When a Burst loop updates or accumulates only some elements, load the inputs unconditionally and write `o[i] = c ? a[i] : o[i]` or `math.select`, provided the whole range is valid memory and no other thread writes those elements. Conditional loads block vectorization on SSE4 and NEON (the default x64 and ARM targets); conditional stores become a branch and scalar store per lane there, and AVX2 masked stores are microcode on AMD Zen 1 to Zen 4.
- Do not apply when: another thread may write the same elements (the select-store rewrites them); the range is not fully readable; stores are rare (the per-lane branch form can win); byte or short data (no masked store even on AVX2).
- Backends: Burst 2.0.0 on X64_SSE4, AVX2 (masked forms), ARMV8A_AARCH64; AMD Zen 1 to Zen 5 and Intel cores for masked-store costs.
- Mechanism: LLVM may widen a conditional load only if the address is provably dereferenceable for every lane or the target has masked loads; conditional stores need masked stores, a load-blend-store it may not assume is race-free, or per-lane scalar stores; `vpmaskmovd` stores cost about 12 cycles on Zen 1 to Zen 4 and masked operations can take microcode assists of hundreds of cycles.
- Evidence: Burst E4 H02-F03, H02-F04, G11-F02, G07-F11 (hardware E1/E2 for the masked-operation costs).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:33 (agrees: branch-free inner loop or `math.select`; missing the owned-memory and full-range conditions and the AVX2 masked-store cost).
- Verify: timing of the select-store against the masked-store loop on a Zen 2 to Zen 4 CPU.
- Build pass (2026-12-12, Z793-F05, E4; folded 2026-12-17): the Rule's "(the default x64 and ARM targets)" is wrong for x64: a default 6000.6.11f1 x64 player ships X64_SSE2 and AVX2, no X64_SSE4 (only without a saved `BurstAotSettings_*.json`), so with defaults AVX2 CPUs run the masked forms and every other x64 CPU the SSE2 variant (conditional loads on X64_SSE2 not probed); ARMV8A stays the Arm64 default (fixes.md: span-simd-concurrency/simd.md L33 second entry).
- Verify result (2026-12-17, class D: hardware-limited (Zen 2 to Zen 4 CPU; the probe machine is an i7-5930K Haswell-E); the rule states the limit (H02-F04, G11-F02, E1/E4).

### LOOPS-12: Handle vector loop tails by padding, an overlapping last vector, or a masked identity
- Class: conditional (short or odd-sized inputs in vectorized code)
- Rule: In Burst SIMD loops, prefer in order: pad data to a multiple of the vector width; re-process an overlapping last vector for idempotent, out-of-place operations (search, contains, `dst = f(src)`); mask the overlapped lanes to the identity for reductions; a scalar remainder loop last. Give fixed small arrays sizes that are multiples of 4 (SSE4, NEON) or 8 (AVX2). Test the small-input case first, check the length before unsigned `length - width` arithmetic, and take start references with `MemoryMarshal.GetReference` (safe for empty buffers).
- Do not apply when: the update is in place and not idempotent (overlap applies it twice); the input is shorter than one vector (only scalar or padded code is safe); parallel batches would overlap each other's elements.
- Backends: Burst 2.0.0 (X64_SSE2/SSE4, AVX2, ARMV8A_AARCH64) with Unity.Mathematics or intrinsics; padding also helps Mono and IL2CPP code.
- Mechanism: LLVM 21 needs 8 32-bit elements before vector code runs on SSE4 and ARM (interleave 2) and only AVX2 has a vectorized epilogue; known trip counts under 16 vectorize only without a scalar tail; SSE and NEON masked loads are emulated and may touch masked-off memory.
- Evidence: Burst E4 I11-F01, H02-F02, H02-F08, D06-F10, C07-F11, C07-F12, C07-F05, I11-F02; general E1 C07-F10.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md (missing tail handling; the Route A example at :10-23 shows only a scalar tail).
- Verify: timing of overlap versus scalar tail for arrays of a few dozen elements on SSE4 and ARM.
- Verify result (2026-12-17, class C: probe to build: "Burst job" SSE4 (X64_SSE4 target) timing of overlapping last vector, scalar tail and padding for 24 to 96-element inputs; changes: LOOPS-12 preference order (overlap before scalar tail) and its Do-not-apply short-input line; ARM part is class D (hardware-limited, the rule states the limit) (I11-F01, H02-F02, Z793-F06, E4).

### LOOPS-13: For Burst loops over 3-component data, use SoA, float4 packs or plain float fields, not float3 fields
- Class: backend-specific (Burst)
- Rule: For large homogeneous arrays processed with the same math in Burst, store x/y/z as separate arrays (or float4 packs) so loops vectorize across elements; array-of-struct loops with plain `float` fields or `UnityEngine.Vector3` vectorize as interleaved groups, but loops over `float3` fields do not.
- Do not apply when: elements are processed one at a time or counts are small; Mono and IL2CPP code (no automatic vectorization across elements; SoA there costs three cache lines per element unless the loop is vectorized, HANDOFF).
- Backends: Burst on X64_SSE4, AVX2, ARMV8A_AARCH64; Unity.Mathematics module in 6000.6.
- Mechanism: Burst reads a `float3` field as a 12-byte vector load (`vmovsd` plus `vinsertps`), which LLVM's interleaved-access grouping does not recognize; scalar fields at constant offsets form interleave groups (shuffles on x86, `ld3`/`st3` on ARM).
- Evidence: Burst E4 H02-F09, B15-F14.
- Conflicts: none (H02-F09 refines D06-F04, which is not a loops input).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:8 contradicts in part ("Vector3 ... vectorize worse": AoS `Vector3` loops vectorize, `float3` loops do not); knowledge/memory-layout/aos-to-soa.md:15-16 agrees for Burst only (HANDOFF lists it as overstated for Mono and IL2CPP).
- Verify: timing of AoS `Vector3`, AoS `float3` and SoA loops in a job.
- Verify result (2026-12-17, class A (AoS `float3` versus SoA in a Burst job: SoA 0.45 ns per particle against AoS `float3` 1.4 to 4.5 times that, AoS `float3` never vectorizes across particles) and class C: probe to build: "Burst job" timing of AoS with plain `float` fields and with `Vector3` against `float3` AoS and SoA; changes: LOOPS-13 Rule claim that plain-float and `Vector3` AoS loops vectorize as interleaved groups, and burst.md:8 (Z793-F06, Z793-F07, H02-F09, E5/E4).

### LOOPS-14: Break reduction dependency chains with several independent accumulators
- Class: conditional (latency-bound reductions over more than a few vectors of data)
- Rule: When a sum, dot product, popcount or min/max loop is bound by one loop-carried chain, keep several independent accumulators (about latency times throughput: 4 to 8 on big cores; for float SIMD several `float4` accumulators) and combine them pairwise after the loop. In Burst, float reductions stay one serial chain in the default float mode (x86) or become an in-order reduction (ARM), so write the accumulators by hand or use `FloatMode.Fast` where the order may change; integer reductions are split automatically only in loops Burst vectorizes (a `math.countbits` sum on X64_SSE4 stays one `popcnt` chain: write four accumulators). On Mono and IL2CPP, several scalar accumulators are the only lever. Do the horizontal sum once after the loop.
- Do not apply when: the data does not fit in cache (bandwidth bound); the float result must be bit-identical to the sequential sum; the loop is short (a few vectors).
- Backends: all; Burst 2.0.0 probed on X64_SSE4, AVX2, ARMV8A_AARCH64; IL2CPP clang gives integer sums two vector accumulators but never reassociates floats; Mono and IL2CPP scalar accumulators not probed.
- Mechanism: an add or FMA chain runs at its latency (2 to 5 cycles depending on core); compilers may not reassociate float adds without fast-math, and FMA lengthens a chain that runs through the addend.
- Evidence: Burst E5 Z326-F08 (four popcount accumulators 2x on X64_SSE4 in cache); Burst E4 B06-F07, D06-F09, I01-F08, I01-F30, G04-F08, H02-F10, G14-F06, C07-F23, D06-F08; hardware E1 G11-F12; native C++ E2 I16-F01.
- Conflicts: I01-F08 (Burst splits integer reductions itself) versus Z326-F08 (a popcount sum stays one chain on X64_SSE4): I01-F08 holds only for loops Burst vectorizes; settle by restating I01-F08 with that condition.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:10-23 (Route A example uses one accumulator; also HANDOFF: `Vector<T>` is not accelerated in Unity managed code); simd.md:31-33 (missing the float-reduction condition for Burst); proposed knowledge/compiler-runtime/loop-optimization.md.
- Verify: Mono and IL2CPP timing of 1 versus 4 scalar float accumulators; `Loop.ExpectVectorized` on ARM passes for ordered float sums (see LOOPS-26).
- Verify result (2026-12-17, class C: probe to build: "managed player" Mono and IL2CPP Windows x64 Release timing of a scalar float sum with 1, 2, 4 and 8 accumulators; changes: LOOPS-14 Backends line ("not probed") and the claim that several scalar accumulators are the only lever there; the ARM `Loop.ExpectVectorized` part is class D (hardware-limited, the rule states the limit) (G04-F08, D06-F09, E1/E4).
- Verify result (2026-12-18, class C probed): Backends gains "Mono and IL2CPP scalar accumulators probed (Windows x64)"; the claim holds: neither backend vectorizes or reassociates a float sum, and 2, 4 and 8 scalar accumulators run 2.0x, 2.5x and 2.6x faster on IL2CPP (Master and Release) and 2.0x, 3.2x and 3.5x on Mono, whose JIT keeps the single accumulator in a stack slot and adds in double (about 15 cycles per element on i7-5930K) (V07-F05, E4/E5).

### LOOPS-15: Register-block compute-bound Burst kernels to the register file
- Class: architecture-specific
- Rule: For compute-bound kernels that reuse loaded data (matrix products, min-plus products, convolutions), compute a block of outputs per pass with the accumulators in `float4` locals: up to 12 accumulators on x64 (16 vector registers) and up to 24 on ARM64 (32 registers) only with `FloatMode.Fast` on the entry point; use separate code paths per target.
- Do not apply when: the kernel is memory-bound; the block plus operand registers exceeds the register file (the compiler spills); `float4` keeps 128-bit width even on AVX2, so the block reaches at most half the AVX2 peak.
- Backends: Burst 2.0.0 on X64_SSE4, AVX2, ARMV8A_AARCH64.
- Mechanism: each loaded vector feeds several operations, raising arithmetic per load above what L1 and memory can supply for one output at a time.
- Evidence: Burst E4 I17-F14; native C++ E2 I16-F04.
- Conflicts: none.
- Knowledge target: proposed knowledge/compiler-runtime/loop-optimization.md (loop tiling; missing everywhere).
- Verify: timing of a tiled kernel against the plain loop in Burst.
- Verify result (2026-12-17, class C: probe to build: "Burst job" X64_SSE4 and AVX2 timing of a 4x3 `float4` register-blocked matrix kernel against the plain loop, `FloatMode.Fast`; changes: LOOPS-15 accumulator counts (12 on x64) and the claim it helps at all in Burst (I17-F14, I16-F04, E4/E2).

### LOOPS-16: Write min/max and argmin reductions in the shapes Burst vectorizes
- Class: backend-specific (Burst; Mono and IL2CPP stay scalar)
- Rule: In Burst, write float min/max reductions with `math.min`/`math.max` in the default float mode, one reduction per loop (not a ternary; `FloatMode.Fast` does not help). For argmin over floats or ints, keep vectors of running minima and their indices (4 `float4`/`int4` pairs per step, `math.select` updates, lowest-index tie-break at the end; pad n to a multiple of 16); a block-min then rescan form also works for ints. On Mono and IL2CPP keep a scalar running minimum.
- Do not apply when: n is small; ties must resolve differently; IL2CPP Android code (clang 18 does not vectorize float min, LOOPS-04).
- Backends: Burst 2.0.0 (X64_SSE4, AVX2 timed; ARMV8A compiled); Mono x64 and IL2CPP x64 timed for the scalar baseline.
- Mechanism: LLVM 21 recognizes `math.min` as a min reduction (with a NaN fix-up per vector on x86) but not a ternary, and does not vectorize argmin, reverse find-first or float min-plus-max in one loop.
- Evidence: Burst E5 Z326-F03 (Mula form 4-5x scalar, 2.6-3x the block form for floats); Burst E4 I16-F02, H02-F06, I01-F24.
- Conflicts: I01-F24 (block form; float argmin stays scalar in Burst) versus Z326-F03 (the value-plus-index vector form vectorizes floats and is faster): settle by adopting Z326-F03's form for floats and keeping I01-F24's block form as the int alternative.
- Knowledge target: knowledge/compiler-runtime/branch-optimization.md:7 (BCL `Math.Min/Max` "already optimal and vectorizable"; missing the Burst `math.min` condition; HANDOFF lists a contradiction from Z162); proposed knowledge/compiler-runtime/loop-optimization.md.
- Verify: ARM timing; the NaN fix-up cost on x86.
- Verify result (2026-12-17, class D (ARM timing: hardware-limited, the rule states the limit) and class C, deferred: no rule change (the x86 NaN fix-up is part of the `math.min` form the rule already prescribes and Z326-F03 timed; a separate cost would not change the shape) (Z326-F03, I16-F02, E5/E4).

### LOOPS-17: In Burst, write early-exit searches with explicit multi-vector compares
- Class: backend-specific (Burst)
- Rule: Burst leaves early-exit search loops over pointers or `NativeArray` scalar, so write them explicitly: compare four `int4`/`float4` blocks per iteration, OR the masks, branch once on `math.any`, and only on a hit build the index with `math.bitmask` and `math.tzcnt`. Plain counting and masked-sum loops need no hand work (Burst vectorizes them). Auto-vectorization of an early exit happens only when the searched memory has a size LLVM can see and the bound has a constant maximum (`static readonly` arrays, `math.min(n, C)`-capped stack buffers).
- Do not apply when: the hit is usually in the first few elements or inputs are very short (gains shrink); a whole-range any-of reduction fits the need (vectorizes without an early exit).
- Backends: Burst 2.0.0 (X64_SSE4, AVX2 timed; ARMV8A_AARCH64 compiled); AVX2 intrinsics only inside `IsAvx2Supported` (compiled out on the SSE4 target).
- Mechanism: LLVM 21 vectorizes a single early exit only when every speculative load is provably dereferenceable (affine address, constant maximum trip count, known object size).
- Evidence: Burst E5 M06-F01 (four `int4` compares about 0.3 of scalar time, AVX2 `v256` about 0.16); Burst E4 I01-F01, I01-F02, H02-F05, Z069-F02.
- Conflicts: H02-F05 (only constant-size local buffers vectorize) versus Z069-F02 (also `static readonly` arrays and `math.min`-capped buffers): Z069-F02 refines it from LLVM source and probes; settle by adopting Z069-F02's condition.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:31-33 (missing the early-exit limit); proposed knowledge/compiler-runtime/loop-optimization.md.
- Verify: ARM timing.
- Verify result (2026-12-17, class D: hardware-limited (ARM timing); the rule states the limit (H02-F05, Z069-F02, E4).

### LOOPS-18: On Mono and IL2CPP, search with a plain array loop or SWAR, not the class library's vector paths
- Class: backend-specific (Mono, IL2CPP)
- Rule: Unity's managed `IndexOf`/`SequenceEqual` helpers are the scalar .NET Core 2.1 code and `Vector<T>` is not hardware accelerated, so in managed hot code a plain array loop is the fastest search; `array.AsSpan().IndexOf(value)` beats `Array.IndexOf<T>` (which goes through `EqualityComparer<T>.Default` per element); for byte data, a word-at-a-time (SWAR) loop over `ulong` reads is the portable speedup. Real SIMD search needs Burst (LOOPS-17).
- Do not apply when: the search can run in Burst; the data is short.
- Backends: Mono x64 (timed); IL2CPP not timed; 64-bit targets for `ulong` SWAR.
- Mechanism: the 6.6 class library predates the .NET Core 3.0 intrinsic paths; `Vector.IsHardwareAccelerated` is false on Mono.
- Evidence: Mono E5 M06-F05 (`Span.IndexOf` 1.4x a plain loop); Mono and IL2CPP E1 E02-F04, E02-F05, E02-F10; CoreCLR E2 E05-F07.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:25 contradicts for Unity ("Check the BCL first ... don't hand-write what the BCL already vectorized": Unity's BCL search is scalar); HANDOFF also notes that libraries using `Vector<T>` without an acceleration check run 3-10x slower than a scalar loop in Unity.
- Verify: IL2CPP timing of plain loop, span `IndexOf` and SWAR.
- Verify result (2026-12-17, class C: probe to build: "managed player" IL2CPP Windows x64 Release timing of a plain array search loop, `AsSpan().IndexOf` and a `ulong` SWAR search; changes: LOOPS-18 Backends line ("IL2CPP not timed") and the claim that the plain loop is fastest there (M06-F05, E02-F10, E5/E1).
- Verify result (2026-12-18, class C probed): the Rule needs a backend and build condition: "a plain array loop is the fastest search" holds on Mono for `int` and in IL2CPP Release, but in IL2CPP Master `AsSpan().IndexOf` is 2.4x faster than the loop (the class library's unrolled helper inlined by `/LTCG`), while in Release it is 5x (`int`) and 3.5x (`byte`) slower (a call per element); "`AsSpan().IndexOf` beats `Array.IndexOf<T>`" fails in Release (2.20 against 1.41 ns); for bytes `Array.IndexOf<byte>` beats the plain loop on all three (1.9-2.2x) and `ulong` SWAR is fastest on all three (3.1x Mono, 4.8x IL2CPP) (Windows x64, i7-5930K; V07-F06, E4/E5).

### LOOPS-19: Keep run-time division and modulo out of loop bodies
- Class: conditional (a division or remainder per element by a loop-invariant run-time value)
- Rule: Constant divisors are fine (compiled to multiply and shift). For a loop-invariant run-time divisor, multiply by a precomputed reciprocal (floats) or a precomputed magic multiplier (integers, reused divisor); replace a wrap-around `(i + 1) % n` by a compare and conditional subtract; for modular sums accumulate in a wider type or conditionally subtract and reduce once after the loop; for powers of two use `>>` and `&` on unsigned values.
- Do not apply when: the divisor changes per element; exact float division semantics are required (reciprocal multiply rounds differently).
- Backends: Burst 2.0.0 (X64_SSE4, AVX2, ARMV8A_AARCH64 probed); Mono and IL2CPP same C# shapes, not probed (Mono leaves 64-bit constant division as a hardware divide).
- Mechanism: hardware division takes 10 to 20+ cycles, is poorly pipelined and never vectorizes in Burst on x86 (one scalar `div` per element); multiply-based forms vectorize.
- Evidence: Burst E4 I06-F02 (homed in NUMERICS-25), I01-F28 (homed in NUMERICS-23), I01-F38 (homed in NUMERICS-26), H02-F11; general E1 E02-F16 (shift and mask instead of signed `/ 32` and `% 32`).
- Conflicts: none.
- Knowledge target: proposed knowledge/compiler-runtime/loop-optimization.md (strength reduction; missing everywhere).
- Verify: Mono and IL2CPP timing of `% n` against the conditional subtract.
- Verify result (2026-12-17, class C: probe to build: "managed player" Mono and IL2CPP Windows x64 Release timing of `(i + 1) % n` against the conditional subtract and of a modular sum; changes: LOOPS-19 Backends line ("not probed") and whether the compare-and-subtract advice holds on managed backends (I06-F01, I01-F38, E4/E1).
- Verify result (2026-12-18, class C probed): Backends gains "Mono and IL2CPP probed"; the advice holds on both: a run-time `% n` costs about 7 ns per element, the compare-and-reset wrap 0.85 ns (Mono) and 1.28 ns (IL2CPP, where MSVC turns it into a `cmov` chain), the conditional-subtract modular sum 3.4-6.4x and a `long` accumulator reduced once 10-16x faster than `%` per element; the Rule's "constant divisors are fine" needs "except 64-bit divisors on Mono" (`long / 1000` 8.47 ns on Mono, a hardware divide, against 1.05 ns on IL2CPP) (Windows x64, i7-5930K; V07-F07, E4/E5).

### LOOPS-20: Make loop branches predictable first; use branchless forms only for unpredictable conditions and check the generated code
- Class: benchmark-dependent
- Rule: A branch in a hot loop costs only when it mispredicts: first make outcomes come in long runs (partition, sort or keep separate arrays per outcome when the per-element work is real); write branch-free code (selects, masks, branch-free binary search) only for conditions between about 25 and 75 percent taken, and read the generated code, because no Unity backend lets you force predication. Burst's `Hint.Likely`/`Hint.Unlikely` only move blocks; on Mono x64 only single-instruction integer selects become `cmov` (float selects stay branches); Burst's x86 backend can turn a select back into a branch on a loop-carried path.
- Do not apply when: the branch is predictable (it is nearly free); the compiler already emits a select; sorting every frame costs more than the mispredictions.
- Backends: Mono x64 (ARM64 no if-conversion), IL2CPP (C++ compiler decides), Burst 2.0.0 (X64_SSE4, AVX2, ARMV8A); x86-64 and ARM64.
- Mechanism: a misprediction flushes about 15 to 20 cycles of work; Roslyn already emits branch-free IL for `b ? 1 : 0` but not for general ternaries; Mono keeps IL block order, so an early exit inside a tight loop is jumped over every iteration (move it after the loop with `goto` or `break`).
- Evidence: Mono and IL2CPP E4 Z483-F10 (branch-free binary search 2x faster on IL2CPP, 1.2x on Mono up to 32K keys, Mono loses from 131K); Burst E4 I01-F18, B06-F10; Mono E4 E06-F04, E08-F06; Mono E1 E07-F10, E01-F04; native C++ E2 I01-F27, I02-F20; E0 K03-F01.
- Conflicts: none between findings.
- Knowledge target: knowledge/compiler-runtime/branch-optimization.md:4-6 (agrees: branchless only for random branches, read the assembly; :5 "the JIT usually already emits cmov" is wrong for Unity's Mono beyond single-instruction integer selects); :9-11 agrees (make branches predictable).
- Verify: ARM timing of the branch-free binary search; the Mono early-exit layout gain (E0 for its size).
- Verify result (2026-12-17, class D (ARM timing of the branch-free binary search: hardware-limited, the rule states the limit) and class C: probe to build: "managed player" Mono Windows x64 Release timing of an early exit inside a tight loop against the same exit moved after the loop with `break`; changes: LOOPS-20 Mechanism and the "move it after the loop" advice (E0 size, K03-F01) (Z483-F10, E06-F04, E4/E0).
- Verify result (2026-12-18, class C probed): the Mechanism's block order holds (Mono keeps an in-loop `return` block inside the loop and jumps over it each iteration), but the advice does not: on Mono the in-loop `return` ran 9% faster than `break` or `goto` at 4,096 chars and `break` 19% slower at 48 (IL2CPP: all three equal), so drop "move it after the loop with `goto` or `break`" or mark it unmeasured on x64 (Mono x64 player, i7-5930K; V07-F08, E4/E5).

### LOOPS-21: Hoist invariant branches and computations by hand on Mono and IL2CPP; Burst does it itself
- Class: backend-specific
- Rule: In Burst, leave an invariant `bool` or `switch` mode test and invariant arithmetic inside the loop: LICM hoists them and unswitching splits the loop per case. On Mono (no LICM, no unswitching) and IL2CPP (depends on the C++ compiler), hoist invariant work into locals and, where a mode test in a measured hot loop matters, write one loop per mode by hand. Code shared by all backends should use the shape that needs least compiler help.
- Do not apply when: the condition can change during the loop (aliasing, LOOPS-10); many independent flags (each unswitch doubles loop code).
- Backends: Burst 2.0.0 (X64_SSE4, AVX2, ARMV8A); Mono 6.6 JIT; IL2CPP clang (MSVC not covered).
- Mechanism: Burst runs LLVM 21 at O3-like settings with LICM and non-trivial unswitching; Mono's JIT runs neither; IL2CPP gets them from the platform C++ compiler after its checks.
- Evidence: Burst E4 H03-F05, H03-F17.
- Conflicts: none.
- Knowledge target: knowledge/compiler-runtime/optimization-ladder.md:10 (L3 Compiler lists no loop transforms; missing); proposed knowledge/compiler-runtime/loop-optimization.md.
- Verify: Mono timing of a hand-unswitched loop; IL2CPP MSVC unswitching.
- Verify result (2026-12-17, class C: probe to build: "managed player" IL2CPP Windows x64 Release, read the MSVC C++ and asm of a loop with an invariant `bool` mode test for unswitching; changes: LOOPS-21 Backends line ("MSVC not covered"); and class C, deferred: no rule change (Mono timing of a hand-unswitched loop: the rule already limits hand unswitching to measured hot loops) (H03-F05, H03-F17, E4).
- Verify result (2026-12-18, class C probed): Backends "MSVC not covered" becomes "MSVC 14.52 does not unswitch (Master and Release machine code keep the mode test in the loop)"; a hand-unswitched loop ran 1.25x faster in the cheap mode on IL2CPP and 1.22x on Mono, and in the costlier mode 1.14x on Mono and not at all on IL2CPP, so the hand-unswitching advice for measured hot loops holds on IL2CPP Windows too (i7-5930K; V07-F09, E4/E5).

### LOOPS-22: Peel a special first or last iteration by hand in Burst
- Class: backend-specific (Burst)
- Rule: When only the first or last iteration of a loop differs (`i == 0 ? x : b[i - 1]`, `i == n - 1 ? 0 : a[i] + a[i + 1]`, a value set after the first pass), handle that element before or after the loop and run the loop over the regular range.
- Do not apply when: the body would not vectorize anyway.
- Backends: Burst 2.0.0 (LLVM 21.1.3) on X64_SSE4, AVX2, ARMV8A_AARCH64.
- Mechanism: LLVM peels inside the loop unroller, after the vectorizer has already rejected the irregular loop; last-iteration peeling exists only for `!=` loops.
- Evidence: Burst E4 H03-F07, Z069-F05.
- Conflicts: none.
- Knowledge target: proposed knowledge/compiler-runtime/loop-optimization.md (missing).
- Verify: probe and time the hand-peeled form (Z069-F05 did not probe it separately).
- Verify result (2026-12-17, class C: probe to build: "Burst job" X64_SSE4 and AVX2 timing and asm of a hand-peeled first-or-last iteration against the in-loop special case; changes: LOOPS-22 Rule (whether peeling pays at all) and its Evidence level (H03-F07, Z069-F05, E4).

### LOOPS-23: Fuse, split and interchange loops by hand; Burst does none of it
- Class: conditional
- Rule: Burst runs no loop fusion, distribution, interchange, unroll-and-jam or flattening. Merge element-wise passes over the same data into one loop or job with intermediates in locals; split a loop-carried recurrence from independent work so the independent part vectorizes; order nested loops so the inner loop walks memory contiguously (or work on a transposed copy); move rare expensive cases out of the main loop into a follow-up pass.
- Do not apply when: an intermediate is reused by many outputs or the next step needs a global result first (reduction, prefix sum): keep the separate pass; the deferred pass's queue costs more than the branch it removes.
- Backends: Burst 2.0.0 (LLVM 21.1.3) on X64_SSE4, AVX2, ARMV8A_AARCH64; Mono and IL2CPP do not fuse or interchange either (not probed).
- Mechanism: the LLVM 21.1.3 pipeline Burst uses leaves these passes off; loop load elimination only forwards one stored value per iteration and the loop stays scalar.
- Evidence: Burst E4 H03-F01, H03-F14, I17-F12; native C++ E2 I16-F03; E0 B13-F07.
- Conflicts: none.
- Knowledge target: knowledge/memory-layout/data-oriented-pipeline.md:14 (agrees: merge steps that read the same data); proposed knowledge/compiler-runtime/loop-optimization.md (fission and interchange missing).
- Verify: recheck the pass list after a Burst upgrade (LLVM version changes between releases); timing of a fused against a two-pass job.
- Verify result (2026-12-17, class E: Mark decides whether to recheck the pass list on a newer Burst than the 2.0.0 shipped with 6000.6.11f1 (none installed); and class C: probe to build: "Burst job" timing of a fused loop against two passes over the same data; changes: LOOPS-23 Do-not-apply conditions and the fuse advice (H03-F01, H03-F14, E4).

### LOOPS-24: Do not hand-unroll by default
- Class: benchmark-dependent
- Rule: Leave unrolling to the compiler: Burst fully unrolls constant trip counts up to about 56 short iterations and interleaves vectorized loops, and unrolling a loop-carried chain gains nothing (split it into independent accumulators, LOOPS-14). Hand-unroll by 2 to 4 with a remainder loop only for short scalar loops that stay rolled, after measuring; keep hot loop bodies within the micro-op cache (about 1.5K to 6K ops depending on core, halved under SMT); a short fixed inner loop run once per outer element costs one exit misprediction per outer element on cores whose loop predictor limit is below its count (above 12 on Zen 1 and Zen 2).
- Do not apply when: Mono code, where no compiler unrolls (hand unrolling may help but was not measured on 6.6).
- Backends: Burst 2.0.0 (X64_SSE4, AVX2, ARMV8A_AARCH64); x86-64 cores from Haswell and Zen 1 on for the front-end limits; ARM not covered for those.
- Mechanism: no partial or runtime unrolling of scalar loops in Burst's pipeline; LLVM reassociates hand-unrolled recurrences back onto one chain; large unrolled AVX2 loops leave the op cache and drop to 2 to 3 instructions per clock.
- Evidence: Burst E4 H03-F06, I01-F31; hardware E1 G04-F01, G04-F05, G11-F07.
- Conflicts: none.
- Knowledge target: knowledge/compiler-runtime/optimization-ladder.md:5-12 (no loop-level layer; missing); proposed knowledge/compiler-runtime/loop-optimization.md.
- Verify: Mono timing of a hand-unrolled scalar loop; Burst timing of a 2x to 4x hand unroll of a rolled loop.
- Build pass (2026-12-12, Z821-F04, E2 native x86, inference E0; folded 2026-12-17): finding-level: G04-F01 item (d) overstates return mispredictions in recursion. On Intel only returns that unwind more than 16 levels below the deepest point reached mispredict (a balanced depth-20 tree walk loses at most about 60 of two million returns); a degenerate chain unwound in one go pays about D - 16 mispredictions of about 22 cycles each on Haswell. Converting recursion to an explicit stack still removes call overhead and stack-depth risk (LAYOUT-22), not prediction cost.
- Verify result (2026-12-17, class C: probe to build: "managed player" Mono Windows x64 Release timing of a 1x and 4x hand-unrolled scalar loop; changes: LOOPS-24 Do-not-apply line ("hand unrolling may help but was not measured") and class C: probe to build: "Burst job" timing of a 2x to 4x hand unroll of a rolled loop; changes: the "gains nothing" claim and the Evidence level. The Build pass line (Z821-F04) corrects G04-F01 item (d), which the candidate does not cite for return mispredictions: candidate text not wrong (H03-F06, G04-F01, Z821-F04, E4/E2).
- Verify result (2026-12-18, class C probed, Mono part): Do-not-apply "hand unrolling may help but was not measured" becomes: on Mono a 4x hand unroll gained 1.1x for a one-chain `int` sum (1.3x with four accumulators) and nothing for a store loop, so it is a small body-dependent gain to measure; not in the candidate: MSVC does not unroll IL2CPP loops either and a 4x hand unroll gained 1.25x on both loops there (Windows x64, i7-5930K; V07-F10, E4/E5). The Burst part stays open (another setup).

### LOOPS-25: Give hot Burst loops whole ranges; no opaque call per element
- Class: backend-specific (Burst)
- Rule: Keep helpers called from a hot Burst loop inlinable (small, or `[MethodImpl(MethodImplOptions.AggressiveInlining)]`), and hoist calls that stay calls out of the loop. Do not call a Burst function pointer per element: select between whole batch kernels, or use a job. Use `IJobParallelForBatch` when per-index work is tiny so the inner loop is one loop the compiler can vectorize.
- Do not apply when: the per-element decision is unpredictable and expensive anyway (a function pointer then costs about what a `switch` costs); the callee lowers to an LLVM intrinsic (`math.sqrt` and similar are hoisted).
- Backends: Burst 2.0.0 (X64_SSE4, AVX2, ARMV8A_AARCH64); function pointers with Mono and IL2CPP; Collections 6.6.0 for the batch job.
- Mechanism: a non-inlined call is opaque: no hoisting, CSE, dead-call removal or constant propagation across it, and the loop does not vectorize ("call instruction cannot be vectorized").
- Evidence: Burst E4 H03-F03, B03-F27, B14-F24; Burst E3 K07-F04 (Burst 1.2.3: inline code 2.7x to 5x faster than a per-element function pointer when the choice is predictable).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/burst.md:11 contradicts ("a `[BurstCompile]` static method plus a function pointer is a good way to speed up a single math-heavy function in place": true only for batch-sized calls).
- Verify: 6.6 timing of a per-element function pointer against inline code.
- Verify result (2026-12-17, class C: probe to build: "Burst job" (Burst 2.0.0, 6.6) timing of a per-element function pointer call against inline code, predictable and unpredictable choice; changes: the LOOPS-25 Rule's "2.7x to 5x" evidence and the do-not-apply cost claim (K07-F04 was Burst 1.2.3, E3; Z793-F08 times only the managed-to-Burst call) (K07-F04, B03-F27, E3).

### LOOPS-26: Guard loops that must vectorize with Loop.ExpectVectorized, knowing its limits
- Class: backend-specific (Burst; API labelled experimental in the 6.6 Manual)
- Rule: Call `Unity.Burst.CompilerServices.Loop.ExpectVectorized()` unconditionally in the body of a hot Burst loop that must vectorize, so a later change that breaks vectorization fails compilation (BC1321). Do not call it inside an `if`; do not use it as a "runs wide" guard for float reductions, because on ARMV8A an in-order float reduction counts as vectorized.
- Do not apply when: the loop is legitimately scalar; managed (non-Burst) code (the calls are no-ops); code that is also compiled for the Web (WASM32) target, where Burst emits no SIMD, so the call fails the Web build with BC1321 (B06-F16).
- Backends: Burst 2.0.0 on x86-64 and ARM64; not WASM32 (no SIMD, BC1321).
- Mechanism: the intrinsic is a compile-time check of LLVM's vectorization outcome for the enclosing loop.
- Evidence: Burst E4 B06-F13; WASM32 E4 B06-F16 (added 2026-12-12 per Z792; homed here).
- Conflicts: none (the Manual says it gives no error inside `if`; B06-F13 saw BC1321 there in 6000.6.11f1).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:10 (Inspector only; missing the compile-time check).
- Verify: behaviour after the API leaves experimental status; whether a scripting-define guard (for example `#if !UNITY_WEBGL`) keeps the check on other targets and out of Web builds (not probed).
- Build pass (2026-12-12, Z792-F03, E4; folded 2026-12-17): in a built 6000.6.11f1 Web player Burst's WASM32 loop is scalar (a 4x unrolled `int` sum) while the IL2CPP copy of the same loop vectorizes. Burst is compiled and linked on Web only with WebAssembly 2023 on (the Web build program passes `lib_burst*` to the link only when `IsWasm2023()`; with it off the build has no Burst step and jobs run as IL2CPP code), so the BC1321 failure in Do not apply can arise only with WebAssembly 2023 on (inferred; no build with `Loop.ExpectVectorized` made).
- Verify result (2026-12-17, class B (a `#if !UNITY_WEBGL` guard: `UNITY_WEBGL` is a documented Web player scripting symbol in the 6000.6.11f1 Manual `scripting-symbol-reference.html:216`, so the call stays compiled on every other target and is removed from Web builds; C# preprocessor semantics, not probed in a Web build) and class E (behaviour after the API leaves experimental status needs a later Unity release, none installed; Mark decides when to recheck) (B06-F16, B06-F13, Z792-F02, E1/E4).

### LOOPS-27: Never stackalloc inside a loop body
- Class: hard (memory safety: a stack overflow cannot be caught)
- Rule: Allocate a `stackalloc` buffer once before the loop and reuse the span; never `stackalloc` inside a loop body, whatever the size.
- Do not apply when: never (no exception found).
- Backends: Mono and IL2CPP (Burst unverified); every C# version.
- Mechanism: stack memory from `localloc` lives until the method returns, so each iteration grows the frame; IL2CPP also zeroes each block (`alloca` plus `memset` under `localsinit`) and Mono never inlines a method containing `localloc`.
- Evidence: Mono and IL2CPP E1 C12-F07 (IL2CPP codegen E4 through the finding it cites).
- Conflicts: none.
- Knowledge target: knowledge/zero-gc/three-tier-buffers.md:7 contradicts ("Don't repeatedly stackalloc large amounts inside a loop" should be "never inside a loop").
- Verify: Burst behaviour.
- Verify result (2026-12-17, class C, deferred: no rule change (the rule is a hard "never" that stays whichever way Burst behaves; Z069-F04 already notes variable-size `stackalloc` blocks Burst inlining) (C12-F07, Z069-F04, E1/E4).

### LOOPS-28: Never poll a shared flag with a plain read in a loop
- Class: hard (correctness)
- Rule: A loop that waits for another thread or job must read the flag with `Volatile.Read` or `Interlocked`; never rely on an empty loop for delay or as an intentional hang.
- Do not apply when: never (loops that compute a used result are not affected).
- Backends: Burst 2.0.0 (X64_SSE4, AVX2, ARMV8A_AARCH64) probed; Mono and IL2CPP not checked here (HANDOFF: clang deletes such a loop, MSVC makes it endless, Mono runs it by accident).
- Mechanism: LLVM may assume side-effect-free loops terminate and deletes them; a plain read can be hoisted out of the loop.
- Evidence: Burst E4 H03-F10.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:9-10 (spinning guidance; missing the plain-read polling trap).
- Verify: Mono and IL2CPP behaviour of the same loop on 6.6.
- Verify result (2026-12-17, class A: IL2CPP clang deletes a polling loop on a plain field, MSVC turns it into an endless loop, Mono runs it by accident; Burst deletes it too (Z055-F02, H03-F10, E4).

### LOOPS-29: Treat small loop timing shifts after unrelated edits as code placement; do not pad or invert loops by hand
- Class: benchmark-dependent
- Rule: Do not hand-invert loops (Roslyn already emits bottom-tested loops) or try to control alignment from C#; when a loop benchmark moves by a few percent after an unrelated change, suspect code placement and compare variants across several builds before concluding.
- Do not apply when: the difference is large and reproducible across builds.
- Backends: Mono (x64 pads loop heads, ARM64 does not); IL2CPP Android NDK clang and Burst ARMV8A use the `generic` AArch64 tuning (no function or loop alignment, interleave count 2); x64 back-end defaults otherwise.
- Mechanism: loop-head alignment relative to fetch blocks and the micro-op cache changes front-end throughput independent of the source.
- Evidence: Mono E4 E04-F07; IL2CPP Android and Burst ARMV8A E1 Z341-F05.
- Conflicts: none.
- Knowledge target: knowledge/measurement/measurement-traps.md (no code-placement row; missing, also named in HANDOFF).
- Verify: none beyond adding the row.
- Verify result (2026-12-17, class A: nothing to verify beyond the row; adding the row is a rules-phase edit (E04-F07, Z341-F05, E4/E1).

## Conflicts

- A08-F03 and D08-F06 versus Z040-F03: IL2CPP span indexing cost (C# body with generic-context lookup versus il2cpp intrinsic timed equal to arrays); settle with the span loop C++ from a linked 6.6 player build on clang and MSVC (LOOPS-02, LOOPS-03).
- K08-F01 versus Z341-F02: whether NDK clang vectorizes a plain array loop; true only at `-O2` without LTO or with full LTO, not in Android Master ThinLTO or Release (LOOPS-04).
- D01-F18 versus K08-F04 and N02-F15: flat only versus jagged or flat as the replacement for `T[,]`; settle by timing jagged against flat on Mono and IL2CPP (LOOPS-07).
- K04-F05 versus K07-F12: whether caching `List<T>.Count` matters; on 6.6 Mono it saves at most a field load, IL2CPP unread (LOOPS-05).
- I01-F08 versus Z326-F08: Burst splits integer reductions into several accumulators only in loops it vectorizes (LOOPS-14).
- I01-F24 versus Z326-F03: float argmin in Burst is not scalar-only; the value-plus-index vector form vectorizes and beats the block form (LOOPS-16).
- H02-F05 versus Z069-F02: early-exit loops vectorize over any memory with a visible size and a constant maximum bound, not only constant-size local buffers (LOOPS-17).

## Dropped

- E03-F05: duplicate of LOOPS-02 (CoreCLR-only bounds-check proofs; the Unity side is LOOPS-02's hand-validated loop).
- E04-F05: duplicate of LOOPS-02 (same reason).
- E06-F05: duplicate of LOOPS-02 (same reason).
- E08-F03: duplicate of LOOPS-02 (same reason).
- E09-F03: duplicate of LOOPS-02 (same reason; its "rewrite unsafe as safe" advice does not transfer to Unity).

## Coverage

- A03-F04: compiler (`-checked+` overflow checks on every arithmetic op).
- A09-F11: allocation-gc (array-returning Unity APIs copy per access; covered by knowledge/gc-allocation/managed-allocation-checklist.md:6).
- A14-F09: memory-layout (stackalloc initializer cost; its loop note is LOOPS-27's rule).
- A16-F11: allocation-gc (iterator methods allocate a state machine per call).
- B19-F12: allocation-gc (`foreach` over a Transform allocates an enumerator: class allocation, not boxing, per HANDOFF).
- B01-F03: burst-jobs (`OptimizeFor` levels).
- B01-F04: burst-jobs (`OptimizeFor.Size` turns off loop vectorization and a global Size setting wins over per-method Performance).
- B15-F06: numerics (what `FloatMode.Fast` changes).
- B16-F05: dod (enableable-component bits and chunk fast paths).
- B16-F06: dod (IJobEntity dense, range and bit-by-bit loops).
- B16-F10: burst-jobs (IJobChunk parallelism capped by chunk count).
- D01-F26: memory-layout (`Span<T>.Clear` over `Fill(default)`).
- E04-F17: memory-layout (clearing and filling APIs in Unity's class library).
- E02-F02: csharp-general (fused `(start, length)` range check for hand-written slicing).
- E09-F10: csharp-general (`span[start..]` lowers to two-argument `Slice` in Unity's Roslyn).
- E05-F04: strings-serialization (hand forms for character-class tests in place of .NET 7 range proofs).
- E06-F10: strings-serialization (.NET 8 span helpers missing; hand loops).
- Z131-F04: strings-serialization (Latin-1 and ASCII widening and narrowing on Mono).
- Z131-F05: strings-serialization (byte substring search on Mono).
- Z131-F09: strings-serialization (Markdig character-set search on Mono).
- G04-F07: memory-layout (4K aliasing between loads and earlier stores).
- G11-F15: cpu-architecture (Zen load/store throughput, alignment and bank rules).
- I01-F09: memory-layout (count cache lines; bandwidth-bound loops).
- I01-F11: memory-layout (memory-level parallelism through interleaved lookups).
- H05-F04: measurement (reading llvm-mca reports on Burst loops).
- I01-F03: simd (narrow-lane accumulators and overflow flushing).
- I01-F23: simd (prefix sum in registers).
- I08-F06: simd (movemask from byte compares needs intrinsics in Burst).
- I08-F07: simd (flattening a bitmask into positions).
- I01-F32: numerics (Kahan summation survives the default float mode; `FloatMode.Fast` deletes it, a hard-rule candidate there).
- I17-F04: numerics (Horner versus Estrin polynomials).
- I17-F10: numerics (hand polynomials versus `math.sin`/`exp`/`log`).
- K10-F03: numerics (squared length versus length).
- I02-F02: dod (keep live elements packed instead of per-element active flags).
- I02-F11: dod (existence-based processing instead of per-entity booleans).
- I02-F23: dod (when dirty flags pay; qualifies the [HARD RULE] at knowledge/csharp-rules/write-algorithms.md:5).
- I02-F26: dod (one manager loop per behaviour over packed arrays).
- Z782-F03: unity-compat (VContainer's PlayerLoop entry points and tick-loop cost; "loops" here means the PlayerLoop, not code loops).
