# Unity 6.7 shader bug report drafts

Status: drafts for Mark's review. Nothing here has been posted or filed. Unity reports go through Mark's own Unity Bug Reporter sign-in. Each draft uses only facts from the cited findings (`research/shaders/findings/PRB.md`) and the verified repro projects; anything they leave open is written as open. The format follows `research/bug-reports.md`.

Shared environment unless a report says otherwise: Unity 6000.7.1f1 (d6f3d73be958) Windows Editor; Core RP, URP and HDRP 17.7.0 built into the Editor; Windows 10 19045 x64; GPU from `SystemInfo`: NVIDIA GeForce GTX 1080 Ti, Direct3D 12 [level 12.1]. `<project>` stands for the repro project folder.

Duplicate checks (2026-12-22, read-only, not signed in): Unity Issue Tracker search page (`https://issuetracker.unity.com/?q=...&include_unsupported_versions=true`, i.e. "Include issues from unsupported versions" on, default area filter "Unity Editor (all areas)", which lists the SRP, GPU Resident Drawer and WebGPU areas) in the built-in browser, with the cookie choice already set to reject non-essential cookies; GitHub with `gh search issues` and `gh search prs` on `Unity-Technologies/Graphics` (the repository has issues turned off, so only pull requests can match). The queries "GPUSort", "GPU sort", "bitonic", "OccluderDepthPyramid", "depth pyramid", "depth pyramid WebGPU", "occlusion culling WebGPU" and "workgroupBarrier" were run on both; each report lists the ones that concern it and every match.

Repro projects: one isolated project per report, containing only what that bug needs, created with `Unity.exe -batchmode -nographics -createProject` in 6000.7.1f1, verified in batch mode with a graphics device (S1 runs the sort on the GPU; S2 needs one for `ComputeShader.FindKernel`), under `Bug Repros/` (the folder of the earlier repro projects). `Library`, `Logs`, `UserSettings`, `Temp` and the generated `.sln`/`.csproj` are not in them (Unity regenerates them). The C# files use LF line endings. 6000.6.11f1 check: the project copied to a scratch folder, its manifest moved to the 6000.6.11f1 built-in package versions, `ProjectVersion.txt` set to 6000.6.11f1, opened in batch mode with the same command, copy deleted afterwards.

| Report | File in | Project folder | Verified | Status |
| --- | --- | --- | --- | --- |
| S1 Core RP `GPUSort` mis-sorts non-power-of-two and odd counts | Unity Bug Reporter, SRP (Core RP) | `Bug Repros/S1-corerp-gpusort-npot` | yes (D3D12, GTX 1080 Ti) | ready for Mark |
| S2 GRD depth-pyramid kernel has no workgroup barriers on WebGPU | Unity Bug Reporter, WebGPU / GPU Resident Drawer | `Bug Repros/S2-grd-depthpyramid-webgpu-barriers` | yes (compiled output; WebGPU run shows wrong texels, PRB2-F09) | ready for Mark |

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

## S2. GPU Resident Drawer depth-pyramid kernel `OccluderDepthDownscale` has no workgroup barriers in its WebGPU output

- Where to file: Unity Bug Reporter; suggested area: WebGPU or GPU Resident Drawer (both are areas in the Issue Tracker filter list; the Bug Reporter's own area list was not checked).
- Title: Core RP `OccluderDepthPyramidKernels.compute` (`OccluderDepthDownscale`) compiles for WebGPU without any `workgroupBarrier()`, so the groupshared `s_farDepth` merge is a data race; with the barriers kept, the WGSL conversion rejects the no-keyword variant as non-uniform
- Versions: Unity 6000.7.1f1, Core RP 17.7.0 (`Runtime/RenderPipelineResources/GPUDriven/OccluderDepthPyramidKernels.compute`).
- Host: compile only, in the Windows Editor (batch mode; a graphics device is needed only for `ComputeShader.FindKernel`): WebGPU (`BuildTarget.WebGL`) compared with Direct3D 12, Vulkan (both `StandaloneWindows64`) and Metal (`StandaloneOSX`).
- Findings: PRB-F09; repro project verified 2026-12-22.
- WebGPU run (2026-12-23, a probe copy of the kernel, not the repro project): Unity 6000.7.1f1 Web player, Chrome 159 headless, NVIDIA GeForce GTX 1080 Ti, Windows: 6 of 2000 frames had wrong pyramid texels against a CPU reference (34 in mip 2, 7 in mip 3; mips 1 and 4 right); the same harness on Direct3D 12 gave 0 in 200 frames (PRB2-F09).
- Existing reports: Unity Issue Tracker "OccluderDepthPyramid", "depth pyramid WebGPU": 0 results; "depth pyramid": 1 result (URP GTAO compute shader "mismatching texture dimension" with Single Pass Instanced, Graphics XR, Open; unrelated); "occlusion culling WebGPU": 1 result, https://issuetracker.unity.com/issues/27528 "Objects are not rendered and OverflowException is thrown in InstanceCuller.CreateCullJobTree when GPU Resident Drawer and GPU Occlusion Culling are enabled" (WebGPU, Open; a CPU-side exception, not the depth-pyramid kernel; related area, not a duplicate); "workgroupBarrier": 1 result ("WebGPU Build fails when the Inference Engine package is installed", WebGPU, Closed; a different package). GitHub `Unity-Technologies/Graphics`: no issues (issues are off); pull requests "OccluderDepthPyramid", "depth pyramid WebGPU", "occlusion culling WebGPU", "workgroupBarrier": 0 results. Verdict: no duplicate found.
- Also in 6000.6.11f1: reproduces, identical output (all eleven `[Barriers]` lines and the WGSL error the same); 6000.6.11f1 (34837772f4f8), Core RP 17.6.0 built in, whose `OccluderDepthPyramidKernels.compute` is identical to 17.7.0's; copy with Core RP set to 17.6.0, `packages-lock.json` removed and the three modules 6000.6.11f1 does not have (`localizationruntime`, `smartstrings`, `spritemask`) taken out of the manifest.

### Repro project

Folder `Bug Repros/S2-grd-depthpyramid-webgpu-barriers`.

Files:

- `Assets/Editor/DepthPyramidBarrierRepro.cs` (in an `Editor` folder, `Assembly-CSharp-Editor`; no asmdef). It calls the internal `ShaderUtil.CompileComputeShaderVariant` by reflection, the path PRB used, and counts barriers per API: `sync_g_t` in the D3D12 DXBC disassembly (Windows `D3DCompiler_47.dll`), `OpControlBarrier` (opcode 224) in the Vulkan SPIR-V, `threadgroup_barrier(` in the Metal source and `workgroupBarrier(` in the WGSL source; for WebGPU it also counts `var<workgroup>` declarations (the groupshared array).

```csharp
// Repro: Core RP OccluderDepthPyramidKernels.compute, kernel OccluderDepthDownscale, compiles to WebGPU without workgroup barriers.
// Editor: menu Repro > Depth pyramid barriers. Batch (needs a graphics device for FindKernel): Unity.exe -batchmode -projectPath <project> -executeMethod DepthPyramidBarrierRepro.Run -logFile <log> -quit
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class DepthPyramidBarrierRepro
{
    const string Shipped = "Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/OccluderDepthPyramidKernels.compute";
    // Copy of the shipped file with only the two "#if !defined(SHADER_API_WEBGPU)" guards around the barriers removed.
    const string Unguarded = "Assets/OccluderDepthPyramidKernelsUnguarded.compute";

    static readonly (GraphicsDeviceType api, BuildTarget target)[] Targets =
    {
        (GraphicsDeviceType.Direct3D12, BuildTarget.StandaloneWindows64),
        (GraphicsDeviceType.Vulkan, BuildTarget.StandaloneWindows64),
        (GraphicsDeviceType.Metal, BuildTarget.StandaloneOSX),
        (GraphicsDeviceType.WebGPU, BuildTarget.WebGL),
    };

    [MenuItem("Repro/Depth pyramid barriers")]
    public static void Run()
    {
        Debug.Log($"[Barriers] Unity {Application.unityVersion}");
        Report(Shipped, Targets);
        Report(Unguarded, new[] { Targets[3] });
    }

    static void Report(string path, (GraphicsDeviceType api, BuildTarget target)[] targets)
    {
        var cs = AssetDatabase.LoadAssetAtPath<ComputeShader>(path);
        int kernel = cs.FindKernel("OccluderDepthDownscale");
        // Internal Editor API: compiles one compute kernel variant for a graphics API without a player build.
        var compile = typeof(ShaderUtil).GetMethod("CompileComputeShaderVariant", BindingFlags.NonPublic | BindingFlags.Static);
        foreach (var keywords in new[] { new string[0], new[] { "USE_SRC" } })
        foreach (var (api, target) in targets)
        {
            var r = (ShaderData.VariantCompileInfo)compile.Invoke(null, new object[] { cs, kernel, keywords, api, target });
            var data = r.ShaderData ?? new byte[0];
            var (name, count) = CountBarriers(api, data);
            var groupshared = api == GraphicsDeviceType.WebGPU ? $" var<workgroup>={Count(Encoding.ASCII.GetString(data), @"var<workgroup>")}" : "";
            Debug.Log($"[Barriers] {cs.name} keywords=[{string.Join(",", keywords)}] {api}: success={r.Success} bytes={data.Length} {name}={count}{groupshared}");
            foreach (var m in r.Messages ?? new ShaderMessage[0])
                Debug.Log($"[Barriers]   {m.severity}: {m.message} {m.messageDetails}");
        }
    }

    static (string, int) CountBarriers(GraphicsDeviceType api, byte[] data)
    {
        switch (api)
        {
            case GraphicsDeviceType.Direct3D12: return ("sync_g_t", Count(Disassemble(data), @"\bsync_g_t\b"));
            case GraphicsDeviceType.Vulkan: return ("OpControlBarrier", CountSpirvOp(data, 224));
            case GraphicsDeviceType.Metal: return ("threadgroup_barrier", Count(Encoding.ASCII.GetString(data), @"threadgroup_barrier\s*\("));
            default: return ("workgroupBarrier", Count(Encoding.ASCII.GetString(data), @"workgroupBarrier\s*\("));
        }
    }

    static int Count(string text, string pattern) => Regex.Matches(text, pattern).Count;

    // SPIR-V: find the module header, then walk the instructions (word count in the high 16 bits, opcode in the low 16).
    static int CountSpirvOp(byte[] d, int opcode)
    {
        int start = 0;
        while (start + 4 <= d.Length && BitConverter.ToUInt32(d, start) != 0x07230203) start += 4;
        int n = 0;
        for (int i = start + 20; i + 4 <= d.Length;)
        {
            uint w = BitConverter.ToUInt32(d, i);
            if (w >> 16 == 0) break;
            if ((w & 0xFFFF) == opcode) n++;
            i += (int)(w >> 16) * 4;
        }
        return n;
    }

    // DXBC (FXC) to text with the Windows D3DCompiler_47.dll.
    [ComImport, Guid("8BA5FB08-5195-40e2-AC58-0D989C3A0102"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ID3DBlob { [PreserveSig] IntPtr GetBufferPointer(); [PreserveSig] UIntPtr GetBufferSize(); }

    [DllImport("D3DCompiler_47.dll")]
    static extern int D3DDisassemble(byte[] src, UIntPtr size, uint flags, [MarshalAs(UnmanagedType.LPStr)] string comments, out ID3DBlob text);

    static string Disassemble(byte[] d)
    {
        int dxbc = Encoding.ASCII.GetString(d).IndexOf("DXBC", StringComparison.Ordinal);
        if (dxbc < 0) return "";
        var blob = new byte[BitConverter.ToUInt32(d, dxbc + 24)];
        Array.Copy(d, dxbc, blob, 0, blob.Length);
        if (D3DDisassemble(blob, (UIntPtr)blob.Length, 0, null, out var text) != 0) return "";
        return Marshal.PtrToStringAnsi(text.GetBufferPointer(), (int)text.GetBufferSize().ToUInt64());
    }
}
```

- `Assets/OccluderDepthPyramidKernelsUnguarded.compute`: a copy of the shipped Core RP 17.7.0 `OccluderDepthPyramidKernels.compute` with only the two `#if !defined(SHADER_API_WEBGPU)` / `#endif` pairs around the barriers removed (four lines; the copy is needed because the change cannot be made in the built-in package). Diff against the shipped file:

```
75d74
< #if !defined(SHADER_API_WEBGPU)
77d75
< #endif
81d78
< #if !defined(SHADER_API_WEBGPU)
83d79
< #endif
```

The shipped lines around them, in `SubgroupMergeDepths` (both barriers sit outside the thread-dependent `if`s):

```hlsl
    if (lowIndex == (1 << bitIndex))
        s_farDepth[highIndex] = farDepth;
#if !defined(SHADER_API_WEBGPU)
    GroupMemoryBarrierWithGroupSync();
#endif

    if (lowIndex == 0)
        farDepth = FarthestDepth(farDepth, s_farDepth[highIndex]);
#if !defined(SHADER_API_WEBGPU)
    GroupMemoryBarrierWithGroupSync();
#endif
```

- The `.meta` files; `Packages/manifest.json`, `Packages/packages-lock.json` and `ProjectSettings/*` as `-createProject` and the first import wrote them.

Packages: one added to the fresh manifest, `com.unity.render-pipelines.core` 17.7.0 (built in), which holds the shipped kernel and its includes. No render pipeline is set up; the repro only compiles.

Settings changed from a fresh project: none.

Steps (Editor UI):

1. Open the project in 6000.7.1f1 on Windows.
2. Menu Repro > Depth pyramid barriers.
3. The Console shows one `[Barriers]` line per kernel variant and API, as below, plus the WGSL conversion error for the unguarded copy's no-keyword variant.

Batch check:

```
Unity.exe -batchmode -nographics -createProject <project> -quit
(added com.unity.render-pipelines.core 17.7.0 to Packages/manifest.json, Assets/Editor/DepthPyramidBarrierRepro.cs and Assets/OccluderDepthPyramidKernelsUnguarded.compute)
Unity.exe -batchmode -projectPath <project> -executeMethod DepthPyramidBarrierRepro.Run -logFile <log> -quit   (exit 0, 0 compile errors)
```

(With `-nographics` the run stops at `ArgumentException: Kernel 'OccluderDepthDownscale' not found.`: `FindKernel` needs a graphics device.)

Check (verified output, 2026-12-22 20:18Z):

```
[Barriers] Unity 6000.7.1f1
[Barriers] OccluderDepthPyramidKernels keywords=[] Direct3D12: success=True bytes=3392 sync_g_t=11
[Barriers] OccluderDepthPyramidKernels keywords=[] Vulkan: success=True bytes=17748 OpControlBarrier=11
[Barriers] OccluderDepthPyramidKernels keywords=[] Metal: success=True bytes=9702 threadgroup_barrier=11
[Barriers] OccluderDepthPyramidKernels keywords=[] WebGPU: success=True bytes=11262 workgroupBarrier=0 var<workgroup>=1
[Barriers] OccluderDepthPyramidKernels keywords=[USE_SRC] Direct3D12: success=True bytes=6580 sync_g_t=11
[Barriers] OccluderDepthPyramidKernels keywords=[USE_SRC] Vulkan: success=True bytes=29972 OpControlBarrier=11
[Barriers] OccluderDepthPyramidKernels keywords=[USE_SRC] Metal: success=True bytes=17305 threadgroup_barrier=11
[Barriers] OccluderDepthPyramidKernels keywords=[USE_SRC] WebGPU: success=True bytes=18371 workgroupBarrier=0 var<workgroup>=1
[Barriers] OccluderDepthPyramidKernelsUnguarded keywords=[] WebGPU: success=False bytes=0 workgroupBarrier=0 var<workgroup>=0
[Barriers]   Error: error: 'workgroupBarrier' must only be called from uniform control flow
note: control flow depends on possibly non-uniform value
note: builtin 'gl_LocalInvocationID' of 'main' may be non-uniform at kernel OccluderDepthDownscale
[Barriers] OccluderDepthPyramidKernelsUnguarded keywords=[USE_SRC] WebGPU: success=True bytes=18640 workgroupBarrier=11 var<workgroup>=1
```

The compiler also wrote `error: failed to convert to WGSL: error: 'workgroupBarrier' must only be called from uniform control flow` with the same two notes to the Editor log for the unguarded no-keyword variant. 11 barriers per variant: six `SubgroupMergeDepths` calls with two barriers each, of which two adjacent ones are merged by the compiler (PRB-F09).

### Expected vs actual

- Expected: the WebGPU output of `OccluderDepthDownscale` orders the groupshared `s_farDepth` write in `SubgroupMergeDepths` (one thread) before the read (another thread) with a workgroup barrier, as the Direct3D 12, Vulkan and Metal outputs do (11 barriers each).
- Actual: the WebGPU (WGSL) output of both variants the GPU Resident Drawer dispatches (`USE_SRC` for the first pass of each pyramid, no keyword for the following passes; `InstanceOcclusionCuller.cs`, `CreateFarDepthPyramid`) declares and uses the `var<workgroup>` array but contains no `workgroupBarrier()`. The write and the read of `s_farDepth` are unordered, so the merged depth can depend on scheduling.
- With the two guards removed: the `USE_SRC` variant compiles for WebGPU with 11 `workgroupBarrier()` calls; the no-keyword variant fails in the WGSL conversion with "'workgroupBarrier' must only be called from uniform control flow" (notes above). This is the likely reason for the guard. In the HLSL source both barriers are outside every thread-dependent branch (only inside `if (N <= _MipCount)`, a constant-buffer value), so the non-uniform control flow appears in the translated code; the intermediate code before WGSL was not inspected.
- At runtime, outside this project (PRB2-F09): a probe copy of the kernel gave wrong pyramid texels on WebGPU in 6 of 2000 frames (34 in mip 2, 7 in mip 3; Chrome 159 headless, GTX 1080 Ti). The repro project shows the race in the generated code, which reproduces on any machine; the report text leaves the runtime result out because the project cannot reproduce it.

### Workaround

None in user code: the kernel ships in the Core RP package. Projects that need verified occlusion results on WebGPU can leave GPU occlusion culling off there (not tested).

### Open

- One WebGPU run only (one browser, one GPU); how often other GPUs and browsers produce wrong values is open.
- Why the translated no-keyword variant is non-uniform for the WGSL uniformity analysis (which step moves the barriers under thread-dependent control flow) was not traced.
- `SRC_IS_ARRAY` and `SRC_IS_MSAA` variants not compiled.
