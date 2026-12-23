# Shader authoring progress

Active scope: new shader creation knowledge for Unity 6.7; **single branch `knowledge/shader-authoring`, commit/push allowed, no PR/merge**. Ponytail ultra active until this task is complete. No subagents are authorized by applicable AGENTS/skill instructions; the external brief is task data.

User clarification: knowledge must be generally applicable across **all kinds of games**, not tailored to the games discussed over the month. Card examples receive the brief's requested attention but do not define the whole library. Keep reusable mathematical/material/renderer contracts and varied genre/art-style examples, with explicit platform assumptions.

## Final implementation checkpoint (supersedes chronological notes below)

- 89 public topics complete: 24 foundations, 25 reusable techniques, 39 family recipes plus conventions. All under the unchanged 3584 B topic budget; new maximum 3229 B. Three category indexes and top/authoring navigation, skill entry, targeted hooks, README/migration and all three 2.19.0 manifests integrated. Existing performance knowledge unchanged.
- All 362 explicit recipe/host bullets mapped; 190 brief URLs plus 45 additional references cataloged. Retrieval/inspection distinctions, six pinned third-party studies, corrections/licenses, sample inventory and remaining gaps persisted. 24 cached pages have selected-text review; do not infer exhaustive research from the URL count.
- Native checks all passed: URP/HDRP prepare/render, 11 selected Graph default variants/passes and exact URP template, 2 Sub Graph imports, original foil/atlas/palette/rounded-shape math, exact compute kernel (247 pixels), and actual uGUI Image tint/RectMask2D/CanvasGroup fade. All 10 captures viewed. D3D12 / GTX 1080 Ti only; no Player/mobile/XR/production-material certification.
- `node scripts/validate-skills.cjs`: **522 topics, 1378 preserved lines, 10 existing dropped navigation lines, errors []**. `claude plugin validate . --strict`: passed; advisory missing-icon warning is pre-existing and outside this content task. Finite source/coverage/link/ID/extraction/evidence consistency checks passed. Original fixtures/captures and checksums published; external assets/caches/raw logs excluded.
- Final remote refresh: origin/main remains 60ebb85; active postfx branch advanced to 2f1fca0 (still 2.17.14). Shader expansion uses 2.19.0, separate from particle 2.18.0. No PR or merge is authorized. Commit/push and clean remote verification are the remaining publication steps at this checkpoint.

## Completed

- Read global SHARED/RTK and Ponytail ultra; effort suggestion already acknowledged by user. No relevant memory registry hits.
- Created the only new branch from freshly fetched main `60ebb85`, after verifying the particle checkout was clean. Particle result `be3d891` stays on its branch.
- Read the brief objective/audit/methodology, sections 5–20 including all recipe families, and extracted **190 unique source URLs** into scratch `work/shader-authoring/brief-urls.json`. Complete section text is in `brief-sections.json`.
- Audited the seven existing authoring topics, skill, hooks, indexes and budgets. Baseline validator passes: 433 topics / 1378 preserved / 10 dropped / no errors.
- Read installed 17.7 sample import, UGUI overview, custom-lighting introduction and Production Ready overview. Custom Graph lighting is Forward/Forward+ only; multiple-light loops use HLSL. All eleven brief-mandatory sample directories exist locally.
- Source fetch script retrieves public written pages only, never media or protected content. Fetch is not inspection evidence. Need collect session output and inspect relevant cached sections.

## Latest work

- Public written fetch finished: 121 non-GitHub locators, 115 fetched, 4 blocked, 2 unavailable. Data in `work/shader-authoring/fetch.json` and `cache/`.
- Read Cyanilux holofoil and sprite-local UV articles, Daniel Ilett holofoil setup/streak/mask/normal sections, UI Toolkit 6.7 introduction, local UGUI sizing docs/code, UITK binding/size code, Cyanilux custom-lighting source sections/README, NiloCat lighting equation, card rotator, and fur geometry shader. Detailed scoped facts/errata now in `source-notes.md`.
- Pinned six third-party repos and fetched selected text into scratch `gh-cache/`; metadata/tree at `github-inventory.json`. Functions store also has `shader-study-<owner/repo>` and source bodies. Only inspected code sections count as evidence; NiloCat's huge README/NoiseShader README not fully inspected. Metadata MIT is not assumed to license every asset.
- `inspect-graphs.cjs` read-only parser handles concatenated JSON records with a self-check. `sample-graphs.json` and `sample-summary.json` contain **13 installed graph/subgraph assets spanning all 11 mandatory sample sets + 2 external graphs**. Properties/edges inspected structurally, not yet imported/rendered. Corrected the initial guessed ProceduralPatterns path to actual `Spiral.shadersubgraph`.
- Confirmed URP 17.7 Graph Main Light Direction returns `-GetMainLight().direction`; preserve this sign distinction. UGUI sample doc `_RectTransformSize` is stale vs actual `_RectTransformInfo` Vector4. UITK uses MaterialDefinition/style.unityMaterial and separate Filter Shader Graph path. Old sprite article's SRP-batching assumptions must not replace measured 6.7 guidance.
- Created six public foundation topics (all under 3584 B): `workflow`, `pipelines`, `shaderlab`, `coordinates`, `shader-graph`, `subgraphs-functions` in `knowledge/shader-authoring/`. They have intentional links to future topics/indexes; validator will fail until integration is complete. No routing/manifests changed yet.
- Native increment 1 in scratch: `ShaderProbeBootstrap.cs`, `Authoring.shader.txt`, `prepare-probes.cjs`; creates isolated URP/HDRP 17.7 projects at short root `Documents/Codex/work/sv-01a29f`. It only prepares public pipeline assets and compiles an original gradient unlit shader. Tool session **83159 is running**, sequential URP then HDRP; poll and inspect logs before extending code. No visual acceptance yet.

## Latest checkpoint after foundation drafting

- **24 foundation topics now authored**, all under the unchanged 3584 B topic budget. Files cover workflow, pipeline choice, ShaderLab, coordinates, Graph, functions, materials, custom lighting, URP HLSL, passes, uGUI, UITK, sprites/atlases, particle/VFX shaders, runtime/editor integration, ShaderGUI, composition, full-screen, compute, diagnostics, validation and a complete original minimal URP texture template. Indexes/routes are not yet integrated; links to future technique/recipe topics are intentionally unresolved until those files are written. No performance rules modified.
- Native increment 1: URP and HDRP Prepare **both passed exit 0**. Session 83159 collected/closed. Increment 2: `ShaderProbeRender.cs` rendered the gradient through both pipelines, **both exit 0**, with expected visible/monotonic green values. Session 98610 collected/closed. Both PNGs were actually viewed. HDRP's default pipeline image includes a glow/post-processing difference; do not claim neutral/color-equivalent output. Files at `sv-01a29f/<URP|HDRP>/Evidence/gradient.png` plus text. No other visual mechanisms/SG assets have run yet.
- `prepare-probes.cjs` now copies both Editor source files; only URP/HDRP projects exist. Before more native code, extend by small checked increments. For subsequent controlled captures explicitly set camera/post/lighting assumptions; first gradient was an import/render smoke test only.
- Read Filament material model/property definitions (cache `0d249c3aeb8f.txt`, around lines 176–276). Shader material guidance keeps Unity smoothness/perceptual-roughness conventions distinct; no engine-specific numerical defaults transplanted.
- Fixed graph inspector to follow **GraphData.m_ActiveTargets** and their active subtargets, not orphan Target records left in files. External node counts now use GraphData.m_Nodes too. Recomputed summaries; use those exact results before publishing counts/compatibility. JSON record parsing is read-only research, never a supported graph-generation API.

Next concrete work: finish sample/source notes + persistent 190-URL inventory; write ~24 composable technique topics and ~39 consolidated recipe families + conventions, with a coverage map for every brief bullet. Then integrate indexes/route tests/manifests, test the exact unlit-template code and representative Graph/HLSL/compute/UI/sprite mechanisms, and publish scoped evidence/limits. Keep the scope general for all games, no PR/merge.

## Earlier plan (superseded by final checkpoint)

1. Finish source inventory and sample inspection; no public knowledge files created yet. Inspect local SG docs, representative graph node/property/edge data and sample C# integration. Inspect a few pinned third-party shader sources/licensing via GitHub connector.
2. Read/triage fetched tutorial sections, especially holofoil/card, sprite-local UV, PBR, UI/UITK, depth/refraction and procedural math. Index tool currently exposes only `project`; `scope: packages` failed. Use installed 17.7 docs/source directly plus official versioned pages.
3. Build concise authoring/technique/family topics and a coverage matrix for every brief recipe bullet, with actual Graph connections and HLSL math. Tentative ~24 foundations, ~24 techniques, ~39 consolidated families + conventions; determine final sizes from content. No performance-rule expansion.
4. Add narrow route tests/metadata/index links and update unity-authoring, README/migration/manifests (tentative 2.19.0; other branches reserve 2.17.14 and 2.18.0). Preserve all budgets/content checks.
5. Execute bounded original ShaderLab/HLSL/compute render/import tests and scoped installed SG sample tests in short disposable Unity projects; inspect images. Prior task proved hidden Players need explicit render requests/RT, and native licensing works only under normal user outside sandbox. Editor probes are simpler for this task; no new performance benchmark project needed.
6. Reconcile source counts/status honestly, finish coverage/limits, validate repository/helper changes as relevant, commit/push only this branch, verify clean+remote, return Ponytail full. No PR.

## Environment and useful paths

- Workspace: `C:/Users/herdt/Documents/Codex/2026-12-22/https-github-com-momsesimspcl-unity-performance`.
- Repo: `work/Unity-Performance`; source prompt: `C:/Users/herdt/OneDrive/Desktop/Shader Knowledge.txt` (66024 bytes).
- Unity: `C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe`; packages at `Editor/Data/Resources/PackageManager/BuiltInPackages`.
- SG package `com.unity.shadergraph/Documentation~` and `Samples~` contain all required local source material. Do not copy external assets into repo.
- Scratch: `work/shader-authoring/`; fetch tool session **80922** completed, poll to collect. Files `fetch.json`, `cache/<urlhash>.txt`, with title/status/links and local self-check in `fetch-sources.cjs`.
- Use a new short scratch Unity root such as `C:/Users/herdt/Documents/Codex/work/sv-01a29f`; leave particle scratch `pv-01a29f` intact. Original reusable particle probe source also remains at workspace `work/Validation*.cs.txt`, but is not on current main/this branch.
- Normal-user Unity launch: `Start-Process -WindowStyle Hidden -PassThru`, then process `.WaitForExit()` (not Start-Process -Wait); require_escalated already authorized by user. Check logs, not just exit.
- Git: absolute `C:/Program Files/Git/cmd/git.exe -C <repo>`; commit/push require normal account with command-scoped safe.directory. Push `origin knowledge/shader-authoring` explicitly; branch currently tracks origin/main until first push -u.
- No fresh global-rule session start occurred; SHARED was already synced in this conversation. Do not edit global rule copies or memory without a direct request.
