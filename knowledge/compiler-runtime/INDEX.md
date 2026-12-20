# Compiler and runtime

Optimization ladder L0–L5, runtime compatibility, JIT/IL2CPP techniques, unsafe, AOT limits. Open only the topics that match the task.

- [Optimization ladder L0–L5](optimization-ladder.md): which layer to squeeze first and typical gains
- [Runtime guardrails and compatibility matrix](runtime-compatibility.md): .NET vs IL2CPP vs Mono vs hot-update interpreters
- [Inlining](inlining.md): AggressiveInlining and what blocks it, `Vector3` operators per backend
- [Inlining on IL2CPP and Mono](inlining-mono-il2cpp.md): per-backend limits, math calls Mono never inlines, `static readonly` folding, throw helpers, one-`int` wrapper structs
- [Devirtualization](devirtualization.md): sealed, generic constraints, concrete types
- [Loop transforms and division](loop-transforms.md): unswitching, unrolling, accumulators, `%` and `/` in loops on Mono and IL2CPP
- [Bounds check elimination](bounds-check-elimination.md): loop shapes the compiler can prove, spans per backend
- [IL2CPP check stripping](il2cpp-check-stripping.md): Il2CppSetOption, class-init tests, static fields in loops, small lookup tables
- [Branch optimization](branch-optimization.md): predictable branches, branchless code
- [Bit operations](bit-operations.md): `math.lzcnt`, `math.countbits` and bitset iteration outside Burst, `math.tzcnt` against a De Bruijn table
- [Function pointers and C# 9+ tools](function-pointers.md): delegate*, SkipLocalsInit, ref returns, readonly struct + in
- [P/Invoke and native calls](function-pointers-interop.md): marshaling per backend, `bool` and `char` traps, native call cost, Burst `DllImport`
- [unsafe: the last resort (L5)](unsafe.md): entry conditions, MemoryMarshal.Cast, fixed pointer scans, Unsafe toolbox, fixed buffers and C# 9 inline storage
- [Writing read-only data through unsafe code](unsafe-read-only-data.md): `static readonly` and RVA writes per backend
- [AOT prohibitions](aot-prohibitions.md): Reflection.Emit, expression trees, runtime generics, reflection cost, generic code size
- [IL2CPP and compile time settings](il2cpp-compile-time.md): Master configuration, managed stripping, sealed, value-type generics
- [IL2CPP generics and limits](il2cpp-generics-limits.md): generic sharing, fallback, restrictions, check defaults
- [IL2CPP generic virtual methods and depth limit](il2cpp-generic-virtual-depth.md): per-call lookup, shared code past 6 nesting levels, interface code-size growth
