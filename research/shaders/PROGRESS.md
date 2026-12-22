# Progress: shader, HLSL and GPU knowledge

Status: in progress (phase 1, reading). Branch `shader-gpu-knowledge`, made from origin/main 83f1886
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
| 5 | Unity 6.7 compatibility matrix | research/shaders/compatibility.md and knowledge topic | todo |
| 6 | Shader knowledge category | knowledge/shaders/ | W1 done (3ac5a53), W2 done (7a0b136), W3 (precision, arithmetic, control flow, correctness) and W4 (compute) running |
| 7-15 | Rules: HLSL, ShaderLab, compute, architecture, platforms, Shader Graph, algorithms, correctness, profiling | knowledge/shaders/*.md | todo |
| 16 | Indexes and routing | knowledge/INDEX.md, hooks/authoring-areas.cjs, skills | todo |
| 17 | Validation results | PR body, this file | todo |
| 18 | New, changed, preserved files | PR body, MIGRATION.md | todo |
| 19 | Gaps and open questions | research/shaders/open-questions.md | todo |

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
| PRB | findings/PRB.md | waiting: compile-only Unity probes need a free slot (all 3 held by the probes session at 17:12Z) |

## How to resume

1. `git fetch`, check out `shader-gpu-knowledge`, read this file, `README.md` and `audit.md`.
2. Re-run any domain whose state is not done (its findings file lists the sources already covered).
3. Then merge findings into `knowledge/shaders/` topics (3,584 B each, INDEX 2,560 B), update routing,
   run `node scripts/validate-skills.cjs` and `claude plugin validate . --strict`, bump the version, add a
   MIGRATION.md section and open the PR.

Unity or GPU work takes a slot in the shared slot list and the shared CPU lock (see the session brief);
reading needs neither.
