# Compiler-layer techniques: JIT / IL2CPP behavior and how to steer it (including unsafe as a last resort)


Goal: get the compiler to emit optimal machine code for your hotspots. Each technique notes which runtimes it applies to (.NET JIT / Unity IL2CPP / Unity Mono).

## 1. Inlining

The cost of calling a small function isn't the `call` itself — it's that the call **blocks cross-function optimization** (register allocation, bounds check elimination, and constant propagation all stop at the function boundary).

```csharp
using System.Runtime.CompilerServices;

[MethodImpl(MethodImplOptions.AggressiveInlining)]   // a hint, not a command; the JIT still refuses when the body is too large or too branchy (dotnet/runtime#41692)
public static float Sq(float x) => x * x;

[MethodImpl(MethodImplOptions.NoInlining)]           // the reverse: forbid inlining large cold functions so they don't bloat hot ones
static void ThrowHelper() => throw new InvalidOperationException();
```

- Applicability: .NET ✅ / IL2CPP ✅ (translated to a C++ inline hint, usually more aggressive) / Mono ⚠️ weak.
- **Hoisting the throw path out is the standard move**: write `if (bad) ThrowHelper();` inside the hot function. The JIT almost never inlines a method containing a `throw` (the expanded code is large and inflates the caller), so moving it into a separate cold function lets the hot function inline again (this is the ThrowHelper pattern used throughout the BCL).
- Verification: use BenchmarkDotNet's DisassemblyDiagnoser to see whether the `call` disappeared.
