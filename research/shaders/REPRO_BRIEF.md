# Brief for the shader bug repro agent (REP)

Owner decision (Mark, 2026-12-22, via the probes session): the two Unity 6.7 bugs found by PRB each get one
isolated repro project (only the code that reproduces that bug) and a bug report entry for Mark to send.

## Output

- `research/shaders/bug-reports.md`: two entries, S1 and S2, in exactly the format of `research/bug-reports.md`
  (read its header paragraphs, status table and report 1 with its "Repro project" section first). Start the
  file with a short header: status (drafts for Mark, nothing filed), shared environment (Unity 6000.7.1f1
  Windows Editor, Core RP/URP/HDRP 17.7.0 built in, Windows 10 19045 x64, the GPU from `SystemInfo`), the
  duplicate-check method, and a two-row status table. Do not edit `research/bug-reports.md`.
- Repro projects in the durable folder used for the existing ones: `C:\Unity Projects\Bug Repros\` as
  `S1-corerp-gpusort-npot` and `S2-grd-depthpyramid-webgpu-barriers`. In the entries name them as
  `Bug Repros/S1-...` (no drive path in repo files). Each project: a fresh 6000.7.1f1 `-createProject` project,
  only the packages and files the bug needs; remove `Library`, `Logs`, `UserSettings`, `Temp`, generated
  `.sln`/`.csproj` when done. C# and asmdef files with LF line endings.

## S1: Core RP `GPUSort` mis-sorts non-power-of-two and odd counts (PRB-F08)

Facts and mechanism: `research/shaders/findings/PRB.md` PRB-F08. The probe project (read only, do not change it)
is `C:\Users\herdt\AppData\Local\Temp\claude\s\891347701769\scratchpad\prb\Project` (see its `GpuSortTest`).
Prefer referencing the shipped `GPUSort.compute` from the HDRP 17.7.0 built-in package over copying it; if the
project must copy it, say so in the entry. One Editor script or test that sorts random unique keys for
n = 1000, 2047, 2048, 2049, 3000, 4096, 6000 and prints, per n: correct or not, keys out of place, first
inversion, and whether the result is still a permutation. Batch command plus Editor UI steps. Include the
padding workaround as the "expected vs actual" context, not as a fix claim beyond what you run.

## S2: GRD depth-pyramid kernel has no workgroup barriers on WebGPU (PRB-F09)

Facts: PRB-F09. The kernel's source wraps both `GroupMemoryBarrierWithGroupSync()` calls of
`SubgroupMergeDepths` in `#if !defined(SHADER_API_WEBGPU)`. Repro: an Editor script that compiles
`OccluderDepthPyramidKernels.compute` kernel `OccluderDepthDownscale` for WebGPU and D3D12/Vulkan/Metal
(the internal compile path PRB used, named in PRB.md) and prints the barrier count per API. Then, in the repro
project only, compile a copy of the kernel with that `#if` removed for WebGPU: report whether Tint/HLSLcc
accepts it (if WGSL uniformity rules reject it, quote the error: that is the likely reason for the guard and
belongs in the report). No WebGPU player run is required; write "no wrong result was observed on a WebGPU
device; the race is shown in the generated code" unless you can show one within the time limits below.

## For both

- Duplicate check, read only, not signed in: Unity Issue Tracker search page in the built-in browser
  (reject non-essential cookies; queries such as "GPUSort", "GPU sort", "bitonic", "OccluderDepthPyramid",
  "depth pyramid WebGPU", "occlusion culling WebGPU", "workgroupBarrier"; with "Include issues from unsupported
  versions" on), and `gh search issues`/`gh search prs` on `Unity-Technologies/Graphics`. List queries and
  matches in each entry. If the browser is not available, say so and use `gh` only.
- Also check 6000.6.11f1 if it is installed under `C:\Program Files\Unity\Hub\Editor\` (copy the project,
  open the copy in batch mode, delete the copy): one "Also in 6000.6.11f1" line per entry.
- Shared machine rules (mandatory): Unity slot line in
  `C:\Users\herdt\AppData\Local\Temp\claude\s\570657354667\scratchpad\probes67\slots.md` (the coordinator
  adds it before you start: `- shader session: REP bug repros (since <UTC>)`; remove it when done or stopped);
  CPU lock `...\570657354667\scratchpad\probes67\cpu.lock` for each Unity run with the fairness rule from
  `...\570657354667\scratchpad\checkpoint-rules.md` (release after each block, wait 20 s, never chain blocks);
  never touch `C:\Unity Projects\6.7Test`, `...\probes67\v4*` or the existing `Bug Repros` folders.
- Check `get_usage` before each Unity block; at 95% of the 5-hour window save, commit, release, stop.
- Never file or post anything; no sign-ins. Commit only `research/shaders/bug-reports.md`
  (`git commit -q -m "research(shaders): bug report drafts" -- research/shaders/bug-reports.md`), never push.
- Kill only Unity processes you started, by process id.

Report in at most 150 words: per bug reproduced or not, the verified output line, duplicates found,
6000.6.11f1 result, commit hash.
