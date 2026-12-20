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
