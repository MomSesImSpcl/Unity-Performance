# Brief for shader topic writers

You turn research findings into knowledge topics in `knowledge/shaders/` (a new optional category for
Unity 6.7). You write only the files your prompt names; the coordinator writes the INDEX, routing,
version and MIGRATION.

## Read first

1. `research/shaders/README.md` (evidence levels), `research/shaders/PROGRESS.md` (decisions),
   `research/shaders/audit.md` (section 3: existing lines to link instead of repeating; section 4: problem
   lines), `research/shaders/open-questions.md`.
2. The findings files your prompt names, in full. Only findings go into topics: no claims of your own.
3. One existing topic for the house style, e.g. `knowledge/rendering-engine/shader-build-settings.md`.

## Topic rules

- At most 3,584 bytes per file (`wc -c`); split a topic in two rather than exceed it. One technique area
  per file. English, short sentences, no filler.
- Shape: `# <Title>`, one line `Open when: ...`, one line of links to the related existing topics (relative
  paths such as `../rendering-engine/shader-build-settings.md`; never repeat what they already say), then
  bullets with a bold lead phrase, then `Sources:` with URLs (6000.7 manual, vendor docs, specs) and Unity
  source as `com.unity.render-pipelines.core@17.7.0 ShaderLibrary/Common.hlsl` (never a local path).
- Every optimization bullet states the bottleneck it addresses, when it helps, when it is
  counterproductive, and how to verify it, in as few words as that takes. No absolute rankings or
  universal rules ("always faster", "biggest", "number-one", "prefer X" with no condition). The task's
  banned universal claims (FP16 always faster, branchless always faster, higher occupancy always better,
  unrolling always helps, bigger thread groups better, transcendentals prohibitive, groupshared always
  faster, compute beats fragment, math beats textures, variants beat branches, vectors map to vector
  instructions, wave ops portable, fewer instructions means faster) must not appear in any form.
- Tags: `[HARD RULE]` only for correctness requirements whose violation is inherently wrong (races,
  undefined reads, missing fallbacks for optional features, layout mismatches); `[DEFAULT]` for a
  generally applicable default; platform or API tags such as `[mobile]`, `[D3D12]`, `[tile-based]` where a
  rule applies to one target only.
- Unity 6.7 facts use exact names: pragmas, keywords (`UNITY_DEVICE_SUPPORTS_NATIVE_16BIT`), macros,
  APIs, settings paths. A feature HLSL, DXC or one GPU has is described as Unity-usable only if a finding
  shows Unity 6.7 exposes it; otherwise say it is unavailable or keep only the principle.
- Figures: only with the source, GPU, API and conditions named; otherwise state the direction (better or
  worse, under which condition) without a number. Vendor statements are attributed ("AMD's RDNA guide").
  Figures that reached a findings file through a summarizing web fetch (DSK, MOB) are not used unless the
  findings line quotes the source exactly; when in doubt, leave the number out.
- Tiny original HLSL only (a few lines); no copied code from any source.
- Do not edit existing knowledge files. Where an existing line is wrong, add it to your report as a fix
  candidate; do not repeat it in the new topic.
- Write for any Unity project and any user: no project-specific content, no local paths, no personal data.

## Finish

Check every file's size and that every relative link resolves. Commit only your files:
`git add <files> && git commit -q -m "docs(shaders): <what>" -- <files>` (on an `index.lock` error wait 5 s
and retry up to 5 times; never push, stash or switch branches; others work in the same worktree). Report
in at most 200 words: files with byte sizes, fix candidates for existing files, findings you left out and
why, and your commit hash.
