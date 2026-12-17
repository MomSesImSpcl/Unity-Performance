# Merged findings: simd

Status: done (ID check passed: 103 of 103 homed IDs placed exactly once, 101 in candidate Evidence lines, 2 in Dropped, 0 in Re-home; none missing, none duplicated, no IDs homed here that belong to another topic). 32 candidates (8 hard), 8 conflicts (1 open: default x64 targets; 1 settled in shape with Arm timing open).
Inputs: findings frozen at commit 76e4fcb; homes from research/merged/homes.md (simd, 103 homed IDs, all read in full); tagged list (187 IDs) cited only; research/fixes.md cited per knowledge target; knowledge/ at origin/main 3a16532; 2026-12-12.

Reading notes: each input finding ID has exactly one home, either in one candidate's Evidence line, in Dropped or in Re-home. Rule, Conflicts, Verify and Also relevant lines may mention IDs homed elsewhere. Knowledge line numbers refer to origin/main. Scope: Unity 6000.6.11f1, Burst 2.0.0 (LLVM 21), Unity.Mathematics as shipped in the 6.6 module. One test machine exists (x86-64 Windows, i7-5930K Haswell-E, AVX2): every timing names it, and ARM64, Neon and WASM32 results are compiled output (bcl or Inspector), never timings, unless a finding says otherwise. Cited, not repeated: loop-shape vectorization rules (loops.md), float semantics (numerics.md), ISA costs and core variation (cpu-architecture.md), SoA and alignment (memory-layout.md), Burst job structure and target selection (burst-jobs merge).

## Candidates

### SIMD-01: Never use `System.Numerics.Vector<T>` for speed in Unity; audit libraries for unguarded `Vector<T>` paths
- Class: hard (performance: 3-10x slower than a scalar loop on both managed backends; build: compile error BC1090 under Burst)
- Rule: Do not write or keep `System.Numerics.Vector<T>` loops in Unity code to gain speed. Before adopting a netstandard library, search its IL or source for `Vector<T>` paths and check that each is guarded by `Vector.IsHardwareAccelerated`; an unguarded path runs the software type, so prefer the library's scalar methods or a hand loop. Move real SIMD work to Burst with Unity.Mathematics or `Unity.Burst.Intrinsics` (SIMD-04, SIMD-05). Inside Burst, `Vector<T>` does not compile at all, while `System.Numerics.Vector2/3/4` and `Matrix4x4` compile to packed code.
- Do not apply when: the code runs on CoreCLR (tools, servers), where `Vector<T>` has hardware width; a library path guarded by `IsHardwareAccelerated` falls back to its scalar code in Unity and is not slowed (J09-F05, homed in algorithms-collections).
- Backends: Mono and IL2CPP on every architecture (software type), Burst (compile error); CoreCLR not affected.
- Mechanism: both 6.6 mscorlib profiles define `Vector<T>` as a 16-byte struct over one explicit-layout field, so `Count` is 16 / sizeof(T) on every CPU (4 floats on an AVX2 machine) and is a static field set at run time; `Vector.IsHardwareAccelerated` is the IL constant false. Mono matches `Vector<T>` only from an assembly named `System.Numerics.Vectors` and IL2CPP has no mapping, so each operator loops over lanes with type tests. The vector branches in Unity's span search helpers therefore never run. Burst rejects the static initializer behind `Count` (BC1090, circular static constructor).
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono and IL2CPP x64 players, i7-5930K Haswell-E | E5, E4 | Z771-F03 | Cistern.ValueLinq 0.0.11 `Max`/`Min` and LinqFaster.SIMD 1.0.3 take unguarded `Vector<T>` paths; ns per element over 4,096 ints, Mono / IL2CPP: hand `Vector<int>` max 5.3-10.6 / 2.6-3.8, hand scalar max 0.84-1.62 / 0.56-1.07, LinqFaster `SumS`/`MaxS` 3.3-16.8; all results correct; `SumS` wraps on overflow where the scalar forms throw |
| Mono and IL2CPP (6.6 mscorlib IL, libil2cpp and Mono fork source) | E4, E1 | A06-F19 | fixed 16-byte layout, run-time `Count`, `IsHardwareAccelerated` false; no backend maps the type |
| Mono and IL2CPP (mscorlib IL) | E4, E1 | A12-F10 | five `Vector<T>` branches in `System.SpanHelpers` (behind `IndexOf`, `SequenceEqual` and string search) are dead code |
| Burst X64_SSE4 and ARMV8A (bcl) | E4 | C07-F04 | BC1090 for a `Vector<float>` add and for a bare `Count`; `Vector4 + Vector4` becomes `addps` / `fadd v.4s`; `Vector4.Transform` becomes four broadcasts with multiplies and adds |
| Burst (replacement); Mono, IL2CPP (none) | E4, E1 | D06-F06 | no variable-width equivalent; in Burst the width is a property of the compiled target, so a scalar or `float4` loop replaces the `Vector<T>` loop |

- Conflicts: A06-F19 reads Mono's intrinsic table as covering `Vector2/3/4`; D06-F01 shows only `Vector4` is marked (Conflicts 1, settled).
- Knowledge target: knowledge/span-simd-concurrency/simd.md:10 (contradicts; already in fixes.md: simd.md L10); knowledge/span-simd-concurrency/simd.md:25 (contradicts for Unity; already in fixes.md: simd.md L25); knowledge/zero-gc/library-selection-more.md:13 (contradicts for Unity; already in fixes.md).
- Verify: which class library a player AOT build resolves for `System.Numerics` under Burst (C07-F04 probed the Editor's Mono library); the managed timings on ARM64 (not run).
- Verify result (2026-12-17, class C (library part) and D (ARM64 part)): C probe to build: "Burst job": a Windows x64 Release player with a Burst job using `System.Numerics` `Vector4`, `Vector3` and `Matrix4x4` math, read the player's Burst output to see which `System.Numerics` the AOT compile resolves; changes: SIMD-01 Rule's last sentence ("compile to packed code") and Backends line; D: managed ARM64 timings need Arm hardware, and the Rule's 3-10x numbers are x64 numbers (Z771-F03, C07-F04, E5 and E4).

### SIMD-02: On Mono only `System.Numerics.Vector4` lane-wise math is SIMD, and only on x86-64; do not port Unity math to `System.Numerics` for speed
- Class: backend-specific (Mono x86-64)
- Rule: Do not rewrite UnityEngine or Unity.Mathematics code into `System.Numerics` types for managed speed. On Mono x86-64 only the `Vector4` constructor, the four arithmetic operators, `Min`, `Max`, `SquareRoot` and `Equals` become SSE instructions; reading a component, `Dot`, `Length`, `Distance`, `Transform` and per-component logic extract lanes and compute in double precision, and `Vector2`, `Vector3`, `Matrix4x4` and `Quaternion` stay scalar or call the managed operator. IL2CPP maps none of these types to SIMD, and Mono on ARM64 has no SIMD mapping. Hot geometry math belongs in Burst with Unity.Mathematics (NUMERICS-15). Do not use `Mono.Simd` either: it compiles only at the .NET Framework level, runs accelerated only on Mono x86/x64 and has no AVX path.
- Do not apply when: code that is almost only lane-wise `Vector4` chains and runs only on Mono x86-64 (Editor, Intel Mono players) may keep `Vector4` (gain unmeasured).
- Backends: Mono x86-64 (`Vector4` lane-wise only); Mono ARM64 (none, from source); IL2CPP on every architecture (none; whether MSVC or clang packs the scalar C++ was not checked).
- Mechanism: Unity's Mono fork marks only `Vector4` as a SIMD type (the line that would also mark `Vector2` and `Vector3` is commented out because the JIT handles only 16-byte SIMD types). `Vector4.Dot` becomes `dpps` only under Mono's LLVM mode, which Unity does not use, so the managed body runs with a lane extraction per field read and, because Unity starts Mono with float32 mode off, in double precision; chained horizontal results can differ in the last bits from IL2CPP and Burst (NUMERICS-19 for UnityEngine vectors). IL2CPP translates `System.Numerics` like any other IL: scalar float C++ whose operators still call an out-of-line constructor.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono x86-64 (IR dumps, run on the test machine) | E4, E1 | D06-F01 | `Vector4 +` 50 bytes with `addps`; `Vector3 +` 129 bytes with a call; `Vector2 +` 204 bytes of scalar code; `Matrix4x4 *` and `Quaternion *` call the managed operator; a `Vector4[]` loop keeps three bounds checks per iteration; `IsHardwareAccelerated` false, `Vector<float>.Count` 4 |
| Mono x86-64 (IR dumps) | E4, E1 | D06-F02 | `Dot` 220 bytes, `.X` 42 bytes, `Transform` 689 bytes of lane extraction plus double-precision math |
| IL2CPP (generated C++) | E4 | D06-F03 | inline scalar C++ plus extern constructor calls; `Vector4.Min` four compare-and-branch blocks; matrix and quaternion products extern calls with class-init checks; `IsHardwareAccelerated` an extern call |
| Mono (fork source) | E1 | A07-F19 | the intrinsic table lists `Vector2/3/4` operations and `Dot` (`dpps`); UnityEngine vectors are plain scalar structs (corrected by the Mono x86-64 row above: only `Vector4` reaches the table) |
| Mono x86/x64 (fork source, shipped DLL strings, compile probe) | E1, E4 | A04-F09 | `Mono.Simd` tables only for `Vector4f`, `Vector2d`, `Vector2l`, `Vector2ul`, SSE1 to SSE4.2, no AVX; compiles at the Framework level only, not at .NET Standard |

- Conflicts: Conflicts 1 (A07-F19 and A06-F19 against D06-F01; settled).
- Knowledge target: knowledge/compiler-runtime/runtime-compatibility.md:11 (extends: Mono x86-64 has `Vector4` lane-wise SIMD and nothing else; already a gap entry in fixes.md: runtime-compatibility.md L—); knowledge/span-simd-concurrency/INDEX.md:6 (missing condition; already in fixes.md).
- Verify: speed of Mono `Vector4` lane-wise loops against a plain four-float struct on the test machine (not timed); whether IL2CPP's C++ compiler packs the scalar `Vector4` code (generated C++ not compiled).
- Verify result (2026-12-17, class C): probe to build: "managed player" (Mono + IL2CPP Windows x64 Release): a `System.Numerics.Vector4` lane-wise loop against the same loop over a four-float struct, timed on both backends, plus the IL2CPP-generated C++ read for packed operations; changes: SIMD-02 Do not apply when "(gain unmeasured)" and the Rule sentence "IL2CPP maps none of these types to SIMD" (D06-F01, A07-F19, E4; no timing found in the findings).

### SIMD-03: Plan explicit SIMD for x86 up to AVX2 and Arm up to Neon v8.2; .NET's `Vector64` to `Vector512`, AVX-512 and newer ISAs have no Unity 6.6 route
- Class: backend-specific (every Unity backend)
- Rule: Do not plan Unity 6.6 code around `System.Runtime.Intrinsics` (`Vector64/128/256/512<T>`, the platform ISA classes), AVX-512, AVX10, SVE, APX, GFNI or carry-less multiply. Design data layouts and kernels for 128-bit vectors (4 floats) everywhere and 256-bit vectors (8 floats) only on the Burst AVX2 target, never for 16-float vectors; on AMD Zen 4 and Zen 5 Burst runs its AVX2 variant. Port the ideas, not the API: a width ladder with a scalar tail (SIMD-05); three-input boolean functions written as and, and-not and or (Burst has no `vpternlog` target; the truth-table byte comes from evaluating the expression on 0xF0, 0xCC and 0xAA, and doubles as a 256-entry lookup in scalar code); a compare followed by a select instead of a branch per lane (SIMD-16).
- Do not apply when: code that runs on CoreCLR outside Unity; a later Unity on the CoreCLR class library (libil2cpp already ships the mappings; re-check then).
- Backends: Mono, IL2CPP, Burst (x86-64, ARM64, Web); CoreCLR evidence shows only what is missing.
- Mechanism: Unity 6.6 compiles against the Mono class library, which has no `System.Runtime.Intrinsics`; libil2cpp's CoreCLR intrinsic headers are keyed to `System.Private.CoreLib`, which 6.6 does not use; Burst 2.0.0's public X86 classes stop at `Avx2`, `Fma`, `F16C`, `Bmi1` and `Bmi2`, and its internal AVX-512 feature string has no target. `Vector128<T>` is the one width shared by SSE2, AdvSIMD and Wasm SIMD128, which is why the 128-bit tier is the portable baseline.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Unity compile surface; Burst equivalents | E1, E4 | C07-F01 | `Vector128<T>` is the common baseline (16/8/4/2 lanes); `Vector64/128/256` arrived in .NET 7, `Vector512` in .NET 8; Unity 6.6 has none; Mathematics has no 8-, 16- or 64-bit integer vector types, so byte, short and long lanes come from intrinsics or auto-vectorized loops |
| IL2CPP (shipped libil2cpp headers, 6.6 reference metadata) | E1, E4 | A06-F21 | CoreCLR mappings for `Vector64` to `Vector512`, `Sse` to `Avx512*`, `AdvSimd` (1625 methods), `Sve`, Wasm `PackedSimd`, all unreachable in 6.6 |
| Burst x86-64 on AMD Zen 4 and Zen 5 | E1, E2, E4 | G11-F06 | the CPUs have AVX-512 (Zen 4 at half rate on 256-bit units, Zen 5 full width); Burst has no AVX-512 target or intrinsics class |
| CoreCLR .NET 8 (reference) | E2 | E06-F02 | `Vector512` to `Vector128` to scalar ladder (461, 38, 23, 11 ns for a span `Contains` on CoreCLR); the Unity form is the Burst AVX2, SSE, Neon, scalar ladder |
| CoreCLR .NET 9 (reference) | E2 | E07-F06 | SVE, AVX10.1, `vpternlog`, embedded masking and AVX-512 conversions; portable lessons: bitwise three-input logic and compare-then-select |

- Also relevant: COMPAT-07 (missing modern APIs, unity-compat); F05-F07 and E08-F08 (Dropped as duplicates of this candidate and SIMD-05).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:3 (missing condition: in Unity at most 8 float lanes per instruction, on the AVX2 target only; already in fixes.md: simd.md L3 as unverified, these findings back it); knowledge/span-simd-concurrency/simd.md:21 (agrees for CoreCLR; fixes.md: simd.md L21 lists the .NET 8 date of `Vector512` as unverified, C07-F01 backs it); knowledge/compiler-runtime/optimization-ladder.md:11 (missing condition: 4-16x assumes 16 lanes; already in fixes.md: optimization-ladder.md L5).
- Verify: re-check when Unity moves to the CoreCLR class library.
- Verify result (2026-12-17, class E): needs a Unity version on the CoreCLR class library, which does not exist or is installed here; Mark names the Unity release at which to re-check (SIMD-03 Do not apply when, E0).

### SIMD-04: Port `TensorPrimitives`, `Vector<T>` span kernels and LINQ aggregates to Burst as plain SoA loops with the same structure
- Class: default (backend-specific: Burst)
- Rule: When .NET code relies on `TensorPrimitives`, `System.Numerics.Tensors`, `Vector<T>` span kernels or vectorized LINQ aggregates, do not import them: they are absent from Unity 6.6, and the netstandard 2.0 Tensors build is float-only over the software `Vector<T>` (SIMD-01). Rewrite the kernel in Burst with the same shape: SoA `NativeArray<float>` inputs (LOOPS-13), a plain element-wise loop that Burst turns into a vector block loop and tail (LOOPS-10, LOOPS-12), several independent accumulators for reductions (LOOPS-14), one loop driver over an interface-constrained operator struct (`where TOp : struct, IOp`), and an expensive per-element value computed once into the destination and finished in place. For bulk copies, fills and compares use `UnsafeUtility.MemCpy`, `MemSet`, `MemCmp`, `MemClear`, `MemCpyStride` and `MemCpyReplicate`. Quaternion and matrix math in jobs goes through Unity.Mathematics (`math.mul`).
- Do not apply when: small or one-off inputs (a plain managed loop is enough); `FloatMode.Deterministic`, which disables loop vectorization (NUMERICS-13); Web, where Burst emits no SIMD (SIMD-31).
- Backends: Burst (x86-64, ARM64); Mono and IL2CPP keep only the operator-struct and compute-once forms.
- Mechanism: .NET's kernels are one shared driver plus small operator structs with scalar and vector methods; Burst inlines interface-constrained struct calls completely (B03-F17, homed in LOOPS-05) and its loop vectorizer supplies the block loop and tail per target.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| CoreCLR .NET 9 (reference); Unity class library | E2, E1 | E07-F24 | `Cosh` over 1,024 floats 7.8 to 0.62 µs, byte `HammingDistance` 485 to 16 ns on CoreCLR; the netstandard 2.0 Tensors build has only float overloads over `Vector<T>`; Unity's `Quaternion`/`Matrix4x4` are scalar C# |
| CoreCLR .NET 10 (reference); unityaot mscorlib; Burst unmeasured | E2, E4, E1, E0 | E08-F10 | one driver over operator structs; compute-once caching; SIMD int division through `double` (exact except a zero divisor and `int.MinValue / -1`); `Half` math by widening blocks to float; no `System.Half` or `TensorPrimitives` in 6.6; E0 for the Burst speed of the division and `half` forms |
| Unity 6.6 class library and CoreModule | E1, E4 | C07-F27 | `TensorPrimitives` absent; `UnsafeUtility.Mem*` routines present; LINQ vectorization in Unity not checked |

- Also relevant: E09-F15 (homed in SIMD-17) for LINQ's rare-error accumulation.
- Conflicts: none. E08-F10's int division through `double` and C07-F03's finding that `int4 / int4` compiles to four scalar divides do not disagree; which is faster is open (Verify).
- Knowledge target: knowledge/span-simd-concurrency/simd.md:25 (contradicts for Unity; already in fixes.md: simd.md L25, which cites E07-F24).
- Verify: `int4` to `double4` division against four scalar divides in Burst on the test machine (E0); whether Burst emits F16C for `math.f16tof32`/`f32tof16` on the AVX2 target (not checked).
- Verify result (2026-12-17, class A (F16C part) and C, deferred (division part)): Burst's AVX2 target compiles the half conversion to one `vcvtps2ph`/`vcvtph2ps` (B15-F20, E4, half4 conversion asm; SSE2 and SSE4 targets not checked); the `int4` to `double4` division is not in the Rule text (only the E08-F10 Evidence row and Conflicts), so a timing changes no rule (B15-F20, E08-F10, E4 and E0).

### SIMD-05: Guard every intrinsic with its own `IsXXXSupported` test, write the ladder newest to oldest with a 128-bit tier, end in plain C#, and dispatch at the Burst entry point
- Class: hard (build: BC1200 fails the build for every selected target that lacks the feature)
- Rule: In Burst, put every `Unity.Burst.Intrinsics` call, and every helper method that calls one (Z131-F06, homed in SIMD-23), inside an `if` on the matching `IsXXXSupported` property, read directly at that point. Never cache a flag in a `static readonly` field or pass it as a parameter. Order the ladder from the newest feature to the oldest, mixing x86 and Neon tests (AVX2, then SSE4.x or SSE2, then Neon v8.2, then Neon); always include a 128-bit tier below AVX2, because the default x64 targets have no AVX2; end in plain C# or Unity.Mathematics, never in another intrinsic. Keep the whole SIMD loop inside one job or `[BurstCompile]` method; do not dispatch per element through a function pointer. 64-bit forms are `_u64` methods in the same class (`Bmi1.tzcnt_u64`, `Bmi2.pext_u64`); there is no `Lzcnt` class (use `math.lzcnt`).
- Do not apply when: never for the guard. A local copy (`bool ok = Avx2.IsAvx2Supported; if (ok)`) compiled correctly on both probed targets but gains nothing.
- Backends: Burst (every target); without Burst the last branch runs (SIMD-09).
- Mechanism: the flags fold to constants per compiled target, and the compiler checks each basic block's feature needs against the enclosing tests; a field or parameter hides that fact (BC1200 on lower targets; a parameter also leaves a run-time test on AVX2). A test without `else` silently drops the work where the flag is false. Inner tests cost nothing, because each target variant keeps only its own branch; reference libraries (Highway, VCL, xsimd) dispatch once per large unit of work for the same reason, and in Burst that unit is the entry point.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A (bcl) | E4, E1 | B06-F03 | BC1200 text for five unguarded probes (AVX2 on SSE4, SSE4.1 on SSE2, Neon on x86, SSE on Arm); an unguarded SSE `else` under an AVX2 test fails on Arm |
| Burst AVX2, X64_SSE2, ARMV8A, ARMV7A_NEON32, THUMB2_NEON32 | E4, E1 | B06-F04 | one ladder compiles to a 256-bit loop, a 128-bit SSE loop and an `fadd v.4s` loop; a Neon test without `else` compiled to an empty function on 32-bit Arm |
| Burst X64_SSE4, AVX2, ARMV8A; CoreCLR (reference) | E1, E4 | C07-F03 | local copy fine; `static readonly` field BC1200 on SSE4; parameter BC1200 on SSE4 and a run-time test on AVX2; `Vector.IsHardwareAccelerated` is a constant 0 under Burst |
| Burst AVX2, X64_SSE4, ARMV8A | E4, E2 | M06-F02 | an AVX2-only method compiles to just the scalar tail on SSE4, so the ladder needs a 128-bit tier; the SSE4 and Neon tiers compile as written |
| Burst AOT; reference libraries | E1, E4 | I11-F11 | Highway, VCL and xsimd dispatch once per unit of work; Burst already compiles per target, so dispatch granularity is the entry point |
| Burst x86-64, ARM64 (module XML) | E4, E1 | D06-F07 | the 13 X86 classes; `_u64` methods instead of nested `X64` classes; no `Lzcnt` class; BMI1 and BMI2 are enabled only together (AVX2) |

- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:29 (contradicts: "dispatch on `Vector128.IsHardwareAccelerated`" and "not available" describe .NET; already in fixes.md: simd.md L29); new file knowledge/span-simd-concurrency/burst-intrinsics.md.
- Verify: whether `v128`/`v256` values passed across a `FunctionPointer` boundary are affected by target differences (not probed).
- Build pass (2026-12-12, Z793-F05, E4; folded 2026-12-17): the Rule's reason "the default x64 targets have no AVX2" is wrong: a default 6000.6.11f1 Windows x64 player ships X64_SSE2 and AVX2, no X64_SSE4 (only without a saved `BurstAotSettings_*.json`). The 128-bit tier stays required, because every x64 CPU without AVX2, SSE4.2-only ones included, runs the SSE2 variant, where SSE4.x branches fold away and the SSE2 or plain C# branch runs. Finding-level: the default-target remarks in B06-F03 and C07-F03 are wrong; their BC1200 results stand.
- Verify result (2026-12-17, class C, deferred): no rule change: the Rule already keeps the SIMD loop inside one job or method and forbids per-element function-pointer dispatch, and the Manual's function-pointer page has no `v128`/`v256` ABI text; candidate text wrong: the Rule's reason "the default x64 targets have no AVX2" (Z793-F05, E4) (Manual burst/csharp-function-pointers.html of 6000.6.11f1, E1; Z793-F05, E4).

### SIMD-06: Treat `IsXXXSupported` as a property of the selected Burst target, and make the lowest shipped target correct and acceptable
- Class: backend-specific (Burst AOT)
- Rule: Read each `IsXXXSupported` as a fact about the Burst AOT target being compiled, not about the CPU that runs the player. A wider branch exists in a player only if its target is selected in Burst AOT Settings (B06-F15, homed in burst-jobs); raising the minimum target raises the minimum CPU. Write vector code that is correct and fast enough on the lowest target you ship (SSE2 or SSE4 on x64 desktop, ARMV8A Neon on ARM64) and add wider tiers under `IsXXXSupported`. An AVX (not AVX2) target has no FMA, and the default ARMV8A target has no dot-product, crypto, RDMA or half-float paths (SIMD-07). Mono and IL2CPP user code has no per-ISA path at all (COMP-16 for IL2CPP's baseline).
- Do not apply when: platforms whose Burst target is fixed (SIMD-07: iOS and the macOS Apple-silicon slice).
- Backends: Burst (x86-64, ARM64, 32-bit Arm, WASM32); Mono and IL2CPP have no ISA-specific path.
- Mechanism: an AOT compiler cannot know the player's CPU, so Burst compiles one variant per selected target and the player picks one at load time on Windows, macOS, Linux and Android; within a variant every flag is a constant and untaken branches disappear.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst X64_SSE2, X64_SSE4, AVX, AVX2, ARMV8A, ARMV8A_HALFFP, ARMV9A, ARMV7A_NEON32, THUMB2_NEON32, WASM32 (bcl) | E4, E1 | B06-F02 | the whole flag probe folds to one constant per target: SSE2 (Sse, Sse2), SSE4 (up to Sse42 and Popcnt), AVX (plus Avx, no Fma), AVX2 (all 13 x86 flags), ARMV8A (Neon only), HALFFP and ARMV9A (Neon, v8.2, Crypto, DotProd, RDMA, HalfFP), 32-bit Arm (both probed Neon flags false), WASM32 (none) |
| CoreCLR AOT (reference); Burst, IL2CPP, Mono | E1 | C11-F13 | crossgen2 assumes a baseline (x86-64-v2) and re-JITs above it; Unity has no re-JIT, so the ISA path is the Burst target list |

- Conflicts: default x64 AOT targets SSE2 plus SSE4 (Manual; B15-F05, homed in burst-jobs) against SSE2 plus AVX2 (Z059-F06, homed in burst-jobs): open (Conflicts 6).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:3 (missing condition: instruction sets per selected target; already in fixes.md: burst.md L3 "ARM NEON" with no findings, B06-F02 backs it); new file knowledge/span-simd-concurrency/burst-intrinsics.md.
- Verify: the default x64 target list of a 6.6 player build (read the built player's Burst target list); which target the Editor JIT compiles for on the test machine (not probed).
- Build pass (2026-12-12, Z793-F05, E4; folded 2026-12-17): Conflicts settled and Verify item 1 answered: a default 6000.6.11f1 Windows x64 player ships X64_SSE2 and AVX2, no X64_SSE4 (only without a saved `BurstAotSettings_*.json`), so with defaults the lowest shipped x64 target is SSE2 and only AVX2 CPUs take `IsAvx2Supported` branches. Finding-level: C11-F13's default-target remark is wrong. Which target the Editor JIT compiles for stays open (fixes.md: jobs-burst-dots/burst.md L3 fourth entry).
- Timing pass T4 (2026-12-17, Z793-F10, E5, i7-5930K): first timing of the lowest shipped x64 target. An SSE2-only Mono player (SSE2 code on the AVX2 CPU, forced through Burst AOT Settings) ran Burst SoA loops 1.6-2.0x slower than the AVX2 variant in L2, 1.1-1.4x in L3 and 1.0-1.2x in DRAM; the records, a 24-byte struct and `float4` blocks ran at the same speed in both (0.89-1.06x), and `fixed float[8]` blocks were slower only in the one L1-sized case (1.7x); with 1 to 6 parallel jobs SSE2 ran at 0.93-1.10x AVX2 in DRAM. So under the default targets the SSE2 tier costs up to 2x only for cache-resident vectorized loops, and profiling on an AVX2 machine overstates those loops by up to 2x for players on CPUs without AVX2. This times SSE2 instructions on Haswell's caches and memory, not a CPU without AVX2; X64_SSE4 and AVX not timed.
- Verify result (2026-12-17, class A (target list) and C (Editor target)): a default 6000.6.11f1 Windows x64 player ships X64_SSE2 and AVX2, no X64_SSE4 (Z793-F05, E4); class C: probe to build: "Editor-only": a Burst job in the Editor that logs `Avx2.IsAvx2Supported`, `Sse4_2.IsSse42Supported`, `Fma.IsFmaSupported` and `F16C.IsF16CSupported` on the test machine; changes: SIMD-06 Rule (add an Editor sentence) and SIMD-32 Rule "no option forces a lower target in the Editor" (Z793-F05, E4; Editor part E0).

### SIMD-07: Choose Arm64 Burst targets knowing which Neon extensions each platform slice gets
- Class: backend-specific (Burst ARM64)
- Rule: Neon v8.2 extension intrinsics (dot product, AES/SHA crypto, CRC32, RDM, FP16) compile only for ARMV8A_AARCH64_HALFFP or ARMV9A; on the default ARMV8A target they are BC1200 even inside `IsNeonSupported`. Guard each under its own property (`IsNeonDotProdSupported`, `IsNeonCryptoSupported`, `IsNeonRDMASupported`) and keep a base-Neon or C# path. On Android, tick ARMV8A_AARCH64_HALFFP in Burst AOT Settings to ship the extension path (the player picks it at load time on cores that have the features). iOS, tvOS, visionOS, the arm64 simulators, Windows ARM64, Linux ARM64 and UWP ARM64 are fixed at ARMV8A, so the extension path never runs there, even on Apple cores that have the features. The macOS Apple-silicon slice is fixed at HALFFP: the extension path always runs there and the ARMV8A fallback is dead code, so a Burst result from a Mac does not carry over to an iPhone. A plain C# `sbyte`/`byte` dot-product loop with an `int` accumulator already becomes `sdot`/`udot` on HALFFP without intrinsics.
- Do not apply when: x86 targets; 32-bit Arm, which has no Neon intrinsics (SIMD-06).
- Backends: Burst ARM64 (Android selectable; Apple, Windows, Linux and UWP slices fixed).
- Mechanism: on Arm all v8.2 properties map to one feature level (ARM_AARCH64_ADVSIMD_HALFFP, CRC32 included), so any true v8.2 property satisfies the checker; Burst builds one library per Arm slice and chooses between libraries at load time only where a platform lists several targets (Android). LLVM's loop vectorizer recognizes the widening 8-bit multiply-accumulate as a partial reduction and lowers it to `sdot` when the target has the dot-product feature.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst ARMV8A, ARMV8A_HALFFP, ARMV9A (bcl); 6.6 Manual target table | E4, E1 | G14-F02 | BC1200 texts unguarded and under `IsNeonSupported` on ARMV8A; every variant compiles on HALFFP; `vaddq_f16` hit internal error BC0102 in standalone bcl (E0 for FP16 vector intrinsics) |
| Burst macOS arm64, iOS, tvOS, visionOS, Windows, Linux and UWP ARM64 slices (UnityEditor.BurstModule IL; bcl) | E4, E1 | G14-F09 | target level fixed per slice; on macOS HALFFP all six Neon flags fold to true, `vdotq_s32` is `sdot`, `__crc32w` one `crc32w`, `Interlocked.Add` one `ldaddal` |
| Burst ARMV8A against ARMV8A_HALFFP (bcl) | E4 | G14-F05 | byte dot-product loop: two `sdot` per 32 bytes on HALFFP against 12 widening vector instructions on ARMV8A; instruction counts only |

- Also relevant: B06-F09 (homed in burst-jobs) for LSE atomics on HALFFP; G14-F10 (homed in NUMERICS-41) for FP16 vector intrinsics on the macOS slice.
- Conflicts: G14-F02 left the macOS Apple-silicon level open; G14-F09 settles it (Conflicts 2, settled).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:3 (missing condition: which Arm extensions each platform slice gets; already in fixes.md: burst.md L3 "ARM NEON" with no findings, these back it); new file knowledge/span-simd-concurrency/burst-intrinsics.md.
- Verify: the `sdot` loop against the ARMV8A loop on Arm hardware (none available; instruction counts only); whether FP16 vector intrinsics also fail in Editor and player builds; the Editor's JIT target on an Apple-silicon Mac; the x64 slice of a universal macOS build under Rosetta 2.
- Verify result (2026-12-17, class A (compiler side of the FP16 part) and D (hardware parts)): the FP16 vector failure is the compiler's lookup of the `f16` type in the Editor's own assembly set, so the compile side holds for Editor and player builds (G14-F10, E4; no actual Android or Apple build run); D: the `sdot` loop against ARMV8A timing, the Editor's JIT target on an Apple-silicon Mac and the x64 slice of a universal macOS build under Rosetta 2 need Apple or Arm hardware, and the rule states the limit (instruction counts only) (G14-F05, G14-F09, G14-F10, E4).

### SIMD-08: Do not enable the experimental ARMV9A target in projects that use Neon crypto intrinsics; expect no width gain from SVE on phones
- Class: hard (build: internal compiler error); benchmark-dependent (SVE gain)
- Rule: Do not tick ARMV9A in Burst AOT Settings for a project that calls Neon AES intrinsics (`vaeseq_u8` and related): `IsNeonCryptoSupported` folds to true on ARMV9A, yet the backend cannot select the instruction and compilation fails. Keep ARMV8A_AARCH64_HALFFP as the highest Android Arm target unless a profile on real Armv9 hardware shows a gain: ARMV9A auto-vectorizes with scalable SVE registers, but LLVM tunes every mobile SVE2 core it knows for 128-bit vectors, the Neon width.
- Do not apply when: no crypto intrinsics are used and a profile on Armv9 hardware shows a gain.
- Backends: Burst ARMV9A (Android only; marked experimental in the 6.6 Manual).
- Mechanism: LLVM's Armv9-A feature model leaves out the optional AES/SHA features, while Burst's ARMV9A target (HALFFP plus SVE2) advertises crypto to C#. SVE loops compute the vector trip count at run time (a `udiv` in the preheader) and keep a scalar remainder loop, with no predicated tail.
- Evidence: Burst ARMV8A and ARMV9A (bcl), E4, E1 G14-F03 (the same float loop as a Neon loop on ARMV8A and an SVE `ldr z`/`fadd z.s` loop on ARMV9A; "Cannot select: intrinsic %llvm.aarch64.crypto.aese" on ARMV9A; the same call compiles on HALFFP).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/burst.md:3 (missing: ARMV9A is experimental and fails on crypto intrinsics); new file knowledge/span-simd-concurrency/burst-intrinsics.md.
- Verify: SVE against Neon speed on Armv9 phones (no hardware); whether the crypto failure also occurs in Editor and player builds and in later Burst versions (seen in standalone bcl). This compiler failure is not among HANDOFF's open decisions and may deserve an upstream bug report (Mark's decision).
- Verify result (2026-12-17, class D (SVE speed), A (crypto failure in Editor and player builds) and E (upstream report)): D: SVE against Neon speed needs Armv9 phones; the rule states the limit; A: the ARMV9A crypto failure was seen in bcl with the Editor's own assembly set, the set an Editor or player build gives the compiler (G14-F03, G14-F10, E4); E: Mark decides whether to file an upstream Burst bug for the ARMV9A crypto failure, and a later Burst version cannot be tried (Burst is built in to 6.6) (G14-F03, E4).

### SIMD-09: Without Burst every `IsXXXSupported` is false: keep intrinsics off managed hot paths and make the fallback portable C#
- Class: hard (correctness: Neon intrinsics and double-precision FMA throw in managed code)
- Rule: Expect the last ladder branch to run whenever Burst does not compile the code: Burst disabled in the Editor, a job whose Burst compilation failed and runs managed, code called from ordinary C#, and Mono or IL2CPP code outside Burst. There every `IsXXXSupported` is false, x86 intrinsics run slow C# reference code meant for debugging, every Neon intrinsic throws `NotImplementedException`, and `Fma.fmadd_pd` throws. Never call an intrinsic outside its guard, never use intrinsics in code that also runs as ordinary managed code on a hot path, and test the fallback separately (SIMD-32).
- Do not apply when: never (no exception found).
- Backends: Mono, IL2CPP and any non-Burst execution; every architecture.
- Mechanism: the C# bodies exist only so code type-checks and can be stepped in a managed debugger; Burst replaces every call and never runs them. In the module IL the SSE to AVX2 and Neon getters are `ldc.i4.0; ret`, `Sse.add_ps` adds four fields one by one, `Avx.mm256_add_ps` calls `add_ps` on both halves, and `Popcnt.popcnt_u32` loops over bits.
- Evidence: Mono and IL2CPP (UnityEngine.BurstModule 6000.6.11f1 IL; Manual processors page), E4, E1 B06-F05.
- Also relevant: B01-F14 (homed in burst-jobs) for the ways to switch Burst off.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:29 (contradicts: Burst intrinsics compile everywhere and accelerate only under Burst; already in fixes.md: simd.md L29); knowledge/compiler-runtime/runtime-compatibility.md:10 (already in fixes.md: runtime-compatibility.md L10).
- Verify: speed of the x86 reference code under Mono and IL2CPP (not measured; it is meant for debugging only).
- Verify result (2026-12-17, class C, deferred): no rule change: the Rule already says never to run the reference code on a hot path, and its speed would only rate a debugging path (SIMD-09 Mechanism, E0).

### SIMD-10: Give intrinsic immediates as literals or `const`, use register-count forms for run-time counts, and keep non-inlined calls out of vector loops
- Class: hard (build: BC1304 for every target that keeps the branch)
- Rule: Give every immediate operand of a Burst intrinsic (shift-by-immediate, shuffle and blend controls, Neon `_n` shifts) as a literal or a C# `const`. A `static readonly int` field and the parameter of an `[AggressiveInlining]` helper called with a literal are both rejected (BC1304), because the check runs before inlining. For a run-time shift count use the register-count forms (`Sse2.sll_epi32(v, countVector)`, Neon `vshlq_s32` with a per-lane shift vector); for a run-time shuffle use `Ssse3.shuffle_epi8` or `Neon.vqtbl1q_u8` with an index vector (SIMD-22) or a hand-written `switch`. Like BC1200, BC1304 appears only when a build includes a target that keeps the branch, so compile every shipped target (SIMD-32). Keep non-inlined calls (function pointers, `NoInlining` helpers, logging) out of `float4` and intrinsic inner loops: vector values live across a call are spilled and reloaded (LOOPS-25).
- Do not apply when: calls that inline; code compiled by CoreCLR, where a non-constant immediate is legal (expanded to a jump table, slow).
- Backends: Burst x86-64 (every level) and ARM64.
- Mechanism: x86 and Neon encode these operands in the instruction, and shuffles and blends have no register form; CoreCLR expands a switch over all immediate values, Burst does not. The platform ABIs keep vector registers mostly caller-saved (x64: the upper halves of 256-bit registers; ARM64: the upper part of 128-bit registers), so the caller pays the spill.
- Evidence: Burst X64_SSE2, X64_SSE4, ARMV8A (bcl), E1, E4 Z092-F01 (BC1304 for `slli_epi32`, `shuffle_ps`, `blend_ps` and `vshlq_n_s32` with a run-time `int`; literal and `const` accepted; `sll_epi32` with a count vector compiled to `pslld xmm1, xmm0`; dead branches not checked); CoreCLR design doc and platform ABIs, E1, with E0 for Burst codegen, C10-F12 (vector values live across a call are spilled).
- Conflicts: none (C10-F12 left open whether Burst rejects non-constant immediates; Z092-F01 probed it: BC1304).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:11 (missing condition: a function pointer call per element inside a vector loop spills vectors and cannot inline; fixes.md: burst.md L11 does not cover this); new file knowledge/span-simd-concurrency/burst-intrinsics.md.
- Verify: the spill around a non-inlined call in a Burst `float4` loop (C10-F12 is E0 for Burst; read it in the Inspector).
- Verify result (2026-12-17, class C, deferred): no rule change: the Rule already says to keep non-inlined calls out of vector loops; the spill is only read from the Inspector to confirm it (C10-F12, E0).

### SIMD-11: Use intrinsics only where Unity.Mathematics or the loop vectorizer cannot express the operation, and know the surface and its gaps
- Class: default (backend-specific: Burst)
- Rule: Reach for `Unity.Burst.Intrinsics` only for operations that neither Unity.Mathematics nor the loop vectorizer produce: movemask, byte shuffles and table lookups, saturating or widening arithmetic, CRC, AES. The 6.6 surface: X86 `Sse`, `Sse2`, `Sse3`, `Ssse3`, `Sse4_1`, `Sse4_2`, `Popcnt`, `Avx`, `Avx2`, `Fma`, `F16C`, `Bmi1`, `Bmi2` (no AVX-512, no carry-less multiply); `Arm.Neon` for Armv8.0 to v8.2 on ARM64 only, with loads and stores limited to `vld1[q]`/`vst1[q]` (no structured, lane, duplicate or multi-register forms), table lookups limited to one register, and no polynomial, `vreinterpret*` or Armv8.3+ intrinsics; `Common`; typeless `v64` (Arm), `v128` and `v256`; no public per-method target attribute. Names: Intel names without `_mm` (256-bit forms keep `mm256_`), ACLE names for Neon, CRC32 as `__crc32b/h/w/d` with two underscores. Because the vectors are typeless, an integer intrinsic on a float vector compiles silently: keep the element type in variable names or wrapper structs. Convert `float4`/`int4` to and from `v128` by reinterpretation (`UnsafeUtility.As<float4, v128>(ref x)` or a pointer cast), which adds no moves. For missing Neon forms: de-interleave with `vld1q` plus `vuzp1q`/`vuzp2q` or `vqtbl1q`, or let a loop over plain-field structs auto-vectorize (SIMD-29); broadcast with `vdupq_n_*`; chain `tbl` and `tbx` for 32- to 64-byte tables (SIMD-22); compute CRC32 with `__crc32*`; drop `vreinterpretq_*` casts when porting.
- Do not apply when: Mathematics or a plain loop already produces the wanted instruction (check in the Inspector, SIMD-12).
- Backends: Burst x86-64 (SSE2 to AVX2) and ARM64.
- Mechanism: intrinsics are static C# methods that the Burst frontend recognizes by name and replaces with LLVM intrinsics or IR; one union-like struct per width replaces the C type system, so intrinsics whose C signature needs a tuple or polynomial type were left out.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst x86-64 and ARM64 (module metadata and XML; Manual) | E4, E1 | B06-F01 | public method counts per class (`Sse2` 194, `Avx2` 198, `Arm.Neon` 2701, `Common` 11); lane fields of `v64`/`v128`/`v256`; `v128x2..x4` used by no method; no AVX-512 class; `BurstTargetCpuAttribute` internal; `X86.MXCSR` public |
| Burst ARM64 (ACLE list against module XML; DLL string scan) | E4, E1 | G14-F01 | 2,347 of 3,031 basic ACLE intrinsics present; the 684 missing are mostly load/store forms, multi-register tables and pair-returning permutes; AES, SHA-1, SHA-256, CRC32, RDM, FP16 and dot product present |
| Burst x86 and ARM64 (Manual; metadata; X64_SSE4 probe) | E1, E4 | B06-F08 | naming rules; typeless vectors with no type checks; `v128` has only constructors; a `float4` round trip around `floor_ps` compiles to load, `roundps`, store |

- Also relevant: I08-F03 (homed in SIMD-28) for the missing carry-less multiply.
- Conflicts: G14-F08 (homed in SIMD-19) says Burst has no Neon store intrinsic; G14-F01 lists `vst1_u8` (Conflicts 3, settled: outdated).
- Knowledge target: knowledge/span-simd-concurrency/simd.md:27 (contradicts for Unity: Route B covers only .NET intrinsics; already in fixes.md: simd.md L29); knowledge/jobs-burst-dots/burst.md (gap: intrinsics; fixes.md: burst.md L— item 4 lists them as unverified, these findings back it); new file knowledge/span-simd-concurrency/burst-intrinsics.md.
- Verify: none beyond SIMD-07 (FP16 vector intrinsics).
- Verify result (2026-12-17, class A): closed by SIMD-07's result line: FP16 vector intrinsics fail to compile on every slice where `IsNeonHalfFPSupported` is true (G14-F10, E4).

### SIMD-12: Read hot intrinsic code per shipped target in the Inspector, and never call `mm256_zeroupper` by hand
- Class: default (backend-specific: Burst)
- Rule: Check hot intrinsic code in the Burst Inspector or `bcl --dump=Asm` for each shipped target instead of assuming one instruction per call: LLVM re-selects instructions (`movehl_ps` plus `add_ps` became `vshufpd` plus `vaddps`; `shuffle_ps(x, x, 1)` became `vmovshdup`), emits SSE intrinsics in VEX form on AVX2 and inserts `vzeroupper` after 256-bit code itself (CPU-02). Never call `Avx.mm256_zeroupper()` in Burst: on Windows x64 it makes the function save and restore all ten callee-saved XMM registers. Float-domain and integer-domain intrinsics mix freely on typeless vectors (`movemask_ps` takes an integer compare result without a cast), and LLVM already picks float-domain forms for Mathematics code. When porting .NET SIMD advice, "prefer `ref` plus `Unsafe.Add` over `fixed`" does not apply: Unity's GC does not move objects and Burst works on unmanaged pointers.
- Do not apply when: hand-written assembly or native plug-ins, where an explicit `vzeroupper` is the author's job (CPU-02).
- Backends: Burst x86-64 (SSE4 and AVX2 shown); Neon lowering checked only in the probes of SIMD-05 and SIMD-19.
- Mechanism: Burst maps each intrinsic to LLVM IR or an LLVM target intrinsic, then the normal LLVM pipeline combines, re-selects and schedules. LLVM models an explicit `vzeroupper` as clobbering all vector registers, so the Windows x64 convention forces saves of xmm6 to xmm15; the automatic insertion pass runs after register allocation and costs nothing.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst X64_SSE4 and AVX2 (bcl) | E4, E1 | B06-F06 | one instruction per call in the lane-packing pattern on SSE4 (`cmpltps`, `movmskps`, `pshufb`, `movdqu`, `popcnt`); re-selection, VEX forms and `vzeroupper` on AVX2; the Manual's example passes the data instead of the compare result to `movemask_ps` |
| Burst AVX2, Windows platform (bcl) | E4 | G07-F02 | an explicit `mm256_zeroupper` adds a 160-byte frame with ten `vmovaps` saves and restores |
| Burst, Mono, IL2CPP | E4, E5, E1 | M06-F06 | `movemask_ps` on untyped integer vectors; `math.any` on an `int4` compare is `movmskps` plus `test` on SSE4 and `vtestps` on AVX2; the "C++ compilers do not vectorize this early-exit loop" claim holds for Burst; the `ref` loop was 15% slower than `fixed` on Mono on the test machine (M06-F05 (homed in LOOPS-18)) |

- Also relevant: G07-F01 (homed in CPU-02).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/burst.md:10 (extends: read the Inspector per shipped target, not once; fixes.md: burst.md L10 adds `Loop.ExpectVectorized`, not this).
- Verify: whether the explicit `vzeroupper` saves also appear on System V platforms (Linux, macOS; expected not, not probed).
- Verify result (2026-12-17, class D): hardware-limited (Linux and macOS x64, System V ABI; no such machine here); the rule states the Windows x64 effect only (SIMD-12 Rule, E0).

### SIMD-13: Port .NET `Vector128` code to Unity.Mathematics and Burst forms: broadcasts, pointer or reinterpret loads, constant swizzles, mask compares
- Class: default (backend-specific: Burst)
- Rule: When porting `Vector128<T>` code into Burst, map each operation group:
  - Creation: assigning a scalar to a `float4` broadcasts it (one `shufps` on SSE4, one `dup` on ARMv8); use per-component constructors and `float4.zero`; `new v128(x)` broadcasts too. Mathematics has no constructor with undefined upper lanes; never rely on undefined lanes in intrinsic code either.
  - Loads and stores: `NativeArray<T>.ReinterpretLoad<U>`/`ReinterpretStore<U>`, `Reinterpret<U>` views, pointer casts such as `*(float4*)(p + i)`, or `Sse.loadu_ps`/`Neon.vld1q_f32`; a `float4*` load compiles to the same unaligned move as `loadu_ps`. Index from the container's start pointer with an `int` index instead of advancing pointers.
  - Shuffles: swizzles (`v.wzyx`) and `math.shuffle` cover constant shuffles; Mathematics has no variable-index shuffle, so use `Ssse3.shuffle_epi8` or `Neon.vqtbl1q_u8` (SIMD-22). `Avx2.mm256_shuffle_epi8` works per 128-bit half; `Avx2.mm256_permutevar8x32_ps` crosses halves (SIMD-15).
  - Compares and selects: comparisons return `bool4`; `math.all`/`math.any` are the bool-returning forms; `math.select(falseValue, trueValue, mask)` is the lane-wise select with the argument order reversed against `ConditionalSelect(mask, a, b)`; a bit-level select is `(a & m) | (b & ~m)` on `int4`/`uint4`, `Sse4_1.blendv_ps` or `Neon.vbslq_f32`. NaN rules differ between `math.max`, `Math.Max` and a ternary (NUMERICS-08).
- Do not apply when: the loop is plain element-wise code over SoA arrays, which Burst vectorizes without explicit vectors (LOOPS-09, LOOPS-13).
- Backends: Burst (x86-64, ARM64); CoreCLR evidence for the source API.
- Mechanism: Burst has no generic `Vector128<T>`; `float4`/`int4`/`uint4`/`bool4` are its 128-bit types and `v128`/`v256` carry everything Mathematics lacks.
- Evidence: CoreCLR source and Burst probes, E1, E4: C07-F13 (`float4*` load, add, store compiled to `movups`, `addps`, `movups` on SSE4, with the second load folded into `vaddps` on AVX2, identical to the `loadu_ps` version), C07-F19 (broadcast probe), C07-F22 (select and compare mapping, module XML), C07-F26 (swizzles, 60 `math.shuffle` overloads, shuffle intrinsics present).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:5 (missing: Route A gives no Unity mapping for `Vector128` code); new file knowledge/span-simd-concurrency/burst-intrinsics.md.
- Verify: none.

### SIMD-14: When porting vector code, check comparison results, shift signedness, precedence, conversion against reinterpretation, narrowing saturation and element types
- Class: hard (correctness: each trap compiles and gives wrong results)
- Rule:
  - Mathematics comparison operators are component-wise: `int4 == int4` is a `bool4`, not "all lanes equal" as `Vector128 ==` is; reduce with `math.all` or `math.any`.
  - `>>` is arithmetic on `int4` and logical on `uint4`: choose the vector type for the shift you need. C# 9 has no `>>>` (CS8773).
  - `a & b == c` parses as `a & (b == c)`: it fails to compile for `int4` (CS0019) but compiles silently when every operand is `bool4`; parenthesize.
  - Casts convert values (`(int4)f`, `(float4)i`); `math.asint`/`asuint`/`asfloat` reinterpret bits. Mathematics has no 64-bit integer vectors: use `Sse2`/`Neon` conversions or scalar loops (NUMERICS-03 for scalar conversion rules).
  - Narrowing differs: x86 packs (`Sse2.packus_epi16`, `packs_epi16`) saturate, Neon `vmovn` truncates and `vqmovn` saturates, and .NET's `Vector128.Narrow` truncates (300 becomes 44, a saturating pack gives 255). A truncating narrow on x86 needs a mask first. Pick the instruction that matches the scalar code's overflow behaviour. Widen with `Sse4_1.cvtepu8_epi16` or `Neon.vmovl_u8`; the auto-vectorizer widens by itself.
  - `char` and `bool` are not vector element types: in Burst `char` works only as a 16-bit integer and `bool` is one byte. Reinterpret them as same-size integers (`UnsafeUtility.As`, `NativeArray<T>.Reinterpret<U>()`, pointer casts) and keep results well-formed (`bool` 0 or 1, valid UTF-16) before writing them back.
- Do not apply when: never (no exception found).
- Backends: Burst; the type facts (`bool4`, shift signedness, C# 9 operators) hold on every backend.
- Mechanism: Mathematics follows per-component C# semantics; x86 has only saturating packs; reinterpretation changes the type, not the bits.
- Evidence: CoreCLR source and Unity compile or Burst probes, E1, E4: C07-F20 (CS8773, CS0029, CS0019 with Unity's Roslyn at `-langversion:9.0`; signedness of `>>`), C07-F24 (conversion and reinterpretation API present; out-of-range behaviour not probed), C07-F25 (narrowing semantics; the auto-vectorizer emitted `pmovzxbd`), C07-F17 (reinterpretation rules; `char` and `bool` in Burst).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:5 (missing: porting traps); knowledge/memory-layout/struct-layout.md:20 (extends: the Burst reinterpretation forms).
- Verify: out-of-range float-to-int vector conversion per target (C07-F24, not probed).
- Verify result (2026-12-17, class C, deferred (x64 run) and D (ARM64 run)): no rule change: the Rule states no out-of-range behaviour; the ISA results are known (x86 `cvttps2dq` gives 0x80000000, Arm `fcvtzs` saturates and gives 0 for NaN, D06-F12) and scalar casts are NUMERICS-02's rule; a Burst run per target would add only a note, and the Arm half needs Arm hardware (C07-F24, D06-F12, NUMERICS-02, E1).

### SIMD-15: Pick the vector width and element type by target and data: 128-bit `float4` everywhere, 256-bit only from AVX2 loops or `v256`, float over double, `float4` against `float3` by bandwidth
- Class: default; benchmark-dependent (wider paths and `float3` against `float4`)
- Rule: `float4` and `int4` are 128-bit on every target, and Mathematics has no 8-wide float type. 256-bit work comes only from auto-vectorized scalar loops over SoA data on the AVX2 target (B01-F11, homed in burst-jobs) or from `v256` intrinsics under `IsAvx2Supported`. Add a wider path only when its target is selected, the data is large and a benchmark on the shipped targets shows a gain. On x86 a 256-bit vector behaves as two 128-bit halves: element-wise operations are unaffected, but shuffles and horizontal operations work per half, and crossing halves needs `mm256_permutevar8x32_ps` or a 64-bit-lane permute (cost per core in CPU-06). Arm64 has no 256-bit vectors. Prefer float to double in vector code: twice the lanes per instruction. For a 3-component vector, padding to `float4` removes inserts and per-lane stores but moves a third more bytes; for large streamed arrays store x, y and z as separate arrays (LOOPS-13, LAYOUT-14), which vectorizes at full width without padding; keep `float4` for register-resident and compute-heavy math. Burst's `float4*` loads are unaligned moves, so a misaligned pointer costs at most a split load and never faults (LAYOUT-17).
- Do not apply when: the loop is memory-bound and the data already fits a narrower layout (measure before widening).
- Backends: Burst (x86-64 SSE2 to AVX2, ARM64); Mono and IL2CPP have no vector width to choose.
- Mechanism: AVX and AVX2 were defined as two SSE lanes; cross-lane permutes are separate, slower instructions. A padded element adds 4 bytes to every streamed array, and when bandwidth limits a loop, bytes moved decide the time, not instructions.
- Evidence: CoreCLR source plus Burst module and probes, E1, E4, C07-F02 (per-half semantics of `HorizontalAdd` and `Avx2.Shuffle`; Burst API presence; default x64 loops are 128-bit); Burst 1.0 in Unity 2019.1, macOS IL2CPP player on an unnamed desktop CPU, E3, K07-F07 (`float3` 8 against `float4` 4 instructions per element for an add, 13 against 9 for a dot product, yet `float3` faster when memory-bound: add 26,800 against 31,180 ticks; `float4` ahead by 0.4-1% at 100 operations per element); course plus Burst probe, E2, E4, I16-F09 (float twice the work of double per instruction; Burst `float4*` loads compiled to `movups`/`vmovups`).
- Also relevant: I01-F25 (homed in SIMD-30) for `float4` kernels reaching at most half of AVX2 peak.
- Conflicts: none (K07-F07's timings are Burst 1.0 era; its 6.6 instruction counts match B15-F14, homed in LOOPS-13).
- Knowledge target: knowledge/memory-layout/aos-to-soa.md:16 (agrees: SoA is the prerequisite; already in fixes.md: aos-to-soa.md L16); knowledge/span-simd-concurrency/simd.md:3 (missing condition; already in fixes.md: simd.md L3).
- Verify: `float3` against `float4` streamed loops on 6.6 Burst on the test machine (K07-F07 is E3, 2019, CPU not named); split-load cost of misaligned `float4*` loads on Haswell-E (not measured).
- Build pass (2026-12-12, Z793-F05, Z793-F06, E4; folded 2026-12-17): default 6000.6.11f1 x64 players include the AVX2 target (X64_SSE2 plus AVX2, no X64_SSE4; Z793-F05), so the Evidence's "default x64 loops are 128-bit" (C07-F02) is wrong on AVX2 CPUs and holds only for the SSE2 variant. Burst asm (Z793-F06, no timing): `fixed float[8]` blocks per field are a second source of 256-bit work (unrolled and SLP-vectorized to one ymm op per field on AVX2), while `float4` blocks stay 128-bit on AVX2 and AoS `float3` never vectorizes across elements on any target (fixes.md: memory-layout/aos-to-soa.md L—).
- Timing pass T4 (2026-12-17, Z793-F10, E5, i7-5930K): agrees: the 256-bit gain shows only where the loop is not memory-bound. Burst SoA loops ran 1.6-2.0x faster on the AVX2 variant than on X64_SSE2 in L2, 1.1-1.4x in L3 and 1.0-1.2x in DRAM, and 0.93-1.10x with 1 to 6 parallel jobs in DRAM; `float4` blocks, 128-bit on both, ran at the same speed (0.89-1.06x), and `fixed float[8]` blocks gained only in the one L1-sized case (1.7x). On SSE2 both block layouts beat SoA for the full update in L2 (0.69 and 0.70 against 0.74 ns).
- Verify result (2026-12-17, class A (`float3` against `float4` by layout) and C, deferred (packed `float3[]` against padded `float4[]` stream, split loads)): on 6.6 Burst on the i7-5930K a 24-byte `float3` AoS struct costs 1.62, 1.78 and 2.65 ns per particle against 0.69, 1.09 and 2.23 ns for `float4` blocks in L2, L3 and DRAM, and SoA beats both (0.45, 0.85, 1.85), so Conflicts 8's settlement (4-wide for compute, SoA for streams) holds on 6.6; the Rule already sends streamed arrays to SoA and says a misaligned load costs at most a split load, so the remaining probes change no rule (Z793-F07, E5).

### SIMD-16: Keep lane logic branch-free: select per lane, test whole masks with `any`/`all`, keep masks in registers, branch only when lanes usually agree
- Class: default (backend-specific: Burst)
- Rule: Select per lane with `math.select(a, b, cond)` or a per-component ternary; both compile to the same branch-free code. Keep masks as comparison results in registers; do not store `bool4` fields in hot data, because a stored `bool4` (one byte per lane) must be widened back into a lane mask before every use. Test a whole mask with `math.any`/`math.all`; the portable `!math.any((a & m) != 0u)` already becomes `ptest` on SSE4/AVX2 and `cmtst` plus `umaxv` on ARMv8, so no intrinsic is needed. Wrap an expensive masked block in `if (math.any(mask))` only when lanes usually agree (all on or all off); when they often disagree, compute both sides and select (LOOPS-11). Keep values that are the same for every lane scalar; compute in 32-bit lanes and narrow only for storage unless the narrow operation exists natively (SIMD-24); walk 2D work in tiles (LOOPS-30).
- Do not apply when: the branch is predictable and the masked work is expensive (then the uniform test pays); scalar code, where branch predictability decides (LOOPS-20).
- Backends: Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A.
- Mechanism: Burst keeps comparison results as full-width lane masks while they stay in registers; storage uses the one-byte C# `bool` layout. Masked SIMD executes every path any lane takes, so a whole-mask test skips work only when the outcome is uniform.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A (bcl) | E4, E1 | B15-F10 | `select` and ternary identical: compare plus `blendvps` (SSE4, AVX2), and/andn/or (SSE2), `fcmgt` plus `bsl` (AArch64); a loaded `bool4` adds `vpmovzxbd` plus `vpcmpeqd`; `math.any` one `vtestps`; `math.bitmask` one `movmskps` on x64, about 17 instructions on AArch64 |
| Burst X64_SSE4, AVX2, ARMV8A (bcl) | E4 | D06-F13 | `(v & m) == 0` form equals the explicit `testz_si128` version (`ptest`, `vptest`, `cmtst` plus `umaxv`) |
| ISPC guide (reference); Burst mapping | E1, E2 | Z793-F04 | `cif`-style uniform tests pay only when lanes agree; uniform values, 32-bit lanes and 2D tiles; the 20% ray-tracer gain is ISPC on unstated hardware |

- Conflicts: `math.bitmask` instruction counts on AArch64 differ between findings (Conflicts 7, settled: counting differences).
- Knowledge target: knowledge/span-simd-concurrency/simd.md:33 (agrees with the `math.select` tip; already in fixes.md: simd.md L33 select-store condition); knowledge/compiler-runtime/branch-optimization.md:5 (extends: the Burst vector form of branch-free selection).
- Verify: the break-even lane-agreement rate for an `if (math.any(mask))` guard on the test machine (not measured).
- Verify result (2026-12-17, class C): probe to build: "Burst job": an expensive masked block under `if (math.any(mask))` against compute-both-and-select, over lane-agreement rates from 0 to 100 percent, 128-bit and AVX2 variants on the i7-5930K; changes: SIMD-16 Rule condition "only when lanes usually agree" (a break-even rate) (Z793-F04, E0).

### SIMD-17: Do horizontal work once after the loop as a log2 shuffle tree; write the tree yourself for `float4` min and max, split 256-bit data first, and avoid `dpps` and `hadd`
- Class: default (backend-specific: Burst); conditional on the NaN contract for min and max trees
- Rule: Keep horizontal operations out of the loop: lane-wise accumulators inside (LOOPS-14), one reduction after it. `math.csum(float4)` is already a shuffle tree and a good default. `math.cmin`/`math.cmax(float4)` is a serial chain of three dependent compare-and-blend steps: where inputs are NaN-free or the operand chosen for NaN and -0 may change (NUMERICS-08), write the tree `math.min(v.xy, v.zw)`, then `math.min(t.x, t.y)`. Integer `math.cmin(int4)` is already a tree. For 256-bit data add the two 128-bit halves first (`v256.Lo128`/`Hi128` or `mm256_extractf128_ps`), then reduce once; two `mm256_hadd_ps` steps leave two partial sums. Do not use `Sse4_1.dp_ps` or `hadd` in hot loops: multiply, then reduce with shuffles, or lay data out as SoA so a dot product needs no horizontal step. On Neon, finish with `vaddvq_f32`/`vaddvq_s32`, and byte min or max with `vmaxvq_u8`/`vminvq_u8`. Burst's SLP vectorizer packs integer horizontal sums but keeps float sums serial unless `FloatMode.Fast` (NUMERICS-11), so write small float reductions with `math.csum`/`math.dot`. When a vector loop must detect a rare error (overflow, invalid input), OR an indicator into a vector across the loop and test it once after the loop (for signed addition `ovf |= (a ^ r) & (b ^ r)`), provided the loop writes nothing an early exit would have prevented. Keep LINQ aggregates off hot paths on every backend: Unity's `Sum`, `Min` and `Max` are scalar.
- Do not apply when: the reduction is not on a hot path; NaN or signed-zero order matters and the input may contain them (keep `math.cmin` or the scalar contract).
- Backends: Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A; the LINQ rule also Mono and IL2CPP.
- Mechanism: a tree needs log2(N) dependent steps, a chain N-1; `haddps`/`phaddd` and `dpps` decode into several micro-ops on most x86 cores (per the sources, not measured here); float reassociation needs permission because it changes results, integer reassociation does not.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst X64_SSE4, AVX2, ARMV8A (bcl) | E4 | D06-F11 | `math.csum` compiles to `movshdup`, `addps`, `unpckhpd`, `addss` (SSE4) and `trn2`, `fadd`, `dup`, `fadd` (ARMv8), no `haddps`; the 256-bit `hadd` pattern on AVX2 and its removal on SSE4 |
| Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A; Highway and xsimd source | E1, E2, E4 | I11-F05 | `math.cmin` chain: 24 instructions SSE4, 17 AVX2, 31 SSE2, three serial `fminnm` on AArch64; the swizzle tree is 4 instructions; NaN handling of min and max reductions differs per ISA |
| Burst X64_SSE4, AVX2, ARMV8A (bcl) | E1, E4 | H02-F12 | SLP packs four float fields into one `addps` and 8 ints into a shuffle reduction; 8 floats stay 7 scalar adds unless Fast; a 4-term scalar dot is not packed fully |
| CoreCLR .NET 11 (reference); intrinsic names in the 6.6 Burst module | E2, E1, E4 | E09-F07 | full-width reductions, `dpps` replaced by multiply plus shuffles, even/odd 16-bit byte multiply, Arm64 `umaxv`/`addv` mask consumers |
| CoreCLR .NET 11 (reference); Unity corefx LINQ source | E1, E2 | E09-F15 | rare-error indicator accumulated and tested once; final min and max in shuffles; Unity's `Sum` is a checked scalar `foreach` |

- Also relevant: E09-F07's byte multiply belongs to SIMD-24 and its Arm mask forms to SIMD-19.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:17 (missing: reduce once after the loop as a tree; Burst forms and the `math.cmin` chain); knowledge/span-simd-concurrency/simd.md:13 (agrees with the accumulator fix already in fixes.md: simd.md L13).
- Verify: whether Burst turns `math.dot(float4, float4)` into `dpps` (not checked); the `cmin` tree against the chain on the test machine (not timed); `Sse2.sad_epu8` and `Sse4_1.minpos_epu16` code (not probed).
- Verify result (2026-12-17, class C): probe to build: "Burst job": Burst asm of `math.dot(float4, float4)` on SSE2, SSE4 and AVX2 (`dpps` or not), the `cmin` tree against the chain timed on the i7-5930K, and `Sse2.sad_epu8` and `Sse4_1.minpos_epu16` kernels; changes: SIMD-17 Rule ("do not use `Sse4_1.dp_ps`", "write small float reductions with `math.csum`/`math.dot`", the `cmin` tree advice) (I11-F05, E09-F07, E0).

### SIMD-18: On x86 find match positions with a compare, a movemask and a bit scan; byte masks need intrinsics, because a C# byte-to-bit loop never becomes `pmovmskb`
- Class: default (backend-specific: Burst x86-64)
- Rule: To locate matches, turn the compare result into a lane bitmask and bit-scan it instead of reading lanes: for 4-lane data `math.bitmask(bool4)` then `math.tzcnt` for the first match or 31 minus `math.lzcnt` for the last (on x86 one `movmskps` plus `bsf`/`tzcnt`), plus the vector's base offset. For byte lanes write `Sse2.cmpeq_epi8` with `Sse2.movemask_epi8` (AVX2: `mm256_cmpeq_epi8` with `mm256_movemask_epi8`) inside the ladder, and keep the C# loop only as the non-Burst branch; a C# loop that sets bit i from byte i is vectorized into long widening and shift code without `pmovmskb`. Per-lane `if (m[k])` reads after a `math.any` test stay in registers in Burst, so the hit path is cheap; the loop shape decides the speed (one vector per iteration against several, LOOPS-17). On Arm use SIMD-19 instead; outside Burst use SWAR (LOOPS-18).
- Do not apply when: ARM64 (no movemask; SIMD-19); the search usually ends in the first elements (scalar check first, SIMD-23).
- Backends: Burst X64_SSE4 and AVX2 (shown); ARMV8A compiled for comparison.
- Mechanism: x86 has one instruction that gathers lane sign bits and single-instruction bit scans; LLVM's loop vectorizer treats a shifted-OR byte loop as a reduction over 64-bit lanes and does not recognize the sign-bit gather.
- Evidence: CoreCLR source and Burst probes, E1, E4, C07-F21 (`math.bitmask` then `math.tzcnt`: SSE4 inner loop `movups`, `cmpeqps`, `movmskps`, `test`, `jne`, with `rep bsf` after the hit; on ARMv8 about 13 instructions per iteration to build the mask, while `math.any` was cheap on both); Burst X64_SSE4, AVX2, ARMV8A, E4, I08-F06 (the byte-to-bit loop became a 27-instruction loop run 16 times on SSE4, about 100 instructions on AVX2 and about 200 on ARMv8, none with `pmovmskb` or an `addp` tree; the intrinsic form is 4 times `pcmpeqb` plus `pmovmskb` on SSE4); Burst X64_SSE4 and ARMV8A, E4, E5, E2, M06-F03 (the lane loop compiles to packs and extracts, no stack traffic; still only 1.3-1.5x faster than scalar on the test machine against 3.1-3.7x for a four-vector loop, timings from M06-F01 (homed in LOOPS-17)).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:33 (missing condition: byte-mask loops vectorize without the movemask idiom; not among the findings of fixes.md: simd.md L33; see New errors); new file knowledge/span-simd-concurrency/simd-patterns.md.
- Verify: speed of the vectorized byte-to-bit loop against the intrinsic form on the test machine (not timed).

### SIMD-19: On ARM64 test blocks with a horizontal max, build positions only after a hit with `shrn #4`, and never use `math.bitmask` in Arm inner loops
- Class: backend-specific (Burst ARM64)
- Rule: Neon has no movemask. Per block, test "any match" with `math.any`, `Neon.vmaxvq_u8` (`umaxv`) or `Neon.vpmaxq_u32` and the low 64-bit lane (`umaxp`); each is a two-instruction test. Only after a hit build positions: for 16 byte lanes `vshrn_n_u16(cmp, 4)` gives a 64-bit mask with 4 bits per byte, and the first match is `math.tzcnt(m) >> 2`; to visit every match, AND the mask with `0x8888888888888888` (one bit per byte) and loop with `m &= m - 1`; for 8-byte groups compare a `v64` with `vceq_u8` and use it directly with `0x8080808080808080` (`math.tzcnt(m) >> 3`). For a 64-bit mask over 64 bytes, AND each compare vector with the weights 1, 2, ..., 128 and fold four vectors with three `vpaddq_u8` steps (one register move per 64 bytes). Count matches with `-(int)Neon.vaddvq_u32(cmp)` or `vaddvq_u32(vshrq_n_u32(cmp, 31))`. For a 4-lane mask used as a table index, AND with {1, 2, 4, 8} and `vaddvq_u32` instead of `math.bitmask`. Byte packing with one-register `vqtbl1_u8`/`vqtbx1_u8` also works, and `vst1_u8` now stores the 8-byte result.
- Do not apply when: x86 targets, where `math.bitmask` is one `movmskps` (keep it on the x86 branch).
- Backends: Burst ARMV8A (and the Apple-silicon and HALFFP targets); managed code has no Neon access.
- Mechanism: AArch64 Advanced SIMD has across-lane add, min and max but nothing that gathers sign bits into a general register; `shrn` keeps one nibble per lane in one instruction, and vector-to-general-register moves have several cycles of latency on common Arm cores (per simdjson), so fewer moves per byte matter.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst ARMV8A (bcl); Highway and SIMDe source | E2, E4 | I11-F04 | `math.bitmask` 22 instructions in the function against 12 for AND plus `addv`; lane count 26 against 10 with negated `addv`; SIMDe's x86 movemask emulation takes about six operations |
| Burst ARMV8A (bcl); simdjson source | E4, E2 | I08-F05 | 64-byte weighted mask: 4 `and`, 4 `addp`, one `fmov`; four separate 16-bit masks would need 12 pairwise adds and 4 moves |
| Burst ARMV8A (bcl); Kutenin's post (native, Neoverse N1 notes) | E4, E2 | Z680-F02 | `shrn` plus `0x8888...` immediate, `umaxp` and `umaxv` any-tests, 8-byte group mask compile as intended; the post's gains (strlen 10-15%, SwissMap 3-8%) are native code on unnamed hardware |
| Arm's Unity Learning Path (Unity 6.3, Burst 1.8.28); 6.6 module XML | E3, E4 | G14-F08 | SoA AABB tests with `vcgeq_f32`, `vorrq_u32`, `vqtbl1_u8`/`vqtbx1_u8` packing; its "no store intrinsic" note is outdated; its results are screenshots from an unnamed device |

- Also relevant: M06-F02 (homed in SIMD-05) for the 9-instruction Neon hit path against 57 with four `math.bitmask` calls; E09-F13, Z131-F08 (homed in SIMD-23) and E09-F07 (homed in SIMD-17) for the same Neon forms; B15-F10 (homed in SIMD-16).
- Conflicts: Conflicts 3 (store intrinsic, settled), Conflicts 4 (which Arm mask shape, settled by use case, timing open), Conflicts 7 (`math.bitmask` counts, settled).
- Knowledge target: new file knowledge/span-simd-concurrency/simd-patterns.md (no knowledge file covers Neon masks).
- Verify: `umaxp` against `umaxv` and the three mask shapes on Arm cores (no Arm hardware; instruction counts only); G14-F08's reported gains (Burst 1.8.28, unread screenshots).

### SIMD-20: Turn a mask into positions with trailing-zero count plus clear-lowest-bit, in groups of unconditional stores on x86; on Mono use a De Bruijn table instead of `math.tzcnt`
- Class: default; backend-specific (Mono cost of `math.tzcnt`)
- Rule: Emit the positions of a mask's set bits by repeating "store base plus `math.tzcnt(m)`, then `m &= m - 1`"; never test every bit position. On x86 at medium densities (several bits per word), write groups of four or eight unconditional stores and advance the output by `math.countbits(m)`; the output then needs group-size-minus-one slots of slack. On ARM64 the simple loop is as fast or faster per the sources (no trailing-zero instruction: `rbit` plus `clz`); a variant that reverses the mask once (`math.reversebits`) and then uses `math.lzcnt` per entry saves the `rbit` per entry. On Mono x86-64, `math.tzcnt(ulong)` goes through a double conversion in memory: use a De Bruijn multiply with a 64-entry byte table there. Keep bitsets as `ulong` words (`NativeArray<ulong>` or `UnsafeBitArray` in Burst) and skip zero words with one compare.
- Do not apply when: dense masks where most bytes match (a byte loop may be as fast; not measured); Burst, for the De Bruijn table (`math.tzcnt` is one instruction or `rep bsf` there).
- Backends: Burst X64_SSE4, AVX2, ARMV8A; Mono x86-64 (timed); IL2CPP (same managed fallback in C++, not probed).
- Mechanism: a per-bit loop costs a test and an unpredictable branch per position; the trailing-zero loop costs one iteration per set bit, and a fixed group with the cursor advanced by the count has no data-dependent branch inside the group.
- Evidence: Burst X64_SSE4, AVX2, ARMV8A plus the simdjson paper and source, E4, E2, I08-F07 (`tzcnt` plus `blsr` on AVX2, `rep bsf` on SSE4, `rbit` plus `clz` on ARMv8; the reversed form is one `rbit` per mask; the paper's grouped flattening cut stage 1 time by 10% or more on some files, native); Lemire's posts (native Skylake, AArch64), Burst asm and a Mono x64 player on the test machine, E2, E4 and indicative timing, I06-F10 (per set bit: `math.tzcnt` loop 7.2, 5.6 and 5.0 ns at about 2, 8 and 25 bits per word, De Bruijn 2.2-2.4 ns, per-bit scan 24, 12 and 7.9 ns; all three agreed on 15,941 indices).
- Also relevant: B15-F12 (homed in addenda-loops-numerics, Extends NUMERICS-29) for `tzcnt` and `countbits` lowering per target; I01-F05 (homed in SIMD-21).
- Conflicts: Conflicts 5 (NUMERICS-29's wording on Mono `math.tzcnt` against I06-F10; settled).
- Knowledge target: knowledge/algorithms/antipatterns-a7-a12.md:8 (extends: how to iterate a bitset's members); new file knowledge/span-simd-concurrency/simd-patterns.md.
- Verify: grouped against simple loop in Burst on Haswell-E (not timed); IL2CPP cost of `math.tzcnt` (not probed).

### SIMD-21: Left-pack with `math.compress` on SSE4 and AVX2 targets, always with 3 elements of output slack; write a branch-free Neon path for ARM64
- Class: hard (memory safety: the vector form writes 16 bytes whatever the count); benchmark-dependent (gain against a branchy loop)
- Rule: Use `math.compress(output, index, val, mask)` for 4-lane left-packing (culling, hit lists over SoA data) when the AOT targets include SSE4 or AVX2, where it is table-driven and branch-free. Size the output buffer with 3 elements of slack past the largest possible count, and never rely on bytes past the returned index being untouched: the SIMD form stores a whole vector, the managed IL writes only enabled lanes. On SSE2 and ARM64 `math.compress` branches per lane: for ARM64 write a branch-free Neon path (compare, AND with {1, 2, 4, 8}, `vaddvq_u32` for the 4-bit mask, a 16-by-16-byte index table, `vqtbl1q_u8`, a full `vst1q_f32`, advance by `math.countbits`); for 8 lanes on AVX2 keep a 256-entry table of eight 4-bit indices packed into one `uint` (1 KiB), broadcast the entry, shift it per lane with `mm256_srlv_epi32` and apply `mm256_permutevar8x32_ps`. Generate the tables, do not copy them. Managed code uses the branch-free scalar form (`out[k] = v; k += pred ? 1 : 0;`, with an output as long as the input).
- Do not apply when: the predicate is extremely selective or unselective (the scalar branch becomes predictable and competitive); outputs without slack (use the scalar form).
- Backends: Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A; Mono and IL2CPP (scalar form only).
- Mechanism: no x86 instruction before AVX-512 and no Neon instruction packs selected lanes; a small table turns the mask into a permutation that one shuffle applies, and storing a full vector avoids a variable-length store.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A (bcl); Mathematics IL | E4, E1 | B15-F11 | `movmskps`, 16-entry shuffle table, `pshufb`, unconditional 16-byte store and popcount lookup on SSE4 and AVX2; per-lane branches and single-float stores on SSE2 and AArch64 |
| Native AVX2 on Zen 2 (book) | E2 | I01-F05 | table-driven filter 6-7x over scalar, less at extreme selectivity; movemask, permute and store share one port on Zen 2; the Unity form is `math.compress` |
| Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A (bcl); Highway source | E2, E4 | I11-F03 | `math.compress` 16 instructions on SSE4, 33 with branches on AArch64; the hand Neon path 21 without branches; the AVX2 8-lane form about 7 vector instructions per 8 inputs; the same method on SSE2 falls back to 86 scalar instructions |

- Also relevant: ALGO-17 (vectorized quicksort built on `math.compress`); I11-F04 (homed in SIMD-19) for the Neon mask.
- Conflicts: none.
- Knowledge target: new file knowledge/span-simd-concurrency/simd-patterns.md (no knowledge file mentions `math.compress`).
- Verify: the hand Neon path against `math.compress` on Arm (no hardware); the AVX2 8-lane form against two `math.compress` calls on the test machine (not timed).

### SIMD-22: Write in-register 16-byte table lookups and nibble classification with `pshufb`/`tbl` intrinsics; mind the out-of-range rules and the per-half AVX2 lookup
- Class: default (backend-specific: Burst)
- Rule: Burst never turns a `table[x & 15]` byte loop into an in-register lookup (scalar on SSE2, SSE4 and ARM64; per-byte extracts and inserts on AVX2). Write `Ssse3.shuffle_epi8` under `IsSsse3Supported` and `Neon.vqtbl1q_u8` under `IsNeonSupported`, with a scalar path for the SSE2 target, which has no byte shuffle. The out-of-range rules differ: `pshufb` zeroes a lane when index bit 7 is set and otherwise uses the low four bits, `tbl` zeroes for any index of 16 or more, so mask indices to the low nibble on Arm. AVX2 `vpshufb` looks up within each 128-bit half: repeat the 16-byte table in both halves. On Neon, 32- to 64-byte tables need chained `vqtbl1q` and `vqtbx1q` steps on index minus 16 and so on (no `vqtbl2q` to `vqtbl4q`). For byte classes, two tables indexed by the low and high nibble and ANDed classify exactly any class that is a product of a low-nibble set and a high-nibble set; simdjson's one-table shortcuts accept stray bytes (0x0C and 0x1A on x86, 0xFF on Arm), so use them only where a later check rejects such bytes. By instruction count the lookup pays from about three set members; for one or two characters plain compares are shorter. Managed fallback: a `static readonly` 256-entry flag table or two `ulong` bitmaps.
- Do not apply when: sets of one or two characters (use compares); targets without SSSE3 (scalar path).
- Backends: Burst X64_SSE4, AVX2, ARMV8A (X64_SSE2 takes the scalar branch); Mono and IL2CPP use the table fallback.
- Mechanism: a byte shuffle is a 16-entry table lookup per lane in one instruction; the loop vectorizer knows only gathers for memory tables, so it never forms it.
- Evidence: Burst on four targets plus SIMDe and VCL source, E2, E4, I11-F08 (plain loop scalar on SSE2, SSE4 and AArch64, 147 instructions with about 16 extract and insert pairs per vector on AVX2; the intrinsic form is a load, `pand`, `pshufb` and store per 16 bytes on SSE4 and one `tbl` on AArch64); Burst on four targets plus an exhaustive Python check of all 256 bytes, E4, E2, I08-F04 (64 bytes to one `ulong`: 4 times `pshufb`, `por`, `pcmpeqb`, `pmovmskb` on SSE4, half that on AVX2 with `vbroadcasti128`, 4 times `add`, `ushr`, `tbl`, `cmeq` on ARMv8; which stray bytes each table variant accepts).
- Also relevant: Z131-F06 (homed in SIMD-23) for 256-value set membership with three shuffles; E06-F11 (homed in ALGO-28) for the managed set strategies.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:29 (missing: byte shuffles are the main reason to use Burst intrinsics; already in fixes.md: simd.md L29 for the Burst intrinsics part); new file knowledge/span-simd-concurrency/simd-patterns.md.
- Verify: whether the AVX2 extract-and-insert loop is slower than scalar on the test machine (not timed).

### SIMD-23: Scan text in Burst with saturating narrows, byte compares and nibble lookups; guard helpers, provide an SSE2 fallback, and check the first elements scalar first
- Class: default (backend-specific: Burst); general managed for the scalar-first, padding and byte-compare rules
- Rule:
  - Take C# string data in Burst as `ushort*` (`char*` at an entry point is BC1066). Give every helper method that uses intrinsics its own guard (SIMD-05).
  - For UTF-16 text with ASCII delimiters, narrow two vectors to one byte vector with saturation (`Sse2.packus_epi16`; Neon `vqmovn_u16` pairs), then compare bytes and take a movemask (AVX2 needs the 64-bit-lane permute of M06-F02 to undo the lane interleave). `packus_epi16` reads signed 16-bit input, so characters 0x8000 to 0xFFFF become 0x00: never search for a NUL separator this way; Neon `vqmovn_u16` saturates every value above 0xFF to 0xFF. Use the non-saturating `vuzp1q_u8` only after checking the high bytes are zero.
  - These kernels compile to the intended instructions on SSE2, SSE4, AVX2 and ARM64: substring first-and-last-character filter, hex validation and pack (`pmaddubsw`; SSE2 needs shifts and ORs), membership in any set of 256 byte values (three shuffles), Latin-1 narrowing with a check, Base64 decoding of 16 characters to 12 bytes (Neon has no matching multiply-add, so shifts and ORs replace it). Kernels that need `pshufb` or `pmaddubsw` need a scalar or SSE2 path for the X64_SSE2 variant. Plain C# loops with an early exit stay scalar on every target; the same loop without the early check vectorizes.
  - Validate UTF-8 with the Keiser-Lemire three-nibble-lookup method: errors ORed into one accumulator and tested once, an ASCII fast path per 64 bytes, and a saturating-subtract end check for cut-off sequences. Managed code: an 8-byte SWAR ASCII skip (`(word & 0x8080808080808080) == 0`) plus a scalar validator.
  - In a delimiter scanner put the cheapest test first (no special character at all; then separators only and quote count zero in one OR) and pad the input by one vector so the kernel needs no tail loop.
  - Check the first one or two elements with scalar code before a vector scan when matches are usually early (trimming, token starts).
  - Compare spans of unmanaged structs whose equality is bitwise (no floats, no padding bytes, no references) as bytes: `MemoryMarshal.AsBytes(a).SequenceEqual(MemoryMarshal.AsBytes(b))` in managed code or `UnsafeUtility.MemCmp`.
- Do not apply when: short inputs on a mostly-ASCII hot path where the scalar first check already answers; structs with floats or padding (byte compare is wrong for NaN, -0 and garbage padding).
- Backends: Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A; Mono and IL2CPP for the scalar-first, SWAR and byte-compare rules.
- Mechanism: one byte compare per character on the common no-match path tests UTF-16 at twice the density of 16-bit compares; saturation maps every non-Latin-1 character to a byte that cannot equal an ASCII special (except the NUL case above); per-byte work in the lookup validator is fixed, so there are no mispredictions.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A (bcl); paper (native Zen 2 and Skylake AVX2); Python check | E4, E2 | I08-F08 | non-ASCII and ASCII 64-byte blocks: 114 and 17 instructions on SSE4, 81 and 15 on AVX2 (128-bit path), 73 and 13 on ARMv8; tables agree with a strict decoder on about 6.1 million cases; paper: 12-13 GiB/s on random multi-byte text, native |
| Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A (bcl); Python checks | E4, E2 | Z131-F06 | the five text kernels with per-target instruction counts; helper methods fail BC1200 without their own guard; BC1066 for `char*`; early-exit C# loops scalar |
| Burst ARMV8A (bcl); Sep source and post (CoreCLR .NET 7, Ryzen 9 5950X) | E4, E2 | Z131-F08 | Sep's narrow, compare and ladder shape; `packus_epi16` signed-input trap; weighted-add and `vsri` mask shapes 22 against 24 instructions (no `vld4q` in Burst); Sep cannot load in Unity (net8.0+) |
| CoreCLR .NET 11 (reference); intrinsic names in the 6.6 Burst module | E2, E1 | E09-F13 | pack two UTF-16 vectors before comparing; Arm64 first match with `shrn`; scalar check before a vector scan; bitwise struct compare as bytes |

- Also relevant: STR-34 (structural indexing pass in Burst), STR-13 (SWAR substring search on Mono), STR-18 (managed Base64 and hex), M06-F02 (homed in SIMD-05).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/string-parsing.md:3 (missing: Burst SIMD text kernels); new file knowledge/span-simd-concurrency/simd-patterns.md.
- Verify: a 256-bit AVX2 UTF-8 path (expected to halve the count again, not probed); timings of all kernels on the test machine (none timed); the managed SWAR ASCII skip (not measured).

### SIMD-24: Write narrow-lane arithmetic in the shapes Burst recognizes, flush narrow accumulators, and avoid 8-bit and 64-bit lane multiplies
- Class: default (backend-specific: Burst); benchmark-dependent for hand-written byte-sum blocks
- Rule:
  - Saturating arithmetic: write the canonical shapes. `byte s = (byte)(a + b); r = s < a ? 255 : s` becomes `paddusb` (x86) and `uqadd` (AArch64); `(byte)(math.max((int)a, b) - b)` becomes `psubusb`/`uqsub`; `(short)math.clamp(a + b, -32768, 32767)` becomes `paddsw`/`sqadd`. The natural `int s = a + b; s > 255 ? 255 : s` (or its `math.min` form) is vectorized at 32-bit width and narrowed back, a quarter of the lanes per operation. Or call `Sse2.adds_epu8` and related, or `Neon.vqaddq_*`. x86 saturates only 8- and 16-bit lanes; a 32-bit saturating add is `b + min(a, ~b)` on SSE4.
  - Widening multiply-add: `int sum += a[i] * b[i]` over `short` arrays becomes `pmaddwd` (x86) and `smlal` (AArch64); over `sbyte`/`byte` on ARMV8A_AARCH64_HALFFP it becomes `sdot`/`udot` (G14-F05, homed in SIMD-07).
  - Byte sums: Burst widens each byte to 32 bits, so a plain `int s += bytes[i]` loop adds 4 to 8 bytes per vector operation. For L1/L2-resident byte data a hand block with `Sse2.sad_epu8`/`Avx2.mm256_sad_epu8` or Neon `vpadalq_u8`, with narrow counters flushed into wider ones at least every floor(255 / increment) iterations, can add a full register per operation (a candidate, not timed). For an OR or "any" test over bytes, a `byte` accumulator already gives 32 bytes per iteration (C07-F18, homed in SIMD-32).
  - Multiplies: x86 has no 8-bit lane multiply and no 64-by-64-bit lane multiply below AVX-512, and Neon has no 64-bit lane multiply. Multiply bytes in 16-bit lanes (widen, multiply, narrow; or the even/odd 16-bit products of E09-F07, homed in SIMD-17); build hashes and fixed-point code on 32-bit lanes and 32x32-to-64-bit multiplies (`pmuludq`); check the Inspector for multi-instruction or scalar fallbacks before choosing 64-bit lanes.
- Do not apply when: large streamed byte arrays (bandwidth-bound either way); compute in 32-bit lanes when the narrow operation does not exist natively (SIMD-16).
- Backends: Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A; Mono and IL2CPP have no SIMD, though the canonical scalar forms still avoid branches.
- Mechanism: LLVM matches saturation only from specific IR idioms; an `int` intermediate with a clamp is a 32-bit operation to the vectorizer. LLVM synthesizes missing multiply widths from several instructions or falls back to scalar code.
- Evidence: Burst on four targets plus SIMDe source, E2, E4, I11-F07 (the canonical shapes, `pmaddwd`/`smlal`; the natural clamp form 84 against 64 instructions on SSE4); Burst on three targets plus the book (native), E4, E2, I01-F03 (byte sum widened with `pmovzxbd` on SSE4 and AVX2 and `ushll` plus `uaddw` on ARMv8; the book flushes byte counters every 15 iterations with `psadbw`); ISA manuals and CoreCLR .NET 9 timings, E1, E2, E07-F09 (no 8-bit and 64-bit lane multiplies; CoreCLR byte multiply 15.5 to 0.03 ns; no Burst probe compiled).
- Also relevant: C07-F25 (homed in SIMD-14) for saturating narrows.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:29 (extends: many saturating and widening operations need no intrinsics in Burst when written in the canonical shapes); new file knowledge/span-simd-concurrency/simd-patterns.md.
- Verify: hand `sad_epu8` blocks against the auto-vectorized byte sum on the test machine (not timed); Burst code for 64-bit lane multiplies on each target (no probe).

### SIMD-25: On the SSE2 and SSE4 x64 targets prefer signed lanes, int-to-float conversions, uniform shifts and constant divisors; write each ladder branch with the other ISA's costs in mind
- Class: backend-specific (Burst X64_SSE2 and X64_SSE4 against ARM64)
- Rule: On Burst's lower x64 targets, when values fit in 31 bits, compare and take min or max on signed lanes (`uint4 >` costs two bias XORs plus `pcmpgtd` on SSE2; `math.min(uint4)` is 6 operations on SSE2 and one `pminud` on SSE4), convert `int` rather than `uint` to float (5-6 operations on every x86 target), shift by one amount for all lanes rather than per lane (about 10 operations on SSE2, 5 on SSE4, one `vpsllvd` on AVX2), and divide by a constant or a precomputed reciprocal (`int4 / int4` is four scalar divides on every target; NUMERICS-24). `int4 * int4` is two `pmuludq` plus four `pshufd` on SSE2 and one `pmulld` on SSE4; `math.floor(float4)` is `roundps` from SSE4 on (B15-F05, homed in burst-jobs, for SSE2). ARM64 has every one of these as one instruction. When writing both branches of an x86/Neon ladder, use SIMDe's cross-ISA mappings as a cost guide: lane-wise arithmetic ports cheaply, while move-mask, compaction, table lookups, saturation widths and structured loads differ most, so those deserve native branches (SIMD-19, SIMD-21, SIMD-22); Neon's across-lane reductions (`vaddvq_f32`, `vminvq_f32`) have no x86 instruction.
- Do not apply when: AVX2 is the only x64 target shipped (most of these emulations disappear); values need the full unsigned range.
- Backends: Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A; not Mono or IL2CPP.
- Mechanism: SSE2 has only signed compares and no `pmulld`, `pminud`, rounding or variable shifts; SSE4.1 adds `pmulld`, `pminud` and `roundps`; AVX2 adds variable shifts; no x86 level below AVX-512 converts unsigned integers to float. AArch64 has all of them.
- Evidence: Highway notes, SIMDe source and Burst on four targets, E1, E2, E4, I11-F06 (per-operation instruction counts listed in the rule); SIMDe source with Burst cross-checks, E2, E4, I11-F12 (x86-on-Neon and Neon-on-x86 mappings: `pshufb` is `tbl` plus AND, movemask about six operations on Neon, `vqaddq_u32` three operations on SSE4.1, `vld3q_f32` 12 scalar loads on x86).
- Also relevant: NUMERICS-03 (conversions), NUMERICS-24 (division), CPU-03 (AVX2 against SSE4 per core).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:33 (missing condition: which vector operations are emulated on the default x64 targets); new file knowledge/span-simd-concurrency/burst-intrinsics.md.
- Verify: what share of players runs the SSE2 variant (Burst picks it only on CPUs without SSE4.2 and POPCNT, B01-F11, homed in burst-jobs; player hardware data not available).
- Build pass (2026-12-12, Z793-F05, E4; folded 2026-12-17): the Verify parenthesis is wrong for default settings: a default 6000.6.11f1 x64 player ships X64_SSE2 and AVX2 only, so every x64 CPU without AVX2, SSE4.2-only ones included, runs the SSE2 variant and pays the SSE2 costs in the Rule; the SSE4 costs apply only to projects that select X64_SSE4. Finding-level: I11-F06's default-target remark is wrong; its instruction counts stand. The share of players without AVX2 stays open (no hardware data).

### SIMD-26: Do not rely on gathers: restructure indexed access, rewrite scatters as gathers, keep data-dependent stores scalar, and compute block bit widths once per block
- Class: default (backend-specific: Burst; hardware-dependent for explicit gathers)
- Rule: Burst never forms hardware gathers from indexed loads: LLVM's AVX2 tuning has no fast gather, and Neon has no gather instruction, so `o[i] = t[idx[i]]` becomes lane-by-lane inserts on AVX2 (with `[NoAlias]`) or stays scalar. An explicit `X86.Avx2.mm256_i32gather_*` exists, but AVX2 gathers roughly tie scalar indexed loads outside L1, and the default-on Gather Data Sampling microcode fix slows every gather on Intel Skylake to Rocket Lake clients and Skylake-SP to Ice Lake-SP servers. So restructure instead: sort or bucket indices, use SoA, or load contiguously and look up in registers (SIMD-22). If you still write a gather, keep a non-gather path and measure on an affected CPU with current microcode before shipping it; do not ask players to disable the mitigation. Rewrite scatters (`dst[idx[i]] = f(src[i])`) as gathers (`dst[i] = f(src[idx[i]])`) where the algorithm allows. Stores to data-dependent addresses (such as the FastPFOR exception patch, `out[pos[j]] |= high[j] << b`) stay a scalar loop on every target, `[NoAlias]` or not: write the plain loop. Compute a block's bit width with one OR reduction and one `lzcnt`, never per value.
- Do not apply when: an explicit gather is measured faster on the shipped CPUs (heavy computation after the load, L1-resident table).
- Backends: Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A; Intel AVX2 CPUs for the microcode effect; Mono and IL2CPP have only scalar indexed loads.
- Mechanism: a gather still issues one cache access per lane, and the LLVM cost model charges an overhead of 1024 per gather on AVX2 CPUs without the fast-gather tuning (scatter needs AVX-512); the GDS fix delays when a gather's result can be used. A scatter must also resolve duplicate indices in order. A per-value bit width needs a vector `lzcnt`, which x86 lacks before AVX-512 (emulated with a `pshufb` table).
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Burst AVX2 (LLVM 21.1.3 source; asm by cross-reference) | E1, E4 | Z069-F01 | `isLegalMaskedGather` needs AVX-512 or AVX2 with `fast-gather`, set for Skylake client and later tunings, not Haswell, `x86-64-v3` or Zen; gather overhead 1024 otherwise |
| Burst X64_SSE4, AVX2, ARMV8A (bcl); book (native Zen 2) | E4, E2 | I01-F06 | `s += a[idx[i]]` on AVX2 is per-lane `movsxd` plus `vpinsrd` (188 instructions), scalar on ARMv8; native AVX2 gather ties scalar loads except in L1 |
| Burst on four targets; Highway and VCL notes | E1, E4 | I11-F10 | gather and scatter index loops stay scalar without `[NoAlias]`, become inserts (64 instructions AVX2, 34 AArch64) with it; no scatter or Neon gather intrinsic |
| Intel CPUs (Intel GDS document, Linux docs, affected-processor table) | E1 | Z162-F07 | default-on microcode adds latency to every gather, up to 50% in some workloads per Intel; affected and unaffected generations; only explicit gather intrinsics (and AVX2 SLEEF `math.sin` with large arguments) emit gathers in Unity |
| Burst X64_SSE4, AVX2, ARMV8A (bcl) | E4 | Z771-F10 | exception patch 6-8 scalar instructions per exception on every target; OR-then-`lzcnt` width 35-76 instructions per 128 integers against about 118-830 per value |

- Also relevant: CPU-05 (gather costs per core and layout change; it already cites I01-F06, Z162-F07 and Z069-F01 as homed in simd); G11-F03 (homed in CPU-05) for SLEEF gathers; B13-F25 (homed in dod).
- Conflicts: none (Z162-F07 notes that published Skylake-family gather costs may predate the microcode; that caveat belongs to CPU-05).
- Knowledge target: knowledge/span-simd-concurrency/simd.md:3 (agrees: gather overhead eats the gain; already in fixes.md: simd.md L3); new file knowledge/span-simd-concurrency/simd-patterns.md.
- Verify: an explicit AVX2 gather against scalar indexed loads on the test machine (Haswell-E is not affected by GDS per Intel's table, so the microcode effect needs a Skylake-to-Rocket-Lake machine); recheck gather formation after Burst upgrades.

### SIMD-27: Use unaligned loads in Burst, stream only large write-once outputs in whole lines, align the 128-bit stream forms, publish with an `Interlocked` call, and never use `stream_load` on ordinary memory
- Class: hard (memory safety: 128-bit stream stores and `stream_load` fault on misaligned addresses); benchmark-dependent (streaming gain)
- Rule: Aligned-load intrinsics gain nothing in Burst (`Sse.load_ps` compiled to the same unaligned move as `Sse.loadu_ps`), so use unaligned loads and align buffers only to avoid line splits (LAYOUT-17). Use non-temporal stores only for large outputs written once and not reread soon by the same core (larger than the core's share of the last-level cache), in whole 64-byte lines, and never into a line that also holds a lock or flag word. The 128-bit forms (`Sse.stream_ps`, `Sse2.stream_si128`, `stream_pd`) need a 16-byte-aligned address or the process crashes; the 256-bit `Avx.mm256_stream_*` forms never fault in Burst 2.0.0 but become four 8-byte `movnti` per 32 bytes. Burst has no fence intrinsic: after the stream loop publish with an `Interlocked` call or `Thread.MemoryBarrier()` (locked instructions), not with a plain or `Volatile.Write` flag. Do not use `Sse4_1.stream_load_si128` or `Avx2.mm256_stream_load_si256` on Unity memory: the non-temporal hint applies only to write-combining memory, which C# code never sees, so it is a plain load that faults when misaligned (16 or 32 bytes).
- Do not apply when: outputs that are read again soon or are smaller than the cache share (plain stores); ARM targets (different non-temporal instructions, not covered).
- Backends: Burst x86-64 (128-bit forms on every x64 target, 256-bit forms from AVX); Mono and IL2CPP have no non-temporal API.
- Mechanism: streaming stores skip the read-for-ownership and leave through write-combining buffers, a full line in one burst and a partial one as up to eight partial writes; they are weakly ordered, and a locked instruction orders them. LLVM cannot emit `vmovntps ymm` for the 256-bit intrinsics because their IR carries `align 1`.
- Evidence: Burst X64_SSE4 and AVX2 (bcl) plus the Intel manuals and Agner Fog, E4, E1, E2, G07-F05 (128-bit forms `movntps`/`vmovntps xmm` with `align 16`, 256-bit forms four `movnti`; `Interlocked` and `MemoryBarrier` are locked, `Volatile.Write` a plain `mov`); Burst probes plus the Intel manual, E4, E1, G07-F06 (`movntdqa`/`vmovntdqa` with `align 32` for the YMM form; hint only for write-combining memory); CoreCLR source and Burst probes, E1, E4, C07-F14 (`load_ps` equals `loadu_ps`; no fence intrinsic in the 6.6 X86 surface; no fence after a streaming loop).
- Conflicts: none.
- Knowledge target: new file knowledge/span-simd-concurrency/burst-intrinsics.md (no knowledge file mentions non-temporal stores).
- Verify: whether the job system's completion handshake orders streamed stores before `Complete()` returns (assumed, not probed); the streaming gain on the test machine (not timed).

### SIMD-28: Compute scans in registers: a log-step `int4` prefix sum with a carried total, and prefix XOR by a shift-XOR cascade
- Class: default (backend-specific: Burst for the prefix sum); every backend for the cascade
- Rule: A scalar running sum (`s += a[i]; a[i] = s;`) stays scalar in Burst. For a standalone scan over L1/L2-resident data write the in-register log-step form with `int4` swizzles (add the block shifted by one lane, then by two, add the carry, broadcast the last lane as the next carry); it compiles to shifts, adds and one broadcast on SSE4 and ARMv8 without intrinsics and is bounded by the carry chain. For data in RAM fuse the scan into the pass that produces or consumes the array instead of reading it again. Across jobs: scan blocks in parallel, scan the block totals serially, then add offsets in parallel. For floats the vector order changes the last bits against the scalar loop. Prefix XOR (inside-quote or between-marker region masks): Burst has no carry-less multiply on x86 or Arm, so use the six-step shift-XOR cascade (`m ^= m << 1`, then 2, 4, 8, 16, 32), which is also simdjson's own choice on ARM; on x86 expect a few percent loss against PCLMUL (about 20% at worst on number-heavy input, native).
- Do not apply when: the scan is bandwidth-bound on large arrays (fuse instead); results must match a scalar float reference bit for bit.
- Backends: Burst X64_SSE4 and ARMV8A (scan); Burst, Mono and IL2CPP (cascade; the scan stays scalar outside Burst).
- Mechanism: the only loop-carried dependency is the carry (one add and one broadcast per block); the cascade is a log-depth scan in 12 dependent integer operations that overlap with vector work.
- Evidence: Burst X64_SSE4 and ARMV8A (bcl) plus the book (GCC, native Zen 2), E4, E2, I01-F23 (`pslldq`/`paddd`/`pshufd` and `ext`/`add`/`dup` forms; the book's interleaved scan about 2.8x over scalar in cache and 1.75x from RAM, native); module XML and Burst asm plus the simdjson paper and source and a Python check, E4, E2, I08-F03 (no carry-less multiply intrinsic; cascade as `lea`/`shl`/`xor` on SSE4 and six `eor ... lsl` on ARMv8; paper: 0.90 against 0.94-1.07 cycles per byte without PCLMUL on Skylake, native).
- Also relevant: B06-F01 (homed in SIMD-11) for the intrinsic surface.
- Conflicts: none.
- Knowledge target: new file knowledge/span-simd-concurrency/simd-patterns.md (no knowledge line covers scans).
- Verify: the `int4` scan against the scalar loop in Burst on the test machine (not timed).

### SIMD-29: Transpose 4x4 blocks with intrinsics when hot, and when AoS must stay, use plain-field structs so Burst de-interleaves with structured loads
- Class: default (backend-specific: Burst)
- Rule: Prefer SoA (LOOPS-13). When the AoS layout cannot change, declare the struct with plain `float` fields (`struct S3 { float x, y, z; }`), not `float3`: loops over plain fields vectorize across elements (ARM64 `ld3`/`st3`, AVX2 `vpermps` plus `vblendps` for 8 elements per iteration, SSE4 `shufps`/`insertps` for 4), loops over `float3` do not, on ARM64 either. `ld3`/`st3` are reachable only through the auto-vectorizer, because Burst has no `vld3`/`vst3` intrinsics. For a hot 4x4 transpose in registers, hand-written `Sse.unpacklo_ps`/`movelh_ps` (8 shuffles) or `Neon.vtrn1q_f32`/`vtrn1q_f64` (8 operations) save about a third of `math.transpose`'s shuffles (12 on SSE4); guard `Sse.loadu_ps` with `IsSse2Supported`. A scale-all-fields loop over a plain 3-field struct became a contiguous multiply loop on ARM64 but 18 `vinsertps` on AVX2: check such loops per target.
- Do not apply when: the transpose is not hot (keep `math.transpose`); SoA is possible.
- Backends: Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A; no Mono or IL2CPP equivalent.
- Mechanism: x86 has no de-interleaving loads, so AoS-to-SoA is shuffles; AArch64 `ld3`/`st3` de-interleave in the load/store unit. The likely reason `float3` blocks vectorization (Mathematics lowers each `float3` operation to a short vector operation first) is not confirmed.
- Evidence: Burst on four targets plus Highway and SIMDe source, E2, E4, I11-F09 (`math.transpose` in registers: 12 shuffles on SSE4, five permutes plus eight lane moves on AArch64; from memory 16 lane loads; intrinsic versions 8 shuffles; `ld3`/`st3` for plain-field structs; no cross-element vectorization for `float3*`).
- Also relevant: B15-F14 (homed in LOOPS-13), I02-F14 (homed in LAYOUT-14).
- Conflicts: none.
- Knowledge target: knowledge/memory-layout/aos-to-soa.md:20 (extends: plain-field AoS is the fallback when the layout cannot change; `float3` fields do not vectorize across elements).
- Verify: the cause of the `float3` difference (not confirmed); transpose timing on the test machine (not timed).

### SIMD-30: For large dense matrix products in Burst, write a register-blocked micro-kernel over packed, cache-blocked panels; small products need none of it
- Class: default; benchmark-dependent (block sizes per device)
- Rule: Only for large dense products (neural-network inference, dense solvers, large covariance or blend-weight matrices): keep an MR-by-NR result tile in local accumulators (for example eight `float4` accumulators for 4x8 with `math.mad` under `FloatMode.Fast`), copy the operands into contiguous micro-panels in a `NativeArray`, block the loops so each panel fits the L1, L2 or L3 share of the target devices (LOOPS-30), and parallelize over the outer blocks. `float4` maps to 128-bit registers even on AVX2, so `float4` kernels reach at most half the AVX2 peak; full width needs scalar loops that the auto-vectorizer widens or `v256` with `X86.Fma`. FMA needs `FloatMode.Fast` and an FMA target (NUMERICS-11); SSE4 gets separate multiplies and adds. Avoid matrix sizes that are multiples of large powers of two (cache associativity). Small products (`float4x4`, `float3x3`) are far below the point where packing pays: use `math.mul` (NUMERICS-40).
- Do not apply when: operands fit in L2 (blocking adds nothing) or the product is small (Eigen's threshold: rows plus columns plus depth below 20).
- Backends: Burst X64_SSE4, AVX2, ARMV8A (kernel probed); Mono and IL2CPP (blocking still cuts memory traffic; scalar kernel, not probed).
- Mechanism: each packed element is reused across a whole register tile, and each block stays in the cache level that matches its reuse distance; packing turns strided inputs into the one layout the kernel reads with unit stride.
- Evidence: Burst AVX2, X64_SSE4, ARMV8A (bcl) plus the book (GCC, native Zen 2), E4, E2, I01-F25 (4x8 kernel: 4 `vbroadcastss` and 8 `vfmadd231ps` per step on AVX2 with every accumulator in registers, 8 `fmla` on ARMv8, `mulps`/`addps` on SSE4; native: from 0.42 GFLOPS naive to about 50x, 30% slower at n = 1920 and about 3x at 1536); BLIS and Eigen source, E1, E2, I17-F13 (five loops, packing, block sizes per CPU, small-product thresholds tuned on Haswell).
- Also relevant: LOOPS-15 (register blocking); B01-F11 (homed in burst-jobs) for AVX2 loop width.
- Conflicts: none.
- Knowledge target: new file knowledge/span-simd-concurrency/simd-patterns.md (no knowledge file covers dense products).
- Verify: a Burst blocked product on the test machine (not timed); `IJobParallelFor` over blocks (not probed).

### SIMD-31: On Web expect no SIMD from Burst; only IL2CPP code gets SIMD128, and only with WebAssembly 2023 on and not with Disk Size with LTO
- Class: backend-specific (Web: IL2CPP wasm32/wasm64, Burst WASM32)
- Rule: Burst code on Web has no SIMD128 under any setting: every `IsXXXSupported` is false, so intrinsic ladders run their scalar branch, and `Loop.ExpectVectorized` fails Web builds (LOOPS-26). The only C# that can run SIMD128 on Web is IL2CPP-compiled code that clang auto-vectorizes, and only when Target WebAssembly 2023 is on (default for new 6.6 projects, implied by a Maximum Memory Size above 4 GB) and Code Optimization is not Disk Size with LTO (`-Oz`, no loop vectorizer). Native Web plug-ins: compile with the same flags (`-msimd128 -msse4.2`) and keep to the forms that map to one Wasm operation (lane-wise arithmetic, compares, movemask, packs, `madd_epi16`, immediate shifts, Neon `q`-form basics); variable shifts, gathers, `ptest`-style tests, x86-semantics float-to-int conversions and most 64-bit-register, pairwise, table and structured-load Neon forms are slow emulations or scalar. SIMD128 is one 128-bit width with no rounding or flush-to-zero control.
- Do not apply when: other platforms.
- Backends: IL2CPP Web (clang 22 via Emscripten 4.0.20), Burst WASM32 and WASM64; no Mono on Web.
- Mechanism: clang emits v128 code only with the `simd128` feature, which Unity turns on through the WebAssembly 2023 switch for everything Emscripten compiles; Burst compiles Web code with its own LLVM and has no SIMD128 option. Browsers lower SIMD128 to SSE or Neon at load time, with fix-up sequences where semantics differ.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Native Web code via Emscripten (docs; bundled toolchain) | E1 | Z792-F01 | cost classes of SSE and Neon forms on SIMD128; browser floor Chrome 91, Firefox 89, Safari 16.4 |
| IL2CPP Web and Burst WASM32/WASM64 (6000.6.11f1 Bee toolchain IL, editor strings, 6.6 Manual; Burst E4 via B06-F16 (homed in LOOPS-26)) | E1 | Z792-F02 | `-msimd128 -msse4.2` exactly when WebAssembly 2023 or wasm64 is on; Burst has WASM32 and WASM64 targets but no SIMD128 option; not observed in a built `.wasm` |

- Also relevant: COMPAT-15 and COMPAT-16 (Web rules); LOOPS-04 (what clang vectorizes in IL2CPP output).
- Conflicts: none.
- Knowledge target: knowledge/platforms/web.md:18 (wrong; already in fixes.md: web.md L18); knowledge/platforms/web.md:19 (missing condition; already in fixes.md: web.md L19); knowledge/platforms/web.md (gap; already in fixes.md: web.md L—).
- Verify: Z792-F02's probe: a Web Release build of a loop set with WebAssembly 2023 on and off and Runtime Speed with LTO against Disk Size with LTO, `wasm-dis` counts of v128 operations in IL2CPP and Burst functions, timings in Chrome and Firefox on x64 and an ARM64 phone; whether Emscripten's LTO re-optimizes Burst's Web output.
- Build pass (2026-12-12, Z792-F03, E4; folded 2026-12-17): the Verify's build half done: four 6000.6.11f1 Release Web builds (WebAssembly 2023 on or off, Runtime Speed with LTO or Disk Size with LTO), SIMD128 ops counted per method with the bundled `wasm-dis`. The Rule holds: IL2CPP code gets SIMD128 only with WebAssembly 2023 on plus Runtime Speed with LTO, where an `int` sum, `int` min/max, a `Span<float>` saxpy and `float4` math vectorize, while the same saxpy over `float[]` (array length reloaded after each store under `-fno-strict-aliasing`) and an early-exit byte search stay scalar; Disk Size with LTO (`-Oz`) keeps only `float4` struct math (SLP) for about 3.2 MB (24%) less uncompressed wasm. Burst's Web output is a finished relocatable WASM32 object without simd128, so Emscripten's LTO cannot re-optimize it; a Burst job loop stayed scalar while the IL2CPP copy of the same loop vectorized, and with WebAssembly 2023 off Burst is not linked at all (the job runs as IL2CPP code). Browser timings stay open (fixes.md: platforms/web.md L19 and L—).

### SIMD-32: Test every SIMD path and size class: Burst off, per-target compiles and players, Arm hardware, guard pages, overlap, and a review checklist
- Class: default (measurement and correctness)
- Rule:
  - Method: list edge cases and write tests first (empty input, every length including non-multiples of each vector width, no reads outside the buffer); write the scalar solution; express each scalar step per vector; benchmark several formulations, because the platform-specific one is not always fastest. In Burst first check whether the scalar loop already vectorizes, and mind the accumulator's element width (an `int` accumulator over bytes processes 8 bytes per iteration, a `byte` accumulator 32); for early exits write a per-chunk vector test with intrinsics plus the scalar branch.
  - Paths: run the suite with Burst off (Jobs > Burst > Enable Compilation, `BurstCompiler.Options.EnableBurstCompilation`, or `--burst-disable-compilation`), which runs the managed fallback that Mono and IL2CPP also run (SIMD-09); compile every shipped target with bcl or the Inspector to catch BC1200 and BC1304 (SIMD-05, SIMD-10); execute each x64 tier in a test player built with only that target selected, since no option forces a lower target in the Editor; run Arm paths on Arm hardware; remember Web runs the scalar branch (SIMD-31). Compare Burst and managed results.
  - Overruns: Unity has no guard-page allocator, and Collections safety checks do not cover reads through raw pointers, which is how vector code reads. A test-only helper can allocate through the OS with a no-access page right after the buffer (or before it, for backward loops) and pass the pointer into the Burst function; run such tests in a player or batch runner, because a fault in Burst code ends the process.
  - Overlap: a loop that reads one buffer and writes another must handle overlap. Burst inserts a run-time overlap test with a scalar fallback for may-alias pointers; `[NoAlias]` removes it and makes real overlap undefined (LOOPS-10); managed code has `MemoryExtensions.Overlaps`.
  - Review checklist: correctness against the scalar contract (signed zero, NaN, overflow, endianness); reuse of existing helpers; remainder handling; memory safety (no unchecked unsigned underflow, empty buffers, overlap); no unjustified divergence between architectures; tests for every path; performance claims with numbers. Unity additions: Burst against managed results; `FloatMode.Fast` and per-target FMA change float results (NUMERICS-11); NaN rules of `Math.Max`, `math.max` and a ternary differ (NUMERICS-08); every shipped target compiles and keeps or loses vectorization (LOOPS-26).
- Do not apply when: never (no exception found).
- Backends: Burst (every target); Mono and IL2CPP (fallback path).
- Mechanism: each vector path is a separate implementation of one contract with its own bugs; in Burst the paths exist per compiled target, so a single Editor run exercises only one of them.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| CoreCLR test practice (reference); Burst and Editor settings | E1 | C07-F06 | test classes per width and size; CoreCLR toggles acceleration with environment variables; Unity has none, so Burst off, per-target players and per-target compiles replace them |
| CoreCLR `BoundedMemory` (reference); 6.6 Manual search | E1, E0 | C07-F07 | guard pages catch vector overruns; Unity ships no equivalent; the OS-allocation helper is unbuilt (E0) |
| CoreCLR worked example (Zen 2, .NET 7); Burst X64_SSE4 and ARMV8A probes | E2, E4 | C07-F18 | five vector forms at 0.10-0.13 of scalar time on CoreCLR; in Burst the early-exit loop stays scalar, an `int` accumulator widens bytes (8 per iteration), a `byte` accumulator gives 32, intrinsics give 16 with early exit |
| General review practice; Unity risks via cited findings | E1, E4 | C07-F28 | the seven-step review order plus the Unity-specific checks |
| Managed and Burst (X64_SSE4 probe) | E1, E4 | C07-F16 | overlap rule; Burst's `cmp`/`setb` overlap test before the vector loop |

- Also relevant: MEAS-13 (white-box test cases per code path and alignment); B01-F14 and B06-F15 (homed in burst-jobs) for switching Burst off and selecting targets.
- Conflicts: none.
- Knowledge target: knowledge/measurement/unity-performance-testing.md:1 (missing: SIMD path coverage with Burst off, per-target players and size classes); knowledge/jobs-burst-dots/burst.md:10 (extends: per-target compile checks).
- Verify: the guard-page helper (E0, not built); which target the Editor compiles for on the test machine.

## Conflicts

1. Mono SIMD for `System.Numerics.Vector2/3`: A07-F19 and A06-F19 read Unity's Mono intrinsic table as covering `Vector2/3/4`; D06-F01 shows the type-marking step in `class-init.c` admits only `Vector4` (the `Vector2`/`Vector3` line is commented out), so their table entries never apply. Settled by D06-F01's Mono IR dumps (E4: `Vector3 +` is 129 bytes with a call, `Vector2 +` 204 bytes of scalar code). SIMD-02.
2. macOS Apple-silicon Burst level: G14-F02 left it open; G14-F09 reads `BurstAotCompiler.CollectCombinations` (IL) and compiles the macOS HALFFP slice: fixed at ARMV8A_AARCH64_HALFFP with no setting. Settled. SIMD-07.
3. Neon store intrinsic: G14-F08 (Arm's Learning Path, Burst 1.8.28) says Burst has no store intrinsic and casts a pointer; G14-F01 and G14-F08's own E4 check list `vst1_u8` in the 6.6 module. Settled: the claim is outdated for Burst 2.0. SIMD-19.
4. Arm mask shape: I08-F05 (weighted pairwise-add tree for a 64-bit mask over 64 bytes); E09-F13 and Z680-F02 (`shrn #4` for the first match, `0x8888...` to iterate all matches; Z680-F02's source found no consistent advantage for the pairwise-add tree); Z131-F08 (the `vsri` shape ties with the tree within 10% in Burst because `vld4q` is missing); I11-F04 (AND plus `addv` for 4-lane masks). Settled by use case: any-test per block with `umaxv` or `umaxp`, the first position with `shrn`, all positions with `shrn` plus `0x8888...`, a 64-bit mask over 64 bytes with the pairwise-add tree, a 4-lane table index with AND plus `addv`. Open: the relative speed of `umaxp` and `umaxv` and of the 64-byte shapes per Arm core; needs timing on Arm hardware, which the project does not have. SIMD-19.
5. Mono `math.tzcnt` against a table: NUMERICS-29's rule says the managed bit functions are "as fast as hand tables on x64 Mono", following F02-F09's title. F02-F09's own conditions and I06-F10's timing (5.0-7.2 ns against 2.2-2.4 ns per set bit, test machine, indicative) show a 64-bit De Bruijn `tzcnt(ulong)` about twice as fast as `math.tzcnt(ulong)` on x64 Mono. Settled: the findings agree; NUMERICS-29's sentence holds for the 32-bit forms only and should name the `tzcnt(ulong)` exception (see New errors). SIMD-20.
6. Default x64 Burst AOT targets: B15-F05 (Manual: SSE2 plus SSE4) against Z059-F06 (6.6 IL: SSE2 plus AVX2), both homed in burst-jobs; cited here because SIMD-05, SIMD-06 and SIMD-25 depend on it. Open (also in numerics.md Conflicts and fixes.md). Settles by reading the Burst target list of a 6.6 Windows player built with default settings; G14-F09's IL reading (the macOS x64 slice uses the ticked x64 levels, X64_SSE2 when none is ticked) is a lead for which settings field to read.
   - Settled (2026-12-17, Z793-F05): a default 6000.6.11f1 Windows x64 player ships X64_SSE2 and AVX2, no X64_SSE4 (E4, `lib_burst_generated.txt`; only without a saved `BurstAotSettings_*.json`); Z059-F06 holds, B15-F05 is wrong for 6.6 (SIMD-05, SIMD-06, SIMD-25 Build pass lines).
7. `math.bitmask(bool4)` cost on AArch64: B15-F10 "about 17 instructions", C07-F21 "about 13 per iteration", I11-F04 "22 in the function (about 17 for the mask)", M06-F02 57 for a hit path with four calls. Settled: different counting scopes (mask only, loop iteration, whole function, four calls); all agree it is many instructions against one `movmskps` on x64. SIMD-16, SIMD-19.
8. `float3` against `float4`: B03-F21 (homed in NUMERICS-15; the Mathematics manual prefers 4-wide types) against K07-F07 (`float3` faster in a memory-bound Burst 1.0 loop). Settled by condition: the 4-wide advice counts instructions and holds for register-resident and compute-heavy math; streamed arrays are bandwidth-bound, and SoA beats both. K07-F07's timing is E3 (2019); re-timing on 6.6 is in SIMD-15 Verify.

## Dropped

- F05-F07: CoreCLR and modern Mono reference for `IsSupported` folding; its Unity form (only Burst has the per-target constant model; the ladder ends in plain C#) duplicates SIMD-05 and SIMD-09, which rest on B06-F02 to B06-F05 and D06-F01 at E4.
- E08-F08: CoreCLR .NET 10 instruction-set list (SVE, APX, AVX10.2, GFNI, VPCLMULQDQ); its Unity form (no route; plan for Burst's fixed AVX2 and Neon targets) duplicates SIMD-03, which rests on B06-F01, A06-F21, C07-F01 and G11-F06.

## Re-home

None.

## New errors

Not yet in fixes.md:
- knowledge/span-simd-concurrency/simd.md L33 "Burst vectorizes automatically with per-platform SIMD (including NEON)": missing condition. A loop that builds a bit mask from bytes (`m |= (ulong)(p[i] == c ? 1u : 0u) << i`) is vectorized into long widening and shift code (a 27-instruction loop run 16 times per 64 bytes on SSE4, about 100 instructions on AVX2, about 200 on ARMv8) and never into `pmovmskb`; byte masks need the compare-and-movemask intrinsics. I08-F06 (E4). The existing L33 entries list other conditions, not this one.
- knowledge/span-simd-concurrency/simd.md L17 `Vector.Dot(acc, Vector<float>.One)` as the horizontal sum: missing condition for Unity. In Burst, horizontal work belongs after the loop as a shuffle tree (`math.csum` is one; `math.cmin`/`cmax(float4)` is a serial chain), and `dpps` is avoided. D06-F11 (E4), I11-F05 (E1, E2, E4), E09-F07 (E2).
- research/merged/numerics.md NUMERICS-29 (a merged candidate, not a knowledge line): "as fast as hand tables on x64 Mono" needs the exception that `math.tzcnt(ulong)` runs at about half the speed of a De Bruijn table on x64 Mono. F02-F09 (E5, its conditions), I06-F10 (E4, indicative timing).
- External, no knowledge line: the 6.6 Manual's `movemask_ps` example passes the loaded vector instead of the compare result, so it returns the sign bits of the data. B06-F06 (E1, E4). Relevant if a knowledge file copies that example.
- Bookkeeping (merged files): LOOPS-26's Evidence line calls B06-F16 "homed in the simd merge", but homes.md and the simd tagged list home it in loops, and LOOPS-26 itself is its home; numerics.md's Coverage lists C07-F23 under simd, but C07-F23 is homed in LOOPS-14.

Existing fixes.md entries that these findings now back (the entries say unverified or list no findings): simd.md L3 (SIMD-03, SIMD-15: in Unity at most 8 float lanes per instruction, on the AVX2 target only), simd.md L21 (C07-F01: `Vector512` arrived in .NET 8), optimization-ladder.md L5 on L11's 4-16x (SIMD-03), burst.md L3 "ARM NEON" (B06-F02, G14-F02, G14-F09), burst.md L— item 4, intrinsics (SIMD-05, SIMD-09 to SIMD-11).

## Coverage

Findings tagged simd but homed in another topic (research/merged/homes.md; appended by merge-coverage.cjs):

- algorithms-collections: E03-F18, E06-F11, E06-F12, E07-F25, I01-F20, I01-F21, I01-F22, J09-F05, J15-F01, Z092-F07, Z118-F07, Z326-F02
- burst-jobs: B01-F03, B01-F04, B01-F11, B06-F09, B14-F22, K04-F27
- compiler: E06-F03, H01-F12, H02-F01, H03-F15, I02-F31
- concurrency: B13-F13, G07-F08, J06-F12
- cpu-architecture: G04-F06, G04-F10, G04-F12, G07-F01, G07-F03, G07-F10, G11-F01, G11-F03, G11-F04, G11-F05, G11-F14, G11-F15, I11-F13, Z790-F02, Z790-F10
- csharp-general: C12-F13, Z782-F04
- interop-unsafe: C07-F15
- loops: B06-F07, B06-F11, B06-F13, B06-F16, B08-F03, B08-F04, B15-F14, C07-F05, C07-F10, C07-F11, C07-F12, C07-F23, D06-F08, D06-F09, D06-F10, E02-F04, E02-F05, E05-F07, G02-F09, G04-F08, G07-F11, G11-F02, G11-F12, G14-F06, H01-F03, H01-F04, H02-F02, H02-F03, H02-F04, H02-F05, H02-F06, H02-F07, H02-F08, H02-F09, H02-F10, H02-F11, H02-F13, I01-F01, I01-F02, I01-F08, I01-F24, I08-F11, I11-F01, I11-F02, I16-F02, I16-F04, I17-F14, M06-F01, M06-F05, Z069-F02, Z069-F03, Z118-F04, Z326-F03, Z326-F08, Z341-F02, Z341-F05, Z341-F07
- measurement: C07-F08, H05-F04, O05-F02
- memory-layout: D04-F11, E04-F17, G07-F04, I01-F07, I02-F14, Z793-F03
- numerics: A01-F12, B01-F08, B01-F09, B01-F10, B03-F21, B03-F22, B06-F14, B15-F03, B15-F04, B15-F06, B15-F13, D06-F04, D06-F05, D06-F12, E03-F10, F10-F02, G02-F04, G02-F06, G04-F09, G11-F11, G14-F10, I01-F04, I01-F29, I01-F35, I01-F36, I01-F40, I06-F02, I06-F08, I06-F12, I15-F02, I15-F05, I15-F06, I15-F07, I17-F01, I17-F02, I17-F04, I17-F05, I17-F06, I17-F09, I17-F10, I17-F16, M02-F04, Z059-F04, Z069-F06, Z162-F01, Z162-F02, Z326-F05, Z680-F05
- strings-serialization: C02-F35, E01-F10, E02-F11, E03-F15, E04-F18, E06-F10, E07-F26, E07-F29, E08-F15, E09-F11, I06-F13, I08-F01, I08-F02, Z092-F08, Z131-F10, Z771-F05
- unity-compat: A01-F06, A02-F09, A02-F10, A02-F12, A04-F02, A04-F08, A09-F22, A10-F03, A10-F05, A11-F01, E02-F01, J02-F07, J02-F10
