# Compiler and runtime

Ladder, runtime matrix, JIT/IL2CPP techniques, unsafe, AOT limits. Open only the topics that match the task.

- [Optimization ladder L0–L5](optimization-ladder.md): layer order, gains per layer
- [Runtime guardrails](runtime-compatibility.md): technique matrix: .NET, IL2CPP, Mono, CoreCLR, hot-update
- [Unity 6.7 C# baseline](unity-baseline.md): class library per backend, missing and added APIs, `EntityId`, Burst C# 9
- [CoreCLR player](coreclr-player.md): experimental desktop backend, GC, pinning
- [CoreCLR player costs](coreclr-player-costs.md): calls, `Vector<T>`, locks, hashing, GC
- [Inlining](inlining.md): AggressiveInlining and what blocks it, call cost, Burst
- [Inlining on IL2CPP and Mono](inlining-mono-il2cpp.md): Mono math calls, `static readonly` folding, throw helpers, wrapper structs
- [`Vector3` operators](vector3-operators.md): per-component and constructor forms on Mono/IL2CPP
- [Devirtualization](devirtualization.md): sealed, generic constraints, concrete types
- [Loop transforms and division](loop-transforms.md): unswitching, unrolling, accumulators, `%` and `/` per backend
- [Bounds check elimination](bounds-check-elimination.md): provable loop shapes, Mono/IL2CPP, spans
- [IL2CPP check stripping](il2cpp-check-stripping.md): Il2CppSetOption, division, class-init tests
- [Branch optimization](branch-optimization.md): predictable branches, branchless code, min/max/clamp
- [Branch layout](branch-layout.md): hot/cold code, arm order, Burst hints, predictors per core
- [Bit operations](bit-operations.md): `math` bit functions, bitsets, lookup tables
- [Function pointers and C# 9+ tools](function-pointers.md): delegate*, SkipLocalsInit, ref returns, readonly struct + in
- [P/Invoke and native calls](function-pointers-interop.md): marshaling, `bool`/`char` traps, Burst `DllImport`
- [unsafe: the last resort (L5)](unsafe.md): MemoryMarshal.Cast, pointer scans, Unsafe toolbox, fixed buffers
- [Read-only data and unsafe writes](unsafe-read-only-data.md): `static readonly` and RVA writes per backend
- [AOT prohibitions](aot-prohibitions.md): Emit, expression trees, runtime generics, reflection, code size
- [IL2CPP and compile time](il2cpp-compile-time.md): Master, value-type generics, LTO per target
- [Managed code stripping](managed-stripping.md): levels, size, linker files
- [IL2CPP generics and limits](il2cpp-generics-limits.md): generic sharing, fallback, check defaults
- [IL2CPP generic virtual calls and depth](il2cpp-generic-virtual-depth.md): per-call lookup, depth 6 limit
