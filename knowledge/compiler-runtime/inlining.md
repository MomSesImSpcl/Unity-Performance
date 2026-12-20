# Compiler-layer techniques: JIT / IL2CPP behavior and how to steer it (including unsafe as a last resort)


Goal: get the compiler to emit optimal machine code for your hotspots. Each technique notes which runtimes it applies to (.NET JIT / Unity IL2CPP / Unity Mono).

## 1. Inlining

The cost of calling a small function isn't the `call` itself — it's that the call **blocks cross-function optimization** (register allocation, bounds check elimination, and constant propagation all stop at the function boundary). Inlining brings that optimization back only where the compiler then optimizes across the inlined body: see `Vector3` operators per backend below.

```csharp
using System.Runtime.CompilerServices;

[MethodImpl(MethodImplOptions.AggressiveInlining)]   // CoreCLR: a hint, not a command; the JIT still refuses when the body is too large or too branchy (dotnet/runtime#41692); IL2CPP and Mono differ (below)
public static float Sq(float x) => x * x;

[MethodImpl(MethodImplOptions.NoInlining)]           // the reverse: forbid inlining large cold functions so they don't bloat hot ones
static void ThrowHelper() => throw new InvalidOperationException();
```

- Applicability: .NET ✅ / IL2CPP: a force on clang targets, a hint on MSVC; plain methods are left to the C++ compiler / Mono ⚠️ weak: plain callees inline only up to 20 IL bytes, the attribute does not lift that for every method, and many math calls never inline. Details per backend: [inlining on IL2CPP and Mono](inlining-mono-il2cpp.md).
- **Hoisting the throw path out is the standard move**: write `if (bad) ThrowHelper();` inside the hot function. CoreCLR's JIT almost never inlines a method containing a `throw` (the expanded code is large and inflates the caller), so moving it into a separate cold function lets the hot function inline again (this is the ThrowHelper pattern used throughout the BCL). On Mono and IL2CPP the helper pays only under conditions: [throw helpers per backend](inlining-mono-il2cpp.md).
- **`Vector3` operators per backend**: Unity's Mono inlines the `AggressiveInlining` operators but keeps the struct temporaries the inliner creates, so per-component writes (`b[i].x = a[i].x * 5f;` ...) were 1.6x (one multiply) and 2.6x (a chain) faster than the operators in a Windows x64 Mono player (i7-5930K). il2cpp copies the operators into the caller's generated C++ as force-inline functions, so IL2CPP Master and Release both inline them and MSVC removes the temporaries; there per-component writes into a preallocated array were 8-22% slower than the operators (each `a[i].x` indexes the array again: 6 bounds checks per element against 2), and `var v = a[i]; b[i] = new Vector3(v.x * 5f, v.y * 5f, v.z * 5f);` was 1.3-1.5x faster than the operators (Windows x64 IL2CPP Master and Release players, i7-5930K). Hand-expand only measured Mono hot loops, or move them to Burst with `float3`; for code that runs on both backends the constructor from a local copy was the only form not slower than the operators on either, except a single multiply on Mono (4% slower). Expanding a chain into one expression changed the last bits of 7,712 of 50,000 results on Mono.
- Verification: on CoreCLR, BenchmarkDotNet's DisassemblyDiagnoser shows whether the `call` disappeared; it never shows IL2CPP or Burst code, and its Mono listing ignores Unity's class library and runtime options. For Unity read the IL2CPP-generated C++ and its native disassembly, or the Burst Inspector.
