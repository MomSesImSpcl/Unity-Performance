# End-of-run bug report drafts

Status: drafts for Mark's review. Nothing here has been posted or filed. Unity reports go through Mark's own Unity Bug Reporter sign-in; GitHub reports are posted only after his yes. Each draft uses only facts from the cited findings; anything the findings leave open is written as open.

Shared environment unless a report says otherwise: Unity 6000.6.11f1 (Windows Editor), Burst 2.0.0 (built into the Editor; `com.unity.burst` is a shim that forwards to the engine module), Windows 10 19045 x64, Intel Core i7-5930K (Haswell-E, AVX2, no AVX-512). `<project>` stands for the repro project folder.

Duplicate checks (2026-12-20, read-only): Unity Issue Tracker search page (`https://issuetracker.unity.com/?q=...`, default filters, non-essential cookies rejected, not signed in); GitHub with `gh search issues` / `gh search prs`. Queries and matches are listed per report.

Repro projects: per Mark (2026-12-20), every Unity report gets its own isolated Unity project that contains only the code for that one bug; a separate agent builds and verifies them. Each Unity draft lists what that project needs under "Repro project". None of these projects has been built yet.

## 1. Burst ARMV9A: Neon AES intrinsics stop the compiler with "Cannot select: intrinsic %llvm.aarch64.crypto.aese"

- Where to file: Unity Bug Reporter, area Burst.
- Title: Burst 2.0.0 internal compiler error "Cannot select: intrinsic %llvm.aarch64.crypto.aese" for `vaeseq_u8` under `IsNeonCryptoSupported` on the ARMV9A target
- Versions: Unity 6000.6.11f1, Burst 2.0.0; target ARMV9A (Android, marked experimental in the Manual); compared with ARMV8A_AARCH64_HALFFP.
- Host: compile only, `bcl.exe` from the 6000.6.11f1 Windows Editor install (`Editor/Data/Tools/Burst/Client/bcl/bcl.exe`); the finding does not record the CPU (not relevant to a compile-only check).
- Findings: G14-F03 (with G14-F02, B06-F02 for the property values); merged rule SIMD-08.
- Existing reports: Unity Issue Tracker "ARMV9A" and "crypto.aese": 0 results; "Burst internal compiler error": 10 results, none about crypto intrinsics or ARMV9A (closest: an open Burst issue about `Arm.Neon.vsetq_lane_u32` "Invalid insertelement operands" on Android ARM64, a different intrinsic and error). No match.

### Steps (as probed)

1. Compile a `[BurstCompile]` static method that calls `Arm.Neon.vaeseq_u8` inside `if (Arm.Neon.IsNeonCryptoSupported)` with Burst 2.0.0 for target ARMV9A (`bcl.exe --platform=Android --target=ARMV9A`).
2. Compile the same method for ARMV8A_AARCH64_HALFFP.

### Repro code

The G14 probe's own source is not in the kept scratch folders; this restates the probed call (C# 9, unsafe):

```csharp
using Unity.Burst;
using Unity.Burst.Intrinsics;
using static Unity.Burst.Intrinsics.Arm;

[BurstCompile]
public static unsafe class AesRepro
{
    [BurstCompile]
    public static void Aese(v128* data, v128* key, v128* result)
    {
        if (Neon.IsNeonCryptoSupported)
            *result = Neon.vaeseq_u8(*data, *key);
    }
}
```

### Expected vs actual

- Expected: on ARMV9A, where `IsNeonCryptoSupported` folds to constant true (B06-F02), the call compiles to `aese` as it does on ARMV8A_AARCH64_HALFFP; or, if ARMV9A does not provide AES, `IsNeonCryptoSupported` is false there and the branch folds away.
- Actual (ARMV9A): "Burst internal compiler error: ... Cannot select: intrinsic %llvm.aarch64.crypto.aese". ARMV8A_AARCH64_HALFFP: compiles.
- Finding's mechanism note (not confirmed in Burst's source): in LLVM's AArch64 feature model Armv9-A does not include the optional AES/SHA crypto features, while Burst's ARMV9A target (the Manual: ARMV8A_HALFFP plus SVE2) reports crypto as supported to C#.

### Workaround

Do not tick ARMV9A in Burst AOT Settings for a project that calls the Neon AES intrinsics; keep ARMV8A_AARCH64_HALFFP as the highest Android Arm64 target.

### Repro project

- Scripts: `Assets/AesRepro.cs` with the code above (an asmdef is not needed if "Allow unsafe code" is on in Player settings; or `Assets/AesRepro.asmdef` with `"allowUnsafeCode": true`).
- Packages: none beyond a fresh 6000.6.11f1 project (Burst 2.0.0 is built in).
- Settings that differ from a fresh project: Player > Allow unsafe code on (if no asmdef). For a player build: Android platform, Arm64 architecture, Burst AOT Settings (Android) with ARMV9A ticked.
- Steps: open Jobs > Burst > Open Inspector, select `AesRepro.Aese`, pick target ARMV9A, read the output and the Console; then pick ARMV8A_AARCH64_HALFFP. Optionally build the Android player with ARMV9A ticked.
- Check: ARMV9A shows the "Cannot select: intrinsic %llvm.aarch64.crypto.aese" error; HALFFP shows `aese` in the listing.

### Open

- G14-F03 ran only through standalone `bcl.exe`. Whether the Burst Inspector and the Android player build report the same error, and whether the build fails or the method falls back, was not tested.
- Other Burst versions not tested; SHA intrinsics on ARMV9A not tested.

## 2. Burst: negated 0/1 compare inside a binary operator fails LLVM module verification

- Where to file: Unity Bug Reporter, area Burst.
- Title: Burst 2.0.0 internal compiler error "Both operands to a binary operator are not of the same type!" for `-(a < b ? 1 : 0) & x`; player build fails, Editor silently runs the job as managed code
- Versions: Unity 6000.6.11f1, Burst 2.0.0; Windows x64 Mono player build and Editor (Burst JIT); first seen with standalone `bcl.exe` (targets X64_SSE2, X64_SSE4, AVX2, ARMV8A_AARCH64; C# 9 compiled by the Editor's Roslyn 4.10).
- Findings: I15-F08 (bcl, minimal variants), V23-F15 (player build and Editor); merged rule BURST-30.
- Existing reports: Unity Issue Tracker "Both operands to a binary operator are not of the same type": 0 results; "Burst internal compiler error": no match (see report 1). No match.

### Steps

1. Put the job below in a runtime assembly and run it once in the Editor (Burst enabled), then build a Windows x64 Mono player.

### Repro code

From the V23 probe (V23-F15), with the probe's managed-code flag kept:

```csharp
using Unity.Burst;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

public static class M23
{
    [BurstDiscard] public static void Managed(ref bool m) => m = true;
}

[BurstCompile]
public unsafe struct MaskJob : IJob
{
    public int A, B, X; [NativeDisableUnsafePtrRestriction] public long* O;
    public void Execute() { int m = -(A < B ? 1 : 0) & X; bool mg = false; M23.Managed(ref mg); O[0] = m; O[1] = mg ? 1 : 0; }
}
```

Run in the V23 probe as `new MaskJob { A = 1, B = 2, X = 0x55, O = O }.Run();` with `O` a `long*` to at least two elements.

### Expected vs actual

- Expected: the job compiles with Burst; `m` = 85 (`0x55`).
- Actual, Windows x64 Mono player build: `Burst internal compiler error: Burst.Compiler.IL.CompilerException: Error while verifying module: Both operands to a binary operator are not of the same type!` and the build fails (`BUILDRESULT Failed` in the build script's log).
- Actual, Editor (batch mode): the same error in the Editor log; the job ran as managed code (`O[1]` = 1) and returned 85, the correct value. An error-free job compiled in the same batch also ran as managed code (V23-F06).
- Actual, `bcl.exe` (I15-F08): LLVM module verification reports an `and` between an i32 and an i1. It fails for `<`, `>`, `==` on int and for unsigned compares, with `and`, `add` and `xor` consuming the negated value. Roslyn compiles `cond ? 1 : 0` to a bare compare (`clt`, `cgt`, `ceq`, `clt.un`, `cgt.un`), so the IL is compare, `neg`, binary operator.
- Shapes that compiled (I15-F08): returning the negated value directly, `0 - c`, `cond ? -1 : 0`, using the 0-or-1 value without negation, and storing the 0-or-1 value in a local first (IL `stloc`/`ldloc`).

### Workaround

Write `cond ? -1 : 0`, or store the 0-or-1 value in a local before negating it.

### Repro project

- Scripts: `Assets/Repro/MaskRepro.cs` with `M23` and `MaskJob` above plus a runner, `Assets/Repro/Repro.asmdef` (`"allowUnsafeCode": true`):

```csharp
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class MaskRunner : MonoBehaviour
{
    unsafe void Start()
    {
        var o = (long*)UnsafeUtility.Malloc(16, 8, Allocator.Persistent);
        new MaskJob { A = 1, B = 2, X = 0x55, O = o }.Run();
        Debug.Log($"MaskJob m={o[0]} ranManaged={o[1] == 1}");
        UnsafeUtility.Free(o, Allocator.Persistent);
    }
}
```

- Packages: Burst 2.0.0 (built in). The V23 probe project also had `com.unity.collections` 6.6.0 and `com.unity.mathematics` 1.4.0; this job does not use them.
- Settings that differ from a fresh project: none, apart from one scene in Build Settings with a GameObject holding `MaskRunner`.
- Steps: (a) enter Play mode; (b) build a Windows x64 Mono player (non-development).
- Check: (a) the Console/Editor log shows the Burst internal compiler error above and the runner logs `m=85 ranManaged=True`; (b) the build fails with the same error. Expected without the bug: `ranManaged=False` and a successful build.

### Open

- The V23 player build used the probe's `V23_MASK` scripting define to include this job; the isolated project should include it unconditionally.
- IL2CPP player build not tried (V23-F15 built Mono); other Burst versions not tested. Why the compare's boolean type survives `neg` was not confirmed in Burst's source.

## 3. IL2CPP internal error on `Unsafe.Unbox<T>` with a generic T

- Where to file: Unity Bug Reporter, area IL2CPP.
- Title: IL2CPP player build fails with "IL2CPP Internal Error: Attempt to access method info data on ... when no method info would be passed in" for `Unsafe.Unbox<T>` inside any generic method or generic type
- Versions: Unity 6000.6.11f1, il2cpp.exe of that Editor; IL2CPP Release (per V17-F04 the conversion step does not depend on Master or Release; Master not built), Windows x64, managed stripping Minimal, API compatibility .NET Standard; Mono player runs every form.
- Findings: J09-F10 (CommunityToolkit.HighPerformance 8.4.2 `Box<T>.GetReference`), J09-F17 (generic method), V17-F04 (generic class and struct parameters, unused member of a used generic type).
- Existing reports: Unity Issue Tracker "Unsafe.Unbox": 0 results; "Attempt to access method info data": 1 result (an open IL2CPP issue about "fatal error C1001" with Visual Studio 2026, unrelated). No match.

### Steps

1. Add the code below to a project, scripting backend IL2CPP, Windows x64.
2. Build the player.

### Repro code

The smallest form (J09-F17, V17-F04 control):

```csharp
using System.Runtime.CompilerServices;
using UnityEngine;

public class UnboxRepro : MonoBehaviour
{
    static ref T UnboxM<T>(object o) where T : struct => ref Unsafe.Unbox<T>(o);

    void Start()
    {
        object m = 41; UnboxM<int>(m)++;
        Debug.Log($"unbox method int={(int)m}");
    }
}
```

Other forms that fail the same way (V17-F04, each built alone):

```csharp
public sealed class UBoxC<T> where T : struct
{
    public readonly object Box;
    public UBoxC(T v) { Box = v; }
    public static ref T Get(object o) => ref System.Runtime.CompilerServices.Unsafe.Unbox<T>(o);
    public ref T Ref => ref System.Runtime.CompilerServices.Unsafe.Unbox<T>(Box);
}
public struct UBoxS<T> where T : struct { public static ref T Get(object o) => ref System.Runtime.CompilerServices.Unsafe.Unbox<T>(o); }
public sealed class UBoxI<T> where T : struct { public readonly object Box; public UBoxI(T v) { Box = v; } public ref T Ref => ref System.Runtime.CompilerServices.Unsafe.Unbox<T>(Box); }

// callers, one per build:
// object o = 41; UBoxC<int>.Get(o)++;
// var b = new UBoxC<float>(1.5f); b.Ref += 1f;   // fails on UBoxC<System.Single>::Get, which this build never calls
// object d = 2.0; UBoxS<double>.Get(d) *= 3.0;
// var bi = new UBoxI<float>(1.5f); bi.Ref += 1f;
```

### Expected vs actual

- Expected: the build succeeds and the player prints 42, as Mono does (Mono: 41 becomes 42, 1.5 becomes 2.5, 2 becomes 6).
- Actual: the build fails about 13-18 s into `BuildPlayer`, in il2cpp conversion (exit code `0xFFFFFFFF` for the `IL2CPP_CodeGen` step), with:

```
Error: IL2CPP error for method 'T& Probe::UnboxM(System.Object)' in assembly '<project>\Library\Bee\artifacts\WinPlayerBuildProgram\ManagedStripped\Probe.dll'
System.InvalidOperationException: IL2CPP Internal Error: Attempt to access method info data on T& Probe::UnboxM<System.Int32>(System.Object) for T with Method when no method info would be passed in
   at Unity.IL2CPP.SharedRuntimeMetadataAccess.AssertMissedHiddenMethodInfoCollection(MemberReference, GenericContextUsage) + 0x1fc
   at Unity.IL2CPP.SharedRuntimeMetadataAccess.GetRGCTXAccess(TypeReference, MethodReference) + 0x8c
   at Unity.IL2CPP.SharedRuntimeMetadataAccess.RetrieveType(TypeReference, MethodReference, Func`1, Func`2, Func`2, RuntimeGenericContextInfo, GenericSharingAnalysisResults) + 0x27
   at Unity.IL2CPP.SharedRuntimeMetadataAccess.TypeInfoFor(TypeReference, TypeDataRequired) + 0x10a
   at Unity.IL2CPP.IntrinsicRemap.GetUnsafeUnboxArguments(IGeneratedMethodCodeWriter, IntrinsicRemap.IntrinsicCall, ResolvedMethodInfo, MethodReference, RuntimeMetadataSupport) + 0xbf
```

  (`Probe` was the probe's class name.) For a class or struct type parameter the message ends "for T with Type when no method info would be passed in", naming e.g. ``Probe/UBoxC`1<System.Int32>::Get(System.Object)``.
- A concrete `Unsafe.Unbox<int>(object)` converts and runs (J09-F10). A library that wraps `Unsafe.Unbox` generically breaks the build as soon as the type is instantiated: CommunityToolkit.HighPerformance 8.4.2 `Box<int> b = 41; b.GetReference()++;` fails with the same error on ``T& CommunityToolkit.HighPerformance.BoxExtensions::GetReference<System.Int32>(...)`` (J09-F10).

### Workaround

In code that must build with IL2CPP, call `Unsafe.Unbox<T>` only with a concrete value type, in no generic method and in no member of a generic class or struct; otherwise unbox with a `(T)obj` cast (a copy) or keep the value in a class field.

### Repro project

- Scripts: `Assets/UnboxRepro.cs` with the `UnboxRepro` MonoBehaviour above (no asmdef needed; `System.Runtime.CompilerServices.Unsafe` is in the 6.6 BCL extensions).
- Packages: none beyond a fresh 6000.6.11f1 project.
- Settings that differ from a fresh project: Player > Scripting Backend IL2CPP (Windows x64), C++ Compiler Configuration Release, managed stripping Minimal; one scene in Build Settings with a GameObject holding `UnboxRepro`.
- Steps: build a Windows x64 player (non-development). Control: switch to Mono, build and run; the player log prints `unbox method int=42`.
- Check: the IL2CPP build fails with the internal error above.

### Open

- Other Unity versions not checked; Master configuration not built; platforms other than Windows x64 not built for this repro.
- The converter's source was not read; the RGCTX explanation is inferred from the error text and stack.

## 4. Test Framework: every test player is built with the Checked variant and explicit null checks, and nothing in the run output says so

- Where to file: Unity Bug Reporter, package Test Framework (`com.unity.test-framework` 1.8.0); the run-info part concerns Performance Testing (`com.unity.test-framework.performance` 6.6.0).
- Title: Test Framework 1.8.0 builds every test player with the Checked managed code variant and explicit null checks, overriding the project's Release variant, while the run info reports only "Development": false
- Versions: Unity 6000.6.11f1, Test Framework 1.8.0 (Editor built-in), Performance Testing 6.6.0; Windows x64 players, Mono and IL2CPP Master; batch mode `-runTests -testPlatform StandaloneWindows64`.
- Findings: V19-F05 (step 2 and step 5); related V11-F01, O02-F09, O02-F10, Z001-F01.
- Existing reports: Unity Issue Tracker "test player explicit null checks": 0 results; "Managed Code Variant": 7 results, none about the Test Framework. No match.

### Steps

1. Set the project's managed code variant to Release (`PlayerSettings.SetManagedCodeVariant(NamedBuildTarget.Standalone, ManagedCodeVariant.Release)`) and keep explicit null checks off.
2. Add a play-mode test that logs which build symbols the player was compiled with, and an `ITestPlayerBuildModifier` that clears `Development`, `ConnectToHost` and `AutoRunPlayer` (a non-development test player).
3. Run `Unity.exe -batchmode -projectPath <project> -runTests -testPlatform StandaloneWindows64`, then start the built player.

### Expected vs actual

- Expected: the test player uses the project's Release variant (no variant symbols), or the override is reported in the run output.
- Actual: Test Framework 1.8.0's `PlayerLauncherContextSettings` calls `PlayerSettings.SetManagedCodeVariant(target, ManagedCodeVariant.Checked)` (source comment: "Test players should have checks enabled so assertions fire") and sets `EditorUserBuildSettings.explicitNullChecks = true` for every test player, restoring both afterwards. The non-development players built from the Release-variant project logged `isDebugBuild=False defines=[ENABLE_PROFILER UNITY_INCLUDE_INSTRUMENTATION UNITY_ENABLE_CHECKS]` (Mono and IL2CPP Master). The Performance Testing run info (`##performancetestruninfo2:` in the player's NUnit XML) carried `"Development":false` and no managed code variant, IL2CPP code generation, C++ compiler configuration, explicit null checks, stripping level or Burst settings.
- Setting `PlayerSettings.SetManagedCodeVariant(NamedBuildTarget.Standalone, ManagedCodeVariant.Release)` and `explicitNullChecks = false` inside `ModifyOptions` produced players with `defines=[]`; the launcher's cleanup still restored the project's values.
- Consequence seen in V19-F05: in Checked non-development players `Is.Not.AllocatingGCMemory()` passed an allocating canary, and `.GC()` failed its test with `[Assert] GC.Alloc ProfilerRecorder must be valid for the GC measurements`.

### Workaround

In an `ITestPlayerBuildModifier.ModifyOptions`, set the managed code variant back to Release and `EditorUserBuildSettings.explicitNullChecks = false`; record the build settings from the build script (for example a `StreamingAssets` JSON), not from the run info.

### Repro project

- Scripts:
  - `Assets/Tests/VariantTests.asmdef`: `{ "name": "VariantTests", "references": ["UnityEngine.TestRunner"], "overrideReferences": true, "precompiledReferences": ["nunit.framework.dll"], "autoReferenced": false, "defineConstraints": ["UNITY_INCLUDE_TESTS"] }`
  - `Assets/Tests/VariantTests.cs`:

```csharp
using NUnit.Framework;
using UnityEngine;

public class VariantTests
{
    [Test]
    public void LogBuildSymbols()
    {
        string defs = "";
#if ENABLE_PROFILER
        defs += "ENABLE_PROFILER ";
#endif
#if UNITY_INCLUDE_INSTRUMENTATION
        defs += "UNITY_INCLUDE_INSTRUMENTATION ";
#endif
#if UNITY_ENABLE_CHECKS
        defs += "UNITY_ENABLE_CHECKS ";
#endif
#if DEBUG
        defs += "DEBUG ";
#endif
        Debug.Log($"VARIANTPROBE isDebugBuild={Debug.isDebugBuild} defines=[{defs.Trim()}]");
    }
}
```

  - `Assets/TestBuild/TestBuild.asmdef`: `{ "name": "TestBuild", "references": ["UnityEditor.TestRunner", "UnityEngine.TestRunner"], "includePlatforms": ["Editor"], "overrideReferences": true, "precompiledReferences": ["nunit.framework.dll"], "autoReferenced": false, "defineConstraints": ["UNITY_INCLUDE_TESTS"] }`
  - `Assets/TestBuild/NonDevTestPlayer.cs` (trimmed from the V19 modifier; the `REPRO_RELVAR` switch is V19's `V19_RELVAR` control):

```csharp
using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.TestTools;
using UnityEngine;
using UnityEngine.TestTools;

[assembly: TestPlayerBuildModifier(typeof(NonDevTestPlayer))]
[assembly: PostBuildCleanup(typeof(NonDevTestPlayer))]

public class NonDevTestPlayer : ITestPlayerBuildModifier, IPostBuildCleanup
{
    static bool s_Running;

    public BuildPlayerOptions ModifyOptions(BuildPlayerOptions o)
    {
        o.options &= ~(BuildOptions.Development | BuildOptions.ConnectToHost | BuildOptions.AllowDebugging | BuildOptions.ConnectWithProfiler | BuildOptions.WaitForPlayerConnection | BuildOptions.EnableDeepProfilingSupport);
        o.options &= ~BuildOptions.AutoRunPlayer;
        o.locationPathName = "Builds/TestPlayer/TestPlayer.exe";
        var nt = NamedBuildTarget.Standalone;
        Debug.Log($"REPRO in ModifyOptions: variant={PlayerSettings.GetManagedCodeVariant(nt)} explicitNullChecks={EditorUserBuildSettings.explicitNullChecks}");
        if (Environment.GetEnvironmentVariable("REPRO_RELVAR") == "1") { PlayerSettings.SetManagedCodeVariant(nt, ManagedCodeVariant.Release); EditorUserBuildSettings.explicitNullChecks = false; }
        s_Running = true;
        return o;
    }

    public void Cleanup()
    {
        if (s_Running && Application.isBatchMode) EditorApplication.Exit(0);
    }
}
```

- Packages: `com.unity.test-framework` 1.8.0 (built in). For the run-info part also `com.unity.test-framework.performance` 6.6.0 and one `[Test, Performance]` test plus a player-side `ITestRunCallback` that saves the NUnit XML (V19's route); optional.
- Settings that differ from a fresh project: managed code variant Release for Standalone; explicit null checks off; Windows x64; Mono (repeat with IL2CPP Master).
- Steps: run `Unity.exe -batchmode -projectPath <project> -runTests -testPlatform StandaloneWindows64 -logFile <editor log>`; then start `Builds/TestPlayer/TestPlayer.exe -logFile <player log>`. Repeat with environment variable `REPRO_RELVAR=1`.
- Check: the player log shows `VARIANTPROBE isDebugBuild=False defines=[ENABLE_PROFILER UNITY_INCLUDE_INSTRUMENTATION UNITY_ENABLE_CHECKS]` (with `REPRO_RELVAR=1`: `defines=[]`). The `REPRO in ModifyOptions` line in the Editor log shows what the modifier sees; V19 did not record that value for the default builds.

### Open

- Whether the Test Framework documentation states this override was not checked by the findings, so the report does not claim it is undocumented; it asks that the override be visible in the run output or controllable.
- Whether a test player started with `AutoRunPlayer` (Test Runner default, Development on) behaves differently was not part of V19-F05; only non-development players were checked for the symbols.

## 5. Profiling Core 1.0.3: `ProfilerMarker<TP1..TP3>` and `ProfilerCounter<T>` constructors crash Instrumented non-development players

- Where to file: Unity Bug Reporter, package Profiling Core (`com.unity.profiling.core` 1.0.3); possibly also the engine's `ProfilerUnsafeUtility.SetMarkerMetadata`.
- Title: Constructing `ProfilerMarker<T>` (1-3 parameters) or `ProfilerCounter<T>` from Profiling Core 1.0.3 crashes a non-development Instrumented-variant player with an access violation in `ProfilerUnsafeUtility.SetMarkerMetadata`
- Versions: Unity 6000.6.11f1, Profiling Core 1.0.3; Windows x64 players, Mono and IL2CPP Master, non-development, managed code variant Instrumented; players started with `-batchmode -nographics`.
- Findings: V21-F04 (runs and package source), V19-F03 (`CreateMarker` returns a null marker in a non-development player).
- Existing reports: Unity Issue Tracker "SetMarkerMetadata", "ProfilerMarker crash" and "ProfilerMarker Instrumented": 0 results each; "Profiling Core": 98 results, none about these constructors in the first page (Profiler window and module issues). No match found.

### Steps

1. Add Profiling Core 1.0.3. In a MonoBehaviour, construct `new ProfilerMarker<int>("Repro.C1", "i")` and call `Begin(1)`/`End()`.
2. Build a Windows x64 player, non-development, managed code variant Instrumented. Start it.

### Repro code

From the V21 probe (`Pc.cs`), one object per player start:

```csharp
case "c1": { var m = new ProfilerMarker<int>("V21.C1", "i"); Step("step c1 constructed"); m.Begin(1); m.End(); break; }
case "c2": { var m = new ProfilerMarker<int, int>("V21.C2", "i", "n"); Step("step c2 constructed"); m.Begin(1, 2); m.End(); break; }
case "c3": { var m = new ProfilerMarker<int, int, float>("V21.C3", "i", "n", "f"); Step("step c3 constructed"); m.Begin(1, 2, 1.5f); m.End(); break; }
case "cnt": { var c = new ProfilerCounter<int>(ProfilerCategory.Scripts, "V21.Cnt", ProfilerMarkerDataUnit.Count); Step("step cnt constructed"); c.Sample(5); break; }
case "cntv": { var c = new ProfilerCounterValue<int>("V21.CntV"); Step("step cntv constructed"); c.Value = 5; Step("step cntv value written"); c.Sample(); break; }
```

`Step` appends a line to a file before and after each risky call, so a crash still shows the last step reached.

### Expected vs actual

- Expected: construction succeeds; in a player without a profiler connection the marker is inert, as a plain `ProfilerMarker` is.
- Actual (Mono and IL2CPP Master, non-development, Instrumented): `ProfilerMarker<int>`, `<int, int>`, `<int, int, float>` and `ProfilerCounter<int>` each crash the player at construction: exit code -1073741819 (access violation), the step file stops at "before construct", and the crash stack in the player log has `ProfilerUnsafeUtility.SetMarkerMetadata` (Mono: `SetMarkerMetadata_Injected` wrapper) directly under the method that holds the inlined constructor. A static class with such markers in static fields crashes in its static constructor. `ProfilerCounterValue<int>` runs.
- Runs: Development Build with the Release variant (Mono, IL2CPP Master) and non-development Release variant (Mono) run every case.
- Package source (1.0.3 tarball, `Runtime/`): every constructor of `ProfilerMarker<TP1>` (`ProfilerMarker1Param.cs` L48-49, L65-66), `ProfilerMarker<TP1, TP2>` (`ProfilerMarker2Params.cs` L63-65, L83-85), `ProfilerMarker<TP1, TP2, TP3>` (`ProfilerMarker3Params.cs` L69-72, L92-95) and `ProfilerCounter<T>` (`ProfilerCounter.cs` L44-45) calls `ProfilerUnsafeUtility.SetMarkerMetadata(m_Ptr, ...)` right after `m_Ptr = ProfilerUnsafeUtility.CreateMarker(...)`, inside `#if ENABLE_PROFILER`, with no test of `m_Ptr`. Both Instrumented players report `Profiler.supported` False and a zero handle for a plain `ProfilerMarker` (V19-F03); the Instrumented variant defines `ENABLE_PROFILER`, so the constructor bodies compile in.

### Workaround

Do not construct these types in Instrumented non-development builds: guard them with `#if DEVELOPMENT_BUILD || UNITY_EDITOR`, or use a wrapper that checks `CreateMarker`'s result before `SetMarkerMetadata`.

### Repro project

- Scripts:
  - `Assets/Repro/PcRepro.cs`:

```csharp
using System;
using System.IO;
using Unity.Profiling;
using UnityEngine;

public class PcRepro : MonoBehaviour
{
    static string Arg(string name, string def) { var a = Environment.GetCommandLineArgs(); for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1]; return def; }
    static string s_Steps;
    static void Step(string s) { File.AppendAllText(s_Steps, s + Environment.NewLine); Debug.Log(s); }

    void Start()
    {
        s_Steps = Arg("-steps", Path.Combine(Application.persistentDataPath, "steps.txt"));
        string g = Arg("-case", "c1");
        Step($"supported={UnityEngine.Profiling.Profiler.supported} plainHandle={new ProfilerMarker("Repro.Info").Handle != IntPtr.Zero}");
        Step("step " + g + " before construct");
        switch (g)
        {
            case "c1": { var m = new ProfilerMarker<int>("Repro.C1", "i"); Step("step c1 constructed"); m.Begin(1); m.End(); break; }
            case "c2": { var m = new ProfilerMarker<int, int>("Repro.C2", "i", "n"); Step("step c2 constructed"); m.Begin(1, 2); m.End(); break; }
            case "c3": { var m = new ProfilerMarker<int, int, float>("Repro.C3", "i", "n", "f"); Step("step c3 constructed"); m.Begin(1, 2, 1.5f); m.End(); break; }
            case "cnt": { var c = new ProfilerCounter<int>(ProfilerCategory.Scripts, "Repro.Cnt", ProfilerMarkerDataUnit.Count); Step("step cnt constructed"); c.Sample(5); break; }
            case "cntv": { var c = new ProfilerCounterValue<int>("Repro.CntV"); Step("step cntv constructed"); c.Value = 5; c.Sample(); break; }
        }
        Step("step " + g + " done");
        Application.Quit();
    }
}
```

  - `Assets/Editor/BuildRepro.cs` (from the V21 build script):

```csharp
using UnityEditor;
using UnityEditor.Build;

public static class BuildRepro
{
    // -executeMethod BuildRepro.Instrumented
    public static void Instrumented()
    {
        var nt = NamedBuildTarget.Standalone;
        PlayerSettings.SetManagedCodeVariant(nt, ManagedCodeVariant.Instrumented);
        EditorUserBuildSettings.development = false;
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Main.unity" }, locationPathName = "Builds/ins/p.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.None });
        EditorApplication.Exit(r.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
    }
}
```

- Packages: `com.unity.profiling.core` 1.0.3 (the probe used the 1.0.3 tarball as a `file:` dependency; a registry reference `"com.unity.profiling.core": "1.0.3"` is the clean form).
- Settings that differ from a fresh project: scene `Assets/Main.unity` with a GameObject holding `PcRepro`, in Build Settings; scripting backend Mono (repeat with IL2CPP Master).
- Steps: `Unity.exe -batchmode -projectPath <project> -executeMethod BuildRepro.Instrumented -logFile <log>`; then `Builds/ins/p.exe -batchmode -nographics -case c1 -steps <file> -logFile <player log>`; repeat for `c2`, `c3`, `cnt`, `cntv`. Control: the same with `ManagedCodeVariant.Release` (no crash).
- Check: `c1`, `c2`, `c3`, `cnt` exit with code -1073741819, the steps file ends at "before construct", and the player log's crash stack shows `SetMarkerMetadata`; `cntv` exits normally after "done".

### Open

- Only Profiling Core 1.0.3 was checked. Whether the fix belongs in the package (check `m_Ptr`) or in the engine (`SetMarkerMetadata` accepting the null marker) is Unity's call; the finding names both.
- The Release-variant non-development check ran on Mono only.

## 6. Enter Play Mode settings: `enterPlayModeOptionsEnabled` reads False while the file stores 1, and new 6.6 projects reload the domain against the Manual's 6.5 statement

- Where to file: Unity Bug Reporter, area Editor (Enter Play Mode settings / scripting); the second part may also be a documentation report on the Manual pages `domain-reloading`, `configurable-enter-play-mode` and `UpgradeGuideUnity65`.
- Title: `EditorSettings.enterPlayModeOptionsEnabled` returns False for projects whose `EditorSettings.asset` stores `m_EnterPlayModeOptionsEnabled: 1`, and projects created with `-createProject` in 6000.6.11f1 reload the domain on entering Play mode although the Manual says domain reload is off by default from 6.5
- Versions: Unity 6000.6.11f1 Windows Editor, batch mode; project creation also with 6000.1.3f1, 6000.3.22f1 and 6000.4.1f1.
- Findings: V22-F07, V24-F09 (bundled Hub templates); A01-F21 (the Manual's statement).
- Existing reports (related, not duplicates): Unity Issue Tracker "enterPlayModeOptionsEnabled": 2 results. UUM-138521 "EnterPlayModeOptions doesn't take effect if user manually modifies m_EnterPlayModeOptionsEnabled to 0" (Fixed in 6000.6.0a4, 6000.5.0b5, 6000.4.5f1, 6000.3.14f1, 6000.0.74f1; its actual-result note says enabled/disabled options are no longer a concept), https://issuetracker.unity.com/issues/7424/enterplaymodeoptions-doesnt-take-effect-if-user-manually-modifies-menterplaymodeoptionsenabled-to-0 . UUM-168515 "Enter Play Mode switches to Reload Scene only when opening a project whose EditorSettings.asset has no Enter Play Mode fields" (Open; reproducible 6000.7.0b7 and later, not with 6000.6.11f1; cites a 7000.0 release note that the new default applies only to projects without an `EditorSettings.asset`), https://issuetracker.unity.com/issues/29433/enter-play-mode-switches-to-reload-scene-only-when-opening-a-project-whose-editorsettingsasset-has-no-enter-play-mode-fields . "domain reload default new project": 16 results, no match.

### Steps

1. `Unity.exe -batchmode -createProject <project> -quit` with 6000.6.11f1 (empty built-in template).
2. Read `ProjectSettings/EditorSettings.asset`, then read `EditorSettings.enterPlayModeOptionsEnabled` and `EditorSettings.enterPlayModeOptions` from an Editor script.
3. Enter Play mode twice in one Editor run and check whether statics and the module initializer reset.

### Expected vs actual

- File (all four Editor versions' `-createProject` projects): `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 0`.
- API: `enterPlayModeOptionsEnabled=False enterPlayModeOptions=None` in the creating Editor, and again in 6000.6.11f1 after upgrading the 6000.1/6000.3/6000.4 projects (file unchanged by the upgrade). Expected: the API value matches the stored 1, or the field's meaning is documented.
- Behaviour in the fresh 6000.6.11f1 project (two Play sessions in one batch-mode run): both entries logged `enter #1` from an uncleaned static counter and the C# 9 module initializer ran again before each entry, so the domain reloaded each time. The Manual (A01-F21) says entering Play mode does not reload the domain by default from 6.5. Expected: either no reload for a new 6.6 project, or the Manual says which projects get the new default.
- The two Hub templates bundled with 6000.6.11f1 (`com.unity.template.urp-blank-17.2.6`, `com.unity.template.2d-cross-platform-2d-7.0.0`) store `m_EnterPlayModeOptionsEnabled: 1` and `m_EnterPlayModeOptions: 1` (`DisableDomainReload`); a project with the URP template's `EditorSettings.asset` read `True` / `DisableDomainReload` and did not reload the domain (second entry `enter #2`, module initializer once) (V24-F09). So the default depends on how the project was created.

### Workaround

Do not rely on a default: check Project Settings > Editor > Enter Play Mode Settings, or set `EditorSettings.enterPlayModeOptions` explicitly.

### Repro project

- Scripts:
  - `Assets/Editor/EpmRepro.cs` (from the V22 probes `EPM.cs` and `V22StEditor.cs`):

```csharp
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Two Play sessions in one batch-mode Editor run (no -quit); phases in SessionState so a domain reload cannot lose them.
[InitializeOnLoad]
public static class EpmRepro
{
    const string Ph = "epmreproph";
    static string Out { get { var a = Environment.GetCommandLineArgs(); int k = Array.IndexOf(a, "-epmout"); return k >= 0 ? a[k + 1] : "epm.txt"; } }

    public static void Run()
    {
        File.AppendAllText(Out, $"editor={Application.unityVersion} enterPlayModeOptionsEnabled={EditorSettings.enterPlayModeOptionsEnabled} enterPlayModeOptions={EditorSettings.enterPlayModeOptions} ({(int)EditorSettings.enterPlayModeOptions})\n");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        SessionState.SetInt(Ph, 1); SessionState.SetInt("epmreproN", 0);
        EditorApplication.isPlaying = true;
    }
    static EpmRepro() { EditorApplication.update += Tick; }
    static void Tick()
    {
        int ph = SessionState.GetInt(Ph, 0);
        if (ph == 0) return;
        int n = SessionState.GetInt("epmreproN", 0) + 1; SessionState.SetInt("epmreproN", n);
        if (n > 20000) { SessionState.SetInt(Ph, 0); EditorApplication.Exit(2); return; }
        if ((ph == 1 || ph == 3) && EditorApplication.isPlaying && n % 50 == 0) { SessionState.SetInt(Ph, ph + 1); EditorApplication.isPlaying = false; }
        else if (ph == 2 && !EditorApplication.isPlaying) { SessionState.SetInt(Ph, 3); EditorApplication.isPlaying = true; }
        else if (ph == 4 && !EditorApplication.isPlaying) { SessionState.SetInt(Ph, 0); EditorApplication.Exit(0); }
    }
}
```

  - `Assets/Scripts/ReloadProbe.cs`:

```csharp
using System;
using System.IO;
using UnityEngine;

namespace System.Runtime.CompilerServices { [AttributeUsage(AttributeTargets.Method)] sealed class ModuleInitializerAttribute : Attribute { } }

public static class ReloadProbe
{
    static string Out { get { var a = Environment.GetCommandLineArgs(); int k = Array.IndexOf(a, "-epmout"); return k >= 0 ? a[k + 1] : null; } }
    public static int ModInitRuns, Session;

    [System.Runtime.CompilerServices.ModuleInitializer]
    internal static void Init() { ModInitRuns++; if (Out != null) File.AppendAllText(Out, $"module initializer run #{ModInitRuns}\n"); }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { if (Out == null) return; Session++; File.AppendAllText(Out, $"enter #{Session} (uncleaned static) ModInitRuns={ModInitRuns}\n"); }
}
```

- Packages: none beyond what `-createProject` writes.
- Settings: none changed; the point is the created project's own `EditorSettings.asset`.
- Steps: (1) `Unity.exe -batchmode -createProject <project> -quit`; (2) add the two scripts; (3) `Unity.exe -batchmode -projectPath <project> -executeMethod EpmRepro.Run -epmout <file> -logFile <log>` (no `-quit`; the script exits). For the template comparison, replace `ProjectSettings/EditorSettings.asset` with the one from the bundled URP Blank template's `ProjectData~/ProjectSettings/` and repeat.
- Check: the `-createProject` project's file shows `m_EnterPlayModeOptionsEnabled: 1` / `m_EnterPlayModeOptions: 0`; the output shows `enterPlayModeOptionsEnabled=False enterPlayModeOptions=None (0)` and `enter #1` twice (domain reloaded). With the template's file: `True`, `DisableDomainReload`, then `enter #1` and `enter #2`, one module initializer run.

### Open

- The Hub's own project creation from the templates was not run (template files read; their settings file tested in another project).
- Whether `enterPlayModeOptionsEnabled` is meant to be obsolete in 6.x (UUM-138521's note suggests the enabled flag is no longer a concept) was not checked; if so, the report reduces to "the API and the file disagree" plus the documentation part.
- Mark to decide: one report with both parts, or a bug report (API mismatch) and a documentation report (default per creation path).

## 7. Burst: reading a `static readonly string` in a job crashes release players

- Where to file: Unity Bug Reporter, area Burst.
- Title: Burst job that reads a `static readonly string` (through `Debug.Log` or a `FixedString64Bytes` assignment) crashes Windows x64 Mono and IL2CPP release players with no build diagnostic; the Editor silently yields an empty string
- Versions: Unity 6000.6.11f1, Burst 2.0.0 AOT (targets X64_SSE2 and AVX2, safety checks off in the player), `com.unity.collections` 6.6.0; Windows x64 players, non-development, Mono and IL2CPP Master; Editor: Burst JIT, safety checks on, Native Debug Mode Compilation off.
- Findings: V23-F02 (players and Editor); B03-F09 (mechanism from the compile-time evaluator); merged rule BURST-04.
- Existing reports: Unity Issue Tracker "static readonly string Burst": 0 results. No match.

### Steps

1. Add the job below; run it from a MonoBehaviour with `Kind` 0 (control), 1 or 2.
2. Build Windows x64 players (Mono, IL2CPP Master; non-development) and run each kind in its own player process. Also enter Play mode in the Editor.

### Repro code

From the V23 probe (BURST-04 group):

```csharp
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public static class M23
{
    [BurstDiscard] public static void Managed(ref bool m) => m = true;
}

public static class Str23 { public static readonly string S = "v23 static readonly"; public const string C = "v23 const"; }

[BurstCompile]
public unsafe struct StrJob : IJob
{
    public int Kind; [NativeDisableUnsafePtrRestriction] public long* O;
    public void Execute()
    {
        FixedString64Bytes f = default;
        if (Kind == 0) { Debug.Log(Str23.C); f = Str23.C; }
        else if (Kind == 1) Debug.Log(Str23.S);
        else if (Kind == 2) f = Str23.S;
        O[2] = f.Length; long b = 0; for (int i = 0; i < math.min(f.Length, 8); i++) b |= (long)f[i] << (8 * i); O[3] = b;
        bool mg = false; M23.Managed(ref mg); O[0] = 1; O[1] = mg ? 1 : 0;
    }
}
```

### Expected vs actual

- Expected: kinds 1 and 2 behave like the `const string` control (kind 0), or the build reports that the static field cannot be read.
- Kind 0 (control): the player log shows `v23 const`; `FixedString64Bytes` length 9, first bytes `v23 cons`.
- Kinds 1 and 2, players: the process dies. Mono: "Native Crash Reporting", segmentation fault, exit code 139. IL2CPP Master: "Crash!!!", exit code 139. Top frames inside `lib_burst_generated`. The build log has no Burst error or warning for this job.
- Kinds 1 and 2, Editor: no crash; `Debug.Log(Str23.S)` logs no line with the string's text, and the FixedString comes back with length 0.
- B03-F09's mechanism (not re-read in V23): the compile-time evaluator's object address for the string leaks into the generated code as a constant pointer (0x100A, length read from 0x1008) in the never-mapped lowest 64 KB; the faulting address of the V23 crashes was not read.

### Workaround

Use `const string`, or pass the text in through a job field (`FixedString`) set on the main thread.

### Repro project

- Scripts: `Assets/Repro/StrRepro.cs` with `M23`, `Str23`, `StrJob` above plus a runner; `Assets/Repro/Repro.asmdef` with `"allowUnsafeCode": true` and references `Unity.Burst`, `Unity.Collections`, `Unity.Mathematics`:

```csharp
using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class StrRunner : MonoBehaviour
{
    unsafe void Start()
    {
        var a = Environment.GetCommandLineArgs(); int kind = 0;
        for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-kind") kind = int.Parse(a[i + 1]);
        var o = (long*)UnsafeUtility.Malloc(32, 8, Allocator.Persistent);
        Debug.Log($"before Run kind={kind}");
        new StrJob { Kind = kind, O = o }.Run();
        var bytes = new byte[8]; for (int i = 0; i < 8; i++) bytes[i] = (byte)(o[3] >> (8 * i));
        Debug.Log($"after Run kind={kind} burst={o[1] == 0} fixedLen={o[2]} first8={System.Text.Encoding.ASCII.GetString(bytes).Replace('\0', '.')}");
        UnsafeUtility.Free(o, Allocator.Persistent);
        Application.Quit();
    }
}
```

- Packages: `com.unity.collections` 6.6.0, `com.unity.mathematics` 1.4.0 (the V23 project's set); Burst 2.0.0 built in.
- Settings that differ from a fresh project: one scene with a GameObject holding `StrRunner`; Windows x64; Mono, then IL2CPP with C++ Compiler Configuration Master; non-development; default Burst AOT targets.
- Steps: build each player; run `p.exe -kind 0 -logFile <log>`, then `-kind 1`, then `-kind 2`, one process each; enter Play mode in the Editor with each kind (set the `-kind` default in the runner or a serialized field).
- Check: kind 0 logs `after Run kind=0 burst=True fixedLen=9 first8=v23 cons`; kinds 1 and 2 end after `before Run` with exit code 139 and a crash in `lib_burst_generated`; in the Editor kinds 1 and 2 log `fixedLen=0` and no string text.

### Open

- Only Windows x64 players were run; other platforms and Burst versions not tested.
- Development players and the forced-safety-checks player variant were built in V23 for other probes; whether they crash for this job is not stated in V23-F02.
