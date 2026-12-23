# Brief for shader research agents

You research one domain for the Unity-Performance plugin's new shader, HLSL and GPU knowledge. You write
one findings file; the coordinator turns findings into knowledge topics later. Do not edit anything else.

## Read first

1. `research/shaders/README.md`: findings format, topic tags, evidence levels E0-E5, rules.
2. The task file `C:\Users\herdt\OneDrive\Desktop\Comprehensive Shader, HLSL and GPU Performance Knowledge for Unity-Performance.txt`:
   sections 2, 4 (your checklist areas), 5, 6 and 7, plus the source section your prompt names.

## Target

Unity 6.7 (6000.7, Editor 6000.7.1f1), not the 6.6 the task file names. Replace `6000.6` with `6000.7` in
every manual URL (`https://docs.unity.com/en-us/engine/6000.7/manual/...`); scripting API at
`https://docs.unity3d.com/6000.7/Documentation/ScriptReference/` (if that 404s, say so and use the newest
page that exists, naming its version). Version-matched local source, read-only: the 6000.7.1f1 Editor
bundles the graphics packages at 17.7.0 under
`C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Data\Resources\PackageManager\BuiltInPackages\`
(`com.unity.render-pipelines.core`, `.universal`, `.high-definition`, `com.unity.shadergraph`,
`com.unity.visualeffectgraph`, `com.unity.shaderanalysis`), and the built-in include files under
`C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Data\Resources\CGIncludes\`. In repo files write such paths as
`<Unity install>/...`, never the local path.

## Existing knowledge to check for overlaps

`knowledge/authoring/shaders-*.md`, `knowledge/rendering-engine/{gpu-load,gpu-resident-drawer-conditions,gpu-resident-drawer-analysis,instancing-gpu-driven,shader-build-settings,shader-graph-compile-log,render-bottleneck-causes,overdraw-render-queue,urp-tile-vrs-depth-fetch,startup-scene-transitions,draw-call-method-choice,drawcalls-batching,textures-meshes,render-graph-principles}.md`,
`knowledge/measurement/{cpu-vs-gpu-bound,rendering-profiler-gpu-tools,frame-timing-manager,native-profilers,profiling-tools}.md`,
`knowledge/vfx/{vfx-data-assets-hlsl,compute-particles-baked-vertex-animation}.md`,
`knowledge/platforms/{xr-shaders,xr-multiview-tiles,mobile,web-graphics,console,pc,android-graphics}.md`,
`knowledge/ui/ui-gpu-cost.md`. Read only the ones your domain touches. In each finding's Overlaps line,
say whether the existing text agrees, and flag any existing claim your sources contradict.

## Working rules

- Reading only: no Unity, no GPU runs, no sign-ins, cookies rejected, no Asset Store.
- Clones and downloads: a new empty folder under
  `C:\Users\herdt\AppData\Local\Temp\claude\s\891347701769\scratchpad\clones\<name>`, a shallow or
  blob-less clone pinned to a named commit; run nothing inside it; Python that reads it runs with `-I`.
- Never invent figures. A vendor or third-party figure is kept only with its source, hardware, API and
  conditions. No universal rankings: every claim names the bottleneck, when it helps and when it hurts.
- CUDA-, Metal-, Vulkan- or D3D12-only features are not Unity features: say what Unity 6.7 exposes instead,
  or mark the item unsupported and keep only the transferable principle.
- Licences: note the licence of every source; write original text and tiny original examples only.
- Keep each finding short (about 12 lines at most). Aim for the 25 to 50 most useful findings; depth and
  accuracy beat count. Put rejected claims (with the reason) and open questions in their sections.

## Saving and committing

- Your file only: `research/shaders/findings/<DOMAIN>.md`.
- Save after every two or three sources and commit only that file:
  `git add research/shaders/findings/<DOMAIN>.md && git commit -q -m "research(shaders): <DOMAIN> progress" -- research/shaders/findings/<DOMAIN>.md`.
  On an `index.lock` error wait 5 s and retry (up to 5 times). Never push, switch branches, stash, or commit
  other files. Other agents write other files in the same worktree at the same time.
- If you can call `mcp__ccd_session_mgmt__get_usage`, check it about every eight sources. At 95% of the
  5-hour window: save, commit and stop with your report.

## Report

At most 250 words: number of findings, the ten strongest rule candidates (one line each, with evidence
level), contradictions with existing knowledge, main gaps, and your last commit hash.
