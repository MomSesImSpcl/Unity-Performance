# Handoff: post-processing knowledge

Branch `claude/postfx-knowledge-92874d`, one branch, one PR, never merged by an agent. Version 2.17.14 (main was at
2.17.13). Rules: `PROGRESS.md`, Decisions.

## Done

- Research: findings per domain in `findings/`, `sources.md`, `errata.md`, `fixes.md` (state per line),
  `open-questions.md`.
- Knowledge: `knowledge/post-processing/` (INDEX and 20 topics, each at most 3,584 B), one line in `knowledge/INDEX.md`,
  a prompt route in `hooks/authoring-areas.cjs`, four route checks in `scripts/validate-skills.cjs`. Existing topics
  corrected from the URP and core 17.7.0 source.
- Probes PP1 to PP3 (`PROBE_BRIEF.md`), results in `findings/PRB.md`. Rig: GTX 1080 Ti, i7-5930K, Windows 10, D3D12, Unity
  6000.7.1f1, URP 17.7.0. The scene was CPU-bound, so GPU costs read high; every figure in a topic says so.
- Bugs: `bug-reports.md`, drafts C1 to C6, nothing filed. Repro projects `Bug Repros/22-urp-post-template-dispose-nre` (C1)
  and `Bug Repros/23-urp-bokeh-blade-change-ignored` (C5), both run from a fresh project.

## Open

- C2 needs an interactive Editor and is source-read only; C3 and C4 have no isolated repro project. Nothing is filed.
- STP to a 4K output: the probe window was 1920x1080, and Render Scale above 1 switches the upscaler off (PRB-F14).
- Other vendors, Vulkan, Metal and tile-based GPUs: nothing measured. That includes the bandwidth of StoreAndResolve with
  MSAA (only the store actions were seen, PRB-F13).
- Triangle vs quad for many small passes (bloom pyramid): not measured (PRB-F15).
- Why URP's post passes record no GPU marker time in a player (PRB-F07): by design or a 17.7 bug.
- Research questions without a probe: `open-questions.md`.

## How to repeat a probe

- Players, scripts and raw logs are in the session scratchpad (`<session scratchpad>/pp`), which a reboot may clear. Then
  rebuild the harness from `PROBE_BRIEF.md`.
- Timing: FrameTimingManager, variant and baseline alternate inside one process (at least 5 pairs of 300 frames). URP's
  own post passes record no GPU marker time in a player (PRB-F07), so costs are differences of whole-frame GPU time.
- Render graph facts need no Viewer window: start `RenderGraphEditorLocalDebugSession` through
  `RenderGraphDebugSessionManager.BeginSession`, render the camera, write `RenderGraph.DebugData` as JSON (batch mode
  with a graphics device).
