# Compiler and runtime

Ladder, runtime compatibility, JIT/IL2CPP techniques, unsafe, AOT limits. Open only the topics that match the task.

- [Optimization ladder L0–L5](optimization-ladder.md): which layer first, gains per layer
- [Runtime guardrails](runtime-compatibility.md): technique matrix for .NET, IL2CPP, Mono, hot-update interpreters
- [Unity 6.6 C# baseline](unity66-baseline.md): class library per backend, missing APIs, Burst C# 9
- [Inlining](inlining.md): AggressiveInlining and what blocks it, call cost, Burst
- [Inlining on IL2CPP and Mono](inlining-mono-il2cpp.md): limits, math calls Mono never inlines, `static readonly` folding, throw helpers, wrapper structs
- [`Vector3` operators](vector3-operators.md): per-component and constructor forms on Mono and IL2CPP
- [Devirtualization](devirtualization.md): sealed, generic constraints, concrete types
- [Loop transforms and division](loop-transforms.md): unswitching, unrolling, accumulators, `%` and `/` on Mono and IL2CPP
- [Bounds check elimination](bounds-check-elimination.md): provable loop shapes, Mono and IL2CPP, spans
- [IL2CPP check stripping](il2cpp-check-stripping.md): Il2CppSetOption reach, division, class-init tests, static fields in loops
- [Branch optimization](branch-optimization.md): predictable branches, branchless code, min/max/clamp forms
- [Branch layout](branch-layout.md): hot/cold code, if/else arm order, Burst hints, predictors per core
- [Bit operations](bit-operations.md): `math` bit functions, bitset iteration and lookup tables outside Burst
- [Function pointers and C# 9+ tools](function-pointers.md): delegate*, SkipLocalsInit, ref returns, readonly struct + in
- [P/Invoke and native calls](function-pointers-interop.md): marshaling, `bool` and `char` traps, call cost, Burst `DllImport`
- [unsafe: the last resort (L5)](unsafe.md): entry conditions, MemoryMarshal.Cast, pointer scans, Unsafe toolbox, fixed and C# 9 inline buffers
- [Read-only data and unsafe writes](unsafe-read-only-data.md): `static readonly` and RVA writes per backend
- [AOT prohibitions](aot-prohibitions.md): Reflection.Emit, expression trees, runtime generics, reflection, code size
- [IL2CPP and compile time](il2cpp-compile-time.md): Master, managed stripping, sealed, value-type generics, LTO per target
- [IL2CPP generics and limits](il2cpp-generics-limits.md): generic sharing, fallback, restrictions, check defaults
- [IL2CPP generic virtual calls and depth](il2cpp-generic-virtual-depth.md): per-call lookup, shared code past depth 6, interface code-size growth
