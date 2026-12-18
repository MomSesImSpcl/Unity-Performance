### IL2CPP only: explicit stripping with Il2CppSetOption (Unity's extreme move)

```csharp
using Unity.IL2CPP.CompilerServices;   // requires copying Il2CppSetOptionAttribute.cs from the IL2CPP install directory into the project (the officially documented approach)

[Il2CppSetOption(Option.NullChecks, false)]          // strip automatic null checks
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]   // strip array bounds checks
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public static class HotMath
{
    // Only put hot functions here whose indices and references are already proven safe externally
}
```

**Reach**: only il2cpp's own null and array bounds checks go. Checks in `List<T>` and other library code stay, and so do span checks (`il2cpp_span_get_item` either way; use the array or a pointer). `ArrayBoundsChecks` off made an `int[]` sum 1.26x faster in IL2CPP Master (Windows x64); Mono ignores it.

**Discipline**: apply it only to narrow hotspots (method or class level, never globally); every index and reference inside a stripped method must be guaranteed externally, because going out of bounds now corrupts memory instead of throwing. For numeric heavy lifting, prefer Burst (which brings its own aggressive optimization); Il2CppSetOption is for managed hot paths Burst can't reach.

### Class-init tests, static fields and small lookup tables

- **Class-init tests (IL2CPP)**: `Math.Min`/`Max`/`Abs` call sites get a method prologue plus a `Math` class-init test (`Math.Min` stays a call), and a static method that reads a `static readonly` field gets the prologue and test in the caller and again in the inlined callee, while `const` folds away; `Mathf`, `Vector2`, `Vector3`, `Quaternion` and `Matrix4x4` call sites carry no test. Use `const` for numeric constants in hot IL2CPP code.
- **Static fields in loops**: il2cpp 6000.6.11f1 runs the class-init test and call at most once per method call, but MSVC (Windows x64 Master and Release) reloads the static-fields pointer and the fields on every iteration, and `[Il2CppEagerStaticClassConstruction]` removes only the init test, not the reloads. A 4,096-element loop `s += a[i] * X.A + X.B` in a Windows x64 Master player cost 0.945 ns per element (field initializers or an explicit static constructor), 0.859 ns (eager) and 0.883 ns (fields copied into locals before the loop): copy hot statics into locals. On Mono a class with an explicit static constructor keeps an init check and an init-trampoline call at every access (1.57 against 1.13 ns per element with field initializers, 0.895 ns with locals), so use field initializers there ([Mono `static readonly` folding](inlining-mono-il2cpp.md)).
- **Small lookup tables**: a `static readonly byte[]` table lookup carries a method-metadata test, a class-init test and a null and a bounds check (35 instructions in a Windows x64 IL2CPP Master player, MSVC 14.52); a `static ReadOnlySpan<byte> T => new byte[] { ... }` property has no null or bounds check when the index is provably below the constant length, but a class-init test of its declaring class (here one with a static constructor) plus a metadata test for the data blob, and was still slower; an arithmetic form has no tests. De Bruijn trailing-zero lookup in Windows x64 players, ns per call Mono / IL2CPP Master: array 2.26 / 2.54, span property 13.1 / 3.10, SWAR arithmetic 2.81 / 2.27. So on IL2CPP prefer the arithmetic form (or Burst) for hot bit tricks; on Mono the array table was fastest. Which test costs the span form its time was not isolated; Burst and ARM64 not measured.
