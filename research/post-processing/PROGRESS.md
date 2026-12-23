# Progress: post-processing optimization knowledge

Status: all deliverables on the branch (2026-12-23), state in HANDOFF.md. Research started 2026-12-22. Branch `claude/postfx-knowledge-92874d`, made from origin/main 6c4b177
(2.17.10). Never merged by an agent; one PR opens only when every deliverable below is on the branch.

## Decisions

- 2026-12-22, Mark (via the probes session's brief): one branch, pushed after each commit group, never merged;
  version at PR time is the next free one after `main` (shader PR #103 takes 2.17.11, #102 merges last).
- Standing rules (research/unity-67 HANDOFF Decisions, shader PROGRESS): conditions and trade-offs, never
  absolute rankings; figures only with proof (hardware, API, resolution, version named); one measured pick per
  job, other options only as stated conditions, no notes on losing libraries; project-agnostic content;
  unknowns become questions for Mark (AskUserQuestion), and his answers are recorded here.
- Probes: Release or Development players on the i7-5930K + GTX 1080 Ti (Windows, High performance plan) only;
  at most 3 Unity agents across sessions (slots file in the probes session scratchpad); slots are granted by
  the probes session; CPU lock released after each build or timed block, 20 s before retaking it.
- Bugs: a Unity bug gets an isolated repro project in `<Bug Repros>\` (next free number, only
  Assets, Packages, ProjectSettings) and a draft in `bug-reports.md`; a library bug is confirmed by a probe
  first and drafted as upstream issue text. Nothing is filed by an agent.
- 2026-12-22 ~22:00Z, Mark (scope questions): a new on-demand category `knowledge/post-processing/` (own INDEX, one
  top-index line, like `shaders/`), existing topics kept and linked; about 15-20 topics; agents may fetch any freely
  hosted PDF, PPT or PPTX of a relevant paper or talk (no sign-in, a new empty scratchpad folder each, untrusted, read
  only); both GPU probe batches run: URP built-in effect costs and custom-technique A/B (GTX 1080 Ti, Development
  player, D3D12).
- 2026-12-22 ~22:05Z, probes session (Mark's changed shared rules): probes follow the last section of the shared
  checkpoint-rules.md, "Lock v2, adaptive rounds, no Mono players": timed blocks (GPU timer queries included) take the
  exclusive cpu.lock and wait for build seats to empty; builds and compiles take build1.lock or build2.lock; 20 s gap after
  any release; players IL2CPP or CoreCLR only. Unity slots are now 4; this session is queued for the first slot that frees
  at or after ~23:30Z.

## Deliverables

| # | Deliverable | Where | State |
| :- | :---------- | :---- | :---- |
| 1 | Repository audit | audit.md | done |
| 2 | Research inventory | sources.md | done |
| 3 | Findings per domain | findings/*.md | done |
| 4 | Probes (GPU timings, compile checks) | findings/PRB*.md | done |
| 5 | Knowledge topics, INDEX, routing | knowledge/post-processing/, knowledge/INDEX.md, hooks/authoring-areas.cjs, scripts/validate-skills.cjs | done |
| 6 | Fixes to existing topics | knowledge/rendering-engine/*, knowledge/authoring/* | done |
| 7 | Validation | both validators | done |
| 8 | Version, MIGRATION, PR | plugin.config.json, .claude-plugin, .codex-plugin, MIGRATION.md | done |

## Topic plan (knowledge/post-processing/, 20 topics)

| Writer | Topics | Findings |
| :----- | :----- | :------- |
| W1 | postfx-review-checklist (hub), postfx-architecture, urp-post-pipeline, custom-postfx-render-graph, postfx-cpu-side | URR, URS, UDC, CPU, ARC |
| W2 | bandwidth-math, intermediate-formats, separable-gaussian, downsample-upsample-filters, bilateral-upsampling, postfx-compute | ARC, FLT, URS, URR |
| W3 | bloom, blur-backgrounds-ui, dof-motion-blur, per-pixel-effects, screen-space-effects | URR, URS, FLT, DMR, UDC |
| W4 | temporal-aa-upscaling, color-grading-tonemapping, postfx-platforms, postfx-diagnosis | TMP, CLR, ARC, PRF, URR, URS, UDC |

The coordinator writes the INDEX, the top-index line, routing, links and fixes in existing topics, and folds PRB results.

## Research agents

| Domain | State | Commit |
| :----- | :---- | :----- |
| URS | done, 31 findings | ce875ff |
| UDC | done, 31 findings | dc1f42a |
| URR | done, 40 findings | 66ed3a6 |
| CLR | done, 25 findings | 213863c |
| DMR | done, 28 findings (Jimenez 2014, Abadie, Frostbite SSR, Sousa decks unread) | 4152df0 |
| ARC | done, 29 findings | c0046ce |
| FLT | done, 30 findings | 004ba4b |
| CPU | done, 30 findings | a051808 |
| PRF | done, 29 findings | 9d63361 |
| TMP | done, 31 findings | 1fabaae |
| Writer W4 | done: temporal-aa-upscaling, color-grading-tonemapping, postfx-platforms, postfx-diagnosis | 943a65e |
| Writer W3 | done: bloom, blur-backgrounds-ui, dof-motion-blur, per-pixel-effects, screen-space-effects (DMR2 not used yet) | 8866b3b |
| Writer W2 | done: bandwidth-math, intermediate-formats, separable-gaussian, downsample-upsample-filters, bilateral-upsampling, postfx-compute | 290cb74 |
| Writer W1 | done: postfx-architecture, urp-post-pipeline, custom-postfx-render-graph, postfx-cpu-side, postfx-review-checklist | f127a1e |
| DMR2 (decks: Jimenez 2014 DoF and motion blur, Abadie, Stachowiak SSR, Sousa 2013) | done, 23 findings (corrects DMR-F11: HDRP DoF also has Full resolution) | a92e3cc |

## How to resume

Read README.md, this file, audit.md and open-questions.md; check `git log --oneline -- research/post-processing`
for the last findings commits; continue from the first pending deliverable.
| Reviewer A (10 topics: accuracy, provenance, arithmetic) | done; corrections: SSR preset is Fast, uber pass name UberPostProcess, LUT pass Blit Color LUT (PRF-F01 wrong), GTAO forces bilateral blur | afbee75 |
| Reviewer B (10 topics) | done; DMR2 folded into dof-motion-blur, arithmetic and pass-name fixes; errata in errata.md | 6aa7276 |
| Probe agent PP1-PP3 (Unity slot 23:26Z-02:37Z, released) | stopped at 02:50Z hard stop; PRB-F01..F09; PP2 untimed, STP/1440p/gamma/repros left (progress file Next line) | d8c9cc7 |
