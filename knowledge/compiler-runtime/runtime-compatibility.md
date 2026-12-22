# Runtime guardrails


Runtime guardrails must be confirmed before you start, and not merely down to "IL2CPP or Mono" — confirm down to how the target assembly actually executes: is it in the hot-update assembly list of a hot-update framework (HybridCLR, ILRuntime; xLua is a Lua binding whose hotfix mode replaces injected C# method bodies with Lua functions) — check the framework's settings asset and the asmdef GUIDs; is it constrained by an AOT generic pre-generation manifest (when a hot-update framework's AOT metadata supplement list is empty, introducing a new value-type generic instantiation crashes on device — even "use an enum as a dictionary key" is out); does the asmdef have `allowUnsafeCode` enabled? Within one build, AOT-compiled assemblies and interpreted assemblies can differ by an order of magnitude in the unit cost of loop iteration and allocation. Miss this layer and every multiplier that follows is wrong.

| Technique | .NET 8+ | Unity IL2CPP | Unity Mono | Hot-update interpreter | [Unity CoreCLR](coreclr-player.md) (experimental; Windows, macOS Arm64, Linux x64) |
|------|:---:|:---:|:---:|:---:|:---:|
| Span / stackalloc / ArrayPool | ✅ | ✅ | ✅ | pointer `stackalloc` needs `allowUnsafeCode`; `Span<T>` and `stackalloc` into a span are safe code (C# 7.2+) | ✅ |
| AggressiveInlining / sealed devirtualization | ✅ | inlining ✅ (a force on clang, a hint on MSVC: [inlining](inlining.md)); sealed ❌: override calls stay virtual, also under MSVC `/LTCG` ([devirtualization](devirtualization.md)) | inlining ⚠️ (lifts the 20-IL-byte limit, but not for methods with exception handlers, virtual calls, `stackalloc` or a non-corlib `throw new`); sealed ❌ | ❌ no inlining | unmeasured |
| SIMD: .NET hardware intrinsics (`System.Runtime.Intrinsics`, not in .NET Standard 2.1); Burst's `Unity.Burst.Intrinsics` compile under Mono and IL2CPP but accelerate only in Burst (outside it every `IsXxxSupported` is false, x86 intrinsics run slow C# reference code, Neon ones throw) | ✅ | ❌ | ❌ | ❌ | ❌ |
| The Unity answer for SIMD: Burst + Unity.Mathematics | — | ✅ | ✅ | — | ✅ |
| Function pointers `delegate*` (need Allow 'unsafe' Code; managed or explicit `Cdecl`/`Stdcall`/`Thiscall`/`Fastcall`, no extensible conventions; in Burst a managed `delegate*` fails with BC1099 and the job runs managed in the Editor: use `delegate* unmanaged[Cdecl]` or `FunctionPointer<T>`) | ✅ | ✅ (2021.2+) | ✅ | ⚠️ measure it | unmeasured |
| Dynamic codegen (Emit / expression trees) | ✅ | ⚠️ Emit compiles but throws `PlatformNotSupportedException`; `Expression.Compile` runs on the slow interpreter ([AOT](aot-prohibitions.md)) | ✅ where the target has Mono (not Android ARM64) | ❌ | ✅ (Manual) |
| New value-type generic instantiation | ✅ | ⚠️ runs on the slower fully shared fallback unless the instantiation is visible at build time (never-called code naming it) | ✅ | ❌ crashes without supplemental metadata | unmeasured |
| `UnsafeUtility.PinGCObjectAndGetAddress` / `PinGCArrayAndGetDataAddress` (`[Obsolete]` in 6.7: pin a `GCHandle`) | — | ⚠️ obsolete | ⚠️ obsolete | — | ❌ throws |

Class library, Burst C# support and APIs missing in Unity 6.7: [Unity 6.7 baseline](unity-baseline.md).

**Guardrails prevent wrecks; they don't set a ceiling.** IL2CPP and Mono cells were measured on 6000.6.11f1; the CoreCLR column follows the Unity 6.7 Manual and player assemblies. Where a newer version may have lifted a limit, verify and cite that version before relying on it.
