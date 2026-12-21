## Unity 6.6 C# and class-library baseline

Technique matrix per runtime: [runtime guardrails](runtime-compatibility.md).

**Baseline**: C# 9 and API Compatibility Level .NET Standard 2.1 or .NET Framework, over a Mono-based class library on both backends (below). Unlike .NET: `CollectionsMarshal` is missing; `Vector<T>` compiles but is not accelerated on Mono or IL2CPP ([SIMD](../span-simd-concurrency/simd.md)); covariant return types fail with CS8830; the Manual lists `[SkipLocalsInit]` as unsupported, but a self-declared attribute works on IL2CPP and Mono x64 ([function pointers](function-pointers.md)); records and `init` need an internal `IsExternalInit` (below).

**Class library (Unity 6.6)**: IL2CPP players convert the Mono-based `unityaot-<platform>` library, not the shipped .NET 10 `System.Private.CoreLib` (build response files: Windows x64 at both API levels, Android ARM64; iOS, macOS and Linux not checked). Mono-only assemblies (`Mono.Simd`, Dataflow) referenced through `csc.rsp` at the .NET Framework level fail the IL2CPP build in UnityLinker (`IL1005`, the assembly cannot be resolved), while a Mono player ships and runs them (Windows x64).

**Burst (Unity 6.6)**: in Burst jobs compiled at Unity's C# 9, target-typed `new` and conditional, relational and logical patterns, `init` accessors (with an internal `IsExternalInit`), `nint`/`nuint`, attributes on local functions, extension `GetEnumerator` and nullable value types compiled and gave the managed results; function pointers: see the table (Burst 2.0.0, Editor in batch mode; players not built). Outside Burst, records and `init` with that internal `IsExternalInit` work in Windows x64 Mono and IL2CPP Master players (6000.6.11f1, stripping Minimal).
