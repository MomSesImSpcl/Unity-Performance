# Merged findings: burst-jobs

Status: done (ID check passed: 85 of 85 homed IDs placed exactly once, all in candidate Evidence lines or evidence tables; 0 missing, 0 duplicates, 0 IDs from other topics homed here, 0 dropped, 0 re-homed; every "(homed in X)" citation passes research/merge-cites.cjs). 38 candidates, 11 with a hard class (8 hard only: BURST-02, 04, 07, 15, 19, 23, 24, 27; 3 hard plus default: BURST-05, 35, 36); 5 conflicts, 2 settled, 3 open (one of them partly settled).
Inputs: findings frozen at commit 76e4fcb; homes from research/merged/homes.md (burst-jobs, 85 IDs, all read in full); tagged list (407 IDs) cited only; research/fixes.md cited per knowledge target; knowledge/ at origin/main 3a16532; 2026-12-12.

Reading notes: each input finding ID has exactly one home, either in one candidate's Evidence line, in Dropped or in Re-home. Rule, Conflicts, Verify and Also relevant lines may mention IDs homed elsewhere. Knowledge line numbers refer to origin/main. Scope: Burst 2.0.0 (built into 6000.6.11f1, LLVM 21) and the job system. Rules homed elsewhere and only cited here: job scheduling, `ScheduleBatchedJobs`, batch sizes, dependencies, `Complete` placement and worker counts (CONC-22, CONC-23, CONC-25); loop vectorization, `Hint`, `Loop.ExpectVectorized` and raw-pointer `[NoAlias]` loops (LOOPS-09, LOOPS-10, LOOPS-20, LOOPS-25, LOOPS-26); `Constant.IsConstantExpression` and Burst inlining (COMP-28, COMP-31); `FloatMode` and `FloatPrecision` (NUMERICS-11 to NUMERICS-14); containers (ALGO-33 to ALGO-40). Only one test machine exists (i7-5930K, Haswell-E, Windows 10 x64): every ARM64 claim below is generated code (E4) or a historical report, never a 6.6 timing, and stays in Verify.

## Candidates

### BURST-01: Write Burst code inside the HPC# subset and treat every Burst compile error as a performance bug
- Class: default (backend-specific: Burst)
- Rule: Code reachable from a Burst entry point may use structs, primitives, pointers, `ref`/`out`, `fixed`, `stackalloc`, enums of any underlying type, `static readonly` data (BURST-03), struct instance and extension methods, interface-constrained generics, `try`/`finally`, `using` and `foreach` over concrete containers, and C# 9 syntax that lowers to locals, branches and static calls (static local functions, switch expressions and relational patterns, `nint`, `int?` with `??`, tuple deconstruction, default interface methods through constrained generics). It rejects, each with a fixed BC error: `catch`, stores to statics other than `SharedStatic` (BURST-05), non-readonly static loads, `new` of any class or array, boxing (including `Enum.HasFlag` and enum `GetHashCode`/`Equals`), calls into managed-only code (string members, lambdas and `Func<>`, `lock`, `EqualityComparer<T>.Default`, culture-aware `char` methods), `typeof` outside the generic type test of BURST-09, multi-dimensional arrays, a `string` job field and managed C# function pointers (`delegate*<...>`; `delegate* unmanaged[Cdecl]` compiles to a plain indirect call). Test enum flags with `(v & F) != 0`. In the Editor a job that fails to compile runs as managed code, so a Burst error in the Console means a slow job, not a broken one.
- Do not apply when: the code never runs under Burst; for the IDE's view of these rules see BURST-38 (the Unity Console is authoritative).
- Backends: Burst 2.0.0 (6000.6.11f1 bcl), all targets; C# 9.
- Mechanism: Burst has no GC heap, type objects or object vtables, so IL that needs an object reference, a heap allocation or run-time type information has no lowering; the frontend rejects it while walking each entry point's call graph. Only reachable code is checked, and field type checks are uneven (an unused `int[]` job field compiled, an unused `string` field still failed), so "unused is fine" is not a rule.
- Evidence: Burst E1, E4 B03-F01 (one probe per construct with its error code); E4 B03-F26 (eight C# 9 syntax probes); E1, E4 B03-F19 (enums with explicit storage compile, `HasFlag` BC1020, enum `GetHashCode`/`Equals` BC1001).
- Conflicts: none (B03-F01's `typeof` error BC1025 and F05-F09's folding of `typeof(T) == typeof(X)` are different forms; see BURST-09).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:7 (contradicts: "ordinary arrays" and "`throw`" are listed as not allowed, but `static readonly` arrays and simple throws compile; fixes.md: burst.md L7); new file knowledge/jobs-burst-dots/burst-hpc-subset.md.
- Verify: whether the job system's schedule-time check rejects an unused managed field that Burst ignores (not probed by B03-F01; Z094-F08 shows a reference-type field throws at `Schedule` for a non-Burst job).
- Also relevant: B03-F17 (homed in LOOPS-05) for `foreach` over native containers and constrained generics inlining fully.

### BURST-02: Guard every Burst `throw` with `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]` and never rely on exceptions for control flow or cleanup
- Class: hard (correctness: an unguarded throw aborts players, and `finally` does not run on the exception path)
- Rule: In Burst code use `throw` only for checks that may vanish in players: put each throw inside a method marked `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]` (otherwise warning BC1370 and an abort in players). Never use exceptions for control flow, and never rely on `finally`, `using` or `Dispose` to release native memory, Interlocked-based locks or counters when an exception passes: Burst does not run them. Validation that must hold in shipped builds returns an error code or a status flag. Throw only `throw new SomeException("literal")` or the same with an interpolated message written inline: an exception returned by a method or a user exception class aborts as `InvalidOperationException` with the real type and message lost, and an exception stored in a local first does not compile (BC1021). A separate throw-helper method gains nothing in Burst, because the throw block is already a cold block.
- Do not apply when: a deliberate crash is wanted (suppress BC1370 with `[IgnoreWarning(1370)]` on that method); managed-only code, where throw helpers and exception costs follow other rules.
- Backends: Burst 2.0.0, all targets; Editor (exception reported to managed code and the Console) and players (abort).
- Mechanism: Burst does not unwind. A throw becomes a call to the abort hook with the type name and message as constant strings, followed by a trap, and `finally` code exists only on the normal path. `[Conditional]` is honoured twice: Roslyn removes the call where the symbol is undefined (every player, BURST-18), and Burst removes it when its own safety checks are off (BURST-17).
- Evidence: Burst E1, E4 B03-F02 (x64 disassembly: abort call plus `int3`, the `finally` store only on the normal path); E1, E4 B03-F03 (five throw-pattern probes); E1, E4 B03-F04 (guarded check dropped with safety Off and kept under On and Force On; an unguarded throw aborts under all three).
- Conflicts: none (B03-F04: the standalone compiler printed no BC1370, so the warning comes from the Editor and build integration).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:7 (contradicts "`throw` (restricted)"; fixes.md: burst.md L7 already carries the guard rule); new file knowledge/jobs-burst-dots/burst-hpc-subset.md.
- Verify: Editor behaviour after a Burst exception inside a `try` whose `finally` releases an Interlocked flag (per B03-F02's mechanism the flag stays held; not run).

### BURST-03: Give jobs constant tables as `static readonly` data in a small type whose every initializer Burst can evaluate
- Class: default (backend-specific: Burst)
- Rule: Give Burst code constant lookup tables as `static readonly` fields (scalars, structs, `float4`, primitive or struct arrays, arrays filled by a loop in a static constructor, fields derived from other fields): Burst evaluates them at compile time and folds them into immediates or constant data, with no NativeArray, job field or safety handle. Keep such data in its own small static type whose every initializer is evaluable (literals, arithmetic, array initializers, loops; precompute transcendental constants as literals): one non-evaluable initializer anywhere in the type (`Math.Sin`, `math.sin`, a `new object()` lock) moves all of the type's statics to a run-time initializer, so every use becomes a memory load, and a loop-filled array in that type then fails to compile (BC1022 plus BC1360). Index such arrays and read `Length` in place only: passing one to a method (BC1016), writing an element (BC1022) or nesting fails; for a table that must be passed around use a `ReadOnlySpan<T>` over a NativeArray or a `ReadOnlySpan<byte>` property over a byte-array initializer, which also compiles to constant data. `IntPtr.Size`, `BurstCompiler.IsEnabled` and `BurstRuntime.GetHashCode32/64<T>()` fold to constants; the type hashes are the stable way to key per-type data in Burst.
- Do not apply when: managed code changes the table at run time (Burst keeps its compile-time copy; treat the table as immutable); the data is a string (BURST-04); large per-level data that is loaded, not compiled in (a NativeArray or a blob asset, BURST-34).
- Backends: Burst 2.0.0, all targets.
- Mechanism: an IL interpreter in the frontend runs the type's static constructor and emits the results as LLVM constants, which the optimizer folds like literals. Evaluation is all or nothing per type; the run-time fallback is ordinary Burst code, which cannot build managed arrays or objects.
- Evidence: Burst E1, E4 B03-F06 (seven static-data probes: `T.Length` folded to 8, `T[2]` to 30, a variable index one load from a data symbol); E1, E4 B03-F07 (`Math.Sin`, `math.sin`, mixed array, neighbouring managed field, throwing and DllImport initializer probes); E1, E4 B03-F08 (pass, write and nest probes); E1, E4 B03-F25 (`IsEnabled` folded to 1, `GetHashCode64<float4>` to an immediate).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/burst.md:7 (contradicts "ordinary arrays" not allowed; fixes.md: burst.md L7); new file knowledge/jobs-burst-dots/burst-hpc-subset.md.
- Verify: a timing of a folded table against a NativeArray job field in a real job (codegen only so far).

### BURST-04: Never read a `static readonly string` from Burst code; use `const string` or a literal
- Class: hard (correctness: compiles without error or warning into a bogus constant pointer)
- Rule: Never read a `static readonly string` (in the job struct or any other type) from Burst code, whether for `Debug.Log`, a FixedString assignment or anything else; use `const string` or a literal at the use site.
- Do not apply when: never in Burst code; managed code is unaffected.
- Backends: Burst 2.0.0 (frontend 5e66a987); x86-64 generated code read; other targets not read.
- Mechanism: the compile-time evaluator's address for the string object leaks into the generated constant (the IR holds pointer 0x100A and the code reads the length from absolute address 0x1008) instead of a reference to emitted string data; `const string` emits real constant data.
- Evidence: Burst E4 B03-F09 (IR constant and disassembly of four probes with a `const` control; not executed).
- Conflicts: none. Rider's Burst inspections do not flag it (BURST-38).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:7 (missing; fixes.md: burst.md L7 already lists it); new file knowledge/jobs-burst-dots/burst-hpc-subset.md.
- Verify: run it (expected an access violation or a garbage log: 0x1008 lies in Windows' never-mapped lowest 64 KB); if confirmed, add it to HANDOFF Open decisions (report to Unity is Mark's decision).

### BURST-05: Share mutable statics with Burst only through `SharedStatic<T>`, created once, with an unmanaged `T`
- Class: default (performance); hard (correctness: unmanaged `T` only, initialized from managed code before Burst reads it)
- Rule: For a static that Burst code writes, or that managed and Burst code share, declare `static readonly SharedStatic<T> X = SharedStatic<T>.GetOrCreate<TContext>()` (or `<TContext, TKey>`) with an unmanaged `T`, initialize it from managed code (for example a static constructor) before any Burst read, and use `X.Data` in hot code: `GetOrCreate` is a native lookup, so call it once into the static field; `.Data` is one pointer dereference. Copy the value into a local in hot loops when stores through other pointers could force reloads (BURST-20). It gives no synchronization: parallel writers race unless they use Interlocked, and the job safety system does not see it. Use the generic `GetOrCreate` forms; the `System.Type` overloads hash by reflection and work from C# only.
- Do not apply when: the data is constant and evaluable at compile time (BURST-03 folds it); per-job data (pass it in the job struct or a container).
- Backends: Mono, IL2CPP and Burst; all targets.
- Mechanism: the storage is unmanaged memory keyed by the type pair (16-byte default alignment); the field holds a pointer, so each Burst access is one pointer load plus the data access. `SharedStatic<T>` constrains `T` only to `struct`, and its unmanaged check is `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]`, so in players a managed `T` reaches native memory the GC does not scan.
- Evidence: Burst E1, E4 B03-F10 (disassembly of a read and a write); E4 B19-F26 (6.6 source: `GetOrCreate` calls native `GetOrCreateSharedMemory`, `.Data` makes no call); E1, E4 N02-F19 (Rider inspection page and source; 6.6 BurstModule IL: `struct` constraint, conditional unmanaged check, `Type` overloads).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/burst.md (missing: `SharedStatic`); new file knowledge/jobs-burst-dots/burst-hpc-subset.md.
- Verify: whether `SharedStatic` contents survive between Play sessions with domain reload off (not in the findings; relevant to knowledge/csharp-rules/static-reset-no-domain-reload.md).

### BURST-06: In Burst use strings only as literals or literal-format interpolation for `Debug.Log`, FixedString and exception messages
- Class: default (backend-specific: Burst)
- Rule: Use a string in Burst only as a literal, or as an interpolated string or `string.Format` with a literal format, passed to `Debug.Log`, `LogWarning` or `LogError`, assigned to a FixedString, or used as an exception message (BURST-02). Format arguments must be built-in value types or Mathematics vectors (not `half` vectors); a struct argument prints its type name. More than three arguments use the `object[]` overload, which needs a constant size and no control flow in arguments (a `?:` argument is BC1352). Concatenation and string members are BC1016 and a `string` struct field is BC1051. Carry text between methods in a FixedString (STR-24). Keep log calls out of hot loops: each site costs a stack buffer, inline formatting code and a call, although nothing is allocated.
- Do not apply when: managed code.
- Backends: Burst 2.0.0, all targets.
- Mechanism: Burst keeps its own string form (16-bit length prefix plus UTF-8 bytes in constant data) and its own formatter; formatting writes into a stack buffer and calls the engine log, and no managed string exists.
- Evidence: Burst E1, E4 B03-F11 (log, format, concatenation, struct-argument and string-parameter probes; a literal passed to a non-inlined user method compiled although the Manual forbids it, so do not rely on it); B14-F16 (homed in strings-serialization, STR-24) for FixedString internals.
- Conflicts: none between findings (B03-F11's probe is looser than the Manual; follow the Manual).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:7 (says "strings" are not allowed; missing the log, FixedString and exception-message uses; fixes.md: burst.md L7); knowledge/span-simd-concurrency/string-parsing.md (managed formatting only; no Burst entry).
- Verify: none.

### BURST-07: Never compute side effects in the arguments of a `[BurstDiscard]` call
- Class: hard (correctness: Burst deletes the argument expressions, side effects included)
- Rule: Never compute anything with side effects in the argument list of a call to a `[BurstDiscard]` method: Burst removes the call and the whole argument expression tree, including writes made by a called method, and warns BC1371. Compute the value into a local and use the local once more (the Manual's `IsUsed(ref x)` pattern), or accept the loss explicitly with `[IgnoreWarning(1371)]`. A discarded method that sets a `ref bool` to false is the supported way to detect managed execution; it folds to a constant in Burst.
- Do not apply when: the argument is a plain local or constant, with care: release-mode C# often inlines a local into the argument, which turns it into a nested call and triggers the removal (even a NativeArray indexer read did).
- Backends: Burst 2.0.0, all targets.
- Mechanism: the discard removes the expression tree that feeds the discarded call, not just the call.
- Evidence: Burst E1, E4 B03-F13 (`Managed(Work(O))`, where `Work` writes `O[5] = 42`, compiled to an empty function; `O[1]` as argument also warned).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/burst.md (missing: `[BurstDiscard]`); new file knowledge/jobs-burst-dots/burst-hpc-subset.md.
- Verify: none.

### BURST-08: Treat Burst's warnings as correctness reports and suppress them per method
- Class: default
- Rule: Read every Burst 2.0.0 warning as a report of changed meaning, not noise: BC1370 (unguarded throw, aborts players; BURST-02), BC1371 (computation removed with a discarded call; BURST-07), BC1305 (hardware intrinsic in a `FloatMode.Deterministic` method; NUMERICS-13), BC1322 (a `Loop` intrinsic's loop was optimized away, so the vectorization check proved nothing; LOOPS-26) and info BC10590 (a function-pointer target without `[MonoPInvokeCallback]`, which can fail on IL2CPP when Burst is disabled or failed to compile). Suppress a warning per method with `[IgnoreWarning(n)]` (for BC1371 it may sit on the discarded method to cover every call site) rather than through the AOT Disabled Warnings list, which silences the number for the whole player build.
- Do not apply when: none.
- Backends: Burst 2.0.0, all targets.
- Mechanism: these five are the compiler's only reports of code whose behaviour changes silently (crash instead of exception, deleted computation, lost determinism, an empty check); every other id in the diagnostic enum is an error (for example BC1320 and BC1321 for vectorization expectations).
- Evidence: Burst E4, E1 Z059-F08 (`DiagnosticId` enum values and message strings in `Burst.Compiler.IL.dll`; BC1305 emitted by a probe; the Manual documents only BC1370 and BC1371).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/burst.md (missing); new file knowledge/jobs-burst-dots/burst-build-settings.md.
- Verify: none.

### BURST-09: Make every generic job instantiation visible to the AOT compiler; write generic Burst code over constrained struct type parameters
- Class: default (backend-specific: Burst AOT players)
- Rule: Schedule generic jobs only with closed types the AOT compiler can see (`new MyJob<int>()`, a field of a closed type), and add one `[assembly: RegisterGenericJobType(typeof(MyJob<int>))]` per specialization that is scheduled through generic code (a generic method or a field of a generic class); check a player build, because the Editor compiles such jobs on demand and hides the gap while the player runs them as managed code. Write reusable Burst algorithms over struct type parameters constrained to small interfaces, never over delegates or `IEnumerable<T>`. For per-type paths in shared generic code use `typeof(T) == typeof(X)` with `UnsafeUtility.As<T, X>(ref v)` or a pointer cast under `where T : unmanaged` (folded per instantiation in every operator form, enum types included), never `(X)(object)v`, which is BC1020 even when the box sits in the branch the type test removes.
- Do not apply when: the job is not generic; Editor-only tools.
- Backends: Burst AOT players (Editor JIT unaffected); type tests probed on X64_SSE4 (decided before code generation, so other targets should match; not probed).
- Mechanism: the AOT step walks metadata for concrete job types, and open generic code carries none; each closed instantiation compiles on its own, so a `Type` compare is a compile-time constant, while the boxing check runs on the IL before dead branches are removed. Generic delegates cannot go through `CompileFunctionPointer`.
- Evidence: Burst E1, E4 B03-F16 (bcl entry-point counts for five generic-job probes; the attribute made the generic-method case compile); E4 F05-F09 (type-test folding and BC1020 probes); historical E3 K07-F17 (2019-2020 Burst Inspector listings: interface-constrained generic search, filter and sort compiled like hand loops, `Func` versions rejected); B03-F17 (homed in LOOPS-05) for 6.6 inlining of constrained calls.
- Conflicts: none (K07-F17's crash of the most abstract variants on Burst 1.2.3 was not retested).
- Knowledge target: knowledge/jobs-burst-dots/burst.md (missing: generic jobs); knowledge/compiler-runtime/branch-optimization.md (missing: generic type tests); new file knowledge/jobs-burst-dots/burst-hpc-subset.md.
- Verify: a player build of a generic job scheduled through a generic method, without and with the attribute (bcl counts are E4, no player run); K07-F17's iterator-type-parameter variants on Burst 2.0.0.

### BURST-10: Call Burst from managed code only through static, non-generic `[BurstCompile]` methods in a `[BurstCompile]` type, one batch per call
- Class: default (backend-specific: Burst called from Mono and IL2CPP)
- Rule: To call Burst from managed code without a job, mark both the static class and the static, non-generic method `[BurstCompile]`: an instance method, a generic method, a method of a generic type or a method in an unmarked type stays managed with no diagnostic, so confirm it in the Inspector or Profiler (BURST-13). Pass a batch per call, never one element: each call is a managed-to-native transition, and a plain job beats function pointers (LOOPS-25). If managed code uses `FunctionPointer<T>`, call `BurstCompiler.CompileFunctionPointer` once per method into a `static readonly` field (each call repeats reflection, and with Burst disabled it pins a new GCHandle that is never freed) and read `Invoke` once into a cached delegate (each read creates one; on IL2CPP a new allocation every time), or call through `.Value` as an unmanaged C# function pointer.
- Do not apply when: the caller is Burst code (there `Invoke` compiles to an indirect call with no delegate); `DisableDirectCall = true` is set on purpose.
- Backends: Burst direct calls from Mono and IL2CPP, all targets; the per-read delegate allocation is verified for IL2CPP (libil2cpp source), unverified for Mono.
- Mechanism: the IL post-processor rewrites marked static methods into a call through a cached function pointer, plus a managed copy of the body for when the pointer is missing (Burst disabled, compile failed or still running in the Editor); instance and generic methods have no single native symbol and are skipped silently. `FunctionPointer<T>.Invoke` is `Marshal.GetDelegateForFunctionPointer` on every read.
- Evidence: Burst E1, E4 B03-F14 (Cecil read of the post-processor's `ProcessType`; bcl entry-point counts); IL2CPP E4, E1 B19-F24 (6.6 source, player IL, libil2cpp `MarshalFunctionPointerToDelegate` allocates per call with no cache); E4 B19-F25 (6.6 source and player BurstModule IL of `CompileFunctionPointer`); B03-F27 (homed in LOOPS-25) for jobs over function pointers; A15-F01 (homed in interop-unsafe) for unmanaged function pointer costs.
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/burst.md:11 (missing condition; fixes.md: burst.md L11 covers direct calls, delegate caching and batching; the once-per-method `CompileFunctionPointer` rule is not there, see New errors); knowledge/compiler-runtime/function-pointers.md (covers `delegate*` only).
- Verify: whether Mono caches the delegate per function pointer (B19-F24, E0).

### BURST-11: At Burst's external boundary pass every struct, vector and span by `in`, `out`, `ref` or pointer
- Class: default (backend-specific: Burst)
- Rule: Give direct-call, function-pointer and DllImport signatures only primitives, `IntPtr`/`UIntPtr`, pointers, `ref`/`in`/`out` to those, or a handle struct holding a single pointer or integer field; pass every other struct, `float4` and `v128` by `in`/`out`/`ref` or pointer (by value is BC1064, plus BC1067 for vectors), and never a `Span<T>` (BC1064) or a `ValueTuple` (BC1045, auto layout). Inside Burst code spans and tuples work freely; jobs avoid the restriction because the job struct is passed by pointer.
- Do not apply when: calls stay inside Burst code (BURST-12 covers internal calls).
- Backends: Burst 2.0.0 on X64_SSE4 and AVX2 (Windows), X64_SSE4 (Linux), ARMV8A_AARCH64 and ARMV7A_NEON32 (Android).
- Mechanism: the external boundary uses the platform C ABI, where struct and vector passing differs per OS (by pointer on Windows x64, in registers on System V), so Burst refuses those types instead of matching each ABI. On Android ARMv7 entry points take and return floats in core registers (soft-float convention), two `vmov` per float argument at the boundary only.
- Evidence: Burst E1, E4 B03-F15 (error codes of three probes; tuple disassembly); E4 G02-F03 (`v128` by value BC1064 on five targets, `in`/`out` compiles; ARMv7 `vmov` pairs).
- Conflicts: B03-F15 (Manual lists `v64`/`v128`/`v256` as boundary types) versus G02-F03; settled for direct-call methods, open for DllImport and function pointers (Conflicts).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:11 (missing: signature rules); new file knowledge/jobs-burst-dots/burst-hpc-subset.md.
- Verify: `v128` by value in DllImport and `FunctionPointer<T>` signatures.

### BURST-12: Pass large structs to out-of-line Burst helpers by `in`, and on Arm also `float4`; pass large NativeArray elements by reference
- Class: backend-specific (Burst; Arm and x64 differ)
- Rule: For Burst helpers that stay out of line (`NoInlining`, large or recursive bodies, functions that show up as separate frames in a profile), pass `float4x4` and any struct over 16 bytes as `in` (or `ref`) and return large results through `out`; on Arm targets do the same for `float4` and `float3`. By value, a `float4x4` is copied before every call, even a loop-invariant matrix inside a loop. To pass a large `NativeArray` element to a non-inlined `in` parameter in a hot loop, use `UnsafeUtility.ArrayElementAsRef` over `GetUnsafeReadOnlyPtr()`: through the indexer the element is copied every iteration. Note that `in` gives up the `noalias` fact the by-value copy carried (BURST-20 to BURST-23).
- Do not apply when: the helper inlines (Burst inlines small methods by default and Mathematics operators are `AggressiveInlining`), where all of this disappears; small structs and `float4` on x64; `ArrayElementAsRef` when the array may be disposed, or a list reallocated, while the reference lives (it is unchecked and bypasses safety checks).
- Backends: Burst 2.0.0, per-target table below.
- Mechanism: Burst lowers its internal calls with its own conventions (`x86_vectorcallcc` on Windows, `fastcc` elsewhere), not the platform C ABI. A by-value parameter larger than 16 bytes is a callee-owned copy that the optimizer cannot share between calls or hoist out of a loop. On Arm, aggregates are coerced to integer arrays and `float4` reaches the IR as `[4 x float]`, so the AArch64 vector-register rule is not used. The NativeArray indexer returns `T` by value, so C# materializes a temporary for an `in` argument.
- Evidence: Burst E4 per target (optimized IR and asm of nine probe helpers and their callers; no timing); Z162-F03 (homed in compiler) for the by-value boundary of 16 bytes on x64, 12 on ARM64 and 8 on ARMv7.

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Windows x64 (X64_SSE4, AVX2) | E4; E4, E2 | G02-F02, Z059-F10 | vectorcall; `float4` in one XMM register; `float4x4` by value copied before each call (4 load/store pairs), also inside a loop; `in` is a bare pointer; xmm6-xmm15 callee-saved; a 64-byte NativeArray element copied per iteration for a non-inlined `in` call, `ArrayElementAsRef` passes the address (X64_SSE4, safety off) |
  | Linux x64 (X64_SSE4) | E4 | as above | fastcc; small aggregates in registers as on Windows |
  | ARM64 (Android ARMV8A_AARCH64) | E4 | as above | a 3-float struct return coerced into two integer registers and unpacked again by the consumer; `float4` returned through a hidden buffer and passed as a pointer to a stack copy |
  | ARMv7 (Android ARMV7A_NEON32) | E4 | as above | hidden return buffers for a 3-float struct and for `float4` |

- Conflicts: none.
- Knowledge target: knowledge/csharp-rules/csharp-language-rules.md:10 and knowledge/memory-layout/hotpath-structure.md:3 (missing backend split: in Burst on Arm the by-value threshold is lower; fixes.md: csharp-language-rules.md L10 and hotpath-structure.md L3 already carry Z162-F03); new file knowledge/jobs-burst-dots/burst-hpc-subset.md.
- Verify: a timing of a non-inlined `float4x4` by value against `in` inside a loop on the i7-5930K (instruction counts only so far); ARM64 and ARMv7 timings cannot run here (no hardware) and stay E4.

### BURST-13: Confirm that code ran as Burst before timing it or trusting a speed-up; several paths fall back to managed code silently
- Class: default (measurement)
- Rule: Before timing Burst code or crediting Burst with a gain, confirm it ran Burst-compiled: in the Profiler Timeline Burst code carries a "(Burst)" label, and the Burst Inspector (Jobs > Burst > Open Inspector) lists what compiled. Known silent managed fallbacks: Editor Play mode compiles asynchronously and runs Mono code until compilation finishes (for timing set `CompileSynchronously = true` or Jobs > Burst > Synchronous Compilation and discard a warm-up call); a compile error (Console errors vanish when the Console is cleared); a managed-debugger breakpoint inside Burst code; Jobs > Burst > Enable Compilation turned off; direct calls of instance or generic methods (BURST-10); generic jobs the AOT step cannot see (BURST-09); and a player built without a valid platform toolchain, which ships with every Burst entry point running managed (check the Burst step in the build log). The Editor Burst menu and `BurstCompiler.Options` affect only Editor JIT compilation; players follow the per-platform Project Settings > Burst AOT Settings.
- Do not apply when: none.
- Backends: Burst Editor JIT and AOT players, all targets.
- Mechanism: an entry point that is incompatible or not yet compiled keeps running as managed code, so behaviour is unchanged and only speed drops. Players load one AOT library (`lib_burst_generated`) built during the player build and never run the managed fallback for a method Burst compiled successfully.
- Evidence: Burst E0, E1, E4 B13-F15 (article; 6.6 Manual pages for the Inspector, menu, synchronous compilation and debugging; " (Burst)" string in 6000.6.11f1 `Unity.dll`); E1, E4 B01-F01 (Editor asynchronous compile, `--burst-force-sync-compilation`, `ENABLE_BURST_AOT`); E1, E4 B01-F13 (per-platform AOT settings; a missing toolchain continues without Burst); E1, E4 B01-F14 (menu and `BurstCompilerOptions` are Editor-only; `DisableOptimizations` and `EnableFastMath` are obsolete no-ops); Z091-F04 (homed in measurement, MEAS-06) for Enable Compilation being a per-user preference that Editor benchmarks must assert.
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/burst.md:10 (agrees on the Inspector; `CompileSynchronously` matters only in the Editor; fixes.md: burst.md L10); knowledge/measurement/unity-performance-testing.md:21 (fixes.md: unity-performance-testing.md L21 marks the player part unverified; B01-F01 settles it: synchronous compilation has no effect in players); knowledge/measurement/profiler-practice.md:10 (agrees: "jobs not Burst-compiled" as a worker pitfall); new file knowledge/jobs-burst-dots/burst-build-settings.md.
- Verify: the green Timeline colour and the non-persistent Console errors in 6.6 (B13-F15 found only the label string); what a player built without a valid toolchain logs.

### BURST-14: Leave `OptimizeFor` at Default unless the Inspector shows a difference, and never set Optimize For = Size project-wide when hot loops need SIMD
- Class: backend-specific (Burst); benchmark-dependent
- Rule: Do not expect `OptimizeFor.Performance` to speed anything up: on 6.6's compiler Default, Balanced, Performance and FastCompilation produced byte-identical code for every probe (about 35 small methods: inlining, loop unswitching and float and integer vectorization all identical), and FastCompilation's documented loss of vectorization and inlining was not seen. `OptimizeFor.Size` is the one level that changed code: it turns off loop vectorization. Never set Project Settings > Burst AOT Settings > Optimize For = Size for a platform whose hot loops need SIMD, because a global Size also wins over a per-method `Performance`; mark size-sensitive code per method instead. Precedence of settings: the Editor Burst menu, then the attribute on the job or method, then `[assembly: BurstCompile(...)]`, then the Project Settings AOT defaults. Each distinct option combination is a separate compilation group. Float options: NUMERICS-11 to NUMERICS-14, set on entry points (NUMERICS-12).
- Do not apply when: code size matters more than speed for that code (download size, many cold entry points); large functions may reach inliner or pass budgets where the levels do differ (not probed).
- Backends: Burst 2.0.0 (bcl dac2ac10); X64_SSE4 and AVX2 probed; Arm targets not probed.
- Mechanism: the attribute maps to an internal level (Default and Balanced 2, Performance 3, FastCompilation 1, Size: size mode plus 3); the non-Size cases set only the level and never clear a size flag inherited from the global options; in size mode the vectorizer's cost model rejects the wider loop body.
- Evidence: Burst E1, E4 B01-F02 (attribute surface and precedence; compiler IL; option groups in the AOT manifest); E1, E4 B01-F03 (identical bodies at levels 1 to 3 on SSE4 and AVX2); E4 B01-F04 (Size: a 13-instruction scalar loop instead of the 42-instruction vector loop; global Size overrides per-method values).
- Conflicts: B13-F16 (Manual: FastCompilation skips optimizations and compiles much faster) versus B01-F03 (identical code on small probes); open for large functions (Conflicts).
- Knowledge target: knowledge/jobs-burst-dots/burst.md (missing; fixes.md: burst.md L— gap item 4 lists `OptimizeFor` as unverified; B01-F03 and B01-F04 now back it); new file knowledge/jobs-burst-dots/burst-build-settings.md.
- Verify: diff a large real job at each level on x64 and Arm; compile time per level (B01-F03's timings had cold-cache noise).

### BURST-15: Never ship `[BurstCompile(Debug = true)]`; a Development Build keeps Burst's optimized code
- Class: hard (shipping: an unoptimized job in every player, with no warning and no trade-off)
- Rule: Remove `Debug = true` from `[BurstCompile]` before shipping: it compiles that job unoptimized in every build, players included, with no warning. Unticking Enable Optimizations in the AOT settings leaves every method that carries an explicit `OptimizeFor` optimized, so it is not a way to debug those. A Development Build or Force Debug Information adds debug info and a one-call stub per entry point but keeps the optimized instructions, so a Development player measures shipping Burst codegen (managed code differs, MEAS-01). For native debugging use Native Debug Mode Compilation in the Editor or a temporary `Debug = true`.
- Do not apply when: during a native debugging session (remove it afterwards); tiny function pointers called in tight loops do pay the Development stub's extra call.
- Backends: Burst AOT players and Editor, all targets; x64 observed.
- Mechanism: `Debug = true` forces level 0 and debug mode for that compilation group; an explicit `OptimizeFor` overrides a global level 0 after the global options are copied; `debug=Full` changes only debug info and turns each exported entry point into a stub that calls the function; frame pointers stay in both modes.
- Evidence: Burst E1, E4 B01-F05 (probe disassembly and AOT manifest with global level 0 and with `Debug = true`); E1, E4 B01-F06 (identical instruction bodies with and without `--debug=Full`; editor IL of the AOT option block).
- Conflicts: none.
- Knowledge target: knowledge/measurement/five-iron-rules.md:5 (agrees for Burst code: a Development Build keeps Burst's optimized instructions); knowledge/jobs-burst-dots/burst.md:10 (missing); new file knowledge/jobs-burst-dots/burst-build-settings.md.
- Verify: whether Native Debug Mode Compilation also overrides methods with an explicit `OptimizeFor` in the Editor JIT (B01-F05, not tested).

### BURST-16: Burst-compile code that does real work per call, not trivial glue, and measure compile time with Show Timings
- Class: default (iteration and build time)
- Rule: Put `[BurstCompile]` on jobs and functions that do substantial work, not on trivial glue: front-end and optimizer time grow with the operations compiled and with generic instantiations, back-end time with the number of entry points (each becomes its own native object file), and every entry point adds player build time. Read Jobs > Burst > Show Timings before and after a change; for an entry point whose optimizer time dominates, try `OptimizeFor.FastCompilation` and check both its compile time and its code (BURST-14 found no code change on small probes). Every extra option combination and every extra CPU target is another compilation (BURST-14, BURST-27).
- Do not apply when: the function is hot enough that Burst's speed matters more than iteration time.
- Backends: Burst Editor JIT and AOT builds; compiler host is a .NET 8 `bcl.exe` in 6.6.
- Mechanism: per the 6.6 Manual, compile phases scale with operations, instantiations and entry points.
- Evidence: Burst E0, E1, E4 B13-F16 (article and a Burst engineer's forum post, no figures; 6.6 Manual on compile phases and Show Timings; E4 for the .NET 8 host via A10-F02 (homed in unity-compat, COMPAT-17)).
- Conflicts: B13-F16 versus B01-F03 on what FastCompilation changes (Conflicts).
- Knowledge target: knowledge/jobs-burst-dots/burst.md (missing: compile cost).
- Verify: Show Timings per `OptimizeFor` level for a large job.

### BURST-17: Judge Burst codegen and time Burst jobs with Burst safety checks off; with checks on, NativeArray loops do not vectorize
- Class: backend-specific (Burst); measurement
- Rule: Read the Burst Inspector and time Burst jobs with Burst safety checks off (Jobs > Burst > Enable Safety Checks: Off, the Inspector's safety toggle, or a player): with checks On, the Editor default, loops over `NativeArray` and `NativeList.AsArray()` lose vectorization and keep per-element range and version compares, a `NativeList` indexer loop splits into a checked fast path and a slow path, while `UnsafeList` and `FixedList` loops compile to the same code as with checks off. Editor timings with checks on therefore misstate players by an amount that depends on container type and target. Players compile with checks off, Development builds included, unless built with the environment variable `UNITY_BURST_ENABLE_SAFETY_CHECKS_IN_PLAYER_BUILD` set (Force On). Off resets to On after an Editor restart; Force On ignores `DisableSafetyChecks = true`. Turn checks back on for correctness work: without them an out-of-range index is undefined behaviour.
- Do not apply when: hunting bugs (keep On or Force On); judging managed (Mono, IL2CPP) container code, which follows the C# defines instead (BURST-18).
- Backends: Burst 2.0.0, per-target table below.
- Mechanism: Burst drops calls to methods marked `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]` (or `NOT_BURST_COMPILED`) when its checks are off, even though the Editor IL contains them. The Native indexers read per-copy safety state and the job's index range from the job struct, which the compiler cannot prove loop-invariant, so the check stays inside the loop and blocks vectorization; the Unsafe and Fixed checks compare the index with the loop's own bound and are deleted.
- Evidence: Burst E1, E4 B01-F07 (menu, player environment variable, conditional-call removal; probe under Off, On and Force On: the `DisableSafetyChecks` job stayed a 35-instruction vector loop under On); E4 B08-F18 (NativeArray copy and wrapped-field jobs lost vectorization and the memcpy idiom with `--safety-checks`; raw-pointer jobs unchanged; AVX2, qualitative); container sum loops per target:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | x64 AVX2 | E4 | B14-F22 | checks off: all five variants give four 256-bit adds per iteration with the list header load hoisted; checks on: `NativeArray` and `AsArray()` scalar with a job-range compare and a version compare per element; `NativeList` fast path a 128-bit loop; `UnsafeList` and `FixedList64Bytes` unchanged |
  | x64 SSE4 | E4 | as above | same, but the `NativeList` fast path is scalar |
  | ARMv8-A | E4 | as above | same as SSE4 |

- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md:33 and knowledge/jobs-burst-dots/burst.md:10 (the Inspector check misses this condition; not in fixes.md, see New errors); knowledge/jobs-burst-dots/burst.md (fixes.md: burst.md L— gap item 4 lists `DisableSafetyChecks` as unverified; B01-F07 now backs it); new file knowledge/jobs-burst-dots/burst-build-settings.md.
- Verify: the checked-loop shape in a real Editor (B01-F07 read it offline only); loops with stores or calls (B14-F22 compiled reductions only); a timing of checks On against Off for `NativeArray` and `UnsafeList` loops on the i7-5930K; ARMv8-A stays E4 (no hardware).

### BURST-18: Treat Collections and NativeContainer checks as Editor-only: test container code in the Editor, time it in a player
- Class: default (correctness testing; measurement)
- Rule: Assume container checks exist only in the Editor: safety handles, dispose and leak tracking, job-conflict errors, and the bounds and capacity checks of `Native*` and `Unsafe*` containers (including parallel-writer and `FixedList` overflow) hang on `ENABLE_UNITY_COLLECTIONS_CHECKS` and `UNITY_DOTS_DEBUG`, which no 6.6 player build defines (Development, Checked and Debug variants included), and the player engine's `NativeArray<T>` indexer is a raw read. Test container code in the Editor with checks on; in players an out-of-range index, a disposed container, a stale view or an overflowed writer corrupts memory silently. `Unsafe*` containers have no safety handle but keep the bounds and capacity checks wherever either symbol is defined. To reproduce a build-only bug with checks, add `ENABLE_UNITY_COLLECTIONS_CHECKS` (and `UNITY_DOTS_DEBUG`) to the player's scripting define symbols; the precompiled engine `NativeArray` stays unchecked regardless. Editor profiles overstate NativeArray access cost from managed code, so time containers in a player. Gate your own debug-only pointer checks on the same symbol.
- Do not apply when: Burst code compiled from Editor assemblies, which also follows Burst's own safety switch (BURST-17).
- Backends: Mono and IL2CPP players and the Editor, all architectures; Collections 6.6.0, Unity 6000.6.11f1 (the player define set was probed for four targets and two API levels).
- Mechanism: every check is a C# method marked `[Conditional]` on one of the two symbols, removed at the call site where the symbol is undefined; the 6.6 code variants add `UNITY_ENABLE_CHECKS`, which Collections and the engine's container code ignore. libil2cpp maps the NativeArray indexer and `Length` to plain pointer arithmetic. With checks compiled out, the Collections indexers pass the index through a Burst range hint (0 to `int.MaxValue`).
- Evidence: E1, E4 A01-F34 (safety-handle mechanism from the Manual; Editor define list from a 6000.6.11f1 Bee response file); E4 A09-F16 (Editor versus player CoreModule IL; libil2cpp intrinsic headers); E4 B14-F02 (Collections 6.6.0 source: two symbols gate every check, Unsafe types keep the range checks); E4 B14-F21 (release and Development player response files, Windows Mono); E4 Z001-F03 (every flag combination, Checked, Debug and IL2CPP included; no check calls in either player CoreModule); Z118-F11 (homed in interop-unsafe) for gating debug-only pointer checks on the symbol.
- Conflicts: A01-F34 left open whether players define the symbol and B13-F20 says builds whose code variant includes checks keep them; B14-F21 and Z001-F03 settle both: no player does (Conflicts).
- Knowledge target: knowledge/jobs-burst-dots/job-rules-and-scaling.md:12 (wrong; fixes.md: job-rules-and-scaling.md L12); knowledge/jobs-burst-dots/job-system.md:32 and :37 (fixes.md: job-system.md L32, L37); knowledge/measurement/capture-procedure.md:3 (fixes.md: capture-procedure.md L3 already uses Z001-F03).
- Verify: a Development player that leaks and double-schedules a NativeArray, checking for any report (fixes.md settled list); whether `UNITY_DOTS_DEBUG` alone keeps the cheap checks in a player (B14-F21, not tested).

### BURST-19: Re-take `NativeList.AsArray()` views after every structural change; use `AsDeferredJobArray()` for a list an earlier job fills
- Class: hard (correctness: in players a stale view is a dangling pointer)
- Rule: Re-take `NativeList.AsArray()` (and enumerators or `foreach` over the list, which go through it) after every structural change of the list, and never keep one across frames: in players the view is only a pointer and a length, so after a reallocation it reads freed memory and after a shrink it reads past `Length`, without any error. For a job that consumes a list filled by an earlier job, pass `AsDeferredJobArray()` (resolved when the job starts; used by `IJobParallelForDefer`). In the Editor a structural change of one `Allocator.Temp` container can invalidate views and enumerators of other Temp containers on the same thread: re-take views after any Temp change, or use another allocator for the container whose view must survive.
- Do not apply when: the list is not changed while the view lives.
- Backends: Mono, IL2CPP and Burst, all architectures; Collections 6.6.0 (the shared Temp handle exists only in checks builds, that is the Editor).
- Mechanism: the deferred array's pointer is the list header address with its lowest bit set and a length of 0; the scheduler recognizes the tag and substitutes the list's buffer and length when the job starts (allocator blocks are at least 8-byte aligned). Temp containers share the thread's temp safety handle to keep Temp allocation cheap, so one container's secondary-version bump hits the others.
- Evidence: E4 B14-F12 (Collections 6.6.0 `NativeList.cs` `AsArray`, `AsDeferredJobArray`, `GetEnumerator`; `IJobParallelForDefer.cs`); E4, E1 B14-F13 (`CollectionHelper.CreateSafetyHandle` and `DisposeSafetyHandle`; package known issue).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/job-system.md (missing: views and deferred arrays).
- Verify: none (source reading; no player run of a stale view).
- Also relevant: ALGO-34 (list growth reallocates, which is what leaves views dangling).

### BURST-20: Rely on Burst's job aliasing facts only for NativeContainer fields placed directly in the job struct; mark everything else `[NoAlias]` when it never overlaps
- Class: backend-specific (Burst)
- Rule: Count on job aliasing facts only where Burst applies them: NativeContainer fields placed directly in a job struct do not alias each other, the job struct does not alias its own members, and `GetUnsafePtr()` of a job's container counts as that container. Raw pointer fields (`[NativeDisableUnsafePtrRestriction]`) get none: they may alias each other and container data, which costs runtime overlap checks or vectorization (LOOPS-10); mark them `[NoAlias]` when they never overlap. Containers nested in a wrapper struct field also lose the facts; mark the inner fields `[NoAlias]` (with BURST-21) or move them into the job struct. `[NativeDisableContainerSafetyRestriction]` on a field means it may alias any other field. A different element type gives no separation, since C# has no type-based aliasing (an `int*` and a `float*` may alias). `[NoAlias]` fits parameters, struct fields, structs and return values only (not classes, methods, properties or locals), and it is a promise that nothing checks. The experimental `[Alias]` opt-out named in the 6.6 Manual is not shipped; use `[NativeDisableContainerSafetyRestriction]` or restructure so overlapping buffers are not separate container fields.
- Do not apply when: the buffers can overlap (a false `[NoAlias]` gives wrong results; BURST-23, BURST-24); Mono and IL2CPP code (they ignore the attribute).
- Backends: Burst 2.0.0 (6.6 built-in, LLVM 21); probed on AVX2.
- Mechanism: the compiler applies job-producer rules (`IsJobProducerTypeFieldNoAlias`, `IsThisNoAlias`) to NativeContainer fields and the job struct's address only. LLVM treats unrelated pointer arguments as may-alias, so a value read through one pointer is reloaded after a store through another. A `[NoAlias]` parameter becomes an LLVM `noalias` parameter; inlined callees keep the fact as scoped alias metadata.
- Evidence: Burst E4 B08-F01 (the Manual's two listings reproduced on AVX2; `int*`/`float*` reload; `ExpectNotAliased` across types fails with BC1310); E4, E1 B08-F02 (AttributeUsage bytes; `noalias` in optimized IR); E4, E1 B08-F06 (`ExpectNotAliased` probes on container fields, pointer fields and wrapper fields; an `IJobParallelFor` over four direct NativeArray fields vectorized with no checks); E4, E1 B08-F14 (`[Alias]` absent from the module and the 2.0.0 shim; a self-declared `Unity.Burst.AliasAttribute` is honoured by name, unsupported); B08-F03 and B08-F04 (homed in LOOPS-10) for the runtime-check cost.
- Conflicts: none between findings (B08-F06: the implicit job-struct `[NoAlias]` dates from Burst 1.8.21 and the `GetUnsafePtr()` rule from 1.8.22; 6.6 behaves that way).
- Knowledge target: knowledge/jobs-burst-dots/job-rules-and-scaling.md:18 (agrees; extends its one sentence on aliasing knowledge); knowledge/jobs-burst-dots/burst.md (missing; fixes.md: burst.md L— gap item 2); new file knowledge/jobs-burst-dots/burst-aliasing.md.
- Verify: whether the job safety system catches two writable fields that are partially overlapping views of one buffer (B08-F06 shows it catches the same container twice; overlap not tested).

### BURST-21: On non-job structs put `[NoAlias]` on the struct as well as on its fields, or copy fields into locals; never on a struct that can point at itself
- Class: backend-specific (Burst)
- Rule: For pointer- or container-holding structs that are not job structs (passed by `ref` or used inside helpers), field-level `[NoAlias]` alone changes nothing in 6.6: add `[NoAlias]` to the struct (pointers then load once; with both, runtime checks disappear) or copy the fields into locals at the top of the hot function. `[NoAlias]` on a struct-typed parameter covers the struct's own storage, not pointers stored inside it: mark the field (and the struct) or pass the pointer itself as a `[NoAlias]` parameter. Never mark a struct `[NoAlias]` when it can hold a pointer to itself or to its containing memory (intrusive or circular lists, small-buffer designs with a self pointer).
- Do not apply when: job structs (already implicitly `[NoAlias]`, BURST-20); locals whose address is never taken.
- Backends: Burst 2.0.0; probed on AVX2.
- Mechanism: field `[NoAlias]` speaks only about the fields relative to each other; a store through a field's pointer may still overwrite the struct that holds the fields, so every later access reloads the field, and a reloaded pointer no longer carries the fact. Struct-level `[NoAlias]` states that the struct's address is not reachable through its members.
- Evidence: Burst E4 B08-F07 (the Manual's field example reloads in 6000.6.11f1; struct-level, combined and locals variants); E4, E1 B08-F08 (`[NoAlias] ref B1` next to a `float*` kept the copy loop's runtime check; BC1310); E4, E1 B08-F09 (the Manual's `Bar` example reproduced with and without struct-level `[NoAlias]`).
- Conflicts: none between findings; B08-F07 contradicts the Manual's listing (42 only with struct-level `[NoAlias]` or locals) and B08-F08 the Burst 1.3 blog's transitive meaning.
- Knowledge target: knowledge/jobs-burst-dots/burst.md (missing); new file knowledge/jobs-burst-dots/burst-aliasing.md.
- Verify: ARM64 codegen (probed on AVX2 only).

### BURST-22: Keep hot loops in `Execute` or in helpers Burst inlines; a non-inlined helper loses the job's aliasing facts
- Class: backend-specific (Burst)
- Rule: Keep hot loops in the job's `Execute` or in helpers that Burst inlines: a job's no-alias facts do not reach a non-inlined helper that takes its containers or pointers, so the helper gets runtime overlap checks. When the loop must live in a non-inlined helper, give that helper `[NoAlias]` parameters (only when true) and guard them with `Aliasing.ExpectNotAliased` (BURST-25); `[NoAlias]` on the parameters of an `AggressiveInlining` helper survives inlining into code with plain pointers.
- Do not apply when: the helper inlines anyway; simple call sites with distinct locals, which Burst covers by cloning the callee.
- Backends: Burst 2.0.0.
- Mechanism: Burst clones a callee when it can prove at a call site that the arguments do not alias, and LLVM turns inlined `noalias` parameters into scoped metadata; neither works across a real call whose arguments have unknown provenance.
- Evidence: Burst E4 B08-F10 (the Manual's cloning example reproduced; a job with two NativeArray fields calling a no-inline `Scale` helper got runtime checks; an inlined `[NoAlias]` helper lost them); Z069-F04 and H03-F02 (homed in compiler, COMP-31) for what stops Burst from inlining.
- Conflicts: none.
- Knowledge target: new file knowledge/jobs-burst-dots/burst-aliasing.md.
- Verify: the cost of the runtime checks for a short, often-called helper (also open in LOOPS-10).

### BURST-23: Never pass a by-value container or pointer-holding struct plus a raw pointer into the same memory to one non-inlined Burst helper
- Class: hard (correctness: Burst 2.0.0 assumes no overlap and the vectorized result is wrong)
- Rule: Never call a non-inlined Burst helper with one by-value struct that holds a pointer (a NativeArray or your own struct) and one raw pointer when the two can point into overlapping memory: Burst 2.0.0 marks the raw pointer `noalias` without any attribute, and the loop vectorizes without overlap checks. Pass both as pointers or both as containers, or guard such helpers with `Aliasing.ExpectAliased` so a later change that adds the assumption is caught.
- Do not apply when: the helper is inlined; the memory can never overlap.
- Backends: Burst 2.0.0 (LLVM 21); executed on x64 AVX2; ARM64, the Editor JIT path and safety checks on not tested.
- Mechanism: the frontend appears to give a pointer parameter `noalias` when the only other parameter is a by-value struct, ignoring the pointers inside that struct; no Burst document describes the rule, and LLVM's `noalias` then licenses vectorizing without overlap checks.
- Evidence: Burst E4 B08-F11 (IR `ptr noalias %src`; native DLL executed: a shift loop with `b.p = buf + 1`, `src = buf` returned `0,0,1,2,3,...` instead of `0,0,0,0,...`; the same loop with two plain pointers or two NativeArrays was correct).
- Conflicts: none.
- Knowledge target: new file knowledge/jobs-burst-dots/burst-aliasing.md; HANDOFF Open decisions already lists it (report to Unity is Mark's decision; the rule warns either way).
- Verify: ARM64 run (no hardware), the Editor JIT path, safety checks on, and other shapes (two structs plus a pointer).

### BURST-24: Use `[return: NoAlias]` only for functions that return fresh memory reached through nothing else
- Class: hard (correctness: the optimizer deletes stores and serves stale reads)
- Rule: Put `[return: NoAlias]` only on a function whose returned block is reached solely through the returned pointer (and pointers derived from it) for as long as it is used, as with an allocator that hands out fresh blocks; never when the caller also reads or writes those bytes through an arena base pointer, a header or a free list.
- Do not apply when: the function is inlined anyway (the attribute is then moot, per the Manual).
- Backends: Burst 2.0.0; executed on x64.
- Mechanism: Burst emits LLVM's malloc-like `noalias` return attribute, which says no other pointer visible to the caller reaches the memory; this is stronger than the Manual's "does not alias other pointers returned by that function", so accesses through the arena base are treated as unrelated.
- Evidence: Burst E4, E1 B08-F12 (the Manual's bump-allocator listing reproduced and both stores deleted; executed: reading the slot back through the arena base gave 0 with the attribute and 42 without).
- Conflicts: none between findings; contradicts the Manual's wording.
- Knowledge target: new file knowledge/jobs-burst-dots/burst-aliasing.md.
- Verify: none.

### BURST-25: Guard aliasing assumptions in hot loops with `Aliasing.ExpectNotAliased`, checked in an optimized compile
- Class: default (backend-specific: Burst)
- Rule: Put `Aliasing.ExpectNotAliased(a, b)` next to hot loops whose speed depends on an aliasing fact (and `ExpectAliased` where a helper must stay conservative, BURST-23): the calls emit no instructions and fail the build with BC1310 when a refactor loses the fact. Read them as the optimizer's knowledge: `ExpectAliased` means may-alias and fails only when the compiler proves two pointers distinct; pointers carry no access size, so `ExpectNotAliased(p, p + 1)` fails; arguments must have no side effects. They are silent no-ops where optimizations are off (`Debug = true` or a global disable, BURST-15), so check them in an optimized compile.
- Do not apply when: managed code (the bodies are empty).
- Backends: Burst 2.0.0; managed no-op on Mono and IL2CPP.
- Mechanism: the intrinsics query LLVM alias analysis after inlining and optimization; pointers from `GetUnsafePtr()` count as the container's pointer.
- Evidence: Burst E4, E1 B08-F13 (module IL with four overloads each; probe matrix; empty compiled bodies; a failing expectation compiled under `--disable-opt`).
- Conflicts: none.
- Knowledge target: new file knowledge/jobs-burst-dots/burst-aliasing.md; knowledge/span-simd-concurrency/simd.md:33 (only an Inspector check; extends with compile-time guards beside LOOPS-26's `Loop.ExpectVectorized`).
- Verify: none.

### BURST-26: Choose each platform's Burst AOT CPU targets knowingly: the target changes the instructions, not only the vector width
- Class: architecture-specific; backend-specific (Burst AOT)
- Rule: Pick the per-platform CPU targets in Project Settings > Burst AOT Settings on purpose and check the list saved in `ProjectSettings/BurstAotSettings_<platform>.json`. On X64_SSE2, `math.floor` and `Mathf.FloorToInt` call the C runtime, `countbits` is a 15 to 19-instruction sequence, `select` is and/andnot/or and `hash(float4)` emulates lane multiplies; X64_SSE4 has single instructions for these but no FMA and no 256-bit registers; AVX2 adds 8-wide loops (unrolled to 32 floats per iteration), FMA, F16C and BMI. Arm64's default ARMV8A already has rounding, popcount and FMA; dot product, crypto, CRC32, RDM, FP16 and LSE atomics need ARMV8A_AARCH64_HALFFP (Armv8.2), and ARMV9A (SVE2) is experimental. A Burst intrinsics path (for example an `IsAvx2Supported` branch) exists in a player only if its target is in the AOT list, even when it ran in the Editor. When profiling a player, the code that ran is the best compiled target the CPU supports, not necessarily what the Editor's Inspector shows. Under `FloatMode.Fast`, FMA makes AVX2 and SSE4 machines give different results (NUMERICS-11).
- Do not apply when: the Web (WASM32 emits no SIMD at all, LOOPS-26); the default x64 target set itself is disputed (Conflicts), so read it rather than assume it.
- Backends: Burst 2.0.0, per-target table below.
- Mechanism: each target is a separate LLVM compilation with that target's feature set; an operation without a native instruction becomes a library call or an expanded sequence. Targets are gated on feature sets: SSE4 needs SSE4.2 and POPCNT; AVX2 needs AVX2, FMA, F16C, BMI1 and BMI2; HALFFP needs fullfp16, dotprod, crypto, crc, rdm and lse.
- Evidence: per target (generated code, no timing):

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | X64_SSE2 | E1, E4 | B01-F11, B15-F05 | `floor` as calls to `floorf`; `countbits` 19 (B01) or 15 (B15) instructions; `select` as and/andnot/or; `hash(float4)` emulated lane multiplies |
  | X64_SSE4 | E1, E4 | as above | `roundps`/`roundss`, `popcnt`, `blendvps`, `pmulld`; no FMA and no 8-wide registers, even under `FloatMode.Fast` |
  | AVX2 | E4, E1 | Z059-F06 | 4x8-lane ymm loops and FMA (as above); the 6000.6.11f1 Editor's code initializes new x64 platform settings to SSE2 + AVX2, while the Manual says SSE2 + SSE4 |
  | ARMV8A_AARCH64 | E1, E4 | as above | `frintm`, `cnt` + `addv`; FMA in the baseline |
  | ARMV8A_AARCH64_HALFFP, ARMV9A | E4, E1 | B06-F15 | target names in the 6000.6.11f1 compiler enum; ARMV9A flagged experimental; bcl refuses `--target=auto` |

- Conflicts: default x64 targets: B01-F11 and B15-F05 (Manual: SSE2 + SSE4) versus Z059-F06 (Editor IL: SSE2 + AVX2); unresolved (Conflicts).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:3 ("targeting the CPU ... ARM NEON"; fixes.md: burst.md L3 fourth entry is unverified; B01-F11, B15-F05 and B06-F15 now back it); knowledge/span-simd-concurrency/simd.md:10 (fixes.md: simd.md L10); fixes.md: Gaps "Burst float mode and default targets" (also lists the default-target conflict); new file knowledge/jobs-burst-dots/burst-build-settings.md.
- Verify: the target list in a player built from a fresh 6000.6.11f1 project with default settings (`lib_burst_generated.txt`); a timing of rounding-heavy code on the SSE2 against the SSE4 and AVX2 paths on the i7-5930K (Haswell-E supports all three); Arm targets stay E4 (no hardware).
- Build pass (2026-12-12, Z793-F05, E4; folded 2026-12-17): Conflicts settled and the Verify's target list read: a Windows x64 player built by 6000.6.11f1 from a fresh project with default Burst AOT settings (no saved `BurstAotSettings_*.json`) ships X64_SSE2 and AVX2 code and no X64_SSE4 (`lib_burst_generated.txt`: two bcl runs; one `lib_burst_generated.dll` that picks a variant at load time). Z059-F06 holds; the Manual's SSE2 plus SSE4 is wrong for 6.6. With defaults, CPUs that pass the AVX2 check (AVX2, FMA, F16C, BMI1/2) run the AVX2 variant and every other x64 CPU, SSE4.2-only ones included, runs X64_SSE2 (no `roundps`, `popcnt`, `pshufb`, `pminud`); a saved settings file keeps its selection, so a project saved by an older editor can still carry SSE2 plus SSE4 (which version changed the default was not checked); macOS and Linux x64 share the settings code but were not built. The Do-not-apply clause on a disputed default no longer holds. Finding-level, default-target statements now wrong: B15-F05 (title and claim), B01-F11, B06-F03, C07-F02, C07-F03, C11-F13, D06-F06, G02-F04, I01-F25, I08-F08, I11-F02, I11-F06, Z326-F08 (title). The SSE2 against SSE4 and AVX2 timing stays open (fixes.md: jobs-burst-dots/burst.md L3 fourth entry, Gaps "Burst float mode and default targets", Conflicts "Default x64 Burst targets").
- Timing pass T4 (2026-12-17, Z793-F10, E5, i7-5930K): the SSE2 against AVX2 timing is done for layout loops, not for rounding-heavy code. A Mono player with `CpuTargetsX64` set to SSE2 alone (saved `BurstAotSettings_StandaloneWindows.json`; `lib_burst_generated.txt` records one `--target=X64_SSE2` run) ran Burst SoA loops 1.6-2.0x slower than the default player's AVX2 variant in L2, 1.1-1.4x in L3 and 1.0-1.2x in DRAM; records, a 24-byte struct and `float4` blocks 0.89-1.06x, `fixed float[8]` blocks 1.7x in the one L1-sized case. SSE2 code ran on the AVX2 CPU, so this is not a CPU without AVX2. Rounding-heavy code (`math.floor`, `countbits`) on SSE2 against SSE4 and AVX2 is still untimed; X64_SSE4 and AVX targets not timed.
- Also relevant: G14-F02 and G14-F09 (homed in simd) for Neon extension intrinsics failing on ARMV8A and the macOS Apple-silicon slice being fixed to HALFFP; I11-F06 (homed in simd) for operations that are single instructions on ARM64 but emulated on SSE2 and SSE4; B06-F16 (homed in LOOPS-26) for the Web.

### BURST-27: Keep the platform baseline target in a multi-target Burst AOT set unless the minimum spec guarantees the lowest selected target
- Class: hard (correctness: the lowest compiled target runs on any CPU without a check)
- Rule: Keep the platform baseline (X64_SSE2 on x64) in a Burst AOT target set unless the product's minimum hardware guarantees every feature of the lowest selected target: the run-time dispatcher picks the best compiled target the CPU matches and otherwise falls back to the lowest one without checking it, and a single-target library has no CPU check at all, so a CPU below that target executes unsupported instructions. Weigh each extra target: it is a full extra compilation (build time) and another code copy (library size). Dispatch happens once at load, so the per-call cost is one indirect call through the entry-point stub.
- Do not apply when: platforms without dynamic dispatch (it exists on desktop x86/x64 and 64-bit Arm Android; elsewhere one target ships).
- Backends: Burst AOT players; x64 Windows DLL observed; Arm64 Android dispatch not disassembled.
- Mechanism: with several targets, `burst.initialize` runs a CPUID/XGETBV routine (AVX2-related bits and the AVX-512 bits of leaf 7) and fills per-target pointer slots; each exported entry point is a stub that calls through its slot. With one target the initializer contains no `cpuid`.
- Evidence: Burst E1, E4 B01-F12 (two-target library: manifest, PE export table, stub and initializer bytes); E4 Z059-F07 (`burst.initialize` disassembled for SSE4 + AVX2 and for AVX2 alone).
- Conflicts: B01-F12 left the Manual's "SSE2 and SSE4 at runtime only" open; Z059-F07 settles it (Conflicts).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:3 (missing); new file knowledge/jobs-burst-dots/burst-build-settings.md.
- Verify: what the engine does on a CPU below the lowest target (expected an illegal-instruction crash; not read); the Arm64 Android dispatcher.

### BURST-28: Use Burst's `Common` intrinsics for spin waits, prefetch, 128-bit multiplies and fetch-and-or, knowing their per-target lowering
- Class: architecture-specific (Burst)
- Rule: In Burst code use `Common.Pause()` inside spin-wait loops (less contention and power); `Common.Prefetch` only for access patterns the hardware prefetcher cannot predict and issued far enough ahead (measure; it is a no-op outside Burst); `Common.umul128` for a full 64 x 64-bit product; and `InterlockedAnd`/`InterlockedOr` with the result unused when the old value is not needed, which is one locked instruction on x64 instead of a compare-exchange loop. On Arm64's default ARMV8A target every read-modify-write atomic is an exclusive load/store retry loop; ARMV8A_AARCH64_HALFFP gives single LSE instructions.
- Do not apply when: the code also runs managed (the fallbacks: Pause and Prefetch empty, `umul128` a 32-bit split multiply, InterlockedAnd/Or a CAS loop); memory-ordering questions (CONC-03, CONC-04).
- Backends: Burst 2.0.0, per-target table below.
- Mechanism: the Armv8.0 baseline has no LSE atomics, so read-modify-write needs exclusive pairs, while v8.2 enables single-instruction atomics; x86 has `lock and`/`lock or` only when the old value is discarded.
- Evidence: Burst, asm per target, IL of the `Common` methods, Manual and ScriptReference:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | X64_SSE4 | E4, E1 | B06-F09 | `pause`; `prefetcht0`, `prefetcht2`, `prefetchnta`; one `mul`; `lock and` with the result unused, a `lock cmpxchg` loop with it used |
  | ARMV8A_AARCH64 | E4 | as above | `yield`; `prfm pldl1keep`, `pldl3keep`, `pstl1strm`; `mul` + `umulh`; `ldaxr`/`stlxr` retry loops |
  | ARMV8A_AARCH64_HALFFP | E4 | as above | `ldclral` / `ldsetal` single instructions |

- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:5 (Interlocked; missing Burst's `Common` intrinsics).
- Verify: Pause and Prefetch timings (none in the findings); Arm targets stay E4 (no hardware).
- Also relevant: B03-F23 (homed in concurrency, CONC-04) and Z163-F07 (homed in concurrency, CONC-03) for atomics and fences on Arm; G07-F12 (homed in cpu-architecture, CPU-13) for prefetch levels per microarchitecture.

### BURST-29: In Burst hot loops pre-size lists and write by index; put small bounded scratch on the stack and larger scratch in one Temp buffer per job
- Class: default (backend-specific: Burst)
- Rule: When a Burst loop fills a list whose final count is known, set the capacity first (`SetCapacity` or `ResizeUninitialized`) and write through the indexer (or `AddNoResize`) instead of calling `NativeList.Add` per element: `Add` is never inlined, so each element pays a call whose prologue saves eight registers on x64, and the loop counter stays in memory. For scratch buffers inside a job, put small sizes that are bounded well below the worker stack on the stack (`stackalloc` or a FixedList: a stack bump, a page probe on Windows, and zeroing; no engine call); use `Allocator.Temp` (an engine allocate call and a free call per buffer) or one buffer allocated per job and reused across `Execute` calls for larger or unbounded sizes. Skip the zeroing when the buffer is fully written before it is read: `NativeArrayOptions.UninitializedMemory`, or `[SkipLocalsInit]` for stack buffers. Allocating per chunk or per element costs more than the choice between the two.
- Do not apply when: the count is unknown and growth is rare; stack buffers beyond a few KB (worker stack sizes are not documented).
- Backends: Burst 2.0.0; `Add` on x64 (SSE4, AVX2) and Armv8-A with safety on and off; scratch probes on X64_SSE4 Windows (`__chkstk` is the Windows stack probe).
- Mechanism: LLVM's inliner rejects `Add` because its growth path (allocator calls, copy) makes it large, and `Add` takes its argument by `in`, which spills the counter. Temp is the per-thread stack allocator reached by a call through `UnsafeUtility.MallocTracked`; a run-time-sized `stackalloc` is a stack-pointer adjustment behind a page probe.
- Evidence: Burst E4 B14-F23 (disassembly: `Add` stays a call on every target; a Temp `NativeArray` is a direct `MallocTracked` call beside a vectorized fill loop); E4, E0 Z059-F11 (`stackalloc` against Temp against `UninitializedMemory` probe; forum thread without numbers); B14-F06 (homed in algorithms-collections, ALGO-34) for list growth; H03-F13 (homed in compiler) for stack zeroing in Burst; A01-F35 (homed in allocation-gc) for the Temp allocator.
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/job-system.md:37 ("`Allocator.Temp` (very cheap ...)": missing condition, see New errors); ALGO-34 (pre-size lists) agrees.
- Verify: whether `AddNoResize` inlines (not compiled); a timing of per-element `Add` against indexer writes on the i7-5930K; the worker thread stack size.

### BURST-30: Write a comparison mask as `cond ? -1 : 0` in Burst; `-(cond ? 1 : 0)` inside a larger expression crashes Burst 2.0.0
- Class: backend-specific (Burst 2.0.0 compiler bug)
- Rule: In Burst code write a 0-or-minus-one mask from a comparison as `cond ? -1 : 0`, or store the 0-or-1 value in a local before negating it: the direct form `-(cond ? 1 : 0)` used inside a larger expression (with `&`, `+` or `^`) stops Burst 2.0.0 with an internal compiler error. Better still, write the plain ternary or `math.select`; hand-made masks rarely pay (LOOPS-20).
- Do not apply when: managed-only code.
- Backends: Burst 2.0.0, compiled with bcl outside the Editor; the Editor's and player build's reaction is untested.
- Mechanism: Roslyn compiles `cond ? 1 : 0` to a bare compare; Burst appears to keep the compare's boolean type through the negation, so LLVM's module verifier sees an `and` between an `i32` and an `i1` (inferred from the error text, not from Burst's source).
- Evidence: Burst E4, E0 I15-F08 (bcl 2.0.0 error output for less-than, greater-than, equality and unsigned compares consumed by `and`, `add` and `xor`; the working shapes listed; Editor and player behaviour E0).
- Conflicts: none.
- Knowledge target: knowledge/compiler-runtime/branch-optimization.md:6 (manual bit-trick masks; missing: this form fails to compile in Burst 2.0.0); HANDOFF Open decisions already lists it (report to Unity is Mark's decision).
- Verify: whether the Editor reports the error, falls back to managed code or fails the player build.

### BURST-31: Treat every `TransformAccess` and `TransformHandle` property as a native call; use the combined calls and build transform arrays once
- Class: default
- Rule: In `IJobParallelForTransform`, every `TransformAccess` property get or set is a native call: use the combined `GetPositionAndRotation`/`SetPositionAndRotation` (and the local-space pair) when both are needed. `Schedule` sorts by hierarchy and runs transforms that share a root on one thread, so parallelism needs separate root hierarchies; `ScheduleReadOnly` skips sorting and filtering, so a read-only job must check `TransformAccess.isValid`. Build the `TransformAccessArray` once and update it incrementally (in bulk with `SetTransforms` or the `NativeArray<TransformHandle>` constructor), not per frame. On the main thread, `TransformHandle` (Unity 6.3+) lets `[BurstCompile]` static methods read and write transforms directly from a `NativeArray<TransformHandle>` without copy-in and copy-out buffers; it throws inside jobs, and each of its properties is still two native calls (a validity check, then the get or set).
- Do not apply when: a handful of transforms, where the setup is not worth it.
- Backends: Burst and managed jobs; Mono and IL2CPP callers; all architectures.
- Mechanism: `TransformAccess` properties are thread-safe internal calls whose validity and write-access checks are `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]` and vanish in players while the native calls remain. `TransformHandle` holds a native pointer and an `EntityId` (16 bytes on 64-bit targets) and calls the native `EntityIdIsValid` before each access.
- Evidence: E4, E1 B19-F14 (6.6 `TransformAccessArray.bindings.cs`; ScriptReference for `Schedule` and `ScheduleReadOnly`); E1, E4 A09-F15 (Manual; 6.6 player CoreModule IL).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/job-system.md:35 (missing condition; fixes.md: job-system.md L35); knowledge/jobs-burst-dots/batch-job-apis.md (missing: `TransformHandle`).
- Verify: the cost of `TransformHandle` access from a Burst main-thread method against the copy approach (A09-F15, not measured); whether Burst inlines anything across `TransformAccess` calls (B19-F14, E0).

### BURST-32: Expect at most one worker per matching chunk from IJobChunk and IJobEntity, and request `[EntityIndexInQuery]` only for dense per-entity output
- Class: default (Entities)
- Rule: `IJobChunk.ScheduleParallel` (and the IJobEntity code generated on top of it) hands out one chunk per work item, so a query that matches three full chunks runs on at most three workers however heavy each entity is; for heavy work on few entities a separate `IJobParallelFor` over a gathered array can spread better, at the cost of the gather. When no enabled mask is needed, iterate a chunk with a plain counted loop instead of `ChunkEntityEnumerator` (on Mono with `useEnabledMask = false` it is about twice as slow, per the 6.6 docs). Ask IJobEntity for `[EntityIndexInQuery]` only when the job writes a dense per-entity array: it adds a prefix job that waits for writers of the query's enableable and change-filtered types and can serialize the schedule; `[ChunkIndexInQuery]` and `[EntityIndexInChunk]` cost nothing (and the chunk index is the ECB sort key, BURST-33).
- Do not apply when: queries with many chunks per worker (batches already spread); the enumerator note for Burst code (the docs state Mono only).
- Backends: Entities 6.6.0; Burst and Mono.
- Mechanism: the scheduler calls `ScheduleParallelFor(..., totalChunkCount, 1)` (the source carries a TODO about the batch count) and filters per chunk inside the job; the enumerator walks set bits with `tzcnt`; a dense query-wide index needs a prefix sum over filtered chunk counts.
- Evidence: Entities E4, E1 B16-F10 (`IJobChunk.cs`, `ChunkEntityEnumerator.cs`; whats-new page); E4, E1 B16-F11 (generator code, `EntityQuery.cs` lines 772-802; IJobEntity docs); A01-F32 (homed in concurrency, CONC-22) for batch sizing.
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:15 (agrees on IJobEntity and IJobChunk with `ScheduleParallel`; extends: parallelism capped by chunk count, `[EntityIndexInQuery]` cost).
- Verify: a timing of a few-chunk heavy query against a gathered `IJobParallelFor` on the i7-5930K.

### BURST-33: Record EntityCommandBuffers with batch overloads, chunk-index sort keys and one buffer per job; playback is single-threaded on the main thread
- Class: default (Entities)
- Rule: Record EntityCommandBuffer commands with the batch overloads (`CreateEntity(archetype, NativeArray<Entity>)`, `Instantiate(Entity, NativeArray<Entity>)`, and the `EntityQuery` overloads with `EntityQueryCaptureMode.AtPlayback`), because the buffer does not merge identical single commands. In parallel jobs use the chunk index in the query as the sort key (keys that rise per thread avoid extra chains; they only need to be deterministic) and give each job its own buffer. Playback is Burst-compiled but single-threaded on the main thread at the ECB system's point in the frame, so a large buffer moves work rather than removing it. In 6.6, `CreateEntity` and `Instantiate` on a buffer allocate real entities at record time (no placeholders to remap), `PlaybackPolicy` is deprecated and a buffer plays back once.
- Do not apply when: the change covers whole chunks of a query, where the query overloads let playback use the in-place path (DOD-24).
- Backends: all backends; Entities 6.6.0.
- Mechanism: commands go into per-thread chains of blocks of at least 4 KiB; a sort key lower than the thread's last key starts a new sub-chain (another allocation), and playback merges chains with a priority queue on sort keys. ECB systems complete their registered jobs, play back their buffers in creation order and dispose them, from a rewindable allocator that starts at 16 KiB.
- Evidence: Entities E4, E1 B16-F13 (`EntityCommandBuffer.cs` minimum chunk size, `Reserve`, `ProcessChainChunk`, record-time `AllocateEntities`; `EntityCommandBufferSystem.cs:169`; ECB docs and upgrade guide).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:9 (extends; fixes.md: ecs-systems.md L— gap lists ECB playback as unverified, B16-F13 now backs it); knowledge/jobs-burst-dots/ecs-systems.md:29 (fixes.md: ecs-systems.md L29: holds for batched creation and destruction).
- Verify: playback cost per command on the i7-5930K (the docs' figures, cited by B13-F23 (homed in dod), give no hardware).

### BURST-34: Create Entities type handles and lookups once and update them per frame; take blob references once per job or chunk
- Class: default (Entities)
- Rule: In hand-written Entities systems create `ComponentTypeHandle`s and lookups once in `OnCreate` and call `Update(ref state)` each frame. A main-thread `SystemAPI.Query` foreach first completes the jobs that write its components (a sync point inside the system); schedule a job instead when those writers are usually still running. Test optional components once per chunk with `ArchetypeChunk.Has`, not per entity. Take `ref var data = ref blob.Value` once per job or chunk: with checks defined (the Editor) every `BlobAssetReference.Value` access validates the blob header, which also skews Editor comparisons with players.
- Do not apply when: the writers are already complete (the sync then costs nothing); in players the blob access is a plain dereference, so the gain there is only hoisting.
- Backends: all backends and Burst; Entities 6.6.0.
- Mechanism: handle creation registers the type with the system's dependency tracking, while `Update` only refreshes the version and safety handle; `SystemAPI.Query` and `QueryBuilder` are cached by the source generator; blob validation compares a stored validation pointer under `ENABLE_UNITY_COLLECTIONS_CHECKS` or `UNITY_DOTS_DEBUG`.
- Evidence: Entities E1 B16-F17 (IJobChunk implementation, SystemAPI.Query and job scheduling docs); E4, E1 B16-F19 (`Blobs.cs` around line 465; blob asset docs); B13-F17 (homed in concurrency, CONC-23) for system-level dependencies.
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:14 (agrees on `SystemAPI.Query` for simple main-thread loops; missing: it completes writers first); knowledge/jobs-burst-dots/ecs-systems.md:28 (blob assets as a data shape only).
- Verify: none.

### BURST-35: Put only blittable data in job structs, never touch mutable statics from jobs, and pass managed data as indices or handles
- Class: hard (correctness: statics and managed references bypass the safety system); default (data passing)
- Rule: A job struct holds only blittable data: scheduling copies it with `memcpy`, results come back only through native containers, and a job struct with a reference-type field throws `InvalidOperationException` at `Schedule` in the Editor and in release Mono and IL2CPP players. Never read or write mutable static data from a job: nothing protects it, and it can crash the player or Editor (use `SharedStatic` with your own synchronization, BURST-05). Pass managed data as an index or handle into a main-thread table, or, for non-Burst jobs only, as a `GCHandle` freed after `Complete` (a normal handle is enough: Unity's heap does not move objects, and a pinned handle is refused for objects with reference fields); for Burst jobs copy the needed values into native containers. A `NativeArray` indexer returns a copy: `arr[i]++` and `arr[i] += x` do write back, but `arr[i].field = x` is error CS1612 and a mutating method called on the returned copy changes nothing, so copy, modify and store back, or use a span or ref view. `Allocator.Temp` memory cannot go into a container stored in a job field, and `TempJob` must be disposed within four frames.
- Do not apply when: none.
- Backends: job system on Mono, IL2CPP and Burst; Editor and release players; the probe ran on Windows x64 (i7-5930K, Haswell-E, 6 cores, 12 logical processors).
- Mechanism: the blittability check at `Schedule` is not tied to `ENABLE_UNITY_COLLECTIONS_CHECKS`, so it holds in players; job data lives in native memory the GC does not scan, so a `GCHandle` gives both a blittable field and a GC root.
- Evidence: E1 A01-F33 (Manual job pages; the indexer behaviour follows the C# specification for postfix increment and compound assignment); E5, E1, E4 Z094-F08 (probe in the Editor and both release players: exception texts, a `GCHandle` read on a worker; DOTS e-book claims checked; `JobWorkerCount` 11 of 12 logical processors on the i7-5930K, used by CONC-25 and fixes.md: job-rules-and-scaling.md L6); C11-F01 (homed in allocation-gc) for the non-moving heap; A07-F22 (homed in interop-unsafe) for `GCHandle.Target` cost.
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/job-system.md:32 (agrees: data only in Collections containers; extends with the managed-field, static and `GCHandle` rules); knowledge/jobs-burst-dots/job-rules-and-scaling.md:6 (fixes.md: job-rules-and-scaling.md L6 corrects the worker count with Z094-F08); knowledge/memory-layout/advanced-allocation.md (the same CS1612 trap for `List<T>`).
- Verify: the worker count on other platforms and on hybrid CPUs (Windows x64 only; CONC-25 covers Android's run-time adaptation).

### BURST-36: Mark read-only job data `[ReadOnly]`; write any index from a parallel job with `[NativeDisableParallelForRestriction]`, knowing it only switches off Editor checks
- Class: default (performance: fewer conflicts and dependencies); hard (correctness: the escape attributes never make a race safe)
- Rule: Mark every container and component a job only reads as read-only (`[ReadOnly]`; in Entities `in`, `RefRO<T>`, `GetComponentTypeHandle<T>(true)`, `GetComponentLookup<T>(true)`): jobs that only read the same data do not conflict, and in an `IJobParallelFor` read-only is the only way to index outside the current batch without extra attributes (a writable NativeArray may not even be read outside its batch range, and `NativeList` or `NativeBitArray` fields are rejected at `Schedule` unless read-only). In Entities any read-write lookup access stamps the chunk's change version and wakes change filters in other systems. To write arbitrary indices from a parallel job use `[NativeDisableParallelForRestriction]`, not `[NativeDisableContainerSafetyRestriction]` (which drops every check, aliasing included, and is what the Unity 6 e-books wrongly recommend); both only switch off checks that exist in the Editor alone, so the job must still be race-free by construction.
- Do not apply when: the job writes the data.
- Backends: job system, native containers and Entities on Mono, IL2CPP and Burst; the checks exist only in the Editor (BURST-18).
- Mechanism: `NativeArray<T>` carries `[NativeContainerSupportsMinMaxWriteRestriction]`, so its read and write checks throw outside the `[m_MinIndex, m_MaxIndex]` range the job system sets per batch; a `ComponentLookup` write access stores the global system version into the chunk.
- Evidence: E0, E4, E1 B13-F20 (article; UnityCsReference 6000.6 `NativeArray.cs`, Collections 6.6.0 `NativeList.cs`, 6000.6.11f1 `Unity.dll` strings, Entities 6.6.0 `ComponentLookup.cs`); E1, E4 Z094-F12 (Unity 6 optimization e-books checked against 6.6: the parallel-write attribute, Burst needs no package, statics, Web code settings); B13-F17 (homed in concurrency, CONC-23) for read-read access creating no dependency.
- Conflicts: B13-F20's "builds whose code variant includes checks" versus Z001-F03 (no player has them); settled (Conflicts).
- Knowledge target: knowledge/jobs-burst-dots/job-system.md:33 (agrees on `[ReadOnly]`); fixes.md: job-system.md L— gap (names `[NativeDisableParallelForRestriction]` and the e-book's error; Z094-F12 backs it); knowledge/jobs-burst-dots/ecs-systems.md:16 (agrees: declare access precisely).
- Verify: none.

### BURST-37: Do not quote a fixed Burst speed-up; check whether loops vectorize, measure the workload on the shipping backend, and look for a better algorithm first
- Class: benchmark-dependent
- Rule: Treat every Burst speed-up figure (2-5x over IL2CPP, 10-100x over Mono, 245x, 5.8x) as one workload's result: the gain depends on whether the loops vectorize (safety checks, float mode, `OptimizeFor`, aliasing, target ISA), on the IL2CPP baseline's settings (C++ configuration, check stripping) and on where it is measured (the Editor runs Mono, and Burst with safety checks On), and branchy scalar code with random memory access gains far less. Look for a better algorithm before moving code to jobs: in Unity's samples a sort-and-sweep beat the brute-force parallel Burst job by about another order of magnitude, and a k-d tree beat no partitioning by more than 100x. Time the workload in a release player of the shipping backend (MEAS-01).
- Do not apply when: none.
- Backends: Burst against Mono and IL2CPP; historical reports only, no 6.6 timing.
- Mechanism: Burst compiles an unmanaged subset with aliasing knowledge, Mathematics intrinsics and loop vectorization; a parallel-for divides wall time but not CPU time; an algorithm change removes most of the O(n^2) comparisons.
- Evidence: E0, E1 B13-F14 (article assertion without data; E1 for the Editor's safety-check default); E3 B16-F23 (B18 samples: 1,000 seekers and targets about 330 ms as MonoBehaviours, 30 ms as a job without Burst, 1.5 ms with Burst; at 10,000 a 16-core `IJobParallelFor` 260 ms CPU and under 17 ms wall, sort and sweep 7.5 ms CPU and 0.5 ms wall; authors' machines, CPU models not named, single runs); E3 K04-F27 (book: Pixel 4a IL2CPP player, 2^20 floats, 5.73 ms C# against 0.98 ms Burst, 10-run average; Unity version and core not stated).
- Conflicts: none (the figures use different baselines).
- Knowledge target: knowledge/jobs-burst-dots/burst.md:3 (fixes.md: burst.md L3 first and second entries).
- Verify: an E5 timing of one vectorizable and one branchy workload under Burst, IL2CPP and Mono in release players on the i7-5930K; ARM64 timings cannot run here (no hardware).

### BURST-38: Use Rider's Burst inspections as an early signal only; the Unity Console's Burst errors are authoritative
- Class: default (tooling)
- Rule: Treat Rider and ReSharper Burst inspections as an early warning, not a gate: the Console's Burst errors decide, and in the Editor a job that fails to compile runs managed without stopping anything (BURST-13). The IDE marks Burst context from job structs, static `[BurstCompile]` methods in `[BurstCompile]` types and `[BurstCompile]` ISystem callbacks, spreads it to callees, and reports only the first faulty function on each call path, so expect new warnings one call level deeper after each fix. It does not catch `new T[n]`, `catch`, a `static readonly string` read (BURST-04), struct arguments to `Debug.Log` or more than three format arguments with control flow; it implies Burst checking on generic direct-call methods that actually run managed (BURST-10); and its BurstTryNotSupported, BurstForeachNotSupported and BurstBoxingNotSupported pages are inert and wrong for 6.6 (`try`/`finally`, `using` and `foreach` compile; boxing is caught only indirectly). Keep the `SharedStaticUnmanagedType` inspection on: in players nothing else catches a managed `T` (BURST-05).
- Do not apply when: none.
- Backends: Burst; IDE only (Rider, ReSharper, InspectCode); the checks do not run in Unity builds.
- Mechanism: the plugin's mark providers and propagator choose roots and spread the context; its analyzers run per syntax node; `IsBurstPermittedType` allows every value type, `string` and open generic types, which is why array allocation and string fields slip through.
- Evidence: IDE source and gold tests with 6.6 behaviour checked against the B03 findings (E4) N02-F16 (context roots and propagation); IDE source, gold tests, E1 help pages N02-F17 (active checks and their gaps); IDE source and E1 help pages N02-F18 (three inert inspections).
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/burst.md (missing: IDE checks).
- Verify: the plugin bans every `typeof` on the strength of a help page; 6.6 Burst folds generic type tests (BURST-09) and was probed for other `typeof` uses only by B03-F01's error.

## Conflicts

- Default x64 Burst AOT targets (BURST-26): B01-F11 and B15-F05 follow the 6.6 Manual (SSE2 + SSE4); Z059-F06 reads `InitialiseDefaults` in the 6000.6.11f1 Editor IL (SSE2 + AVX2 for new x64 platform settings). Unresolved. It decides whether default players have FMA and 256-bit loops, and whether SSE4.2-only CPUs get `roundps` and `popcnt`. Settle by building a player from a fresh project with default Burst AOT settings and reading the target list in its Burst manifest (`lib_burst_generated.txt`); projects with a saved `BurstAotSettings_<platform>.json` keep their flags either way. Same entry in fixes.md's open conflicts and in numerics.md.
  - Settled (2026-12-17, Z793-F05): a default 6000.6.11f1 Windows x64 player ships X64_SSE2 and AVX2, no X64_SSE4 (E4, `lib_burst_generated.txt`); Z059-F06 holds, B01-F11 and B15-F05 are wrong for 6.6. Default players have FMA and 256-bit loops on AVX2 CPUs, and SSE4.2-only CPUs run the SSE2 variant without `roundps` and `popcnt`; projects with a saved `BurstAotSettings_<platform>.json` keep their flags (BURST-26 Build pass line).
- Run-time dispatch on x64 (BURST-27): B01-F12 left open what the Manual's "supports SSE2 and SSE4 at runtime only" means; Z059-F07 disassembled `burst.initialize` and found AVX2 selected at run time and the lowest target used as an unchecked default. Settled by Z059-F07 (E4).
- `v128` at the external boundary (BURST-11): B03-F15 lists `v64`/`v128`/`v256` among the types allowed at the boundary (from the Manual); G02-F03 got BC1064 for a direct-call method taking or returning `v128` by value on every target. Settled for direct-call methods by G02-F03's probe; unresolved for DllImport and `FunctionPointer<T>` signatures (settle with one probe each).
- Collections checks in players (BURST-18, BURST-36): A01-F34 left open whether 6.6 players define `ENABLE_UNITY_COLLECTIONS_CHECKS`, and B13-F20 says builds whose code variant includes checks keep them; B14-F21 (release and Development Mono response files) and Z001-F03 (every flag combination, Checked, Debug and IL2CPP included) show that no player defines it. Settled by Z001-F03 (E4); fixes.md's settled list holds the same result against the audit.
- What `OptimizeFor.FastCompilation` changes (BURST-14, BURST-16): B13-F16 (6.6 Manual: fewer optimizations, much faster compiles; B01-F03 quotes the Manual: no vectorization, inlining or loop optimizations) versus B01-F03's probes (levels 1 to 3 byte-identical on about 35 small methods, vectorization and inlining intact). Unresolved for large functions; settle by compiling a large real job at each level with Show Timings on and diffing its Inspector output.

## Dropped

None.

## Re-home

None.

## New errors

- knowledge/span-simd-concurrency/simd.md:33 ("then check the Burst Inspector to confirm vector instructions were emitted") and knowledge/jobs-burst-dots/burst.md:10 ("Jobs > Burst > Inspector shows the generated assembly"): missing condition. With Burst safety checks On, the Editor default, `NativeArray` loops show scalar code with per-element checks, so the Inspector understates what players get; read it with safety checks off. Findings B08-F18 (E4), B14-F22 (E4). fixes.md's entries for these lines do not mention safety checks.
- knowledge/jobs-burst-dots/job-system.md:37 ("Per-frame scratch data uses `Allocator.Temp` (very cheap, ...)"): missing condition. In Burst a Temp `NativeArray` is still an engine allocate call, a clear (unless `UninitializedMemory`) and a free call; allocate once per job, not per element or chunk, and put small bounded buffers on the stack. Findings Z059-F11 (E4, E0), B14-F23 (E4). fixes.md's L37 entry covers only the Native and Unsafe checks.
- knowledge/jobs-burst-dots/burst.md:11 ("`BurstCompiler.CompileFunctionPointer`"): missing condition beyond fixes.md's L11 entry. Each `CompileFunctionPointer` call repeats reflection and, with Burst disabled, pins a GCHandle that is never freed; call it once per method into a `static readonly` field. Finding B19-F25 (E4).
- Finding against finding: B13-F20 says Collections checks exist in "builds whose code variant includes checks"; Z001-F03 (E4) shows that no player variant defines the symbol. Read B13-F20 with that correction (Conflicts, settled).
- Finding against finding: B03-F15 lists `v128` as allowed at Burst's external boundary; G02-F03 (E4) shows BC1064 for direct-call methods (Conflicts).
- fixes.md: knowledge/measurement/unity-performance-testing.md L21 marks "players compile Burst ahead of time, so `CompileSynchronously` has no effect there" as an unverified audit claim; B01-F01 (E1, E4) backs it, so the entry can drop "Unverified".

## Coverage

Findings tagged burst-jobs but homed in another topic (research/merged/homes.md; appended by merge-coverage.cjs):

- algorithms-collections: B03-F24, B14-F03, B14-F18, B14-F20, B15-F17, C02-F05, C02-F14, C02-F31, E06-F11, E06-F12, E07-F25, E09-F12, I01-F19, I01-F20, I01-F22, Z069-F07, Z092-F06, Z092-F07, Z118-F07, Z326-F02, Z555-F01
- allocation-gc: A01-F25, B13-F11, B14-F08, B16-F25, C02-F04, E09-F05, I02-F09, K07-F01, K07-F02, L01-F10
- compiler: B06-F12, B08-F15, B08-F16, B08-F17, C02-F01, C02-F11, D01-F07, D01-F08, E05-F02, G02-F08, H02-F01, H03-F02, H03-F04, H03-F12, H03-F13, H03-F15, K07-F05, K07-F06, Z059-F09, Z069-F04, Z118-F06, Z162-F03
- concurrency: A01-F32, B03-F23, B13-F13, B13-F17, B13-F18, B13-F19, B13-F21, B13-F22, B14-F07, B16-F07, C02-F18, C10-F09, D01-F23, D14-F05, E07-F16, G07-F07, G07-F08, G11-F16, G14-F04, G14-F07, I02-F16, I02-F17, I16-F06, J09-F09, K07-F15, K10-F05, Z083-F03, Z163-F02, Z163-F05, Z163-F07, Z386-F05, Z555-F07, Z680-F06, Z790-F04
- cpu-architecture: G04-F02, G04-F06, G04-F10, G04-F11, G07-F01, G07-F03, G07-F10, G07-F12, G11-F01, G11-F03, G11-F04, G11-F05, G11-F08, G11-F09, G11-F14, G11-F18, Z162-F06, Z790-F02, Z790-F10
- csharp-general: A17-F10, C02-F02, C02-F20, C02-F26, D08-F03, D08-F07, D08-F11, N01-F11, N01-F12, N05-F08
- dod: B13-F23, B16-F05, B16-F06, B16-F08, B16-F16, B16-F18, B16-F21, I02-F13, I02-F28, Z094-F09
- interop-unsafe: B03-F28, C02-F29, D04-F02, D04-F16, D04-F17, K12-F07, Z118-F11
- loops: B03-F17, B03-F27, B06-F07, B06-F10, B06-F11, B06-F13, B06-F16, B08-F03, B08-F04, B08-F05, B14-F24, C07-F05, D06-F08, D06-F09, D06-F10, D08-F06, E05-F07, G02-F09, G04-F05, G04-F08, G07-F11, G11-F02, G11-F07, G11-F12, H02-F02, H02-F03, H02-F04, H02-F05, H02-F06, H02-F07, H02-F08, H02-F09, H02-F10, H02-F11, H03-F01, H03-F03, H03-F05, H03-F06, H03-F07, H03-F08, H03-F09, H03-F10, H03-F11, H03-F14, I01-F01, I01-F02, I01-F08, I01-F18, I01-F24, I01-F27, I01-F30, I01-F31, I11-F01, I11-F02, I15-F09, I16-F02, I17-F12, I17-F14, K07-F04, M06-F01, M06-F04, Z069-F02, Z069-F03, Z069-F05, Z326-F03, Z326-F08
- measurement: C09-F09, H05-F02, H05-F03, H05-F04, H05-F09, H05-F16, I15-F11, K10-F04, M06-F09, O01-F02, O01-F04, O02-F13, O10-F05, O13-F04, Z059-F01, Z059-F02, Z059-F12, Z091-F01, Z091-F02, Z091-F03, Z091-F04, Z177-F12, Z386-F07, Z790-F09
- memory-layout: A14-F05, B03-F20, C02-F21, C06-F14, C12-F19, D14-F18, G07-F04, I01-F12, N05-F10, Z793-F03
- numerics: A01-F12, A02-F13, B01-F08, B01-F09, B01-F10, B03-F05, B03-F18, B03-F21, B03-F22, B06-F14, B15-F03, B15-F04, B15-F06, B15-F07, B15-F08, B15-F09, B15-F12, B15-F15, B15-F16, D06-F04, D06-F12, E09-F09, G02-F04, G02-F05, G02-F06, G02-F07, G04-F04, G04-F09, G11-F10, G11-F11, G11-F13, G14-F10, H03-F16, I01-F04, I01-F26, I01-F28, I01-F29, I01-F32, I01-F34, I01-F35, I01-F36, I01-F37, I01-F38, I01-F39, I01-F40, I06-F02, I06-F03, I06-F04, I06-F07, I06-F08, I06-F11, I06-F12, I08-F10, I15-F01, I15-F02, I15-F03, I15-F04, I15-F05, I15-F06, I15-F07, I15-F12, I17-F01, I17-F07, I17-F09, I17-F10, I17-F11, K07-F08, K07-F14, Z059-F03, Z059-F04, Z059-F05, Z069-F06, Z092-F04, Z118-F08, Z162-F01, Z162-F02, Z163-F04, Z326-F05, Z386-F02, Z680-F03, Z680-F05
- simd: B06-F01, B06-F02, B06-F03, B06-F04, B06-F05, B06-F06, B06-F08, B15-F10, B15-F11, C07-F03, C07-F04, C07-F16, C10-F12, C11-F13, D06-F06, D06-F07, D06-F11, D06-F13, E06-F02, E07-F06, E07-F09, E07-F24, E08-F10, E09-F07, E09-F13, E09-F15, G07-F02, G07-F05, G07-F06, G11-F06, G14-F01, G14-F02, G14-F03, G14-F05, G14-F08, G14-F09, H02-F12, I01-F03, I01-F05, I01-F06, I01-F23, I01-F25, I06-F10, I08-F03, I08-F04, I08-F05, I08-F06, I08-F07, I08-F08, I11-F03, I11-F04, I11-F05, I11-F06, I11-F07, I11-F08, I11-F09, I11-F10, I11-F11, I11-F12, I16-F09, K07-F07, M06-F02, M06-F03, M06-F06, Z069-F01, Z092-F01, Z131-F06, Z131-F08, Z162-F07, Z680-F02, Z771-F10, Z792-F02, Z793-F04
- strings-serialization: B03-F12, E03-F15, E07-F20, E07-F29, I06-F13, I08-F01, Z092-F02, Z092-F03, Z092-F08, Z131-F10, Z771-F05
- unity-compat: A01-F28, A01-F40, A10-F02, A10-F03, A10-F04, A10-F06, A10-F07, A10-F08, B15-F01
