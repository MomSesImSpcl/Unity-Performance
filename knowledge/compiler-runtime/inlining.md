# Compiler-layer techniques: JIT / IL2CPP behavior and how to steer it (including unsafe as a last resort)


Goal: get the compiler to emit optimal machine code for your hotspots. Each technique notes which runtimes it applies to (.NET JIT / Unity IL2CPP / Unity Mono).

## 1. Inlining

The cost of calling a small function is mostly not the `call` itself (an empty, predicted call and return costs about 3.3 cycles on Haswell and 4.25 on Sandy Bridge to Ivy Bridge in native x86 timings, and those cores keep at most 14-15 calls in flight, so a non-inlined call every 13 or fewer instructions can cap overlap in miss-bound loops; inferred, not measured in Unity) — it's that the call **blocks cross-function optimization** (register allocation, bounds check elimination, and constant propagation all stop at the function boundary). Inlining brings that optimization back only where the compiler then optimizes across the inlined body: see [`Vector3` operators per backend](vector3-operators.md).

```csharp
using System.Runtime.CompilerServices;

[MethodImpl(MethodImplOptions.AggressiveInlining)]   // CoreCLR: a hint, not a command; the JIT still refuses when the body is too large or too branchy (dotnet/runtime#41692); IL2CPP and Mono differ (below)
public static float Sq(float x) => x * x;

[MethodImpl(MethodImplOptions.NoInlining)]           // the reverse: forbid inlining large cold functions so they don't bloat hot ones
static void ThrowHelper() => throw new InvalidOperationException();
```

- Applicability: .NET ✅ / IL2CPP: a force on clang targets, a hint on MSVC; plain methods are left to the C++ compiler / Mono ⚠️ weak: plain callees inline only up to 20 IL bytes, the attribute does not lift that for every method, and many math calls never inline. Details per backend: [inlining on IL2CPP and Mono](inlining-mono-il2cpp.md). Burst 2.0.0: `AggressiveInlining` becomes LLVM `alwaysinline`, plain methods `inlinehint`; force it only for a hot helper whose `call` the Burst Inspector shows in a hot loop, never on large helpers called from many sites (code size).
- **Hoisting the throw path out is the standard move**: write `if (bad) ThrowHelper();` inside the hot function. CoreCLR's JIT almost never inlines a method containing a `throw` (the expanded code is large and inflates the caller), so moving it into a separate cold function lets the hot function inline again (this is the ThrowHelper pattern used throughout the BCL). On Mono and IL2CPP the helper pays only under conditions: [throw helpers per backend](inlining-mono-il2cpp.md).
- Verification: on CoreCLR, BenchmarkDotNet's DisassemblyDiagnoser shows whether the `call` disappeared; it never shows IL2CPP or Burst code, and its Mono listing ignores Unity's class library and runtime options. For Unity read the IL2CPP-generated C++ and its native disassembly, or the Burst Inspector.
