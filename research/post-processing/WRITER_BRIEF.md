# Brief for post-processing topic writers

You turn research findings into knowledge topics in `knowledge/post-processing/` (a new on-demand category
for Unity 6.7, Mark's decision 2026-12-22). You write only the files your prompt names; the coordinator writes
the INDEX, routing, fixes to existing topics, version and MIGRATION.

## Read first

1. `research/post-processing/README.md` (evidence levels), `PROGRESS.md` (decisions), `audit.md` (what exists:
   link it instead of repeating), `open-questions.md`.
2. The findings files your prompt names, in full. Only findings go into topics: no claims of your own. A claim a
   finding marks as an open question or a possible bug stays out (or is stated as unverified with its condition).
3. House style: `knowledge/rendering-engine/urp-ao-ssr.md` and, on the shader branch,
   `git show origin/shader-gpu-knowledge:knowledge/shaders/gpu-tile-based.md`.
4. The shader topics your area touches (`git show origin/shader-gpu-knowledge:knowledge/shaders/<file>`): link
   them, never repeat their rules (texture sampling, Gather, mips, compute dispatch, groupshared, wave ops,
   precision, approximations, tile passes, framebuffer fetch, memoryless, MSAA resolve, verification).

## Topic rules

- At most 3,584 bytes per file (UTF-8, check with `(Get-Item f).Length` or `wc -c`); aim for 3,000-3,500. One
  area per file. English, short sentences, no filler.
- Shape: `# <Title>`, one line `Open when: ...`, one line of links to related topics (relative paths such as
  `../rendering-engine/post-processing.md` or `../shaders/texture-sampling.md`; the shader links resolve once
  PR #103 merges, which the coordinator handles), then bullets with a bold lead phrase, then `Sources:` with
  URLs (6000.7 manual, vendor docs, papers) and Unity source as
  `com.unity.render-pipelines.universal@17.7.0 Shaders/PostProcessing/UberPost.shader` (never a local path).
- Every optimization bullet states the bottleneck it addresses, when it helps, when it hurts or what it costs in
  image quality, and how to verify it, in as few words as that takes. No absolute rankings or universal claims
  ("always faster", "best", "compute beats fragment", "fewer taps always faster"). Effect choices are stated as
  conditions.
- Tags: `[HARD RULE]` only for correctness requirements (undefined reads, a broken temporal history, missing
  fallbacks); `[DEFAULT]` for a generally applicable default; target tags `[URP]`, `[HDRP]`, `[Built-in]`,
  `[mobile]`, `[tile-based]`, `[XR]`, `[D3D12]` where a rule applies to one target only.
- Say for each technique whether Unity 6.7 ships it (exact setting, API, keyword, shader) or needs a custom
  implementation.
- Figures: only with source, hardware, API, resolution and versions named; theoretical traffic and tap counts are
  labelled theory. Probe results (findings/PRB.md) may not exist yet: write "(not measured)" where a cost depends
  on hardware; the coordinator folds measurements in later.
- Tiny original HLSL or C# only (a few lines, compilable in Unity 6.7 URP: `TEXTURE2D_X`, `SAMPLE_TEXTURE2D_X_LOD`,
  `sampler_LinearClamp`, Render Graph API names as in 17.7); no copied code from any source.
- Do not edit existing knowledge files. A wrong existing line goes into your report as a fix candidate.
- Write for any Unity project: no project-specific content, no local paths, no personal data.

## Finish

Check every file's size and that every relative link resolves (shader links: the file exists on
origin/shader-gpu-knowledge). Commit only your files:
`git add <files> && git commit -q -m "docs(postfx): <what>" -- <files>` (on an `index.lock` error wait 5 s and
retry up to 5 times; never push, stash or switch branches; others work in the same worktree). Report in at most
200 words: files with byte sizes, fix candidates for existing files, findings left out and why, HLSL snippets
that need a compile check, and your commit hash.
