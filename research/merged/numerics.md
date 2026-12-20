# Merged candidates: numerics

Status: done (ID check passed: all 249 input finding IDs appear exactly once across Candidates Evidence lines, Dropped and Coverage; no unknown IDs. research/findings/Z386.md is still partial, so later Z386 rows tagged numerics are not included)
Inputs: 249 findings read (every finding in research/findings/*.md whose Topics line includes numerics), plus the numerics entries in research/HANDOFF.md; 2026-12-12

## Candidates

### NUMERICS-01: Do not use Mathf.Round on IL2CPP for values just below a half or for odd values in [2^23, 2^24)
- Class: hard
- Rule: On IL2CPP, `Mathf.Round` returns wrong results for some inputs (`Mathf.Round(0.49999997f)` = 1, `Mathf.Round(-0.49999997f)` = -1, `Mathf.Round(8388609f)` = 8388610), and `Math.Round(double)` is wrong for odd values above 2^52. Where such inputs can occur, use `Mathf.RoundToInt` (correct for floats on both backends) or, for round-half-up, `(int)Math.Floor((double)x + 0.5)`; never `Mathf.Floor(x + 0.5f)`, which repeats the float rounding error. Keep `Mathf.Round`/`RoundToInt` out of hot IL2CPP loops (10-17 ns against 2-4 ns for the floor form).
- Do not apply when: the code runs only on Mono (Mono returns 0, 0, 8388609), or the value range provably cannot reach these inputs.
- Backends: IL2CPP on MSVC x64 (timed and generated code) and clang ARM64 (asm); every IL2CPP target not built with Arm Compiler; Mono correct; Burst not covered.
- Mechanism: libil2cpp's `bankers_roundf` (used unless built with Arm Compiler) checks for an exact half with `modf`, otherwise returns `floorf(x + 0.5f)` (`ceilf(x - 0.5f)` below zero); the float addition rounds first.
- Evidence: IL2CPP x64 E5, IL2CPP ARM64 E4, Mono x64 E5 (Z326-F07)
- Conflicts: none. Open decision from research/HANDOFF.md: whether to report the libil2cpp bug to Unity (Mark decides).
- Knowledge target: proposed new file knowledge/compiler-runtime/numeric-correctness.md; missing (no numerics file exists on origin/main).
- Verify: an IL2CPP player on x64 and ARM64 prints the three `Mathf.Round` values and `Math.Round(4503599627370497.0)`; compare with a Mono player.
- Verify result (2026-12-17, class A (x64 part) and D (ARM64 part)): the x64 run exists: IL2CPP returns the wrong values and Mono the correct ones (Z326-F07, E5); an ARM64 IL2CPP run is hardware-limited, the ARM64 claim stays the clang asm reading (E4) and the rule states the limit.

### NUMERICS-02: Clamp and handle NaN before casting a float or double to an integer
- Class: hard
- Rule: Before an unchecked cast from float or double to an integer type, clamp the value to the target range and decide what NaN maps to, whenever the value can leave that range. Cast negative values to a signed type first, never straight to an unsigned type. `Mathf.FloorToInt(3e9f)` returns int.MinValue, not int.MaxValue.
- Do not apply when: the value is in range by construction (already clamped, bounded input).
- Backends: Mono x64 and IL2CPP x64: `cvttss2si` returns int.MinValue for out-of-range values and NaN. IL2CPP clang ARM64: saturates, NaN gives 0. IL2CPP MSVC ARM64: still emulates the x86 results. `(uint)-1f` is 0 on ARM64 and 4294967295 on x64. Burst: LLVM `fptosi`/`fptoui` give poison, the instruction is per target. C# 9 leaves the unchecked result unspecified.
- Mechanism: C# does not specify out-of-range unchecked conversions, so each backend emits the target's own convert instruction or libil2cpp's conversion macros, which differ in saturation and NaN handling.
- Evidence: IL2CPP ARM64 E4, x64 source E1 (Z163-F04); Mono and IL2CPP E1 (A16-F19)
- Conflicts: A16-F19 says IL2CPP emulates x86 results on ARM; Z163-F04 shows only MSVC ARM64 does (see Conflicts).
- Knowledge target: proposed new knowledge/compiler-runtime/numeric-correctness.md; missing.
- Verify: a player test casts NaN, 3e9f, -1f and -3e9f to int and uint on x64 and ARM64, on Mono and IL2CPP, and in a Burst job.
- Verify result (2026-12-17, class C, deferred (x64 run, Burst job) and D (ARM64 run)): no rule change, because the rule is to clamp and decide NaN before every cast whatever each backend returns; the per-backend results rest on source and asm (A16-F19 E1, Z163-F04 E4), and ARM64 saturation is hardware-limited.

### NUMERICS-03: Convert through a signed 32-bit type when converting unsigned or 64-bit integers to and from float in hot x86 code
- Class: architecture-specific
- Rule: In hot code on x86-64, write `(float)(int)u` instead of `(float)u` (and the matching double and 64-bit forms) when the value fits in int; unsigned and float-to-ulong conversions are emulated.
- Do not apply when: the value can exceed the int range; ARM64 targets (one instruction for every form).
- Backends: Mono x64: float-to-ulong and unsigned conversions go through icalls such as `mono_fconv_u8`. Burst x86 (SSE4, AVX2): uint to float and back is 5-6 vector operations per conversion; ARM64 one instruction. IL2CPP x86: same hardware limit (not verified).
- Mechanism: x86-64 before AVX-512 has no unsigned integer to float conversion instruction, so compilers emulate it.
- Evidence: Mono x64 E1 (E07-F07); Burst E4 (G02-F04)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/math-library-costs.md; missing.
- Verify: Burst Inspector asm of a uint-to-float loop on AVX2 and ARMv8; Mono JIT dump of `(ulong)f`.
- Verify result (2026-12-17, class A): Burst asm of the unsigned conversions on x86 (5-6 vector operations) and ARM64 (one instruction) is G02-F04 (E4); Mono's `(ulong)f` icall path is E07-F07 (E1, source read, not a JIT dump).

### NUMERICS-04: Guard integer division against zero and MinValue / -1 before dividing in Burst and IL2CPP code
- Class: hard
- Rule: In Burst and IL2CPP code, check every run-time divisor for zero (and signed `MinValue / -1`) before the division or remainder; never rely on DivideByZeroException there, and never place the check after the division.
- Do not apply when: the divisor is a nonzero constant or proven nonzero; Mono-only code (Mono throws, but catching it is still not a control-flow tool).
- Backends: Burst, all targets: no zero or overflow check, even with safety checks ForceOn; x64 faults in hardware (crash), ARM64 `sdiv` returns 0; the optimizer deletes a check placed after the division. IL2CPP: DivideByZeroChecks is off by default, so the division is plain C++ with undefined behaviour. Mono: throws DivideByZeroException.
- Mechanism: LLVM `sdiv`/`udiv` by zero is undefined behaviour, and IL2CPP emits a plain C++ `/` without the runtime check.
- Evidence: Burst x64 and ARM64 E4 (B03-F05, H03-F16); IL2CPP E4 (A08-F04)
- Conflicts: none for this rule (the Mono check style is listed under Conflicts).
- Knowledge target: knowledge/compiler-runtime/il2cpp-generics-limits.md:12 agrees (DivideByZeroChecks defaults off); knowledge/compiler-runtime/il2cpp-check-stripping.md:8 shows the option and :15 the discipline, both missing the undefined-behaviour consequence and the Burst behaviour.
- Verify: Burst Inspector of a division followed by a zero check with ForceOn (check removed); IL2CPP generated C++ of `a / b` (no check).
- Verify result (2026-12-17, class A): Burst division has no check even with safety checks forced on, and the optimizer may delete a later check (H03-F16, B03-F05, E4); IL2CPP emits plain C++ `/` (A08-F04, E4).

### NUMERICS-05: Keep -checked+ off; wrap only overflow-sensitive arithmetic in local checked blocks
- Class: default
- Rule: Do not add `-checked+` to runtime assemblies (csc.rsp or Additional Compiler Arguments); put `checked(...)` or a `checked { }` block only around arithmetic on untrusted sizes, counts or money. `checked` never covers shifts, bitwise operators, float arithmetic or pointer arithmetic; `decimal` and integer division by zero always throw.
- Do not apply when: a test or tool assembly enables checked arithmetic for itself.
- Backends: Mono and IL2CPP (IL level: `add.ovf`, `mul.ovf`, `conv.ovf.*` on every operation, including loop counters); Burst compiles the same IL (its handling of `.ovf` not verified); C# 9.
- Mechanism: `-checked+` makes Roslyn emit overflow-checking opcodes for every integer `+ - *` and narrowing cast, each a compare and branch.
- Evidence: IL E4 (A03-F04, A16-F20)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/numeric-correctness.md; missing.
- Verify: IL of a loop with and without `-checked+`; Burst Inspector of a `checked` block.
- Verify result (2026-12-17, class A): `add.ovf`/`mul.ovf` and `conv.ovf.*` appear in the IL of `-checked+` and `checked` code (A03-F04, A16-F20, E4); Burst maps `add.ovf`/`conv.ovf` to ordinary arithmetic and never checks overflow (B03-F05, E4), so the Backends line "its handling of `.ovf` not verified" is stale: candidate text wrong: Burst's `.ovf` handling is answered by B03-F05.

### NUMERICS-06: Know the integer semantics before replacing operations: signed division by powers of two, shift masking, promotion, Abs(MinValue)
- Class: hard
- Rule: Replace `x / 2^k` and `x % 2^k` with a shift or mask only when x is unsigned or proven non-negative (signed forms need a sign fix-up and give different results for negative x). Shift counts are masked to 5 (int) or 6 (long) bits. `byte`/`short` arithmetic is promoted to int. `Math.Abs(int.MinValue)` throws in managed code, while Burst and `math.abs` return int.MinValue.
- Do not apply when: the operand type is already unsigned.
- Backends: general managed (Mono, IL2CPP) for the C# semantics; Burst x86-64 SSE4/AVX2 and ARM64 for `math.abs` and the codegen of signed power-of-two division.
- Mechanism: C# defines truncating signed division and masked shift counts; the compilers emit extra fix-up instructions for signed power-of-two division to keep that meaning.
- Evidence: IL E4, C# spec E1 (A16-F18); Burst E4 (I01-F37)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/numeric-correctness.md; missing.
- Verify: Burst Inspector of `x % 8` for int vs uint; unit test of `Math.Abs(int.MinValue)` on Mono and `math.abs` in Burst.
- Verify result (2026-12-17, class A): Burst asm of signed `% 2^k` needing a sign fix-up and of `Math.Abs(int)` without an `int.MinValue` check is I01-F37 (E4); the C# semantics (masked shifts, promotion, managed `Math.Abs(int.MinValue)` throwing) are A16-F18 (E4/E1).

### NUMERICS-07: Write IEquatable<T> for structs with float fields used as keys; test NaN with the right idiom per float mode
- Class: hard
- Rule: Every struct with float or double fields used as a dictionary or set key implements `IEquatable<T>` with `float.Equals` semantics: default struct equality treats a NaN field as equal to itself on Mono and as unequal on IL2CPP, so a NaN key is stored twice on IL2CPP and `ContainsKey` returns false. To test NaN in managed code `f != f` avoids the `float.IsNaN` call; in Burst use `math.isnan`, which survives FloatMode.Fast. `x + 0f` is not a no-op (it turns -0 into +0) and is kept in Default float mode.
- Do not apply when: the struct never holds NaN and the project accepts the Mono/IL2CPP difference; `f != f` under Burst FloatMode.Fast (folded to false).
- Backends: Mono and IL2CPP, all ISAs (equality); Burst x86-64 and ARM64 (`x + 0f`, `math.isnan`).
- Mechanism: the runtimes' `ValueType.Equals` compare float fields differently (Mono bitwise, IL2CPP by value); IEEE 754 keeps signed zero, so `x + 0f` changes -0.
- Evidence: Mono and IL2CPP source E1 (D12-F02); IL E4 (E03-F22); Burst E4 (I01-F34)
- Conflicts: none (`f != f` versus Fast mode is a condition, see NUMERICS-11).
- Knowledge target: knowledge/algorithms/collection-internals.md is missing the float-key rule; proposed new knowledge/compiler-runtime/numeric-correctness.md.
- Verify: an IL2CPP player adds the same NaN key twice to `Dictionary<S, int>` (runtime confirmation exists in Z680-F01, an algorithms-collections finding).
- Verify result (2026-12-17, class A): the run exists: default struct equality with a NaN field, Mono against IL2CPP, on x64 players (Z680-F01, E5); source reading D12-F02 (E1).

### NUMERICS-08: Choose min, max and clamp by their NaN and signed-zero contract, then by target
- Class: backend-specific
- Rule: The float min/max/clamp functions differ in NaN and signed-zero results; pick the one whose contract the code needs, then the fastest on the target. `math.clamp` and `math.saturate` turn NaN into the upper bound; `Mathf.Clamp` propagates NaN. Burst x86: `Mathf.Min` or a ternary `a < b ? a : b` is one `minss`; ARM64: `math.min` is one `fminnm`. `Math.Min(float)` and `MathF.Min` are the slowest on every target (NaN handling). Results for `-0`/`+0` differ between managed code, Burst x86 and Burst ARM64: canonicalize zeros (`x + 0f`) before hashing or comparing results across machines.
- Do not apply when: integer min/max (one instruction everywhere); lockstep or hashed results make the hard part apply always.
- Backends: Burst X64_SSE2/SSE4/AVX2, ARMV8A, ARMV7A; Mono x64 (run); IL2CPP through MSVC x64 and clang ARM64 (equivalent C).
- Mechanism: x86 `minss` returns the second operand for NaN and equal zeros, ARM `fminnm` follows IEEE minNum, and the BCL `Math.Min(float)` adds explicit NaN and sign checks; each library maps to a different one.
- Evidence: Burst E4 (B03-F22, B15-F09, Z162-F01); Mono x64 and Burst x64 E5 (Z680-F05)
- Conflicts: contradicts knowledge/compiler-runtime/branch-optimization.md:7 (see Conflicts).
- Knowledge target: knowledge/compiler-runtime/branch-optimization.md:7 contradicts it ("Use the BCL versions of Math.Min/Max/Clamp (already optimal and vectorizable)"); proposed new knowledge/compiler-runtime/numeric-correctness.md for the NaN and zero table.
- Verify: Burst Inspector of each min form on AVX2 and ARMv8; a run that prints min(-0, +0) and min(NaN, 1) per form and backend.
- Verify result (2026-12-17, class A): Burst asm of each min/max/clamp form on x64 and ARM64 is Z162-F01 and B15-F09 (E4); the printed min(-0, +0) results on Mono x64 and Burst x64, with ARM64 from asm, are Z680-F05 (E5, E4).

### NUMERICS-09: Respect float precision limits: integers above 2^24, long-running clocks, Mathf.Epsilon
- Class: hard
- Rule: float represents integers exactly only up to 2^24 (16,777,216); keep frame counters, ticks and long-running time as int, long or double (`Time.timeAsDouble`), not float. `Mathf.Epsilon` is the smallest denormal, not machine epsilon: never use it as a comparison tolerance. Compare floats with a tolerance chosen for the value's scale; `Mathf.Approximately`'s relative tolerance fails near zero.
- Do not apply when: values are known to stay small (for example a normalized timer reset each level).
- Backends: all backends and ISAs (IEEE 754 binary32); UnityEngine and Unity.Mathematics in 6000.6.
- Mechanism: binary32 has a 24-bit significand, so spacing between floats grows with magnitude (1 at 2^24, about 0.0078 at 65,536 s of time).
- Evidence: all backends E1 (I01-F33)
- Conflicts: none
- Knowledge target: knowledge/unity-api/time-delta-handling.md is missing the precision note (it covers caps and smoothing only); proposed new knowledge/compiler-runtime/numeric-correctness.md for Epsilon and tolerances.
- Verify: unit test: `16777217f == 16777216f`; a float time accumulator diverging from `Time.timeAsDouble` after hours.
- Verify result (2026-12-17, class A): pure binary32 arithmetic, so `16777217f == 16777216f` and the spacing growth follow from IEEE 754 (I01-F33, E1); no probe changes the rule.

### NUMERICS-10: For lockstep, replays and cross-platform hashes, use fixed point or Burst FloatMode.Deterministic, never plain float on Mono or IL2CPP
- Class: hard
- Rule: Simulation results that must match across machines or backends (lockstep netcode, replays, hashes of state) use fixed-point integers (bit-identical everywhere; Q16.16 vectorizes in Burst) or Burst with `FloatMode.Deterministic` on every entry point that computes them. Plain float math on Mono and IL2CPP is not reproducible: Mono computes in double, IL2CPP's Mathf functions call each platform's C library, and only Burst Fast fuses multiply-adds.
- Do not apply when: results stay on one machine and are not compared or replayed.
- Backends: Mono x86-64, ARM64, ARMv7 (float math in double; 32-bit x86 uses x87); IL2CPP all platforms (C library float kernels differ in the last bit); Burst all targets (Default mode may differ between AVX2 and SSE4 kernels; Fast contracts FMA).
- Mechanism: the Unity Mono player runs with `-O=-float32`, so float operations are evaluated in double and rounded later; IL2CPP's C++ shape blocks FMA contraction but calls platform `sinf` and similar.
- Evidence: Mono E4 (A07-F04); Burst E4 (I01-F36)
- Conflicts: A16-F19 vs A07-F04 on Mono float32 mode, settled 2026-12-18 by V07-F05 (Mono x64 player JIT code of a float add in double; cause not isolated; see Conflicts).
- Knowledge target: knowledge/networking/latency-prediction.md:18-22 (Determinism section, [HARD RULE] at :20) is missing the float backend specifics; proposed new knowledge/compiler-runtime/numeric-correctness.md.
- Verify: run the same simulation step on Mono, IL2CPP x64 and IL2CPP ARM64 and compare state hashes; Burst Deterministic on AVX2 vs ARMv8.
- Verify result (2026-12-17, class C, deferred (x64 Mono, IL2CPP and Burst hash compare) and D (ARM64 and cross-ISA compare)): no rule change, because the rule already forbids plain float for cross-machine state; the Mono double evaluation and IL2CPP C-library differences are A07-F04 and I01-F36 (E4), and an ARM64 or cross-ISA hash comparison is hardware-limited.

### NUMERICS-11: Use Burst FloatMode.Fast only where results may change, and never on code that tests for NaN or infinity or compensates rounding
- Class: conditional
- Rule: `FloatMode.Fast` allows reciprocals, reassociation and FMA contraction; use it only for code whose results may change in the last bits and that is verified with a tolerance. Never use it on code that relies on `math.isfinite`, `math.isinf` or `x != x` (folded to constants; `math.isnan` survives), on Kahan or other compensated summation (the compensation is deleted), or on hand-written range reductions and polynomials (constants are collapsed and the evaluation order changes).
- Do not apply when: the job has no float math; results must be reproducible (NUMERICS-10).
- Backends: Burst x64 SSE4/AVX2 and ARMv8-A (observed); not Mono or IL2CPP (no fast-math mode).
- Mechanism: Fast sets LLVM fast-math flags (nnan, ninf, reassoc, contract, arcp), which let the optimizer assume no NaN or infinity and reorder operations.
- Evidence: Burst E4 (B01-F08, B15-F06, B15-F07, I01-F32, I17-F09)
- Conflicts: none
- Knowledge target: knowledge/jobs-burst-dots/burst.md is missing any FloatMode guidance; proposed new knowledge/jobs-burst-dots/burst-float-modes.md.
- Verify: Burst Inspector of `isfinite` and a Kahan loop in Default and Fast; a test comparing Fast results with a double reference.
- Verify result (2026-12-17, class A): `isfinite`/`isinf`/`x != x` folded to constants under Fast and Kahan compensation deleted are B15-F07, I01-F32 and I17-F09 (Burst asm, E4); the tolerance test against a double reference is a usage step, not a probe.

### NUMERICS-12: Put FloatMode, FloatPrecision and the target on every Burst entry point, not on helpers
- Class: hard
- Rule: Set float mode and precision on each `[BurstCompile]` job or function-pointer entry point; a helper method's own `[BurstCompile(FloatMode = ...)]` is ignored when it is called from another entry point, even with `NoInlining`.
- Do not apply when: the whole project uses one float mode set by every entry point already.
- Backends: Burst 2.0.0; observed on x64 SSE4 and AVX2 (AArch64 same mechanism).
- Mechanism: Burst compiles each entry point as one unit with its options and clones callees into it, so a callee takes the caller's mode.
- Evidence: Burst E4 (I17-F11, Z059-F03)
- Conflicts: none
- Knowledge target: proposed new knowledge/jobs-burst-dots/burst-float-modes.md; missing.
- Verify: Burst Inspector of a Fast entry point calling a Default-marked `NoInlining` helper (the helper body shows fast-math folding).
- Verify result (2026-12-17, class A): a helper called from a Fast entry point is compiled Fast even when `NoInlining` and Default-marked (I17-F11, Z059-F03, E4).

### NUMERICS-13: Use FloatMode.Deterministic only where reproducibility pays for its cost, and know its limits
- Class: conditional
- Rule: `FloatMode.Deterministic` wraps each entry point in an FTZ setup, disables loop auto-vectorization (integer loops included), ignores `FloatPrecision.Low`, uses 1-ulp portable kernels with `FloatPrecision.High`, and rejects explicit intrinsics (error BC1305). On ARMv7 it sets no flush-to-zero and gives no diagnostic, so it is not reproducible there. Use it only on the entry points whose results must match across machines.
- Do not apply when: the code is not part of reproducible state; ARMv7 builds that need cross-device determinism (use fixed point, NUMERICS-10).
- Backends: Burst 2.0.0; x64 SSE4/AVX2 and ARMv8-A observed; ARMv7 differs.
- Mechanism: Deterministic switches math calls to portable kernels and turns off transformations whose results depend on vector width.
- Evidence: Burst E4 (B01-F09, Z059-F04, Z059-F05)
- Conflicts: none
- Knowledge target: proposed new knowledge/jobs-burst-dots/burst-float-modes.md; missing; knowledge/networking/latency-prediction.md:18-22 missing the link.
- Verify: Burst Inspector of a vectorizable loop in Default and Deterministic; ARMv7 asm shows no FPSCR setup.
- Verify result (2026-12-17, class A): Deterministic disables loop vectorization and wraps entry points with flush-to-zero (B01-F09, E4); on ARMv7 it compiles with no FTZ setup and no diagnostic (Z059-F05, E4); BC1305 and ignored `Low` are Z059-F04 (E4).

### NUMERICS-14: Know what FloatPrecision changes before relying on it
- Class: conditional
- Rule: `FloatPrecision.Standard` gives about 3.5 ulp (SLEEF u35), `High` about 1 ulp (u10). `Low` changes only `sin`, `cos`, `pow`, `exp10` and `fmod` (about 350 ulp); its `fmod` is wrong once |x/y| reaches 2^31, and its `pow` drops the NaN and infinity special cases. Use Low only where those functions dominate and inputs are bounded; verify against a double reference.
- Do not apply when: other transcendentals dominate (Low does not change them); Deterministic mode (Low ignored).
- Backends: Burst 2.0.0; AVX2, SSE4, ARMv8-A.
- Mechanism: FloatPrecision selects SLEEF kernel variants per function, and only some functions have a Low variant.
- Evidence: Burst E4 (B01-F10, B15-F08, I17-F07, Z069-F06)
- Conflicts: B15-F08 and I17-F07 describe Low as wider; Z069-F06 resolves it (see Conflicts).
- Knowledge target: proposed new knowledge/jobs-burst-dots/burst-float-modes.md; missing.
- Verify: Burst Inspector of each function under Standard, Low and High; error test of Low `fmod` near 2^31.
- Verify result (2026-12-17, class A): `Low` changes only sin, cos, exp10, pow and fmod; Standard 3.5 ulp, High 1 ulp (B01-F10, I17-F07, Z069-F06, E4); the `fmod` failure at |x/y| >= 2^31 comes from the Low kernel's asm (Z069-F06, E4), not from a run, and the rule says to verify against a double reference.

### NUMERICS-15: In Burst use Unity.Mathematics math functions and types; outside Burst they bring no speedup
- Class: backend-specific
- Rule: Inside Burst code use `Unity.Mathematics` types and `math.*` functions: `Mathf` and `System.Math` calls compile to double-precision kernels at half the vector lanes, and `Matrix4x4 *` stays an out-of-line call. Batch transcendental calls (`sin`, `exp`, `log`, `pow`) over arrays so they vectorize; they are SLEEF calls in scalar code, and `math.fmod` is computed in double. Outside Burst, `math` transcendentals call `System.Math` in double, so switching from `Mathf` gains nothing there; `float4x4` products are memcpy plus scalar math on Mono and scalar C++ on IL2CPP. Converting between UnityEngine and Mathematics types is an inlined field copy, so convert at the job boundary.
- Do not apply when: the code never runs in Burst and is not planned to (keep the project's existing types).
- Backends: Burst x64 SSE2/SSE4/AVX2 and AArch64 (asm); Mono and IL2CPP all ISAs (call targets); Unity.Mathematics module 6000.6.
- Mechanism: Burst treats `math` methods as intrinsics and lowers them to LLVM operations or float SLEEF kernels; `Mathf` forwards to `System.Math` in double, and outside Burst `math` does the same.
- Evidence: Burst E4 (B15-F03, B15-F04, D06-F04, B03-F21); Mono and IL2CPP E4 (B15-F02, I17-F15); Burst vs IL2CPP jobs E3 (K07-F08); all backends E1 (B15-F19)
- Conflicts: none
- Knowledge target: knowledge/jobs-burst-dots/burst.md:8 agrees ("prefer Unity.Mathematics over Mathf/Vector3") but is missing the reason (double kernels) and the outside-Burst caveat; proposed new knowledge/compiler-runtime/math-library-costs.md for the per-backend table.
- Verify: Burst Inspector of a `Mathf.Sin` loop and a `math.sin` loop on AVX2 and ARMv8; IL call targets of `math.sin` in the module DLL.
- Verify result (2026-12-17, class A): Burst asm of `Mathf` against `math` loops and the IL call targets of `math.*` outside Burst are B15-F03, B15-F04, B15-F02, D06-F04 and I17-F15 (E4); conversion is an inlined field copy (B15-F19, E1).

### NUMERICS-16: On Mono, keep Math/MathF icalls, Mathf.Approximately and native UnityEngine math out of hot loops
- Class: backend-specific
- Rule: In hot code that runs on Mono, avoid calls that are icalls or native transitions: `MathF.*` and the float overloads such as `Math.Abs(float)` (each goes through a wrapper of about 300 bytes), `Mathf.Abs` (about 9 ns), `Mathf.Approximately` (about 120-230 ns), `Mathf.Pow(x, 2f)` (about 50 ns), and the UnityEngine methods that are internal calls (`Quaternion.Euler`, `Slerp`, `LookRotation`, `Matrix4x4.inverse`, `TRS`, `Bounds.Contains` and others). Use the double `System.Math` forms that the x64 JIT inlines (`Sqrt`, `Abs`, `Floor`), write simple helpers with `[MethodImpl(MethodImplOptions.AggressiveInlining)]` (`Mathf` has none), or move the loop into Burst. On ARM64 Mono no math call is an intrinsic.
- Do not apply when: the code runs only on IL2CPP or in Burst; cold code.
- Backends: Mono x64 (timed); Mono ARM64 and 32-bit x86 have fewer or no math intrinsics; .NET Standard 2.1 profile.
- Mechanism: the Unity Mono JIT replaces only a short list of double `Math` methods with instructions; every other math method is a managed-to-native icall with an LMF frame and an interruption check, which also blocks inlining of its caller.
- Evidence: Mono x64 E5 (Z326-F06); Mono E4 (F02-F10, F03-F04, F10-F02, B19-F15, A07-F07); Mono source E1 (A07-F18)
- Conflicts: none
- Knowledge target: knowledge/compiler-runtime/inlining.md:13 and :20 are missing the icall list; proposed new knowledge/compiler-runtime/math-library-costs.md.
- Verify: Mono player timing of `Mathf.Abs` vs `Math.Abs((double)x)` in a loop; `MONO_VERBOSE_METHOD` dump shows the wrapper call.
- Verify result (2026-12-17, class A): `Mathf.Abs` and `Approximately` costs are timed on Mono x64 (Z326-F06, E5); the ~300-byte managed-to-native wrapper per `Math`/`MathF` icall is F03-F04 (E4) and F02-F10 (6.6 timing).

### NUMERICS-17: On IL2CPP, Mathf maps to C float functions and Math.Min/Max/Abs carry a class-init test; prefer const over static readonly
- Class: backend-specific
- Rule: On IL2CPP, `Mathf` Abs, trig, Exp, Log, Pow, Round, Sqrt and similar map to the C `float` functions (`fabsf`, `sinf`, ...), while Clamp, Lerp, Min, Max and Sign stay managed. `Math.Min/Max/Abs` call sites carry a `Math` class-init test, and `Math.Max(int, int)` stays out of line; `Mathf` and `Vector3` are exempt. Use `const` instead of `static readonly` for numeric constants in hot code (`static readonly` costs a class-init test in the caller and again in the inlined callee).
- Do not apply when: values that cannot be `const` (computed at startup); cold code.
- Backends: IL2CPP 6000.6, all architectures (ARM64 assembly probed for the class-init test).
- Mechanism: libil2cpp's intrinsic table replaces a fixed list of BCL and Unity methods with C++ code; other static calls go through class-initialization checks unless the type is marked to skip them.
- Evidence: IL2CPP E4 (A02-F13, A01-F12, K08-F08); IL2CPP mapping E4/E1 (A06-F20)
- Conflicts: none
- Knowledge target: knowledge/compiler-runtime/il2cpp-check-stripping.md is missing the class-init cost of `Math`; proposed new knowledge/compiler-runtime/math-library-costs.md.
- Verify: IL2CPP generated C++ and ARM64 asm of `Math.Min` vs `Mathf.Min` and `const` vs `static readonly`.
- Verify result (2026-12-17, class A): the IL2CPP mapping list, `Math` class-init test on `Min/Max/Abs` and `static readonly` against `const` are A02-F13, A01-F12 and K08-F08 (generated C++, ARM64 asm, E4).

### NUMERICS-18: Do not mix float and double in hot float code
- Class: backend-specific
- Rule: In Burst, keep float expressions in float: a double literal (missing `f` suffix) or a `Math` call widens the expression, adds conversions and halves the vector width. On Mono, float code is not faster than double (float math runs in double plus conversions); choose the type for storage and precision, not for scalar speed.
- Do not apply when: double precision is needed for the result (accumulators, long time values, NUMERICS-09).
- Backends: Burst X64_SSE4, AVX2, ARMV8A (asm); Mono x86-64 (measured); IL2CPP not measured.
- Mechanism: C# promotes a float operand to double when the other operand is double; Mono's `-O=-float32` evaluates float operations in double.
- Evidence: Burst E4 (G02-F06); Mono x64 E3 (K10-F02)
- Conflicts: K10-F02 is part of the Mono float32 conflict, settled 2026-12-18 by V07-F05 (see Conflicts).
- Knowledge target: proposed new knowledge/compiler-runtime/math-library-costs.md; missing.
- Verify: Burst Inspector of a loop with `x * 0.5` vs `x * 0.5f`; Mono player timing of a float and a double loop.
- Verify result (2026-12-17, class A): Burst asm of float against double expressions is G02-F06 (E4); Mono x64 float-versus-double cost on 6.6 is F02-F10 and the mode is A07-F04 (E4), K10-F02 is a 2022.3 measurement (E3); IL2CPP stays not measured, as the rule states.

### NUMERICS-19: On Mono, write hot Vector3 math per component
- Class: benchmark-dependent
- Rule: In hot loops that run on Mono, write `Vector3` arithmetic per component (`x = a.x + b.x * s`, ...) instead of the operators; measured 1.4-2.8x faster on Unity 6.6 Mono x64 although the operators inline (1.6x for one multiply and 2.6x for a chain in a Windows x64 Mono player). Expanding a chain into one expression can change the last bits of the result on Mono (7,712 of 50,000 elements). On IL2CPP the per-component form is slower than the operators; for code that runs on both backends, a `new Vector3(...)` built from a local copy of the element was the only form not slower than the operators on either backend, except for a single multiply on Mono (4% slower).
  - Settled (2026-12-19, V13-F01): ns per element over 50,000 `Vector3` from a preallocated input array into a preallocated output array in Windows x64 players, Mono / IL2CPP Master / IL2CPP Release (pinned, i7-5930K): `b[i] = a[i] * 5f` with the operator 8.77 / 1.93 / 1.94, with per-field writes (`b[i].x = a[i].x * 5f;` ...) 5.61 / 2.35 / 2.33, as `var v = a[i]; b[i] = new Vector3(v.x * 5f, v.y * 5f, v.z * 5f)` 9.16 / 1.52 / 1.51; the chain `a[i] + a[i] * 0.5f - Vector3.one` with operators 23.8 / 3.08 / 3.08, per-field 9.21 / 3.33 / 3.38, constructor from a local 11.3 / 2.06 / 2.05; into a new output array per call, operator 13.2 / 4.62 / 4.22 and per-field 9.48 / 4.82 / 4.70 (E5). So on Mono per-field writes gain 1.6x (one multiply) and 2.6x (chain), close to Z762-F02's 1.4-1.7x and 2.8-2.9x; on IL2CPP Master and Release they are 8-22% slower than the operators (4-11% into a new array), and the constructor from a local copy is 1.3-1.5x faster than the operators. Generated C++ and machine code (E4): il2cpp copies `Vector3.op_Multiply`, `op_Addition` and `op_Subtraction` (`AggressiveInlining`) into the caller's generated file as force-inline functions, so Release (no `/LTCG`) inlines them too, and MSVC removes the struct temporaries (three `mulss`, no call); each `b[i].x` or `a[i].x` indexes the array again, 6 bounds checks per element against 2 in the operator and constructor forms (Master). Results were bit-identical between the forms on IL2CPP; on Mono the expanded chain differed from the operator chain in the last bits for 7,712 of 50,000 elements (likely Mono's float-in-double evaluation, V07-F05, rounding once instead of after each operator; not isolated).
- Do not apply when: IL2CPP or Burst builds (on IL2CPP Master and Release per-field writes were 8-22% slower than the operators and a `new Vector3(...)` from a local copy 1.3-1.5x faster, V13-F01; the older thesis showed operators faster than per-field writes there too); readability matters more than a measured gain.
- Backends: Mono x64 player runtime (timed); Windows x64 Mono, IL2CPP Master and IL2CPP Release players (timed, V13-F01); not Burst.
- Mechanism: inlined operators still create and copy temporary structs that the Mono JIT does not scalar-replace. il2cpp copies the `AggressiveInlining` operators into the caller's generated file and MSVC removes the temporaries (Master and Release), while per-field writes index the array again for every field (6 bounds checks per element against 2).
- Evidence: Mono x64 E5 (Z762-F02); Windows x64 Mono, IL2CPP Master and Release players E5, generated C++ and machine code E4 (V13-F01)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/math-library-costs.md; missing. fixes.md: compiler-runtime/inlining.md L8 ("blocks cross-function optimization") carries the `Vector3` facts; its IL2CPP part is now measured (V13-F01).
- Verify: Mono player benchmark of operator vs per-component form; IL2CPP player benchmark to fill the gap.
- Verify result (2026-12-17, class A (Mono part) and C (IL2CPP part), kept): Mono operator against per-component is Z762-F02 (E5); probe to build: managed player: IL2CPP Windows x64 Release run of the Z762-F02 Vector3 operator and per-component loops; changes: the "Do not apply when" IL2CPP clause and the Backends "IL2CPP not re-measured" note.
- Verify result (2026-12-19, class C probed): IL2CPP part measured: on IL2CPP Master and Release the operators are inlined (no `/LTCG` needed) and per-field writes are 8-22% slower than them, so the IL2CPP "Do not apply" holds and "IL2CPP not re-measured" becomes measured; a `new Vector3(...)` built from a local copy is 1.3-1.5x faster than the operators on IL2CPP; Mono per-field writes re-measured in a player at 1.6x (one multiply) and 2.6x (a chain), and expanding a chain can change the last bits on Mono (V13-F01, E5).

### NUMERICS-20: Multiply scalars together before multiplying the vector
- Class: default
- Rule: In expressions with a vector and several scalars, group the scalars first (`v * (a * b)`, not `v * a * b`); the Unity analyzer reports it (UNT0024 / InefficientMultiplicationOrder). The change can alter the last bits of the result.
- Do not apply when: results must stay bit-identical to existing data or replays (rounding changes); Burst FloatMode.Fast may reorder it anyway.
- Backends: Mono and IL2CPP (managed float math, all architectures); Burst only without FloatMode.Fast; UnityEngine vector types.
- Mechanism: each vector-scalar multiply is three or four multiplies, and the compilers may not reassociate float math themselves.
- Evidence: analyzer source and IL E4 (N02-F14, N04-F06)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/math-library-costs.md; missing.
- Verify: IL of both forms; Unity analyzer fires on `v * a * b`.
- Verify result (2026-12-17, class A): `v * a * b` gives three or four multiplies per scalar, the analyzer UNT0024 reports it, and the IL shows both forms (N04-F06, N02-F14, E4).

### NUMERICS-21: A performance change must not change numeric results without tests and a stated tolerance
- Class: hard
- Rule: An optimization that can change precision, rounding, exception behaviour or evaluation order (float reassociation, Fast mode, reciprocal multiply, different library) ships only with a test that compares old and new results under a stated tolerance.
- Do not apply when: the change is exact by construction (integer rewrites with the same semantics, power-of-two reciprocals).
- Backends: general managed and Burst.
- Mechanism: float operations are not associative, and libraries round differently, so "the same formula" can give different results.
- Evidence: rule text E1 (C06-F16)
- Conflicts: none
- Knowledge target: knowledge/measurement/perf-regression-guardrails.md is missing a numeric-equivalence step; proposed new knowledge/compiler-runtime/numeric-correctness.md.
- Verify: review checklist item; a test comparing results before and after.
- Verify result (2026-12-17, class A): a process rule with no runtime claim; no probe applies, the rule text is the evidence (C06-F16, E1).

### NUMERICS-22: Write small integer powers as products, not Pow
- Class: default
- Rule: Write `x * x` and `x * x * x` instead of `Math.Pow`, `Mathf.Pow` or `math.pow` with small integer exponents; use binary exponentiation for run-time integer exponents and `math.sqrt`/`math.rsqrt` for 0.5 and -0.5. Precompute constant powers.
- Do not apply when: the exponent is a non-integer run-time value.
- Backends: Burst (`math.pow(x, 2f)` becomes one multiply, `pow(x, 3f)` is a SLEEF call on all three targets); Mono (`Mathf.Pow(x, 2f)` about 50 ns, double icall); IL2CPP (`Math.Pow` is an icall).
- Mechanism: only Burst special-cases the exponent 2; every other path calls a general `pow` kernel.
- Evidence: Burst E4 (I01-F39); Mono and IL2CPP source E1, IL E4 (E04-F08)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/math-library-costs.md; missing.
- Verify: Burst Inspector of `math.pow(x, 3f)`; Mono timing of `Mathf.Pow(x, 2f)` vs `x * x`.
- Verify result (2026-12-17, class A): Burst `math.pow(x, 2f)` is one multiply and `pow(x, 3f)` a SLEEF call on all three targets (I01-F39, E4); `Mathf.Pow(x, 2f)` about 50 ns on Mono x64 is timed (Z326-F06, E5), `Math.Pow` icall E04-F08 (E1/E4).

### NUMERICS-23: On Mono, rewrite remainder by a constant and 64-bit division by a constant by hand
- Class: backend-specific
- Rule: In hot Mono code, Mono reduces 32-bit division by a constant to a multiply but not remainder (`x % c`) and not 64-bit division or remainder by a constant (except a power-of-two remainder). Write `x - (x / c) * c` for a 32-bit remainder and the multiply-inverse test for divisibility; keep 64-bit values in 32-bit types where the range allows. Burst and the IL2CPP C++ compilers reduce all of these themselves.
- Do not apply when: IL2CPP or Burst only; cold code.
- Backends: Mono all architectures (source), x64 IR; Burst x64 and ARM64 (asm, reduces all).
- Mechanism: Mono's local-propagation pass strength-reduces only 32-bit `OP_IDIV_IMM`/`OP_IDIV_UN_IMM`.
- Evidence: Mono E4 (I06-F05); Mono source E1 (A07-F20, E07-F21); Burst E4 (I01-F28)
- Conflicts: A07-F20 vs I06-F06 on Mono's explicit divide checks (see Conflicts); does not change this rule.
- Knowledge target: proposed new knowledge/compiler-runtime/integer-division.md; missing.
- Verify: Mono JIT dump of `x % 10` and `x / 10L`; timing on a Mono player.
- Verify result (2026-12-17, class A): the Mono JIT leaves `x % c` and 64-bit divide-by-constant as hardware divides (I06-F05, E4; A07-F20 and E07-F21, source, E1); Burst reduces all (I01-F28, E4); Mono timing against the rewrite is in I06-F01 (indicative).

### NUMERICS-24: Avoid division in hot loops: hoist divisors, use exact reciprocals, prefer 32-bit integer division
- Class: conditional
- Rule: Hoist a loop-invariant divisor out of the loop; replace float division by a multiply with the reciprocal when the reciprocal is exact (powers of two) or the rounding change is acceptable (NUMERICS-21); Mono does not do this even for powers of two. Keep integer division 32-bit where possible (64-bit is 4-14x slower on Skylake-family cores). Prefer division-free algorithms such as binary GCD with trailing-zero counts.
- Do not apply when: the divisor changes per element and is not reused; the reciprocal changes results that must be exact.
- Backends: all backends (hardware latencies); Mono x64 (float divide by a power-of-two constant stays `divsd`); MSVC and clang turn it into a multiply; Burst emits `idiv` for every variable divisor.
- Mechanism: a float divide costs the throughput of 6-10 multiplies on big x86 cores and 10-19 on small ones; integer division latency halved from Zen 2 to Zen 3 but stays far above a multiply.
- Evidence: hardware E1 and Burst E4 (G04-F09, G11-F10); hardware E1 (G11-F11); Mono x64 E4 (Z118-F09); Burst E4 (I01-F26)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/integer-division.md; missing.
- Verify: Mono JIT dump of `x / 4f`; Burst Inspector of a loop with a hoisted reciprocal.
- Verify result (2026-12-17, class A): `divsd` stays for a power-of-two constant on Mono, MSVC turns it into a multiply (Z118-F09, E4); Burst keeps a variable divisor as one divide per element unless a multiplier is precomputed (I01-F28, I01-F26, E4).

### NUMERICS-25: For a run-time divisor reused many times, use a precomputed multiply (fastmod, libdivide, Montgomery)
- Class: benchmark-dependent
- Rule: When the same run-time divisor is used for many divisions or remainders (hashing into a table, a ring of fixed size chosen at startup), precompute a multiplier: fastmod for 32-bit remainders (about 2.8x faster than `%` on Mono x64, indicative), libdivide's schemes for quotients, Montgomery form for chains of modular products. In Burst these multiply forms auto-vectorize; hardware division never does on x86.
- Do not apply when: 32-bit Mono (64-bit multiply is a helper call, NUMERICS-27); the divisor changes per call; few divisions per divisor; signed 32-bit division by a constant (the compiler's form is nearly as good).
- Backends: Mono x64 and ARM64, IL2CPP 64-bit, Burst x86-64 SSE4/AVX2 and ARM64; 64-bit targets only.
- Mechanism: a division by d equals a multiply by a precomputed fixed-point inverse plus a shift, using 64-bit or 128-bit high products.
- Evidence: Mono x64 E4 and Burst E4 (I06-F01, I06-F03, I06-F08, I06-F12); Burst E4 (I06-F02, I01-F40)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/integer-division.md; missing.
- Verify: Burst Inspector of a fastmod loop (vectorized) vs `%` loop; Mono player benchmark with correctness test against `%`.
- Verify result (2026-12-17, class A): vectorized multiply forms against scalar `%` in Burst asm (I06-F02, I01-F40, E4) and the Mono x64 timing with correctness checked against `%` and `/` for 17 divisors (I06-F01, I06-F03, I06-F08, I06-F12, E4, timing indicative).

### NUMERICS-26: Wrap ring-buffer indices with a conditional subtract instead of %
- Class: default
- Rule: When an index advances by less than the size, wrap it with `i++; if (i == size) i = 0;` (or a subtract), not `i % size`; with a power-of-two size, a mask also works.
- Do not apply when: the step can exceed the size; the size is a compile-time power of two (the compiler already emits a mask for unsigned values).
- Backends: all backends (Burst probed).
- Mechanism: a compare and select replaces a run-time hardware division, which is far slower than a compare (latency per core in NUMERICS-24).
- Evidence: Burst E4 (I01-F38)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/integer-division.md; missing.
- Verify: Burst Inspector of both ring forms; benchmark on Mono.
- Verify result (2026-12-17, class A (Burst part) and C (Mono benchmark), deferred): Burst asm of both ring forms is I01-F38 (E4); a Mono benchmark would not change the rule, because a compare replaces a hardware divide whose latency is in G04-F09 and G11-F10.

### NUMERICS-27: On 32-bit targets, avoid 64-bit multiplies and run-time division in hot code
- Class: architecture-specific
- Rule: On 32-bit targets (Android ARMv7, 32-bit x86 Mono), 64-bit multiplies are helper calls on Mono and run-time integer division is a runtime call in both Burst and Mono on ARMv7; avoid them in hot code. Burst on ARMv7 does not auto-vectorize float loops in Default float mode (Neon is not IEEE compliant) and differs in flush-to-zero and default-NaN behaviour.
- Do not apply when: the project ships no 32-bit targets.
- Backends: Mono x86 and ARMv7 (source, x86 IR and timing); Burst ARMV7A_NEON32; IL2CPP armeabi-v7a (by compiler equivalence); not 64-bit targets.
- Mechanism: ARMv7 Android baselines have no guaranteed hardware divide in Mono's CPU model, and 32-bit Mono emulates 64-bit `OP_LMUL`, `OP_LDIV` and `OP_LREM`.
- Evidence: Mono x86 E4, ARMv7 source E1 (I06-F06); Burst ARMv7 E4 (G02-F05, Z162-F02)
- Conflicts: none for this rule (I06-F06 also carries the Mono x64 divide-check conflict, see Conflicts).
- Knowledge target: proposed new knowledge/compiler-runtime/integer-division.md; missing.
- Verify: Burst Inspector on ARMV7A_NEON32 of a float add loop and an integer division; Mono x86 JIT dump of a long multiply.
- Verify result (2026-12-17, class A): Burst ARMV7A_NEON32 asm of the float add loop and integer division is Z162-F02 and G02-F05 (E4, cross-compiled asm); 64-bit multiply and run-time division helper calls on 32-bit Mono are measured on a Windows x86 Mono player (I06-F06, E4).

### NUMERICS-28: Get the 64x64-to-128-bit high product from Common.umul128 in Burst; use the split form outside Burst
- Class: backend-specific
- Rule: For a 128-bit product (hashing, fixed-point, fastmod), use `Unity.Burst.Intrinsics.Common.umul128` in Burst (one instruction); outside Burst write the split 32-bit form, because `Math.BigMul(ulong, ulong, out ulong)` does not exist in Unity's API profile.
- Do not apply when: 32-bit targets (NUMERICS-27).
- Backends: Burst X64_SSE4 and ARM64 (`umul128`); Mono x64/ARM64 and IL2CPP 64-bit (split form).
- Mechanism: x86-64 `mul` and ARM64 `umulh` give the high half directly; managed code without the intrinsic needs four 32-bit products.
- Evidence: Burst E4 and Mono x64 E4 (I06-F04); Burst API E1 (E09-F09)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/integer-division.md; missing.
- Verify: Burst Inspector of `umul128`; correctness test of the split form against `BigInteger`.
- Verify result (2026-12-17, class A): `Common.umul128` compiles to one instruction and LLVM does not fuse the four-partial-product form (I06-F04, E4); the split form was checked against `BigInteger` (I06 evidence line, E4); `Math.BigMul(ulong, ulong, out ulong)` absence E09-F09 (E1).

### NUMERICS-29: Use the math bit functions (lzcnt, tzcnt, countbits, reversebits, rol, ispow2) instead of hand bit hacks or intrinsics
- Class: default
- Rule: For bit scans, population count, rotation, reversal and power-of-two tests, call `math.lzcnt`, `math.tzcnt`, `math.countbits`, `math.reversebits`, `math.rol`/`ror`, `math.ispow2` and `math.ceilpow2`; `System.Numerics.BitOperations` does not exist in Unity. In Burst they lower to single instructions (except `lzcnt`, which is `bsr` plus `xor` on x86 even with AVX2) with no CPU guards; outside Burst their managed bodies are the usual bit hacks, as fast as hand tables on x64 Mono except `math.tzcnt(ulong)`, which a 64-bit De Bruijn table beats about 2x there (F02-F09, I06-F10; corrected 2026-12-12 per the simd merge); the same `math.tzcnt(ulong)` exception holds on IL2CPP (Windows x64, MSVC), where the table was 1.5-1.6x faster per set bit in Master and 2.3-2.4x in Release (V14-F02). `math.lzcnt` and `math.countbits` were timed in Windows x64 Mono, IL2CPP Master and IL2CPP Release players: `math.lzcnt` beat a De Bruijn table 1.6-1.8x (`uint`) and 1.2-1.3x (`ulong`), `math.countbits` equalled hand SWAR on IL2CPP and took 8-11% less time on Mono, and a 256-entry byte table was 1.2-3.0x slower (V16-F04). Against per-bit hand loops over `uint` inputs, `math.lzcnt`, `math.countbits`, `math.reversebits` and `math.ceilpow2` were 6.1-9.4x and `math.tzcnt` 2.5-2.6x faster in Windows x64 Mono and IL2CPP Master players, `math.rol` cost the same as the shift-or expression and `math.ror` the same on Mono and 1.86 against 1.71 ns on IL2CPP Master (i7-5930K, V29-F02; homed in unity-compat, COMPAT-07). On 32-bit x86 Mono split 64-bit variants into two 32-bit calls. Use the simple idioms `(i & 1) == 0` and `(a | b) == 0`.
- Do not apply when: a measured hot loop on Mono or IL2CPP-MSVC needs a bulk popcount (NUMERICS-30); explicit intrinsics are already used for vector code.
- Backends: Burst x86-64 SSE2/SSE4/AVX2 and ARM64; IL2CPP (clang recognizes the parallel popcount, MSVC recognizes no popcount idiom; Windows x64 MSVC Master and Release inline `math.lzcnt` and `math.countbits` and emit no `lzcnt`, `bsr` or `popcnt`, and Release does not inline `math.tzcnt(ulong)`, V14-F02, V16-F04); Mono x64 and 32-bit x86 (no popcount, rotate or byte-swap instruction).
- Mechanism: Burst maps the `math` bit functions to LLVM intrinsics; Mono and IL2CPP compile the managed bodies, and only clang recognizes some idioms.
- Evidence: Burst E4 (B06-F14, I15-F01, I15-F03, I15-F04, I15-F05, I15-F12, I01-F04); Burst and IL2CPP C++ E4 (I15-F02); Mono x64 and x86 E5 (F02-F09); Mono IL E4 and source E1 (E04-F09, E03-F10, E01-F18); Windows x64 Mono, IL2CPP Master and IL2CPP Release players E5, generated C++ and machine code E4 (V14-F02: De Bruijn table against `math.tzcnt(ulong)`; V16-F04: `math.lzcnt` against a De Bruijn table, `math.countbits` against SWAR and a byte table); Windows x64 Mono and IL2CPP Master players E5 V29-F02 (seven `math` bit functions against per-bit hand loops; COMPAT-07)
- Conflicts: I15-F03 vs I15-F01 and Z092 on `lzcnt` (see Conflicts).
- Knowledge target: new knowledge/compiler-runtime/bit-operations.md (Mark 2026-12-19, V16 fold questions: split from knowledge/span-simd-concurrency/simd-patterns.md, taking its L7 bitset item); missing there. fixes.md: algorithms/antipatterns-a7-a12.md L— gap item 1 (managed `math.lzcnt` and `math.countbits` cost, V16-F04).
- Verify: Burst Inspector of each function on AVX2 and ARMv8; Mono timing of `math.lzcnt` vs a De Bruijn table on x64 and x86.
- Verify result (2026-12-17, class A): Burst asm of each function on x86 and ARM64 (B06-F14, I15-F01, I15-F03, I15-F04, I15-F05, I15-F12, I01-F04, E4); Mono timing of `math.lzcnt`/`tzcnt` against a De Bruijn table on x64 and 32-bit x86 is F02-F09 and I06-F10 (E5, indicative).

### NUMERICS-30: For bulk popcount outside Burst, use a Harley-Seal carry-save tree
- Class: benchmark-dependent
- Rule: When counting bits over large arrays on Mono or IL2CPP (no popcount instruction is emitted), a Harley-Seal carry-save tree over 16 words is 1.5-1.7x faster than per-word SWAR and 3-5x faster than a byte table; in Burst keep `math.countbits` (about 0.25 ns per word on AVX2).
- Do not apply when: arrays are short; the code runs in Burst; IL2CPP with clang (it may already emit the popcount instruction for SWAR).
- Backends: Mono x64, IL2CPP x64 MSVC, Burst X64_SSE4/AVX2 (timed).
- Mechanism: the carry-save tree defers most popcounts, so the slow software popcount runs once per 16 words.
- Evidence: Mono, IL2CPP and Burst x64 E5 (Z326-F05)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/bit-operations.md; missing.
- Verify: benchmark over 1 MB of words per backend, results asserted equal.
- Verify result (2026-12-17, class A): the benchmark exists: Mono, IL2CPP x64 MSVC and Burst, results checked equal (Z326-F05, E5).

### NUMERICS-31: Use pdep only in Burst AVX2 code behind IsBmi2Supported, for Morton codes and selecting the n-th set bit
- Class: architecture-specific
- Rule: For Morton interleaving and selecting the n-th set bit, use `Bmi2.pdep_u32`/`_u64` in Burst under `if (X86.Bmi2.IsBmi2Supported)` with a portable fallback (magic-number spread, clear-lowest-bit loop or narrowing by halves); everywhere else use the fallback. Skip whole words by popcount first.
- Do not apply when: ARM targets, Mono or IL2CPP (no `pdep`); AMD Zen 1 and Zen 2, where `pdep` is microcoded (latency note E0).
- Backends: Burst AVX2 target (`pdep`); all targets for the loop form; Mono and IL2CPP scalar.
- Mechanism: BMI2 `pdep` deposits bits under a mask in one instruction, replacing about 25-30 shift-and-mask operations.
- Evidence: Burst E4 (I15-F06); Burst mapping E4, post E2 (Z118-F08)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/bit-operations.md; missing.
- Verify: Burst Inspector of the guarded path on AVX2; benchmark on an Intel and a Zen 3 or newer CPU.
- Verify result (2026-12-17, class A (Burst asm), D (Zen 3 or newer benchmark) and C (Intel benchmark), deferred): the guarded `pdep` path is I15-F06 and Z118-F08 (E4); a Zen 3 or newer CPU is hardware-limited and the Zen 1/2 microcode note stays E0; an Intel benchmark would not change the rule, which already limits `pdep` to Burst AVX2 behind `IsBmi2Supported`.

### NUMERICS-32: Snap tiny values to zero in decaying loops; treat FTZ/DAZ as x86-only
- Class: conditional
- Rule: In loops where values decay toward zero (filters, damping, audio, physics relaxation), snap values below a small threshold to zero; subnormal operands cost 100-200 cycles per operation on Intel big cores, Goldmont/Tremont and Jaguar (measured on Haswell-E: about 140 cycles per subnormal multiply on IL2CPP and about 130 on Mono, linear in the subnormal share). The snap is required, not optional: a value decaying by a factor above 0.5 never rounds to zero but sticks at a subnormal for good (0.9 tested), so without a snap every later step pays. Snap the result before it can become subnormal (a threshold well above 1.2e-38; 1e-30 tested), and on Mono test with two compares (`v < t && v > -t`), not `Math.Abs` (a call there, and testing a value that is already subnormal costs several assists on Mono). Unity's Mono and IL2CPP players run with FTZ and DAZ off. Burst can set MXCSR FTZ/DAZ on x86 only (a serializing read-modify-write; set it once per job, not per element); there is no Arm equivalent and no managed API on Mono or IL2CPP. Never poll MXCSR exception flags per element: to know whether a job produced NaN or infinity, test the outputs once per batch (an OR-reduction of `math.isnan` or `!math.isfinite`).
  - Settled (2026-12-19, V13-F02): ns per element in Windows x64 players, Mono / IL2CPP Master / IL2CPP Release (pinned, i7-5930K), `o[i] = s[i] * k` over 4,096 floats (k = 0.9 at run time) with a given share of subnormal inputs: 0% 1.49 / 0.861 / 0.848, 1% 1.85 / 1.25 / 1.24, 10% 5.32 / 4.89 / 4.87, 50% 20.2 / 21.1 / 20.8, 100% 37.8 / 40.8 / 40.7, so each subnormal element adds about 36 ns on Mono and 40 ns on IL2CPP (Master and Release), linear in the share (10% subnormal makes the loop 3.6x (Mono) to 5.7x (IL2CPP) slower); a dependent `imul` chain puts the clock at about 3.57 GHz, so about 130 and 140 cycles (E5). Decay of 1,024 states by `y[i] *= 0.9f` from 1.0, 1,000 steps per call, ns per element-step: no snap 7.55 / 7.55 / 7.53 (17.2% subnormal results), `Math.Abs(v) < 1e-30f` snap 10.5 / 1.24 / 1.16, two-compare snap 4.19 / 0.96 / 0.946; the value enters the subnormal range at step 829 and then sticks at 4 ulps (5.6e-45), because 0.9 times it rounds back to it, while the snap fires at step 656 (E5). A snap that tests inputs that are already subnormal cost 190 (`Math.Abs`) and 111 (two compares) ns per element on Mono at 100% subnormal inputs, 1.13-1.14 ns on IL2CPP: Mono's `Math.Abs(float)` is a call, and the JIT converts the value to double and back around the call and the compare (JIT machine code, E4). FTZ and DAZ are off in every player (a managed `1e-38f * 0.1f` gave `000AE398`, a subnormal times 1 stayed subnormal on every backend); a Burst job read MXCSR `1FB2` on the main thread and `1F80`/`1FA0` on a worker (FTZ bit 15 and DAZ bit 6 clear) (E5). Not isolated: which of Mono's two conversions pays the assist. Zen and newer Intel cores not run.
- Do not apply when: values never become subnormal; AMD Zen targets only (a few cycles, though multiply, divide and sqrt still re-execute).
- Backends: hardware cost on all backends (x86-64 cores named); the cost and the snap measured in Windows x64 Mono, IL2CPP Master and IL2CPP Release players on a Haswell-E i7-5930K (V13-F02); MXCSR control only in Burst x86.
- Mechanism: most x86 cores handle subnormal operands or results with a microcode assist. IL2CPP compiles the multiply to a scalar `mulss` per element; Mono x64 converts each float operand to double and back (`cvtss2sd`, `mulsd`, `cvtsd2ss`), and those conversions of a subnormal pay the same kind of assist (V13-F02). With round to nearest a decay factor above 0.5 cannot reach zero by rounding.
- Evidence: Burst E4 (G02-F07); hardware E1 (G04-F04, G11-F13); paper E1 (Z386-F02); Windows x64 Mono, IL2CPP Master and Release players E5, Mono JIT and IL2CPP Master machine code E4 (V13-F02)
- Conflicts: none
- Knowledge target: knowledge/networking/float-determinism.md (Mark 2026-12-19: closest existing topic, not a new knowledge/jobs-burst-dots/burst-float-modes.md); missing there. fixes.md: Gaps entry "Subnormal floats in decaying loops" (V13-F02).
- Verify: benchmark a decaying loop with and without the snap on an Intel core.
- Verify result (2026-12-17, class C, kept): probe to build: managed player: Windows x64 Mono and IL2CPP Release loop of a decaying float filter with and without a tiny-value snap, ns per element against the subnormal share, on the i7-5930K; changes: the "100-200 cycles per operation on Intel big cores" figure (hardware E1, G04-F04, G11-F13) with a measured Haswell-E number.
- Verify result (2026-12-19, class C probed): measured on Haswell-E (i7-5930K): about 140 cycles (40 ns) per subnormal multiply on IL2CPP Master and Release and about 130 (36 ns) on Mono, linear in the subnormal share; a decay by 0.9 sticks at a subnormal instead of reaching zero, so the snap is required, not optional; snap the result before it becomes subnormal, and on Mono test with two compares rather than `Math.Abs` (on Mono, testing a value that is already subnormal costs several assists); Unity players run with FTZ and DAZ off (V13-F02, E5).

### NUMERICS-33: Use approximate reciprocal and rsqrt only through explicit intrinsics or FloatMode.Fast, with Newton steps where precision matters
- Class: architecture-specific
- Rule: `math.rcp` and `math.rsqrt` are a full divide and `sqrt` plus divide in Default mode; Burst emits hardware estimates only under FloatMode.Fast, and never for `math.rsqrt` on ARM64. For an estimate in Default mode, call `X86.Sse.rcp_ps`/`rsqrt_ps` or `Arm.Neon.vrecpeq_f32`/`vrsqrteq_f32` and add Newton steps (ARM estimates need two steps for float precision). Never hand-roll `sqrt` or the 0x5f3759df trick where a hardware `sqrt` exists. The results differ per platform.
- Do not apply when: results must be reproducible (NUMERICS-10); Mono or IL2CPP (no intrinsics; only hoisting a reciprocal helps there).
- Backends: Burst X64_SSE4, AVX2, ARMV8A (asm); not Mono or IL2CPP.
- Mechanism: hardware estimate instructions give a low-precision result (fewer bits on ARM than on x86); each Newton-Raphson step roughly doubles the correct bits.
- Evidence: Burst E4 (I01-F29, I01-F35); Burst E1 with E4 support (D06-F12); SLEEF source E1 (I17-F08)
- Conflicts: none
- Knowledge target: proposed new knowledge/jobs-burst-dots/burst-float-modes.md; missing.
- Verify: Burst Inspector of `math.rsqrt` in Default and Fast on AVX2 and ARMv8; error test of the Newton form against `1 / sqrt(x)`.
- Verify result (2026-12-17, class A (asm) and C (Newton error test), deferred): `math.rsqrt` and `rcp` in Default against Fast on AVX2 and ARMv8, and the explicit estimate plus Newton forms, are I01-F29 and I01-F35 (Burst asm, E4); the Newton error test would not change the rule, which already says results differ per platform and gives the step counts.

### NUMERICS-34: Write your own polynomial approximation only for a bounded input range with a tested error budget
- Class: experimental
- Rule: Replace `math.sin`/`cos`/`exp`/`log` with a hand-written kernel only when the input range is known and bounded, the call is on SSE4 or ARM targets or must stay inlined with neighbouring math, and the error budget is stated and tested against a double reference over the whole domain. Build it as SLEEF does: range reduction (Cody-Waite with a multi-part pi: in Burst 2.0.0 a single float constant gave 1.1e-7 absolute error only on [0, pi), 1.3e-6 below 30 and 5.3e-6 below 100 and no relative accuracy next to any root past 0, a two-part constant about 1.1e-7 absolute error up to 1,000 but not relative accuracy near roots, and SLEEF's four-part reduction at most 2.4 ulp up to |x| = 10^4, V27-F08), minimax coefficients (not Taylor), Horner for short and Estrin for long polynomials, lane masks for special values, exponent tricks for 2^q. Try `FloatPrecision.Low` first: in Burst 2.0.0 `math.sin` with Low was the fastest form on X64_SSE4 and AVX2 (0.927 and 0.445 ns per element against 2.25 and 0.703 for Standard) at 3.5e-6 absolute error below |x| = 30 and the Standard result from 30 on, while a SLEEF-style kernel with `math.sin`'s accuracy was 1.37x faster than Standard on X64_SSE4 and 1.17x slower on AVX2 (V27-F08). Keep such kernels out of FloatMode.Fast (NUMERICS-11).
  - Settled (2026-12-20, V27-F08): SLEEF's `sinf` (u3.5) polynomial (degree 9, odd, SLEEF coefficients) after reduction by q = round(x / pi) with pi as one float constant, as two parts (3.140625 plus the float remainder) or as SLEEF's four parts, against `math.sin` with `FloatPrecision.Standard` and `Low` (job attribute); error over 2^21 evenly spaced inputs per range against `System.Math.Sin` in double (max absolute error, max error in float ulp of the reference), identical on X64_SSE4 and AVX2 except `math.sin` Standard on [0, pi] (1.81 against 1.83 ulp), ranges [0, pi] / [pi, 30] / [30, 100] / [100, 1,000] / [1,000, 10,000]: `math.sin` Standard 1.08e-7 abs, 1.8 ulp / 1.15e-7, 2.1 / 1.16e-7, 2.3 / 1.13e-7, 2.3 / 1.12e-7, 2.4; `math.sin` Low 3.46e-6, 1.2e7 ulp (near x = pi) / 3.51e-6, 1.5e8 / the Standard result from 30 on; four-part pi 1.09e-7, 1.8 / 1.15e-7, 1.9 / 1.10e-7, 1.8 / 1.10e-7, 2.3 / 1.12e-7, 2.4; two-part pi 1.09e-7, 722 / 1.15e-7, 5.7e4 / 1.10e-7, 5.7e4 / 1.06e-7, 2.8e4 / 1.48e-7, 7.4e6; one constant 1.12e-7, 1.2e7 (at x = float pi) / 1.33e-6, 2.4e7 / 5.31e-6, 2.3e7 / 5.57e-5, 1.2e8 / 7.64e-4, 1.2e8; the large ulp values sit next to multiples of pi (E5). Timing, 4,096 floats in [-pi, pi] (L1), ns per element, Mono players (X64_SSE4 only / default targets, AVX2 code), i7-5930K, median of 5 run medians: `math.sin` Standard 2.25 / 0.703, Low 0.927 / 0.445, four-part 1.64 / 0.826, two-part 1.38 / 0.700, one constant 1.25 / 0.623 (E5); every loop vectorized, and `math.sin` Standard inlines SLEEF's `sinf_u35` body and calls `Sleef_sinf_u35` and `rempif` out of line (E4). Grid spacing 1.5e-6 on [0, pi] and 4.3e-3 on the top range, so worst inputs between grid points can be missed; FloatMode Default; Mono only. Why Standard costs relatively more on X64_SSE4 than on AVX2 was not isolated.
- Do not apply when: inputs are unbounded or accuracy must match the library; Mono or IL2CPP (no SIMD gain; prefer moving the work into Burst); the gain is not measured.
- Backends: Burst (SIMD); Mono and IL2CPP scalar (gain not measured, E0); x86-64 and ARM64; error and timing measured in Burst 2.0.0 on X64_SSE4 and AVX2 in Windows x64 Mono players (V27-F08, Mono only); ARMv8 not run.
- Mechanism: a vectorized elementary function is range reduction, a short polynomial and reconstruction; a bounded domain removes the reduction and the out-of-range branch. The reduction error is q times the error of the pi constant (one float constant is off by about 8.7e-8), so the absolute error grows with |x| and the relative error is unbounded next to the roots, where sin(x) is smaller than that error; extra parts cancel it below the polynomial's own error (V27-F08).
- Evidence: Burst E4 (I17-F10); SLEEF and Eigen source E1 (I17-F01, I17-F02, I17-F03, I17-F04, I17-F05, I17-F06, I17-F16); Burst 2.0.0 X64_SSE4 and AVX2 E5 and E4 (V27-F08: error sweep against a double reference up to |x| = 10^4 and timing against `math.sin` Standard and Low)
- Conflicts: none
- Knowledge target: proposed new knowledge/jobs-burst-dots/burst-float-modes.md; missing.
- Verify: error sweep against a double reference over the domain plus special values; Burst Inspector and benchmark against `math.sin` on AVX2, SSE4 and ARMv8.
- Verify result (2026-12-17, class C, kept (and D for ARMv8)): probe to build: Burst job: an error sweep of a bounded-range polynomial sine against a double reference and its timing against `math.sin` on AVX2 and SSE4 targets; changes: the condition "the call is on SSE4 or ARM targets or must stay inlined" and the "single constant accurate only to about |x| < 30" figure; an ARMv8 timing is hardware-limited (asm only, I17-F10, E4).
- Verify result (2026-12-20, class C probed (x86 part)): the condition "the call is on SSE4 or ARM targets" holds on x86: a SLEEF `sinf` u3.5 polynomial with the four-part Cody-Waite reduction matched `math.sin` (at most 2.4 ulp up to |x| = 10^4) and was 1.37x faster on X64_SSE4 but 1.17x slower on AVX2; "Try `FloatPrecision.Low` first" holds (fastest on both targets, 0.927 and 0.445 ns per element against 2.25 and 0.703 for Standard; 3.5e-6 absolute error below |x| = 30, the Standard result above); the figure "a single constant is accurate only to about |x| < 30" is replaced: one float constant gave 1.1e-7 absolute error only on [0, pi), 1.3e-6 below 30 and 5.3e-6 below 100, and lost all relative accuracy next to every root past 0, while a two-part constant kept about 1.1e-7 absolute error up to 1,000 but not relative accuracy near roots (Burst 2.0.0, FloatMode Default, Windows x64 Mono players with the X64_SSE4 target only and with the default targets, i7-5930K; 2^21 evenly spaced inputs per range; Mono only; V27-F08, E5, E4). ARMv8 stays class D. Knowledge: no knowledge line covers `FloatPrecision` or hand-written elementary functions (origin/main b844a18).

### NUMERICS-35: Never share a System.Random or Unity.Mathematics.Random instance across threads or jobs
- Class: hard
- Rule: Give each thread, job or parallel index its own generator: a shared `System.Random` used from several threads can collapse to returning 0 permanently, and a `Unity.Mathematics.Random` copied into parallel jobs repeats the same sequence (follows from its value-type state; the job-copy behaviour itself is E0). In jobs, create one with `Random.CreateFromIndex(index)` per index.
- Do not apply when: the generator is used only from one thread.
- Backends: Mono x64 (tested), IL2CPP (same class-library code, not run); Burst, Mono and IL2CPP for Unity.Mathematics.Random.
- Mechanism: `System.Random`'s unsynchronized state update can be corrupted by concurrent calls; `Unity.Mathematics.Random` is a value type copied with its state.
- Evidence: Mono x64 E5 (M03-F03); module source E1 (B15-F16)
- Conflicts: none
- Knowledge target: knowledge/jobs-burst-dots/burst.md:9 agrees ("one instance per thread") but is missing `CreateFromIndex` and the System.Random collapse; proposed new knowledge/algorithms/random-numbers.md.
- Verify: a multithreaded test on a shared `System.Random` counting zero results; a parallel job writing first draws per index.
- Verify result (2026-12-17, class A (Mono) and C (IL2CPP and job copy), deferred): the shared `System.Random` collapse to 0 is run on Mono x64 (M03-F03, E5) and the `Unity.Mathematics.Random` value-type copy is module source (B15-F16, E1); an IL2CPP or job run would not change the rule, which follows from the shared state either way.

### NUMERICS-36: Seed Unity.Mathematics.Random correctly and pick the generator by quality and backend
- Class: default
- Rule: `Unity.Mathematics.Random` is xorshift32: a zero state returns 0 forever (the Editor throws on a zero seed, players do not check), small consecutive seeds give near-zero first draws (hash the seed or use `CreateFromIndex`), and it fails BigCrush and PractRand. Where statistical quality matters, use splitmix64 or pcg32 (about the same cost in C#). On Mono keep the generator struct in a local inside the loop and write it back. Avoid `System.Random` in hot code (Knuth subtractive generator behind virtual calls in Unity).
- Do not apply when: gameplay randomness where xorshift32 quality is enough and seeds are already hashed.
- Backends: Burst, Mono and IL2CPP; Unity.Mathematics module 6000.6; x86-64 and ARM64.
- Mechanism: xorshift32's state is the output's source, so small states give small early outputs; a struct field on Mono is reloaded and stored each call.
- Evidence: IL E4 (E04-F15); module source E1, Burst E4 (B15-F15); PRNG test results E2, IL E1 (I06-F11); module tests E1 (Z069-F08)
- Conflicts: none
- Knowledge target: knowledge/jobs-burst-dots/burst.md:9 is missing the seeding pitfalls; proposed new knowledge/algorithms/random-numbers.md.
- Verify: print the first draws for seeds 1-10; PractRand or BigCrush run is out of scope (cite Lemire's results).
- Verify result (2026-12-17, class A): the first `NextFloat` of seeds 1-5 recomputed from the xorshift32 source is 0.00006, 0.00013, 0.00019, 0.00025, 0.00031 (Z069-F08, E1, not run); zero seed and `CreateFromIndex` are B15-F15 and B15-F16 (E1/E4); PractRand and BigCrush are out of scope, I06-F11 cites Lemire (E2).

### NUMERICS-37: Build random floats and bounded integers without bias or out-of-range results
- Class: hard
- Rule: For a float in [0, 1) build it from 23 random bits (`asfloat(0x3F800000 | (x >> 9)) - 1f`) or multiply 24 bits by 2^-24; never multiply a full 32-bit uint by 2^-32 in float, which rounds to 1.0. For an integer in [0, n) use Lemire's multiply-shift with rejection (unbiased) instead of `x % n`; plain fastrange `(uint)(((ulong)x * n) >> 32)` is fast but slightly biased and is not a remainder (it uses the high bits).
- Do not apply when: bias of order n/2^32 is acceptable (then fastrange is fine).
- Backends: Mono x64 (timed); IL2CPP (same C#); Burst (asm; fastrange vectorizes).
- Mechanism: float has a 24-bit significand, so values near 1 round up; a remainder maps 2^32 values unevenly onto n buckets.
- Evidence: Mono x64 E5, Burst E4 (Z092-F04, Z092-F05); Mono x64 and Burst E4 (I06-F07)
- Conflicts: none
- Knowledge target: proposed new knowledge/algorithms/random-numbers.md; missing.
- Verify: exhaustive 16-bit test of the bounded method; check that `0xFFFFFFFFu * (1f / 4294967296f)` is 1.0.
- Verify result (2026-12-17, class A): scaling a full 32-bit uint by 2^-32 in float rounds to 1.0 (Z092-F04, E5), bounded-integer bias and the fastrange form are Z092-F05 and I06-F07 (E5/E4).

### NUMERICS-38: Round-trip floats through text with G9 (float) and G17 (double) and the invariant culture; never format floats per frame
- Class: hard
- Rule: Default `ToString()` (G7 for float, G15 for double) loses precision; for text that must parse back to the same value, use `"G9"` or `"R"` for float (both round-tripped every float sample in F02-F06, Z083-F01 and V13-F03) and `"G17"` for double (not `"R"`: in Windows x64 players double `"R"` text failed to parse back to the same value for 3-4 per million doubles in ±1000 with Unity's own parser and about 90 per million with an exact parser, such as other runtimes, tools or servers use), always with `CultureInfo.InvariantCulture`. Float formatting in Unity calls the C runtime on every call: Windows players (Mono and IL2CPP) generate the digits with one `_ecvt_s` call per attempt through the `RuntimeImports._ecvt_s` icall (F02-F06, F10-F04), other platforms with `snprintf("%.40e")` and a re-parse of its text (untimed), so never format floats per frame; for shortest exact output at speed, a C# port of Cox's algorithm is 4-30x faster than `ToString("R")` (Burger-Dybvig is slower than Unity's own).
  - Settled (2026-12-19, V13-F03): one deterministic run per Windows x64 player, Mono, IL2CPP Master and IL2CPP Release, invariant culture; the logged texts (1,894,805 lines), failure lists and counts were byte-identical in all three. Double `"R"` failed to round-trip with Unity's `double.Parse` for 2 of 200,000 random finite bit patterns, 4 of 1,000,000 `System.Random` doubles in ±1000 and 3 of 1,000,000 doubles with 53 random mantissa bits in ±1000, and with an exact parser (offline check of every short `"R"` text) for 130, 88 and 92 of them; `"G17"` failed for none with Unity's parser and none of every tenth text with the exact parser; float `"R"` and `"G9"` failed for none with either parser (200,000 bit patterns and 1,000,000 per ±1000 set); the default `ToString()` failed for 92-94% of the doubles and 55-68% of the floats (E5; E4 for the offline check). Both cited examples reproduced: `40847DA401177B48` prints "655.7050802073", which both parsers read as `…49` (F02-F06's example), and `C08F0FB4620F9F68` prints "-993.963077661564", which Unity's parser reads back correctly and the exact parser reads as `…67` (Z083-F01's example). F02-F06's 6 per million and Z083-F01's 0 in 196,622 with Unity's parser both fit these rates (at 3-4 per million, 0 in 196,622 is the expected outcome about half the time). Other platforms' digit path (`snprintf`) not run.
- Do not apply when: text is for display only and precision loss is acceptable.
- Backends: Mono (timed x64 and 32-bit x86); IL2CPP (same class library, untimed; the round trip run in Windows x64 IL2CPP Master and Release players with text byte-identical to Mono's, V13-F03); not Burst.
- Mechanism: G7 and G15 print fewer digits than needed to identify a float or double uniquely (9 and 17). `"R"` prints 15 digits (float: 7) when the class library's internal check maps them back to the value, else 17 (9). Double `"R"` fails in two ways: Unity's parser is not correctly rounded (NUMERICS-39), so the check accepts 15-digit texts that an exact parser maps to a neighbour; and for 3-4 per million doubles in ±1000 the check accepted a text that `double.Parse` itself maps to a neighbour (why was not isolated). A 17-digit text identifies any double, so `"G17"` avoids both (V13-F03).
- Evidence: Mono x64 E5 (Z083-F01, F02-F06, Z083-F02, Z680-F03); class-library source E1 (E01-F16); Windows digit path IL and libil2cpp source E4 (F10-F04); Windows x64 Mono, IL2CPP Master and Release players E5, offline exact-parser check E4 (V13-F03)
- Conflicts: F02-F06 vs Z083-F01 on whether double `"R"` fails with Unity's own parser: settled by V13-F03 (see Conflicts), each finding was right about its own example; `"G17"` is safe under both.
- Knowledge target: knowledge/span-simd-concurrency/string-parsing.md:4 (Utf8Formatter) is missing the round-trip formats; proposed new section there. fixes.md: string-parsing.md L4 "hot paths should still prefer TryFormat into a pooled buffer" (its conflict settled by V13-F03).
- Verify: rerun both round-trip probes over the same float inputs with failing bit patterns logged; IL2CPP player run.
- Verify result (2026-12-17, class C, kept): probe to build: managed player: Windows x64 Mono and IL2CPP Release round trip of the same float and double inputs with `G9`, `R` and `G17` under the invariant culture, logging failing bit patterns; changes: the double `"R"` advice and the "disputed" wording of this rule and its Conflicts entry (F02-F06 against Z083-F01).
- Verify result (2026-12-19, class C probed): settled, no longer disputed: over the same inputs, double `"R"` failed for 3-4 per million doubles in ±1000 with Unity's parser and about 90 per million with an exact parser (each finding was right about its own example), while `"G17"` and float `"R"`/`"G9"` never failed; Mono, IL2CPP Master and IL2CPP Release printed identical text, so IL2CPP is run, not only "same class library" (V13-F03, E5).

### NUMERICS-39: Do not rely on double.Parse, float.Parse or Utf8Parser for correctly rounded results
- Class: conditional
- Rule: Unity's `double.Parse`, `float.Parse` and `Utf8Parser.TryParse` (and `Utf8JsonReader.GetDouble`, which uses it) are not correctly rounded (9,765 of 20,000 midpoint inputs wrong by one ulp), throw on overflow, and parse "-0" as +0. Where exact parsing matters (save files compared bit-for-bit, deterministic data), use an exact parser: csFastFloat (netstandard2.0, exact, 1.2-3.5x faster) would be a new dependency and needs Mark's decision; a hand Clinger fast path covers common cases. Keep parsers out of Burst FloatMode.Fast (division by a power of ten becomes an inexact reciprocal multiply). Pass the invariant culture (the current culture adds about 70 ns to `int.Parse` on Mono x64).
- Do not apply when: a one-ulp error is acceptable (most configuration and UI input).
- Backends: Mono (timed x64), IL2CPP (same class library, untimed); Burst for the Clinger path (X64_SSE4, ARMV8A); all ISAs.
- Mechanism: Unity's class library uses the pre-.NET Core 3.0 digit-buffer conversion with a lossy 64-bit multiply, not an exact algorithm.
- Evidence: Mono x64 E5 (Z131-F01, F02-F07, Z131-F07); source E1 (E05-F11); Burst E4 (I08-F10)
- Conflicts: E08-F09 recommends Utf8Parser (see Conflicts).
- Knowledge target: knowledge/span-simd-concurrency/string-parsing.md:3 contradicts it (recommends Utf8Parser end to end and names ISpanParsable<T>, which Unity lacks).
- Verify: parse the 20,000 midpoint set on a Mono and an IL2CPP player and count results different from an exact reference.
- Verify result (2026-12-17, class A (Mono) and C (IL2CPP), deferred): 9,765 of 20,000 midpoints wrong on Mono x64 (Z131-F01, E5; source E05-F11, E1); an IL2CPP run would not change the rule, which says it uses the same class library.

### NUMERICS-40: Unity.Mathematics matrices are column-major: use math.mul, never * for matrix products
- Class: hard
- Rule: In `Unity.Mathematics`, `*` on matrices and vectors is component-wise; use `math.mul(m, v)` and `math.mul(a, b)`. When porting `System.Numerics` code, `a * b` there equals `math.mul(b, a)` here (row-vector vs column-vector convention), although the memory layouts match.
- Do not apply when: component-wise multiplication is intended.
- Backends: general managed (Mono, IL2CPP) and Burst; any architecture.
- Mechanism: Unity.Mathematics follows the shader convention (column vectors, `mul`), System.Numerics the row-vector convention.
- Evidence: Burst E4 (B15-F13); Mono runtime probe E4 (D06-F05)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/numeric-correctness.md; missing.
- Verify: unit test that `math.mul(m, v)` matches `Matrix4x4.MultiplyPoint3x4` for a TRS matrix.
- Verify result (2026-12-17, class A): `math.mul(m, v)` against the System.Numerics order, with a Mono runtime probe, is D06-F05 (E4); the layouts agree and `*` is component-wise (B15-F13, E4).

### NUMERICS-41: Use half for storage only; convert to float for math
- Class: default
- Rule: Keep `half`/`halfN` for storage and transfer; convert to float before arithmetic. Neon FP16 vector intrinsics and `vcvt_f32_f16` do not compile in Burst 2.0.0, and `System.Half` does not exist in Unity's API profile.
- Do not apply when: never for arithmetic; storage use is the point.
- Backends: IL2CPP and Burst (x64 AVX2 conversion probed); Burst ARM64 FP16 targets (ARMV8A_AARCH64_HALFFP, ARMV9A) fail to compile the intrinsics.
- Mechanism: `half` in Unity.Mathematics has no arithmetic operators, and Burst 2.0.0 looks for the `f16` type in a forwarding shim assembly.
- Evidence: Burst and IL2CPP E4 (B15-F20); Burst ARM64 E4 (G14-F10)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/math-library-costs.md; missing.
- Verify: Burst Inspector of a half4-to-float4 conversion; compile a `vaddh_f16` probe on ARMV8A_AARCH64_HALFFP.
- Verify result (2026-12-17, class A): Burst asm of the half-to-float conversion on x64 AVX2 is B15-F20 (E4); Neon FP16 intrinsics failing to compile on ARMV8A_AARCH64_HALFFP is G14-F10 (E4, compiled from an x64 host, not run).

### NUMERICS-42: Write generic numeric code with a struct operations type parameter, not generic math
- Class: hard
- Rule: Generic math and static abstract interface members (C# 11, .NET 7) are not available in Unity; write numeric generics with a struct "operations" type parameter (`where TOps : struct, IOps<T>`) so each instantiation specializes.
- Do not apply when: the code is not generic.
- Backends: general managed; C# 9 (Unity's language version).
- Mechanism: the runtime feature behind static abstract members is missing, so the compiler rejects it; a struct type argument gets its own specialized code.
- Evidence: Unity compiler probe E4 (A14-F21)
- Conflicts: none
- Knowledge target: proposed new knowledge/compiler-runtime/math-library-costs.md; missing (knowledge/compiler-runtime/il2cpp-generics-limits.md covers generics but not this pattern).
- Verify: compile a static abstract member in a Unity 6.6 project (error), and the struct-ops form (compiles, specialized in IL2CPP output).
- Verify result (2026-12-17, class A): static abstract members fail with CS8919 and the struct-operations form is the substitute (A14-F21, E4); struct type arguments get their own IL2CPP specialization (Z804-F02, Z771-F09, E4).

### NUMERICS-43: Compare squared lengths instead of lengths
- Class: default
- Rule: For distance comparisons use `sqrMagnitude` or `math.lengthsq`/`distancesq` against a squared threshold instead of `magnitude`/`length`.
- Do not apply when: the actual length is needed.
- Backends: Mono, IL2CPP and Burst; x86-64 (AVX2 machine) measured.
- Mechanism: the squared form skips a square root.
- Evidence: Mono, IL2CPP and Burst E3 (K10-F03)
- Conflicts: none
- Knowledge target: knowledge/csharp-rules/write-algorithms.md:7 and knowledge/unity-api/antipatterns-b10-b17.md:6 (row 11) agree.
- Verify: no new check needed; existing rule.
- Verify result (2026-12-17, class A): existing rule, no new check (K10-F03, E3; agreeing knowledge noted in the candidate).

### NUMERICS-44: Use branchless abs, min and sign masks only on Mono with unpredictable data
- Class: benchmark-dependent
- Rule: Native compilers (Burst, clang, MSVC) already turn a ternary into a conditional move or `andps`, so bit-mask forms of abs, min, max and sign help only on Mono, and only when the data is unpredictable; in Burst use the library `abs` or a ternary, not `if`/`else`. For float sort keys on Mono, the xor-mask transform was 4.3x faster than the ternary with random signs.
- Do not apply when: IL2CPP or Burst (the compiler already emits branchless code); predictable data on Mono.
- Backends: Burst and IL2CPP C++ under clang and MSVC (asm); Mono x64 (timed).
- Mechanism: Unity's Mono keeps a ternary as a branch, which mispredicts on random data.
- Evidence: Burst and IL2CPP E4 (I15-F07); Burst E3 (K07-F14); Mono x64 E5 (M02-F04)
- Conflicts: none
- Knowledge target: knowledge/compiler-runtime/branch-optimization.md:5 is partly wrong ("the JIT usually already emits cmov": not Unity's Mono).
- Verify: Mono player benchmark of ternary vs mask with random and sorted data.
- Verify result (2026-12-17, class A): Mono timing of ternary against mask with random and all-positive data (6.3 against 2.1 ns for the ternary, mask 1.47) is M02-F04 (E5); native compilers emit branchless code in asm (I15-F07, E4).

### NUMERICS-45: Keep decimal out of hot code and Burst; treat char in Burst as a 16-bit integer only
- Class: default
- Rule: Do not use `decimal` in hot code (16-byte software arithmetic, always checked) or in Burst (documented as unsupported, only partly compiles); use `char` in Burst only as a 16-bit integer, never with char APIs.
- Do not apply when: money or exact decimal fractions in cold code (use decimal there).
- Backends: Burst x86-64 (probed); Mono and IL2CPP for the cost.
- Mechanism: `decimal` has no hardware support and its operations are library calls.
- Evidence: Burst E4 (B03-F18)
- Conflicts: none
- Knowledge target: knowledge/jobs-burst-dots/burst.md is missing the type list; proposed new knowledge/compiler-runtime/math-library-costs.md.
- Verify: compile a decimal and a char probe in Burst and read the errors.
- Verify result (2026-12-17, class A): the `decimal` and `char` Burst compile probes and their errors are B03-F18 (E4).

### NUMERICS-46: Never hash, compare or serialize raw float bits that can hold NaN; canonicalize first
- Class: hard
- Rule: Before hashing, comparing bitwise or serializing raw float bits (lockstep checksums, replay hashes, `math.asuint`, `BitConverter`, unsafe casts, `Equals` on bit-copied structs), replace NaN with one canonical value (`math.isnan(x) ? canonicalNaN : x`) and canonicalize signed zeros (NUMERICS-08). Only "the value is NaN" is portable: the same computation gives `FFC00000` on x64 (Mono, IL2CPP and Burst) and `7FC00000` on ARM64, NaN literals (`float.NaN`, a constant-folded `0f / 0f`) are `7FC00000` on IL2CPP and `FFC00000` on Mono and Burst, constant folding in LLVM may give another pattern (Burst folds a local `z / z` to `7FC00000`), and which payload survives `a + b` depends on operand order and on what each backend's compiler did to the code (in one x64 run the same inline `p1 + p2` kept `p1`'s payload on Mono and `p2`'s on IL2CPP and Burst). Do not encode error information in NaN payloads.
  - Settled (2026-12-19, V13-F04): bits printed in Windows x64 players, one run each, operands read at run time, Mono / IL2CPP Master / IL2CPP Release / Burst (a `.Run()` job, same values in all three players): `zero / zero`, `inf - inf`, `zero * inf` and `math.sqrt(-1)` (managed also `Mathf.Sqrt(-1)`) `FFC00000` on all four; `float.NaN` and a `0f / 0f` folded by the C# compiler `FFC00000` / `7FC00000` / `7FC00000` / `FFC00000`; a local `float z = 0f; z / z` `FFC00000` except Burst `7FC00000`; with quiet NaNs `p1` = `7FC00001` and `p2` = `7FC00002`, inline `p1 + p2` / `p2 + p1` gave `…01` / `…02` on Mono and `…02` / `…02` on IL2CPP and Burst, inline `p1 * p2` / `p2 * p1` `…01` / `…02` on Mono, `…02` / `…02` on IL2CPP and `…01` / `…01` on Burst; non-inlined `Add` and `Mul` kept the first operand on every backend; doubles alike (`double.NaN` `7FF8…0` on IL2CPP only; Burst's inline `d1 + d2` and `d2 + d1` both kept `d1`) (E5). Machine code (E4): MSVC compiled both inline float sums to the same `addss` (one of them with its operands swapped) and kept the local `z / z` as a run-time `divss`; Burst computes the add and the multiply over both operand orders in one vector and stores one lane for both expressions, folds the local `0f / 0f` to `7FC00000` and stores the C# compiler's NaN constants unchanged; IL2CPP writes every NaN literal as a positive quiet NaN (Z386-F01). Not checked: which Burst target ran (the `x64_sse2` and `avx2` code have the same shape). ARM64 not run.
- Do not apply when: the value is proven never to be NaN; the bits never leave one process run.
- Backends: Mono x64 (run); IL2CPP x64 Master and Release and Burst x64 (run in Windows x64 players, V13-F04; Burst `x64_sse2` and `avx2` code have the same shape, which target ran was not checked); ARM64 from the Arm architecture rules; Burst Deterministic mode does not promise NaN bit patterns.
- Mechanism: x86 creates a negative default NaN and keeps the first operand's payload, Arm's default-NaN mode returns a positive default NaN, and IEEE 754 does not say which NaN wins when two meet. Every x64 difference between backends comes from the compilers: IL2CPP writes NaN literals as `7FC00000`, MSVC swapped the operands of one inline sum, and Burst merged both operand orders into one vector operation (V13-F04).
- Evidence: Mono x64 E5, ARM64 E1 (Z386-F01); Windows x64 Mono, IL2CPP Master and Release and Burst players E5, generated C++ and machine code E4 (V13-F04)
- Conflicts: none
- Knowledge target: knowledge/networking/latency-prediction.md:18-22 is missing it; proposed new knowledge/compiler-runtime/numeric-correctness.md. fixes.md: networking/float-determinism.md L7 (added in PR #50 from the latency-prediction.md L20 entry) states the NaN bits; the payload condition and the x64 computed-NaN result on IL2CPP and Burst are V13-F04's.
- Verify: print `math.asuint(0f / zero)` on x64 and ARM64 players (IL2CPP and Burst), and `p1 + p2` vs `p2 + p1` for two NaN payloads.
- Verify result (2026-12-17, class C, kept (x64) and D (ARM64)): probe to build: managed player and Burst job: IL2CPP Windows x64 Release player and a Burst job print `math.asuint(0f / zero)` and `p1 + p2` against `p2 + p1` for two NaN payloads; changes: the Backends "IL2CPP x64 and Burst x64 ... (not run)" and the `FFC00000` on x64 claim for IL2CPP and Burst; Mono x64 is run (Z386-F01, E5, which also notes the IL2CPP NaN literal is `7FC00000`); the ARM64 value is hardware-limited and stays the Arm rules (E1).
- Verify result (2026-12-19, class C probed (x64)): run in x64 players: computed NaNs are `FFC00000` on Mono, IL2CPP Master and Release and Burst, as the rule says; NaN literals (`float.NaN`, a folded `0f / 0f`) are `7FC00000` on IL2CPP only, and Burst folds a local zero divided by itself to `7FC00000`; the payload kept by the same inline `p1 + p2` differs by backend in one run (Mono `p1`, IL2CPP and Burst `p2`; Burst also gives `p1 * p2` and `p2 * p1` one shared result); a non-inlined add keeps the first operand on every backend; the Backends "(not run)" can go for IL2CPP x64 and Burst x64 (V13-F04, E5).

## Conflicts

- Mono float32 mode: A16-F19 says Unity's Mono keeps float arithmetic in single precision; A07-F04 reads `-O=-float32` in the 6000.6.11f1 Unity.dll and UnityPlayer.dll strings (E4), and K10-F02's Mono timings (float slower than double, E3) fit A07-F04. Settle with a run in a Mono player: an expression whose float result differs from its double-rounded result, or a JIT dump of a float add.
  - Settled (2026-12-18, Mark, on V07-F05): a Windows x64 Mono player's JIT machine code for a one-accumulator `float` sum loop converts the accumulator to double (`cvtss2sd`), adds with `addsd` and converts back (`cvtsd2ss`) for every element (E4), so A16-F19 does not hold for that code and A07-F04 and K10-F02 stand. Why (likely Mono's `float32` option being off) is not isolated, and other float operations were not read (LOOPS-14).
- Double "R" round trip (corrected 2026-12-12: both findings say float "R" round-trips every sample): F02-F06 (E5) reports that "R" fails for 6 doubles per million in ±1000 with both Unity's parser and an exact parser; Z083-F01 (E5) reports 0 failures in 196,622 with Unity's parser and about 76 per million with exact parsers. Settle by rerunning both probes over the same inputs with the failing bit patterns logged.
  - Settled (2026-12-19, V13-F03): rerun over the same inputs with the failing bit patterns logged, in Windows x64 Mono, IL2CPP Master and IL2CPP Release players (byte-identical text): double `"R"` failed for 3-4 per million in ±1000 with Unity's parser and about 90 per million with an exact parser (2 and 130 of 200,000 random bit patterns), and both cited examples reproduced, so each finding was right about its own example: with Unity's parser, F02-F06's 6 per million and Z083-F01's 0 in 196,622 both fit these rates, and Z083-F01's about 76 per million with exact parsers fits the exact-parser rate (E5). `"G17"` and float `"R"`/`"G9"` never failed; NUMERICS-38 keeps `"G17"` for doubles, no longer as a disputed point.
- Mono explicit divide checks: A07-F20 says all Mono backends insert an explicit divide-by-zero compare; I06-F06 reads the source and says x64 Mono does not (the hardware fault is translated), except on tvOS and watchOS. Both agree that Mono throws DivideByZeroException; only the cost of the compare differs.
- Default x64 Burst target: B15-F05 follows the Manual (SSE2 plus SSE4); Z059 reads `CpuTargetsX64` = 72 in the 6.6 IL (SSE2 plus AVX2). This decides whether FMA and `vroundps` are available by default and what `floor` costs. Settle by reading the target list in a player build's Burst manifest.
  - Settled (2026-12-17, Z793-F05): a default 6000.6.11f1 Windows x64 player ships X64_SSE2 and AVX2, no X64_SSE4 (E4; only without a saved `BurstAotSettings_*.json`): AVX2 CPUs get FMA and `vroundps`, every other x64 CPU runs the SSE2 variant, where `floor` calls the C runtime (BURST-26).
- Utf8Parser for floats: E08-F09 recommends Utf8Parser for parsing; Z131-F01 (E5) shows Utf8Parser, like double.Parse, is not correctly rounded for doubles. The candidate keeps Utf8Parser for speed only where exactness is not needed.
- IL2CPP float-to-int on ARM: A16-F19 says IL2CPP emulates x86 conversion results on ARM; Z163-F04 (generated C++ and ARM64 asm, E4) shows clang ARM64 builds saturate (NaN gives 0) and only MSVC ARM64 still emulates. Resolved in favour of Z163-F04; listed so the rules phase sees it.
- `math.lzcnt` on x86: I15-F03 calls it a single instruction; I15-F01 and Z092 (asm, E4) show `bsr` plus `xor` even with AVX2, because Burst does not assume LZCNT. Resolved in favour of the asm.
- FloatPrecision.Low scope: B15-F08, I17-F03 and I17-F07 describe Low as switching most transcendentals to the 350-ulp kernels; Z069-F06 (asm and coefficient matches, E4) shows Low changes only sin, cos, pow, exp10 and fmod. Resolved in favour of Z069-F06.
- `branch-optimization.md:7` on origin/main says the BCL Math.Min/Max/Clamp are already optimal and vectorizable; Z162-F01, Z680-F05, K08-F08 and F02-F10 contradict it for float (NaN handling blocks a single min instruction, icall or class-init cost on Mono and IL2CPP).
- `string-parsing.md:3` on origin/main recommends Utf8Parser end to end and names ISpanParsable<T>; Z131-F01 shows the float path is not correctly rounded, and ISpanParsable<T> does not exist in Unity's API profile.

## Dropped

- E01-F05: CoreCLR-only `bt` code generation; the finding itself says no source change is needed, no Unity effect.
- E07-F23: .NET 9 BigInteger implementation lessons; not actionable for game code (BigInteger is not on a hot path in Unity projects and the changes are CoreCLR-only).

## Coverage

- unity-compat: A01-F05, A01-F06, A01-F07, A02-F09, A02-F10, A04-F02, A06-F18, A09-F22, A10-F05, A11-F01, A11-F04, A12-F08, A13-F11, C02-F03, F10-F03
- simd: A06-F19, C07-F04, C07-F21, C07-F24, C07-F25, C07-F28, D06-F01, D06-F02, D06-F03, E07-F09, E07-F24, E08-F10 (its Topics line has the invalid tag "burst"), E09-F07, G14-F05, H02-F12, I01-F03, I01-F25, I11-F05, I11-F06, I11-F07, I17-F13
- loops: B06-F07, C07-F12, C07-F23, E07-F04, E09-F03, G04-F08, G11-F12, G14-F06, H02-F06, H02-F10, H02-F11, I01-F08, I01-F30, I16-F01, I16-F02
- compiler: B06-F12, B08-F15, B08-F16, H03-F15, E03-F08, E05-F09, E08-F06, E09-F04
- algorithms-collections: B03-F24, B15-F17, E02-F16, E03-F17, E05-F08, E06-F12, F01-F06, J09-F05, J15-F01, M02-F02, Z069-F07, Z555-F01, Z555-F03
- strings-serialization: C02-F35, E01-F11, E04-F18, E04-F27, E05-F13, E06-F09, E07-F20, E08-F09 (its Topics line has the invalid tag "strings-text", so the strings merge may miss it; its random-bias part is covered by NUMERICS-37's mechanism), I06-F09, I08-F09, J02-F05, Z092-F02, Z092-F03
- interop-unsafe: A14-F24, A15-F08, A15-F09, C02-F17
- allocation-gc: A16-F15, E01-F03
- csharp-general: E02-F19
- memory-layout: A14-F34 (C# 14, not available in Unity), K07-F13
- burst-jobs: B06-F09, B15-F05 (default x64 target; see Conflicts)
- cpu-architecture: G04-F12, G11-F03
- concurrency: I02-F16
- measurement: C09-F10, C09-F11, O05-F12
