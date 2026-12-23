# Handoff: post-processing knowledge (stopped 2026-12-23 02:50Z)

Branch `claude/postfx-knowledge-92874d` (one branch, pushed), worktree
`C:\Unity Projects\Unity-Performance\.claude\worktrees\postfx-knowledge-92874d`, cut from main 6c4b177.
Last commit: see `git log -1` (this file's commit). Task file: `C:\Users\herdt\OneDrive\Desktop\Post Processing Optimization.txt`.
Rules: one branch, small commits pushed, ONE PR at the end, never merge; Mark's plugin rules (never guess, no rankings,
budgets, both validators); probes only by Lock v2 rules (`...570657354667\scratchpad\checkpoint-rules.md`, last section).

## Done
- Research: 11 findings files in `findings/` (URS, UDC, URR, CLR, DMR, ARC, FLT, CPU, PRF, TMP, DMR2), `sources.md`,
  `errata.md` (7 corrections), decisions in `PROGRESS.md`, questions in `open-questions.md`.
- New category `knowledge/post-processing/`: INDEX.md (1,914 B) + 20 topics (all <= 3,584 B), written in 4 batches,
  reviewed twice against findings and URP/core 17.7.0 source. Linked from `knowledge/INDEX.md` (optional list).
- Routing: `hooks/authoring-areas.cjs` area "post-processing performance"; `scripts/validate-skills.cjs` routes 4
  Phase 6 prompts to `postfx-review-checklist.md`. All 11 Phase 6 prompts match by hand test.
- Existing topics corrected from source (`fixes.md`, "applied"): rendering-engine/post-processing.md, urp-ao-ssr.md,
  urp-settings-checklist.md, render-graph-principles.md, authoring/post-processing-grading.md, shaders-urp-features.md.

## Probes (PP1-PP3, `PROBE_BRIEF.md`, results `findings/PRB.md`, progress `...570657354667\scratchpad\progress\postfx-PP.md`)
- Done: IL2CPP dev D3D12 build 1; PRB-F01..F07: C1 confirmed (template Dispose NRE in player), C4 confirmed small
  (Kawase Scatter 0.998/0.999 jump), C5 inverted (Bokeh kernel never rebuilt: GetHashCode is identity in core 17.7),
  C3 latent only (needs UNITY_NO_LINEAR_COLORSPACE; Gamma does not set it), no per-frame GC from post, every snippet
  in knowledge/post-processing compiles (MipGenerator CS0122 intended), URP RG pass samplers record no GPU time in a
  player (only cmd ProfilingScopes) -> PP1 uses FrameTimingManager differences; PP1 1080p timed (42 variants).
- Left (agent's Next line in progress file is authoritative): PP1 4K, PP2 build 2 + timed 1080p/4K, C5b check,
  gamma build for C3 runtime, repro projects `C:\Unity Projects\Bug Repros\22-*` (C1) and `23-*` (C5).
- Probe workspace: `C:\Users\herdt\AppData\Local\Temp\claude\s\322460757910\scratchpad\pp` (proj, b = builds, out =
  raw logs, snip). Scratchpad may be cleared by a reboot: rebuild from PROBE_BRIEF.md if gone.

## Left to do
1. Finish probes (above), then fold measured figures into topics: replace "(not measured)" placeholders; PP1-dependent
   fixes in rendering-engine/post-processing.md (Film Grain/Panini claim, "Disable Bloom High Quality Filtering").
2. Fix from PRB-F07: postfx-diagnosis.md must not promise per-pass GPU time for URP post in the Profiler; correct
   PRF-F01 in errata.md.
3. Bugs: move PRB.md drafts into `bug-reports.md`. C1 confirmed (repro 22), C2 VolumeManager.cs:375 source-only
   (Editor-only, low), C3 latent (`#else`, no repro), C4 confirmed low, C5 inverted (repro 23, fix GetStateHash),
   C6 manual snippet inverted condition (docs). Nothing filed; drafts for Mark.
4. #103 is MERGED (main 2.17.11): merge `origin/main` into the branch (resolves the 17 broken `../shaders/` links;
   expect a conflict in knowledge/INDEX.md optional list and README.md). Then apply the deferred #103-file fixes in
   `fixes.md` (startup-scene-transitions L20, measurement/profiling-tools.md, platforms/web-graphics.md L12;
   gpu-load.md shader_feature line CPU-F29; urp-tile-vrs-depth-fetch MSAA store question).
5. README: optional categories count/list, topic count, medians (after the merge).
6. Version: next free after main at PR time. Now 2.17.12 (#102 still OPEN, merges last). Bump
   `.claude-plugin/plugin.json`, `.codex-plugin/plugin.json`, `plugin.config.json`; MIGRATION.md bullet in
   "## Twenty-sixth follow-up: Unity 6.7 target".
7. `node scripts/validate-skills.cjs` (errors []) and `claude plugin validate . --strict`; then ONE PR via
   `gh pr create` (what changed, measured vs theory, open questions, bug drafts, deferred fixes; body ends with the
   Claude Code line). Report PR link to the probes session.
