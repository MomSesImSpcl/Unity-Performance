# End-of-run bug report drafts

Status: drafts for Mark's review. Nothing here has been posted or filed. Unity reports go through Mark's own Unity Bug Reporter sign-in; GitHub reports are posted only after his yes. Each draft uses only facts from the cited findings and the verified repro projects; anything they leave open is written as open.

Shared environment unless a report says otherwise: Unity 6000.6.11f1 (Windows Editor), Burst 2.0.0 (built into the Editor; `com.unity.burst` is a shim that forwards to the engine module), Windows 10 19045 x64, Intel Core i7-5930K (Haswell-E, AVX2, no AVX-512). `<project>` stands for the repro project folder.

Duplicate checks (2026-12-20, read-only): Unity Issue Tracker search page (`https://issuetracker.unity.com/?q=...`, default filters, non-essential cookies rejected, not signed in); GitHub with `gh search issues` / `gh search prs`. Queries and matches are listed per report. Recheck of every unsent Unity report on 2026-12-21 in the built-in browser (read-only, not signed in): the same search page with "Include issues from unsupported versions" on. The default area filter "Unity Editor (all areas)" leaves out package issues, so Burst, Test Framework and Project Auditor searches were also run with the package filter (`&product=Burst`, `Test-Framework`, `Project Auditor Rules`). The broad queries "Burst" (Editor 106, Burst package 135), "Project Auditor" (188), "IL2CPP" (241) and "Mono" (232) were read on every result page and screened by title. Result: no report has an existing duplicate; related issues are listed per report.

Repro projects: per Mark (2026-12-20, 2026-12-21), every Unity report gets its own isolated Unity project that contains only the code for that one bug; Mark sends it through the Editor's Bug Reporter himself (no zip). Each project was built and verified on 2026-12-21 by a separate agent; each Unity draft's "Repro project" section lists that project's files with their full code (the C# and asmdef files use LF line endings), packages, settings changed from a fresh 6000.6.11f1 `-createProject` project, steps in the Editor UI, the batch command used for the check, and the verified output. Project folders are under `bug-repros/`; `Library`, `Logs`, `UserSettings` and the generated `.sln`/`.csproj` are not in them (Unity regenerates them).

Retest on 6000.7.1f1 (2026-12-21): per Mark (2026-12-21), every report is sent even where 6000.7.1f1 fixes it, because 6.6 is still widely used; each report's "Retest on 6000.7.1f1" line says whether it reproduces there. Method: Unity 6000.7.1f1 (d6f3d73be958) Windows Editor on the same host, Burst 2.0.0 built in (compiler build a6503e3c; 6000.6.11f1 has dac2ac10); each repro project copied and opened (auto-upgraded) in batch mode, not signed in, check scripts added only to the copy, copies deleted afterwards; the same check route as the report. In every project the upgrade moved `com.unity.ide.rider` 3.1.0 to 3.1.2 and `com.unity.ide.visualstudio` 2.0.26 to 2.0.29 and added the built-in modules `com.unity.modules.localizationruntime`, `com.unity.modules.smartstrings` and `com.unity.modules.spritemask` (1.0.0); other package changes are in the report's line.

| Report | File in | Project folder | Verified | Status |
| --- | --- | --- | --- | --- |
| 1 Burst ARMV9A Neon AES | Unity Bug Reporter, Burst | `bug-repros/01-burst-armv9a-aes` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 2 Burst negated 0/1 compare | Unity Bug Reporter, Burst | `bug-repros/02-burst-negated-compare` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 3 IL2CPP `Unsafe.Unbox<T>` | Unity Bug Reporter, IL2CPP | `bug-repros/03-il2cpp-unsafe-unbox` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 4 Test Framework Checked variant | Unity Bug Reporter, Test Framework package | `bug-repros/04-testframework-checked-variant` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 5 Profiling Core constructors | Unity Bug Reporter, Profiling Core package | `bug-repros/05-profiling-core-marker-crash` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 6a `enterPlayModeOptionsEnabled` reads False | Unity Bug Reporter, Editor | `bug-repros/06a-epm-options-enabled-false` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 6b `-createProject` projects reload the domain (documentation) | Unity Bug Reporter, documentation report (area not checked) | `bug-repros/06b-createproject-domain-reload-docs` | yes | ready for Mark; partly fixed in 6000.7.1f1 (new projects do not reload; Manual unchanged) |
| 7 Burst `static readonly string` | Unity Bug Reporter, Burst | `bug-repros/07-burst-static-readonly-string` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 8 CA1873 `LogCritical` | none | none | no | not filed |
| 9 Burst `alignr_epi8` order | Unity Bug Reporter, Burst | `bug-repros/09-burst-alignr-order` | yes | fixed in 6000.7.1f1 (UUM-161683): do not file |
| 10 Burst `burst_abort` ladder | Unity Bug Reporter, Burst | `bug-repros/10-burst-abort-ladder` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 11 Burst `noalias` clone for a static caller | Unity Bug Reporter, Burst | `bug-repros/11-burst-noalias-static-caller` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 12 Burst Neon FP16 vector intrinsics | Unity Bug Reporter, Burst | `bug-repros/12-burst-neon-fp16-vector` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 13 IL2CPP `Mathf.Round` / `Math.Round` round away | Unity Bug Reporter, IL2CPP | `bug-repros/13-il2cpp-mathf-round` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 14 Mono x64 `stackalloc` zeroing | Unity Bug Reporter, Scripting (Mono) | `bug-repros/14-mono-stackalloc-zeroing` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 15 Burst `Interlocked` not a full fence on ARMV8A | Unity Bug Reporter, Burst | `bug-repros/15-burst-interlocked-armv8a-fence` | yes (generated code; no ARM64 run) | ready for Mark; reproduces in 6000.7.1f1 |
| 16 IL2CPP struct array field throws OutOfMemoryException | Unity Bug Reporter, IL2CPP | `bug-repros/16-il2cpp-struct-array-safearray` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 17 Project Auditor rules 1.0.1 stops code analysis | Unity Bug Reporter, Project Auditor | `bug-repros/17-auditor-rules-101` | yes | ready for Mark; fixed in 6000.7.1f1 (rules 3.2.0): report for 6.6 |
| 18 Project Auditor PAC0058 `OnGUI` never reported | Unity Bug Reporter, Project Auditor | `bug-repros/18-auditor-ongui-pac0058` | yes (with 3.2.0 from a local tgz) | ready for Mark; reproduces in 6000.7.1f1 |
| 19 Project Auditor Manual `Categories` sample (documentation) | Unity Bug Reporter, documentation report | `bug-repros/19-auditor-categories-sample` | yes | ready for Mark; reproduces in 6000.7.1f1 |
| 20 Checked and Debug players run no native container checks | Unity Bug Reporter, Collections (engine module; area name not checked) | `bug-repros/20-checked-player-container-checks` | yes | ready for Mark; 6000.7.1f1 bug (6000.6.11f1 comparison in the report) |
| 21 URP Surface Cache GI "Type tracking is not enabled" errors and garbage every frame after the feature was off | Unity Bug Reporter, URP (Surface Cache GI) | `bug-repros/21-urp-surface-cache-gi-alloc` | yes | ready for Mark; 6000.7.1f1 bug (Surface Cache GI is new in 6.7) |
| 27 CoreCLR Player `NativeLibrary.TryLoad` throws | Unity Bug Reporter, Scripting (CoreCLR) | `bug-repros/27-coreclr-nativelibrary-tryload-throws` | yes | ready for Mark; 6000.7.1f1 bug (6000.6 has no CoreCLR player) |
| 29 Web Player without built-in module packages halts at start | Unity Bug Reporter, Scripting (code stripping) or Web | `bug-repros/29-web-contentload-stripped-halt` | yes | ready for Mark; 6000.7.1f1 bug (6000.6 not tested) |

## 1. Burst ARMV9A: Neon AES intrinsics stop the compiler with "Cannot select: intrinsic %llvm.aarch64.crypto.aese"

- Where to file: Unity Bug Reporter, area Burst.
- Title: Burst 2.0.0 cannot compile `vaeseq_u8` under `IsNeonCryptoSupported` for the ARMV9A target: "Cannot select: intrinsic %llvm.aarch64.crypto.aese"
- Versions: Unity 6000.6.11f1, Burst 2.0.0; target ARMV9A (Android, marked experimental in the Manual); compared with ARMV8A_AARCH64_HALFFP and ARMV8A_AARCH64.
- Host: compile only. First seen with `bcl.exe` from the 6000.6.11f1 Windows Editor install (`Editor/Data/Tools/Burst/Client/bcl/bcl.exe`, G14-F03); verified in the Burst Inspector of the 6000.6.11f1 Editor with the repro project (Windows 10 19045 x64, Intel Core i7-5930K).
- Findings: G14-F03 (with G14-F02, B06-F02 for the property values); merged rule SIMD-08; repro project verified 2026-12-21.
- Existing reports: Unity Issue Tracker "ARMV9A" and "crypto.aese": 0 results; "Burst internal compiler error": 10 results, none about crypto intrinsics or ARMV9A (closest: an open Burst issue about `Arm.Neon.vsetq_lane_u32` "Invalid insertelement operands" on Android ARM64, a different intrinsic and error). No match. Recheck 2026-12-21 (see method above): "aese", "AES", "crypto", "vaeseq_u8", "Arm.Neon crypto", "ARMV9A", "Cannot select" and "Neon" (Editor and Burst package): no further match (BUR-2382, ARMV9A assembly formatting in the Burst Inspector on M1, Fixed; an mbed TLS CVE request). Burst 1.8 changelog (to 1.8.31): no AES fix. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces; Burst 2.0.0, compiler build a6503e3c; Burst Inspector ARMV9A still `Burst.Backend.CompilerBackendException: Cannot select: intrinsic %llvm.aarch64.crypto.aese`, ARMV8A_AARCH64_HALFFP still `aese v1.16b, v0.16b`; project upgrade changed only the IDE packages (rider 3.1.2, visualstudio 2.0.29) and added three modules.

### Repro project

Folder `bug-repros/01-burst-armv9a-aes`.

Files:

- `Assets/AesRepro.cs`:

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

- `Assets/AesRepro.asmdef`:

```json
{
    "name": "AesRepro",
    "allowUnsafeCode": true
}
```

- The two `.meta` files; `Packages/manifest.json`, `Packages/packages-lock.json` and `ProjectSettings/*` as `-createProject` and the first import wrote them.

Packages: none added (the fresh manifest: `com.unity.ide.rider` 3.1.0, `com.unity.ide.visualstudio` 2.0.26, built-in modules); Burst 2.0.0 is built into the Editor, no `com.unity.burst` entry needed.

Settings changed from a fresh project: none. Unsafe code comes from the asmdef, so Player > Allow unsafe code stays off.

Steps (Editor UI):

1. Open the project in 6000.6.11f1.
2. Jobs > Burst > Open Inspector.
3. In the left list select `Aese(Unity.Burst.Intrinsics.v128*, Unity.Burst.Intrinsics.v128*, Unity.Burst.Intrinsics.v128*)`.
4. Set the target dropdown to `ARMV9A`: the view shows `Unable to compile method in BurstCompilerService::CompileAsync`, and the Console logs the `Cannot select` exception below.
5. Set the target to `ARMV8A_AARCH64_HALFFP`: the listing compiles and contains `aese	v1.16b, v0.16b`.

Batch check: the Inspector output was read through Burst's internal Inspector API (`BurstCompiler.GetInspectorEntryPoints` / `GetInspectorDisassembly` by reflection, the method V33 used) from a temporary Editor script `Assets/Editor/InspectorDump.cs`, removed afterwards (not in the project); safety checks off, passed as a compile option; assembly view.

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod InspectorDump.Run -dumpJobs Aese -dumpTargets ARMV9A,ARMV8A_AARCH64_HALFFP,ARMV8A_AARCH64 -dumpOut <out> -logFile <log> -quit
(the same with -dumpPlat Android: identical result)
Unity.exe -batchmode -nographics -projectPath <project> -logFile <log> -quit   (final open after removing the script: exit 0, 0 compile errors)
```

Check:

- Expected: ARMV9A compiles to `aese` as ARMV8A_AARCH64_HALFFP does, or `IsNeonCryptoSupported` is false on ARMV9A and the branch folds away.
- Actual, ARMV9A (default platform and the Android platform option the same): Inspector text `Unable to compile method in BurstCompilerService::CompileAsync`; Editor log:

```
Unexpected error while getting disassembly: Burst.Backend.CompilerBackendException: Cannot select: intrinsic %llvm.aarch64.crypto.aese
   at Burst.Backend.StandardCompilerBackend.ErrorHandlerCallback(String reason)
   at Burst.Backend.StandardCompilerBackend.PrintModuleAssembly(...)
   ...
   at Burst.Compiler.IL.Server.DumpOnlyCompiler.Compile(String methodName, AotCompilerOptions options, CacheManager cacheManager)
InvalidOperationException: Expected only one disassembly result but got 0
```

- Actual, ARMV8A_AARCH64_HALFFP: compiles; listing line `aese	v1.16b, v0.16b` (also with the Android platform option). ARMV8A_AARCH64: compiles, no `aese` (the branch folds away there).

### Expected vs actual

- Expected: on ARMV9A, where `IsNeonCryptoSupported` folds to constant true (B06-F02), the call compiles to `aese` as it does on ARMV8A_AARCH64_HALFFP; or, if ARMV9A does not provide AES, `IsNeonCryptoSupported` is false there and the branch folds away.
- Actual (ARMV9A): the Burst Inspector reports `Burst.Backend.CompilerBackendException: Cannot select: intrinsic %llvm.aarch64.crypto.aese` (repro project, above); standalone `bcl.exe --platform=Android --target=ARMV9A` reports "Burst internal compiler error: ... Cannot select: intrinsic %llvm.aarch64.crypto.aese" (G14-F03). ARMV8A_AARCH64_HALFFP: compiles.
- Finding's mechanism note (not confirmed in Burst's source): in LLVM's AArch64 feature model Armv9-A does not include the optional AES/SHA crypto features, while Burst's ARMV9A target (the Manual: ARMV8A_HALFFP plus SVE2) reports crypto as supported to C#.

### Workaround

Do not tick ARMV9A in Burst AOT Settings for a project that calls the Neon AES intrinsics; keep ARMV8A_AARCH64_HALFFP as the highest Android Arm64 target.

### Open

- The Burst Inspector reports the same error as `bcl.exe` (repro project). The Android player build with ARMV9A ticked in Burst AOT Settings was not tried (a Gradle build may download dependencies); whether it fails or the method falls back is open.
- Other Burst versions not tested; SHA intrinsics on ARMV9A not tested.

## 2. Burst: negated 0/1 compare inside a binary operator fails LLVM module verification

- Where to file: Unity Bug Reporter, area Burst.
- Title: Burst 2.0.0 internal compiler error "Both operands to a binary operator are not of the same type!" for `-(a < b ? 1 : 0) & x`; player build fails, Editor silently runs the job as managed code
- Versions: Unity 6000.6.11f1, Burst 2.0.0; Windows x64 Mono player build and Editor (Burst JIT); first seen with standalone `bcl.exe` (the I15 probe compiled for X64_SSE2, X64_SSE4, AVX2 and ARMV8A_AARCH64; I15-F08 does not say which of these failed; C# 9 compiled by the Editor's Roslyn 4.10).
- Findings: I15-F08 (bcl, minimal variants), V23-F15 (player build and Editor); merged rule BURST-30; repro project verified 2026-12-21.
- Existing reports: Unity Issue Tracker "Both operands to a binary operator are not of the same type": 0 results; "Burst internal compiler error": no match (see report 1). No match. Recheck 2026-12-21 (see method above): with the Burst package filter, "not of the same type" and "binary operator" find BUR-2845 "Non-int fields return Error (Burst internal compiler error: ... Both operands to a binary operator are not of the same type!) when bitshifting" (Burst package, Fixed in 1.8.22; repro only in an attached project), https://issuetracker.unity.com/issues/17463 . Same verifier message, different trigger (a bit shift on non-int fields, not a negated 0/1 compare), and this repro still fails with Burst 2.0.0. Related, not a duplicate; the report should name BUR-2845. UUM-163110 (Open, a Burst ternary truncated to the false arm's type) is a wrong-value bug, not a compile error. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces; Burst 2.0.0, compiler build a6503e3c; Windows x64 Mono build still fails with `Error while verifying module: Both operands to a binary operator are not of the same type!` (`Build Finished, Result: Failure.`; the failure line now ends `Burst compiler failed running with exit code 1`), Editor Play mode still `MaskJob m=85 ranManaged=True`; project upgrade changed only the IDE packages and added three modules.

### Repro project

Folder `bug-repros/02-burst-negated-compare`.

Files:

- `Assets/Repro/MaskRepro.cs` (the job; `M23.Managed` is a `[BurstDiscard]` flag that shows whether the job ran as managed code):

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

- `Assets/Repro/MaskRunner.cs`:

```csharp
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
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

- `Assets/Repro/Repro.asmdef` (no references needed):

```json
{
    "name": "Repro",
    "allowUnsafeCode": true
}
```

- `Assets/Repro.unity`: one GameObject `Runner` with `MaskRunner`, nothing else.
- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages: none added (the fresh `-createProject` manifest; no `com.unity.burst`, `com.unity.collections` or `com.unity.mathematics` needed). Burst 2.0.0 is built in.

Settings changed from a fresh project: Build Settings scene list = `Assets/Repro.unity` (`ProjectSettings/EditorBuildSettings.asset`); `ProjectSettings/SceneTemplateSettings.json` was created by Unity when the scene was made. Scripting backend Mono and Development Build off (fresh defaults). Unsafe code through the asmdef; Player > Allow unsafe code stays off.

Steps (Editor UI):

1. Open the project in 6000.6.11f1. The Console already shows the Burst error once the scripts compile (Burst compiles the job in the background).
2. Open `Assets/Repro.unity`, enter Play mode, read the Console.
3. File > Build Profiles > Windows (x64, Development Build off) > Build, into a folder outside the project.

Batch check (the scene and the Play mode run used temporary Editor scripts, removed afterwards; Play mode: a batch-mode Editor with `Assets/Repro.unity` open entered Play mode, waited 8 s and exited; the final build check ran on the delivered folder):

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -buildWindows64Player <outside>\p.exe -logFile <log> -quit
```

Check:

- Expected: the job compiles with Burst; Play mode logs `MaskJob m=85 ranManaged=False`; the build succeeds.
- Actual, Editor (Console / Editor log), at script compile and again in Play mode:

```
Burst internal compiler error: Burst.Compiler.IL.CompilerException: Error while verifying module: Both operands to a binary operator are not of the same type!
MaskJob m=85 ranManaged=True
```

- Actual, Windows x64 Mono player build (non-development): Unity exit code 1, 0 compile errors;

```
UnityEditor.Build.BuildFailedException: Burst compiler failed running
Error: Burst internal compiler error: Burst.Compiler.IL.CompilerException: Error while verifying module: Both operands to a binary operator are not of the same type!
Build Finished, Result: Failure.
```

- Control (verification only, reverted): with the workaround form `(A < B ? -1 : 0) & X` the same Play mode run logged `MaskJob m=85 ranManaged=False` twice, so `ranManaged=True` above is the fallback after the compile error, not Burst's asynchronous compile.

### Expected vs actual

- Expected: the job compiles with Burst; `m` = 85 (`0x55`).
- Actual, Windows x64 Mono player build: `Burst internal compiler error: Burst.Compiler.IL.CompilerException: Error while verifying module: Both operands to a binary operator are not of the same type!` and the build fails (`Build Finished, Result: Failure.`, repro project above).
- Actual, Editor: the same error in the Console; the job ran as managed code (`ranManaged=True`) and returned 85, the correct value. Control: the same job in the workaround form, with no Burst error in the project, ran as Burst on the first Play mode run; that matches V23-F06's error-free case. V23-F06's other observation, an error-free job of the same compile batch dragged to managed code by a failing one, was not tested (the project holds one job) (V34-F02).
- Actual, `bcl.exe` (I15-F08): LLVM module verification reports an `and` between an i32 and an i1. It fails for `<`, `>`, `==` on int and for unsigned compares, with `and`, `add` and `xor` consuming the negated value. Roslyn compiles `cond ? 1 : 0` to a bare compare (`clt`, `cgt`, `ceq`, `clt.un`, `cgt.un`), so the IL is compare, `neg`, binary operator.
- Shapes that compiled (I15-F08): returning the negated value directly, `0 - c`, `cond ? -1 : 0`, using the 0-or-1 value without negation, and storing the 0-or-1 value in a local first (IL `stloc`/`ldloc`).

### Workaround

Write `cond ? -1 : 0`, or store the 0-or-1 value in a local before negating it.

### Open

- IL2CPP player build not tried (V23-F15 built Mono); other Burst versions not tested. Why the compare's boolean type survives `neg` was not confirmed in Burst's source.

## 3. IL2CPP internal error on `Unsafe.Unbox<T>` with a generic T

- Where to file: Unity Bug Reporter, area IL2CPP.
- Title: IL2CPP player build fails with "IL2CPP Internal Error: Attempt to access method info data on ... when no method info would be passed in" for `Unsafe.Unbox<T>` inside any generic method or generic type
- Versions: Unity 6000.6.11f1, il2cpp.exe of that Editor; IL2CPP Release (per V17-F04 the conversion step does not depend on Master or Release; Master not built), Windows x64, managed stripping Minimal, API compatibility .NET Standard; Mono player runs every form.
- Findings: J09-F10 (CommunityToolkit.HighPerformance 8.4.2 `Box<T>.GetReference`), J09-F17 (generic method), V17-F04 (generic class and struct parameters, unused member of a used generic type); repro project verified 2026-12-21 (twice, the second time on the delivered folder).
- Existing reports: Unity Issue Tracker "Unsafe.Unbox": 0 results; "Attempt to access method info data": 1 result (an open IL2CPP issue about "fatal error C1001" with Visual Studio 2026, unrelated). No match. Recheck 2026-12-21 (see method above): "Unsafe.Unbox", "Unbox", "Unsafe" (Editor and Burst package), "Attempt to access method info" and the "IL2CPP" list: no match. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): still fails; same batch check, exit code 1, the same "IL2CPP Internal Error: Attempt to access method info data on T& UnboxRepro::UnboxM<System.Int32>(System.Object) for T with Method when no method info would be passed in" with the same stack (the stripped assembly path now has an extra `x64` folder); upgrade changed only the IDE packages (rider 3.1.2, visualstudio 2.0.29) and added built-in modules. Mono control not re-run.

### Repro project

Folder `bug-repros/03-il2cpp-unsafe-unbox` (the smallest form, J09-F17 and the V17-F04 control).

Files:

- `Assets/UnboxRepro.cs`:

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

- `Assets/Main.unity`: one GameObject `UnboxRepro` holding the `UnboxRepro` component.
- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages: none added (the fresh `-createProject` manifest: `com.unity.ide.rider` 3.1.0, `com.unity.ide.visualstudio` 2.0.26, built-in modules). No asmdef.

Settings changed from a fresh project:

- Player > Other Settings (Standalone): Scripting Backend IL2CPP (`scriptingBackend: Standalone: 1`), C++ Compiler Configuration Release (`il2cppCompilerConfiguration: Standalone: 1`), Managed Stripping Level Minimal (`managedStrippingLevel: Standalone: 4`). API Compatibility Level is the fresh default (.NET Standard).
- Build Settings scene list: `Assets/Main.unity`.
- Development Build off (fresh default).

Steps (Editor UI):

1. Open the project with 6000.6.11f1 (Windows Build Support (IL2CPP) installed).
2. File > Build Profiles > Windows (active platform; Architecture x64) > Build, to any folder outside the project.
3. The build fails; the Console shows the IL2CPP internal error below.
4. Control: Edit > Project Settings > Player > Other Settings > Scripting Backend: Mono, build and run; the player log (`Player.log` in `LocalLow\DefaultCompany\03-il2cpp-unsafe-unbox`) prints `unbox method int=42`.

Batch check:

```
Unity.exe -batchmode -nographics -projectPath <project> -buildTarget Win64 -buildWindows64Player <outside>\p.exe -logFile <log> -quit
```

Check:

- Expected: the build succeeds and the player prints `unbox method int=42`, as the Mono player does.
- Actual: Unity exits with code 1 after about 57-69 s (whole batch run); the Editor log shows:

```
Error: IL2CPP error for method 'T& UnboxRepro::UnboxM(System.Object)' in assembly '<project>\Library\Bee\artifacts\WinPlayerBuildProgram\ManagedStripped\Assembly-CSharp.dll'
System.InvalidOperationException: IL2CPP Internal Error: Attempt to access method info data on T& UnboxRepro::UnboxM<System.Int32>(System.Object) for T with Method when no method info would be passed in
   at Unity.IL2CPP.SharedRuntimeMetadataAccess.AssertMissedHiddenMethodInfoCollection(MemberReference, GenericContextUsage) + 0x1fc
   at Unity.IL2CPP.SharedRuntimeMetadataAccess.GetRGCTXAccess(TypeReference, MethodReference) + 0x8c
   at Unity.IL2CPP.SharedRuntimeMetadataAccess.RetrieveType(TypeReference, MethodReference, Func`1, Func`2, Func`2, RuntimeGenericContextInfo, GenericSharingAnalysisResults) + 0x27
   at Unity.IL2CPP.SharedRuntimeMetadataAccess.TypeInfoFor(TypeReference, TypeDataRequired) + 0x10a
   at Unity.IL2CPP.IntrinsicRemap.GetUnsafeUnboxArguments(IGeneratedMethodCodeWriter, IntrinsicRemap.IntrinsicCall, ResolvedMethodInfo, MethodReference, RuntimeMetadataSupport) + 0xbf
...
Build Finished, Result: Failure.
```

- Control (same project, Scripting Backend Mono, same command): `Build Finished, Result: Success.`, exit 0; the player started with `-batchmode -nographics -logFile <log>` logged `unbox method int=42` (it does not quit by itself).

### Other failing forms (V17-F04, not in the repro project)

Each built alone, they fail the same way:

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
- Actual: the build fails in il2cpp conversion with the internal error shown under Repro project (there for `UnboxRepro::UnboxM<System.Int32>`, "for T with Method"). For a class or struct type parameter the message ends "for T with Type when no method info would be passed in", naming e.g. ``Probe/UBoxC`1<System.Int32>::Get(System.Object)`` (V17-F04; `Probe` was the probe's class name).
- A concrete `Unsafe.Unbox<int>(object)` converts and runs (J09-F10). A library that wraps `Unsafe.Unbox` generically breaks the build as soon as the type is instantiated: CommunityToolkit.HighPerformance 8.4.2 `Box<int> b = 41; b.GetReference()++;` fails with the same error on ``T& CommunityToolkit.HighPerformance.BoxExtensions::GetReference<System.Int32>(...)`` (J09-F10).

### Workaround

In code that must build with IL2CPP, call `Unsafe.Unbox<T>` only with a concrete value type, in no generic method and in no member of a generic class or struct; otherwise unbox with a `(T)obj` cast (a copy) or keep the value in a class field.

### Open

- Other Unity versions not checked besides the 6000.7.1f1 retest; Master configuration not built; platforms other than Windows x64 not built for this repro. The repro project holds only the smallest form; the class and struct forms above were built in V17-F04.
- The converter's source was not read; the RGCTX explanation is inferred from the error text and stack.

## 4. Test Framework: every test player is built with the Checked variant and explicit null checks, and nothing in the run output says so

- Where to file: Unity Bug Reporter, package Test Framework (`com.unity.test-framework` 1.8.0); the run-info part concerns Performance Testing (`com.unity.test-framework.performance` 6.6.0).
- Title: Test Framework 1.8.0 builds every test player with the Checked managed code variant and explicit null checks, overriding the project's Release variant, while the run info reports only "Development": false
- Versions: Unity 6000.6.11f1, Test Framework 1.8.0 (Editor built-in), Performance Testing 6.6.0; Windows x64 players, Mono and IL2CPP Master; batch mode `-runTests -testPlatform StandaloneWindows64`.
- Findings: V19-F05 (step 2 and step 5); related V11-F01, O02-F09, O02-F10, Z001-F01; repro project verified 2026-12-21 (Mono; the last run on the delivered folder).
- Existing reports: Unity Issue Tracker "test player explicit null checks": 0 results; "Managed Code Variant": 7 results, none about the Test Framework. No match. Recheck 2026-12-21 (see method above): "Checked", "variant", "player" and "null checks" with the Test-Framework package filter (only DSTR-558, an `Assert.ThrowsAsync` hang, Closed), "Checked variant", "explicit null checks", "test player Checked" and "Managed Code Variant": no match. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces with Test Framework 1.9.0 (built in; the upgrade moved it from 1.8.0). `ModifyOptions` logs `variant=Checked explicitNullChecks=True`, the player logs `defines=[ENABLE_PROFILER UNITY_INCLUDE_INSTRUMENTATION UNITY_ENABLE_CHECKS]`, the control logs `defines=[]`, and the project keeps `Standalone: 3`.

### Repro project

Folder `bug-repros/04-testframework-checked-variant`.

Files:

- `Assets/Tests/VariantTests.asmdef`:

```json
{ "name": "VariantTests", "references": ["UnityEngine.TestRunner"], "overrideReferences": true, "precompiledReferences": ["nunit.framework.dll"], "autoReferenced": false, "defineConstraints": ["UNITY_INCLUDE_TESTS"] }
```

- `Assets/Tests/VariantTests.cs` (one play-mode test that logs the player's build symbols):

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

- `Assets/TestBuild/TestBuild.asmdef`:

```json
{ "name": "TestBuild", "references": ["UnityEditor.TestRunner", "UnityEngine.TestRunner"], "includePlatforms": ["Editor"], "overrideReferences": true, "precompiledReferences": ["nunit.framework.dll"], "autoReferenced": false, "defineConstraints": ["UNITY_INCLUDE_TESTS"] }
```

- `Assets/TestBuild/NonDevTestPlayer.cs` (makes the test player non-development and not auto-run, built to `Builds/TestPlayer/TestPlayer.exe`, logs what `ModifyOptions` sees; with the environment variable `REPRO_RELVAR=1` it sets the variant back to Release, the control):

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
        // Exit on the next update (the pattern in TestPlayerBuildModifierAttribute's docs), so the launcher restores the project's variant first.
        if (s_Running && Application.isBatchMode) EditorApplication.update += () => EditorApplication.Exit(0);
    }
}
```

- The `.meta` files Unity generated, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`. No scene (the Test Framework makes its own).

Packages: `com.unity.test-framework` 1.8.0 added to the manifest (resolves as `"source": "builtin"` from the Editor); everything else as `-createProject` wrote it (`com.unity.ide.rider` 3.1.0, `com.unity.ide.visualstudio` 2.0.26, built-in modules). Performance Testing is not in the project.

Settings changed from a fresh project: Player > Other Settings (Standalone) > Managed Code Variant: Release (`managedCodeVariant: Standalone: 3`; fresh projects store `{}`). Explicit null checks off and scripting backend Mono are the fresh defaults.

Steps (command line, Editor closed; the Editor UI route, Window > General > Test Runner > play mode > run in a Windows player, was not exercised: with the modifier the player does not start by itself, so it would be started by hand as in step 2, and its log is `Player.log` in `LocalLow\DefaultCompany\04-testframework-checked-variant`):

1. `Unity.exe -batchmode -projectPath <project> -runTests -testPlatform StandaloneWindows64 -logFile <editor log>`. The Editor builds the test player to `<project>/Builds/TestPlayer/TestPlayer.exe` and exits with 0 (about 45 s with an existing Library).
2. `<project>/Builds/TestPlayer/TestPlayer.exe -batchmode -nographics -logFile <player log>`. It runs the test, logs the line, then keeps running: close it.
3. Control: delete `Builds`, `set REPRO_RELVAR=1` in the same prompt, repeat steps 1 and 2.

Each run leaves an `Assets/InitTestScene<guid>.unity` (+ `.meta`), because the Editor exits before the run ends; delete it afterwards.

Batch check: the commands in steps 1 and 2.

Check:

- Expected: the test player uses the project's Release variant (no variant symbols), or the run output says that the variant and explicit null checks were overridden.
- Actual, Editor log (what `ITestPlayerBuildModifier.ModifyOptions` sees although the project stores Release):

```
REPRO in ModifyOptions: variant=Checked explicitNullChecks=True
Build Finished, Result: Success.
```

  Player log:

```
VARIANTPROBE isDebugBuild=False defines=[ENABLE_PROFILER UNITY_INCLUDE_INSTRUMENTATION UNITY_ENABLE_CHECKS]
```

  The Editor log has no other line naming the managed code variant or explicit null checks.
- Control (`REPRO_RELVAR=1`): Editor log `REPRO in ModifyOptions: variant=Checked explicitNullChecks=True` (the modifier then sets Release); player log `VARIANTPROBE isDebugBuild=False defines=[]`.
- After each run `ProjectSettings.asset` still stores `managedCodeVariant: Standalone: 3` (the launcher restored it).

### Expected vs actual

- Expected: the test player uses the project's Release variant (no variant symbols), or the override is reported in the run output.
- Actual: Test Framework 1.8.0's `PlayerLauncherContextSettings` (`UnityEditor.TestRunner/TestLaunchers/PlayerLauncherContextSettings.cs` L98-103) calls `PlayerSettings.SetManagedCodeVariant(target, ManagedCodeVariant.Checked)` (source comment: "Test players should have checks enabled so assertions fire") and sets `EditorUserBuildSettings.explicitNullChecks = true` for every test player, restoring both afterwards in `Dispose` (L125-126). The override is already in place when `ITestPlayerBuildModifier.ModifyOptions` runs (`variant=Checked explicitNullChecks=True`, repro project). The non-development players built from the Release-variant project logged `isDebugBuild=False defines=[ENABLE_PROFILER UNITY_INCLUDE_INSTRUMENTATION UNITY_ENABLE_CHECKS]` (Mono and IL2CPP Master). The Performance Testing run info (`##performancetestruninfo2:` in the player's NUnit XML) carried `"Development":false` and no managed code variant, IL2CPP code generation, C++ compiler configuration, explicit null checks, stripping level or Burst settings.
- Setting `PlayerSettings.SetManagedCodeVariant(NamedBuildTarget.Standalone, ManagedCodeVariant.Release)` and `explicitNullChecks = false` inside `ModifyOptions` produced players with `defines=[]`; the launcher's cleanup still restored the project's values. That holds only if the modifier's `IPostBuildCleanup.Cleanup` exits the Editor on the next update (as the delivered `NonDevTestPlayer` does): with an immediate `EditorApplication.Exit(0)` in `Cleanup`, the Editor quit inside `ExecutePostBuildCleanupMethods`, before `PlayerLauncherContextSettings.Dispose` ran (`PlayerLauncher.cs` L63-84), and the forced value was saved into the project (`managedCodeVariant: Standalone: 1`, Checked).
- Consequence seen in V19-F05: in Checked non-development players `Is.Not.AllocatingGCMemory()` passed an allocating canary, and `.GC()` failed its test with `[Assert] GC.Alloc ProfilerRecorder must be valid for the GC measurements`.

### Workaround

In an `ITestPlayerBuildModifier.ModifyOptions`, set the managed code variant back to Release and `EditorUserBuildSettings.explicitNullChecks = false`; if the modifier's cleanup exits the Editor, exit on the next update so the launcher restores the project's values first; record the build settings from the build script (for example a `StreamingAssets` JSON), not from the run info.

### Open

- Whether the Test Framework documentation states this override was not checked by the findings, so the report does not claim it is undocumented; it asks that the override be visible in the run output or controllable.
- Whether a test player started with `AutoRunPlayer` (Test Runner default, Development on) behaves differently was not part of V19-F05; only non-development players were checked for the symbols.
- The repro project ran Mono only; IL2CPP Master (V19-F05) was not repeated. The run-info part (Performance Testing 6.6.0, `##performancetestruninfo2:`) is not in the project: it needs a second package, a `[Test, Performance]` test and a player-side `ITestRunCallback` that saves the NUnit XML (V19's route).

## 5. Profiling Core 1.0.3: `ProfilerMarker<TP1..TP3>` and `ProfilerCounter<T>` constructors crash Instrumented non-development players

- Where to file: Unity Bug Reporter, package Profiling Core (`com.unity.profiling.core` 1.0.3); possibly also the engine's `ProfilerUnsafeUtility.SetMarkerMetadata`.
- Title: Constructing `ProfilerMarker<T>` (1-3 parameters) or `ProfilerCounter<T>` from Profiling Core 1.0.3 crashes a non-development Instrumented-variant player with an access violation in `ProfilerUnsafeUtility.SetMarkerMetadata`
- Versions: Unity 6000.6.11f1, Profiling Core 1.0.3; Windows x64 players, Mono and IL2CPP Master, non-development, managed code variant Instrumented; players started with `-batchmode -nographics`.
- Findings: V21-F04 (runs and package source), V19-F03 (`CreateMarker` returns a null marker in a non-development player); repro project verified 2026-12-21 (Mono; twice, the second time on the delivered folder).
- Existing reports: Unity Issue Tracker "SetMarkerMetadata", "ProfilerMarker crash" and "ProfilerMarker Instrumented": 0 results each; "Profiling Core": 98 results, none about these constructors in the first page (Profiler window and module issues). No match found. Recheck 2026-12-21 (see method above): "ProfilerMarker" (2: job timing data, Fixed in 6000.6.0a7; `Begin` on a worker thread logging PersistentManager errors, 7.0), "ProfilerCounter", "SetMarkerMetadata", "ProfilerMarker Instrumented" and "Profiling Core": no match. The tracker has no Profiling Core package filter. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces with Profiling Core 1.0.3 (now built into the Editor, `"source": "builtin"`). In the Instrumented non-development Mono player, c1, c2, c3 and cnt exit -1073741819 at `before construct` with `SetMarkerMetadata_Injected` in the crash stack; cntv exits 0. Release-variant control not re-run.

### Repro project

Folder `bug-repros/05-profiling-core-marker-crash`.

Files:

- `Assets/Repro/PcRepro.cs` (one object per player start, chosen with `-case`, default `c1`; `Step` appends a line to the steps file, `-steps`, default `steps.txt` in `Application.persistentDataPath`, before and after each risky call, so a crash still shows the last step reached):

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

- `Assets/Main.unity`: one GameObject `PcRepro` holding the `PcRepro` component.
- The `.meta` files (`Assets/Repro.meta` included), `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`. No Editor script: the variant is set in Player settings.

Packages: `com.unity.profiling.core` 1.0.3 as a registry reference (`"com.unity.profiling.core": "1.0.3"`; `packages-lock.json` records `"source": "registry"`); everything else as `-createProject` wrote it (`com.unity.ide.rider` 3.1.0, `com.unity.ide.visualstudio` 2.0.26, built-in modules).

Settings changed from a fresh project:

- Player > Other Settings (Standalone) > Managed Code Variant: Instrumented (`managedCodeVariant: Standalone: 2`; fresh projects store `{}`).
- Build Settings scene list: `Assets/Main.unity`.
- Development Build off and Scripting Backend Mono: fresh defaults.

Steps (Editor UI):

1. Open the project with 6000.6.11f1. Edit > Project Settings > Player > Other Settings shows Managed Code Variant Instrumented.
2. File > Build Profiles > Windows (Development Build off) > Build, to a folder outside the project.
3. Start the built player (double-click, or from a prompt with `-batchmode -nographics -case c1`). It crashes at once; the crash log and `Player.log` in `LocalLow\DefaultCompany\05-profiling-core-marker-crash` show `SetMarkerMetadata` under `PcRepro:Start ()`; `steps.txt` in that folder ends at `step c1 before construct`.
4. Repeat with `-case c2`, `c3`, `cnt` (crash) and `cntv` (runs, quits).
5. Control: set Managed Code Variant to Release, build, run `-case c1`: no crash.

Batch check:

```
Unity.exe -batchmode -nographics -projectPath <project> -buildTarget Win64 -buildWindows64Player <outside>\p.exe -logFile <log> -quit
<outside>\p.exe -batchmode -nographics -logFile <player log> -case c1 -steps <file>     (then c2, c3, cnt, cntv)
```

Check:

- Expected: construction succeeds; without a profiler the marker is inert, as a plain `ProfilerMarker` is.
- Actual (Instrumented, non-development, Mono):

| case | exit code | last line in the steps file |
| --- | --- | --- |
| c1 `ProfilerMarker<int>` | -1073741819 | `step c1 before construct` |
| c2 `ProfilerMarker<int, int>` | -1073741819 | `step c2 before construct` |
| c3 `ProfilerMarker<int, int, float>` | -1073741819 | `step c3 before construct` |
| cnt `ProfilerCounter<int>` | -1073741819 | `step cnt before construct` |
| cntv `ProfilerCounterValue<int>` | 0 | `step cntv done` |

  Every crashing run's steps file starts with `supported=False plainHandle=False`. Player log, c1 (addresses differ per run; c2, c3 and cnt show the same two `SetMarkerMetadata` frames):

```
Crash!!!
...
0x00007FF8B4735728 (UnityPlayer) (function-name not available)
0x0000014F5422A1EA (UnityEngine.CoreModule) (wrapper managed-to-native) Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility:SetMarkerMetadata_Injected (intptr,int,UnityEngine.Bindings.ManagedSpanWrapper&,byte,byte)
0x0000014F5422A093 (UnityEngine.CoreModule) Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility:SetMarkerMetadata (intptr,int,string,byte,byte)
0x0000014F542252DB (Assembly-CSharp) PcRepro:Start ()
```

- Control (Release variant, same project and command): `c1` and `cnt` exit 0 with `step ... constructed` and `step ... done`.

### Expected vs actual

- Expected: construction succeeds; in a player without a profiler connection the marker is inert, as a plain `ProfilerMarker` is.
- Actual (Mono and IL2CPP Master in V21-F04, Mono in the repro project; non-development, Instrumented): `ProfilerMarker<int>`, `<int, int>`, `<int, int, float>` and `ProfilerCounter<int>` each crash the player at construction: exit code -1073741819 (access violation), the step file stops at "before construct", and the crash stack in the player log has `ProfilerUnsafeUtility.SetMarkerMetadata` (Mono: `SetMarkerMetadata_Injected` wrapper) directly under the method that holds the inlined constructor. A static class with such markers in static fields crashes in its static constructor. `ProfilerCounterValue<int>` runs.
- Runs: Development Build with the Release variant (Mono, IL2CPP Master) and non-development Release variant (Mono) run every case.
- Package source (1.0.3 tarball, `Runtime/`): every constructor of `ProfilerMarker<TP1>` (`ProfilerMarker1Param.cs` L48-49, L65-66), `ProfilerMarker<TP1, TP2>` (`ProfilerMarker2Params.cs` L63-65, L83-85), `ProfilerMarker<TP1, TP2, TP3>` (`ProfilerMarker3Params.cs` L69-72, L92-95) and `ProfilerCounter<T>` (`ProfilerCounter.cs` L44-45) calls `ProfilerUnsafeUtility.SetMarkerMetadata(m_Ptr, ...)` right after `m_Ptr = ProfilerUnsafeUtility.CreateMarker(...)`, inside `#if ENABLE_PROFILER`, with no test of `m_Ptr`. Both Instrumented players report `Profiler.supported` False and a zero handle for a plain `ProfilerMarker` (V19-F03); the Instrumented variant defines `ENABLE_PROFILER`, so the constructor bodies compile in.

### Workaround

Do not construct these types in Instrumented non-development builds: guard them with `#if DEVELOPMENT_BUILD || UNITY_EDITOR`, or use a wrapper that checks `CreateMarker`'s result before `SetMarkerMetadata`.

### Open

- Only Profiling Core 1.0.3 was checked. Whether the fix belongs in the package (check `m_Ptr`) or in the engine (`SetMarkerMetadata` accepting the null marker) is Unity's call; the finding names both.
- The Release-variant non-development check ran on Mono only. The repro project ran Mono only; IL2CPP Master (V21-F04) was not repeated.

## 6a. Enter Play Mode settings: `EditorSettings.enterPlayModeOptionsEnabled` reads False while the file stores 1

- Where to file: Unity Bug Reporter, area Editor (Enter Play Mode settings / scripting).
- Title: `EditorSettings.enterPlayModeOptionsEnabled` returns False for a project whose `EditorSettings.asset` stores `m_EnterPlayModeOptionsEnabled: 1`
- Versions: Unity 6000.6.11f1 Windows Editor; in V22-F07 also projects created with 6000.1.3f1, 6000.3.22f1 and 6000.4.1f1, read before and after upgrading to 6000.6.11f1.
- Findings: V22-F07; repro project verified 2026-12-21 (twice, the second time on the delivered folder).
- Split from the combined draft 6 (Mark, 2026-12-21): this is the bug report (the API disagrees with the file); the documentation part is report 6b.
- Existing reports (related, not duplicates): Unity Issue Tracker "enterPlayModeOptionsEnabled": 2 results. UUM-138521 "EnterPlayModeOptions doesn't take effect if user manually modifies m_EnterPlayModeOptionsEnabled to 0" (Fixed in 6000.6.0a4, 6000.5.0b5, 6000.4.5f1, 6000.3.14f1, 6000.0.74f1; its actual-result note says enabled/disabled options are no longer a concept), https://issuetracker.unity.com/issues/7424/enterplaymodeoptions-doesnt-take-effect-if-user-manually-modifies-menterplaymodeoptionsenabled-to-0 . The second result, UUM-168515, is cited in report 6b. Recheck 2026-12-21 (see method above): "enterPlayModeOptionsEnabled" gives the same 2 results. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces. With the 6000.6.11f1 project's file unchanged (`m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 0`), the log shows `EPMREPRO editor=6000.7.1f1 enterPlayModeOptionsEnabled=False enterPlayModeOptions=None (0)`.

### Repro project

Folder `bug-repros/06a-epm-options-enabled-false`.

Files:

- `Assets/Editor/EpmRepro.cs` (an Editor script is needed: no Editor UI shows `enterPlayModeOptionsEnabled`):

```csharp
using UnityEditor;
using UnityEngine;

public static class EpmRepro
{
    // Menu for the Editor UI; batch mode: -executeMethod EpmRepro.Log -quit
    [MenuItem("Repro/Log Enter Play Mode Settings")]
    public static void Log()
    {
        Debug.Log($"EPMREPRO editor={Application.unityVersion} enterPlayModeOptionsEnabled={EditorSettings.enterPlayModeOptionsEnabled} enterPlayModeOptions={EditorSettings.enterPlayModeOptions} ({(int)EditorSettings.enterPlayModeOptions})");
    }
}
```

- The `.meta` files (`Assets/Editor.meta` included), `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*` as `-createProject` wrote them.

Packages: none added (the fresh `-createProject` manifest: `com.unity.ide.rider` 3.1.0, `com.unity.ide.visualstudio` 2.0.26, built-in modules).

Settings changed from a fresh project: none. The point is the created project's own `ProjectSettings/EditorSettings.asset`, which stores:

```
  m_EnterPlayModeOptionsEnabled: 1
  m_EnterPlayModeOptions: 0
```

Steps (Editor UI):

1. Open `ProjectSettings/EditorSettings.asset` in a text editor: `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 0`.
2. Open the project with 6000.6.11f1. Menu Repro > Log Enter Play Mode Settings.
3. The Console shows `EPMREPRO editor=6000.6.11f1 enterPlayModeOptionsEnabled=False enterPlayModeOptions=None (0)`.

Batch check:

```
Unity.exe -batchmode -createProject <project> -quit
(add Assets/Editor/EpmRepro.cs)
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod EpmRepro.Log -logFile <log> -quit
```

Check:

- Expected: `enterPlayModeOptionsEnabled` returns True, matching the stored `m_EnterPlayModeOptionsEnabled: 1`, or the documentation says what the property returns now.
- Actual (Editor log, both runs):

```
EPMREPRO editor=6000.6.11f1 enterPlayModeOptionsEnabled=False enterPlayModeOptions=None (0)
```

  The file is unchanged after the run. The script compiles without warnings.

### Expected vs actual

- File (the `-createProject` projects of all four Editor versions, V22-F07): `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 0`.
- API: `enterPlayModeOptionsEnabled=False enterPlayModeOptions=None` in the creating Editor, and again in 6000.6.11f1 after upgrading the 6000.1/6000.3/6000.4 projects (file unchanged by the upgrade; V22-F07). Expected: the API value matches the stored 1, or the documentation says what the property returns now.
- In 6000.6.11f1 the property carries no `[Obsolete]` attribute (reflection on `UnityEditor.CoreModule.dll`: only `StaticAccessorAttribute("GetEditorSettings()")`).

### Workaround

Read `EditorSettings.enterPlayModeOptions` (or Project Settings > Editor > Enter Play Mode Settings), not `enterPlayModeOptionsEnabled`; in report 6b's runs `enterPlayModeOptions` matched the observed behaviour.

### Open

- Whether `enterPlayModeOptionsEnabled` is meant to be obsolete in 6.x (UUM-138521's note says enabled/disabled options are no longer a concept) is open; it is not marked `[Obsolete]` in 6000.6.11f1.
- The repro project checks only the 6000.6.11f1 `-createProject` project; the upgraded 6000.1/6000.3/6000.4 projects (V22-F07) were not re-checked.

## 6b. Documentation: projects created with `-createProject` in 6000.6.11f1 reload the domain on entering Play mode, against the Manual's statement for 6.5

- Where to file: Unity Bug Reporter, documentation report on the Manual pages `domain-reloading`, `configurable-enter-play-mode` and `UpgradeGuideUnity65` (which Bug Reporter area takes documentation reports was not checked).
- Title: The Manual says entering Play mode does not reload the domain by default from 6.5, but a project created with `-createProject` in 6000.6.11f1 stores `m_EnterPlayModeOptions: 0` and reloads the domain, while the bundled URP Blank template stores `DisableDomainReload`
- Versions: Unity 6000.6.11f1 Windows Editor; in V22-F07 also project creation with 6000.1.3f1, 6000.3.22f1 and 6000.4.1f1.
- Findings: V22-F07, V24-F09 (bundled Hub templates); A01-F21 (the Manual's statement); repro project verified 2026-12-21 (twice, the second time on the delivered folder).
- Split from the combined draft 6 (Mark, 2026-12-21): this is the documentation report (the default depends on how the project was created); the API part is report 6a.
- Existing reports (related, not duplicates): UUM-168515 "Enter Play Mode switches to Reload Scene only when opening a project whose EditorSettings.asset has no Enter Play Mode fields" (Open; reproducible 6000.7.0b7 and later, not with 6000.6.11f1; cites a 7000.0 release note that the new default applies only to projects without an `EditorSettings.asset`), https://issuetracker.unity.com/issues/29433/enter-play-mode-switches-to-reload-scene-only-when-opening-a-project-whose-editorsettingsasset-has-no-enter-play-mode-fields (found with the "enterPlayModeOptionsEnabled" search, see 6a). "domain reload default new project": 16 results, no match. Recheck 2026-12-21 (see method above): "createProject domain reload" (0), "Reload Domain default new project" (16) and "domain reload Enter Play Mode" (25): no match beyond UUM-168515. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): partly fixed. A fresh 6000.7.1f1 `-createProject` project stores `m_EnterPlayModeOptions: 1` and logs `enter #1`, `enter #2` (no domain reload). The 6000.6.11f1 repro project, opened in 6000.7.1f1, still logs `enterPlayModeOptions=None (0)` and `enter #1` twice. The 6000.7 Manual pages `domain-reloading` and `configurable-enter-play-mode` still state "off by default" without saying which projects get it; the 6000.7 copy of the 6.5 upgrade guide no longer mentions Enter Play Mode. See Expected vs actual.

### Repro project

Folder `bug-repros/06b-createproject-domain-reload-docs`.

Files:

- `Assets/Scripts/ReloadProbe.cs` (a static counter that no code resets, logged on every Play mode entry: without a domain reload the second entry logs `enter #2`, with one it logs `enter #1` again):

```csharp
using UnityEngine;

public static class ReloadProbe
{
    // Never reset by code: it keeps counting across Play sessions only if entering Play mode does not reload the domain.
    static int s_Session;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        s_Session++;
        Debug.Log($"RELOADPROBE enter #{s_Session}");
    }
}
```

- The `.meta` files (`Assets/Scripts.meta` included), `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*` as `-createProject` wrote them. No scene needed (an untitled scene works).

Packages: none added (the fresh `-createProject` manifest: `com.unity.ide.rider` 3.1.0, `com.unity.ide.visualstudio` 2.0.26, built-in modules).

Settings changed from a fresh project: none. The created project's `ProjectSettings/EditorSettings.asset` stores `m_EnterPlayModeOptionsEnabled: 1` and `m_EnterPlayModeOptions: 0` (`EnterPlayModeOptions.None`: domain and scene reload).

Steps (Editor UI):

1. Open the project with 6000.6.11f1 (it opens an untitled scene).
2. Press Play; the Console shows `RELOADPROBE enter #1`. Stop.
3. Press Play again; the Console shows `RELOADPROBE enter #1` again: the domain was reloaded, against the Manual's "off by default from 6.5".
4. Edit > Project Settings > Editor > Enter Play Mode Settings shows the project's setting (stored as `m_EnterPlayModeOptions: 0`).
5. Optional comparison: close the Editor, replace `ProjectSettings/EditorSettings.asset` with the one inside the Editor's bundled URP template (`Editor/Data/Resources/PackageManager/ProjectTemplates/com.unity.template.urp-blank-17.2.6.tgz` in the Editor install, path `package/ProjectData~/ProjectSettings/EditorSettings.asset`, which stores `m_EnterPlayModeOptions: 1`), repeat steps 2 and 3: the second entry logs `enter #2`.

Batch check (`EpmTwice.Run` is a verification-only Editor script, not in the project: copied to `Assets/Editor/` for each run and removed afterwards; it logs `EditorSettings.enterPlayModeOptions`, opens an empty scene, enters and exits Play mode twice, and quits the Editor):

```
Unity.exe -batchmode -createProject <project> -quit
(add Assets/Scripts/ReloadProbe.cs)
Unity.exe -batchmode -projectPath <project> -executeMethod EpmTwice.Run -logFile <log>     (no -quit; the driver exits)
```

Check:

- Expected (Manual, A01-F21): a new 6.6 project does not reload the domain on entering Play mode; or the Manual says which projects get the new default.
- Actual, `-createProject` project (Editor log, both runs):

```
EPMTWICE editor=6000.6.11f1 enterPlayModeOptions=None (0)
Begin MonoManager ReloadAssembly
RELOADPROBE enter #1
Begin MonoManager ReloadAssembly
RELOADPROBE enter #1
EPMTWICE done
```

- Comparison, the same project with the URP Blank template's `EditorSettings.asset` (file restored afterwards), no `Begin MonoManager ReloadAssembly` between the two entries:

```
EPMTWICE editor=6000.6.11f1 enterPlayModeOptions=DisableDomainReload (1)
RELOADPROBE enter #1
RELOADPROBE enter #2
EPMTWICE done
```

### Expected vs actual

- File (the `-createProject` projects of all four Editor versions, V22-F07): `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 0`.
- Behaviour in a fresh 6000.6.11f1 `-createProject` project: the domain reloads on every Play mode entry (repro project above; in V22-F07 the C# 9 module initializer also ran again before each entry). The Manual (A01-F21) says entering Play mode does not reload the domain by default from 6.5. Expected: either no reload for a new 6.6 project, or the Manual says which projects get the new default.
- 6000.7.1f1 (retest 2026-12-21): a fresh `-createProject` project now stores `m_EnterPlayModeOptions: 1` (`DisableDomainReload`) and does not reload the domain (`enter #1`, `enter #2`), so new 6.7 projects match the Manual. A project created in 6000.6.11f1 keeps `None (0)` when opened in 6000.7.1f1 and still reloads. The 6000.7 Manual pages `domain-reloading` and `configurable-enter-play-mode` still say the domain is not reloaded by default, without saying which projects get that default (new projects only, or projects without the Enter Play Mode fields in `EditorSettings.asset`, as UUM-168515 describes). So the documentation gap remains in 6.7: projects created in 6.5 or 6.6 with `-createProject` keep reloading.
- The two Hub templates bundled with 6000.6.11f1 (`com.unity.template.urp-blank-17.2.6`, `com.unity.template.2d-cross-platform-2d-7.0.0`) store `m_EnterPlayModeOptionsEnabled: 1` and `m_EnterPlayModeOptions: 1` (`DisableDomainReload`); a project with the URP template's `EditorSettings.asset` read `True` / `DisableDomainReload` (V24-F09) and did not reload the domain (V24-F09, repro project). So the default depends on how the project was created.

### Workaround

Do not rely on a default: check Project Settings > Editor > Enter Play Mode Settings, or set `EditorSettings.enterPlayModeOptions` explicitly.

### Open

- The Hub's own project creation from the templates was not run (template files read; their settings file tested in another project).
- Other Editor versions (6000.1.3f1, 6000.3.22f1, 6000.4.1f1) were not re-run in the repro project.

## 7. Burst: reading a `static readonly string` in a job crashes release players

- Where to file: Unity Bug Reporter, area Burst.
- Title: Burst job that reads a `static readonly string` (through `Debug.Log` or a `FixedString64Bytes` assignment) crashes Windows x64 Mono and IL2CPP Master release players with an access violation in Burst's static initializer and no build diagnostic; in the Editor the job throws `NullReferenceException`
- Versions: Unity 6000.6.11f1, Burst 2.0.0 AOT (default targets; the players ran the AVX2 code; safety checks off in the player), `com.unity.collections` 6.6.0; Windows x64 players, non-development, Mono and IL2CPP Master; Editor: Burst JIT, default Editor Burst options (safety checks on). Host for the repro: Windows 10 19045 x64, Intel Core i7-5930K (AVX2).
- Findings: V23-F02 (players and Editor); B03-F09 (mechanism from the compile-time evaluator); merged rule BURST-04; repro project verified 2026-12-21 (final check on the delivered folder).
- Existing reports: Unity Issue Tracker "static readonly string Burst": 0 results. No match. Recheck 2026-12-21 (see method above): "static readonly string", "readonly string", "static readonly" with the Burst package filter (BUR-1952, static constructor code called from Burst, Fixed in 1.8.0-pre.2) and "string Burst job crash": no match. The Burst 1.8 changelog's static readonly fixes concern arrays and constants, not strings. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces (Mono player and Editor; IL2CPP not rerun); Burst 2.0.0, compiler build a6503e3c, `com.unity.collections` upgraded to 6.7.0 by the project upgrade; kinds 1 and 2 still crash the Windows x64 Mono player with 0xC0000005 in `burst.initialize.statics..._avx2` with no build diagnostic, and still throw `NullReferenceException` in the Editor; kind 0 still correct.

### Repro project

Folder `bug-repros/07-burst-static-readonly-string`.

Files:

- `Assets/Repro/StrRepro.cs` (the job; `Kind` 0 is the `const string` control; `M23.Managed` is a `[BurstDiscard]` flag that shows whether the job ran as managed code):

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

- `Assets/Repro/StrRunner.cs` (the serialized `Kind` is the Play mode default; a player's `-kind N` argument overrides it):

```csharp
using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

public class StrRunner : MonoBehaviour
{
    public int Kind; // Play mode default; a player's -kind argument overrides it

    unsafe void Start()
    {
        var a = Environment.GetCommandLineArgs(); int kind = Kind;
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

- `Assets/Repro/Repro.asmdef`:

```json
{
    "name": "Repro",
    "references": ["Unity.Burst", "Unity.Collections", "Unity.Mathematics"],
    "allowUnsafeCode": true
}
```

- `Assets/Repro.unity`: one GameObject `Runner` with `StrRunner`.
- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages (registry): `com.unity.collections` 6.6.0 and `com.unity.mathematics` 1.4.0 added to the fresh manifest. UPM resolves with them `com.unity.burst` 2.0.0 (the shim), `com.unity.test-framework` 1.8.0, `com.unity.test-framework.performance` 6.6.0, `com.unity.nuget.mono-cecil` 1.11.6 and `com.unity.ext.nunit` 2.1.0.

Settings changed from a fresh project: Build Settings scene list = `Assets/Repro.unity`; `ProjectSettings/SceneTemplateSettings.json` was created by Unity when the scene was made. The delivered project stays on Mono (default), Development Build off, default Burst AOT targets (no `BurstAotSettings_*.json`).

Steps (Editor UI):

1. Open the project in 6000.6.11f1 and open `Assets/Repro.unity`.
2. Editor: select `Runner`, set `Kind` to 0, 1 or 2 in the Inspector, enter Play mode and read the Console.
3. Mono player: File > Build Profiles > Windows (x64, Development Build off) > Build, into a folder outside the project. Run `p.exe -kind 0 -logFile k0.log`, then `-kind 1`, then `-kind 2`, one process each.
4. IL2CPP player: Player Settings > Other Settings > Scripting Backend IL2CPP, C++ Compiler Configuration Master; build and run as in step 3.

Batch check (the scene and the Editor Play mode runs, with `-kind N` on the Editor command line, used temporary Editor scripts, removed afterwards; for IL2CPP, `ProjectSettings.asset` was temporarily set to `scriptingBackend: Standalone: 1`, `il2cppCompilerConfiguration: Standalone: 2` and restored; the final Mono check ran on the delivered folder):

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -buildWindows64Player <outside>\mono\p.exe -logFile <log> -quit
p.exe -kind <0|1|2> -logFile <log>     (one process per kind, 90 s limit)
```

Check:

- Expected: kinds 1 and 2 behave like kind 0, or the build reports that the static field cannot be read.
- Kind 0 (control), Mono and IL2CPP players and Editor: `v23 const`, then `after Run kind=0 burst=True fixedLen=9 first8=v23 cons`; exit code 0.
- Kinds 1 and 2, Mono and IL2CPP Master players: the log ends after `before Run kind=1` (or `kind=2`); exit code -1073741819 (0xC0000005, access violation); the build logs have no Burst error or warning. Player log (the same frames in both backends, in all six crashing runs and the final check):

```
before Run kind=1
Crash!!!
...
0x00007FF8DD0B709F (lib_burst_generated) burst.initialize.statics.baf840f8150b604b0fd300ceb19dd50e_avx2
0x00007FF8DD0B9BD7 (lib_burst_generated) 7948d2da5a93e951608e01728621f39c
```

- Kinds 1 and 2, Editor Play mode: no crash; the job throws, and the runner then prints leftovers of the uninitialized `Malloc` buffer (the job stopped before writing them):

```
before Run kind=1
System.NullReferenceException: Object reference not set to an instance of an object
This Exception was thrown from a job compiled with Burst, which has limited exception support.
0x00007ff942ef14ce (ntdll) KiUserExceptionDispatcher
0x00007ff8b3521423 (Unity) DebugStringToFilePostprocessedStacktrace
...
after Run kind=1 burst=False fixedLen=4294967295 first8=........
```

  (Kind 1 as shown; for kind 2 the fault is inside the Burst job's `Execute` itself.)

### Expected vs actual

- Expected: kinds 1 and 2 behave like the `const string` control (kind 0), or the build reports that the static field cannot be read.
- Kind 0 (control): the log shows `v23 const`; `FixedString64Bytes` length 9, first bytes `v23 cons`.
- Kinds 1 and 2, players: the process dies with an access violation in `burst.initialize.statics...` inside `lib_burst_generated` (repro project above). The build log has no Burst error or warning for this job. V23-F02 recorded exit code 139 for both backends (V23's run files do not record how it was read, and no V23 log contains "segmentation fault", V34-F05); the repro project's Mono and IL2CPP players exit with -1073741819 (0xC0000005) and log `Crash!!!` without that text.
- Kinds 1 and 2, Editor: no crash; the job throws `System.NullReferenceException` "thrown from a job compiled with Burst" (repro project). V23-F02's Editor runs threw the same exception: it is in all four of V23's Editor logs for kinds 1 and 2, and V23-F02's "FixedString of length 0" was its harness's result buffer, cleared before the job (V34-F05).
- B03-F09's mechanism (not re-read in V23): the compile-time evaluator's object address for the string leaks into the generated code as a constant pointer (0x100A, length read from 0x1008) in the never-mapped lowest 64 KB. The faulting address was not read in V23 or in the repro project; the repro project's top Burst frame is the static initializer `burst.initialize.statics..._avx2`.

### Workaround

Use `const string`, or pass the text in through a job field (`FixedString`) set on the main thread.

### Open

- Only Windows x64 players were run; other platforms and Burst versions not tested.
- Why V23-F02 recorded exit code 139 while the repro project shows 0xC0000005 was not checked: V23's run files do not record its players' exit codes. The Editor half is answered (V34-F05): the job throws `NullReferenceException` in the Editor in both runs, and V23's empty FixedString was the harness's cleared buffer.
- Development players and the forced-safety-checks player variant were built in V23 for other probes; whether they crash for this job is not stated in V23-F02.

## 8. CA1873 (NetAnalyzers 10.0.405) flags every `LogCritical` call with arguments, whatever `max_log_level` says

- Status: Not filed (Mark, 2026-12-21): fixed on dotnet/sdk main by PR #54891. The text below is kept as a record; no repro project.
- Where to file: GitHub `dotnet/sdk` (the NetAnalyzers source moved to `src/Microsoft.CodeAnalysis.NetAnalyzers` there; `dotnet/roslyn-analyzers` is archived). Checked read-only with `gh`.
- Existing reports and fixes:
  - https://github.com/dotnet/sdk/issues/53006 "Unexpected CA1873 warnings since 10.0.103" (closed 2026-02-13). Its comments show the same pattern (flagged at all levels except Warning and Error); a maintainer called the Critical case unexpected, and the issue was closed with the cited diagnostics described as by design.
  - https://github.com/dotnet/sdk/pull/54891 "CA1873: Fix log level comparison" (merged into `main` 2026-07-16, milestone 11.0-preview7): changes `logLevel < LogLevelCritical` to `logLevel <= LogLevelCritical`, because the `<` "inadvertantly prevents critical log messages from ever being excluded" by `max_log_level`. This is the Critical defect V24-F02 saw. `gh search prs CA1873 --repo dotnet/sdk` found no `release/10.0.x` backport of it (the only CA1873 backport found is #51839 for #51818).
  - Literal and other cheap arguments being flagged: by design per the maintainers (https://github.com/dotnet/sdk/pull/53027 closed unmerged: the `params object?[]` array is allocated even when logging is off; https://github.com/dotnet/sdk/issues/51903 closed). Not a bug to report.
  - https://github.com/dotnet/sdk/issues/50893 (open, guarded non-extension calls) and https://github.com/dotnet/roslyn-analyzers/issues/7690 (open, `IsEnabled` guard): different cases.
- Recommendation: no new bug report; the Critical defect is already fixed on `main`. Option for Mark: a short issue asking for a 10.0.x servicing backport of #54891 (draft below).
- Versions: Microsoft.CodeAnalysis.NetAnalyzers 10.0.405 (nuget.org), imported into Unity 6000.6.11f1 as a `RoslynAnalyzer` DLL; Unity compiles with Roslyn 4.10, C# 9; `Microsoft.Extensions.Logging` as Unity 6.6 provides it (its version is not recorded in the findings). With NetAnalyzers 9.0.12 the same code gives no CA1873.
- Findings: V24-F02.

### Draft issue text (only if Mark wants the backport request)

Title: Backport "CA1873: Fix log level comparison" (#54891) to 10.0.x

> With Microsoft.CodeAnalysis.NetAnalyzers 10.0.405, CA1873 reports `LogCritical(...)` and `Log(LogLevel.Critical, ...)` calls that pass arguments at every `dotnet_code_quality.CA1873.max_log_level` value we tried (default, `warning`, `Trace`), while `LogWarning` and `LogError` follow the setting. #54891 fixes this on `main` (milestone 11.0-preview7). Could it be backported to a 10.0.x servicing release?
>
> Repro (`.globalconfig` with `is_global = true`, `dotnet_diagnostic.CA1873.severity = warning`, `dotnet_code_quality.CA1873.max_log_level = Trace`):
>
> ```csharp
> using Microsoft.Extensions.Logging;
>
> public sealed class LogLevels
> {
>     private readonly ILogger _logger;
>     public LogLevels(ILogger logger) { _logger = logger; }
>
>     public void Run(LogLevel level)
>     {
>         _logger.LogTrace("t {X}", "a");
>         _logger.LogDebug("d {X}", "a");
>         _logger.LogInformation("i {X}", "a");
>         _logger.LogWarning("w {X}", "a");
>         _logger.LogError("e {X}", "a");
>         _logger.LogCritical("c {X}", "a");
>         _logger.Log(LogLevel.Warning, "lw {X}", "a");
>         _logger.Log(LogLevel.Error, "le {X}", "a");
>         _logger.Log(LogLevel.Critical, "lc {X}", "a");
>         _logger.Log(level, "lv {X}", "a");
>         if (_logger.IsEnabled(LogLevel.Information)) _logger.LogDebug("g {X}", "a");
>     }
> }
> ```
>
> Expected with `max_log_level = Trace`: CA1873 only on `LogTrace`. Actual: CA1873 on `LogTrace`, `LogCritical`, `Log(LogLevel.Critical, ...)` and `Log(level, ...)` (a `LogLevel` parameter, which the analyzer always checks). With `max_log_level = warning`: `LogTrace`, `LogDebug`, `LogInformation`, `LogWarning`, `Log(LogLevel.Warning, ...)`, both Critical forms and `Log(level, ...)` are flagged, `LogError` forms are not. With the default: Trace, Debug, Information and both Critical forms and `Log(level, ...)`.

### Open

- V24-F02 ran inside Unity's compile only; the same code was not built with `dotnet build`. Before posting, run it once in a plain .NET project with NetAnalyzers 10.0.405 (or the current 10.0.x).
- Whether a 10.0.x release after 10.0.405 already contains the fix was not checked (only the PR search above).

## 9. Burst `alignr_epi8` / `mm256_alignr_epi8`: operand order reversed against Intel's `_mm_alignr_epi8`, XML docs copy Intel's wording

- Where to file: Unity Bug Reporter, area Burst (behaviour or documentation).
- Title: Burst `Ssse3.alignr_epi8(a, b, n)` and `Avx2.mm256_alignr_epi8(a, b, n)` treat `a` as the low block (reverse of Intel's `_mm_alignr_epi8`) in both Burst-compiled and managed code, while the XML documentation copies Intel's description
- Versions: Unity 6000.6.11f1, Burst 2.0.0, x86-64; Burst job in the Editor (Burst JIT), Burst Inspector (AVX2, X64_SSE4) and Burst's managed implementation; Mono and IL2CPP Master Windows x64 players (through the validator below). Host for the repro: Windows 10 19045 x64, Intel Core i7-5930K (AVX2).
- Findings: V25-F15 (with V25-F14); repro project verified 2026-12-21.
- Filing (Mark, 2026-12-21): a new report that cites UUM-161683.
- Existing reports: Unity Issue Tracker "alignr": 1 result, related: UUM-161683 "Ssse3.alignr_epi8 and Avx2.mm256_alignr_epi8 return the bytes of the wrong operand when Burst's managed reference implementation is used" (Burst; Open for 7.0.X, In Progress for 7.1.X, Fixed in 6000.7.1f1; reproducible with 6000.0.0f1, 6000.7.0b10, 7000.0.0a16), https://issuetracker.unity.com/issues/27322/ssse3alignrepi8-and-avx2mm256alignrepi8-return-the-bytes-of-the-wrong-operand-when-bursts-managed-reference-implementation-is-used . Its title names only the managed reference implementation; in V25-F15 (6000.6.11f1) the Burst-compiled job and the managed call returned the same bytes (both reversed against Intel). Whether UUM-161683's fix changes the Burst-compiled order too is not known; 6000.7.1f1 was not tested. Recheck 2026-12-21 (see method above): "alignr" (Editor and Burst package) finds only UUM-161683. Verdict: possible duplicate (partial overlap with UUM-161683, Fixed in 6000.7.1f1); whether its fix covers the Burst-compiled order is still open, so Mark decides whether to file or to check 6000.7.1f1 first.
- Retest on 6000.7.1f1 (2026-12-21): Unity 6000.7.1f1 (d6f3d73be958), Burst 2.0.0 built in (compiler commit a6503e3c, 6000.6.11f1 has dac2ac10), same host; a copy of the repro project, Play mode in a batch-mode Editor through a temporary Editor script. Burst on: `alignr burst128: 115,0,1 burst256 lane0: 115,0 lane1: 131,16 managed128: 115,0,1 jobRanManaged=False`. Burst off (`--burst-disable-compilation`): `alignr burst128: 87,105,110 burst256 lane0: 110,102 lane1: 108,101 managed128: 115,0,1 jobRanManaged=True`; the managed job skipped both stores (its `IsSsse3Supported`/`IsAvx2Supported` checks were false), so those bytes are uninitialized buffer memory, and the unconditional managed call gives Intel's order. Verdict: both the Burst-compiled order (128 and 256 bit) and the managed implementation match Intel on 6000.7.1f1, so UUM-161683's fix covers this report: do not file. The XML-docs wording was not rechecked.

### Repro project

Folder `bug-repros/09-burst-alignr-order`.

Files:

- `Assets/Repro/AlignRepro.cs` (`a` = bytes 0..31, `b` = bytes 100..131; `alignr_epi8(a, b, 15)` and `mm256_alignr_epi8(a, b, 15)` in a Burst job, `alignr_epi8` again in managed code; `AlignFlag.Managed` is a `[BurstDiscard]` flag in byte `O[48]`, so the log line shows whether the job ran as Burst):

```csharp
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86;
using NP = Unity.Collections.LowLevel.Unsafe.NativeDisableUnsafePtrRestrictionAttribute;

public static class AlignFlag { [BurstDiscard] public static void Managed(ref bool m) => m = true; }

[BurstCompile(CompileSynchronously = true)] public unsafe struct AlignJob : IJob
{
    [NP] public byte* A, B, O;
    public void Execute() { if (Ssse3.IsSsse3Supported) Sse2.storeu_si128(O, Ssse3.alignr_epi8(Sse2.loadu_si128(A), Sse2.loadu_si128(B), 15)); if (Avx2.IsAvx2Supported) Avx.mm256_storeu_si256(O + 16, Avx2.mm256_alignr_epi8(Avx.mm256_loadu_si256(A), Avx.mm256_loadu_si256(B), 15)); bool mg = false; AlignFlag.Managed(ref mg); O[48] = (byte)(mg ? 1 : 0); }
}

public class AlignRepro : MonoBehaviour
{
    unsafe void Start()
    {
        var a = (byte*)UnsafeUtility.Malloc(32, 16, Allocator.Persistent); var b = (byte*)UnsafeUtility.Malloc(32, 16, Allocator.Persistent); var r = (byte*)UnsafeUtility.Malloc(49, 16, Allocator.Persistent);
        for (int i = 0; i < 32; i++) { a[i] = (byte)i; b[i] = (byte)(100 + i); }
        new AlignJob { A = a, B = b, O = r }.Run();
        var m = Unity.Burst.Intrinsics.X86.Ssse3.alignr_epi8(*(Unity.Burst.Intrinsics.v128*)a, *(Unity.Burst.Intrinsics.v128*)b, 15);
        Debug.Log($"alignr burst128: {r[0]},{r[1]},{r[2]} burst256 lane0: {r[16]},{r[17]} lane1: {r[32]},{r[33]} managed128: {m.Byte0},{m.Byte1},{m.Byte2} jobRanManaged={r[48] == 1}");
        UnsafeUtility.Free(a, Allocator.Persistent); UnsafeUtility.Free(b, Allocator.Persistent); UnsafeUtility.Free(r, Allocator.Persistent);
    }
}
```

- `Assets/Repro/Repro.asmdef` (no `Unity.Burst` reference needed: Burst is built into the engine and no `com.unity.burst` package is installed):

```json
{
    "name": "Repro",
    "allowUnsafeCode": true
}
```

- `Assets/Repro.unity`: one GameObject `Runner` with `AlignRepro`.
- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages: none added (the fresh `-createProject` manifest; no `com.unity.burst`, `com.unity.collections` or `com.unity.mathematics` needed). Burst 2.0.0 is built in.

Settings changed from a fresh project: Build Settings scene list = `Assets/Repro.unity`; `ProjectSettings/SceneTemplateSettings.json` was created by Unity when the scene was made. Burst left enabled (default). Unsafe code through the asmdef. The 256-bit line needs an AVX2 CPU.

Steps (Editor UI):

1. Open the project in 6000.6.11f1 and open `Assets/Repro.unity`.
2. Enter Play mode and read the Console.
3. Optional: Jobs > Burst > Open Inspector, select `AlignJob - (IJob)`, target AVX2: the listing shows `vpalignr xmm0, xmm0, xmmword ptr [rdx], 15`, where `xmm0` holds `B` and `rdx` is `A`.

Batch check (the scene, the Play mode run in a batch-mode Editor and the Inspector read through Burst's internal Inspector API used temporary Editor scripts, removed afterwards):

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -logFile <log> -quit   (final open: exit 0, 0 compile errors)
```

Check:

- Expected (Intel `_mm_alignr_epi8(a, b, 15)` = `((a << 128) | b) >> 120`, `a` high): `b[15], a[0], a[1]` = 115, 0, 1; the same per 256-bit lane.
- Actual (Console):

```
alignr burst128: 15,100,101 burst256 lane0: 15,100 lane1: 31,116 managed128: 15,100,101 jobRanManaged=False
```

- Inspector, AVX2 target: `mov rdx, qword ptr [rcx]` (A), `mov rcx, qword ptr [rcx + 8]` (B), `vmovdqu xmm0, xmmword ptr [rcx]`, `vpalignr xmm0, xmm0, xmmword ptr [rdx], 15`, and the same with `ymm0`. X64_SSE4: `palignr xmm1, xmm0, 15`.

### Expected vs actual

- Expected (Intel `_mm_alignr_epi8(a, b, 15)`, pseudocode `((a << 128) | b) >> 120`, `a` high): `b[15], a[0], a[1]` = 115, 0, 1; per 256-bit lane the same.
- Actual (the job ran as Burst, `jobRanManaged=False`): `alignr burst128: 15,100,101 burst256 lane0: 15,100 lane1: 31,116 managed128: 15,100,101`, that is `((b << 128) | a) >> 8n`, `a` low. The Burst-compiled code and the managed call agree. In the AVX2 listing Burst passes `b` as `vpalignr`'s first source, which is the high block.
- Docs: both XML summaries copy Intel's text ("Concatenate 16-byte blocks in a and b ..."), which does not say which block is high, so code ported from C with Intel's order compiles without a warning and gives plausible wrong results. V25-F14: a Keiser-Lemire UTF-8 validator written with simdjson's order (`alignr(input, prev, 15)`) rejected every valid non-ASCII input in the Editor and in Mono and IL2CPP Master players; `alignr(prev, input, 15)` fixed it.
- Ask: either match Intel's operand order, or state in the XML docs and the Burst manual that `a` is the low block.

### Workaround

Swap the first two arguments when porting from Intel's intrinsics, and test ported kernels against a scalar reference on non-trivial input.

### Open

- The Neon `vextq_u8` form was not checked.
- 6000.7.1f1 (UUM-161683's fix) was not tested; the job with Burst compilation turned off (Jobs > Burst > Enable Compilation, a per-user Editor preference) was not run in the repro project.

## 10. Burst `burst_abort`: a feature-test ladder inside a loop silently compiles the whole method to an abort on some targets

- Where to file: Unity Bug Reporter, area Burst.
- Title: Burst 2.0.0 silently replaces a whole job with `burst_abort` ("System.InvalidOperationException") when an `IsXxxSupported` test inside a loop has an `else` containing a loop, on targets where the test is false (and for some ladders where a test is true); no compile message, the player crashes
- Versions: Unity 6000.6.11f1, Burst 2.0.0; Burst Inspector machine code and unoptimized LLVM IR for X64_SSE2, X64_SSE4, AVX2, ARMV8A_AARCH64, ARMV8A_AARCH64_HALFFP, ARMV9A and ARMV7A_NEON32 (safety checks off; ARM64 output is the Windows-on-ARM64 object format, cross-checked with the Android platform option); a default-target Windows x64 Mono player (MB13 runner, repro project; V27/V31 also ran the real-world kernel in players); `IJob` jobs. Arm: compile only, no hardware run. Host for the repro: Windows 10 19045 x64, Intel Core i7-5930K (AVX2).
- Findings: V27-F10 (first seen, STR-34 kernel), V31-F01 (isolation, small shapes MB1-MB7, MC1, MC3, MC4, player runs), V33-F01 to F04 (Arm targets, ladders MB13/MB17, hoisted forms, unoptimized IR); repro project verified 2026-12-21 (minimal shapes only; the MB13 runner added at Mark's request the same day).
- Existing reports: Unity Issue Tracker "burst_abort": 2 results (a fixed Editor crash on quitting while Burst jobs run, and an unrelated Animation issue); "IsAvx2Supported" and "Burst IsNeonSupported": 0 results. No match. Recheck 2026-12-21 (see method above): "burst_abort", "abort" (Burst package: BUR-2874, a `-disableManagedDebugger` crash, Fixed), "IsAvx2Supported", "IsNeonSupported", "feature detection Burst" and the "Burst" lists: no match. Closest: BUR-2744 "CPU feature checks (Avx.IsAvxSupported) are ignored when building projects" (Burst package, Fixed in 1.8.18), where the build fails with AVX exceptions, not a silent abort. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces; Burst 2.0.0, compiler build a6503e3c; Inspector abort table identical (MC4, MB17, MB13 still compile to `burst_abort` "System.InvalidOperationException" on the same targets, no compile message), default-target Windows x64 Mono player still dies after `before MB13` with exit 0x80000003 (3 of 3); project upgrade changed only the IDE packages and added three modules.

### Repro project

Folder `bug-repros/10-burst-abort-ladder`. The minimal shapes alone reproduce the bug, in the Inspector and in a player, so the STR-34 kernel is not in the project (Mark, 2026-12-21: it goes in only if the minimal shapes do not reproduce).

Files:

- `Assets/Repro/AbortRepro.cs` (the five jobs MC4, MC1, MB7, MB17, MB13, from the V31 and V33 probes `V31M.cs` and `V33M.cs`, comments rewritten):

```csharp
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Jobs;
using Unity.Mathematics;
using static Unity.Burst.Intrinsics.X86;
using static Unity.Burst.Intrinsics.Arm;
using NP = Unity.Collections.LowLevel.Unsafe.NativeDisableUnsafePtrRestrictionAttribute;

// MC4: aborts on X64_SSE2, X64_SSE4 and every Arm target; AVX2 compiles
[BurstCompile] public unsafe struct MC4 : IJob { [NP] public byte* B, D; public int Len; public void Execute() {
    for (int i = 0; i < Len; i += 32) { if (Avx.IsAvxSupported) { v256 a = Avx.mm256_loadu_si256(B + i); Avx.mm256_storeu_si256(D + i, a); } else { for (int k = 0; k < 4; k++) ((ulong*)(D + i))[k] = ((ulong*)(B + i))[k]; } } } }
// MC1: MC4 with a straight-line else (no loop); no abort on any target
[BurstCompile] public unsafe struct MC1 : IJob { [NP] public byte* B, D; public int Len; public void Execute() {
    for (int i = 0; i < Len; i += 32) { if (Avx.IsAvxSupported) { v256 a = Avx.mm256_loadu_si256(B + i); Avx.mm256_storeu_si256(D + i, a); } else { ulong* s = (ulong*)(B + i), d = (ulong*)(D + i); d[0] = s[0]; d[1] = s[1]; d[2] = s[2]; d[3] = s[3]; } } } }
// MB7: else behind Sse2.IsSse2Supported (constant true on x64); no abort on any target
[BurstCompile] public unsafe struct MB7 : IJob { [NP] public byte* B; [NP] public long* O; public int Len; public void Execute() {
    long n = 0;
    for (int i = 0; i < Len; i += 32) { if (Avx2.IsAvx2Supported) { v256 a = Avx.mm256_loadu_si256(B + i); n += math.countbits((uint)Avx2.mm256_movemask_epi8(Avx2.mm256_cmpeq_epi8(a, new v256((byte)34)))); } else if (Sse2.IsSse2Supported) { for (int k = 0; k < 32; k++) n += B[i + k] == 34 ? 1 : 0; } }
    O[0] = n; } }
// MB17: SIMD-05's ladder inside the loop; aborts on every Arm target (ARM64: where Neon is true); x64 compiles
[BurstCompile] public unsafe struct MB17 : IJob { [NP] public byte* B, D; public int Len; public void Execute() {
    for (int i = 0; i < Len; i += 32) { if (Avx2.IsAvx2Supported) { v256 a = Avx.mm256_loadu_si256(B + i); Avx.mm256_storeu_si256(D + i, a); } else if (Sse2.IsSse2Supported) { v128 a = Sse2.loadu_si128(B + i), c = Sse2.loadu_si128(B + i + 16); Sse2.storeu_si128(D + i, a); Sse2.storeu_si128(D + i + 16, c); } else if (Neon.IsNeonSupported) { v128 a = Neon.vld1q_u8(B + i), c = Neon.vld1q_u8(B + i + 16); Neon.vst1q_u8(D + i, a); Neon.vst1q_u8(D + i + 16, c); } else { for (int k = 0; k < 32; k++) D[i + k] = B[i + k]; } } } }
// MB13: Sse2-first ladder inside the loop; aborts on X64_SSE2, X64_SSE4 and AVX2 (where its first test is true) and on ARMV7A_NEON32
[BurstCompile] public unsafe struct MB13 : IJob { [NP] public byte* B, D; public int Len; public void Execute() {
    for (int i = 0; i < Len; i += 32) { if (Sse2.IsSse2Supported) { v128 a = Sse2.loadu_si128(B + i), c = Sse2.loadu_si128(B + i + 16); Sse2.storeu_si128(D + i, a); Sse2.storeu_si128(D + i + 16, c); } else if (Neon.IsNeonSupported) { v128 a = Neon.vld1q_u8(B + i), c = Neon.vld1q_u8(B + i + 16); Neon.vst1q_u8(D + i, a); Neon.vst1q_u8(D + i + 16, c); } else { for (int k = 0; k < 32; k++) D[i + k] = B[i + k]; } } } }
```

- `Assets/Repro/MB13Runner.cs`:

```csharp
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

public class MB13Runner : MonoBehaviour
{
    unsafe void Start()
    {
        var b = (byte*)UnsafeUtility.Malloc(64, 16, Allocator.Persistent); var d = (byte*)UnsafeUtility.Malloc(64, 16, Allocator.Persistent);
        for (int i = 0; i < 64; i++) { b[i] = (byte)i; d[i] = 0; }
        Debug.Log("before MB13");
        new MB13 { B = b, D = d, Len = 64 }.Run();
        Debug.Log($"after MB13 d[63]={d[63]}");
        UnsafeUtility.Free(b, Allocator.Persistent); UnsafeUtility.Free(d, Allocator.Persistent);
        Application.Quit();
    }
}
```

- `Assets/Repro/Repro.asmdef` (no `Unity.Burst` reference needed: Burst is built into the engine):

```json
{
    "name": "Repro",
    "references": ["Unity.Mathematics"],
    "allowUnsafeCode": true
}
```

- `Assets/Repro.unity`: one GameObject `Runner` with `MB13Runner`.
- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages (registry): `com.unity.mathematics` 1.4.0 added (for `math.countbits` in MB7). UPM also resolves `com.unity.test-framework` 1.8.0 and `com.unity.ext.nunit` 2.1.0 from the fresh project's defaults. No `com.unity.burst` entry needed.

Settings changed from a fresh project: Build Settings scene list = `Assets/Repro.unity` (`ProjectSettings/EditorBuildSettings.asset`); `ProjectSettings/SceneTemplateSettings.json` was created by Unity when the scene was made. Default Burst AOT targets (no `BurstAotSettings_*.json`), scripting backend Mono, Development Build off; unsafe code through the asmdef (Player > Allow unsafe code stays off).

Steps (Editor UI):

1. Open the project in 6000.6.11f1.
2. Jobs > Burst > Open Inspector, safety checks off.
3. Select each job (`MC4 - (IJob)`, `MC1 - (IJob)`, `MB7 - (IJob)`, `MB17 - (IJob)`, `MB13 - (IJob)`). For each target X64_SSE2, X64_SSE4, AVX2, ARMV8A_AARCH64, ARMV8A_AARCH64_HALFFP, ARMV9A and ARMV7A_NEON32, search the assembly for `burst_abort`. A job counts as aborted when its code holds the abort string "System.InvalidOperationException" and a call to `burst_abort_Ptr` (the abort pointer is initialized in every job that uses intrinsics; only a call counts).
4. MC4 on X64_SSE4: switch the view to unoptimized LLVM IR and find `BL.0056`.
5. Player: File > Build Profiles > Windows (x64, Development Build off, default settings) > Build, into a folder outside the project. Run the built `.exe` (or `p.exe -logFile run.log`) on an x64 CPU. It dies right after `before MB13`; read the player log (`Player.log` in `LocalLow\DefaultCompany\10-burst-abort-ladder` without `-logFile`). MB13 aborts on every x64 target, so the CPU type does not matter.

Batch check (the Inspector output was read through Burst's internal Inspector API, the method V33 used, from a temporary Editor script `InspectorDump`, removed afterwards; safety checks off, passed as a compile option; default platform; the scene was made with a temporary Editor script, removed before the build; the build and the player runs used the delivered folder):

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod InspectorDump.Run -dumpJobs MC4,MC1,MB7,MB17,MB13 -dumpTargets X64_SSE2,X64_SSE4,AVX2,ARMV8A_AARCH64,ARMV8A_AARCH64_HALFFP,ARMV9A,ARMV7A_NEON32 -dumpOut <out> -logFile <log> -quit
(the same with -dumpJobs MC4 -dumpTargets X64_SSE4 -dumpOpt 2 for the unoptimized IR)
Unity.exe -batchmode -nographics -projectPath <project> -logFile <log> -quit   (final open after removing the script: exit 0, 0 compile errors)
Unity.exe -batchmode -nographics -projectPath <project> -buildWindows64Player <outside>\p.exe -logFile <log> -quit   (Build Finished, Result: Success, 0 compile errors, no Burst warning or error)
p.exe -logFile <log>   (3 runs, 90 s limit each)
```

Check, Inspector:

- Expected: every job compiles to code that runs the tier its tests select, or Burst reports a compile error.
- Actual ("abort" as defined in step 3; no compile message appeared for any of these compiles):

| job | X64_SSE2 | X64_SSE4 | AVX2 | ARMV8A_AARCH64 / _HALFFP / ARMV9A | ARMV7A_NEON32 |
| --- | --- | --- | --- | --- | --- |
| MC4 | abort | abort | none | abort | abort |
| MC1 | none | none | none | none | none |
| MB7 | none | none | none | none | none |
| MB17 | none | none | none | abort | abort |
| MB13 | abort | abort | abort | none | abort |

- MC4 on X64_SSE4, the whole `Execute` body:

```
	push	rbp
	sub	rsp, 32
	lea	rbp, [rsp + 32]
	lea	rcx, [rip + .Lburst.string.1ea13c7f7ea144ea32205d7ec317f39f]
	lea	rdx, [rip + .Lburst.string.1909f56bfc062723c751e8b465ee728b]
	call	qword ptr [rip + burst_abort_Ptr]
```

- MC4 unoptimized IR, X64_SSE4 (`@burst.string.1ea13c7f...` is `c"System.InvalidOperationException\00"`):

```llvm
BL.0000:                                          ; preds = %BL.entry
  store i32 0, ptr %i, align 4, !dbg !53
  store i32 0, ptr %i, align 4, !dbg !53
  br label %BL.0056, !dbg !53

BL.0056:                                          ; preds = %BL.0000
  call x86_vectorcallcc void @burst_abort(ptr @burst.string.1ea13c7f7ea144ea32205d7ec317f39f, ptr @burst.string.1909f56bfc062723c751e8b465ee728b) #4, !dbg !53
  unreachable, !dbg !53
```

Check, player (default Windows x64 Mono player, default Burst AOT targets, non-development, built from the delivered folder, run 3 times on the AVX2 CPU):

- Expected: the player logs `before MB13`, then `after MB13 d[63]=63`, and exits with code 0.
- Actual: all 3 runs exited with code 0x80000003; `after MB13` was never logged; the build log had no Burst warning or error. Player log:

```
before MB13
System.InvalidOperationException: 
This Exception was thrown from a job compiled with Burst, which has limited exception support. Turn off burst (Jobs -> Burst -> Enable Compilation) to inspect full exceptions & stacktraces. In this standalone build configuration burst will now abort the Application.
Crash!!!
0x00007FF93E2F18FE (lib_burst_generated) burst.initialize.statics.59c92a6ed350d9cffa7578ae81879aca_avx2
0x00007FF93E2F1A37 (lib_burst_generated) a40228f6cb70edd6e7cc68f3cadd843e
```

### Expected vs actual

Expected: every job compiles to code that runs the tier its tests select (or the plain tier), on every target, or Burst reports a compile error.

Actual: the table and listings under Repro project ("abort" = the job's `Execute` holds only the abort call, the whole method is replaced; no compile message). Findings beyond the project:

- MC4 and MC1 differ only in the `else` body: a 4-iteration `ulong` copy loop (no intrinsics) against the same four copies written straight-line. MB7 shows the same loop-bearing `else` compiles when it sits behind `Sse2.IsSse2Supported`, which is constant true on every x64 target; on the Arm targets MB7 stores 0 (the count is dropped, no tier's test is true). MB17 is SIMD-05's ladder (AVX2, SSE2, Neon, plain C#) and aborts on ARM64 where `Neon.IsNeonSupported` is true; MB13 aborts on x64 where its first test (`Sse2`) is true. On ARMV7A_NEON32, MB13 behaves as where `Neon.IsNeonSupported` is false. In V31/V33 two shapes not in the project compiled on every target: MC3 (the test outside the work loops, inside an outer repeat loop) and MB18 (the MB17 ladder hoisted out of the loop, see Workaround).
- Unoptimized IR (V33-F04, X64_SSE4; ARMV8A_AARCH64 the same): in MC4 the `for` loop's condition block itself is the abort (`BL.0056` above), entered straight from the entry block, so every path passes it. In MC3 only `BL.000b`, the AVX branch behind the feature-test block, is an abort stub; the outer and inner loop-condition blocks (`BL.0062`, `BL.0055`) are ordinary code. In MC1, MB7 and MB8 every reached abort block sits behind a test that folds to false. So the decision is made in Burst's front end (IL to IR), before LLVM's optimization passes.
- Player: the MB13 runner crashes a default-target player on an AVX2 CPU (repro project above), so the crash needs no special target setting. Real-world case (V27-F10, V31-F01 shape A0): the STR-34 two-stage JSON structural-character kernel, an `if (Avx2.IsAvx2Supported) { AVX2 masks } else { SSE2 masks }` test inside its 64-byte block loop, aborted on X64_SSE2 and X64_SSE4 in the Inspector; a Windows x64 Mono player built with only the X64_SSE4 Burst target crashed at the first call, 3 of 3 runs, exit code 0x80000003, while the default-target player (AVX2 code on this AVX2 CPU) ran correctly, 3 of 3.

### Workaround

Test the feature once outside the loop, one loop per tier (the MB18 form; dispatch at the Burst entry point), with a test on every tier and a plain C# last tier; then search the Burst Inspector output of every shipped target, ARM64 included, for a `burst_abort` call. In V33 this compiled without an abort on all seven targets in every tested shape, the STR-34 kernel included (JA11, JA12), at the same instruction count as the in-loop form. The in-loop `else if (Sse2.IsSse2Supported)` form avoided the abort for the x86-only ladders tested (MB7, MB8, the A1/A3 kernels with guarded helpers) but not for MB13, MB14, MB17 and MB19.

MB18 (V33, not in the repro project), the MB17 ladder hoisted out of the loop:

```csharp
[BurstCompile] public unsafe struct MB18 : IJob { [NP] public byte* B, D; public int Len; public void Execute() {
    if (Avx2.IsAvx2Supported) { for (int i = 0; i < Len; i += 32) { v256 a = Avx.mm256_loadu_si256(B + i); Avx.mm256_storeu_si256(D + i, a); } }
    else if (Sse2.IsSse2Supported) { for (int i = 0; i < Len; i += 32) { v128 a = Sse2.loadu_si128(B + i), c = Sse2.loadu_si128(B + i + 16); Sse2.storeu_si128(D + i, a); Sse2.storeu_si128(D + i + 16, c); } }
    else if (Neon.IsNeonSupported) { for (int i = 0; i < Len; i += 32) { v128 a = Neon.vld1q_u8(B + i), c = Neon.vld1q_u8(B + i + 16); Neon.vst1q_u8(D + i, a); Neon.vst1q_u8(D + i + 16, c); } }
    else { for (int i = 0; i < Len; i++) D[i] = B[i]; } } }
```

### Open

- Why the front end replaces MC4's loop-condition block and not MC3's, and what separates MB17/MB19 (abort on ARM64) from MB9/JA7 (no abort), were not isolated.
- MC4 itself was not run in a player; the repro project's player crash uses MB13. IL2CPP players not run (same Burst code). No Arm hardware run; iOS not compiled.
- Other Burst versions not tested.

## 11. Burst: a NoInlining helper called from a static `[BurstCompile]` method gets a `noalias` clone and gives wrong results for overlapping input

- Where to file: Unity Bug Reporter, area Burst.
- Title: Burst 2.0.0 marks a raw pointer parameter `noalias` in the clone of a `[MethodImpl(MethodImplOptions.NoInlining)]` helper made for a static `[BurstCompile]` caller when the other parameter is a by-value struct holding a pointer; overlapping input gives wrong results, while the same call from a job is correct
- Versions: Unity 6000.6.11f1, Burst 2.0.0 (frontend 5e66a987, `burst-llvm-21`); Editor Play mode (default Burst settings, safety checks on) and a default-target Windows x64 Mono player (non-development; it picks the AVX2 target at run time), both from the repro project; V35 also ran the batch-mode Editor JIT with safety checks off and on and read the optimized IR from Unity's replayed AOT options and from standalone `bcl.exe`. Host for the repro: Windows 10 19045 x64, Intel Core i7-5930K (AVX2).
- Findings: B08-F11 (first seen, standalone `bcl.exe`, static entry points executed outside Unity), V23-F09 (not reproduced: every shape called from a job), V35-F01 (isolated: the caller kind decides; Editor and player runs, IR); repro project verified 2026-12-21.
- Existing reports (Unity Issue Tracker, 2026-12-21, read-only, default filters, non-essential cookies rejected, not signed in): "noalias", "burst aliasing", "burst pointer struct", "burst static method" and "burst miscompile": 0 results; "NoInlining": 2 (a CS0104 ambiguous reference with `SkipLocalsInit`, Deep Profile on CoreCLR); "burst overlapping": 1 (VFX Graph debug info); "burst vectorized": 3 (a `ReadOnlySpan<T>.IndexOf` exception, a `Span.Fill()` crash, an Animation window crash); "burst wrong result": 6 (F16C and `alignr_epi8` managed reference implementations, collection-expression spans, Burst Inspector names, SSE4.2 `cmpestr*` flags, a VFX HLSL macro). No match. Recheck 2026-12-21 (see method above): "noalias", "NoInlining", "alias" and "overlapping" with the Burst package filter (Burst Inspector layout, a 1.8.16 optimisation crash), "aliasing", "wrong results Burst" and the "Burst" lists: no match. The Burst 1.8 changelog has no-alias fixes up to 1.8.23, none about a static caller's clone. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces; Burst 2.0.0, compiler build a6503e3c; Editor Play mode and the default-target Windows x64 Mono player (3 of 3) still give `static caller: managed=0 out=0,0,1,2,3,4,5,6,7,8,9,10,` against `job caller: managed=0 out=0,0,0,0,0,0,0,0,0,0,0,0,`; project upgrade changed only the IDE packages and added three modules.

### Repro project

Folder `bug-repros/11-burst-noalias-static-caller`. One helper, one static Burst caller, one job caller as the control, a runner and a scene; from V35's `Alias23.cs` cases E2 (static) and J23b (job). These files use LF line endings.

Files:

- `Assets/Repro/NoAliasRepro.cs`:

```csharp
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

// A struct that holds a pointer, passed by value next to a raw pointer.
public unsafe struct B3 { public float* P; }

[BurstCompile]
public static unsafe class NoAliasRepro
{
    // Shift loop b.P[i] = src[i]. Called with b.P = buf + 1, src = buf and buf[i] = i, the loop must give 0,0,0,...
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Copy(B3 b, float* src) { for (int i = 0; i < 64; i++) b.P[i] = src[i]; }

    // Static Burst entry point, called directly from managed code: gives 0,0,1,2,3,...
    [BurstCompile(CompileSynchronously = true)]
    public static void StaticCaller(float* dst, float* src) { Copy(new B3 { P = dst }, src); src[70] = RanManaged(); }

    // 0 when running as Burst code, 1 when running as managed code ([BurstDiscard] code is left out of Burst code).
    public static float RanManaged() { float m = 0; SetManaged(ref m); return m; }
    [BurstDiscard] static void SetManaged(ref float m) => m = 1;
}

// The same call from a Burst job: gives 0,0,0,...
[BurstCompile(CompileSynchronously = true)]
public unsafe struct JobCaller : IJob
{
    [NativeDisableUnsafePtrRestriction] public float* Dst, Src;
    public void Execute() { NoAliasRepro.Copy(new B3 { P = Dst }, Src); Src[70] = NoAliasRepro.RanManaged(); }
}
```

- `Assets/Repro/Runner.cs`:

```csharp
using System.Text;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

public class Runner : MonoBehaviour
{
    unsafe void Start()
    {
        float* buf = (float*)UnsafeUtility.Malloc(80 * sizeof(float), 64, Allocator.Persistent);
        for (int c = 0; c < 2; c++)
        {
            for (int i = 0; i < 80; i++) buf[i] = i;
            buf[70] = -1;
            if (c == 0) NoAliasRepro.StaticCaller(buf + 1, buf);
            else new JobCaller { Dst = buf + 1, Src = buf }.Run();
            var sb = new StringBuilder(c == 0 ? "static caller" : "job caller").Append(": managed=").Append(buf[70]).Append(" out=");
            for (int i = 0; i < 12; i++) sb.Append(buf[i]).Append(',');
            Debug.Log(sb.ToString());
        }
        UnsafeUtility.Free(buf, Allocator.Persistent);
        Application.Quit();
    }
}
```

- `Assets/Repro/Repro.asmdef` (no references: Burst is built into the engine, and every type used is in the engine modules):

```json
{
    "name": "Repro",
    "allowUnsafeCode": true
}
```

- `Assets/Repro.unity`: one GameObject `Runner` with `Runner`.
- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages: none added (the fresh project's manifest, unchanged; UPM also resolves `com.unity.test-framework` 1.8.0 and `com.unity.ext.nunit` 2.1.0 from its defaults). No `com.unity.burst`, `com.unity.collections` or `com.unity.mathematics` entry needed.

Settings changed from a fresh project: Build Settings scene list = `Assets/Repro.unity` (`ProjectSettings/EditorBuildSettings.asset`); `ProjectSettings/SceneTemplateSettings.json` was created by Unity when the scene was made. Default Burst AOT targets (no `BurstAotSettings_*.json`; the build's `lib_burst_generated.txt` lists `X64_SSE2` and `AVX2` and `--global-safety-checks-setting=Off`), scripting backend Mono, Development Build off; unsafe code through the asmdef (Player > Allow unsafe code stays off). Burst menu settings unchanged: both entry points use `CompileSynchronously = true`, so the first Play mode call already runs Burst code.

Steps (Editor UI):

1. Open the project in 6000.6.11f1 (Jobs > Burst > Enable Compilation on, the default).
2. Open `Assets/Repro.unity`, press Play and read the Console. `managed=0` means the call ran as Burst code; `managed=1` (Burst compilation off) gives the correct result.
3. Player: File > Build Profiles > Windows (x64, Development Build off, default settings) > Build, into a folder outside the project. Run the built `.exe` and read the player log (`Player.log` in `LocalLow\DefaultCompany\11-burst-noalias-static-caller`, or pass `-logFile run.log`): the same two lines as in the Editor.

Batch check (the scene was made and Play mode was entered from a temporary Editor script `ReproCheck`, removed before the build: `MakeScene` creates the scene with `EditorSceneManager.NewScene`, adds the `Runner` GameObject, saves it and sets `EditorBuildSettings.scenes`; `Play` opens the scene, sets `EditorApplication.isPlaying = true` and exits the Editor after 60 Play mode updates; the build, the player runs and the final open used the delivered folder):

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod ReproCheck.MakeScene -logFile <log> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod ReproCheck.Play -logFile <log>   (Play mode in the batch-mode Editor; exit 0)
Unity.exe -batchmode -nographics -projectPath <project> -buildWindows64Player <outside>\p.exe -logFile <log> -quit   (Build Finished, Result: Success; 0 compile errors; no Burst warning or error)
p.exe -batchmode -nographics -logFile <log>   (3 runs)
Unity.exe -batchmode -nographics -projectPath <project> -logFile <log> -quit   (final open: exit 0, 0 compile errors, no project file changed)
```

Check:

- Expected (a sequential copy over the overlapping range): both lines `out=0,0,0,0,0,0,0,0,0,0,0,0,`.
- Actual, Editor Play mode (default Burst settings, safety checks on) and the player (all 3 runs), the same two lines:

```
static caller: managed=0 out=0,0,1,2,3,4,5,6,7,8,9,10,
job caller: managed=0 out=0,0,0,0,0,0,0,0,0,0,0,0,
```

### Expected vs actual

Expected: a helper parameter is treated as possibly aliasing unless the code says otherwise (`[NoAlias]`), whatever kind of method calls the helper; the static caller gives the same result as the job caller.

Actual: the static caller's result is a block copy (`buf[i] = i - 1`), as if `b.P` and `src` could not overlap; the job caller is correct. Findings beyond the project:

- Optimized IR (V35-F01, Unity's player AOT options replayed, AVX2): the module holds two copies of the helper: `H1(%B3 %b, ptr %src)` with the vectorizer's `%diff.check = icmp ult i64 %0, 128` and a scalar fallback, called by the job entries, and `H1.1(%B3 %b, ptr noalias %src)`, a straight run of `<8 x float>` loads and stores, called by the static entries. The standalone compile of the same source (csc plus `bcl.exe --platform=Windows --target=AVX2`) gave the same split. No IR was taken from the repro project.
- Shapes (V35-F01, Mono player AVX2 and Editor JIT with safety checks off and on): wrong for every static caller of `H1(B3 b, float* src)` (pointers made in Burst code from one buffer, passed in by the managed caller, or read from a `B3*` parameter) and of `H1n(B3 b, float* src, int n)`; `H4(NativeArray<float> d, float* src)` wrong too, except in the Editor with safety checks on (its indexer checks are in the loop). Correct from static callers: `H2(float* dst, float* src)` and `H3(B3 b, B3 c)`, which carry no `noalias`. Correct from job callers: `H1` with pointers from one job field or from two.
- B08-F11 saw the `noalias` with standalone `bcl.exe` (static entry points executed outside Unity); V23-F09 called every shape from a job and did not reproduce it. The caller kind was the whole difference.

### Workaround

In V35 two raw pointer parameters (`H2`) or two struct parameters (`H3`) kept the overlap check from static callers, and every shape called from a job kept it. B08-F11: `Unity.Burst.CompilerServices.Aliasing.ExpectAliased(b.P, src)` inside the helper fails where Burst makes the assumption, so it can guard such helpers.

### Open

- Why the entry kind changes the clone's attributes was not isolated; V35-F01 notes the `!ubaa.` metadata differs between the two entry kinds (likely Burst's own aliasing pass).
- IL2CPP players, X64_SSE2 and X64_SSE4 runs, `FunctionPointer<T>` calls and ARM64 not run.
- Other Burst versions not tested.

## 12. Burst: Neon FP16 vector intrinsics and `vcvt_f32_f16` fail with BC0102 "Failed to resolve assembly: 'Unity.Burst'" on every target where `IsNeonHalfFPSupported` is true

- Where to file: Unity Bug Reporter, area Burst.
- Title: Burst 2.0.0 cannot compile Neon FP16 vector intrinsics (`vaddq_f16`) or `vcvt_f32_f16` for ARMV8A_AARCH64_HALFFP or ARMV9A: BC0102 "Failed to resolve assembly: 'Unity.Burst, Version=0.0.0.0'" in `ILTypeSystem.get_F16()`
- Versions: Unity 6000.6.11f1, Burst 2.0.0 (built into the Editor); targets ARMV8A_AARCH64_HALFFP and ARMV9A (Android; the macOS Apple-silicon slice is always ARMV8A_AARCH64_HALFFP, G14-F09); compared with ARMV8A_AARCH64. Host for the repro: Windows 10 19045 x64, Intel Core i7-5930K.
- Host: compile only. First seen with `bcl.exe` from the 6000.6.11f1 Windows Editor install, with the Editor's compiled `Unity.Burst.dll` shim in the assembly folders (G14-F02, G14-F10); verified with the repro project in the Burst Inspector of the 6000.6.11f1 Editor (Android and macOS platform options) and in an Android player build (Export Project, so no Gradle run) with ARMV8A_AARCH64_HALFFP ticked in Burst AOT Settings.
- Findings: G14-F10 (with G14-F01 for the FP16 intrinsic set, G14-F02 for the HALFFP guard rules, G14-F09 for the macOS slice); repro project verified 2026-12-21.
- Existing reports (Unity Issue Tracker, 2026-12-21, read-only, default filters, not signed in): "vaddq_f16" and "BC0102": 0 results; "burst f16": 1 (an open issue about converting a float above 65520 to `f16` with Burst compilation off, a different bug); "Failed to resolve assembly Unity.Burst": 1 (a fixed ILPostProcessor `ReflectionTypeLoadException` with precompiled plugins, a different bug). No match. Recheck 2026-12-21 (see method above): "BC0102" with the Burst package filter gives 3 (BUR-2629 on `ReadOnlySpan<T>._pointer`, Fixed in 1.8.15; BUR-2510 interpolated strings in a throw, Fixed in 1.8.10; UUM-164141 a float4 read from a byte pointer, Open), and "Failed to resolve assembly" with the Burst package filter gives 3 (BUR-2070 on script reload, Closed; BUR-2518 precompiled assembly variants, Closed; BUR-2206 entry points, Fixed), none about FP16 or `Unity.Burst`. "FP16", "f16", "half", "half precision", "vaddq", "vcvt_f32_f16", "IsNeonHalfFPSupported" and "Arm.Neon": no further match. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces; Burst 2.0.0, compiler build a6503e3c; `vaddq_f16` and `vcvt_f32_f16` still fail with BC0102 "Failed to resolve assembly: 'Unity.Burst, ...'" in `ILTypeSystem.get_F16()` on ARMV8A_AARCH64_HALFFP and ARMV9A (Inspector, Android and macOS options) and the Android export with ARMV8A_HALFFP ticked still fails (`Build Finished, Result: Failure.`), the default-target export succeeds; `vaddh_f16` still compiles to `fadd h0, h0, h1`; project upgrade changed only the IDE packages and added three modules.

### Repro project

Folder `bug-repros/12-burst-neon-fp16-vector`. Two failing methods and one scalar FP16 method as the control, plus an empty scene and the Android settings needed for the player build. These files use LF line endings.

Files:

- `Assets/Fp16Repro.cs`:

```csharp
using Unity.Burst;
using Unity.Burst.Intrinsics;
using static Unity.Burst.Intrinsics.Arm;

[BurstCompile]
public static unsafe class Fp16Repro
{
    // Neon FP16 vector intrinsic: fails with BC0102 where IsNeonHalfFPSupported is true.
    [BurstCompile]
    public static void AddVector(v128* a, v128* b, v128* result)
    {
        if (Neon.IsNeonHalfFPSupported)
            *result = Neon.vaddq_f16(*a, *b);
    }

    // Half-to-float vector widening: fails the same way.
    [BurstCompile]
    public static void WidenVector(v64* a, v128* result)
    {
        if (Neon.IsNeonHalfFPSupported)
            *result = Neon.vcvt_f32_f16(*a);
    }

    // Contrast: the scalar FP16 intrinsic compiles on the same target.
    [BurstCompile]
    public static void AddScalar(f16* a, f16* b, f16* result)
    {
        if (Neon.IsNeonHalfFPSupported)
            *result = Neon.vaddh_f16(*a, *b);
    }
}
```

- `Assets/Fp16Repro.asmdef`:

```json
{
    "name": "Fp16Repro",
    "allowUnsafeCode": true
}
```

- `Assets/Repro.unity`: an empty scene (no GameObjects), only so the player build has a scene.
- `ProjectSettings/BurstAotSettings_Android.json`: written by the Burst AOT settings code (the same as ticking the boxes in the UI), with `"CpuTargetsArm64": 2560` (ARMV8A 512 plus ARMV8A_HALFFP 2048) and the other fields at their defaults.
- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages: none added (the fresh manifest: `com.unity.ide.rider` 3.1.0, `com.unity.ide.visualstudio` 2.0.26, built-in modules); Burst 2.0.0 is built into the Editor, no `com.unity.burst` entry needed.

Settings changed from a fresh project: Project Settings > Burst AOT Settings > Android > Target Arm64 CPU Architectures = ARMV8A and ARMV8A_HALFFP (`BurstAotSettings_Android.json`, above); Player > Android > Package Name = `com.DefaultCompany.Fp16Repro` (`ProjectSettings.asset`: with the fresh project's default the Android build stops with "Package Name has not been set up correctly"; the product name is the folder name `12-burst-neon-fp16-vector`); Build Settings scene list = `Assets/Repro.unity` (`EditorBuildSettings.asset`); `ProjectSettings/SceneTemplateSettings.json` was created by Unity when the scene was made. Unsafe code comes from the asmdef, so Player > Allow unsafe code stays off. Burst menu settings unchanged (Enable Compilation on, Safety Checks on, the defaults).

Steps (Editor UI):

1. Open the project in 6000.6.11f1 (the Android Build Support module installed with its bundled OpenJDK, SDK and NDK, for step 4 only).
2. Jobs > Burst > Open Inspector, select `AddVector(Unity.Burst.Intrinsics.v128*, Unity.Burst.Intrinsics.v128*, Unity.Burst.Intrinsics.v128*)` and set the target dropdown to `ARMV8A_AARCH64_HALFFP` (or `ARMV9A`): the view shows `Unable to compile method in BurstCompilerService::CompileAsync`, and the Console logs the BC0102 below. `WidenVector(Unity.Burst.Intrinsics.v64*, Unity.Burst.Intrinsics.v128*)` gives the same with `vcvt_f32_f16`.
3. Select `AddScalar(...)` with the same target: the listing compiles and contains `fadd	h0, h0, h1`. With target `ARMV8A_AARCH64` all three methods compile (the guarded branches fold away).
4. Player: File > Build Profiles > Android > Switch Platform, tick Export Project (no Gradle run needed), Export into a folder outside the project: the build fails with "Burst compiler failed running" and the BC0102 below. Without `BurstAotSettings_Android.json` (default target ARMV8A only) the same export succeeds and contains `unityLibrary/src/main/jniLibs/arm64-v8a/lib_burst_generated.so`.

Batch check: the Inspector output was read through Burst's internal Inspector API (`BurstCompiler.GetInspectorEntryPoints` / `GetInspectorDisassembly` by reflection, the method of report 1) from a temporary Editor script `Assets/Editor/InspectorDump.cs`; the Burst AOT setting, the package name, the scene and the Android export came from a temporary Editor script `Assets/Editor/AndroidCheck.cs` (`BurstPlatformAotSettings.GetOrCreateSettings` and `Save` by reflection; `PlayerSettings.SetApplicationIdentifier`; `EditorSceneManager.NewScene` and `EditorBuildSettings.scenes`; `EditorUserBuildSettings.SwitchActiveBuildTarget`, `exportAsGoogleAndroidProject = true` and `BuildPipeline.BuildPlayer`); both scripts (in an Editor-only asmdef) were removed afterwards and are not in the project. Safety checks off, passed as a compile option; assembly view.

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod InspectorDump.Run -dumpJobs AddVector,WidenVector,AddScalar -dumpTargets ARMV8A_AARCH64_HALFFP,ARMV9A,ARMV8A_AARCH64 -dumpOut <out> -logFile <log> -quit
(the same with -dumpPlat Android and with -dumpPlat macOS: identical result)
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod AndroidCheck.Setup -logFile <log> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod AndroidCheck.Build -checkOut <outside> -logFile <log> -quit   (Build Finished, Result: Failure; BC0102)
(the same without BurstAotSettings_Android.json: Build Finished, Result: Success)
Unity.exe -batchmode -nographics -projectPath <project> -logFile <log> -quit   (final open after removing the scripts: exit 0, 0 compile errors, no project file changed)
```

Check:

- Expected: on ARMV8A_AARCH64_HALFFP and ARMV9A, where `IsNeonHalfFPSupported` is constant true, `vaddq_f16` compiles to `fadd v0.8h, v0.8h, v1.8h` and `vcvt_f32_f16` to `fcvtl v0.4s, v0.4h` (the instructions G14-F10 got with a test `Unity.Burst.dll` that defines `f16`).
- Actual, Burst Inspector, `AddVector` and `WidenVector` on ARMV8A_AARCH64_HALFFP and ARMV9A (default, Android and macOS platform options): Inspector text `Unable to compile method in BurstCompilerService::CompileAsync`; Editor log (path shortened):

```
<project>\Assets\Fp16Repro.cs(13,13): Burst error BC0102: Unexpected internal compiler error while processing function `IL_0014: call Unity.Burst.Intrinsics.v128 Unity.Burst.Intrinsics.Arm/Neon::vaddq_f16(Unity.Burst.Intrinsics.v128,Unity.Burst.Intrinsics.v128) args(IL_0009(ldobj), IL_000f(ldobj))`: Mono.Cecil.AssemblyResolutionException: Failed to resolve assembly: 'Unity.Burst, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
   at Burst.Compiler.IL.Syntax.ILTypeSystem.get_F16()
   at Burst.Compiler.IL.ILCompiler.CreateBackendVectorType(Type elementType, Int32 vectorWidth)
   at Burst.Compiler.IL.Intrinsics.ArmIntrinsicsProcessor.Call(ILCall call)
   at Burst.Compiler.IL.ILCompiler.Call(ILInstruction inst)
   ...
 at Fp16Repro.AddVector$BurstManaged(...) (at <project>\Assets\Fp16Repro.cs:13)
InvalidOperationException: Expected only one disassembly result but got 0
```

  `WidenVector` logs the same with `Fp16Repro.cs(21,13)` and `call Unity.Burst.Intrinsics.v128 Unity.Burst.Intrinsics.Arm/Neon::vcvt_f32_f16(Unity.Burst.Intrinsics.v64) args(IL_0009(ldobj))`.
- Actual, Android export with ARMV8A and ARMV8A_HALFFP ticked (2 runs): `Build Finished, Result: Failure`:

```
UnityEditor.Build.BuildFailedException: Burst compiler failed running

stdout:
Starting 1 library requests
Completed library  with result Compiled,Failed
Error: (0,0): Burst error BC0102: Unexpected internal compiler error while processing function `IL_000e: call Unity.Burst.Intrinsics.v128 Unity.Burst.Intrinsics.Arm/Neon::vcvt_f32_f16(Unity.Burst.Intrinsics.v64) args(IL_0009(ldobj))`: Mono.Cecil.AssemblyResolutionException: Failed to resolve assembly: 'Unity.Burst, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
   at Burst.Compiler.IL.Syntax.ILTypeSystem.get_F16()
   at Burst.Compiler.IL.ILCompiler.CreateBackendVectorType(Type elementType, Int32 vectorWidth)
   at Burst.Compiler.IL.Intrinsics.ArmIntrinsicsProcessor.Call(ILCall call)
   ...
 at Fp16Repro.WidenVector$BurstManaged(Unity.Burst.Intrinsics.v64* a, Unity.Burst.Intrinsics.v128* result)
```

  The build log names only `WidenVector`; `AddVector` is not reported separately there.
- Contrast: `AddScalar` (`vaddh_f16` on `f16` values) compiles on ARMV8A_AARCH64_HALFFP and ARMV9A, listing line `fadd	h0, h0, h1`; all three methods compile on ARMV8A_AARCH64 (no `fadd`: the branches fold away); the Android export with the default target (ARMV8A only) succeeds.

### Expected vs actual

- Expected: the 162 Neon FP16 vector intrinsics (G14-F01) and `vcvt_f32_f16` compile wherever `IsNeonHalfFPSupported` is true, as the scalar FP16 intrinsics do.
- Actual: every Burst method whose compiled path calls one fails with BC0102 on ARMV8A_AARCH64_HALFFP and ARMV9A, in the Burst Inspector and in the Android player build (repro project); standalone `bcl.exe` gives the same error with the project's shim, and also with a shim that adds a type forwarder for `f16` (G14-F10). The error message names the assembly `Unity.Burst`, which is present (the package shim), so the message is misleading.
- Finding's mechanism (G14-F10, from the IL of `Burst.Compiler.IL.dll`, not from Burst's source): the `ILTypeSystem` constructor resolves the assembly `Unity.Burst` and calls Cecil's `ModuleDefinition.GetType("Unity.Burst.Intrinsics.f16")`, which returns only types defined in that module, not forwarded ones. In Burst 2.0.0 `f16` is defined in `UnityEngine.BurstModule` and the shim's `TypeForwarders.cs` does not forward it; the failure is swallowed, the cached `f16` type stays null, and `get_F16` later throws a new resolution exception. Other engine-type lookups go through `BurstModuleAssembly.Get`, which tries `UnityEngine.BurstModule` first. Only intrinsics that build a vector of `f16` elements need this lookup; scalar ones take the type from the call's signature. With a test `Unity.Burst.dll` that defines `f16` itself, `vaddq_f16` became `fadd v0.8h, v0.8h, v1.8h` and `vcvt_f32_f16` became `fcvtl v0.4s, v0.4h` (diagnostic only, not a workaround to ship).

### Workaround

Use the scalar FP16 intrinsics (`vaddh_f16` and the rest), or keep half data as `float` in Burst code; on x86 the F16C conversions (`cvtph_ps`) compile (G14-F10). Leaving ARMV8A_AARCH64_HALFFP and ARMV9A unticked lets an Android build succeed but folds the FP16 path away; the macOS Apple-silicon slice has no such setting (G14-F09).

### Open

- macOS: only the Inspector's macOS platform option was used; a macOS arm64 player build was not tried (the finding says that slice is always ARMV8A_AARCH64_HALFFP, G14-F09).
- A full Android build with Gradle and a run on a device were not done; the export stops at the Burst step, before Gradle.
- `vcvt_f16_f32` (float to half) takes the same path in principle, not probed; how Burst compiles `Unity.Mathematics.half` and `math.f16tof32` was not probed.
- Other Burst versions not tested.

## 13. IL2CPP: `Mathf.Round` and `Math.Round` return the next integer for values just below .5 and for large odd integers

- Where to file: Unity Bug Reporter, area IL2CPP.
- Title: IL2CPP `Mathf.Round(0.49999997f)` returns 1 and `Mathf.Round(8388609f)` returns 8388610 (`Math.Round(2^52+1)` likewise): libil2cpp `bankers_roundf`/`bankers_round` compute `floor(x + 0.5)`, and the addition rounds first; Mono returns the nearest integer
- Versions: Unity 6000.6.11f1, IL2CPP Windows x64 player (non-development, default C++ compiler configuration and stripping, API compatibility .NET Standard); control: the Mono player of the same project.
- Host: Windows 10 19045 x64, Intel Core i7-5930K.
- Findings: Z326-F07 (first seen with the standalone `il2cpp.exe` of 6000.6.11f1 Release x64 against the player IL2CPP CoreModule; libil2cpp source read); A02-F13 and A06-F20 (the `Mathf.h` intrinsic mappings); repro project verified 2026-12-21 (twice, the second time on the delivered folder).
- Existing reports (Unity Issue Tracker, 2026-12-21, browser, see method above): "Mathf.Round" (1, UI Toolkit element rounding), "Math.Round" (1, a Web Platform fix), "Round IL2CPP", "IL2CPP rounding" and "bankers_round" (0), "rounding" (25, none about Math.Round), "round half", "midpoint" and the "IL2CPP" list: no match. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): still wrong; IL2CPP Windows x64 player, two runs, the same six lines (0.49999997 gives 1, -0.49999997 gives -1, 8388609 gives 8388610, 0.49999999999999994 gives 1, 4503599627370497 gives 4503599627370498, 2.5 gives 2); `il2cpp-codegen.h` still uses `floor(x + 0.5)` / `floorf(x + 0.5f)`. Mono control not re-run.

### Repro project

Folder `bug-repros/13-il2cpp-mathf-round`. These files use LF line endings.

Files:

- `Assets/RoundRepro.cs`:

```csharp
using System;
using UnityEngine;

public class RoundRepro : MonoBehaviour
{
    // Read from fields so no compiler can fold the calls.
    static readonly float[] floats = { 0.49999997f, -0.49999997f, 8388609f, 2.5f };
    static readonly double[] doubles = { 0.49999999999999994, 4503599627370497.0 };

    void Start()
    {
        foreach (float f in floats)
            Debug.Log($"Mathf.Round({f:R}) = {Mathf.Round(f):R}");
        foreach (double d in doubles)
            Debug.Log($"Math.Round({d:R}) = {Math.Round(d):R}");
        Application.Quit();
    }
}
```

- `Assets/Main.unity`: one GameObject `RoundRepro` holding the `RoundRepro` component.
- The two `.meta` files; `Packages/manifest.json`, `Packages/packages-lock.json` and `ProjectSettings/*` as `-createProject` and the first import wrote them.

Packages: none added (the fresh `-createProject` manifest: `com.unity.ide.rider` 3.1.0, `com.unity.ide.visualstudio` 2.0.26, built-in modules). No asmdef.

Settings changed from a fresh project:

- Player > Other Settings (Standalone): Scripting Backend IL2CPP (`scriptingBackend: Standalone: 1`). C++ Compiler Configuration, Managed Stripping Level and API Compatibility Level keep the fresh defaults.
- Build Settings scene list: `Assets/Main.unity` (`ProjectSettings/EditorBuildSettings.asset`).
- Development Build off (fresh default).

Steps (Editor UI):

1. Open the project with 6000.6.11f1 (Windows Build Support (IL2CPP) installed).
2. File > Build Profiles > Windows (Architecture x64) > Build to any folder outside the project, then run the player. It quits by itself after logging.
3. Read `Player.log` in `LocalLow\DefaultCompany\13-il2cpp-mathf-round`.
4. Control: Edit > Project Settings > Player > Other Settings > Scripting Backend: Mono, build and run again (or enter Play mode in the Editor, which uses Mono).

Batch check (the scene was made by a temporary Editor script, removed before the builds):

```
Unity.exe -batchmode -nographics -quit -projectPath <project> -buildTarget Win64 -buildWindows64Player <outside>\p.exe -logFile <log>
<outside>\p.exe -batchmode -nographics -logFile <player log>
```

Check:

- Expected (nearest integer, ties to even; the Mono player prints this):

```
Mathf.Round(0.49999997) = 0
Mathf.Round(-0.49999997) = 0
Mathf.Round(8388609) = 8388609
Mathf.Round(2.5) = 2
Math.Round(0.49999999999999994) = 0
Math.Round(4503599627370497) = 4503599627370497
```

- Actual, IL2CPP player (`Build Finished, Result: Success.`, player exit code 0, two builds and runs):

```
Mathf.Round(0.49999997) = 1
Mathf.Round(-0.49999997) = -1
Mathf.Round(8388609) = 8388610
Mathf.Round(2.5) = 2
Math.Round(0.49999999999999994) = 1
Math.Round(4503599627370497) = 4503599627370498
```

### Expected vs actual

- Expected: `Mathf.Round` "Returns f rounded to the nearest integer number" (Unity Scripting API). `Math.Round(Double)` rounds "to the nearest integral value, and rounds midpoint values to the nearest even number" (.NET API). 0.49999997f and 0.49999999999999994 are below the half, so they round to 0. 8388609f (2^23+1) and 4503599627370497 (2^52+1) are already integers, so they come back unchanged.
- Actual: IL2CPP rounds them up to the next integer: 1, -1, 8388610 and 4503599627370498. Exact halves are correct (2.5 gives 2).
- Cause, from the libil2cpp source shipped with the Editor (`il2cpp/libil2cpp/codegen/il2cpp-codegen.h`, the non-`__ARMCC_VERSION` branch): `bankers_roundf` returns `floorf(x + 0.5f)` (`ceilf(x - 0.5f)` below zero) whenever `modf` does not see an exact .5, and `bankers_round` does the same in double. The sum `x + 0.5` is rounded to the nearest float or double before the `floor`. For 0.49999997f (0.5 - 2^-25) the exact sum 1 - 2^-25 lies halfway between the floats 1 - 2^-24 and 1.0 and rounds to the even 1.0f. For 2^23+1 the spacing is 1, so 2^23+1.5 rounds to the even 2^23+2. `Mathf.Round` maps to `bankers_roundf` through the `intrinsics/UnityEngine.CoreModule/UnityEngine/Mathf.h` mapping, `Math.Round(double)` to `bankers_round`. Suggested fix: use `nearbyint`/`rint` (round-to-nearest-even under the default FP mode) or `roundeven` instead of `floor(x + 0.5)`.

### Workaround

On IL2CPP, do not rely on `Mathf.Round` for values just below a half or for odd integers in [2^23, 2^24), or on `Math.Round(double)` near 2^52. `Mathf.RoundToInt` is correct for every float, because the float is widened to double first and `x + 0.5` is exact in double (Z326-F07). For round-half-up, use `(int)Math.Floor((double)x + 0.5)`.

### Open

- Other Unity versions not checked besides the 6000.7.1f1 retest; Master C++ configuration not built; only Windows x64 was run. Z326-F07 compiled the same generated C++ for ARM64 with NDK clang and saw the same `modf`/`floor` path, but it was not run there.
- Builds with Arm Compiler (`__ARMCC_VERSION`) use `__builtin_round`, which rounds halves away from zero (2.5 to 3), a different deviation; not built or run.
- Duplicate search: done 2026-12-21 in the browser, no match (see Existing reports).

## 14. Mono (Windows x64): a `stackalloc` of 4080 bytes or more is only partly zeroed although the method has `localsinit`

- Where to file: Unity Bug Reporter, area Scripting (Mono runtime; area name not checked in the reporter).
- Title: Mono on Windows x64 zeroes only (size rounded up to 16) mod 4096 bytes of a `stackalloc` buffer in a `localsinit` method; every full 4 KB page keeps stale stack data (Editor and Mono players)
- Versions: Unity 6000.6.11f1; Editor (edit mode and Play mode) and a default Windows x64 Mono player (non-development), both from the repro project; an IL2CPP player of the same project as the control. Host for the repro: Windows 10 19045 x64, Intel Core i7-5930K.
- Findings: Z007-F01 (probe with the 6000.6.11f1 x64 player runtime and the Editor's runtime in a small host, machine code and `mini-amd64.c` read), merged UNSAFE-13; repro project verified 2026-12-21.
- Existing reports (Unity Issue Tracker, 2026-12-21, read-only, default filters, not signed in): "stackalloc": 3 (NativeText stack overflow on Windows, two Burst span hangs), "localloc": 25 unrelated fuzzy matches, "uninitialized memory": 1 (a camera background issue). No match. Recheck 2026-12-21 (see method above): "stackalloc" (7, adds UUM-15533, IL2CPP `stackalloc int[0]`, Closed, another backend and bug), "Mono stackalloc", "localsinit", "SkipLocalsInit" (a CoreCLR CS0104 error), "zeroed", "uninitialized" and the "Mono" list: no match. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): still wrong; Editor edit mode, Editor Play mode and a Windows x64 Mono player (3 runs) all print `16:0 4064:0 4080:0 4095:4095 4096:4096 4097:4081 5000:4088 8192:8192 12000:8192 20000:16384`, the same as 6000.6.11f1. IL2CPP control not re-run.

### Repro project

Folder `bug-repros/14-mono-stackalloc-zeroing`. One MonoBehaviour and a scene. The C# file uses LF line endings.

Files:

- `Assets/Repro/StackallocRepro.cs`:

```csharp
using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class StackallocRepro : MonoBehaviour
{
    static readonly int[] Sizes = { 16, 4064, 4080, 4095, 4096, 4097, 5000, 8192, 12000, 20000 };

    void Start()
    {
        Debug.Log(Run());
        Application.Quit();
    }

    // For each size: fill 64 KB of stack with 0xAB, then count the non-zero bytes of a fresh stackalloc of that size.
    // The method has localsinit (Roslyn's default), so every count must be 0.
    public static string Run()
    {
        var counts = new int[Sizes.Length];
        for (int i = 0; i < Sizes.Length; i++)
        {
            DirtyStack();
            counts[i] = CountNonZero(Sizes[i]);
        }
        var sb = new StringBuilder("stackalloc non-zero bytes (size:count):");
        for (int i = 0; i < Sizes.Length; i++) sb.Append(' ').Append(Sizes[i]).Append(':').Append(counts[i]);
        return sb.ToString();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void DirtyStack()
    {
        Span<byte> junk = stackalloc byte[65536];
        junk.Fill(0xAB);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int CountNonZero(int size)
    {
        Span<byte> buffer = stackalloc byte[size];
        int count = 0;
        for (int i = 0; i < buffer.Length; i++)
            if (buffer[i] != 0) count++;
        return count;
    }
}
```

- `Assets/Repro.unity`: one GameObject `StackallocRepro` with `StackallocRepro`.
- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages: none added (the fresh manifest). No asmdef and no unsafe code: the `Span<byte>` form of `stackalloc` needs neither.

Settings changed from a fresh project: Build Settings scene list = `Assets/Repro.unity` (`ProjectSettings/EditorBuildSettings.asset`); `ProjectSettings/SceneTemplateSettings.json` was created by Unity when the scene was made. Scripting backend Mono (the default), Development Build off.

Steps (Editor UI):

1. Open the project in 6000.6.11f1.
2. Open `Assets/Repro.unity`, press Play and read the Console line.
3. Player: File > Build Profiles > Windows (x64, Development Build off, default settings) > Build, into a folder outside the project. Run the built `.exe` and read the player log (`Player.log` in `LocalLow\DefaultCompany\14-mono-stackalloc-zeroing`, or pass `-logFile run.log`): the same line as in the Editor.
4. Control: switch Player > Scripting Backend to IL2CPP, build and run again: every count is 0.

Batch check (the scene was made, edit mode and Play mode were run and the backend was switched from a temporary Editor script `ReproCheck`, removed before the final open: `MakeScene` creates the scene with `EditorSceneManager.NewScene`, adds the GameObject, saves it and sets `EditorBuildSettings.scenes`; `EditMode` logs `StackallocRepro.Run()`; `Play` opens the scene and sets `EditorApplication.isPlaying = true`; `SetBackend` sets the Standalone scripting backend; `ProjectSettings.asset` was restored from a copy after the IL2CPP build):

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod ReproCheck.MakeScene -logFile <log> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod ReproCheck.EditMode -logFile <log> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod ReproCheck.Play -logFile <log>   (Play mode in the batch-mode Editor; line logged, Editor stopped afterwards)
Unity.exe -batchmode -nographics -projectPath <project> -buildWindows64Player <outside>\mono\p.exe -logFile <log> -quit   (Build Finished, Result: Success)
p.exe -batchmode -nographics -logFile <log>   (3 runs)
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod ReproCheck.SetBackend -il2cpp -logFile <log> -quit
Unity.exe -batchmode -nographics -projectPath <project> -buildWindows64Player <outside>\il2cpp\p.exe -logFile <log> -quit   (Build Finished, Result: Success)
p.exe -batchmode -nographics -logFile <log>   (3 runs)
Unity.exe -batchmode -nographics -projectPath <project> -logFile <log> -quit   (final open: exit 0, 0 compile errors, no project file changed)
```

Check:

- Expected: `stackalloc non-zero bytes (size:count): 16:0 4064:0 4080:0 4095:0 4096:0 4097:0 5000:0 8192:0 12000:0 20000:0` (the IL2CPP player's output).
- Actual, Editor edit mode, Editor Play mode and the Mono player (all 3 runs), the same line:

```
stackalloc non-zero bytes (size:count): 16:0 4064:0 4080:0 4095:4095 4096:4096 4097:4081 5000:4088 8192:8192 12000:8192 20000:16384
```

### Expected vs actual

Expected: in a method with the `localsinit` flag (Roslyn's default; no `[SkipLocalsInit]`), the `localloc` block is initialized to 0 ("The block of memory returned is initialized to 0 only if the initialize flag on the method is `true`", `OpCodes.Localloc` docs; ECMA-335 Partition III `localloc`), as on IL2CPP and for every size below 4080 bytes on Mono.

Actual: only (size rounded up to 16) mod 4096 bytes are zeroed; every full 4 KB page keeps what was on the stack before (here the 0xAB fill). Code that reads a `stackalloc` buffer before writing it (counters, histograms, bit sets, hash tables) gives wrong results, and stale stack data can leak. Findings beyond the project:

- Mechanism (Z007-F01, `mono/mini/mini-amd64.c` and the JIT's machine code): on `TARGET_WIN32`, `mono_emit_stack_alloc` probes the stack one page at a time and counts the size register down by 4096 per page; the clear that follows (`shr` plus `rep stosq`) uses the same register, which by then holds only the remainder. On other x64 operating systems the page loop runs only when the buffer is not zeroed; the x86 backend (`mini-x86.c`) zeroes each page inside its loop; Mono ARM64 always zeroes the full size (A19-F10).
- Z007-F01 got the same counts with the Editor's own Mono runtime and with the x64 player runtime outside Unity, for the pointer form and the `Span<byte>` form and for constant and variable sizes.
- Upstream (Z007-F01, checked 2026-12-11, not re-checked): mono/mono `main` and dotnet/runtime `main` have the same amd64 code; no issue or fix was found.
- The C# reference calls the content of `stackalloc` memory undefined; that covers `[SkipLocalsInit]` methods. The method here carries `localsinit`, Mono does emit a clear for it, and the clear is short only because of the reused register.

### Workaround

Clear large buffers yourself (`span.Clear()`) when the code reads before writing, or keep zero-dependent `stackalloc` buffers under 4080 bytes (Z007-F01, UNSAFE-13). IL2CPP builds are not affected.

### Open

- macOS and Linux Mono (x64) and Windows x86 Mono are correct by source reading only (Z007-F01); not run.
- Other Unity versions (besides the 6000.7.1f1 retest) and later 6000.6 patches not tested.
- Whether to report it upstream (mono/mono, dotnet/runtime) is Mark's decision (HANDOFF Open decisions).

## 15. Burst: `Interlocked` operations are not a full fence on ARMV8A_AARCH64 for Android, iOS, Linux and macOS

- Where to file: Unity Bug Reporter, area Burst.
- Title: Burst 2.0.0 compiles `Interlocked.Increment` / `CompareExchange` on ARMV8A_AARCH64 to an `ldaxr`/`stlxr` loop with no `dmb` for Android, iOS, Linux and macOS, so plain loads and stores around the call can be reordered, unlike .NET's full-fence `Interlocked`, Unity's Mono and IL2CPP, and Burst's own Windows ARM64 and x64 output
- Versions: Unity 6000.6.11f1, Burst 2.0.0; targets ARMV8A_AARCH64 (Burst Inspector platform options Android, iOS, Linux, macOS), compared with Windows, ARMV8A_AARCH64_HALFFP, ARMV9A, X64_SSE2 and AVX2.
- Host: only generated code was examined (compile only); no runtime failure or reordering was observed, and no ARM64 hardware was available. Burst Inspector of the 6000.6.11f1 Windows Editor with the repro project (Windows 10 19045 x64, Intel Core i7-5930K); first seen with standalone `bcl.exe --platform=Android` (Z163-F07).
- Findings: Z163-F07 (first seen; its "Windows ARM64" line corrected by the repro: Windows gets a `dmb`), Z386-F05 (Arm ARM text), Z055-F04 (Mono and IL2CPP ARM64 put `dmb ish` after the atomic); merged rule CONC-03; repro project verified 2026-12-21.
- Existing reports (Unity Issue Tracker, 2026-12-21, browser, see method above; Editor and Burst package): "Interlocked" (1: UUM-77985 "Slow synchronization primitives (lock, volatile, interlocked) on IL2CPP", Closed, IL2CPP performance), "CompareExchange", "fence", "memory barrier", "ARMV8A", "atomic", "dmb" and "ldaxr" (graphics fences, a WASM Burst Inspector issue, BUR-2826 a crash on `burst_Intrinsic_atomic_or`, Closed) and the "Burst" lists: no match. Burst 1.8 changelog: Interlocked entries only up to 1.3.0 (Interlocked.Read, float and double Exchange), no fence fix. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces (generated code); Burst 2.0.0, compiler build a6503e3c; ARMV8A_AARCH64 for Android, iOS, Linux and macOS still `ldaxr`/`stlxr` with no `dmb`, Windows (and the default platform) still `dmb ish` after the loop; x64 `lock` forms and the IR (`seq_cst`, no `fence`) unchanged. One change: ARMV8A_AARCH64_HALFFP and ARMV9A with the Windows (and the default) platform now emit `ldaddal`/`casal` without the trailing `dmb ish` that 6000.6.11f1 emits there (6000.6.11f1 rechecked the same day in a copy of the repro project, Burst Inspector internal API); Android and iOS unchanged (`ldaddal`/`casal`, no `dmb`). A successful `*al` operation is fully ordered by itself, so this change is not the bug (see Check); project upgrade changed only the IDE packages and added three modules.

### Repro project

Folder `bug-repros/15-burst-interlocked-armv8a-fence`. Two static Burst methods: a plain store, an `Interlocked` call, a plain load (the shape of a Dekker-style handshake). These files use LF line endings.

Files:

- `Assets/InterlockedRepro.cs`:

```csharp
using System.Threading;
using Unity.Burst;

[BurstCompile]
public static unsafe class InterlockedRepro
{
    // Plain store, Interlocked call, plain load. In .NET an Interlocked call is a full fence,
    // so the load of *other cannot be performed before the store to *data is visible.
    [BurstCompile]
    public static int StoreIncrementLoad(int* data, int* counter, int* other)
    {
        *data = 1;
        Interlocked.Increment(ref *counter);
        return *other;
    }

    [BurstCompile]
    public static int StoreCompareExchangeLoad(int* data, int* flag, int* other)
    {
        *data = 1;
        Interlocked.CompareExchange(ref *flag, 1, 0);
        return *other;
    }
}
```

- `Assets/InterlockedRepro.asmdef`:

```json
{
    "name": "InterlockedRepro",
    "allowUnsafeCode": true
}
```

- The two `.meta` files; `Packages/manifest.json`, `Packages/packages-lock.json` and `ProjectSettings/*` as `-createProject` and the first import wrote them.

Packages: none added (the fresh manifest: `com.unity.ide.rider` 3.1.0, `com.unity.ide.visualstudio` 2.0.26, built-in modules); Burst 2.0.0 is built into the Editor.

Settings changed from a fresh project: none. Unsafe code comes from the asmdef, so Player > Allow unsafe code stays off. Burst menu settings unchanged.

Steps (Editor UI):

1. Open the project in 6000.6.11f1.
2. Jobs > Burst > Open Inspector.
3. In the left list select `StoreIncrementLoad(...)`.
4. Set the target dropdown to `ARMV8A_AARCH64` and the platform to Android (or iOS): between `str w8, [x0]` and `ldr w0, [x2]` there is only the `ldaxr`/`stlxr` loop, no `dmb`.
5. Same with platform Windows: a `dmb ish` follows the loop. Target `X64_SSE2`: `lock inc dword ptr [rdx]`.
6. Repeat with `StoreCompareExchangeLoad(...)`.

Batch check: the Inspector output was read through Burst's internal Inspector API (`BurstCompiler.GetInspectorEntryPoints` / `GetInspectorDisassembly` by reflection, the method V33 used) from a temporary Editor script `Assets/Editor/InspectorDump.cs`, removed afterwards (not in the project); safety checks off, passed as a compile option; assembly view, plus the IR and optimized IR views for ARMV8A_AARCH64.

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod InspectorDump.Run -dumpJobs StoreIncrementLoad,StoreCompareExchangeLoad -dumpTargets ARMV8A_AARCH64,ARMV8A_AARCH64_HALFFP,ARMV9A,X64_SSE2,AVX2 -dumpOut <out> -logFile <log> -quit
(the same for the three Arm targets with -dumpPlat Android and -dumpPlat iOS; ARMV8A_AARCH64 with -dumpPlat Windows, Linux, macOS; ARMV8A_AARCH64_HALFFP and ARMV9A with -dumpPlat Windows; ARMV8A_AARCH64 with -dumpOpt 2 and 3 for IR)
Unity.exe -batchmode -nographics -projectPath <project> -logFile <log> -quit   (final open after removing the script: exit 0, 0 compile errors)
```

Check:

- Expected: every target and platform puts a full barrier between the plain store and the plain load, as x64 does with its `lock` prefix and as Unity's Mono and IL2CPP ARM64 do with `dmb ish` after the atomic.
- Actual, ARMV8A_AARCH64, platform Android (iOS, Linux, macOS the same), `StoreIncrementLoad`:

```
	str	w8, [x0]
.LBB4_1:
	ldaxr	w8, [x1]
	add	w8, w8, #1
	stlxr	w9, w8, [x1]
	cbnz	w9, .LBB4_1
	ldr	w0, [x2]
```

- Actual, ARMV8A_AARCH64, platform Android, `StoreCompareExchangeLoad`: `str w8, [x0]`, then `ldaxr w9, [x1]` / `cbnz w9, .LBB4_4` / `stlxr w9, w8, [x1]` / `cbnz w9, .LBB4_1`, then `ldr w0, [x2]`; failure path `.LBB4_4: clrex`, `ldr w0, [x2]`. No `dmb`.
- Actual, platform Windows, ARMV8A_AARCH64: the same loops followed by `dmb ish` on the success path; the CompareExchange failure path (`clrex`) has no `dmb`. HALFFP and ARMV9A on Windows and on the default platform: `ldaddal` / `casal` followed by `dmb ish` (rechecked on 6000.6.11f1 on 2026-12-21; 6000.7.1f1 no longer emits this `dmb ish`, see the retest line); on Android: `ldaddal` / `casal` with no `dmb`.
- Which of these is the bug: by Arm's memory model a successful LSE operation with the `al` suffix (`ldaddal`, `casal`) has acquire and release semantics on one access and is itself fully ordered, so a missing `dmb` after it is not the bug. The bug is the ARMV8A_AARCH64 `ldaxr`/`stlxr` loop without a `dmb` (an acquire load plus a release store, not a full barrier), and its CompareExchange failure path (`clrex`, no `dmb`, on every platform including Windows); whether a failed `casal` orders the plain accesses is open.
- Actual, X64_SSE2 and AVX2: `lock inc dword ptr [rdx]` and `lock cmpxchg dword ptr [rdx], ecx` between the store and the load.
- IR (ARMV8A_AARCH64, unoptimized and optimized): `atomicrmw add ptr %counter, i32 1 seq_cst` and `cmpxchg ptr %flag, i32 0, i32 1 seq_cst seq_cst`, no `fence`.

### Expected vs actual

Expected: `Interlocked` methods are full fences, as the .NET runtime memory model states ("effects of reads and writes must be observable no later or no earlier than a full-fence operation", `docs/design/specs/Memory-model.md` in dotnet/runtime), as Mono documents (Interlocked methods "all have sequential consistency semantics") and as Unity's Mono and IL2CPP ARM64 code implements; Burst's Manual says Burst supports "all methods provided by System.Threading.Interlocked" and states no weaker ordering.

Actual: on ARMV8A_AARCH64 for Android, iOS, Linux and macOS, the atomic is an `ldaxr`/`stlxr` pair with no barrier. Under the Arm memory model (Arm ARM B2.3; Arm's herdtools7 model; Linux commit 8e86f0b409a4 "arm64: atomics: fix use of acquire + release for full barrier semantics") an acquire load plus a release store is not a full barrier: the plain store before the call and the plain load after it may be reordered with each other. On ARMV8A_AARCH64_HALFFP and ARMV9A the successful `ldaddal`/`casal` is fully ordered by itself, so only their failed-CompareExchange path is in question (see Open). Code that relies on the .NET rule, such as a store-then-load handshake through an `Interlocked` call or plain data published before an `Interlocked` flag, is ordered on x64 and Windows ARM64 but, by the Arm memory model, not on iOS or Android ARMV8A devices (not observed at runtime). Burst passes the operations to LLVM as C++-style `seq_cst` atomics, which order only atomic accesses among themselves; the platform difference appears to come from LLVM's AArch64 backend adding a trailing `dmb` for Windows targets (not confirmed in LLVM source). ECMA-335 Partition I §12.6.5 asks only for "implicit acquire/release operations", which the loop meets; the stronger rule is the .NET runtime memory model's.

### Workaround

Put `Thread.MemoryBarrier()` (`dmb ish` on every Arm target, Z163-F07) between a store and a later load that must not reorder, and make every shared access in a lock-free protocol an atomic or a `Volatile` access; do not rely on an `Interlocked` call to order plain data.

### Open

- No runtime reordering observed: no ARM64 hardware here; the report rests on generated code and Arm's memory model.
- tvOS, visionOS and Windows ARM64 player builds not run; HALFFP/ARMV9A checked for Android, iOS, Windows and the default platform only. Whether a failed `casal` (HALFFP, ARMV9A) orders an earlier plain store was not analysed; on Windows this matters from 6000.7.1f1, which dropped the `dmb ish` after `casal`.
- Whether Unity intends .NET full-fence semantics for Burst or C++ `seq_cst` semantics is not documented; Unity may answer "documentation". Other Burst versions not tested.
- Unity Issue Tracker duplicate search: done 2026-12-21, no match (see Existing reports).

## 16. IL2CPP: a struct with a plain array field throws OutOfMemoryException in P/Invoke on non-Windows targets

- Where to file: Unity Bug Reporter, area IL2CPP.
- Title: IL2CPP P/Invoke with a struct holding an array field (no `MarshalAs`) throws "System.OutOfMemoryException: Insufficient memory to continue the execution of the program." on WebGL (generic COM targets) instead of PlatformNotSupportedException
- Versions: Unity 6000.6.11f1, il2cpp of that Editor; WebGL (IL2CPP), default player settings; checked in Chromium (Claude browser pane). By libil2cpp source the same path is used on every target where `IL2CPP_USE_GENERIC_COM` is set (all non-Windows targets and Windows "games" targets); only WebGL was run.
- Findings: Z011-F10 (generated C++ and libil2cpp source); repro project verified 2026-12-21.
- Existing reports (Unity Issue Tracker, 2026-12-21, browser, see method above): "SAFEARRAY", "P/Invoke struct array", "marshaling struct array", "DllImport struct", "MarshalAs" and "Marshal.SizeOf" (0); "struct array field" (12, serialization and Burst, none about P/Invoke); "OutOfMemoryException" (6) and "PlatformNotSupportedException" (5: Mono "Operation is not supported on this platform" issues, an IL2CPP `ValidateSchema` error, a Web `BindJSImportST` MissingMethodException), none about marshaling; "marshal array" (1, a Mono `copy_from_unmanaged_fixed` crash); "WebGL marshal" (1: UUM-33942, blittable classes not pinned, Fixed) and the "IL2CPP" list: no match. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): still wrong; WebGL build, served from 127.0.0.1 and opened in Chromium, logs the same two lines ("null array: System.PlatformNotSupportedException: Operation is not supported on this platform." and "int[4] array: System.OutOfMemoryException: Insufficient memory to continue the execution of the program."); the libil2cpp `SafeArrayCreate` stub and the `IL2CPP_E_OUTOFMEMORY` path are unchanged.

### Repro project

Folder `bug-repros/16-il2cpp-struct-array-safearray`.

Files:

- `Assets/SafeArrayRepro.cs`:

```csharp
using System;
using System.Runtime.InteropServices;
using UnityEngine;

public static class SafeArrayRepro
{
    struct Data
    {
        public int[] values; // plain array field, no [MarshalAs]
        public int count;
    }

    [DllImport("__Internal")]
    static extern int ReproCount(ref Data data);

    [RuntimeInitializeOnLoadMethod]
    static void Run()
    {
        Call("null array", null);
        Call("int[4] array", new[] { 1, 2, 3, 4 });
    }

    static void Call(string label, int[] values)
    {
        var data = new Data { values = values, count = values?.Length ?? 0 };
        try { Debug.Log($"{label}: native returned {ReproCount(ref data)}"); }
        catch (Exception e) { Debug.Log($"{label}: {e.GetType().FullName}: {e.Message}"); }
    }
}
```

- `Assets/Plugins/Repro.jslib`:

```js
mergeInto(LibraryManager.library, {
  // Returns the struct's count field (the int after the 4-byte array field on wasm32).
  ReproCount: function (data) { return HEAP32[(data >> 2) + 1]; }
});
```

- `Assets/Main.unity`: an empty scene (no GameObjects; the script runs through `RuntimeInitializeOnLoadMethod`).
- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages: none added (the fresh `-createProject` manifest). No asmdef.

Settings changed from a fresh project:

- Build Settings scene list: `Assets/Main.unity`. Nothing else (WebGL player settings are the fresh defaults, including Gzip compression and "Explicitly Thrown Exceptions Only").

Steps (Editor UI):

1. Open the project with 6000.6.11f1 (Web Build Support installed).
2. File > Build Profiles > Web > Switch Platform, then Build And Run.
3. In the browser that opens, open the developer console (F12) and read the two log lines below.

Batch check: there is no `-buildWebGLPlayer` argument, and `-build` needs a build profile asset. The check used a temporary Editor script, not in the project, that calls `BuildPipeline.BuildPlayer(new[] { "Assets/Main.unity" }, <outside>, BuildTarget.WebGL, BuildOptions.None)`, run with:

```
Unity.exe -batchmode -nographics -projectPath <project> -buildTarget WebGL -executeMethod TempBuild.Build -logFile <log>
```

The build was served from 127.0.0.1 with `Content-Encoding: gzip` for the `.gz` files and opened in Chromium.

Check:

- Expected: both calls fail with the same "not supported" exception (`System.PlatformNotSupportedException`, or a `MarshalDirectiveException` as CoreCLR raises for this field without COM interop: "Array fields must be paired with ByValArray").
- Actual: `Build Finished, Result: Success.`; the browser console shows:

```
null array: System.PlatformNotSupportedException: Operation is not supported on this platform.
int[4] array: System.OutOfMemoryException: Insufficient memory to continue the execution of the program.
```

### Expected vs actual

- Expected: an array field without `MarshalAs` defaults to SAFEARRAY marshaling (.NET "Default Marshalling for Arrays", "Arrays within Structures"). On targets without SAFEARRAY support the call should fail with an exception that says the operation is unsupported, as it does for a null array.
- Actual: for any non-null array the call throws `OutOfMemoryException`, although memory is plentiful. In libil2cpp 6000.6.11f1, `os/Generic/COM.cpp` `COM::SafeArrayCreate` is a stub that returns NULL, and `vm/COM.cpp` `COM::MarshalSafeArray` treats NULL as `IL2CPP_E_OUTOFMEMORY`. The other generic stubs (`SafeArrayDestroy`, `SafeArrayAccessData`) return `IL2CPP_COR_E_PLATFORMNOTSUPPORTED`.
- The misleading message sends developers hunting for a memory problem. The real cause is the missing `[MarshalAs(UnmanagedType.ByValArray, SizeConst = N)]` (or a pointer field).

### Workaround

Keep managed arrays out of P/Invoke structs. Use one of these instead:

- a `fixed` buffer;
- `[MarshalAs(UnmanagedType.ByValArray, SizeConst = N)]` for an inline array;
- a pointer plus a length to pinned or native memory.

### Open

- Only WebGL was run. Android, iOS, Linux, macOS and Windows "games" targets come from libil2cpp source (`IL2CPP_USE_GENERIC_COM`) and were not run.
- Windows desktop players marshal the field as an OLE SAFEARRAY (documented .NET default; generated code checked in Z011-F10, not re-run for this report).
- Mono differs from both CoreCLR and IL2CPP: it passes a pointer to the elements, and on the copy back it throws a MarshalDirectiveException ("can't be marshalled as LPArray"). This is not part of this report.
- Other Unity versions not checked besides the 6000.7.1f1 retest. Unity Issue Tracker not searched.

## 17. Project Auditor: with the Editor's bundled rules package 1.0.1, code analysis stops at the first method of each assembly and reports almost nothing

- Where to file: Unity Bug Reporter, area Project Auditor (Editor).
- Title: Project Auditor in 6000.6.11f1 with `com.unity.project-auditor-rules` 1.0.1 (the version the Editor ships) skips the code rules of each assembly: "Could not find file ...Rules/ObsoleteDatabase.json" is logged as a warning and the audit returns almost no code issues
- Versions: Unity 6000.6.11f1 (Project Auditor built into the Editor, `UnityEditor.ProjectAuditorModule.dll`; the Editor carries `Data/Resources/PackageManager/Editor/com.unity.project-auditor-rules-1.0.1.tgz`); `com.unity.project-auditor-rules` 1.0.1; compared with 3.2.0. Host: Windows 10 19045 x64, Intel Core i7-5930K.
- Findings: Z762-F03 (first seen: 4 code issues with 1.0.1 against 80 with 3.2.0 in the probe project); repro project verified 2026-12-21.
- Existing reports (Unity Issue Tracker, 2026-12-21, read-only, default filters, not signed in): "ObsoleteDatabase": 0 results; "Project Auditor": 149 results, first page (25) read, no match (closest: a Fixed issue about the Rules package being required to run analysis, and a Fixed "Invalid ID string" issue when the manifest lists the Rules package). Other pages not read. Recheck 2026-12-21 (see method above): all "Project Auditor" pages (188) and every Project Auditor Rules package issue screened by title; "ObsoleteDatabase" (Editor and Rules package) and "rules 1.0.1": no match. Related, not duplicates: UUM-148029 "Obsolete API database does not contain entries for 6000.6 when running a Project Auditor code analysis" (Closed, As Designed: obsolete data lags behind the newest Unity version), https://issuetracker.unity.com/issues/23677 , about missing entries, not a missing file that stops the analysis; UUM-151218 `Audit()` returns an empty report when the Rules package is missing (Fixed in 6000.6.2f1 and 6000.7.0b1). The Rules package changelog says 1.0.2 (2026-02-25) added the obsolete API database and 2.0.0 renamed `ObsoleteDatabase.json` to `ObsoleteDatabase.gen.json`. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): does not reproduce. Opening the project upgrades the pinned rules package from 1.0.1 to 3.2.0 (lock `"source": "registry"`; the Editor bundles only the 3.2.0 tgz, whose `Rules/` has `ObsoleteDatabase.gen.json`). There is no "Could not find file" warning, and the audit returns 9 code issues including all seven `AuditTarget.cs` calls. Not testable there: whether the 6000.7 module still drops the rest of an assembly when the obsolete database file is missing (the Editor never keeps 1.0.1). Still affects 6000.6.11f1, so the report is sent for 6.6.

### Repro project

Folder `bug-repros/17-auditor-rules-101`. One MonoBehaviour with seven calls that 1.0.1's own `ApiDatabase.json` reports, and an Editor menu item that runs the audit and prints the code issues. These files use LF line endings.

Files:

- `Assets/Scripts/AuditTarget.cs`:

```csharp
using UnityEngine;

// Each method holds one call that the rules package's ApiDatabase.json reports.
public class AuditTarget : MonoBehaviour
{
    public string ReadTag() => gameObject.tag;                         // GameObject.tag
    public string ReadName() => name;                                  // Object.name
    public Material ReadMaterial() => GetComponent<Renderer>().material; // Renderer.material
    public Vector3[] ReadVertices(Mesh m) => m.vertices;               // Mesh.vertices
    public RaycastHit[] Cast() => Physics.RaycastAll(Vector3.zero, Vector3.up); // Physics.RaycastAll
    public Object FindOne() => FindObjectOfType<Camera>();             // Object.FindObjectOfType
    void OnTriggerStay(Collider other) { }                             // MonoBehaviour.OnTriggerStay
}
```

- `Assets/Editor/RunAudit.cs`:

```csharp
using Unity.ProjectAuditor.Editor;
using UnityEditor;
using UnityEngine;

public static class RunAudit
{
    // Window > Analysis > Project Auditor does the same; this prints the code issues it finds.
    [MenuItem("Repro/Run Project Auditor")]
    public static void Run()
    {
        var report = new ProjectAuditor().Audit();
        var codeIssues = report.FindByCategory(IssueCategory.Code);
        Debug.Log($"Project Auditor found {codeIssues.Count} code issues");
        foreach (var issue in codeIssues)
            Debug.Log($"{issue.Id} {issue.Location?.FormattedPath} {issue.Description}");
    }
}
```

- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages: `com.unity.project-auditor-rules` 1.0.1 added to the fresh project's manifest (the version the Editor carries). Settings changed from a fresh project: none.

Steps (Editor UI):

1. Open the project in 6000.6.11f1.
2. Repro > Run Project Auditor (or Window > Analysis > Project Auditor > Analyze, then the Code view).
3. Read the Console.

Batch check:

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod RunAudit.Run -logFile <log> -quit   (exit 0; 2 runs)
```

### Expected vs actual

Expected: the code issues of all seven calls in `AuditTarget.cs` (all seven are in 1.0.1's `ApiDatabase.json`), or, if the installed rules package is too old for the module, an error that says so and a failed audit.

Actual (both runs):

```
Could not find file "<project>\Library\PackageCache\com.unity.project-auditor-rules@cdd6b1fac602\Rules\ObsoleteDatabase.json"   (warning, twice, from CodeModule:AnalyzeAssembly)
Project Auditor found 1 code issues
PAC2002 Assets/Editor/RunAudit.cs:11 'Unity.ProjectAuditor.Editor.ProjectAuditor' allocation
```

With 3.2.0 instead (same files; 3.2.0 taken from the tgz that the 6000.7.1f1 Editor carries, referenced with `file:` in a copy of the project), the same call returns 15 code issues, among them all seven `AuditTarget.cs` calls (PAC0223 line 6, PAC0231 line 7, PAC0039 line 8, PAC0069 line 9, PAC0008 line 10, PAC0234 line 11, PAC0031 line 12) plus PAC0194 and PAC2001. Cause: 1.0.1 has no `Rules/ObsoleteDatabase.json`; the module's obsolete-API analyzer (`ObsoleteAttributeAnalyzer`, through `ObsoleteLibrary.ReadFromDisk`) reads it on the first method body, and `CodeModule.AnalyzeAssembly` catches the exception and drops the rest of the assembly (seen with a placeholder file in a copy: the exception's stack runs `ObsoleteLibrary.ReadFromDisk` < `ObsoleteAttributeAnalyzer.Analyze` < `CodeModule.AnalyzeMethodBody` < `CodeModule.AnalyzeAssembly`).

### Workaround

Update `com.unity.project-auditor-rules` from the registry (1.0.2 or later carries the obsolete-API database, per its changelog in Z762-F03) and pin the version in `Packages/manifest.json`.

### Open

- Which version the Project Auditor window's Install Rules button installs in 6000.6.11f1 (the bundled 1.0.1 or a registry version) was not checked; if it is 1.0.1, every new user hits this.
- Whether UPM used the Editor's bundled tgz or the registry for 1.0.1 was not checked (lock file: `"source": "registry"`).
- 1.0.2 and 1.0.3 not tested here.

## 18. Project Auditor: rule PAC0058 (`OnGUI` method present) is never reported, while PAC0031 (`OnTriggerStay`) is

- Where to file: Unity Bug Reporter, area Project Auditor (Editor).
- Title: Project Auditor in 6000.6.11f1 never reports PAC0058 for a MonoBehaviour `OnGUI` method, although the rules package's `ApiDatabase.json` defines it; `OnTriggerStay` (PAC0031) in the same class is reported
- Versions: Unity 6000.6.11f1 (Project Auditor built into the Editor); `com.unity.project-auditor-rules` 3.2.0 (PAC0058 is in 1.0.1 too, but there bug 17 stops the analysis first). Host: Windows 10 19045 x64, Intel Core i7-5930K.
- Findings: Z762-F06 (first seen; module IL: message methods are matched through an event list that lacks `OnGUI`); repro project verified 2026-12-21 (with the 3.2.0 package, see Open).
- Existing reports (Unity Issue Tracker, 2026-12-21, read-only, default filters, not signed in): "Project Auditor OnGUI": 1 result (truncated package script file names, Closed). No match. Recheck 2026-12-21 (see method above): "PAC0058" and "PAC0031" (0), "OnGUI" with the Rules package filter (0), "OnGUI Project Auditor" (2: the issue above and UUM-140402, a Module Settings key error, Fixed) and the full Project Auditor and Rules package lists: no match. Rules package changelog: no OnGUI entry. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces with rules 3.2.0, resolved by UPM from the delivered manifest (lock `"source": "registry"`; its `Rules/ApiDatabase.json` still has the PAC0058 `OnGUI` entry). The log shows `Project Auditor found 1 code issues` and `PAC0031 Assets/Scripts/MessageTarget.cs:8 'UnityEngine.MonoBehaviour.OnTriggerStay' usage`, with no PAC0058 for `OnGUI` on line 9 (the six `RunAudit.cs` and `nunit.framework.dll` issues of 6000.6.11f1 are gone).

### Repro project

Folder `bug-repros/18-auditor-ongui-pac0058`. One MonoBehaviour with `OnGUI` and, as the control, `OnTriggerStay`; the same Editor menu item as report 17 (rules 1.0.1). These files use LF line endings.

Files:

- `Assets/Scripts/MessageTarget.cs`:

```csharp
using UnityEngine;

// ApiDatabase.json has a MonoBehaviour rule for both messages: PAC0031 (OnTriggerStay) and PAC0058 (OnGUI).
public class MessageTarget : MonoBehaviour
{
    int count;

    void OnTriggerStay(Collider other) { count++; } // reported as PAC0031
    void OnGUI() { count++; }                        // PAC0058 expected, never reported
}
```

- `Assets/Editor/RunAudit.cs`: the same file as in report 17 (rules 1.0.1).
- `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*` (the `.meta` files of the two scripts are made when the project is first opened).

Packages: `com.unity.project-auditor-rules` 3.2.0 added to the fresh project's manifest (from the registry). Settings changed from a fresh project: none.

Steps (Editor UI):

1. Open the project in 6000.6.11f1. Its `Packages/manifest.json` pins `com.unity.project-auditor-rules` 3.2.0, which UPM downloads from the registry when the project opens (internet connection needed). The Editor's bundled 1.0.1 cannot show this bug: report 17 stops the analysis first.
2. Repro > Run Project Auditor (or Window > Analysis > Project Auditor > Analyze, then the Code view).
3. Read the Console.

Batch check (on a copy whose manifest pointed `com.unity.project-auditor-rules` at the 3.2.0 tgz with `file:`):

```
Unity.exe -batchmode -nographics -projectPath <copy> -executeMethod RunAudit.Run -logFile <log> -quit   (exit 0)
```

### Expected vs actual

Expected: PAC0058 on `MessageTarget.cs:9` (the entry `{"id": "PAC0058", "type": "UnityEngine.MonoBehaviour", "method": "OnGUI"}` in `Rules/ApiDatabase.json`, no version bound) next to PAC0031 on line 8.

Actual:

```
Project Auditor found 7 code issues
PAC0031 Assets/Scripts/MessageTarget.cs:8 'UnityEngine.MonoBehaviour.OnTriggerStay' usage
```

and no PAC0058 (the other six issues are in `RunAudit.cs` and `nunit.framework.dll`).

### Open

- On 6000.6.11f1 verified with 3.2.0 taken from the tgz that the 6000.7.1f1 Editor carries (same version as the registry's), not with a registry download. The delivered manifest line `"3.2.0"` resolved from the registry in the 6000.7.1f1 retest (lock `"source": "registry"`); not on 6000.6.11f1.
- The cause (the module's event list) is from the finding's IL reading, not re-checked here.
- Whether Preferences > Analysis > Project Auditor > Use Roslyn Analyzers (PAR0022 covers `OnGUI`, Z762-F09) is meant to replace PAC0058 is not documented.

## 19. Project Auditor documentation: the Manual's `AnalysisParams` sample fails with CS0029, and the offline Scripting API copy gives `Categories` the wrong type

- Where to file: Unity Bug Reporter, documentation report (or the online Manual page's "Report a problem with this page" link).
- Title: Manual "Run Project Auditor from the command line": `Categories = new[] { IssueCategory.Code }` fails with CS0029 in 6000.6.11f1; `AnalysisParams.Categories` is `SerializableEnum<IssueCategory>[]`, but the offline Scripting API page installed with the Editor shows `SerializableEnum<IssueCategory>`
- Versions: Unity 6000.6.11f1 (Manual and Scripting API built 2026-11-24, offline copies in the Editor install; the online page is `https://docs.unity.com/en-us/engine/6000.6/manual/analysis/project-auditor/programming/run-from-command-line`). The online Scripting API pages for 6000.6 and 6000.7 (`https://docs.unity.com/en-us/engine/6000.7/script-reference/unity/projectauditor/editor/analysisparams/categories`) show the correct `SerializableEnum<IssueCategory>[]`; only the offline copy installed with the Editor is wrong. Host: Windows 10 19045 x64.
- Findings: Z762-F10 (first seen); repro project verified 2026-12-21.
- Existing reports (Unity Issue Tracker, 2026-12-21, read-only, default filters, not signed in): "AnalysisParams": 3 results (a null rule passed to `WithAdditionalDiagnosticRules`, Fixed; PrecompiledAssembly items when `Categories` did not include them, Closed; Cecil parsing every precompiled assembly, Closed). No match. Recheck 2026-12-21 (see method above): "AnalysisParams" (4), "CS0029" (7, none about Project Auditor), "Categories" with the Rules package filter (0), "Project Auditor documentation" (8, documentation links to the wrong version) and the full Project Auditor list: no match. Related: UUM-162793, `ProjectAuditor.Audit` throws ArgumentNullException when `Categories` is left null with an OnStarted callback (Fixed in 6000.7.0f1); the PrecompiledAssembly issue above (UUM-154778) was closed with a note that auditing one area reports every area of that module. Verdict: no duplicate found.
- Retest on 6000.7.1f1 (2026-12-21): reproduces. The sample still fails with `error CS0029: Cannot implicitly convert type 'Unity.ProjectAuditor.Editor.IssueCategory[]' to '...SerializableEnum<...IssueCategory>[]'`, and the 6000.7 online Manual still shows `Categories = new[] { IssueCategory.Code }`. The online Scripting API pages (6000.6 and 6000.7) show the correct `SerializableEnum<IssueCategory>[]`; only the offline copy installed with the Editor (6000.6.11f1 and 6000.7.1f1) lacks `[]`.

### Repro project

Folder `bug-repros/19-auditor-categories-sample`. The page's "Configure Project Auditor" sample, copied unchanged into the method of the page's first sample so that it compiles on its own. This file uses LF line endings.

Files:

- `Assets/Editor/ProjectAuditorCI.cs`:

```csharp
using System.Linq;
using Unity.ProjectAuditor.Editor;
using UnityEditor;
using UnityEngine;

// The Manual's "Configure Project Auditor" sample (Run Project Auditor from the command line),
// copied unchanged into the method of the page's first sample so that it compiles on its own.
public static class ProjectAuditorCI
{
    public static void AuditAndExport()
    {
        string reportPath = "my-report.projectauditor";
        var projectAuditor = new ProjectAuditor();

        int foundIssues = 0;
        var analysisParams = new AnalysisParams
        {
          Categories = new[] { IssueCategory.Code },
          AssemblyNames = new[] { "Assembly-CSharp" },
          Platform = BuildTarget.Android,
          CodeOptimization = CodeOptimization.Debug,
          OnIncomingIssues = issues => { foundIssues += issues.Count(); },
          OnCompleted = (report) =>
          {
            Debug.Log($"Found {foundIssues} code issues");
            report.Save(reportPath);
          }
        };
        projectAuditor.AuditAsync(analysisParams);
    }
}
```

- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`.

Packages: none added. Settings changed from a fresh project: none.

Steps (Editor UI):

1. Open the project in 6000.6.11f1.
2. Read the Console after the script compile.

Batch check:

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -logFile <log> -quit   (exit 1, "Scripts have compiler errors")
```

### Expected vs actual

Expected: the Manual's sample compiles, and the offline Scripting API page shows the field's real type, as the online pages do.

Actual:

```
Assets\Editor\ProjectAuditorCI.cs(18,24): error CS0029: Cannot implicitly convert type 'Unity.ProjectAuditor.Editor.IssueCategory[]' to 'Unity.ProjectAuditor.Editor.Core.SerializableEnum<Unity.ProjectAuditor.Editor.IssueCategory>[]'
```

The offline Scripting API page installed with the Editor (`Data/Documentation/en/ScriptReference/Unity.ProjectAuditor.Editor.AnalysisParams.Categories.html`, 6000.6.11f1 and 6000.7.1f1) declares `public SerializableEnum<IssueCategory> Categories;`. The online pages for 6000.6 and 6000.7 show the correct `SerializableEnum<IssueCategory>[]`.

### Fix

`Categories = new SerializableEnum<IssueCategory>[] { IssueCategory.Code },` with `using Unity.ProjectAuditor.Editor.Core;` compiles (checked in a copy of the project: exit 0, no errors; `SerializableEnum<T>` converts implicitly from `T`). The offline Scripting API page should show `SerializableEnum<IssueCategory>[]`, as the online pages do.

### Open

- Other samples on the Project Auditor pages were not compiled.

## 20. Collections: Windows players built with the Checked or Debug managed code variant run no native container safety checks in 6000.7.1f1, although the release notes and the Manual say these variants include them

- Where to file: Unity Bug Reporter, area Collections (in 6.7 an engine module, `UnityEngine.ManagedKernelModule`; the release note lists the change under Kernel; the reporter's area name was not checked).
- Title: 6000.7.1f1: `NativeArray` and `NativeList` index out of range and use after `Dispose` throw in the Editor but pass silently in Windows players built with the Checked or Debug managed code variant, which the 6.7 release notes and Manual say include these checks
- Versions: Unity 6000.7.1f1 (d6f3d73be958) Windows Editor, Collections built into the engine (`NativeList<int>` loads from `UnityEngine.ManagedKernelModule`; no package in the project); Windows x64 Mono players. Compared with 6000.6.11f1 and `com.unity.collections` 6.6.0. Host: Windows 10 19045 x64, Intel Core i7-5930K.
- Findings: V41-F02 (first seen: 96 player runs, no check in any 6.7 Windows player configuration, IL2CPP Development plus Checked included); P01-F03 (release note) and P03-F14 (Manual); repro project built and verified 2026-12-22.
- Documented behaviour (6.7):
  - Release notes 6000.7.0f1, Kernel (https://unity.com/releases/editor/whats-new/6000.7.0f1): with Collections moved into `ManagedKernelModule`, `UNITY_DOTS_DEBUG` no longer turns on the `Native*`/`Unsafe*` checks in players; instead "use the Checked (or Debug) managed code variant to include those checks in player builds".
  - Manual, Introduction to unmanaged collections, section Safety handles and checks (https://docs.unity.com/en-us/engine/6000.7/manual/analysis/performance-memory/collections/overview): the checks are always on in the Editor and in players built with the Checked variant; only a player without safety checks makes them zero-cost.
  - Manual, Configure a build for debugging and profiling (https://docs.unity.com/en-us/engine/6000.7/manual/building-and-publishing/managed-code-variants): Checked adds safety checks (`UNITY_ENABLE_CHECKS`), described as runtime checks for out-of-bounds container access and concurrent writes; Debug includes everything Checked has; a Development Build no longer gives these checks, so the Checked variant must be chosen.
- Existing reports (Unity Issue Tracker, 2026-12-22, read-only page fetches, default filters, not signed in, no cookies accepted): "Checked managed code variant" (2), "managed code variant" (7), "Checked variant" (19, mostly shader variants), "UNITY_DOTS_DEBUG" (0), "ManagedKernelModule" (6: Entities, Burst and `NativeText` crashes), "safety checks player" (1: a `TransformHandle` main-thread error, Closed), "NativeArray out of range build" (1: a Physics BVH refit crash, Open), "collections checks" (22): no match. The package filter `&product=Collections` is not recognised by the page (no filter shown, 0 results); in 6.7 Collections is part of the Editor, which the default filter covers. Verdict: no duplicate found.
- 6000.6.11f1 comparison (same scripts in a fresh 6000.6.11f1 project with `com.unity.collections` 6.6.0 added, deleted afterwards): the Editor throws the same three exceptions; the Release, Checked and Debug players throw none either; the Development plus `UNITY_DOTS_DEBUG` player throws for the `NativeList` case only (`IndexOutOfRangeException: Index 4 is out of range in container of '4' Length.`). The report is about 6.7, where the release note moves the player checks from `UNITY_DOTS_DEBUG` to the Checked and Debug variants: in 6000.7.1f1 that Development plus `UNITY_DOTS_DEBUG` player no longer throws (as the note says), and the Checked and Debug players do not throw either (against the note).

### Repro project

Folder `bug-repros/20-checked-player-container-checks`. One runtime script with three container misuses, run in the Editor (control) and at player start, and an Editor script that builds Windows x64 Mono players with the Release, Checked and Debug variants. The variant is set with `PlayerSettings.SetManagedCodeVariant(NamedBuildTarget.Standalone, ...)`, the call Test Framework 1.9.0 uses for its test players (`PlayerLauncherContextSettings.cs` L103), and set back after each build. These files use LF line endings.

Files:

- `Assets/Scripts/ContainerChecks.cs`:

```csharp
using System;
using Unity.Collections;
using UnityEngine;

// Three container misuses that the native container safety checks report in the Editor.
// None of them touches memory outside an allocation the test still owns, except the read after Dispose.
public static class ContainerChecks
{
    static int s_Sink;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void RunInPlayer()
    {
        if (Application.isEditor) return;
        Run();
        Application.Quit();
    }

    public static void Run()
    {
        string defines = "";
#if UNITY_ENABLE_CHECKS
        defines += "UNITY_ENABLE_CHECKS ";
#endif
#if ENABLE_UNITY_COLLECTIONS_CHECKS
        defines += "ENABLE_UNITY_COLLECTIONS_CHECKS ";
#endif
#if UNITY_DOTS_DEBUG
        defines += "UNITY_DOTS_DEBUG ";
#endif
#if DEVELOPMENT_BUILD
        defines += "DEVELOPMENT_BUILD ";
#endif
        Debug.Log($"REPRO Unity {Application.unityVersion} editor={Application.isEditor} isDebugBuild={Debug.isDebugBuild} defines=[{defines.Trim()}] NativeList in {typeof(NativeList<int>).Assembly.GetName().Name}");

        // NativeArray index out of range: a view of 8 elements on a 16-element allocation, so index 8 is still owned memory.
        var backing = new NativeArray<int>(16, Allocator.Persistent);
        var view = backing.GetSubArray(0, 8);
        Check("NativeArray<int> view[8] = 42 (Length 8)", () => { view[8] = 42; });
        backing.Dispose();

        // NativeList index out of range: Length 4, Capacity 8, so index 4 is still owned memory.
        var list = new NativeList<int>(8, Allocator.Persistent);
        for (int i = 0; i < 4; i++) list.Add(i);
        Check("NativeList<int> list[4] = 42 (Length 4)", () => { list[4] = 42; });
        list.Dispose();

        // Use after Dispose through a copy taken before Dispose (the copy still holds the freed pointer).
        var array = new NativeArray<int>(8, Allocator.Persistent);
        var copy = array;
        array.Dispose();
        Check("NativeArray<int> copy[0] read after array.Dispose()", () => { s_Sink = copy[0]; });
    }

    static void Check(string name, Action action)
    {
        try
        {
            action();
            Debug.Log($"REPRO {name}: no exception");
        }
        catch (Exception e)
        {
            Debug.Log($"REPRO {name}: {e.GetType().Name}: {e.Message}");
        }
    }
}
```

- `Assets/Editor/BuildPlayers.cs`:

```csharp
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

// Builds Windows x64 Mono players of one empty scene into Builds/<config>/Repro.exe.
// The variant is set the way Test Framework 1.9.0 sets it for test players (PlayerLauncherContextSettings).
public static class BuildPlayers
{
    const string ScenePath = "Assets/Scenes/Empty.unity";

    [MenuItem("Repro/Build Release, Checked and Debug players")]
    public static void BuildAll()
    {
        Build("Release", ManagedCodeVariant.Release, BuildOptions.None, null);
        Build("Checked", ManagedCodeVariant.Checked, BuildOptions.None, null);
        Build("Debug", ManagedCodeVariant.Debug, BuildOptions.None, null);
    }

    // Comparison only: in 6000.6 this configuration turned on the NativeList check in players.
    [MenuItem("Repro/Build Development + UNITY_DOTS_DEBUG player")]
    public static void BuildDevelopmentDotsDebug()
    {
        Build("DevelopmentDotsDebug", ManagedCodeVariant.Release, BuildOptions.Development, new[] { "UNITY_DOTS_DEBUG" });
    }

    [MenuItem("Repro/Run checks in the Editor")]
    public static void RunInEditor() => ContainerChecks.Run();

    static void Build(string name, ManagedCodeVariant variant, BuildOptions options, string[] defines)
    {
        if (!File.Exists(ScenePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(EditorSceneManager.NewScene(NewSceneSetup.EmptyScene), ScenePath);
        }

        var target = NamedBuildTarget.Standalone;
        var previous = PlayerSettings.GetManagedCodeVariant(target);
        PlayerSettings.SetManagedCodeVariant(target, variant);
        try
        {
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = $"Builds/{name}/Repro.exe",
                target = BuildTarget.StandaloneWindows64,
                options = options,
                extraScriptingDefines = defines,
            });
            Debug.Log($"REPRO build {name}: variant={PlayerSettings.GetManagedCodeVariant(target)} options={options} result={report.summary.result}");
        }
        finally
        {
            PlayerSettings.SetManagedCodeVariant(target, previous);
        }
    }
}
```

- The `.meta` files, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*`. The first build creates `Assets/Scenes/Empty.unity`.

Packages: none added (Collections is built into the 6.7 engine). Settings changed from a fresh project: none (scripting backend Mono and Managed Code Variant are the fresh defaults; after a build the project stores `managedCodeVariant: Standalone: 3`, Release, where a fresh project stores `{}`).

Steps (Editor UI):

1. Open the project in 6000.7.1f1.
2. Repro > Run checks in the Editor. The Console shows three exceptions (control).
3. Repro > Build Release, Checked and Debug players. Players go to `Builds/Release`, `Builds/Checked` and `Builds/Debug`.
4. Run each `Builds/<variant>/Repro.exe -batchmode -nographics -logFile <log>`. It runs the three cases at start, logs them and quits.
5. Optional comparison: Repro > Build Development + UNITY_DOTS_DEBUG player, then run `Builds/DevelopmentDotsDebug/Repro.exe` the same way.

Batch check:

```
Unity.exe -batchmode -nographics -createProject <project> -quit
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod BuildPlayers.RunInEditor -logFile <log> -quit   (exit 0)
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod BuildPlayers.BuildAll -logFile <log> -quit   (exit 0)
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod BuildPlayers.BuildDevelopmentDotsDebug -logFile <log> -quit   (exit 0)
<project>/Builds/<config>/Repro.exe -batchmode -nographics -logFile <player log>   (exit 0, for Release, Checked, Debug, DevelopmentDotsDebug)
```

### Expected vs actual

Expected: the Checked and Debug players throw what the Editor throws, as the 6.7 release note and Manual say; or the documentation says that the player checks are not available.

Actual, Editor (control):

```
REPRO Unity 6000.7.1f1 editor=True isDebugBuild=True defines=[UNITY_ENABLE_CHECKS ENABLE_UNITY_COLLECTIONS_CHECKS] NativeList in UnityEngine.ManagedKernelModule
REPRO NativeArray<int> view[8] = 42 (Length 8): IndexOutOfRangeException: Index 8 is out of range of '8' Length.
REPRO NativeList<int> list[4] = 42 (Length 4): IndexOutOfRangeException: Index 4 is out of range in container of '4' Length.
REPRO NativeArray<int> copy[0] read after array.Dispose(): ObjectDisposedException: The Unity.Collections.NativeArray`1[System.Int32] has been deallocated, it is not allowed to access it
```

Build log: `REPRO build Release: variant=Release ...`, `REPRO build Checked: variant=Checked ...`, `REPRO build Debug: variant=Debug ...`, all `result=Succeeded`.

Checked player (the Debug player logs the same lines; the Release player logs `defines=[]` and the same three "no exception" lines):

```
REPRO Unity 6000.7.1f1 editor=False isDebugBuild=False defines=[UNITY_ENABLE_CHECKS] NativeList in UnityEngine.ManagedKernelModule
REPRO NativeArray<int> view[8] = 42 (Length 8): no exception
REPRO NativeList<int> list[4] = 42 (Length 4): no exception
REPRO NativeArray<int> copy[0] read after array.Dispose(): no exception
```

The variant reaches user code (`UNITY_ENABLE_CHECKS` is defined in the Checked and Debug players), but the containers in `UnityEngine.ManagedKernelModule` run no check. The Development plus `UNITY_DOTS_DEBUG` player also logs three "no exception" lines (`defines=[UNITY_DOTS_DEBUG DEVELOPMENT_BUILD]`), as the release note says for that define. Likely cause, from the findings and not re-checked here: every player copy of `UnityEngine.ManagedKernelModule.dll` shipped with 6000.7.1f1 has no IL call sites to the check methods (the Editor copy has 234 for `UNITY_ENABLE_CHECKS` and 524 for `ENABLE_UNITY_COLLECTIONS_CHECKS`; P01-F03), and the module copied into Release, Checked and Development plus `UNITY_DOTS_DEBUG` players was byte-identical (V41-F02).

### Open

- Only Windows x64 Mono players are in the project. V41-F02 saw the same in a Windows IL2CPP Development plus Checked player; CoreCLR and other platforms were not tried.
- Job races, double `Dispose` and Burst-compiled code are not in the project. In V41-F02 the job race and double `Dispose` were silent in every player too, and Burst AOT ran with `--global-safety-checks-setting=Off` in every configuration, Checked included.
- Whether the 6000.6 Manual makes the same claim for Checked players was not checked; in 6000.6.11f1 the Checked and Debug players did not throw either (comparison above).

## 21. URP Surface Cache GI: in a player, re-enabling the renderer feature after it was off logs "Type tracking is not enabled for the system." six times per frame and allocates 50-80 KB of managed memory per frame

- Where to file: Unity Bug Reporter, area Universal Render Pipeline (Surface Cache Global Illumination; the reporter's exact area name was not checked).
- Title: 6000.7.1f1 URP 17.7.0: Surface Cache GI in a Windows player logs "Type tracking is not enabled for the system." 6 times every frame (and 50-80 KB of GC allocation per frame) after the Surface Cache Global Illumination renderer feature was disabled and enabled again at runtime
- Versions: Unity 6000.7.1f1 (d6f3d73be958) Windows Editor, URP 17.7.0 (built into the Editor); Windows x64 Mono players, Release and Development, Direct3D 12, NVIDIA GeForce GTX 1080 Ti (driver 32.0.15.7640). Host: Windows 10 19045 x64, Intel Core i7-5930K. 6000.6 not applicable (Surface Cache GI is new in 6.7).
- Findings: V45-F16 (repro runs), V45-F15 (larger project: the same state also threw a `NullReferenceException` every frame and rendered nothing), V45-F13 (first seen as 246 KB of managed allocation per frame); repro project built and verified 2026-12-22.
- Existing reports: not searched (no Issue Tracker check was run for this draft; do one before sending).

### Repro project

Folder `bug-repros/21-urp-surface-cache-gi-alloc` (on Mark's machine `C:\Unity Projects\Bug Repros\21-urp-surface-cache-gi-alloc`). A fresh 6000.7.1f1 `-createProject` project plus URP 17.7.0; `ScgiSetup.Setup` created the URP asset (one Universal Renderer with the Surface Cache Global Illumination feature), the Volume profile with the Surface Cache GI override, `Assets/Scene.unity` (plane, cube, directional light, camera, global Volume) and the build scene list. One runtime script runs by itself in a player and writes `SCGI` lines to the Player.log.

Files:

- `Assets/ScgiProbe.cs`:

```csharp
// Repro: URP Surface Cache GI allocates managed memory every frame (Unity 6000.7.1f1, URP 17.7.0).
// Runs by itself in a player: measures managed bytes per frame and logged exceptions with Surface Cache GI on, with its State set to Disabled, with the renderer feature off, and on again after each.
// Results go to the Player.log (lines starting with "SCGI") and, with -scgi-out <file>, to that file. Development player plus -scgi-raw <file>: writes a Profiler capture with allocation callstacks.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Scripting;

public class ScgiProbe : MonoBehaviour
{
    static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int k = Array.IndexOf(a, n); return k >= 0 && k + 1 < a.Length ? a[k + 1] : null; }
    static string outPath;
    static void Log(string s) { Debug.Log("SCGI " + s); if (outPath != null) File.AppendAllText(outPath, s + "\n"); }
    static int exceptions, errors, warnings; static string firstException, firstError, firstWarning;
    static void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Exception) { exceptions++; firstException ??= message; }
        else if (type == LogType.Error || type == LogType.Assert) { errors++; firstError ??= message; }
        else if (type == LogType.Warning) { warnings++; firstWarning ??= message; }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (Application.isEditor) return;
        outPath = Arg("-scgi-out");
        Application.logMessageReceivedThreaded += OnLog;
        DontDestroyOnLoad(new GameObject("ScgiProbe", typeof(ScgiProbe)));
    }

    IEnumerator Start()
    {
        QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;
        var vol = FindAnyObjectByType<Volume>();
        vol.profile.TryGet(out SurfaceCacheGIVolumeOverride sc);
        var asset = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
        var feature = asset.rendererDataList[0].rendererFeatures.OfType<SurfaceCacheGIRendererFeature>().FirstOrDefault();
#if ENABLE_IL2CPP
        const string be = "il2cpp";
#else
        const string be = "mono";
#endif
        Log($"unity={Application.unityVersion} backend={be} development={Debug.isDebugBuild} gfx={SystemInfo.graphicsDeviceType} gpu={SystemInfo.graphicsDeviceName} res={Screen.width}x{Screen.height} override={(sc != null)} feature={(feature != null)}");
        var allocBytes = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        var allocCount = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocation In Frame Count");
        Log($"recorders: GC Allocated In Frame valid={allocBytes.Valid}, GC Allocation In Frame Count valid={allocCount.Valid}");
        foreach (var v in (Arg("-scgi-variants") ?? "on,stateDisabled,on,featureOff,on").Split(','))
        {
            sc.enabled.overrideState = true; sc.enabled.value = v != "stateDisabled";
            feature.SetActive(v != "featureOff");
            for (int i = 0; i < 300; i++) yield return null;
            exceptions = errors = warnings = 0; firstException = firstError = firstWarning = null;
            var bytes = new List<double>(); var counts = new List<double>(); var recBytes = new List<double>(); var ms = new List<double>();
            for (int run = 0; run < 5; run++)
            {
                GC.Collect(); yield return null;
                GarbageCollector.GCMode = GarbageCollector.Mode.Disabled;
                long m0 = GC.GetTotalMemory(false);
                var c = new double[300]; var b = new double[300]; var t = new double[300];
                for (int f = 0; f < 300; f++) { yield return null; c[f] = allocCount.LastValue; b[f] = allocBytes.LastValue; t[f] = Time.unscaledDeltaTime * 1000.0; }
                long m1 = GC.GetTotalMemory(false);
                GarbageCollector.GCMode = GarbageCollector.Mode.Enabled;
                bytes.Add((m1 - m0) / 300.0); counts.Add(Median(c)); recBytes.Add(Median(b)); ms.Add(Median(t));
            }
            Log($"{v}\tmanaged_bytes_per_frame(GC.GetTotalMemory)={Median(bytes):F0} (runs {bytes.Min():F0}-{bytes.Max():F0})\tGC_Allocated_In_Frame={Median(recBytes):F0}\tGC_Allocation_In_Frame_Count={Median(counts):F0}\tframe_ms={Median(ms):F3}\texceptions={exceptions} errors={errors} warnings={warnings} in 1500 frames");
            if (firstException != null) Log($"{v}\tfirst exception: {firstException}");
            if (firstError != null) Log($"{v}\tfirst error: {firstError}");
            if (firstWarning != null) Log($"{v}\tfirst warning: {firstWarning.Split('\n')[0]}");
        }
        string raw = Arg("-scgi-raw");
        if (raw != null && Debug.isDebugBuild)
        {
            sc.enabled.value = true; feature.SetActive(true);
            for (int i = 0; i < 300; i++) yield return null;
            Profiler.logFile = raw; Profiler.enableBinaryLog = true; Profiler.enableAllocationCallstacks = true; Profiler.enabled = true;
            for (int i = 0; i < 20; i++) yield return null;
            Profiler.enabled = false; Profiler.enableBinaryLog = false; Profiler.logFile = "";
            Log($"profiler capture written: {Path.GetFileName(raw)} allocationCallstacks=True frames=20");
        }
        allocBytes.Dispose(); allocCount.Dispose();
        Log("done");
        Application.Quit(0);
    }

    static double Median(IList<double> v) { var a = v.ToArray(); Array.Sort(a); int n = a.Length; return n % 2 == 1 ? a[n / 2] : 0.5 * (a[n / 2 - 1] + a[n / 2]); }
}
```

- `Assets/Editor/ScgiSetup.cs` (scene and asset setup, batch builds, and the Profiler capture reader used for the check):

```csharp
// Builds the repro scene and players, and reads a Profiler capture for GC.Alloc samples (batch mode helpers; the project also works by hand: open Scene.unity, File > Build And Run).
// -executeMethod ScgiSetup.Build -scgi-dir <dir> -scgi-cfg <name> [-scgi-dev 1]
// -executeMethod ScgiSetup.Analyze -scgi-raw <capture.raw> -scgi-report <file>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class ScgiSetup
{
    const string ScenePath = "Assets/Scene.unity";
    static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int k = Array.IndexOf(a, n); return k >= 0 && k + 1 < a.Length ? a[k + 1] : null; }

    public static void Setup()
    {
        if (!File.Exists("Assets/URP.asset"))
        {
            var create = typeof(UniversalRenderPipelineAsset).GetMethod("CreateRendererAsset", BindingFlags.NonPublic | BindingFlags.Static);
            var rd = (ScriptableRendererData)create.Invoke(null, new object[] { "Assets/URP_Renderer.asset", RendererType.UniversalRenderer, false, "Renderer" });
            var f = ScriptableObject.CreateInstance<SurfaceCacheGIRendererFeature>(); f.name = "SurfaceCacheGI";
            AssetDatabase.AddObjectToAsset(f, rd); rd.rendererFeatures.Add(f);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(f, out string g, out long id);
            var so = new SerializedObject(rd); var map = so.FindProperty("m_RendererFeatureMap");
            map.arraySize++; map.GetArrayElementAtIndex(map.arraySize - 1).longValue = id; so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(rd);
            AssetDatabase.CreateAsset(UniversalRenderPipelineAsset.Create(rd), "Assets/URP.asset");
            AssetDatabase.SaveAssets();
        }
        if (!File.Exists("Assets/Volume.asset"))
        {
            var vp = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(vp, "Assets/Volume.asset");
            var sc = vp.Add<SurfaceCacheGIVolumeOverride>(true); sc.name = "SurfaceCacheGI"; AssetDatabase.AddObjectToAsset(sc, vp);
            EditorUtility.SetDirty(vp); AssetDatabase.SaveAssets();
        }
        GraphicsSettings.defaultRenderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/URP.asset");
        for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.renderPipeline = null; }
        if (!File.Exists(ScenePath))
        {
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.transform.localScale = new Vector3(4, 1, 4);
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube); cube.transform.position = new Vector3(0, 0.5f, 0);
            var sun = new GameObject("Directional Light").AddComponent<Light>(); sun.type = LightType.Directional; sun.transform.rotation = Quaternion.Euler(50, -30, 0); sun.shadows = LightShadows.Soft;
            var cam = new GameObject("Main Camera").AddComponent<Camera>(); cam.tag = "MainCamera"; cam.transform.position = new Vector3(0, 4, -8); cam.transform.LookAt(Vector3.zero);
            cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            var vol = new GameObject("Global Volume").AddComponent<Volume>(); vol.isGlobal = true; vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Volume.asset");
            EditorSceneManager.SaveScene(s, ScenePath);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.productName = "ScgiRepro"; PlayerSettings.runInBackground = true;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        AssetDatabase.SaveAssets();
    }

    public static void Build()
    {
        Setup();
        string dir = Arg("-scgi-dir"), cfg = Arg("-scgi-cfg") ?? "release"; bool dev = Arg("-scgi-dev") == "1";
        var o = new BuildPlayerOptions { scenes = new[] { ScenePath }, target = BuildTarget.StandaloneWindows64, targetGroup = BuildTargetGroup.Standalone, locationPathName = Path.Combine(dir, cfg, "ScgiRepro.exe"), options = dev ? BuildOptions.Development : BuildOptions.None };
        var r = BuildPipeline.BuildPlayer(o);
        var info = $"SCGIBUILD cfg={cfg} dev={dev} result={r.summary.result} time={r.summary.totalTime.TotalSeconds:F0}s size={r.summary.totalSize}";
        Debug.Log(info); File.AppendAllText(Path.Combine(dir, "builds.txt"), info + "\n");
        EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
    }

    // Sums GC.Alloc samples of the capture by thread, parent marker path and managed callstack.
    public static void Analyze()
    {
        string raw = Arg("-scgi-raw"), report = Arg("-scgi-report");
        var lines = new List<string>();
        bool loaded = ProfilerDriver.LoadProfile(raw, false);
        int first = ProfilerDriver.firstFrameIndex, last = ProfilerDriver.lastFrameIndex;
        lines.Add($"loaded={loaded} frames={first}..{last}");
        var agg = new Dictionary<string, (long bytes, int count)>();
        var cs = new List<ulong>();
        int frames = 0;
        for (int fr = first; fr <= last && fr >= 0; fr++)
        {
            frames++;
            for (int th = 0; ; th++)
            {
                using (var v = ProfilerDriver.GetRawFrameDataView(fr, th))
                {
                    if (v == null || !v.valid) break;
                    var stack = new List<(int idx, int left)>();
                    for (int i = 0; i < v.sampleCount; i++)
                    {
                        while (stack.Count > 0 && stack[stack.Count - 1].left == 0) stack.RemoveAt(stack.Count - 1);
                        if (stack.Count > 0) { var t = stack[stack.Count - 1]; stack[stack.Count - 1] = (t.idx, t.left - 1); }
                        string name = v.GetMarkerName(v.GetSampleMarkerId(i));
                        if (name == "GC.Alloc")
                        {
                            long size = v.GetSampleMetadataCount(i) > 0 ? v.GetSampleMetadataAsLong(i, 0) : 0;
                            string path = string.Join(" > ", stack.Skip(Math.Max(0, stack.Count - 5)).Select(s => v.GetMarkerName(v.GetSampleMarkerId(s.idx))));
                            cs.Clear(); v.GetSampleCallstack(i, cs);
                            string calls = string.Join(" < ", cs.Take(8).Select(a => { var m = v.ResolveMethodInfo(a); return string.IsNullOrEmpty(m.methodName) ? "?" : m.methodName; }));
                            string key = $"{v.threadName}\t{path}\t{calls}";
                            agg.TryGetValue(key, out var e); agg[key] = (e.bytes + size, e.count + 1);
                        }
                        stack.Add((i, v.GetSampleChildrenCount(i)));
                    }
                }
            }
        }
        long total = agg.Values.Sum(x => x.bytes);
        lines.Add($"frames={frames} GC.Alloc samples={agg.Values.Sum(x => x.count)} bytes={total} bytes_per_frame={(frames > 0 ? total / frames : 0)}");
        foreach (var kv in agg.OrderByDescending(k => k.Value.bytes))
            lines.Add($"{kv.Value.bytes / Math.Max(1, frames)} B/frame\t{kv.Value.count / (double)Math.Max(1, frames):F1} allocs/frame\t{kv.Key}");
        File.WriteAllLines(report, lines);
        EditorApplication.Exit(0);
    }
}
```

- `Assets/Scene.unity`, `Assets/URP.asset`, `Assets/URP_Renderer.asset`, `Assets/Volume.asset`, `Assets/DefaultVolumeProfile.asset`, `Assets/UniversalRenderPipelineGlobalSettings.asset`, the `.meta` files, `Packages/manifest.json` (fresh manifest plus `"com.unity.render-pipelines.universal": "17.7.0"`), `Packages/packages-lock.json`, `ProjectSettings/*`.

Settings changed from a fresh project (by `ScgiSetup.Setup`): Graphics default render pipeline = `Assets/URP.asset`, every Quality level's render pipeline cleared, Color Space Linear, product name ScgiRepro, Run In Background on, windowed 1280x720, scripting backend Mono, build scene list = `Assets/Scene.unity`.

Steps (Editor UI):

1. Open the project in 6000.7.1f1.
2. File > Build And Run (Windows, the scene is already in the list). The player runs for under a minute and quits by itself.
3. Open the player log (`%USERPROFILE%\AppData\LocalLow\DefaultCompany\ScgiRepro\Player.log`) and read the `SCGI` lines: five phases (on from startup, State Disabled, on, renderer feature off, on), each with managed bytes per frame and the number of errors logged.
4. Optional: build with Development Build on and run with `-scgi-raw <file>.raw`; the player writes a 20-frame Profiler capture with allocation callstacks in the broken state, which the Profiler window (or `ScgiSetup.Analyze`) opens.

Batch check:

```
Unity.exe -batchmode -nographics -createProject <project> -quit
(add "com.unity.render-pipelines.universal": "17.7.0" to Packages/manifest.json, add the two scripts)
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod ScgiSetup.Build -scgi-dir <out> -scgi-cfg release -logFile <log>   (exit 0)
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod ScgiSetup.Build -scgi-dir <out> -scgi-cfg dev -scgi-dev 1 -logFile <log>   (exit 0)
<out>/release/ScgiRepro.exe -screen-fullscreen 0 -scgi-out <file> -logFile <player log>   (exit 0)
<out>/dev/ScgiRepro.exe -screen-fullscreen 0 -scgi-out <file> -scgi-raw <capture.raw> -logFile <player log>   (exit 0)
Unity.exe -batchmode -nographics -projectPath <project> -executeMethod ScgiSetup.Analyze -scgi-raw <capture.raw> -scgi-report <file>   (exit 0)
```

### Expected vs actual

Expected: Surface Cache GI works again when its renderer feature is enabled again, without errors, as it does in the Editor and as it does when only its State is set to Disabled and back.

Actual, Release player (`SCGI` lines; the script's own baseline is 41 B per frame):

```
on	managed_bytes_per_frame(GC.GetTotalMemory)=1242 (runs 1229-1242)	...	exceptions=0 errors=0 warnings=0 in 1500 frames
stateDisabled	managed_bytes_per_frame(GC.GetTotalMemory)=41 (runs 41-41)	...	exceptions=0 errors=0 warnings=0 in 1500 frames
on	managed_bytes_per_frame(GC.GetTotalMemory)=1242 (runs 1242-1256)	...	exceptions=0 errors=0 warnings=0 in 1500 frames
featureOff	managed_bytes_per_frame(GC.GetTotalMemory)=41 (runs 41-41)	...	exceptions=0 errors=0 warnings=0 in 1500 frames
on	managed_bytes_per_frame(GC.GetTotalMemory)=52579 (runs 52565-52579)	...	exceptions=0 errors=9030 warnings=0 in 1500 frames
on	first error: Type tracking is not enabled for the system.
```

During the feature-off phase the Player.log shows six warnings, one per type (MeshRenderer, Light, Material, Mesh, Terrain, TerrainData): "ObjectDispatcher hasn't collected changes for type MeshRenderer for more than 64 frames. The Type tracking will be disabled. Use 'maxDispatchHistoryFramesCount' to increase maximum number of frames of the dispatch history." Afterwards each frame logs "Type tracking is not enabled for the system." six times with the stack `ObjectDispatcher:GetTypeChangesAndClear` < `ObjectDispatcherChangeSource:CollectChanges` < `SurfaceCacheGIRendererFeature/SurfaceCacheWorldPass:RecordRenderGraph` (37 MB of Player.log in this run). Development player: same pattern, 81,087 B per frame (`GC Allocated In Frame` 72,832 B in 66 allocations) against 1,240 B in 17 allocations while working; the Profiler capture puts 62.4 KB per frame under `SurfaceCache.GameObjectChangeCollection > ObjectDispatcher.DispatchTypeChanges > LogStringToConsole > StackTraceUtility.ExtractStackTrace`.

Likely cause, from the URP 17.7.0 source (`Runtime/RendererFeatures/SurfaceCacheGIRendererFeature/ObjectDispatcherChangeSource.cs`), not verified by a patched build: the constructor sets `_dispatcher.maxDispatchHistoryFramesCount = int.MaxValue;` only inside `#if UNITY_EDITOR`, so players keep the default 64-frame history and lose the type tracking for good once the pass has not collected for longer.

### Open

- The trigger is not just "off for more than 64 frames": a run with the feature off from startup and then on logged no error (1,283 B per frame). The five-phase sequence above reproduced in both Release and Development players.
- In a larger project (3,600 renderers; the camera switched with `UniversalAdditionalCameraData.SetRenderer` to a renderer with the feature after about 4,000 frames on one without it), the same state also threw `NullReferenceException` in `SurfaceCacheWorldAdapter.UpdateMeshRenderers` every frame, the render graph logged "Render Graph Execution error" and the camera rendered nothing (V45-F15). This repro project does not show that part.
- Not run: the Editor (Play mode), IL2CPP, other platforms and GPUs; whether toggling the feature in the Editor also triggers it.

## 27. CoreCLR Player: `NativeLibrary.TryLoad` with a full path throws DllNotFoundException instead of returning false

- Where to file: Unity Bug Reporter, area Scripting (CoreCLR; the reporter's exact area name was not checked).
- Title: 6000.7.1f1 CoreCLR Player: NativeLibrary.TryLoad with a full path throws DllNotFoundException instead of returning false; HttpClient HTTP/3 requests fail with TypeInitializationException
- Versions: Unity 6000.7.1f1 (d6f3d73be958) Windows Editor, Windows x64 CoreCLR Player (marked "Experimental" in the Manual). Host: Windows 10 19045 x64, Intel Core i7-5930K. 6000.6 not applicable (6000.6.11f1 has no CoreCLR player).
- Findings: V51C-F02 (first seen: `WebApplication.CreateBuilder` throws in a CoreCLR server player); repro project built and verified 2026-12-24.
- Existing reports: none found (Issue Tracker, Discussions and web, 2026-12-23 and 24, read-only, not signed in). Related: UUM-156109 calls `msquic.dll` a non-shipping binary of the player, so the missing file itself is intended and not reported.

### Repro project

Folder `bug-repros/27-coreclr-nativelibrary-tryload-throws`: an empty scene in the build list, an empty package manifest, Scripting Backend CoreCLR for Standalone, and one script that runs when the player starts and quits it.

- `Assets/Repro.cs`:

```csharp
using System;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

// Runs once when the Player starts, writes its results to the Player log and quits.
public static class Repro
{
    [RuntimeInitializeOnLoadMethod]
    static void Run()
    {
        // NativeLibrary is not part of .NET Standard 2.1, so it is called by reflection.
        // The file does not exist, so both overloads must return false.
        var type = typeof(object).Assembly.GetType("System.Runtime.InteropServices.NativeLibrary", true);
        var handle = typeof(IntPtr).MakeByRefType();
        string path = Path.GetFullPath("does_not_exist.dll");
        Log("TryLoad(path, out handle)", () => type.GetMethod("TryLoad", new[] { typeof(string), handle })
            .Invoke(null, new object[] { path, null }));
        Log("TryLoad(path, assembly, searchPath, out handle)", () => type.GetMethod("TryLoad", new[] { typeof(string), typeof(Assembly), typeof(DllImportSearchPath?), handle })
            .Invoke(null, new object[] { path, typeof(Repro).Assembly, null, null }));

        // The same fault through a public API. Nothing listens on this port, so both requests must fail with HttpRequestException.
        Log("HttpClient, HTTP/1.1 request", () => Send(new Version(1, 1)));
        Log("HttpClient, HTTP/3 request", () => Send(new Version(3, 0)));
        Application.Quit();
    }

    static object Send(Version version)
    {
        using var client = new HttpClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:1/") { Version = version };
        return Task.Run(() => client.SendAsync(request)).GetAwaiter().GetResult().StatusCode;
    }

    static void Log(string what, Func<object> call)
    {
        string result;
        try { result = "returned " + call(); }
        catch (Exception e)
        {
            while (e is TargetInvocationException) e = e.InnerException;
            result = "threw " + e;
        }
        Debug.Log("Repro27: " + what + ": " + result);
    }
}
```

Steps (Editor UI): open the project in 6000.7.1f1, File > Build Profiles > Windows > Build And Run, read the `Repro27` lines in `%USERPROFILE%\AppData\LocalLow\DefaultCompany\27-coreclr-nativelibrary-tryload-throws\Player.log`.

Batch check:

```
Unity.exe -batchmode -nographics -projectPath <project> -buildWindows64Player <out>/p.exe -quit -logFile <log>   (exit 0)
<out>/p.exe -batchmode -nographics -logFile <player log>   (exit 0)
```

### Expected vs actual

| call | .NET 10 console app, same script | CoreCLR Player |
| --- | --- | --- |
| `TryLoad(path, out handle)` | False | False |
| `TryLoad(path, assembly, searchPath, out handle)` | False | throws `DllNotFoundException` |
| `HttpClient`, HTTP/1.1 request to a closed port | throws `HttpRequestException` | throws `HttpRequestException` |
| `HttpClient`, HTTP/3 request to a closed port | throws `HttpRequestException` | throws `TypeInitializationException` for `System.Net.Quic.MsQuicApi` |

- Contract: the .NET documentation of `NativeLibrary.TryLoad` says "true if the native library was loaded successfully; otherwise, false" and lists only `ArgumentNullException` and `ArgumentException`.
- An earlier version of the script also showed: a name without a path returns False with and without an assembly; a full path throws for the script assembly and for a .NET assembly; `QuicListener.IsSupported` throws instead of returning false.
- Cause: the stack trace is `TryLoad` > `LoadLibraryByName` > `AssemblyLoadContext.GetResolvedUnmanagedDll` > `Unity.Private.Scripting.AssemblyLoader.UnityAssemblyLoadContextWrapper.LoadUnmanagedDll` > `NativeLibrary.Load(String)`. The IL of `Unity.Private.Scripting.dll` agrees: the handler of `ResolvingUnmanagedDll` calls the throwing `Load` without a try/catch. .NET's `MsQuicApi` calls `TryLoad` with the full path of `msquic.dll`, which the player does not contain, so its type initializer fails.
- Suggested fix: `NativeLibrary.TryLoad` in the handler, and `IntPtr.Zero` when it fails.

### Workaround

The overload without an assembly, `NativeLibrary.TryLoad(path, out handle)`, returns False. For `HttpClient`, do not request version 3.0.

### Open

- Only the Windows x64 player was tested. A file that exists but cannot be loaded was not tested.

## 29. Web Player of a project without built-in module packages halts at start: the linker strips `ContentLoadingSystem.ProcessResults`

- Where to file: Unity Bug Reporter, area Scripting (code stripping) or Web (the reporter's exact area names were not checked).
- Title: 6000.7.1f1: Web Player of a project without built-in module packages halts at start: "Unable to find method ProcessResults in [UnityEngine.ContentLoadModule.dll]Unity.Loading.ContentLoadingSystem", then "RuntimeError: null function"
- Versions: Unity 6000.7.1f1 (d6f3d73be958) Windows Editor, Web Player (IL2CPP), Chrome. Host: Windows 10 19045 x64, Intel Core i7-5930K. 6000.6 was not tested.
- Findings: V51C-F05 (first seen); built and verified 2026-12-24.
- Existing reports: none found (Issue Tracker, Discussions and web, 2026-12-23 and 24, read-only, not signed in).

### Repro project

Folder `bug-repros/29-web-contentload-stripped-halt`: a fresh 6000.7.1f1 project with an empty package manifest, an empty scene in the build list and one script. Settings are the defaults of a new project (Managed Stripping Level Minimal, Strip Engine Code on, WebAssembly 2023 on, Code Optimization Build Times), except Compression Format Disabled, so that every web server can host the build.

- `Assets/Repro.cs`:

```csharp
using UnityEngine;

// Shows whether the Player runs: one line in the browser console at frame 60.
public class Repro : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod]
    static void Create() => new GameObject("Repro").AddComponent<Repro>();

    void Update()
    {
        if (Time.frameCount == 60) Debug.Log("Repro29: frame 60, the Player runs");
    }
}
```

Steps (Editor UI): open the project in 6000.7.1f1, File > Build Profiles > Web > Switch Platform, Build And Run, open the browser console.

Check that was run: a scratch copy with the same files, another product name and an Editor script that calls `BuildPipeline.BuildPlayer`; the build was served from a local server and opened in headless Chrome.

### Expected vs actual

| variant | build | browser console | `ProcessResults` in the `.data` file |
| --- | --- | --- | --- |
| the project as it is | succeeded | halts at start (lines below), nothing from the script in 25 s | no |
| plus `Assets/link.xml` that preserves `UnityEngine.ContentLoadModule` | succeeded | "Repro29: frame 60, the Player runs" | yes |
| all 39 `com.unity.modules.*` packages in the manifest | succeeded | not started | yes |

```
Unable to find method ProcessResults in [UnityEngine.ContentLoadModule.dll]Unity.Loading.ContentLoadingSystem
Uncaught exception from main loop:
RuntimeError: null function
Halting program.
```

- Cause: `ProcessResults` has `[RequiredByNativeCode]`, but the linker removes it. No `com.unity.modules` package exists for ContentLoad, so a user cannot enable the module.

### Workaround

`Assets/link.xml`: `<linker><assembly fullname="UnityEngine.ContentLoadModule" preserve="all"/></linker>` (tested, the Player runs).

### Open

- Which built-in module keeps the method, other platforms, other browsers, Gzip and Brotli compression: not tested.
