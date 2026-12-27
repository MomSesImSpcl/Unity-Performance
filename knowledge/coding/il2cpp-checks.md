# IL2CPP checks: `Il2CppSetOption`, division by zero, class-init tests, static fields

For hot managed code on IL2CPP that Burst cannot take: removing null and array bounds checks, and what integer division, `static readonly` fields and `Math` calls cost or skip.

## Remove null and bounds checks with `Il2CppSetOption`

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

- **Discipline**: apply it only to narrow hotspots (method or class level, never globally); every index and reference inside a stripped method must be guaranteed externally, because going out of bounds now corrupts memory instead of throwing. Never on a method that reads network messages or foreign files before their values are checked ([security before speed](project-conventions.md#security-before-speed)). For numeric heavy lifting, prefer Burst (which brings its own aggressive optimization); Il2CppSetOption is for managed hot paths Burst can't reach.
- **Reach**: only il2cpp's own null and array bounds checks go. Checks in `List<T>` and other library code stay, and so do span checks (`il2cpp_span_get_item` either way; use the array or a pointer). `ArrayBoundsChecks` off made an `int[]` sum 1.26x faster in IL2CPP Master (Windows x64); Mono ignores it. On NDK clang at `-O2` a single-array read loop already loses its checks (the attribute removes one hoisted null test), while a loop that also writes a second array becomes a vectorized copy only with both options off. Il2cpp also null-checks `this` before each call to an inherited member (`transform`, `GetComponent`, base methods); `NullChecks` off should drop it (not built).
- **Il2CppSetOption defaults**: NullChecks and ArrayBoundsChecks default enabled and the manual recommends keeping them; DivideByZeroChecks defaults disabled (enabling adds cost). Scope is assembly, type, method or property (accessors too); the most local scope wins.

## Division by zero

**Division**: with divide-by-zero checks off (the default), an integer division by zero or `int.MinValue / -1` is plain C++ division with undefined behaviour, not an exception as on Mono. Burst never checks either, even with safety checks forced on (x64 faults, ARM64 `sdiv` returns 0, and the optimizer deletes a check placed after the division). Check every run-time divisor before dividing.

## Class-init tests and static fields

- **Class-init tests (IL2CPP)**: `Math.Min`/`Max`/`Abs` call sites get a method prologue plus a `Math` class-init test (`Math.Min` stays a call), and a static method that reads a `static readonly` field gets the prologue and test in the caller and again in the inlined callee, while `const` folds away; `Mathf`, `Vector2`, `Vector3`, `Quaternion` and `Matrix4x4` call sites carry no test. Use `const` for numeric constants in hot IL2CPP code.
- **Static fields in loops**: il2cpp 6000.6.11f1 runs the class-init test and call at most once per method call, but MSVC (Windows x64 Master and Release) reloads the static-fields pointer and the fields on every iteration, and `[Il2CppEagerStaticClassConstruction]` removes only the init test, not the reloads. So copy hot statics into locals before the loop: in a Windows x64 Master player a loop that reads two of them took about 7% less time. With `[Il2CppEagerStaticClassConstruction]` and no locals it took about 9% less ([numbers](../../numbers/il2cpp.md#static-fields-in-loops)).
- **On Mono** a class with an explicit static constructor keeps an init check and an init-trampoline call at every access (the same loop ran about 1.4x slower than with field initializers, and fastest with locals), so use field initializers there ([Mono `static readonly` folding](method-calls.md#static-fields-on-mono)).

Source: https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/scripting-backends/il2cpp/il2cpp-runtime-checks
