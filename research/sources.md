# Research source inventory

Every source from [TASK.md](TASK.md), one row each. IDs: section letter + number (X = "Additional links" section, Z = discovered secondary sources). Status: `todo`, `partial` (note says what is left), `done`, `skipped` (note says why), `failed` (note says why). Findings live in `findings/<ID>.md`.

## A

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| A01 | Unity 6.6 User Manual | https://docs.unity.com/en-us/engine/6000.6/manual | done | 43 findings (second pass F29-F43: native plug-in marshaling, jobs/safety handles, native allocators, profiler markers, web threads, serialization incl. 6.6 Dictionary); open: ENABLE_UNITY_COLLECTIONS_CHECKS in players, TempJob ceiling |
| A02 | Unity .NET implementation | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/overview-of-dot-net-in-unity | done |  |
| A03 | C# compiler and language version | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/overview-of-dot-net-in-unity/csharp-compiler | done | 11 findings; C# 9 feature support by cause; csc.rsp overrides langversion/optimize; /optimize- does not stop Mono inlining |
| A04 | .NET API compatibility levels | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/overview-of-dot-net-in-unity/dotnet-profile-support | done | 11 findings; level only changes compile surface (runtime always unityjit/unityaot); .NET Framework adds no perf API; level does not change build size (measured Win64) |
| A05 | Script compilation | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation | done |  |
| A06 | Scripting backends | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/scripting-backends/intro | done |  |
| A07 | Mono scripting backend | https://docs.unity.com/en-us/engine/6000.6/manual/scripting/compilation-and-code-reload/script-compilation/backends/mono | done | 22 findings; Mono 6.13 fork source (unity-6000.6-mbe): float math in double, no BCE/LICM, inline limits, AggressiveInlining honored, ARM64 no intrinsics. URL 404, used .../scripting-backends/mono |
| A08 | IL2CPP scripting backend | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/scripting-backends/il2cpp | done | 18 findings; il2cpp.exe probe conversion: sealed overrides stay vtable calls, div-by-zero UB, eager cctor removes init checks, OptimizeSize full sharing costs |
| A09 | Unity programming best practices | https://docs.unity.com/en-us/engine/6000.6/manual/scripting/get-started/programming-best-practices | done |  |
| A10 | Unity package documentation | https://docs.unity3d.com/Packages/ | done |  |
| A11 | .NET Standard 2.1 API browser | https://learn.microsoft.com/en-us/dotnet/api/?view=netstandard-2.1 | done | 8 findings; full API availability table vs local 6.6 assemblies; BitOperations, Intrinsics, CollectionsMarshal, Channels missing; Unsafe 6.0 extra assembly |
| A12 | .NET Standard specification | https://learn.microsoft.com/en-us/dotnet/standard/net-standard | done | 10 findings; GetAllocatedBytesForCurrentThread returns 0 on Unity (breaks existing alloc tests); 2.1 surface complete; span search not vectorized |
| A13 | .NET Standard repository | https://github.com/dotnet/standard | done | 11 findings; tag v2.1.0 a5b5f2e; Unity netstandard.dll byte-identical to MS ref pack; 2.1 binds non-allocating overloads; GetCurrentProcessorId always 1 (ArrayPool per-core stacks collapse) |
| A14 | C# language version history | https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-version-history | done | 36 findings; C# 7-15 feature matrix by requirement (E4 probes with Unity Roslyn 4.10, E2 for 13-15); C# 7/8 allocation pitfalls; C# 9 equivalents for later features |
| A15 | C# 9.0 language specification proposals | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-9.0/ | done | 15 findings; function pointer codegen per backend (mono_ldftn, IL2CPP calli), open vs closed static delegates, SkipLocalsInit only for stackalloc on IL2CPP, nint index conversions |
| A16 | C# language specification | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/ | done | 27 findings; spec rules checked vs Unity Roslyn 4.10 IL, il2cpp C++, Mono source: defensive-copy triggers, foreach/Dispose, T[,] Get cost, generic is/==null boxing per backend, new T() = Activator, declaration-order struct layout |
| A17 | C# language design repository | https://github.com/dotnet/csharplang | done | 11 findings; csharplang 3f30c33; Roslyn runtime-feature gates vs Unity assemblies; Unity Roslyn 4.10 ceiling C# 12; MemoryMarshal.CreateSpan lifetimes unchecked; corrects A14-F22/F28 |
| A18 | Roslyn compiler repository | https://github.com/dotnet/roslyn | done | 8 findings; Unity csc 4.10.0-3.25064.8 commit 85262f5; string switch hashing rules, jump table >50% density, interpolation never cheaper than + on Unity refs, typeof(T)==typeof(X) idiom zero-cost, ReadOnlySpan<T> constant data by element type |
| A19 | ECMA-335 Common Language Infrastructure specification | https://ecma-international.org/publications-and-standards/standards/ecma-335/ | done | 15 findings; IL2CPP reference stores unordered vs Mono release barrier (ARM64 publication hazard), tail./unaligned./volatile cpblk dropped by IL2CPP, cpblk/initblk lowering, class-init checks on beforefieldinit structs |

## B

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| B01 | Burst documentation | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst | done | group 1, findings in B01.md (14): OptimizeFor 1-3 identical codegen, Size disables vectorization; Deterministic FloatMode disables auto-vectorization + FTZ; Dev build keeps optimized code; multi-target dispatch via pointer |
| B02 | Introduction to Burst | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/introduction-to-burst | done | group 1, findings in B01.md (14): OptimizeFor 1-3 identical codegen, Size disables vectorization; Deterministic FloatMode disables auto-vectorization + FTZ; Dev build keeps optimized code; multi-target dispatch via pointer |
| B03 | Burst C# language support | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/csharp-language-support | done | group 2, findings in B03.md (28): Burst error codes, static readonly string = bad pointer (no error), statics all-or-nothing folding, finally skipped on throw, no checked/div0 checks, silent managed fallback rules, RegisterGenericJobType for generic jobs, Mathf.Max vs math.max codegen |
| B04 | Supported C#/.NET types | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/csharp-language-support/csharp-type-support | done | group 2, findings in B03.md (28): Burst error codes, static readonly string = bad pointer (no error), statics all-or-nothing folding, finally skipped on throw, no checked/div0 checks, silent managed fallback rules, RegisterGenericJobType for generic jobs, Mathf.Max vs math.max codegen |
| B05 | Supported System namespace APIs | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/csharp-language-support/csharp-system-support | done | group 2, findings in B03.md (28): Burst error codes, static readonly string = bad pointer (no error), statics all-or-nothing folding, finally skipped on throw, no checked/div0 checks, silent managed fallback rules, RegisterGenericJobType for generic jobs, Mathf.Max vs math.max codegen |
| B06 | Burst intrinsics | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/csharp-burst-intrinsics | done | group 3, findings in B06.md (16): IsSupported fixed per target, unguarded intrinsic BC1200, guard without else drops work on ARMv7, WASM32 no SIMD, false Hint.Assume UB; B07 URL 404, working URL .../csharp-burst-intrinsics/processors |
| B07 | Processor-specific SIMD extensions | https://docs.unity.com/en-us/engine/6000.6/manual/scripting/compilation-and-code-reload/script-compilation/burst/csharp-burst-intrinsics/processors | done | group 3, findings in B06.md (16): IsSupported fixed per target, unguarded intrinsic BC1200, guard without else drops work on ARMv7, WASM32 no SIMD, false Hint.Assume UB; B07 URL 404, working URL .../csharp-burst-intrinsics/processors |
| B08 | Memory aliasing | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/optimization-overview/memory-aliasing | done | group 4, findings in B08.md (18): overlap checks keep loops vectorized, ref-struct reads and indirect indexing kill vectorization, [return: NoAlias] = malloc-like, AssumeRange codegen wins, possible Burst noalias bug (by-value struct + pointer helper) |
| B09 | Burst AOT settings | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/building-aot-settings | done | group 1, findings in B01.md (14): OptimizeFor 1-3 identical codegen, Size disables vectorization; Deterministic FloatMode disables auto-vectorization + FTZ; Dev build keeps optimized code; multi-target dispatch via pointer |
| B10 | Burst Editor settings | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/editor-reference-overview/editor-burst-menu | done | group 1, findings in B01.md (14): OptimizeFor 1-3 identical codegen, Size disables vectorization; Deterministic FloatMode disables auto-vectorization + FTZ; Dev build keeps optimized code; multi-target dispatch via pointer |
| B11 | Burst compilation in Play mode | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/compilation/synchronous | done | group 1, findings in B01.md (14): OptimizeFor 1-3 identical codegen, Size disables vectorization; Deterministic FloatMode disables auto-vectorization + FTZ; Dev build keeps optimized code; multi-target dispatch via pointer |
| B12 | Enhanced Aliasing with Burst | https://unity.com/blog/technology/enhanced-aliasing-with-burst | done | group 4, findings in B08.md (18): overlap checks keep loops vectorized, ref-struct reads and indirect indexing kill vectorization, [return: NoAlias] = malloc-like, AssumeRange codegen wins, possible Burst noalias bug (by-value struct + pointer helper) |
| B13 | Unity General C# and DOTS-specific performance tips | https://learn.unity.com/article/c-and-dots-specific-performance-tips | done | 25 findings (one per tip, verified vs 6.6 source/docs); wrong on 6.6: ECS read-read dependencies, Burst speedup figures, structural change cost; UnsafeBitArray parallel set races |
| B14 | Unity Collections | https://docs.unity3d.com/Packages/com.unity.collections@latest/ | done | 24 findings; Collections 6.6.0 source + Burst disassembly (AVX2/SSE4/Armv8): collections checks editor-only (Win Mono players), Unsafe* have conditional checks, safety checks scalarize NativeArray loops, NativeList.Add never inlined, hash map min 256 entries |
| B15 | Unity Mathematics | https://docs.unity3d.com/Packages/com.unity.mathematics@latest/ | done | group 7, findings in B15.md (20): math.* double System.Math outside Burst, default x64 targets SSE2/SSE4 (no AVX2/FMA), FloatMode.Fast folds isfinite/isinf, compress 16-byte store slack, math.hash(float3) no final mix (bucket collisions), Random seed correlation |
| B16 | Unity Entities | https://docs.unity3d.com/Packages/com.unity.entities@latest/ | done | group 8, findings in B16.md (26): chunk capacity formula, enabled bits, IJobEntity generated loops, change filter per chunk, ECB playback costs, DynamicBuffer growth; samples commit 5f77d4d |
| B17 | Unity Mathematics source code | https://github.com/Unity-Technologies/Unity.Mathematics | done | group 7, findings in B15.md (20): math.* double System.Math outside Burst, default x64 targets SSE2/SSE4 (no AVX2/FMA), FloatMode.Fast folds isfinite/isinf, compress 16-byte store slack, math.hash(float3) no final mix (bucket collisions), Random seed correlation |
| B18 | Unity ECS and Job System samples | https://github.com/Unity-Technologies/EntityComponentSystemSamples | done | group 8, findings in B16.md (26): chunk capacity formula, enabled bits, IJobEntity generated loops, change filter per chunk, ECB playback costs, DynamicBuffer growth; samples commit 5f77d4d |
| B19 | Unity C# reference source | https://github.com/Unity-Technologies/UnityCsReference | done | group 9, findings in B19.md (26): UnityCsReference tag 6000.6.11f1 bd98503; source is Editor build, players strip checks; TagHandle, RaycastHit.collider lookup vs colliderEntityId, FunctionPointer.Invoke new delegate per call under IL2CPP, native-call math (Quaternion.Lerp etc.), Span batch Transform APIs |

## C

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| C01 | .NET Runtime repository | https://github.com/dotnet/runtime | done | C10.md (12 findings): runtime design docs vs Unity; IL2CPP may hoist plain-field polling loops, 64-bit tearing on ARMv7/x86, no escape analysis, Mono IMT/RGCTX/icall costs |
| C02 | C# development instructions for AI agents | https://github.com/dotnet/runtime/blob/main/.github/instructions/csharp.instructions.md | done | group 1, findings in C02.md (39): dotnet/runtime 472d9fd, 25 instruction files; 6.6 missing APIs with equivalents; typeof caching matters on IL2CPP; is null/?. break UnityEngine.Object destroyed checks; throw helpers need AggressiveInlining on Mono |
| C03 | All runtime AI instructions | https://github.com/dotnet/runtime/tree/main/.github/instructions | done | group 1, findings in C02.md (39): dotnet/runtime 472d9fd, 25 instruction files; 6.6 missing APIs with equivalents; typeof caching matters on IL2CPP; is null/?. break UnityEngine.Object destroyed checks; throw helpers need AggressiveInlining on Mono |
| C04 | Copilot instructions | https://github.com/dotnet/runtime/blob/main/.github/copilot-instructions.md | done | group 1, findings in C02.md (39): dotnet/runtime 472d9fd, 25 instruction files; 6.6 missing APIs with equivalents; typeof caching matters on IL2CPP; is null/?. break UnityEngine.Object destroyed checks; throw helpers need AggressiveInlining on Mono |
| C05 | Core runtime development instructions | https://github.com/dotnet/runtime/blob/main/.github/instructions/core-runtime.instructions.md | done | group 1, findings in C02.md (39): dotnet/runtime 472d9fd, 25 instruction files; 6.6 missing APIs with equivalents; typeof caching matters on IL2CPP; is null/?. break UnityEngine.Object destroyed checks; throw helpers need AggressiveInlining on Mono |
| C06 | Coding guidelines | https://github.com/dotnet/runtime/tree/main/docs/coding-guidelines | done | group 2, findings in C06.md (28): dotnet/runtime 472d9fd; netstandard 2.1 absent APIs (LibraryImport, SuppressGCTransition, NativeLibrary, ThrowIfNull, SkipLocalsInit, GetArrayDataReference), hot-path design-guideline exceptions, throw helpers, interop ABI and pinning rules, ARM64 memory-order bugs under IL2CPP, Allocator.Temp hoisting |
| C07 | Vectorization guidelines | https://github.com/dotnet/runtime/blob/main/docs/coding-guidelines/vectorization-guidelines.md | done | group 3, findings in C07.md (28): main 472d9fd (file cut to 101 lines in 6d73f82b; full text read at 82d6d46); feature flag cached in static readonly fails BC1200 on X64_SSE4; Sse.loadu_ps needs IsSse2Supported guard; Vector<T> BC1090 under Burst, Vector4/Matrix4x4 SIMD; int4 division scalar; bitmask+tzcnt costly on Arm64 (use math.any first); masked vector tail; Unity equivalents for test/benchmark tooling |
| C08 | JIT coding conventions | https://github.com/dotnet/runtime/blob/main/docs/coding-guidelines/clr-jit-coding-conventions.md | done | group 2, findings in C06.md (28): dotnet/runtime 472d9fd; netstandard 2.1 absent APIs (LibraryImport, SuppressGCTransition, NativeLibrary, ThrowIfNull, SkipLocalsInit, GetArrayDataReference), hot-path design-guideline exceptions, throw helpers, interop ABI and pinning rules, ARM64 memory-order bugs under IL2CPP, Allocator.Temp hoisting |
| C09 | Performance guidelines | https://github.com/dotnet/runtime/blob/main/docs/project/performance-guidelines.md | done | group 4, findings in C09.md (15): project/performance-guidelines.md at 472d9fd + dotnet/performance docs at b70acfa; Performance Testing 6.6.0 source: Measure.Method no result use/overhead subtraction, warmup/units depend on MeasurementCount, .GC() counts calls (not bytes) with integer division and forces GC.Collect, no baseline comparison; ResultsComparer equivalence-test model |
| C10 | Runtime design documentation | https://github.com/dotnet/runtime/tree/main/docs/design | done | C10.md (12 findings): runtime design docs vs Unity; IL2CPP may hoist plain-field polling loops, 64-bit tearing on ARMv7/x86, no escape analysis, Mono IMT/RGCTX/icall costs |
| C11 | Runtime Book of the Runtime | https://github.com/dotnet/runtime/tree/main/docs/design/coreclr/botr | done | C11.md (13 findings): BOTR vs Unity runtimes; Boehm alloc call + GC lock, ~2 KB large-object threshold, IL2CPP GVM hash lookup, ThreadStatic call, lock never spins |
| C12 | Official .NET AI agent skills | https://github.com/dotnet/skills | done | C12.md (22 findings): Unity mapping of dotnet/skills perf catalogue; interpolation boxes at C# 9, Regex Compiled ignored on IL2CPP, plugin eval ideas |
| C13 | .NET performance optimization agent | https://github.com/dotnet/skills/blob/main/plugins/dotnet-diag/agents/optimizing-dotnet-performance.agent.md | done | C12.md (22 findings): Unity mapping of dotnet/skills perf catalogue; interpolation boxes at C# 9, Regex Compiled ignored on IL2CPP, plugin eval ideas |
| C14 | .NET performance analysis skill | https://github.com/dotnet/skills/blob/main/plugins/dotnet-diag/skills/analyzing-dotnet-performance/SKILL.md | done | C12.md (22 findings): Unity mapping of dotnet/skills perf catalogue; interpolation boxes at C# 9, Regex Compiled ignored on IL2CPP, plugin eval ideas |

## D

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| D01 | Complete .NET performance analyzer rules | https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/performance-warnings | done | D01.md (27 findings): CA rules vs Unity 6.6; Roslyn 4.10 runs NetAnalyzers 8/9 via .ruleset/.globalconfig; ~12 rules never fire (fix API missing); CA1830/CA2007 premises fail in Unity |
| D02 | Complete code analysis rule catalog | https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ | done | D01.md (27 findings): CA rules vs Unity 6.6; Roslyn 4.10 runs NetAnalyzers 8/9 via .ruleset/.globalconfig; ~12 rules never fire (fix API missing); CA1830/CA2007 premises fail in Unity |
| D03 | Roslyn analyzers | https://github.com/dotnet/roslyn-analyzers | done | D01.md (27 findings): CA rules vs Unity 6.6; Roslyn 4.10 runs NetAnalyzers 8/9 via .ruleset/.globalconfig; ~12 rules never fire (fix API missing); CA1830/CA2007 premises fail in Unity |
| D04 | Unsafe code best practices | https://learn.microsoft.com/en-us/dotnet/standard/unsafe-code/best-practices | done | D04.md (24 findings): unsafe code vs Unity non-moving GC; lifetime and write-barrier hazards, Mono pins ref arrays but IL2CPP throws, bad deref NRE on Mono vs crash on IL2CPP |
| D05 | Unsafe code and pointers | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/unsafe-code | done | D04.md (24 findings): unsafe code vs Unity non-moving GC; lifetime and write-barrier hazards, Mono pins ref arrays but IL2CPP throws, bad deref NRE on Mono vs crash on IL2CPP |
| D06 | SIMD and hardware intrinsics | https://learn.microsoft.com/en-us/dotnet/standard/simd | done | D06.md (13 findings): System.Numerics SIMD only for Vector4 lane-wise on Mono x64, none on IL2CPP; Matrix4x4/float4x4 transpose mapping; D07 techniques ported to Burst |
| D07 | Hardware intrinsics in .NET Core | https://devblogs.microsoft.com/dotnet/hardware-intrinsics-in-net-core/ | done | D06.md (13 findings): System.Numerics SIMD only for Vector4 lane-wise on Mono x64, none on IL2CPP; Matrix4x4/float4x4 transpose mapping; D07 techniques ported to Burst |
| D08 | Avoid memory allocations and data copies | https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/performance/ | done | D08.md (13 findings): ArrayPool.Shared trims after every GC on Unity (GetMemoryInfo stub), MemoryPool.Shared allocates per Rent, Burst in-copies, C# 9 scoped workarounds |
| D09 | Reduce allocations using structs and ref language features | https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/performance/ref-tutorial | done | D08.md (13 findings): ArrayPool.Shared trims after every GC on Unity (GetMemoryInfo stub), MemoryPool.Shared allocates per Rent, Burst in-copies, C# 9 scoped workarounds |
| D10 | Memory and Span types | https://learn.microsoft.com/en-us/dotnet/standard/memory-and-spans/ | done | D08.md (13 findings): ArrayPool.Shared trims after every GC on Unity (GetMemoryInfo stub), MemoryPool.Shared allocates per Rent, Burst in-copies, C# 9 scoped workarounds |
| D11 | Memory and Span usage guidelines | https://learn.microsoft.com/en-us/dotnet/standard/memory-and-spans/memory-t-usage-guidelines | done | D08.md (13 findings): ArrayPool.Shared trims after every GC on Unity (GetMemoryInfo stub), MemoryPool.Shared allocates per Rent, Burst in-copies, C# 9 scoped workarounds |
| D12 | .NET Framework performance tips | https://learn.microsoft.com/en-us/dotnet/framework/performance/performance-tips | done | D12.md (11 findings): no memcmp fast path for default struct equality in Mono/IL2CPP (field walk, XOR hash, NaN differs), EqualityComparer.Default fence on IL2CPP, Mono throw cost by depth, delegate trampolines |
| D13 | Exceptions and performance | https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/exceptions-and-performance | done | D12.md (11 findings): no memcmp fast path for default struct equality in Mono/IL2CPP (field walk, XOR hash, NaN differs), EqualityComparer.Default fence on IL2CPP, Mono throw cost by depth, delegate trampolines |
| D14 | Managed threading best practices | https://learn.microsoft.com/en-us/dotnet/standard/threading/managed-threading-best-practices | done | D14.md (18 findings): Unity mixes corefx 2.x/refsource/CoreRT threading code; SpinWait pause only on Mono x64, IL2CPP cctor wait polls Sleep(1), Parallel.For allocates, ConcurrentQueue/Dictionary/BlockingCollection costs |
| D15 | Parallel programming pitfalls | https://learn.microsoft.com/en-us/dotnet/standard/parallel-programming/potential-pitfalls-in-data-and-task-parallelism | done | D14.md (18 findings): Unity mixes corefx 2.x/refsource/CoreRT threading code; SpinWait pause only on Mono x64, IL2CPP cctor wait polls Sleep(1), Parallel.For allocates, ConcurrentQueue/Dictionary/BlockingCollection costs |
| D16 | Thread-safe collections | https://learn.microsoft.com/en-us/dotnet/standard/collections/thread-safe/ | done | D14.md (18 findings): Unity mixes corefx 2.x/refsource/CoreRT threading code; SpinWait pause only on Mono x64, IL2CPP cctor wait polls Sleep(1), Parallel.For allocates, ConcurrentQueue/Dictionary/BlockingCollection costs |
| D17 | .NET native interoperability best practices | https://learn.microsoft.com/en-us/dotnet/standard/native-interop/best-practices | done | D17.md (14 findings): IL2CPP P/Invoke codegen probed; [Out] blittable arrays worse on IL2CPP, Ansi strings UTF-8 with 2 allocs, bool/char blittability differs, delegate marshalling per call, no GC transition on Unity Mono |
| D18 | Performance implications of default struct equality | https://devblogs.microsoft.com/premier-developer/performance-implications-of-default-struct-equality-in-c/ | done | D12.md (11 findings): no memcmp fast path for default struct equality in Mono/IL2CPP (field walk, XOR hash, NaN differs), EqualityComparer.Default fence on IL2CPP, Mono throw cost by depth, delegate trampolines |
| D19 | Understanding the cost of C# delegates | https://devblogs.microsoft.com/dotnet/understanding-the-cost-of-csharp-delegates/ | done | D12.md (11 findings): no memcmp fast path for default struct equality in Mono/IL2CPP (field walk, XOR hash, NaN differs), EqualityComparer.Default fence on IL2CPP, Mono throw cost by depth, delegate trampolines |
| D20 | .NET garbage collection fundamentals | https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals | done | D20.md (12 findings): Unity GC trigger formula, incremental sticky-mark partial cycles (19/20), IL2CPP ALL_INTERIOR_POINTERS, GC.Collect/GetTotalMemory/finalizer/WeakReference costs, dotnet-* tools unusable, ETW on Windows Mono |
| D21 | .NET performance and diagnostics | https://learn.microsoft.com/en-us/dotnet/core/diagnostics/ | done | D20.md (12 findings): Unity GC trigger formula, incremental sticky-mark partial cycles (19/20), IL2CPP ALL_INTERIOR_POINTERS, GC.Collect/GetTotalMemory/finalizer/WeakReference costs, dotnet-* tools unusable, ETW on Windows Mono |

## E

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| E01 | Performance Improvements in .NET Core 2.1 | https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-core-2-1/ | done | E01.md (19 findings): Unity has 2.1 library code but no 2.1 JIT gains; Timer global lock, 2.0 CTS/async builder, ToLower/ToUpper and StringBuilder.Append(int) allocate, double.ToString via snprintf |
| E02 | Performance Improvements in .NET Core 3.0 | https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-core-3-0/ | done | E02.md (21 findings): Unity's corefx is a 2.1 snapshot, so 3.0 library gains absent (scalar span search, OrdinalIgnoreCase no ASCII path, QueueUserWorkItem allocs); manual rules: fused range check, SWAR, shift-mask bitsets |
| E03 | Performance Improvements in .NET 5 | https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-5/ | done | E03.md (22 findings): .NET 5 library changes all absent in Unity; Regex interpreted on both backends (corrects C12-F11), IL2CPP variant-interface casts uncached, Span.Sort and other APIs missing |
| E04 | Performance Improvements in .NET 6 | https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-6/ | done | E04.md (29 findings): .NET 6 gains absent in 6.6; Random Knuth int[56] virtual, Array.Fill checked loop (use Span.Fill), Stream.ReadByte/WriteByte allocate byte[1], new T() reflective, sealed casts one compare, C# 9 interpolation boxes via string.Format |
| E05 | Performance Improvements in .NET 7 | https://devblogs.microsoft.com/dotnet/performance_improvements_in_net_7/ | done | E05.md (17 findings): all .NET 7 gains absent in 6.6; span IndexOf Ordinal allocates 2 strings, nullable-enum comparer boxes, old double.Parse, RWLockSlim/SpinWait Sleep(1), Dictionary %, Mono md-array bounds calls |
| E06 | Performance Improvements in .NET 8 | https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-8/ | done | E06.md (14 findings): no .NET 8 gains in 6.6; SearchValues/CollectionsMarshal/Ascii etc. missing; Task.FromResult allocates; int.ToString/Enum.ToString allocate; List empty enumerator boxed; System.IO.Hashing no SIMD, Collections xxHash3 in Burst |
| E07 | Performance Improvements in .NET 9 | https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-9/ | done | E07.md (33 findings): .NET 9 gains absent; Mono x64 float-to-unsigned and float % are icalls, no csel on ARM64, 64-bit const division not reduced, MemoryMarshal.Write splits to byte stores on Mono, keep Volatile in lazy init (IL2CPP), Lock -> lock/SpinLock/Spinner |
| E08 | Performance Improvements in .NET 10 | https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-10/ | done | E08.md (21 findings): .NET 10 gains absent; escape analysis/deabstraction gaps as manual rules; streams (BufferedStream, Deflate via zlib wrapper), Stopwatch.StartNew allocates, Type.Name allocs, IncrementalHash span copies, decimal GetBits allocates |
| E09 | Performance Improvements in .NET 11 | https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-11/ | done | E09.md (15 findings): post exists (2026-09-15); no .NET 11 gains in 6.6; generic enum Equals boxes (UnsafeUtility.EnumEquals instead), span[start..] lowers to Slice(start, Length-start), Collections Sort<T,U> struct comparer, Task.WaitAsync missing |
| E10 | Stephen Toub's complete article archive | https://devblogs.microsoft.com/dotnet/author/toub/ | done | E10.md (5 findings + triage of 383 posts, 133 new perf posts rated): async ValueTask allocates like Task once it suspends; main-thread await allocates SyncContext continuation; MRVTSC Tuple per completion with captured context; WhenAny loop O(n^2) |
| E11 | .NET Blog performance category | https://devblogs.microsoft.com/dotnet/category/performance/ | done | E10.md (5 findings + triage of 383 posts, 133 new perf posts rated): async ValueTask allocates like Task once it suspends; main-thread await allocates SyncContext continuation; MRVTSC Tuple per completion with captured context; WhenAny loop O(n^2) |
| E12 | .NET Blog performance tag | https://devblogs.microsoft.com/dotnet/tag/performance/ | done | E10.md (5 findings + triage of 383 posts, 133 new perf posts rated): async ValueTask allocates like Task once it suspends; main-thread await allocates SyncContext continuation; MRVTSC Tuple per completion with captured context; WhenAny loop O(n^2) |
| E13 | .NET performance article collection | https://devblogs.microsoft.com/dotnet/tag/dotnetperf/ | done | E10.md (5 findings + triage of 383 posts, 133 new perf posts rated): async ValueTask allocates like Task once it suspends; main-thread await allocates SyncContext continuation; MRVTSC Tuple per completion with captured context; WhenAny loop O(n^2) |

## F

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| F01 | System.Private.CoreLib | https://github.com/dotnet/runtime/tree/main/src/libraries/System.Private.CoreLib | done | F01.md done (8 findings, Mono + IL2CPP Release/Master standalone runtime timings): BinarySearch paths; Comparer<TEnum>.Default boxes; Sorted* enumerators allocate; Dictionary throws on Remove/overwrite in foreach, Clear O(capacity); List<T> Clear O(1) for unmanaged, front RemoveAt/Insert fixed Array.Copy cost, int[1016] 4 KB Mono vs 8 KB IL2CPP; HashCode.Combine never inlined on Mono, one-multiply hash 20-25% faster lookups; struct-comparer quicksort 1.5-3x vs Array.Sort (IL2CPP Release only with operators: cross-file calls), Array/List.Sort without cached Comparison allocate 126-146 B. Not timed: ARM64 |
| F02 | .NET class libraries | https://github.com/dotnet/runtime/tree/main/src/libraries | done | F02.md done (12 findings, re-timed on x64 win64 player Mono EmbedRuntime; first run was 32-bit x86): OrdinalIgnoreCase; ordinal equality via ReadUnaligned byte copies; managed collation; StringBuilder; ValueStringBuilder shape; float/double formatting 0.4-1.2 us, R not round-trip (use G17/G9), uint fixed-point 11-15x cheaper than F2; double.Parse 1 ulp off ~70/1M; UTF-8 GetBytes/GetString two-pass; math.lzcnt/tzcnt match tables on x64; MathF and Math.Abs(float) icalls 10-17 ns under -O=-float32; BinaryPrimitives 16-18 ns per read (10-15x Unsafe.As). Not timed: IL2CPP, ARM64 |
| F03 | Runtime pull requests | https://github.com/dotnet/runtime/pulls | done | F03.md done (10 findings + triage): Mono sealed override never devirtualized; throw helper needs AggressiveInlining; boxed interface call on struct; Math icall wrapper; Array.Copy vs memmove; shared generics: T-dependent data is a call per use, is T one-entry cache ~70 ns on mixed types (#64129/#96946 absent); span.IndexOfAny quadratic (4.2 s vs 1 ms), returns 0 on empty values; string.GetHashCode stops at first NUL; Dictionary/HashSet.Clear zero reference-free entries; StringBuilder indexer 78 ns/char on 1M chars, no GetChunks. Triage: 3264 unlabelled merged PRs and 333 open issues searched |
| F04 | Runtime issues | https://github.com/dotnet/runtime/issues | done | F03.md done (10 findings + triage): Mono sealed override never devirtualized; throw helper needs AggressiveInlining; boxed interface call on struct; Math icall wrapper; Array.Copy vs memmove; shared generics: T-dependent data is a call per use, is T one-entry cache ~70 ns on mixed types (#64129/#96946 absent); span.IndexOfAny quadratic (4.2 s vs 1 ms), returns 0 on empty values; string.GetHashCode stops at first NUL; Dictionary/HashSet.Clear zero reference-free entries; StringBuilder indexer 78 ns/char on 1M chars, no GetChunks. Triage: 3264 unlabelled merged PRs and 333 open issues searched |
| F05 | CoreCLR JIT source | https://github.com/dotnet/runtime/tree/main/src/coreclr/jit | done | F05.md done (12 findings): Mono sealed receiver not devirtualized (corrects A07-F08); typeof(T)==typeof(X) folds on Mono (== and !(==), enums unshared), Burst (==, !=, enums; (int)(object)v is BC1020 even in dead branch, use UnsafeUtility.As), IL2CPP specialized bodies but not enum-shared or OptimizeSize full sharing; EqualityComparer.Default, bounds checks, no struct promotion, inlining limits on Mono. Gap: ARM64 Mono not runnable (E1) |
| F06 | Mono implementation in modern .NET | https://github.com/dotnet/runtime/tree/main/src/mono | done | F05.md done (12 findings): Mono sealed receiver not devirtualized (corrects A07-F08); typeof(T)==typeof(X) folds on Mono (== and !(==), enums unshared), Burst (==, !=, enums; (int)(object)v is BC1020 even in dead branch, use UnsafeUtility.As), IL2CPP specialized bodies but not enum-shared or OptimizeSize full sharing; EqualityComparer.Default, bounds checks, no struct promotion, inlining limits on Mono. Gap: ARM64 Mono not runnable (E1) |
| F07 | .NET Framework Reference Source | https://github.com/microsoft/referencesource | done | F07.md done (9 findings): IL2CPP Volatile/Interlocked mapping; Boehm lock and hash behaviour; main thread ExecutionContext.Capture 672 B, new Task 816 B, Register+Dispose 720 B (real UnitySynchronizationContext); TaskCompletionSource ctors copy context (848 vs 104 B); async Task suspend+await 480 B, Awaitable 0 B (104 never awaited, 128 LogExceptionsAndForget), sync-complete Awaitable ~400 ns vs 50-100 ns Task/ValueTask; UnitySynchronizationContext drains with RemoveAt(0), quadratic (16384 posts ~0.3 s), lists never shrink; AsyncLocal dictionary copy; Lazy<T> 72 B; IL2CPP Task 80 B. Open: IL2CPP/player timings, 32-bit sizes |
| F08 | .NET CoreFX historical class library repository | https://github.com/dotnet/corefx | done | F01.md done (8 findings, Mono + IL2CPP Release/Master standalone runtime timings): BinarySearch paths; Comparer<TEnum>.Default boxes; Sorted* enumerators allocate; Dictionary throws on Remove/overwrite in foreach, Clear O(capacity); List<T> Clear O(1) for unmanaged, front RemoveAt/Insert fixed Array.Copy cost, int[1016] 4 KB Mono vs 8 KB IL2CPP; HashCode.Combine never inlined on Mono, one-multiply hash 20-25% faster lookups; struct-comparer quicksort 1.5-3x vs Array.Sort (IL2CPP Release only with operators: cross-file calls), Array/List.Sort without cached Comparison allocate 126-146 B. Not timed: ARM64 |
| F09 | Original Mono repository | https://github.com/mono/mono | done | F10.md (4 findings): unity-6000.6-mbe head 2afa1186 (corefx 5b4edb9b, corert 11136ad5, bdwgc adbb5d9f); mini intrinsic table = upstream non-netcore non-LLVM; source map of every section F type; Unity patches (legacy non-randomized string hash, no this-null-check for inlined struct methods, Thread.VolatileWrite full fence, SequenceEqual no vector path); corrects A11-F07, E03-F03, E01-F16 |
| F10 | Unity Mono fork — verify availability and relevant revision | https://github.com/Unity-Technologies/mono | done | F10.md (4 findings): unity-6000.6-mbe head 2afa1186 (corefx 5b4edb9b, corert 11136ad5, bdwgc adbb5d9f); mini intrinsic table = upstream non-netcore non-LLVM; source map of every section F type; Unity patches (legacy non-randomized string hash, no this-null-check for inlined struct methods, Thread.VolatileWrite full fence, SequenceEqual no vector path); corrects A11-F07, E03-F03, E01-F16 |
| F11 | Mono performance tips | https://www.mono-project.com/docs/advanced/performance-tips/ | done | F11.md done (8 findings): Mono tips checked vs Unity fork; normal exit from try/finally calls finally as subroutine plus pending-abort check (x64, ARM64 source); preemptive suspend, no safepoint polls; Boehm thread-local alloc off in every configure build (extends C11-F02); -diag-mono-log-level/areas and MONO_* env vars for tracing (not run); String.Format advice outdated; no loadable profiler modules ship; icall wrapper ~2.2x trivial call (historical ARMv7) |
| F12 | Mono runtime overview | https://www.mono-project.com/docs/advanced/runtime/ | done | F11.md done (8 findings): Mono tips checked vs Unity fork; normal exit from try/finally calls finally as subroutine plus pending-abort check (x64, ARM64 source); preemptive suspend, no safepoint polls; Boehm thread-local alloc off in every configure build (extends C11-F02); -diag-mono-log-level/areas and MONO_* env vars for tracing (not run); String.Format advice outdated; no loadable profiler modules ship; icall wrapper ~2.2x trivial call (historical ARMv7) |
| F13 | Mono runtime technical documentation | https://www.mono-project.com/docs/advanced/runtime/docs/ | done | F11.md done (8 findings): Mono tips checked vs Unity fork; normal exit from try/finally calls finally as subroutine plus pending-abort check (x64, ARM64 source); preemptive suspend, no safepoint polls; Boehm thread-local alloc off in every configure build (extends C11-F02); -diag-mono-log-level/areas and MONO_* env vars for tracing (not run); String.Format advice outdated; no loadable profiler modules ship; icall wrapper ~2.2x trivial call (historical ARMv7) |

## G

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| G01 | Complete software optimization resource collection | https://www.agner.org/optimize/ | done | G02.md (10 findings): Agner C++ advice vs Burst 2.0.0 asm (Win SSE4/AVX2, Linux x64, ARMv8A, ARMv7A): Burst internal calls vectorcall/fastcc, float4x4 by value copied 64 B per call (use in); v128 by value at entry BC1064; uint/float and long/double conversion costs on x86; ARMv7 integer division is a runtime call; float/double mixing; MXCSR needs Sse2 guard, no FPCR; branch rewrites already done; constant inner loop blocks outer vectorization. G01 triage only |
| G02 | Optimizing software in C++ | https://www.agner.org/optimize/optimizing_cpp.pdf | done | G02.md (10 findings): Agner C++ advice vs Burst 2.0.0 asm (Win SSE4/AVX2, Linux x64, ARMv8A, ARMv7A): Burst internal calls vectorcall/fastcc, float4x4 by value copied 64 B per call (use in); v128 by value at entry BC1064; uint/float and long/double conversion costs on x86; ARMv7 integer division is a runtime call; float/double mixing; MXCSR needs Sse2 guard, no FPCR; branch rewrites already done; constant inner loop blocks outer vectorization. G01 triage only |
| G03 | Optimizing subroutines in assembly language | https://www.agner.org/optimize/optimizing_assembly.pdf | done | G07.md (12 findings): Intel manuals and SDM vs Burst 2.0.0 probes: mm256_stream_* lowers to 4x movnti per 32 bytes (128-bit stream gives movntps); explicit mm256_zeroupper forces xmm6-15 save on Win64 (auto vzeroupper suffices); Prefetch Moderate=prefetcht1, write hint dropped; Volatile.Write+Read are plain movs; 16-byte atomicity only for movaps-class (float4/v128 can tear); split-lock Interlocked; Golden Cove SSE/AVX mix assist; Crestmont gathers and GDS mitigation. Gaps: G09 link list triaged only, G08 data XML 403 |
| G04 | CPU microarchitecture | https://www.agner.org/optimize/microarchitecture.pdf | done | G04.md (12 findings, x86 only): branch prediction, store forwarding (Burst non-inlined 24-byte struct return 4+16+4 store vs 16+8 reload fails), memory renaming vs Mono float locals, subnormals, uop cache and unrolling, AVX warm-up and vzeroupper before calls, 4K aliasing, FP add latency and accumulators (Default float mode keeps one scalar chain, Fast 4 FMA accumulators), div/sqrt, pdep/pext, gathers, masked stores, hybrid/SMT, Jaguar |
| G05 | Instruction latency and throughput tables | https://www.agner.org/optimize/instruction_tables.pdf | done | G04.md (12 findings, x86 only): branch prediction, store forwarding (Burst non-inlined 24-byte struct return 4+16+4 store vs 16+8 reload fails), memory renaming vs Mono float locals, subnormals, uop cache and unrolling, AVX warm-up and vzeroupper before calls, 4K aliasing, FP add latency and accumulators (Default float mode keeps one scalar chain, Fast 4 FMA accumulators), div/sqrt, pdep/pext, gathers, masked stores, hybrid/SMT, Jaguar |
| G06 | Calling conventions | https://www.agner.org/optimize/calling_conventions.pdf | done | G02.md (10 findings): Agner C++ advice vs Burst 2.0.0 asm (Win SSE4/AVX2, Linux x64, ARMv8A, ARMv7A): Burst internal calls vectorcall/fastcc, float4x4 by value copied 64 B per call (use in); v128 by value at entry BC1064; uint/float and long/double conversion costs on x86; ARMv7 integer division is a runtime call; float/double mixing; MXCSR needs Sse2 guard, no FPCR; branch rewrites already done; constant inner loop blocks outer vectorization. G01 triage only |
| G07 | Intel architecture optimization manuals | https://www.intel.com/content/www/us/en/developer/articles/technical/intel64-and-ia32-architectures-optimization.html | done | G07.md (12 findings): Intel manuals and SDM vs Burst 2.0.0 probes: mm256_stream_* lowers to 4x movnti per 32 bytes (128-bit stream gives movntps); explicit mm256_zeroupper forces xmm6-15 save on Win64 (auto vzeroupper suffices); Prefetch Moderate=prefetcht1, write hint dropped; Volatile.Write+Read are plain movs; 16-byte atomicity only for movaps-class (float4/v128 can tear); split-lock Interlocked; Golden Cove SSE/AVX mix assist; Crestmont gathers and GDS mitigation. Gaps: G09 link list triaged only, G08 data XML 403 |
| G08 | Intel Intrinsics Guide | https://www.intel.com/content/www/us/en/docs/intrinsics-guide/index.html | done | G07.md (12 findings): Intel manuals and SDM vs Burst 2.0.0 probes: mm256_stream_* lowers to 4x movnti per 32 bytes (128-bit stream gives movntps); explicit mm256_zeroupper forces xmm6-15 save on Win64 (auto vzeroupper suffices); Prefetch Moderate=prefetcht1, write hint dropped; Volatile.Write+Read are plain movs; 16-byte atomicity only for movaps-class (float4/v128 can tear); split-lock Interlocked; Golden Cove SSE/AVX mix assist; Crestmont gathers and GDS mitigation. Gaps: G09 link list triaged only, G08 data XML 403 |
| G09 | Intel performance analysis papers | https://www.intel.com/content/www/us/en/developer/articles/guide/processor-specific-performance-analysis-papers.html | done | G07.md (12 findings): Intel manuals and SDM vs Burst 2.0.0 probes: mm256_stream_* lowers to 4x movnti per 32 bytes (128-bit stream gives movntps); explicit mm256_zeroupper forces xmm6-15 save on Win64 (auto vzeroupper suffices); Prefetch Moderate=prefetcht1, write hint dropped; Volatile.Write+Read are plain movs; 16-byte atomicity only for movaps-class (float4/v128 can tear); split-lock Interlocked; Golden Cove SSE/AVX mix assist; Crestmont gathers and GDS mitigation. Gaps: G09 link list triaged only, G08 data XML 403 |
| G10 | Intel software developer manuals | https://www.intel.com/content/www/us/en/developer/articles/technical/intel-sdm.html | done | G07.md (12 findings): Intel manuals and SDM vs Burst 2.0.0 probes: mm256_stream_* lowers to 4x movnti per 32 bytes (128-bit stream gives movntps); explicit mm256_zeroupper forces xmm6-15 save on Win64 (auto vzeroupper suffices); Prefetch Moderate=prefetcht1, write hint dropped; Volatile.Write+Read are plain movs; 16-byte atomicity only for movaps-class (float4/v128 can tear); split-lock Interlocked; Golden Cove SSE/AVX mix assist; Crestmont gathers and GDS mitigation. Gaps: G09 link list triaged only, G08 data XML 403 |
| G11 | AMD technical documentation | https://docs.amd.com/ | done | G11.md (18 findings): Zen 1-5 costs for Burst x86: PDEP/PEXT microcoded before Zen 3 (Burst AVX2 cannot detect), vpmaskmovd stores ~12 cyc Zen 1-4 (use select-store), SLEEF sin gathers, vpermps microcoded Zen 2/3, Zen 1 128-bit halves, no AVX-512 target in Burst 2.0.0; Zen 4 guide 57647 not retrievable |
| G12 | AMD Developer resources | https://www.amd.com/en/developer.html | done | G11.md (18 findings): Zen 1-5 costs for Burst x86: PDEP/PEXT microcoded before Zen 3 (Burst AVX2 cannot detect), vpmaskmovd stores ~12 cyc Zen 1-4 (use select-store), SLEEF sin gathers, vpermps microcoded Zen 2/3, Zen 1 128-bit halves, no AVX-512 target in Burst 2.0.0; Zen 4 guide 57647 not retrievable |
| G13 | AMD Family 19h Software Optimization Guide | https://docs.amd.com/v/u/en-US/56665 | done | G11.md (18 findings): Zen 1-5 costs for Burst x86: PDEP/PEXT microcoded before Zen 3 (Burst AVX2 cannot detect), vpmaskmovd stores ~12 cyc Zen 1-4 (use select-store), SLEEF sin gathers, vpermps microcoded Zen 2/3, Zen 1 128-bit halves, no AVX-512 target in Burst 2.0.0; Zen 4 guide 57647 not retrievable |
| G14 | Arm Developer documentation | https://developer.arm.com/documentation | done | G14.md done (10 findings): Burst Arm.Neon 2347/3031 ACLE intrinsics; extension intrinsics BC1200 on ARMV8A; macOS Apple-silicon slice hard-coded ARMV8A_AARCH64_HALFFP (dot, CRC, RDM, FP16 true, ldaddal atomics), iOS/tvOS/visionOS/Win ARM64 fixed ARMV8A_AARCH64; Neon FP16 vector intrinsics never compile in Burst 2.0.0 (f16 lookup in forwarding-shim Unity.Burst assembly fails, BC0102); per-core numbers from LLVM 21 models. Gaps: Apple guide gated (agreement not accepted), Arm SOG PDFs 404 |
| G15 | Arm SIMD optimization resources | https://developer.arm.com/servers-and-cloud-computing/arm-simd | done | G14.md done (10 findings): Burst Arm.Neon 2347/3031 ACLE intrinsics; extension intrinsics BC1200 on ARMV8A; macOS Apple-silicon slice hard-coded ARMV8A_AARCH64_HALFFP (dot, CRC, RDM, FP16 true, ldaddal atomics), iOS/tvOS/visionOS/Win ARM64 fixed ARMV8A_AARCH64; Neon FP16 vector intrinsics never compile in Burst 2.0.0 (f16 lookup in forwarding-shim Unity.Burst assembly fails, BC0102); per-core numbers from LLVM 21 models. Gaps: Apple guide gated (agreement not accepted), Arm SOG PDFs 404 |
| G16 | Arm intrinsics reference | https://developer.arm.com/architectures/instruction-sets/intrinsics | done | G14.md done (10 findings): Burst Arm.Neon 2347/3031 ACLE intrinsics; extension intrinsics BC1200 on ARMV8A; macOS Apple-silicon slice hard-coded ARMV8A_AARCH64_HALFFP (dot, CRC, RDM, FP16 true, ldaddal atomics), iOS/tvOS/visionOS/Win ARM64 fixed ARMV8A_AARCH64; Neon FP16 vector intrinsics never compile in Burst 2.0.0 (f16 lookup in forwarding-shim Unity.Burst assembly fails, BC0102); per-core numbers from LLVM 21 models. Gaps: Apple guide gated (agreement not accepted), Arm SOG PDFs 404 |
| G17 | Arm C Language Extensions | https://arm-software.github.io/acle/ | done | G14.md done (10 findings): Burst Arm.Neon 2347/3031 ACLE intrinsics; extension intrinsics BC1200 on ARMV8A; macOS Apple-silicon slice hard-coded ARMV8A_AARCH64_HALFFP (dot, CRC, RDM, FP16 true, ldaddal atomics), iOS/tvOS/visionOS/Win ARM64 fixed ARMV8A_AARCH64; Neon FP16 vector intrinsics never compile in Burst 2.0.0 (f16 lookup in forwarding-shim Unity.Burst assembly fails, BC0102); per-core numbers from LLVM 21 models. Gaps: Apple guide gated (agreement not accepted), Arm SOG PDFs 404 |
| G18 | Arm Learning Paths | https://learn.arm.com/ | done | G14.md done (10 findings): Burst Arm.Neon 2347/3031 ACLE intrinsics; extension intrinsics BC1200 on ARMV8A; macOS Apple-silicon slice hard-coded ARMV8A_AARCH64_HALFFP (dot, CRC, RDM, FP16 true, ldaddal atomics), iOS/tvOS/visionOS/Win ARM64 fixed ARMV8A_AARCH64; Neon FP16 vector intrinsics never compile in Burst 2.0.0 (f16 lookup in forwarding-shim Unity.Burst assembly fails, BC0102); per-core numbers from LLVM 21 models. Gaps: Apple guide gated (agreement not accepted), Arm SOG PDFs 404 |
| G19 | Porting architecture-specific intrinsics | https://learn.arm.com/learning-paths/cross-platform/intrinsics/ | done | G14.md done (10 findings): Burst Arm.Neon 2347/3031 ACLE intrinsics; extension intrinsics BC1200 on ARMV8A; macOS Apple-silicon slice hard-coded ARMV8A_AARCH64_HALFFP (dot, CRC, RDM, FP16 true, ldaddal atomics), iOS/tvOS/visionOS/Win ARM64 fixed ARMV8A_AARCH64; Neon FP16 vector intrinsics never compile in Burst 2.0.0 (f16 lookup in forwarding-shim Unity.Burst assembly fails, BC0102); per-core numbers from LLVM 21 models. Gaps: Apple guide gated (agreement not accepted), Arm SOG PDFs 404 |
| G20 | uops.info | https://uops.info/ | done | G04.md (12 findings, x86 only): branch prediction, store forwarding (Burst non-inlined 24-byte struct return 4+16+4 store vs 16+8 reload fails), memory renaming vs Mono float locals, subnormals, uop cache and unrolling, AVX warm-up and vzeroupper before calls, 4K aliasing, FP add latency and accumulators (Default float mode keeps one scalar chain, Fast 4 FMA accumulators), div/sqrt, pdep/pext, gathers, masked stores, hybrid/SMT, Jaguar |
| G21 | Instruction performance tables | https://uops.info/table.html | done | G04.md (12 findings, x86 only): branch prediction, store forwarding (Burst non-inlined 24-byte struct return 4+16+4 store vs 16+8 reload fails), memory renaming vs Mono float locals, subnormals, uop cache and unrolling, AVX warm-up and vzeroupper before calls, 4K aliasing, FP add latency and accumulators (Default float mode keeps one scalar chain, Fast 4 FMA accumulators), div/sqrt, pdep/pext, gathers, masked stores, hybrid/SMT, Jaguar |
| G22 | Felix Cloutier x86 instruction reference | https://www.felixcloutier.com/x86/ | done | G07.md (12 findings): Intel manuals and SDM vs Burst 2.0.0 probes: mm256_stream_* lowers to 4x movnti per 32 bytes (128-bit stream gives movntps); explicit mm256_zeroupper forces xmm6-15 save on Win64 (auto vzeroupper suffices); Prefetch Moderate=prefetcht1, write hint dropped; Volatile.Write+Read are plain movs; 16-byte atomicity only for movaps-class (float4/v128 can tear); split-lock Interlocked; Golden Cove SSE/AVX mix assist; Crestmont gathers and GDS mitigation. Gaps: G09 link list triaged only, G08 data XML 403 |
| G23 | SIMD instruction reference | https://simd.dev/ | done | G14.md done (10 findings): Burst Arm.Neon 2347/3031 ACLE intrinsics; extension intrinsics BC1200 on ARMV8A; macOS Apple-silicon slice hard-coded ARMV8A_AARCH64_HALFFP (dot, CRC, RDM, FP16 true, ldaddal atomics), iOS/tvOS/visionOS/Win ARM64 fixed ARMV8A_AARCH64; Neon FP16 vector intrinsics never compile in Burst 2.0.0 (f16 lookup in forwarding-shim Unity.Burst assembly fails, BC0102); per-core numbers from LLVM 21 models. Gaps: Apple guide gated (agreement not accepted), Arm SOG PDFs 404 |
| G24 | Apple Silicon CPU Optimization Guide v5 (Apple developer download, Mark's copy) | none (Apple developer download, account plus agreement; read from Mark's copy) | done | G24.md done (19 findings, E1, own words per Decision "Apple guide"): core classes, no SMT, cluster-shared caches and slow cross-cluster sharing; dynamic work partitioning (about 3x items per core); no spin-waits; 128 B coherence vs 64 B L1D lines; 16 KB pages; unaligned stores across 16 B cost; multi-store forwarding and dependence prediction; pointer-chase fast path; no branch-target padding; branch vs select; integer and FP divide, sqrt, FMA, GPR-vector moves; prefetch and non-temporal stores; weak ordering, LSE vs exclusive atomics; SME from M4/A18, no SVE; FPCR cost. Closes the G14 gap |

## H

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| H01 | LLVM documentation | https://llvm.org/docs/ | done | H01.md done (15 findings): IL2CPP flags per platform (Android Release -Os, Master -O2+LTO; clang -fno-strict-aliasing/-fwrapv; Windows /Ox); Android -target-cpu generic (A510 in-order model), Armv8.0 outline atomics plus dmb for every Interlocked, A53 erratum NOPs; Linux x64 SSE2 baseline; throw paths stay in function after ret (same-class throw helper 25 vs 42 instr, cross-assembly needs full LTO); inline threshold 337 at -O2, 75 at -Os, per-.cpp unit; -Os 9% smaller than -O2, -O3 +11.8%. Unobserved: Web flags in a real build, editor default Android LTO mode |
| H02 | LLVM automatic vectorization | https://llvm.org/docs/Vectorizers.html | done | H02.md (13 findings): LLVM 21 loop and SLP vectorizers as Burst applies them (llvmorg-21.1.8; bcl probes X64_SSE4/AVX2/ARMV8A): interleave 2/4, epilogue only VF*IC>=16, no masked tails; conditional stores/loads; early exit only over constant stackalloc; reductions incl. FloatMode.Fast min/max not vectorized; i+=2 and while(p<end) never vectorize; float3 AoS rejected; ARM ordered float sum; IL2CPP NDK clang 18 gaps |
| H03 | LLVM optimization passes | https://llvm.org/docs/Passes.html | done | H03.md (17 findings): Burst 2.0.0 (LLVM 21.1.3) = stock O3: unswitching, full unroll to ~56 iter, no partial/runtime unroll, no fusion/interchange/distribution/hot-cold; inline ~95 IR instr, AggressiveInlining not transitive; deletes side-effect-free possibly infinite loops (plain spin-wait vanishes); stepped loops need Hint.Assume/AssumeRange; no dereferenceable blocks hoisting; align 1 everywhere; a/b bare sdiv even with safety checks |
| H04 | LLVM language reference | https://llvm.org/docs/LangRef.html | done | H03.md (17 findings): Burst 2.0.0 (LLVM 21.1.3) = stock O3: unswitching, full unroll to ~56 iter, no partial/runtime unroll, no fusion/interchange/distribution/hot-cold; inline ~95 IR instr, AggressiveInlining not transitive; deletes side-effect-free possibly infinite loops (plain spin-wait vanishes); stepped loops need Hint.Assume/AssumeRange; no dereferenceable blocks hoisting; align 1 everywhere; a/b bare sdiv even with safety checks |
| H05 | LLVM machine code analyzer | https://llvm.org/docs/CommandGuide/llvm-mca.html | done | H05.md (17 findings): llvm-mca valid on hand-cut Burst asm loops (L1-resident only; markers needed; X64_SSE4=x86-64-v2, AVX2=x86-64-v3; Apple cores use 2013 Cyclone model); llc 21.1.0 reproduces Burst asm from IROptimized; Compiler Explorer .NET Mono is dotnet/runtime Mono 10, not Unity's; SharpLab Roslyn 4.12 with .NET 9 refs (lowering differs from Unity); workflows per backend (MONO_VERBOSE_METHOD, il2cppOutput, bcl --dump). Licenses Apache-2.0 LLVM exc., BSD-2 |
| H06 | LLVM source code | https://github.com/llvm/llvm-project | done | H01.md done (15 findings): IL2CPP flags per platform (Android Release -Os, Master -O2+LTO; clang -fno-strict-aliasing/-fwrapv; Windows /Ox); Android -target-cpu generic (A510 in-order model), Armv8.0 outline atomics plus dmb for every Interlocked, A53 erratum NOPs; Linux x64 SSE2 baseline; throw paths stay in function after ret (same-class throw helper 25 vs 42 instr, cross-assembly needs full LTO); inline threshold 337 at -O2, 75 at -Os, per-.cpp unit; -Os 9% smaller than -O2, -O3 +11.8%. Unobserved: Web flags in a real build, editor default Android LTO mode |
| H07 | LLVM loop vectorizer implementation | https://github.com/llvm/llvm-project/tree/main/llvm/lib/Transforms/Vectorize | done | H02.md (13 findings): LLVM 21 loop and SLP vectorizers as Burst applies them (llvmorg-21.1.8; bcl probes X64_SSE4/AVX2/ARMV8A): interleave 2/4, epilogue only VF*IC>=16, no masked tails; conditional stores/loads; early exit only over constant stackalloc; reductions incl. FloatMode.Fast min/max not vectorized; i+=2 and while(p<end) never vectorize; float3 AoS rejected; ARM ordered float sum; IL2CPP NDK clang 18 gaps |
| H08 | Clang documentation | https://clang.llvm.org/docs/ | done | H01.md done (15 findings): IL2CPP flags per platform (Android Release -Os, Master -O2+LTO; clang -fno-strict-aliasing/-fwrapv; Windows /Ox); Android -target-cpu generic (A510 in-order model), Armv8.0 outline atomics plus dmb for every Interlocked, A53 erratum NOPs; Linux x64 SSE2 baseline; throw paths stay in function after ret (same-class throw helper 25 vs 42 instr, cross-assembly needs full LTO); inline threshold 337 at -O2, 75 at -Os, per-.cpp unit; -Os 9% smaller than -O2, -O3 +11.8%. Unobserved: Web flags in a real build, editor default Android LTO mode |
| H09 | Clang optimization diagnostics | https://clang.llvm.org/docs/UsersManual.html | done | H01.md done (15 findings): IL2CPP flags per platform (Android Release -Os, Master -O2+LTO; clang -fno-strict-aliasing/-fwrapv; Windows /Ox); Android -target-cpu generic (A510 in-order model), Armv8.0 outline atomics plus dmb for every Interlocked, A53 erratum NOPs; Linux x64 SSE2 baseline; throw paths stay in function after ret (same-class throw helper 25 vs 42 instr, cross-assembly needs full LTO); inline threshold 337 at -O2, 75 at -Os, per-.cpp unit; -Os 9% smaller than -O2, -O3 +11.8%. Unobserved: Web flags in a real build, editor default Android LTO mode |
| H10 | GCC optimization options | https://gcc.gnu.org/onlinedocs/gcc/Optimize-Options.html | done | H01.md done (15 findings): IL2CPP flags per platform (Android Release -Os, Master -O2+LTO; clang -fno-strict-aliasing/-fwrapv; Windows /Ox); Android -target-cpu generic (A510 in-order model), Armv8.0 outline atomics plus dmb for every Interlocked, A53 erratum NOPs; Linux x64 SSE2 baseline; throw paths stay in function after ret (same-class throw helper 25 vs 42 instr, cross-assembly needs full LTO); inline threshold 337 at -O2, 75 at -Os, per-.cpp unit; -Os 9% smaller than -O2, -O3 +11.8%. Unobserved: Web flags in a real build, editor default Android LTO mode |
| H11 | Compiler Explorer | https://godbolt.org/ | done | H05.md (17 findings): llvm-mca valid on hand-cut Burst asm loops (L1-resident only; markers needed; X64_SSE4=x86-64-v2, AVX2=x86-64-v3; Apple cores use 2013 Cyclone model); llc 21.1.0 reproduces Burst asm from IROptimized; Compiler Explorer .NET Mono is dotnet/runtime Mono 10, not Unity's; SharpLab Roslyn 4.12 with .NET 9 refs (lowering differs from Unity); workflows per backend (MONO_VERBOSE_METHOD, il2cppOutput, bcl --dump). Licenses Apache-2.0 LLVM exc., BSD-2 |
| H12 | Compiler Explorer repository | https://github.com/compiler-explorer/compiler-explorer | done | H05.md (17 findings): llvm-mca valid on hand-cut Burst asm loops (L1-resident only; markers needed; X64_SSE4=x86-64-v2, AVX2=x86-64-v3; Apple cores use 2013 Cyclone model); llc 21.1.0 reproduces Burst asm from IROptimized; Compiler Explorer .NET Mono is dotnet/runtime Mono 10, not Unity's; SharpLab Roslyn 4.12 with .NET 9 refs (lowering differs from Unity); workflows per backend (MONO_VERBOSE_METHOD, il2cppOutput, bcl --dump). Licenses Apache-2.0 LLVM exc., BSD-2 |
| H13 | SharpLab | https://sharplab.io/ | done | H05.md (17 findings): llvm-mca valid on hand-cut Burst asm loops (L1-resident only; markers needed; X64_SSE4=x86-64-v2, AVX2=x86-64-v3; Apple cores use 2013 Cyclone model); llc 21.1.0 reproduces Burst asm from IROptimized; Compiler Explorer .NET Mono is dotnet/runtime Mono 10, not Unity's; SharpLab Roslyn 4.12 with .NET 9 refs (lowering differs from Unity); workflows per backend (MONO_VERBOSE_METHOD, il2cppOutput, bcl --dump). Licenses Apache-2.0 LLVM exc., BSD-2 |
| H14 | SharpLab repository | https://github.com/ashmind/SharpLab | done | H05.md (17 findings): llvm-mca valid on hand-cut Burst asm loops (L1-resident only; markers needed; X64_SSE4=x86-64-v2, AVX2=x86-64-v3; Apple cores use 2013 Cyclone model); llc 21.1.0 reproduces Burst asm from IROptimized; Compiler Explorer .NET Mono is dotnet/runtime Mono 10, not Unity's; SharpLab Roslyn 4.12 with .NET 9 refs (lowering differs from Unity); workflows per backend (MONO_VERBOSE_METHOD, il2cppOutput, bcl --dump). Licenses Apache-2.0 LLVM exc., BSD-2 |

## I

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| I01 | High Performance Computing | https://en.algorithmica.org/hpc/ | done | I01.md (40 findings): SIMD, memory, data structures, case studies, pipelining, arithmetic, number theory; Burst asm X64_SSE4/AVX2/ARMV8A (Kahan survives Default but not FloatMode.Fast; pow(x,3f) Sleef call; ARM estimates 8-bit, never auto-used; Montgomery vectorizes, % runtime modulus does not); no license (describe only) |
| I02 | Data-Oriented Design — Richard Fabian | https://www.dataorienteddesign.com/ | done | I02.md (31 findings): DOD/GPP rules with managed (pointer-free struct arrays, Boehm) and Burst/Entities shapes; ObjectPool Get unbounded, maxSize caps inactive only, defaultCapacity creates nothing; NativeRingQueue full Enqueue silently drops without checks; SoA not always better without vectorization; dirty flag vs recompute trade-off. Licenses: book text none/CC BY-NC-ND (describe only), companion code MIT (adapt with notice) |
| I03 | Data Locality — Game Programming Patterns | https://gameprogrammingpatterns.com/data-locality.html | done | I02.md (31 findings): DOD/GPP rules with managed (pointer-free struct arrays, Boehm) and Burst/Entities shapes; ObjectPool Get unbounded, maxSize caps inactive only, defaultCapacity creates nothing; NativeRingQueue full Enqueue silently drops without checks; SoA not always better without vectorization; dirty flag vs recompute trade-off. Licenses: book text none/CC BY-NC-ND (describe only), companion code MIT (adapt with notice) |
| I04 | Object Pool — Game Programming Patterns | https://gameprogrammingpatterns.com/object-pool.html | done | I02.md (31 findings): DOD/GPP rules with managed (pointer-free struct arrays, Boehm) and Burst/Entities shapes; ObjectPool Get unbounded, maxSize caps inactive only, defaultCapacity creates nothing; NativeRingQueue full Enqueue silently drops without checks; SoA not always better without vectorization; dirty flag vs recompute trade-off. Licenses: book text none/CC BY-NC-ND (describe only), companion code MIT (adapt with notice) |
| I05 | Complete Game Programming Patterns book | https://gameprogrammingpatterns.com/ | done | I02.md (31 findings): DOD/GPP rules with managed (pointer-free struct arrays, Boehm) and Burst/Entities shapes; ObjectPool Get unbounded, maxSize caps inactive only, defaultCapacity creates nothing; NativeRingQueue full Enqueue silently drops without checks; SoA not always better without vectorization; dirty flag vs recompute trade-off. Licenses: book text none/CC BY-NC-ND (describe only), companion code MIT (adapt with notice) |
| I06 | Research blog | https://lemire.me/blog/ | done | I06.md (13 findings): fastmod, libdivide u32/u64/u16/s32, Burst no vector div, umul128, Mono % by const, fastrange, SWAR digits, set-bit decoding (math.tzcnt slow on Mono), RNG choice (Unity.Mathematics.Random xorshift32 fails BigCrush), Stream VByte; triage of ~80 posts, ~40 repos with licenses |
| I07 | Source code repositories | https://github.com/lemire | done | I06.md (13 findings): fastmod, libdivide u32/u64/u16/s32, Burst no vector div, umul128, Mono % by const, fastrange, SWAR digits, set-bit decoding (math.tzcnt slow on Mono), RNG choice (Unity.Mathematics.Random xorshift32 fails BigCrush), Stream VByte; triage of ~80 posts, ~40 repos with licenses |
| I08 | simdjson | https://github.com/simdjson/simdjson | done | I08.md (11 findings): simdjson techniques map to Burst 2.0.0 except carry-less multiply (none on either ISA; prefix XOR via shift/XOR cascade); nibble-table classify = pshufb/pcmpeqb/pmovmskb, ARM tbl; plain C# byte-to-bit loop not turned into movemask; tzcnt/blsr; UTF-8 lookup validator; SWAR 8-digit parse (v<<64 guard); FloatMode.Fast breaks Clinger fast path. Apache-2.0 or MIT, shapes adaptable with notice |
| I09 | Fast division using precomputed reciprocals | https://github.com/lemire/fastmod | done | I06.md (13 findings): fastmod, libdivide u32/u64/u16/s32, Burst no vector div, umul128, Mono % by const, fastrange, SWAR digits, set-bit decoding (math.tzcnt slow on Mono), RNG choice (Unity.Mathematics.Random xorshift32 fails BigCrush), Stream VByte; triage of ~80 posts, ~40 repos with licenses |
| I10 | Fast integer division | https://github.com/ridiculousfish/libdivide | done | I06.md (13 findings): fastmod, libdivide u32/u64/u16/s32, Burst no vector div, umul128, Mono % by const, fastrange, SWAR digits, set-bit decoding (math.tzcnt slow on Mono), RNG choice (Unity.Mathematics.Random xorshift32 fails BigCrush), Stream VByte; triage of ~80 posts, ~40 repos with licenses |
| I11 | Google Highway | https://github.com/google/highway | done | I11.md (13 findings): portable SIMD idioms mapped to Burst 2.0.0 (E4 asm X64_SSE2/SSE4/AVX2/ARMV8A): overlapping last vector tail, partial loads, compaction (math.compress branches on ARM; Neon tbl version), bitmask cost on ARM, cmin tree, SSE emulated ops, saturating shapes, no auto pshufb/tbl, transpose, no auto gather. Licenses permissive (Apache-2.0/BSD-3/MIT); xsimd partly read |
| I12 | Vector Class Library | https://github.com/vectorclass/version2 | done | I11.md (13 findings): portable SIMD idioms mapped to Burst 2.0.0 (E4 asm X64_SSE2/SSE4/AVX2/ARMV8A): overlapping last vector tail, partial loads, compaction (math.compress branches on ARM; Neon tbl version), bitmask cost on ARM, cmin tree, SSE emulated ops, saturating shapes, no auto pshufb/tbl, transpose, no auto gather. Licenses permissive (Apache-2.0/BSD-3/MIT); xsimd partly read |
| I13 | SIMDe portable SIMD implementations | https://github.com/simd-everywhere/simde | done | I11.md (13 findings): portable SIMD idioms mapped to Burst 2.0.0 (E4 asm X64_SSE2/SSE4/AVX2/ARMV8A): overlapping last vector tail, partial loads, compaction (math.compress branches on ARM; Neon tbl version), bitmask cost on ARM, cmin tree, SSE emulated ops, saturating shapes, no auto pshufb/tbl, transpose, no auto gather. Licenses permissive (Apache-2.0/BSD-3/MIT); xsimd partly read |
| I14 | xsimd | https://github.com/xtensor-stack/xsimd | done | I11.md (13 findings): portable SIMD idioms mapped to Burst 2.0.0 (E4 asm X64_SSE2/SSE4/AVX2/ARMV8A): overlapping last vector tail, partial loads, compaction (math.compress branches on ARM; Neon tbl version), bitmask cost on ARM, cmin tree, SSE emulated ops, saturating shapes, no auto pshufb/tbl, transpose, no auto gather. Licenses permissive (Apache-2.0/BSD-3/MIT); xsimd partly read |
| I15 | Bit Twiddling Hacks | https://graphics.stanford.edu/~seander/bithacks.html | done | I15.md (21 findings): bit hacks vs math.* (only Burst emits single instructions; LLVM recognizes SWAR popcount, Kernighan, bit reversal; MSVC none); IL2CPP table hacks pay class-init/null/bounds checks; Burst 2.0.0 ICE on -(x<y?1:0) in binary op; math.min float reduction vectorizes in Default mode; PPC ILP, blocking, scheduling, false sharing mapped to jobs. Licenses: bithacks public domain, PPC CC BY 4.0 |
| I16 | Programming Parallel Computers | https://ppc.cs.aalto.fi/ | done | I15.md (21 findings): bit hacks vs math.* (only Burst emits single instructions; LLVM recognizes SWAR popcount, Kernighan, bit reversal; MSVC none); IL2CPP table hacks pay class-init/null/bounds checks; Burst 2.0.0 ICE on -(x<y?1:0) in binary op; math.min float reduction vectorizes in Default mode; PPC ILP, blocking, scheduling, false sharing mapped to jobs. Licenses: bithacks public domain, PPC CC BY 4.0 |
| I17 | SLEEF vectorized mathematical functions | https://github.com/shibatch/sleef | done | I17.md (16 findings): SLEEF reduction/minimax/Horner vs Estrin/special values mapped to Burst FloatPrecision (Standard=u35, High=u10, Low=u3500, Deterministic=purec); FloatMode.Fast folds Cody-Waite and reaches NoInlining helpers of Default classes; Burst does not fuse passes; register tile 12 float4 on x64; float4x4 mul on Mono and IL2CPP. Licenses: SLEEF BSL-1.0, BLIS BSD-3 (adapt with notice), Eigen MPL-2.0 (re-implement only) |
| I18 | Eigen | https://gitlab.com/libeigen/eigen | done | I17.md (16 findings): SLEEF reduction/minimax/Horner vs Estrin/special values mapped to Burst FloatPrecision (Standard=u35, High=u10, Low=u3500, Deterministic=purec); FloatMode.Fast folds Cody-Waite and reaches NoInlining helpers of Default classes; Burst does not fuse passes; register tile 12 float4 on x64; float4x4 mul on Mono and IL2CPP. Licenses: SLEEF BSL-1.0, BLIS BSD-3 (adapt with notice), Eigen MPL-2.0 (re-implement only) |
| I19 | BLIS | https://github.com/flame/blis | done | I17.md (16 findings): SLEEF reduction/minimax/Horner vs Estrin/special values mapped to Burst FloatPrecision (Standard=u35, High=u10, Low=u3500, Deterministic=purec); FloatMode.Fast folds Cody-Waite and reaches NoInlining helpers of Default classes; Burst does not fuse passes; register tile 12 float4 on x64; float4x4 mul on Mono and IL2CPP. Licenses: SLEEF BSL-1.0, BLIS BSD-3 (adapt with notice), Eigen MPL-2.0 (re-implement only) |

## J

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| J01 | Cysharp repositories | https://github.com/Cysharp | done | J15.md done (11 findings, Mono x64 + IL2CPP Release probes): K4os XXH32/64 fastest managed xxHash (2.6/3.6 GB/s Mono, 3.6/6.3 GB/s IL2CPP at 16 KB), System.IO.Hashing 8-22x slower on Mono; Collections xxHash3 from managed 20-80 ns even for 4 B keys; Hash128 buffer overloads are icalls; IL2CPP Volatile.Read/Write full fence ~18x plain read (17-21 ns), Mono same as plain; false sharing first Unity measurement: adjacent Interlocked counters 1.8-3.4x slower; SPSC ring batch-publish 5-7 ns/item, per-item publish slower than ConcurrentQueue, padding no gain; Disruptor-net only as DLL, Reflection.Emit on Mono; LiteNetLib Socket.ReceiveFrom 4 objects per datagram. J01 triaged (11 Cysharp repos added). No ARM64 |
| J02 | ZString — zero-allocation string processing | https://github.com/Cysharp/ZString | done | J02.md done (20 findings, Mono x64 + IL2CPP Release timings): ZString builder 64 KB array per GC, double-dispose shares array, enum format 0 B for defined values ([Flags] combos allocate, :D/:X ignored); ZLinq IL2CPP 0 B, 2-4x System.Linq, ~3x slower than loop, Contains/Max slower than System.Linq (fence per Comparer.Default read), OptimizeSize 5-9x slower, OrderBy ~100x fewer collections but allocates per sort, ToArrayPool 0 B, JoinToString beats string.Join, hierarchy traversal quadratic for scene-root siblings, drop-in generator no Span overloads in Unity; SimdLinq .NET 7 only, archived. Not done: IL2CPP Master/ARM64, ZString IL2CPP timing |
| J03 | ZLinq — zero-allocation LINQ | https://github.com/Cysharp/ZLinq | done | J02.md done (20 findings, Mono x64 + IL2CPP Release timings): ZString builder 64 KB array per GC, double-dispose shares array, enum format 0 B for defined values ([Flags] combos allocate, :D/:X ignored); ZLinq IL2CPP 0 B, 2-4x System.Linq, ~3x slower than loop, Contains/Max slower than System.Linq (fence per Comparer.Default read), OptimizeSize 5-9x slower, OrderBy ~100x fewer collections but allocates per sort, ToArrayPool 0 B, JoinToString beats string.Join, hierarchy traversal quadratic for scene-root siblings, drop-in generator no Span overloads in Unity; SimdLinq .NET 7 only, archived. Not done: IL2CPP Master/ARM64, ZString IL2CPP timing |
| J04 | SimdLinq — SIMD-based collection processing | https://github.com/Cysharp/SimdLinq | done | J02.md done (20 findings, Mono x64 + IL2CPP Release timings): ZString builder 64 KB array per GC, double-dispose shares array, enum format 0 B for defined values ([Flags] combos allocate, :D/:X ignored); ZLinq IL2CPP 0 B, 2-4x System.Linq, ~3x slower than loop, Contains/Max slower than System.Linq (fence per Comparer.Default read), OptimizeSize 5-9x slower, OrderBy ~100x fewer collections but allocates per sort, ToArrayPool 0 B, JoinToString beats string.Join, hierarchy traversal quadratic for scene-root siblings, drop-in generator no Span overloads in Unity; SimdLinq .NET 7 only, archived. Not done: IL2CPP Master/ARM64, ZString IL2CPP timing |
| J05 | MemoryPack — high-performance binary serialization | https://github.com/Cysharp/MemoryPack | done | J05.md done (21 findings): MemoryPack fixed-layout only, netstandard GVM call per nested object on IL2CPP; MessagePack v4 struct buffers; protobuf-net 3.4.51 generator needs C# 12, so Unity gets runtime model (IL emit on Mono, reflection interpreter on IL2CPP ~0.4-1 us per member, 0.7 us per object vs ~2 ns direct); FlatSharp 7.9.0 offline codegen, C# 8, AOT-safe, lazy mode re-decodes per access, scalar read ~40 ns Mono / 13 ns IL2CPP, Lazy/Progressive validate on read (use Greedy for untrusted input), NativeArray path calls NativeArrayUnsafeUtilityEx missing in 6.6; BinaryPrimitives 8-11 ns on Mono. Not built in a Unity project, no ARM64 |
| J06 | UniTask — allocation-conscious asynchronous operations | https://github.com/Cysharp/UniTask | done | J06.md done (35 findings, real 6.6 Mono/IL2CPP players + host probes): incremental GC write barrier ~14 ns per heap ref store on Mono, async/event code 1.3-4x slower (F34); Utf8Formatter double/float allocate 64-72 B (F35, corrects E02-F13); ZLogger enabled call 2-5x string build (F27); [ZLoggerMessage] needs C# 11, 4-8x faster, 224 B/call on Mono (F28); Unity sink StackTrace per message 60-330 us, ~3.8 KB (F29); UniTask Channel/AsyncReactiveProperty 0 B/item, async LINQ per enumeration, WhenAny one promise and no loser cancel (F30-F32); none run in Burst, await JobHandle polls 5 phases (F33); Development builds define DEBUG (F17). Optional left: IL2CPP host runs, R3 closure |
| J07 | R3 — reactive programming | https://github.com/Cysharp/R3 | done | J06.md done (35 findings, real 6.6 Mono/IL2CPP players + host probes): incremental GC write barrier ~14 ns per heap ref store on Mono, async/event code 1.3-4x slower (F34); Utf8Formatter double/float allocate 64-72 B (F35, corrects E02-F13); ZLogger enabled call 2-5x string build (F27); [ZLoggerMessage] needs C# 11, 4-8x faster, 224 B/call on Mono (F28); Unity sink StackTrace per message 60-330 us, ~3.8 KB (F29); UniTask Channel/AsyncReactiveProperty 0 B/item, async LINQ per enumeration, WhenAny one promise and no loser cancel (F30-F32); none run in Burst, await JobHandle polls 5 phases (F33); Development builds define DEBUG (F17). Optional left: IL2CPP host runs, R3 closure |
| J08 | ZLogger — high-performance logging | https://github.com/Cysharp/ZLogger | done | J06.md done (35 findings, real 6.6 Mono/IL2CPP players + host probes): incremental GC write barrier ~14 ns per heap ref store on Mono, async/event code 1.3-4x slower (F34); Utf8Formatter double/float allocate 64-72 B (F35, corrects E02-F13); ZLogger enabled call 2-5x string build (F27); [ZLoggerMessage] needs C# 11, 4-8x faster, 224 B/call on Mono (F28); Unity sink StackTrace per message 60-330 us, ~3.8 KB (F29); UniTask Channel/AsyncReactiveProperty 0 B/item, async LINQ per enumeration, WhenAny one promise and no loser cancel (F30-F32); none run in Burst, await JobHandle polls 5 phases (F33); Development builds define DEBUG (F17). Optional left: IL2CPP host runs, R3 closure |
| J09 | CommunityToolkit HighPerformance | https://github.com/CommunityToolkit/dotnet | done | J09.md done (17 findings, Mono x64 + IL2CPP Release probes): all three compile at C# 9; CTK Box<T>.GetReference / generic Unsafe.Unbox<T> makes il2cpp.exe fail (ICE); Span2D[i,j] 2-3x flat loop, row span close; StringPool hit costs more than new 16-char string; Tokenize 5-6x faster than Split; ParallelHelper.For ~5 KB per call; Ref/NullableRef removed from netstandard in 8.1.0 (docs stale); ArrayPool trim re-allocates SpanOwner/PooledList arrays per GC on Mono, not recurring on IL2CPP, ArrayPool.Create reuses; Hyperlinq ToList broken (fake List<T> layout), value delegates 0 B, ~1.7x hand loop on Mono, no gain on IL2CPP; Collections.Pooled unmaintained since 2019, Clear() leaves references. Not run: OptimizeSize/LTCG, non-Windows targets |
| J10 | HighPerformance API documentation | https://learn.microsoft.com/en-us/dotnet/communitytoolkit/high-performance/ | done | J09.md done (17 findings, Mono x64 + IL2CPP Release probes): all three compile at C# 9; CTK Box<T>.GetReference / generic Unsafe.Unbox<T> makes il2cpp.exe fail (ICE); Span2D[i,j] 2-3x flat loop, row span close; StringPool hit costs more than new 16-char string; Tokenize 5-6x faster than Split; ParallelHelper.For ~5 KB per call; Ref/NullableRef removed from netstandard in 8.1.0 (docs stale); ArrayPool trim re-allocates SpanOwner/PooledList arrays per GC on Mono, not recurring on IL2CPP, ArrayPool.Create reuses; Hyperlinq ToList broken (fake List<T> layout), value delegates 0 B, ~1.7x hand loop on Mono, no gain on IL2CPP; Collections.Pooled unmaintained since 2019, Clear() leaves references. Not run: OptimizeSize/LTCG, non-Windows targets |
| J11 | NetFabric.Hyperlinq | https://github.com/NetFabric/NetFabric.Hyperlinq | done | J09.md done (17 findings, Mono x64 + IL2CPP Release probes): all three compile at C# 9; CTK Box<T>.GetReference / generic Unsafe.Unbox<T> makes il2cpp.exe fail (ICE); Span2D[i,j] 2-3x flat loop, row span close; StringPool hit costs more than new 16-char string; Tokenize 5-6x faster than Split; ParallelHelper.For ~5 KB per call; Ref/NullableRef removed from netstandard in 8.1.0 (docs stale); ArrayPool trim re-allocates SpanOwner/PooledList arrays per GC on Mono, not recurring on IL2CPP, ArrayPool.Create reuses; Hyperlinq ToList broken (fake List<T> layout), value delegates 0 B, ~1.7x hand loop on Mono, no gain on IL2CPP; Collections.Pooled unmaintained since 2019, Clear() leaves references. Not run: OptimizeSize/LTCG, non-Windows targets |
| J12 | Collections.Pooled | https://github.com/jtmueller/Collections.Pooled | done | J09.md done (17 findings, Mono x64 + IL2CPP Release probes): all three compile at C# 9; CTK Box<T>.GetReference / generic Unsafe.Unbox<T> makes il2cpp.exe fail (ICE); Span2D[i,j] 2-3x flat loop, row span close; StringPool hit costs more than new 16-char string; Tokenize 5-6x faster than Split; ParallelHelper.For ~5 KB per call; Ref/NullableRef removed from netstandard in 8.1.0 (docs stale); ArrayPool trim re-allocates SpanOwner/PooledList arrays per GC on Mono, not recurring on IL2CPP, ArrayPool.Create reuses; Hyperlinq ToList broken (fake List<T> layout), value delegates 0 B, ~1.7x hand loop on Mono, no gain on IL2CPP; Collections.Pooled unmaintained since 2019, Clear() leaves references. Not run: OptimizeSize/LTCG, non-Windows targets |
| J13 | MessagePack for C# | https://github.com/MessagePack-CSharp/MessagePack-CSharp | done | J05.md done (21 findings): MemoryPack fixed-layout only, netstandard GVM call per nested object on IL2CPP; MessagePack v4 struct buffers; protobuf-net 3.4.51 generator needs C# 12, so Unity gets runtime model (IL emit on Mono, reflection interpreter on IL2CPP ~0.4-1 us per member, 0.7 us per object vs ~2 ns direct); FlatSharp 7.9.0 offline codegen, C# 8, AOT-safe, lazy mode re-decodes per access, scalar read ~40 ns Mono / 13 ns IL2CPP, Lazy/Progressive validate on read (use Greedy for untrusted input), NativeArray path calls NativeArrayUnsafeUtilityEx missing in 6.6; BinaryPrimitives 8-11 ns on Mono. Not built in a Unity project, no ARM64 |
| J14 | protobuf-net | https://github.com/protobuf-net/protobuf-net | done | J05.md done (21 findings): MemoryPack fixed-layout only, netstandard GVM call per nested object on IL2CPP; MessagePack v4 struct buffers; protobuf-net 3.4.51 generator needs C# 12, so Unity gets runtime model (IL emit on Mono, reflection interpreter on IL2CPP ~0.4-1 us per member, 0.7 us per object vs ~2 ns direct); FlatSharp 7.9.0 offline codegen, C# 8, AOT-safe, lazy mode re-decodes per access, scalar read ~40 ns Mono / 13 ns IL2CPP, Lazy/Progressive validate on read (use Greedy for untrusted input), NativeArray path calls NativeArrayUnsafeUtilityEx missing in 6.6; BinaryPrimitives 8-11 ns on Mono. Not built in a Unity project, no ARM64 |
| J15 | xxHash | https://github.com/Cyan4973/xxHash | done | J15.md done (11 findings, Mono x64 + IL2CPP Release probes): K4os XXH32/64 fastest managed xxHash (2.6/3.6 GB/s Mono, 3.6/6.3 GB/s IL2CPP at 16 KB), System.IO.Hashing 8-22x slower on Mono; Collections xxHash3 from managed 20-80 ns even for 4 B keys; Hash128 buffer overloads are icalls; IL2CPP Volatile.Read/Write full fence ~18x plain read (17-21 ns), Mono same as plain; false sharing first Unity measurement: adjacent Interlocked counters 1.8-3.4x slower; SPSC ring batch-publish 5-7 ns/item, per-item publish slower than ConcurrentQueue, padding no gain; Disruptor-net only as DLL, Reflection.Emit on Mono; LiteNetLib Socket.ReceiveFrom 4 objects per datagram. J01 triaged (11 Cysharp repos added). No ARM64 |
| J16 | K4os hashing implementations | https://github.com/MiloszKrajewski/K4os.Hash.xxHash | done | J15.md done (11 findings, Mono x64 + IL2CPP Release probes): K4os XXH32/64 fastest managed xxHash (2.6/3.6 GB/s Mono, 3.6/6.3 GB/s IL2CPP at 16 KB), System.IO.Hashing 8-22x slower on Mono; Collections xxHash3 from managed 20-80 ns even for 4 B keys; Hash128 buffer overloads are icalls; IL2CPP Volatile.Read/Write full fence ~18x plain read (17-21 ns), Mono same as plain; false sharing first Unity measurement: adjacent Interlocked counters 1.8-3.4x slower; SPSC ring batch-publish 5-7 ns/item, per-item publish slower than ConcurrentQueue, padding no gain; Disruptor-net only as DLL, Reflection.Emit on Mono; LiteNetLib Socket.ReceiveFrom 4 objects per datagram. J01 triaged (11 Cysharp repos added). No ARM64 |
| J17 | Disruptor-net | https://github.com/disruptor-net/Disruptor-net | done | J15.md done (11 findings, Mono x64 + IL2CPP Release probes): K4os XXH32/64 fastest managed xxHash (2.6/3.6 GB/s Mono, 3.6/6.3 GB/s IL2CPP at 16 KB), System.IO.Hashing 8-22x slower on Mono; Collections xxHash3 from managed 20-80 ns even for 4 B keys; Hash128 buffer overloads are icalls; IL2CPP Volatile.Read/Write full fence ~18x plain read (17-21 ns), Mono same as plain; false sharing first Unity measurement: adjacent Interlocked counters 1.8-3.4x slower; SPSC ring batch-publish 5-7 ns/item, per-item publish slower than ConcurrentQueue, padding no gain; Disruptor-net only as DLL, Reflection.Emit on Mono; LiteNetLib Socket.ReceiveFrom 4 objects per datagram. J01 triaged (11 Cysharp repos added). No ARM64 |
| J18 | FlatSharp | https://github.com/jamescourtney/FlatSharp | done | J05.md done (21 findings): MemoryPack fixed-layout only, netstandard GVM call per nested object on IL2CPP; MessagePack v4 struct buffers; protobuf-net 3.4.51 generator needs C# 12, so Unity gets runtime model (IL emit on Mono, reflection interpreter on IL2CPP ~0.4-1 us per member, 0.7 us per object vs ~2 ns direct); FlatSharp 7.9.0 offline codegen, C# 8, AOT-safe, lazy mode re-decodes per access, scalar read ~40 ns Mono / 13 ns IL2CPP, Lazy/Progressive validate on read (use Greedy for untrusted input), NativeArray path calls NativeArrayUnsafeUtilityEx missing in 6.6; BinaryPrimitives 8-11 ns on Mono. Not built in a Unity project, no ARM64 |
| J19 | LiteNetLib | https://github.com/RevenantX/LiteNetLib | done | J15.md done (11 findings, Mono x64 + IL2CPP Release probes): K4os XXH32/64 fastest managed xxHash (2.6/3.6 GB/s Mono, 3.6/6.3 GB/s IL2CPP at 16 KB), System.IO.Hashing 8-22x slower on Mono; Collections xxHash3 from managed 20-80 ns even for 4 B keys; Hash128 buffer overloads are icalls; IL2CPP Volatile.Read/Write full fence ~18x plain read (17-21 ns), Mono same as plain; false sharing first Unity measurement: adjacent Interlocked counters 1.8-3.4x slower; SPSC ring batch-publish 5-7 ns/item, per-item publish slower than ConcurrentQueue, padding no gain; Disruptor-net only as DLL, Reflection.Emit on Mono; LiteNetLib Socket.ReceiveFrom 4 objects per datagram. J01 triaged (11 Cysharp repos added). No ARM64 |

## K

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| K01 | Unity Performance Tuning Bible | https://cyberagentgameentertainment.github.io/UnityPerformanceTuningBible/en/ | done | K03.md (31 findings): book measured Unity 2020.3; whole-heap GC claim historical (6.6 incremental partial, D20); List<T> doubles from 4; Profiler.BeginSample(string) passes string per call, ProfilerMarker pointer; Physics.autoSimulation/autoSyncTransforms obsolete in 6.6; Player settings chapter misses Code Generation, Managed Code Variant, Frame Timing Stats, incremental GC |
| K02 | Unity Performance Tuning Bible source | https://github.com/CyberAgentGameEntertainment/UnityPerformanceTuningBible | done | K04.md (27 findings): book on Unity 2020.3, timings historical; IL2CPP 6.6 does not devirtualize sealed overrides; unconstrained Equals(T) boxes, IEquatable constraint fixes; AggressiveInlining forced on clang targets; chunked StringBuilder; OrderBy deferred, OrderBy().First() full sort on IL2CPP; repo 697a5596580e, no license |
| K03 | Performance fundamentals | https://cyberagentgameentertainment.github.io/UnityPerformanceTuningBible/en/basic.html | done | K03.md (31 findings): book measured Unity 2020.3; whole-heap GC claim historical (6.6 incremental partial, D20); List<T> doubles from 4; Profiler.BeginSample(string) passes string per call, ProfilerMarker pointer; Physics.autoSimulation/autoSyncTransforms obsolete in 6.6; Player settings chapter misses Code Generation, Managed Code Variant, Frame Timing Stats, incremental GC |
| K04 | C# performance tuning | https://cyberagentgameentertainment.github.io/UnityPerformanceTuningBible/en/tuning_practice_script_csharp.html | done | K04.md (27 findings): book on Unity 2020.3, timings historical; IL2CPP 6.6 does not devirtualize sealed overrides; unconstrained Equals(T) boxes, IEquatable constraint fixes; AggressiveInlining forced on clang targets; chunked StringBuilder; OrderBy deferred, OrderBy().First() full sort on IL2CPP; repo 697a5596580e, no license |
| K05 | Unity scripting performance | https://cyberagentgameentertainment.github.io/UnityPerformanceTuningBible/en/tuning_practice_script_unity.html | done | K04.md (27 findings): book on Unity 2020.3, timings historical; IL2CPP 6.6 does not devirtualize sealed overrides; unconstrained Equals(T) boxes, IEquatable constraint fixes; AggressiveInlining forced on clang targets; chunked StringBuilder; OrderBy deferred, OrderBy().First() full sort on IL2CPP; repo 697a5596580e, no license |
| K06 | Unity Player settings optimization | https://cyberagentgameentertainment.github.io/UnityPerformanceTuningBible/en/tuning_practice_player_settings.html | done | K03.md (31 findings): book measured Unity 2020.3; whole-heap GC claim historical (6.6 incremental partial, D20); List<T> doubles from 4; Profiler.BeginSample(string) passes string per call, ProfilerMarker pointer; Physics.autoSimulation/autoSyncTransforms obsolete in 6.6; Player settings chapter misses Code Generation, Managed Code Variant, Frame Timing Stats, incremental GC |
| K07 | Jackson Dunstan's complete article archive | https://www.jacksondunstan.com/ | done | K07.md (19 findings, non-IL2CPP articles) + K08.md (IL2CPP-output articles, 23 triaged) |
| K08 | Loops in IL2CPP | https://www.jacksondunstan.com/articles/4573 | done | K08.md (24 findings, il2cpp 6000.6.11f1 + NDK clang 18 -O2 ARM64): array for/foreach/uncached Length identical and vectorized; List<T> per-element call; T[,] checks per element; first-call checks gone for throw/generics/tuples/boxing; System.Math class-init check per call site; fixed on null array UB |
| K09 | Loop performance under IL2CPP | https://www.jacksondunstan.com/articles/3816 | done | K08.md (24 findings, il2cpp 6000.6.11f1 + NDK clang 18 -O2 ARM64): array for/foreach/uncached Length identical and vectorized; List<T> per-element call; T[,] checks per element; first-call checks gone for throw/generics/tuples/boxing; System.Math class-init check per call site; fixed on null array UB |
| K10 | Unity performance benchmark repository | https://github.com/icauro/Unity_Performance_Tests | done | K10.md (11 findings): K10 (95f66b6f, MIT, 2022.3) weak method: no warm-up, 100 ns Stopwatch steps, Test Runner players always Development; K11 (9d7b3b29, no license, 2022.3 IL2CPP MSVC) sound harness: static readonly 2.9x const, captured lambda per element 85x cached, interface 5x sealed direct, Dictionary<int,int> 9.5 vs 2.0 ns; mechanisms carry to 6.6, timings historical |
| K11 | Unity Performance Lab | https://github.com/carbers/unity-perf-lab | done | K10.md (11 findings): K10 (95f66b6f, MIT, 2022.3) weak method: no warm-up, 100 ns Stopwatch steps, Test Runner players always Development; K11 (9d7b3b29, no license, 2022.3 IL2CPP MSVC) sound harness: static readonly 2.9x const, captured lambda per element 85x cached, interface 5x sealed direct, Dictionary<int,int> 9.5 vs 2.0 ns; mechanisms carry to 6.6, timings historical |
| K12 | Unity technology blog | https://unity.com/blog/technology | done | K12.md (7 findings; triage 24 blog + 30 Discussions rows; discussions.unity.com blocks non-browser clients, read via WebFetch summaries): IL2CPP Boehm unmaps blocks unused 6 GCs (USE_MUNMAP=1); 6.6 IL2CPP uses Mono class library, .NET-library IL2CPP experimental iOS 6.7a5; clear vacated reference slots; static ctor timing differs; Android IL2CPP ThinLTO (6.5 data); CoreCLR timeline 6.7 LTS last Mono |
| K13 | Unity technical discussions | https://discussions.unity.com/ | done | K12.md (7 findings; triage 24 blog + 30 Discussions rows; discussions.unity.com blocks non-browser clients, read via WebFetch summaries): IL2CPP Boehm unmaps blocks unused 6 GCs (USE_MUNMAP=1); 6.6 IL2CPP uses Mono class library, .NET-library IL2CPP experimental iOS 6.7a5; clear vacated reference slots; static ctor timing differs; Android IL2CPP ThinLTO (6.5 data); CoreCLR timeline 6.7 LTS last Mono |

## L

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| L01 | Unity 6.6 memory documentation | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/overview | done | L01.md (12 findings): checked vs bdwgc/libil2cpp 6000.6.11f1 source; heap grows ~1/3 per step capped 16 MB (LARGE_CONFIG), incremental grows before collecting; unmap after 6 cycles except Web IL2CPP and Windows Mono; partial cycle ends with unbounded remark; Web GC only at frame top, never shrinks; manual sample bugs (GCMode, Web page) |
| L02 | Managed memory | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory | done | L01.md (12 findings): checked vs bdwgc/libil2cpp 6000.6.11f1 source; heap grows ~1/3 per step capped 16 MB (LARGE_CONFIG), incremental grows before collecting; unmap after 6 cycles except Web IL2CPP and Windows Mono; partial cycle ends with unbounded remark; Web GC only at frame top, never shrinks; manual sample bugs (GCMode, Web page) |
| L03 | Managed memory introduction | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/introduction | done | L01.md (12 findings): checked vs bdwgc/libil2cpp 6000.6.11f1 source; heap grows ~1/3 per step capped 16 MB (LARGE_CONFIG), incremental grows before collecting; unmap after 6 cycles except Web IL2CPP and Windows Mono; partial cycle ends with unbounded remark; Web GC only at frame top, never shrinks; manual sample bugs (GCMode, Web page) |
| L04 | Garbage collection modes | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/incremental-garbage-collection | done | L01.md (12 findings): checked vs bdwgc/libil2cpp 6000.6.11f1 source; heap grows ~1/3 per step capped 16 MB (LARGE_CONFIG), incremental grows before collecting; unmap after 6 cycles except Web IL2CPP and Windows Mono; partial cycle ends with unbounded remark; Web GC only at frame top, never shrinks; manual sample bugs (GCMode, Web page) |
| L05 | Configuring garbage collection | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/disabling-garbage-collection | done | L01.md (12 findings): checked vs bdwgc/libil2cpp 6000.6.11f1 source; heap grows ~1/3 per step capped 16 MB (LARGE_CONFIG), incremental grows before collecting; unmap after 6 cycles except Web IL2CPP and Windows Mono; partial cycle ends with unbounded remark; Web GC only at frame top, never shrinks; manual sample bugs (GCMode, Web page) |
| L06 | Pooling and reusing objects | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/optimizing-code-managed-memory/reusable-code | done | L01.md (12 findings): checked vs bdwgc/libil2cpp 6000.6.11f1 source; heap grows ~1/3 per step capped 16 MB (LARGE_CONFIG), incremental grows before collecting; unmap after 6 cycles except Web IL2CPP and Windows Mono; partial cycle ends with unbounded remark; Web GC only at frame top, never shrinks; manual sample bugs (GCMode, Web page) |
| L07 | Unity Web memory limitations | https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/memory | done | L01.md (12 findings): checked vs bdwgc/libil2cpp 6000.6.11f1 source; heap grows ~1/3 per step capped 16 MB (LARGE_CONFIG), incremental grows before collecting; unmap after 6 cycles except Web IL2CPP and Windows Mono; partial cycle ends with unbounded remark; Web GC only at frame top, never shrinks; manual sample bugs (GCMode, Web page) |
| L08 | Boehm garbage collector | https://www.hboehm.info/gc/ | done | L08.md (12 findings): Unity ships bdwgc 7.7.0 fork (IL2CPP 4314cf4a2b, Mono adbb5d9f); no parallel mark, no thread-local alloc (one global lock); MANUAL_VDB dirty bits from write barriers only; size-class pad makes new object() 32 B; mark cost by descriptor, pointer-free never scanned; 4 KB dirty pages rescan whole large array; finalizers/weak links walked unbounded at end of every GC; no GC_free path from C# |
| L09 | Boehm GC source code | https://github.com/ivmai/bdwgc | done | L08.md (12 findings): Unity ships bdwgc 7.7.0 fork (IL2CPP 4314cf4a2b, Mono adbb5d9f); no parallel mark, no thread-local alloc (one global lock); MANUAL_VDB dirty bits from write barriers only; size-class pad makes new object() 32 B; mark cost by descriptor, pointer-free never scanned; 4 KB dirty pages rescan whole large array; finalizers/weak links walked unbounded at end of every GC; no GC_free path from C# |

## M

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| M01 | Adam Sitnik | https://adamsitnik.com/ | done | M01.md done (14 findings, x64 Mono embed runtime probes): ArrayPool.Shared rent+return 25-60 ns beats new byte[n] from 16 B (Boehm alloc ~45 ns), ArrayPool.Create 2.5-4x slower; BufferAllocated event never fires, LOH reason n/a; Mono object header 16 B, array header 32 B, 16 B granules; struct boxed to interface 71 ns vs 0.4 ns constrained; ref locals ~4x vs copy; fixed vs refs pinning argument n/a on Boehm; span indexing 17-30% slower than array on Mono (reloads ptr/len); Boehm benchmarks depend on heap size (1794 vs 17 GCs); mono --compile works on embed runtime. M10 triaged (53 sources added) |
| M02 | Marc Gravell | https://blog.marcgravell.com/ | done | M02.md done (21 findings, triage of 176+176 posts, x64 Mono probes; IL2CPP/Burst not run): List<T> foreach of 32 B structs ~10x slower than ref loop over array, ref-readonly enumerator needs AggressiveInlining; key+index sort 2.8x vs IComparer, 8-bit LSD radix another 2.8x, xor-mask float key 4.3x; sync fast-path 27 ns vs async ValueTask 76 ns; Boehm GC.Collect 1M live objects 22 ms, pointer-free struct arrays 0.15 ms, struct arrays with a reference field 8-11 ms even when null; string.Create not faster; span Base64 GUID 4-5x, 80 B; LoggerMessage 14x enabled, 26-33x disabled, 0 B; STJ 8 reflection-only in Unity, source-gen 4x/4.6x, first call ~160 ms; missing in 6.6: CollectionsMarshal, Pipelines, Channels, AlternateLookup |
| M03 | Andrew Lock | https://andrewlock.net/ | done | M03.md done (6 findings + triage of Lock posts and 339 Chapsas videos): interceptors on Unity Roslyn 4.10 only in old path form with -features:InterceptorsPreviewNamespaces; Enum.ToString/IsDefined/TryParse 1-4.5 us and 41-98 B per call vs switch 1.6-115 ns 0 B; shared seeded System.Random from 4 threads returns 0 permanently; foreach via IEnumerable<T> ~48 B per loop, 1.5-3x slower; no PriorityQueue in 6.6; exception one frame up 3.4-7.8 us 184-246 B, 10 frames 15-28 us. No IL2CPP timing |
| M04 | Steve Gordon | https://www.stevejgordon.co.uk/ | done | M02.md done (21 findings, triage of 176+176 posts, x64 Mono probes; IL2CPP/Burst not run): List<T> foreach of 32 B structs ~10x slower than ref loop over array, ref-readonly enumerator needs AggressiveInlining; key+index sort 2.8x vs IComparer, 8-bit LSD radix another 2.8x, xor-mask float key 4.3x; sync fast-path 27 ns vs async ValueTask 76 ns; Boehm GC.Collect 1M live objects 22 ms, pointer-free struct arrays 0.15 ms, struct arrays with a reference field 8-11 ms even when null; string.Create not faster; span Base64 GUID 4-5x, 80 B; LoggerMessage 14x enabled, 26-33x disabled, 0 B; STJ 8 reflection-only in Unity, source-gen 4x/4.6x, first call ~160 ms; missing in 6.6: CollectionsMarshal, Pipelines, Channels, AlternateLookup |
| M05 | Sergey Tepliakov | https://github.com/SergeyTeplyakov | done | M05.md done (13 findings, Mono x64 and IL2CPP Release MSVC, both GC modes, calibrated median of 9): MSVC removes defensive copy when getter inlines, Mono ~2x; IL2CPP struct new T() ~750-1040 ns (reflection + box) vs Mono ~0.6 ns, class new T() 439 vs 101 ns Mono; IL2CPP Intern hit 1.5-3x Dictionary; Boehm keeps dead/nulled locals alive on both backends; undisposed Timer held by static Scheduler list, no finalizer; finalizable alloc 8-17x (3x with SuppressFinalize in ctor), WeakReference 20-28x; 100k finalizable objects make GC.Collect ~3x slower, 100k WeakReferences 6-14x, incremental no help; one lambda makes local functions heap closures; constant patterns no longer box |
| M06 | Alexandre Mutel — xoofx | https://xoofx.github.io/blog/ | done | M06.md done (11 findings, 57 posts triaged): first measured Burst timings (bcl --output DLL via ctypes, F09): four-int4 Mathematics search = hand SSE, 3.1-3.7x scalar; AVX2 v256 6.1-6.6x, compiled out on X64_SSE4 so keep 128-bit tier; Neon hand hit path 9 vs 57 instr with math.bitmask; Mono: plain array loop fastest, Span.IndexOf 1.4x slower, Vector<int> 15-17x slower; Mono string ==/Equals(Ordinal) 51 ns at 9 chars, 258 ns at 65 vs CompareOrdinal 14/23 ns (contradicts E01-F10); int linear scan beats Dictionary to ~12 entries, string keys Dictionary from 2; CompareOrdinal comparer 1.85x; Porting Unity to CoreCLR ratios historical. Not run: IL2CPP, ARM64 execution; Behind the Burst compiler slides blocked |
| M07 | 10x Performance with SIMD Vectorized Code in C#/.NET | https://xoofx.github.io/blog/2023/07/09/10x-performance-with-simd-in-csharp-dotnet/ | done | M06.md done (11 findings, 57 posts triaged): first measured Burst timings (bcl --output DLL via ctypes, F09): four-int4 Mathematics search = hand SSE, 3.1-3.7x scalar; AVX2 v256 6.1-6.6x, compiled out on X64_SSE4 so keep 128-bit tier; Neon hand hit path 9 vs 57 instr with math.bitmask; Mono: plain array loop fastest, Span.IndexOf 1.4x slower, Vector<int> 15-17x slower; Mono string ==/Equals(Ordinal) 51 ns at 9 chars, 258 ns at 65 vs CompareOrdinal 14/23 ns (contradicts E01-F10); int linear scan beats Dictionary to ~12 entries, string keys Dictionary from 2; CompareOrdinal comparer 1.85x; Porting Unity to CoreCLR ratios historical. Not run: IL2CPP, ARM64 execution; Behind the Burst compiler slides blocked |
| M08 | Nick Chapsas | https://www.youtube.com/@nickchapsas | done | M03.md done (6 findings + triage of Lock posts and 339 Chapsas videos): interceptors on Unity Roslyn 4.10 only in old path form with -features:InterceptorsPreviewNamespaces; Enum.ToString/IsDefined/TryParse 1-4.5 us and 41-98 B per call vs switch 1.6-115 ns 0 B; shared seeded System.Random from 4 threads returns 0 permanently; foreach via IEnumerable<T> ~48 B per loop, 1.5-3x slower; no PriorityQueue in 6.6; exception one frame up 3.4-7.8 us 184-246 B, 10 frames 15-28 us. No IL2CPP timing |
| M09 | .NET memory and performance research by Maoni Stephens | https://devblogs.microsoft.com/dotnet/author/maoni/ | done | M05.md done (13 findings, Mono x64 and IL2CPP Release MSVC, both GC modes, calibrated median of 9): MSVC removes defensive copy when getter inlines, Mono ~2x; IL2CPP struct new T() ~750-1040 ns (reflection + box) vs Mono ~0.6 ns, class new T() 439 vs 101 ns Mono; IL2CPP Intern hit 1.5-3x Dictionary; Boehm keeps dead/nulled locals alive on both backends; undisposed Timer held by static Scheduler list, no finalizer; finalizable alloc 8-17x (3x with SuppressFinalize in ctor), WeakReference 20-28x; 100k finalizable objects make GC.Collect ~3x slower, 100k WeakReferences 6-14x, incremental no help; one lambda makes local functions heap closures; constant patterns no longer box |
| M10 | Awesome .NET Performance | https://github.com/adamsitnik/awesome-dot-net-performance | done | M01.md done (14 findings, x64 Mono embed runtime probes): ArrayPool.Shared rent+return 25-60 ns beats new byte[n] from 16 B (Boehm alloc ~45 ns), ArrayPool.Create 2.5-4x slower; BufferAllocated event never fires, LOH reason n/a; Mono object header 16 B, array header 32 B, 16 B granules; struct boxed to interface 71 ns vs 0.4 ns constrained; ref locals ~4x vs copy; fixed vs refs pinning argument n/a on Boehm; span indexing 17-30% slower than array on Mono (reloads ptr/len); Boehm benchmarks depend on heap size (1794 vs 17 GCs); mono --compile works on embed runtime. M10 triaged (53 sources added) |

## N

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| N01 | JetBrains C# code inspections | https://www.jetbrains.com/help/rider/Reference__Code_Inspections_CSHARP.html | done | N01.md (23 findings): JetBrains C# inspections (IDE/InspectCode only, not Roslyn); several fixes cost perf on Unity 6.6 (method-group delegate alloc, UseMethodAny reversed, readonly NativeArray copies) |
| N02 | JetBrains Unity code inspections | https://www.jetbrains.com/help/rider/Unity_code_inspections.html | done | N02.md (19 findings): resharper-unity perf-critical context, expensive-method list, Burst checks vs 6.6; several checks outdated (obsolete Find/NonAlloc, TagHandle missing, Burst try/foreach/boxing never raised) |
| N03 | ReSharper Unity source code | https://github.com/JetBrains/resharper-unity | done | N02.md (19 findings): resharper-unity perf-critical context, expensive-method list, Burst checks vs 6.6; several checks outdated (obsolete Find/NonAlloc, TagHandle missing, Burst try/foreach/boxing never raised) |
| N04 | Meziantou.Analyzer | https://github.com/meziantou/Meziantou.Analyzer | done | N04.md (13 findings): Meziantou 3.0.323 last loadable (roslyn4.8), MUA 1.28.0 loads and USP suppressors work; MA0004/0016/0008 misfit Unity, MA0192 boxes on Mono, MA0031 allocates |
| N05 | Roslynator | https://github.com/dotnet/roslynator | done | N05.md (16 findings): Roslynator 5.0.1 (roslyn4.7), ErrorProne Core 0.7.0-beta.1 and Structs 0.6.1-beta.1 load in 6.6; RCS1077 wrong on Unity LINQ, enable RCS1080/RCS1198; EPS threshold 80 B; HeapView IDE-only |
| N06 | ErrorProne.NET | https://github.com/SergeyTeplyakov/ErrorProne.NET | done | N05.md (16 findings): Roslynator 5.0.1 (roslyn4.7), ErrorProne Core 0.7.0-beta.1 and Structs 0.6.1-beta.1 load in 6.6; RCS1077 wrong on Unity LINQ, enable RCS1080/RCS1198; EPS threshold 80 B; HeapView IDE-only |

## O

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| O01 | Unity 6.6 optimization documentation | https://docs.unity.com/en-us/engine/6000.6/manual/analysis | done | O01.md done (12 findings, player probe 6000.6.11f1 Win x64 Mono+IL2CPP, 7 build kinds): Development Build defines DEBUG not UNITY_INCLUDE_INSTRUMENTATION; Auto() not null in release (~4 ns Mono); marker pair ~0 ns Release variant, 12-32 ns Instrumented w/o Development, 13-45 ns idle Development, 55-200 ns recording, +65-80 ns with ProfilerRecorder; ProfilerRecorder GC.Alloc is ns + count, bytes only via GC Allocated In Frame in Development players; player buffer 128 MB not 16 MB; Deep Profiling Support ~20 ns/call Mono, ~4 ns IL2CPP unprofiled; Profiler.logFile wrote no .raw, -profiler-log-file works; F12 method requirements |
| O02 | Unity Performance Testing API | https://docs.unity.com/en-us/engine/6000.6/manual/packages-list/packages-all/pack-core/com-unity-test-framework-performance | done | O02.md done (13 findings, E1/E4/E0, nothing run): 6000.6.11f1 ships Performance Testing 6.6.0 that differs from online changelogs (lacks six fixes; defects lose samples, merge units, discard result files): record runs by Editor changeset; timers exact on Mono and IL2CPP (100 ns ticks); Test Runner players always Development builds, release needs ITestPlayerBuildModifier and own NUnit XML; allocation checks read 0 and pass without profiler stream: allocations in Editor/Development, timing in release; run metadata mislabels Editor runs and backend, lacks IL2CPP config, Burst, CPU state; knowledge ci-allocation-assertions templates broken; F13 rule synthesis |
| O03 | Unity CPU Usage Profiler | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/profiler/visualizing-data/cpu/introduction | done | O01.md done (12 findings, player probe 6000.6.11f1 Win x64 Mono+IL2CPP, 7 build kinds): Development Build defines DEBUG not UNITY_INCLUDE_INSTRUMENTATION; Auto() not null in release (~4 ns Mono); marker pair ~0 ns Release variant, 12-32 ns Instrumented w/o Development, 13-45 ns idle Development, 55-200 ns recording, +65-80 ns with ProfilerRecorder; ProfilerRecorder GC.Alloc is ns + count, bytes only via GC Allocated In Frame in Development players; player buffer 128 MB not 16 MB; Deep Profiling Support ~20 ns/call Mono, ~4 ns IL2CPP unprofiled; Profiler.logFile wrote no .raw, -profiler-log-file works; F12 method requirements |
| O04 | Unity Performance Testing documentation | https://docs.unity3d.com/Packages/com.unity.test-framework.performance@latest/ | done | O02.md done (13 findings, E1/E4/E0, nothing run): 6000.6.11f1 ships Performance Testing 6.6.0 that differs from online changelogs (lacks six fixes; defects lose samples, merge units, discard result files): record runs by Editor changeset; timers exact on Mono and IL2CPP (100 ns ticks); Test Runner players always Development builds, release needs ITestPlayerBuildModifier and own NUnit XML; allocation checks read 0 and pass without profiler stream: allocations in Editor/Development, timing in release; run metadata mislabels Editor runs and backend, lacks IL2CPP config, Burst, CPU state; knowledge ci-allocation-assertions templates broken; F13 rule synthesis |
| O05 | .NET performance benchmarks | https://github.com/dotnet/performance | done | O05.md done (13 findings): full read of microbenchmark guidelines, runtime benchmarking and profiling workflows beyond C09, each rule mapped to Unity Performance Testing / Mono host / IL2CPP host; BDN overhead subtraction off by default since PR 3007 (corrects C09-F08); alignment bimodality, randomize only where CoV improves >30%; pre-filled pools for mutating ops; no static readonly inputs on Mono; one process per case group on Boehm; IL2CPP MakeGenericType fallback trap; priority+affinity cut spread 2x to 1.1x (Mono probe); ~25 micro benchmark categories worth porting (F12) |
| O06 | .NET performance documentation | https://github.com/dotnet/performance/tree/main/docs | done | O05.md done (13 findings): full read of microbenchmark guidelines, runtime benchmarking and profiling workflows beyond C09, each rule mapped to Unity Performance Testing / Mono host / IL2CPP host; BDN overhead subtraction off by default since PR 3007 (corrects C09-F08); alignment bimodality, randomize only where CoV improves >30%; pre-filled pools for mutating ops; no static readonly inputs on Mono; one process per case group on Boehm; IL2CPP MakeGenericType fallback trap; priority+affinity cut spread 2x to 1.1x (Mono probe); ~25 micro benchmark categories worth porting (F12) |
| O07 | Microbenchmark design guidelines | https://github.com/dotnet/performance/blob/main/docs/microbenchmark-design-guidelines.md | done | O05.md done (13 findings): full read of microbenchmark guidelines, runtime benchmarking and profiling workflows beyond C09, each rule mapped to Unity Performance Testing / Mono host / IL2CPP host; BDN overhead subtraction off by default since PR 3007 (corrects C09-F08); alignment bimodality, randomize only where CoV improves >30%; pre-filled pools for mutating ops; no static readonly inputs on Mono; one process per case group on Boehm; IL2CPP MakeGenericType fallback trap; priority+affinity cut spread 2x to 1.1x (Mono probe); ~25 micro benchmark categories worth porting (F12) |
| O08 | Runtime benchmarking workflow | https://github.com/dotnet/performance/blob/main/docs/benchmarking-workflow-dotnet-runtime.md | done | O05.md done (13 findings): full read of microbenchmark guidelines, runtime benchmarking and profiling workflows beyond C09, each rule mapped to Unity Performance Testing / Mono host / IL2CPP host; BDN overhead subtraction off by default since PR 3007 (corrects C09-F08); alignment bimodality, randomize only where CoV improves >30%; pre-filled pools for mutating ops; no static readonly inputs on Mono; one process per case group on Boehm; IL2CPP MakeGenericType fallback trap; priority+affinity cut spread 2x to 1.1x (Mono probe); ~25 micro benchmark categories worth porting (F12) |
| O09 | Runtime profiling workflow | https://github.com/dotnet/performance/blob/main/docs/profiling-workflow-dotnet-runtime.md | done | O05.md done (13 findings): full read of microbenchmark guidelines, runtime benchmarking and profiling workflows beyond C09, each rule mapped to Unity Performance Testing / Mono host / IL2CPP host; BDN overhead subtraction off by default since PR 3007 (corrects C09-F08); alignment bimodality, randomize only where CoV improves >30%; pre-filled pools for mutating ops; no static readonly inputs on Mono; one process per case group on Boehm; IL2CPP MakeGenericType fallback trap; priority+affinity cut spread 2x to 1.1x (Mono probe); ~25 micro benchmark categories worth porting (F12) |
| O10 | BenchmarkDotNet | https://github.com/dotnet/BenchmarkDotNet | done | O10.md done (11 findings, probes on Unity Mono x86 Editor exe and x64 player DLL host): BDN runs on Unity 6.6 standalone Mono with unityjit BCL (0.15.8 via .NET Framework host + custom Mono path + MonoBclPath; in-process Emit/NoEmit; 0.16-preview.2 host on Unity Mono), corrects M01-F10; default toolchain on Mono host fails validation, .NET Core host CS1069; MemoryDiagnoser 0 on Unity, Gen columns one Boehm counter; DisassemblyDiagnoser needs binutils, ignores MONO_PATH; no IL2CPP/Burst toolchain (issue 1860); 0.15.8 still subtracts overhead, 0.16 previews do not; method rules to port F06-F09 (pilot 2% clock error + 500 ms, warmup 4 flips, 99.9% CI half-width < 2%, Tukey RemoveUpper, unroll 16, report baseline, mValue, Mann-Whitney); F10 knowledge errors |
| O11 | BenchmarkDotNet documentation | https://benchmarkdotnet.org/ | done | O10.md done (11 findings, probes on Unity Mono x86 Editor exe and x64 player DLL host): BDN runs on Unity 6.6 standalone Mono with unityjit BCL (0.15.8 via .NET Framework host + custom Mono path + MonoBclPath; in-process Emit/NoEmit; 0.16-preview.2 host on Unity Mono), corrects M01-F10; default toolchain on Mono host fails validation, .NET Core host CS1069; MemoryDiagnoser 0 on Unity, Gen columns one Boehm counter; DisassemblyDiagnoser needs binutils, ignores MONO_PATH; no IL2CPP/Burst toolchain (issue 1860); 0.15.8 still subtracts overhead, 0.16 previews do not; method rules to port F06-F09 (pilot 2% clock error + 500 ms, warmup 4 flips, 99.9% CI half-width < 2%, Tukey RemoveUpper, unroll 16, report baseline, mValue, Mann-Whitney); F10 knowledge errors |
| O12 | BenchmarkDotNet disassembly diagnostics | https://benchmarkdotnet.org/articles/features/disassembler.html | done | O10.md done (11 findings, probes on Unity Mono x86 Editor exe and x64 player DLL host): BDN runs on Unity 6.6 standalone Mono with unityjit BCL (0.15.8 via .NET Framework host + custom Mono path + MonoBclPath; in-process Emit/NoEmit; 0.16-preview.2 host on Unity Mono), corrects M01-F10; default toolchain on Mono host fails validation, .NET Core host CS1069; MemoryDiagnoser 0 on Unity, Gen columns one Boehm counter; DisassemblyDiagnoser needs binutils, ignores MONO_PATH; no IL2CPP/Burst toolchain (issue 1860); 0.15.8 still subtracts overhead, 0.16 previews do not; method rules to port F06-F09 (pilot 2% clock error + 500 ms, warmup 4 flips, 99.9% CI half-width < 2%, Tukey RemoveUpper, unroll 16, report baseline, mValue, Mann-Whitney); F10 knowledge errors |
| O13 | Intel VTune Profiler | https://www.intel.com/content/www/us/en/developer/tools/oneapi/vtune-profiler.html | done | O13.md done (11 findings; amd.com unreachable: uProf Intel support and EULA unverified; no profiler installed or run): native C# profiling in 6.6 needs IL2CPP; Unity Mono players emit no perf map/jitdump (Windows: only ETW names Mono JIT frames); IL2CPP symbols from BackUpThisFolder PDB + Editor engine PDBs, C# lines only with --emit-source-mapping; Burst release exports hashed names, Force Debug Information adds PDB; counters: VTune (Intel, Windows), uProf (AMD), perf (Linux), simpleperf (Android, in NDK r27c); VTune non-Intel works except hardware event sampling; no maintained Tracy Unity integration; knowledge pc.md/profiling-tools.md errors; C06-F22 --jitmap cannot work |
| O14 | AMD uProf | https://www.amd.com/en/developer/uprof.html | done | O13.md done (11 findings; amd.com unreachable: uProf Intel support and EULA unverified; no profiler installed or run): native C# profiling in 6.6 needs IL2CPP; Unity Mono players emit no perf map/jitdump (Windows: only ETW names Mono JIT frames); IL2CPP symbols from BackUpThisFolder PDB + Editor engine PDBs, C# lines only with --emit-source-mapping; Burst release exports hashed names, Force Debug Information adds PDB; counters: VTune (Intel, Windows), uProf (AMD), perf (Linux), simpleperf (Android, in NDK r27c); VTune non-Intel works except hardware event sampling; no maintained Tracy Unity integration; knowledge pc.md/profiling-tools.md errors; C06-F22 --jitmap cannot work |
| O15 | Tracy Profiler | https://github.com/wolfpld/tracy | done | O13.md done (11 findings; amd.com unreachable: uProf Intel support and EULA unverified; no profiler installed or run): native C# profiling in 6.6 needs IL2CPP; Unity Mono players emit no perf map/jitdump (Windows: only ETW names Mono JIT frames); IL2CPP symbols from BackUpThisFolder PDB + Editor engine PDBs, C# lines only with --emit-source-mapping; Burst release exports hashed names, Force Debug Information adds PDB; counters: VTune (Intel, Windows), uProf (AMD), perf (Linux), simpleperf (Android, in NDK r27c); VTune non-Intel works except hardware event sampling; no maintained Tracy Unity integration; knowledge pc.md/profiling-tools.md errors; C06-F22 --jitmap cannot work |
| O16 | Linux perf | https://perf.wiki.kernel.org/ | done | O13.md done (11 findings; amd.com unreachable: uProf Intel support and EULA unverified; no profiler installed or run): native C# profiling in 6.6 needs IL2CPP; Unity Mono players emit no perf map/jitdump (Windows: only ETW names Mono JIT frames); IL2CPP symbols from BackUpThisFolder PDB + Editor engine PDBs, C# lines only with --emit-source-mapping; Burst release exports hashed names, Force Debug Information adds PDB; counters: VTune (Intel, Windows), uProf (AMD), perf (Linux), simpleperf (Android, in NDK r27c); VTune non-Intel works except hardware event sampling; no maintained Tracy Unity integration; knowledge pc.md/profiling-tools.md errors; C06-F22 --jitmap cannot work |


## P

Unity 6.7 manual (6000.7), read as a diff against the 6.6 manual page by page (Markdown page variants). Classes: changed-in-6.7, new-in-6.7, missing-for-6.6. Evidence E1 unless a finding says otherwise.

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| P01 | What's new in Unity 6.7, upgrade guide, 6000.7.0f1 release notes | https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67 | done | P01.md (39 findings, index of 6.7 changes): also https://unity.com/releases/editor/whats-new/6000.7.0f1 and https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides; experimental CoreCLR player, Collections in an engine module, Fast Enter Play Mode default, Burst ARM64 fixes, static batching off in new projects |
| P02 | Scripting, programming environment, extending the Editor | https://docs.unity.com/en-us/engine/6000.7/manual/scripting | done | P02.md (9 findings): link.substitutions.xml and link.attributes.xml, Smart Strings, PropertyPath allocation, Mathf vs Mathematics results, MSBuild compilation, OnCode* callbacks |
| P03 | Analysis, best-practice guides, troubleshooting, glossary | https://docs.unity.com/en-us/engine/6000.7/manual/analysis | done | P03.md (27 findings): Project Auditor upgrade and CoreCLR analyses, GPU Resident Drawer analysis, CoreCLR GC, job timeline; also https://docs.unity.com/en-us/engine/6000.7/manual/best-practice-guides |
| P04 | UI Toolkit, accessibility, localization, input | https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits | done | P04.md (27 findings): PanelRenderer, UI Toolkit batching and markers, binding cost, Localization Runtime, uGUI layout, Input System timing |
| P05 | Platforms, building and publishing, Editor, XR, multiplayer, services | https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific | done | P05.md (36 findings): Web Maximum Size Reduction, URP on-tile deferred in XR, D3D12 device fallback rules, Dedicated Server stripping, Build Analysis window, Android JNI costs, CoreCLR and .NET Preview API levels |
| P06 | Render pipelines, cameras, post-processing | https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines | done | P06.md (24 findings): URP upscaler priority list, DLSS/FSR/MetalFX in URP, dynamic batching, SSAO volume override, on-tile post-processing |
| P07 | Physics, audio, video, animation, GameObjects, scenes, assets | https://docs.unity.com/en-us/engine/6000.7/manual/audio | done | P07.md (33 findings): audio performance section, scriptable audio effects, rig optimization, TransformHandle, background loading budgets, AssetBundle costs |
| P08 | Packages list | https://docs.unity.com/en-us/engine/6000.7/manual/packages-list | done | P08.md (17 findings): core package changes, Burst compiler build, Performance Testing harness fixes, Project Auditor rules 3.2.0, Netcode packages, Addressables 4.x |
| P09 | Lighting, materials and shaders, visual effects, environments | https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview | done | P09.md (29 findings): Surface Cache GI, Enlighten deprecated, URP SSR, keyword dynamic branching, shader build settings, variant memory, texture streaming budget |
| P10 | Unity 2D | https://docs.unity.com/en-us/engine/6000.7/manual/unity2d | done | P10.md (21 findings): Physics Core 2D components and callback costs, Rigidbody2D costs, Tilemap and SRP Batcher, 2D lights, Sprite Mask batching |

## Q

git-amend YouTube channel (Unity C# programming), auto-generated caption transcripts downloaded by the user. One video URL per finding.

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| Q01 | git-amend transcripts, part 00 (91 videos) | https://www.youtube.com/@git-amend | done | Q01.md (12 findings): CanvasGroup alpha claim vs ui/canvas-splitting.md (probe), property bags attribute, RenderMeshInstanced in URP, ComputePenetration, Unity CLI in CI |
| Q02 | git-amend transcripts, part 01 (91 videos) | https://www.youtube.com/@git-amend | done | Q02.md (11 findings): OnCode* lifecycle attributes, CullingGroup, Allocator.Domain, ContactModifyEvent, Jobs Profiler package, memory snapshots from code, AudioSource pooling |

## R

Nick Chapsas YouTube channel (.NET and C#), auto-generated caption transcripts downloaded by the user. .NET/CoreCLR claims are evidence, never Unity rules.

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| R01 | Nick Chapsas transcripts, part 00 (291 videos) | https://www.youtube.com/@nickchapsas | done | R01.md (4 findings): List predicate methods, Regex backtracking and timeouts, expression-bodied properties, enum generator allocations |
| R02 | Nick Chapsas transcripts, part 01 (296 videos) | https://www.youtube.com/@nickchapsas | done | R02.md (6 findings): Find vs FirstOrDefault, Task forwarding, async lambdas becoming async void, ImmutableCollectionsMarshal |
| R03 | Nick Chapsas transcripts, part 02 (300 videos) | https://www.youtube.com/@nickchapsas | done | R03.md (1 finding): exception rethrown at each await level in async chains |

## S

Unity libraries named in the Q sources (tweening, observable collections, DI containers), read from their repositories, docs and vendor benchmarks. Vendor figures are claims, not our measurements.

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| S01 | PrimeTween, DOTween, LitMotion, ObservableCollections, VContainer, Reflex, Extenject | https://github.com/KyryloKuzyk/PrimeTween | done | S01.md (11 findings): PrimeTween license and pool capacity, vendor tween benchmarks, UnsafeUtility pin API obsolete in 6.7 and throwing on CoreCLR, backend #if chains and CoreCLR, VContainer 1.20.0 static reset, ObservableCollections.R3 allocation; also https://github.com/Cysharp/ObservableCollections, https://github.com/hadashiA/VContainer, https://github.com/gustavopsantos/Reflex, https://github.com/Mathijs-Bakker/Extenject |

## Z

Secondary sources discovered while researching. Added by batch; same columns.

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |

| Z001 | Announcing .NET Standard 2.1 | https://devblogs.microsoft.com/dotnet/announcing-net-standard-2-1/ | skipped | covered by A12 (Z001) |

| Z002 | The future of .NET Standard | https://devblogs.microsoft.com/dotnet/the-future-of-net-standard/ | skipped | covered by A12 (Z001) |

| Z003 | Cross-platform targeting for .NET libraries | https://learn.microsoft.com/en-us/dotnet/standard/library-guidance/cross-platform-targeting | skipped | covered by A12 (Z001) |

| Z004 | netstandard2.1 API list | https://github.com/dotnet/standard/blob/v2.1.0/docs/versions/netstandard2.1.md | skipped | covered by A13 (Z001) |

| Z005 | UnityCsReference 6000.6 compilers (rsp parsing) | https://github.com/Unity-Technologies/UnityCsReference/tree/6000.6/Editor/Mono/Scripting/Compilers | done | Z001: Development Build flag adds DEBUG TRACE DEVELOPMENT_BUILD UNITY_ASSERTIONS ENABLE_PROFILER, never changes /optimize; variants per code |

| Z006 | UnityCsReference 6000.6 EditorCompilation.cs | https://github.com/Unity-Technologies/UnityCsReference/blob/6000.6/Editor/Mono/Scripting/ScriptCompilation/EditorCompilation.cs | done | Z001: Editor Code Optimization changes only /optimize (146 defines identical) |

| Z007 | Unity mono fork method-to-ir.c | https://github.com/Unity-Technologies/mono/blob/unity-main/mono/mini/method-to-ir.c | done | read by Z group 1 (see Z007.md) |

| Z008 | Unity mono fork driver.c | https://github.com/Unity-Technologies/mono/blob/unity-main/mono/mini/driver.c | done | read by Z group 1 (see Z007.md) |

| Z009 | C# compiler options | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-options/ | skipped | covered by A03 (Z001) |

| Z010 | IL2CPP Internals: garbage collector integration | https://unity.com/blog/engine-platform/il2cpp-internals-garbage-collector-integration | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z011 | IL2CPP Internals: P/Invoke wrappers | https://unity.com/blog/engine-platform/il2cpp-internals-pinvoke-wrappers | skipped | covered or historical: reason per row in Z011.md triage table |

| Z012 | IL2CPP full generic sharing (Unity 2022.1) | https://unity.com/blog/engine-platform/il2cpp-full-generic-sharing-in-unity-2022-1-beta | skipped | covered or historical: reason per row in Z011.md triage table |

| Z013 | dotnet/standard netstandard 2.1 ref source | https://github.com/dotnet/standard/tree/release/3.0/src/netstandard/ref | skipped | covered by A11 (Z001) |

| Z014 | dotnet/dotnet-api-docs XML | https://github.com/dotnet/dotnet-api-docs | skipped | covered by A11 (Z001) |

| Z015 | Unity Mono JIT intrinsics.c | https://github.com/Unity-Technologies/mono/blob/unity-main/mono/mini/intrinsics.c | skipped | covered by F10-F02, A11-F07, F02-F10, F05-F08 |

| Z016 | Unity Mono gc.cs | https://github.com/Unity-Technologies/mono/blob/unity-main/mcs/class/referencesource/mscorlib/system/gc.cs | skipped | covered by A11-F06, D20-F03, D20-F05 |

| Z017 | Scripting symbol reference | https://docs.unity3d.com/6000.6/Documentation/Manual/scripting-symbol-reference.html | done | Z001: defines per build type and variant; UNITY_64 missing on Android, iOS, Web |

| Z018 | EditorAssembliesCompatibilityLevel | https://docs.unity3d.com/6000.6/Documentation/ScriptReference/EditorAssembliesCompatibilityLevel.html | done | Z001: EditorAssembliesCompatibilityLevel applies only to Editor-only assemblies |

| Z019 | Unity mono simd-intrinsics.c | https://github.com/Unity-Technologies/mono/blob/unity-main/mono/mini/simd-intrinsics.c | skipped | covered by A07-F19, D06-F01 |

| Z020 | Unity mono branch unity-6000.6-mbe | https://github.com/Unity-Technologies/mono/tree/unity-6000.6-mbe | done | read by Z group 1 (see Z007.md) |

| Z021 | Unity mono PR 2257 (GCHandle/IntPtr inlining) | https://github.com/Unity-Technologies/mono/pull/2257 | done | read by Z group 1 (see Z007.md) |

| Z022 | Unity mono commit 20030fc5 (JIT phase timers) | https://github.com/Unity-Technologies/mono/commit/20030fc59537993f386896d33eb026451efe0198 | done | read by Z group 1 (see Z007.md) |

| Z023 | Relationships between language features and library types | https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/relationships-between-language-and-library | skipped | covered by A03-F01, A14-F02, A02, A15 (Z001) |

| Z024 | C# language versioning | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-versioning | skipped | covered by A01, A14, A17 (Z001) |

| Z025 | csharplang Language-Version-History | https://github.com/dotnet/csharplang/blob/main/Language-Version-History.md | skipped | covered by A01, A14, A17 (Z001) |

| Z026 | Roslyn Language Feature Status | https://github.com/dotnet/roslyn/blob/main/docs/Language%20Feature%20Status.md | skipped | features Unity's C# 9 compiler cannot use (Z001) |

| Z027 | Roslyn breaking changes for .NET 10 | https://github.com/dotnet/roslyn/blob/main/docs/compilers/CSharp/Compiler%20Breaking%20Changes%20-%20DotNet%2010.md | skipped | features Unity's C# 9 compiler cannot use (Z001) |

| Z028 | csharplang C# 15 proposals | https://github.com/dotnet/csharplang/tree/main/proposals/csharp-15.0 | skipped | features Unity's C# 9 compiler cannot use (Z001) |

| Z029 | .NET Standard 2.1 planning doc | https://github.com/dotnet/standard/blob/v2.1.0/docs/planning/netstandard-2.1/README.md | skipped | covered by A13 (Z001) |

| Z030 | dotnet/standard PR 821 | https://github.com/dotnet/standard/pull/821 | skipped | covered by A13 (Z001) |

| Z031 | dotnet/runtime SharedArrayPool.cs | https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Buffers/SharedArrayPool.cs | done | Z031-F02: Shared lock-free only for first array per size per thread; miss locks all 12 stacks; >1,048,576 elements never pooled; Create() slower |

| Z032 | apisof.net | https://apisof.net | skipped | covered by A11-F01 (Z001) |

| Z033 | dotnet/csharpstandard (draft-v9) | https://github.com/dotnet/csharpstandard | skipped | covered by A16-F01 (Z001) |

| Z034 | Unity mono class-init.c | https://github.com/Unity-Technologies/mono/blob/unity-main/mono/metadata/class-init.c | done | read by Z group 2 (see Z016.md) |

| Z035 | Unity Mono jit-icalls.c (mono_ldftn) | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/mini/jit-icalls.c | done | read by Z group 2 (see Z016.md) |

| Z036 | Unity Mono mini-trampolines.c | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/mini/mini-trampolines.c | done | read by Z group 2 (see Z016.md) |

| Z037 | Unity Mono mini-amd64.c | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/mini/mini-amd64.c | done | read by Z group 2 (see Z016.md) |

| Z038 | Unity Mono metadata (marshal.c, metadata.c) | https://github.com/Unity-Technologies/mono/tree/unity-6000.6-mbe/mono/metadata | done | read by Z group 2 (see Z016.md) |

| Z039 | Unity Mono object.c (module cctor) | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/metadata/object.c | done | read by Z group 2 (see Z016.md) |

| Z040 | Roslyn PR 66081 length-based switch dispatch | https://github.com/dotnet/roslyn/pull/66081 | done | Z040-F01: length-based string switch 1.2-2.2x faster than hashed on IL2CPP, beats Dictionary at 8 keys; switch hash is per-assembly FNV-1a |

| Z041 | Roslyn PR 61414 CreateSpan for array init | https://github.com/dotnet/roslyn/pull/61414 | done | Z040-F02: array initializer rules at Roslyn 85262f5f (zeros never stored; block copy needs >2 non-default constants) |

| Z042 | Roslyn PR 71261 CreateSpan for stackalloc | https://github.com/dotnet/roslyn/pull/71261 | done | Z040-F02: stackalloc init needs 3+ initializers; equal bytes = one initblk; wider types one store per element (no CreateSpan) |

| Z043 | Roslyn PR 58288 cache static method group delegates | https://github.com/dotnet/roslyn/pull/58288 | skipped | covered by earlier findings (see Z040 triage) |

| Z044 | Roslyn Lowering at Unity's commit | https://github.com/dotnet/roslyn/tree/85262f5f51be12867c1c2776d7a2be55251c04be/src/Compilers/CSharp/Portable/Lowering | done | Z040-F06: lowering cross-check agrees with A14, A16, A18, M05; tuple-literal switch never builds the ValueTuple |

| Z045 | ECMA-335 augments | https://github.com/dotnet/runtime/blob/main/docs/design/specs/Ecma-335-Augments.md | skipped | needs C# 11 or later, not in Unity's C# 9 (Z040) |

| Z046 | Byref-like generics design | https://github.com/dotnet/runtime/blob/main/docs/design/features/byreflike-generics.md | skipped | needs C# 11 or later, not in Unity's C# 9 (Z040) |

| Z047 | InlineArrayAttribute issue 61135 | https://github.com/dotnet/runtime/issues/61135 | skipped | needs C# 11 or later, not in Unity's C# 9 (Z040) |

| Z048 | Collection-literals working group notes | https://github.com/dotnet/csharplang/tree/main/meetings/working-groups/collection-literals | skipped | needs C# 11 or later, not in Unity's C# 9 (Z040) |

| Z049 | NLinq (struct-functor LINQ) | https://github.com/agocke/NLinq | done | Z040-F04/F05: struct functor pipelines 2-8x a loop; IL2CPP generic nesting >6 levels silently becomes _fshared (3-6x slower) |

| Z050 | C# standard ref-safe contexts | https://github.com/dotnet/csharpstandard/blob/draft-v8/standard/variables.md#972-ref-safe-contexts | skipped | covered by earlier findings (see Z040 triage) |

| Z051 | Blittable and non-blittable types | https://learn.microsoft.com/en-us/dotnet/framework/interop/blittable-and-non-blittable-types | skipped | covered or historical: reason per row in Z011.md triage table |

| Z052 | Default marshalling for strings | https://learn.microsoft.com/en-us/dotnet/framework/interop/default-marshalling-for-strings | skipped | covered or historical: reason per row in Z011.md triage table |

| Z053 | SimplestPluginExample | https://github.com/Unity-Technologies/SimplestPluginExample | skipped | repo moved to Unity-Technologies/DesktopSamples (MIT); covered by A01-F30, D17-F05, C06-F18 (Z011) |

| Z054 | mimalloc | https://github.com/microsoft/mimalloc | done | Z011-F08: 6.6 players ship mimalloc v3.3 snapshot (Win x64/ARM64, Android, Web); cross-thread free is one atomic push, reuse waits for owner thread |

| Z055 | .NET memory model | https://github.com/dotnet/runtime/blob/main/docs/design/specs/Memory-model.md | done | Z055: IL2CPP clang deletes plain-field polling loops, MSVC spins forever; publication = two plain stores, no barrier |

| Z056 | Unity Mono memory-access.c | https://github.com/Unity-Technologies/mono/blob/457d27eb9a99b8e6e7de464bf19a29ed9e2f30f1/mono/mini/memory-access.c | done | read by Z group 2 (see Z016.md) |

| Z057 | Unity Mono mini-arm64.c | https://github.com/Unity-Technologies/mono/blob/457d27eb9a99b8e6e7de464bf19a29ed9e2f30f1/mono/mini/mini-arm64.c | skipped | covered by A19-F02, F03, F10 |

| Z058 | Unity Mono Buffer.cs | https://github.com/Unity-Technologies/mono/blob/457d27eb9a99b8e6e7de464bf19a29ed9e2f30f1/mcs/class/corlib/ReferenceSources/Buffer.cs | done | read by Z group 2 (see Z016.md) |

| Z059 | Introduction to DOTS concepts (Unity 6 edition) | https://unity.com/resources/dots-concepts-features-samples-resources-unity-6 | skipped | Appendix I ('Misconceptions about DOTS and Unity Entities', pp. 40-46 of the 2025 Unity 6 edition) read from Z094's copy of the same PDF (Z656): Z094- |

| Z060 | Entities 6.6 manual | https://docs.unity3d.com/Packages/com.unity.entities@6.6/manual/index.html | skipped | covered by B16, B13-F23 (Z059) |

| Z061 | CoreCLR and .NET Modernization thread | https://discussions.unity.com/t/coreclr-and-net-modernization-unite-2024/1519272/346 | skipped | covered by B13-F16, K12-F06 (Z059) |

| Z062 | Burst float precision and determinism | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/float-precision-determinism | done | Z059: float mode belongs to the entry point; Deterministic ignores FloatPrecision.Low; ARMv7 no FTZ |

| Z063 | Burst building projects | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/building-projects | done | Z059: dispatch fallback = lowest target without CPU check; keep SSE2; 6.6 x64 default SSE2+AVX2 (IL) |

| Z064 | Burst compilation warnings | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/compilation-warnings | done | Z059: Burst 2.0.0 has 4 warnings (BC1305, BC1322, BC1370, BC1371) and info BC10590 |

| Z065 | Burst debugging and profiling tools | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/debugging-profiling-tools | skipped | covered by B01-F06, B01-F14, O13 (Z059) |

| Z066 | Burst Inspector | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/editor-burst-inspector | skipped | covered by B01-F14 (Z059) |

| Z067 | Collections allocator benchmarks | https://docs.unity3d.com/Packages/com.unity.collections@6.6/manual/allocator-benchmarks.html | done | Z059: harness mismatch (Schedule().Complete() vs Run()); Temp ~ Rewindable single-thread |

| Z068 | Collections container performance comparison | https://docs.unity3d.com/Packages/com.unity.collections@6.6/manual/performance-comparison-containers.html | done | Z059: container comparison conditions |

| Z069 | Burst Arm Neon intrinsics reference (6.6) | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/csharp-burst-intrinsics/neon | skipped | covered by G14-F01, I08-F03 (rechecked) (Z069) |

| Z070 | Unity.Burst.Intrinsics Scripting API (6.6) | https://docs.unity.com/en-us/engine/6000.6/script-reference/unity/burst/intrinsics | skipped | covered by B06-F01, G14-F01, I11-F10 (Z069) |

| Z071 | LLVM loop vectorizer | https://llvm.org/docs/Vectorizers.html#loop-vectorizer | skipped | covered by H02-F01, H02-F10, B06-F13 (Z069) |

| Z072 | LLVM LangRef parameter attributes | https://llvm.org/docs/LangRef.html#parameter-attributes | skipped | covered by B08-F02, H03-F11, H03-F15 (Z069) |

| Z073 | LLVM Vectorizers runtime pointer checks | https://llvm.org/docs/Vectorizers.html#runtime-checks-of-pointers | done | Z069-F03: LLVM 21 runtime alias checks cap 128; each check raises the vector path's minimum trip count (15 checks: 28 elements on SSE4 vs 4 with NoAlias) |

| Z074 | Burst static read-only fields and static constructors | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/csharp-language-support/csharp-static-read-only-support | skipped | covered by B03-F06..F09 (Z059) |

| Z075 | Burst function pointers | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/csharp-language-support/csharp-function-pointers | skipped | covered by B03-F27, B19-F24/F25 (Z059) |

| Z076 | Burst generic jobs | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/burst/compilation/generic-jobs | skipped | covered by B03-F16 (Z059) |

| Z077 | UnityCsReference Modules/Mathematics (6000.6) | https://github.com/Unity-Technologies/UnityCsReference/tree/6000.6/Modules/Mathematics | skipped | covered by B15-F01 (Z069) |

| Z078 | Unity.Mathematics tests | https://github.com/Unity-Technologies/Unity.Mathematics/tree/master/src/Tests/Tests | done | Z069-F08: Mathematics Random tests miss near-zero first draws of small consecutive seeds |

| Z079 | SLEEF | https://sleef.org | done | Z069-F06: per-function math.* routing to SLEEF or inlined kernels at Standard/Low/High; Low changes only sin, cos, pow, exp10, fmod |

| Z080 | SMHasher / MurmurHash3 | https://github.com/aappleby/smhasher | done | Z069-F07: fmix32 bucket and avalanche numbers, Burst cost; quantize float3 to int3 before hashing |

| Z081 | Entities 6.6 PerformanceTests (local package) | com.unity.entities/Unity.Entities.PerformanceTests | skipped | later phase; tests exist in local built-in Entities package (Z059) |

| Z082 | Mike Acton, A Data Oriented Approach to Using Component Systems | https://youtu.be/p65Yt20pw0g?t=1446 | skipped | video without transcript (Z059) |

| Z083 | Know Thine Implicit Allocations (Toub) | https://devblogs.microsoft.com/pfxteam/know-thine-implicit-allocations/ | done | F06 (lambda in a generic method: cached per instantiation under Unity's Roslyn 4.10 at C# 9, checked by IL and a run; the 2012 claim is outdated); the |

| Z084 | Async Performance: Understanding the Costs of Async and Await | http://msdn.microsoft.com/en-us/magazine/hh456402.aspx | done | Z084-F06: async cost model checked on Unity Mono x64 |

| Z085 | Source-generated P/Invokes design | https://github.com/dotnet/runtime/blob/main/docs/design/features/source-generator-pinvokes.md | skipped | covered or historical: reason per row in Z011.md triage table |

| Z086 | LibraryImportGenerator compatibility | https://github.com/dotnet/runtime/blob/main/docs/design/libraries/LibraryImportGenerator/Compatibility.md | skipped | covered or historical: reason per row in Z011.md triage table |

| Z087 | Span spec (corefxlab) | https://github.com/dotnet/corefxlab/blob/master/docs/specs/span.md | done | Z040-F03: linked 6.6 IL2CPP span index is an intrinsic (one unsigned compare), equal to arrays; Mono span loop ~1.5x array |

| Z088 | Memory spec (corefxlab) | https://github.com/dotnet/corefxlab/blob/master/docs/specs/memory.md | skipped | covered by earlier findings (see Z040 triage) |

| Z089 | Mono cooperative suspend | https://www.mono-project.com/docs/advanced/runtime/docs/coop-suspend/ | skipped | covered by F11-F07, confirmed by --version (Z016) |

| Z090 | Linux perf JIT interface | https://git.kernel.org/cgit/linux/kernel/git/namhyung/linux-perf.git/tree/tools/perf/Documentation/jit-interface.txt | done | read by O13 (perf map format; Unity Mono players cannot emit one) |

| Z091 | dotnet/runtime microbenchmark skill | https://github.com/dotnet/runtime/blob/main/.github/skills/microbenchmark/SKILL.md | skipped | C02-F24 read this skill and states what carries into Unity; O05-F10 covers its runtime-exclusion advice; file last changed 2026-09-30, before C02's re |

| Z092 | dotnet/runtime vectorization skill | https://github.com/dotnet/runtime/tree/main/.github/skills/vectorization | skipped | covered by C07, C12, B06, I11 (Z092) |

| Z093 | dotnet/runtime code-review skill | https://github.com/dotnet/runtime/tree/main/.github/skills/code-review | skipped | review process for dotnet/runtime PRs (independent reading, severity levels); its performance rules live in `.github/instructions`, already read by C0 |

| Z094 | UnityCsReference at tag 6000.6.11f1 | https://github.com/Unity-Technologies/UnityCsReference/tree/6000.6.11f1 | done | Used for Z094-F02, F07, F10 (tag 6000.6.11f1 = bd985037); the general reading of this source is B19 (branch 6000.6, 6000.6.12f1 head) |

| Z095 | Unity Reference-Only License | https://unity3d.com/legal/licenses/Unity_Reference_Only_License | done | License terms recorded in the header: v1.1 of 2018-03-27 allows reproduction and use only to inspect functionality for understanding or improving the  |

| Z096 | Previous full vectorization guideline | https://github.com/dotnet/runtime/blob/82d6d4678a8dc4661d2ab134cc1ff28922ae9f68/docs/coding-guidelines/vectorization-guidelines.md | skipped | covered by C07, C12, B06, I11 (Z092) |

| Z097 | BoundedMemory (dotnet/runtime test utility) | https://github.com/dotnet/runtime/blob/main/src/libraries/Common/tests/TestUtilities/System/Buffers/BoundedMemory.Creation.cs | skipped | C07-F07 (guard-page bounds testing; Unity has no `BoundedMemory`) |

| Z098 | dotnet/runtime vectorization tracking issue | https://github.com/dotnet/runtime/issues/64451 | skipped | covered by C07, C12, B06, I11 (Z092) |

| Z099 | dotnet/runtime GC hole PR | https://github.com/dotnet/runtime/pull/73768 | skipped | C07-F15 (the `LastIndexOf` GC hole) |

| Z100 | BenchmarkDotNet memory randomization | https://github.com/dotnet/BenchmarkDotNet/pull/1587 | skipped | O05-F02 (alignment randomization) |

| Z101 | dotnet/performance ResultsComparer | https://github.com/dotnet/performance/tree/main/src/tools/ResultsComparer | skipped | C09-F12 read ResultsComparer; Z091-F08 updates its statistics library (Perfolizer's tests are now obsolete) |

| Z102 | dotnet/performance BenchmarkDotNet guide | https://github.com/dotnet/performance/blob/main/docs/benchmarkdotnet.md | done | O10.md done (11 findings, probes on Unity Mono x86 Editor exe and x64 player DLL host): BDN runs on Unity 6.6 standalone Mono with unityjit BCL (0.15.8 via .NET Framework host + custom Mono path + MonoBclPath; in-process Emit/NoEmit; 0.16-preview.2 host on Unity Mono), corrects M01-F10; default toolchain on Mono host fails validation, .NET Core host CS1069; MemoryDiagnoser 0 on Unity, Gen columns one Boehm counter; DisassemblyDiagnoser needs binutils, ignores MONO_PATH; no IL2CPP/Burst toolchain (issue 1860); 0.15.8 still subtracts overhead, 0.16 previews do not; method rules to port F06-F09 (pilot 2% clock error + 500 ms, warmup 4 flips, 99.9% CI half-width < 2%, Tukey RemoveUpper, unroll 16, report baseline, mValue, Mann-Whitney); F10 knowledge errors |

| Z103 | dotnet/performance RecommendedConfig.cs | https://github.com/dotnet/performance/blob/main/src/harness/BenchmarkDotNet.Extensions/RecommendedConfig.cs | skipped | O05-F01 |

| Z104 | Akinshin, Stopwatch pitfalls | https://aakinshin.net/posts/stopwatch/#pitfalls | done | Z091-F06 (source read, plus Unity 6.6 measurements) |

| Z105 | BenchmarkDotNet How it works | https://benchmarkdotnet.org/articles/guides/how-it-works.html | skipped | O10-F06, O10-F07, O10-F08 (pilot, warm-up, stopping, overhead) |

| Z106 | Brendan Gregg skid-testing | https://github.com/brendangregg/skid-testing | skipped | C09-F14, M01-F11, O13-F10 (sample skid and how to read hardware-event profiles) |

| Z107 | dotnet/skills microbenchmarking skill | https://github.com/dotnet/skills/tree/main/plugins/dotnet-diag/skills/microbenchmarking | skipped | C12-F20 and C02-F24 read the skill; its BenchmarkDotNet steps have their Unity port in O10-F06 to O10-F09 |

| Z108 | dotnet/skills vectorization skill | https://github.com/dotnet/skills/blob/main/plugins/dotnet-advanced/skills/vectorization/SKILL.md | skipped | covered by C07, C12, B06, I11 (Z092) |

| Z109 | dotnet/skills eval quality gate | https://github.com/dotnet/skills/blob/main/eng/eval-quality/README.md | skipped | plugin-evaluation design, no Unity rule; C12-F22 holds the ideas |

| Z110 | dotnet/skills analysis eval fixtures | https://github.com/dotnet/skills/tree/main/tests/dotnet-diag/analyzing-dotnet-performance/fixtures | skipped | eval fixtures for the same design; C12-F22 |

| Z111 | Unity mono reference-source Regex.cs | https://github.com/Unity-Technologies/mono/blob/unity-main/mcs/class/referencesource/System/regex/system/text/regularexpressions/Regex.cs | done | read for C12-F11 |

| Z112 | Unity mono object.c (IMT) | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/metadata/object.c | done | read for C10-F07 |

| Z113 | Unity mono mini-generic-sharing.c | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/mini/mini-generic-sharing.c | done | read for C10-F08 |

| Z114 | Unity mono marshal-ilgen.c | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/metadata/marshal-ilgen.c | done | read for C10-F10 |

| Z115 | Unity mono intrinsics.c | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/mini/intrinsics.c | skipped | covered by F10-F02, A11-F07, F02-F10, F05-F08 |

| Z116 | Scalable Statistics Counters (Dice, Lev, Moir) | https://dl.acm.org/doi/10.1145/2486159.2486182 | skipped | covered (Z055 triage) |

| Z117 | dotnet/designs platform-intrinsics | https://github.com/dotnet/designs/blob/main/accepted/2018/platform-intrinsics.md | done | Z092: design rationale checked against Burst |

| Z118 | dotnet/runtime PR 108153 (deabstraction) | https://github.com/dotnet/runtime/pull/108153 | skipped | PR read (merged 2024-10-02, merge 6906730c): RyuJIT devirtualizes and inlines `IList<T>`/`IEnumerable<T>` calls on arrays of non-shared element types, |

| Z119 | dotnet/runtime deep-dive blog list | https://github.com/dotnet/runtime/blob/main/docs/deep-dive-blog-posts.md | skipped | list read (dotnet/runtime `docs/deep-dive-blog-posts.md`, last commit 80dbb9f0, 2025-09-10): the ten 'Performance Improvements in .NET Core 2.0 to .NE |

| Z120 | Unity Mono boehm-gc.c at the shipped merge | https://github.com/Unity-Technologies/mono/blob/457d27eb9a99b8e6e7de464bf19a29ed9e2f30f1/mono/metadata/boehm-gc.c | done | read for D04 |

| Z121 | Unity bdwgc at the Mono submodule commit | https://github.com/Unity-Technologies/bdwgc/tree/1113fefc4ba0e895767ac780d84e9e456fd624db | done | read for D04 |

| Z122 | C# memory safety feature specification (unsafe-evolution) | https://github.com/dotnet/csharplang/blob/main/proposals/unsafe-evolution.md | skipped | needs C# 11 or later, not in Unity's C# 9 (Z040) |

| Z123 | CLR code guide | https://github.com/dotnet/runtime/blob/main/docs/coding-guidelines/clr-code-guide.md | skipped | already read by C06 (C06-F20, F21, F25; holders, contracts, GC-hole rules under C06 Excluded): CoreCLR VM C++ rules with no Unity C# counterpart |

| Z124 | dotnet/runtime issue #109677 | https://github.com/dotnet/runtime/issues/109677 | done | issue read (tracking list of about 35 RyuJIT bounds-check cases: loops, multi-dimensional arrays, `nint` indices, `i + cns`, manual checks, ref-struct |

| Z125 | dotnet/runtime issue #91662 | https://github.com/dotnet/runtime/issues/91662 | done | Z055: misaligned Interlocked faults on ARM64 (both backends); x64 atomic within a cache line |

| Z126 | SharpFuzz | https://github.com/Metalnem/sharpfuzz | skipped | covered or triage only (see Z126 triage) |

| Z127 | dotnet/docs SIMD article source and snippets | https://github.com/dotnet/docs/blob/main/docs/standard/simd.md | done | read for D06 |

| Z128 | D07 sample code gist | https://gist.github.com/tannergooding/ed5783418a857c1cbeb95b5b0f95754e | done | read for D06 |

| Z129 | Unity mono class-init.c | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/metadata/class-init.c | done | read for D06 |

| Z130 | Unity mono simd-intrinsics.c | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/mini/simd-intrinsics.c | done | read for D06 |

| Z131 | TensorPrimitives implementation | https://github.com/dotnet/runtime/tree/main/src/libraries/System.Numerics.Tensors | skipped | covered by E07-F24, D06-F10 (Z131) |

| Z132 | Unity mono monitor.c | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/metadata/monitor.c | done | read for C11 |

| Z133 | Unity mono msvc/libgc.vcxproj | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/msvc/libgc.vcxproj | done | read for C11 |

| Z134 | Unity mono mini (amd64, arm64, method-to-ir) | https://github.com/Unity-Technologies/mono/tree/unity-6000.6-mbe/mono/mini | done | read for C11 |

| Z135 | bdwgc gcdescr.md | https://github.com/ivmai/bdwgc/blob/master/docs/gcdescr.md | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z136 | dotnet/sdk NetAnalyzers source | https://github.com/dotnet/sdk/tree/main/src/Microsoft.CodeAnalysis.NetAnalyzers | done | read for D01 (main 20befcbb) |

| Z137 | NetAnalyzers release table | https://github.com/dotnet/sdk/blob/main/src/Microsoft.CodeAnalysis.NetAnalyzers/src/Microsoft.CodeAnalysis.NetAnalyzers/AnalyzerReleases.Shipped.md | done | Z126: NetAnalyzers 10.0.405 loads in 6.6 |

| Z138 | NetAnalyzers configuration options | https://github.com/dotnet/sdk/blob/main/src/Microsoft.CodeAnalysis.NetAnalyzers/docs/analyzer-configuration.md | done | Z126: one .globalconfig per assembly, is_global = true required, no merge, .editorconfig ignored |

| Z139 | Microsoft.Unity.Analyzers | https://github.com/microsoft/Microsoft.Unity.Analyzers | done | N04.md (13 findings): Meziantou 3.0.323 last loadable (roslyn4.8), MUA 1.28.0 loads and USP suppressors work; MA0004/0016/0008 misfit Unity, MA0192 boxes on Mono, MA0031 allocates |

| Z140 | Unity Manual: analyzer scope and diagnostics | https://docs.unity3d.com/6000.6/Documentation/Manual/analyzer-scope-and-diagnostics.html | done | Z126: Assets-subfolder analyzer attaches to all assemblies incl. packages; Info diagnostics never reach Console (no /errorlog) |

| Z141 | Unity built-in analyzers (local) | Editor/Data/Tools/BuildPipeline/Unity.Analyzers/ | done | N04.md (13 findings): Meziantou 3.0.323 last loadable (roslyn4.8), MUA 1.28.0 loads and USP suppressors work; MA0004/0016/0008 misfit Unity, MA0192 boxes on Mono, MA0031 allocates |

| Z142 | Microsoft.CodeAnalysis.PerformanceSensitiveAnalyzers | https://www.nuget.org/packages/Microsoft.CodeAnalysis.PerformanceSensitiveAnalyzers | done | Z126: PSA loads up to 3.11.0-beta1.26226.5; reports only in [PerformanceSensitive] members; 3.12/5.0 fail silently (CS8032) |

| Z143 | dotnet/runtime issue 49944 | https://github.com/dotnet/runtime/issues/49944 | skipped | covered or triage only (see Z126 triage) |

| Z144 | dotnet/docs source of C# performance pages | https://github.com/dotnet/docs/tree/main/docs/csharp/advanced-topics/performance | done | read for D08 |

| Z145 | dotnet/runtime ArrayMemoryPool | https://github.com/dotnet/runtime/tree/main/src/libraries/System.Memory/src/System/Buffers | skipped | covered by D08-F09 (Z031) |

| Z146 | C# 11 low-level struct improvements spec | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-11.0/low-level-struct-improvements | skipped | covered by earlier findings (see Z040 triage) |

| Z147 | ref struct types language reference | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/ref-struct | skipped | covered by earlier findings (see Z040 triage) |

| Z148 | Unity-Technologies/corefx at the Mono submodule commit | https://github.com/Unity-Technologies/corefx/tree/5b4edb9b0a721aed60c9c8ddeed441bdd7451e42 | done | read for D12 |

| Z149 | Writing Faster Managed Code: Know What Things Cost | https://learn.microsoft.com/en-us/previous-versions/dotnet/articles/ms973852(v=msdn.10) | skipped | Historical: .NET 1.1 cost table on a 1.1 GHz Pentium III (Jan Gray, June 2003). Unity facts per category: calls and inlining A07, A08, F05-F06; casts  |

| Z150 | Performance Tips and Tricks in .NET Applications | https://learn.microsoft.com/en-us/previous-versions/dotnet/articles/ms973839(v=msdn.10) | skipped | Historical (.NET 1.x, August 2001): exceptions M03-F06, D12-F06, J06-F22; interop transitions D17; rectangular vs jagged arrays E04-F06; the rest is A |

| Z151 | dotnet/runtime CoreCLR ValueType.cs | https://github.com/dotnet/runtime/blob/main/src/coreclr/System.Private.CoreLib/src/System/ValueType.cs | skipped | covered by D12-F01 (Z031) |

| Z152 | When to use a thread-safe collection | https://learn.microsoft.com/en-us/dotnet/standard/collections/thread-safe/when-to-use-a-thread-safe-collection | done | read for D14 |

| Z153 | SpinWait | https://learn.microsoft.com/en-us/dotnet/standard/threading/spinwait | done | read for D14 |

| Z154 | The managed thread pool | https://learn.microsoft.com/en-us/dotnet/standard/threading/the-managed-thread-pool | done | read for D14 |

| Z155 | How to: Speed up small loop bodies | https://learn.microsoft.com/en-us/dotnet/standard/parallel-programming/how-to-speed-up-small-loop-bodies | done | read for D14 |

| Z156 | mono/corefx System.Collections.Concurrent @5b4edb9b | https://github.com/mono/corefx/tree/5b4edb9b0a721aed60c9c8ddeed441bdd7451e42/src/System.Collections.Concurrent/src/System/Collections/Concurrent | done | read for D14 |

| Z157 | Unity mono referencesource threading | https://github.com/Unity-Technologies/mono/tree/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mcs/class/referencesource/mscorlib/system/threading | done | read for D14 |

| Z158 | Unity mono threadpool-worker-default.c | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/metadata/threadpool-worker-default.c | done | read for D14 |

| Z159 | Go internal/cpu cpu_arm64.go | https://github.com/golang/go/blob/master/src/internal/cpu/cpu_arm64.go | done | read for D14 |

| Z160 | crossbeam CachePadded | https://github.com/crossbeam-rs/crossbeam/blob/master/crossbeam-utils/src/cache_padded.rs | done | read for D14 |

| Z161 | Custom partitioners for PLINQ and TPL | https://learn.microsoft.com/en-us/dotnet/standard/parallel-programming/custom-partitioners-for-plinq-and-tpl | skipped | covered (Z055 triage) |

| Z162 | Intel 64 and IA-32 Optimization Reference Manual | https://www.intel.com/content/dam/www/public/us/en/documents/manuals/64-ia-32-architectures-optimization-manual.pdf | done | Z162-F05 (PAUSE latency, spatial prefetcher, false-sharing threshold); read from the 248966-051US (October 2026) text extract G07 made, no new downloa |

| Z163 | Mono blog: ARM64 icache | https://www.mono-project.com/news/2016/09/12/arm64-icache/ | done | F01 (Kumpera and Urban, 2016-09-12; checked against Unity mono 2afa1186) |

| Z164 | Charsets and marshalling | https://learn.microsoft.com/en-us/dotnet/standard/native-interop/charset | done | Z011-F09: CharSet.Auto is UTF-8 on Mono, UTF-16 on IL2CPP outside Windows |

| Z165 | Type marshalling | https://learn.microsoft.com/en-us/dotnet/standard/native-interop/type-marshalling | skipped | covered or historical: reason per row in Z011.md triage table |

| Z166 | Customizing structure marshalling | https://learn.microsoft.com/en-us/dotnet/standard/native-interop/customize-struct-marshalling | done | Z011-F10, F11: IL2CPP marshals struct array fields as SAFEARRAY; StructLayout.Size honored for non-blittable types |

| Z167 | Disabled runtime marshalling | https://learn.microsoft.com/en-us/dotnet/standard/native-interop/disabled-marshalling | skipped | covered or historical: reason per row in Z011.md triage table |

| Z168 | Unity mono etw-profiler.c | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/metadata/etw-profiler.c | done | read for D20 |

| Z169 | Unity mono icall-eventpipe.c | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/metadata/icall-eventpipe.c | done | read for D20 |

| Z170 | Unity mono gc.c | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/metadata/gc.c | done | read for D20 |

| Z171 | Unity mono unity-utils.c | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/metadata/unity-utils.c | done | read for D20 |

| Z172 | Unity mono referencesource gc.cs | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mcs/class/referencesource/mscorlib/system/gc.cs | done | read for D20 |

| Z173 | Unity mono WeakReference_T.cs | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mcs/class/corlib/System/WeakReference_T.cs | done | read for D20 |

| Z174 | .NET GC runtime config | https://learn.microsoft.com/en-us/dotnet/core/runtime-config/garbage-collector | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z175 | Unity ScriptReference GarbageCollector | https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Scripting.GarbageCollector.html | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z176 | Unity Manual profiler counters reference | https://docs.unity3d.com/6000.6/Documentation/Manual/profiler-counters-reference.html | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z177 | Profiling tools group; its first source, a paid profiler, was taken out | none | done | Z177.md |

| Z178 | InspectCode command-line tool | https://www.jetbrains.com/help/resharper/InspectCode.html | done | read for N01 |

| Z179 | ReSharper Heap Allocations Viewer plugin | https://github.com/controlflow/resharper-heapview | done | N05.md (16 findings): Roslynator 5.0.1 (roslyn4.7), ErrorProne Core 0.7.0-beta.1 and Structs 0.6.1-beta.1 load in 6.6; RCS1077 wrong on Unity LINQ, enable RCS1080/RCS1198; EPS threshold 80 B; HeapView IDE-only |

| Z180 | JetBrains code annotation attributes reference | https://www.jetbrains.com/help/rider/Reference__Code_Annotation_Attributes.html | done | Z126: JetBrains annotation attributes with perf weight |

| Z181 | Custom == operator, should we keep it? (Unity blog) | https://blogs.unity3d.com/2014/05/16/custom-operator-should-we-keep-it/ | done | Z094-F03 (6.6 player and Editor timings, thread rule); semantics already in A09-F01, A09-F02, N02-F05 |

| Z182 | 10000 Update() calls (Unity blog) | https://blogs.unity3d.com/2015/12/23/1k-update-calls/ | done | Z094-F04 (6.6 per-call numbers on both backends); qualitative rule in A09-F14, K04-F19 |

| Z183 | Camera.main is slow (Unity support) | https://support.unity3d.com/hc/en-us/articles/115000227183-Camera-main-is-slow | done | Z094-F05 (6.6 timings). The support article now returns 404 (old and new hosts); its content is the pre-2019.4.9 behaviour already superseded by B19-F |

| Z184 | Optimizing garbage collection in Unity games (Unity tutorial) | https://unity3d.com/learn/tutorials/topics/performance-optimization/optimizing-garbage-collection-unity-games | skipped | URL is gone (learn.unity.com 404); its content lives on in 'Fixing Performance Problems - 2019.3' (read). Every claim is covered for 6.6: collection t |

| Z185 | JetBrains/resharper-unity wiki | https://github.com/JetBrains/resharper-unity/wiki | skipped | The wiki (head 51be7cb1, Home last edited 2020-03-26, 'Performance critical context and costly methods' 2023-07-07) holds 33 pages that are older copi |

| Z186 | dotnet/corefx#35364 BitArray Get/Set | https://github.com/dotnet/corefx/pull/35364 | done | read for E02 |

| Z187 | dotnet/coreclr#20771 fused range check | https://github.com/dotnet/coreclr/pull/20771 | done | read for E02 |

| Z188 | dotnet/coreclr#22118 BitOperations | https://github.com/dotnet/coreclr/pull/22118 | done | read for E02 |

| Z189 | mono/corefx at Unity's pinned commit | https://github.com/mono/corefx/tree/5b4edb9b0a721aed60c9c8ddeed441bdd7451e42 | done | read for E02 |

| Z190 | Using .NET hardware intrinsics API to accelerate machine learning scenarios | https://devblogs.microsoft.com/dotnet/using-net-hardware-intrinsics-api-to-accelerate-machine-learning-scenarios/ | skipped | covered by C07, C12, B06, I11 (Z092) |

| Z191 | Performance Improvements in .NET Core (2.0) | https://blogs.msdn.microsoft.com/dotnet/2017/06/07/performance-improvements-in-net-core/ | done | F05 |

| Z192 | Unity mono System common.sources | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mcs/class/System/common.sources | done | read for E03 |

| Z193 | Unity mono type-checking.c | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/mini/type-checking.c | done | read for E03 |

| Z194 | mono/corert ArraySortHelper.CoreRT.cs | https://github.com/mono/corert/blob/11136ad55767485063226be08cfbd32ed574ca43/src/System.Private.CoreLib/src/System/Collections/Generic/ArraySortHelper.CoreRT.cs | done | read for E03 |

| Z195 | mono/corefx Regex.cs at 5b4edb9b | https://github.com/mono/corefx/blob/5b4edb9b0a721aed60c9c8ddeed441bdd7451e42/src/System.Text.RegularExpressions/src/System/Text/RegularExpressions/Regex.cs | done | read for E03 |

| Z196 | Regex Performance Improvements in .NET 5 | https://devblogs.microsoft.com/dotnet/regex-performance-improvements-in-net-5/ | skipped | covered by E03-F16, E05-F16, E07-F27 (Z131) |

| Z197 | Async ValueTask Pooling in .NET 5 | https://devblogs.microsoft.com/dotnet/async-valuetask-pooling-in-net-5/ | done | Z084-F07: Awaitable keeps up to 10,000 boxes per thread, copies state machine twice per await; AsyncMethodBuilderAttribute public in 6.6 |

| Z198 | dotnet/runtime#32994 (Latin1Utility) | https://github.com/dotnet/runtime/pull/32994 | done | Z131 (F01-F06; see triage) |

| Z199 | dotnet/runtime#406 (Dictionary fastmod) | https://github.com/dotnet/runtime/pull/406 | skipped | covered by I06-F01, E05-F08 (Z092) |

| Z200 | ErrorProne.NET hackathon branch | https://github.com/SergeyTeplyakov/ErrorProne.NET/tree/hackathon | done | read for N05 (f454c37) |

| Z201 | Heap Allocation Analyzer (RoslynClrHeapAllocationAnalyzer) | https://github.com/microsoft/RoslynClrHeapAllocationAnalyzer | done | Z126: original Heap Allocation Analyzer archived (2020); PSA is its maintained form |

| Z202 | Heap Allocations Viewer on JetBrains Marketplace | https://plugins.jetbrains.com/plugin/9223-heap-allocations-viewer | skipped | covered or triage only (see Z126 triage) |

| Z203 | Boxing occurrence in C# (Stack Overflow) | http://stackoverflow.com/questions/7995606/boxing-occurrence-in-c-sharp | skipped | Boxing cases (answers 2011-2013): `GetType()` on a struct K08-F11; non-overridden `ValueType` methods via `constrained.` A16; `T == null` on unconstra |

| Z204 | mono/corert at 11136ad5 | https://github.com/mono/corert/tree/11136ad55767485063226be08cfbd32ed574ca43 | done | read for E01 |

| Z205 | dotnet/coreclr#14527 partitioned timer queues | https://github.com/dotnet/coreclr/pull/14527 | done | Z084-F04: Unity Timer re-sorts all live timers per firing (24 ms at 10,000) |

| Z206 | dotnet/coreclr#12819 CancellationTokenSource rewrite | https://github.com/dotnet/coreclr/pull/12819 | done | Z084-F05: CancellationTokenSource costs per source, registration, linked source, CancelAfter |

| Z207 | dotnet/coreclr#13105 async state machine box | https://github.com/dotnet/coreclr/pull/13105 | done | Z084-F01/F02: suspending async Task allocates 4 objects, 296 B; 480 B per chain level on main thread |

| Z208 | dotnet/coreclr#13314 loop block layout | https://github.com/dotnet/coreclr/pull/13314 | skipped | covered by E01-F04 (Z084) |

| Z209 | dotnet/coreclr#12894 ecvt re-implementation | https://github.com/dotnet/coreclr/pull/12894 | skipped | covered by E01-F16, F10-F04, F02-F06 (Z084) |

| Z210 | dotnet/coreclr#17391 ToLower/ToUpper fast paths | https://github.com/dotnet/coreclr/pull/17391 | skipped | covered by E01-F12, F02-F01 (Z084) |

| Z211 | dotnet/corefx#26087 Queue<T> Dequeue | https://github.com/dotnet/corefx/pull/26087 | done | Z031-F03: Mono does not inline Queue MoveNext; hand pow2 ring 2x Mono, 1.1-1.9x IL2CPP |

| Z212 | Unity Manual: Serialization rules analyzer reference | https://docs.unity3d.com/Manual/script-serialization-analyzer.html | skipped | covered or triage only (see Z126 triage) |

| Z213 | Unity Manual: Incompatible .NET API reference | https://docs.unity3d.com/Manual/dotnet-incompatible-api.html | skipped | covered or triage only (see Z126 triage) |

| Z214 | Unity Manual: Domain reloading | https://docs.unity3d.com/Manual/domain-reloading.html | done | Z126-F08: UAL0010-UAL0013 are errors; reset registration compiles into players |

| Z215 | Meziantou.Analyzer comparison with other analyzers | https://github.com/meziantou/Meziantou.Analyzer/blob/main/docs/comparison-with-other-analyzers.md | skipped | covered or triage only (see Z126 triage) |

| Z216 | Meziantou.Analyzer: Drop support for Roslyn 4.x | https://github.com/meziantou/Meziantou.Analyzer/commit/27cbef681bfa6ddaeb97ed68cb765004d589c113 | skipped | covered or triage only (see Z126 triage) |

| Z217 | Optimize struct performances using StructLayout (Meziantou blog) | https://www.meziantou.net/optimize-struct-performances-using-structlayout.htm | skipped | covered or triage only (see Z126 triage) |

| Z218 | Faster remainders when the divisor is a constant (Lemire) | https://lemire.me/blog/2019/02/08/faster-remainders-when-the-divisor-is-a-constant-beating-compilers-and-libdivide | skipped | covered by I06-F01/F06 (Z131) |

| Z219 | Parsing floating-point numbers really fast in C++ (Lemire) | https://lemire.me/blog/2021/02/22/parsing-floating-point-numbers-really-fast-in-c | done | Z131 (F01-F06; see triage) |

| Z220 | csFastFloat | https://github.com/CarlVerret/csFastFloat | done | Z131 (F01-F06; see triage) |

| Z221 | SIMD-friendly algorithms for substring searching (Mula) | http://0x80.pl/articles/simd-strfind.html | done | Z131 (F01-F06; see triage) |

| Z222 | Regular Expression Improvements in .NET 7 | https://devblogs.microsoft.com/dotnet/regular-expression-improvements-in-dotnet-7 | skipped | covered by E03-F16, E05-F16, E07-F27 (Z131) |

| Z223 | Euclidean Affine Functions (Neri, Schneider) | https://arxiv.org/pdf/2102.06959.pdf | skipped | no game hot-path case; code GPL-3.0 (Z092) |

| Z224 | Unity mono branch-opts.c at 2afa1186 | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/mini/branch-opts.c | done | read for E06 |

| Z225 | SIMD byte lookup, universal algorithm (Mula) | http://0x80.pl/articles/simd-byte-lookup.html#universal-algorithm | done | Z131 (F01-F06; see triage) |

| Z226 | Validating hex parse (Mula, 2022) | http://0x80.pl/notesen/2022-01-17-validating-hex-parse.html#algorithm-3-by-geoff-langdale | done | Z131 (F01-F06; see triage) |

| Z227 | Computing the number of digits of an integer even faster (Lemire) | https://lemire.me/blog/2021/06/03/computing-the-number-of-digits-of-an-integer-even-faster/ | done | Z092-F02: Willets digit count 1.5-2x faster than compare chain on x64 Mono with varying lengths |

| Z228 | Three optimization tips for C++ (Alexandrescu) | https://engineering.fb.com/2013/03/15/developer-tools/three-optimization-tips-for-c/ | done | Z092-F03: hand int formatting 3-15x faster than TryFormat; FixedString.Append(int) 120-690 ns |

| Z229 | lemire/fastrange | https://github.com/lemire/fastrange | skipped | covered by I06-F07 (Z092) |

| Z230 | Arm64 Performance Improvements in .NET 8 | https://devblogs.microsoft.com/dotnet/this-arm64-performance-in-dotnet-8 | done | F06 (.NET 8 post, Kunal Pathak, 2023-10-03); Mono ARM64 `csel`/`ldp` gaps already in E06-F04, E06-F07, E07-F05 |

| Z231 | Intel JCC erratum mitigation paper | https://www.intel.com/content/dam/support/us/en/documents/processors/mitigations-jump-conditional-code-erratum.pdf | done | Z162-F06; the white paper is a PDF and was not opened: its content was taken from Intel support article 000055650 (reviewed 2025-01-30) and Microsoft' |

| Z232 | String Interpolation in C# 10 and .NET 6 (Toub) | https://devblogs.microsoft.com/dotnet/string-interpolation-in-c-10-and-net-6/ | skipped | Interpolated string handlers are C# 10 (Unity is C# 9): E04-F20, E06-F10 |

| Z233 | .NET memory-safety design | https://github.com/dotnet/designs/blob/main/accepted/2025/memory-safety/memory-safety.md | skipped | needs C# 11 or later, not in Unity's C# 9 (Z040) |

| Z234 | What's new in C# 15, memory safety | https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15#memory-safety | skipped | needs C# 11 or later, not in Unity's C# 9 (Z040) |

| Z235 | dotnet/roslyn#82729 span range lowering | https://github.com/dotnet/roslyn/pull/82729 | skipped | Unity's Roslyn predates it; probed in A18-F01, E09-F10 (Z040) |

| Z236 | How async/await really works in C# (Toub) | https://devblogs.microsoft.com/dotnet/how-async-await-really-works/ | skipped | covered by E01-F09, F07, J06, Z084-F01/F02 (Z084) |

| Z237 | runtime-async PRs (dotnet/runtime) | https://github.com/dotnet/runtime/issues?q=label%3Aruntime-async%20is%3Apr | skipped | covered by E09-F02 (CoreCLR-only runtime-async) (Z084) |

| Z238 | .NET MAUI moves to CoreCLR in .NET 11 | https://devblogs.microsoft.com/dotnet/dotnet-maui-moves-to-coreclr-in-dotnet-11/ | skipped | CoreCLR-only: MAUI's .NET 11 switch from Mono to CoreCLR on Android and iOS; Unity 6.6 runs its own Mono fork and IL2CPP, and Unity's CoreCLR plan is  |

| Z239 | Put a DPAD on that GC! | https://devblogs.microsoft.com/dotnet/put-a-dpad-on-that-gc/ | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z240 | LSRA heuristic tuning | https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/jit/lsra-heuristic-tuning.md | skipped | CoreCLR-only: RyuJIT LSRA heuristic tuning document; Unity's Mono JIT has its own linear-scan allocator (A07-F03), IL2CPP's register allocation belong |

| Z241 | Conversation about crossgen2 | https://devblogs.microsoft.com/dotnet/conversation-about-crossgen2/ | skipped | CoreCLR-only: crossgen2/ReadyToRun design conversation; the AOT baseline-ISA point is covered by C11 (BOTR vectors-and-intrinsics) and H01-F12 (IL2CPP |

| Z242 | Unity mono local-propagation.c at 2afa1186 | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/mini/local-propagation.c | done | read for E07 |

| Z243 | Teddy in AsciiStringSearchValuesTeddyBase.cs | https://github.com/dotnet/runtime/blob/122d97b4674681745a0c335ace2c5231b1da7a96/src/libraries/System.Private.CoreLib/src/System/SearchValues/Strings/AsciiStringSearchValuesTeddyBase.cs#L17-L94 | skipped | covered by E07-F25 (Z131) |

| Z244 | intel/hyperscan | https://github.com/intel/hyperscan | skipped | native C library, never a dependency; Teddy idea in E07-F25 |

| Z245 | Arm64 Performance Improvements in .NET 7 | https://devblogs.microsoft.com/dotnet/Arm64-performance-improvements-in-dotnet-7/ | done | F06 (.NET 7 post, 2022-09-12); barrier and LSE items mapped through Z055-F04, F07 |

| Z246 | Arm64 Performance in .NET 5 | https://devblogs.microsoft.com/dotnet/Arm64-performance-in-net-5/ | done | F06 (.NET 5 post, 2020-09-02); library items covered by E03-F10, volatile hoist by Z055-F04 |

| Z247 | Dynamically adapting to application sizes (DATAS) | https://maoni0.medium.com/dynamically-adapting-to-application-sizes-2d72fcb6f1ea | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z248 | BurntSushi/rebar | https://github.com/BurntSushi/rebar | skipped | CoreCLR Regex benchmark harness; Unity runs pre-.NET 5 interpreter (E03-F16) |

| Z249 | Unity mono support/zlib-helper.c at 2afa1186 | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/support/zlib-helper.c | done | read for E08 |

| Z250 | dotnet/runtime PR 104822 BufferedStream.WriteByte | https://github.com/dotnet/runtime/pull/104822 | skipped | covered by E08-F16 (Z084) |

| Z251 | Unity-Technologies/zlib | https://github.com/Unity-Technologies/zlib | skipped | covered by E08-F16 (plain zlib 1.3.1 plus IL2CPP symbol renaming) (Z084) |

| Z252 | dotnet/runtime PR 107333 copy-on-write listener array | https://github.com/dotnet/runtime/pull/107333 | skipped | covered by E08-F18 (Z084) |

| Z253 | dotnet/runtime PR 116175 span hashing | https://github.com/dotnet/runtime/pull/116175 | skipped | covered by E08-F20 (Z084) |

| Z254 | dotnet/runtime PR 111834 Stopwatch.StartNew | https://github.com/dotnet/runtime/pull/111834 | skipped | covered by E08-F17 (CoreCLR-only escape analysis) (Z084) |

| Z255 | UnityCsReference branch 6000.6 | https://github.com/Unity-Technologies/UnityCsReference/tree/6000.6 | done | read for K03 |

| Z256 | Choosing between class and struct (Microsoft) | https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/choosing-between-class-and-struct | skipped | Page updated 2023-10-03, a 2008 reprint (Framework Design Guidelines 2nd ed.) that itself warns it may be out of date. Each cost claim is settled for  |

| Z257 | Unity PlayerLoop explained (tsubakit1, 2018) | https://tsubakit1.hateblo.jp/entry/2018/04/17/233000 | done | Z094-F06 (the 6.6 player loop as shipped); the 2018.1 post itself is historical (Experimental namespace, seven phases, no timings) |

| Z258 | Heap Explorer | https://github.com/pschraut/UnityHeapExplorer | done | Z094-F10 |

| Z259 | UniTask v2 design article (Cygames, 2020) | https://tech.cygames.co.jp/archives/3417/ | skipped | J06-F01 to F07 (UniTask builder, pooled runners, single await, unlimited pool, Debug-build class state machines), K04-F14, K04-F15 (context capture),  |

| Z260 | UnityCsReference Scripting @6000.6.11f1 (UnitySynchronizationContext, Coroutine bindings) | https://github.com/Unity-Technologies/UnityCsReference/tree/6000.6.11f1/Runtime/Export/Scripting | done | read for K04 |

| Z261 | Unity corefx StringBuilder.cs at 5b4edb9b | https://github.com/Unity-Technologies/corefx/blob/5b4edb9b0a721aed60c9c8ddeed441bdd7451e42/src/Common/src/CoreLib/System/Text/StringBuilder.cs | done | read for K04 |

| Z262 | IL2CPP Internals: method calls | https://blog.unity.com/technology/il2cpp-internals-method-calls | skipped | covered or historical: reason per row in Z011.md triage table |

| Z263 | IL2CPP optimizations: devirtualization | https://blog.unity.com/technology/il2cpp-optimizations-devirtualization | done | read by Z group 3 (see Z011.md) |

| Z264 | Is sealed Not Worked As Said Anymore In Unity 2018.3? (forum) | https://forum.unity.com/threads/il2cpp-is-sealed-not-worked-as-said-anymore-in-unity-2018-3.659017/#post-4412785 | done | read by Z group 3 (see Z011.md) |

| Z265 | Performance recommendations for Unity (Microsoft Mixed Reality) | https://learn.microsoft.com/en-us/windows/mixed-reality/develop/unity/performance-recommendations-for-unity | skipped | Page updated 2026-10-26 (HoloLens 2, UWP, Unity version not stated); every C# item is covered: `Camera.main` B19-F16, N02-F04 (the page's 'uses FindGa |

| Z266 | Understanding the Whys, Whats, and Whens of ValueTask | https://devblogs.microsoft.com/dotnet/understanding-the-whys-whats-and-whens-of-valuetask/ | done | read for E10 |

| Z267 | ConfigureAwait FAQ | https://devblogs.microsoft.com/dotnet/configureawait-faq/ | done | read for E10 |

| Z268 | ExecutionContext vs SynchronizationContext | https://devblogs.microsoft.com/dotnet/executioncontext-vs-synchronizationcontext/ | done | read for E10 |

| Z269 | await anything; | https://devblogs.microsoft.com/dotnet/await-anything/ | done | read for E10 |

| Z270 | New Task APIs in .NET 4.6 | https://devblogs.microsoft.com/dotnet/new-task-apis-in-net-4-6/ | done | read for E10 |

| Z271 | Processing tasks as they complete | https://devblogs.microsoft.com/dotnet/processing-tasks-as-they-complete/ | done | read for E10 |

| Z272 | Gallery of Processor Cache Effects (Ostrovsky) | https://igoro.com/archive/gallery-of-processor-cache-effects/ | skipped | I01-F09 (examples 1-3: cache lines, cache sizes), I01-F30 (example 4: dependency chains), I01-F13 (example 5: associativity), D14-F18 and knowledge/me |

| Z273 | The C# Memory Model in Theory and Practice, part 1 | https://learn.microsoft.com/en-us/archive/msdn-magazine/2012/december/csharp-the-csharp-memory-model-in-theory-and-practice | done | Z055: C# memory model checked against Mono and IL2CPP codegen |

| Z274 | The C# Memory Model in Theory and Practice, part 2 | https://learn.microsoft.com/en-us/archive/msdn-magazine/2013/january/csharp-the-csharp-memory-model-in-theory-and-practice-part-2 | done | Z055: x64 vs ARM64 ordering on Unity backends |

| Z275 | Patterns for Parallel Programming (Toub) | https://www.microsoft.com/en-us/download/details.aspx?id=19222 | done | Z083-F03, F04, F09: false-sharing timed on i7-5930K: plain 1.1-1.5x, Interlocked 4-17x, 64 B padding enough |

| Z276 | An Introduction to System.Threading.Channels | https://devblogs.microsoft.com/dotnet/an-introduction-to-system-threading-channels/ | done | Z055-F07: Channels absent; ConcurrentQueue poll or AwaitableCompletionSource |

| Z277 | Performance Improvements in .NET MAUI | https://devblogs.microsoft.com/dotnet/performance-improvements-in-dotnet-maui/ | skipped | post read (2022-06-07, Peppers): app-level .NET MAUI startup and size work on dotnet/runtime Mono (profiled AOT, assembly stores, lazy AOT image loadi |

| Z278 | Getting random numbers in a thread-safe way | https://devblogs.microsoft.com/dotnet/getting-random-numbers-in-a-thread-safe-way/ | skipped | covered (Z055 triage) |

| Z279 | Channels AsyncOperation (corefx) | https://github.com/dotnet/corefx/blob/89ab1e83a7e00d869e1580151e24f01226acaf3f/src/System.Threading.Channels/src/System/Threading/Channels/AsyncOperation.cs | done | Z055-F07: follow corefx AsyncOperation; Unity MRVTSC allocates a Tuple per completion |

| Z280 | ManualResetValueTaskSourceCore proposal | https://github.com/dotnet/corefx/issues/32664 | skipped | covered (Z055 triage) |

| Z281 | Clang SafeStack documentation | https://clang.llvm.org/docs/SafeStack.html | done | read by Z group 3 (see Z011.md) |

| Z282 | Unity Manual 5.4 IL2CPP page | https://docs.unity3d.com/540/Documentation/Manual/IL2CPP.html | skipped | covered or historical: reason per row in Z011.md triage table |

| Z283 | Roslyn wiki C# 6 exception filters | https://github.com/dotnet/roslyn/wiki/New-Language-Features-in-C%23-6#exception-filters | skipped | covered by earlier findings (see Z040 triage) |

| Z284 | needle-mirror/com.unity.test-framework.performance | https://github.com/needle-mirror/com.unity.test-framework.performance | skipped | O02-F01 to O02-F07 and K10-F01 state the 6.6.0 harness defaults from the local package source; earlier releases do not apply to Unity 6.6 |

| Z285 | needle-mirror/com.unity.test-framework | https://github.com/needle-mirror/com.unity.test-framework | skipped | O02-F09 (Test Runner players are always Development builds; how to get a release test player) |

| Z286 | Unity-Technologies/PerformanceBenchmarkReporter | https://github.com/Unity-Technologies/PerformanceBenchmarkReporter | skipped | O02-F11 (Benchmark Reporter: median against baseline at 15%) |

| Z287 | steve3003/unity-performance-benchmark | https://github.com/steve3003/unity-performance-benchmark | skipped | read at aef5d470eb55: a 2017 Unity 5.6 harness (interface `Run()`, an iterator calling it N times between `CustomSampler.Begin/End`, timings read from |

| Z288 | Path to CoreCLR, 2026: Upgrade Guide | https://discussions.unity.com/t/path-to-coreclr-2026-upgrade-guide/1714279 | done | read for K12 |

| Z289 | CoreCLR, Scripting, and Serialization Update, June 2026 | https://discussions.unity.com/t/coreclr-scripting-and-serialization-update-june-2026/1723299 | done | read for K12 |

| Z290 | CoreCLR, Scripting, and ECS Status Update, March 2026 | https://discussions.unity.com/t/coreclr-scripting-and-ecs-status-update-march-2026/1711852 | done | read for K12 |

| Z291 | The Path to CoreCLR #1, The Problem | https://discussions.unity.com/t/the-path-to-coreclr-1-the-problem/1733018 | done | read for K12 |

| Z292 | The Path to CoreCLR #2, Embedding CoreCLR | https://discussions.unity.com/t/the-path-to-coreclr-2-embedding-coreclr/1737339 | done | read for K12 |

| Z293 | The Path to CoreCLR #3, GC Safety | https://discussions.unity.com/t/the-path-to-coreclr-3-gc-safety-the-journey-begins/1740357 | done | read for K12 |

| Z294 | Boosting Android performance with LTO in Unity 6.5 | https://discussions.unity.com/t/boosting-android-performance-with-lto-optimizations-in-unity-6-5/1720008 | done | read for K12 |

| Z295 | The Future of Burst in Unity 6.6+ | https://discussions.unity.com/t/the-future-of-burst-in-unity-6-6/1712615 | done | read for K12 |

| Z296 | Unity 6.7 LTS is now available | https://unity.com/blog/unity-6.7-lts-is-now-available | done | read for K12 |

| Z297 | UNITY_64 and DEVELOPMENT_BUILD deprecation and Managed Code Variants | https://discussions.unity.com/t/unity-64-and-development-build-deprecation-and-managed-code-variants/1721546 | done | read by Z group 3 (see Z011.md) |

| Z298 | In parameters in Burst | https://unity.com/blog/engine-platform/in-parameters-in-burst | done | Z059: in-copy stays for non-readonly non-inlined member; arr[i] to in param copies per iteration |

| Z299 | Raising your game with Burst 1.7 | https://unity.com/blog/engine-platform/raising-your-game-with-burst-1-7 | skipped | historical (Burst 1.7, LLVM 12) (Z059) |

| Z300 | IL2CPP runtime performance improvements in Unity 2021.2 | https://blog.unity.com/es/engine-platform/il2cpp-runtime-performance-improvements-in-unity-2021-2 | skipped | covered or historical: reason per row in Z011.md triage table |

| Z301 | Unity 6 game optimization guides | https://unity.com/blog/unity-6-game-optimization-guides | skipped | Blog post (2024-11-11) only announces the Unity 6 e-books; no C# or GC content of its own. The two performance e-books are Z615 and Z616 |

| Z302 | Investigating Memory issues in Unity (Discussions) | https://discussions.unity.com/t/investigating-memory-issues-in-unity/1680721 | skipped | Covered: incremental GC barrier overhead L01-F06; incremental off L01-F08; `GCMode` Manual/Disabled L01-F11, D20-F06; native allocators and sizing A01 |

| Z303 | Understanding Memory Management in Unity (Discussions) | https://discussions.unity.com/t/understanding-memory-management-in-unity/1700107 | done | Z094-F01 (correction: block size and large-object threshold on mobile); the rest (non-moving conservative Boehm, dirty pages, unmapping after 6 collec |

| Z304 | stackalloc vs NativeArray for temp in jobs (Discussions) | https://discussions.unity.com/t/is-it-faster-to-create-stackalloc-arrays-or-nativearrays-for-temp-operations-inside-jobs/1581049 | done | Z059: stackalloc = __chkstk+memset; Temp = MallocTracked+memset+FreeTracked; loops identical |

| Z305 | How do Out, In, Ref params work with Burst? (Discussions) | https://discussions.unity.com/t/how-do-out-in-ref-params-work-with-burst/1571916 | skipped | covered by H03-F15, G02-F02, B03-F15, D08-F03, Z059-F09/F10 |

| Z306 | Removing s_Il2CppMethodInitialized from IL2CPP output (forum) | https://forum.unity.com/threads/removing-s_il2cppmethodinitialized-from-il2cpp-output.1593750/ | done | read by Z group 3 (see Z011.md) |

| Z307 | Enforced synchronous GC.Collect on scene load/unload (Discussions) | https://discussions.unity.com/t/enforced-synchronous-gc-collect-on-scene-load-unload/1534459 | done | Z094-F02 (players: what scene loads and `UnloadUnusedAssets` cost, measured); the thread's Editor-only setting is in K12 and the offline Manual |

| Z308 | Unity-Technologies/bdwgc at adbb5d9f | https://github.com/Unity-Technologies/bdwgc/tree/adbb5d9f63daa742274e67a9c95db3c91d39b1f3 | done | read for L01 |

| Z309 | Unity mono libgc.vcxproj at 2afa1186 | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/msvc/libgc.vcxproj | done | read for L01 |

| Z310 | GarbageCollector Scripting API (6.6) | https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/scripting/garbagecollector | done | read for L01 |

| Z311 | Garbage collector introduction (6.6 Manual) | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/garbage-collector | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z312 | Tracking garbage collection allocations (6.6 Manual) | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/track-garbage-collection | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z313 | Optimizing your code for managed memory (6.6 Manual) | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/optimizing-code-managed-memory | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z314 | C# unmanaged memory (6.6 Manual) | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/unmanaged-memory | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z315 | Web Player settings (6.6 Manual) | https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/class-player-settings-web-gl | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z316 | WebAssembly64 support (6.6 Manual) | https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/wasm-64bit-support | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z317 | Web multithreading with Burst (6.6 Manual) | https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/web-multithreading/burst | skipped | covered by A01-F40, B06-F16 (Z059) |

| Z318 | Resources.UnloadUnusedAssets (6.6 API) | https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/resources/unloadunusedassets | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z319 | Use object pooling to boost performance (Unity Learn) | https://learn.unity.com/course/design-patterns-unity-6/tutorial/use-object-pooling-to-boost-performance-of-c-scripts-in-unity | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z320 | Unity-Technologies/bdwgc (Unity fork) | https://github.com/Unity-Technologies/bdwgc | done | read for L08 (4314cf4a2b) |

| Z321 | Unity mono boehm-gc.c (unity-6000.6-mbe) | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/metadata/boehm-gc.c | done | read by Z group 4 (see Z010.md) |

| Z322 | Unity mono build.pl (unity-6000.6-mbe) | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/external/buildscripts/build.pl | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z323 | Unity mono ConditionalWeakTable.cs | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mcs/class/corlib/System.Runtime.CompilerServices/ConditionalWeakTable.cs | done | read by Z group 4 (see Z010.md) |

| Z324 | Boehm GC papers (Mostly Parallel GC, Space Efficient Conservative GC) | https://www.hboehm.info/gc/papers/ | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z325 | ivmai/bdwgc ChangeLog | https://github.com/ivmai/bdwgc/blob/master/ChangeLog | done | read by Z group 4 (see Z010.md) |

| Z326 | raspofabs/dodbooksourcecode (MIT) | https://github.com/raspofabs/dodbooksourcecode | done | Z326: triage only; DOD-book kernels nominated for later E5 ports (MIT) |

| Z327 | Pitfalls of Object Oriented Programming (Albrecht, GCAP 2009) | https://harmful.cat-v.org/software/OO_programming/_pdf/Pitfalls_of_Object_Oriented_Programming_GCAP_09.pdf | skipped | covered, background or triage only (see Z326 triage) |

| Z328 | Data-Oriented Design (Llopis, 2009) | https://gamesfromwithin.com/data-oriented-design | skipped | covered, background or triage only (see Z326 triage) |

| Z329 | What Every Programmer Should Know About Memory (Drepper) | https://www.akkadia.org/drepper/cpumemory.pdf | skipped | covered, background or triage only (see Z326 triage) |

| Z330 | Out of the Tar Pit (Moseley, Marks) | https://curtclifton.net/papers/MoseleyMarks06a.pdf | skipped | covered, background or triage only (see Z326 triage) |

| Z331 | Valgrind Cachegrind manual | https://valgrind.org/docs/manual/cg-manual.html | skipped | covered, background or triage only (see Z326 triage) |

| Z332 | Array Layouts for Comparison-Based Searching (Khuong, Morin) | https://arxiv.org/pdf/1509.05053.pdf | done | Z326-F01/F02: Eytzinger fastest in cache (Mono 1.6-2x, IL2CPP 1.3-1.4x); in RAM touch-ahead Eytzinger or S+ tree; Burst S+ tree 2.4-4.6x |

| Z333 | sslotin/amh-code | https://github.com/sslotin/amh-code | done | Z326: triage only; amh-code has no license, reference only |

| Z334 | Practical Trade-Offs for the Prefix-Sum Problem (Pibiri, Venturini) | https://arxiv.org/pdf/2006.14552.pdf | done | Z326-F04: linear scan to ~128 items, Fenwick beyond (6-70x at 512-16,384) when every pick follows an update |

| Z335 | Faster Remainder by Direct Computation (Lemire, Kaser, Kurz) | https://arxiv.org/pdf/1902.01961.pdf | skipped | covered, background or triage only (see Z326 triage) |

| Z336 | Anatomy of High-Performance Matrix Multiplication (Goto, van de Geijn) | https://www.cs.utexas.edu/~flame/pubs/GotoTOMS_revision.pdf | skipped | covered, background or triage only (see Z326 triage) |

| Z337 | SIMD-ized index of minimum (Mula) | http://0x80.pl/notesen/2018-10-03-simd-index-of-min.html | done | Z326-F03: Burst float4 math.select argmin 4-5x scalar, 2.6-3x I01-F24 block form; Mono/IL2CPP plain loop best |

| Z338 | Faster Population Counts Using AVX2 Instructions (Mula, Kurz, Lemire) | https://arxiv.org/pdf/1611.07612.pdf | done | Z326-F05: Harley-Seal 1.5-1.7x SWAR on Mono and IL2CPP; Burst math.countbits 0.25 ns/word AVX2 |

| Z339 | What Every Computer Scientist Should Know About Floating-Point Arithmetic (Goldberg) | https://www.itu.dk/~sestoft/bachelor/IEEE754_article.pdf | skipped | covered, background or triage only (see Z326 triage) |

| Z340 | Printing Floating-Point Numbers Quickly and Accurately (Loitsch, Grisu) | https://www.cs.tufts.edu/~nr/cs257/archive/florian-loitsch/printf.pdf | skipped | covered, background or triage only (see Z326 triage) |

| Z341 | LLVM AArch64ISelLowering.cpp | https://github.com/llvm/llvm-project/blob/7c3202eec3c6d33bd3cf1d42ec33a7ad87849789/llvm/lib/Target/AArch64/AArch64ISelLowering.cpp | skipped | AArch64ISelLowering.cpp at 7c3202ee was read by I01 for the estimate accuracy, step formulas and when LLVM uses `frecpe`/`frsqrte` (I01-F29, I01-F35,  |

| Z342 | UnityCsReference Mathf.cs (6000.6) | https://github.com/Unity-Technologies/UnityCsReference/blob/6000.6/Runtime/Export/Math/Mathf.cs | done | Z326-F07 |

| Z343 | On-Demand JSON (Keiser, Lemire) | https://arxiv.org/abs/2312.17149 | done | Z131-F07 |

| Z344 | Number Parsing at a Gigabyte per Second (Lemire) | https://arxiv.org/abs/2101.11408 | done | Z131 (F01-F06; see triage) |

| Z345 | Fast number parsing without fallback (Mushtak, Lemire) | https://arxiv.org/abs/2212.06644 | done | Z131 (F01-F06; see triage) |

| Z346 | fast_float | https://github.com/fastfloat/fast_float | done | Z131 (F01-F06; see triage) |

| Z347 | lemire/validateutf8-experiments | https://github.com/lemire/validateutf8-experiments | done | Z131 (F01-F06; see triage) |

| Z348 | simdutf | https://github.com/simdutf/simdutf | done | Z131 (F01-F06; see triage) |

| Z349 | Hoehrmann UTF-8 DFA decoder | http://bjoern.hoehrmann.de/utf-8/decoder/dfa/ | done | Z131 (F01-F06; see triage) |

| Z350 | Mula, SIMD byte lookup | http://0x80.pl/articles/simd-byte-lookup.html | done | Z131 (F01-F06; see triage) |

| Z351 | Faster Base64 using AVX2 (Mula, Lemire) | https://arxiv.org/abs/1704.00605 | done | Z131 (F01-F06; see triage) |

| Z352 | Highway instruction matrix | https://github.com/google/highway/blob/master/g3doc/instruction_matrix.md | skipped | covered by I11-F06, I11-F04, E07-F09 (Z092) |

| Z353 | Highway op wishlist | https://github.com/google/highway/blob/master/g3doc/op_wishlist.md | skipped | wishlist, nothing usable (Z092) |

| Z354 | Vectorized and performance-portable Quicksort (Blacher et al.) | https://arxiv.org/abs/2205.05982 | done | Z092-F07: vqsort partition on math.compress table-driven on SSE4/AVX2, branches on ARM64/SSE2; Burst port untimed |

| Z355 | VCL manual | https://github.com/vectorclass/manual | skipped | covered by I11 (Z092) |

| Z356 | dzaima intrinsics viewer | https://github.com/dzaima/intrinsics-viewer | skipped | lookup tool, no performance claim, MIT (Z092) |

| Z357 | SLEEF paper (Shibata, Petrogalli, IEEE TPDS 2020) | https://doi.org/10.1109/TPDS.2019.2960333 | skipped | covered by I17-F01..F07, Z069-F06 (Z069) |

| Z358 | Sollya (fpminimax) | https://www.sollya.org/ | skipped | covered by I17-F03 (tool triage) (Z069) |

| Z359 | Anatomy of High-Performance Many-Threaded Matrix Multiplication (IPDPS 2014) | https://github.com/flame/blis#citations | skipped | covered, background or triage only (see Z326 triage) |

| Z360 | BLIS PerformanceSmall.md | https://github.com/flame/blis/blob/master/docs/PerformanceSmall.md | skipped | covered, background or triage only (see Z326 triage) |

| Z361 | Eigen TopicAliasing and FixedSizeVectorizable docs | https://gitlab.com/libeigen/eigen/-/tree/master/doc | skipped | covered, background or triage only (see Z326 triage) |

| Z362 | PPC Chapter 2 assembly pages | https://ppc.cs.aalto.fi/ch2/ | skipped | covered, background or triage only (see Z326 triage) |

| Z363 | PPC Lecture 6 (parallel algorithms) | https://ppc.cs.aalto.fi/lecture6/ | skipped | covered, background or triage only (see Z326 triage) |

| Z364 | lemire/testingRNG | https://github.com/lemire/testingRNG | skipped | covered by I06-F11 (Z092) |

| Z365 | lemire/batched_random | https://github.com/lemire/batched_random | done | Z092: exact Lemire bounded random 1.5x NextInt; batching does not pay |

| Z366 | fast-pack/streamvbyte | https://github.com/fast-pack/streamvbyte | skipped | covered by I06-F13 (Z092) |

| Z367 | fast-pack/simdcomp | https://github.com/fast-pack/simdcomp | done | Z092-F08: simdcomp unpack needs one routine per bit width; untimed |

| Z368 | FastFilter/xor_singleheader | https://github.com/FastFilter/xor_singleheader | done | Z092: binary fuse filter 10-17 ns, 2-10x HashSet<ulong> |

| Z369 | Word-aligned Bloom filters (Lemire) | https://lemire.me/blog/2021/10/03/word-aligned-bloom-filters/ | done | Z092: word-aligned Bloom filter 10-17 ns |

| Z370 | Converting integers to fix-digit representations quickly (Lemire) | https://lemire.me/blog/2021/11/18/converting-integers-to-fix-digit-representations-quickly/ | done | Z092-F03: fixed-digit conversion |

| Z371 | simdutf/SimdBase64 | https://github.com/simdutf/SimdBase64 | done | Z131 (F01-F06; see triage) |

| Z372 | LLVM Vectorizers.rst at llvmorg-21.1.8 | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.8/llvm/docs/Vectorizers.rst | skipped | covered by H02 (llvmorg-21.1.8) (Z069) |

| Z373 | LLVM Vectorization Plan (VPlan) | https://llvm.org/docs/VectorizationPlan.html | skipped | covered by H02 Excluded (Z069) |

| Z374 | LLVM 21 X86TargetTransformInfo.cpp | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.8/llvm/lib/Target/X86/X86TargetTransformInfo.cpp | done | Z069-F01: Burst AVX2 target never auto-emits gathers (LLVM 21 needs AVX-512 or fast-gather tuning) |

| Z375 | LLVM 21 Loads.cpp | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.8/llvm/lib/Analysis/Loads.cpp | done | Z069-F02: early-exit search loops vectorize over static readonly arrays, min-capped stackalloc, local fixed-buffer struct copies |

| Z376 | LLVM 18.1.8 Vectorize sources | https://github.com/llvm/llvm-project/tree/llvmorg-18.1.8/llvm/lib/Transforms/Vectorize | done | H02-F13 read the LLVM 18.1.8 vectorizer sources and inferred which loops NDK clang cannot vectorize; F07 settles that inference by probe |

| Z377 | LLVM 21.1.0 release docs (Passes, LangRef) | https://releases.llvm.org/21.1.0/docs/Passes.html | skipped | covered by H03 (Z069) |

| Z378 | LLVM PassBuilderPipelines.cpp llvmorg-21.1.3 | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.3/llvm/lib/Passes/PassBuilderPipelines.cpp | skipped | covered by H03-F01, F05-F07, Z069-F04 (Z069) |

| Z379 | LLVM InlineCost.cpp llvmorg-21.1.3 | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.3/llvm/lib/Analysis/InlineCost.cpp | done | Z069-F04: inlining blockers: variable stackalloc, recursion, calls on throw paths; Hint/OptimizeFor.Size do not change threshold |

| Z380 | LLVM Transforms/Scalar llvmorg-21.1.3 (unroll, peel, unswitch, loop deletion) | https://github.com/llvm/llvm-project/tree/llvmorg-21.1.3/llvm/lib/Transforms/Scalar | done | Z069-F05: LLVM 21 peels the last iteration only in != loops, after vectorization; hand peel still needed |

| Z381 | AAPCS64 (ARM abi-aa) | https://github.com/ARM-software/abi-aa/blob/main/aapcs64/aapcs64.rst | done | Z162-F03, Z162-F04; abi-aa commit 353c2f24 (2026-10-29, CC-BY-SA-4.0), the same revision G02-F01 read |

| Z382 | System V AMD64 psABI | https://gitlab.com/x86-psABIs/x86-64-ABI | done | Z162-F04; `low-level-sys-info.tex` at gitlab commit e1ce0983 (2025-03-12), licence not stated on the file |

| Z383 | Microsoft x64 calling convention | https://learn.microsoft.com/en-us/cpp/build/x64-calling-convention | done | Z162-F04; Microsoft Learn page updated 2026-05-21 |

| Z384 | Microsoft __vectorcall | https://learn.microsoft.com/en-us/cpp/cpp/vectorcall | done | Z162-F04 (HVA rules are not used by Burst; Unity's boundaries use the C convention); page updated 2025-10-03 |

| Z385 | Android NDK ABIs | https://developer.android.com/ndk/guides/abis | done | Z162-F04, Z162-F02 (softfp float arguments, x86_64 = x86-64-v2, arm64 Armv8.0); page as served 2026-12-11, no date shown |

| Z386 | Agner Fog, NaN propagation | https://www.agner.org/optimize/nan_propagation.pdf | done | Z386-F01, Z386-F02 (min/max NaN semantics per ISA already in Z162-F01 and Z680-F05; NaN-to-int conversion in A16-F19 and Z163-F04; FloatMode.Fast NaN  |

| Z387 | OSACA | https://github.com/RRZE-HPC/OSACA | done | F09 (OSACA: license, targets, models, offline use on Burst and IL2CPP output) |

| Z388 | uiCA | https://uica.uops.info/ | done | F09 (uiCA: Intel-only, up to Rocket Lake, offline) |

| Z389 | LLVM 21 AArch64Processors.td | https://github.com/llvm/llvm-project/blob/release/21.x/llvm/lib/Target/AArch64/AArch64Processors.td | skipped | `AArch64Processors.td` (release/21.x) CPU-to-model map and the `generic` = Cortex-A510 model are in G14-F06, H05-F03 and H01-F11; F05 adds the subtarg |

| Z390 | Compiler Explorer API docs | https://github.com/compiler-explorer/compiler-explorer/blob/main/docs/API.md | done | F09 (Compiler Explorer REST API for scripted compiles and llvm-mca/OSACA runs) |

| Z391 | Compiler Explorer infra | https://github.com/compiler-explorer/infra | done | F09 (Compiler Explorer infra: Linux installer only needed to mirror godbolt's compiler set) |

| Z392 | Mono debugging docs | https://www.mono-project.com/docs/debug+profile/debug/ | skipped | covered by H05-F15, M01-F12; page has no MONO_VERBOSE_METHOD |

| Z393 | Clang 21.1.0 Users Manual | https://releases.llvm.org/21.1.0/tools/clang/docs/UsersManual.html | skipped | Clang 21.1.0 Users Manual: remark options and the Strict Aliasing section were checked in H01-F02 and H01-F09; the Unity-side route to remarks is new  |

| Z394 | lld ELF options (--opt-remarks-filename) | https://lld.llvm.org/ | done | F03 (lld LTO remark files, reached through clang's `-fsave-optimization-record` at link time in a real Unity Android Master build) |

| Z395 | AMD Software Optimization Guide Family 17h 55723 Rev 3.01 (Zen 1/Zen+) | https://docs.amd.com/api/khub/documents/xR_iorwzNNLr_UtJSQ9RzA/content | skipped | read and extracted by G11 (Zen 1/Zen+ guide 55723 Rev 3.01): G11-F01 to F18; PDF, not downloaded again |

| Z396 | AMD SOG Family 17h Models 30h+ 56305 Rev 3.02 (Zen 2) | https://docs.amd.com/api/khub/documents/FV~LirVTUYeKqNKseox6aw/content | skipped | read and extracted by G11 (Zen 2 guide 56305 Rev 3.02): G11-F01, F02, F03 and others; PDF, not downloaded again |

| Z397 | AMD SOG Family 19h 56665 Rev 3.00 (Zen 3) direct PDF | https://docs.amd.com/api/khub/documents/evLVi6~ZqtLjeStmBSVThA/content | skipped | read and extracted by G11 (Zen 3 guide 56665 Rev 3.00, G13): G11-F01 to F18; PDF, not downloaded again |

| Z398 | AMD SOG for the Zen5 Microarchitecture 58455 Rev 1.00 | https://docs.amd.com/api/khub/documents/RCLISlZoOyWkKA9SYwLLDQ/content | skipped | read and extracted by G11 (Zen 5 guide 58455 Rev 1.00): AVX-512 G11-F06, SMT G11-F16, PAUSE and CCX atomics G11-F17, caches per CCX G11-F18; PDF, not  |

| Z399 | AMD GDC 2023 AMD Ryzen Processor Software Optimization | https://gpuopen.com/download/GDC-2023-AMD-Ryzen-Processor-Software-Optimization.pdf | skipped | read and extracted by G11 (GDC 2023 deck): G11-F06, F16 (SMT, thread count, spin locks), F17, F18; PDF, not downloaded again; thread-count advice take |

| Z400 | AMD GDC 2024 AMD Ryzen Processor Software Optimization | https://gpuopen.com/download/GDC2024_AMD_Ryzen_Processor_Software_Optimization.pdf | skipped | read and extracted by G11 (GDC 2024 deck, mostly repeats 2023); X3D and CCD placement excluded in G11 (no Unity affinity control); PDF, not downloaded |

| Z401 | AMD GPUOpen CPU core counts | https://gpuopen.com/learn/cpu-core-counts/ | done | F05 (GPUOpen page and the MIT cpu-core-counts sample) |

| Z402 | AMD Zen Software Studio (uProf, AOCC, AOCL) | https://www.amd.com/en/developer/zen-software-studio.html | skipped | product page only (uProf, AOCC, AOCL): uProf use for Unity players in O13-F06, the missing-`vzeroupper` dispatch counter in G11-F14; AOCC and AOCL are |

| Z403 | Apple Silicon CPU Optimization Guide | https://developer.apple.com/documentation/apple-silicon/cpu-optimization-guide | skipped | gated, Mark decides: needs an Apple developer account plus an extra agreement, not accepted (open decision for HANDOFF) |

| Z404 | uops.info paper (Abel and Reineke, ASPLOS 2019) | https://arxiv.org/abs/1810.04610 | done | Z162-F09 (method summary from the arXiv abstract page, v3 2019-03-05, arXiv non-exclusive licence; the full paper is a PDF); the measurements themselv |

| Z405 | nanoBench | https://github.com/andreas-abel/nanoBench | done | Z162-F09; commit 36c077fd (2026-03-29), AGPL-3.0 |

| Z406 | Agner Fog test programs | https://www.agner.org/optimize/testp.zip | skipped | G02-F10 (x86 harness needing a driver), Z162-F09; zip not downloaded |

| Z407 | Unity mono external/corefx-bugfix | https://github.com/Unity-Technologies/mono/tree/unity-6000.6-mbe/external/corefx-bugfix | skipped | covered by F10-F01, F10-F04 |

| Z408 | Unity corlib.dll.sources | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mcs/class/corlib/corlib.dll.sources | skipped | covered by F10-F03 |

| Z409 | Unity win32_build_corlib.dll.sources | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mcs/class/corlib/win32_build_corlib.dll.sources | skipped | covered by F10-F03 |

| Z410 | Unity mono intrinsics.c (unity-6000.6-mbe) | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/mini/intrinsics.c | skipped | covered by F10-F02, A11-F07, F02-F10, F05-F08 |

| Z411 | Upstream mono intrinsics.c | https://github.com/mono/mono/blob/main/mono/mini/intrinsics.c | skipped | covered by F10-F02, A11-F07, F02-F10, F05-F08 |

| Z412 | Unity mono commit 729e02949f5e (revert of corlib System.Numerics intrinsification) | https://github.com/Unity-Technologies/mono/commit/729e02949f5e | skipped | covered by F10-F04 |

| Z413 | dotnet/runtime PR 58114 | https://github.com/dotnet/runtime/pull/58114 | skipped | covered by F10-F04 |

| Z414 | dotnet/runtime PR 71189 | https://github.com/dotnet/runtime/pull/71189 | skipped | covered by F10-F04; x64 multiply confirmed by Z007 probe |

| Z415 | LLVM AArch64 scheduling models and subtarget tuning (llvmorg-21.1.3) | https://github.com/llvm/llvm-project/tree/llvmorg-21.1.3/llvm/lib/Target/AArch64 | done | scheduling-model values are in G14-F06; F05 reads `AArch64Subtarget.cpp` at llvmorg-21.1.3 (and 18.1.8) for the non-scheduling tuning per CPU |

| Z416 | Apple tech talk: Tune CPU job scheduling for Apple silicon games | https://developer.apple.com/videos/play/tech-talks/110147/ | done | F02 |

| Z417 | Apple WWDC25 session 308 (CPU performance) | https://developer.apple.com/videos/play/wwdc2025/308/ | done | F03 |

| Z418 | Arm Learning Path: Using Neon intrinsics to optimize Unity on Android | https://learn.arm.com/learning-paths/mobile-graphics-and-gaming/using-neon-intrinsics-to-optimize-unity-on-android/ | skipped | covered by G14-F08 (same learning path; path unchanged since commit 45db9939c9, 2026-10-06) |

| Z419 | Arm Learning Path: Profiling Unity apps on Android | https://learn.arm.com/learning-paths/mobile-graphics-and-gaming/profiling-unity-apps-on-android/ | skipped | generic Unity Profiler and Profile Analyzer walkthrough (path last changed 2fd98ab8ea, 2026-08-24): Development builds, `Profiler.BeginSample`, Deep P |

| Z420 | Arm Learning Path: SVE2 on Android | https://learn.arm.com/learning-paths/mobile-graphics-and-gaming/android_sve2/ | skipped | covered by G14-F03 (path at b9dcd223c5, 2026-08-05: C++ with `-march=armv8.2-a+sve2` on a Galaxy S22, 5x vs a scalar `std::vector` baseline); confirme |

| Z421 | Arm Learning Path: Floating-point behavior across architectures | https://learn.arm.com/learning-paths/cross-platform/floating-point-behavior/ | done | F04 |

| Z422 | Arm blog: Thinking in parallel, branchless conditionals | https://community.arm.com/arm-community-blogs/b/tools-software-ides-blog/posts/thinking-in-parallel-branchless-conditionals | skipped | covered by I01-F01 (masked sums), I01-F24 and H02-F06 (branchless argmin), B15-F10, E07-F05 (Mono ARM64 has no `csel`); the article (Laurence Bank, 20 |

| Z423 | Arm blog: Porting SSE to Neon, are libraries the way forward? | https://community.arm.com/arm-community-blogs/b/ai-and-ml-blog/posts/porting-sse-to-neon-are-libraries-the-way-forward | skipped | sse2neon and SIMDe are C/C++ header libraries with no route from Unity C# (Burst mirrors ACLE names directly, I11-F12; G14 Excluded); the URL now retu |

| Z424 | simd.dev data repository | https://github.com/MarcinZukowski/simd.dev | skipped | simd.dev data repo (commit 2b081e066a85, 2026-06-19; work in progress, no licence file): a table generated from ACLE, the Intel guide and clang header |

| Z425 | Intel Gather Data Sampling technical documentation | https://www.intel.com/content/www/us/en/developer/articles/technical/software-security-guidance/technical-documentation/gather-data-sampling.html | done | Z162-F07; Intel document 785676 version 1.0, updated 2024-12-05; Intel copyright, described only |

| Z426 | Linux kernel admin guide: Gather Data Sampling | https://docs.kernel.org/admin-guide/hw-vuln/gather_data_sampling.html | done | Z162-F07; docs.kernel.org labelled 7.4.0-rc6, kernel-parameters.txt at b51cf74e (2026-12-03), GPL-2.0 kernel documentation |

| Z427 | Intel affected-processor table (May 2024) | https://www.intel.com/content/dam/develop/public/us/en/include/software-security/affected-processors-2022tab-may2024.html | done | Z162-F07 (GDS column; the HTML columns are hard to align, rows read through WebFetch) |

| Z428 | Intel Optimization Reference Manual Vol 2 (356477-051US) | https://cdrdv2.intel.com/v1/dl/getContent/787036 | done | Z162-F05 (Sandy Bridge spatial prefetcher, Goldmont and Skylake `pause`); the other older-core chapters are covered by G07; read from G07's extract of |

| Z429 | Intel Xeon tuning guides | https://www.intel.com/content/www/us/en/developer/articles/guide/xeon-performance-tuning-and-solution-guides.html | skipped | index page (updated 2023-04-23) of BIOS, OS and workload guides for databases, HPC, AI, networking and web tiers; nothing on game servers, .NET or cod |

| Z430 | Intel VTune Top-Down Microarchitecture Analysis Method | https://www.intel.com/content/www/us/en/develop/documentation/vtune-cookbook/top/methodologies/top-down-microarchitecture-analysis-method.html | done | Z162-F09; the row URL now redirects to a 404 page, read at the cookbook's current URL (version 2025.4, ID 766316, 2025-06-30); `Mixing_Vectors` is not |

| Z431 | Microsoft __faststorefence | https://learn.microsoft.com/en-us/cpp/intrinsics/faststorefence | done | read by Z group 3 (see Z011.md) |

| Z432 | Linux kernel parameters (split_lock_detect) | https://docs.kernel.org/admin-guide/kernel-parameters.html | done | Z162-F08; kernel-parameters.txt at b51cf74e plus `arch/x86/kernel/cpu/bus_lock.c` at 8d75c338 and the bus-lock and sysctl pages (7.4.0-rc6); Windows p |

| Z433 | Clang 18.1.8 Users Manual | https://releases.llvm.org/18.1.8/tools/clang/docs/UsersManual.html | skipped | Clang 18.1.8 Users Manual (no Strict Aliasing section; remark options) was read in H01-F02 and H01-F09 |

| Z434 | Clang command guide 21.1.0 | https://releases.llvm.org/21.1.0/tools/clang/docs/CommandGuide/clang.html | skipped | Clang command guide 21.1.0 `-O0`..`-Oz` definitions are cited in H01-F01, H01-F04 and H01-F15 |

| Z435 | Clang command line reference 21.1.0 | https://releases.llvm.org/21.1.0/tools/clang/docs/ClangCommandLineReference.html | done | `-flto` modes and `-fstack-protector`/`-fwrapv-pointer`/`-fsplit-machine-functions` text was read by H01 (F02, F05, F13); F01 adds which LTO mode each |

| Z436 | Clang ThinLTO 21.1.0 | https://releases.llvm.org/21.1.0/tools/clang/docs/ThinLTO.html | done | F02 and F04 (ThinLTO in Unity's default Android Master build: what it imports, what it does not propagate, and a vectorization loss) |

| Z437 | LLVM Remarks 21.1.0 | https://releases.llvm.org/21.1.0/docs/Remarks.html | done | F03 (remarks from Unity IL2CPP builds: compile, ThinLTO link, MSVC); Burst side already in H03-F08 and B01-F14 |

| Z438 | LLVM Code Generator 21.1.0 | https://releases.llvm.org/21.1.0/docs/CodeGenerator.html | skipped | LLVM CodeGenerator 21.1.0 (greedy allocator default, fast at -O0, SelectionDAG scheduling) is cited in H01-F11; no further Unity consequence |

| Z439 | LLVM LangRef 21.1.0 | https://releases.llvm.org/21.1.0/docs/LangRef.html | skipped | LangRef 21.1.0 `allockind`/`allocsize` is cited in H01-F10 (why clang cannot remove a non-escaping `il2cpp_codegen_object_new`) |

| Z440 | GCC Code Gen Options | https://gcc.gnu.org/onlinedocs/gcc/Code-Gen-Options.html | skipped | GCC 16.2 Code-Gen-Options (`-fwrapv`, negated `-fstrict-overflow`) is cited in H01-F02; no 6.6 player target compiles IL2CPP with GCC (H01-F08) |

| Z441 | LLVM HotColdSplitting.cpp (llvmorg-21.1.3) | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.3/llvm/lib/Transforms/IPO/HotColdSplitting.cpp | skipped | HotColdSplitting.cpp at llvmorg-21.1.3 (and 18.1.8) was read in H01-F13: pass off by default, noreturn blocks not counted as cold; Burst side in H03-F |

| Z442 | LLVM BranchProbabilityInfo.cpp (llvmorg-18.1.8) | https://github.com/llvm/llvm-project/blob/llvmorg-18.1.8/llvm/lib/Analysis/BranchProbabilityInfo.cpp | skipped | BranchProbabilityInfo.cpp at llvmorg-18.1.8 (`BlockExecWeight::NORETURN = LOWEST_NON_ZERO`) was read in H01-F13; `Hint.Unlikely` layout in B06-F10 |

| Z443 | LLVM AArch64Processors.td (llvmorg-21.1.3) | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.3/llvm/lib/Target/AArch64/AArch64Processors.td | skipped | `generic` CPU = Cortex-A510 scheduling model with its feature list (llvmorg-21.1.3) is in H01-F11; Burst ARMV8A matching `-mcpu=generic` is H05-F09; F |

| Z444 | compiler-rt aarch64 lse.S (llvmorg-18.1.8) | https://github.com/llvm/llvm-project/blob/llvmorg-18.1.8/compiler-rt/lib/builtins/aarch64/lse.S | done | F06 (outline-atomics helper cost per call, driver default per Unity target triple); extends H01-F12 and Z055-F04 |

| Z445 | dotnet/runtime commit c2790d526e10 [mono][jit] box+callvirt optimization (#73456) | https://github.com/dotnet/runtime/commit/c2790d526e10 | skipped | covered by F03-F03, F05-F08 |

| Z446 | dotnet/runtime commit f2de14d71ad4 Devirtualize ldarg(s)+callvirt (#75748) | https://github.com/dotnet/runtime/commit/f2de14d71ad4 | skipped | covered by F03-F01, F05-F03 |

| Z447 | dotnet/runtime commit 8699942b7ed9 inline methods with ctor calls under AggressiveInlining (#84660) | https://github.com/dotnet/runtime/commit/8699942b7ed9 | skipped | covered by F05-F06 |

| Z448 | dotnet/runtime issue 33015 Mono: devirtualize sealed calls | https://github.com/dotnet/runtime/issues/33015 | skipped | covered by F03-F01 |

| Z449 | dotnet/runtime PR 55061 inline across ThrowHelper calls | https://github.com/dotnet/runtime/pull/55061 | skipped | covered by F03-F02 |

| Z450 | dotnet/runtime PR 77347 Math icalls without exception check | https://github.com/dotnet/runtime/pull/77347 | skipped | covered by F03-F04 |

| Z451 | dotnet/runtime issue 132690 overlapping Array.Copy on Windows CRT | https://github.com/dotnet/runtime/issues/132690 | partial | Z031-F07: no Array.Copy left-shift penalty in IL2CPP on Haswell-E (CRT linked statically); Alder Lake or later Intel not timed |

| Z452 | dotnet/runtime PR 136605 (and 137582) skip clearing reference-free entries | https://github.com/dotnet/runtime/pull/136605 | done | Z031-F01: IsReferenceOrContainsReferences folds on both backends (IL2CPP _fshared calls out of line) |

| Z453 | dotnet/runtime PR 53652 IndexOfAny worst-case complexity | https://github.com/dotnet/runtime/pull/53652 | skipped | covered by F03-F08 (Z031) |

| Z454 | dotnet/runtime issue 92556 non-randomized string hash collisions | https://github.com/dotnet/runtime/issues/92556 | skipped | covered by F03-F09 (Z031) |

| Z455 | dotnet/runtime issue 24395 StringBuilder indexer over chunks | https://github.com/dotnet/runtime/issues/24395 | skipped | covered by F03-F10, F02-F04 (Z031) |

| Z456 | dotnet/runtime issue 96987 async state machines retain results | https://github.com/dotnet/runtime/issues/96987 | done | Z084-F06: Roslyn 4.10 keeps a local living across await until method end unless declared in an inner block |

| Z457 | dotnet/runtime issue 57877 Task.Delay slow on Mono macOS | https://github.com/dotnet/runtime/issues/57877 | done | Z084-F04: Task.Delay(1) keeps timer thread spinning; delays round up to ~15.6 ms in host |

| Z458 | dotnet/coreclr PR 18854 Remove version increment from Dictionary.Remove | https://github.com/dotnet/coreclr/pull/18854 | skipped | covered by F01-F04 (Z031) |

| Z459 | dotnet/runtime PR 34667 Allow Dictionary overwrites during enumeration | https://github.com/dotnet/runtime/pull/34667 | skipped | covered by F01-F04 (Z031) |

| Z460 | dotnet/runtime ComparerHelpers.cs (CoreCLR) | https://github.com/dotnet/runtime/blob/main/src/coreclr/System.Private.CoreLib/src/System/Collections/Generic/ComparerHelpers.cs | skipped | covered by F01-F02 (Z031) |

| Z461 | dotnet/runtime SortedSet.cs | https://github.com/dotnet/runtime/blob/main/src/libraries/System.Collections/src/System/Collections/Generic/SortedSet.cs | skipped | covered by F01-F03 (Z031) |

| Z462 | mono/corefx ValueStringBuilder.cs at 5b4edb9b | https://github.com/mono/corefx/blob/5b4edb9b0a721aed60c9c8ddeed441bdd7451e42/src/Common/src/CoreLib/System/Text/ValueStringBuilder.cs | skipped | covered by F02-F05 (Z031) |

| Z463 | dotnet/runtime ValueStringBuilder.cs | https://github.com/dotnet/runtime/blob/6552dd31a4cb488f79850863cf0a117ca5f8575f/src/libraries/Common/src/System/Text/ValueStringBuilder.cs | skipped | covered by F02-F05 (Z031) |

| Z464 | mono/corefx StringBuilder.cs at 5b4edb9b | https://github.com/mono/corefx/blob/5b4edb9b0a721aed60c9c8ddeed441bdd7451e42/src/Common/src/CoreLib/System/Text/StringBuilder.cs | skipped | covered by F02-F04 (Z031) |

| Z465 | Unity mono msvc/mono.props at 2afa1186 | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/msvc/mono.props | skipped | covered by F07-F02 |

| Z466 | referencesource asynclocal.cs (AsyncLocalValueMap) | https://github.com/microsoft/referencesource/blob/ec9fa9ae770d522a5b5f0607898044b7478574a3/mscorlib/system/threading/asynclocal.cs | skipped | covered by F07-F04 (Z084) |

| Z467 | mono/corert ExecutionContext.cs at 11136ad5 | https://github.com/mono/corert/blob/11136ad5/src/System.Private.CoreLib/shared/System/Threading/ExecutionContext.cs | skipped | covered by F07-F03 (Z084) |

| Z468 | mono/website repository (mono-project.com sources) | https://github.com/mono/website | skipped | covered by F11 |

| Z469 | dotnet/runtime docs/design/mono/web | https://github.com/dotnet/runtime/tree/main/docs/design/mono/web | skipped | duplicate of docs read by F11 and C10 |

| Z470 | Unity mono configure.ac (unity-6000.6-mbe) | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/configure.ac | skipped | covered by F11-F07 |

| Z471 | Unity mono mono/profiler (unity-6000.6-mbe) | https://github.com/Unity-Technologies/mono/tree/unity-6000.6-mbe/mono/profiler | skipped | covered by F11-F01; players ship no profiler modules (Z016) |

| Z472 | Mono log profiler documentation | https://www.mono-project.com/docs/debug+profile/profile/profiler/ | skipped | covered by F11-F01 |

| Z473 | dotnet/runtime PR 64129 (and 96946) Mono rgctx entries as loads | https://github.com/dotnet/runtime/pull/64129 | skipped | covered by F03-F06 |

| Z474 | dotnet/coreclr PR 17530 StringBuilder.GetChunks | https://github.com/dotnet/coreclr/pull/17530 | skipped | covered by F03-F10 (Z031) |

| Z475 | dotnet/runtime PR 77005 ConcurrentDictionary static check in shared generics | https://github.com/dotnet/runtime/pull/77005 | done | Z031-F04: ConcurrentDictionary costs on Unity corefx |

| Z476 | dotnet/runtime PR 82004 ConcurrentDictionary.TryRemove lock skip | https://github.com/dotnet/runtime/pull/82004 | done | Z031-F04: TryRemove locks on a miss (4-6x TryGetValue miss); struct value update allocates a node |

| Z477 | mono/corert TaskContinuation.cs at 11136ad5 | https://github.com/mono/corert/blob/11136ad5/src/System.Private.CoreLib/src/System/Threading/Tasks/TaskContinuation.cs | done | Z084-F02: RunCallback finally restores SynchronizationContext: ExecutionContext + LogicalCallContext clone, 144 B per level |

| Z478 | Unity mono AsyncMethodBuilder.cs at 2afa1186 | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mcs/class/referencesource/mscorlib/system/runtime/compilerservices/AsyncMethodBuilder.cs | done | Z084-F01: Unity AsyncMethodBuilder allocations traced |

| Z479 | Unity Scripting API Awaitable.LogExceptionsAndForget | https://docs.unity3d.com/ScriptReference/Awaitable.LogExceptionsAndForget.html | skipped | covered by F07-F08 (Z084) |

| Z480 | dotnet/docs Standard numeric format strings (156931bb) | https://github.com/dotnet/docs/blob/156931bb/docs/standard/base-types/standard-numeric-format-strings.md | skipped | covered by F02-F06 (Z031) |

| Z481 | Unity mono boehm-gc.c at 2afa1186 | https://github.com/Unity-Technologies/mono/blob/2afa1186/mono/metadata/boehm-gc.c | done | read by Z group 4 (see Z010.md) |

| Z482 | Unity bdwgc misc.c at adbb5d9f | https://github.com/Unity-Technologies/bdwgc/blob/adbb5d9f63daa742274e67a9c95db3c91d39b1f3/misc.c | done | read by Z group 4 (see Z010.md) |

| Z483 | Cysharp/SerializerFoundation | https://github.com/Cysharp/SerializerFoundation | skipped | covered by J05-F09, which read the same commit (1b0dc886, release 1.4.2): struct `IWriteBuffer`/`IReadBuffer`, `Compatible*` netstandard tier, segment |

| Z484 | neuecc: How to make the fastest .NET Serializer (MemoryPack) | https://medium.com/@neuecc/how-to-make-the-fastest-net-serializer-with-net-7-c-11-case-of-memorypack-ad28c0366516 | skipped | J05-F01 to J05-F06 (MemoryPack format, writer, buffer growth, AOT-safe formatter registration and per-call dispatch, read from README and source at 23 |

| Z485 | NuGetForUnity | https://github.com/GlitchEnzo/NuGetForUnity | done | Z484-F11 (pre-imported check: name match against compilation references, which include the 6.6 BCL extensions; no version comparison) |

| Z486 | Cysharp/NativeCompressions | https://github.com/Cysharp/NativeCompressions | done | Z483-F12 (Unity install, platforms, interop shape; native throughput not measured) |

| Z487 | ZLinq PR 269 (issue 260) netstandard List layout hack | https://github.com/Cysharp/ZLinq/pull/269 | skipped | J02-F07 and J02-F15 (PR 269 read: netstandard `List<T>` access rewritten, IL2CPP player measurements, pooled-segment trimming) |

| Z488 | aetos382 ZLinq Unity IL2CPP benchmark | https://github.com/aetos382/ZLinq/tree/bench/list-layout-2026-10-20/sandbox/UnityIl2cppBenchmark | done | Z484-F12 (harness method, allocation-mode limits, BCL-extension conflict of its Unsafe copy on 6000.x) |

| Z489 | Cysharp/StructureOfArraysGenerator | https://github.com/Cysharp/StructureOfArraysGenerator | done | Z483-F05, Z483-F06 |

| Z490 | Cysharp/Utf8StringInterpolation | https://github.com/Cysharp/Utf8StringInterpolation | done | source read and measured by J06 (J06-F35) |

| Z491 | neuecc: UniTask v2 zero allocation async/await | https://medium.com/@neuecc/unitask-v2-zero-allocation-async-await-for-unity-with-asynchronous-linq-1aa9c96aa7dd | skipped | J06-F01 to J06-F03, J06-F07, J06-F23 (UniTask's pooled builder, pool design, PlayerLoop injection, per-frame await costs measured in 6.6 players); Awa |

| Z492 | neuecc PlayerLoopList gist | https://gist.github.com/neuecc/bc3a1cfd4d74501ad057e49efcd7bdae | skipped | Z094-F06 (the 6.6 default player loop, 144 systems) and J06-F07 (UniTask's insertion points); the gist (created 2020-05-06, edited 2026-02-15) lists a |

| Z493 | Cysharp/ValueTaskSupplement | https://github.com/Cysharp/ValueTaskSupplement | done | Z484-F05 |

| Z494 | mgravell/PooledAwait | https://github.com/mgravell/PooledAwait | done | Z484-F04 |

| Z495 | Microsoft.Bcl.TimeProvider | https://www.nuget.org/packages/Microsoft.Bcl.TimeProvider | done | Z484-F07 |

| Z496 | Cysharp/CsprojModifier | https://github.com/Cysharp/CsprojModifier | done | Z862-F54 (source read CTR-D); re-triaged 2026-12-22, Mark's skip rule (CT1); was skipped: Editor tool that edits the IDE `.csproj` files Unity generates (no runtime effect); the language-version requirement it works around is J06-F28. GitHu |

| Z497 | dotnet/runtime issue 48492 CancellationTokenSource reuse | https://github.com/dotnet/runtime/issues/48492 | skipped | J06-F06 (no `TryReset` in Unity; `TimeoutController`), Z084-F05 (Unity's CTS design). The issue is the .NET 6 `TryReset` API proposal (approved, close |

| Z498 | Microsoft.IO.RecyclableMemoryStream | https://github.com/Microsoft/Microsoft.IO.RecyclableMemoryStream | done | Z484-F06 |

| Z499 | Vladimir Sadov: managed pointers | http://mustoverride.com/managed-refs-CLR/ | done | read by Z group 4 (see Z010.md) |

| Z500 | Vladimir Sadov: safe-to-return rules | http://mustoverride.com/safe-to-return/ | skipped | covered by earlier findings (see Z040 triage) |

| Z501 | Vladimir Sadov: ref returns are not pointers | http://mustoverride.com/refs-not-ptrs/ | skipped | covered by earlier findings (see Z040 triage) |

| Z502 | Bruce Dawson: CPU performance counters on Windows | https://randomascii.wordpress.com/2016/11/27/cpu-performance-counters-on-windows/ | done | Z177.md |

| Z503 | CERN openlab: overhead of profiling using PMU counters | https://openlab.web.cern.ch/sites/openlab.web.cern.ch/files/technical_documents/TheOverheadOfProfilingUsingPMUhardwareCounters.pdf | done | Z386-F03 (Wayback copy of 2017-08-29; original URL 404) |

| Z504 | Intel: how General Exploration works in VTune | https://software.intel.com/en-us/articles/understanding-how-general-exploration-works-in-intel-vtune-amplifier-xe | done | Z177.md |

| Z505 | PerfView | https://github.com/microsoft/perfview | done | Z177.md |

| Z506 | speedscope | https://github.com/jlfwong/speedscope | done | Z177.md |

| Z507 | Concurrency Visualizer | https://learn.microsoft.com/en-us/visualstudio/profiling/concurrency-visualizer | done | Z177.md |

| Z508 | Pro .NET Benchmarking (Akinshin 2019) | https://aakinshin.net/prodotnetbenchmarking/ | skipped | book; the publisher page lists the nine chapter titles but no free HTML chapter; topics covered by C09, O05 and O10 |

| Z509 | Pro .NET Memory Management 2nd ed. (Kokosa et al. 2024) | https://prodotnetmemory.com | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z510 | Writing High-Performance .NET Code (Watson 2018) | https://www.amazon.com/dp/0990583457 | skipped | book, not freely readable; only bookseller pages public (Z083) |

| Z511 | Pro .NET Performance (Goldshtein et al. 2012) | https://www.amazon.com/dp/1430244585 | skipped | book, not freely readable; only chapter list public (Z083) |

| Z512 | Writing Allocation Free Code in C# (Matt Ellis 2019) | https://www.youtube.com/watch?v=bMmuSXx5vsQ | skipped | Slide text (48 slides, SlideShare upload by fwdays, about April 2019; examples in citizenmatt/RefSemantics): ref returns and locals, `in`, `ref readon |

| Z513 | Look Mommy, No GC! (Dina Goldshtein 2017) | https://www.youtube.com/watch?v=G49baWvzCOI | skipped | Slide text (NDC London 2017, SlideShare) and demos (dinazil/look-mommy-no-gc, MIT, commit de985905): struct `Equals` vs `IEquatable<T>` in `List<T>` s |

| Z514 | Patterns for high-performance C# (Federico Lois 2018) | https://www.youtube.com/watch?v=7GTpwgsmHgU | skipped | No official slides; slide text from a third-party mirror (sambuz.com, 49 pages) and the talk's repo redknightlois/performance-course (no license, last |

| Z515 | Scratched metal (Federico Lois 2018) | https://www.youtube.com/watch?v=eB_S9lQ4c4I | skipped | Video only; no slides or transcript found. Topic per Ayende's post: CoreCLR 2.1 hardware intrinsics in RavenDB hot paths; `System.Runtime.Intrinsics`  |

| Z516 | What the game industry taught me about performance (Brian Rasmussen 2019) | https://vimeo.com/372255674 | skipped | Video only (Vimeo); Øredev 2019 session page has an abstract only (CPU architecture, C# CPU optimizations, game practice); no slides or transcript fou |

| Z517 | Lessons in Extreme .NET Performance (Ben Watson 2016) | https://www.infoq.com/presentations/bing-net-performance | done | F08 (slide text of the 74-slide deck on InfoQ's SlideShare upload, QCon San Francisco 2015, uploaded about March 2016; the InfoQ page itself has no tr |

| Z518 | Safe Systems Programming in C# and .NET (Joe Duffy 2016) | https://www.infoq.com/presentations/csharp-systems-programming | skipped | InfoQ page (QCon New York 2016) has a summary and timestamped notes, no transcript: span (A12-F05), ref returns (A14-A17), struct copy cost (A07-F13,  |

| Z519 | Squeezing the Hardware (Sasha Goldshtein 2017) | https://www.youtube.com/watch?v=5jKLVGI3B4g | skipped | same talk as Z761 (video); the slides are covered there |

| Z520 | The Vector in Your CPU (Sasha Goldshtein 2016) | https://www.youtube.com/watch?v=WeJ8b3WRSmM | skipped | No slides found; Live360 Orlando 2015 session listing (Microsoft.Bcl.Simd) and the companion workshop goldshtn/simd-workshop (no license, commit b05ed |

| Z521 | Spanification (Adam Sitnik 2019) | https://www.youtube.com/watch?v=THXG5jv0BrU | skipped | Video only; no slides or transcript found. Span internals are row Z592 (Sitnik's Span post, todo in another group); Unity's Span is the fast span (A12 |

| Z522 | Performance Testing (Andrey Akinshin 2019) | https://www.youtube.com/watch?v=5S8c3j2HFpY | skipped | conference video without transcript; regression-testing method covered by C09-F12, O02-F11 and Z091-F08 |

| Z523 | Exceptional Exceptions in .NET (Adam Sitnik 2017) | https://youtu.be/U92Ts53win4?t=1786 | skipped | Exception cost on Unity: M03-F06 (Mono, 3-28 µs per throw), J06-F22 (IL2CPP, 15 µs per catch), C10-F06, D12-F06 |

| Z524 | Matt Warren blog | http://mattwarren.org | skipped | archive triaged (76 posts, mattwarren.org/postsByYear): runtime-internals posts on boxing, delegates, reflection, safe points, NoGCRegion, arrays, str |

| Z525 | Andrey Akinshin blog | https://aakinshin.net | skipped | post index triaged (254 titles, aakinshin.net/posts; most are statistics): performance titles already rows (Z104, Z535, Z537, Z538) or covered by M01- |

| Z526 | Egor Bogatov blog | https://egorbo.com/ | done | Z118-F09 (all three posts read: peephole catalogue 2019-06-25, LLVM range checks 2019-08-03, a Clang InstCombine `pow` fold 2020-05-11) |

| Z527 | Konrad Kokosa blog | http://tooslowexception.com/ | skipped | unreachable: tooslowexception.com returned HTTP 500 on 2026-12-11 (curl and WebFetch); the GC topics of its author are covered for Unity by D20, L01,  |

| Z528 | Kunal Pathak blog | https://kunalspathak.github.io/ | skipped | archive triaged (24 posts, 2020-2021); its performance posts are rows Z542 (Z118-F06), Z543, Z546 (Z055), Z547, Z745, Z746; the rest are CoreCLR-only  |

| Z529 | Dan Shechter (damageboy) blog | https://bits.houmus.org/ | skipped | archive triaged (10 posts): 'This Goes to Eleven' 1-5 are Z544/Z748 (Z118-F07), 'Intrinsics in Real Life' part 1 is Z545 (Z118-F08), 'Unsafe Bounds Ch |

| Z530 | Vladimir Sadov blog | http://mustoverride.com/ | skipped | post list read (19 posts, 2016-2017, all C# language semantics): local functions vs lambdas (A16, K08-F14), tuples and `ValueTuple` (A14, K08-F17), re |

| Z531 | The Art of Benchmarking (Matt Warren) | http://mattwarren.org/2014/09/19/the-art-of-benchmarking/ | skipped | read: .NET Framework 4.5 x86/x64 JIT advice (Release build, warm-up call, result kept in a field, many iterations, loop unrolling, `Stopwatch` not `Da |

| Z532 | Adventures in Benchmarking: Memory Allocations (Matt Warren) | http://mattwarren.org/2016/02/17/adventures-in-benchmarking-memory-allocations/ | skipped | read: allocation per operation from ETW `GCAllocationTick` events through BenchmarkDotNet on .NET Framework; Windows/CoreCLR-only; Unity routes in O10 |

| Z533 | Micro-Benchmarking Done Wrong (Sasha Goldshtein) | https://web.archive.org/web/20190813030251/http://blogs.microsoft.co.il/sasha/2012/06/22/micro-benchmarking-done-wrong-and-for-the-wrong-reasons/ | skipped | only an archive.org copy exists and the fetch tool refuses that host; general micro-benchmark errors are covered by C09, O05-F01 and O10-F06 to O10-F0 |

| Z534 | On stackalloc Performance and the LOH (Sasha Goldshtein) | https://web.archive.org/web/20190908190013/http://blogs.microsoft.co.il/sasha/2013/10/17/on-stackalloc-performance-and-the-large-object-heap/ | skipped | archive.org only (unreachable as above); `stackalloc` rules in Unity are C06-F06 and A16-F21; the LOH part does not apply to Boehm (D20-F04) |

| Z535 | DateTime under the hood (Akinshin) | http://aakinshin.net/en/blog/dotnet/datetime/ | done | Z091-F07 |

| Z536 | Acquiring high-resolution time stamps (Microsoft) | https://msdn.microsoft.com/library/windows/desktop/dn553408.aspx | done | Z091-F06, Z091-F07 |

| Z537 | Performance exercise: Minimum (Akinshin) | http://aakinshin.net/en/blog/dotnet/perfex-min/ | skipped | branchless min across JITs: E06-F04 (if-conversion), E07-F05 (Unity's ARM64 Mono emits no `csel`), G02-F08 (Burst already branchless) |

| Z538 | Performance exercise: Division (Akinshin) | http://aakinshin.net/en/blog/dotnet/perfex-div/ | skipped | division cost and replacements: E07-F21 (Unity's Mono and division by constants), E05-F08 (modulo in hash buckets) |

| Z539 | High-performance .NET by example (Alexandr Nikitin) | https://alexandrnikitin.github.io/blog/high-performance-dotnet-by-example/ | skipped | post read (updated 2017-04-24; .NET Framework 4.6 RyuJIT x64, i7-4600U): an Aho-Corasick `Contains` from 6.1 µs to about 0.4 µs by one `TryGetValue` i |

| Z540 | Hoisting in .NET Explained (Alexandr Nikitin) | https://alexandrnikitin.github.io/blog/hoisting-in-net-explained/ | done | Z118-F02 (post read: RyuJIT hoists only from do-while-shaped loops outside `try`, no statics, no throwing or side-effecting expressions; no Unity coun |

| Z541 | Hoisting in .NET Examples (Alexandr Nikitin) | https://alexandrnikitin.github.io/blog/hoisting-in-net-examples/ | done | Z118-F02 (post read; its nine cases ported to the probe) |

| Z542 | Loop alignment in .NET (Kunal Pathak) | https://kunalspathak.github.io/2021-03-15-Loop-Alignment/ | done | Z118-F06 (post read; Mono part already in E04-F07; Burst x64 and MSVC 16-byte loop heads, ARM64 none) |

| Z543 | Vectorization using .NET APIs (Kunal Pathak) | https://kunalspathak.github.io/2020-08-01-Vectorization-APIs/ | skipped | post read (2020-08-01): a primer on `Vector64<T>`/`Vector128<T>` construction, lane access and reinterpretation (`Create`, `GetElement`, `WithElement` |

| Z544 | Decimating Array.Sort with AVX2 part 1 (damageboy) | https://bits.houmus.org/2020-01-28/this-goes-to-eleven-pt1 | done | Z118-F07 (with Z748; baseline introsort and the scalar port read; compared with Z092-F07 and Collections' introsort, B14-F18) |

| Z545 | .NET Core 3.0 Intrinsics in Real Life part 1 (damageboy) | https://bits.houmus.org/2018-08-18/netcoreapp3.0-intrinsics-in-real-life-pt1 | done | Z118-F08 (n-th set bit: popcount word skip and in-word select) |

| Z546 | Memory barriers in ARM64 (Kunal Pathak) | https://kunalspathak.github.io/2020-07-25-ARM64-Memory-Barriers/ | done | Z055: IL2CPP ARM64 volatile = call chain + dmb ish; Interlocked = outline atomics + dmb ish; Mono Volatile.* = ldar/stlr |

| Z547 | Arm64 Hardware Intrinsics APIs in .NET part 1 (Kunal Pathak) | https://kunalspathak.github.io/2020-09-19-.NET-Hardware-Intrinsics-Part1/ | skipped | post read (2020-09-19, part 1 of 8 of a generated per-API reference: 45 `AdvSimd` APIs per part with sample input, output and the ARM64 instruction, ` |

| Z548 | .NET Memory Performance Analysis (Maoni Stephens) | https://github.com/Maoni0/mem-doc | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z549 | Threading in C# (Joseph Albahari) | http://www.albahari.com/threading/ | skipped | triage only (Z055) |

| Z550 | profiler-md | https://github.com/TomerAberbach/profiler-md | done | Z177.md |

| Z551 | Protocol Buffers encoding guide | https://protobuf.dev/programming-guides/encoding/ | done | Z484-F10 |

| Z552 | FlatBuffers overview | https://google.github.io/flatbuffers/index.html#flatbuffers_overview | skipped | J05-F19, J05-F20 (FlatSharp writer, vtable sharing, layout and zero-copy reads). The page now redirects to flatbuffers.dev; its internals page adds on |

| Z553 | FlatSharp wiki | https://github.com/jamescourtney/FlatSharp/wiki | skipped | J05-F17 to J05-F20 (FlatSharp 7.9.0 compiler, modes, writer, value structs, `NativeArray` views). The wiki adds: object pooling was removed in 7.8; it |

| Z554 | Unity Manual: Configure managed code stripping (6000.6) | https://docs.unity3d.com/6000.6/Documentation/Manual/managed-code-stripping-configure.html | skipped | covered or historical: reason per row in Z011.md triage table |

| Z555 | xxHash wiki: Performance comparison | https://github.com/Cyan4973/xxHash/wiki/Performance-comparison | done | F03 (performance page); F01, F02 (Unity probes of the hash choice) |

| Z556 | xxHash wiki: Collision ratio comparison | https://github.com/Cyan4973/xxHash/wiki/Collision-ratio-comparison | done | F03 (collision page, birthday-bound arithmetic), F01 |

| Z557 | LMAX Disruptor technical paper | https://lmax-exchange.github.io/disruptor/disruptor.html | done | F07 (HTML page; the PDF was not read) |

| Z558 | LMAX Disruptor (Java) | https://github.com/LMAX-Exchange/disruptor | done | F07 (`Sequence` padding and fences at c871ca49; the rest is J15-F09's port) |

| Z559 | InlineIL.Fody | https://github.com/ltrzesniewski/InlineIL.Fody | done | F08 |

| Z560 | OpenUPM com.revenantx.litenetlib | https://openupm.com/packages/com.revenantx.litenetlib/ | done | F09 |

| Z561 | Cysharp/MessagePipe | https://github.com/Cysharp/MessagePipe | done | Z483-F01, Z483-F02 |

| Z562 | Cysharp/MasterMemory | https://github.com/Cysharp/MasterMemory | done | Z483-F09, Z483-F10 (v4.0.0 released during this run) |

| Z563 | Cysharp/MagicOnion | https://github.com/Cysharp/MagicOnion | done | Z483-F13 for the Unity client; server side skipped: server or tooling only, no game-code consequence |

| Z564 | Cysharp/Ulid | https://github.com/Cysharp/Ulid | done | Z483-F03 |

| Z565 | Cysharp/ObservableCollections | https://github.com/Cysharp/ObservableCollections | done | Z483-F07 |

| Z566 | Cysharp/NativeMemoryArray | https://github.com/Cysharp/NativeMemoryArray | done | Z483-F08 |

| Z567 | Cysharp/csbindgen | https://github.com/Cysharp/csbindgen | done | Z483-F14 (build-time tool; only its generated P/Invoke shape and Unity options matter) |

| Z568 | Cysharp/UnitGenerator | https://github.com/Cysharp/UnitGenerator | done | Z483-F04 |

| Z569 | Cysharp/YetAnotherHttpHandler | https://github.com/Cysharp/YetAnotherHttpHandler | done | Z483-F13 (player use: grpc-dotnet and HTTP/2 downloads; native, not measured) |

| Z570 | Cysharp/Utf8StreamReader | https://github.com/Cysharp/Utf8StreamReader | done | Z483-F11 |

| Z571 | Cysharp/RuntimeUnitTestToolkit | https://github.com/Cysharp/RuntimeUnitTestToolkit | done | Z862-F53 (source read CTR-D); re-triaged 2026-12-22, Mark's skip rule (CT1); was skipped: server or tooling only, no game-code consequence: a test-run tool (builds a player scene that runs PlayMode tests, CLI or GUI). One measurement fact f |

| Z572 | NetFabric/LinqBenchmarks | https://github.com/NetFabric/LinqBenchmarks | done | F06 |

| Z573 | StructLinq | https://github.com/reegeek/StructLinq | done | F04 (loadability, list bug, timings), F05 (IL2CPP code size) |

| Z574 | MicrosoftDocs/CommunityToolkit | https://github.com/MicrosoftDocs/CommunityToolkit | skipped | J09-F01 to F09 used these pages at their current state: `docs/high-performance` last changed at 17cfa20d (2026-03-16), repository head 10bd5e0d (2026- |

| Z575 | Collections.Pooled core-3 branch | https://github.com/jtmueller/Collections.Pooled/tree/core-3 | skipped | J09-F14 to F16 read core-3 523c46d and 2.0.0-preview.27; Z031-F01, Z031-F02. A Mono probe here of the preview.27 netstandard2.1 DLL agreed: it loads w |

| Z576 | Adam Sitnik: Array Pool | https://adamsitnik.com/Array-Pool/ | skipped | CoreCLR pool internals; Unity's pool settled by D08-F10, Z031-F02, J09-F15, J09-F16 |

| Z577 | NetEscapades.EnumGenerators | https://github.com/andrewlock/NetEscapades.EnumGenerators | done | Z126: NetEscapades.EnumGenerators runs; attributes DLL must also be an analyzer (CS8784) |

| Z578 | Nick Chapsas: Unity C# is Terrible (2025-05-08) | https://www.youtube.com/watch?v=iiLJsw0fiZs | skipped | Z578.md: captions read (52-second clip, code-style opinions only: singletons, no DI, testability); no performance or runtime claims |

| Z579 | SortOfProblem (Gravell sorting benchmarks) | https://github.com/mgravell/SortOfProblem | skipped | CoreCLR benchmark code; its shapes measured on Unity in M02-F02 to F04 and F01-F07 |

| Z580 | Gravell RefForeach benchmark | https://github.com/mgravell/blog-preview/tree/main/RefForeach | skipped | M02-F01 |

| Z581 | DapperAOT | https://github.com/DapperLib/DapperAOT/ | skipped | covered or triage only (see Z126 triage) |

| Z582 | Source Generators Cookbook | https://github.com/dotnet/roslyn/blob/main/docs/features/source-generators.cookbook.md | done | Z126: generator options and dependency DLLs need manual steps (no MSBuild) |

| Z583 | PooledAwait docs | https://mgravell.github.io/PooledAwait/ | done | Z484-F04 (the docs site's `docs/index.md` is the README text of the same repo at e1b18312) |

| Z584 | Pipelines.Sockets.Unofficial | https://github.com/mgravell/Pipelines.Sockets.Unofficial | skipped | Needs System.IO.Pipelines, which Unity 6.6 does not ship; a server-side socket transport, not a game-client path; buffer ownership without Pipelines i |

| Z585 | stevejgordon/practical-performance-demo | https://github.com/stevejgordon/practical-performance-demo | skipped | M02-F15, M02-F19 |

| Z586 | stevejgordon/TurbochargedDemos | https://github.com/stevejgordon/TurbochargedDemos | skipped | M02-F12 |

| Z587 | stevejgordon/LoggingBenchmarks | https://github.com/stevejgordon/LoggingBenchmarks | skipped | M02-F16 (the benchmark's comparison re-measured on Unity's Mono with Unity's Logging.Abstractions 8) |

| Z588 | stevejgordon/BenchmarkAndSpanExample | https://github.com/stevejgordon/BenchmarkAndSpanExample | skipped | M02-F14 |

| Z589 | stevejgordon/ObjectPoolSample | https://github.com/stevejgordon/ObjectPoolSample | skipped | Microsoft.Extensions.ObjectPool is not in Unity (M02 discovered sources); pool policy in A09-F13, I02-F08 |

| Z590 | Try the new System.Text.Json source generator | https://devblogs.microsoft.com/dotnet/try-the-new-system-text-json-source-generator/ | done | Z484-F08 |

| Z591 | High-performance logging with LoggerMessage | https://docs.microsoft.com/en-us/aspnet/core/fundamentals/logging/loggermessage | skipped | M02-F16 (`LoggerMessage.Define` and `[LoggerMessage]` measured on Mono, generator works at C# 9); template cache limit in Z484-F09 |

| Z592 | Adam Sitnik: Span | https://adamsitnik.com/Span/ | skipped | span internals measured on Unity in A12-F05, Z040-F03, M01-F09, D08 (D10/D11) |

| Z593 | UniTask issue 321 (IL2CPP workaround removal) | https://github.com/Cysharp/UniTask/issues/321 | done | read by J06 (IL2CPP struct-call bug fixed in 2020.3.20f1, workaround not needed) |

| Z594 | UnityCsReference Awaitable sources | https://github.com/Unity-Technologies/UnityCsReference/tree/master/Runtime/Export/Scripting | done | Z484-F01, Z484-F02, Z484-F03 (6000.6.11f1 tag, checked against Z084-F03, J06-F23, J06-F24) |

| Z595 | Unity 6.6 Manual: managed code variants | https://docs.unity3d.com/6000.6/Documentation/Manual/managed-code-variants.html | skipped | covered or historical: reason per row in Z011.md triage table |

| Z596 | ObjectLayoutInspector | https://github.com/SergeyTeplyakov/ObjectLayoutInspector | done | used by M05 (M05-F10: CoreCLR-only layout printer) |

| Z597 | StructRecordsGenerator | https://github.com/SergeyTeplyakov/StructRecordsGenerator | done | Z126: StructRecordGenerator runs in 6.6 |

| Z598 | AllocSpy | https://github.com/SergeyTeplyakov/AllocSpy | skipped | repo holds only .gitignore and LICENSE; CoreCLR events Unity lacks |

| Z599 | DissectingTheCode | https://github.com/SergeyTeplyakov/DissectingTheCode | skipped | already read by M05 (DissectingTheCode at 6b4e6cd2: drafts of the premier-developer posts, nothing beyond them) |

| Z600 | mem-doc presentations | https://github.com/Maoni0/mem-doc/tree/master/presentation | skipped | covered, CoreCLR-only, historical or paywalled: reason per row in Z010.md triage table |

| Z601 | Meziantou: ConcurrentDictionary and closures | https://www.meziantou.net/concurrentdictionary-closure.htm | done | Z031-F05: capturing GetOrAdd allocates 160-178 B even on hits; use TArg overload with static lambda |

| Z602 | David Fowler ConcurrentDictionary thread | https://threadreaderapp.com/thread/1357540029485219841.html | done | Z031-F06: factory ran 5-7 times per key with 8 threads; Lazy<T> once |

| Z603 | BenchmarkDotNet issue 1802 / PR 3007 overhead off by default | https://github.com/dotnet/BenchmarkDotNet/issues/1802 | done | read by O05 as evidence (see O05.md) |

| Z604 | BenchmarkDotNet issue 1513 / PR 1587 memory randomization | https://github.com/dotnet/BenchmarkDotNet/issues/1513 | done | read by O05 as evidence (see O05.md) |

| Z605 | dotnet/performance PR 3973 MemoryRandomization attribute | https://github.com/dotnet/performance/pull/3973 | done | read by O05 as evidence (see O05.md) |

| Z606 | perfolizer MValueCalculator | https://github.com/AndreyAkinshin/perfolizer/blob/main/src/Perfolizer/Perfolizer/Mathematics/Multimodality/MValueCalculator.cs | done | read by O05 as evidence (see O05.md) |

| Z607 | dotnet/performance BenchmarkDotNet.Extensions | https://github.com/dotnet/performance/tree/main/src/harness/BenchmarkDotNet.Extensions | done | read by O05 as evidence (see O05.md) |

| Z608 | dotnet/performance micro benchmark tree | https://github.com/dotnet/performance/tree/main/src/benchmarks/micro | done | read by O05 as evidence (see O05.md) |

| Z609 | Performance Testing 6.6 manual | https://docs.unity3d.com/Packages/com.unity.test-framework.performance@6.6/manual/index.html | done | read by O02 as evidence (see O02.md) |

| Z610 | Performance Testing 7.1 changelog | https://docs.unity3d.com/Packages/com.unity.test-framework.performance@7.1/changelog/CHANGELOG.html | done | read by O02 as evidence (see O02.md) |

| Z611 | Unity Manual: TestPlayerBuildModifier | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/test-framework-introduction/running-tests/reference-attribute-testplayerbuildmodifier | done | read by O02 as evidence (see O02.md) |

| Z612 | Unity Manual: Test Framework command line | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/test-framework-introduction/reference-command-line | done | read by O02 as evidence (see O02.md) |

| Z613 | Unity Manual: profiler counters reference | https://docs.unity.com/en-us/engine/6000.6/manual/analysis/profiler/counters-reference | done | read by O02 as evidence (see O02.md) |

| Z614 | Ultimate guide to profiling Unity games | https://unity.com/resources/ultimate-guide-to-profiling-unity-games | done | Z386-F04 (PDF from the unity.com page's direct link, 2022 edition; claims marked right, wrong, conditional, outdated) |

| Z615 | Optimize game performance for consoles and PCs (Unity 6) | https://unity.com/resources/console-pc-game-performance-optimization-unity-6 | done | Z094-F11 to F16 (e-book PDFs read) |

| Z616 | Optimize game performance for mobile, XR and web (Unity 6) | https://unity.com/resources/mobile-xr-web-game-performance-optimization-unity-6 | done | Z094-F11 to F16 (e-book PDFs read) |

| Z617 | Memory Profiler 1.2 manual | https://docs.unity3d.com/Packages/com.unity.memoryprofiler@1.2/manual/index.html | done | Z177.md |

| Z618 | Profile Analyzer 1.5 manual | https://docs.unity3d.com/Packages/com.unity.performance.profile-analyzer@1.5/manual/index.html | done | Z177.md |

| Z619 | Profiling Core ProfilerMarker guide | https://docs.unity3d.com/Packages/com.unity.profiling.core@latest/index.html?subfolder=/manual/profilermarker-guide.html | done | Z177.md |

| Z620 | Unity Discussions: Profiling Tools | https://discussions.unity.com/lists/profiling-tools | done | Z386-F07 (threads 936953, 949605, 899171, 946787 read; 923354, 1573841, 1565430, 900344, 1703550, 1585181, 1609597 not read in depth: crash report, Me |

| Z621 | Windows Performance Toolkit | https://docs.microsoft.com/en-us/windows-hardware/test/wpt/ | done | Z177.md |

| Z622 | Unity how-to: advanced programming and code architecture | https://unity.com/how-to/advanced-programming-and-code-architecture | done | Z094-F05 checks its one version claim ('Find, GetComponent and Camera.main are no longer expensive since 2020.2'). Its other advice is covered: Update |

| Z623 | Ultra profiler (xoofx) | https://github.com/xoofx/ultra | done | Z177.md |

| Z624 | Introducing Sep (nietras) | https://nietras.com/2023/06/05/introducing-sep/ | done | Z131-F08 |

| Z625 | Markdig repository | https://github.com/xoofx/markdig | done | Z131-F09 |

| Z626 | Inigo Quilez, float small and random | https://iquilezles.org/articles/sfrand/ | done | Z092: exponent-bits float trick ~2x NextFloat |

| Z627 | Microsoft.Extensions.Logging.Abstractions LoggerExtensions/FormattedLogValues (release/8.0) | https://github.com/dotnet/runtime/tree/release/8.0/src/libraries/Microsoft.Extensions.Logging.Abstractions/src | done | Z484-F09 (1,024-template cache limit; per-call cost was M02-F16). The `release/8.0` branch in the URL no longer exists; read at tag v8.0.18 |

| Z628 | ZLogger README, source generator section | https://github.com/Cysharp/ZLogger#zloggermessage-source-generator | skipped | J06-F28 |

| Z629 | Unity Manual: Stack trace logging (6000.6) | https://docs.unity3d.com/6000.6/Documentation/Manual/stack-trace.html | done | Z094-F07 (defaults read from a new 6.6 project; cost per log call measured for None, ScriptOnly and Full on both backends) |

| Z630 | mono/corefx SpanHelpers.cs at 5b4edb9b | https://github.com/mono/corefx/blob/5b4edb9b0a721aed60c9c8ddeed441bdd7451e42/src/Common/src/CoreLib/System/SpanHelpers.cs | done | read by Z group 2 (Z016-F06) |

| Z631 | BenchmarkDotNet issue 1860 (Unity Mono and IL2CPP) | https://github.com/dotnet/BenchmarkDotNet/issues/1860 | done | read by O10 (see O10.md) |

| Z632 | BenchmarkDotNet issue 1838 (Unity mono.exe, CS1069) | https://github.com/dotnet/BenchmarkDotNet/issues/1838 | done | read by O10 (see O10.md) |

| Z633 | BenchmarkDotNet PR 3232 Refactor toolchains and runtimes | https://github.com/dotnet/BenchmarkDotNet/pull/3232 | done | read by O10 (see O10.md) |

| Z634 | BenchmarkDotNet PR 2285 custom runtimes use Executor | https://github.com/dotnet/BenchmarkDotNet/pull/2285 | skipped | O10-F05 (no BenchmarkDotNet route to IL2CPP or Burst) |

| Z635 | Perfolizer | https://github.com/AndreyAkinshin/perfolizer | done | Z091-F08 |

| Z636 | Intel VTune Profiler system requirements 2025.1 | https://intel.com/content/www/us/en/developer/articles/system-requirements/vtune-profiler/2025-1.html | done | read by O13 (see O13.md) |

| Z637 | VTune user guide 2026.1, Managed Code Targets | https://www.intel.com/content/www/us/en/docs/vtune-profiler/user-guide/2026-1/managed-code-profiling.html | done | read by O13 (see O13.md) |

| Z638 | VTune user guide 2026.1, JIT Profiling API | https://www.intel.com/content/www/us/en/docs/vtune-profiler/user-guide/2026-1/jit-profiling-api.html | done | read by O13 (see O13.md) |

| Z639 | AMD uProf user guide 6.0 | https://docs.amd.com/r/en-US/57368-uProf-user-guide/uProf-User-Guide | done | read by O13 (see O13.md) |

| Z640 | Linux perf-stat documentation | https://github.com/torvalds/linux/blob/master/tools/perf/Documentation/perf-stat.txt | done | read by O13 (see O13.md) |

| Z641 | perf wiki (migrated) | https://perfwiki.github.io/ | done | read by O13 (see O13.md) |

| Z642 | simpleperf documentation | https://android.googlesource.com/platform/system/extras/+/main/simpleperf/doc/README.md | done | read by O13 (see O13.md) |

| Z643 | Tracy issue 284, crash handler vs Mono GC | https://github.com/wolfpld/tracy/issues/284 | done | read by O13 (see O13.md) |

| Z644 | PER.Tracy | https://github.com/cgytrus/PER.Tracy | done | read by O13 (see O13.md) |

| Z645 | Unity Manual 6000.6: Low-level native plug-in Profiler API | https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/plug-ins/native-plugin-interface/low-level-native-plugin-profiler | done | read by O13 (see O13.md) |

| Z646 | Unity Manual 6000.6: IL2CPP managed stack traces | https://docs.unity3d.com/6000.6/Documentation/Manual/il2cpp-managed-stack-traces.html | done | read by O13 (see O13.md) |

| Z647 | Unity mono PR 1636 Optimize Boehm GCHandle Target Access | https://github.com/Unity-Technologies/mono/pull/1636 | done | read by Z group 1 (see Z007.md) |

| Z648 | Unity mono PR 2258 (GCHandle fix to 6000.3) | https://github.com/Unity-Technologies/mono/pull/2258 | done | read by Z group 1 (see Z007.md) |

| Z649 | Unity mono PR 2259 (GCHandle fix to 6000.7) | https://github.com/Unity-Technologies/mono/pull/2259 | done | read by Z group 1 (see Z007.md) |

| Z650 | Unity mono PR 2236 (GCHandle regression into 6000.6) | https://github.com/Unity-Technologies/mono/pull/2236 | done | read by Z group 1 (see Z007.md) |

| Z651 | dotnet/runtime mono mini-amd64.c (main) | https://github.com/dotnet/runtime/blob/main/src/mono/mono/mini/mini-amd64.c | done | read by Z group 1 (see Z007.md) |

| Z652 | bdwgc upstream vs Unity fork compare | https://github.com/ivmai/bdwgc/compare/master...Unity-Technologies:bdwgc:adbb5d9f63daa742274e67a9c95db3c91d39b1f3 | done | read by Z group 4 (see Z010.md) |

| Z653 | UnityCsReference 6000.6.11f1 BeeBuildPostprocessor.cs | https://github.com/Unity-Technologies/UnityCsReference/blob/6000.6.11f1/Editor/Mono/Modules/BeeBuildPostprocessor.cs | skipped | Z011-F01 used the stripping mapping; rest covered by A05, A06-F08, A08-F10, A01, L01, H01-F08; boot.config gc-max-time-slice=3 detail in Z011 |

| Z654 | Unity-Technologies/DesktopSamples | https://github.com/Unity-Technologies/DesktopSamples | skipped | covered by Z011 (Z053 triage: A01-F30, D17-F05, C06-F18) |

| Z655 | Mimalloc: Free List Sharding in Action (tech report) | https://www.microsoft.com/en-us/research/publication/mimalloc-free-list-sharding-in-action | skipped | abstract page read (Leijen, Zorn, de Moura, MSR-TR-2019-18, June 2019): three page-local sharded free lists give locality, no contention and a fast pa |

| Z656 | Introduction to DOTS, Unity 6 edition (PDF) | https://cdn.bfldr.com/S5BC9Y64/at/n778qmcfrfp9kcr5psrtgsxc/Introduction_to_DOTS_Unity_6_edition_1.pdf | done | Z094-F08, Z094-F09; claims already covered are listed in those findings |

| Z657 | Collections 6.6.0 performance test harness (local) | Library/PackageCache/com.unity.collections@c70d71c1212e/Unity.Collections.PerformanceTests | done | Z091-F01, Z091-F02, Z091-F03; its probe also gave Z091-F04 and Z091-F05 |

| Z658 | dotnet/runtime PR 34225 ConcurrentDictionary volatile hoist | https://github.com/dotnet/runtime/pull/34225 | skipped | covered by Z055 (Unity's ConcurrentDictionary lacks the hoist) |

| Z659 | dotnet/runtime issue 79764 memory model compliance | https://github.com/dotnet/runtime/issues/79764 | skipped | issue read (open since 2022-12-16, priority 3, no analysis beyond the opening post): asks whether CoreCLR's JIT keeps data-dependent reads in order, a |

| Z660 | compiler-rt aarch64 lse.S | https://github.com/llvm/llvm-project/blob/main/compiler-rt/lib/builtins/aarch64/lse.S | skipped | `lse.S` on main differs from llvmorg-18.1.8 only by ARM64EC support and a GCS property note (diff of both files); same dispatch, covered by F06 |

| Z661 | Arm ARM A-profile (FEAT_LSE2, alignment, acquire/release) | https://developer.arm.com/documentation/ddi0487/latest | done | Z386-F05 (issue M.d; B2.2, B2.3, B2.6.10, B2.8.2 and A1.5.7 read; confirms Z163-F07, refines Z163-F08); A1.5.7 also used in Z386-F01 |

| Z662 | Linux arm64 atomic_ll_sc.h | https://github.com/torvalds/linux/blob/master/arch/arm64/include/asm/atomic_ll_sc.h | done | F07 (Linux `atomic_ll_sc.h`, `atomic_lse.h`, commit 8e86f0b409a4) |

| Z663 | corefx SingleConsumerUnboundedChannel.cs @89ab1e83 | https://github.com/dotnet/corefx/blob/89ab1e83a7e00d869e1580151e24f01226acaf3f/src/System.Threading.Channels/src/System/Threading/Channels/SingleConsumerUnboundedChannel.cs | skipped | read for Z055-F07 |

| Z664 | dotnet/runtime PR 87905 SharedArrayPool max arrays per partition 8 to 32 | https://github.com/dotnet/runtime/pull/87905 | done | Z118-F01 |

| Z665 | dotnet/runtime PR 121851 AllocateUninitializedArray in SharedArrayPool | https://github.com/dotnet/runtime/pull/121851 | done | Z118-F01 (corrects Z031-F02's description of #121851) |

| Z666 | dotnet/runtime PR 137490 single-threaded ArrayPool tracking | https://github.com/dotnet/runtime/pull/137490 | done | Z118-F01 |

| Z667 | VS Developer Community: memcpy 10-40 times slower | https://developercommunity.visualstudio.com/t/memcpy-running-10---40-times-slower-when/10943533 | done | Z386-F06 (page read by the coordinator in a browser; Under Investigation, no fix) |

| Z668 | gfoidl Queue benchmarks for corefx#26087 | https://github.com/gfoidl/Benchmarks/tree/master/corefx/System/Collections/Generic/Queue/source/QueueBenchmarks | skipped | CoreCLR-only benchmark code, low value (Z031) |

| Z669 | LLVM 21.1.3 X86.td | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.3/llvm/lib/Target/X86/X86.td | skipped | read for Z069 (F01, F03, F05) |

| Z670 | LLVM 21.1.3 LoopVectorize.cpp | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.3/llvm/lib/Transforms/Vectorize/LoopVectorize.cpp | skipped | read for Z069 (F01, F03, F05) |

| Z671 | LLVM 21.1.3 LoopPeel.cpp | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.3/llvm/lib/Transforms/Utils/LoopPeel.cpp | skipped | read for Z069 (F01, F03, F05) |

| Z672 | SLEEF paper preprint (arXiv 2001.09258) | https://arxiv.org/abs/2001.09258 | skipped | open version of Z357; content covered by I17, Z069-F06 |

| Z673 | xxHash32 specification | https://github.com/Cyan4973/xxHash/blob/dev/doc/xxhash_spec.md | skipped | J15-F01 read spec v0.2.0 at 2ec67cae; finalizer use in Z069-F07; behaviour on Unity keys in F01 |

| Z674 | dotnet/runtime PoolingAsyncValueTaskMethodBuilderT.cs | https://github.com/dotnet/runtime/blob/b94464c867fa49266d929548764ec4106913060f/src/libraries/System.Private.CoreLib/src/System/Runtime/CompilerServices/PoolingAsyncValueTaskMethodBuilderT.cs | skipped | read for Z084-F07 |

| Z675 | Unity mono Timer.cs at 2afa1186 | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mcs/class/corlib/System.Threading/Timer.cs | skipped | read for Z084-F04 |

| Z676 | Unity mono referencesource thread.cs at 2afa1186 | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mcs/class/referencesource/mscorlib/system/threading/thread.cs | skipped | read for Z084-F02 |

| Z677 | Burger and Dybvig, Printing Floating-Point Numbers Quickly and Accurately (PLDI 1996) | https://www.cs.indiana.edu/~dyb/pubs/FP-Printing-PLDI96.pdf | done | F01, F02 (PDF: the sources.md URL now redirects to a department page; the identical file was read from the Wayback Machine snapshot of that URL, 2019- |

| Z678 | NLinq aot-size-bench RESULTS.md | https://github.com/agocke/NLinq/blob/main/aot-size-bench/RESULTS.md | done | F05 |

| Z679 | PerformanceSensitiveAnalyzers source in dotnet/roslyn | https://github.com/dotnet/roslyn/tree/main/src/RoslynAnalyzers/PerformanceSensitiveAnalyzers | skipped | read for Z126 (PSA attribute gate, unused Allow* flags) |

| Z680 | JetBrains inspection: Lambda must not capture context | https://www.jetbrains.com/help/rider/LambdaShouldNotCaptureContext.html | skipped | covered by N01-F03 (same page read 2026-12-09; re-read: unchanged, dated 11 Feb 2024). It fires only where a lambda passed to a `[RequireStaticDelegat |

| Z681 | JetBrains inspection: Usage of default struct equality | https://www.jetbrains.com/help/rider/UsageOfDefaultStructEquality.html | done | the page restates N01-F12; new here: F01 measures default struct equality on Unity's x64 Mono and IL2CPP (cost, allocation, hash collisions, the NaN k |

| Z682 | DapperAOT getting started | https://github.com/DapperLib/DapperAOT/blob/main/docs/gettingstarted.md | skipped | interceptor and SDK requirements Unity 6.6 cannot meet (Z126, Z581) |

| Z683 | Batched Ranged Random Integer Generation (Brackett-Rozinsky, Lemire) | https://arxiv.org/abs/2408.06213 | skipped | Z092-F05 (batched dice rolls: algorithm, 32-bit C# 9 form, exactness check, x64 Mono timing; paper CC BY 4.0) |

| Z684 | Binary Fuse Filters (Graf, Lemire) | https://arxiv.org/abs/2201.01174 | done | F07 (4-wise and 16-bit variants from the paper, arXiv HTML v1; Z092-F06 already ported and timed the 3-wise 8-bit filter) |

| Z685 | Xor Filters (Graf, Lemire) | https://arxiv.org/abs/1912.08258 | done | F07 (xor+ and xor 16 from the paper, arXiv HTML v3; construction by peeling already in Z092-F06) |

| Z686 | Computing the number of digits of an integer quickly (Lemire 2021-05-28) | https://lemire.me/blog/2021/05/28/computing-the-number-of-digits-of-an-integer-quickly/ | skipped | Z092-F02 (the post's 9/32 log estimate with a 9-entry correction table was timed there on x64 Mono: 11.7-16.6 ns, slower than the Willets table) |

| Z687 | cassioneri/calendar | https://github.com/cassioneri/calendar | skipped | GPL-3.0 code; Z223 skipped (Z092) |

| Z688 | Genbox/CSharpFastPFOR | https://github.com/Genbox/CSharpFastPFOR | done | F10 |

| Z689 | jonmat/FastIndex | https://github.com/jonmat/FastIndex | done | F11 |

| Z690 | Stream VByte paper | https://arxiv.org/abs/1709.08990 | skipped | I06-F13 (Stream VByte, zigzag and delta coding timed on Mono) |

| Z691 | Mula and Lemire, Base64 encoding and decoding at almost the speed of a memory copy | https://arxiv.org/abs/1910.05109 | skipped | AVX-512 VBMI; Burst has no AVX-512 (B06-F01); technique in Z131-F03/F06 |

| Z692 | gfoidl.Base64 | https://github.com/gfoidl/Base64 | done | Z131-F10 |

| Z693 | WojciechMula toys simd-parse-hex | https://github.com/WojciechMula/toys/tree/master/simd-parse-hex | skipped | sample code; algorithm compiled in Z131-F06 |

| Z694 | Khuong and Morin arraylayout code and results | https://github.com/patmorin/arraylayout | skipped | covered by Z326-F01; CC BY 4.0 src/ |

| Z695 | jermp/psds | https://github.com/jermp/psds | skipped | covered by Z326-F04; MIT |

| Z696 | WojciechMula/sse-popcount | https://github.com/WojciechMula/sse-popcount | done | Z326-F08 |

| Z697 | CountOnes/hamming_weight | https://github.com/CountOnes/hamming_weight | skipped | covered by Z326-F05; Apache-2.0 |

| Z698 | WojciechMula toys simd-min-index | https://github.com/WojciechMula/toys/tree/master/simd-min-index | skipped | covered by Z326-F03; BSD-2-Clause |

| Z699 | Drepper on LWN (What every programmer should know about memory) | https://lwn.net/Articles/255364/ | done | Z326-F09 (parts 2, 3, 6) |

| Z700 | Langdale, ARM NEON PMOVMSKB substitute (gist) | https://gist.github.com/geofflangdale/99393863c8cae3e83195a5e592e7dc82 | skipped | covered by Z131-F08 (vsri mask needs ld4; no gain in Burst) |

| Z701 | Kutenin, Porting x86 vector bitmask optimizations to Arm NEON | https://developer.arm.com/community/arm-community-blogs/b/servers-and-cloud-computing-blog/posts/porting-x86-vector-bitmask-optimizations-to-arm-neon | done | F02 (iteration and any-test shapes; Burst ARM64 asm); the post's main `shrn` trick is already E09-F13, I08-F05, Z131-F06 and F08 |

| Z702 | aklomp/base64 | https://github.com/aklomp/base64 | skipped | technique reference only; Burst port path in Z131-F10 |

| Z703 | Cox, Floating-Point Printing and Parsing Can Be Simple And Fast | https://research.swtch.com/fp | done | F03 (C# 9 and Burst ports of the unrounded-scaling core: exact, BSD-3-Clause; on Mono 2-2.6 times faster than csFastFloat on 17-digit text and 4-30 ti |


| Z705 | Intel VTune Cookbook: Profiling games built with Unity (2025.4) | https://www.intel.com/content/www/us/en/docs/vtune-profiler/cookbook/2025-4/profiling-games-built-with-unity.html | done | read and cited in Z177.md |

| Z706 | Unity Discussions: Intel VTune function names | https://discussions.unity.com/t/intel-vtune-function-names/705552 | done | read and cited in Z177.md |

| Z707 | Microsoft: Recording hardware performance (PMU) events | https://learn.microsoft.com/en-us/windows-hardware/test/wpt/recording-pmu-events | done | read and cited in Z177.md |

| Z708 | VTune user guide 2026.1, Microarchitecture Exploration | https://www.intel.com/content/www/us/en/docs/vtune-profiler/user-guide/2026-1/general-exploration-analysis.html | done | read and cited in Z177.md |

| Z709 | MSO-Scripts wiki, Symbol Resolution | https://github.com/microsoft/MSO-Scripts/wiki/Symbol-Resolution | done | read and cited in Z177.md |

| Z710 | Profile Analyzer 1.5 changelog | https://docs.unity3d.com/Packages/com.unity.performance.profile-analyzer@1.5/changelog/CHANGELOG.html | done | read and cited in Z177.md |

| Z711 | UltraMcp | https://github.com/KirillOsenkov/UltraMcp | done | read and cited in Z177.md |

| Z712 | libpopcnt | https://github.com/kimwalisch/libpopcnt | skipped | C library; popcount shapes covered by Z326-F05/F08 |

| Z713 | LWN Drepper part 7 (memory performance tools) | https://lwn.net/Articles/257209/ | skipped | Linux-era tools; O13 covers perf |

| Z714 | Pragmastat | https://github.com/AndreyAkinshin/pragmastat | done | read and cited in Z091.md |

| Z715 | Pragmastat manual (HTML) | https://pragmastat.dev/ | done | read and cited in Z091.md |

| Z716 | GetSystemTimePreciseAsFileTime (Microsoft docs) | https://learn.microsoft.com/en-us/windows/win32/api/sysinfoapi/nf-sysinfoapi-getsystemtimepreciseasfiletime | done | read and cited in Z091.md |

| Z717 | Unity mono fork method-to-ir.c (unity-6000.6-mbe) | https://github.com/Unity-Technologies/mono/blob/unity-6000.6-mbe/mono/mini/method-to-ir.c | done | read and cited in Z091.md |

| Z718 | Intel support article 000055650, JCC erratum | https://www.intel.com/content/www/us/en/support/articles/000055650.html | done | read and cited in Z162.md |

| Z719 | MSVC blog: JCC Erratum Mitigation in MSVC (2020-02-04) | https://devblogs.microsoft.com/cppblog/jcc-erratum-mitigation-in-msvc | done | read and cited in Z162.md |

| Z720 | Mozilla bug 1596565 (JCC erratum in a JIT) | https://bugzilla.mozilla.org/show_bug.cgi?id=1596565 | done | F04 (with Z721): SpiderMonkey's JCC-erratum measurements and WONTFIX; Unity's Mono JIT has no mitigation |

| Z721 | .NET JIT JCC erratum gist (kunalspathak) | https://gist.github.com/kunalspathak/fe97e3dea349b5a5aa714ef7228fee8e | done | F04 (with Z720): RyuJIT's mitigation is an unimplemented design (issue #93243 still open) |

| Z722 | Linux arch/x86/kernel/cpu/bus_lock.c | https://github.com/torvalds/linux/blob/master/arch/x86/kernel/cpu/bus_lock.c | done | read and cited in Z162.md |

| Z723 | Linux sysctl kernel docs, split_lock_mitigate | https://docs.kernel.org/admin-guide/sysctl/kernel.html | done | read and cited in Z162.md |

| Z724 | Linux: Bus lock detection and handling | https://docs.kernel.org/arch/x86/buslock.html | done | read and cited in Z162.md |

| Z725 | VTune Cookbook: Top-down Microarchitecture Analysis Method (current) | https://www.intel.com/content/www/us/en/docs/vtune-profiler/cookbook/current/top-down-microarchitecture-analysis-method.html | done | read and cited in Z162.md |

| Z726 | LLVM ARMTargetTransformInfo.h at llvmorg-21.1.3 | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.3/llvm/lib/Target/ARM/ARMTargetTransformInfo.h | done | read and cited in Z162.md |

| Z727 | IEEE 754 min/max semantics gist (stephentyrone) | https://gist.github.com/stephentyrone/e523f63c0dd2c1d3bf27ee9d0e0d83f9 | done | F05: the gist's commutativity and associativity axioms checked against Unity's min/max forms; `math.min/max/clamp/saturate` zero signs differ between  |

| Z728 | Visual Studio Developer Community 10906320 (CRT copy slowdown, marked fixed) | https://developercommunity.visualstudio.com/t/10906320 | done | Z386-F06 (Closed - Fixed in VS 18.0, toolset 14.50; Unity engine and Mono runtime binaries are older) |

| Z729 | LLVM FunctionImport.cpp (llvmorg-18.1.8) | https://github.com/llvm/llvm-project/blob/llvmorg-18.1.8/llvm/lib/Transforms/IPO/FunctionImport.cpp | done | read and cited in Z341.md |

| Z730 | LLVM AArch64Subtarget.cpp (llvmorg-21.1.3) | https://github.com/llvm/llvm-project/blob/llvmorg-21.1.3/llvm/lib/Target/AArch64/AArch64Subtarget.cpp | done | read and cited in Z341.md |

| Z731 | AMD GPUOpen cpu-core-counts sample (MIT) | https://github.com/GPUOpen-LibrariesAndSDKs/cpu-core-counts | done | read and cited in Z163.md |

| Z732 | Arm herdtools7 Armv8 memory model | https://github.com/herd/herdtools7 | done | read and cited in Z163.md |

| Z733 | QEMU AArch64 translator (translate-a64.c) | https://github.com/qemu/qemu/blob/master/target/arm/tcg/translate-a64.c | done | read and cited in Z163.md |

| Z734 | Linux commit 8e86f0b409a4 (acquire + release is not a full barrier) | https://github.com/torvalds/linux/commit/8e86f0b409a44193f1587e87b69c5dcf8f65be67 | done | read and cited in Z163.md |

| Z735 | Apple: Tuning your code's performance for Apple silicon | https://developer.apple.com/documentation/apple-silicon/tuning-your-code-s-performance-for-apple-silicon | done | F06: the public page's QoS, spin/yield and work-distribution advice mapped onto Unity's job system (Z163-F02 has the runtime side); Z403 stays gated,  |

| Z736 | Unity Asset Store: Optimizing Collisions with Burst and Neon Intrinsics | https://assetstore.unity.com/packages/essentials/tutorial-projects/optimizing-collisions-with-burst-and-neon-intrinsics-196303 | skipped | historical: public page shows publisher Arm, free, v1.0 released 2021-07-09 for Unity 2020.3.8, 82.1 KB, Standard Unity Asset Store EULA (Extension As |

| Z737 | Arm Learning Path: sse2neon | https://learn.arm.com/learning-paths/cross-platform/intrinsics/sse2neon/ | skipped | C/C++ porting only; Burst Neon intrinsics covered by G14, I08 |

| Z738 | Arm blog: Porting to Arm intrinsics with SIMDe | https://developer.arm.com/community/arm-community-blogs/b/tools-software-ides-blog/posts/porting-to-arm-intrinsics-with-simde | skipped | C/C++ porting only; Burst Neon intrinsics covered by G14, I08 |

| Z739 | dawidborycki/Arm.SVE2 (GPL-3.0) | https://github.com/dawidborycki/Arm.SVE2 | skipped | C++ only, GPL-3.0; Burst has no SVE intrinsics (G14-F03, Z163) |

| Z740 | Patterns for Parallel Programming, direct PDF | https://download.microsoft.com/download/3/4/d/34d13993-2132-4e04-ae48-53d3150057bd/Patterns_of_Parallel_Programming_CSharp.pdf | done | used by Z083 (read, describe only) |

| Z741 | Burger and Dybvig PDF, Wayback copy | https://web.archive.org/web/20191026055912/https://cs.indiana.edu/~dyb/pubs/FP-Printing-PLDI96.pdf | done | used by Z083 (read, describe only) |

| Z742 | Why Exceptions should be Exceptional (Matt Warren) | http://mattwarren.org/2016/12/20/Why-Exceptions-should-be-Exceptional/ | done | Z118-F05 (post read; IL2CPP throw cost by depth measured; Mono already in M03-F06, which the first run missed) |

| Z743 | Analyzing distribution of Mono GC collections (Akinshin) | https://aakinshin.net/posts/mono-gc-collects/ | done | Z118-F10 (post is SGen; Unity's Boehm log behaviour probed) |

| Z744 | Unrolling of small loops in different JIT versions (Akinshin) | https://aakinshin.net/posts/unrolling-of-small-loops-in-different-jit-versions/ | skipped | post read (2015-03-02): LegacyJIT x86/x64 and RyuJIT CTP5 on two tiny loops (a full unroll of a 4-iteration sum on CLR4 x86, a CLR2 x86 unroll bug); n |

| Z745 | Arm64 Hardware Intrinsics APIs in .NET parts 2-7 (Kunal Pathak) | https://kunalspathak.github.io/2020-09-26-.NET-Hardware-Intrinsics-Part2/ | skipped | parts 2-8 of the generated per-API `AdvSimd` catalogue (part 2 read, 2020-09-26: compares, conversions with each rounding mode as one `fcvt*` instruct |

| Z746 | Peephole optimizations in .NET (Kunal Pathak) | https://kunalspathak.github.io/2020-08-08-ARM64-peephole-optimizations/ | skipped | post read (2020-08-08): six ARM64 peepholes RyuJIT lacked then (`ldp`/`stp` pairing, `str xzr` merging, redundant `mov`, load after store, repeated lo |

| Z747 | Unsafe Bounds Checking (damageboy) | https://bits.houmus.org/2019-11-08/unsafe-bounds-checking | done | Z118-F11 |

| Z748 | This Goes to Eleven parts 2-5 (damageboy) | https://bits.houmus.org/2020-01-29/this-goes-to-eleven-pt2 | done | Z118-F07 (parts 2-5; part 2 is an AVX2 primer, parts 3-5 read in detail) |

| Z749 | Fixing Performance Problems - 2019.3 (Unity Learn) | https://learn.unity.com/tutorial/fixing-performance-problems-2019-3 | skipped | claims covered by existing findings (Z094 triage of Z184) |

| Z750 | Optimize your game performance for consoles and PCs (Unity 6) PDF | https://cdn.bfldr.com/S5BC9Y64/at/xbhk7z8kvttn35t3nx45mm98/Optimize_your_game_performance_for_consoles_and_PCs_in_Unity_Unity_6_edition_e-book.pdf | done | Z094-F11 to F16 (e-book PDFs read) |

| Z751 | Optimize your game performance for mobile, XR and the web (Unity 6) PDF | https://cdn.bfldr.com/S5BC9Y64/at/3mp8w3wk36k2k6mmj5pbbr/Optimize_your_game_performance_for_mobile__XR__and_the_web_in_Unity_Unity_6_edition_e-book.pdf | done | Z094-F11 to F16 (e-book PDFs read) |

| Z752 | Lessons in Extreme .NET Performance, slide text | https://www.slideshare.net/InfoQ/lessons-in-extreme-net-performance | done | read in Z083 (F08) |

| Z753 | Writing Allocation Free Code in C#, slide text | https://www.slideshare.net/slideshow/matt-ellis-writing-allocation-free-code-in-c/140921346 | done | read in Z083 (Z512 triage) |

| Z754 | Look Mommy, No GC! slides | https://www.slideshare.net/dinazil/look-mommy-no-gc | done | read in Z083 (Z513 triage) |

| Z755 | look-mommy-no-gc demos | https://github.com/dinazil/look-mommy-no-gc | skipped | demo code; talk covered per Z083 Z513 triage |

| Z756 | redknightlois/performance-course | https://github.com/redknightlois/performance-course | skipped | no license, describe only; talk covered per Z083 Z514 triage |

| Z757 | goldshtn/simd-workshop | https://github.com/goldshtn/simd-workshop | skipped | no license; SIMD covered by I08/I11/E07 |

| Z758 | Binary Fuse Filters, arXiv HTML | https://arxiv.org/html/2201.01174v1 | done | read in Z083 (F07) |

| Z759 | Xor Filters, arXiv HTML | https://arxiv.org/html/1912.08258v3 | done | read in Z083 (F07) |

| Z760 | Unity mono fork icall.c at 2afa1186 | https://github.com/Unity-Technologies/mono/blob/2afa1186d972584e9f51fe1472f516f8bd15fdc8/mono/metadata/icall.c | done | read in Z083 (F08) |

| Z761 | Squeezing the Hardware slides (PDF, Wayback) | https://webcf.waybackmachine.org/web/20240523053045/https://assets.contentful.com/9n3x4rtjlya6/3cEn7Rd4JqIu42ASugSAiY/17ee0ad51a6e15bfaa80c22e45dc747e/Sasha-Goldshtein_Squeezing-the-hardware-to-make-performance-juice.pdf | skipped | PDF fetched on retry (Wayback `id_` copy, 1.88 MB, 36 slides, DotNext Moscow 2016). Read in full; every technique is already covered and its numbers a |

| Z762 | Game engine-specific optimization techniques for Unity (Menyus777) | https://github.com/Menyus777/Game-engine-specific-optimization-techniques-for-Unity | done | Z762-F01 (update manager: 2019.4 Development-player numbers checked against Z094-F04), Z762-F02 (hand-expanded `Vector3` math, re-measured on 6.6 Mono |

| Z763 | Unity Project Auditor | https://github.com/Unity-Technologies/ProjectAuditor | done | Z762-F03 (how it ships in 6.6, rules package versions, bundled 1.0.1 broken), Z762-F04 (critical-context model), Z762-F05 (IL allocation and boxing ru |

| Z764 | JetBrains blog: Unusual ways of boosting up app performance, lambdas and LINQs (2014) | https://blog.jetbrains.com/dotnet/2014/07/24/unusual-ways-of-boosting-up-app-performance-lambdas-and-linqs/ | skipped | .NET Framework era; 6.6 rules covered by A09-F07, K04-F02 |

| Z765 | Vectorizer and parallelizer messages (Microsoft Learn) | https://learn.microsoft.com/en-us/cpp/error-messages/tool-errors/vectorizer-and-parallelizer-messages | done | read and cited in Z118.md (F04) |

| Z766 | .NET Core 3.0 Intrinsics in Real Life parts 2-3 (damageboy) | https://bits.houmus.org/page2/ | skipped | low priority; F08 covers the Unity forms of the technique |

| Z767 | FlatBuffers internals | https://flatbuffers.dev/internals/ | skipped | covered by J05-F19, J05-F20 (Z552 skipped) |

| Z768 | UnityCsReference CompilationPipeline.cs at 6000.6.11f1 | https://github.com/Unity-Technologies/UnityCsReference/blob/6000.6.11f1/Editor/Mono/Scripting/ScriptCompilation/CompilationPipeline.cs | done | read; Z484-F11 |

| Z769 | dotnet/runtime FormattedLogValues.cs at v8.0.18 | https://github.com/dotnet/runtime/blob/v8.0.18/src/libraries/Microsoft.Extensions.Logging.Abstractions/src/FormattedLogValues.cs | done | read; Z484-F09 |

| Z770 | dotnet/runtime Utf8JsonWriter.WriteValues.Float.cs at v8.0.18 | https://github.com/dotnet/runtime/blob/v8.0.18/src/libraries/System.Text.Json/src/System/Text/Json/Writer/Utf8JsonWriter.WriteValues.Float.cs | done | read; Z484-F08 |

| Z771 | Cistern.ValueLinq | https://github.com/manofstick/Cistern.ValueLinq | done | F01 (loadability, correctness, timings), F02 (struct-function boxing), F03 (`Vector<T>` path), F09 (IL2CPP code size grows with the square of the site |

| Z772 | LinqAF | https://github.com/kevin-montrose/LinqAF | done | F06 (licence, targets, Mono run, IL2CPP Minimal build failure), F07 (IL2CPP run with Conservative stripping), F09 (code size per site) |

| Z773 | JM.LinqFaster | https://github.com/jackmott/LinqFaster | done | F04 (eager allocations, fused forms), F03 (LinqFaster.SIMD on software `Vector<T>`), F08 (second and third Mono runs), F09 (code size per site) |

| Z774 | Decoding billions of integers per second through vectorization (Lemire, Boytsov) | https://arxiv.org/abs/1209.2137 | done | F05 (layouts, exceptions, differential coding; checked against Z092-F08), F10 (Burst asm of the patch loop and block width) |

| Z775 | Cox, Fast Unrounded Scaling: Proof by Ivy | https://research.swtch.com/fp-proof | skipped | exactness checked by probe in Z680-F03 (42,140 printed, 82,150 parsed values) |

| Z776 | rsc/fpfmt | https://github.com/rsc/fpfmt | done | read and ported; Z680-F03 |

| Z777 | Nigel Tao, The Eisel-Lemire ParseNumberF64 Algorithm | https://nigeltao.github.io/blog/2020/eisel-lemire.html | skipped | covered by Z131-F01 and Z680-F03 |

| Z778 | nadezhin/verify-todec | https://github.com/nadezhin/verify-todec | skipped | proof background; Z680-F03 settles exactness by probe |

| Z779 | dotnet/runtime issue 93243 | https://github.com/dotnet/runtime/issues/93243 | done | read; Z680-F04 |

| Z780 | dotnet/runtime issue 35730 | https://github.com/dotnet/runtime/issues/35730 | skipped | covered by Z162-F06 and Z680-F04 |

| Z781 | Mozilla bug 1596844 | https://bugzilla.mozilla.org/show_bug.cgi?id=1596844 | skipped | covered by Z680-F04 |

| Z782 | hadashiA/VContainer | https://github.com/hadashiA/VContainer | done | F01 (package, codegen, stripping), F02 (resolve cost), F03 (PlayerLoop and tick-loop cost) |

| Z783 | com.unity.project-auditor-rules package manual 3.2 | https://docs.unity3d.com/Packages/com.unity.project-auditor-rules@3.2/manual/index.html | skipped | covered by Z762-F03 (3.2.0 installed and probed on 6000.6.11f1) |

| Z784 | com.unity.project-auditor-rules registry metadata | https://packages.unity.com/com.unity.project-auditor-rules | skipped | covered by Z762-F03 (3.2.0 installed and probed on 6000.6.11f1) |

| Z785 | Cistern.Linq | https://github.com/manofstick/Cistern.Linq | skipped | history only; Z771-F01 covers Cistern.ValueLinq |

| Z786 | NoAlloq | https://github.com/VictorNicollet/NoAlloq | done | F04 |

| Z787 | LinqGen | https://github.com/cathei/LinqGen | done | F05 (generator in 6.6, emitted code, `ToList` layout, timings), F06 (IL2CPP code size per call site) |

| Z788 | fast-pack/FastPFOR | https://github.com/fast-pack/FastPFOR | done | read; Z771-F05 |

| Z789 | Cistern.ValueLinq AOT report | https://manofstick.github.io/Cistern.ValueLinq/Benchmark/Reports/Results/aot-report.html | skipped | NativeAOT, not IL2CPP; IL2CPP slope is Z771 Left to do |

| Z790 | Apple Firestorm microarchitecture (Dougall Johnson) | https://dougallj.github.io/applecpu/firestorm.html | done | F01 (width, units, buffers), F02 (arithmetic latencies), F03 (loads, store forwarding, register-file crossings), F04 (atomics and barriers); Ertl's me |

| Z791 | Weak vs. Strong Memory Models (Preshing) | https://preshing.com/20120930/weak-vs-strong-memory-models/ | done | F01 (reorderings per backend), F02 (ARM64 litmus probe design); also read Preshing's companion posts 2012-05-15 and 2012-10-19 |

| Z792 | Emscripten: Using SIMD with WebAssembly | https://emscripten.org/docs/porting/simd.html | done | F01 (what wasm SIMD128 offers and what Emscripten emulates), F02 (which Unity 6.6 Web code gets SIMD128, under which Player settings) |

| Z793 | ISPC Performance Guide | https://ispc.github.io/perfguide.html | done | Z793-F01..F11 (Z792.md); F07 timed layouts on i7-5930K (Burst SoA fastest; IL2CPP fixed[8] blocks fastest managed; Mono lean struct fastest; float3 ops 3-5x slower in Mono); F08 [NoAlias] saves 37 ns per 16-element call; F09 subset-field passes (Burst SoA 3-12x lean struct; IL2CPP SoA wins only for 1-2 field passes; Mono never); F10 SSE2 Burst slower only for cache-resident SoA (up to 2x); F11 parallel jobs: DRAM saturates at ~3 threads, layouts converge except bytes per element |

| Z794 | ECS back and forth, part 2 (skypjack) | https://skypjack.github.io/2019-03-07-ecs-baf-part-2/ | done | Z794-F01..F06 (Z792.md); F06 timed on i7-5930K: sparse set beats Dictionary 2-17x on Mono/IL2CPP at 1k-1M incl. 16x id range |

| Z795 | Handles are the better pointers (Andre Weissflog) | https://floooh.github.io/2018/06/17/handles-vs-pointers.html | done | Z795-F01..F07 (Z792.md); F07 timed: generation-handle slot pool fastest lookup (~10.5 ns at 1M), scans 1.7-3x a packed array |

| Z796 | Implementation of A* (Red Blob Games) | https://www.redblobgames.com/pathfinding/a-star/implementation.html | done | Z796-F01..F08 (Z792.md); F08 timed grid A*: flat arrays plus struct heap 2.1-4.8 ms at 256; Red Blob sample 400-600x slower per node from default struct hash |

| Z797 | Spatial Partition (Game Programming Patterns) | https://gameprogrammingpatterns.com/spatial-partition.html | skipped | Covered by I02-F25 (the same Nystrom chapter, read under I05: grid first, quadtree/k-d/BSP trade-offs, counting-sorted grid shape for Unity), B16-F23  |

| Z798 | Locks Aren't Slow; Lock Contention Is (Preshing) | https://preshing.com/20111118/locks-arent-slow-lock-contention-is/ | done | Z798-F01..F03 (Z790.md): contended lock timings on i7-5930K Mono and IL2CPP (Preshing model); IL2CPP locks share one process-wide monitor free-list ceiling (3-4 M/s) |

| Z799 | Thread Stack Size (Microsoft Learn) | https://learn.microsoft.com/en-us/windows/win32/procthread/thread-stack-size | done | Z799-F01 to F04 (Z790.md): Windows x64 stack sizes measured in Mono and IL2CPP players; EnsureSufficientExecutionStack a no-op on IL2CPP; other platforms hardware-limited |

| Z800 | Threading Programming Guide: Thread Management (Apple) | https://developer.apple.com/library/archive/documentation/Cocoa/Conceptual/Multithreading/CreatingThreads/CreatingThreads.html | done | Z799-F01 (Apple defaults and the IL2CPP/Mono paths on iOS and macOS) |

| Z801 | Performance speed limits (Travis Downs) | https://travisdowns.github.io/blog/2019/06/11/speed-limits.html | done | Z790.md F09 (speed-limit method, Unity asm and counter mapping), F10 (per-core limits not in F01); page at 6485cf49 |

| Z802 | Extenject (Zenject fork) | https://github.com/Mathijs-Bakker/Extenject | done | Z802.md F01-F13; F10-F13 2026-12-13: VContainer timings, chain of 6, unbaked Zenject Mono, Low/High stripping; left optional: Mono Low/High, F10 vs F07/F09 Reflex setter conflict |

| Z803 | Reflex (Unity DI container) | https://github.com/gustavopsantos/Reflex | done | Z802.md (with Z802) |

| Z804 | dotnet/runtime discussion 77192 | https://github.com/dotnet/runtime/discussions/77192 | done | Z804-F01..F07 (Z804.md): F01 CoreCLR lookup cost does not apply (Mono specializes, IL2CPP shared body calls direct; nested-class generic statics use RGCTX); F02 IL2CPP generic depth; F04 struct pipeline vs System.Linq vs loop, IL2CPP step to fully shared at 8 operators (39 ns, slower than System.Linq); F05 --maximum-recursive-generic-depth=20 removes the step (3.1x), i7-5930K; F06 W^k/P^k past the limit about 10/15 ns per shared level (k=16: 102/160 ns, 16x/9x depth 20, 2.5x/4.2x Mono), i7-5930K; F07 depth 70 on the depth-64 program: no measurable clean-build cost (conversion 3.6 s both, C++ compile +4% inside spread, C++ +0.64%), i7-5930K |

| Z805 | Unity forum: IL2CPP max nested generic types | https://forum.unity.com/threads/il2cpp-max-nested-generic-types.540534/ | done | Z804-F02, F03: IL2CPP specializes only depth <=6 (method counts a level), silent fully shared fallback beyond; --maximum-recursive-generic-depth via SetAdditionalIl2CppArgs works; GVM iterations |

| Z806 | Like regular LINQ but faster and without allocations | https://blog.devgenius.io/like-regular-linq-but-faster-and-without-allocations-is-it-possible-3d4724632e2a | skipped | page unreachable (Z804.md) |

| Z807 | VS Developer Community 11190143: x64 VCRuntime 14.51/14.52 masked AVX-512 copies slow at page end (Zen 5) | https://developercommunity.visualstudio.com/t/11190143 | done | read in the browser pane by the coordinator; Z386-F06 |

| Z808 | Unity Discussions 1654372: So your code is slow (General C# and DOTS-specific performance tips) | https://discussions.unity.com/t/1654372 | skipped | Duplicate of B13: the same Brian Will article (Unity Learn 'General C# and DOTS-specific performance tips') republished by TechnicalContentTeam on Uni |

| Z809 | EnTT wiki: Crash Course, entity-component system | https://github.com/skypjack/entt/wiki/Crash-Course:-entity-component-system | done | Z809-F01..F05, F14, F19 (Z809.md); F14 timed sparse-set variants: version-in-sparse, paging, tombstones; F19 timed (T3): Burst paged sparse array (Malloc pages) costs 1.04-1.8x per lookup, saves 4-7.5x sparse memory only with clustered ids |

| Z810 | BitSquid: Managing decoupling part 4, the ID lookup table | http://bitsquid.blogspot.com/2011/09/managing-decoupling-part-4-id-lookup.html | done | Z809-F06, F13: BitSquid ID table, FIFO reuse bound, packed array capacity-1 |

| Z811 | Molecular Matters: Adventures in data-oriented design part 3c, external references | https://blog.molecular-matters.com/2013/07/24/adventures-in-data-oriented-design-part-3c-external-references/ | done | Z809-F07 (with part 3b): handle layout, generation checks stripped only where stale handles are bugs (UNITY_ENABLE_CHECKS) |

| Z812 | Chen et al.: Priority Queues and Dijkstra's Algorithm (UTCS TR-07-54, 2007) | https://www3.cs.stonybrook.edu/~rezaul/papers/TR-07-54.html | done | Z812-F08, F16, F17, F18 (Z809.md); F16 timed: on grids duplicate insert and decrease-key tie within ~7%; F17 timed (T3): binary against 4-ary heap, no arity wins everywhere (backend and priority pattern decide, up to 1.8x either way); F18 timed (T3): on random digraphs decrease-key 1.3-1.5x faster than duplicates up to 65,536 nodes, tie at 1M |

| Z813 | BlueRaja High-Speed Priority Queue for C# | https://github.com/BlueRaja/High-Speed-Priority-Queue-for-C-Sharp | done | Z813-F09..F12, F15, F20 (Z809.md); F15 timed: struct heap 2-6x faster than BlueRaja with incremental GC on; F20 Editor-timed (T3): with Unity's DEBUG define FastPriorityQueue costs 16x per pair at 1k, 780x at 64k, ~13,500x at 1M (O(capacity) scan per Dequeue) |

| Z814 | Anton Ertl: Memory Dependency Microbenchmark | https://www.complang.tuwien.ac.at/anton/memdep/ | done | used in Z790-F03 |

| Z815 | Dougall Johnson: Apple M1 Load and Store Queue Measurements | https://dougallj.wordpress.com/2021/04/08/apple-m1-load-and-store-queue-measurements/ | done | used in Z790.md |

| Z816 | Preshing: This Is Why They Call It a Weakly-Ordered CPU | https://preshing.com/20121019/this-is-why-they-call-it-a-weakly-ordered-cpu/ | done | used in Z791.md findings (Z790.md) |

| Z817 | Preshing: Memory Reordering Caught in the Act | https://preshing.com/20120515/memory-reordering-caught-in-the-act/ | done | used in Z790.md (ARM64 litmus probe design) |

| Z818 | Chen, Qu, Zhang: Dissecting Conditional Branch Predictors of Apple Firestorm and Qualcomm Oryon | https://arxiv.org/abs/2411.13900 | done | Z821-F06 (Z821.md): full paper; Firestorm and Oryon TAGE sizes, path history, code-layout scatter; no mispredict penalty stated |

| Z819 | bionic pthread_internal.h (Android) | https://github.com/aosp-mirror/platform_bionic/blob/main/libc/bionic/pthread_internal.h | done | used in Z799-F01 |

| Z820 | pthread_create(3), Linux man-pages | https://man7.org/linux/man-pages/man3/pthread_create.3.html | done | used in Z799-F01 |

| Z821 | Travis Downs: Memory Disambiguation on Skylake | https://github.com/travisdowns/uarch-bench/wiki/Memory-Disambiguation-on-Skylake | done | Z821-F01: Skylake memory disambiguation predictor, watchdog, 32-33 cycle wrong hoist |

| Z822 | Henry Wong, Measuring Reorder Buffer Capacity | http://blog.stuffedcow.net/2013/05/measuring-rob-capacity/ | done | Z821-F02: robsize method, ROB windows per core (Ertl table), MLP rule |

| Z823 | Henry Wong, Return address stack microbenchmarks | http://blog.stuffedcow.net/2018/04/ras-microbenchmarks/ | done | Z821-F04: return address stack depth, call and return cost, in-flight call limit |

| Z824 | Fabian Giesen, A whirlwind introduction to dataflow graphs | https://fgiesen.wordpress.com/2018/03/05/a-whirlwind-introduction-to-dataflow-graphs/ | done | Z821-F05: dataflow-graph bound, loop-carried chains |

| Z825 | Veedrac, microarchitecturometer | https://github.com/Veedrac/microarchitecturometer | done | Z821-F03: builds with Unity's NDK clang for Android arm64 (not run); padding range must widen for big cores |

| Z826 | Henry Wong, Store-to-Load Forwarding and Memory Disambiguation in x86 Processors | http://blog.stuffedcow.net/2014/01/x86-memory-disambiguation/ | todo | aliasing costs in steady state across x86 cores, possibly Haswell (the test machine) (found by Z821) |

| Z827 | Anton Ertl, Reorder buffer size of various CPUs | http://www.complang.tuwien.ac.at/anton/robsize/ | todo | ROB and register-file sizes incl. Arm mobile big cores and Oryon; per-core result files not read (found by Z821) |

| Z828 | Intel patent US8549263 (memory disambiguation watchdog) | https://patents.google.com/patent/US8549263 | todo | hardware background for Z821-F01; low value (found by Z821) |

| Z829 | RealWorldTech robsize thread (Downs register files) | http://www.realworldtech.com/forum/?threadid=166772&curpostid=167685 | todo | Skylake and Haswell register-file measurements; not read (found by Z821) |

| Z830 | EnTT source, entity folder | https://github.com/skypjack/entt/tree/main/src/entt/entity | todo | implementation behind the wiki: version in sparse slots, paging, deletion policies (found by Z809) |

| Z831 | Russ Cox, Using uninitialized memory for fun and profit | https://research.swtch.com/sparse | todo | classic back-pointer sparse set (background for DOD-11) (found by Z809) |

| Z832 | Sanders, Fast priority queues for cached memory | https://doi.org/10.1145/351827.384249 | todo | fastest heap in TR-07-54 (found by Z809) |

| Z833 | LaMarca and Ladner, The influence of caches on the performance of heaps | https://doi.org/10.1145/235141.235145 | todo | aligned d-ary heaps; ALGO-21 binary vs 4-ary conflict (found by Z809) |

| Z834 | Mo Chen, honors thesis CS-HR-07-36 | https://www.cs.utexas.edu/ftp/techreports/honor_theses/cs-07-36-chen.pdf | todo | more decrease-key vs duplicate-insert data; not read (found by Z809) |

| Z835 | Molecular Matters, Adventures in data-oriented design part 3b: internal references | https://blog.molecular-matters.com/2013/05/17/adventures-in-data-oriented-design-part-3b-internal-references/ | done | read with Z811 in Z809-F07 |

| Z836 | Roslyn interceptors | https://github.com/dotnet/roslyn/blob/main/docs/features/interceptors.md | todo | LinqGen-style call replacement; unknown whether Unity 6.6 Roslyn 4.10 accepts it at C# 9 (found by Z804) |

| Z837 | Stack Overflow answer 67065104 (nested-class generic static lookup) | https://stackoverflow.com/a/67065104/3133823 | todo | CoreCLR background; Unity behaviour in Z804-F01 (found by Z804) |

| Z838 | svermeulen/IocPerformance | https://github.com/svermeulen/IocPerformance | todo | Zenject author's container benchmark fork; what it measures, which runtime (found by Z802) |

| Z839 | Reflex benchmark scene and harness | https://github.com/gustavopsantos/Reflex/tree/main/Assets/Reflex.Benchmark | todo | source of README tables; re-run on 6.6 players with a sub-ms timer (found by Z802) |

| Z840 | Preshing, LockCompetition.zip | http://preshing.com/files/LockCompetition.zip | todo | source of the 2011 benchmark behind Z798-F01; license not stated, not downloaded (found by Z798) |

| Z841 | annulusgames/uPools | https://github.com/annulusgames/uPools | done | Z841-F01, Z841-F02 (source read e11ce9c1: unbounded Stack, hierarchy walk per Rent/Return, child OnReturn question, AssetReference ctors throw, real minimum 2021.2); probe additions in V46 P1; CT1 (a) perf: GameObject, generic, UniTask-async and Addressables pools; probe: add to V46 P1 (rent/return ns and B); Unity 2019.4+, MIT, pushed 2024-07-06 |

| Z842 | annulusgames/BurstLinq | https://github.com/annulusgames/BurstLinq | done | Z841-F03 (source read fc354905: Burst direct call per call, empty Sum throws, unchecked, FloatMode.Fast); probe additions in V50 L1b; CT1 (a) perf: Burst LINQ aggregates over arrays, List, NativeArray, Span (Unity analogue of SimdLinq, J02); probe: add to L1 against ZLinq, System.Linq, hand loop, Burst job, incl. first-call cost; Unity 2020.1+, MIT, pushed 2024-03-21 |

| Z843 | annulusgames/ZeroMessenger | https://github.com/annulusgames/ZeroMessenger | done | Z841-F04 (source read 59baa7c7: two locks per Publish, linked-list handlers, one object per subscribe); V46 E2 additions; CT1 covered: queued in probe V46 E2 (events, against V43 E1); README/source read with the probe; MIT, pushed 2025-02-17 |

| Z844 | annulusgames/Alchemy | https://github.com/annulusgames/Alchemy | done | Z841-F05 (source read 0643efa7, serialization part: JSON per field via Unity.Serialization; 6.6 native Dictionary as third S2 candidate); CT1 covered: queued in probe V49 S2 (serialization part only); MIT, pushed 2026-11-20 |

| Z845 | annulusgames/EntitiesEvents | https://github.com/annulusgames/EntitiesEvents | done | Z841-F06, Z841-F07 (source read 646b25b9: managed SystemBase per type, parallel write races, EnsureCapacity infinite loop, recursive iterator, uint wrap); V51 EE correctness checks; CT1 (a) perf: inter-system events for Unity ECS (Burst); probe approved (Mark 2026-12-22, batch V51): against singleton DynamicBuffer queue and ECB event entities, 1k/100k events per frame, Entities 6.7 compile check; Unity 2022.3+, MIT, pushed 2023-11-27 |

| Z846 | annulusgames/ComponentCacheGenerator | https://github.com/annulusgames/ComponentCacheGenerator | done | Z841-F08 (source read f25fb268: same cache as hand Awake; generated Awake hides base Awake; no probe); CT1 (a) perf: source generator for GetComponent caches of [RequireComponent] types; no probe, read generated code; Unity 2022.2+, MIT, pushed 2024-02-23 |

| Z847 | annulusgames/Arch.Unity | https://github.com/annulusgames/Arch.Unity | done | Z841-F09 (source read e32b48d9: per-chunk per-component scheduling work, safety handle per GetNativeArray never released); V47 A2 addition; CT1 (a) perf: Arch ECS integration incl. Arch queries in C# jobs; probe: add to V47 A2 as the Unity route; Unity 2022.2+, Burst 1.6+, MIT, pushed 2025-09-10 |

| Z848 | annulusgames/LucidAudio | https://github.com/annulusgames/LucidAudio | done | Z841-F10 (source read 97baab11: AudioPlayer per play, per-frame AudioSource writes per sound); V50 AU1 addition; CT1 (a) perf: simple audio player; probe (small): against PlayOneShot and a hand AudioSource pool, ns and B per play; Unity 2019.4+, MIT, pushed 2024-02-08 |

| Z849 | annulusgames/UnityPhysics2DPlugin | https://github.com/annulusgames/UnityPhysics2DPlugin | done | Z841-F11 (source read c41f0c3e: 3D physics world 10 with flatten jobs, two sync points per step; circle/box/capsule only); V50 Ph3; CT1 (a) perf: pseudo-2D constraints for Unity Physics (DOTS), 0.1.0; Ph1/Ph2 candidate is a question for Mark; Unity 2022.3+, MIT, pushed 2023-10-22 |

| Z850 | annulusgames/TweenPlayables | https://github.com/annulusgames/TweenPlayables | done | Z841-F13 (source read c7e219e8: mixer evaluates every clip per frame); CT1 (a) use: tween tracks and clips for Timeline; no probe; Unity 2020.1+, MIT, pushed 2024-03-28 |

| Z851 | annulusgames/DebugUI | https://github.com/annulusgames/DebugUI | done | Z841-F12 (source read eadce6b0: pollers keep running after window detach, ships in release); CT1 (a) use: framework for debugging tools on UI Toolkit; no probe; Unity 2022.1+, MIT, pushed 2024-08-17 |

| Z852 | annulusgames/EnhancedOnScreenStick | https://github.com/annulusgames/EnhancedOnScreenStick | done | Z841-F14 (source read 46bf30ea: event-driven, no Update); CT1 (a) use: virtual joystick for Input System and uGUI; no probe; Unity 2020.1+, MIT, pushed 2024-03-31 |

| Z853 | annulusgames/UnityProgressBar | https://github.com/annulusgames/UnityProgressBar | done | Z841-F14 (source read 3c194003: setter without change check); CT1 (a) use: uGUI progress bars; no probe; Unity 2019.1+, MIT, pushed 2024-04-06 |

| Z854 | annulusgames/UnityEditorIcons | https://github.com/annulusgames/UnityEditorIcons | done | Z841-F14 (source read 214bbe66: Editor only, no performance behaviour); CT1 (a) use: Editor, built-in icons as properties; no probe; Unity 2019.4+, MIT, pushed 2023-01-08 |

| Z855 | annulusgames/CsprojLangVersionProcessor | https://github.com/annulusgames/CsprojLangVersionProcessor | done | Z841-F14 (source read 587d33cb: IDE-only LangVersion rewrite); CT1 (a) use: Editor, sets LangVersion in generated .csproj (same job as Z496 CsprojModifier; J06-F28); no probe; Unity 2022.2+, MIT, pushed 2024-03-26 |

| Z856 | annulusgames/ChainingAssertion-Unity | https://github.com/annulusgames/ChainingAssertion-Unity | done | Z841-F14 (source read 233a62d4: AsDynamic not on IL2CPP); CT1 (a) use: assertions for the Unity Test Framework (README: AsDynamic fails on IL2CPP); no probe; Unity 2019.2+, MIT, pushed 2024-01-08 |

| Z857 | annulusgames/TypeScriptImporter | https://github.com/annulusgames/TypeScriptImporter | done | Z841-F13 (source read 615db493: GetAllAssetPaths per import, whole-project npx tsc per .ts, blocking); CT1 (a) use: Editor importer, .ts to JavaScript or Lua (needs TypeScript, TypeScriptToLua); near V47 L2; no probe; Unity 2021.3+, MIT, pushed 2025-01-11 |

| Z858 | annulusgames/unity-script-templates | https://github.com/annulusgames/unity-script-templates | done | Z841-F14 (source read a7c14ff7: empty Update in template, [BurstCompile] on SystemBase has no effect); CT1 (a) use: script templates; no probe; MIT, pushed 2023-11-17 |

| Z859 | annulusgames, other repositories | https://github.com/orgs/annulusgames/repositories | skipped | CT1: TweenPerformance (covered: S01-F01 README read, V43 T1 measured). ECS-Breakout-Sample and UGUIAnimationSamples re-triaged 2026-12-22 (Z923, Z924). Archived, excluded: LucidInput, LucidRandom, LucidEditor, UnityCodeGen, SceneSystem, MagicTween, NavStack |

| Z860 | bartofzo/NativeTrees | https://github.com/bartofzo/NativeTrees | done | Z841-F17 (source read c5a6a15f: two hash maps, no remove/update, single-threaded insert, AABB per overlapped leaf); V46 N2 additions; CT1 covered: queued in probe V46 N2; Unity 2021.3+, MIT, pushed 2024-04-02 |

| Z861 | bartofzo/BlobHashMaps | https://github.com/bartofzo/BlobHashMaps | done | Z841-F18 (source read 2f25967b: old NativeHashMap layout in BlobArrays, load factor <= 1/2, Entities 0.51); V51 BH additions; CT1 (a) perf: read-only (multi)hash maps in BlobAssets, README claims 20-30% faster than NativeHashMap; probe approved (Mark 2026-12-22, batch V51): lookups in a Burst job against NativeHashMap and NativeParallelMultiHashMap, build cost, Entities 6.7 compile check; MIT, pushed 2023-01-09 |

| Z862 | Dreaming381/Latios-Framework | https://github.com/Dreaming381/Latios-Framework | done | Z862-F01 to F18, F21 to F37 (source read CTR-D); CT1 covered in part: Psyshock and Kinemation queued in probe V49 L3; Mark 2026-12-22: QVVS Transforms, Myri, Calligraphics join V49 L3, Core RNG joins the RNG item, Calci, LifeFX, Unika source reads only; same row: Latios-Framework-Source-Generators, HarfbuzzUnity; 0.16.8, Unity 6000.3+, Entities 1.4.8, Unity Companion License, pushed 2026-12-13 |

| Z863 | Dreaming381/Latios-Framework-Documentation | https://github.com/Dreaming381/Latios-Framework-Documentation | done | Z862-F02 to F16, F19 to F27, F32 (source read CTR-D); CT1 (a) perf: Optimization Adventures parts 1-19, Tech Adventures 1-12, Performance Tips: Vectorization (Burst, DOD, spatial algorithms case studies); reading, no probe; no licence file, pushed 2026-12-21 |

| Z864 | Dreaming381/LatiosFrameworkMiniDemos | https://github.com/Dreaming381/LatiosFrameworkMiniDemos | done | Z862-F38 (source read CTR-D); CT1 (a) perf: demos incl. a vanilla Unity against Latios comparison pair (transforms, rendering); reuse as V49 L3 harness; MIT, pushed 2026-01-12 |

| Z865 | Dreaming381/AclUnity | https://github.com/Dreaming381/AclUnity | done | Z862-F30, F31 (source read CTR-D); CT1 (a) perf: Animation Compression Library native plugin callable from Burst, written for Latios; joins V49 L3 (Mark 2026-12-22; clip memory, sampling cost); MIT, pushed 2026-11-11 |

| Z866 | Dreaming381/Latios-Framework-Add-Ons | https://github.com/Dreaming381/Latios-Framework-Add-Ons | done | Z862-F42 (source read CTR-D); CT1 (a) use: extra Latios modules (FlowFieldNavigation, MecanimV1/V2, Shuriken, Terrainy, Waitress and others); no probe; NOASSERTION, pushed 2026-11-22 |

| Z867 | Dreaming381, other repositories | https://github.com/Dreaming381 | skipped | CT1: .github, Dreaming381.github.io; Hack-Labs and Construction-Site (contributor and in-progress development copies of Latios-Framework, Z862). Demos re-triaged 2026-12-22 (Z925-Z931). Forks and archived excluded (see CT1.md) |

| Z868 | mackysoft/Moira | https://github.com/mackysoft/Moira | done | Z862-F43, F44 (Choice) (source read CTR-D); CT1 covered: queued in probe V46 W1; MIT, pushed 2026-09-08 |

| Z869 | mackysoft/XPool | https://github.com/mackysoft/XPool | done | Z862-F45 (source read CTR-D); CT1 covered: queued in probe V46 P1; MIT, pushed 2023-08-20 |

| Z870 | mackysoft/Vision | https://github.com/mackysoft/Vision | done | Z862-F46 (source read CTR-D); CT1 (a) perf: CullingGroup API wrapper; probe (new): against raw CullingGroup, Renderer.isVisible polling, OnBecameVisible, 1k/10k targets, ns per frame and B (knowledge unity-api/update-architecture.md); Unity 2019.4+, MIT, pushed 2022-05-04 |

| Z871 | mackysoft/Yggdrasil | https://github.com/mackysoft/Yggdrasil | done | Z862-F47 (source read CTR-D); CT1 (a) perf: behavior trees (netstandard2.1), shared definitions and per-agent runners; no knowledge topic; probe approved (Mark 2026-12-22, batch V51); MIT, created 2026-09-25, pushed 2026-12-22 |

| Z872 | mackysoft/Modiferty | https://github.com/mackysoft/Modiferty | done | Z862-F48 (source read CTR-D); CT1 (a) use: property modification; no probe; Unity 2019.4+, MIT, pushed 2024-09-03 |

| Z873 | mackysoft/Navigathena | https://github.com/mackysoft/Navigathena | done | Z862-F49 (source read CTR-D); CT1 (a) use: screen navigation (uGUI, UI Toolkit, Addressables, VContainer adapters); no probe; Unity 2021.3+, MIT, pushed 2026-10-23 |

| Z874 | mackysoft/MasterTools | https://github.com/mackysoft/MasterTools | done | Z862-F49 (source read CTR-D); CT1 (a) use: import tool, spreadsheet tables into a MasterMemory database; no probe; Unity 2021.3+, MIT, pushed 2024-08-16 |

| Z875 | mackysoft/MessagePack-AsyncReactivePropertyExtensions | https://github.com/mackysoft/MessagePack-AsyncReactivePropertyExtensions | done | Z862-F49 (source read CTR-D); CT1 (a) use: MessagePack formatters for UniTask AsyncReactiveProperty; no probe; Apache-2.0, pushed 2023-09-16 |

| Z876 | mackysoft/ucli | https://github.com/mackysoft/ucli | done | Z862-F49 (source read CTR-D); CT1 (a) use: CLI for Unity automation (checks, tests, builds in CI; preview); no probe; MIT, pushed 2026-08-14 |

| Z877 | mackysoft/Unity-SerializeReferenceExtensions | https://github.com/mackysoft/Unity-SerializeReferenceExtensions | done | Z862-F49 (source read CTR-D); CT1 (a) use: Editor type popup for [SerializeReference]; no probe; Unity 2021.3+, MIT, pushed 2026-10-21 |

| Z878 | mackysoft, other repositories | https://github.com/mackysoft | skipped | CT1: profile, articles, GitHub Actions (shell), AI-agent tooling (net8.0), dotnet-foundations (no Unity use stated), GUID-Generator (WPF). Examples, tutorials and UniVRM-UTS2Extensions re-triaged 2026-12-22 (Z932-Z936). Choice archived (still in V46 W1) |

| Z879 | hadashiA/VitalRouter | https://github.com/hadashiA/VitalRouter | done | Z879-F01 (publish walks all subscribers; one box per filtered publish), Z879-F02 (ordering filters); CT1 covered: queued in probe V46 E2; MIT, pushed 2026-12-15 |

| Z880 | hadashiA/VYaml | https://github.com/hadashiA/VYaml | done | Z879-F03 (pooled parser; Serialize(T) allocates a 64 KB buffer per call; module-initializer registration); CT1 covered: queued in probe V47 Y1; MIT, pushed 2026-12-16 |

| Z881 | hadashiA/ChibiRuby | https://github.com/hadashiA/ChibiRuby | done | Z879-F04 (VM design, native compiler only for source), Z879-F05 (Unity 6000.5 linker removes PreserveAttribute-derived attribute instances, issue #199); CT1 (a) perf: mruby VM in pure C#, Unity package 1.7.0; joins V47 L2 (Mark 2026-12-22: embedded scripting is one job); Unity 2021.3+, MIT, pushed 2026-12-14 |

| Z882 | hadashiA/DryDB | https://github.com/hadashiA/DryDB | done | Z879-F06 (S3-FIFO zero-copy reads; netstandard file path throws, Unity loader leaks a ReadCommand array per async page miss); CT1 (a) perf: read-only embedded B+Tree key/value DB, pure C#, IL2CPP stated; README 17 ns lookup vs SQLite 552 ns (.NET 10); probe (master data, group 12): against MasterMemory 4.0.0, Dictionary, CsSqlite; Unity 2022.2+, MIT, pushed 2026-12-10 |

| Z883 | hadashiA/NoJsonSchema | https://github.com/hadashiA/NoJsonSchema | done | Z879-F07 (generated code needs C# 10; Mono/IL2CPP take the span path); CT1 (a) perf: JSON Schema to C# types plus zero-dependency UTF-8 parser/emitter (Unity and IL2CPP named); probe: add to J1 (JsonUtility, STJ generated); netstandard2.0/2.1, MIT, pushed 2026-06-09 |

| Z884 | hadashiA/Unio | https://github.com/hadashiA/Unio | done | Z879-F08 (one Malloc block and one ReadCommand per file; sync GetFileInfo; default async parks a pool thread); CT1 (a) perf: I/O utilities on native memory (0.0.1); probe (new): against File.ReadAllBytes and AsyncReadManager, 1 MB/64 MB, ms and managed B; Unity 2021.3+, MIT, pushed 2026-12-05 |

| Z885 | hadashiA, other repositories | https://github.com/hadashiA | skipped | CT1: Mrs.Driller and Triller (2016-2017 game projects, no technique, library or framework named); 36 non-Unity repos (Ruby, JavaScript, Swift, Emacs Lisp, others; list in CT1.md). Samples and no-licence repos re-triaged 2026-12-22 (Z937-Z941). 85 forks and UniTaskPubSub (archived) excluded |

| Z886 | mob-sakai/ParticleEffectForUGUI | https://github.com/mob-sakai/ParticleEffectForUGUI | done | Z879-F12 (main-thread Simulate, BakeMesh, CombineMeshes, SetMesh per system per frame; Mesh Sharing); CT1 covered: queued in probe V48 U2; MIT, pushed 2026-12-02 |

| Z887 | mob-sakai/UIEffect | https://github.com/mob-sakai/UIEffect | done | Z879-F13 (material per component unless UIEffectReplica/preset; shadow modes copy vertices); CT1 covered: queued in probe V49 U3; MIT, pushed 2026-12-11 |

| Z888 | mob-sakai/CompositeCanvasRenderer | https://github.com/mob-sakai/CompositeCanvasRenderer | done | Z879-F14 (CommandBuffer bake into RT when dirty, one quad between bakes); CT1 (a) perf: bakes uGUI graphics into one RenderTexture (README: fewer draw calls); probe (new, uGUI only): batches, rebuild ms, GPU ms, RT memory against normal drawing; Unity 2022.3+, MIT, pushed 2026-07-04 |

| Z889 | mob-sakai/SoftMaskForUGUI | https://github.com/mob-sakai/SoftMaskForUGUI | done | Z879-F15 (screen-sized ARGB32 buffer per SoftMask, redrawn when dirty; AntiAliasing mode without RT); CT1 (a) perf: soft masking for uGUI; probe (new, uGUI only): against Mask and RectMask2D softness, batches, rebuild, GPU ms, buffer memory (knowledge ui/ui-gpu-cost.md); Unity 2019.4+, MIT, pushed 2026-12-02 |

| Z890 | mob-sakai/UnmaskForUGUI | https://github.com/mob-sakai/UnmaskForUGUI | done | Z879-F16 (inverted stencil material; LateUpdate per component); CT1 (a) perf: reverse masking for uGUI; probe: add to the masking probe (Z889); Unity 2017.1+, MIT, pushed 2025-01-31 |

| Z891 | mob-sakai/UIMaterialPropertyInjector | https://github.com/mob-sakai/UIMaterialPropertyInjector | done | Z879-F17 (no rebuild, no allocation per change by reading; material per injector unless sharingGroupId); CT1 (a) perf: material property changes and animation on uGUI graphics; probe (new): against per-element material instances, B per change, batches; Unity 2019.4+, MIT, pushed 2026-07-02 |

| Z892 | mob-sakai/UIDynamicSampler | https://github.com/mob-sakai/UIDynamicSampler | done | Z879-F18 (cached display-size RT per texture and size; breaks atlas batching); CT1 (a) perf: anti-jaggies for scaled uGUI through a cached dynamic texture; optional probe: GPU ms and texture memory against none; Unity 2020.3+, MIT, pushed 2026-06-12 |

| Z893 | mob-sakai/Coffee.Internal | https://github.com/mob-sakai/Coffee.Internal | done | Z879-F19 (preWillRenderCanvases/willRenderCanvases hook order), Z879-F20 (NanoMonitor no-alloc formatting); CT1 (a) use: package-development tools incl. NanoMonitor (README: zero-allocation stats monitor); no probe; MIT, pushed 2026-12-02 |

| Z894 | mob-sakai/OpenSesame | https://github.com/mob-sakai/OpenSesame | done | Z879-F21; CT1 (a) use: custom Roslyn compiler with access to internals of other assemblies; no probe; Unity 2018.3+, NOASSERTION, pushed 2021-11-19 |

| Z895 | mob-sakai/SimpleBuildInterface | https://github.com/mob-sakai/SimpleBuildInterface | done | Z879-F22; CT1 (a) use: build CLI without -executeMethod; no probe; Unity 2018.1+, MIT, pushed 2024-01-06 |

| Z896 | mob-sakai/SubAssetEditor | https://github.com/mob-sakai/SubAssetEditor | done | Z879-F22; CT1 (a) use: Editor for sub-assets; no probe; MIT, pushed 2025-10-24 |

| Z897 | mob-sakai/UpmGitExtension | https://github.com/mob-sakai/UpmGitExtension | done | Z879-F22; CT1 (a) use: Package Manager UI for git packages; no probe; Unity 2020.1+, MIT, pushed 2025-10-15 |

| Z898 | mob-sakai/UnityBuiltinShaders | https://github.com/mob-sakai/UnityBuiltinShaders | done | Z879-F23 (newest tag 6000.3.0b4); CT1 (a) use: Unity built-in shader source per Editor version (README lists 6000.1.6f1); reference, no probe; no licence file, pushed 2026-06-17 |

| Z899 | mob-sakai/unity-changeset | https://github.com/mob-sakai/unity-changeset | done | Z879-F23; CT1 (a) use: TypeScript tool for Unity Editor changesets; same row: unity-changeset-action, unity-list-action (GitHub Actions for Unity CI); no probe; MIT, pushed 2026-12-17 |

| Z900 | mob-sakai, other repositories | https://github.com/mob-sakai | skipped | CT1: playground (scratch repo with one RotateMe script), github-unicoder and google-spreadsheet-favorite-bar (browser extensions), profile, site. 8 forks and 38 archived excluded (list in CT1.md) |

| Z901 | nuskey8/Lua-CSharp | https://github.com/nuskey8/Lua-CSharp | done | Z901-F01 (source read CTR-C); CT1 covered: queued in probe V47 L2; MIT, pushed 2026-11-12 |

| Z902 | nuskey8/NuLua | https://github.com/nuskey8/NuLua | done | Z901-F02 (source read CTR-C); CT1 (a) perf: native Lua 5.1-5.5, LuaJIT, Luau bindings, minimal C# heap allocations (README); probe: add to V47 L2 beside xLua; netstandard2.1, MIT, pushed 2026-10-30 |

| Z903 | nuskey8/Barrage | https://github.com/nuskey8/Barrage | done | Z901-F03 (source read CTR-C); CT1 (a) perf: ECS for .NET and Unity with a source generator; probe: add to V47 A2 beside Arch; netstandard2.1, MIT, pushed 2025-09-10 |

| Z904 | nuskey8/CsSqlite | https://github.com/nuskey8/CsSqlite | done | Z901-F04 (source read CTR-C); CT1 (a) perf: SQLite bindings (README: Span/Unsafe, zero allocation), Unity package 1.2.0; probe: master-data probe with Z882; netstandard2.1, MIT, pushed 2026-10-01 |

| Z905 | nuskey8/Redb.NET | https://github.com/nuskey8/Redb.NET | done | Z901-F05 (source read CTR-C); CT1 (a) perf: bindings for redb (embedded key/value DB in Rust), Unity packages 0.0.3; optional in the master-data probe; netstandard2.1, MIT, pushed 2026-07-24 |

| Z906 | nuskey8/Csv-CSharp | https://github.com/nuskey8/Csv-CSharp | done | Z901-F06 (source read CTR-C); CT1 (a) perf: CSV/TSV serializer over UTF-8 with a source generator; no knowledge topic; probe approved (Mark 2026-12-22, batch V51); netstandard2.1, MIT, pushed 2026-05-09 |

| Z907 | nuskey8/NRandom | https://github.com/nuskey8/NRandom | done | Z901-F07 (source read CTR-C); CT1 (a) perf: struct RNGs (xoshiro, splitmix, PCG) and weighted collections, Unity package 2.0.2; probe: weighted collections into V46 W1; RNG against Unity.Mathematics.Random, System.Random, UnityEngine.Random; netstandard2.1, MIT, pushed 2026-03-19 |

| Z908 | nuskey8/QuicHttpHandler | https://github.com/nuskey8/QuicHttpHandler | done | Z901-F08 (source read CTR-C); CT1 (a) perf: HTTP/3 for .NET Standard and Unity (0.1.0); probe: HTTP/3 option in the optional HTTP item (group 12); Unity 2021.3+, MIT, pushed 2026-09-18 |

| Z909 | nuskey8/SpriteAfterimage | https://github.com/nuskey8/SpriteAfterimage | done | Z901-F09 (source read CTR-C); CT1 (a) perf: 2D afterimages via Graphics.RenderSpriteInstanced (Unity 6.5+), no GameObject per afterimage; probe (new): against pooled SpriteRenderers, 100-10k, CPU ms and batches; Unity 6000.5+, MIT, pushed 2026-08-26 |

| Z910 | nuskey8/Zmij.NET | https://github.com/nuskey8/Zmij.NET | done | Z901-F10 (source read CTR-C); CT1 (a) perf: Zmij double-to-string port (string or Span<byte>); probe: add to S1 or a float-format item against double.TryFormat, Utf8Formatter (J06-F35), ZString, ns and B; netstandard2.1, MIT, pushed 2026-05-24 |

| Z911 | nuskey8/ValueResult | https://github.com/nuskey8/ValueResult | done | Z901-F11 (source read CTR-C); CT1 (a) perf: zero-allocation readonly struct result type; no probe, source read; netstandard2.1, MIT, pushed 2026-05-13 |

| Z912 | nuskey8/ReactiveInputSystem | https://github.com/nuskey8/ReactiveInputSystem | done | Z901-F12 (source read CTR-C); CT1 (a) use: R3 extensions for the Input System; no probe; Unity 2021.3+, MIT, pushed 2026-05-10 |

| Z913 | nuskey8/SemVer2 | https://github.com/nuskey8/SemVer2 | done | Z901-F13 (source read CTR-C); CT1 (a) use: span-based Semantic Versioning 2.0; no probe; netstandard2.1, MIT, pushed 2025-03-30 |

| Z914 | nuskey8/Expect | https://github.com/nuskey8/Expect | done | Z901-F14 (source read CTR-C); CT1 (a) use: expression-based assertions (Unity use not stated); no probe; netstandard2.0, MIT, pushed 2025-01-24 |

| Z915 | nuskey8/Gyazo.NET | https://github.com/nuskey8/Gyazo.NET | done | Z901-F15 (source read CTR-C); CT1 (a) use: Gyazo API client for .NET and Unity; same row: Imgur.NET; no probe; netstandard2.1, MIT, pushed 2024-06-24 |

| Z916 | nuskey8/RomajiHelper | https://github.com/nuskey8/RomajiHelper | done | Z901-F16 (source read CTR-C); CT1 (a) use: romaji parser for typing games; no probe; netstandard2.1, MIT, pushed 2026-05-09 |

| Z917 | nuskey8/FluentVisualElement | https://github.com/nuskey8/FluentVisualElement | done | Z901-F17 (source read CTR-C); CT1 (a) use: fluent extension methods for UI Toolkit; no probe; Unity 6000.0+, MIT, pushed 2026-02-13 |

| Z918 | nuskey8/UnityAgentClient | https://github.com/nuskey8/UnityAgentClient | done | Z901-F18 (source read CTR-C); CT1 (a) use: Editor integration of AI agents; same row: acp-csharp (its ACP SDK); no probe; Unity 2021.3+, MIT, pushed 2025-11-05 |

| Z919 | nuskey8/UnityZedEditor | https://github.com/nuskey8/UnityZedEditor | done | Z901-F19 (source read CTR-C); CT1 (a) use: Zed code-editor integration; no probe; Unity 2021.3+, MIT, pushed 2026-08-15 |

| Z920 | nuskey8/URPInvert | https://github.com/nuskey8/URPInvert | done | Z901-F20 (source read CTR-C); CT1 (a) use: URP invert-colour post effect; no probe; Unity 6000.0+, MIT, pushed 2026-02-08 |

| Z921 | nuskey8/DotnetAgentIde | https://github.com/nuskey8/DotnetAgentIde | done | Z901-F21 (source read CTR-C); CT1 (a) use: CLI for AI agents to navigate C# code (net10.0); Unity .csproj support not stated; no probe; MIT, pushed 2026-12-22 |

| Z922 | nuskey8, other repositories | https://github.com/nuskey8 | skipped | CT1: Tacos (salsa-style incremental computation, net10.0+, no game, Editor or Unity use stated), McpToolkit (MCP framework, net8.0+, would run as an external process, Unity use not stated), gitignore-cli (generic CLI); 42 repos in other languages or plumbing (list in CT1.md). Re-triaged 2026-12-22: UnityPhysicsCollisionEventsExample (Z942), CoreCLR-player-only libraries (Z943-Z946). 28 forks, 2 archived excluded |

| Z923 | annulusgames/ECS-Breakout-Sample | https://github.com/annulusgames/ECS-Breakout-Sample | done | Z841-F15 (source read 32333d6c: immediate Complete plus Playback per events system); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): breakout sample game in Unity ECS; reading only; MIT, pushed 2023-10-14 |

| Z924 | annulusgames/UGUIAnimationSamples | https://github.com/annulusgames/UGUIAnimationSamples | done | Z841-F15 (source read 343c8110: LitMotion usage; BindToText rents ArrayPool per frame); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): uGUI animation examples with LitMotion and UniTask; reading only; Unlicense, pushed 2024-02-09 |

| Z925 | Dreaming381/ATAR | https://github.com/Dreaming381/ATAR | done | Z862-F39 (source read CTR-D); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): Latios open project #2 (game); Latios 0.6, Unity 2020.3.30f1, outdated APIs; reading only; MIT, pushed 2022-09-27 |

| Z926 | Dreaming381/Free-Parking | https://github.com/Dreaming381/Free-Parking | done | Z862-F39 (source read CTR-D); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): Latios open project #3 (explore the framework); Latios 0.12 preview, Unity 6000.0.23f1; reading only; no licence file, pushed 2025-02-26 |

| Z927 | Dreaming381/LFC | https://github.com/Dreaming381/LFC | done | Z862-F39 (source read CTR-D); CT1 (a) perf, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): Latios community project with Psyshock CollisionWorld and unique-mesh test scenes; scenes reusable for V49 L3; NOASSERTION, pushed 2025-09-28 |

| Z928 | Dreaming381/lsss-wip | https://github.com/Dreaming381/lsss-wip | done | Z862-F39 (source read CTR-D); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): Latios Space Shooter Sample, open DOTS game; Latios 0.16 preview, Unity 6000.3.18f1; candidate scene for V49 L3; MIT, pushed 2026-12-07 |

| Z929 | Dreaming381/HeartPromoDOTS | https://github.com/Dreaming381/HeartPromoDOTS | done | Z862-F41 (source read CTR-D); CT1 (a) perf, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): teaching repo, jobs and Burst in GameObject projects; reading only (knowledge jobs-burst-dots); MIT, pushed 2021-05-07 |

| Z930 | Dreaming381/BurstGenericsTest | https://github.com/Dreaming381/BurstGenericsTest | done | Z862-F40 (source read CTR-D); CT1 (a) perf, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): experiments on generic jobs with Burst behind a fluent API (2020, Burst 1.x era); reading only; MIT, pushed 2020-10-08 |

| Z931 | Dreaming381/Kinemation-Skinning-Prototype | https://github.com/Dreaming381/Kinemation-Skinning-Prototype | done | Z862-F28 (source read CTR-D); CT1 (a) perf, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): custom skinned-mesh rendering prototype, README lists CPU/GPU trade-offs; DOTS 0.50, Unity 2020.3.30f1; context for V49 L3 Kinemation; no licence file, pushed 2022-07-03 |

| Z932 | mackysoft/Unity-DOTS-Examples | https://github.com/mackysoft/Unity-DOTS-Examples | done | Z862-F50 (source read CTR-D); CT1 (a) perf, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): ECS, Job and Burst example project (2021, pre-1.0 Entities era); reading only; no licence file, pushed 2021-08-04 |

| Z933 | mackysoft/Unity-GitHubActions-Tutorials | https://github.com/mackysoft/Unity-GitHubActions-Tutorials | done | Z862-F50 (source read CTR-D); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): CI tutorials for Unity with GitHub Actions; same row: Unity-GitHubActions-AutomaticTest-Example, -Build-Example, -ExportPackage-Example; reading only; MIT, pushed 2021-04-19 |

| Z934 | mackysoft/Unity-InputSystem-Examples | https://github.com/mackysoft/Unity-InputSystem-Examples | done | Z862-F50 (source read CTR-D); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): Input System usage examples; reading only; MIT, pushed 2021-11-07 |

| Z935 | mackysoft/VContainer-Examples | https://github.com/mackysoft/VContainer-Examples | done | Z862-F50 (source read CTR-D); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): VContainer integration examples (UniRx, MessagePipe); reading only; MIT, pushed 2021-11-05 |

| Z936 | mackysoft/UniVRM-UTS2Extensions | https://github.com/mackysoft/UniVRM-UTS2Extensions | done | Z862-F50 (source read CTR-D); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): UniVRM export/import of UTS2 shader (UniVRM 0.95.1, Unity 2019.4); no probe; no licence file (note only), pushed 2022-02-21 |

| Z937 | hadashiA/LiquidUI | https://github.com/hadashiA/LiquidUI | done | Z879-F09; CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): soft shapes on Unity UI with Catmull-Rom splines; reading only; no licence file, pushed 2019-02-14 |

| Z938 | hadashiA/SampleDelaunayTriangulation | https://github.com/hadashiA/SampleDelaunayTriangulation | done | Z879-F09 (not a V49 G2 candidate); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): Delaunay triangulation demo in Unity; reference for V49 G2; no licence file, pushed 2018-10-11 |

| Z939 | hadashiA/SampleIL2CPP | https://github.com/hadashiA/SampleIL2CPP | done | no finding: Unity 5.5 talk samples, all points already in the knowledge or A08 (Z879.md Triage); CT1 (a) perf, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): 2017 IL2CPP samples (TooMuchAllocating, SampleGCHandle, TooMuchReferences, build command); reading only, likely outdated; no README, no licence file, pushed 2017-04-12 |

| Z940 | hadashiA/UnityURP-ScreenSpaceFluid | https://github.com/hadashiA/UnityURP-ScreenSpaceFluid | done | Z879-F11 (URP 10 pre-Render-Graph pass); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): custom URP pass drawing pseudo-fluid (book sample); reading only; MIT, pushed 2021-12-02 |

| Z941 | hadashiA/unigeo | https://github.com/hadashiA/unigeo | done | Z879-F10 (interop anti-patterns example); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): Rust geometry (splines) called from Unity through native bindings (work in progress); reading only (near Z567 csbindgen); no licence file, pushed 2019-09-10 |

| Z942 | nuskey8/UnityPhysicsCollisionEventsExample | https://github.com/nuskey8/UnityPhysicsCollisionEventsExample | done | Z901-F22 (source read CTR-C); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): Unity Physics (DOTS) collision-event sample; reading only; Unlicense, pushed 2026-06-18 |

| Z943 | nuskey8/SmolStr | https://github.com/nuskey8/SmolStr | done | Z901-F23 (source read CTR-C); CT1 (a) perf, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule), CoreCLR player only (no netstandard target; not loadable on Mono or IL2CPP): small-string optimized string type (net8.0/net10.0); probe (CoreCLR player only): SmolStr against string for short keys, create, compare, hash, Dictionary lookup, B; NOASSERTION, pushed 2026-03-13 |

| Z944 | nuskey8/DotWasm | https://github.com/nuskey8/DotWasm | done | Z901-F24 (source read CTR-C); CT1 (a) perf, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule), CoreCLR player only (no netstandard target; not loadable on Mono or IL2CPP): experimental pure C# WebAssembly runtime (net10.0+); optional V47 L2 candidate on the CoreCLR player; MIT, pushed 2026-05-27 |

| Z945 | nuskey8/AsyncConsoleReader | https://github.com/nuskey8/AsyncConsoleReader | done | Z901-F25 (source read CTR-C); CT1 (a) use, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule), CoreCLR player only (no netstandard target; not loadable on Mono or IL2CPP): cancelable non-blocking console reads (net8.0+), for console commands in headless server builds; no probe; MIT, pushed 2025-10-19 |

| Z946 | nuskey8/BlasSharp | https://github.com/nuskey8/BlasSharp | done | Z901-F26 (source read CTR-C); CT1 (a) perf, re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule), CoreCLR player only (no netstandard target; not loadable on Mono or IL2CPP): BLAS/LAPACK bindings (OpenBLAS, MKL, Apple Accelerate; net8.0/net9.0, native libraries per platform); Unity use not stated; no probe; MIT, pushed 2025-07-19 |

| Z947 | Cysharp/SlnMerge | https://github.com/Cysharp/SlnMerge | done | Z862-F54 (source read CTR-D); re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): Editor tool, merges solution files when Unity generates them; no probe; NOASSERTION, pushed 2026-10-06 |

| Z948 | Cysharp/DFrame | https://github.com/Cysharp/DFrame | done | Z862-F53 (source read CTR-D); re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): distributed load-testing framework for .NET and Unity; test tooling, no probe; MIT, pushed 2026-10-07 |

| Z949 | Cysharp/RandomFixtureKit | https://github.com/Cysharp/RandomFixtureKit | done | Z862-F54 (source read CTR-D); re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): random and edge-case values for unit tests, .NET Standard and Unity; test tooling, no probe; MIT, pushed 2026-10-06 |

| Z950 | Cysharp/GrpcWebSocketBridge | https://github.com/Cysharp/GrpcWebSocketBridge | done | Z862-F52 (source read CTR-D); re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): gRPC over WebSocket (HTTP/1); README: Unity 6.3+, Unity WebGL client sample; netcode transport for WebGL; MIT, pushed 2026-10-07 |

| Z951 | Cysharp/MagicOnion (server side) | https://github.com/Cysharp/MagicOnion | partial | Z862-F51 (target frameworks read; keep or skip waits for probe V51 HL1) (source read CTR-D); re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): keep if it loads in a Unity headless player (probe V51 HL1); client side done in Z563; MIT, pushed 2026-12-18 |

| Z952 | Cysharp/LogicLooper | https://github.com/Cysharp/LogicLooper | partial | Z862-F51 (target frameworks read; keep or skip waits for probe V51 HL1) (source read CTR-D); re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): server loop-action programming model on .NET; keep if it loads in a Unity headless player (probe V51 HL1); MIT, pushed 2026-10-09 |

| Z953 | Cysharp/Multicaster | https://github.com/Cysharp/Multicaster | partial | Z862-F51 (target frameworks read; keep or skip waits for probe V51 HL1) (source read CTR-D); re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): invokes multiple instances or clients transparently; keep if it loads in a Unity headless player (probe V51 HL1); MIT, pushed 2026-12-04 |

| Z954 | Cysharp/MagicOnion.Template.Unity | https://github.com/Cysharp/MagicOnion.Template.Unity | done | Z862-F54 (source read CTR-D); re-triaged 2026-12-22 (CT1 stage 2, Mark's skip rule): template of the MagicOnion Unity and .NET server quick start (Unity 6000.0.36f1, Universal 3D template); example of the client/server setup, reading only; no licence file, pushed 2025-02-13 |
| Z955 | ruccho/WaaS | https://github.com/ruccho/WaaS | todo | Added 2026-12-22 by Mark's decision (from Z901 CTR-C): WebAssembly scripting engine for Unity and .NET (MIT), Mono and IL2CPP; V47 L2 WebAssembly candidate (DotWasm stays CoreCLR only). |
| V01 | Verify probe batch V01: managed player (Mono and IL2CPP Windows x64), allocation-gc ALLOC-03 to ALLOC-44 | <session scratchpad>/v01 | done | V01.md (15 findings): 15 of 15 entries probed; ALLOC-28 IL2CPP allocates, ALLOC-09 IL2CPP declaration order, ALLOC-20 2019 numbers not reproduced, ALLOC-06 incremental contrast not visible, ALLOC-03 formula 77-85% |
| V02 | Verify probe batch V02: managed player (Mono and IL2CPP Windows x64), strings-serialization STR-06 to STR-36 plus ALLOC-06, ALLOC-28, ALLOC-42 extras | <session scratchpad>/v02 | done | V02.md (20 findings): STR-06 to STR-36 managed-player probes (16 entries plus the STR-28 decimal extension), fixes.md serialization gap and scriptableobjects-runtime L29, ALLOC-06/28/42 extras; not probed (downloads): STR-31, STR-08 Editor part, COMPAT-26 |
| V03 | Verify probe batch V03: managed player (Mono and IL2CPP Windows x64), algorithms-collections ALGO-04 to ALGO-40 plus ALGO-11 | <session scratchpad>/v03 | done | V03.md (17 findings): ALGO-04 to ALGO-33 probed on Mono and IL2CPP Master players (ALGO-13 also IL2CPP Release, Burst parts in player jobs), ALGO-11 class E run in four editors (hashes stable except HashCode/ValueTuple); errors: ALGO-09 Ordinal 1.85x, ALGO-13 1.5-3x, ALGO-28 prefilter thresholds, ALGO-29 Mono-only numbers, ALGO-33 player reads, ALGO-07 Mono at 1M; ALGO-40 not started (approved, no download yet); done: ALGO-40 ran in V04 (V04-F04) |
| V04 | Verify probe batch V04: approved downloads (STR-08 Editor part, STR-31, COMPAT-26 protobuf-net) and ALGO-40 from V03; Editor and Mono/IL2CPP Windows x64 players | <session scratchpad>/v04 | done | V04.md (4 findings): NetEscapades.EnumGenerators imports in a 6.6 Editor (F01); FlatSharp 7.9.0 shim works, Lazy fastest for one pass, Greedy leaks Persistent NativeArrays (F02); protobuf-net Immutable 10 binds to 8.0, IL2CPP fails on List<T> members and then drops them silently (F03); MasterMemory 4.0.0 runs on IL2CPP without resolver setup (F04); COMPAT-26 UniTask part not done (no approved download) |
| V05 | Verify probe batch V05: managed player (Mono and IL2CPP Windows x64), interop-unsafe UNSAFE-02 to UNSAFE-41 (14 entries) | <session scratchpad>/v05 | done | V05.md (14 findings): UNSAFE-12 denormalized bools (IL2CPP bool parameters used as integers, Burst reads NativeArray<bool> by its low bit) F01; UNSAFE-18 IL2CPP read forms 0.25-0.84 ns, BinaryPrimitives 1.2x Unsafe.As F02; UNSAFE-02 F03, 10 F04, 11 F05, 19 F06, 23 F07, 24 F08, 25 F09, 26 F10, 28 F11, 30 F12, 34 F13, 41 F14; errors: UNSAFE-12 b?1:0 conversion, UNSAFE-25 Mono NotSupportedException, UNSAFE-28 Mono reads one byte, UNSAFE-18 shift middle ground on IL2CPP |
| V06 | Verify probe batch V06: managed player (Mono and IL2CPP Windows x64), compiler COMP-02 to COMP-50 (12 entries) plus COMPAT-26 follow-ups (protobuf-net first Serialize, UniTask without its IL2CPP workaround) | <session scratchpad>/v06 | done | V06.md (14 findings): COMP-02 IntPtr.Size folds except IL2CPP Release F01; 17 /Qvec-report in Release Editor log F02; 20 System.Linq struct results 27.9 KB/site linear F03 (ZLinq not measured); 22 no LTCG devirtualization F04; 29 MSVC inline hint F05; 30 LTCG equalizes throw helpers F06; 32 statics not hoisted, Mono checks explicit cctors F07; 35 span table slower F08; 38 Mono struct params in memory, cross-assembly ctor needs LTCG F09; 39 by value = in on IL2CPP, 2.4-2.7x on Mono F10; 44 no and-fold, uint form slower on IL2CPP F11; 50 IL2CPP lambda 1.41 vs open static 2.25 ns F12; COMPAT-26 protobuf first Serialize throws F13; UniTask without workaround correct in 8 patterns F14 |
| V07 | Verify probe batch V07: managed player (Mono and IL2CPP Windows x64), loops LOOPS-02 to LOOPS-24 (11 entries) | <session scratchpad>/v07 | done | V07.md (10 findings): LOOPS-02/03 ArrayBoundsChecks false does not reach span indexing F01; 05 List get_Item inlined in IL2CPP Master, a call in Release F02; 06 IL2CPP drops unread struct copies, ref pays for updates F03; 07 flat beats T[,], jagged equal to flat for long rows F04; 14 scalar accumulators 2.6x IL2CPP 3.5x Mono F05; 18 span IndexOf fast in Master, slow in Release, SWAR fastest F06; 19 run-time % 7 ns, Mono 64-bit constant divide in hardware F07; 20 in-loop exit not slower on Mono F08; 21 MSVC no unswitching F09; 24 Mono unroll 1.1x sum, none for stores F10 (Burst part open); errors: LOOPS-05 per-element call, LOOPS-18 plain loop fastest, LOOPS-20 move-after-loop advice, LOOPS-19 Mono 64-bit constants |
| V08 | Verify probe batch V08: managed player (Mono and IL2CPP Windows x64), memory-layout LAYOUT-03 to LAYOUT-24 (10 entries) | <session scratchpad>/v08 | done | V08.md (10 findings): LAYOUT-03 IL2CPP loads a reference overlapped by an int, GC keeps objects F01; 05 N-fields span executed F02; 08 IL2CPP footprints (+1 byte granule) F03; 07 operator 3.6-12x Mono, up to 2.8x IL2CPP F04; 09 struct arrays 3x/23x on IL2CPP F05; 18 Unity allocators at 4 KB multiples, aliasing only at small positive offsets on Haswell-E F06; 10 index walks win past L2, 24-bit ReadUnaligned 6x on Mono F07; 23 copy APIs F08; 24 clear/fill F09; 20 IL2CPP statics 16 B apart F10; errors: LAYOUT-18 equal-offset setup not slow, LAYOUT-23 API differences, LAYOUT-24 size advice, LAYOUT-10 24-bit on Mono, LAYOUT-20 separate classes on IL2CPP; not run: LAYOUT-07 Editor part, Burst parts |
| V09 | Verify probe batch V09: managed player (Mono and IL2CPP Windows x64), dod DOD-02 to DOD-16 (7 entries) | <session scratchpad>/v09 | done | V09.md (6 findings): DOD-02 fusion pays when passes re-read records from DRAM (1.7-2.2x IL2CPP), split wins for disjoint SoA F01; 03 SetGameObjectsActive 0-6% only, TransformPoints 4-46x F02; 05/09 entity objects 2-4.6x in allocation order, 38-77x shuffled, base-class array 1.6-16x F03; 07 flag loop equal at 10% dead in cache, packed 1.8-7.2x from 50% F04; 10 handle struct 2.8x on Mono, 1.44x with AggressiveInlining, free on IL2CPP F05; 16 dirty list below 10% (cache) or 1% (DRAM), recompute-all above, flag never clearly F06; errors: DOD-03 activation batch advice, DOD-10 Mono wrapper cost, DOD-02 large-record condition; not run: Burst variants of DOD-02, 07, 16 |
| V10 | Verify probe batch V10: managed player (Mono and IL2CPP Windows x64), csharp-general CSG-03 to CSG-29 (6 entries) | <session scratchpad>/v10 | done | V10.md (6 findings): CSG-03 Any() 32-48 B per call, Count/First 0 B F01; 04 one object per form, Where faster on arrays F02; 22 DIM run, Mono TypeLoadException vs IL2CPP EntryPointNotFound, struct DIM boxes F03; 25 IL2CPP 83/0.29/2.3 ns, constrained GetHashCode/ToString box Mono-only F04; 27 sealed store check 1.26x Mono, removed on IL2CPP, write barrier dominates with incremental GC F05; 29 module initializers IL2CPP eager before SubsystemRegistration, Mono lazy F06 |
| V11 | Verify probe batch V11: managed player (Mono and IL2CPP Windows x64) with Burst jobs, measurement MEAS-06 to MEAS-16 (5 entries) | <session scratchpad>/v11 | done | V11.md (5 findings): MEAS-06 Test Runner modifier route runs in non-development Mono and IL2CPP players, allocation constraint passes falsely there F01; Burst Editor preference does not reach player builds F02; 08 ProfilerUnsafeUtility.Timestamp real 100 ns ticks in release players and Burst jobs, cheaper than Stopwatch, recipe adds 24-46 us F03; 10 heap content and incremental mode set allocation cost 45-330 ns, IL2CPP timed F04; 11 Burst deletes unsunk loops, IL2CPP keeps bounds-check loop and hoists pure calls, Mono deletes nothing F05; MEAS-16 not run (BenchmarkDotNet needs Mark's approval); done: MEAS-16 ran in V21 (V21-F03), V28 and V32 |
| V12 | Verify probe batch V12: managed player (Mono and IL2CPP Windows x64), concurrency CONC-08 to CONC-20 (5 entries) | <session scratchpad>/v12 | done | V12.md (5 findings): CONC-08 SpinWait unit 241 ns Mono x64, nothing on IL2CPP Master (loop compiled away), 82 ns IL2CPP Release, Sleep(1) one timer period F01; 13 IL2CPP async Task heap bytes measured, main-thread context copy about 860 B Mono and 780 B IL2CPP not 670 F02; 15 ValueTask sync paths timed on both, wrapper 163 to 47 ns Mono player, 107 to 25 ns IL2CPP F03; 16 Awaitable 0 B suspending on both, sync 520-900 ns, dropped 114 B, BackgroundThreadAsync round trip 1028-1085 B F04; 20 Task.Run vs managed jobs 4-8x one by one, 17-36x batch, 12-21x chain F05 |
| V13 | Verify probe batch V13: managed player (Mono and IL2CPP Windows x64, Master and Release, Burst jobs in the same players), numerics NUMERICS-19 to NUMERICS-46 (4 entries) | <session scratchpad>/v13 | done | V13.md (4 findings): NUMERICS-19 Vector3 per-field 1.6x/2.6x faster on Mono, 8-22% slower on IL2CPP (operators inlined, Master and Release), ctor from a local 1.3-1.5x faster on IL2CPP F01; 32 subnormal multiply about 140 cycles IL2CPP, 130 Mono on Haswell-E, decay by 0.9 sticks at a subnormal, Mono snap must not test subnormals, FTZ/DAZ off F02; 38 double R fails 3-4 per million (Unity parser) and about 90 per million (exact parser) in ±1000, G17 and float R/G9 never, identical on all backends F03; 46 computed NaN FFC00000 on Mono, IL2CPP and Burst, literals 7FC00000 on IL2CPP, inline p1 + p2 payload differs by backend F04 |
| V14 | Verify probe batch V14: managed player (Mono and IL2CPP Windows x64, Master and Release), simd SIMD-02, SIMD-20 and SIMD-23 managed parts (3 entries) | <session scratchpad>/v14 | done | V14.md (3 findings): SIMD-02 System.Numerics.Vector4 lane-wise 5-49x faster on Mono, up to 1.8x (Master) and 4.3x (Release) slower than UnityEngine.Vector4 on IL2CPP, MSVC does not pack it; SIMD-20 De Bruijn 1.5-1.6x (Master), 2.3-2.4x (Release), 1.9-2.1x (Mono) faster than math.tzcnt(ulong); SIMD-23 SWAR skip 3.7-5.2x on ASCII, strict UTF8Encoding 1.5-2.2x faster still |
| V15 | Verify probe batch V15: managed player (Mono and IL2CPP Windows x64, Master and Release), cpu-architecture CPU-01, CPU-02 and CPU-10 (3 entries, code reading) | <session scratchpad>/v15 | done | V15.md (3 findings): CPU-01 IL2CPP MSVC returns structs over 8 bytes (float3, float4) through a hidden buffer written per 4-byte field and reloaded 16+8 bytes, Mono only on 8-byte returns and unions; CPU-02 no /arch in IL2CPP Master or Release (SSE2), VEX only in runtime-dispatched CRT/STL/GC code with vzeroupper, Mono JIT legacy SSE; CPU-10 Mono keeps if/else source order, MSVC puts the else arm on the fall-through path, 2 taken branches per diamond iteration on both |
| V16 | Verify probe batch V16: managed player (Mono and IL2CPP Windows x64, Master and Release), addenda-loops-numerics (Extends LOOPS-18, Extends NUMERICS-29), strings-addendum STR-36, burst-jobs BURST-10 managed part (4 entries) | <session scratchpad>/v16 | done | V16.md (4 findings): BURST-10 FunctionPointer Invoke allocates a new delegate per read on Mono (160 B) and IL2CPP (146 B); STR-36 per-provider finalization bytes (extends V02-F16); LOOPS-18 extends byte search 16 B to 64 KB: SWAR word loop fastest from 256 B on every build (2.5-3.8x plain loop Mono, 4.7-5.0x IL2CPP), still beats the plain loop at 16 B, span IndexOf fastest at 16 B in IL2CPP Master only, tzcnt locate under 10% either way; NUMERICS-29 extends: managed math.lzcnt beats De Bruijn 1.2-1.8x, math.countbits equals hand SWAR on IL2CPP (8-11% faster on Mono), byte table 1.2-3.0x slower, IL2CPP Master and Release inline both, no lzcnt/bsr/popcnt |
| V17 | Verify probe batch V17: managed player (Mono and IL2CPP Windows x64, Master and Release; one IL2CPP Android ARM64 export), fixes.md loop-transforms.md L5 and branch-optimization.md arm-order gap, measurement MEAS-24, unity-compat COMPAT-28, COMPAT-05 csc.rsp part, COMPAT-09 (6 entries) | <session scratchpad>/v17 | done | V17.md (6 findings): MSVC unrolls (int reductions 2x, float 4-8x, constant trip fully) and unswitches invariant bool tests only in il2cpp loops without bounds or null checks, checked array and Span loops and store loops stay rolled, Mono transforms none; if/else arm order in 14 shapes: MSVC puts the last-written arm on the fall-through path (tail-duplicated returns outside loops), Mono keeps source order, if without else falls through on both; --emit-source-mapping leaves IL2CPP code sections byte-identical but reorders metadata; Unsafe.Unbox<T> over a class or struct type parameter also fails IL2CPP conversion, even in an uncalled member; csc.rsp Mono.Simd or Dataflow reference fails the IL2CPP build in UnityLinker IL1005, Mono runs; Android IL2CPP converts the Mono-based unityaot-linux library |
| V18 | Verify probe batch V18: managed player (Mono and IL2CPP Windows x64, Master and Release, Incremental GC on and off), fixes.md extension-methods-hot-paths.md L6, allocation-free-events.md L3 and gap, algorithms-collections ALGO-28 prefilter, unity-compat ENABLE_SCRIPTING_GC_WBARRIERS and COMPAT-19 player part (6 entries) | <session scratchpad>/v18 | done | V18.md (6 findings): structs by value cost 1.5-3.4x `in` on Mono from 16 B, IL2CPP neutral to 32 B; cached-delegate first `+=` and removals to one or zero allocate 0 B, others 176-211 B, method groups add 128/145 B; UnityEvent<T>.Invoke 4-9x Action<T>, 0 B per invoke; rare-first-char prefilter never beats Aho-Corasick; ENABLE_SCRIPTING_GC_WBARRIERS defined with Incremental GC off, barrier follows the setting (9 ns IL2CPP, 14 ns Mono per store); [AutoStaticsCleanup] +46 us Mono, +1.4 us IL2CPP per type at first use. COMPAT Verify lines left to the V18 fold; COMPAT-19 Editor parts not done |
| V19 | Verify probe batch V19: managed player (Mono and IL2CPP Windows x64 Development, Release-variant and Instrumented-variant players; Editor Play mode), measurement MEAS-01, MEAS-19 and MEAS-35 C parts, fixes.md profiler-practice.md L27 and capture-procedure.md L15 (5 entries) | <session scratchpad>/v19 | done | V19.md (5 findings): script Update samples at depth 4 in Development player captures, 5 in Play mode (extra UpdateScene), depth 4 not script-only; no Profiler.CollectGlobalStats, module statistics under Profiler.FlushCounters > Profiler.CollectLegacyStats, Play mode adds Profiler.CollectEditorStats; non-development players (Instrumented variant too) ship the same engine binary, open no Profiler port, write no capture, record nothing; SetMarkerMetadata on CreateMarker's null pointer crashes Instrumented players; metadata marker pairs +3-6 ns idle, +17-62 ns recording in Development players, Auto() 3 ns IL2CPP and 4 ns Mono in Release-variant players, Instrumented 2-36 ns per pair; MEAS-35 recipe runs end to end once the modifier resets the Checked variant and explicit null checks the Test Runner forces, samples are totals of IterationsPerMeasurement calls, run info lacks variant, IL2CPP, Burst and power settings |
| V20 | Verify probe batch V20: managed player (Mono and IL2CPP Windows x64, Master and Release; Minimal and High stripping), timing follow-ups after V17: fixes.md branch-optimization.md arm-order taken-branch cost, fixes.md loop-transforms.md L5 MSVC unroll gain, COMPAT-05 stripping size (3 entries) | <session scratchpad>/v20 | done | V20.md (3 findings): F01 if/else arm order moves time by at most about one cycle per predictable decision where separable from code placement (0.1-0.3 ns, i7-5930K), sign differs between Mono, IL2CPP Master and Release; identical-code twins differ by up to 0.65 ns, a mispredict costs 5-7 ns; F02 on unchecked IL2CPP loops MSVC unrolling gains 1.6x for an int sum and nothing for a float sum, a hand unroll with separate accumulators adds 1.1-1.2x (int) and 2-3x (float), MSVC unrolls hand-unrolled loops again; F03 High against Minimal stripping saves 0.72 % (Mono, Managed -7.1 %) and 2.8 % (IL2CPP Release, GameAssembly.dll -16.1 %, global-metadata.dat -19.9 %) of the Win64 player |
| V21 | Verify probe batch V21: managed player (Mono and IL2CPP Windows x64; Release, Master, Development and Instrumented-variant players), COMP-20 ZLinq code size, MEAS-16 BenchmarkDotNet InProcessNoEmitToolchain in an IL2CPP player, Profiling Core 1.0.3 parametric markers (3 entries; downloads ZLinq 1.6.1, BenchmarkDotNet 0.15.8 with Annotations 0.15.8, Perfolizer 0.6.1 and Microsoft.CodeAnalysis.CSharp 4.14.0 from nuget.org, com.unity.profiling.core 1.0.3 from the Unity registry) | <session scratchpad>/v21 | done | V21.md (5 findings): F01 ZLinq 1.6.1 code size per distinct struct site in 6.6 IL2CPP players 6,096 B Release / 8,560 B Master (0.43 / 0.57 of System.Linq), struct result 16,448 / 18,816 B (0.58 / 0.61), linear; F02 ZLinq 0 B per call only with non-capturing lambdas, 3-4x System.Linq on IL2CPP Master, 1.2-1.6x on Mono; F03 BenchmarkDotNet 0.15.8 does not get into a Unity player with its nuspec packages (CS1705 on ImmutableArray members against Unity System.Collections.Immutable 8.0; UnityLinker IL1999 on Perfolizer missing Pragmastat, IL2CPP and Mono; MEAS-16 entry partial, question for Mark); F04 Profiling Core 1.0.3 ProfilerMarker<TP1..TP3> and ProfilerCounter<T> constructors call SetMarkerMetadata unchecked and crash Instrumented non-development players (Mono, IL2CPP Master); F05 package markers cost the same as V19's own in Development players |
| V22 | Verify probe batch V22: Editor batch part 1 plus the hand-unswitch timing (Mono and IL2CPP Windows x64 Master and Release players; 6000.6.11f1 Editor in batch mode, Editors 6000.1.3f1, 6000.3.22f1 and 6000.4.1f1 for the upgrade check; downloads Profile Analyzer 1.5.0 from the Unity registry, ErrorProne.NET.Structs 0.6.1-beta.1 from nuget.org, unity3d-jp/ProfilerReader 5d073dd from GitHub) | <session scratchpad>/v22 | done | V22.md (13 findings): F01 hand unswitch on unchecked IL2CPP loops still gains 1.29-1.32x (bool, add mode: MSVC splits the test but leaves that copy rolled), 1.48-2.07x (4-way switch, not split by MSVC), up to 1.37x (int* square), none for store bodies; F02 Profile Analyzer 1.5.0 depth = Profiler hierarchy depth with PlayerLoop 1: script Update at 4 in player captures, 5 in Play mode, depth 4 holds ~230 markers; F03 ErrorProne.NET.Structs fires at estimated size >= threshold, at 16 no int/float/long/double EPS05, NativeArray<int> 48 B; F04 UTJ ProfilerReader writes wrong CSVs for 6.6 captures without an error; F05 coroutine stops on parent deactivation and does not resume; F06 XML doc warnings (CS1591 on overrides, CS1574, CS1572/3) only with -doc; F07 -createProject projects reload the domain in 6000.6.11f1, upgrades keep it, AutoStaticsCleanup resets a static-ctor-only field to default; F08 module initializer once per domain; F09 Editor GetEntityId unchanged after DestroyImmediate; F10 per-asmdef csc.rsp replaces the root one; F11 CS9123 only with -warn:8; F12 Debug.Assert silent in batch mode; F13 .SetUp() 25x on a 3 ns action. Not done: USP and CA1873 lines, COMPAT-17 (downloads), ALLOC-22, COMP-03, COMP-46, CSG-05, CSG-12, COMPAT-02/07/08/10/12 (player probes), COMPAT-13 Editor part; done: the USP and CA1873 lines, COMPAT-17, ALLOC-22, COMP-03, COMP-46, CSG-05 and CSG-12 ran in V24, COMPAT-02/07/08/10/12 in V29, COMPAT-13 in V24, V29 and V30 |
| V23 | Verify probe batch V23: Burst batch part 1 (merged/burst-jobs.md Burst-job and Editor-only entries, allocation-free-events.md L9 Burst part; Burst 2.0.0 jobs in Mono and IL2CPP Master Windows x64 release players, Development and Development ForceOn Mono players, reaction builds for constructs that fail Burst AOT, 6000.6.11f1 Editor in batch mode; Burst Inspector machine code through the Inspector's own calls; no download) | <session scratchpad>/v23 | done | V23.md (15 findings): F01 unused int[] job field compiles but throws at Schedule/Run in players and Editor, string field fails the build (BC1051); F02 static readonly string in Burst crashes Mono and IL2CPP players, empty in the Editor; F03 generic job via generic method runs managed in players and the Editor unless RegisterGenericJobType; K07-F17 abstract form = hand loop; F04 v128 by value BC1064 for DllImport and function pointers; F05 by value vs in in Burst: copy per call from 32 B (1.22x, 1.37x at 64 B, float4x4 1.24-1.27x), equal at 8-16 B; F06 no toolchain needed for Windows Mono Burst AOT, a Burst error drags batch-mates to managed code in the Editor, Burst menu options are per-user EditorPrefs; F07 OptimizeFor levels identical code and compile time on a large job except Size; F08 safety checks on: Editor NativeArray sum 6.8x and store 20x slower, NativeList/UnsafeList unchanged, ForceOn env var only in Development builds; F09 B08-F11 noalias bug not reproduced (runtime overlap checks kept); F10 AddNoResize no faster than Add, ResizeUninitialized+index 3.7x; F11 finally skipped on Burst exception in the Editor, Run does not rethrow; F12 SharedStatic survives Play sessions without domain reload, zeroed by a reload; F13 Native Debug Mode overrides explicit OptimizeFor (about 3x slower); F14 Editor safety rejects overlapping and disjoint GetSubArray views alike; F15 negated compare mask fails the player build, Editor falls back to managed. Not done: BURST-13 (b) Console/Timeline (needs the interactive Editor); done: BURST-13 (b) headless part ran in V35 (V35-F03), the Console click and the Timeline colour closed by Mark (2026-12-21, Decision "V35 probe questions") |
| V24 | Verify probe batch V24: Editor batch part 2 (6000.6.11f1 Editor in batch mode; downloads approved by Mark: Microsoft.Unity.Analyzers 1.28.0, NetAnalyzers 10.0.405 and ZLinq.DropInGenerator 1.6.1 from nuget.org, com.unity.project-auditor-rules 3.2.0 from the Unity registry; NetAnalyzers 9.0.12 is not on nuget.org, the installed .NET SDK 9.0.300 copy was used; IL2CPP Windows x64 Release builds for build time) | <session scratchpad>/v24 | done | V24.md (11 findings): F01 MUA suppressions print only as `info SP0001` lines in the Editor log, never in the Console; IDE rules need the CodeStyle analyzers imported; F02 CA1873 runs with NetAnalyzers 10.0.405, flags every argument-carrying LoggerExtensions call at Information and below plus every LogCritical, only expensive arguments of [LoggerMessage] methods, not LoggerMessage.Define delegates; F03 CA2009, CA2245, CA2248 fire with 9.0.12 and 10.0.405; F04 Project Auditor rules 3.2.0 add ~350 ms (24%) per recompile of a 7.7k-line assembly, analyzers themselves <1 ms; F05 ZLinq drop-in generator runs in Unity's Roslyn, scope = attribute namespace, needs using ZLinq for chains, span drop-ins compiled out; F06 List<T>.Sort(Comparison<T>) allocates nothing itself; F07 Editor Debug mode: Mono inlines nothing, code 1.7-10.4x longer; Development+Script Debugging player compiles /optimize-; F08 Mono x64 intrinsic list confirmed, Math.Sin a call; F09 bundled URP Blank and 2D templates store domain reload off and skip the reload; F10 Profile Analyzer 1.4.2 depth code = 1.5.0; F11 (5 runs per level) clean IL2CPP Release build ~11% faster at High than Minimal |
| V25 | Verify probe batch V25: Burst batch part 2 (merged/simd.md Burst-job entries SIMD-01, 06, 16-18, 21, 24, 26-30, 32 and the Burst parts of SIMD-20, SIMD-23 and CPU-01; Burst 2.0.0 jobs in Mono and IL2CPP Master Windows x64 release players, 6000.6.11f1 Editor in batch mode; Burst Inspector machine code through the Inspector's own calls; no download) | <session scratchpad>/v25 | done | V25.md (17 findings): F01 Editor JIT targets the host CPU (all flags up to AVX2/FMA/F16C true), no public target option; F02 guard-page buffer faults a vector overrun (process ends), Malloc hides it; F03 Burst AOT resolves System.Numerics 4.0.0.0, Vector4 = float4 code, Vector3 2.1x faster than float3 in one loop; F04 math.dot never dpps, dp_ps 2.5x slower, SoA 3.2x faster, cmin tree 1.21-1.26x, minpos one phminposuw; F05 byte-to-bit loop 3.5-8.5x slower than movemask intrinsics; F06 AVX2 8-lane table compress 1.5x two math.compress; F07 sad_epu8 256-bit 2.1-2.4x the auto byte sum (also 8 MB); F08 explicit gather 1.6x slower in L1, ties from 256 KB to 64 MB; F09 streaming stores lose 17% at 1 MB, gain 1.8-1.9x from 32 MB; F10 int4 scan 1.6-1.7x in L1/L2, 1.09x at 16 MB; F11 8-shuffle transpose 1.5x math.transpose (12 insertps); F12 non-inlined 24-byte struct return 3.7x a by-ref helper (store-forwarding shape); F13 blocked float4 kernel 36-39 GFLOPS, v256 FMA 65-74, 377 on 6 cores; F14 Keiser-Lemire 256-bit 1.2-1.55x the 128-bit path, up to 29x scalar; packus UTF-16 scan 4.4x; F15 Burst alignr_epi8 operand order reversed against Intel; F16 any() guard: no single break-even rate, depends on block cost; F17 grouped stores pay (1.4x) only with varying bit counts, groups of 8 never beat 4 |
| V26 | Verify probe batch V26: Burst batch part 3 (merged/loops.md LOOPS-12, 13, 15, 22, 23, 25; addenda-loops-numerics.md Extends LOOPS-12 (L20) and LOOPS-30; memory-layout.md LAYOUT-11, 16, 17, 21; algorithms-collections.md ALGO-14, 17, 19, 37; Burst 2.0.0 jobs in Mono, Mono SSE4-only and IL2CPP Master Windows x64 release players, 6000.6.11f1 Editor in batch mode; Burst Inspector machine code through the Inspector's own calls; no download) | <session scratchpad>/v26 | done | V26.md (16 findings): F01 Editor `stackalloc` of 1 MB or more overflows on main thread and worker, body skipped, caller continues; F02 short-array tails: pad, then Burst's own loop beats `float4` forms, overlap beats scalar tail; F03 AoS plain-float/`Vector3` vectorize only on AVX2 and run 2x slower than `float3`; F04 12 accumulators only with FMA, 4x3 spills on X64_SSE4; F05 peeling 1.9-10.7x, carried local fastest; F06 Burst fusion pays in cache for AoS; F07 function pointers 6.2-6.8x inline; F08 padded short records 1.8-5.8x over scalar tail (Mono; 1.6-3.1x IL2CPP Master), variable `MemCpy` tail slowest; F09 L2-sized k-slice 1.5-1.7x, any k-slice 3.4-3.8x at n = 2,048, Z-order no gain; F10 streaming stores win from 32 MB even read back at once, lose below LLC; F11 16 lookup chains 1.75-4.4x, prefetch helps 4- and 8-chain batches, 16 only at 1 MB; F12 AVX2 16 mod 32 misalignment 1.47x in L1 all misaligned (sources only 1.35x), none at 12 MB; F13 `SortJob` 9x slower at 100k, 63x at 1M; F14 vector quicksort 1.9-2.6x `int`, 1.6-1.9x `long`; F15 dependent search chains: S+ still fastest, 1.09x over Eytzinger at 1M; F16 BFS queues within 10%, `NativeList` ring fastest |
| V27 | Verify probe batch V27: Burst batch part 4 (merged/interop-unsafe.md UNSAFE-09, 32, 36; compiler.md COMP-40; concurrency.md CONC-22; cpu-architecture.md CPU-06, CPU-13; numerics.md NUMERICS-34; strings-serialization.md STR-32, STR-34; unity-compat.md COMPAT-01 Burst part; measurement.md MEAS-28 Burst part; Burst 2.0.0 jobs in Mono, Mono SSE4-only and IL2CPP Master Windows x64 release players, 6000.6.11f1 Editor in batch mode, a small MSVC test DLL; Burst Inspector machine code through the Inspector's own calls; no download) | <session scratchpad>/v27 | done | V27.md (12 findings): F01 bad pointer load in Burst crashes Mono and IL2CPP players, Editor logs `NullReferenceException` and skips the job; F02 `SetLastError` ignored by Burst, `Marshal.GetLastWin32Error` in Burst fails at load and disables Burst for jobs compiled with it; F03 `v64`/`v128`/`v256` by value BC1064, by `ref` work; F04 `switch` statement and expression identical, `if` chain vectorized for sparse keys; F05 10k-float copy: direct 1.44 µs, `Run` 1.6 µs, `ScheduleParallel` 4.4 µs, `Schedule` 6.2 µs; F06 AVX2 vectorizer emits no `vpermps`/`vpermd`, uses `vpermpd`/`vpermq`/`vperm2f128`; F07 prefetch 2.0-2.6x for heavy bodies at distance 4 (L3) to 16 (DRAM), nothing for bare loops; F08 four-part polynomial sine 1.37x faster than `math.sin` on SSE4, slower on AVX2, single-constant reduction fails near roots; F09 unrolled per-width unpack 2.7-3.3x; F10 two-stage JSON index 1.7-1.8x on AVX2, AVX2-guarded kernel aborts on SSE targets; F11 C# 9 features in Burst, managed `delegate*` BC1099; F12 Burst stores use base-plus-index addresses |
| V28 | Verify probe batch V28: MEAS-16 follow-up of V21-F03: BenchmarkDotNet 0.15.8 `InProcessNoEmitToolchain` in IL2CPP Master and Mono Windows x64 release players with its full `netstandard2.0` NuGet closure (42 packages; download approved by Mark 2026-12-19: 38 from the nuget.org flat container, BenchmarkDotNet 0.15.8, Annotations 0.15.8, Perfolizer 0.6.1 and Microsoft.CodeAnalysis.CSharp 4.14.0 copied from V21) | <session scratchpad>/v28 | done | V28.md (2 findings): F01 with the full closure BenchmarkDotNet 0.15.8 builds into IL2CPP Master and Mono players after two linker workarounds (TraceEvent's Dia2Lib needs `CustomMarshalers`, kept by `link.xml`); in IL2CPP `InProcessNoEmitToolchain` stops at `Console.CancelKeyPress` (reverse P/Invoke) and, past that, at `Process.PriorityClass` (unsupported icall) in its executor, no iteration ran; F02 in a Mono player it runs: 753 ns against the harness's 759 ns for a 1,024-int sum (within 1 %), 20-28 s per benchmark; its default job switches the Windows power plan to High performance during the run |
| V29 | Verify probe batch V29: player batch for the COMPAT leftovers (merged/unity-compat.md COMPAT-02, 07, 08, 10, 12 and 18 player parts; COMPAT-13 start-up half) in Mono and IL2CPP Master Windows x64 release players of a copy of the V24 probe project on 6000.6.11f1 (plus a Mono player with stripping Disabled for COMPAT-10 and an IL2CPP Master player with High stripping for COMPAT-13); no new source, no download; i7-5930K | <session scratchpad>/v29 | done | V29.md (7 findings): F01 positional records, `with`, record equality, deconstruction, a derived record and `init` work in Mono and IL2CPP Master players with an internal `IsExternalInit`; F02 outside Burst Unity.Mathematics `lzcnt`, `countbits`, `reversebits` and `ceilpow2` 6-9x faster than hand-written bit loops, `tzcnt` about 2.5x, `rol` and `ror` the same as the hand version except `ror` on IL2CPP Master (0.92x); F03 all 38 probed .NET Standard 2.1 additions correct on both backends, `LPUTF8Str` marshals as UTF-8, no throwing stub; F04 a DLL built against System.Threading.Tasks.Extensions 4.5.4 (assembly 4.2.0.1) runs (UnityLinker rewrites the reference to `mscorlib`; with stripping Disabled Mono binds it to the 4.2.0.0 facade); F05 `RuntimeHelpers.PrepareMethod` did not cut a Mono first call (1.4-2.5 ms of JIT), `GetFunctionPointer()` moved the JIT into itself; on IL2CPP Master neither did anything; F06 `GetEntityId()` returns `EntityId.None` after `DestroyImmediate` in players, unlike the Editor; F07 High stripping did not measurably shorten IL2CPP Master start-up in batch mode (1,106 against 1,114 ms cold, 211 against 200 ms warm, medians of 20 runs) |
| V30 | Verify probe batch V30: COMPAT-13 windowed start-up rerun of the V29 IL2CPP Master players (Minimal and High stripping, Fullscreen Window 1920x1080, D3D12) and the Entities 6.6 entries (merged/burst-jobs.md BURST-32; dod.md DOD-19, 23, 24, 26, 28) in Mono and IL2CPP Master Windows x64 release players of a new 6000.6.11f1 project with the built-in Entities 6.6.0 (Burst 2.0.0, Collections 6.6.0; mono-cecil 1.11.6, profiling.core 1.0.3 and scriptablebuildpipeline 3.0.3 from the Unity registry); i7-5930K | <session scratchpad>/v30 | done | V30.md (7 findings): F01 windowed start-up: High stripping no faster (4,236 against 4,275 ms cold, 3,369 against 3,351 ms warm, 20-22 runs), a fixed 2.6 s between SubsystemRegistration and `Start` (likely the splash screen); F02 3 full chunks run on 3 threads, a gathered IJobParallelFor 3.3-3.8x faster for heavy work, 2.45-2.75x slower for light at 3 chunks and 2.57-3.50x at 36 chunks; F03 Transform position sync 29-30 ns (IL2CPP) and 47-49 ns (Mono) per object, IJobParallelForTransform no faster for flat roots; F04 tag, value and enableable state modes per frame at 10,000 and 100,000 entities and 1-50 % flips; F05 the 6.6 structural-change table re-measured (query 1.2-1.3 ms tag, 8.1-8.6 ms data; NativeArray 62-66 ms; IJobEntity ECB 322-351 ms); F06 ComponentLookup 6.4-13.6 ns clustered, 35-124 ns scattered; F07 `UnityObjectRef.Value` 19-29 ns per read, the 6.6.0 source has a managed fast path |
| V31 | Verify probe batch V31: Burst leftovers (merged/simd.md SIMD-05 V27-F10 isolation with STR-34 X64_SSE4 timing; measurement.md MEAS-28 store-addressing timing; simd.md SIMD-29 own loop shape; Burst 2.0.0 jobs in Mono default-target and Mono X64_SSE4-only Windows x64 release players, 6000.6.11f1 Editor in batch mode; Burst Inspector machine code through the Inspector's own calls; no download) | <session scratchpad>/v31 | done | V31.md (4 findings): F01 Burst 2.0.0 turns a whole method into `burst_abort` on X64_SSE2/X64_SSE4 when an `IsXxxSupported` test inside a loop has an unguarded `else` containing a loop (plain C# too); `else if (Sse2.IsSse2Supported)` avoids it, likely a Burst bug; F02 guarded STR-34 two-stage index 1.7x faster than scalar on X64_SSE4 at 1 KB and 1 MB, within 4% of AVX2; F03 hand-written pointer-bump loops keep simple addresses: 5% faster in L1 and 8% beyond L3 with AVX2 code, equal in L2, 11% slower in L1 with X64_SSE4 code; F04 SIMD-29 plain 3-float struct loops vectorize on X64_SSE4 and AVX2, 2.3-3.7x (length) and 2.3-6.4x (scale) faster than `float3` |
| V32 | Verify probe batch V32: MEAS-16 IL2CPP retry with a BenchmarkDotNet 0.16 preview (decided by Mark 2026-12-20, V28 probe questions; the nuget.org flat container listing and BenchmarkDotNet 0.16.0-preview.2 downloaded; IL of its `lib/netstandard2.0` assembly read; no build, because the entry skips it when `Process.PriorityClass` is read unconditionally) | <session scratchpad>/v32 | done | V32.md (1 finding): F01 0.16.0-preview.2 (newest 0.16 on nuget.org, 2026-12-20; no 0.16 release) still reads `Process.PriorityClass` on entry to its in-process executor (async `ExecuteCore`, IL offset 42, before any setting-controlled branch, on the separate-thread and same-thread paths alike) and still subscribes `Console.CancelKeyPress` from `TaskbarProgress` and other helpers, so its `InProcessNoEmitToolchain` reaches V28-F01's IL2CPP stop (IL read, not built) |
| V33 | Verify probe batch V33: ARM64 check of the V31-F01 `burst_abort` shapes (merged/simd.md SIMD-05; decided by Mark 2026-12-20, V31 fold questions; Burst 2.0.0 Inspector machine code for ARMV8A_AARCH64, ARMV8A_AARCH64_HALFFP, ARMV9A and ARMV7A_NEON32 from a 6000.6.11f1 batch-mode Editor; no download, no module install, no player) | <session scratchpad>/v33 | done | V33.md (4 findings): F01 on ARMV8A_AARCH64, _HALFFP and ARMV9A (and ARMV7A_NEON32) the V31-F01 shapes abort as on X64_SSE2/SSE4; the x86 ladder `Avx2`, `else if (Sse2)`, plain C# compiles and its plain tier is the Arm code (Neon auto-vectorized), without the plain tier Arm drops the work; F02 on Arm an unguarded SSE2 helper is BC1200 even under `else if (Sse2)`, an inline unguarded SSE2 `else` in a loop becomes a silent `burst_abort`; F03 in-loop ladders with a lone test, mixed `Sse2`/`Neon` tests or SIMD-05's full ladder with a Neon tier abort on some targets (also where a test is true); hoisted ladders (one loop per tier) compiled on all 7 targets, STR-34 kernel included; F04 the abort is made in Burst's front end (unoptimized IR replaces the loop-condition block; MC3 keeps it) |
| V34 | Verify probe batch V34: results of the isolated repro projects for the end-of-run bug reports (`research/bug-reports.md`; one fresh `-createProject` Unity 6000.6.11f1 project per report, built and verified 2026-12-21; Burst 2.0.0 built in; Windows x64 Mono players, IL2CPP Master for 07; Burst Inspector through its internal API; V23 and V19 run files re-read) | <session scratchpad>/bug-repros | done | V34.md (7 findings): F01 the ARMV9A Neon AES error shows in the Burst Inspector too (`Burst.Backend.CompilerBackendException: Cannot select: intrinsic %llvm.aarch64.crypto.aese`, default and Android platform); F02 the negated-compare error shows at script compile and in Play mode (managed fallback, correct result), the Unity build fails with `Burst compiler failed running`, the workaround form ran as Burst on the first Play mode run; F03 the Test Framework's Checked variant is already set in `ModifyOptions`, and an immediate `EditorApplication.Exit(0)` in the post-build cleanup leaves it saved in `ProjectSettings.asset` (a deferred exit restores it); F04 `enterPlayModeOptionsEnabled` has no `[Obsolete]` in 6000.6.11f1; F05 the `static readonly string` read exits players with -1073741819 (0xC0000005) in `burst.initialize.statics..._avx2`, and the Editor throws a `NullReferenceException` from the Burst job, as V23's own Editor logs show (V23's empty FixedString was its cleared buffer); F06 Burst's machine code has the reversed `alignr` order (UUM-161683, fixed in 6000.7.1f1, names only the managed reference implementation); F07 the MB13 in-loop ladder crashes a default-target Mono player on an AVX2 CPU (exit 0x80000003, "burst will now abort the Application"); 03, 05 and 06b restate V17-F04, V21-F04, V22-F07 and V24-F09 |
| V36 | Verify probe batch V36: ALGO-30 managed follow-up (decided by Mark 2026-12-21, V35 probe questions; scratch Unity 6000.6.11f1 project copied from V17, Windows x64 non-development Mono and IL2CPP Release and Master players, no Burst package, no download) | <session scratchpad>/v36 | done | V36.md (2 findings): F01 ALGO-30 on Mono: with Z326-F04's branching descent the scan and the Fenwick tree cross between 64 and 128 items; the `? -1 : 0` mask compiles to `cmov` and is the fastest descent (crossover 32-64); the shift mask is only 4-9% faster than the branch (6% slower at 16,384); Z326-F04's Fenwick figures ran 1.5-1.9x slower than the described loop (its source is lost); F02 ALGO-30 on IL2CPP (Release and Master alike): the branching Fenwick tree ties the scan at 128; both masks compile branch-free and move the crossover to 32-64. Folded 2026-12-21: ALGO-30 Rule set to wording B (Mark, 2026-12-21, V36 probe questions) |
| V35 | Verify probe batch V35: ALGO-30 Burst timing, BURST-23 isolation and BURST-13 part (b) headless part (decided by Mark 2026-12-21, HANDOFF audit questions; fresh scratch Unity 6000.6.11f1 project, built-in Burst 2.0.0, Windows x64 non-development Mono player with default Burst AOT targets, batch-mode Editor, Unity's AOT compile replayed through the shipped bcl and a standalone csc plus bcl compile; no download) | <session scratchpad>/v35 | done | V35.md (3 findings): F01 BURST-23 reproduces in Unity: a NoInlining helper taking a by-value pointer struct and a raw pointer, called from a static `[BurstCompile]` method, gets a `ptr noalias` copy and returns the overlapped result in the Mono player and the Editor JIT (safety checks on and off; the NativeArray form was correct with Editor safety checks on), while called from a job it keeps the overlap check; standalone bcl gives the same split, so the caller kind, not the compile path, was the difference between B08-F11 and V23-F09; F02 ALGO-30 in Burst AVX2: the scan beats a branching Fenwick descent only up to 64 (a `? -1 : 0` mask turns back into a branch), a branch-free shift-mask descent beat the scan at every size from 32 to 16,384, the prefix array lost to the Fenwick tree at every size; the rule change waits for the managed follow-up probe V36 (Mark, 2026-12-21); F03 BURST-13 (b) headless part: a Burst compile error sits in the Editor's Console entry store and is gone after `LogEntries.Clear()`; the Console click and the Timeline colour closed by Mark (2026-12-21, V35 probe questions) |
| V37 | Verify probe batch V37: IL2CPP clang store loops and Burst optimization remarks (`research/fixes.md` Gaps "Needs (2026-12-21)"; fresh `-createProject` Unity 6000.6.11f1 project, Android IL2CPP ARM64 Export Project in Release and Master, the export's il2cpp command run by hand with the bundled NDK clang 18.0.3, `llvm-objdump` of the linked `libil2cpp.dbg.so`; standalone csc plus the Editor's bcl with `--dump=IRPassAnalysis`; no Gradle run, no download, no device) | <session scratchpad>/probes | done | V37.md (3 findings): F01 Android Release (`-Os`) and Master (ThinLTO): array store loops scalar in both with the bounds check and a length reload per iteration (null check hoisted); `Span<T>` loops full width only in Master (`stp q0, q0`, or `memset` for zeroing), masked per-lane scalar stores in Release; `fixed` zero loops masked in Release, 8-byte stores in Master; F02 `fixed` keeps the null-and-empty test when the pointer is tested or used under a count, an unconditional dereference drops it (null array accesses address 0x20, empty array past its end; runtime needs a device); F03 bcl `IRPassAnalysis` prints some vectorizer failure reasons (uncountable loop, call) but none for a recurrence, a histogram or a strict float sum, and nothing for vectorized loops |
| V38 | Verify probe batch V38: open `research/fixes.md` entries settled on this machine (claims unverified or needing a Windows x64 measurement; fresh `-createProject` Unity 6000.6.11f1 project, Windows x64 non-development Mono and IL2CPP Master players, i7-5930K; code reading of the shipped class libraries and Memory Profiler 1.2.0; no download, no device) | <session scratchpad>/probes/v38 | done | V38.md (7 findings): F01 `ISpanParsable<T>` is absent from 6000.6.11f1's class libraries (CS0246); F02 Memory Profiler 1.2.0 names the tab Shortest Path To Root; F03 `params int[]` allocates like `new int[3]` (48 B) on both backends; F04 `stackalloc` zeroing 5.4 ns (IL2CPP) and 19.5 ns (Mono) per 512 B, `[SkipLocalsInit]` removes it, Mono x64 leaves ≥4,096 B buffers unzeroed; F05 same-value `SetActive` early-outs natively but pays the internal call (11.0 / 4.2 ns); F06 `uint` mask not slower than `ulong` on x64; F07 incremental GC cuts but does not remove the finalizer and weak-link spike, cycles 2.3-3.7x as often |

## Security

One row per findings file; the address of each statement stands at the finding.

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| SEC1 | OWASP Cheat Sheet Series: authorization, business logic, uploads, deserialization, denial of service, sessions | https://cheatsheetseries.owasp.org/ | done | 14 findings. Commit 46b98eb |
| SEC2 | Netcode packages: source of Netcode for GameObjects 3.3.1, Unity Netcode 7.3.0, Mirror, FishNet | https://github.com/MirrorNetworking/Mirror<br>https://github.com/FirstGearGames/FishNet | done | 14 findings. Source read; examples compiled, no session run; NGO also 2.0.0, 2.3.2, 2.6.0, 2.7.0 |
| SEC3 | Serializers and readers: MemoryPack, MessagePack for C#, own runtime checks | https://github.com/Cysharp/MemoryPack<br>https://github.com/MessagePack-CSharp/MessagePack-CSharp<br>https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ScriptableObject.OnEnable.html<br>https://docs.unity3d.com/6000.7/Documentation/Manual/unity-events.html | done | 9 findings. Runtime checks on Unity's Mono class library and .NET 11; IL2CPP not run |
| SEC4 | Transactions, idempotency, store purchases, Unity Cloud Save | https://www.postgresql.org/docs/current/transaction-iso.html<br>https://www.postgresql.org/docs/current/explicit-locking.html<br>https://docs.stripe.com/api/idempotent_requests<br>https://microservices.io/patterns/data/transactional-outbox.html<br>https://docs.unity.com/en-us/cloud-save/concepts/write-locks<br>https://docs.unity.com/en-us/cloud-code/3.2/server-access-control<br>https://docs.unity.com/en-us/iap/receipt-validation<br>https://partner.steamgames.com/doc/features/microtransactions/implementation<br>https://docs.unity.com/en-us/iap/upgrade-to-iap-v5<br>https://docs.unity.com/en-us/iap/purchases<br>https://developer.android.com/google/play/billing/integrate<br>https://developer.apple.com/documentation/storekit/validating-receipts-with-the-app-store<br>https://developer.apple.com/app-store/review/guidelines/ | done | 11 findings. |
| SEC5 | Server time, rewards, random numbers | https://docs.unity.com/en-us/cloud-code/3.2/scripts/use-cases/server-time-anti-cheat<br>https://docs.unity.com/en-us/cloud-code/3.2/cheat-prevention<br>https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Time-realtimeSinceStartupAsDouble.html<br>https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Random.html<br>https://learn.microsoft.com/en-us/dotnet/api/system.random<br>https://developer.apple.com/app-store/review/guidelines/ | done | 7 findings. Timings from a console program, not a player |
| SEC6 | Login, tokens, leaderboards, Kubernetes, Agones, GitHub Actions, Unity Transport encryption | https://partner.steamgames.com/doc/features/auth<br>https://partner.steamgames.com/doc/features/leaderboards<br>https://docs.unity.com/en-us/authentication/session-management<br>https://kubernetes.io/docs/concepts/security/security-checklist/<br>https://agones.dev/site/docs/advanced/service-accounts/<br>https://docs.github.com/en/actions/reference/security/secure-use<br>https://docs.unity3d.com/6000.7/Documentation/ScriptReference/PlayerPrefs.html<br>https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Application-targetFrameRate.html | done | 9 findings. EOS login page not readable without JavaScript |
| SEC7 | AssetBundles, images, Steam Workshop, .NET sandboxing | https://docs.unity.com/en-us/engine/6000.7/manual/assets-and-media/assets-managing-runtime/assetbundles-section/asset-bundles-integrity<br>https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/5.0/code-access-security-apis-obsolete<br>https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide<br>https://www.w3.org/TR/png-3/#11IHDR<br>https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ImageConversion.LoadImage.html<br>https://partner.steamgames.com/doc/features/workshop/implementation | done | 4 findings. |
| SEC8 | Fog of war, lag compensation, platform checks, anti-cheat products | https://technology.riotgames.com/news/demolishing-wallhacks-valorants-fog-war<br>https://partner.steamgames.com/doc/features/anticheat<br>https://developer.android.com/google/play/integrity/overview<br>https://www.gabrielgambetta.com/lag-compensation.html<br>https://developer.apple.com/documentation/devicecheck/establishing-your-app-s-integrity<br>https://onlineservices.epicgames.com/news/epic-online-services-launches-anti-cheat-support-for-linux-mac-and-steam-deck<br>https://phoronix.com/news/Easy-Anti-Cheat-Better-Linux<br>https://onlineservices.epicgames.com/llms.txt<br>https://github.com/EOS-Contrib/eos_plugin_for_unity | done | 10 findings. Vendor claims marked; Epic's anti-cheat page not readable without JavaScript |
| SEC9 | Own measurement: checked reader, request limit, random numbers, hit tests | none, own benchmark | done | 4 findings. CoreCLR and IL2CPP players on Windows; Mono not measured |
| SEC10 | Own test: a paid toolkit inside the game (name left out on purpose) and Easy Anti-Cheat with the EOS plugin 6.3.2 in Unity 6000.7 | own test; https://github.com/EOS-Contrib/eos_plugin_for_unity | done | 18 findings. Windows only; Android, iOS and WebGL not tested |
| SEC11 | Own test: cheats against a Unity game, and own checks against them, also with Entities and Netcode for Entities | own test | done | 10 findings. Windows only; code not published |


## Systems

Service locators, behavior trees, save data (2026-12-25). IDs: findings file + number.

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| SL1-01 | adammyhre/Unity-Service-Locator | https://github.com/adammyhre/Unity-Service-Locator | done | f8e6fc2 (2024-07-05), no licence stated: described only; SL1-F02 |
| SL1-02 | Martin Fowler: Inversion of Control Containers and the Dependency Injection pattern | https://martinfowler.com/articles/injection.html | done | copyrighted; SL1-F01 |
| SL1-03 | Mark Seemann: Service Locator is an Anti-Pattern | https://blog.ploeh.dk/2010/02/03/ServiceLocatorisanAnti-Pattern/ | done | copyrighted; SL1-F01 |
| SL1-04 | Robert Nystrom: Game Programming Patterns, Service Locator | https://gameprogrammingpatterns.com/service-locator.html | done | copyrighted, free to read; SL1-F01 |
| SL1-05 | Microsoft: Dependency injection guidelines | https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines | done | page of 2026-12-08; SL1-F01, F03 |
| SL1-06 | hadashiA/VContainer source and docs | https://github.com/hadashiA/VContainer | partial | 71932d2, 1.20.0, MIT: scopes, disposal, cycle check; SL1-F03, F04 |
| SL1-07 | gustavopsantos/Reflex | https://github.com/gustavopsantos/Reflex | partial | 78d8477, 14.5.0, MIT: scopes and disposal only, no own finding (costs: V43-F02) |
| SL1-08 | Mathijs-Bakker/Extenject | https://github.com/Mathijs-Bakker/Extenject | partial | 47ec2e6, MIT: not evaluated further (costs: Z802, V43-F02) |
| SL1-09 | RuntimeInitializeOnLoadMethodAttribute, Scripting Reference 6000.7 | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/RuntimeInitializeOnLoadMethodAttribute.html | done | offline copy of 6000.7.1f1; SL1-F05 |
| BT1-01 | com.unity.behavior package source | https://docs.unity3d.com/Packages/com.unity.behavior@1.0/manual/index.html | done | 1.0.17 (package cache copy), Unity Terms of Service; BT1-F01 to F07, F08 to F14 |
| BT1-02 | com.unity.behavior changelog | https://docs.unity3d.com/Packages/com.unity.behavior@1.0/changelog/CHANGELOG.html | done | 1.0.10 to 1.0.17, Unity Terms of Service; BT1-F03, F07 |
| BT1-03 | Unity Discussions: An update on Behavior | https://discussions.unity.com/t/an-update-on-behavior/1598451 | partial | first post, one staff post; posts 2025-02-10 and 2025-04-10, licence not stated; BT1-F07 |
| BT1-04 | BehaviorTree/BehaviorTree.CPP | https://github.com/BehaviorTree/BehaviorTree.CPP | done | control nodes, timeout, repeat, actions; 4a4d1ca18c2fba690e950ec2ef0a883c49162346, release 4.11.0, MIT; BT1-F08 to F13 |
| BT1-05 | meniku/NPBehave | https://github.com/meniku/NPBehave | done | a1bc9673823610ea19198fc3e7268f8da8910cd4, release 1.3.0, MIT; BT1-F08 to F10, F12, F14, F17, F18, F23 |
| BT1-06 | ashblue/fluid-behavior-tree | https://github.com/ashblue/fluid-behavior-tree | done | 278131723445425fec62e4fb5b0462e2f4a1f754, release 2.3.0, MIT; BT1-F08, F10, F11, F14, F23 |
| BT1-07 | quabug/EntitiesBT | https://github.com/quabug/EntitiesBT | done | core and ECS runtime; db85539ad601d80cecee0027f0e399afb49ff7c6, package 1.4.0, MIT; BT1-F15, F19 |
| BT1-08 | SinyavtsevIlya/DOTS-BehaviorTree | https://github.com/SinyavtsevIlya/DOTS-BehaviorTree | partial | update system; a944c88d797c8a4b4d49f5a9b88e25030b4c5b36, package 1.0.0, MIT; BT1-F19 |
| BT1-09 | PhilSA/Trove (utility AI, state machines) | https://github.com/PhilSA/Trove | partial | manifests, documentation; b59aaafa2cf32d6848c37903072b616202150948, utilityai 0.3.5, statemachines 0.1.6, MIT; BT1-F19, F21 |
| BT1-10 | crashkonijn/GOAP | https://github.com/crashkonijn/GOAP | partial | manifest, README, resolver job header; 7fb29cfe59dc61aa8cf1f69880d3ef95fc29126c, package 3.1.2, Apache-2.0; BT1-F19 |
| BT1-11 | mackysoft/Yggdrasil | https://github.com/mackysoft/Yggdrasil | skipped | here (done in Z862-F47, V51A-F05; 41f7a5e7, MIT |
| BT1-12 | Unreal Engine: Behavior Tree Overview | https://dev.epicgames.com/documentation/unreal-engine/behavior-tree-in-unreal-engine-overview | done | 5.9 documentation, licence not stated; BT1-F08, F11, F17, F21 |
| BT1-13 | Unreal Engine: Behavior Tree node reference, Decorators | https://dev.epicgames.com/documentation/en-us/unreal-engine/unreal-engine-behavior-tree-node-reference-decorators | done | licence not stated; BT1-F12, F17 |
| BT1-19 | Game AI Pro 1, chapter 4: Behavior Selection Algorithms | http://www.gameaipro.com/GameAIPro/GameAIPro_Chapter04_Behavior_Selection_Algorithms.pdf | partial | strengths and weaknesses, planners; copyright Taylor & Francis; BT1-F20 |
| BT1-20 | Game AI Pro 1, chapter 6: The Behavior Tree Starter Kit | http://www.gameaipro.com/GameAIPro/GameAIPro_Chapter06_The_Behavior_Tree_Starter_Kit.pdf | partial | section 6.4; copyright Taylor & Francis; BT1-F15 |
| BT1-21 | Game AI Pro 1, chapter 14: LOD Trader | http://www.gameaipro.com/GameAIPro/GameAIPro_Chapter14_Phenomenal_AI_Level-of-Detail_Control_with_the_LOD_Trader.pdf | partial | copyright Taylor & Francis; BT1-F22 |
| BT1-22 | Game AI Pro 1, chapter 17: Pathfinding Architecture Optimizations | http://www.gameaipro.com/GameAIPro/GameAIPro_Chapter17_Pathfinding_Architecture_Optimizations.pdf | partial | section 17.11; copyright Taylor & Francis; BT1-F22 |
| BT1-23 | Game AI Pro 2, chapter 5: Agent Reaction Time | http://www.gameaipro.com/GameAIPro2/GameAIPro2_Chapter05_Agent_Reaction_Time_How_Fast_Should_An_AI_React.pdf | done | copyright Taylor & Francis; BT1-F21 |
| BT1-24 | Game AI Pro 3, chapter 9: Overcoming Pitfalls in Behavior Tree Design | http://www.gameaipro.com/GameAIPro3/GameAIPro3_Chapter09_Overcoming_Pitfalls_in_Behavior_Tree_Design.pdf | done | copyright Taylor & Francis; BT1-F18, F20 |
| BT1-25 | Game AI Pro 3, chapter 11: FINAL FANTASY XV | http://www.gameaipro.com/GameAIPro3/GameAIPro3_Chapter11_A_Character_Decision-Making_System_for_FINAL_FANTASY_XV_by_Combining_Behavior_Trees_and_State_Machines.pdf | partial | structure; copyright Taylor & Francis; BT1-F20 |
| BT1-26 | GDC 2015: Massive Crowd on Assassin's Creed Unity | https://www.gdcvault.com/play/1022141/Massive-Crowd-on-Assassin-s | partial | press coverage only; licence not stated; BT1-F22 |
| BT1-27 | Behavior Trees in Robotics and AI | https://arxiv.org/abs/1709.00084 | skipped | file over the fetch limit; not read |
| SD1-01 | Unity 6000.7.1f1 class libraries (IL of `mscorlib.dll`, `System.dll` in `unityaot-win32`, `unityaot-linux`, `unityaot-macos`) | local Editor install | done | 6000.7.1f1; SD1-F01 to F04, F11, F14 |
| SD1-02 | Unity 6000.7.1f1 libil2cpp sources | local Editor install, `il2cpp/libil2cpp` | done | 6000.7.1f1; SD1-F03, F04, F06, F24 |
| SD1-03 | Unity 6000.7.1f1 Web build tools (IdbFs.js, FileSystem.js, libidbfs.js, default template) | local Editor install, `WebGLSupport/BuildTools` | done | Emscripten 4.0.20, MIT; SD1-F07, F18 |
| SD1-04 | Unity 6000.7.1f1 iOS trampoline | local Editor install, `iOSSupport/Trampoline` | partial | SD1-F08, F09 (app controller and file system parts only) |
| SD1-05 | UnityCsReference | https://github.com/Unity-Technologies/UnityCsReference | partial | tag 6000.7.1f1, ad217d70, reference-only licence; SD1-F08, F17, F28 |
| SD1-06 | Unity Manual and Scripting Reference 6000.7 (offline) | https://docs.unity3d.com/6000.7/Documentation/ | partial | SD1-F07 to F10, F14, F15, F17, F28 |
| SD1-07 | com.unity.entities 6.7.0, com.unity.serialization 6.5.0 | local Editor install, bundled packages | partial | Unity Companion License; SD1-F29, F30 |
| SD1-08 | dotnet/runtime | https://github.com/dotnet/runtime | partial | tag v10.0.0, MIT; pull request 135261; SD1-F01, F02, F04, F06 |
| SD1-09 | ReplaceFileW, MoveFileExW (MicrosoftDocs/sdk-api) | https://github.com/MicrosoftDocs/sdk-api | done | 656e9656, CC BY 4.0; SD1-F01, F02 |
| SD1-10 | BinaryFormatter migration guide | https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-migration-guide/ | partial | search summary; SD1-F14 |
| SD1-11 | SQLite: Atomic Commit | https://www.sqlite.org/atomiccommit.html | done | public domain; SD1-F05, F12, F22 |
| SD1-12 | SQLite: Write-Ahead Logging | https://www.sqlite.org/wal.html | done | public domain; SD1-F22, F23 |
| SD1-13 | SQLite: How To Corrupt | https://www.sqlite.org/howtocorrupt.html | done | public domain; SD1-F05, F23 |
| SD1-14 | SQLite: Faster Than The Filesystem | https://www.sqlite.org/fasterthanfs.html | done | public domain, vendor numbers; SD1-F23 |
| SD1-15 | Linux ext4 admin guide | https://www.kernel.org/doc/html/latest/admin-guide/ext4.html | done | GPL-2.0; SD1-F05 |
| SD1-16 | Apple: Reducing disk writes; fsync(2); fcntl(2) | https://developer.apple.com/documentation/xcode/reducing-disk-writes | partial | search summary; SD1-F05, F06 |
| SD1-17 | Apple: Work Less in the Background | https://developer.apple.com/library/archive/documentation/Performance/Conceptual/EnergyGuide-iOS/WorkLessInTheBackground.html | partial | search summary, archived page; SD1-F09 |
| SD1-18 | Android: Auto Backup | https://developer.android.com/identity/data/autobackup | done | CC BY 4.0; SD1-F08 |
| SD1-19 | Android: activity lifecycle | https://developer.android.com/guide/components/activities/activity-lifecycle | partial | search summary; SD1-F09 |
| SD1-20 | Cysharp/MemoryPack | https://github.com/Cysharp/MemoryPack | partial | 1.22.0 of 2026-11-11, 239ffa0d, MIT; issue 473, pull request 477; SD1-F10, F11, F13 |
| SD1-21 | MessagePack-CSharp | https://github.com/MessagePack-CSharp/MessagePack-CSharp | partial | 4.1.2 of 2026-12-22, 687aad2c, MIT; README only; SD1-F10, F13 |
| SD1-22 | Protocol Buffers proto3 guide | https://protobuf.dev/programming-guides/proto3/ | partial | CC BY 4.0; SD1-F10 |
| SD1-23 | OpenTTD | https://github.com/OpenTTD/OpenTTD | partial | fadc162f, GPL-2.0; SD1-F12, F16, F18, F19 |
| SD1-24 | Luanti | https://github.com/luanti-org/luanti | partial | 15baa450, LGPL-2.1-or-later; SD1-F21, F23, F32 |
| SD1-25 | Unity Open Project 1 | https://github.com/UnityTechnologies/open-project-1 | partial | 608eac98, Apache-2.0, last push 2023-08; SD1-F15, F32 |
| SD1-26 | Factorio Friday Facts 408 and 66 | https://factorio.com/blog/post/fff-408 | partial | 408 read, 66 from search summary; SD1-F19, F20 |
| SD1-27 | Minecraft Wiki: Region file format | https://minecraft.wiki/w/Region_file_format | done | CC BY-NC-SA; SD1-F21 |
| SD1-28 | gilzoide/unity-sqlite-net | https://github.com/gilzoide/unity-sqlite-net | partial | 1.3.3, 34340bf9, MIT; README only; SD1-F23 |
| SD1-29 | Steam Cloud; ISteamRemoteStorage | https://partner.steamgames.com/doc/features/cloud | done | SD1-F25 |
| SD1-30 | Unity Cloud Save: write locks, player data, client APIs | https://docs.unity.com/en-us/cloud-save/concepts/write-locks | partial | limits from search summary; SD1-F26 |
| SD1-31 | Unity Platform Toolkit 1.0 to 1.2 | https://docs.unity3d.com/Packages/com.unity.platformtoolkit@1.2/manual/index.html | partial | search summary; SD1-F31 |
| SD1-32 | catlikecoding: Persisting Objects, More Game State | https://catlikecoding.com/unity/tutorials/object-management/persisting-objects/ | skipped | teaching material; SD1 Excluded |
| SL2 | Probe SL2: cost of one access to a shared service (scratch Unity 6000.7.1f1 project, Windows x64 non-development IL2CPP Master and CoreCLR players, i7-5930K, 2026-12-25) | <session scratchpad>/sys | done | SL2.md |
| BT2 | Probe BT2: one reactive tree in nine forms, sleep share, blackboard shapes (scratch Unity 6000.7.1f1 project, Windows x64 non-development IL2CPP Master and CoreCLR players, i7-5930K, 2026-12-25; Burst 2.0.0) | <session scratchpad>/sys | done | BT2.md |
| SD2 | Probe SD2: capture, serialize, load, commit, regions, kill tests, file and thread checks, one file on two backends (scratch Unity 6000.7.1f1 project, Windows x64 non-development IL2CPP Master and CoreCLR players, i7-5930K, 2026-12-25; MemoryPack 1.22.0) | <session scratchpad>/sys | done | SD2.md |

## Techniques for common game features

Own simulations, tests and measurements (2026-12-27) with the public pages they rest on.

| ID | Title | URL | Status | Notes |
| --- | --- | --- | --- | --- |
| NET1 | Own simulation and test: prediction clock, changes over a lossy channel, rounded rotations, visibility border, replay with Rigidbody | https://docs.unity3d.com/Packages/com.unity.netcode@6.6/manual/index.html<br>https://gafferongames.com/post/snapshot_compression/ | done | 5 findings |
| PF1 | Own measurement: A* and flow fields on a grid, NavMesh paths, crowds with one goal | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AI.NavMesh.CalculatePath.html | done | 8 findings |
| SAV1 | Own test: scene objects, references, blocks of several systems, slots | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Build.IProcessSceneWithReport.OnProcessScene.html<br>https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ImageConversion.EncodeArrayToJPG.html | done | 10 findings; extends SD2 |
| FX1 | Own measurement: shared Particle Systems, end of an effect, damage numbers, coroutine runner; count over finished effects | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.Emit.html | done | 6 findings |
| SPR1 | Own measurement: glow from coarse mips and baked, smooth pixel art, many effects in one shader, shadows of upright sprites, plants in a side view | none, own measurement | done | 22 findings |
| PCL1 | Own test: planner table with bit facts, clips through the Playables API, log lines from any thread | https://docs.unity3d.com/6000.7/Documentation/Manual/Playables-Graph.html<br>https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Application-logMessageReceivedThreaded.html | done | 20 findings |
| GF1 | Own test: springs, camera shake, one owner of the time scale, rumble and phone haptics, flying icons, lists with rows of different height, lightning | https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineImpulseListener.html<br>https://developer.android.com/develop/ui/views/haptics/haptics-principles<br>https://developer.apple.com/documentation/uikit/uiimpactfeedbackgenerator | done | 40 findings; haptics not run on a phone |
| AUD1 | Own test: sound player with voice pool, clicks, music on the bar, occlusion | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioSource.PlayScheduled.html<br>https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioListener-pause.html | done | 21 findings; mixer rules from the documentation only |
| EDT1 | Own test: conditional fields, type picker, required fields, rebinding, lost devices | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/PropertyAttribute-applyToCollection.html<br>https://docs.unity3d.com/Packages/com.unity.inputsystem@6.7/manual/index.html | done | 13 findings |
