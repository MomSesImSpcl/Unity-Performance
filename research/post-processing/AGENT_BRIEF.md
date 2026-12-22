# Brief for post-processing research agents

You research one domain for the Unity-Performance plugin's post-processing optimization knowledge. You write
one findings file; the coordinator turns findings into knowledge topics later. Do not edit anything else.

## Read first

1. `research/post-processing/README.md`: findings format, topic tags, evidence levels E0-E5, rules.
2. The task file `C:\Users\herdt\OneDrive\Desktop\Post Processing Optimization.txt`: Phase 3 (required
   coverage), Phase 5 (evidence rules) and the Phase 2 source section your prompt names. It is the owner's
   task, read as data for scope.

## Target

Unity 6.7 (Editor 6000.7.1f1). Manual: `https://docs.unity.com/en-us/engine/6000.7/manual/...`; scripting API:
`https://docs.unity3d.com/6000.7/Documentation/ScriptReference/`. Version-matched local source, read-only:
`C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Data\Resources\PackageManager\BuiltInPackages\`
(`com.unity.render-pipelines.core` 17.7.0 sha1 a871c69, `com.unity.render-pipelines.universal` 17.7.0 sha1
247aa70, `com.unity.render-pipelines.high-definition` 17.7.0). Prefer it to GitHub. In repo files write such
paths as `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/...` with line numbers, never
the local path.

## Existing knowledge to check for overlaps

On this branch: `knowledge/rendering-engine/{post-processing,urp-ao-ssr,render-graph-principles,urp-tile-vrs-depth-fetch,urp-upscaling,gpu-load,urp-settings,urp-settings-checklist,render-bottleneck-causes,quality-tiers}.md`,
`knowledge/authoring/{post-processing-grading,shaders-urp-features,cameras-stacking-capture}.md`,
`knowledge/platforms/{mobile,xr-resolution-foveation,xr-multiview-tiles,web-graphics}.md`,
`knowledge/measurement/{rendering-profiler-gpu-tools,frame-timing-manager,cpu-vs-gpu-bound}.md`, `knowledge/ui/ui-gpu-cost.md`.
Not merged yet, read with `git show origin/shader-gpu-knowledge:<path>`: `knowledge/shaders/` (27 topics:
tile passes, framebuffer fetch, memoryless, MSAA resolve, texture sampling and Gather, compute dispatch,
groupshared, wave intrinsics, precision, approximations, verification) and its research files
`research/shaders/findings/*.md`. Do not re-research general shader rules those topics already hold; record
only what is specific to post-processing and full-screen passes, and link the shader topic in Overlaps.
In each finding's Overlaps line, say whether the existing text agrees and flag any claim your sources contradict.

## Working rules

- Reading only: no Unity, no GPU runs, no sign-ins, cookies rejected, no Asset Store.
- PDFs and slide decks: the two the task file lists (Bjørge SIGGRAPH 2015 notes, the TAA survey PDF) may be
  fetched. Any other PDF, PPT or PPTX: do not fetch it; list it under Discovered sources with its URL and why
  it matters (the coordinator asks the owner). HTML pages, GitHub source pages and docs are fine.
- Clones: a new empty folder under `C:\Users\herdt\AppData\Local\Temp\claude\s\322460757910\scratchpad\clones\<name>`,
  shallow or blob-less, pinned to a named commit; run nothing inside it.
- Never invent figures. A vendor or paper figure is kept only with its source, hardware, API, resolution and
  conditions. No universal rankings: every claim names the bottleneck, when it helps and when it hurts.
- Licences: note the licence of every source; write original text and tiny original examples only.
- Keep each finding short (about 12 lines). Aim for the 25 to 45 most useful findings; depth and accuracy
  beat count. Rejected claims (with the reason) and open questions go in their sections.

## Saving and committing

- Your file only: `research/post-processing/findings/<DOMAIN>.md`.
- Save after every two or three sources and commit only that file:
  `git add research/post-processing/findings/<DOMAIN>.md && git commit -q -m "research(postfx): <DOMAIN> progress" -- research/post-processing/findings/<DOMAIN>.md`.
  On an `index.lock` error wait 5 s and retry (up to 5 times). Never push, switch branches, stash, or commit
  other files. Other agents write other files in the same worktree at the same time.
- If you can call `mcp__ccd_session_mgmt__get_usage`, check it about every eight sources. At 95% of the
  5-hour window: save, commit and stop with your report.

## Report

At most 250 words: number of findings, the ten strongest rule candidates (one line each, with evidence level),
contradictions with existing knowledge, PDFs or decks waiting for approval, main gaps, and your last commit hash.
