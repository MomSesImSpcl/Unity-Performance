> Progress (REP, remove when done): started 2026-12-22 19:38Z. S1: done (verified 6000.7.1f1 19:49Z, 6000.6.11f1 19:57Z, project cleaned, committed). S2: not started.
> Next: S2: `-createProject` `Bug Repros/S2-grd-depthpyramid-webgpu-barriers`, add Core RP 17.7.0, copy in REP scratchpad `rep/DepthPyramidBarrierRepro.cs` (to `Assets/Editor/`) and `rep/OccluderDepthPyramidKernelsUnguarded.compute` (to `Assets/`), run `-nographics -executeMethod DepthPyramidBarrierRepro.Run`.

# Unity 6.7 shader bug report drafts

Status: drafts for Mark's review. Nothing here has been posted or filed. Unity reports go through Mark's own Unity Bug Reporter sign-in. Each draft uses only facts from the cited findings (`research/shaders/findings/PRB.md`) and the verified repro projects; anything they leave open is written as open. The format follows `research/bug-reports.md`.

Shared environment unless a report says otherwise: Unity 6000.7.1f1 (d6f3d73be958) Windows Editor; Core RP, URP and HDRP 17.7.0 built into the Editor; Windows 10 19045 x64; GPU from `SystemInfo`: NVIDIA GeForce GTX 1080 Ti, Direct3D 12 [level 12.1]. `<project>` stands for the repro project folder.

Duplicate checks (2026-12-22, read-only, not signed in): Unity Issue Tracker search page (`https://issuetracker.unity.com/?q=...&include_unsupported_versions=true`, i.e. "Include issues from unsupported versions" on, default area filter "Unity Editor (all areas)", which lists the SRP, GPU Resident Drawer and WebGPU areas) in the built-in browser, with the cookie choice already set to reject non-essential cookies; GitHub with `gh search issues` and `gh search prs` on `Unity-Technologies/Graphics` (the repository has issues turned off, so only pull requests can match). The queries "GPUSort", "GPU sort", "bitonic", "OccluderDepthPyramid", "depth pyramid", "depth pyramid WebGPU", "occlusion culling WebGPU" and "workgroupBarrier" were run on both; each report lists the ones that concern it and every match.

Repro projects: one isolated project per report, containing only what that bug needs, created with `Unity.exe -batchmode -nographics -createProject` in 6000.7.1f1, verified in batch mode with a graphics device where the bug needs one, under `Bug Repros/` (the folder of the earlier repro projects). `Library`, `Logs`, `UserSettings`, `Temp` and the generated `.sln`/`.csproj` are not in them (Unity regenerates them). The C# files use LF line endings. 6000.6.11f1 check: the project copied to a scratch folder, its manifest moved to the 6000.6.11f1 built-in package versions, `ProjectVersion.txt` set to 6000.6.11f1, opened in batch mode with the same command, copy deleted afterwards.

| Report | File in | Project folder | Verified | Status |
| --- | --- | --- | --- | --- |
| S1 Core RP `GPUSort` mis-sorts non-power-of-two and odd counts | Unity Bug Reporter, SRP (Core RP) | `Bug Repros/S1-corerp-gpusort-npot` | yes (D3D12, GTX 1080 Ti) | ready for Mark |
| S2 GRD depth-pyramid kernel has no workgroup barriers on WebGPU | Unity Bug Reporter, WebGPU / GPU Resident Drawer | `Bug Repros/S2-grd-depthpyramid-webgpu-barriers` | not started | not started |

## S1. Core RP `GPUSort` returns a wrongly ordered result for non-power-of-two counts above 2048 and for odd counts

- Where to file: Unity Bug Reporter; suggested area: the Core RP / SRP area (the Issue Tracker lists it as "SRP Foundation"; the Bug Reporter's own area list was not checked).
- Title: `UnityEngine.Rendering.GPUSort` (Core RP 17.7.0, kernel `GPUSort.compute` from HDRP 17.7.0) returns a wrongly ordered result without an error for counts that are not a power of two above 2048 and for odd counts
- Versions: Unity 6000.7.1f1, Core RP 17.7.0 (`Runtime/Utilities/GPUSort/GPUSort.cs`), HDRP 17.7.0 (`Runtime/Utilities/GPUSort/GPUSort.compute`).
- Host: Windows Editor in batch mode with a graphics device: NVIDIA GeForce GTX 1080 Ti, Direct3D 12 [level 12.1]. Other GPUs and graphics APIs not tested.
- Findings: PRB-F08 (first seen with a copy of the kernel in the probe project; the repro project uses the shipped kernel from the HDRP package); repro project verified 2026-12-22.
- Existing reports: Unity Issue Tracker "GPUSort": 1 result (a VLC video stream memory issue, Fixed; unrelated); "GPU sort": 5 results, none about `GPUSort` (an IL2CPP `AotList.Sort()` issue, two Visual Effects sorting issues on Android, an Entities Graphics performance issue, a crash in `ParallelSortExtensions::ParallelSort` in GPU Resident Drawer); "bitonic": 0 results. GitHub `Unity-Technologies/Graphics`: no issues (issues are off); pull requests "GPUSort" and "bitonic": one match, #7954 "Improve robustness of GPUSort wrt out of bounds buffer reads/writes" (opened 2023-08-30, closed without merge 2023-09-26): an external contributor reported wrong results on Metal, mostly for counts under 2048, caused by in-group buffer reads and writes past the end, and proposed bounds checks. Related (same utility, wrong order), not a duplicate: that PR is about out-of-bounds access on Metal; this report is on Direct3D 12, where out-of-bounds reads return 0, and is about the missing last merge level and the skipped last pair. The report should name #7954. Verdict: no duplicate found.
- Also in 6000.6.11f1: reproduces, identical output (all seven lines the same, `Unity 6000.6.11f1 | NVIDIA GeForce GTX 1080 Ti | Direct3D 12 [level 12.1]`); 6000.6.11f1 (34837772f4f8), Core RP and HDRP 17.6.0 built in; copy with HDRP set to 17.6.0, `packages-lock.json` removed and the three modules 6000.6.11f1 does not have (`localizationruntime`, `smartstrings`, `spritemask`) taken out of the manifest.

### Repro project

Folder `Bug Repros/S1-corerp-gpusort-npot`.

Files:

- `Assets/Editor/GpuSortRepro.cs` (in an `Editor` folder, so it compiles into `Assembly-CSharp-Editor`, which references the auto-referenced `Unity.RenderPipelines.Core.Runtime`; no asmdef):

```csharp
// Repro: UnityEngine.Rendering.GPUSort with the shipped HDRP GPUSort.compute mis-sorts non-power-of-two and odd counts.
// Editor: menu Repro > GPUSort NPOT. Batch: Unity.exe -batchmode -projectPath <project> -executeMethod GpuSortRepro.Run -logFile <log> -quit
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class GpuSortRepro
{
    const string KernelPath = "Packages/com.unity.render-pipelines.high-definition/Runtime/Utilities/GPUSort/GPUSort.compute";

    [MenuItem("Repro/GPUSort NPOT")]
    public static void Run()
    {
        Debug.Log($"[GPUSort] Unity {Application.unityVersion} | {SystemInfo.graphicsDeviceName} | {SystemInfo.graphicsDeviceVersion}");
        var sort = new GPUSort(new GPUSort.SystemResources { computeAsset = AssetDatabase.LoadAssetAtPath<ComputeShader>(KernelPath) });
        foreach (int n in new[] { 1000, 2047, 2048, 2049, 3000, 4096, 6000 })
        {
            // Random unique keys: a shuffle of 1..n (0 is kept free for padding).
            var rnd = new System.Random(n);
            var keys = Enumerable.Range(1, n).Select(i => (uint)i).ToArray();
            for (int i = n - 1; i > 0; i--) { int j = rnd.Next(i + 1); (keys[i], keys[j]) = (keys[j], keys[i]); }
            var expected = keys.OrderByDescending(x => x).ToArray();

            var (outK, outV) = Sort(sort, keys, n);
            int outOfPlace = 0, firstInversion = -1;
            for (int i = 0; i < n; i++)
            {
                if (outK[i] != expected[i]) outOfPlace++;
                if (firstInversion < 0 && i + 1 < n && outK[i] < outK[i + 1]) firstInversion = i;
            }
            bool permutation = outK.OrderBy(x => x).SequenceEqual(keys.OrderBy(x => x));
            bool pairsIntact = Enumerable.Range(0, n).All(i => outV[i] < n && keys[outV[i]] == outK[i]);

            // Same keys padded with key 0 to the next power of two (0 sorts last in descending order).
            int padded = Mathf.NextPowerOfTwo(n);
            bool paddedCorrect = Sort(sort, keys, padded).keys.Take(n).SequenceEqual(expected);

            Debug.Log($"[GPUSort] n={n}: {(outOfPlace == 0 ? "correct" : "WRONG")} outOfPlace={outOfPlace} firstInversion={firstInversion} " +
                      $"permutation={permutation} pairsIntact={pairsIntact} | padded to {padded} with key 0: {(paddedCorrect ? "correct" : "WRONG")}");
        }
    }

    // Sorts keys (padded with 0 up to count) descending with value = input index; returns the sorted keys and values.
    static (uint[] keys, uint[] values) Sort(GPUSort sort, uint[] keys, int count)
    {
        var target = GraphicsBuffer.Target.Raw | GraphicsBuffer.Target.CopySource | GraphicsBuffer.Target.CopyDestination;
        var inKeys = new uint[count];
        keys.CopyTo(inKeys, 0);
        using var inK = new GraphicsBuffer(target, count, 4);
        using var inV = new GraphicsBuffer(target, count, 4);
        inK.SetData(inKeys);
        inV.SetData(Enumerable.Range(0, count).Select(i => (uint)i).ToArray());
        var res = new GPUSort.SupportResources { sortBufferKeys = new GraphicsBuffer(target, count, 4), sortBufferValues = new GraphicsBuffer(target, count, 4) };
        var cmd = new CommandBuffer();
        sort.Dispatch(cmd, new GPUSort.Args { count = (uint)count, maxDepth = uint.MaxValue, inputKeys = inK, inputValues = inV, resources = res });
        Graphics.ExecuteCommandBuffer(cmd);
        cmd.Release();
        var outK = new uint[count];
        var outV = new uint[count];
        res.sortBufferKeys.GetData(outK);
        res.sortBufferValues.GetData(outV);
        res.Dispose();
        return (outK, outV);
    }
}
```

- `Assets/HDRPDefaultResources/HDRenderPipelineGlobalSettings.asset` and `DefaultSettingsVolumeProfile.asset`: written by HDRP on the first import ("HDRP Global Settings Asset has been created for you"); the repro does not use them, HDRP recreates them if deleted.
- The `.meta` files; `Packages/manifest.json`, `Packages/packages-lock.json` and `ProjectSettings/*` as `-createProject` and the first import wrote them.

Packages: one added to the fresh manifest, `com.unity.render-pipelines.high-definition` 17.7.0 (built in), only so that the shipped `GPUSort.compute` can be loaded from `Packages/com.unity.render-pipelines.high-definition/Runtime/Utilities/GPUSort/`; the kernel is not copied. It pulls in Core RP, Shader Graph and VFX Graph 17.7.0 and their dependencies. HDRP is not the active render pipeline (no pipeline asset assigned); `GPUSort` does not need one.

Settings changed from a fresh project: none.

Steps (Editor UI):

1. Open the project in 6000.7.1f1 on Windows (default graphics API, Direct3D 12 here).
2. Menu Repro > GPUSort NPOT.
3. The Console shows one `[GPUSort]` line per count, as below.

Batch check (a graphics device is needed, so no `-nographics`):

```
Unity.exe -batchmode -nographics -createProject <project> -quit
(added com.unity.render-pipelines.high-definition 17.7.0 to Packages/manifest.json and Assets/Editor/GpuSortRepro.cs)
Unity.exe -batchmode -projectPath <project> -executeMethod GpuSortRepro.Run -logFile <log> -quit   (exit 0, 0 compile errors)
```

Check (verified output, 2026-12-22 19:49Z):

```
[GPUSort] Unity 6000.7.1f1 | NVIDIA GeForce GTX 1080 Ti | Direct3D 12 [level 12.1]
[GPUSort] n=1000: correct outOfPlace=0 firstInversion=-1 permutation=True pairsIntact=True | padded to 1024 with key 0: correct
[GPUSort] n=2047: WRONG outOfPlace=268 firstInversion=2045 permutation=True pairsIntact=True | padded to 2048 with key 0: correct
[GPUSort] n=2048: correct outOfPlace=0 firstInversion=-1 permutation=True pairsIntact=True | padded to 2048 with key 0: correct
[GPUSort] n=2049: WRONG outOfPlace=361 firstInversion=2047 permutation=True pairsIntact=True | padded to 4096 with key 0: correct
[GPUSort] n=3000: WRONG outOfPlace=2993 firstInversion=2047 permutation=True pairsIntact=True | padded to 4096 with key 0: correct
[GPUSort] n=4096: correct outOfPlace=0 firstInversion=-1 permutation=True pairsIntact=True | padded to 4096 with key 0: correct
[GPUSort] n=6000: WRONG outOfPlace=6000 firstInversion=4095 permutation=True pairsIntact=True | padded to 8192 with key 0: correct
```

`outOfPlace`: positions whose key differs from a CPU descending sort; `firstInversion`: first index `i` with `key[i] < key[i + 1]`; `permutation`: the output keys are the input keys; `pairsIntact`: every output value still points at its key. Keys are a seeded shuffle of 1..n, so the counts are the same on every run on this GPU (PRB-F08's different counts come from a different key set).

### Expected vs actual

- Expected: `GPUSort.Dispatch` with `count = n` and `maxDepth = uint.MaxValue` sorts all n keys descending for any n (the `Args.maxDepth` doc: "should be the same as count for a full sort"), as it does for n = 1000, 2048 and 4096; or the API documents that n must be a power of two.
- Actual: for n = 2047, 2049, 3000 and 6000 the result is a permutation of the input with intact key/value pairs but wrongly ordered, without an error or warning. The first inversion sits at a 2048- or 4096-element block boundary (2049, 3000, 6000) or at the last element (2047).
- The same keys padded with key 0 to the next power of two, with the padded count passed as `count`, come back correctly sorted for all seven counts (last column above); the n real keys are the first n results.
- Mechanism (from the 17.7.0 source, not confirmed beyond the counts above): `GPUSort.Dispatch` runs the cross-group merge loop `for (; h <= Math.Min(n, args.maxDepth); h *= 2)` starting at h = 4096, so for n between two powers of two the last merge level (h = next power of two of n) never runs: n = 2049 and 3000 get no merge, n = 6000 stops after h = 4096. In `GPUSort.compute`, kernel `Kernel`, the load and store guard `if (t * 2 + 1 < _Total)` uses the group-local thread index `t` without the group offset, so for odd n in the first group the last thread's pair (the last real key and one padding slot) is neither loaded nor stored: n = 2047 sorts 2046 keys and leaves the last key in place. For later groups the same guard is always true, so the last group reads and writes past n (Direct3D 12 returns 0 for those reads and drops the writes; other APIs not tested; compare #7954).

### Workaround

Pad the key and value buffers to the next power of two with key 0 (which sorts last in the descending order) and pass the padded count; take the first n results. Verified for the seven counts above on this GPU only.

### Open

- Other graphics APIs (Vulkan, Metal) and other GPUs not tested; on APIs without defined out-of-bounds buffer behaviour the last group may also read undefined data (#7954).
- Only `maxDepth = uint.MaxValue` was run. `maxDepth = count`, the value the `Args.maxDepth` doc names for a full sort, and smaller values (partial sorts) were not tested.
