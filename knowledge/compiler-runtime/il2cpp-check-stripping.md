### IL2CPP only: explicit stripping with Il2CppSetOption (Unity's extreme move)

```csharp
using Unity.IL2CPP.CompilerServices;   // requires copying Il2CppSetOptionAttribute.cs from the IL2CPP install directory into the project (the officially documented approach)

[Il2CppSetOption(Option.NullChecks, false)]          // strip automatic null checks
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]   // strip array bounds checks
[Il2CppSetOption(Option.DivideByZeroChecks, false)]  // already off by default: strips nothing (see Division)
public static class HotMath
{
    // Only put hot functions here whose indices and references are already proven safe externally
}
```

**Reach**: only il2cpp's own null and array bounds checks go. Checks in `List<T>` and other library code stay, and so do span checks (`il2cpp_span_get_item` either way; use the array or a pointer). `ArrayBoundsChecks` off made an `int[]` sum 1.26x faster in IL2CPP Master (Windows x64); Mono ignores it. On NDK clang at `-O2` a single-array read loop already loses its checks (the attribute removes one hoisted null test), while a loop that also writes a second array becomes a vectorized copy only with both options off. Il2cpp also null-checks `this` before each call to an inherited member (`transform`, `GetComponent`, base methods); `NullChecks` off should drop it (not built).

**Division**: with divide-by-zero checks off (the default), an integer division by zero or `int.MinValue / -1` is plain C++ division with undefined behaviour, not an exception as on Mono. Burst never checks either, even with safety checks forced on (x64 faults, ARM64 `sdiv` returns 0, and the optimizer deletes a check placed after the division). Check every run-time divisor before dividing.

**Discipline**: apply it only to narrow hotspots (method or class level, never globally); every index and reference inside a stripped method must be guaranteed externally, because going out of bounds now corrupts memory instead of throwing. For numeric heavy lifting, prefer Burst (which brings its own aggressive optimization); Il2CppSetOption is for managed hot paths Burst can't reach.

### Class-init tests and static fields

Small lookup tables per backend: [bit operations](bit-operations.md).

- **Class-init tests (IL2CPP)**: `Math.Min`/`Max`/`Abs` call sites get a method prologue plus a `Math` class-init test (`Math.Min` stays a call), and a static method that reads a `static readonly` field gets the prologue and test in the caller and again in the inlined callee, while `const` folds away; `Mathf`, `Vector2`, `Vector3`, `Quaternion` and `Matrix4x4` call sites carry no test. Use `const` for numeric constants in hot IL2CPP code.
- **Static fields in loops**: il2cpp 6000.6.11f1 runs the class-init test and call at most once per method call, but MSVC (Windows x64 Master and Release) reloads the static-fields pointer and the fields on every iteration, and `[Il2CppEagerStaticClassConstruction]` removes only the init test, not the reloads. A 4,096-element loop `s += a[i] * X.A + X.B` in a Windows x64 Master player cost 0.945 ns per element (field initializers or an explicit static constructor), 0.859 ns (eager) and 0.883 ns (fields copied into locals before the loop): copy hot statics into locals. On Mono a class with an explicit static constructor keeps an init check and an init-trampoline call at every access (1.57 against 1.13 ns per element with field initializers, 0.895 ns with locals), so use field initializers there ([Mono `static readonly` folding](inlining-mono-il2cpp.md)).
