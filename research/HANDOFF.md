# Handoff

Read this first when resuming. Updated after every batch.

## State

- Branch: `research/dotnet-perf` in `C:\Unity Projects\Unity-Performance` (cloned from `origin/main` at `3a16532`).
- Phase: 2–3 (inventory done, research batches running). No `knowledge/` file changed yet.
- Audit: done, in `audit.md` (validator passes: 296 topics, 1381 preserved lines; `research/` is safe for validation and hooks).
- Batch A (compatibility baseline, A01–A19): started 2026-12-08 ~21:15 local, run ID `wf_cfa850f7-d46`. If the usage limit cut it off: a source is done only if `findings/<ID>.md` exists with Status done; rerun the rest with `research/batch-workflow.js` and the same hint (copy it from the Batch A hint below), or resume the run in the same session with `resumeFromRunId`.
- 2026-12-09 ~13:45 local (5h window 3%, resets 17:30 UTC = 18:30 local; weekly 23%): batches A, B done; C groups 1–4 done. Batches C and D done; N group 1 done. N groups 2 and 3 were stopped at 92% (~14:37 local, Mark's rule) before writing any findings file. 2026-12-09 18:35 local (5h window reset, 0%; weekly 34%): Batch N done; E groups 1–7, 9 done; E group 8 (E08) partial: stopped at 92% (~19:19 local, Mark's rule) after JIT, write barriers, ISAs, misc, AOT/VM, threading, primitives, collections and searching; left I/O, diagnostics, peanut butter, what's next. 2026-12-09 23:35 local (5h window reset, 0%; weekly 45%): batch K and L hints and groups written; E08 done (21 findings, finished after the reset); K groups 1, 2 done (K04.md, K03.md); batch E done (E10.md triage); batch K done (K03, K04, K07, K08, K10, K12); batch L done (L01.md, L08.md); I group 2 done (I02.md); I group 1 partial (I01.md, 29 findings, saved at 88%; left pipelining throughput, floats and arithmetic, number theory); I group 3 partial (I06.md, 7 findings, stopped at 92% ~00:22 local; blog and repo triage unfinished). 2026-12-10 04:30 local (5h window reset, 0%; weekly 57%): I01 done (40 findings); batch I done (I06 finished, 13 findings); H groups 1, 2 done (H02.md, H03.md); H group 3 done (H05.md); G group 1 done (G02.md); running H group 4 (H01). 2026-12-10 ~05:20 local: 5h window at 85%, no new agents; save message at 88%, stop at 92%; end of day after that (Mark). Mark's stop rule: stop running agents at 92%. Next: batch H (running), batch G (hint and groups written), then batches F, J, M, O, X/Z (hints and groups still to write). If the limit stopped the session: check each B findings file Status line, mark done or partial in sources.md (all IDs of a group), rerun missing or partial groups with the same focus. Usage rule: one agent costs about 4–7% of the 5h window (batch B measured ~1%/min for 6 agents); keep 6 running while (current % + 5 per running agent + 5) stays at or below 90. On each finished agent: `node research/ledger.cjs status <ID> done "<note>"` for every ID of its group, `ledger.cjs add` for discovered sources, commit, push.
- Batch A stopped 2026-12-08 ~22:15 local by Mark until the 5-hour reset (00:50 local). Finished: A02, A05, A06, A09, A10 (done), A01 (partial). Redo from scratch: A03, A04, A07, A08, A11–A19 (in-progress work was lost). Then finish A01's unread pages. Run them as background Agent subagents (Ultracode is off), 4–6 at a time, with the agent prompt and Batch A hint from the workflow script; its session script is `C:\Users\herdt\.claude\projects\C--Unity-Projects-Retro-Store--claude-worktrees-inspiring-benz-5ce3a2\0b76e422-7488-4687-8b61-d18b3b6a5c1d\workflows\scripts\unity-perf-research-batch-wf_cfa850f7-d46.js` (same as `research/batch-workflow.js`).
- 2026-12-08 22:02 local: 5-hour window at 83% (resets 23:50 UTC), weekly 37%. No A findings file written yet; all A01–A19 still open.
- Cost so far: the audit workflow (7 agents) used about 1.6M subagent tokens and moved the 5-hour window from 31% to about 55%. Budget about 3–4 percentage points per source agent at xhigh effort; plan batches of 10–15 sources per 5-hour window.

## Batch A hint (reuse for reruns)

Compatibility baseline: exact C# language features supported and unsupported in Unity 6.6 and why; API compatibility levels; which perf APIs exist in the local Unity netstandard 2.1 reference assemblies (Span, Memory, Vector<T>, BitOperations, MemoryMarshal, Unsafe, ArrayPool, ValueTask, HashCode, MathF, BinaryPrimitives, Runtime.Intrinsics, CollectionsMarshal); Mono vs IL2CPP differences (generic sharing, stripping, Il2CppSetOption checks, compiler configuration); bundled package versions. Verify against local reference assemblies, not only docs.

## How to resume

1. `git pull` on this branch, read `README.md`, this file and `sources.md` (status column).
2. Check usage (`get_usage`); stop at about 85% of the 5-hour window.
3. Run the next batch: Workflow with `scriptPath` = `research/batch-workflow.js`, `args` = `{ hint, sources: [{id, title, url, focus?}] }` for the next `todo` rows.
4. After each batch: set each row's status and note in `sources.md`, add discovered sources as `Z` rows, update this file, commit and push.

## Local resources

- Unity 6000.6.11f1 editor data: `C:\Program Files\Unity\Hub\Editor\6000.6.11f1\Editor\Data` (reference assemblies, libil2cpp, offline Manual).
- Unity 6.6 package sources in `C:\Unity Projects\Retro Store\Library\PackageCache`: Burst 2.0.0, Collections 6.6.0, Test Framework Performance 6.6.0.

## Next batches (planned order)

A → B (Burst) → C (runtime guidelines) → D (MS docs) → N (analyzers) → E (Toub series) → K, L (Unity perf, GC) → I (algorithms, SIMD) → H (compilers) → G (CPU) → F (source code targets) → J (C# libraries) → M (experts) → O (benchmarking) → X/Z leftovers.

Batch B agent groups (one agent each; prompt: "Follow research/AGENT_BRIEF.md exactly (batch hint B). Sources: <IDs, titles, URLs>. Focus: <focus>"; one findings file per group, named after the first ID, listing the other IDs in its header; mark all IDs in the group with the same status):
1. B01, B02, B09, B10, B11: Burst overview, AOT and Editor settings, Play mode compilation. Focus: compile modes, safety checks, FloatMode/FloatPrecision, OptimizeFor, target ISA selection and fallbacks, sync vs async compile, what Development builds change.
2. B03, B04, B05: C# language, type and System API support. Focus: exact supported/unsupported constructs, managed type rules, static readonly data, strings/FixedString, exceptions, generic jobs, try/finally, what silently falls back to managed.
3. B06, B07: intrinsics and processor-specific SIMD. Focus: Hint.Likely/Unlikely/Assume, Constant.IsConstantExpression, Loop.ExpectVectorized/ExpectNotVectorized, X86/Arm intrinsics, IsSupported dispatch, v128/v256, cross-ISA compatibility.
4. B08, B12: memory aliasing. Focus: NoAlias on parameters/fields/return/structs, Aliasing.ExpectAliased/ExpectNotAliased, AssumeRange, how aliasing blocks vectorization, with assembly evidence.
5. B13: Unity C# and DOTS performance tips (verify each against 6.6).
6. B14: Collections 6.6.0. Focus: container internals and costs, allocators (Temp, TempJob, Persistent, Rewindable), UnsafeList/UnsafeUtility, safety overhead, parallel writers, FixedString/FixedList.
7. B15, B17: Mathematics docs and source. Focus: math vs Mathf vs System.Math, which functions Burst maps to intrinsics, float precision, bool4/select branchless, matrix layout, random.
8. B16, B18: Entities docs and ECS samples. Focus: only general perf rules (chunk layout, IJobEntity/IJobChunk batching, enableable components, structural changes); skip editor workflow.
9. B19: UnityCsReference (6000.6 branch). Focus: managed-side costs of commonly used engine APIs (property getters that marshal, arrays returned by copy, GetComponent, Transform access, string/tag APIs, NonAlloc variants), Burst-facing APIs (BurstCompiler, FunctionPointer).

Batch C agent groups (prompt as for B, with batch hint C; findings file named after the first ID):
1. C02, C03, C04, C05: runtime AI instruction files (.github/instructions/*, copilot-instructions). Focus: every coding rule with performance or correctness weight, and which apply to Unity C#.
2. C06, C08: coding-guidelines folder (all docs) and JIT coding conventions (skim; C++). Focus: performance-relevant guidelines (API design for perf, interop, exceptions, generics, async).
3. C07: vectorization guidelines. Focus: every rule, mapped to what Unity has (System.Numerics Vector<T> on Mono/IL2CPP, Burst intrinsics, Unity.Mathematics); Vector128/256 APIs are absent in Unity.
4. C09: performance guidelines plus the benchmarking docs it links. Focus: engineering practice (measuring, regressions, allocation rules).
5. C10, C01: runtime design docs (features, specs) and repo docs not covered elsewhere. Focus: perf-relevant designs (GC, generics sharing, stackalloc, exceptions, threading, struct promotion, intrinsics), each checked against Unity.
6. C11: Book of the Runtime. Focus: GC, type loader and layout, method calls and stubs, exceptions, threading, generics; what carries over to Mono/IL2CPP.
7. C12, C13, C14: dotnet/skills performance agent and analysis skill. Focus: the workflow and anti-pattern catalogue, which items carry over to Unity, and ideas for this plugin's own skills.

Batch D agent groups (prompt as for B, with batch hint D; findings file named after the first ID):
1. D01, D02, D03: performance analyzer rules, rule catalog, roslyn-analyzers repo. Focus: every CA18xx rule and other rules with perf or correctness weight (what it flags, the fix, whether the fix's API exists in 6.6), and whether Unity 6.6 can run these analyzers. Batch N reuses this file for its D01/D03 rows.
2. D04, D05: unsafe code best practices, unsafe code and pointers. Focus: every rule (pinning, fixed, stackalloc, pointer arithmetic, Unsafe/MemoryMarshal hazards, alignment, GC holes), checked against Mono, IL2CPP and Burst.
3. D06, D07: SIMD docs and the hardware intrinsics post. Focus: Vector<T>, Vector2/3/4, Matrix4x4, IsHardwareAccelerated on Mono and IL2CPP; what maps to Burst intrinsics or Unity.Mathematics instead. Read C07 and B06 first.
4. D08, D09, D10, D11: avoid allocations, ref features tutorial, Memory and Span types and usage guidelines. Focus: ref struct, in/ref readonly, readonly struct, defensive copies, Span/Memory ownership rules, ArrayPool/MemoryPool, what C# 9 limits.
5. D12, D13, D18, D19: .NET Framework perf tips, exceptions and performance, default struct equality, delegate cost. Focus: boxing, ValueType.Equals/GetHashCode on Mono and IL2CPP, Tester-Doer and Try patterns, delegate and closure allocation and call cost.
6. D14, D15, D16: managed threading best practices, parallel pitfalls, thread-safe collections. Focus: locks, Interlocked, volatile, false sharing, thread pool and Task on Unity (main thread, WebGL, job system as the alternative), concurrent collection costs.
7. D17: native interop best practices. Focus: blittable types, marshalling costs, SuppressGCTransition, function pointers, DllImport vs LibraryImport, IL2CPP P/Invoke codegen.
8. D20, D21: GC fundamentals, diagnostics. Focus: only concepts that apply to Unity's GC, each stated next to Unity's behaviour; which diagnostics tools work with Mono or IL2CPP players.

Batch N agent groups (prompt as for B, with batch hint N; findings file named after the first ID; D01 and D03 are covered by D01.md):
1. N01: JetBrains C# code inspections. Focus: only the perf-relevant inspections (heap allocation, boxing, closures, possible multiple enumeration, struct copies, string ops, collection misuse), with IDs.
2. N02, N03: JetBrains Unity inspections and resharper-unity source. Focus: every Unity perf inspection and how the plugin decides it (performance-critical context, expensive-method list, Camera.main, GetComponent, string-based APIs, null comparison of UnityEngine.Object, burst context checks); read the source for the exact lists.
3. N04, Z139, Z141: Meziantou.Analyzer, Microsoft.Unity.Analyzers, Unity's built-in analyzers (local). Focus: perf and correctness rules (MA, UNT, USP IDs), with Unity applicability; what Unity's built-in analyzers check on every compile.
4. N05, N06, Z179: Roslynator, ErrorProne.NET, ReSharper Heap Allocations Viewer. Focus: Heap Allocations Viewer's allocation, boxing, closure and enumerator highlightings (with Unity 6.6 premise checks); Roslynator perf rules (RCS IDs); ErrorProne.NET struct and hidden-allocation analyzers (EPS/EPC IDs: defensive copies, non-readonly structs in `in`, default equality, hidden allocations); its current build targets Roslyn 4.13, newer than Unity 6.6's 4.10, so find the newest release that loads (D12).

Batch E agent groups (prompt as for B, with batch hint E; one agent per post, findings file named after the ID):
1. E01: .NET Core 2.1 (closest to Unity's corefx 2.x class library: check which of its library changes Unity already has).
2. E02: .NET Core 3.0.
3. E03: .NET 5.
4. E04: .NET 6.
5. E05: .NET 7.
6. E06: .NET 8.
7. E07: .NET 9.
8. E08: .NET 10.
9. E09: .NET 11 (confirm it exists; if not, mark skipped).
10. E10, E11, E12, E13: Toub archive, performance category, tag and dotnetperf tag. Focus: triage, not depth: list every perf article not already in sources.md with a one-line Unity relevance, read in depth only the few most relevant to Unity that no other source covers (async/await internals, ValueTask, ArrayPool, struct enumerators, string handling), and report the rest as discovered sources.

Batch K agent groups (prompt as for B, with batch hint K; findings file named after the first ID):
1. K04, K05, K02: Tuning Bible C# and Unity scripting chapters, with the book's source repo for code samples. Focus: every C# and Unity API cost claim, checked for 6.6.
2. K03, K06, K01: Tuning Bible fundamentals and Player settings chapters, and a triage of the rest of the book for scripting and memory content. Focus: measurement method, Player settings that change scripting speed, memory chapters.
3. K08, K09, and K07's IL2CPP and generated-C++ articles: Jackson Dunstan's loop articles plus every archive article about IL2CPP output (arrays, loops, bounds and null checks, static initialization, generic sharing, interface, virtual and delegate calls, casts, boxing). Findings file K08.md.
4. K07, all other articles: Jackson Dunstan's articles on Burst, jobs, NativeArray and native collections, Mono, structs, strings, enumeration, reflection and C# language costs. Skip the IL2CPP-output articles that group 3 covers. Findings file K07.md.
5. K10, K11: the two Unity benchmark repositories. Focus: what each benchmark measures, method soundness, Unity version and backend, results that still apply to 6.6.
6. K12, K13: Unity technology blog and Unity Discussions. Focus: triage for TASK.md section K's topic list (IL2CPP and Mono codegen, Burst, Span, structs, generics, dispatch, enumeration, boxing, bounds and null checks, static init, NativeArray, managed vs unmanaged collections); read in depth only Unity 6.x posts by Unity staff that no finding covers.

Batch L agent groups (prompt as for B, with batch hint L; findings file named after the first ID):
1. L01, L02, L03, L04, L05, L06, L07: Unity 6.6 memory manual pages, including Web memory limits. Focus: every behaviour and setting stated, checked against D20 and C11.
2. L08, L09: Boehm GC site and bdwgc source as Unity builds it. Focus: what D20 does not cover yet (allocation paths and size classes, free lists and fragmentation, root and stack scanning cost, incremental and parallel marking, disappearing links and finalization, GC_free, heap growth and unmapping), with Unity's build flags.

Batch I agent groups (prompt as for B, with batch hint I; findings file named after the first ID):
1. I01: Algorithmica HPC. Focus: chapter by chapter (CPU pipeline, branching, arithmetic, number theory, memory and caching, SIMD, data structures, algorithm case studies); set Status partial with the chapters left if unfinished, and a later run appends.
2. I02, I03, I04, I05: Fabian's Data-Oriented Design and Game Programming Patterns (data locality, object pool, then a triage of the rest). Focus: layout and pooling rules, checked against Unity's GC (D20) and Burst/Entities layout.
3. I06, I07, I09, I10: Lemire's blog and repositories (triage), fastmod and libdivide. Focus: fast division and remainder, hashing, parsing, bit tricks, with C# 9 and Burst shapes; reuse E05-F08 and E07-F21.
4. I08: simdjson. Focus: vectorized parsing, mask generation and processing, compaction, UTF-8 validation, and which map to Burst X86 and Arm.Neon intrinsics.
5. I11, I12, I13, I14: Highway, Vector Class Library, SIMDe, xsimd. Focus: portable SIMD idioms (reductions, compaction, gather/scatter, transposition, masked loads and tails, dispatch per ISA) and their Burst equivalents.
6. I15, I16: Bit Twiddling Hacks and Programming Parallel Computers. Focus: branchless and bit tricks in C# 9 (check BitOperations availability, A11), ILP, multiple accumulators, cache blocking, parallel decomposition for the job system.
7. I17, I18, I19: SLEEF, Eigen, BLIS. Focus: polynomial and reciprocal approximations with error bounds, matrix and vector kernels, cache blocking and packing, and what Unity.Mathematics and Burst already provide.

Batch H agent groups (prompt as for B, with batch hint H; findings file named after the first ID):
1. H02, H07: LLVM vectorizers docs and implementation. Focus: loop and SLP vectorizer legality and cost model (runtime alias checks, reductions, interleaving, epilogue/tail handling, remarks), checked against Burst probes.
2. H03, H04: LLVM passes and language reference. Focus: LICM, unswitching, unrolling, peeling, fusion/fission, interchange, IV simplification, strength reduction, GVN/CSE, SROA, DCE, inlining thresholds; IR attributes that Burst sets (noalias, nsw/nuw, fast-math flags) and what each enables.
3. H05, H11, H12, H13, H14: llvm-mca, Compiler Explorer, SharpLab. Focus: how to inspect Unity code with each (Burst `--dump`, IL2CPP C++, Mono), offline use, licenses, limits.
4. H01, H06, H08, H09, H10: LLVM and Clang docs and source (triage), Clang optimization remarks, GCC options. Focus: what IL2CPP's C++ build gets (optimization level, LTO, -fno-strict-aliasing, exceptions, devirtualization, hot/cold splitting), register allocation, instruction scheduling and code size vs i-cache; read source only where a doc claim needs checking.

Batch G agent groups (prompt as for B, with batch hint G; findings file named after the first ID):
1. G02, G06, G01: Agner's Optimizing C++ and calling conventions (plus a triage of the collection page). Focus: C++ techniques that carry over to C# 9, IL2CPP and Burst; struct passing and return by value vs `in`/`ref` per ABI (Windows x64, System V, AAPCS64) and what IL2CPP and Burst do with them.
2. G04, G05, G20, G21: Agner's microarchitecture and instruction tables, uops.info. Focus: per-microarchitecture facts that change code shape (latency vs throughput, ports, store forwarding, branch prediction, op cache, division and sqrt, denormals) for the x86 and ARM cores Unity players run on.
3. G07, G09, G10, G03, G08, G22: Intel optimization and developer manuals, performance papers, Agner's assembly guide, Intrinsics Guide, Felix Cloutier reference (triage). Focus: rules relevant to Burst output (alignment and cache-line splits, AVX-SSE transitions, AVX2 frequency, gathers, non-temporal stores, prefetch, memory ordering).
4. G11, G12, G13: AMD documentation and Zen optimization guides (find the Zen 2, 3, 4 guides). Focus: Zen differences that matter for Burst x86 code (op cache, pdep/pext before Zen 3, 128-bit AVX2 on Zen 1, store forwarding, SMT).
5. G14, G15, G16, G17, G18, G19, G23: Arm documentation, SIMD resources, intrinsics reference, ACLE, Learning Paths, intrinsics porting, simd.dev. Focus: mobile Arm cores (Cortex-A5x/A7x/X, Apple), Neon intrinsics vs Unity.Burst.Intrinsics.Arm.Neon coverage (I11 found no vld2–vld4), optimization guides for Cortex cores, big.LITTLE scheduling and thermal throttling, SVE status.

## Errors found in existing knowledge (fix in the rules phase)

- `GC.GetAllocatedBytesForCurrentThread()` returns 0 on Unity Mono and IL2CPP, so allocation tests built on it can never fail: `knowledge/zero-gc/ci-allocation-assertions.md`, `knowledge/memory-layout/advanced-allocation.md`, `knowledge/zero-gc/runtime-water-level.md`. Use `Is.Not.AllocatingGCMemory()` or `ProfilerRecorder("GC.Alloc")` (A12-F04).
- `knowledge/zero-gc/library-selection-more.md` NativeMemoryArray row: System.Memory, System.Buffers and Unsafe are built in since Unity 6.5; shipping those DLLs breaks the build (A12-F07).
- `knowledge/compiler-runtime/devirtualization.md` rule 1: an override called through a sealed-class reference is still a vtable call in IL2CPP 6000.6 generated C++ (A08-F08), confirmed by K04-F17 even for `new SCow().Speak()`; sealed still helps type tests (one compare). Needs a correction or condition.
- `compiler-runtime/inlining.md` AggressiveInlining "a hint, not a command": on IL2CPP 6.6 it emits a force-inline copy, a real force on clang targets (Android, iOS, Web), a hint on MSVC (K04-F18).
- Generic `Equals(T)` without `where T : IEquatable<T>` boxes the argument for every value type, `int` included (K04-F03); check rules that recommend unconstrained generic equality.
- APIs missing in Unity 6.6 but used by knowledge files (A11-F01, F08): `CollectionsMarshal` in `span-simd-concurrency/span-family.md`; `Channel<T>` in `algorithms/collection-internals.md`; `MemoryMarshal.GetArrayDataReference` in `compiler-runtime/unsafe.md`; `[SkipLocalsInit]` presented as effective in `compiler-runtime/function-pointers.md` (no effect on Mono defaults).
- `platforms/mobile-build-size.md`: API compatibility level does not change build size in 6000.6 (A04-F11, measured Win64 Mono and IL2CPP); its "smaller executable" advice needs a fix.
- `zero-gc/commitment-tiers.md` names "params collections" and "interceptors" as available; neither works in Unity 6.6 (C# 9), and params collections would allocate anyway (A14).
- `memory-layout/struct-layout.md` says runtimes may reorder struct fields; in Unity they do not (Roslyn emits Sequential, neither Mono nor IL2CPP reorders) (A16-F24).
- `compiler-runtime/function-pointers.md`: "function pointer call ≈ direct call" and "Unity has no SkipLocalsInit attribute" are both wrong (A15-F01–F03, F07).
- Findings corrected by later findings (apply when merging): A14-F22 (ref locals in iterators compile only with Roslyn 5.12; Unity csc gives CS8176) and A14-F28 (inline-array gate is InlineArrayAttribute, no RuntimeFeature field), per A17. A06-F18 (no public Unsafe) corrected by A11-F03. A02-F12 and A01-F11 settled by A04-F01. A03-F08 (SkipLocalsInit stackalloc on Mono) holds on x64 only; Mono ARM64 localloc always zeroes (A19-F10).
- `jobs-burst-dots/burst.md` repeats the unconditioned "10-100x over Mono" Burst speedup; needs conditions (workload, IL2CPP check stripping, Editor safety checks) (B13-F14).
- `jobs-burst-dots/job-rules-and-scaling.md` and `job-system.md`: Unsafe* containers do have bounds and capacity checks (conditional on ENABLE_UNITY_COLLECTIONS_CHECKS / UNITY_DOTS_DEBUG); only safety handles are missing (B14-F02).
- `simd.md` says intrinsics are "not available under IL2CPP/Mono": true for .NET intrinsics only; Burst intrinsics compile everywhere but run fast only under Burst (B06). No Burst intrinsic or hint content exists in knowledge/ yet.
- `jobs-burst-dots/burst.md`: "ordinary arrays" and "throw" not allowed is wrong (static readonly arrays and simple throws compile); function-pointer advice needs call-overhead and batching conditions (B03).
- `measurement/benchmarkdotnet.md`: no Unity caveat, recommends `[DisassemblyDiagnoser]`; `compiler-runtime/inlining.md`: ThrowHelper described from CoreCLR side only (Mono needs AggressiveInlining) (C02).
- `physics-colliders-2d.md` "Physics2D has no NonAlloc": they exist but are obsolete and hidden; foreach over Transform boxing note wrong (class enumerator allocation, no boxing); core rule B1 "Camera.main (older versions)" understates 6.6; `burst.md` function pointers: FunctionPointer.Invoke allocates a delegate per call under IL2CPP (B19).
- `measurement/unity-performance-testing.md`: IterationsPerMeasurement samples are totals, not per call; `.GC()` counts allocation calls (not bytes) on the current thread, forces GC.Collect before each region, integer-divides per call (can report 0); zero warmup with MeasurementCount. `perf-regression-guardrails.md`: fixed 15% weaker than an equivalence test with noise floor (C09).
- `algorithms/collection-internals.md`: FrozenDictionary called ".NET 8+"; it is available in 6.6 (netstandard2.0 build, no vector code, speed unmeasured). `unity-api/code-hygiene.md`: RegexOptions.Compiled "where supported" is wrong: Regex is interpreted on both backends (Mono ignores Compiled unless MONO_REGEX_COMPILED_ENABLE is set, IL2CPP ignores it) (E03-F16, corrects C12-F11).
- `csharp-rules/csharp-language-rules.md` rule 6 (hot-path `try/catch` acceptable): on Mono any exception clause, including the `try/finally` of `foreach` over `List<T>`, stops the method from inlining (C10-F06, A07-F05); needs that condition.
- `memory-layout/cost-model.md` recommends the Pinned Object Heap: missing in 6.6 and pointless on Unity's non-moving GC. `write-zero-alloc-strings-closures-buffers.md` and `pooling.md` "always return in finally": unsafe while an operation may still hold the buffer. `zero-gc/serialization-packets.md` uses MemoryMarshal.Read on unvalidated data (D04).
- `span-simd-concurrency/concurrency-async.md`: `lock` "spins then escalates" is CoreCLR; Unity's Mono and IL2CPP locks never spin (C11). `memory-layout/cost-model.md`: allocation as a pointer bump with an 85 KB LOH is CoreCLR; Unity allocation is a Boehm call, large objects start at about 2 KB and round up to 4 KB blocks (C11).
- `span-simd-concurrency/simd.md` Route A presents `Vector<T>` as hardware-width SIMD; on Unity 6.6 only lane-wise `Vector4` is accelerated (Mono x64), `Vector<T>` and IL2CPP are scalar (D06). Its single-accumulator example needs several accumulators (D06).
- Findings corrected by later findings (batch C/D): A07-F19 and A06-F19 (Mono SIMD types) corrected by D06 (only Vector4); C07-F04 refined by D06 (Burst `Matrix4x4 *` is an out-of-line call). D01-F09 refined by D12-F03 (struct keys without IEquatable: hashing bypasses the comparer; the argument box happens per hash-matching entry). A15-F04 ("two GC mode changes per call") corrected by D17: Unity's Boehm Mono does no GC-safe transition in P/Invoke or function-pointer wrappers (verified on Windows), so SuppressGCTransition has nothing to remove. C11-F01 ("every collection marks the whole heap") refined by D20: Unity's default incremental mode runs sticky-mark partial collections, 19 of 20 automatic cycles (GC_full_freq 19); full marking only in non-incremental mode and GC.Collect. C11-F03 caveat settled by D20: IL2CPP bdwgc has ALL_INTERIOR_POINTERS=1 (size boundaries one byte lower, byte[4064] takes two 4 KB blocks). A05-F14 (BCL extension packages inferred to be netstandard 2.1 builds) corrected by E08-F20: System.IO.Hashing is a netstandard 2.0 build referencing System.Memory. A16-F19 (Mono float vs double) contradicted by K10-F02 and A07-F04: Unity starts Mono with float32 disabled, so scalar float runs as double with conversions. A01-F11 and A02-F12 (which class library 6.6 IL2CPP players use) settled by K12-F02 from Unity staff posts: the Mono class library; a .NET-library IL2CPP player is experimental on iOS from 6.7a5 (no player built to confirm). D20-F01 growth step (16–2048 blocks) corrected by L01-F02: Unity's gcconfig.h forces LARGE_CONFIG, so 64–4096 blocks (256 KB–16 MB), initial heap 256 KB, growth about a third of the heap per step. K03-F05 "rarely returns memory" refined by L01-F03. D20-F09 and C11-F03 (unpadded size boundaries for Mono) hold only for Windows Mono: Android armeabi-v7a and Linux x86_64 libmonobdwgc have GC_all_interior_pointers=1 (L08, E4; macOS not parsed). C11-F02's open thread-local allocation question settled by L08: off on every platform and both runtimes. E06-F11 and E07-F25 (nibble-table classification left at E0) settled at E4 by I08-F04: Burst emits pshufb/pcmpeqb/pmovmskb (SSE4), vpshufb (AVX2), tbl (ARM). I11-F09's open cause (float3 loops not vectorizing) confirmed by H02: `<3 x float>` plus extractelement is rejected by loop-vectorizer legality; plain-field structs and Vector3 vectorize, which refines D06-F04. B03-F15 (manual's list of types allowed at a direct-call entry) contradicted by G02-F03: `v128` by value fails with BC1064.
- `zero-gc/analyzer-severity.md` recommends `.editorconfig` for severities; the channels verified in 6.6 are `.ruleset` and `.globalconfig` (`.editorconfig` unverified) (D01).
- `ArrayPool<T>.Shared` trims its per-thread arrays after every GC on Unity 6.6 (GetMemoryInfo stub reads pressure as High); `gc-allocation/pooling.md`, `zero-gc/three-tier-buffers.md`, `zero-gc/pool-family.md`, `zero-gc/library-selection.md`, `memory-layout/advanced-allocation.md` and `write-zero-alloc-strings-closures-buffers.md` recommend it without that; `ArrayPool<T>.Create()` does not trim (D08-F10). `compiler-runtime/function-pointers.md` "`in` on a non-readonly struct is slower": true on Mono/IL2CPP, in Burst only for non-inlined calls (D08).
- `memory-layout/false-sharing.md` pads to 64 bytes: refine with D14-F18 (`JobsUtility.CacheLineSize` is 64, corefx pads 128 for adjacent-line prefetch and Apple ARM64).
- `memory-layout/cost-model.md` calls Unity's GC non-generational (as the Unity Manual does); incremental mode does sticky-mark partial collections (D20-F02); state it with that condition.
- `algorithms/collection-internals.md` recommends `Span.Sort`, which does not compile in 6.6 (E03-F21; also missing: TrimEntries, Encoding.Latin1, non-generic TaskCompletionSource).
- `gc-allocation/strings.md` line 6 example `_sb.Append(...).Append(gold)`: numeric StringBuilder.Append allocates a temporary string per call in Unity (E01-F14, D01 CA1830); use TryFormat into a span plus Append(span).
- `measurement/unity-performance-testing.md` line 19 ("IL2CPP on-device Player", CI gate): Test Runner player builds always add `BuildOptions.Development` (Test Framework 1.1.33 and 6.6's 1.8.0, K10-F06); release-like numbers need it removed, e.g. with an `ITestPlayerBuildModifier`. The 6.6 Performance Testing defaults are zero warm-up (the file's example sets WarmupCount, keep that).
- `gc-allocation/gc-strategy.md`, `memory-layout/cost-model.md` and `measurement/memory-leak-snapshots.md` "heap never shrinks / never returns memory to the OS": free blocks unused for 6 collections are decommitted (`GC_unmap_old`) on IL2CPP everywhere except Web (`-UUSE_MUNMAP`) and on Mono for Android, Linux and macOS; never on Windows Mono (Editor included) or Web (K12-F01, L01-F03). Resident memory shrinks, address space does not.
- `gc-allocation/gc-strategy.md` "write barriers to some C# calls": barriers apply to reference stores, compiled in on IL2CPP only with Incremental GC on (L01-F06).
- `gc-allocation/gc-modes-heap-behavior.md` "if collecting does not free enough, the heap grows": only with Incremental GC off; in the default mode the allocation slow path grows the heap without collecting first (L01-F02, F08).
- `gc-allocation/pooling.md` `collectionCheck` "Editor and development builds": Editor only (L01-F12, A09-F13).
- `pooling.md` (and pool-family docs) recommend ArrayPool/pools without clearing vacated reference slots; under Boehm stale slots keep object graphs alive (K12-F03).
- `gc-allocation/managed-allocation-checklist.md` line 7 "over 10,000 elements the GC may treat them as long pointer lists": no element-count threshold; pointer-free element arrays are never scanned, reference arrays always, struct arrays with references by bitmap (L08-F06).
- `memory-layout/cost-model.md` "allocating a small object ... a pointer bump" (CoreCLR): in Unity it is a free-list pop under one global lock, no thread-local allocation (L08-F01, F03); "`class Point{float x,y;}` is really 24 B+": 32 B on 64-bit IL2CPP and Android/Linux Mono because of the one-byte pad (L08-F03).
- `gc-allocation/pooling.md`: `defaultCapacity: 32` creates no objects (not warm-up); the cap bounds only retained inactive objects, `Get` is unbounded (I02, from ObjectPool IL). Same in `zero-gc/pool-family.md` "Always set a cap: maxSize prevents a peak from inflating the pool".
- `memory-layout/advanced-allocation.md`: `CollectionsMarshal.AsSpan` is .NET 5+, missing in Unity 6.6 (A11).
- `memory-layout/aos-to-soa.md`: presents SoA as always better; splitting x/y/z costs three cache lines per element unless the loop vectorizes across elements, which Mono and IL2CPP do not do automatically (I02-F14, B15-F14); its `string[]` column is a reference array the GC scans.
- `csharp-rules/write-algorithms.md` "[HARD RULE] across frames use a cache plus a dirty flag" and `design/patterns-architecture.md`: missing exceptions (cheap work: recompute beats a per-element flag branch; incremental update: running total) (I02-F23).
- Open (K08-F15): which C++ flags Unity 6.6 uses for shipped Android/iOS IL2CPP players (optimization level, LTO, stack protector); K08 assumed -O2. `fixed` on a null array is UB-deleted by clang, so what a player does then is untested.
- Conflict to reconcile when merging: E03-F16 (Mono ignores RegexOptions.Compiled unless MONO_REGEX_COMPILED_ENABLE) vs E05-F16 (unityjit compiles it; only unityaot/IL2CPP has FEATURE_COMPILED off). Verify before fixing code-hygiene.md.
- Conflict to reconcile when merging: E02-F09 (OrdinalIgnoreCase maps every char through TextInfo.ToUpper) vs E01-F12 (corefx 5b4edb9b folds ASCII first, only non-ASCII goes through TextInfo.ToUpper).
- Core-rule and audit issues: see `audit.md` Issues lists.

## Decisions

- 2026-12-08, Mark: no scope cut. All 228 sources, quality over speed; taking many 5-hour windows is fine. Effort Extra.
- 2026-12-08, Mark: Ultracode off after batch A. Later batches run as parallel background subagents (Agent tool), 4–6 per round, one source each, using the agent prompt in `research/batch-workflow.js` as the template; the coordinator updates the ledger after each round.

## Open decisions
- Possible Burst 2.0.0 miscompile (B08): a non-inlined helper taking one by-value struct (e.g. NativeArray<float>) and one pointer marks the pointer noalias; overlapping inputs give wrong results (x64 AVX2, executed). Mark to decide whether to report it to Unity; the plugin rule should warn either way.
- Burst 2.0.0 internal compiler error (I15-F08): `-(x < y ? 1 : 0)` used inside a binary operator fails to compile; workaround `cond ? -1 : 0` or a local. Mark decides whether to report it to Unity; how Editor and player builds react is open (E0).

- Before any merge to `main`: whether `research/` ships with the plugin (the marketplace installs the whole repo) or stays on this branch only. Suggestion: keep it here and write the rule PRs from fresh `origin/main` branches.
