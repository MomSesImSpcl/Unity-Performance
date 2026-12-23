# Handoff: post-processing knowledge (stopped 2026-12-23 02:50Z)

Branch `claude/postfx-knowledge-92874d` (one branch, pushed), worktree
`C:\Unity Projects\Unity-Performance\.claude\worktrees\postfx-knowledge-92874d`, cut from main 6c4b177.
Last commit: see `git log -1` (this file's commit; probe results d8c9cc7). Task file: `C:\Users\herdt\OneDrive\Desktop\Post Processing Optimization.txt`.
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

## Probes (PP1-PP3, `PROBE_BRIEF.md`, results `findings/PRB.md` PRB-F01..F09, commit d8c9cc7)
Rig: GTX 1080 Ti (driver 576.40), i7-5930K, D3D12, 6000.7.1f1, URP 17.7.0, IL2CPP Development, 1920x1080 window,
4K = Render Scale 2. Slot released 02:37Z, no locks, no processes left.
- Done: C1 confirmed (template Dispose NRE at player quit); C4 confirmed small (Kawase Scatter 0.998/0.999 jump);
  C5 inverted (Bokeh kernel key is GetHashCode = identity in core 17.7, so blade changes never apply; image proof
  inconclusive: DoF on/off captures identical); C3 compile fails only with UNITY_NO_LINEAR_COLORSPACE (Gamma does not
  set it); GC 0 B/frame from post; every snippet in knowledge/post-processing compiles (MipGenerator CS0122 intended);
  URP RG pass samplers record no GPU time in a player (PRB-F07).
- PP1 (PRB-F08): FrameTimingManager A/B, interleaved in one process, 1080p 41 variants, 4K 27. Vs Tonemapping only,
  1080p / 4K ms: TAA +0.43/+1.20, Full Screen Pass "Everything" +0.42/+1.08, Bokeh DoF +0.31/+0.78, SMAA High
  +0.18/+0.41, FXAA +0.09/+0.53. Scene CPU-bound (GPU ~35% busy, not at full clock): costs read high vs a loaded GPU.
- Left: the progress file `C:\Users\herdt\AppData\Local\Temp\claude\s\570657354667\scratchpad\progress\postfx-PP.md`
  has the exact Next line: PP2 timed (build `b\il2cpp2` reusable) 1080p/4K; PP1 1440p; STP (PRB-F09: harness must use
  `UniversalRenderPipeline.SetUpscaler("unity.stp")`, rebuild); DoF-visible check; gamma build for C3 runtime; verify
  repro scaffolds `r22` (C1), `r23` (C5) and copy to `C:\Unity Projects\Bug Repros\22-urp-post-template-dispose-nre`
  and `23-urp-bokeh-blade-change-ignored`; PP3 items 4 and 7 need an interactive Render Graph Viewer.
- Probe workspace `C:\Users\herdt\AppData\Local\Temp\claude\s\322460757910\scratchpad\pp` (proj, b, out, snip, r22,
  r23). A reboot may clear it: rebuild from PROBE_BRIEF.md if gone.
- Rule break reported by the agent: 00:33-00:35Z disk-wide grep during V47's timed block (IO + 1 core).

## Left to do
1. Finish probes (above), then fold measured figures into topics: replace "(not measured)" placeholders; PP1-dependent
   fixes in rendering-engine/post-processing.md (Film Grain/Panini claim, "Disable Bloom High Quality Filtering").
2. Topic fixes from probes: postfx-diagnosis.md L7 (PRB-F07: no per-pass GPU time for URP post markers in a player;
   correct PRF-F01 in errata.md); color-grading-tonemapping.md L9 (HDR grading measured 0.07 ms cheaper than LDR
   at 1080p with ACES, PRB-F08); fold PRB-F08 costs into the effect topics with rig, resolution, CPU-bound caveat.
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
