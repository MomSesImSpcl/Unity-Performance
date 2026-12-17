# Merged findings: interop-unsafe

Status: done (ID check passed: 107 of 107 homed IDs placed exactly once, all 107 in candidate Evidence lines and tables, 0 in Dropped, 0 in Re-home; none missing, none duplicated, no other ID homed here). 41 candidates, 24 with a hard class (UNSAFE-04 to UNSAFE-09, UNSAFE-11 to UNSAFE-17, UNSAFE-21, UNSAFE-28, UNSAFE-30, UNSAFE-33 and UNSAFE-34 hard; UNSAFE-18, UNSAFE-19, UNSAFE-24, UNSAFE-25, UNSAFE-29 and UNSAFE-31 hard in part).
Inputs: research/findings at commit 76e4fcb ("research: frozen merge input set"); research/merged/homes.md (interop-unsafe: 107 homed IDs, each read in full); the 137 tagged IDs of interop-unsafe.tagged.tsv, cited where they add evidence; research/fixes.md; knowledge/ at origin/main 3a16532; already merged topics in research/merged/; 2026-12-12.

Reading notes: each homed finding ID has exactly one home, either in one candidate's Evidence line, in Dropped or in Re-home. Rule, Conflicts and Verify lines may mention IDs homed elsewhere. Knowledge line numbers refer to origin/main. Every timing comes from the one test machine (i7-5930K, Haswell-E, Windows 10, x86-64); ARM64 and Web claims without a timing there stay at their finding's evidence level and are listed under Verify.

## Candidates

### UNSAFE-01: Enable unsafe code per assembly with the asmdef box; `Span<T>` with `stackalloc` needs no unsafe flag
- Class: default
- Rule: Pointers, `fixed`, pointer-typed `stackalloc` and function pointers compile only in assemblies built with `/unsafe`. Turn it on per assembly: the asmdef "Allow 'unsafe' Code" box (`allowUnsafeCode`), or Player Settings > Other Settings > Script Compilation for the predefined assemblies such as Assembly-CSharp. Do not put `-unsafe` into a `csc.rsp`: the build passes it to every assembly that reads that file. Keep unsafe code in a small dedicated assembly where the design allows. `Span<T> s = stackalloc T[n]` and the span APIs are safe code since C# 7.2 and compile without the flag. The flag only changes what compiles: safe code gets the same IL, and unsafe code skips no Unity check by itself.
- Do not apply when: the code uses only spans and span `stackalloc`.
- Backends: Mono and IL2CPP (compile stage); C# 9; all platforms.
- Mechanism: csc refuses unsafe constructs without `/unsafe`; Unity writes `/unsafe+` into the response file of each assembly whose asmdef has the box (27 of 82 assemblies in A03-F07's sample project), while a `csc.rsp` line is copied verbatim into every assembly that uses that file.
- Evidence: Mono and IL2CPP E1, E4 A03-F07 (Manual and Player settings page; Bee input data `AllowUnsafeCode` and rsp `/unsafe+`; build-program IL); general managed E1, E4 A05-F17 (asmdef and Player settings pages; compile probe of a span `stackalloc` without `/unsafe` against Unity's references).
- Also relevant: LAYOUT-21 for the `stackalloc` budget.
- Conflicts: none.
- Knowledge target: knowledge/compiler-runtime/runtime-compatibility.md:8 (contradicts "Constrained by `allowUnsafeCode`"; fixes.md: compiler-runtime/runtime-compatibility.md L8 is an unverified audit fix that A05-F17 now backs); knowledge/workflows/perf-review-method.md:63 (fixes.md: workflows/perf-review-method.md L63); knowledge/compiler-runtime/function-pointers.md:5 (fixes.md: compiler-runtime/function-pointers.md L5, whose Allow 'unsafe' Code half A03-F07 backs); knowledge/compiler-runtime/unsafe.md (missing: the flag; fixes.md: compiler-runtime/unsafe.md L—).
- Verify: none.

### UNSAFE-02: Use unsafe code only behind a safe signature, with written preconditions, after a measured need
- Class: default
- Rule: Start safe (spans, `MemoryMarshal`, the bit converters) and add pointers, `Unsafe.As`/`AsRef` or `fixed` only where a measurement on the shipping backend shows a gain. Unity's Mono removes no bounds checks, so pointers are sometimes its only managed fix (LOOPS-02); IL2CPP has `Il2CppSetOption` (LOOPS-03); Burst is the supported route for hot loops. Wrap each unsafe region in the smallest method whose signature stays safe (span or array in, no pointer out), write its preconditions in the XML doc and a `// SAFETY:` comment at each dereference whose validity is not visible locally, and keep a safe reference version plus a test that compares both. C# 9 has only the original pointer model (`&` of a movable variable needs `fixed`; returning a pointer to a local is undefined; `void*` cannot be dereferenced); the C# 15 memory-safety model (`unsafe` expressions, unsafe fields, caller-visible obligations) does not compile, but its discipline works as a convention. For same-size value punning use `BitConverter.SingleToInt32Bits`/`Int32BitsToSingle`/`DoubleToInt64Bits` (IL2CPP inlines them to the same code as a pointer cast), `Unsafe.As<TFrom, TTo>(ref local)` on unmanaged types, or `math.asint`/`asfloat` in Burst; `Unsafe.BitCast` does not exist in 6.6. Do not use `Unsafe.As` where a plain cast is as cheap: a cast to a sealed class such as `string` is one type-pointer compare on IL2CPP.
- Do not apply when: Burst code over native containers, where pointers are the normal form; interop declarations, which need pointers by design (UNSAFE-27).
- Backends: Mono, IL2CPP, Burst; C# 9.
- Mechanism: unsafe code removes type and bounds safety, and users cannot change Unity's JIT or il2cpp, so the trade-off is per backend: pointers buy most on Mono, less on IL2CPP, nothing in Burst.
- Evidence: Mono, IL2CPP, Burst E4, E1 C02-F17 (IL2CPP C++ for the bit converter and the pointer form; `Unsafe.BitCast` absence through A11-F05 (homed in unity-compat, COMPAT-07)); general managed E1 D04-F23 (C# pointer rules, original and updated models).
- Also relevant: A11-F07 (homed in compiler, COMP-46) for which `Unsafe` members are Mono intrinsics; A08-F11 (homed in compiler, COMP-37) for sealed casts; D04-F18 (homed in loops, LOOPS-02).
- Conflicts: none.
- Knowledge target: knowledge/compiler-runtime/unsafe.md:22 (agrees on the discipline; fixes.md: compiler-runtime/unsafe.md L22, backend split of "the safe API is already the same speed"); knowledge/compiler-runtime/unsafe.md:17 (fixes.md: compiler-runtime/unsafe.md L17, `GetArrayDataReference` missing); knowledge/memory-layout/struct-layout.md:20 (agrees: `BitConverter` or `Unsafe.As` for bit reinterpretation, on unmanaged types only, UNSAFE-07).
- Verify: a Mono timing of `BitConverter.SingleToInt32Bits` against `Unsafe.As` (C02-F17 read IL2CPP output only).
- Verify result (2026-12-17, class C): probe to build: "managed player" (Mono Windows x64 Release) timing `BitConverter.SingleToInt32Bits`, `Int32BitsToSingle` and `Unsafe.As<float, int>` in a 1,024-element loop, medians over repeated runs, plus the machine code of each; changes: the Rule's "same code as a pointer cast" claim, which holds only for IL2CPP (C02-F17), and the Mono preference between the forms. No later finding times it on Mono (C02-F17, E4).

### UNSAFE-03: Treat an Editor pass as no evidence for unsafe code; test in IL2CPP Development players with forced collections, and gate pointer checks on the collections-checks symbol
- Class: default
- Rule: Lifetime and pointer bugs that a moving GC exposes at once usually pass in the Editor: Unity's GC never moves objects, a pointer left in a local keeps its target alive through conservative stack scanning, Mono turns invalid dereferences into a catchable `NullReferenceException` (UNSAFE-09), and Mono pins objects that IL2CPP refuses to pin (UNSAFE-05). Run unsafe code in an IL2CPP Development player; in tests, make the source object unreachable and call `GC.Collect()` after taking the pointer. Put debug checks for pointer code (for example a range check of the pointer against its buffer) in static methods marked `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]`, the pattern Collections uses: they run in Editor Mono code and in Burst jobs with safety checks on, and disappear from Burst with checks off and from every player. Do not use `#if DEBUG` for them: Unity defines `DEBUG` in every Editor compile (also with Release code optimization), so such checks always run in the Editor, Burst jobs included, and in players only in the Debug variant. Fuzz unsafe parsers of untrusted bytes (network, save files, mods) as a plain .NET library (SharpFuzz) and check its IL with `ilverify`; neither runs inside Unity's Mono or IL2CPP, so inside Unity use randomized EditMode tests.
- Do not apply when: code without pointers or `Unsafe` reinterpretation.
- Backends: Mono (Editor), IL2CPP players, Burst; all platforms.
- Mechanism: under a non-moving conservative GC a lifetime bug becomes an intermittent use-after-free that depends on allocation timing; Collections checks exist only with `ENABLE_UNITY_COLLECTIONS_CHECKS` or `UNITY_DOTS_DEBUG`, which players lack; Burst drops calls to methods conditional on the checks symbol when safety checks are off.
- Evidence: Mono and IL2CPP E4, E1 D04-F03 (Mono probe: an escaped `fixed` pointer still valid after collections; libil2cpp has no access-violation handler); Mono, IL2CPP, Burst E2 Z118-F11 (CoreCLR post; Unity side through A05-F03 (homed in compiler, COMP-03) for the Editor defines, B01-F07 (homed in burst-jobs) for Burst dropping conditional calls, B14-F02 (homed in burst-jobs) and B14-F21 (homed in burst-jobs) for the Collections pattern and player defines); general managed E0 D04-F24 (tool requirements; not tried).
- Conflicts: none.
- Knowledge target: new file knowledge/compiler-runtime/unsafe-correctness.md (missing: testing unsafe code in Unity); knowledge/compiler-runtime/unsafe.md:22 (extends item 3, the safe reference implementation and its test).
- Verify: SharpFuzz on a netstandard2.1 build of a library shared with Unity (D04-F24 not tried).
- Verify result (2026-12-17, class C, deferred): no rule change: the rule already says SharpFuzz and `ilverify` run only on a plain .NET build and that Unity code uses randomized EditMode tests; a run would only show the tool works on a netstandard2.1 library, which the rule does not claim (D04-F24, Z126 skipped, E0).

### UNSAFE-04: Pin for lifetime, not relocation: `fixed` for the call, a pinning handle while a pointer leaves the frame, released after the last use
- Class: hard
- Rule: Unity's Mono and IL2CPP never move objects, so a pin does nothing for relocation; it must keep the target alive. A raw pointer keeps its target alive only while it sits in a stack slot or register of the running method (interior pointers count); a pointer stored in a class field, a static, a `NativeArray`, a job struct, `UnsafeUtility.Malloc` memory or native plug-in memory keeps nothing alive, and an optimizer may drop the object's register after the last derived use. Inside one method use `fixed` (or span pinning) and call `GC.KeepAlive(obj)` after the last pointer use when the object could otherwise become unreachable. Whenever a pointer leaves the frame (field, job, thread, native code, async continuation), hold a pinned `GCHandle` or `UnsafeUtility.PinGCArrayAndGetDataAddress`/`PinGCObjectAndGetAddress` until the last use and then `GCHandle.Free`/`UnsafeUtility.ReleaseGCObject`, or copy the data into unmanaged memory. A synchronous native wrapper takes a `Span<T>` and pins it with `fixed` (an empty span gives a null pointer, which the native side must accept); an asynchronous one pins with `Memory<T>.Pin()` for the whole operation (one pinned `GCHandle` per call). Write pin code as if the GC moved objects: it is then also correct in code shared with .NET and on a CoreCLR-based Unity.
- Do not apply when: the memory is unmanaged (`NativeArray`, `UnsafeUtility.Malloc`, the stack): no pin, but its owner's lifetime rules apply (ALLOC-19 to ALLOC-21).
- Backends: Mono, IL2CPP; Burst code receives such pointers and inherits the rule; all ISAs.
- Mechanism: Boehm scans thread stacks and registers conservatively with interior pointers recognized, and heap objects with precise per-type bitmaps that mark only reference and byref fields (`int*`, `void*`, `IntPtr` fields are not marked); IL2CPP emits `fixed` as a plain local plus a raw pointer, with no pin operation; a moving GC would in addition invalidate unpinned addresses.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono, IL2CPP | E4, E1 | D04-F01 | no relocation: `mono_gc_is_moving` is false; Mono probe: same array address before and after three collections; IL2CPP `fixed` has no pin |
| Mono, IL2CPP | E4, E1 | D04-F02 | stack and register words keep targets alive, interior pointers included; pointer fields and native memory do not (Mono probe with 400 KB arrays; libil2cpp bitmaps and `ALL_INTERIOR_POINTERS`) |
| Mono, IL2CPP (upstream Mono guide) | E1 | C06-F20 | native code must keep managed objects alive (and pinned) while it uses them; "GC holes" |
| Mono, IL2CPP | E4, E1 | D08-F12 | span and `Memory<T>` pinning wrappers; static callbacks recover their state from a `GCHandle` passed through native code |

- Also relevant: Z010-F04 (homed in allocation-gc, ALLOC-09) for interior pointers on Boehm per platform; A02-F15 and A01-F24 (homed in allocation-gc, ALLOC-01) for the non-moving heap; K12-F07 (UNSAFE-17) for CoreCLR forward compatibility; D04-F12 (UNSAFE-16) for `GC.KeepAlive`.
- Conflicts: none.
- Knowledge target: knowledge/memory-layout/cost-model.md:18 (fixes.md: memory-layout/cost-model.md L18); knowledge/compiler-runtime/unsafe.md (missing: no lifetime rule); new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: Mono's own bdwgc interior-pointer build flag (D04-F02 rests on the probe); how Unity's Mono build scans native stacks (C06-F20).
- Verify result (2026-12-17, class A): the interior-pointer flag is settled from build flags and a run: stack and register words keep an object alive through an interior address on every platform; heap words accept interior offsets only with `ALL_INTERIOR_POINTERS` (IL2CPP everywhere, Mono outside Windows), and on Windows Mono (player and Editor) 0 of 64 interior-pointer holders in pointer-free objects survived; the Mono-outside-Windows part was read from build flags, not run. Native stacks are scanned as stack words, interior pointers included (Z010-F04, L08-F01, E4 for Windows, E1 for the build flags).

### UNSAFE-05: Pin with a `GCHandle` only objects that contain no references
- Class: hard
- Rule: `GCHandle.Alloc(obj, GCHandleType.Pinned)` throws `ArgumentException` on IL2CPP for any object whose type contains references: `object[]`, `string[]`, arrays of structs with reference fields, class instances with reference fields. Unity's Mono accepts all of these except a class instance with reference fields, so the code works in the Editor and throws in IL2CPP players. Pin only arrays of unmanaged elements, strings and boxed unmanaged structs; check with `UnsafeUtility.IsUnmanaged<T>()` or `RuntimeHelpers.IsReferenceOrContainsReferences<T>()`. To hand references to native code use one normal (not pinned) handle per object.
- Do not apply when: never; the check is cheap.
- Backends: Mono, IL2CPP; all ISAs.
- Mechanism: libil2cpp checks `IsObjectPinnable` (no `has_references`, which array classes inherit from their element type) at `Alloc`, as .NET Core does; Mono's managed `AddrOfPinnedObject` raises the exception only for non-blittable class instances.
- Evidence: Mono E4, IL2CPP E1 D04-F04 (Mono probe over seven array and boxed types; libil2cpp `GCHandle.cpp` and `Array.cpp`, Unity Mono `GCHandle.cs`; the IL2CPP throw was not run).
- Conflicts: none.
- Knowledge target: new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: the IL2CPP throw in a player.
- Verify result (2026-12-17, class C, deferred): no rule change: libil2cpp `IsObjectPinnable` and `GCHandle.cpp` give the throw at E1 and the rule already says it was not run; a player run could only confirm it (D04-F04, E1).

### UNSAFE-06: Never let a pointer, `ref` or span to stack memory outlive its frame; `MemoryMarshal.CreateSpan` gets no lifetime check in Unity
- Class: hard
- Rule: A pointer to a local or `stackalloc` buffer, or a span built over one, must not leave its method: not into a job (also not one under `[NativeDisableUnsafePtrRestriction]` that is not completed before return), a thread, an async continuation (async locals move to a heap copy at the first suspending `await`), a field or a return value. Unity's compiler warns about none of this: C# 9 accepts `&local` inside an async method and `return &local` silently (CS9123 belongs to warning wave 8; Unity compiles at warning level 4). `MemoryMarshal.CreateSpan`/`CreateReadOnlySpan` are analysed with the C# 7.2 rules because Unity's `netstandard.dll` has no `RefSafetyRules(11)`, so a span over a local, a by-value parameter or a field of a struct held by value compiles even when returned, at C# 9 and at C# 11. Create such spans only over array elements, class fields, structs that stay in an array or class field while the span is used, native or pinned memory, or locals used only inside the creating method; the same caution applies to spans over `Unsafe.As` results. `Complete()` every job that holds a stack pointer before the frame returns, give job inputs `Allocator.TempJob` or `Persistent` (never main-thread `Temp`, ALLOC-21), and keep `unsafe` blocks out of async methods.
- Do not apply when: never.
- Backends: Mono, IL2CPP, Burst (compile stage; no runtime check exists); C# 9.
- Mechanism: stack memory is reused by the next call after the method returns; reads then see later frames' data and writes corrupt live frames.
- Evidence: general managed E4, E1 D04-F17 (Unity's Roslyn at `-langversion:9.0`, default warning level and `-warn:9999`; Temp allocator rules); general managed E4, E1 A17-F05 (probe compiled without error at 9.0 and 11.0; RefSafetyRules and span-safety specifications).
- Also relevant: LAYOUT-21 (no escape from `stackalloc`); LAYOUT-05 (CreateSpan for inline storage); A14-F22 (homed in unity-compat, COMPAT-04) and A14-F28 (homed in memory-layout, LAYOUT-05) rely on CreateSpan; K07-F01 (homed in allocation-gc, ALLOC-21).
- Conflicts: none.
- Knowledge target: knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md:6 (fixes.md: csharp-rules/write-zero-alloc-strings-closures-buffers.md L6, "current frame" means the current method); knowledge/span-simd-concurrency/span-family.md (missing: CreateSpan lifetime); new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: whether `-warn:8` in a `csc.rsp` makes CS9123 appear in a Unity project (D04-F17 did not test it).
- Verify result (2026-12-17, class C): probe to build: "Editor-only" Unity project with `-warn:8` (and `-warn:9999`) in a `csc.rsp` and an async method taking `&local` and returning `&local`; read the compiler output for CS9123; changes: the Rule's sentence that CS9123 belongs to warning wave 8 and Unity warns about none of this (the warning-level part). A03-F02 and A03-F03 only show where `csc.rsp` lines land in the response file (D04-F17 did not test it; E4).

### UNSAFE-07: Never move references with raw memory operations, and never reinterpret between reference and value fields
- Class: hard
- Rule: Copy, clear or reinterpret through raw memory (stores through `void**`/`IntPtr*`/`nint*`, `Unsafe.CopyBlock*`/`InitBlock*`, `Buffer.MemoryCopy`, `UnsafeUtility.MemCpy`/`MemMove`/`MemCpyReplicate`, `Unsafe.Write`/`WriteUnaligned` of a struct with references through a raw pointer, SIMD stores) only types for which `UnsafeUtility.IsUnmanaged<T>()` is true. With Incremental GC on (the default), a reference written that way into an object already marked is never reported to the collector, so its target can be freed while still reachable; with it off, torn references remain possible. If a raw copy of references cannot be avoided, re-assign every reference slot normally afterwards, or keep the data as indices or handles. `Unsafe.As` between a struct with a reference field and one with an integer at the same offset hides the reference from the GC (the target is collected) or invents one from garbage (crash at first managed use); `Unsafe.As<TFrom, TTo>(object)` checks nothing on any backend. Reinterpret only unmanaged values: `Unsafe.As<TFrom, TTo>(ref local)` on same-size unmanaged types, the `BitConverter` bit methods, or explicit-layout unions of unmanaged fields (never overlap a reference with a value field, LAYOUT-03).
- Do not apply when: never.
- Backends: Mono, IL2CPP (Burst sees only unmanaged types); all ISAs.
- Mechanism: ordinary stores, `Array.Copy` on reference arrays and compiler-emitted struct copies go through the write barrier (Mono `mono_gc_wbarrier_*` then `GC_dirty`; IL2CPP `WriteBarrier::GenericStore`); bdwgc runs with `MANUAL_VDB`, so no page protection catches a missed store; `cpblk` is a plain `memcpy` on IL2CPP and a managed helper on Mono, neither with a barrier; precise heap bitmaps follow the declared field types, while the conservative marker tolerates any bit pattern.
- Evidence: Mono and IL2CPP E1 D04-F05 (Unity Mono `boehm-gc.c`; libil2cpp `WriteBarrier.cpp`, `BoehmGC.cpp`; bdwgc `gcconfig.h`; not reproduced, since a missed barrier needs a racing incremental slice); Mono and IL2CPP E1 D04-F06 (libil2cpp bitmap code; API surface).
- Also relevant: A07-F11 and A08-F15 (homed in allocation-gc, ALLOC-10) for barrier cost; A19-F05 and A19-F06 (UNSAFE-19) for what `cpblk` becomes; A19-F09 (homed in memory-layout, LAYOUT-03).
- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/gc-modes-heap-behavior.md:9 (extends: barriers cost time, and raw copies that skip them lose references); knowledge/memory-layout/struct-layout.md:20 (agrees for unmanaged types; fixes.md: memory-layout/struct-layout.md L20); new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: a reproduction of a lost reference under Incremental GC.
- Verify result (2026-12-17, class C, deferred): no rule change: the rule is an unconditional prohibition ("never"), and a missed write barrier needs a racing incremental slice that a probe cannot force on demand; the mechanism is read from libil2cpp and Mono source (D04-F05, E1).

### UNSAFE-08: Keep every managed `ref` inside its object; do arithmetic that may leave it on pinned or unmanaged pointers
- Class: hard
- Rule: Do not create a `ref` outside its object, even without reading it: `Unsafe.Add(ref a[0], -1)`, a `ref` built from a null base plus an offset, a backward loop whose last step lands one element before the start. A one-past-the-end `ref` used as a loop sentinel may be compared (`Unsafe.IsAddressLessThan` and `IsAddressGreaterThan` exist in Unity's `Unsafe` 6.0; the `OrEqualTo` forms do not) but never read, and the array itself stays in a local. Prefer element-offset access (`Unsafe.Add(ref start, i)`) to refs advanced by hand. Do pointer arithmetic that can leave the object only on memory that is pinned or unmanaged.
- Do not apply when: Burst code over unmanaged memory has no GC hazard, but a read outside the allocation is still undefined there (index from the start pointer).
- Backends: Mono, IL2CPP, Burst; all ISAs.
- Mechanism: an out-of-object `ref` is not an interior pointer, so it keeps nothing alive under Boehm; compilers may assume refs are valid; a moving GC (CoreCLR, a future Unity runtime) updates only refs it recognizes, which caused dotnet/runtime's `LastIndexOf` GC hole.
- Evidence: Mono E4, E1 D04-F07 (Mono probe: a byref past the end did not keep the array alive); CoreCLR E1 C07-F15 (dotnet/runtime #73768, #75792, #75857; Unity side: non-moving GC, `Unsafe` 6.0 surface through A11-F01 (homed in unity-compat, COMPAT-07)).
- Also relevant: D04-F02 (UNSAFE-04); C07-F13 (homed in simd) for base-plus-offset loads.
- Conflicts: none.
- Knowledge target: knowledge/compiler-runtime/unsafe.md:17 (extends the toolbox line with the `Unsafe.Add` and address-compare rules); new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: none.

### UNSAFE-09: Check pointers for null yourself: IL2CPP and Burst crash on a bad dereference, only Mono throws
- Class: hard
- Rule: No Unity backend null-checks pointer or `ref` dereferences. Unity's Mono converts the access violation into a catchable `NullReferenceException`, for null and for other unmapped addresses alike; IL2CPP emits a plain C++ dereference and libil2cpp has no access-violation handler, so the player crashes (Burst by source the same). Test pointers explicitly (`p == null`, `Unsafe.IsNullRef(ref r)`), never use a dereference as a null probe (`_ = *p` is a dead load the C++ optimizer deletes), and never catch `NullReferenceException` around unsafe code. Validate arrays before `fixed`: on IL2CPP clang deleted Roslyn's null-or-empty test in a probe that dereferenced the pointer unconditionally, so a null array read address 32 and an empty one read past its end instead of giving a null pointer.
- Do not apply when: never.
- Backends: Mono, IL2CPP, Burst; x64 probed, other ISAs by source; IL2CPP NDK clang ARM64 for the `fixed` test.
- Mechanism: Mono's signal handler maps faults in managed frames to exceptions; IL2CPP emits `NullCheck` only for object references (A08-F02 (homed in loops, LOOPS-03); see COMP-12); a null dereference is undefined behaviour in C++, so clang removes the branch that leads to it.
- Evidence: Mono and IL2CPP E4, E1 D04-F08 (Mono probe: `*(int*)null` and `*(int*)4096` both throw; IL2CPP C++; no fault handling in libil2cpp); IL2CPP NDK clang ARM64 E4, E3 K08-F15 (6000.6.11f1 C++ and assembly of `fixed`, fixed-buffer access through a pointer and two `stackalloc` forms; 2017 and 2018 posts).
- Also relevant: A16-F22 (UNSAFE-10) for what Roslyn emits for `fixed`; H01-F05 (homed in compiler, COMP-15) for the Android stack protector.
- Conflicts: K08-F15 (no stack protector at NDK `-O2`) against H01-F05 and Z011-F04: settled for Android by COMP-15 (Unity's own compile flags add `-fstack-protector`).
- Knowledge target: knowledge/compiler-runtime/il2cpp-check-stripping.md (missing: pointer and `ref` dereferences are never checked, with or without `Il2CppSetOption`); new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: what an IL2CPP player does on a null array in `fixed` (K08-F15 not run); Burst behaviour on a null pointer (D04-F08 by source).
- Verify result (2026-12-17, class C): Burst part kept, probe to build: "Burst job" dereferencing a null pointer and an unmapped address (in the Editor with safety checks on and off, and in a Burst-compiled Release player build if one is affordable), recording crash against exception; changes: the Rule's "(Burst by source the same)" and "Burst crash" wording and the title. IL2CPP part: class C, deferred: no rule change: the rule already says to validate arrays before `fixed` whatever a Windows x64 player shows (K08-F15 compiled the ARM64 C++, not run, E4; D04-F08, E4).

### UNSAFE-10: Pin arrays and spans once, outside the loop, with the `fixed` form that matches whether the buffer can be empty
- Class: default
- Rule: `fixed (T* p = arr)` tests for null and for length 0 and gives a null pointer for both (no exception); `fixed (T* p = &arr[0])` is one bounds-checked element address that throws on null or empty; `fixed (T* p = span)` calls `GetPinnableReference` (null for an empty span); `fixed (T* p = &MemoryMarshal.GetReference(span))` skips the length test and is valid only when the span cannot be empty or the pointer is not read when it is; `fixed (char* p = str)` adds `RuntimeHelpers.OffsetToStringData`. Each test is one compare and branch per pin, so pin once outside the hot loop instead of picking a form for speed; where an empty buffer must reach native code as a null pointer, use the plain form. For long-lived native access use `NativeArray<T>` or `UnsafeUtility` memory instead of long `fixed` scopes, which also keeps the code Burst-compatible.
- Do not apply when: the memory is already unmanaged (stack, `NativeArray`): no pin.
- Backends: Mono, IL2CPP (Roslyn lowering at C# 9); the per-pin cost was measured only on CoreCLR.
- Mechanism: a `fixed` statement is a `pinned` local live until the block ends; Unity's GC does not move objects, so the remaining cost is the branches and the address computation; Unity's `GetPinnableReference` is the older ref-ternary form.
- Evidence: general managed E1, E4 A16-F22 (C# specification §24.4 and §24.7; probe IL; the pinning-cost inference is E0); CoreCLR E2, Unity source E1 E02-F03 (0.65 against 0.52 ns per pin on CoreCLR; mono/corefx `Span.Fast.cs`).
- Also relevant: K08-F15 (UNSAFE-09); D08-F12 (UNSAFE-04) for empty spans in native wrappers; D17-F06 (UNSAFE-30).
- Conflicts: A16-F22 (the plain form tolerates empty arrays) against K08-F15 (clang removed the test on IL2CPP): settled by reading K08-F15's probe, whose code dereferences the pointer unconditionally after `fixed`; code that tests the pointer keeps the branch (a probe would confirm, see Verify).
- Knowledge target: knowledge/compiler-runtime/unsafe.md:11 (agrees: `fixed` pointer scan; missing: empty-array behaviour, pin once outside loops).
- Verify: Mono and IL2CPP timings of the pin forms (E02-F03 is CoreCLR); an IL2CPP clang probe that tests the pointer before use.
- Verify result (2026-12-17, class C): probe to build: "managed player" (Mono and IL2CPP Windows x64 Release) timing the five `fixed` forms (array, `&arr[0]`, span, `MemoryMarshal.GetReference`, string) once per call and in a loop, plus an IL2CPP probe that tests the pointer before use and inspects the C++ for the kept null test; changes: the Rule's "one compare and branch per pin" cost claim, the Backends line ("measured only on CoreCLR") and the Conflicts note on K08-F15 (E02-F03 is CoreCLR, E2; A16-F22, K08-F15, E4).

### UNSAFE-11: Never write through a pointer into a string, a literal or `static readonly` data
- Class: hard
- Rule: Strings are immutable and literals interned: writing through `fixed (char* p = s)` changes every use of that literal. Build text with `string.Create` (present in netstandard 2.1) or a `char` buffer. Strings carry a hidden terminating `'\0'` on both backends; arrays, spans and span slices of a string do not, so pass a length or copy into a terminated buffer for native code. Writing a `static readonly` field through `Unsafe.AsRef` or a pointer gives three results: Mono methods compiled after class initialization keep the folded old value, Burst evaluated the data at compile time and never sees the write, IL2CPP reads the storage and sees it. Data that changes after initialization is plain `static`, `SharedStatic<T>` for Burst, or a `NativeArray`; never treat RVA static data or literals as writable.
- Do not apply when: never.
- Backends: Mono, IL2CPP, Burst; all ISAs.
- Mechanism: IL2CPP allocates one extra char and writes 0 (`String::NewSize`); Mono embeds `static readonly` primitives, enums, pointers and references as constants (A07-F14 (homed in compiler, COMP-33)); Burst folds static readonly data (B03-F06 (homed in burst-jobs)); IL2CPP reads static storage each time (A06-F12 (homed in compiler, COMP-32)).
- Evidence: Mono, IL2CPP, Burst E1 D04-F09 (Mono source through A07-F14 (homed in compiler, COMP-33), Burst docs and probe through B03-F06 (homed in burst-jobs), IL2CPP static access through A06-F12 (homed in compiler, COMP-32); the combined divergence was not run); Mono and IL2CPP E4, E1 D04-F10 (Mono probe reads 0 after the last char; IL2CPP C++ for `fixed` on a string; libil2cpp `String.cpp`).
- Conflicts: none.
- Knowledge target: new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: the three-backend divergence in one program (D04-F09 is assembled from sources).
- Verify result (2026-12-17, class C): probe to build: "managed player" (Mono and IL2CPP Windows x64 Release) plus a "Burst job": one program that writes a `static readonly int` through `Unsafe.AsRef` before and after the reading method was compiled and logs what each backend reads; changes: the Rule's three-result sentence (now assembled from sources, E1, to E4) and its Backends line. No later finding runs the combination (D04-F09, A07-F14, B03-F06, A06-F12, E1).

### UNSAFE-12: Reinterpret bytes as structs only for unmanaged types with validated `bool`, enum and length fields; never make a `bool` by reinterpretation
- Class: hard
- Rule: `MemoryMarshal.Read<T>`, `Cast<byte, T>`, `Unsafe.ReadUnaligned<T>` and pointer casts check only that `T` has no references (Unity's netstandard `MemoryMarshal` throws for types with references), not value rules. Bytes from the network, save files or mods can hold a `bool` byte other than 0 or 1, an enum outside its defined range (nothing checks enums anywhere), or a length beyond the buffer; writing structs out leaks padding bytes. Read such fields individually or validate after the read (`b != 0` for bools, a range check per enum, lengths against the buffer), and keep a fixed list of types allowed for bulk reinterpretation with one EditMode test each. A denormalized `bool` misbehaves differently per backend: on Mono a byte of 2 takes `if (b)` but fails `b == true`, `b & true` and `Equals(true)`, and `Unsafe.As<bool, int>` reads three bytes past it; IL2CPP normalizes a load through `*(bool*)p` but not bool fields, parameters or array elements, which then hold an invalid C++ `bool` (undefined behaviour). Convert explicitly instead (`byte != 0`, `b ? 1 : 0`).
- Do not apply when: trusted data produced by the same build and never reinterpreted across types.
- Backends: Mono, IL2CPP (Burst not checked for denormalized bools); all ISAs.
- Mechanism: reinterpretation copies bits without validation; compilers and both runtimes assume a `bool` holds 0 or 1 and use bitwise operations and equality on the raw byte.
- Evidence: general managed E1 D04-F13 (D04 text; API surface); Mono and IL2CPP E4 D04-F14 (Mono probe with byte 2; IL2CPP C++, not compiled).
- Also relevant: LAYOUT-02 (declared layouts for crossing data); A08-F16 (homed in compiler, COMP-38) for IL2CPP zeroing struct locals; UNSAFE-18 for read cost.
- Conflicts: none.
- Knowledge target: knowledge/zero-gc/serialization-packets.md:3 (fixes.md: zero-gc/serialization-packets.md L3, which cites D04-F13); knowledge/compiler-runtime/unsafe.md:7 (fixes.md: compiler-runtime/unsafe.md L7 lists the preconditions as unverified; D04-F13 and LAYOUT-02 supply them).
- Verify: Burst with denormalized bools; IL2CPP C++ compiled and run with a byte of 2.
- Verify result (2026-12-17, class C): probe to build: "Burst job" and "managed player" (IL2CPP Windows x64 Release, plus the IL2CPP C++ compiled with a byte of 2 in a `bool` field, parameter and array element); changes: the Rule's last sentences on IL2CPP ("undefined behaviour", C++ not compiled) and the Backends note "Burst not checked for denormalized bools". No later finding runs it (D04-F14, E4).

### UNSAFE-13: Validate every variable `stackalloc` length before allocating, and clear large `stackalloc` buffers yourself on Windows Mono
- Class: hard
- Rule: The size budget and placement are LAYOUT-21's; these are the correctness parts. Before a `stackalloc` with a non-constant length, check `0 <= len && len <= Cap` yourself: a negative or huge length kills the process on both backends (Mono: a fatal `StackOverflowException` for -1 and for 1,000,000,000, pointer and span forms), and IL2CPP's generated overflow check can never fire (it multiplies in `uintptr_t`, which wraps, before comparing with the maximum) and then calls `alloca` and `memset` with the huge size. The pointer form has no bounds checks anywhere; the span form is checked on Mono and IL2CPP and in Burst only with safety checks on. On Windows x64 Unity Mono (Editor, play mode, Mono players) a `stackalloc` of 4,080 bytes or more is zeroed only for its size (rounded up to 16) modulo 4,096, even with `localsinit`, so whole 4 KB pages keep stale stack data: clear such buffers yourself (`span.Clear()`) when the code reads before writing (counters, histograms, bit sets, hash tables built on the stack), or keep zero-dependent buffers under 4,080 bytes. IL2CPP zeroes the full size. Job worker stack sizes are unknown (LAYOUT-22), so keep caps smaller inside jobs.
- Do not apply when: constant sizes below 4,080 bytes (nothing to validate, zeroing complete).
- Backends: Mono (x64 Windows for the zeroing bug; x64 probe for the length failure); IL2CPP (generated C++, not compiled); Burst (span checks only with safety checks on).
- Mechanism: `localloc` semantics and C++ `alloca`; Mono's `mono_emit_stack_alloc` on `TARGET_WIN32` counts the size register down by 4,096 per probed page and then zeroes (`rep stosq`) with the same register, which by then holds only the remainder; the x86 backend zeroes each page inside its loop, and other x64 operating systems run the page loop only when not zeroing.
- Evidence: Mono and IL2CPP E4 D04-F15 (Mono probe run; IL2CPP C++, not compiled); Mono x64 Windows E4, E1 Z007-F01 (probe on both 6000.6.11f1 x64 runtimes after filling 64 KB of stack with 0xAB: sizes 4,095 and 4,096 leave all 4,096 bytes stale, 20,000 leaves 16,384; machine code; `mini-amd64.c` and `mini-x86.c`; the same code in mono/mono and dotnet/runtime main).
- Also relevant: LAYOUT-21 (budget, placement, zeroing default); COMP-41 (`[SkipLocalsInit]`); A19-F10 (homed in compiler, COMP-27) for ARM64 Mono always zeroing; Z799-F01 (homed in memory-layout, LAYOUT-22) for stack sizes; A08-F03 (homed in loops, LOOPS-03) for span checks on IL2CPP; B03-F05 (homed in numerics, NUMERICS-04) for Burst span checks.
- Conflicts: none (Z007-F01 corrects the "`localsinit` means fully zeroed" assumption of A03-F08, A15-F07, A08-F16 and A14-F09, as LAYOUT-21 and COMP-41 already note).
- Knowledge target: knowledge/compiler-runtime/function-pointers.md:9 (fixes.md: compiler-runtime/function-pointers.md L9); knowledge/csharp-rules/csharp-language-rules.md:9 (fixes.md: csharp-rules/csharp-language-rules.md L9, first entry); knowledge/zero-gc/three-tier-buffers.md:7 (missing: length validation; fixes.md: zero-gc/three-tier-buffers.md L7, through LAYOUT-21).
- Verify: macOS, Linux and Windows x86 Mono zeroing (correct by source only); the IL2CPP huge-length path compiled and run; whether a later 6000.6 patch fixes the Mono bug (HANDOFF Open decisions: report to Unity and upstream).
- Verify result (2026-12-17, class D, C deferred and E): D part: hardware-limited (macOS, Linux, Windows x86 Mono zeroing); the rule states the limit: correct by source only. C, deferred: no rule change for the IL2CPP huge-length path: the rule already says to validate the length and the generated overflow check is read from the C++ (D04-F15, E4). E part: whether a later 6000.6 patch fixes the Mono bug needs a newer 6.6 patch install and Mark deciding to report it to Unity and upstream (already in HANDOFF Open decisions) (Z007-F01, E1 for the source, E4 for Windows x64).

### UNSAFE-14: Treat rented, recycled and opt-out memory as garbage until written; never send or save beyond the bytes written
- Class: hard
- Rule: Memory that skips zeroing holds its previous user's data: `stackalloc` under a self-declared `[SkipLocalsInit]` (COMP-41: use it where it helps and state that the Unity Manual calls it unsupported), `NativeArrayOptions.UninitializedMemory`, recycled `Allocator.Temp` memory (ALLOC-21), and `ArrayPool<T>.Rent` (old contents, possibly longer than requested). Write every byte before reading it, slice rented arrays to the requested length, and never send, save or hash a buffer beyond the bytes written. In 6.6 `Unsafe.SkipInit` exists but is not a Mono intrinsic, `GC.AllocateUninitializedArray` does not exist, IL2CPP and Mono x64 drop only the `stackalloc` clear under `[SkipLocalsInit]` and still zero ordinary locals, and Mono ARM64 always zeroes `stackalloc`.
- Do not apply when: never.
- Backends: Mono, IL2CPP, Burst (its own `SkipLocalsInit` attribute); all ISAs.
- Mechanism: skipping the clear trades a memset for stale data, which leaks information and makes results depend on what ran before.
- Evidence: Mono, IL2CPP, Burst E1 D04-F20 (cross-reference of the A11 and A15 findings).
- Also relevant: A15-F07, A03-F08 and Z007-F02 (homed in compiler, COMP-41); A11-F07 (homed in compiler, COMP-46); D08-F10 and Z031-F02 (homed in allocation-gc, ALLOC-42) for `ArrayPool` behaviour.
- Conflicts: D04-F20 says Mono ignores `[SkipLocalsInit]` (citing A11-F08); A03-F08 and Z007-F02 show Mono x64 drops the `stackalloc` clear: settled by COMP-41 (see New errors).
- Knowledge target: knowledge/compiler-runtime/function-pointers.md:13 (agrees: "never read before being fully overwritten"; fixes.md: compiler-runtime/function-pointers.md L10, through COMP-41); knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md:6 (fixes.md: csharp-rules/write-zero-alloc-strings-closures-buffers.md L6, the `ArrayPool` entry, which cites D04-F20); new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: none beyond COMP-41's.
- Verify result (2026-12-17, class A): no open part of its own; the open parts are COMP-41's Verify lines, triaged in the compiler merge (UNSAFE-14 rests on COMP-41, A03-F08, Z007-F02, E4).

### UNSAFE-15: Index `fixed` buffers only with validated indices; expose them through a checked span or use `FixedList`
- Class: hard
- Rule: A `fixed` buffer field (C# 9's only inline array: element types `bool`, `byte`, `char`, `short`, `int`, `long`, their unsigned forms, `float`, `double`; instance fields of structs in unsafe code only) is indexed by unchecked pointer arithmetic, and no Unity backend adds overrun detection (`[UnsafeValueType]` is a CoreCLR JIT feature that libil2cpp, the il2cpp converter and Unity's Mono never read), so an index error silently corrupts neighbouring fields. Indexing the field of a struct held in a class needs no `fixed` statement (element access through the field address since C# 7.3). Validate indices, or wrap the buffer in a struct that exposes a bounds-checked `Span<T>` (`MemoryMarshal.CreateSpan`, with UNSAFE-06's lifetime rule), or use `FixedList*Bytes` from Collections. A `char` buffer is 2 bytes per element whatever `CharSet` says; a `bool` buffer is 1 byte per element, not bits. Buffers in `stackalloc` or `[SkipLocalsInit]` storage may be uninitialized (UNSAFE-14).
- Do not apply when: indices are constants within the declared length.
- Backends: Mono, IL2CPP, Burst (supports structs with `fixed` buffers); C# 9 with unsafe code.
- Mechanism: the compiler emits a nested `<name>e__FixedBuffer` struct of the declared size with one `FixedElementField`; access is the field address plus `index * sizeof(T)`; IL2CPP emits the sized struct literally.
- Evidence: Mono, IL2CPP, Burst E1 D04-F16 (D05 text; text search of libil2cpp, the `Unity.IL2CPP*` assemblies and Unity's Mono tree); general managed E1, E4 A16-F23 (§24.8 lowering; probe IL and type metadata; libil2cpp inline-array branch); general managed E4, E1 A14-F10 (IL of element access without `fixed` and of pattern-based `fixed`; Burst manual).
- Also relevant: LAYOUT-05 (choosing inline storage in C# 9); A17-F06 (homed in memory-layout, LAYOUT-05); B14-F15 (homed in memory-layout, LAYOUT-06) for `FixedList`.
- Conflicts: none.
- Knowledge target: knowledge/compiler-runtime/unsafe.md:18 (extends: fixed buffers are unchecked; fixes.md: compiler-runtime/unsafe.md L— lists `FixedList`/`FixedString` as alternatives, unverified there and backed by D04-F16); new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: none.

### UNSAFE-16: Keep the owner of a native handle alive until the native call or job that uses it ends
- Class: hard
- Rule: An object whose finalizer frees a native resource can be finalized while a native call or a job still uses its raw handle or pointer: nothing guarantees that its reference stays in a register or stack slot after its last use, even under conservative scanning. Put `GC.KeepAlive(owner)` after the last native use (IL2CPP keeps it as a real non-inlined call, so the reference stays live up to it), or let a `SafeHandle` own the resource (present in netstandard 2.1 on both backends); complete jobs that read memory owned by a finalizable object before the owner can become unreachable. Delegates passed to native code follow the same rule (UNSAFE-34).
- Do not apply when: the resource has no finalizer and is freed only by `Dispose` (then ALLOC-19's ownership rule).
- Backends: Mono, IL2CPP; all ISAs.
- Mechanism: both backends run finalizers from Boehm's finalization queue on a finalizer thread (`GC_set_finalize_on_demand(1)`), as soon as a collection finds the owner unreachable.
- Evidence: Mono and IL2CPP E4, E1 D04-F12 (IL2CPP C++ for a native call followed by `GC.KeepAlive`; Mono `boehm-gc.c`, libil2cpp `BoehmGC.cpp`).
- Also relevant: ALLOC-15 (finalizer costs; one small handle object per native resource); D17-F08 (UNSAFE-32) for `SafeHandle` and `HandleRef`; D04-F02 (UNSAFE-04).
- Conflicts: none.
- Knowledge target: new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: none.

### UNSAFE-17: Never hard-code runtime object layouts; take offsets at run time and test any layout trick on both backends
- Class: hard
- Rule: The object header (16 bytes), array data offset (32 bytes) and field order hold for 64-bit Mono and IL2CPP in 6.6 but differ by bitness and runtime, and CoreCLR, Unity's stated direction, puts reference fields first and moves objects. Do not mirror managed object layouts in native code or in C#: take offsets with `UnsafeUtility.GetFieldOffset`, `fixed`, `MemoryMarshal.GetReference` or `RuntimeHelpers.OffsetToStringData`; where a hot path needs an offset, compute it once at startup (Unity's own serializer does so for CoreCLR). A library that measures an offset from a real object at run time (CommunityToolkit.HighPerformance's netstandard `DangerousGetReference` helpers) gave the right reference on Mono and IL2CPP x64 for `T[]`, `T[,]`, `T[,,]` and `string[]`, though it skips bounds checks entirely; libraries that write through a hand-declared "same layout" class break (COMPAT-27). `UnsafeAccessor` does not exist, Reflection.Emit does not run on IL2CPP, and the `no.` prefix aborts il2cpp conversion (COMP-43); build-time IL rewriting goes through an ILPostProcessor. Keep each remaining layout assumption behind a startup check in development builds. For CoreCLR forward compatibility also: hold managed addresses only inside `fixed` or a pinning handle (UNSAFE-04), never persist `string.GetHashCode` values (deterministic on 6.6, not on CoreCLR; ALGO-11), and catch managed exceptions inside managed code that native or Burst code calls.
- Do not apply when: a public API or `[InternalsVisibleTo]` gives the access.
- Backends: Mono, IL2CPP (64-bit layouts checked); forward compatibility with CoreCLR.
- Mechanism: layouts are runtime implementation details; AOT forbids run-time code generation; a compacting, auto-layout runtime invalidates both stored addresses and offsets.
- Evidence: Mono and IL2CPP E1 D04-F22 (libil2cpp `il2cpp-object-internals.h`; API surface; A19-F13 (homed in compiler, COMP-43)); Mono and IL2CPP x64 E4, E1 J09-F04 (probe `Unsafe.AreSame` check on both backends; CommunityToolkit source); Unity engine practice E1 K12-F07 (Unity staff posts on the CoreCLR port; 6.6 side from cited findings, nothing probed).
- Also relevant: D04-F11 (homed in memory-layout, LAYOUT-17) for header and array offsets; Z555-F04 and J09-F12 (homed in unity-compat, COMPAT-27); C10-F11 (homed in algorithms-collections, ALGO-11); A06-F16 (homed in unity-compat, COMPAT-13) for stripping; B03-F02 (homed in burst-jobs) for exceptions in Burst.
- Conflicts: none (K12-F07's remark that GC handle access takes a global lock rests on C11-F09, which Z007-F05 corrects; see New errors).
- Knowledge target: knowledge/compiler-runtime/runtime-compatibility.md (missing: CoreCLR forward-compatibility rules for unsafe code); new file knowledge/compiler-runtime/unsafe-correctness.md.
- Verify: J09-F04's helpers on ARM64 and 32-bit targets (x64 only).
- Verify result (2026-12-17, class D): hardware-limited (ARM64 and 32-bit targets); the rule states the limit ("64-bit layouts checked", x64 only): J09-F04's probe ran on x64 Mono and IL2CPP only (J09-F04, E4).

### UNSAFE-18: Read binary data with typed loads after one bounds check per record; misaligned typed loads are undefined in IL2CPP's C++
- Class: backend-specific (Mono read cost); hard (misaligned typed loads on IL2CPP 32-bit ARM)
- Rule: In parsers that run on Mono (network packets, save files, asset blobs), bounds-check once per record (`(uint)offset > (uint)(buf.Length - recordSize)` throws), then read fields with `Unsafe.As<byte, T>(ref buf[offset + k])` or from a `fixed` pointer; `Unsafe.As` checks only the first byte's index, so the record check is mandatory. Keep `BinaryPrimitives`, `MemoryMarshal.Read<T>`, `BitConverter.ToInt32` and `Unsafe.ReadUnaligned` out of Mono hot loops; for big-endian formats read typed and apply `BinaryPrimitives.ReverseEndianness` (0.7-1.0 ns); a shift-and-or of bytes (2.9-4.4 ns) is the portable middle ground without unsafe code; read floats through `Unsafe.As<byte, float>`. Measured on the x64 Mono player runtime (i7-5930K; ns per 4-byte read in a loop of 1,024 reads, loop overhead included): `ReadInt32LittleEndian` 16-18, `ReadInt32BigEndian` 17-20, `MemoryMarshal.Read<int>` 15-16, `BitConverter.ToInt32` 7.2-8.5, `ReadUnaligned<int>` 6.2-6.5, `Unsafe.As<byte, int>` 1.1-1.6, `fixed` pointer 0.9-1.7; float through `Int32BitsToSingle(ReadInt32LittleEndian(...))` 24-27 against `Unsafe.As<byte, float>` 2.6-3.1. IL2CPP drops the `unaligned.` prefix and turns `ReadUnaligned` into a plain typed dereference, so every misaligned typed access there is undefined behaviour in C++ and depends on the platform compiler: harmless on x64 and ARM64 (single instructions), a possible fault for 8-byte, `double` or vector loads on 32-bit ARM (ARMv7 Android). Keep such fields aligned, or compose them with shifts on those targets. Writes: STR-28.
- Do not apply when: cold code (`BinaryPrimitives` is fine there and probably cheap on IL2CPP, not timed); data known to be aligned (a normal typed read is fine on both backends).
- Backends: Mono x64 (timed, player runtime) and ARM64 (same lowering, untimed); IL2CPP (no byte-copy lowering; untimed); 32-bit ARM fault risk untested.
- Mechanism: Unity's Mono (no LLVM) decomposes every unaligned load or store into a constant-size copy with alignment 1 through a stack temporary (byte moves up to 10 bytes, the managed memcpy helper above), and copies the 16-byte span struct at each inlined layer of `BinaryPrimitives`; ECMA-335 requires `unaligned.` for possibly misaligned access; a misaligned typed dereference is undefined in C++.
- Evidence: Mono and IL2CPP E1, E4 A19-F07 (ECMA-335 I.12.6.2 and III.2.5; Mono `intrinsics.c` and `memory-access.c`; IL2CPP C++ for unaligned probes and `Unsafe.ReadUnaligned`); Mono x64 E4, E5 F02-F11 (6000.6.11f1 `unityjit-win32` mscorlib IL; x64 JIT dump, 179 against 75 bytes of code; timings, two runs, results cross-checked on 4,000 offsets).
- Also relevant: STR-28 (writes; J05-F12 homed there); LAYOUT-02 (declared layouts); F02-F02 (homed in strings-serialization, STR-10) for the same `ReadUnaligned` cost in string equality; LAYOUT-03 for misaligned explicit fields.
- Conflicts: none.
- Knowledge target: knowledge/zero-gc/serialization-packets.md:3 (contradicts its `BinaryPrimitives` recommendation for Mono hot paths; fixes.md: zero-gc/serialization-packets.md L3, which cites F02-F11).
- Verify: IL2CPP timings of the read forms; misaligned 8-byte and `double` reads in an ARMv7 IL2CPP player (hardware-limited); 32-bit x86 Mono.
- Verify result (2026-12-17, class C and D): C part kept, probe to build: "managed player" (IL2CPP Windows x64 Release) timing the same read forms as F02-F11 (`ReadInt32LittleEndian`, `MemoryMarshal.Read`, `BitConverter.ToInt32`, `ReadUnaligned`, `Unsafe.As`, `fixed` pointer) in a 1,024-read loop; changes: the Rule's "probably cheap on IL2CPP, not timed" and the Backends line. D part: misaligned 8-byte and `double` reads in an ARMv7 IL2CPP player are hardware-limited; the rule states the fault risk as untested. 32-bit x86 Mono: class C, deferred: no rule change, the rule cites no x86 figures (A19-F07, F02-F11, E1, E4, E5).

### UNSAFE-19: Never block-copy overlapping ranges with `cpblk`-based APIs; on Mono copy small fixed blocks as struct assignments and clear with `Span<T>.Clear`
- Class: hard (overlapping copies); backend-specific (Mono costs)
- Rule: `Unsafe.CopyBlock`/`CopyBlockUnaligned` (IL `cpblk`) become C `memcpy` on IL2CPP and a managed copy on Mono; overlapping source and destination are undefined on both, so use them only for disjoint ranges (`Buffer.MemoryCopy` and `Span<T>.CopyTo` detect overlap). On Mono (Editor, Mono players) copy or clear small fixed-size blocks by assigning a struct of that size through typed pointers or refs (`*(B64*)dst = *(B64*)src`, `= default`): 0.76-0.78 ns for 16 bytes and 2.40-2.46 ns for 64, against `Unsafe.CopyBlock` 8.7-9.2 and 14.8-18.2 ns, `Buffer.MemoryCopy` 12.5-19.5 and 18.3-29.5 ns, `Span<byte>.CopyTo` 27.7-29.8 and 35.2-40.5 ns (x64 Mono player runtime, i7-5930K). For variable sizes up to a few hundred bytes `Unsafe.CopyBlock` is the cheapest library call; from about 4 KB the three converge on native `memcpy`. Clear 512 bytes or more with `Span<T>.Clear` (native `memset` from 512 bytes; 4 KB in 63-96 ns), never `Unsafe.InitBlock`, which stays a managed 4-byte store loop at every size (4 KB in 295-297 ns). On IL2CPP the block APIs are force-inlined wrappers around `memcpy`/`memset` with constant sizes kept, so the C++ compiler can expand them; struct assignment and `sizeof` are plain C++. Copying a whole array of unmanaged structs into a byte buffer as one block is 1.6x (IL2CPP) to 3.5x (Mono) faster than a per-element store loop, with `CopyBlockUnaligned`, `MemoryMarshal.AsBytes(span).CopyTo` and `Buffer.MemoryCopy` equal within noise. Run copies of managed arrays: LAYOUT-23; clears and fills: LAYOUT-24.
- Do not apply when: types with references (raw copies skip the write barrier, UNSAFE-07); Burst code (`UnsafeUtility.MemCpy`/`MemMove` are intrinsics there).
- Backends: Mono x64 (timed; the managed helpers are the same C# on every Mono platform); IL2CPP x64 (timed for the struct-array copy only, codegen for the rest); ARM64 not timed.
- Mechanism: Mono expands `cpblk`/`initblk` only for a JIT-time constant size of at most 10 alignment units (80 aligned bytes); after inlining `Unsafe.CopyBlock` the size argument is a temporary, so the managed `String.memcpy` then `Buffer.Memcpy` path runs (4-, 2- or 1-byte loops up to 32 bytes, then a null-check read, `Interlocked.Read` and the `InternalMemcpy` icall), and `initblk` calls the managed `String.memset` (unrolled 4-byte stores, no SIMD); a struct assignment has a constant size and is unrolled into moves.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| IL2CPP | E1, E4 | A19-F05 | `cpblk`, `initblk` and the `Unsafe` block methods become `il2cpp_codegen_memcpy`/`memset` with constant sizes kept; overlap undefined per ECMA-335 |
| Mono | E1 | A19-F06 | constant-size limit, inliner temporaries, managed `Buffer.Memcpy` and `String.memset` paths (Unity Mono source) |
| Mono x64 player runtime | E5, E1 | Z016-F06 | copy and clear timings from 16 bytes to 4 KB; `Span.Clear` switches to `RhZeroMemory` at 512 bytes |
| Mono and IL2CPP x64 (the setup of J05-F12 (homed in strings-serialization, STR-28)) | E5 | J05-F14 | 1,000 12-byte structs into a misaligned `byte[]`: block copies 589-684 ns, a store loop 2,136 ns (Mono) and 1,037 ns (IL2CPP) |

- Also relevant: LAYOUT-23 and LAYOUT-24; E02-F06 and E03-F03 (homed in memory-layout, LAYOUT-23); A07-F13 (homed in compiler, COMP-38) for Mono struct copies; D04-F05 (UNSAFE-07).
- Conflicts: none.
- Knowledge target: new file knowledge/memory-layout/copy-clear-fill.md (proposed by LAYOUT-23; fixes.md: Gaps "Block copy and clear costs", closest file memory-layout/advanced-allocation.md).
- Verify: IL2CPP timings of the small-block forms; ARM64 Mono; what the platform C++ compilers make of constant-size `memcpy` (A19-F05 did not inspect it).
- Verify result (2026-12-17, class C): probe to build: "managed player" (IL2CPP Windows x64 Release) timing 16- and 64-byte struct assignment, `Unsafe.CopyBlock`, `Buffer.MemoryCopy`, `Span<byte>.CopyTo` and clears, plus the machine code of the constant-size `memcpy` under MSVC or clang as Unity builds it; changes: the Rule's IL2CPP sentence ("the C++ compiler can expand them", now codegen only) and the Backends line (IL2CPP timed for the struct-array copy only). ARM64 Mono part is class D: hardware-limited (ARM64); the rule states the limit (A19-F05, Z016-F06, J05-F14, E1, E4, E5).

### UNSAFE-20: Write pointer-sized arithmetic with `nint`/`nuint`, not `IntPtr`; prefer `int` indices on 32-bit targets
- Class: default
- Rule: In C# 9 only the `nint`/`nuint` keywords get native operators: `IntPtr + int`, `(void*)intPtr` and `IntPtr.Size` compile to calls (`op_Addition`, `op_Explicit`, `get_Size`), which IL2CPP emits as calls into the converted mscorlib (inlined only if the C++ compiler sees across translation units) and Mono leaves to its normal inliner (no `IntPtr` intrinsics), while `nint` gets `add`, a no-op conversion and the `sizeof` opcode. Raising the language version does not unify them, because Unity's references lack the numeric-`IntPtr` runtime feature. An `nint` index or pointer offset is widened to 64 bits in the IL Unity's compiler emits (array indexing: `conv.i8` then an overflow-checked `conv.ovf.i`; pointer offsets: a 64-bit multiply): free after optimization on 64-bit targets, but 64-bit multiplies and checks on ARMv7 Android and wasm32 Web, so use `int` indices there unless the range needs more than 31 bits. C# 9 has no `>>>`: write `(int)((uint)x >> n)`.
- Do not apply when: interop declarations that need `IntPtr` as a handle type (UNSAFE-27).
- Backends: Mono, IL2CPP; all architectures (the 32-bit cost is not measured); C# 9.
- Mechanism: operators on `System.IntPtr` are ordinary user-defined operators in netstandard 2.1; Roslyn 4.10 lowers native-integer element access and pointer arithmetic with 64-bit widening, unlike the specification's no-conversion rule.
- Evidence: general managed E4 A14-F24 (IL of `nint` and `IntPtr` additions at C# 11 against Unity's references); Mono and IL2CPP E4, E1 A15-F08 (IL and il2cpp.exe 6000.6.11f1 output; native-integers specification); Mono and IL2CPP E4, E1 A15-F09 (IL and IL2CPP output; Unity Mono `intrinsics.c`).
- Also relevant: A03-F10 (homed in csharp-general).
- Conflicts: none.
- Knowledge target: knowledge/compiler-runtime/unsafe.md (missing: `nint` against `IntPtr` arithmetic).
- Verify: timings on a 32-bit target (ARMv7 or wasm32; hardware-limited); whether MSVC and clang inline the converted `IntPtr` operators.
- Verify result (2026-12-17, class D and C deferred): D part: hardware-limited (ARMv7 and wasm32 timings); the rule states the limit ("the 32-bit cost is not measured"). C, deferred: no rule change for MSVC and clang inlining of the converted `IntPtr` operators: the rule already says "inlined only if the C++ compiler sees across translation units" (A14-F24, A15-F08, A15-F09, E4).

### UNSAFE-21: Size unmanaged buffers with `sizeof(T)` or `UnsafeUtility.SizeOf<T>()`, never `Marshal.SizeOf`
- Class: hard
- Rule: `Marshal.SizeOf` returns the marshalled native size, computed at run time; `sizeof(T)`, `Unsafe.SizeOf<T>()` and `UnsafeUtility.SizeOf<T>()` return the managed size, a compile-time constant on IL2CPP (the C++ `sizeof`). The two differ for any type with a `bool` field (a 4-byte BOOL when marshalled, 1 byte managed, UNSAFE-28) or a `char` field (depends on `CharSet`), so sizes for raw copies, `UnsafeUtility.Malloc` and reinterpretation computed with `Marshal.SizeOf` are wrong. Use `Marshal.SizeOf` only for buffers the marshaller itself fills, and assert the expected managed size in a test.
- Do not apply when: marshalled interop buffers (`Marshal.StructureToPtr`).
- Backends: Mono, IL2CPP, Burst (supports `sizeof`).
- Mechanism: on IL2CPP `Marshal.SizeOf<T>()` is a class-library call with a class-init check for `Marshal` and a metadata prologue, while `sizeof` folds.
- Evidence: Mono, IL2CPP, Burst E4, E1 C02-F15 (IL2CPP C++ for `Marshal.SizeOf` and `sizeof`; instruction text; Manual through A01-F29 (homed in interop-unsafe, UNSAFE-27)).
- Also relevant: E03-F22 (homed in numerics, NUMERICS-07) for the run-time cost of `Marshal.SizeOf`; D17-F02 (UNSAFE-28) for the 4-byte `bool` on both backends.
- Conflicts: none.
- Knowledge target: knowledge/memory-layout/struct-layout.md:12 (agrees on `Unsafe.SizeOf`/`sizeof`; missing: `Marshal.SizeOf` differs); knowledge/memory-layout/advanced-allocation.md:10 (agrees: assert the size in a test).
- Verify: none.

### UNSAFE-22: Constrain generic pointer code with `where T : unmanaged`
- Class: default
- Rule: With `where T : unmanaged` (C# 7.3), `sizeof(T)` is the IL `sizeof` opcode, `T*`, `stackalloc T[n]` and unmanaged constructed types (`Pair<int>*`, C# 8) compile, and with `where T : unmanaged, Enum` an enum's value reads as `*(int*)&v` without boxing. Collections uses the constraint in 37 source files, so it is production-proven on both backends and in Burst. Test enum flags with bit operations, not `HasFlag` (ALLOC-31).
- Do not apply when: the type parameter can be a reference type.
- Backends: Mono, IL2CPP, Burst; C# 7.3 and 8.0 features available at C# 9.
- Mechanism: the constraint is a compile-time promise (a `modreq` plus `IsUnmanagedAttribute`); `sizeof` and pointer operations need no runtime helper.
- Evidence: general managed E4 A14-F11 (IL of the probes; Collections source count; `HasFlag` boxing elision left at E0).
- Conflicts: A14-F11 left open whether Mono and IL2CPP remove `HasFlag`'s boxes (E0); settled by ALLOC-31 (IL2CPP turns every `HasFlag` into a bit test; Mono removes the boxes only for a constant flag).
- Knowledge target: knowledge/compiler-runtime/unsafe.md (missing: the `unmanaged` constraint).
- Verify: none.

### UNSAFE-23: Read strong `GCHandle` targets freely, weak ones rarely; resolve a target once per batch
- Class: default; backend-specific
- Rule: In 6000.6.11f1 the `Target` getter of a `Normal` or `Pinned` handle is an inline null test, tag test and load on Mono (1.4-1.7 ns get, 2.1 ns set, 15.5 ns set with Incremental GC, where the store goes through the barrier; x64 Mono player runtime, i7-5930K), and libil2cpp uses the same tagged-slot scheme without a lock. Weak handles, and `WeakReference` built on them, take the runtime's handle mutex and bdwgc's allocation lock on every access (69-76 ns get, 106-134 ns set on Mono), contending with every allocation that takes the GC lock: keep them out of hot and multi-threaded code (ALLOC-16). 6.6 also ships a regression: a null-handle check added to `Target` made Unity's handle benchmark 20-30% slower on IL2CPP (iPhone, Switch 2, an Android phone) and Windows Mono; the fix (unity-main PR #2257) was backported to 6000.3 and 6000.7 but not to 6000.6 as of 2026-12-11, and the shipped getter reloads the handle field three times. In per-element loops resolve the target once into a local.
- Do not apply when: one access per frame or per object setup.
- Backends: Mono (x64 timed), IL2CPP (source; Unity's own regression measurement on devices); all ISAs.
- Mechanism: since Unity Mono PR #1636 a Boehm GC handle is the address of a never-moving slot with the low bit set for weak handles; strong targets are read and written in managed code, weak ones need an internal call that reveals the hidden pointer under the allocation lock.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono x64 player runtime; IL2CPP source | E4 | Z007-F05 | machine code and timings (non-incremental and incremental GC); IL of `GCHandle.get_Target`; libil2cpp `GCHandle.cpp`; PR #1636 and #2257 to #2259 |
| Mono, IL2CPP (source) | E1, E0 | C11-F09 | weak-handle reads take the handle mutex and `GC_call_with_alloc_lock`; its "every handle type locks" is corrected by the row above |
| IL2CPP (iPad, Switch 2, Android), Mono (Windows, ARM64) | E3 | A07-F22 | UUM-158626 regression in the PR: iPad IL2CPP median 1.158 ms shipped against 0.829 ms fixed; ARM64 Mono setter 31 instructions with 3 handle loads |

- Also relevant: ALLOC-16 (`WeakReference` cost); Z010-F06 (homed in algorithms-collections, ALGO-38) for `ConditionalWeakTable`; CONC-07 for contended locks.
- Conflicts: C11-F09 (every `GCHandle.Target` read takes a global mutex) against Z007-F05 (strong handles take no lock on either backend): settled by Z007-F05's machine code and source reading (fixes.md Gaps "`GCHandle` and `ConditionalWeakTable` cost" records it).
- Knowledge target: fixes.md: Gaps "`GCHandle` and `ConditionalWeakTable` cost" (closest file knowledge/gc-allocation/managed-allocation-checklist.md, which has no line on it).
- Verify: an IL2CPP timing of strong and weak `Target`; whether a later 6000.6 patch takes PR #2257.
- Verify result (2026-12-17, class C and E): C part kept, probe to build: "managed player" (IL2CPP Windows x64 Release) timing strong and weak `GCHandle.Target` get and set, with Incremental GC on and off, like the Mono rows of Z007-F05; changes: the Rule's Backends line ("IL2CPP (source)") and the numbers for IL2CPP. E part: whether a later 6000.6 patch takes unity-main PR #2257 needs a newer 6.6 patch install from Mark (Z007-F05, A07-F22, E4, E3).

### UNSAFE-24: Take each function pointer once, after its target has run, into a static table; never compare function pointers or hand a managed one to native code
- Class: hard (identity and native use); backend-specific (Mono cost)
- Rule: `&M` (static methods and static local functions only) emits `ldftn`, a call emits `calli` with the signature trusted at the call site, and the pointer carries no target object and no type check. On Unity's Mono every evaluation of `&M` calls the `mono_ldftn` helper (44.7-45.8 ns per loop iteration that takes and calls the pointer, against 1.68-1.69 ns with the pointer hoisted and 1.71-1.96 ns for a direct call to the same non-inlined method; x64 Mono player runtime, i7-5930K); a pointer taken before `M` was first compiled stays a jump trampoline (2.52-2.58 ns per call, +0.9 ns). Take each pointer once, after the target has run at least once, into a `static readonly` field or a table built at startup; never write `&M` inside a hot loop or per-call path. Never compare function pointers for identity (CS8909): the same method can yield a trampoline and a code address; keep an id beside the pointer. On IL2CPP a managed `delegate*` holds the method's metadata pointer, and each call loads the code address from it and calls indirectly with the MethodInfo as a hidden argument, so it is not callable from C: never hand a managed function pointer to native code (UNSAFE-25, UNSAFE-34). The target is never inlined on either backend.
- Do not apply when: Burst code (Burst's own function pointers; burst-jobs merge).
- Backends: Mono (Editor and Mono players; x64 timed, trampoline patching also on ARM64 by source); IL2CPP (generated C++, all architectures); C# 9.
- Mechanism: Mono's `method-to-ir.c` compiles each `ldftn` to the `mono_ldftn` icall, which returns compiled code or a per-method trampoline from a domain-locked hash table; il2cpp converts `ldftn` into the address of the method's `RuntimeMethod` (initialized once per calling method) and `calli` into `il2cpp_codegen_get_direct_method_pointer` plus an indirect call.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| General managed | E1, E4 | A15-F01 | spec mapping, `CallKind` bytes, Roslyn temporaries and `localsinit`, conversions, CS8909 |
| Mono | E1 | A15-F02 | `mono_ldftn` per evaluation, trampolines and patching (Unity Mono at 457d27eb) |
| IL2CPP | E4 | A15-F03 | MethodInfo pointer, `il2cpp_codegen_get_direct_method_pointer`, hidden argument |
| Mono x64 player runtime | E5, E1 | Z016-F02 | per-evaluation cost, trampoline cost, hoisted pointer equal to a direct call; pointer identity results |

- Also relevant: B03-F27 (homed in loops) for Burst `FunctionPointer<T>`; B19-F24 (homed in burst-jobs) for `FunctionPointer<T>.Invoke`.
- Conflicts: none.
- Knowledge target: knowledge/compiler-runtime/function-pointers.md:4 and :6 (contradicts "a call is just a call" and "≈ a direct call"; fixes.md: compiler-runtime/function-pointers.md L6, first entry); knowledge/compiler-runtime/aot-prohibitions.md:4 (extends "cache a `delegate*`": take it once into a static field; fixes.md: compiler-runtime/aot-prohibitions.md L4).
- Verify: an IL2CPP timing of a managed `delegate*` call against a direct call; ARM64 Mono timings.

### UNSAFE-25: Give every unmanaged function pointer an explicit classic calling convention; treat a self-declared `[UnmanagedCallersOnly]` as unverified on IL2CPP
- Class: hard (conventions and direct calls); backend-specific (the `UnmanagedCallersOnly` route)
- Rule: In Unity's C# 9, `delegate* unmanaged` compiles only with an explicit classic convention (`unmanaged[Cdecl]`, `[Stdcall]`, `[Thiscall]`, `[Fastcall]`); without one, or with `SuppressGCTransition`, the compiler stops with CS8889 (and CS8890). Write the convention the native side uses: on Windows x64 and ARM64 the classic conventions collapse to one platform convention, on 32-bit x86 a mismatch corrupts the stack. `UnmanagedCallersOnlyAttribute` is in none of Unity's reference or runtime assemblies; a self-declared `System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute` compiles only when it names `CallConvs = new[] { typeof(CallConvCdecl) }`. il2cpp then emits the method as an exported `CDECL` C function (thread attach on entry if needed) and `&M` yields its address; Unity's Mono recognizes the attribute by name, compiles `&M` to a native-to-managed wrapper, and a round trip ran correctly on the x64 Mono player runtime (UNSAFE-26). Never call such a method directly from managed code (IL2CPP throws `ExecutionEngineException`; Mono refuses to create a delegate from it with `NotSupportedException`). Until a player test passes on each IL2CPP target, the verified callback route stays a `[MonoPInvokeCallback]` static method with a cached delegate (UNSAFE-34); the `UnmanagedCallersOnly` route saves only the delegate object. Binding generators written for .NET need these Unity limits applied: csbindgen emits `Cdecl` plus `ExactSpelling`, the iOS `__Internal` name under `#if UNITY_IOS && !UNITY_EDITOR`, `[MarshalAs(UnmanagedType.U1)] bool` (non-blittable; prefer `byte` in hot signatures) and needs a shim for `c_long`; its statement that Unity cannot use C# 9 function pointers is too broad, since `delegate* unmanaged[Cdecl]` parameters compile and a delegate pointer converted once can be passed as one.
- Do not apply when: Burst code, which uses `BurstCompiler.CompileFunctionPointer` (burst-jobs merge).
- Backends: Mono and IL2CPP (shared compile surface); run time: Mono x64 only for `UnmanagedCallersOnly`, IL2CPP by generated code; C# 9.
- Mechanism: Roslyn encodes the "unmanaged" signature convention only when the target declares `RuntimeFeature.UnmanagedSignatureCallingConvention`, which netstandard 2.1 lacks, so only the four classic IL conventions are encodable; libil2cpp stores the attribute as method flag 0x8000 and raises the exception when managed code calls such a method; Mono's `mono_method_has_unmanaged_callers_only_attribute` matches by namespace and name on its non-netcore path.
- Evidence: Mono and IL2CPP E4, E1 A02-F06 (compile probes; libil2cpp `vm/GlobalMetadata.cpp`, `vm/Runtime.cpp`; Manual); Mono and IL2CPP E1, E4 A06-F15 (Manual; attribute absent from the netstandard 2.1 reference, unity-4.8-api, unityjit and unityaot metadata); IL2CPP E4, Mono E1 A15-F05 (generated C++ for a probe; libil2cpp 6.6 and Unity Mono source; not run in a player); general managed E1 Z483-F14 (csbindgen 1.9.8 README and generated code; Unity behaviour by cross-reference).
- Also relevant: Z016-F04 (UNSAFE-26) for the Mono x64 run; D17-F11 (UNSAFE-34) for cached delegate pointers; A15-F04 (UNSAFE-26) for what a call through such a pointer costs.
- Conflicts: A06-F15 says `&StaticMethod` as a `delegate* unmanaged` is not available in 6.6; A15-F05 (codegen and source) and Z016-F04 (run on the x64 Mono player runtime) show a self-declared attribute works: settled for Mono x64; unresolved for IL2CPP players, where only generated code exists (see Verify and New errors).
- Knowledge target: knowledge/compiler-runtime/function-pointers.md:6 (missing condition; fixes.md: compiler-runtime/function-pointers.md L6, second entry "limited support for unmanaged calling conventions"); knowledge/compiler-runtime/runtime-compatibility.md:12 (fixes.md: compiler-runtime/runtime-compatibility.md L12); knowledge/compiler-runtime/il2cpp-generics-limits.md:11 (extends: the self-declared `UnmanagedCallersOnly` route and its status); new file knowledge/compiler-runtime/native-interop.md.
- Verify: an IL2CPP player run of a native library calling a self-declared `UnmanagedCallersOnly` method on Windows, Android ARM64, iOS and Web; Mono ARM64.

### UNSAFE-26: Batch work per native call; on Mono every native call pays a non-inlined wrapper, and `[SuppressGCTransition]` changes nothing
- Class: default
- Rule: Do one native call per array, batch or frame, not per element. On Unity's Mono every DllImport, every call through a `delegate* unmanaged` and every internal call goes through a non-inlined wrapper that saves and links the last-managed-frame record and checks for pending interruptions afterwards; no Unity Mono build switches GC mode around it (all use preemptive suspend). Measured on the x64 Mono player runtime (i7-5930K, `kernel32!GetCurrentThreadId`, two runs, outside a UnityPlayer process): DllImport 5.95-9.01 ns per call, the same with a self-declared `[SuppressGCTransition]` 5.91-8.47 ns, `delegate* unmanaged[Cdecl]` from `GetProcAddress` 5.71-9.03 ns, a managed-to-native-to-managed round trip into a self-declared `UnmanagedCallersOnly` method 14.96-18.86 ns. So pick DllImport or function pointers for clarity, not speed, and do not add `[SuppressGCTransition]`: Mono reads it only in its netcore build and IL2CPP has no transition to remove. The same wrapper surrounds each cheap internal call (the `Math`/`MathF` transcendentals, NUMERICS-16), where it can cost as much as the work. On IL2CPP a DllImport is a generated C++ function holding a lazily resolved static pointer: a null test per call, then a direct call with blittable arguments passed unchanged, no GC mode change and no frame record; `DllNotFoundException` and `EntryPointNotFoundException` appear at the first call, not at startup, so call each import once during loading if a missing library must fail early. `[DllImport("__Internal")]` compiles to a plain call resolved by the linker (static linking only: iOS, Web, IL2CPP C++ source plug-ins; never in the Editor), removing the pointer test and the indirect call. `ExactSpelling` and `CharSet` affect only the first lookup on IL2CPP; `PreserveSig = false` adds an HRESULT check and exception per call. A call through `delegate* unmanaged` on IL2CPP is a plain C indirect call.
- Do not apply when: native calls that do microseconds of work, where the wrapper is noise.
- Backends: Mono (preemptive suspend checked in `--version` of the x64 Editor and player runtimes and the 32-bit runtime; timings x64 only); IL2CPP (generated C++ for Windows x64 and x86, ARM64 Android); ARM64 timings: none.
- Mechanism: Mono emits the GC-safe enter and exit only when built with hybrid or cooperative suspend (`gc_safe_transition_builder_init`), which Unity's Boehm builds are not; Unity disabled inlining of the indirect-call wrapper; Boehm stops threads running native code preemptively, so IL2CPP needs no transition either; IL2CPP resolves each import once through `il2cpp_codegen_resolve_pinvoke`.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono; IL2CPP | E4, E1 | A15-F04 | every unmanaged `calli` on Mono goes through `mono_marshal_get_native_func_wrapper_indirect`, kept out of line by Unity; IL2CPP emits a plain C indirect call |
| Mono x64 player runtime | E4, E5, E1 | Z016-F04 | preemptive suspend in every build; no transition in any wrapper; `[SuppressGCTransition]` ignored; call and round-trip timings |
| Mono (Windows verified, others by configure defaults) | E1 | D17-F10 | the Boehm build's DllImport wrapper has no GC-safe transition |
| IL2CPP (Windows x64 and x86) | E4, E1 | D17-F09 | lazy resolution, per-call null test, `__Internal` direct call, first-call-only `ExactSpelling` and `CharSet`, `PreserveSig` |
| IL2CPP ARM64 Android | E4, E3 | K08-F22 | the 2018 wrapper shape is unchanged in 6.6; blittable arguments pass straight through |
| Mono, historical ARMv7 | E2 | F11-F08 | the runtime-call wrapper made a trivial call 2.2x slower (82 against 37 ns); the mechanism is current |

- Also relevant: C10-F10 (UNSAFE-37) for engine internal calls; F03-F04 and B19-F15 (homed in numerics, NUMERICS-16); A01-F15 (homed in compiler, COMP-17) for the Manual's `__Internal` claim; C11-F10 and F11-F07 (homed in allocation-gc, ALLOC-01) for the suspend mode.
- Conflicts: A15-F04 says the Mono wrapper "performs the GC transition" (two GC mode changes per call) against D17-F10 and Z016-F04: settled by Z016-F04 (`--version` reports preemptive suspend for every Unity Mono build, and the transition is compiled in only with hybrid or cooperative suspend); fixes.md line 9 records the correction.
- Knowledge target: knowledge/compiler-runtime/function-pointers.md:6 (missing condition; fixes.md: compiler-runtime/function-pointers.md L6, second entry); fixes.md: Gaps "P/Invoke marshaling and `CharSet.Auto`" (closest file compiler-runtime/function-pointers.md; cites Z016-F04); new file knowledge/compiler-runtime/native-interop.md.
- Verify: IL2CPP timings of a named import, `__Internal` and a function pointer; Mono ARM64 and Android ARMv7 timings and suspend mode; a 6.6 timing of a cheap internal call against the same work in C# (F11-F08 is historical).

### UNSAFE-27: Declare hot P/Invokes with blittable signatures and write by hand what `LibraryImport` would generate
- Class: default
- Rule: `LibraryImport`, `DisableRuntimeMarshalling`, `CLong`/`CULong`, `NativeLibrary`, `Marshal.GetLastPInvokeError`, `NativeMemory` and `MemoryMarshal.CreateReadOnlySpanFromNullTerminated` are absent in 6.6. Write the generator's output yourself: a `private` `[DllImport]` whose parameters and result are only primitives, pointers, `IntPtr`/`nint` and blittable structs, behind a managed wrapper that encodes strings to UTF-8 in a `stackalloc` or pooled buffer and passes `byte*` (UNSAFE-29), passes `bool` as `byte` or `int` (UNSAFE-28) and `char` as `ushort`, passes arrays and spans as a `fixed` pointer plus a length (spans cannot be P/Invoke parameters), handles as `IntPtr` (UNSAFE-32) and callbacks as a cached `IntPtr` (UNSAFE-34). No `StringBuilder` parameters: IL2CPP converts the builder to a native UTF-8 copy before every call and allocates a new `char[]` after it (analyzers CA1838, hidden by default, and CA2101 flag this). What crosses without a copy differs by backend: IL2CPP passes primitives, pointers, `ref`/`out`/`in` of blittable types, blittable structs by value, by reference and as results, structs with pointer or fixed-buffer fields, `Guid`, 1-D arrays of blittable primitives or structs (pointer to element 0) and sequential classes of blittable fields (pointer past the object header), and also structs whose `bool` fields carry `[MarshalAs(UnmanagedType.U1)]` or whose `char` fields are `CharSet.Unicode`; Unity's Mono never treats a `bool` or `char` field (whatever the attribute) or an auto-layout type as blittable and copies such a struct into a temporary on every call. For structs that must cross without a copy on Mono, IL2CPP and Burst alike, use `byte`/`int` and `ushort` fields. During a normal call the marshaller keeps arguments alive; pin only when native code keeps the pointer (UNSAFE-04). `NativeArray`, `NativeText` and `FixedString*` data lies outside the GC heap: pass `GetUnsafePtr()` plus a length. For C `long`, keep it out of the native API (UNSAFE-33) or declare it per platform (`int` on Windows, `nint` elsewhere) under `#if UNITY_*`. To read null-terminated UTF-8 from native code, find the terminator (a byte loop for short strings, a word-at-a-time zero-byte test after aligning the pointer to 8 bytes for long ones, so reads never cross into an unmapped page) and wrap it in `new ReadOnlySpan<byte>(ptr, length)`.
- Do not apply when: cold calls where marshalling convenience outweighs a copy.
- Backends: Mono, IL2CPP; Burst accepts only blittable signatures (UNSAFE-36); C# 9, netstandard 2.1.
- Mechanism: a type with one representation on both sides is passed by value or by pointer; anything else gets marshal code that copies into a native-layout temporary and back (IL2CPP `_marshal_pinvoke`, `_marshal_pinvoke_back`, `_marshal_pinvoke_cleanup`; Mono conversion IL, with blittability decided once per type in `class-init.c`); a non-blittable struct passed by `ref` on IL2CPP also gets a write barrier on the copy back.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono, IL2CPP (Manual) | E1 | A01-F29 | default mappings, what crosses without a copy, who frees returned strings, native containers without a pin |
| IL2CPP; Mono | E4, E1 | D17-F01 | direct-pass list per backend; Mono never marks `bool` or `char` blittable; blittable arrays as data pointers on Mono |
| Mono, IL2CPP, Burst | E4, E1 | D17-F13 | absent APIs (metadata scan); hand-written equivalent; C `long` per platform |
| Mono, IL2CPP | E4, E1 | C06-F19 | absent `LibraryImport`, `SuppressGCTransition`, `NativeLibrary`, `GetLastPInvokeError`; present `GetLastWin32Error`, `SafeHandle`, `DefaultDllImportSearchPaths` (effect unverified) |
| Mono, IL2CPP | E2, E1 | E02-F20 | `SafeHandle` reference counting is already managed code in Unity's Mono; avoid `StringBuilder` and `MarshalAs` arrays |
| Mono, IL2CPP, Burst | E4, E2 | E04-F28 | .NET 6's blittable rewrite applies unchanged; substitutes for the absent APIs; null-terminated scan |
| Mono, IL2CPP, Burst | E4, E1 | C02-F29 | interop rules mapped to Unity's substitutes and Burst limits; 32-bit Web shows width mistakes |
| IL2CPP | E4 | D01-F25 | `StringBuilder` arguments copy before and reallocate after every call |

- Also relevant: C02-F15 (UNSAFE-21) for sizes; A11-F01 (homed in unity-compat, COMPAT-07) for API absence; B03-F15 (homed in burst-jobs) for Burst boundary types.
- Conflicts: A01-F29 quotes the Manual's "the scripting runtime routinely moves data around" against Unity's non-moving GC: settled by D04-F01 (UNSAFE-04): in Unity a pin or live reference matters for lifetime only.
- Knowledge target: fixes.md: Gaps "P/Invoke marshaling and `CharSet.Auto`" (closest file compiler-runtime/function-pointers.md); knowledge/compiler-runtime/unsafe.md (missing: marshaling); new file knowledge/compiler-runtime/native-interop.md.
- Verify: per-call cost of a non-blittable struct copy on Mono and IL2CPP; Mono `StringBuilder` marshaling (D01-F25 read IL2CPP only); whether `DefaultDllImportSearchPaths` changes Unity's plug-in loading.

### UNSAFE-28: Match `bool` and `char` to the native type explicitly; the defaults are a 4-byte BOOL and, on IL2CPP, a truncated byte
- Class: hard
- Rule: Default `bool` marshaling on both backends is the 4-byte Win32 `BOOL`; C and C++ `bool` is 1 byte. If native code returns a 1-byte `bool` through a default declaration, the managed side reads a 32-bit register whose upper bytes the C ABI leaves undefined, so false can read as true; the reverse makes native code read 1 byte of a 4-byte value (wrong when a pointer to `bool` is passed). Declare `[MarshalAs(UnmanagedType.U1)]` (and `[return: MarshalAs(UnmanagedType.U1)]`) for a 1-byte native `bool`, or better pass `byte`/`int` and compare with 0, which also keeps the signature blittable (Burst rejects `bool`). A `bool[]` is converted element by element into a 4-byte-per-element buffer on both backends and copied back only with `[Out]`. A `char` parameter without `CharSet` is cast to `uint8_t` on IL2CPP (the native side gets the low 8 bits; a default `char[]` becomes one truncated byte per element and is not copied back), while Mono passes the full 16-bit value, so the same declaration behaves differently once the native type is 16-bit. Declare `CharSet.Unicode` or pass `ushort`, and use `char16_t`/`uint16_t` natively, never `wchar_t` (4 bytes on Linux, macOS, Android and iOS).
- Do not apply when: never.
- Backends: Mono, IL2CPP; all ISAs.
- Mechanism: the default `CharSet` is Ansi, which Unity maps to UTF-8 bytes; IL2CPP applies it to single `char` values by truncation, Mono only to strings and arrays; `bool` conversion is a compare and branch per scalar, but in fields and arrays it forces a whole copy (UNSAFE-27, UNSAFE-30).
- Evidence: Mono and IL2CPP E4, E1 D17-F02 (IL2CPP probe: `static_cast<int32_t>`, `uint8_t` with `U1`, `bool[]` conversion; Mono `emit_marshal_boolean_ilgen`); Mono and IL2CPP E4, E1 D17-F03 (IL2CPP probe: `static_cast<uint8_t>` for default `char`, `Il2CppChar` with `CharSet.Unicode`; Mono `emit_marshal_char_ilgen`).
- Also relevant: C02-F15 (UNSAFE-21) for the size difference; D04-F14 (UNSAFE-12) for invalid `bool` bytes.
- Conflicts: none (D17-F03 adds IL2CPP's truncation to A01-F29's "`char` according to the call's `CharSet`").
- Knowledge target: new file knowledge/compiler-runtime/native-interop.md; fixes.md: Gaps "P/Invoke marshaling and `CharSet.Auto`".
- Verify: a player run of a 1-byte native `bool` result through a default declaration on both backends (D17-F02 read generated code).

### UNSAFE-29: Never use `CharSet.Auto`; pass UTF-16 strings without a copy or UTF-8 bytes you encoded once, and return native-owned text as `IntPtr`
- Class: hard (encoding and ownership); backend-specific (costs)
- Rule: `CharSet.Auto` gives different bytes per backend: IL2CPP treats it as UTF-16 on every platform (parameters, `char[]`, struct fields), Unity's Mono as UTF-16 on Windows and UTF-8 elsewhere, so on macOS, Linux, Android and iOS the same declaration hands native code UTF-8 under Mono and UTF-16 under IL2CPP. Declare `CharSet.Unicode`/`LPWStr` with a `char16_t` native side, or pass UTF-8 bytes explicitly; a module-level `DefaultCharSetAttribute` (present) changes the compiler default for every declaration. String parameters with the default, `CharSet.Ansi`, `LPStr` or `LPUTF8Str` are UTF-8 on every platform, Windows included, and cost per call per argument: on IL2CPP a UTF-16 to UTF-8 conversion into a heap `std::string`, a native buffer from the marshal allocator, a copy and a free (two native allocations, also for `__Internal`); on Mono two allocations on Windows, one elsewhere; a `string[]` adds one allocation per element. `CharSet.Unicode`/`LPWStr` parameters pass a pointer to the managed string's own characters with no copy: valid only while the native side reads UTF-16, never writes (literals are interned, UNSAFE-11) and keeps no pointer after the call. For UTF-8 APIs on hot paths encode once into a `byte` buffer with a terminating 0 (`Encoding.UTF8.GetBytes(ReadOnlySpan<char>, Span<byte>)`, `stackalloc` for short text; C# 9 has no `u8` literals) and pass `byte*`. A `string` result allocates a managed string per call and the runtime frees the native pointer with the marshal allocator (`CoTaskMemFree` on Windows, `free` elsewhere), so native code must allocate it with the matching allocator; when native code owns the text (static or internal buffer), declare the result `IntPtr` and convert with `Marshal.PtrToStringUTF8` only when needed, since a `string` result there frees memory the native side still owns. A `string` callback parameter allocates a managed string per callback: take `IntPtr` plus a length and decode lazily. On Web, a string returned from JavaScript must be `_malloc`ed (IL2CPP frees it). Burst rejects strings.
- Do not apply when: cold calls may keep default UTF-8 string marshaling (cost only); `CharSet.Auto` never.
- Backends: Mono (source), IL2CPP (generated C++ for Windows x64, `Auto` also Android ARM64); all platforms.
- Mechanism: Unity's managed strings are UTF-16, so only a UTF-16 native signature reads them in place; Mono resolves `Auto` with a compile-time platform test in the runtime (`mono_marshal_get_string_encoding`, `class-init.c`), il2cpp maps it to its Unicode path without one.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| IL2CPP; Mono | E4, E1 | D17-F04 | UTF-8 for Ansi, LPStr and LPUTF8Str everywhere; two native allocations per string argument; zero-copy UTF-16 |
| IL2CPP; Web per Manual | E4, E1 | D17-F05 | string results and callback strings allocate; native result freed with the marshal allocator |
| IL2CPP (Windows x64, Android ARM64) | E4 | Z011-F07 | `CharSet.Auto` emitted exactly like Unicode on both targets |
| Mono; IL2CPP | E4, E1 | Z011-F09 | Mono resolves `Auto` per platform; IL2CPP `Auto` for `char[]` and struct fields; `DefaultCharSetAttribute` |

- Also relevant: K08-F22 (UNSAFE-26) for the 6.6 string wrapper; D17-F03 (UNSAFE-28) for `char16_t`; C06-F18 (UNSAFE-33) for UTF-8 `char*` in portable ABIs; B03-F11 (homed in burst-jobs) for Burst.
- Conflicts: Z011-F07 (Mono believed to follow .NET for `Auto`, not probed) and D17-F04 (IL2CPP's `Auto` not probed): settled by Z011-F09 (Mono source, IL2CPP generated code).
- Knowledge target: fixes.md: Gaps "P/Invoke marshaling and `CharSet.Auto`" (cites Z011-F07, Z011-F09; closest file compiler-runtime/function-pointers.md); new file knowledge/compiler-runtime/native-interop.md.
- Verify: a non-Windows Mono player with `CharSet.Auto` (source only); whether Windows Mono passes valid UTF-16 for a `char[]` without `CharSet` (Z011-F09 open).

### UNSAFE-30: Never mark a blittable array `[Out]` alone; mark non-blittable arrays `[Out]` when native code writes results
- Class: hard
- Rule: Pass blittable arrays with no attribute or `[In, Out]`. With `[Out]` alone IL2CPP allocates a native buffer, zero-fills it, calls, copies every element back and frees it, so native code sees zeros instead of the array's contents; Unity's Mono passes the data pointer whatever the attributes, so the bug appears only in IL2CPP players. For non-blittable arrays (`bool[]`, default `char[]`, arrays of structs with `bool`, `char`, `string` or `ByValArray` fields, `string[]`) both backends copy in and copy back only with `[Out]`: without it, results written by native code are lost. Mono puts that temporary on the calling thread's stack (`localloc`, length times native element size), so a large non-blittable array may overflow the stack (inferred, not tested). A `fixed` pointer plus a length avoids the attribute semantics.
- Do not apply when: never.
- Backends: IL2CPP, Mono; all ISAs.
- Mechanism: for a blittable element type `[Out]` alone tells il2cpp the contents need not go in, and its generator then always takes the copy-out path instead of passing the pointer.
- Evidence: IL2CPP E4, Mono E1 D17-F06 (IL2CPP probe for `int[]`, `bool[]`, `char[]`, struct and string arrays in each attribute form; Mono `emit_marshal_array_ilgen`, `mono_array_to_lparray_impl`).
- Also relevant: A16-F22 (UNSAFE-10) and D08-F12 (UNSAFE-04) for `fixed` over arrays and spans.
- Conflicts: none.
- Knowledge target: new file knowledge/compiler-runtime/native-interop.md; fixes.md: Gaps "P/Invoke marshaling and `CharSet.Auto`".
- Verify: a large non-blittable array on Mono (stack overflow inferred).

### UNSAFE-31: Keep managed arrays, auto layout and hot `string` fields out of structs passed to native code
- Class: hard (array fields, auto layout); default (string field costs)
- Rule: Never put a plain managed array field (no `MarshalAs`) in a struct that crosses a P/Invoke: il2cpp marshals it as a COM SAFEARRAY, so on Windows desktop native code expecting `int32_t*` receives a SAFEARRAY descriptor, and wherever libil2cpp uses its generic COM layer (every non-Windows target and Windows "games" targets) `SafeArrayCreate` returns NULL and the call raises an out-of-memory error for any non-null array; Unity's Mono passes a pointer to the elements, so the Editor hides the bug. Use a `fixed` buffer (blittable, passed as is), `ByValArray` with `SizeConst` (an inline array, copied element by element on IL2CPP and throwing `ArgumentException` when the managed array is shorter than `SizeConst`; one block copy on Mono for blittable elements), or a pointer plus a length to pinned or native memory. Never pass a `LayoutKind.Auto` struct: it compiles, and every call throws `MarshalDirectiveException` on IL2CPP. `string` fields cost per call: the default and `LPStr` allocate a UTF-8 copy on both backends; `LPWStr` allocates a UTF-16 copy on IL2CPP but points into the managed string on Mono; `ByValTStr` fills an inline buffer (IL2CPP converts in place, Mono through a heap temporary). The cheapest string field on both backends is none: a `fixed byte` buffer filled once, or a pointer. A non-blittable struct passed by `ref` is copied in, marshaled back into a temporary and copied over the original; an array of non-blittable structs becomes a newly allocated native array filled element by element. `StructLayout.Size` holds on both backends also for non-blittable structs (the corruption .NET warns about does not occur; the padding is copied with every value). `[InlineArray]` is C# 12: use a `fixed` buffer of primitives or named fields (LAYOUT-05).
- Do not apply when: never for array fields and auto layout.
- Backends: IL2CPP (generated C++ for Windows x64; the non-Windows failure from libil2cpp source); Mono (source); all architectures.
- Mechanism: il2cpp applies the COM default for array fields to P/Invoke structs and emits per-field conversion in `_marshaled_pinvoke` copies; Mono maps an array field without `MarshalAs` to `LPARRAY`; both runtimes size a type from its metadata class size whatever its blittability.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| IL2CPP | E4 | Z011-F06 | per-field conversion costs; `fixed` buffers pass as is; `ByValArray` length check; `LayoutKind.Auto` throws; `ref` and array copies |
| IL2CPP (Windows x64 codegen, other targets by source); Mono (source) | E4, E1 | Z011-F10 | plain array fields become SAFEARRAYs; fail under the generic COM layer; double conversion on copy back |
| Mono; IL2CPP | E4, E1 | Z011-F11 | `Size` respected for non-blittable structs; Mono's string field costs against IL2CPP's |

- Also relevant: A19-F08 (homed in memory-layout, LAYOUT-01) for `Size` padding; A14-F28 (homed in memory-layout, LAYOUT-05); D17-F01 (UNSAFE-27) for blittable fields per backend.
- Conflicts: none.
- Knowledge target: fixes.md: Gaps "P/Invoke marshaling and `CharSet.Auto`" (cites Z011-F06, Z011-F10, Z011-F11); new file knowledge/compiler-runtime/native-interop.md.
- Verify: a non-Windows IL2CPP player passing a struct with an array field (source only); Mono string field costs (source only).

### UNSAFE-32: Set `SetLastError` only where the native function reports errors that way; use `SafeHandle` where handles cross threads and pay its cost once per batch in hot loops
- Class: default
- Rule: `SetLastError = true` adds an OS error read (`GetLastError` or `errno`) and a thread-local store after every call on both backends; set it only for functions documented to report through it, and read the value with `Marshal.GetLastWin32Error` right after the call, before anything else that might call native code (`GetLastPInvokeError`, `SetLastPInvokeError` and `GetLastSystemError` are absent). A `SafeHandle` parameter costs a null check, `DangerousAddRef`, a field read and `DangerousRelease` per argument (two non-inlined calls), and a `SafeHandle` result or `out` allocates a new handle object per call; an `IntPtr` costs nothing extra. Use `SafeHandle` where a handle can be released concurrently or crosses threads; in a hot loop over a handle whose lifetime the code controls, call `DangerousAddRef` once around the batch, pass `DangerousGetHandle()` as `IntPtr`, and `DangerousRelease` in `finally`. `HandleRef` keeps nothing alive on IL2CPP (only its `handle` field is passed): use `GC.KeepAlive` (UNSAFE-16). Never throw from `ReleaseHandle`. Burst cannot take `SafeHandle`: use a single-field handle struct (UNSAFE-36).
- Do not apply when: cold code, where `SafeHandle` safety costs nothing noticeable.
- Backends: Mono, IL2CPP; not Burst; all platforms.
- Mechanism: the runtime's own work after the call could overwrite the OS error, so it is stored at once (IL2CPP `il2cpp_codegen_marshal_store_last_error`, Mono `CEE_MONO_SAVE_LAST_ERROR`); the reference count stops another thread from releasing the handle during the call; the allocation is the managed wrapper for a new native handle.
- Evidence: Mono and IL2CPP E4, E1 D17-F07 (IL2CPP probe and `vm/LastError.cpp`; Mono `marshal-ilgen.c`; reference scan); IL2CPP E4, Mono E1 D17-F08 (IL2CPP probe for parameter, result, `out` and `HandleRef`; Mono `emit_marshal_safehandle_ilgen`, `emit_marshal_handleref_ilgen`).
- Also relevant: E02-F20 and C02-F29 (UNSAFE-27) for `SafeHandle` in Unity's class library; D04-F12 (UNSAFE-16).
- Conflicts: none.
- Knowledge target: new file knowledge/compiler-runtime/native-interop.md.
- Verify: whether Burst `DllImport` honours `SetLastError` (D17-F07 did not check).

### UNSAFE-33: Declare each native function once, name libraries per platform in one place, and keep the native ABI to fixed-width types and C linkage
- Class: hard
- Rule: Declare each native signature once: one static class per native library, the library name in one `const` chosen with Unity platform defines (`__Internal` for statically linked plug-ins on iOS and Web, the file name elsewhere), the extern `private` behind a managed wrapper wherever callers need marshaling help, and related constants as `const` fields. Duplicated declarations drift apart silently (a type or convention mismatch is a memory bug), and IL2CPP needs exact names. Select platforms with `#if UNITY_*`, or `RuntimeInformation.IsOSPlatform` at run time (`OperatingSystem.IsXxx` is absent). On the native side: fixed-width types (`int32_t`, `int64_t`; never `int`, `long` or `size_t`, since C `long` is 32-bit on Windows and 64-bit on Linux, macOS and Android), pointer-sized values as `IntPtr`/`nint` in C#, `char*` for UTF-8 text, `uint8_t*` for byte buffers, C linkage with each platform's export annotation, and every export prefixed with the library name (statically linked plug-ins share one symbol namespace). A delegate passed to native code uses `__stdcall` on Windows while C function pointers default to `__cdecl`: declare `[UnmanagedFunctionPointer(CallingConvention.Cdecl)]` or match the native side, since a mismatch crashes 32-bit Windows players. `DllImport("Name")` tries the name as given, then platform variants (`Name.dll`; `Name.bundle`, `Name.dylib`, `libName.dylib`; `libName.so`, `Name.so`). Precompiled static libraries work only on Android, Apple mobile platforms and Web, C/C++ source plug-ins only with IL2CPP and never in the Editor or Play mode: build a dynamic library with the same exports for Editor testing. The Editor cannot unload a loaded native plug-in; replacing it needs an Editor restart.
- Do not apply when: never.
- Backends: Mono, IL2CPP; Burst with its own type limits (UNSAFE-36); all OS and ISA pairs.
- Mechanism: one managed declaration has one fixed layout, while operating systems share APIs but not ABIs (LLP64 against LP64, per-OS struct layouts); static linking turns an import into a link-time symbol, a dynamic library is looked up by the loader at first call.
- Evidence: general managed E1, E4 C06-F17 (runtime interop guidelines; API presence scan; Unity linking through A01 and A06); general managed E1 C06-F18 (native shim guidelines; offline 6.6 Burst manual); Mono and IL2CPP E1 A01-F30 (Manual `plug-ins-native-dllimport`, `plug-ins-native-invoke-unmanaged`, `plug-ins-native-invoke-managed`, `plug-ins-native-overview`).
- Also relevant: A06-F15 (UNSAFE-25) for link-time names; D17-F09 (UNSAFE-26) for when resolution errors appear; A01-F15 (homed in compiler, COMP-17).
- Conflicts: none.
- Knowledge target: new file knowledge/compiler-runtime/native-interop.md (missing in knowledge/: no interop declaration or ABI rules).
- Verify: none.

### UNSAFE-34: Native callbacks: a static `[MonoPInvokeCallback]` method, its delegate in a `static readonly` field, its pointer taken once
- Class: hard
- Rule: A managed method called from native code must be `static` and carry `[AOT.MonoPInvokeCallback(typeof(TheDelegate))]`. IL2CPP throws `NotSupportedException` for instance methods, unmarked methods and fully shared generics (name the closed delegate type, all type arguments included, in one attribute per specialization) and `MarshalDirectiveException` for generic-instance parameters. Keep the delegate in a `static readonly` field for as long as native code may call it (the marshaller keeps its own delegate alive only during the registering call; afterwards the GC can collect it and the next callback crashes or corrupts memory), call `Marshal.GetFunctionPointerForDelegate` once, store the `IntPtr`, and declare the native parameter as `IntPtr` or `delegate* unmanaged[Cdecl]`. Never pass a delegate argument per call: IL2CPP marshals it on every call (a binary search in the reverse-wrapper table), a static method group allocates a new delegate before every call in C# 9, and Unity's Mono caches the native thunk per delegate instance, so a fresh delegate repeats the wrapper lookup, a global hash-table insert under the marshal lock and a finalizer registration. Keep callback signatures blittable and non-generic, without `string` parameters (one managed string per callback; take `IntPtr` plus a length). IL2CPP attaches and detaches an unattached native thread around every callback, Mono attaches it once: for frequent callbacks from native worker threads (audio, networking, decoders) call back on an attached thread, attach once through the exported `il2cpp_thread_attach` (untested from a plug-in), or queue results natively and drain them from a managed thread.
- Do not apply when: Burst code (`FunctionPointer<T>`, burst-jobs merge).
- Backends: IL2CPP (libil2cpp source and generated code); Mono (source); all platforms; C# 9.
- Mechanism: AOT cannot create native thunks at run time, so il2cpp emits reverse wrappers only for methods it sees marked and finds them by lookup; Mono creates one thunk per delegate instance; managed code needs a registered thread for the GC and thread statics, and IL2CPP does not keep threads it did not create.
- Evidence: IL2CPP E4 A02-F18 (static reading of 6.6 `vm/PlatformInvoke.cpp`, not executed); IL2CPP E4, Mono E1 D17-F11 (IL2CPP probe: per-call `il2cpp_codegen_marshal_delegate`, delegate allocation for a method group; Mono `mono_delegate_to_ftnptr_impl`); IL2CPP E4, Mono E1 D17-F12 (IL2CPP reverse wrappers and `vm/ScopedThreadAttacher.cpp`; Mono `threads.c`).
- Also relevant: A01-F30 (UNSAFE-33) for the Manual's delegate lifetime rule; D08-F12 (UNSAFE-04) for passing state through a `GCHandle`; A15-F05 (UNSAFE-25); B03-F27 (homed in loops, LOOPS-25) for Burst function pointers.
- Conflicts: none (D17-F11's remark that a self-declared `UnmanagedCallersOnly` "works on IL2CPP and Mono" overstates A15-F05; UNSAFE-25 and New errors).
- Knowledge target: knowledge/compiler-runtime/il2cpp-generics-limits.md:11 (agrees; extends with delegate lifetime, one-time pointer, threads); new file knowledge/compiler-runtime/native-interop.md.
- Verify: the cost of IL2CPP's per-callback thread attach; `il2cpp_thread_attach` called from a plug-in.

### UNSAFE-35: Route native plug-in memory through `IUnityMemoryManager` in large blocks when it should appear in Unity's tools
- Class: default
- Rule: A C/C++ plug-in can create named allocators through `IUnityMemoryManager` and allocate, reallocate and free with explicit size and alignment; those allocations then appear in the Memory Profiler package's All Of Memory view under the given area and object names, unlike plain `malloc`. Each allocation is a virtual call plus Unity's tracking, so allocate large blocks rarely and sub-allocate inside them (a plug-in-side arena), never per small object. Plug-ins reach the interface through exported `UnityPluginLoad`/`UnityPluginUnload` and `IUnityInterfaces::Get<T>()`; some PluginAPI headers are C++ only.
- Do not apply when: plug-in memory that need not show in Unity's tools (use the platform profiler for it).
- Backends: native plug-ins under Mono and IL2CPP; all architectures.
- Mechanism: indirect dispatch through an interface table per allocation, plus the engine's bookkeeping.
- Evidence: native plug-ins E1 A01-F31 (Manual `low-level-native-plugin-memory-manager-api`, its API reference, `native-plugin-interface-introduction`).
- Also relevant: ALLOC-19 for native ownership.
- Conflicts: none.
- Knowledge target: knowledge/measurement/memory-budgets.md:13 (missing condition: plug-in memory allocated through `IUnityMemoryManager` is visible to Unity's Memory Profiler; see New errors); new file knowledge/compiler-runtime/native-interop.md.
- Verify: the cost per allocation (the Manual gives none).

### UNSAFE-36: From Burst, call only native plug-in functions with Burst's boundary types, and never from a static initializer
- Class: backend-specific
- Rule: Burst calls `[DllImport]` functions of native plug-ins and `MethodImplOptions.InternalCall` engine functions, never platform libraries such as `kernel32.dll`. Parameters and results: `byte`/`sbyte`, `short`/`ushort`, `int`/`uint`, `long`/`ulong`, `float`, `double`, `IntPtr`/`UIntPtr`, pointers and `ref` to those, and single-field handle structs; no structs by value, no `bool`, no strings, no `SafeHandle`. A DllImport call in a static initializer fails with BC1091. Keep plug-in calls out of inner loops: each is an opaque call that blocks vectorization and alias analysis.
- Do not apply when: managed code (UNSAFE-27).
- Backends: Burst 2.0.0; all targets with native plug-ins.
- Mechanism: Burst binds the symbol itself at load time instead of going through the managed marshaller, so only types with an identical native representation are allowed.
- Evidence: Burst E1, E4 B03-F28 (Manual `csharp-burst-intrinsics-dllimport`; static-initializer probe).
- Also relevant: B03-F15 (homed in burst-jobs) for the boundary type list; G02-F03 (homed in burst-jobs) for `v128` by value (BC1064 for direct calls; DllImport not probed); C06-F18 (UNSAFE-33) for the type list in the Burst manual; B03-F11 (homed in burst-jobs) for strings.
- Conflicts: none.
- Knowledge target: new file knowledge/compiler-runtime/native-interop.md (Burst section, or a link to the burst-jobs merge's target).
- Verify: `v128` and `v64` parameters on a Burst DllImport (G02-F03 probed direct calls only).

### UNSAFE-37: Treat every native-backed engine member as one internal call per access; read it once per loop and cache component references
- Class: default
- Rule: Engine members backed by native code (`Transform.position`, `Component.transform`, `Component.gameObject`, `GameObject.activeInHierarchy`, `GameObject.layer`, `SetActive`, statics such as `Time.deltaTime` and `Camera.main`) are `extern` bindings: every read or write runs a generated wrapper and one managed-to-native transition, nothing is cached on the managed side, and neither the Mono JIT nor the IL2CPP C++ compiler can inline them. Inside loops over many objects read each value once into a local; cache component references in `Awake`/`Start` (or serialize them) and treat a cached reference as fake-null once its component is destroyed; do not carry values that physics, animation or other scripts change across frames without a reason. A same-value `SetActive` still pays the call before its native early-out, so a managed state check in front of it is not redundant. Lookups differ: generic `GetComponent<T>()` and `GameObject.TryGetComponent<T>()` are one fast-path call returning the reference directly (no GC-handle unmarshal, no managed cast); `Component.TryGetComponent<T>` first calls `gameObject`; `GetComponentInChildren<T>`/`InParent<T>` add a GC-handle unmarshal and a `castclass`; `GetComponent(Type)` and `GetComponent(string)` use separate lookups; per the Script Reference, `TryGetComponent` does not allocate in the Editor when the component is missing, unlike `GetComponent` (native side, unverified). On Unity's Mono each internal call also goes through a managed-to-native wrapper (last-managed-frame record, `this` null check, interruption check; UNSAFE-26), because Unity registers its engine calls with `mono_add_internal_call` rather than the no-wrapper variant; IL2CPP calls through a resolved native function pointer.
- Do not apply when: a few accesses per frame, where the transition is noise.
- Backends: Mono and IL2CPP; all architectures; UnityEngine bindings.
- Mechanism: an instance binding marshals `this`, throws `NullReferenceException` through `ThrowHelper` for a zero native pointer and calls a static `*_Injected` internal call; struct results come back through an `out` local; returned objects come back as a GC handle resolved by `Unmarshal<T>` or, for the `GetComponent` fast paths, as a direct object pointer.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono, IL2CPP (6.6 source, player IL) | E4 | B19-F02 | every binding is an internal call per access; wrapper shape; nothing cached |
| Mono, IL2CPP (6.6 source, player IL; Script Reference) | E4, E1 | B19-F06 | `GetComponent<T>` and `GameObject.TryGetComponent<T>` fast paths; costlier siblings; Editor allocation per docs |
| Mono (Unity source; symbol scan of `UnityPlayer.dll` variants) | E1, E4, E0 | C10-F10 | icall wrapper and registration on Unity's Mono; per-call cost not measured |
| general managed (book) | E0 | K03-F06 | each API call crosses into the C++ engine; cache results |
| Mono, IL2CPP (book; 6.6 through the B19 rows) | E3, E4, E1 | K04-F21 | `GetComponent` per frame: cache; fake-null after destruction |

- Also relevant: B19-F01 (homed in unity-compat, COMPAT-18) for how `this` is marshaled; A09-F15 (homed in burst-jobs) for `TransformHandle`; A09-F02 (homed in csharp-general) for the managed null test; ALLOC-34 for array-returning getters; NUMERICS-16 for `Math` icalls; Z094-F05 (UNSAFE-39) for `GetComponent<Transform>()` and `go.transform` timings in players.
- Conflicts: none.
- Knowledge target: knowledge/csharp-rules/write-unity-api.md:3 (agrees; fixes.md: csharp-rules/write-unity-api.md L— gap, item 1 on `TryGetComponent`); knowledge/workflows/finding-validation.md:14 (fixes.md: workflows/finding-validation.md L14, `SetActive`); knowledge/unity-api/antipatterns-b1-b9.md:7 (agrees on caching).
- Verify: a player timing of a value property such as `Time.deltaTime` on both backends (C10-F10 left the cost at E0); the Editor allocation of `GetComponent` for a missing component.

### UNSAFE-38: Write transforms with the combined getters and setters, compute poses in locals, and instantiate with parent and pose
- Class: default
- Rule: Each `Transform` property get or set is one internal call (`eulerAngles` two; the `right`/`up`/`forward` getters a rotation call plus a managed multiply; the `forward` setter also calls `Quaternion.LookRotation`). When both values are needed use `SetPositionAndRotation`, `SetLocalPositionAndRotation`, `GetPositionAndRotation` or `GetLocalPositionAndRotation`, one call each. Measured per write in release players (Windows x64, i7-5930K, two runs): leaf transform, Mono `position` plus `rotation` 137-140 ns, the combined setter 105-109 ns, `position` alone 92-98 ns; IL2CPP 73-107, 66-93 and 60-80 ns; on a transform with 20 children every write cost about twice as much (Mono 217-309, 163-222, 156-205 ns; IL2CPP 195-261, 151-200, 149-191 ns); local-space pairs gave the same numbers. The convenience methods hide several calls: `Translate` is three calls in self space and two in world space, `Rotate(eulers, Space.World)` reads `rotation` three times and calls `Quaternion.Euler` and `Quaternion.Inverse`, `RotateAround` is a get, `AngleAxis`, a set and a native rotate, `LookAt(Transform)` adds a liveness check and a `target.position` read: compute the final pose in locals and write it once. `Instantiate(original, parent)` and `Instantiate(original, position, rotation, parent)` place the clone inside the native clone and saved about 2-7 µs per object (roughly 10-30%) against `Instantiate` followed by `SetParent` and pose writes; one earlier probe version showed the opposite in three comparisons, so treat the gain as likely, not certain. `new GameObject` plus three `AddComponent` calls cost about 1.2x instantiating a template with the same components (2-4 µs more per object): fine at setup, while per-frame spawning comes from a pool or template (ALLOC-39). In Rider, `Unity.InstantiateWithoutParent` (Warning) rewrites the one-argument `Instantiate` plus a later `parent =`/`SetParent` in the same block and keeps the world-position flag; `Unity.InefficientPropertyAccess` (Disabled by default) flags repeated reads or writes of a built-in component property in straight-line code, but not across loop iterations and without suggesting the combined calls: enable it per folder for gameplay code. For many transforms, `TransformAccessArray` jobs or `TransformHandle` remove the per-object managed calls.
- Do not apply when: a few transform writes or spawns per frame, where the savings are tens of nanoseconds or a few microseconds.
- Backends: Mono and IL2CPP release players on Windows x64 (timed); all architectures by source; mobile not measured.
- Mechanism: the convenience methods are managed code in `Transform.bindings.cs` composed of single-value bindings; the combined bindings cross once; `Internal_CloneSingleWithParent` and `Internal_InstantiateSingleWithParent` parent and place the clone natively instead of creating a root hierarchy first.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono, IL2CPP (6.6 source) | E4 | B19-F10 | one internal call per property; combined getters and setters one call; "one update" visible only at the managed level |
| Mono, IL2CPP (6.6 source) | E4 | B19-F11 | call counts of `Translate`, `Rotate`, `RotateAround`, `LookAt` |
| Mono, IL2CPP (book; 6.6 through B19; Script Reference) | E3, E4, E1 | K04-F22 | `transform` per access; the four combined methods exist in 6.6 |
| Mono and IL2CPP release players, Windows x64 | E5, E4 | Z094-F13 | per-write timings on leaves and 20-child transforms; `Instantiate` overloads; `AddComponent` 1.2x |
| Rider inspection | E1 | N02-F11 | `Unity.InstantiateWithoutParent` scope and quick fix |
| Rider inspection | E1 | N02-F12 | `Unity.InefficientPropertyAccess` scope and blind spots |

- Also relevant: B19-F14 (homed in burst-jobs) and A09-F15 (homed in burst-jobs) for `TransformAccessArray` and `TransformHandle`; L01-F12 (homed in allocation-gc, ALLOC-39) for pooling; Z094-F14 (homed in allocation-gc, ALLOC-18) for wrapper objects; A01-F41 (homed in strings-serialization, STR-25) for what `Instantiate` itself costs.
- Conflicts: B19-F10 confirms knowledge's "one transform update instead of two" only at the managed level (native update count E0): settled by Z094-F13's player timings (two separate writes cost 13-105 ns more than one combined write).
- Knowledge target: knowledge/unity-api/code-hygiene.md:11 (fixes.md: unity-api/code-hygiene.md L11); knowledge/unity-api/code-hygiene.md:10 (fixes.md: unity-api/code-hygiene.md L10); knowledge/unity-api/code-hygiene.md:6 (fixes.md: unity-api/code-hygiene.md L6); knowledge/gc-allocation/unity-api-allocations.md:13 (agrees: cache the `Transform`, use `GetPositionAndRotation` or `TransformAccessArray`).
- Verify: mobile players; whether world-space writes cost more than local ones natively (B19-F10 E0).

### UNSAFE-39: Cache `Camera.main` where it is read per object or per iteration; each read is a native lookup of about 20-50 ns
- Class: default
- Rule: In 6.6 `Camera.main` has no managed cache: each read is one internal call to the native main-camera lookup plus unmarshalling. In release players on Windows x64 (i7-5930K; 100,000 reads storing to a static field, loop and store alone 9-25 ns) it cost about 31 ns on Mono and 23-47 ns on IL2CPP, below `GetComponent<Transform>()` (72-105 ns Mono, 111-196 ns IL2CPP) and near `go.transform` (30-58 and 20-33 ns), and stayed within noise with 100 extra cameras or 1,000 extra MainCamera-tagged objects. One read per frame is negligible; cache it in a field where it is read per object or per loop iteration (saving about 10-40 ns per read), refresh the field on scene loads, camera swaps and tag changes, and test it with `==` where the camera can be destroyed. Rider's `Unity.PerformanceCriticalCodeCameraMain` (Hint) flags reads in hot code and moves them to `Start`/`Awake` or out of the loop; its rationale (a tag search before 2019.4.9, roughly a `GetComponent` since) overstates the 6.6 cost.
- Do not apply when: one read per frame or per event.
- Backends: Mono and IL2CPP release players, Windows x64; mobile not measured.
- Mechanism: the getter calls the native `FindMainCamera` each time; the native side keeps its own list of tagged cameras, so the cost does not grow with tagged objects.
- Evidence: Rider and 6.6 source E1 N02-F04 (help page, analyzer and quick-fix source; 6.6 cost through B19-F16 (homed in allocation-gc, ALLOC-34)); Mono and IL2CPP release players E5 Z094-F05 (probe, two runs per player).
- Also relevant: B19-F16 (homed in allocation-gc, ALLOC-34) for the 6.6 getter; Z762-F06 (homed in measurement, MEAS-31) for analyzer rules on `Camera.main`.
- Conflicts: the audit's "cached internally since 2020.2" against B19-F16's native lookup per access (fixes.md: csharp-rules/write-unity-api.md L3 Conflict, and the open conflict list): settled by Z094-F05: every read is still a native call, and it is cheap, so caching stays right for per-object reads and does not matter for one read per frame.
- Knowledge target: knowledge/csharp-rules/write-unity-api.md:3 (fixes.md: csharp-rules/write-unity-api.md L3, first entry; its Conflict is now settled); knowledge/unity-api/antipatterns-b1-b9.md:7 (fixes.md: unity-api/antipatterns-b1-b9.md L7, first entry, which already cites Z094-F05).
- Verify: mobile players.

### UNSAFE-40: Read `RaycastHit.collider` once per hit and key game data by `colliderEntityId`
- Class: default
- Rule: `RaycastHit` stores its collider as an id. Each `hit.collider` read calls the native `Object.FindObjectFromInstanceID` and casts the result; `hit.rigidbody` does the collider lookup twice plus `attachedRigidbody`; `hit.transform` goes through `rigidbody` and then `collider.transform`, up to four lookups plus native calls; `hit.lightmapCoord` calls `GetComponent<Renderer>` twice; `hit.colliderEntityId` is a plain field read. `RaycastHit2D.collider` and the 2D contact structs use the same lookup. With many hits per frame, read `hit.collider` once into a local, and map hits to game data with a dictionary keyed by `colliderEntityId`, which creates no managed references.
- Do not apply when: a few hits per frame.
- Backends: Mono and IL2CPP; all architectures; PhysicsModule and Physics2DModule.
- Mechanism: `RaycastHit.bindings.cs` and `Physics2D.bindings.cs` implement these properties as managed lookups over the stored id.
- Evidence: Mono and IL2CPP E4 B19-F18 (6.6 source and player PhysicsModule IL).
- Also relevant: ALLOC-35 for query buffers.
- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/unity-api-allocations.md (missing: `RaycastHit` property lookups and `colliderEntityId`).
- Verify: a player timing of `hit.collider` against a `colliderEntityId` dictionary lookup.

### UNSAFE-41: Use NativeMemoryArray only for managed-side native buffers, without its bundled DLLs, and take a span once in hot loops
- Class: default
- Rule: Cysharp's NativeMemoryArray suits managed-only native buffers that need more than 2 GB or its `Span`, `Stream` and `IBufferWriter<T>` adapters (large file or network buffers, serializer output). Install it by UPM git URL and add nothing else: the three DLLs its 1.2.2 `.unitypackage` puts into `Assets/Plugins` (`System.Memory`, `System.Buffers`, `System.Runtime.CompilerServices.Unsafe`) are part of Unity and break or are dropped (COMPAT-10). Its `long` indexer always bounds-checks a 64-bit index: summing 1,048,576 ints took 2,022 µs on Mono against 835 µs for an `int[]` loop and 1,041 µs through `TryGetFullSpan`, and 593 against 491 and 441 µs on IL2CPP (minimum of three runs, i7-5930K), so take a span or pointer once per loop. Anything passed to jobs, Burst or engine APIs stays a `NativeArray<T>` or a Collections container; in a release player the `NativeArray<T>` indexer cost the same as `int[]` on Mono (831 µs, checks compiled out). The type is a finalizable `sealed class` over `Marshal.AllocHGlobal`, zeroed unless `skipZeroClear` (65,536 ints: 9.0 µs zeroed, 0.33-0.45 µs without, against 19.6-20.1 µs for `new int[65,536]` before its later collection cost): `Dispose` it, since the finalizer frees late, and the GC does not see the native memory unless `addMemoryPressure` is set.
- Do not apply when: buffers below 2 GB without the adapters, where `NativeArray<T>` or a pooled array serves.
- Backends: Mono and IL2CPP (x64 timings; `NativeArray` rows on Mono only).
- Mechanism: the indexer compares a 64-bit index and returns a `ref`; Mono's span indexer was slower than its array loop on both containers; `NativeArray`'s checks are `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]` and absent in non-development players.
- Evidence: Mono and IL2CPP x64 E4, E1 Z483-F08 (probe modes and package contents; player CoreModule `NativeArray` IL; NativeMemoryArray source and README).
- Also relevant: A12-F07 (homed in unity-compat, COMPAT-10); ALLOC-19 for native ownership.
- Conflicts: none.
- Knowledge target: knowledge/zero-gc/library-selection-more.md:14 (contradicts "needs System.Memory, System.Buffers, Unsafe DLLs"; fixes.md: zero-gc/library-selection-more.md L14).
- Verify: the `NativeArray<T>` rows on IL2CPP (not run).

## Conflicts

- A15-F04 versus D17-F10 and Z016-F04: whether Unity's Mono switches GC mode around native calls. Settled by Z016-F04 (every Unity Mono build reports preemptive suspend; the transition is compiled in only with hybrid or cooperative suspend) (UNSAFE-26).
- C11-F09 versus Z007-F05: whether every `GCHandle.Target` access takes a global lock. Settled by Z007-F05 (strong handles take no lock on either backend; weak ones do) (UNSAFE-23).
- A06-F15 versus A15-F05 and Z016-F04: whether a self-declared `UnmanagedCallersOnly` method can be used as a native entry point. Settled for the x64 Mono player runtime (Z016-F04 ran it); open for IL2CPP players, where only generated code exists (UNSAFE-25 Verify).
- K08-F15 versus H01-F05 and Z011-F04 (homed in compiler): whether Android IL2CPP builds have a stack protector. Settled by COMP-15 (UNSAFE-09).
- D04-F20 (citing A11-F08) versus A03-F08 and Z007-F02 (homed in compiler): whether Mono honours a self-declared `[SkipLocalsInit]`. Settled by COMP-41 for `stackalloc` on Mono x64 (UNSAFE-14).
- A16-F22 versus K08-F15: whether plain `fixed` over an array tolerates null and empty arrays. Settled by reading K08-F15's probe, which dereferences the pointer unconditionally; a probe that tests the pointer is in UNSAFE-10 Verify.
- A14-F11 (E0) on whether Mono and IL2CPP remove `HasFlag` boxing. Settled by ALLOC-31 (UNSAFE-22).
- A01-F29 (the Manual's "the scripting runtime routinely moves data around") versus D04-F01 (non-moving GC). Settled by D04-F01 (UNSAFE-27).
- Z011-F07 and D17-F04 (each left the other backend's `CharSet.Auto` unprobed). Settled by Z011-F09 (UNSAFE-29).
- fixes.md csharp-rules/write-unity-api.md L3 (audit: `Camera.main` cached since 2020.2, versus B19-F16: a native lookup per read). Settled by Z094-F05's player timings (UNSAFE-39).
- B19-F10 (combined transform setter saves one native update only at the managed level, E0 natively) versus knowledge code-hygiene.md:11. Settled by Z094-F13's player timings (UNSAFE-38).

## Dropped

None.

## Re-home

None.

## New errors

- research/findings/D04.md:206 (D04-F20 Claim): says Unity's Mono ignores a self-declared `[SkipLocalsInit]` by default, citing A11-F08; A03-F08 and Z007-F02 (homed in compiler, COMP-41) show Mono x64 drops the `stackalloc` clear. The same error in C02.md:220 is already listed by memory-layout.
- research/findings/A06.md:154 (A06-F15 Claim): says `&StaticMethod` as a `delegate* unmanaged` is not available in 6.6; a self-declared `UnmanagedCallersOnly` with `CallConvCdecl` compiles (A02-F06), il2cpp emits it as a native entry point (A15-F05, generated code) and it ran on the x64 Mono player runtime (Z016-F04).
- research/findings/D17.md:117 (D17-F11 Conditions): says a self-declared `UnmanagedCallersOnly` method "works on IL2CPP and Mono (A15-F05)"; A15-F05 is generated-code and source evidence only and asks for a player test per platform; only Mono x64 has a run (Z016-F04).
- research/findings/C06.md:197 (C06-F19 Conditions): says Mono wraps function-pointer calls "in a GC-transition wrapper" (A15-F04); Unity's Mono wrapper has no GC transition (D17-F10, Z016-F04). HANDOFF records the correction for A15-F04 itself, not for this repetition.
- research/findings/K12.md:146 (K12-F07 Conditions): prefers a short `fixed` scope on 6.6 "because GC handle access takes a global lock (C11-F09)"; Z007-F05 shows strong (`Normal`, `Pinned`) handle access takes no lock on either backend, so that reason does not hold for pinning handles.
- knowledge/measurement/memory-budgets.md:13: says native plug-in memory is untracked and invisible to Unity; plug-in allocations made through `IUnityMemoryManager` appear in the Memory Profiler's All Of Memory view (A01-F31, E1). Only plug-in memory allocated outside that interface is untracked.

## Coverage

Findings tagged interop-unsafe but homed in another topic (research/merged/homes.md; appended by merge-coverage.cjs):

- algorithms-collections: B15-F18, J15-F04, J15-F05
- allocation-gc: B14-F08, B19-F08, C02-F07, C02-F36, C11-F10, D04-F21, D20-F05, E08-F21, J15-F11, K03-F07, K04-F16, K07-F01, N01-F21, Z010-F04
- burst-jobs: A09-F15, A09-F16, B03-F14, B03-F15, B08-F11, B08-F12, B14-F02, B14-F12, B19-F24, B19-F26, G02-F02, G02-F03, N02-F19, Z059-F10
- compiler: A01-F14, A01-F15, A01-F16, A03-F08, A08-F18, A11-F07, A11-F08, A19-F10, A19-F14, C11-F11, D04-F19, D17-F14, G02-F01, H01-F02, H01-F05, K08-F10, K08-F11, Z007-F02, Z007-F03, Z162-F03, Z162-F04
- concurrency: G07-F09, G11-F17, Z055-F06, Z162-F08, Z163-F08, Z386-F05
- cpu-architecture: G11-F09, G11-F14
- csharp-general: A17-F11, C02-F20, K07-F16
- dod: B19-F13, Z795-F06
- loops: A06-F11, A08-F03, B03-F27, C06-F04, C07-F10, D04-F18, E09-F03, H01-F03, H03-F11, I15-F09, M01-F08, Z069-F03, Z118-F04
- memory-layout: A16-F21, A17-F06, A19-F09, B03-F20, C06-F14, D04-F11, E02-F06, E03-F03, G07-F04, I01-F07, I01-F15, Z799-F01
- numerics: A01-F12, B19-F15, D06-F05, E03-F22, F03-F04, F10-F02, I17-F06
- simd: B15-F11, C07-F07, C07-F13, C07-F16, C07-F17, G07-F02
- strings-serialization: B19-F04, E08-F16, F02-F02, J05-F12, J05-F20
- unity-compat: A01-F06, A01-F08, A02-F10, A02-F11, A04-F07, A05-F11, A05-F14, A06-F18, A09-F22, A10-F12, A11-F01, A11-F03, A12-F03, A13-F11, A14-F22, A17-F04, B19-F01, C02-F03, E03-F21, J09-F02, J09-F10, J09-F17, J15-F03, J15-F09, J15-F10, Z483-F12, Z483-F13, Z555-F04, Z555-F08
