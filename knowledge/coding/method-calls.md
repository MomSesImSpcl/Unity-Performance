# Method calls in hot code: inlining, virtual and interface calls, throw helpers, exceptions

For helpers, operators, strategy objects and interface calls inside loops or other hot paths: when `AggressiveInlining` helps, what `sealed` does, how to make a call direct, where a `throw` belongs. Loop rules: [loops](loops.md).

## Inlining

The cost of calling a small function is mostly not the `call` itself: the call **blocks cross-function optimization** (register allocation, bounds check elimination, and constant propagation all stop at the function boundary; [call cost](../../numbers/method-calls.md#call-cost)). Inlining brings that optimization back only where the compiler then optimizes across the inlined body: see [`Vector3` operators per backend](managed-loops.md#vector3-operators).

```csharp
using System.Runtime.CompilerServices;

[MethodImpl(MethodImplOptions.AggressiveInlining)]   // CoreCLR: a hint, not a command; the JIT still refuses when the body is too large or too branchy (dotnet/runtime#41692); IL2CPP and Mono differ (below)
public static float Sq(float x) => x * x;

[MethodImpl(MethodImplOptions.NoInlining)]           // the reverse: forbid inlining large cold functions so they don't bloat hot ones
static void ThrowHelper() => throw new InvalidOperationException();
```

- **IL2CPP**: `AggressiveInlining` makes il2cpp emit a force-inline copy: a real force on clang targets (Android, iOS, Web), a hint on MSVC (Windows, Xbox: plain C++ `inline`). On Windows x64 (MSVC, Release and Master) the hint mattered only for the larger of two helpers probed: a 20-statement same-file helper inlined with or without it, a 60-statement helper only with it. Plain methods get no marker and are left to the C++ compiler: on Android Release (`-Os`) a plain callee inlines only up to cost 75 (337 at `-O2`), and nothing inlines across generated .cpp files (other assemblies, shared Generics files) without LTO.
- **Mono**: plain callees inline only up to 20 IL bytes; `AggressiveInlining` lifts that, but not for methods with exception handlers, virtual calls, `stackalloc`, or a `throw new` of a non-corlib exception (corlib exceptions built with string arguments do not block it). So give a small helper that a Mono hot loop calls per element the attribute.
- **Burst 2.0.0**: `AggressiveInlining` becomes LLVM `alwaysinline`, plain methods `inlinehint`; force it only for a hot helper whose `call` the Burst Inspector shows in a hot loop, never on large helpers called from many sites (code size).
- **One-`int` wrapper structs**: on Mono a lookup taking a `readonly struct` handle cost 2.8x one taking a bare `int` (6.6-6.8 ns more, not inlined by default), 1.44x with `AggressiveInlining`; equal in IL2CPP Master (Windows x64 players, Release not timed). Mono code (the Editor too) with thousands of such lookups per frame: mark the lookup `AggressiveInlining`. Two-`int` handles not measured.
- **Did it inline?** On CoreCLR, BenchmarkDotNet's DisassemblyDiagnoser shows whether the `call` disappeared; it never shows IL2CPP or Burst code, and its Mono listing ignores Unity's class library and runtime options. For Unity read the IL2CPP-generated C++ and its native disassembly, or the Burst Inspector.

## Math calls that never inline on Mono

Keep these out of Mono hot loops, write your own `AggressiveInlining` helpers, or move the loop to Burst.

- `MathF.*` and float overloads such as `Math.Abs(float)` are icalls behind a ~300-byte managed-to-native wrapper: `Mathf.Abs` about 19 ns, `Mathf.Approximately` about 120 ns per call.
- `Mathf`'s trig wrappers call icalls and `Mathf` has no `AggressiveInlining`.
- Many UnityEngine math methods (`Quaternion.Euler`, `Slerp`, `LookRotation`, `Matrix4x4.inverse`, `TRS`, `Bounds.Contains` and others) are native calls.

Cheaper ones:

- The double `Math.Sqrt`/`Abs`/`Floor` inline on x64; on ARM64 Mono no math call is an intrinsic.
- `Math.Sin` (double) cost about half as much as `MathF.Sin` on Mono; on IL2CPP `MathF.Sin` was the faster one ([numbers](../../numbers/method-calls.md#math-calls-on-mono)).

## Virtual and interface calls

Virtual and interface calls can't be inlined and add an indirect jump. CoreCLR devirtualizes from the receiver's type; Unity 6.6 Mono and IL2CPP keep a virtual call even when the exact type is known (`new C().M()` included; IL2CPP interface calls go through `InterfaceFuncInvoker`). Calls become direct only for non-virtual methods, implicit interface implementations called through the class type and constrained calls on a struct type argument. Burst has no managed virtual calls or managed function pointers: the struct type argument below is its pattern.

In order of strength:

1. **Non-virtual targets**: make the hot method non-virtual, or call an implicit interface implementation through the class type (`sealed class FastPath : IHandler`, called through a `FastPath` variable).
2. **Generics + a constraint instead of an interface parameter**: a value-type argument generates specialized code and the interface call disappears entirely. This is the core pattern of the BCL and high-performance libraries (the "strategy struct"):

   ```csharp
   static int Sum<T>(ReadOnlySpan<int> data, T op) where T : struct, IOp
       => … op.Apply(…) …;   // when T is a struct: zero virtual calls, inlinable, no boxing
   ```

   On IL2CPP this works (AOT specialization) only under Code Generation = OptimizeSpeed (the default), for instantiations known at build time and a generic depth of at most 6. Past that depth a struct type argument silently compiles as fully shared code, with no warning, and each shared level added about 10-15 ns per element ([numbers](../../numbers/method-calls.md#generic-depth), [depth limit](../compiler-runtime/il2cpp-generic-virtual-depth.md)); under OptimizeSize every value-type instantiation shares one body and the constrained call becomes a runtime lookup plus an indirect call.
3. **One type test outside the hot loop**, and a concrete-type branch inside it (manual devirtualization):

   ```csharp
   if (handler is FastPath fp) { for (…) fp.Handle(x); }
   else                        { for (…) handler.Handle(x); }
   ```

   The branch's call is direct only when the method is non-virtual or an implicit interface implementation: if `Handle` overrides a virtual method, Mono and IL2CPP keep the vtable call after the test. It pays only when one receiver type dominates the call site.

What `sealed` does in Unity 6.6:

- It does not make override calls direct on IL2CPP or Mono (Roslyn emits the base method's token and both backends decide from it; MSVC `/LTCG` in Windows Master builds does not devirtualize either).
- It turns an IL2CPP type test against the class into one pointer compare.
- **Arrays of class references**: seal the element class where a hot loop stores references into the array. IL2CPP then emits no store check: about 7x faster per store with Incremental GC off, about 1.3x with it on (the write barrier comes on top). On Mono sealing makes the store check cheaper, not free ([numbers](../../numbers/method-calls.md#stores-into-arrays-of-a-sealed-class)).

## Throw helpers and cold code

**Hoisting the throw path out is the standard move**: write `if (bad) ThrowHelper();` inside the hot function. CoreCLR's JIT almost never inlines a method containing a `throw` (the expanded code is large and inflates the caller), so moving it into a separate cold function lets the hot function inline again (this is the ThrowHelper pattern used throughout the BCL). On Mono and IL2CPP the helper pays only under these conditions:

- **Mono**: an inline `throw new` of a non-corlib exception blocks inlining even with `AggressiveInlining`; without the attribute neither the inline-throw nor the helper form inlines, with it only the helper form can. So use both: the attribute on the hot method and the throw in a helper.
- **IL2CPP**: the inline throw is already a cold block after the return (IL2CPP does no hot/cold splitting). Put the `NoInlining` helper into the same class as the hot method: that shrinks the function. A helper helps only when the C++ compiler sees it never returns (same generated .cpp file, full LTO, or MSVC `/LTCG` in Windows Master builds). One in another assembly makes the calling loop save registers and reload memory each iteration, and Android Master's default ThinLTO does not fix that; in a Windows Release build (no `/GL`) it stays a call in the loop's slow path followed by a second bounds compare ([numbers](../../numbers/method-calls.md#throw-helpers)).
- **Logging and rare branches**: extract their heavy code into `NoInlining` cold functions too: smaller hot-path code means better icache hit rates and easier inlining. On IL2CPP a cold helper that returns does not help the loop: keep rare non-throwing calls out of hot loops.

## Exceptions

- No `throw` as control flow on hot paths: use `TryXxx` methods. A throw caught one frame up cost 5.4-7.4 µs on IL2CPP and 3.5-4.6 µs on Mono, plus about 0.3 and 1.2-1.8 µs per extra frame, so Play Mode overstates deep throws; `int.TryParse` 0.08-0.11 µs (IL2CPP Windows x64 MSVC Release and the Mono x64 player runtime on a loaded machine; other IL2CPP platforms not measured).
- A cached exception saves little and keeps a stale stack trace on IL2CPP.

## Static fields on Mono

- The JIT folds `static readonly` fields of a `beforefieldinit` class (field initializers, no static constructor) as constants, even before the class is initialized (it runs the class constructor at compile time); a class with an explicit static constructor gets an init check instead, which stays inside loops ([static fields in loops](../compiler-runtime/il2cpp-check-stripping.md)). So give a class whose statics a hot loop reads field initializers, not a static constructor.
- Listings from `mono --compile` run no class constructor and show no folding.
