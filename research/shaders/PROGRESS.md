# Progress: shader, HLSL and GPU knowledge

Status: done (2026-12-22), PR #103 open for review. Branch `shader-gpu-knowledge`, made from origin/main 83f1886
(2.17.9). Never merged by an agent; the PR opens only when every deliverable below is on the branch.

## Decisions

- 2026-12-22, Mark: target Unity 6.7 (6000.7, Editor 6000.7.1f1), not the 6.6 the task file names. Sources
  use the 6000.7 manual and scripting API.
- 2026-12-22, Mark: one branch, pushed often, never merged; the PR opens once everything is done.
- Standing rules (research/unity-67 HANDOFF Decisions): conditions and trade-offs, never absolute
  rankings; figures only with proof (hardware, backend, API, version named); library advice names one
  measured pick per job and no notes on the losing libraries; no project-specific content.
- 2026-12-22, Mark (scope questions): about 15 dense topics in `knowledge/shaders/`, not the task file's
  37-file sketch; compile-only Unity probes (generated code, E4) for the claims a rule depends on, no GPU
  timing; routing = one top-index line plus the new topics in the existing shader areas of
  `hooks/authoring-areas.cjs`, the shader review as a checklist topic, no new skill, workflow file or
  automated shader analysis.
- Structure: a new optional knowledge category `knowledge/shaders/` (small topics, own INDEX) linked from
  the top index; existing topics are kept and cross-referenced rather than edited, since branch
  kn67-followup edits several of them (xr-shaders, shader-graph-compile-log, instancing-gpu-driven,
  gpu-resident-drawer-analysis, render-graph-principles).

## Deliverables (task file section 16)

| # | Deliverable | Where | State |
| :- | :---------- | :---- | :---- |
| 1 | Repository audit | research/shaders/audit.md | done (73449e3) |
| 2 | Research inventory | research/shaders/sources.md | done, 95 sources (34ddfce) |
| 3 | Extracted techniques | research/shaders/findings/*.md, research/shaders/techniques.md | done, 260 findings mapped (34ddfce) |
| 4 | Rejected techniques | research/shaders/rejected.md | done, 54 claims (34ddfce) |
| 5 | Unity 6.7 compatibility matrix | research/shaders/compatibility.md and knowledge/shaders/unity-shader-compatibility.md | done, 41 rows; PRB and GAP results folded in |
| 6 | Shader knowledge category | knowledge/shaders/ | done: 27 topics and INDEX (W1-W4, review 4274c75, probe/gap fold b1fc415) |
| 7-15 | Rules: HLSL, ShaderLab, compute, architecture, platforms, Shader Graph, algorithms, correctness, profiling | knowledge/shaders/*.md | done; existing topics corrected in a84714f (research/shaders/fixes-applied.md) |
| 16 | Indexes and routing | knowledge/INDEX.md, hooks/authoring-areas.cjs, scripts/validate-skills.cjs | done (5a5050a, 74696a5) |
| 17 | Validation results | PR body, this file | done: validate-skills errors [] (426 topics, 1380 preserved lines), plugin validate --strict passed |
| 18 | New, changed, preserved files | PR body, MIGRATION.md | done (2.17.13) |
| 19 | Gaps and open questions | research/shaders/open-questions.md, findings/GAP.md, findings/PRB.md, bug-reports.md | done; two bug drafts with repro projects for Mark |

## Research agents

| Domain | File | State |
| :----- | :--- | :---- |
| U67 | findings/U67.md | done, 28 findings + matrix draft (219426a) |
| UGS | findings/UGS.md | done, 34 findings (cbc9fd1) |
| HLC | findings/HLC.md | done, 34 findings (9312af5) |
| DSK | findings/DSK.md | done, 32 findings (7baf997; web figures via summarizing fetch: recheck before quoting) |
| MOB | findings/MOB.md | done, 39 findings (82e8a2d; some PowerVR and Unity text via WebFetch summaries) |
| ALG | findings/ALG.md | done, 27 findings (937eb05) |
| PRF | findings/PRF.md | done, 30 findings (d47e6bb; RGP and roofline from search summaries) |
| NUM | findings/NUM.md | done, 36 findings (bb54e0b; E2 = CPU float32/float16 emulation, scripts and output in num/) |
| PRB | findings/PRB.md | done (85bd260): F01-F09; slot line removed, lock released |

## How to resume

1. `git fetch`, check out `shader-gpu-knowledge`, read this file, `README.md` and `audit.md`.
2. Re-run any domain whose state is not done (its findings file lists the sources already covered).
3. Then merge findings into `knowledge/shaders/` topics (3,584 B each, INDEX 2,560 B), update routing,
   run `node scripts/validate-skills.cjs` and `claude plugin validate . --strict`, bump the version, add a
   MIGRATION.md section and open the PR.

Unity or GPU work takes a slot in the shared slot list and the shared CPU lock (see the session brief);
reading needs neither.

## Next steps (coordinator, 2026-12-22 ~17:50Z)

1. W3 DONE (417ae81, 7 files: precision, arithmetic, approximations, procedural math, control flow, correctness, numerics). W4 DONE (918bfab, 5 files incl. gpu-sorting.md). Was: wait for writer W3 (hlsl-precision, hlsl-arithmetic, hlsl-control-flow, shader-correctness) and W4
   (compute-dispatch, compute-sync-atomics, wave-intrinsics, gpu-parallel-algorithms, maybe gpu-sorting).
2. DONE (74696a5; add W3 split files if any). Write `knowledge/shaders/INDEX.md` (at most 2,560 B, one line per topic) and the top-index line under
   "Optional" in `knowledge/INDEX.md`. Routing is done (5a5050a: shader performance, compute shaders and
   Shader Graph performance areas in `hooks/authoring-areas.cjs`, plus a `.compute` validator check).
3. PRB compile-only probes (brief: `PROBE_BRIEF.md`): the probes session gives the next free slot to PRB and messages the coordinator (V44 expected ~18:15-18:45Z). Claims:
   `half` on desktop vs Shader Precision Model Unified; Shader Graph Branch computing both inputs; keyword
   "Allow Definition Override" ternaries; `[branch]`/`[flatten]` under FXC vs DXC; `UNITY_OUT_OF_BOUNDS_BRANCH`
   on Metal; wave keywords forcing DXC variants; StructuredBuffer float3 layout D3D vs Vulkan; core RP
   `GPUSort` with non-power-of-two counts; GRD depth-pyramid barriers on WebGPU.
4. DONE (4274c75; outside-category contradictions listed in open-questions.md). Was running since ~18:10Z (validators passed before it: validate-skills errors [], plugin validate --strict passed, 425 topics, a5e0805). Fresh reviewer agent over `knowledge/shaders/` against `WRITER_BRIEF.md` rules; fix what it finds.
5. DONE (0b94615, 2.17.13). README (optional categories 5 to 6, topic count, median), MIGRATION.md section, version bump to the next
   free patch (2.17.10-2.17.12 are claimed; check open PRs), both validators, content-preservation check.
6. Open the PR (deliverables 17-19 in its body: validation, new/changed/preserved files, gaps).

## Merge check (2026-12-22 ~19:15Z)

origin/main is still 83f1886. Dry-run merges (`git merge-tree`) against origin/kn67-followup and
origin/helper-index-xml-docs conflict only in the three manifests and MIGRATION.md (version lines and the
top section); knowledge, evals and README auto-merge. When either lands on main: merge origin/main, keep
2.17.13 and both MIGRATION sections (ours on top), rerun both validators.

## Bug repros (Mark, 2026-12-22, via the probes session)

GPUSort (PRB-F08) and the GRD WebGPU barriers (PRB-F09) each get an isolated repro project in
`C:\Unity Projects\Bug Repros\S1-...`/`S2-...` and an entry in `research/shaders/bug-reports.md` (format of
`research/bug-reports.md`, which stays untouched). Brief: `REPRO_BRIEF.md`. Waiting for a Unity slot; the
probes session messages when one frees. Then add the slot line and start agent REP. STARTED 19:35Z (slot line "shader session: REP bug repros"; remove it if the agent dies; tell the probes session when REP ends so WT1 resumes).

## Round-2 probes (owner request 2026-12-22, after PR #103 opened)

Brief: `PROBE2_BRIEF.md` (agent PR2, findings in `findings/PRB2.md`): `[WaveSize]`, DXC Vulkan layout,
`WaveReadLaneFirst` overload, 64-bit atomics, `UNITY_OUT_OF_BOUNDS_BRANCH` on Vulkan, half literals,
per-API `computeSubGroupSize`/GPU Recorder, ASTC decode strings, a time-boxed WebGPU run of the depth-pyramid
race. STARTED 20:44Z (slot line "shader session: PR2 round-2 probes"; remove it if the agent dies; tell the probes session when PR2 ends). After PR2: fold results into topics, validators,
push, update the PR body's gaps section.
Merge order (Mark in this session, 2026-12-22): "Wait for probes, then merge". #103 stays open until PR2's
results are folded in; then renumber to the next version after origin/main at that time (manifests, MIGRATION),
merge origin/main if moved, both validators, push, wait for the validate check, `gh pr merge 103 --squash`,
delete the branch only after it shows MERGED, tell the probes session the merge commit and version.
Main merged in (41c52ff, Auto-fix conflict event): #104 (kn67-followup, 2.17.10) landed; branch renumbered to
2.17.11 ("Twenty-seventh follow-up" MIGRATION heading), `shader-build-settings.md` keeps #104's Fast Build
figure plus our per-API DXC link (trimmed to 3,581 B); README 433 topics, median 2.93 KB; both validators pass.
PR2 ENDED 2026-12-23 ~00:40Z (f926306, slot line removed, probes session told): F01-F08 done (E4; F08 strings
only), F09 inconclusive (hidden Browser pane, no frames). Folded into 8 shader topics (c4298f6; F08 has no
user action, so no topic). F09 retry: one run of the existing Web build with the pane visible, Unity slot plus
cpu.lock per the probes session; then fold it, renumber, merge.
F09 DONE 2026-12-23 01:51-01:54Z: the Browser pane still fired no frames (session not in a window); headless Chrome 159
ran the same build: 6/2000 frames wrong, mip2 34, mip3 7 texels (D3D12 0/200). Slot line removed, cpu.lock released
01:54:19Z, server and Chrome stopped. Folded into PRB2-F09, S2 and `web-graphics.md`; next: renumber, merge.
