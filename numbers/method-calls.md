# Numbers: inlining, virtual calls, throw helpers

Measurements behind [method calls](../knowledge/coding/method-calls.md), for doubts about a rule. You do not need them to apply it. Each entry names its setup.

## Call cost

- The cost of calling a small function is mostly not the `call` itself (an empty, predicted call and return costs about 3.3 cycles on Haswell and 4.25 on Sandy Bridge to Ivy Bridge in native x86 timings, and those cores keep at most 14-15 calls in flight, so a non-inlined call every 13 or fewer instructions can cap overlap in miss-bound loops; inferred, not measured in Unity) — it's that the call **blocks cross-function optimization** (register allocation, bounds check elimination, and constant propagation all stop at the function boundary).

## Math calls on Mono

- **Math calls that never inline on Mono**: `MathF.*` and float overloads such as `Math.Abs(float)` are icalls behind a ~300-byte managed-to-native wrapper (`Mathf.Abs` about 19 ns on 6000.7.1f1, i7-5930K; `Mathf.Approximately` about 120 ns on the x64 player runtime); `Mathf`'s trig wrappers call icalls and `Mathf` has no `AggressiveInlining`; many UnityEngine math methods (`Quaternion.Euler`, `Slerp`, `LookRotation`, `Matrix4x4.inverse`, `TRS`, `Bounds.Contains` and others) are native calls.
- In Windows x64 players `Math.Sin` cost 15.4 ns per call on Mono against 8.26 ns on IL2CPP and 8.2 ns for `sin` in a native loop (about 7 ns of Mono wrapper), `MathF.Sin` 29.7 ns on Mono against 6.83 ns on IL2CPP.

## Stores into arrays of a sealed class

Test notes on `sealed`:

```csharp
// 1. Non-virtual targets: in Unity 6.6 `sealed` does not make override calls direct on IL2CPP or Mono (Roslyn
//    emits the base method's token and both backends decide from it; MSVC /LTCG in Windows Master builds does
//    not devirtualize either); it turns an IL2CPP type test against the class into one pointer compare, and
//    IL2CPP emits no store check for reference stores into an array of a sealed class: 0.63 against 4.6 ns per
//    store (8.7 ns for a derived instance) with Incremental GC off, 9.5 against 12.7 ns with it on (the write
//    barrier comes on top), in a Windows x64 IL2CPP Master player. On Mono sealing makes the store check
//    cheaper (2.9 against 3.7 ns), not free.
```

## Generic depth

Rule: [virtual and interface calls](../knowledge/coding/method-calls.md#virtual-and-interface-calls).

- IL2CPP specialization limits: past a generic depth of 6 a struct type argument silently compiles as fully shared code, and each shared level added about 10-15 ns per element in a Windows x64 IL2CPP Release player (i7-5930K), with no warning ([depth limit](../knowledge/coding/il2cpp-generics.md#depth-limit)); under OptimizeSize every value-type instantiation shares one body and the constrained call becomes a runtime lookup plus an indirect call.

## Throw helpers

- On IL2CPP the inline throw is already a cold block after the return; a `NoInlining` helper in the same class shrinks the function (25 against 42 ARM64 instructions at `-O2`), but one in another assembly adds register saves and loop reloads (33) unless the build uses full LTO; ThinLTO (Android Master default) does not help.
- Windows x64 (MSVC 14.52): Master (`/LTCG`) gives the cross-assembly helper the same 6-instruction loop as a same-class one (known not to return); Release (no `/GL`) keeps it as a call in the loop's slow path followed by a second bounds compare.

Test notes on a helper in another assembly:

```csharp
//    A NoInlining helper helps only when the C++ compiler sees it never returns (same generated .cpp file,
//    full LTO, or MSVC /LTCG in Windows Master builds). A helper in another assembly makes the calling loop
//    save callee-saved registers and reload memory each iteration (33 against 25 ARM64 instructions at -O2),
//    and Android Master's default ThinLTO does not fix that; in a Windows Release build (no /GL) it stays a
//    call in the loop's slow path with a second bounds compare, while Windows Master gives it the same loop
//    as a same-class helper. Keep rare non-throwing calls out of hot loops.
```
