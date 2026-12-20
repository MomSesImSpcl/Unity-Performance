# Runtime guardrails


Runtime guardrails must be confirmed before you start, and not merely down to "IL2CPP or Mono" — confirm down to how the target assembly actually executes: is it in the hot-update assembly list of a hot-update framework (HybridCLR, ILRuntime, xLua) — check the framework's settings asset and the asmdef GUIDs; is it constrained by an AOT generic pre-generation manifest (when a hot-update framework's AOT metadata supplement list is empty, introducing a new value-type generic instantiation crashes on device — even "use an enum as a dictionary key" is out); does the asmdef have `allowUnsafeCode` enabled? Within one build, AOT-compiled assemblies and interpreted assemblies can differ by an order of magnitude in the unit cost of loop iteration and allocation. Miss this layer and every multiplier that follows is wrong.

| Technique | .NET 8+ | Unity IL2CPP | Unity Mono | Hot-update interpreter |
|------|:---:|:---:|:---:|:---:|
| Span / stackalloc / ArrayPool | ✅ | ✅ | ✅ | Constrained by `allowUnsafeCode` |
| AggressiveInlining / sealed devirtualization | ✅ | inlining ✅ (a force on clang, a hint on MSVC: [inlining](inlining.md)); sealed ❌: override calls stay virtual, also under MSVC `/LTCG` ([devirtualization](devirtualization.md)) | inlining ⚠️ (lifts the 20-IL-byte limit, but not for methods with exception handlers, virtual calls, `stackalloc` or a non-corlib `throw new`); sealed ❌ | ❌ no inlining |
| SIMD: hardware intrinsics | ✅ | ❌ | ❌ | ❌ |
| The Unity answer for SIMD: Burst + Unity.Mathematics | — | ✅ | ✅ | — |
| Function pointers `delegate*` (need Allow 'unsafe' Code; managed or explicit `Cdecl`/`Stdcall`/`Thiscall`/`Fastcall`, no extensible conventions; in Burst a managed `delegate*` fails with BC1099 and the job runs managed in the Editor: use `delegate* unmanaged[Cdecl]` or `FunctionPointer<T>`) | ✅ | ✅ (2021.2+) | ✅ | ⚠️ measure it |
| Dynamic codegen (Emit / expression trees) | ✅ | ❌ forbidden under AOT | ✅ | ❌ |
| New value-type generic instantiation | ✅ | ⚠️ needs AOT manifest | ✅ | ❌ crashes without supplemental metadata |

**Class library (Unity 6.6)**: IL2CPP players convert the Mono-based `unityaot-<platform>` library, not the shipped .NET 10 `System.Private.CoreLib` (build response files: Windows x64 at both API levels, Android ARM64; iOS, macOS and Linux not checked). Mono-only assemblies (`Mono.Simd`, Dataflow) referenced through `csc.rsp` at the .NET Framework level fail the IL2CPP build in UnityLinker (`IL1005`, the assembly cannot be resolved), while a Mono player ships and runs them (Windows x64).

**Burst (Unity 6.6)**: in Burst jobs compiled at Unity's C# 9, target-typed `new` and conditional, relational and logical patterns, `init` accessors (with an internal `IsExternalInit`), `nint`/`nuint`, attributes on local functions, extension `GetEnumerator` and nullable value types compiled and gave the managed results; function pointers: see the table (Burst 2.0.0, Editor in batch mode; players not built). Outside Burst, records and `init` with that internal `IsExternalInit` work in Windows x64 Mono and IL2CPP Master players (6000.6.11f1, stripping Minimal).

**Guardrails prevent wrecks; they don't set a ceiling.** The matrix reflects runtime reality as of writing. If you know a newer version has lifted one of these limits, go with your knowledge and cite the version.
