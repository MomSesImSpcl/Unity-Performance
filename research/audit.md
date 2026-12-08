# Repo audit

Read-only audit of `knowledge/`, `rules/`, skills, hooks and validation at `3a16532`, 2026-12-08. Generated from the audit workflow; issues are the auditors' claims, not yet verified.

## Infrastructure

### validation
- Ran `node scripts/validate-skills.cjs` from C:/Unity Projects/Unity-Performance: exit 0, output {topics: 296, preservedLines: 1381, droppedNavigationLines: 10, errors: []}. The untracked research/ folder was already present during this run.
- Script: C:/Unity Projects/Unity-Performance/scripts/validate-skills.cjs (348 lines). It collects errors, runs async helper-index check, then report() prints JSON and sets exitCode 1 on any error. CI (.github/workflows/validate.yml, node 20) runs it on every PR and on push to main, then npm ci + build + `git diff --exit-code -- ../../dist` + npm test in tools/helper-index.
- Budget check is `size > max` in bytes, so a file exactly at the budget passes. A missing file is an error.
- SKILL.md (every folder in skills/): frontmatter must match /^---\r?\nname: ([a-z0-9-]+)\r?\ndescription: (.+)\r?\n---/ exactly: name first, then description, no other keys. Name must equal the folder name. Description must be <=1024 chars. Budget 4096 B. Current sizes: code-standards 3429, csharp-zero-gc 2050, unity-authoring 2379, unity-performance 2499. Description chars: 634, 441, 721, 615. Any non-folder entry in skills/ would crash the readFileSync.
- Two-level index: every directory in knowledge/ must have INDEX.md (else `<cat>: missing INDEX.md`). The top knowledge/INDEX.md must link exactly `<cat>/INDEX.md`. Every file in a category folder except INDEX.md must appear as a link target (bare file name, compared after stripping #anchor) in that category's INDEX.md. Link regex is /\[[^\]]*\]\(([^)]+)\)/g; external URLs are skipped.
- Topic budget: 3584 B for every file in a category folder, except knowledge/workflows/ (no topic budget; code-review.md is 18060 B). Category INDEX.md budget: 2560 B, workflows/INDEX.md 6144 B. Top knowledge/INDEX.md: 3072 B (comment: owner decision). rules/unity-csharp-core.md: 3584 B.
- Current headroom: top INDEX 2559/3072 (513 B left); core rules 3578/3584 (6 B left). Category indexes nearly full: rendering-engine 2555/2560 (5 B), packages 2549 (11 B), design 2540 (20 B), authoring 2421, csharp-rules 2400, measurement 2213. workflows index 1042/6144. Largest topics: authoring/post-processing-grading.md 3584 (exactly at budget), authoring/editor-tooling.md 3582, platforms/android-runtime.md 3581.
- Local links: the docs set is walk('skills') + walk('knowledge') + walk('rules') + README.md + MIGRATION.md, .md files only. Every relative link target must exist, resolved from the file's folder (`<file>: broken link <t>`). templates/ files must contain no Markdown links at all, because they are copied into projects.
- Content preservation: see contentPreservation.
- Package catalog: every file in knowledge/packages/ except INDEX.md and replacements.md. Each line starting with '- ' must match /^- \[`(com\.unity\.[\w.-]+)`\]\((https?:\/\/[^)]+)\): (.+)$/, the description must not contain TODO, and a package may appear only once across all files. Currently 167 lines in 15 group files.
- Manifests: plugin.config.json, .claude-plugin/plugin.json, .codex-plugin/plugin.json and .claude-plugin/marketplace.json must parse. name, version and description, where present, must equal plugin.config.json (marketplace plugins[0] has no version). Current version 2.15.1.
- Hook cs-review.cjs: the first .cs edit of a session must include 'documentation rules'. The second must be shorter. README.md must get no output. Every *.md path named in the message must exist. Package-first: no step without unity-perf.json, with enabled:false, with mode disabled, or with invalid JSON. Maintainer mode must name 'com.example.utilities (repo example/Utilities)' and include '--auto' and 'never change the repository rules'. Legacy enabled:true must give 'mode contributor' and 'ask the user which package'.
- project-config readPromotion: user plugin-option defaults (CLAUDE_PLUGIN_OPTION_PROMOTION_*) and project overrides are merged field by field, project fields winning. hooks/project-config.cjs and hooks/package-overrides.cjs may only use fs.readFileSync. No hook may pass OVERRIDES_FILE/package-overrides to a write, append, rename, unlink, rm, mkdir or copy call.
- session-start.cjs: silent outside a Unity project. In a Unity project the message must contain find_helper and no package text when package-first is off, and every *.md it names must exist. It must also report the setup suggestion for a missing package, 'not as a git submodule' for a manifest dependency, nothing for a clean submodule, 'uncommitted changes', file: copy outside git, and 'Package checkout External'.
- Helper index: copies tools/helper-index/test/fixtures/Project, then refreshIndex and saveIndex via dist/helper-index.cjs. A near-copy helper must produce 'Probable duplicate helper: Copy.SqrDistanceBetween'. Every ${CLAUDE_PLUGIN_ROOT} arg of an mcpServers entry in .claude-plugin/plugin.json must exist (dist/helper-index.cjs).
- Routing (prompt-route.cjs): an animation prompt must name animation-animator-setup.md and no shaders-. A repeated area in the same session gives nothing. 'Fix the null reference in Checkout.cs' gives nothing. A quest prompt must not open platforms/xr. 'Add footstep sounds' must open audio-profiler-memory.md. A Guid prompt must open library-selection-more.md.
- Routing (asset-route.cjs): a .vfx edit must open vfx-authoring.md, and a .cs edit gives nothing. Every file in every AREAS entry must exist via topicPath. Feature hint: 'Add a crafting system' must name packages/INDEX.md. Overrides are named only when .unity-perf/package-overrides.md exists. A row with a docs link is named with its link; a row without one is flagged.
- Temp files are cleaned up: per-session marker files and mkdtemp projects in os.tmpdir().
- No required-headers check exists. The validator does not check H1/H2 headings, [HARD RULE]/[DEFAULT] tags, or the `paths:` frontmatter of the rules file. It reads only skill frontmatter.

### contentPreservation
- File: C:/Unity Projects/Unity-Performance/evals/content-preservation.json (1651 lines). Keys: source ('git 6ceee6d'), canonical (a description string), files, optional, dropped.
- files: 37 pre-split source paths (old skills/*/references/*.md) mapped to arrays of 16-hex hashes, 1333 hashes in total. Three sources have 0 hashes: sibling-routing.md, tencent-optimization-playbook.md, wetest-bugly-fieldops.md. The source path is only a label used in the error message; the hash may live in any doc.
- optional: other-languages has 48 hashes (folder exists, so they are checked) and tencent-ecosystem has 125 (folder deleted, so they are skipped). 1333 + 48 = 1381 = preservedLines.
- dropped: 10 entries {file, line?, hash, text, reason?}: 4 sibling-routing lines, 5 'Go deeper' lines from unity-write-rules.md, and 1 device-acceptance Tencent link line (reason 'tencent-ecosystem removed'). The validator only reports dropped.length and never checks it. MIGRATION.md says 'Nine' because the tenth was added later.
- Mechanics: canon(l) = l.trimEnd().replace(/\]\([^)]*\)/g, ']()'). It trims trailing whitespace, including \r from CRLF, and empties every link target. hash = sha256(canon).hex.slice(0,16). `present` is the set of hashes of every non-empty canonical line of every .md file in skills/, knowledge/, rules/, plus README.md and MIGRATION.md. Each recorded hash must be in `present`, otherwise `<source>: a line (hash X) is missing from the docs`.
- This is a global, whole-line, order-free check. You may move a line to any file in that docs set: another topic, a new category folder, or README/MIGRATION. Duplicating a line is fine. Changing only a link target is fine. Adding new lines needs no record change, because new content is not recorded.
- These changes break it: rewording, splitting or joining a line, changing a list-marker prefix or leading indentation (leading whitespace is not trimmed), or moving a line outside the walked set (research/, templates/, evals/, tools/, or any non-.md file).
- Intentional rewording: replace the old hash in place with the new line's hash in the same PR, as f37a124 and e3558a5 did. Compute it with `node -e "const c=require('crypto');const l=process.argv[1].trimEnd().replace(/\]\([^)]*\)/g,']()');console.log(c.createHash('sha256').update(l).digest('hex').slice(0,16))" "<line>"`. README Development section: 'If you change a rule's wording on purpose, the check names the file; update the record in the same change.'
- Deleting a whole optional category: the record.optional entry is skipped automatically once the folder is gone. This works only for other-languages; tencent-ecosystem is already gone. A new optional category whose lines are already recorded would need its hashes moved from files into optional.<cat>; a brand-new category has no recorded lines, so this does not apply.

### routing
- hooks/hooks.json: SessionStart runs session-start.cjs. PostToolUse with matcher Edit|Write|MultiEdit runs cs-review.cjs, doc-review.cjs and asset-route.cjs. UserPromptSubmit runs prompt-route.cjs. All run as `node "${CLAUDE_PLUGIN_ROOT}/hooks/<x>.cjs"`.
- session-start.cjs: in a Unity project only, via dist/helper-index.cjs findUnityRoot. It says to search with find_helper before grep and names knowledge/design/reuse-and-extensions.md. When package-first is enabled it adds promotionHint, and when a package is set it adds packageStatus (not installed / not a submodule / uncommitted / ahead or behind origin/main, git with a 3 s timeout). It is read-only.
- cs-review.cjs: only files ending in .cs. It first runs findDuplicates via dist/helper-index.cjs checkEdit (updates Library/UnityPerfIndex/index.json if one exists; at most 3 duplicates). The first edit of a session (marker os.tmpdir()/unity-perf-cs-review-<session>, created with flag 'wx') gets a long message naming rules/unity-csharp-core.md, knowledge/compiler-runtime/optimization-ladder.md (L0-L4 for hot code, L5 only as allowed), knowledge/INDEX.md and knowledge/design/reuse-and-extensions.md. It names these categories for hot-path topics: gc-allocation, zero-gc, memory-layout, compiler-runtime, span-simd-concurrency, jobs-burst-dots. It names areas in prose (ScriptableObjects, serialization, networking, uGUI/UI Toolkit, animation, physics, rendering, lighting, VFX, 2D, audio, platforms...). It ends with package suggestions only after a yes, no profiling unless asked, the helper search order, the optional promotionHint, and a suggestion (not a start) of /unity-perf:unity-performance or /unity-perf:csharp-zero-gc. Later edits get a one-line reminder. README says the full message is about 2.6 KB and the reminder about 0.25 KB.
- doc-review.cjs: covers source extensions .js .cjs .mjs .jsx .ts .tsx .jslib .py .c .h .cc .cpp .hpp .go .java .kt .lua .ps1 .psm1 .sh .bash .hlsl .cginc .shader .compute .glsl. It skips dist/, node_modules/ and *.min.js. It points to knowledge/design/documentation-all-languages.md, in full once per session (marker unity-perf-doc-review-<session>) and as a reminder afterwards. It does not cover .md or .cs.
- prompt-route.cjs: tests every AREAS[].words regex against the prompt. Unannounced matches (marker os.tmpdir()/unity-perf-authoring-<session>, one area name per line) produce a message listing topic paths plus the project's package overrides for those areas' packages. featureHint fires on NEW_FEATURE /\b(add|implement|build|create|make|write|set up)\b[^.?!]{0,60}\b(system|feature|manager|tool|mechanic|support|module|service|pipeline)s?\b/i, once per session (pseudo-area 'package catalog'), and points to knowledge/packages/INDEX.md plus the overrides.
- asset-route.cjs: path.extname of the edited file, lower-cased; .cs is skipped. Matches AREAS[].ext, once per area per session, with the same message().
- authoring-areas.cjs AREAS: 91 entries {name, files, packages?, words, ext}. topicPath(root, f): a bare file name maps to knowledge/authoring/<f>; a name containing '/' maps to knowledge/<f>. areaPackages adds every com.unity.* named in the topic files.
- Area groups, part 1: authoring-only areas (bare names): animation import, Animator, Rigging/Timeline, Cinemachine, Shader Graph, shader recipes, water, URP renderer features, decals/materials, lighting setup, probes, post-processing, camera stacking, VFX authoring, VFX gameplay, level design, level tools, NPC navigation, Input System, game feel, inspectors, editor windows, asset pipeline, Build Profiles, editor productivity, debugging/testing, light baking, VFX Graph techniques, ray-march.
- Area groups, part 2: folder-qualified routes go into 2d/, platforms/ (xr-*, android-runtime, mobile-build-size, web-*), lighting/, vfx/, animation/, physics/, audio/, rendering-engine/ (lod, urp-settings, tile-vrs, draw-call, gpu-resident-drawer, mesh-compression, render-bottleneck, baked-occlusion, render-graph, urp-quality, overdraw, geometry-density, shader-graph-compile-log), measurement/, ui/, networking/, jobs-burst-dots/, memory-layout/, csharp-rules/, design/clean-code-habits.md, zero-gc/library-selection-more.md, and 13 packages/<group>.md catalog areas.
- Asset extensions routed: .fbx .anim .controller .overridecontroller .mask .playable .signal .shadergraph .shadersubgraph .shader .hlsl .cginc .mat .lighting .rendertexture .vfx .vfxoperator .vfxblock .spriteatlas .spriteatlasv2 .psb .aseprite .ase .terrainlayer .brush .inputactions .preset .physicmaterial .physicsmaterial2d .wav .ogg .mp3 .aif .aiff .mixer .uxml .uss .tss .pcache .vf .compute .editorconfig. Note that .shader, .hlsl, .cginc and .compute also trigger doc-review.
- package-overrides.cjs: reads <cwd>/.unity-perf/package-overrides.md, a table with columns name|use|docs; HTML comments are stripped. It is read-only. Each row's pkg is a com.unity.* match or null.
- project-config.cjs: reads <cwd>/unity-perf.json `promotion` merged over the CLAUDE_PLUGIN_OPTION_PROMOTION_{MODE,ENABLED,PACKAGE,REPO} defaults. MODES are disabled, local, contributor, maintainer. Legacy enabled true maps to contributor, false to disabled. It is read-only.
- Knowledge paths referenced from code: cs-review.cjs (rules/unity-csharp-core.md, knowledge/INDEX.md, compiler-runtime/optimization-ladder.md, design/reuse-and-extensions.md, and the six hot-path category names as prose); session-start.cjs (design/reuse-and-extensions.md); doc-review.cjs (design/documentation-all-languages.md); authoring-areas.cjs (AREAS files across authoring plus 18 categories, and packages/INDEX.md in featureHint).
- Validator special cases by name: 'workflows' (budgets), 'packages' (catalog format; INDEX.md and replacements.md excluded), record.optional keys (other-languages, tencent-ecosystem). tools/helper-index/src never references knowledge/.

### ladder
- File: C:/Unity Projects/Unity-Performance/knowledge/compiler-runtime/optimization-ladder.md (2004 B, title '## The C# extreme-optimization ladder and runtime guardrails'). It is listed in compiler-runtime/INDEX.md and linked from skills/code-standards/SKILL.md and named in hooks/cs-review.cjs. rules/unity-csharp-core.md refers to it by name only, without a link.
- L0 Algorithms: complexity, precomputation, result caching, incremental updates. Typical gain 10-1000x. Fallback: algorithms anti-patterns A1-A6 and A7-A12.
- L1 Allocation: zero GC (pooling, Span, stackalloc, struct). Eliminates GC spikes, 2-10x. Fallback: csharp-zero-gc for the engineering plan.
- L2 Layout: cache friendliness (SoA, struct field ordering, sequential access, false-sharing elimination). 2-20x. Fallback: memory-layout/INDEX.md.
- L3 Compiler: inlining, devirtualization, bounds-check elimination, branch elimination, IL2CPP check stripping. 1.2-3x. Fallback: compiler-runtime/INDEX.md.
- L4 Vectorization: SIMD (Burst and Unity.Mathematics preferred), parallelism. 4-16x. Fallback: span-simd-concurrency/INDEX.md.
- L5 unsafe: pointers, fixed buffers, bypassing safety checks. 1.1-2x. Fallback: unsafe.md ('the last resort').
- Rules in the file: the ladder only decides which layer to squeeze first; frontier techniques are allowed if they pass the evidence and order-of-magnitude checks. Work the layers in order: L4 with L2 undone is wasted. Caching and skip optimizations need two follow-ups: diff the changed frames, and either prove the no-interference assumption by auditing the full call surface or provide an explicit invalidation API. Benchmarking: measurement/benchmarkdotnet.md.
- Hook and core-rule usage: hot code applies every fitting layer L0-L4 while writing; L5 only as unsafe.md allows; no profiling or benchmarks unless asked. The old reference runtime-ladder.md had 22 preserved hashes in the record.

### addingCategory
- 1. Create knowledge/<cat>/INDEX.md (<=2560 B) that links every file in the folder by bare file name. Each topic must be <=3584 B. The validator fails `<cat>: missing INDEX.md` or `missing link to <file>` otherwise. No validator code change is needed: a new folder gets the standard budgets automatically.
- 2. Add the line `- [<cat>](<cat>/INDEX.md): ...` to knowledge/INDEX.md (<=3072 B, currently 2559, 513 B headroom). Put it in the main list or under 'Optional, only when the task is about them'.
- 3. README.md Layout code block: update the count '19 categories + 5 optional'. If optional, also update the Optional content paragraph ('Five categories serve only some projects or tasks: 2d, platforms, other-languages, authoring and packages'). If it is a special folder, consider a Layout line like those for workflows, authoring, guides and packages.
- 4. MIGRATION.md: add a new top section, '## Twenty-third follow-up: ...' (the latest is 'Twenty-second follow-up: package-first development'), listing new or moved files.
- 5. Bump the version in plugin.config.json, .claude-plugin/plugin.json and .codex-plugin/plugin.json together; they must match (2.15.1 now). Past content PRs bumped it. marketplace.json plugins[0] has no version; keep its description in sync if the description changes.
- 6. Routing, optional: add an AREAS entry in hooks/authoring-areas.cjs with files as '<cat>/<topic>.md' (folder-qualified, or it resolves into authoring/), words regex and ext. The validator checks every AREAS file exists. Optionally add a validator routing case in scripts/validate-skills.cjs, near lines 299-307.
- 7. If the category is a hot-path performance category, update the category list inside the hooks/cs-review.cjs message ('gc-allocation, zero-gc, memory-layout, compiler-runtime, span-simd-concurrency and jobs-burst-dots'). If it is a code-touched area, update the area list in the same message.
- 8. Skills: add a link in the relevant skills/*/SKILL.md only if that skill should route to it directly (code-standards already links csharp-rules, algorithms, design, other-languages, the workflows and the ladder). Budget 4096 B; code-standards has 667 B left. The default route is SKILL to knowledge/INDEX.md, so a top-index link is enough.
- 9. If the topics move recorded lines, keep them verbatim inside knowledge/; preservation is global, so no record edit is needed. If the new category is optional and holds recorded lines, move those hashes into record.optional.<cat>.
- 10. rules/unity-csharp-core.md only if a core write rule changes. It has 6 B headroom (3578/3584), so any addition requires condensing elsewhere.
- Adding one topic to an existing category: the file (<=3584 B) plus a link line in that category's INDEX.md. rendering-engine (5 B left), packages (11 B) and design (20 B) indexes are effectively full: shorten existing lines or split the category. packages/ topic files must also follow the catalog line format for every '- ' line.
- Run `node scripts/validate-skills.cjs` (exit 0) and `claude plugin validate . --strict` (README Development section).

### nonKnowledgeDirSafe
Yes, it is safe for validation and hooks. Evidence: research/ already exists, untracked, in the working tree (HANDOFF.md, README.md, TASK.md, sources.md, batch-workflow.js), and the validator run with it present returned exit 0 and errors []. The validator only walks skills/, knowledge/, rules/ (plus README.md and MIGRATION.md) for links and preservation, templates/ for the no-links rule, and the category folders under knowledge/ for indexes and budgets (validate-skills.cjs lines 47, 61, 79, 81). A top-level research/ is never read: no index requirement, no size budget, no link check. Hooks: cs-review fires only on .cs; doc-review covers code extensions only, and .md is not among them; asset-route matches only AREAS ext lists, which contain no .md; prompt-route matches prompt text, not paths; session-start reads no docs. No hook or skill references research/, so nothing loads it into context. Caveats: (a) lines in research/ do not count as 'present' for content preservation, so moving recorded lines there would fail the check; (b) broken links in research/*.md are not caught; (c) editing research/batch-workflow.js in a session with the plugin enabled triggers the doc-review reminder (.js is covered), but that is advisory only; (d) the plugin installs the whole repo (marketplace source './'), so a committed research/ ships to users as dead weight, though it is not loaded.

### coreRules
- File: C:/Unity Projects/Unity-Performance/rules/unity-csharp-core.md. 3578 B against a 3584 B budget (6 B headroom), 21 lines, frontmatter `paths: ["**/*.cs"]`. Project conventions win over [DEFAULT]; a [HARD RULE] violation fails review. It has 9 HARD RULE bullets and 2 DEFAULT bullets.
- Hot path definition: every frame or high frequency, meaning Update/LateUpdate/FixedUpdate, coroutine loops, combat, UI refresh, network send/receive, spawn peaks, and any path every interaction goes through.
- HARD: hot-path code states its complexity, the upper bound of N, and its allocation profile (0 B/frame, or what allocates and when).
- HARD: think complexity x call frequency x max N. No hidden O(N) in loops (List.Contains, Remove(item), IndexOf). Hoist invariants; cache plus a dirty flag across frames.
- HARD: on hot paths, apply every fitting ladder layer L0-L4 while writing; L5 unsafe only as its topic allows. Suggest helpful packages or plugins with why; add only on a yes. No profiling, benchmarks or reviews unless asked.
- HARD: 0 B/frame on hot paths. No string concatenation, interpolation or string.Format; no LINQ; no per-frame iterators; no capturing lambdas or method-group delegate conversions; no boxing (struct as interface or object, params object[], foreach over interface-typed collections or Transform). Pre-size collections; use stackalloc + Span (<=512 B) or pools returned in finally/using; cache WaitForSeconds.
- HARD: cache GetComponent and Camera.main; no Find*/SendMessage on hot paths. Use NonAlloc physics, CompareTag, and StringToHash/PropertyToID in static readonly int. MaterialPropertyBlock only in Built-in RP or for explicit instancing (in URP/HDRP use Material Variants; an MPB breaks the SRP Batcher and GPU Resident Drawer). ObjectPool: warm-up = realistic peak, maxSize = hard cap; no Instantiate/Destroy churn.
- DEFAULT: before a new system, check the packages catalog and .unity-perf/package-overrides.md; the project's choice wins.
- HARD: every subscription unsubscribed; everything borrowed or started is returned or stopped on completion, abort, repeat trigger and host destruction; unregister in OnDestroy. Callbacks check liveness; no ?. or ?? on UnityEngine.Object. With domain reload off, reset statics that hold session state (links static-reset-no-domain-reload).
- HARD: reuse before writing. Search project code, then packages, then engine/BCL (find_helper or grep). Logic used twice or clearly general becomes a shared helper or extension (package-first: design reuse topic).
- HARD: no silent errors; one-directional dependencies; named constants; no globally writable singletons or public mutable fields; names carry units (TimeoutMs); booleans read as positive questions.
- HARD: XML docs on every type and member ([Tooltip] on serialized fields) and <see cref> for every reference. End each line with <br/>, side notes in <i>, warnings in <b>; re-check affected docs after every change.
- DEFAULT: `in` for structs over 16 B; readonly struct; TryXxx instead of throw on hot paths; functions <=50 lines, <=4 parameters, <=3 nesting levels.

### skills
- All four skills follow the same pattern: frontmatter (name, description), then: read knowledge/INDEX.md, open only the matching category index, then only the matching topics. Never bulk-load. Topics are binding. Conceptual answers are not findings. Each ends with a 'Related skills' paragraph. Budget 4096 B each.
- code-standards (3429 B, description 634 chars). Triggers: writing, editing or refactoring Unity C#; coding standards; writing to spec; cohesion/coupling; pattern selection; naming; design-dimension review. Opens rules/unity-csharp-core.md, csharp-rules, algorithms and design indexes, area categories via knowledge/INDEX.md, workflows/code-review.md, workflows/define-standards.md, other-languages/INDEX.md (optional), compiler-runtime/optimization-ladder.md.
- csharp-zero-gc (2050 B, 441 chars). Triggers: make a system allocation-free, zero-GC, GC spikes, per-frame allocation budgets, pooling systems, GC regression guards. Opens zero-gc/INDEX.md, gc-allocation/INDEX.md, zero-gc/commitment-tiers.md, workflows/zero-gc-plan.md.
- unity-authoring (2379 B, 721 chars). Triggers: content and editor tooling (Animator, Timeline, Cinemachine, Shader Graph, lighting, post-processing, VFX, 2D, XR, level design, ProBuilder, Splines, Terrain, NavMesh, Input System, game feel, inspectors, Presets, AssetPostprocessor, Build Profiles) plus on-demand guides. Opens authoring/INDEX.md (not the top index first), guides/INDEX.md only on request, and rules/unity-csharp-core.md when C# is involved.
- unity-performance (2499 B, 615 chars; description is double-quoted). Triggers: optimize a class/module, stutter, lag, FPS, jank, overheating, battery, GC, leaks, DrawCalls, batching, overdraw, loading, build size, Profiler, PerfDog, crashes, C# micro-optimization. Opens compiler-runtime/runtime-compatibility.md, workflows/diagnosis.md, workflows/device-acceptance.md, workflows/perf-review.md.

### other
- No edits made. `git status` shows only `?? research/`, which already existed before this audit.
- Possible validator bug: README Optional content says you can delete any optional folder (2d, platforms, other-languages, authoring, packages), and the validator then 'skips the content checks for deleted optional folders'. Only other-languages is in record.optional. Deleting packages/ makes fs.readdirSync(knowledge/packages) at line 119 throw ENOENT (uncaught crash). Deleting authoring/, 2d/ or platforms/ fails the authoring-areas existence check, plus broken links and any recorded hashes in files.
- Stale docs: MIGRATION.md Fourth follow-up says top and category indexes are <=2.5 KB and topics <=3.5 KB. The current validator uses top 3072, category 2560, workflows index 6144, and no topic budget in workflows. That section is historical. README Layout says 'top index ... (2.5 KB)' and the file is 2559 B, which is consistent.
- Key paths: C:/Unity Projects/Unity-Performance/scripts/validate-skills.cjs, C:/Unity Projects/Unity-Performance/evals/content-preservation.json, C:/Unity Projects/Unity-Performance/hooks/authoring-areas.cjs, C:/Unity Projects/Unity-Performance/hooks/cs-review.cjs, C:/Unity Projects/Unity-Performance/knowledge/INDEX.md, C:/Unity Projects/Unity-Performance/knowledge/compiler-runtime/optimization-ladder.md, C:/Unity Projects/Unity-Performance/rules/unity-csharp-core.md, C:/Unity Projects/Unity-Performance/README.md (Layout section at lines 65-102, Development at 340-377), C:/Unity Projects/Unity-Performance/MIGRATION.md.
- Not checked: `claude plugin validate . --strict` was not run. The helper-index tests (npm test) were not run. The contents of research/ were not read.

## knowledge/jobs-burst-dots/ (8 topics + INDEX) and knowledge/measurement/ (20 topics + INDEX), Unity-Performance plugin, audited read-only against Unity 6.6 / C# 9 / .NET Standard 2.1 / Mono / IL2CPP / Burst

### knowledge/jobs-burst-dots/INDEX.md: Jobs, Burst and DOTS

Classification: index (no tags)

Techniques:
- Lists 8 topics, one line each, 980 B of 2560 B budget

Issues:
- Labels 'ECS / DOTS (Entities 1.x)' and 'DOTS ecosystem (2022 LTS)' are stale for Unity 6.6 (Entities docs are version 6.6.0)
- 'SIMD and GC-free native code' for Burst overclaims: vectorization is conditional
- Order is not by workflow: job-rules-and-scaling is listed after ECS topics

### knowledge/jobs-burst-dots/job-system.md: # Job System / Burst / ECS: moving heavy computation off the main thread and vectorizing it / ## 1. C# Job System

Classification: 1 [HARD RULE] (no I/O in jobs), 1 [DEFAULT] (Native* over Unsafe*); rest untagged info/conditional

Techniques:
- Use jobs only for large homogeneous computation
- Job-ify only above 0.5 ms main-thread cost and parallelizable
- Burst IJobParallelFor where each index writes only its slot
- Schedule(length, 64) batch size, Complete only where result needed
- NativeArray/NativeList containers; Dispose is mandatory
- Allocator.TempJob (<=4 frames) vs Persistent by lifetime
- [ReadOnly] lets several jobs read in parallel
- Chain JobHandle dependencies instead of Complete then schedule
- Don't Complete same frame; collect in LateUpdate or next frame
- IJobParallelForTransform + TransformAccessArray for bulk transforms
- [HARD RULE] no file or network I/O inside jobs
- [DEFAULT] Native* over Unsafe* for disposal/thread-safety checks
- Allocator.Temp per-frame scratch, auto-freed, not passable to jobs

Issues:
- Code bug: `job2.Schedule(dep: h1)` - the parameter is `dependsOn`, so the named argument `dep:` does not compile
- 'Don't Complete on the same frame' contradicts 'collect the result in LateUpdate' (same frame); unconditional; missing condition (result needed this frame: schedule early, complete late) and TempJob 4-frame limit when deferring
- 0.5 ms threshold is unsourced and backend-blind (Mono vs IL2CPP vs Burst change the break-even)
- innerloopBatchCount 64 given with no selection guidance (heavy vs light per-item work)
- IJobParallelForTransform parallelizes only across separate root hierarchies; condition missing; ScheduleReadOnly not mentioned
- 'leaks are reported by the safety checks' only holds in Editor/development builds with collections checks on
- H1 title claims Burst/ECS scope; file covers only the Job System (legacy '## 1.' numbering)
- Duplicates: Native vs Unsafe repeated in job-rules-and-scaling.md; allocator lifetimes repeated in ecs-systems.md, job-rules-and-scaling.md, zero-gc/frame-data-structures.md
- No Sources line
- 27/29 non-blank lines are hash-locked by evals/content-preservation.json (all except lines 36-37), so rewording needs the eval updated
- Missing: IJobFor/ScheduleParallel, JobHandle.ScheduleBatchedJobs, CombineDependencies, ParallelWriter, [WriteOnly], [NativeDisableParallelForRestriction], NativeArrayOptions.UninitializedMemory, Dispose(JobHandle)

### knowledge/jobs-burst-dots/batch-job-apis.md: ### Engine-supplied batch Job APIs (parallelism without writing a Job yourself)

Classification: untagged (info table)

Techniques:
- RaycastCommand.ScheduleBatch for dozens to hundreds of rays per frame
- OverlapSphereCommand and friends (2022.2+) for batched range queries
- NavMeshQuery (experimental) for batched pathfinding
- Physics multithreaded solver enabled in Project Settings

Issues:
- Outdated for Unity 6: Experimental.AI.NavMeshQuery is documented 'Deprecated... without replacement' (verified on the 6000.3 script reference)
- 'Physics multithreaded solver - turn it on in Project Settings' names no actual setting; 3D PhysX already runs multithreaded, 2D has Physics 2D multithreading options; verify for 6.6
- 'Dozens to hundreds' threshold unsourced; no minCommandsPerJob / QueryParameters (maxHits) guidance
- 'and friends' hides SpherecastCommand, BoxcastCommand, CapsulecastCommand, ClosestPointCommand
- Missing other engine batch/job APIs: Mesh.MeshData jobs, IJobParticleSystem, Animation C# jobs, AsyncGPUReadback, Texture2D.GetPixelData/GetRawTextureData NativeArray
- Heading level H3 (others H1/H2); no Sources line
- All 7 lines hash-locked

### knowledge/jobs-burst-dots/burst.md: ## 2. The Burst compiler (SIMD and GC-free native code)

Classification: untagged (info)

Techniques:
- [BurstCompile] on jobs or static methods; LLVM emits native code
- 10-100x on math-heavy code; DOTS e-book 342.9 ms Mono vs 1.4 ms (~245x)
- Works on mobile via ARM NEON
- HPC# subset: unmanaged types only; no classes, strings, arrays, boxing
- throw is restricted in Burst
- Prefer Unity.Mathematics (math, float3) over Mathf/Vector3
- Unity.Mathematics.Random, one instance per thread
- Burst Inspector (Jobs > Burst) to read generated assembly
- CompileSynchronously = true so first call is optimized
- [BurstCompile] static method + BurstCompiler.CompileFunctionPointer outside jobs

Sources:
- Unity DOTS e-book cited in text (no URL)

Issues:
- 10-100x stated unconditionally; baseline backend (Mono vs IL2CPP) not stated
- 245x example compares Mono main-thread code to a Burst job, conflating parallelism with Burst codegen
- 'compiles the IL into vectorized native code' is unconditional; vectorization depends on loop shape, aliasing, branches, data layout
- 'Not allowed: ordinary arrays, strings' misses nuance: static readonly primitive arrays readable, FixedString / string literals in Debug.Log supported
- throw 'restricted' has no condition (exception behavior differs Editor/dev vs release players)
- CompileSynchronously only matters in the Editor (players are AOT-compiled); condition missing; duplicated in measurement/unity-performance-testing.md
- Function-pointer route is outdated as the default: current Burst calls [BurstCompile] static methods directly from C#, and Burst docs prefer jobs over function pointers (no cross-call inlining/aliasing info)
- No target-instruction-set conditions (SSE2/SSE4/AVX/AVX2 desktop, ARMv7/ARMv8 NEON, WebGL/Wasm)
- Missing: FloatMode/FloatPrecision, OptimizeFor, DisableSafetyChecks, [NoAlias], Unity.Burst.CompilerServices hints, Burst intrinsics
- Overlaps span-simd-concurrency/simd.md Route C, job-rules-and-scaling.md 'Why Burst is fast', compiler-runtime/optimization-ladder.md L4
- No Sources line URL; legacy '## 2.' numbering
- All 8 lines hash-locked

### knowledge/jobs-burst-dots/ecs-dots.md: ## 3. ECS / DOTS (Entities 1.x) - the ultimate move at maximum scale

Classification: 1 [HARD RULE], 2 [DEFAULT]; adoption test uses emoji verdicts

Techniques:
- ECS = SoA archetype chunks + jobs + Burst for huge entity counts
- Adoption: entity count is indicator; weigh complexity, frequency, locality, parallelism, retrofit
- Tens of thousands homogeneous entities: worth it
- Hundreds to a thousand: hybrid Manager + Job + Burst
- Ordinary gameplay/UI/flow logic: don't use ECS
- Unity's reasons: scale simulation/environments, predicted netcode, Unity Physics, team preference
- GPU-bound game: DOTS only reduces CPU time
- Burst+Collections retrofit cheaply; Entities retrofit is invasive, decide early
- Hybrid mode: GameObject presentation, NativeArray/Burst computation, few Transform writes
- Pair with Entities Graphics or BatchRendererGroup
- [DEFAULT] GameObjects for presentation only; profile sync cost
- [HARD RULE] access entities from systems, not GameObject code
- [DEFAULT] UnityObjectRef fields over managed components

Sources:
- DOTS e-book cited in text (no URL)

Issues:
- Title 'Entities 1.x' outdated: Entities package docs for Unity 6.6 are version 6.6.0 (packages/dots-performance.md also links @6.6)
- 'the hybrid mode above' points to a section below (split artifact)
- 'tens of thousands of active entities and up', 'most common frontier practice' unsourced
- Emoji ✅/⚠️/❌ verdicts are a second, untagged classification scheme
- Overlaps dots-2022-lts-ecosystem.md (hybrid pattern, GameObject sync cost)
- No Sources line
- 7/15 lines hash-locked (1,3,5,7,8,9,14)

### knowledge/jobs-burst-dots/ecs-systems.md: ## ECS systems and data (Entities 1.x)

Classification: 1 [HARD RULE], 6 [DEFAULT]

Techniques:
- Archetypes store entities in chunks of up to 128, packed per type
- Add/remove component copies entity to another archetype; destroy swaps back
- [DEFAULT] avoid per-frame add/remove on many entities
- Stable archetype set keeps query matching cached
- [DEFAULT] partial struct ISystem with [BurstCompile] OnUpdate; SystemAPI.Query
- [DEFAULT] IJobEntity or IJobChunk with ScheduleParallel
- [HARD RULE] in/RefRO for reads, ref/RefRW only for writes
- Subscenes and bakers convert authoring at edit time
- [DEFAULT] precompute derived data in bakers
- [DEFAULT] GetEntity(TransformUsageFlags.None) when no transform needed
- [DEFAULT] stream large environments by subscene
- Allocator.Temp/WorldUpdateAllocator scratch vs Persistent + Dispose
- BlobAsset for trees, DynamicBuffer for lists, UnityObjectRef for managed
- Never one entity per vertex; use packed arrays
- Entities need no pooling

Issues:
- 'Entities 1.x' label; verify 128-entity chunk cap and API names against Entities 6.6
- 'Entities don't need pooling: creating and destroying them is cheap' unconditional and in tension with the structural-change cost rule; condition (batched Instantiate/ECB vs per-entity in loops) missing
- Missing enableable components (IEnableableComponent) as the standard alternative to add/remove
- Missing EntityCommandBuffer playback, shared-component fragmentation, change filters, ComponentLookup random-access cost
- Allocator text duplicates job-system.md and job-rules-and-scaling.md
- No Sources line

### knowledge/jobs-burst-dots/job-rules-and-scaling.md: ## Job rules, collection kinds and scaling limits

Classification: untagged (info)

Techniques:
- One worker thread per extra core; running jobs never preempted
- Only main thread schedules jobs and calls Complete
- Safety checks throw on conflicting jobs; fix with dependencies
- Complete also completes all transitive dependencies
- Engine features add their own worker jobs in Profiler
- Native* types checked, Unsafe* types unchecked
- Small pointer-free structs need no Dispose
- Unmanaged collections: no GC but must be disposed
- Allocator.Persistent costlier than Temp, lives until disposed
- Burst speed from SIMD and aliasing knowledge
- 10 threads realistically give 5-7x, not 10x
- High memory-to-compute ratio: fewer threads can be faster

Sources:
- https://unity.com/resources/introduction-to-dots-ebook (p10-15, p38, p39-40)

Issues:
- 'one worker thread per extra core (8 cores: 1 main + 7 workers)' lacks conditions: default is logical cores minus one with platform caps, JobsUtility.JobWorkerCount is configurable, big.LITTLE/P-E cores ignored
- Conflicts with span-simd-concurrency/concurrency-async.md 'parallelism equals the physical core count'
- 'Native* throw if not disposed' inaccurate: leak detection logs, and checks run only in Editor/development builds
- 'The remaining types' unnamed (FixedList/FixedString/NativeReference?)
- 'never preempted' true only for the job scheduler; the OS can still preempt worker threads
- Source is the 2022 LTS e-book; file itself says to check names against Unity 6
- Duplicates job-system.md (Native vs Unsafe) and burst.md (why Burst is fast)

### knowledge/jobs-burst-dots/dots-2022-lts-ecosystem.md: ## DOTS ecosystem notes (2022 LTS edition)

Classification: untagged (info, self-dated)

Techniques:
- Entities coexist with GameObject animation, navigation, input, terrain
- Animated characters as GameObjects synced from entities
- GameObject UI Toolkit coordinated with ECS
- Shipped MMO hybrid: GameObject per actor plus entity; profile sync
- Baking separates authoring data from runtime data
- Runtime components optimized independently of editor data
- EntityManager owns entity memory; leaks only if never destroyed
- Entities Graphics renders via URP/HDRP on BatchRendererGroup
- Unity Physics deterministic by default; Havok swappable
- Netcode for Entities: server authority + client prediction
- CharacterController package for ECS controllers

Sources:
- https://unity.com/resources/introduction-to-dots-ebook (p9, p25-30, p32-35, p38)

Issues:
- Explicitly 2022 LTS status; not re-verified for Unity 6.6 package set
- Unity Physics determinism holds only for same build/platform/architecture; cross-platform determinism condition missing
- Netcode for Entities 'scales better' is an attributed e-book claim, no measurement
- Package list overlaps packages/dots-performance.md; hybrid pattern overlaps ecs-dots.md

### knowledge/jobs-burst-dots/main-thread-scheduling.md: ## 4. Main-thread scheduling techniques (the fallback when you don't Job-ify)

Classification: untagged (info)

Techniques:
- Time slicing coroutine with fixed per-frame budget (4 ms example)
- Task.Run or Awaitable.BackgroundThreadAsync for pure computation
- Awaitable.MainThreadAsync to apply results on main thread
- Rate reduction: tick non-critical systems every 0.1-0.5 s, interpolate

Issues:
- 4 ms budget is a hard-coded example with no tie to the frame budget (frame-budgets.md)
- Missing [web] condition: WebGL has no C# threads, so Task.Run / BackgroundThreadAsync give no parallelism
- 'touching no UnityEngine API' is absolute; some APIs are thread-safe
- Task.Run thread-pool work competes with job workers; tension with concurrency-async.md 'use the Job System rather than your own threads'
- Per-item realtimeSinceStartup check cost not mentioned
- 0.1-0.5 s interval unsourced
- Awaitable content duplicates gc-allocation/coroutines-async.md
- No Sources line; legacy '## 4.' numbering; all 16 lines hash-locked

### knowledge/measurement/INDEX.md: Measurement and diagnosis

Classification: index (no tags)

Techniques:
- Lists all 20 topics, one line each

Issues:
- 2213 B of 2560 B budget: 347 B headroom limits new entries
- Benchmarking split over 4 topics (benchmarkdotnet, unity-performance-testing, measurement-traps, perf-regression-guardrails) with no ordering by workflow

### knowledge/measurement/perf-acceptance-criteria.md: # Unity performance optimization / ## 1. Acceptance criteria

Classification: untagged, but text says 'non-negotiable' and 'hard standard'

Techniques:
- Frame budget: 16.6 ms at 60 FPS, 33.3 ms at 30 FPS
- Zero GC Alloc on per-frame hot paths
- Hot-path complexity must match data scale; bound n
- Final acceptance on target low-end device: frame rate, PSS, thermals

Issues:
- H1 title is the skill intro, not the topic
- Hard requirements not tagged [HARD RULE] (inconsistent with tag convention)
- PSS is Android-specific; no iOS (phys_footprint) or PC equivalent; platform condition missing
- Frame budget numbers duplicate frame-budgets.md
- All 8 lines hash-locked

### knowledge/measurement/five-iron-rules.md: ## 2. Five iron rules

Classification: untagged, but 'violate any one... redone' implies hard rules

Techniques:
- Measure before and after on same scene; exception: deterministic anti-patterns
- Measure on target device; Mono and IL2CPP differ
- Three applicability questions: correctness, blast radius, readability
- Algorithmic fixes must preallocate, reuse and cap; accept time and GC Alloc
- Verify compile switches, defines, [Conditional] before concluding

Issues:
- Implied hard rules carry no [HARD RULE] tags
- Backend list omits Burst as a third code generator
- 'Editor numbers don't count' absolute vs profiler-practice.md Play-mode iteration advice
- Legacy '## 2.' numbering; all 7 lines hash-locked

### knowledge/measurement/diagnosis-tree.md: ## Diagnostic methodology

Classification: untagged (info)

Techniques:
- Start from Profiler Timeline: what main thread waits on
- WaitForPresent + Gfx.PresentFrame: GPU bound; Camera.Render busy: render-thread bound
- Gfx.WaitForCommands: main-thread bound
- WaitForJobGroupID: job sync point
- User scripts dominate: algorithm and allocation
- Canvas rebuild markers: UI dimension
- Physics.Processing: physics configuration
- Periodic spikes: GC.Collect, sort by GC Alloc
- Action-specific stutter: pooling, async load, spread frames
- Memory climbing: two-snapshot comparison

Issues:
- Markdown links sit inside a code fence, so they render as literal text
- 'nine times out of ten it's GC.Collect' unsourced; ignores incremental GC (on by default) and other periodic causes (FixedUpdate catch-up, asset loads, shader compiles, UnloadUnusedAssets)
- Marker name Gfx.WaitForCommands here vs Gfx.WaitForGfxCommandsFromMainThread in profiler-practice.md; unify for 6.6
- Duplicates cpu-vs-gpu-bound.md marker table
- 12/14 lines hash-locked

### knowledge/measurement/profiling-tools.md: # Measurement and localization workflow / ## Tool matrix

Classification: 1 [DEFAULT]; platform tags [mobile] [PC] [console] [web]

Techniques:
- Unity tool matrix: Profiler, Profile Analyzer, Memory Profiler, Frame/Physics Debugger
- RenderDoc/Xcode GPU/AGI when Unity GPU module unreliable
- Rendering Debugger overdraw and Display Stats
- Remote Frame Debugging on device
- Project Auditor (Unity 6.1+) for static issues
- Frame Debugger has no GPU timings
- [DEFAULT] Unity tools first, native profilers for detail
- Native profiler table per platform
- Occlusion Test Overlay heatmap
- URP Asset Debug Level costs performance
- Frame Timing Stats enables Display Stats in players

Issues:
- No CPU hardware-counter methodology (cache misses, branch mispredicts, IPC) despite listing VTune/uProf/Instruments
- Simpleperf and Perfetto absent from table (Perfetto only in frame-budgets.md)
- 'Intel VTune ... (Intel only)' partly wrong: user-mode hotspots run on AMD; hardware-event sampling is Intel-only (verify)
- Last three bullets (Occlusion overlay, URP Debug Level, Frame Timing Stats) are misc and duplicate frame-timing-manager.md
- 3234 B of 3584 B budget
- No Sources line; 11/27 lines hash-locked

### knowledge/measurement/capture-procedure.md: ## Standard data capture procedure

Classification: 3 [DEFAULT]; [mobile]

Techniques:
- On-device Development Build; Autoconnect only for first-scene init (+10 s)
- Record >=300 frames, save .raw baseline
- Sort by Time ms and GC Alloc; Timeline for thread waits
- Localize to a function with ms and KB/frame
- Deep Profile only briefly; timings distorted
- [DEFAULT] Call Stacks toggle + Related Data for GC.Alloc callers
- GC.Alloc sample time is artificial; wrap in ProfilerMarker
- [DEFAULT] VSync Don't Sync for bottleneck captures
- [DEFAULT] disable unneeded Profiler modules
- Ignore 'Others' marker (profiler overhead)
- Frame Count preference up to 2000
- Mobile data off, Wi-Fi on while profiling [mobile]

Issues:
- Development Build overhead vs release (markers, safety checks) not stated
- Deep Profile distortion text duplicated in deep-profiling.md, profiler-practice.md, profiler-marker.md
- GC.Alloc-is-artificial duplicated in profiler-marker.md
- 'adds up to 10 s' unsourced
- No Sources line; 6/14 lines hash-locked

### knowledge/measurement/cpu-vs-gpu-bound.md: ## CPU-bound vs GPU-bound (the most important first split)

Classification: 1 [HARD RULE], 1 [DEFAULT]

Techniques:
- Marker table: WaitForPresent, WaitForTargetFPS, Gfx.WaitForCommands, WaitForJobGroupID
- Render-thread bound: cameras, culling, batching
- Job sync: schedule earlier, complete later, Burst, Flow Events
- Halve render resolution to corroborate GPU vs CPU
- [HARD RULE] frame bound by slowest thread or chip; worked 33.33 ms example
- [DEFAULT] Highlights module and FrameTimingManager for CPU/GPU times

Issues:
- Resolution-halving test detects only fragment/bandwidth-bound GPUs; vertex/geometry-bound GPU misreads as CPU-bound; VSync step quantization on mobile not mentioned
- 'Highlights ... on all platforms' conflicts with frame-timing-manager.md gaps (no GPU time on WebGL, Linux OpenGL, some XR)
- Marker naming inconsistent with profiler-practice.md
- Job-sync advice duplicated in diagnosis-tree.md and profiler-practice.md; FTM parenthetical duplicates frame-timing-manager.md
- No Sources line; 9/13 lines hash-locked

### knowledge/measurement/profiler-marker.md: ## Permanent instrumentation: ProfilerMarker

Classification: untagged (info)

Techniques:
- static readonly ProfilerMarker with using Auto() scope
- ProfilerRecorder for runtime metrics and test assertions
- ~10 ns per marker in Development builds, platform-dependent
- Markers reveal real allocation cost and replace deep profiling

Issues:
- 'costs nothing (automatically stripped in Release)' needs condition: only non-development builds (ENABLE_PROFILER off); tension with the 10 ns line
- No mention that ProfilerMarker works inside Burst jobs, nor ProfilerMarker metadata / ProfilerCounter
- Instrumentation-distortion point duplicated in 3 other files
- No Sources line; 14/16 lines hash-locked

### knowledge/measurement/memory-leak-snapshots.md: ## Memory leak localization (Memory Profiler two-snapshot method)

Classification: untagged (procedure)

Techniques:
- Snapshot A, exercise scene, return to state, snapshot B
- Compare Snapshots: managed growth vs native resource growth
- Path to Root for managed leaks; Addressables Release, UnloadUnusedAssets, material instances
- Heap not returning memory to OS is a false leak; watch Reserved vs Used

Issues:
- 'Path to Root' may be Memory Profiler 0.x terminology; verify against Memory Profiler 1.x (References panel)
- 'never returning memory to the OS is normal' unconditional; verify against the Unity 6.6 managed-memory page (unused heap pages can be released on some platforms)
- No Sources line; all 5 lines hash-locked

### knowledge/measurement/frame-budgets.md: ## Frame budget reference (by target device) / ## Acceptance definition

Classification: 2 [HARD RULE], 2 [DEFAULT]; [mobile] [XR] [web] [console]

Techniques:
- Budget table: mobile 30/60, PC/console 60, XR 72/90/120
- Thermal throttling: Adaptive Performance or 0.65 budget factor [mobile]
- [HARD RULE] budget and report in ms, not FPS
- [HARD RULE] any gameplay frame over budget is a hitch
- VSync enforced on mobile, XR, web; vSyncCount steps; Safari 60 cap
- Frequency scaling hides thermal wins; Perfetto/FTrace, System Metrics Mali, Streamline
- [DEFAULT] profile in short bursts, cool 10-15 min [mobile]
- [DEFAULT] test min- and max-spec devices per tier
- Acceptance: frame time, GC Alloc/frame, SetPass/Batches before and after

Issues:
- Logic/render split (~11/~11, ~5/~5, ~8/~8) unsourced
- 'drains battery twice as fast as 30 FPS' unsourced, unconditional
- 'Safari caps web at 60 FPS' may be outdated (ProMotion); verify
- No 120/144 Hz PC or 40 FPS mode rows
- Acceptance definition duplicates perf-acceptance-criteria.md and five-iron-rules.md rule 4
- No Sources line; 12/21 lines hash-locked

### knowledge/measurement/benchmarkdotnet.md: # Benchmarking methodology: no numbers, no optimization / ## 1. On the .NET side: BenchmarkDotNet

Classification: untagged (info)

Techniques:
- BenchmarkDotNet as the single .NET benchmarking standard
- [MemoryDiagnoser] always on for Allocated column
- [DisassemblyDiagnoser] to verify inlining/vectorization
- Baseline = old implementation, candidate = new
- Run in Release configuration
- Read Mean + Ratio + Allocated; discard when error exceeds difference
- Consume return value against dead code elimination
- [Params] across sizes; stackalloc wins small, loses large
- Check disassembly: call gone, vmovups/vpaddd present, no cmp+jae

Issues:
- Biggest gap: results and disassembly come from CoreCLR/RyuJIT and do not transfer to Unity Mono, IL2CPP (C++ compiler output) or Burst; backend condition missing
- 'tiered JIT compilation' is CoreCLR-only; Unity Mono and IL2CPP have no tiered JIT
- Disassembly checks are x86-64/AVX-specific ('callq' is AT&T syntax; vmovups/vpaddd; cmp+jae); no ARM64 equivalents (bl, NEON v-register ops, cmp+b.hs)
- 'error column (StdDev)' conflates BDN's Error (half of 99.9% CI) with StdDev
- 'single standard' absolute; BDN MonoJob targets stock Mono, not Unity's Mono fork
- No Sources line; all 32 lines hash-locked

### knowledge/measurement/unity-performance-testing.md: ## 2. On the Unity side: the Performance Testing package + ProfilerMarker

Classification: untagged (info)

Techniques:
- com.unity.test-framework.performance [Test, Performance] Measure.Method
- WarmupCount, MeasurementCount, IterationsPerMeasurement, GC()
- Conclusions from IL2CPP on-device Player; editor directional only
- Doubles as CI regression gate with thresholds
- Rough screening: ProfilerMarker around old/new, many runs
- Burst benchmarks: CompileSynchronously = true

Issues:
- 'must come from an IL2CPP on-device Player' should be 'the shipping backend' (Mono standalone builds exist); Burst code is backend-independent
- CompileSynchronously matters only in the Editor; contradicts the player-only rule; duplicated from burst.md
- Warm-up comment 'skip JIT' wrong for IL2CPP (AOT); warm-up still needed for caches and lazy static init
- Only Measure.Method shown; Measure.Frames, Measure.Scope, Measure.ProfilerMarkers missing
- Overlaps zero-gc/ci-allocation-assertions.md
- No Sources line; all 18 lines hash-locked

### knowledge/measurement/measurement-traps.md: ## 3. Common measurement traps

Classification: untagged (info table)

Techniques:
- Never measure Debug configuration; use Release / IL2CPP Master
- Warm up before measuring
- Consume results against dead code elimination
- Feed inputs from fields to avoid constant folding
- Cover production scale with [Params]
- Many runs, not one; laptop plugged in, high-performance plan
- Confirm hot-path share in profiler before micro-optimizing

Issues:
- 'all bounds checks on' in Debug is misleading: bounds checks remain in Release unless proven removable; Debug disables optimization
- Unity-specific debug sources missing: Editor Code Optimization (Debug mode), Development Build, Script Debugging, Burst safety checks, Jobs leak detection, IL2CPP C++ Debug config
- 'IL2CPP Master' vs Release trade-off (build time, LTO) not explained
- Warm-up framed as JIT only; AOT backends still have cold-cache, lazy-init and Editor Burst async compile effects
- No statistics method (CI, outliers, min vs median); power-plan advice Windows-only
- Duplicates benchmarkdotnet.md; legacy '## 3.'; all 10 lines hash-locked

### knowledge/measurement/perf-regression-guardrails.md: ## 4. Performance regression guardrails

Classification: untagged (procedure)

Techniques:
- Commit repeatable benchmarks for each critical hot function
- Run in CI vs baseline; alert above threshold (e.g. 15%)
- Hotspot header comment with bench name and baseline

Issues:
- 15% threshold has no noise condition: shared CI runners need dedicated hardware or variance baselines
- BenchmarkDotNet in CI covers none of Unity's backends
- Overlaps zero-gc/ci-allocation-assertions.md
- No Sources line; all 5 lines hash-locked

### knowledge/measurement/deep-profiling.md: ## Deep profiling

Classification: 2 [DEFAULT]; [mobile]

Techniques:
- Deep profiling instruments every managed call; distorts timings
- [DEFAULT] deep profile last, top-down
- [DEFAULT] cheaper first: Call Stacks, ProfilerMarker, native profiler
- Build with Enable Deep Profiling Support; Mono and IL2CPP
- -deepprofiling argument; adb launch for Android
- Raise Profiler.maxUsedMemory (128 MB player, 512 MB Editor)

Issues:
- adb command targets com.unity3d.player.UnityPlayerActivity; Unity 6 default Android entry point is GameActivity (UnityPlayerGameActivity); verify
- 2019.3+ version notes are noise for 6.6
- Distortion text duplicated in capture-procedure.md and profiler-practice.md
- No Sources line though docs-derived

### knowledge/measurement/profiler-practice.md: ## Profiler practice: reading captures and the Profile Analyzer

Classification: 1 [DEFAULT]

Techniques:
- Healthy capture: WaitForTargetFPS, render thread idle, gray workers
- WaitForJobGroupID is a sync point; worker pitfalls; Flow Events
- Sampling vs instrumentation overhead trade-off
- [DEFAULT] Standalone Profiler for Play mode/Editor
- Editor-mode profiling, -profiler-enable from startup
- Profile Analyzer: median vs longest frame
- Order by frame duration to compare outliers
- Depth filter 4 isolates MonoBehaviour scripts
- Pull Data vs Load Data; keep .data files
- Scripted before/after playthroughs

Issues:
- Depth filter 4 depends on player-loop depth and Editor vs player; condition missing
- Marker name Gfx.WaitForGfxCommandsFromMainThread vs Gfx.WaitForCommands elsewhere
- Job-sync and overhead text duplicated
- No Sources line

### knowledge/measurement/memory-budgets.md: ## Memory budgets and Memory Profiler caveats

Classification: 1 [HARD RULE], 1 [DEFAULT]; [mobile]

Techniques:
- [HARD RULE] per-platform budget from lowest-RAM device, ~80% usable
- [DEFAULT] split budget per team/content; device tiers
- Editor snapshots inflated; budget from device player snapshots
- Profiling adds memory overhead
- Compare only like-for-like settings
- Untracked memory needs platform profiler
- Unity Objects tab, Managed Heap Utilization
- Unloaded-scene references as common leak
- GC Allocated In Frame ~0 most frames

Issues:
- ~80% figure unsourced
- No Sources line

### knowledge/measurement/profiling-cadence.md: ## Profiling cadence and automated capture

Classification: untagged (procedure)

Techniques:
- Profile before, during, after major changes
- Prototype proves design scale on target
- Early per-tier baselines and memory figure
- End-of-sprint fixed suite diffed against last RC
- Command-line capture with -profiler-log-file and frame count
- ProfileReader .raw to CSV, dashboard
- ProfilerRecorder memory counters to CI

Issues:
- ProfileReader is a third-party UTJ tool; Unity 6.6 .raw compatibility unverified
- No Sources line

### knowledge/measurement/project-auditor.md: ## Project Auditor (static analysis)

Classification: 2 [DEFAULT]

Techniques:
- [DEFAULT] Code view filtered by memory lists allocating lines
- Settings checks per target platform
- Custom rules
- [DEFAULT] run in CI, fail on new issues
- Domain Reload view (needs Roslyn Analyzers)
- Shader variant listing from Editor.log/Player.log

Issues:
- No Sources line though docs-derived

### knowledge/measurement/frame-timing-manager.md: # FrameTimingManager

Classification: untagged (info)

Techniques:
- Metric source, not a replacement for Profiler
- 4-frame delay (GPU 3)
- Off in release builds; enable Frame Timing Stats
- ProfilerRecorder alternative, OnEnable/OnDisable lifecycle
- OpenGL ES recording lowers GPU performance
- Platform gaps: Linux GL, WebGL, XR
- TBDR GPU time can exceed frame time
- Counter definitions in nanoseconds; raw timestamps

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profile-rendering/frame-timing-manager/manager
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profile-rendering/frame-timing-manager/enable
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profile-rendering/frame-timing-manager/record-timing-data
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profile-rendering/frame-timing-manager/counter-reference
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profile-rendering/frame-timing-manager/get-timing-data

Issues:
- Partially duplicated in cpu-vs-gpu-bound.md and profiling-tools.md
- 2936 B of 3584 B budget

### knowledge/measurement/rendering-profiler-gpu-tools.md: # Rendering Profiler, GPU module, Frame Debugger, RenderDoc

Classification: untagged (info)

Techniques:
- Rendering module counters; Release-player counter subset
- ProfilerRecorder for SetPass/Draw Calls in players
- Stats overlay breakdown
- GPU Usage module support matrix (no Vulkan, Metal, WebGL)
- Frame Debugger pauses app; Render Graph event naming
- RenderDoc 0.26+, -load-renderdoc, enable_debug_symbols caveat

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-rendering
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-gpu
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/debug
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/attach
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profiling/rendering-statistics
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/profiling/render-doc-integration

Issues:
- 3531 B of 3584 B budget: 53 B headroom, cannot grow
- GPU-side only; no CPU codegen relevance

### Conventions
- Two-level index: knowledge/INDEX.md (<=3072 B) -> category INDEX.md (<=2560 B) with H1 title, one-line scope + 'Open only the topics that match the task.', then '- [Title](file.md): few words' per topic; validator requires every topic listed
- Topic files <=3584 B (scripts/validate-skills.cjs budget); one technique or rule per file; median ~2 KB
- Heading level inconsistent: H1, H2 or H3 at top; legacy numbered headings ('## 1.', '## 2.', '## 3.', '## 4.') kept from the pre-split reference files
- Classification tags inline, bold, at bullet start: **[HARD RULE]** (fails review) and **[DEFAULT]** (project convention wins); untagged bullets are informational/conditional. Only 6 HARD RULE and 22 DEFAULT tags across the 28 scoped topics; most files untagged
- Platform tags appended at end of a line: **[mobile]**, **[XR]**, **[web]**, **[PC]**, **[console]**
- No rule IDs anywhere in scope; other categories use IDs (algorithms A1-A12, unity-api B1-B24, ladder L0-L5, zero-gc tiers L1-L3)
- Citations: trailing 'Sources: url, url' line with plain comma-separated URLs, optional page ranges like '(p10-15, p38)'; only 4 of 28 scoped topics have one (dots-2022-lts-ecosystem, job-rules-and-scaling, frame-timing-manager, rendering-profiler-gpu-tools); elsewhere e-books are named inline without URL
- Unity docs cited with docs.unity.com/en-us/engine/6000.6/... URLs
- Cross-links: relative markdown links, '../category/file.md'; validator checks local link targets
- Code in ```csharp fences with terse trailing comments; some files use arrows and emoji (✅ ⚠️ ❌) as verdict markers
- Content preservation: evals/content-preservation.json holds SHA-256 prefixes of every line of the 37 pre-split reference files; validator requires each line to exist verbatim somewhere in the docs (link targets ignored). Hash-locked lines in scope: job-system 27/29, burst 8/8, batch-job-apis 7/7, main-thread-scheduling 16/16, ecs-dots 7/15, benchmarkdotnet 32/32, unity-performance-testing 18/18, measurement-traps 10/10, five-iron-rules 7/7, perf-acceptance-criteria 8/8, perf-regression-guardrails 5/5, memory-leak-snapshots 5/5, profiler-marker 14/16, diagnosis-tree 12/14, frame-budgets 12/21, cpu-vs-gpu-bound 9/13, capture-procedure 6/14, profiling-tools 11/27; files added later (ecs-systems, job-rules-and-scaling, dots-2022-lts-ecosystem, deep-profiling, profiler-practice, memory-budgets, profiling-cadence, project-auditor, frame-timing-manager, rendering-profiler-gpu-tools) are free to edit. Fixing a locked line means updating the eval file too
- Evidence notation: numbers inline with attribution ('Unity's DOTS e-book', 'the e-book suggests'); no evidence-level field (research/TASK.md proposes E0-E5 and extra classes: conditional, benchmark-dependent, backend-specific, architecture-specific, experimental)

### Gaps
- Backend-aware benchmarking: no method to benchmark on Unity Mono, IL2CPP release players and Burst separately; BenchmarkDotNet results (CoreCLR/RyuJIT) are presented without a transfer caveat
- Codegen verification per backend: inspecting IL2CPP generated C++ (il2cppOutput) and native disassembly, Mono JIT output, Burst Inspector targets/options (SSE2/SSE4/AVX2/NEON, LLVM IR, branch flow)
- Architecture-specific disassembly reading: only x86-64 AVX patterns given; nothing for ARM64/NEON or Wasm
- CPU hardware counters methodology: cache misses, branch mispredicts, IPC, memory bandwidth, roofline (perf, simpleperf, VTune, uProf, Instruments CPU counters)
- Benchmark statistics: confidence intervals, outlier handling, min vs median, run counts, significance tests, variance baselines for CI thresholds
- Benchmark input design: hot vs cold cache, data distributions, branch predictability, aligned vs unaligned, small/medium/large sizes beyond [Params]
- Timer and clock discipline: Stopwatch/realtimeSinceStartupAsDouble/ProfilerUnsafeUtility timestamps, resolution, CPU frequency scaling and turbo pinning, thread affinity, big.LITTLE and P/E cores
- Burst numerics and codegen controls: FloatMode/FloatPrecision, determinism limits, math.fma/rsqrt precision, OptimizeFor, DisableSafetyChecks
- Burst aliasing and hints: [NoAlias], Aliasing.ExpectNotAliased, Hint.Likely/Unlikely/Assume, Loop.ExpectVectorized, SkipLocalsInit in Burst
- Burst intrinsics and dispatch: Unity.Burst.Intrinsics X86/Arm, v128/v256, IsXSupported runtime dispatch; per-platform Burst AOT target CPU settings
- Burst direct-call of static methods vs function pointers vs jobs (current recommendation and costs)
- Low-level job concurrency: Interlocked in Burst, NativeReference/UnsafeAtomicCounter, per-thread accumulation via [NativeSetThreadIndex] / JobsUtility.ThreadIndexCount, memory ordering
- Job System API gaps: IJobFor, IJobParallelForBatch/Defer, ScheduleBatchedJobs, CombineDependencies, ParallelWriter, [WriteOnly], [NativeDisableParallelForRestriction], NativeArrayOptions.UninitializedMemory, innerloopBatchCount choice, JobWorkerCount tuning
- Unmanaged memory layout for jobs: NativeArray alignment, UnsafeUtility.Malloc/MemCpy alignment, SoA in NativeArrays, cache-line size per architecture (64 vs 128 bytes on Apple silicon), prefetch
- Generic Burst jobs: RegisterGenericJobType and AOT/IL2CPP generic instantiation constraints
- Unsafe interop inside jobs: GetUnsafePtr/GetUnsafeReadOnlyPtr, ConvertExistingDataToNativeArray, safety handles, pinning managed arrays for jobs
- Safety-check and leak-detection overhead in Editor measurements (Jobs > Leak Detection, Burst Safety Checks, collections checks)
- WebGL/Wasm constraints for jobs, threads and Burst SIMD
- ECS low-level: enableable components, EntityCommandBuffer, chunk iteration and ComponentLookup random-access cost, change filters, shared-component fragmentation, Entities 6.x API changes
- Mono vs IL2CPP runtime differences relevant to measurement: Mono JIT warm-up, IL2CPP lazy static class init, GC (Boehm, incremental) timing effects on benchmarks

### Duplicates
- Native* vs Unsafe* checks: job-system.md line 37 and job-rules-and-scaling.md line 12
- Allocator lifetimes (Temp/TempJob/Persistent): job-system.md, ecs-systems.md, job-rules-and-scaling.md, zero-gc/frame-data-structures.md
- Burst speed sources and Unity.Mathematics preference: burst.md, job-rules-and-scaling.md, span-simd-concurrency/simd.md Route C, compiler-runtime/optimization-ladder.md L4
- CompileSynchronously advice: burst.md and unity-performance-testing.md
- Hybrid GameObject+ECS pattern and sync cost: ecs-dots.md and dots-2022-lts-ecosystem.md
- DOTS package list: dots-2022-lts-ecosystem.md and packages/dots-performance.md
- Awaitable.BackgroundThreadAsync: main-thread-scheduling.md and gc-allocation/coroutines-async.md
- Worker thread count: job-rules-and-scaling.md (one per extra core) conflicts with span-simd-concurrency/concurrency-async.md (physical core count)
- Instrumentation distortion (call-heavy code looks costlier): capture-procedure.md, deep-profiling.md, profiler-practice.md, profiler-marker.md
- GC.Alloc sample time is artificial: capture-procedure.md and profiler-marker.md
- Call Stacks toggle as cheaper than deep profiling: capture-procedure.md and deep-profiling.md
- CPU/GPU marker table and WaitForJobGroupID advice: cpu-vs-gpu-bound.md, diagnosis-tree.md, profiler-practice.md
- FrameTimingManager delay/release/OpenGL ES notes: cpu-vs-gpu-bound.md, frame-timing-manager.md, profiling-tools.md (Frame Timing Stats)
- Frame budget numbers and acceptance columns: perf-acceptance-criteria.md, frame-budgets.md, five-iron-rules.md rule 4
- Benchmark traps (dead code, warm-up, [Params]): benchmarkdotnet.md and measurement-traps.md; DisassemblyDiagnoser also in compiler-runtime/inlining.md
- CI performance assertions: unity-performance-testing.md, perf-regression-guardrails.md, zero-gc/ci-allocation-assertions.md

## knowledge/gc-allocation/ (13 topics + INDEX) and knowledge/zero-gc/ (16 topics + INDEX), Unity-Performance plugin, audited for extension with general C#/.NET and low-level perf rules targeting Unity 6.6 (C# 9, .NET Standard 2.1, Mono, IL2CPP, Burst). Read-only; nothing edited.

### knowledge/gc-allocation/INDEX.md: GC allocation sources

Classification: none (index)

Techniques:
- Lists 13 topics with keyword tails
- 'Open only the topics that match the task' routing line

Issues:
- Index titles differ from file H1s: 'Boxing' vs boxing.md H1 'C# code-level optimization: zero GC on hot paths'; 'Full-set coverage...' vs H1 'Allocation axes: cover the full set'
- Two overlapping coroutine entries (coroutines-async, coroutine-cost-lifetime) and two GC entries (gc-strategy, gc-modes-heap-behavior) split by source era, not by topic
- Order is chronological (pre-split topics first, newer 6000.6-manual topics appended), not grouped by subject

### knowledge/gc-allocation/boxing.md: C# code-level optimization: zero GC on hot paths (### 1. Boxing)

Classification: untagged; bold unconditional target 'GC Alloc = 0 B/frame' (HARD RULE elsewhere)

Techniques:
- Hot path definition: Update/FixedUpdate, coroutine loops, UI, network, spawn peaks
- Target 0 B/frame on hot paths; readability first elsewhere
- Value type to object/interface conversion boxes
- Concatenation "hp:" + 10 claimed to box int
- Debug.Log(object) parameter boxes value types
- Enum dictionary keys box on old Mono default comparer
- Non-overridden struct Equals/GetHashCode boxes via ValueType
- List<T> as non-generic IEnumerable listed as boxing
- Fix: generic APIs, concrete types, cached strings/StringBuilder
- Custom IEqualityComparer<TEnum> for legacy runtimes

Issues:
- Legacy pre-split structure: H1 is the old reference title, '## 1. Complete inventory' + '### 1. Boxing' numbering, double blank line L2-3; title does not match index entry 'Boxing'
- L15 '"hp:" + 10 // int boxed, then ToString' likely outdated: current Roslyn (Unity 6.6 compiler) emits int.ToString() + string.Concat(string,string), no box (still allocates strings). Verify IL on 6.6; by contrast C# 9 interpolation $"{int}" DOES box via string.Format (not stated)
- L17/L23-25 enum-key condition 'old Mono runtimes / legacy projects' is moot for Unity 6.6 (.NET 3.5 scripting runtime removed in 2019.x); claim that Mono/IL2CPP EqualityComparer<TEnum>.Default no longer boxes is unsourced: measure on 6.6 Mono and IL2CPP
- L19 wrong: assigning List<T> (a class) to IEnumerable is a reference conversion, not boxing; the allocation is the boxed enumerator when foreach runs over the interface
- Fix for struct Equals/GetHashCode omits implementing IEquatable<T> (what EqualityComparer<T>.Default uses) and ValueType.Equals reflection slow path
- Missing boxing sources: string.Format/params object[], Enum.HasFlag/ToString on Mono/IL2CPP, struct via interface-typed parameter (only in extension-methods topic), is/pattern match through interface
- Hot-path definition duplicated (differs slightly from rules/unity-csharp-core.md, which adds 'any path every interaction goes through')
- No sources; all 19 non-blank lines are content-preservation-locked

### knowledge/gc-allocation/closures-delegates.md: ### 2. Closures and delegates

Classification: untagged

Techniques:
- Capturing lambda allocates closure class plus delegate per call
- AddListener with capturing lambda allocates every time
- Cache non-capturing Comparison in static readonly field
- Reusable IComparer<T> class carrying data in fields
- Keep subscribe/unsubscribe off hot paths
- C# 9 static lambdas reject accidental capture

Issues:
- L6 attribution wrong: list.Sort((a,b)=>a.cost-b.cost) is non-capturing, Roslyn already caches it in a static field; any per-call allocation comes from List<T>.Sort(Comparison<T>) itself (Unity's Mono/referencesource BCL wraps it in a new FunctorComparer per call, likely also IL2CPP). So the L9 static-readonly fix likely does not remove the allocation; Sort(IComparer<T>) with a cached comparer does. Verify on 6.6
- Comparer a.cost - b.cost overflows for large/negative ints; use CompareTo
- Closure mechanics missing: display class allocated at scope entry even when the lambda branch is not taken; capturing only `this` allocates a delegate but no closure class
- Method-group-to-delegate allocation not covered here (only in enumerator-boxing-coverage.md); important because Unity 6.6 is C# 9: C# 11 static method-group caching is unavailable
- Static local functions (C# 8) as non-allocating alternative when not converted to a delegate: missing
- Legacy '### 2.' numbering; no sources; fully content-preservation-locked

### knowledge/gc-allocation/coroutine-cost-lifetime.md: Coroutine cost and lifetime

Classification: untagged

Techniques:
- Code before first yield runs inside StartCoroutine
- Rest runs from DelayedCallManager in main loop
- Start-up overhead plus heap state object for locals
- Fewer, longer coroutines; nested ones cost more memory
- One long-lived yield-null loop over repeated starts
- Per-frame never-waiting coroutine: Update/LateUpdate is faster
- Coroutines are not threads; use jobs or Awaitable
- Stop rules: inactive GameObject or destroyed MonoBehaviour
- enabled=false does not stop coroutines
- StopCoroutine/StopAllCoroutines to release captured references
- yield return Awaitable.WaitForSecondsAsync works; Awaitable<T> unsupported
- Unity APIs main-thread only; Awaitable over Task
- Edit mode requires ExecuteAlways; Editor Coroutines package
- Profile with Deep Profiling in CPU Usage module

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/scripting/coroutines-section/coroutines-analyzing
- https://docs.unity.com/en-us/engine/6000.6/manual/scripting/coroutines-section/coroutines
- https://docs.unity.com/en-us/engine/6000.6/manual/scripting/programming-distribute-work-threads
- https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/scripting-backends/mono

Issues:
- 'a compiler-generated heap object for locals that survive a yield' is imprecise: the iterator object is allocated on every call of the iterator method regardless of locals; locals just become its fields
- Stop rule says 'activeSelf false'; deactivating a parent (activeInHierarchy false) also stops it (OnDisable path). Verify and widen
- 'Mono backend' bullet label is wrong condition: main-thread-only Unity APIs and Awaitable-vs-Task apply to IL2CPP too
- Missing: Awaitable instances are pooled, so never await one twice or keep it after completion
- No classification tag

### knowledge/gc-allocation/coroutines-async.md: ### 7. Coroutines and async

Classification: untagged

Techniques:
- new WaitForSeconds per iteration allocates; cache it
- yield return 0 and new WaitForEndOfFrame allocate
- yield return null allocates nothing
- Unity 6 Awaitable: pooled async, NextFrameAsync, BackgroundThreadAsync
- UniTask: allocation-free PlayerLoop-driven async/await
- Pick one async framework, don't mix

Issues:
- 'Unity 2021+, universal: UniTask' version floor unsourced (UniTask README states an older minimum); verify
- 'Awaitable ... replacing coroutines' overstated: coroutines are not deprecated
- 'pick one, don't mix' unconditional opinion without trade-off
- Returning to main thread named but Awaitable.MainThreadAsync not named; no single-await/pooling caveat
- 'allocation-free' for UniTask is a README claim (after pool warm-up), not conditioned
- Duplicates coroutine-cost-lifetime.md, library-selection.md UniTask/Awaitable rows, unity-api/antipatterns-b10-b17.md #13, csharp-rules/write-zero-alloc-pools-boxing-logging.md coroutines bullet
- Legacy '### 7.' numbering; no sources; fully content-preservation-locked

### knowledge/gc-allocation/enumerator-boxing-coverage.md: Allocation axes: cover the full set

Classification: untagged (method rule for self-checks)

Techniques:
- Coverage claims must check the full set, not familiar classes
- List<T>/Dictionary struct enumerators do not box
- Transform children foreach allocates an enumerator
- ArrayList/Hashtable and non-generic IEnumerable allocate enumerators
- Test: can the static type supply a struct enumerator
- Closure axis includes method-group-to-delegate conversion
- String axis includes ToString, Join, Replace

Issues:
- Title differs from index entry 'Full-set coverage: non-generic enumerators, method groups, string family'
- Single dense paragraph; the method-group fact belongs in closures-delegates.md (only stated here)
- Missing fix for Transform: childCount + GetChild(i) (stated only in csharp-rules)
- No sources; 1 of 2 lines content-preservation-locked

### knowledge/gc-allocation/extension-methods-hot-paths.md: Extension methods on hot paths

Classification: untagged

Techniques:
- Interface-typed this on struct receivers boxes
- Generic constraint where T : struct, IShape avoids boxing
- Large structs passed by `this in`
- in receiver must be readonly struct to avoid defensive copies
- AggressiveInlining only when measurement shows the call matters
- No LINQ/closures/hidden allocations inside hot extensions

Issues:
- 'Large structs' threshold undefined here (other topics say >16 B); missing trade-off that `in` on small structs adds indirection
- Missing IL2CPP condition: value-type generic instantiations are fully specialized (code size), see il2cpp-generics-limits
- Duplicates csharp-rules/csharp-language-rules.md rule 2 and design/reuse-and-extensions.md (split source)
- No sources

### knowledge/gc-allocation/gc-modes-heap-behavior.md: GC modes and heap behavior (Unity 6 manual)

Classification: untagged

Techniques:
- GC runs when an allocation cannot fit; heap grows otherwise
- 1 KB/frame at 60 FPS = 3.6 MB/minute garbage
- Target 0 B per frame, or close
- Drop references early during long loads
- Incremental GC default; uses idle time with VSync/targetFrameRate
- Without frame cap pass remaining frame time to GC API
- Incremental not supported on Web
- Write barriers cost; churn can force full non-incremental fallback
- Measure with and without incremental GC
- Non-incremental: whole-heap stop, hundreds of ms, non-compacting
- GCMode.Manual: GC.Collect and CollectIncremental still work
- GCMode.Disabled: GC.Collect no-op; pre-allocate or OOM

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/garbage-collector
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/incremental-garbage-collection
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/disabling-garbage-collection

Issues:
- 'pass it to the GC API yourself' does not name GarbageCollector.incrementalTimeSliceNanoseconds / CollectIncremental(nanoseconds)
- Target wording '0 B per frame, or close' is softer than boxing.md's hard '= 0 B/frame'
- Boehm-specific facts (non-compacting, heap growth) not tagged with a backend condition; a future CoreCLR-based Unity runtime would change them
- Duplicates gc-strategy.md (incremental, Disabled) and mopping-up-spikes.md

### knowledge/gc-allocation/gc-strategy.md: ## 4. The GC strategy itself

Classification: untagged

Techniques:
- Control peak over mean: peak is lifetime footprint
- Allocate large blocks before small during loading
- Incremental GC treats spikes, not allocation volume
- Incremental write-barrier overhead up to ~1 ms/frame
- Keep incremental unless profiling proves otherwise; Profile Analyzer
- Deliberate GC.Collect on loading/results screens
- GCMode.Disabled only for L3 with restore point

Sources:
- 'Tencent UPA framing' / 'UPA's official anti-fragmentation strategy' (named, no URL)

Issues:
- L3 unconditional and likely inaccurate: 'Mono/Boehm memory pool only grows and never shrinks'. Unity's manual says empty heap sections are eventually released to the OS on most platforms, at unreliable intervals; also conflicts in degree with memory-layout/cost-model.md ('almost never')
- '~1 ms per frame' figure unsourced
- UPA citations have no URL; 'large before small' is Boehm-specific without backend condition
- GC.Collect under incremental mode is a full blocking collection; GarbageCollector.CollectIncremental alternative not mentioned
- '## 4.' legacy numbering; duplicates gc-modes-heap-behavior.md, mopping-up-spikes.md, memory-layout/cost-model.md; fully content-preservation-locked

### knowledge/gc-allocation/linq-iterators.md: ### 3. LINQ and iterators

Classification: untagged; 'banned' (HARD-RULE wording)

Techniques:
- LINQ banned on hot paths
- Where/Select/Any/First/ToList allocate enumerators, delegates, results
- yield return method allocates a state machine per call
- Use for loops plus reused List
- foreach over concrete List/array/Dictionary allocates nothing
- foreach over IEnumerable<T>/IList<T> boxes the enumerator
- Hot-path parameters take concrete types

Issues:
- 'all allocate' overstated: e.g. First()/Count() on IList<T>/ICollection<T> take fast paths, and non-capturing predicates are cached; the ban is still a valid policy but the claim is unconditional
- No cross-link to ZLinq (library-selection.md) as the measured alternative
- Missing: Queue/Stack/HashSet/LinkedList struct enumerators, NativeArray/Span foreach, List<T>.ForEach/RemoveAll/Find delegate costs
- Legacy '### 3.' numbering; no sources; fully content-preservation-locked

### knowledge/gc-allocation/managed-allocation-checklist.md: Managed allocation checklist: arrays, params, reflection, strings

Classification: untagged

Techniques:
- Pass caller-allocated array instead of returning new arrays
- Return preallocated static empty array
- Unity array-returning APIs copy per access; cache before loop
- Animator.parameters to parameterCount + GetParameter
- Renderer.sharedMaterials to GetSharedMaterials
- Hoist Input.touchCount out of loop condition
- Arrays over 10,000 elements burden GC; use NativeArray
- params allocates an array per call; use overloads
- Boxing signs: Box(...) in traces, box in IL
- Split static label and number into two text objects
- Reflection objects cached forever; avoid GetTypes/GetMethods at runtime
- Editor-time type scan stored in asset or generated Type[]

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/optimizing-code-managed-memory/arrays
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/optimizing-code-managed-memory/reference-types
- https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/gc-avoid-reflection

Issues:
- Large-array bullet is Boehm-specific and omits the element-type condition (pointer-free primitive arrays are not scanned as pointers); 10,000 threshold as written needs a check against the manual
- params: zero-argument calls use Array.Empty (no allocation); C# 13 params collections unavailable in Unity 6.6, not stated
- 'Compilers and IDEs do not warn' contradicts zero-gc/analyzer-severity.md (HAA, Rider allocation viewer); true only without analyzers
- Array.Empty<T>() not named
- Duplicates unity-api-allocations.md (array APIs) and strings.md

### knowledge/gc-allocation/pooling.md: ### 6. Object lifecycle: pooling

Classification: untagged

Techniques:
- UnityEngine.Pool.ObjectPool<T> for frequent Instantiate/Destroy
- ListPool<T>.Get(out) in using auto-returns
- DictionaryPool/HashSetPool/GenericPool family
- ArrayPool<T>.Shared for byte[] buffers
- Acceptance: warm-up, cap, full return-path coverage
- Warm-up via Object.InstantiateAsync on 2022.3.20+
- collectionCheck: Debug.isDebugBuild (O(n) scan per Release)
- Self-releasing objects hold IObjectPool<T> reference
- actionOnDestroy runs past maxSize and on Clear/Dispose
- Release as soon as object stops mattering

Issues:
- Sample defaultCapacity: 32 does not prewarm (only sizes the internal stack); explicit Get/Release warm-up not stated, though acceptance demands warm-up
- ArrayPool<T>.Shared in Unity's BCL likely does not pool arrays above 1,048,576 elements (older corefx bucket limit; .NET 6 raised it): renting larger allocates every time. Verify on 6.6
- Missing: ObjectPool/collection pools are not thread-safe; LinkedPool<T> alternative
- Duplicates zero-gc/pool-family.md, csharp-rules pools bullet, design/patterns-creation.md, rules/unity-csharp-core.md
- Legacy '### 6.' numbering; no sources; 16/21 lines content-preservation-locked

### knowledge/gc-allocation/strings.md: ### 4. Strings

Classification: untagged

Techniques:
- No per-frame concatenation or interpolation for text
- Dirty check plus reused StringBuilder into TMP SetText(StringBuilder)
- TMP SetText("Gold: {0}", gold) formats without a string
- ZString for heavy concatenation
- Ordinal comparison to avoid culture-sensitive cost

Issues:
- Ordinal advice misapplied: string.Equals(a,b) and == are already ordinal; culture cost applies to Compare/StartsWith/EndsWith/IndexOf(string)
- TMP SetText(string, float) converts int to float: values above 2^24 (16,777,216) lose precision; condition missing
- Missing C# 9 fact: $"{int}" compiles to string.Format with boxed args (no C# 10 interpolated string handlers in Unity 6.6)
- Missing Span routes available in .NET Standard 2.1: int.TryFormat(Span<char>), string.Create, TMP SetCharArray
- Duplicates zero-gc/string-system.md, csharp-rules strings bullet, span-simd-concurrency/string-parsing.md
- Legacy '### 4.' numbering; no sources; fully content-preservation-locked

### knowledge/gc-allocation/unity-api-allocations.md: ### 5. Hidden allocations in Unity APIs

Classification: untagged

Techniques:
- RaycastAll/OverlapSphere to NonAlloc with preallocated buffer
- GetComponents<T>() to GetComponents(List<T>)
- Mesh.vertices to GetVertices(List) or Advanced Mesh API
- tag/name allocate; CompareTag, cache name
- Input.touches to GetTouch(i)+touchCount or Input System
- Animator string parameters to static readonly StringToHash ids
- Shader.PropertyToID + MaterialPropertyBlock for material params
- Camera.main cached internally since 2020.2; still cache
- Cache Transform; GetPositionAndRotation or TransformAccessArray

Issues:
- MaterialPropertyBlock advice unconditional and outdated for Unity 6.6 URP/HDRP: an MPB breaks SRP Batcher/GPU Resident Drawer compatibility; contradicts rules/unity-csharp-core.md HARD RULE (MPB only in Built-in RP or explicit instancing)
- 'material.SetColor ... + material instantiation': instantiation comes from accessing renderer.material, not SetColor on a shared material
- Physics2D *NonAlloc methods are deprecated in recent Unity (use Physics2D overloads with results array/List); table does not distinguish 2D/3D; batched RaycastCommand not mentioned
- Missing Unity 6 APIs: CompareTag(TagHandle), FindObjectsByType (FindObjectsOfType obsolete), TryGetComponent (Editor null GetComponent allocates)
- Duplicates unity-api/antipatterns-b1-b9.md #1/#7/#9, antipatterns-b10-b17.md #10, managed-allocation-checklist.md
- Legacy '### 5.' numbering; no sources; fully content-preservation-locked

### knowledge/zero-gc/INDEX.md: Zero-GC architecture

Classification: none (index)

Techniques:
- Lists 16 topics: tiers, patterns, libraries, guardrails
- 'Open only the topics that match the task' routing line

Issues:
- Index titles differ from several H1s (commitment-tiers, pool-family, library-adoption, analyzer-severity) which keep the pre-split reference titles

### knowledge/zero-gc/allocation-free-events.md: §3 Allocation-free events and callbacks

Classification: untagged

Techniques:
- event/Action += and -= reallocate delegates
- Interface callback plus preallocated listener list
- Struct events passed by in
- Broadcast via for loop; reverse iteration or deferred removal
- Generic static Channel<T> keyed by message type
- Cached delegate field; static lambda with explicit state
- Ring command queue with switch dispatch for lockstep

Issues:
- 'allocates a new delegate array on every += / -=' overstated: the first subscription stores the delegate without Combine; removal to zero/one target does not build a new list
- Channel<T> static state survives play sessions when domain reload is off (repo rules state off is the 6.6 Play default); reset requirement missing (see csharp-rules/static-reset-no-domain-reload.md)
- Pattern C: storing a deferred (TState, TArg) call without boxing needs a generic struct queue; not addressed
- `in` for small structs gives no gain; size condition missing
- Missing UnityEvent costs; no thread-safety note
- '§3' collides with pr-checklist.md '§3' (two pre-split numbering sequences)
- Duplicates closures-delegates.md, csharp-rules closures bullet, library-selection-more.md MessagePipe; no sources; fully content-preservation-locked

### knowledge/zero-gc/analyzer-severity.md: Zero-GC guardrails ... §1 Authoring time: tiered Roslyn Analyzer severity

Classification: untagged

Rule IDs: UNT0028 (external analyzer id), UNT0022 (external), HAA0301 (external), HAA0101 (external), HAA0601 (external)

Techniques:
- Three defense lines: Analyzer, CI assertions, review checklist
- Microsoft.Unity.Analyzers UNT perf rules project-wide
- Heap allocation analyzers flag implicit allocations in IDE
- EditorConfig severity per directory: error/warning/none
- Example .editorconfig for closure, params, boxing rules

Issues:
- 'error (it won't compile)' holds only if the analyzer runs in Unity's compilation (DLL imported with RoslynAnalyzer label, scoped to asmdef) and Unity honors the severity config; IDE-only analyzers never block Unity builds. Condition missing
- ClrHeapAllocationAnalyzer maintenance status not stated (verify; it may be archived); no mention of alternatives or Roslyn version compatibility
- 'single most important tool' unconditional opinion
- H1 is the pre-split guardrails reference title; no sources; fully content-preservation-locked

### knowledge/zero-gc/ci-allocation-assertions.md: §2 Commit time: CI allocation assertions

Classification: untagged

Techniques:
- EditMode test: warm-up then GC.GetAllocatedBytesForCurrentThread delta == 0
- PlayMode Performance test with Measure.Scope and GC sample group
- Plain variant: GC.CollectionCount(0) unchanged over 600 frames
- Count only after warm-up
- Prove measured path ran: counters per branch
- Canary allocation must make the test fail
- Every L2/L3 system ships an allocation assertion
- Run on IL2CPP CI target at least daily
- Threshold assertions transitional with TODO and expiry

Issues:
- GC.GetAllocatedBytesForCurrentThread support/accuracy on Unity Mono (Boehm) and IL2CPP unverified; the canary mitigates, but the doc should state it
- Unity Test Framework's built-in Is.Not.AllocatingGCMemory() constraint not mentioned
- PlayMode sample is a placeholder comment, not runnable; Performance Testing API names inexact ('Sample GC()')
- CollectionCount variant can false-pass: allocations need not trigger a collection within 600 frames (heap headroom); condition missing
- Missing Editor vs player conditions: EditMode runs Mono JIT in Editor (code optimization mode, Editor-only allocations)
- Duplicates commitment-tiers.md and mopping-up-spikes.md acceptance; no sources; fully content-preservation-locked

### knowledge/zero-gc/commitment-tiers.md: C# zero-GC engineering plans (## 1. Target tiers)

Classification: untagged; 'non-negotiable acceptance criteria'

Rule IDs: L1, L2, L3 (tier ids)

Techniques:
- Zero GC as declared commitment: target, acceptance, guardrail
- L1 peak controlled: allocation concentrated in loading
- L2 0 B/frame on hot paths; Profiler + CI green
- L3 zero after loading; GC can be off; soak test
- Declare tier first; L2 vs L3 order-of-magnitude cost
- Default: L2 plus localized L3

Issues:
- L3 intro lists 'params collections, interceptors' (C# 13 / C# 12 preview) as available techniques: not usable in Unity 6.6 (C# 9)
- L1 acceptance 'PerfDog PSS' is a third-party, Android-centric metric; no iOS/desktop equivalent
- 'Mono Reserved curve' is old Profiler naming (Unity 6: GC Reserved/Used Memory counters)
- 'order of magnitude' cost estimate unsourced
- H1 is the skill title, not the index title; no sources; fully content-preservation-locked

### knowledge/zero-gc/frame-data-structures.md: §6 Frame data structures (the skeleton for L3)

Classification: untagged

Techniques:
- Double buffer: read last frame, write this frame, swap
- SoA arrays with (index, generation) IDs
- Persistent NativeArray/NativeList reused after Clear
- TempJob disposed within 4 frames
- Async state-machine box only on real suspension
- ValueTask/UniTask synchronous completion allocates nothing
- Hot async must mostly complete synchronously, else polling/callbacks

Issues:
- Inconsistent with library-selection.md ('UniTask 0 B end to end'): UniTask pools suspended state machines after warm-up, so the 'must complete synchronously' rule is conditional on the async type
- Missing: Task<T> allocates even on synchronous completion except cached results; Awaitable pooling semantics
- No sources; fully content-preservation-locked

### knowledge/zero-gc/library-adoption.md: Choosing frontier zero-allocation libraries (2025–2026 ecosystem) / Library adoption discipline

Classification: untagged; 'hard gate'

Techniques:
- Official before third-party (Pool, Awaitable, Collections)
- Exclude libraries needing runtime Emit (IL2CPP/AOT gate)
- Source generators mark AOT friendliness
- Hot-path libraries must be source-controllable
- Minimal benchmark on your Unity version + IL2CPP

Issues:
- H1 time-stamped '2025–2026 ecosystem' will age
- 'source generator = AOT friendly' is a heuristic, stated as a marker without exception
- No sources; fully content-preservation-locked

### knowledge/zero-gc/library-combinations.md: Recommended combinations (by project profile) + Versions and maintenance status (mid-2026)

Classification: untagged

Techniques:
- Mobile L2: UniTask + ZString + Pool + ArrayPool
- Lockstep localized L3: add MemoryPack + SoA/NativeCollections
- UI/cinematics: LitMotion replaces DOTween; ZString to TMP
- UniRx codebase: migrate to R3, bare events on hot paths
- Cysharp suite maintained; defer to README requirements

Issues:
- 'cover 90% of allocation sources' unsourced number
- 'mid-2026' status snapshot needs a re-check date/owner
- MemoryPack Unity floor '2022.3 advisable' hedged, not sourced
- No sources; fully content-preservation-locked

### knowledge/zero-gc/library-selection-more.md: More Cysharp replacements (MIT, Unity-supported)

Classification: untagged

Techniques:
- Suggest library in one line; add only after yes
- Gains are README benchmarks; measure in project
- MessagePipe: 0 B publish; IL2CPP needs manual registration
- ObservableCollections: readonly ref struct change events
- ZLogger: 0 B UTF-8 logging; needs langVersion 10
- MasterMemory: read-only typed in-memory DB
- Ulid replaces Guid with 0 B parse/compare
- NativeCompressions: native LZ4/Zstandard with platform setup
- StructureOfArraysGenerator: byte[] with Span views per field
- NativeMemoryArray: native memory beyond Array.MaxLength
- Utf8StreamReader: UTF-8 lines without strings
- YetAnotherHttpHandler: HTTP/2 handler for gRPC
- UnitGenerator: readonly struct value objects
- Utf8StringInterpolation reaches Unity only via ZLogger

Sources:
- https://github.com/Cysharp/<name> READMEs (twelve libraries)

Issues:
- ZLogger requirement 'csc.rsp -langVersion:10' is an unsupported compiler override in Unity 6.6 (C# 9 official); risk not stated
- README benchmark numbers (4700x, 2x/10x) labeled but undated (no README version/date)
- File size 3.1 KB, near the 3584 B validator budget

### knowledge/zero-gc/library-selection.md: Selection table (mostly the Cysharp family — all MIT, source-generator-based, Unity-supported)

Classification: untagged

Techniques:
- UniTask: PlayerLoop driver, struct awaiter, IValueTaskSource pooling
- Awaitable: official pooled awaitable, narrower than UniTask
- ZString: struct builder into pooled UTF-16/UTF-8 buffer
- ZLinq: struct chained ValueEnumerable, 0 B chains
- MemoryPack: memory layout as wire format via source generator
- LitMotion: NativeArray + Jobs + Burst tweens
- R3: rewritten Observable replacing UniRx
- Unity.Collections native containers invisible to GC
- System.Buffers ArrayPool rent/return; slice rented length

Issues:
- Header overgeneralizes: UniTask and R3 are not source-generator-based; LitMotion is not Cysharp; Unity.Collections is under the Unity Companion License, not MIT
- 'UniTask 0 B end to end' is a README claim (after pool warm-up), unconditional here
- MemoryPack 'serialization ≈ memcpy' holds for unmanaged layouts only
- ArrayPool row misses the Unity BCL max pooled length condition (see pooling.md)
- ZLinq Unity version floor for drop-in source generator not stated
- File 3.3 KB near 3584 B budget; no sources (unlike library-selection-more.md); 12/13 lines content-preservation-locked

### knowledge/zero-gc/mopping-up-spikes.md: §7 Mopping up: spikes that remain after your own code is clean

Classification: untagged

Techniques:
- Isolate third-party SDK allocation: frequency, cache, load time
- Zero-alloc hot path as SDK admission criterion
- Deliberate GC.Collect on loading/results/pause windows
- L3: GCMode.Disabled in combat, restore + collect on exit
- Water-level fuse force-restores GC
- Soak acceptance: CollectionCount(0) delta 0, flat memory

Issues:
- Under GCMode.Disabled CollectionCount never increases, so the count criterion passes trivially; only the flat-memory criterion is meaningful there (not stated)
- Duplicates gc-strategy.md, runtime-water-level.md, commitment-tiers.md; no sources

### knowledge/zero-gc/pool-family.md: Zero-allocation architecture pattern library ... §1 The pool family

Classification: untagged; 'Hard rules'; one [DOTS] tag

Techniques:
- Single static Pools facade; scattered new banned
- GameObject, collection, byte, ring-buffer struct pools
- Always set maxSize cap; destroy past cap
- Clear reference fields on Release
- Debug Get/Release leak counting asserted on scene change
- Warm up to estimated peak during loading
- Dictionary<int, ObjectPool<GameObject>> keyed by prefab GetInstanceID
- ECS entities are not pooled [DOTS]

Issues:
- 'Only one pool API ... scattered new is banned' unconditional (not limited to hot paths) and not subordinate to project conventions
- GetInstanceID key: verify against Unity 6.x EntityId changes; keying by the prefab reference is simpler
- 'pooling entities is never really necessary' overstated: structural changes/sync points cost; enableable components are the usual alternative
- Static Pools facade needs reset when domain reload is off; not stated
- Duplicates gc-allocation/pooling.md and csharp-rules pools bullet; no sources; 18/20 lines content-preservation-locked

### knowledge/zero-gc/pr-checklist.md: §3 Review time: PR checklist

Classification: untagged

Techniques:
- New new on hot path: which buffer/pool tier
- Lambda capture: static lambda or explicit state
- LINQ, foreach over interface, params calls
- Strings: concat/interpolation/ToString; [Conditional] logging
- Boxing via object/interface/non-generic API; enum keys
- Pooled returns on all paths incl. try/finally; refs cleared
- Async points complete synchronously; UniTask/Awaitable vs Task
- Symmetric subscription, no anonymous += at runtime
- Third-party call clean in Profiler, recorded
- Guardrail coverage per change

Issues:
- Item 5 '(on older runtimes)' is a dead condition for Unity 6.6
- Item 9 'checking once is enough' should re-check on SDK version change
- Misses method-group delegate conversion (C# 9 has no caching)
- '§3' numbering collides with allocation-free-events.md; no sources

### knowledge/zero-gc/runtime-water-level.md: §4 Runtime backstop: production water-level monitoring

Classification: untagged

Techniques:
- Report per-scene allocation deltas in Development/beta builds
- GC-off window needs a memory water-level fuse
- Dashboard: assertion count, top-20 sites, Mono peak

Issues:
- ProfilerRecorder("GC.Alloc") is a marker (Development builds); the Release-available counter is 'GC Allocated In Frame' (ProfilerCategory.Memory), named elsewhere in measurement/memory-budgets.md
- GC.GetAllocatedBytesForCurrentThread covers the calling thread only; misses worker threads
- 'Mono peak' naming dated
- '§4' collides with string-system.md; no sources

### knowledge/zero-gc/serialization-packets.md: §5 Serialization and network packets (an all-Span pipeline)

Classification: untagged; 'banned' wording

Techniques:
- Read ReadOnlySpan<byte> with BinaryPrimitives LittleEndian family
- MemoryMarshal.Cast/Read onto structs: zero copy, zero parse
- Write into IBufferWriter<byte> or pooled buffer
- MemoryPack instead of hand-written reader/writer
- JSON/reflection serialization banned on hot paths
- Config tables binary, decoded once into struct arrays
- Reassembly buffers and resend queues as ring buffers

Issues:
- MemoryMarshal mapping lacks conditions: explicit struct layout/Pack, endianness (native order), unmanaged-only types, alignment
- Untrusted network input mapped without validation (lengths, enum ranges, bool bytes): trust-boundary condition missing
- 'byte[] exists only inside pools' unconditional
- Duplicates span-simd-concurrency/span-family.md and string-parsing.md; no sources

### knowledge/zero-gc/string-system.md: §4 The string system (the single largest source of GC)

Classification: untagged; 'banned' wording

Techniques:
- No new string produced at runtime (goal)
- Pre-generate invariant text at load
- Numeric string cache table, else TMP SetText/SetCharArray
- Composed text via template + ZString + dirty check
- Strip hot-path logs with [Conditional]
- String keys converted to int IDs at startup

Issues:
- Logging explanation wrong: in `if (log) Log($"{x}")` interpolation runs only when log is true; the real trap is interpolation at the call site of a Log that checks internally (csharp-rules version is correct)
- [Conditional("DEBUG")] lacks the caveat (in csharp-rules) to verify the symbol is undefined in Release player builds; prefer a project-owned symbol
- `string[] numberCache = ["0".."9999"]` uses C# 12 collection-expression-like pseudo syntax, invalid in C# 9; resident memory cost of 10,000 strings not stated
- 'single largest source of GC' unsourced, unconditional
- TMP float precision above 2^24 condition missing
- Duplicates gc-allocation/strings.md; no sources

### knowledge/zero-gc/three-tier-buffers.md: §2 The three-tier buffer strategy

Classification: untagged

Techniques:
- Tier 1 stackalloc Span for ≤512 B within frame
- No repeated large stackalloc in loops
- Async methods cannot hold stackalloc; hoist synchronous core
- Tier 2 ArrayPool.Shared or collection pool, return in finally
- Slice rented array to real length
- Tier 3 resident preallocation with double buffer
- Public APIs take Span; storage chosen internally

Issues:
- 512 B threshold unsourced; no stack-size condition per platform/thread (job workers, mobile IL2CPP threads)
- stackalloc inside a loop is never freed until method return: should be 'never', not 'not repeatedly large'
- 'KB–MB scale' ArrayPool tier misses Unity BCL max pooled length (~1 MB elements)
- SkipLocalsInit (needs self-defined attribute in .NET Standard 2.1 + unsafe) not linked
- Near-verbatim duplicate of memory-layout/advanced-allocation.md 'Tiered buffer strategy', csharp-rules temp-memory bullet, rules/unity-csharp-core.md, compiler-runtime/function-pointers.md 512 B cap; no sources

### Conventions
- Two-level index: knowledge/INDEX.md links each category INDEX.md; each category INDEX.md = H1, one summary sentence ending 'Open only the topics that match the task.', then '- [Title](file.md): keyword tail' per topic. scripts/validate-skills.cjs fails if a folder file is not linked from its INDEX
- Size budgets enforced by scripts/validate-skills.cjs: topic files ≤3584 B (except workflows), category INDEX ≤2560 B, top INDEX ≤3072 B, rules/unity-csharp-core.md ≤3584 B. README states 0.5–3.5 KB, median 2.2 KB, 'one technique or rule each'
- Content preservation: evals/content-preservation.json holds SHA-256 prefixes of every non-blank line of the pre-split skill references; the validator requires each line to stay verbatim (trailing whitespace trimmed, link targets emptied) somewhere in skills/, knowledge/, rules/, README.md or MIGRATION.md. Locked lines in scope: all lines of boxing, closures-delegates, coroutines-async, gc-strategy, linq-iterators, strings, unity-api-allocations, allocation-free-events, analyzer-severity, ci-allocation-assertions, commitment-tiers, frame-data-structures, library-adoption, library-combinations, mopping-up-spikes, pr-checklist, runtime-water-level, serialization-packets, string-system, three-tier-buffers; pooling 16/21, pool-family 18/20, library-selection 12/13, enumerator-boxing-coverage 1/2. Free to edit: coroutine-cost-lifetime, extension-methods-hot-paths, gc-modes-heap-behavior, managed-allocation-checklist, library-selection-more, both INDEX.md. Rewording a locked line requires keeping the original elsewhere or updating the JSON
- Two generations of files: pre-split files keep legacy headings and numbering ('### 1. Boxing', '## 4.', '§1'–'§7', H1s from the old reference), so heading levels vary (H1/H2/H3) and § numbers collide (§1 pool-family/analyzer-severity, §2 three-tier-buffers/ci-allocation-assertions, §3 allocation-free-events/pr-checklist, §4 string-system/runtime-water-level); newer files use a plain '## Title' H2
- Newer files open with a pointer line to the sibling topic ('Strategy and tiers: [..](..)', 'Split from [..]') and end with 'Sources: ' plus comma-separated bare URLs (Unity manual pinned to docs.unity.com/en-us/engine/6000.6/...; Cysharp README pattern). Pre-split files have no sources
- Body style: bullets with bold lead-in ('**Name**: explanation'), Markdown tables for option/replacement maps, csharp code blocks with ✗/✓ comment markers, inline version conditions ('on 2022.3.20+', 'Unity 6 / 2023.1+', 'C# 9+')
- Classification tags [HARD RULE]/[DEFAULT] are used in csharp-rules/, algorithms/ and rules/unity-csharp-core.md (defined in csharp-rules/precedence-and-applicability.md: HARD RULE fails review, DEFAULT yields to project convention) but are absent from both scope folders; strength is expressed in prose ('banned', 'Hard rules', 'non-negotiable', 'hard gate'). Only condition tag present: '**[DOTS]**' in pool-family.md
- No internal rule IDs anywhere in knowledge/; only external analyzer IDs (UNT0028, UNT0022, HAA0101/0301/0601) and tier IDs L1–L3 (commitment tiers) and L0–L5 (optimization ladder, other folder)
- Evidence notation: 'Gain (README)' column for vendor claims, inline attributions without URL ('the Tencent UPA framing'), '(Unity 6 manual)' in a heading, relative Markdown cross-links to other categories (../compiler-runtime/..., ../workflows/...)
- Memory note in user context: plugin repo must stay project-agnostic, and perf rules must state conditions and trade-offs, not universal cost rankings

### Gaps
- C# 9 limits in Unity 6.6 not stated as rules: no interpolated string handlers (C# 10), so $"{int}" is string.Format with boxed args; no static method-group delegate caching (C# 11); no params Span/collections (C# 13); no collection expressions (C# 12); no Span locals in async/iterators
- Struct equality and hashing: IEquatable<T>, custom IEqualityComparer<T>, ValueType.Equals reflection/boxing path, System.HashCode.Combine (netstandard2.1), hash quality for Dictionary/HashSet keys
- Enum costs on Mono/IL2CPP: HasFlag, ToString, GetValues, Parse boxing/allocation; `where T : Enum` with UnsafeUtility.As for conversion
- Constrained calls: interface methods on generic struct T without boxing; struct IDisposable in using/foreach without boxing; custom struct and ref struct enumerators via pattern-based foreach
- Closure mechanics: display class allocated at scope entry, `this`-only capture, loop-variable capture, static local functions as non-allocating alternative
- Async internals in Unity: UnitySynchronizationContext Post allocations, Task vs ValueTask vs Awaitable allocation conditions, Awaitable single-await/pooling rule, CancellationToken registration cost, async void
- Exceptions and logging cost: throw allocation and stack trace capture, ThrowHelper pattern, Debug.Log stack trace cost (Application.SetStackTraceLogType)
- Unmanaged alternatives: Allocator.Temp/TempJob/Persistent cost model, NativeArrayOptions.UninitializedMemory, UnsafeUtility.Malloc, AllocatorManager/RewindableAllocator, UnsafeList, FixedString/FixedList as Burst-compatible zero-GC text and small collections
- Burst/HPC# allocation rules (no managed types, SharedStatic, collections in jobs) and allocation inside jobs
- Thread-safety of pools: ObjectPool/CollectionPool not thread-safe; ArrayPool.Shared per-thread caches; pools across job threads
- ArrayPool behavior in Unity's BCL: max pooled length, bucket sizes, ArrayPool.Create custom pools, MemoryPool<T>/IMemoryOwner
- Boehm GC internals vs backend: conservative stack scanning (false retention), stop-the-world of all managed threads, finalizers/WeakReference/GCHandle costs, no generations/LOH, heap section release, GC.TryStartNoGCRegion support; conditions for a future CoreCLR runtime
- Interop and marshalling allocations: P/Invoke string marshalling, why native-bound Unity properties (name, tag) allocate, blittable structs, pinning (free on non-moving Boehm, not on a moving GC)
- Measurement APIs: UTF Is.Not.AllocatingGCMemory(), ProfilerRecorder 'GC Allocated In Frame', Memory Profiler allocation call stacks; Editor vs player differences (code optimization mode, Editor-only allocations)
- Collection internals: Dictionary/HashSet resize garbage, SortedX/LinkedList node allocations, ToArray copies, List<T>.Sort(Comparison) wrapper allocation on Mono BCL, RemoveAll/Find/ForEach delegates, string.Concat with >4 args allocating an array
- Value tuples vs Tuple/anonymous types; KeyValuePair; is/pattern matching through interfaces; GetType() calls
- Span-based text: int.TryFormat(Span<char>), string.Create, Encoding.UTF8 span overloads, TMP SetCharArray, number-cache memory trade-off
- IL2CPP allocation-relevant settings: full generic sharing ('Faster (smaller) builds') costs, value-type generic specialization code size, Mono vs IL2CPP enumerator/generic path differences (mentioned, never specified)
- Domain reload off: static pools, channels and caches in zero-GC infrastructure survive Play sessions and need reset (rule exists in csharp-rules, not linked from zero-gc)
- Low-level topics (CPU caches, SIMD, branch prediction, struct layout, numerics, concurrency primitives) are absent from both folders by design; they live in memory-layout/, compiler-runtime/, span-simd-concurrency/, so new rules there must cross-link instead of repeating allocation rules

### Duplicates
- zero-gc/three-tier-buffers.md ≈ memory-layout/advanced-allocation.md 'Tiered buffer strategy' ≈ csharp-rules/write-zero-alloc-strings-closures-buffers.md 'Temporary memory' ≈ csharp-rules/csharp-language-rules.md rule 1 ≈ rules/unity-csharp-core.md ≈ compiler-runtime/function-pointers.md (512 B cap)
- gc-allocation/strings.md ≈ zero-gc/string-system.md ≈ csharp-rules strings bullet ≈ span-simd-concurrency/string-parsing.md (ordinal comparison)
- gc-allocation/pooling.md ≈ zero-gc/pool-family.md ≈ csharp-rules/write-zero-alloc-pools-boxing-logging.md pools bullet ≈ design/patterns-creation.md object-pool row ≈ rules/unity-csharp-core.md ObjectPool clause
- gc-allocation/closures-delegates.md ≈ zero-gc/allocation-free-events.md pattern C ≈ csharp-rules closures bullet (event += reallocation) ≈ enumerator-boxing-coverage.md method-group sentence
- gc-allocation/coroutines-async.md ≈ coroutine-cost-lifetime.md ≈ zero-gc/library-selection.md UniTask/Awaitable rows ≈ unity-api/antipatterns-b10-b17.md #13 ≈ csharp-rules coroutines bullet
- gc-allocation/unity-api-allocations.md ≈ unity-api/antipatterns-b1-b9.md (#1 Camera.main/GetComponent, #7 NonAlloc, #9 StringToHash) ≈ antipatterns-b10-b17.md #10 (tag) ≈ managed-allocation-checklist.md array APIs; MPB advice conflicts with rules/unity-csharp-core.md
- gc-allocation/gc-strategy.md ≈ gc-modes-heap-behavior.md (incremental GC, GCMode) ≈ zero-gc/mopping-up-spikes.md (deliberate GC, Disabled) ≈ memory-layout/cost-model.md (Boehm peak; LOH bullet not applicable to Boehm)
- gc-allocation/linq-iterators.md ≈ enumerator-boxing-coverage.md ≈ boxing.md IEnumerable line ≈ csharp-rules LINQ bullet
- boxing.md enum-key line ≈ zero-gc/pr-checklist.md item 5 ≈ csharp-rules boxing bullet ≈ csharp-language-rules.md rule 1 (all keep the legacy-Mono condition)
- extension-methods-hot-paths.md ≈ csharp-rules/csharp-language-rules.md rule 2 ≈ design/reuse-and-extensions.md
- zero-gc/mopping-up-spikes.md acceptance ≈ commitment-tiers.md L3 acceptance ≈ ci-allocation-assertions.md CollectionCount variant; water-level fuse in mopping-up-spikes.md ≈ runtime-water-level.md
- zero-gc/serialization-packets.md ≈ span-simd-concurrency/span-family.md / string-parsing.md (BinaryPrimitives, IBufferWriter)
- zero-gc/frame-data-structures.md async bullet ≈ span-simd-concurrency/concurrency-async.md ValueTask section
- zero-gc/string-system.md logging (wrong explanation) ≈ csharp-rules logging bullet (correct) ≈ unity-api/antipatterns-b10-b17.md #16
- GC.GetAllocatedBytesForCurrentThread assertion: ci-allocation-assertions.md ≈ memory-layout/advanced-allocation.md GC behavior bullet
- Hot-path definition: boxing.md ≈ rules/unity-csharp-core.md ≈ csharp-rules/precedence-and-applicability.md (wording differs)

## knowledge/compiler-runtime/ (INDEX + 12 topics) and knowledge/span-simd-concurrency/ (INDEX + 4 topics), C:/Unity Projects/Unity-Performance. Read-only; nothing edited. Verified against Unity 6000.6 manual pages: il2cpp-runtime-checks (Il2CppSetOptionAttribute.cs copied from Data\il2cpp into Assets; NullChecks and ArrayBoundsChecks on by default; DivideByZeroChecks off by default) and csharp-compiler (C# 9; these C# 9 features are unsupported and cause compile errors: suppressing localsinit, covariant returns, module initializers, extensible calling conventions for unmanaged function pointers, init-only setters; function pointers need Allow 'unsafe' Code).

### knowledge/compiler-runtime/INDEX.md: Compiler and runtime

Classification: none (index)

Techniques:
- Lists 12 topics, one line each: title plus a few words
- 'Open only the topics that match the task' instruction

Issues:
- The summary line names only 'JIT/IL2CPP techniques'. Mono and Burst are not named, but every extension will need them.
- The il2cpp-compile-time.md entry leaves out 2 of its 6 bullets: Mono for iteration and asmdef compile time.
- Size is 1413 B of the 2560 B category-index budget, which leaves room for about 12 to 15 more entries.

### knowledge/compiler-runtime/optimization-ladder.md: The C# extreme-optimization ladder and runtime guardrails (## heading)

Classification: untagged, written as a strong directive. rules/unity-csharp-core.md line 13 makes applying the ladder a [HARD RULE].

Techniques:
- Ladder L0 algorithms, L1 allocation, L2 layout, L3 compiler, L4 vectorization, L5 unsafe, each with a 'typical gain'
- Work the layers in order: L4 before L2 is wasted because the loop is memory-bound
- Caching and skipping: second-level follow-up that applies only the delta for changed frames
- Cache correctness: either prove there is no outside interference or provide an explicit invalidation API
- Link to the BenchmarkDotNet methodology

Sources:
- Internal links only: algorithms/antipatterns-a1-a6.md, a7-a12.md, memory-layout/INDEX.md, compiler-runtime/INDEX.md, span-simd-concurrency/INDEX.md, unsafe.md, measurement/benchmarkdotnet.md

Issues:
- The gain ranges (10–1000x, 2–10x, 2–20x, 1.2–3x, 4–16x, 1.1–2x) are stated with no source, backend, architecture or workload condition. This conflicts with the owner's rule that the plugin states conditions and trade-offs instead of universal cost rankings.
- 'Work the layers in order' is stated as absolute. It is in tension with the core [HARD RULE], which says to apply every fitting layer while writing; cheap L3 habits such as sealed or ThrowHelper do not wait for L2.
- The L4 '4–16x' assumes 32-bit lanes on SSE through AVX-512 and mixes SIMD with multicore parallelism. NEON gives 4 lanes, and memory-bound loops gain little.
- The title still says 'and runtime guardrails', but that content moved to runtime-compatibility.md, so the title is stale.
- 'See csharp-zero-gc' in the L1 row is plain text, not a link.
- The cache-invalidation paragraph is a separate correctness technique placed in the ladder file, and it overlaps the algorithms anti-patterns.
- No evidence level (E0–E5) is given for any figure.
- The only verification route given is BenchmarkDotNet, which applies to CoreCLR, not Unity players.

### knowledge/compiler-runtime/runtime-compatibility.md: Runtime guardrails (stale H1 from the pre-split file)

Classification: untagged; described as mandatory before starting ('must be confirmed')

Techniques:
- Confirm how each target assembly executes, not just IL2CPP or Mono: hot-update list (HybridCLR, ILRuntime, xLua), AOT generic metadata supplement list, asmdef allowUnsafeCode
- Warning: a new value-type generic instantiation, even an enum dictionary key, crashes when the supplement list is empty
- AOT and interpreted assemblies differ by an order of magnitude per iteration and per allocation
- Matrix row: Span/stackalloc/ArrayPool
- Matrix row: AggressiveInlining and sealed devirtualization
- Matrix row: hardware intrinsics
- Matrix row: Burst + Unity.Mathematics
- Matrix row: delegate*
- Matrix row: Emit and expression trees
- Matrix row: new value-type generic instantiation
- Guardrails are a floor; newer versions may lift limits

Issues:
- The matrix has no Burst column and no baseline row for Unity 6.6 (C# 9, .NET Standard 2.1 or .NET Framework API level, Mono BCL).
- Missing rows: Vector<T>, System.Runtime.CompilerServices.Unsafe, MemoryMarshal, CollectionsMarshal (.NET 5+), SkipLocalsInit (unsupported in 6.6, compile error), interpolated string handlers (C# 10), static abstract members and generic math (C# 11), ref fields (C# 11), init-only setters and covariant returns (unsupported in 6.6).
- 'Span / stackalloc / ArrayPool: hot-update interpreter constrained by allowUnsafeCode' is questionable: since C# 7.2, Span and stackalloc into a Span are safe code. Only pointer-typed stackalloc needs unsafe.
- The delegate* row omits two Unity 6.6 manual facts: it requires Allow 'unsafe' Code, and extensible calling conventions are unsupported.
- 'Dynamic codegen: Unity Mono ✅' is missing conditions: API Compatibility Level, and that the Mono backend exists only on some platforms. It also contradicts aot-prohibitions.md, which says expression Compile under AOT can fall back to an interpreter, not only 'forbidden'.
- Hardware intrinsics ❌ is correct, but the file does not say why (System.Runtime.Intrinsics is not in .NET Standard 2.1). Unity.Burst.Intrinsics (X86, Arm.Neon) is not mentioned.
- 'If you know a newer version has lifted one of these limits, go with your knowledge' conflicts with the evidence and never-guess policy. The matrix carries no Unity version or date.
- The 'order of magnitude' AOT-versus-interpreted difference is uncited.
- xLua is a Lua binding, not a C# assembly interpreter, but it is listed alongside HybridCLR and ILRuntime.
- Duplicates: the delegate* '2021.2+' note repeats function-pointers.md, and 'intrinsics not under IL2CPP/Mono' repeats simd.md.

### knowledge/compiler-runtime/inlining.md: ## 1. Inlining (under a stale H1: 'Compiler-layer techniques: JIT / IL2CPP behavior and how to steer it (including unsafe as a last resort)')

Classification: untagged

Techniques:
- A call boundary blocks cross-function optimization: register allocation, bounds-check elimination, constant propagation
- [MethodImpl(AggressiveInlining)] is a hint; the JIT refuses large or branchy bodies
- [MethodImpl(NoInlining)] keeps large cold functions out of hot ones
- ThrowHelper: hoist the throw into a cold function so the hot caller can inline
- Applicability: .NET ✅ / IL2CPP ✅ C++ inline hint / Mono ⚠️ weak
- Verify with BenchmarkDotNet DisassemblyDiagnoser that the call disappeared

Sources:
- dotnet/runtime#41692 (inline issue reference, no URL)

Issues:
- 'The JIT almost never inlines a method containing a throw' describes RyuJIT. On IL2CPP the C++ compiler decides, and Mono has its own heuristics. No backend condition is given.
- 'IL2CPP: translated to a C++ inline hint, usually more aggressive' is uncited, and the exact emitted mapping is not stated.
- 'Mono ⚠️ weak' is uncited. Whether the Mono JIT honors AggressiveInlining needs checking.
- The verification step works only on CoreCLR. There is no Unity route: IL2CPP-generated C++ or native disassembly, or the Burst Inspector.
- Burst inlining behavior is not covered.
- The code-size and icache cost of over-inlining is not stated.
- No condition says to inline only when a measurement shows the call matters. gc-allocation/extension-methods-hot-paths.md states that condition, so the two topics differ.
- The pre-split H1, the 'Goal' paragraph and the '## 1.' numbering are leftovers.
- Duplicate: the hot/cold NoInlining split also appears in branch-optimization.md item 3.

### knowledge/compiler-runtime/devirtualization.md: ## 2. Devirtualization

Classification: untagged ('write classes sealed by default' reads as a default)

Techniques:
- Virtual and interface calls cannot inline and add an indirect jump
- sealed by default so the JIT and IL2CPP turn virtual calls into direct ones
- Generic struct constraint instead of an interface parameter ('strategy struct'): specialized, inlinable, no boxing
- Manual devirtualization: one type test outside the hot loop, then a concrete-type branch

Issues:
- 'Virtual and interface calls can't be inlined' is stated unconditionally, but JITs and IL2CPP devirtualize when the exact type is known.
- sealed helps only when the call site's static type is the sealed class. The example (sealed FastPath : IHandler) can mislead, because a call through IHandler still dispatches.
- No Mono column; Burst (no virtual calls, constrained struct calls) is missing.
- 'IL2CPP ✅ AOT specialization' holds only when the value-type instantiation is visible at build time; otherwise the shared fallback runs (il2cpp-generics-limits.md). The code-size cost is not linked.
- No citations.
- Duplicates: il2cpp-compile-time.md bullet 3; csharp-rules/write-data-types.md; csharp-language-rules §1.2; algorithms/cache-friendly-layout.md (concrete-type dispatch).

### knowledge/compiler-runtime/bounds-check-elimination.md: ## 3. Bounds check elimination

Classification: untagged

Techniques:
- Each array index implies a range check
- Eliminable shape: forward for over 0..arr.Length without reassigning arr
- Not eliminable: a count bound, reverse loops, compound indexing (arr[i+1])
- Fix: slice a Span to fix the range, then use the standard loop
- IL2CPP checks are its own; use explicit Il2CppSetOption stripping instead

Issues:
- 'The JIT' means RyuJIT. Mono's JIT (bounds-check removal for some patterns) and Burst (checks exist only with safety checks on, normally editor or development builds) are not covered.
- The Span-slice fix may not help in Unity. The Span<T> indexer check is explicit BCL code, and the 6000.6 manual describes ArrayBoundsChecks only for array accesses, so Il2CppSetOption likely does not strip Span checks. Needs verification.
- 'Newer JITs handle some cases' gives no version.
- The check is shown as i >= Length; the real check is an unsigned compare (minor).
- Missing: field-held arrays re-read in loops, hoisting Length, jagged and multidimensional arrays, List<T> indexer cost.
- Duplicate: measurement/benchmarkdotnet.md (cmp+jae check, CoreCLR only).

### knowledge/compiler-runtime/il2cpp-check-stripping.md: ### IL2CPP only: explicit stripping with Il2CppSetOption (Unity's extreme move)

Classification: untagged. The 'Discipline' paragraph reads as a hard rule (narrow scope only; indices guaranteed externally).

Techniques:
- using Unity.IL2CPP.CompilerServices; copy Il2CppSetOptionAttribute.cs from the IL2CPP install into the project
- Turn off Option.NullChecks, ArrayBoundsChecks and DivideByZeroChecks at class or method level
- Only narrow hotspots, never global; every index and reference proven safe externally, because out-of-range access now corrupts memory
- Prefer Burst for numeric work; Il2CppSetOption is for managed hot paths Burst cannot reach

Issues:
- The example sets DivideByZeroChecks to false. It is already off by default (6000.6 manual, and il2cpp-generics-limits.md line 12), so the line is redundant and misleading.
- The H3 heading has no parent H2, which is inconsistent with the other topics.
- There is no Sources line, although the manual page is cited in the sibling file. The manual confirms the copy approach: Data\il2cpp on Windows, Contents/Frameworks/il2cpp on macOS, into Assets.
- Not stated: the attribute has no effect on Mono or in the editor, and BCL-coded checks such as Span and List indexers are likely untouched (verify).
- No measurement requirement; gains are uncited.
- Duplicate: check defaults and scope rules are split across this file and il2cpp-generics-limits.md.

### knowledge/compiler-runtime/branch-optimization.md: ## 4. Branch optimization

Classification: untagged

Techniques:
- Branchless code only for hot, random, unpredictable branches
- A ternary max usually becomes cmov; read the assembly first
- Manual sign-mask trick (x - threshold) >> 31 only when cmov was proven absent
- Use BCL Math.Min/Max/Clamp
- Make branches predictable by pre-sorting or bucketing data
- Hot/cold separation: rare, exception and logging code into NoInlining cold functions for icache and inlining

Issues:
- 'The JIT usually already emits cmov' describes RyuJIT on x64. IL2CPP relies on clang or MSVC, the Mono JIT is unverified, ARM64 uses csel, and Burst is LLVM. No architecture or backend condition is given.
- The mask trick overflows when x - threshold leaves the int range, giving a wrong mask. The precondition is missing and the mask's use is not shown.
- 'Math.Min/Max/Clamp are already optimal and vectorizable' is wrong as written: scalar BCL calls are not vectorized, and float Min/Max carry NaN handling. In Unity the vector forms are math.min and math.select under Burst. Mathf is not addressed.
- 'Hit rate toward 99%' is uncited. The condition that the sort cost must be amortized is missing.
- No Burst Hint.Likely, Hint.Unlikely or Hint.Assume; no misprediction cost by CPU.
- Duplicates: the hot/cold split repeats inlining.md (ThrowHelper); algorithms/cache-friendly-layout.md covers bucketing and branchless code.

### knowledge/compiler-runtime/function-pointers.md: ## 5. Function pointers and other C# 9+ tools

Classification: untagged

Techniques:
- delegate*: static-method function pointers with no object or closure, for hot callback tables
- [SkipLocalsInit] to skip zeroing a large stackalloc; Unity managed code lacks it; Burst has Unity.Burst.CompilerServices.SkipLocalsInitAttribute
- 512 B stackalloc tier cap; never read before fully overwritten
- ref returns and ref locals to work on large structs in place
- readonly struct + in parameters to avoid defensive copies; in on a non-readonly struct is slower

Issues:
- `unsafe delegate*<int,int,int> op = &Add;` is invalid C#, because unsafe is not a local-declaration modifier; it needs an unsafe block or method. Unity's 'Allow unsafe Code' or asmdef allowUnsafeCode requirement is not stated.
- 'Limited support for unmanaged calling conventions' should follow the 6000.6 manual: unmanaged function pointers are supported, extensible calling conventions are not.
- '≈ a direct call' is unconditional. It is an indirect calli and not inlinable, and the IL2CPP and Mono cost is uncited.
- The 6000.6 manual lists 'Suppress emitting localsinit flag' as unsupported (compile error), so the sample [SkipLocalsInit] method is invalid in Unity managed code. Show it only in a Burst context.
- 'in on a non-readonly struct is actually slower' is unconditional. The copy happens only when calling non-readonly members; field reads do not copy, and C# 8 readonly members are not mentioned.
- Section number '## 5.' collides with il2cpp-compile-time.md.
- Duplicates: readonly struct + in also appears in csharp-rules/write-data-types.md, csharp-language-rules, memory-layout/hotpath-structure.md and gc-allocation/extension-methods-hot-paths.md. Burst function pointers appear in jobs-burst-dots/burst.md, and the delegate* row in runtime-compatibility.md.

### knowledge/compiler-runtime/unsafe.md: ## 6. unsafe: the last resort (L5)

Classification: untagged. The entry conditions and the four discipline points read as hard rules.

Techniques:
- Entry conditions: L2–L4 done, still short, full test coverage
- MemoryMarshal.Cast<byte,T> zero-copy reinterpretation of packets
- fixed pointer scan to bypass repeated bounds checks
- Toolbox: Unsafe.As, Unsafe.Add, MemoryMarshal.GetReference, GetArrayDataReference
- Fixed-size buffers in structs for interop and packet layout
- Discipline 1: smallest function with a safe Span signature
- Discipline 2: document the safety preconditions
- Discipline 3: keep a safe reference implementation with a cross-check unit test
- Discipline 4: only after confirming safe Span/MemoryMarshal APIs fall short

Issues:
- MemoryMarshal.GetArrayDataReference is .NET 5+ and not in Unity 6.6's .NET Standard 2.1 profile. Whether System.Runtime.CompilerServices.Unsafe exists in Unity's BCL is unverified.
- Unity-native equivalents are missing: UnsafeUtility (As, AsRef, AddressOf, ReadArrayElement, MemCpy, PinGCArrayAndGetDataAddress) and NativeArray GetUnsafePtr.
- MemoryMarshal.Cast preconditions are missing: unmanaged type without references, StructLayout and Pack, wire endianness, alignment on ARMv7, length divisibility.
- The 'Allow unsafe Code' or allowUnsafeCode requirement is not stated.
- '90% of cases the safe API is the same speed' is uncited.
- Unity alternatives to fixed buffers (FixedString, FixedList in Unity.Collections) are missing. No Burst pointer or [NoAlias] notes, no pinning-cost notes.
- Duplicates: zero-gc/serialization-packets.md (MemoryMarshal.Cast/Read); memory-layout/struct-layout.md (Unsafe.As).

### knowledge/compiler-runtime/aot-prohibitions.md: ## 7. AOT environment prohibitions (IL2CPP / NativeAOT)

Classification: untagged; uses the ❌ marker as a prohibition

Techniques:
- No Reflection.Emit or expression-tree Compile() under AOT
- Runtime generic instantiations run IL2CPP's slower shared fallback
- Use a source generator instead of runtime codegen (serializers, mappers)
- Reflection works but is slow and obstructs stripping; on hot paths use a source generator or a delegate cached at startup
- Value-type generics expand code size combinatorially under AOT; use them only on extremely hot paths

Issues:
- 'An outright crash or a fall back to the interpreter' is imprecise. Emit throws NotSupportedException or PlatformNotSupportedException; Expression.Compile runs on the LINQ expression interpreter, which works but slowly.
- 'Cache a delegate*' from reflection has no clean route in Unity: MethodHandle.GetFunctionPointer behavior under IL2CPP is unverified. Delegate.CreateDelegate is the standard route.
- Unity source-generator setup is not stated: an analyzer DLL labeled RoslynAnalyzer, targeting netstandard2.0, with a supported Roslyn version.
- NativeAOT is irrelevant to Unity targets.
- Duplicates: unity-api/antipatterns-b10-b17.md #17; gc-allocation/managed-allocation-checklist.md (reflection); runtime-compatibility.md (dynamic codegen row); il2cpp-generics-limits.md (runtime instantiation).

### knowledge/compiler-runtime/il2cpp-compile-time.md: ## 5. IL2CPP and compile time

Classification: untagged; imperative defaults

Techniques:
- Ship mobile with IL2CPP; C++ Compiler Configuration = Master
- Managed Stripping Level High, with [Preserve] or link.xml for reflection-used types
- sealed helps IL2CPP devirtualize; avoid virtual and interface calls on hot paths
- Value-type generic arguments get specialized code; reference types share code
- Mono for local iteration, IL2CPP for release; profile on IL2CPP only
- Split asmdefs along the dependency direction to cut compile time; Editor-only asmdef for editor scripts

Issues:
- 'Faster than Mono' is unconditional and uncited. 'The only choice on iOS' is incomplete: consoles and WebGL also require IL2CPP, and so does Android ARM64, where Mono is ARMv7 only (verify for 6.6).
- Master is not limited to release builds, and its build-time cost is not mentioned. The IL2CPP Code Generation setting sits in the other file.
- 'Speeds loading' from stripping is uncited.
- 'Can't be inlined' is unconditional and duplicates devirtualization.md.
- Duplicates: generic sharing (il2cpp-generics-limits.md); the Mono/IL2CPP split, stripping and Code Generation (guides/project-settings-checklist.md rows 16–18).
- No citations; the section number collides with function-pointers.md.

### knowledge/compiler-runtime/il2cpp-generics-limits.md: ## IL2CPP generics, restrictions and check defaults

Classification: untagged; factual (manual-derived)

Techniques:
- Fallback generic code is slower; it triggers on MakeGenericType, GetMethod().Invoke on generics, some generic virtual calls and deeply nested generic value types
- Mitigations: where T : class, where T : struct, and a never-called method that forces instantiation
- IL2CPP Code Generation = optimize for size and build time generates only shareable code, so runtime is slower
- Exception filters run in a different order; keep them side-effect free
- Not supported: dynamic, runtime reflection over MarshalAs/FieldOffset, Marshal.Prelink, Process
- Reflection-only code can be stripped
- Native callbacks: static methods with [MonoPInvokeCallback]; one per generic specialization
- Il2CppSetOption defaults: NullChecks and ArrayBoundsChecks on, DivideByZeroChecks off; scopes assembly, type, method, property; the most local scope wins

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/scripting-backends/il2cpp/scripting-restrictions
- https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/scripting-backends/il2cpp/il2cpp-runtime-checks

Issues:
- This is the only cited, 6000.6-pinned topic in scope (a good model), but it has no classification tags.
- The check-defaults bullet belongs with il2cpp-check-stripping.md; the two are split and duplicated.
- It does not say that full generic sharing makes runtime instantiations work, only slower. The text implies it.
- It does not link the code-size cost of value-type generics (aot-prohibitions.md).

### knowledge/span-simd-concurrency/INDEX.md: Span, SIMD and concurrency

Classification: none (index)

Techniques:
- Lists 4 topics: span-family, simd, concurrency-async, string-parsing

Issues:
- The simd entry advertises 'portable Vector, hardware intrinsics', neither of which works in Unity 6.6.
- There is no Unity framing. Size is 600 B of the 2560 B budget.

### knowledge/span-simd-concurrency/span-family.md: ## 1. The Span family: one language for zero copying (under a stale H1: 'The Span family, collection internals, SIMD, and concurrency')

Classification: untagged

Techniques:
- APIs take ReadOnlySpan<T> or write Span<T>; callers pass arrays, slices, stack or pooled memory
- Parse on a slice: IndexOf plus int.Parse(span), with no Substring
- TryFormat into a stackalloc char[32]
- string.Create for one-allocation in-place construction
- CollectionsMarshal.AsSpan(list) (.NET 5+)
- CollectionsMarshal.GetValueRefOrNullRef(dict, key) (.NET 6+)
- ref struct limits: no field, no async, no lambda capture; use Memory<T> to store and take .Span
- Unity: Span available 2021.2+; fall back from List to an array where CollectionsMarshal is missing

Issues:
- CollectionsMarshal is .NET 5/6+ per Microsoft docs and not part of .NET Standard 2.1. Unity 6.6 almost certainly lacks it (verify with a compile). 'Requires a matching .NET version' is vague. memory-layout/advanced-allocation.md has the same problem.
- line[..comma] throws when IndexOf returns -1. int.Parse uses the current culture; protocol parsing needs InvariantCulture or NumberStyles.
- The string.Create lambda must be non-capturing; C# 9 static lambdas are not mentioned.
- Span speed parity with arrays on Mono and IL2CPP (indexer checks, JIT treatment) is not addressed.
- Unity interop is missing: NativeArray AsSpan and AsReadOnlySpan, NativeSlice.
- Other ref struct limits are not stated: no generic type argument, no boxing, no iterators.
- The stale H1 and '## 1.' are pre-split leftovers.
- Duplicates: memory-layout/hotpath-structure.md; memory-layout/advanced-allocation.md; csharp-rules/write-zero-alloc-strings-closures-buffers.md (512 B stackalloc); zero-gc/serialization-packets.md.

### knowledge/span-simd-concurrency/simd.md: ## 3. SIMD vectorization (L4)

Classification: untagged; Route C called 'the only right answer'

Techniques:
- Prerequisite: contiguous SoA data, or gather overhead eats the gain
- Route A: Vector<T> loop with hardware-sized width, scalar tail, horizontal sum via Vector.Dot
- Vector128, 256 and 512 portable APIs (says .NET 7+)
- Check the BCL first: Span.IndexOf, SequenceEqual and Fill are vectorized; TensorPrimitives (.NET 8+)
- Route B: x86 Sse/Avx and Arm AdvSimd intrinsics, one version per architecture plus a scalar fallback; not under IL2CPP or Mono
- Route C: [BurstCompile] job + Unity.Mathematics (float4, math.*), automatic SIMD including NEON
- Burst writing tips: branch-free inner loop or math.select, contiguous NativeArray, independent iterations, confirm in the Burst Inspector

Issues:
- Routes A and B target CoreCLR; only Route C applies to Unity 6.6. Route A is still labeled 'first choice'.
- 'Hand-written Vector<T> in Unity essentially never vectorizes' is uncited. Vector.IsHardwareAccelerated behavior on Mono and IL2CPP is not given.
- Version and API errors: Vector512 is .NET 8, not 7. Vector128.IsHardwareAccelerated is the portable-API check; intrinsics dispatch uses Sse2.IsSupported or AdvSimd.IsSupported.
- The Vector<T>(ReadOnlySpan<T>) constructor's availability in .NET Standard 2.1 is unverified. Vector.Sum is not mentioned.
- 'BCL already vectorized' is a CoreCLR claim, unverified for Unity's Mono BCL.
- 'Burst vectorizes automatically' is conditional on loop shape, aliasing ([NoAlias]), no early exit and FloatMode. Under strict FP, float reductions are likely not vectorized without FloatMode.Fast or manual float4 accumulators (verify).
- The numerical effect is missing: reordering float sums changes results and determinism.
- Missing Unity route-B equivalent: Unity.Burst.Intrinsics (X86, Arm.Neon with IsXxxSupported), Loop.ExpectVectorized, Hint.Assume.
- '4/8/16 values' depends on element width and instruction set. 'Gather eats the entire gain' is unconditional, but AoS float4 xyzw vectorizes horizontally.
- Duplicates: jobs-burst-dots/burst.md (Unity.Mathematics, NEON, Inspector); memory-layout/aos-to-soa.md.

### knowledge/span-simd-concurrency/concurrency-async.md: ## 4. The performance side of concurrency and async

Classification: untagged

Techniques:
- Interlocked.Increment over lock, but contention ping-pong remains
- Better: per-thread local accumulation merged at the end (links false sharing)
- Monitor spins then escalates; SpinLock only for tiny critical sections when measured
- ReaderWriterLockSlim often loses to lock; an immutable snapshot swapped via a volatile reference
- Parallel.For with thread-local state and Interlocked.Add once at the end
- Chunk with Partitioner.Create when a unit takes under 1 μs
- ValueTask<T> for usually-synchronous high-frequency APIs, awaited once
- IValueTaskSource pooling; in Unity use UniTask or Awaitable
- Span is not allowed in async methods; hoist the synchronous core into a non-async Span method
- Thread count = physical cores; use the Job System, not your own threads

Issues:
- Parallel.For and Partitioner are shown as 'the correct form' with no Unity caveat: they compete with job workers and do not run on WebGL. The closing line says to use the Job System, so the file contradicts itself, and the IJobFor/IJobParallelFor batch equivalent is not shown.
- Unconditional or uncited claims: 'Interlocked faster than lock' (depends on contention); 'RWLockSlim often loses'; the '<1 μs' threshold; 'lock spins then escalates' (CoreCLR; Mono and IL2CPP Monitor unverified).
- 'Physical core count' ignores big.LITTLE, SMT and memory-bound work, and Unity's worker default (likely logical cores minus 1, verify).
- The volatile snapshot swap has no memory-model note (ARM weak ordering, Volatile.Read/Write publication).
- 'Span in async won't compile' is true for C# 9; C# 13 relaxed it. No version condition is given.
- Duplicates: memory-layout/false-sharing.md; zero-gc/frame-data-structures.md (ValueTask/UniTask synchronous completion); zero-gc/library-selection.md (UniTask IValueTaskSource).

### knowledge/span-simd-concurrency/string-parsing.md: ## 5. Extreme string handling and parsing (high-frequency IO / protocol scenarios)

Classification: untagged; 'Always compare with StringComparison.Ordinal' is imperative

Techniques:
- ReadOnlySpan<char> and Utf8Parser end to end, with no Encoding round trip
- ISpanParsable<T> (says .NET 8+)
- Output via IBufferWriter<byte> + Utf8Formatter
- Interpolated string handlers (.NET 6+), but prefer TryFormat into a pooled buffer
- Always use StringComparison.Ordinal; OrdinalIgnoreCase over lowercasing
- Interning table or string-to-int IDs for masses of small strings

Issues:
- ISpanParsable<T> is .NET 7, not 8, and is unavailable in Unity 6.6. Interpolated string handlers are C# 10 and unavailable under Unity's C# 9. Neither limit is stated.
- 'The default culture-sensitive comparison' is wrong for string.Equals and ==, which are ordinal. Culture-sensitive defaults apply to Compare, CompareTo, StartsWith(string), EndsWith(string) and IndexOf(string). 'Order of magnitude slower' is uncited and backend-dependent.
- Utf8Parser and Utf8Formatter availability in the 6.6 profile is not stated (verify).
- string.Intern never frees memory; that condition is missing.
- Duplicates: csharp-rules/write-zero-alloc-strings-closures-buffers.md (Ordinal, int IDs); gc-allocation/strings.md; zero-gc/serialization-packets.md (IBufferWriter); zero-gc/library-selection.md (ZString TryFormat).

### Conventions
- Rule IDs: none in either folder. Elsewhere in the repo, IDs exist only as anti-pattern tables (A1–A12, B1–B24) and numbered clauses (csharp-language-rules §1 items 1–7).
- Tags: [HARD RULE] and [DEFAULT] appear inline at the start or end of a bullet, 167 times repo-wide. knowledge/INDEX.md defines them as binding (a HARD RULE violation fails review; a project convention beats a DEFAULT). Zero of the 18 files in scope carry a tag.
- Runtime applicability glyphs: ✅/⚠️/❌ per runtime ('.NET ✅ / IL2CPP ✅ / Mono ⚠️ weak') and in matrix cells; ✓/✗ in code comments; ❌ used as a prohibition bullet.
- Headings: leftover numbering from the pre-split files ('## 1.' to '## 7.', with duplicate '## 5.'); a lone '###' heading (il2cpp-check-stripping); stale bundle H1s followed by two blank lines (inlining, runtime-compatibility, span-family). There is no uniform 'one heading = topic title' rule.
- Style: code-first. Prose often sits in comments inside csharp fences, with short bold-led bullets or a closing 'Discipline:' or 'Limits:' paragraph.
- Category index format: '# Title', one summary sentence ending 'Open only the topics that match the task.', then '- [Title](file.md): few words'.
- Links: relative Markdown links within and across categories. Skills are referenced by plain name (csharp-zero-gc), not linked.
- Citations: rare. Only il2cpp-generics-limits.md ends with a 'Sources:' line of bare URLs (pinned to docs.unity.com 6000.6). One inline issue reference: '(dotnet/runtime#41692)'.
- Evidence notation: none (no E0–E5). Gains are written as 'N–Mx' ranges; magic numbers appear inline (512 B, 24 B, <1 μs, 99%, 90%). Versions are noted inline ('.NET 5+', 'Unity 2021.2+').
- Size limits (scripts/validate-skills.cjs): topic file ≤3584 B, category INDEX ≤2560 B, top INDEX ≤3072 B. Every topic must be linked from its category INDEX, and all relative links must resolve. Current files are 0.6–2.3 KB.
- Content preservation: every line hashed in evals/content-preservation.json (non-blank, trailing whitespace trimmed, link targets emptied) must still exist verbatim somewhere in the docs. Editing an existing line therefore requires updating the hashes, and MIGRATION.md records why.
- Pointers into this area: rules/unity-csharp-core.md line 13 (the ladder as a HARD RULE); skills/code-standards/SKILL.md links optimization-ladder.md; skills/unity-performance/SKILL.md links runtime-compatibility.md.

### Gaps
- Unity 6.6 baseline in one place: C# 9; .NET Standard 2.1 versus .NET Framework API level; the Mono BCL; the C# 9 features the manual lists as unsupported (localsinit suppression, covariant returns, module initializers, init-only setters, extensible calling conventions); no C# 10+ features (interpolated string handlers, static abstract members and generic math, ref fields, file-scoped types).
- Per-backend columns used consistently across topics: Mono JIT, IL2CPP (C++ compiler, Debug/Release/Master), Burst (LLVM, safety checks on or off), and the editor versus player difference.
- Unity verification workflow for compiler techniques: reading IL2CPP-generated C++ and native disassembly, the Burst Inspector, Profiler markers, the Performance Testing package. The folder currently points only to BenchmarkDotNet.
- CPU architecture: cache hierarchy and latencies, hardware prefetch, TLB, branch misprediction cost, out-of-order execution and ILP, dependency chains and multiple accumulators, store-to-load forwarding, alignment and cache-line splits, x86-64 versus ARM64 mobile, big.LITTLE scheduling, denormals and FTZ/DAZ.
- Loops: invariant hoisting, strength reduction, unrolling, fusion and fission, early-exit cost, foreach lowering over array, List<T> and Span per backend, field-held arrays re-read each iteration, jagged versus multidimensional arrays.
- SIMD in Unity: Unity.Burst.Intrinsics (X86 SSE/AVX2, Arm.Neon) with IsXxxSupported dispatch; Loop.ExpectVectorized; [NoAlias]; FloatMode and FloatPrecision; float4 versus SoA versus AoSoA; masking via math.select; horizontal reductions; gather and scatter; alignment; determinism.
- Numerics: float versus double cost per backend; division and modulo by constants; math.rcp and math.rsqrt approximations; FMA; checked versus unchecked arithmetic and overflow; int/float conversion cost; Mathf versus math versus System.Math; NaN semantics of min and max; cross-platform determinism; fixed-point.
- Compiler and runtime costs: static constructors and IL2CPP class-init checks (beforefieldinit); static readonly constant folding per backend; delegate versus interface versus virtual versus generic-virtual call cost; exception and try/finally cost on IL2CPP; switch lowering (jump tables, string switch); Enum.HasFlag and EqualityComparer<T>.Default boxing on Mono/IL2CPP; struct enumerators; Script Debugging and Development Build overhead.
- Memory and structs: copy-cost thresholds per backend; StructLayout and Pack (links to memory-layout); C# 8 readonly members; stackalloc limits on worker-thread stack size; pinning (fixed versus GCHandle versus UnsafeUtility).
- Concurrency: memory model (x86 TSO versus ARM weak); volatile, Volatile.Read/Write and Interlocked semantics and costs; CAS loops; SpinWait; lock-free SPSC and MPSC queues; ConcurrentQueue and ConcurrentBag costs; ThreadLocal versus [ThreadStatic]; Interlocked in Burst; NativeQueue ParallelWriter; main-thread hand-off (UnitySynchronizationContext, Awaitable.MainThreadAsync and BackgroundThreadAsync); WebGL single-thread; job worker count.
- Unsafe and interop: P/Invoke marshalling cost; blittable types; DllImport __Internal on iOS; MonoPInvokeCallback versus delegate* unmanaged; UnsafeUtility.Malloc versus Marshal.AllocHGlobal; UnsafeList and NativeArray pointer access; aliasing, alignment, endianness.
- Span and strings in Unity: NativeArray.AsSpan; ArrayPool<T>.Shared behavior on the Mono BCL; UTF-8 versus UTF-16 parsing; culture and invariant parsing; which BCL Span helpers are actually vectorized under Mono/IL2CPP.
- Rule metadata from research/TASK.md §6–8: unique IDs; classification (hard, default, conditional, benchmark-dependent, backend-specific, architecture-specific, experimental) mapped onto the existing [HARD RULE]/[DEFAULT]; evidence levels E0–E5; per-rule backend, architecture and instruction-set applicability; source URLs. None exist in scope today.

### Duplicates
- readonly struct + in (>16 B): function-pointers.md; csharp-rules/write-data-types.md; csharp-rules/csharp-language-rules.md §1.2 and §1.5. The language-rules file tags `in` as [HARD RULE] while rules/unity-csharp-core.md tags it [DEFAULT], which is a conflict. Also memory-layout/hotpath-structure.md and gc-allocation/extension-methods-hot-paths.md.
- sealed and avoiding virtual/interface calls: devirtualization.md; il2cpp-compile-time.md bullet 3; csharp-rules/write-data-types.md; algorithms/cache-friendly-layout.md.
- Generic struct constraint instead of an interface parameter: devirtualization.md; csharp-language-rules §1.2; write-data-types.md.
- Hot/cold NoInlining and ThrowHelper: inlining.md; branch-optimization.md item 3.
- Branchless code and bucketing: branch-optimization.md; algorithms/cache-friendly-layout.md.
- Il2CppSetOption defaults and scope: il2cpp-check-stripping.md; il2cpp-generics-limits.md line 12. The DivideByZeroChecks example contradicts the stated default.
- IL2CPP generic sharing (value types specialized, reference types shared): il2cpp-compile-time.md; il2cpp-generics-limits.md; aot-prohibitions.md.
- Mono for iteration, IL2CPP for release; Managed Stripping High; Code Generation: il2cpp-compile-time.md; il2cpp-generics-limits.md; guides/project-settings-checklist.md rows 16–18.
- delegate* support (2021.2+): function-pointers.md; runtime-compatibility.md.
- Hardware intrinsics unavailable on IL2CPP/Mono: simd.md; runtime-compatibility.md.
- Reflection: replace with a source generator or cached delegate: aot-prohibitions.md; unity-api/antipatterns-b10-b17.md #17; gc-allocation/managed-allocation-checklist.md.
- Burst + Unity.Mathematics, NEON, Burst Inspector: simd.md Route C; jobs-burst-dots/burst.md.
- Span/stackalloc, slicing instead of Substring: span-family.md; memory-layout/hotpath-structure.md; csharp-rules/write-zero-alloc-strings-closures-buffers.md (≤512 B).
- CollectionsMarshal.AsSpan: span-family.md; memory-layout/advanced-allocation.md. Both carry the same Unity-availability problem.
- MemoryMarshal.Cast and IBufferWriter: unsafe.md; string-parsing.md; zero-gc/serialization-packets.md.
- StringComparison.Ordinal and string-to-int IDs: string-parsing.md; csharp-rules/write-zero-alloc-strings-closures-buffers.md; gc-allocation/strings.md.
- ValueTask, UniTask and IValueTaskSource: concurrency-async.md; zero-gc/frame-data-structures.md; zero-gc/library-selection.md.
- Thread-local accumulation and false sharing: concurrency-async.md; memory-layout/false-sharing.md (linked, acceptable).

## Unity-Performance plugin: knowledge/csharp-rules/ (INDEX.md + 17 topic files) and rules/unity-csharp-core.md. Read-only audit, nothing edited. Validator (node scripts/validate-skills.cjs) passes today: 296 topics, 1381 preserved lines, 0 errors.

### rules/unity-csharp-core.md: Unity C# core write rules

Classification: 9 bullets [HARD RULE] (lines 11-15, 17-20), 2 bullets [DEFAULT] (line 16 package catalog, line 21 in/readonly/TryXxx/size limits). Frontmatter paths: ["**/*.cs"]. No rule IDs, bullets are unnumbered.

Techniques:
- Hot path defined: Update/LateUpdate/FixedUpdate, coroutines, combat, UI, network, spawn peaks
- State complexity, max N and allocation profile on hot-path code
- Think complexity x call frequency x max N
- No hidden O(N) in loops (List.Contains/Remove(item)/IndexOf)
- Hoist invariants; cache plus dirty flag across frames
- Apply optimization ladder L0-L4 while writing; L5 unsafe per its topic
- Suggest packages/plugins with reason; add only after a yes
- No profiling, benchmarks or reviews unless asked
- 0 B/frame: no string concat, interpolation, string.Format, LINQ
- No per-frame iterator allocations; start coroutines rarely, cache yields
- No capturing lambdas or method-group-to-delegate conversions
- No boxing: struct as interface/object, params object[], foreach interface/Transform
- Pre-size collections
- Temporary memory: stackalloc + Span<T> up to 512 B, or pools
- Pools returned in finally/using; cache WaitForSeconds
- Cache GetComponent/Camera.main; no Find*/SendMessage on hot paths
- NonAlloc physics, CompareTag, StringToHash/PropertyToID in static readonly int
- MaterialPropertyBlock only Built-in RP/explicit instancing; URP/HDRP Material Variants
- ObjectPool<T>: warm-up = realistic peak, maxSize = hard cap; no Instantiate/Destroy churn
- Check package catalog and .unity-perf/package-overrides.md before new system
- Every subscription unsubscribed; borrowed/started things returned on every path
- Unregister in OnDestroy; liveness check in outliving callbacks
- No ?. / ?? on UnityEngine.Object
- Reset session-state statics when domain reload is off
- Reuse before writing: find_helper/grep; twice-used logic becomes shared helper
- No silent errors, one-directional deps, named constants
- No globally writable singletons or public mutable fields
- Names carry units (TimeoutMs); booleans as positive questions
- XML docs on every type/member, Tooltip on serialized fields, see cref
- <br/> line ends, <i> side notes, <b> warnings; re-check docs after change
- in for structs over 16 B; readonly struct
- TryXxx instead of throw on hot paths
- Functions <=50 lines, <=4 parameters, <=3 nesting levels

Issues:
- Size 3578 B vs validator budget 3584 B (scripts/validate-skills.cjs line 75): 6 B headroom, any new rule needs cuts or moves elsewhere.
- Lines 1-3 (frontmatter) are content-preservation-locked (evals/content-preservation.json); the rest is free to reword.
- 'No hidden O(N) in loops' is HARD and unconditional: no N threshold; for small N a linear scan over a contiguous array can beat HashSet/Dictionary hashing; conflicts with the conditional-rules principle.
- 'no method-group-to-delegate conversions': correct for C# 9 (Unity 6.6), but Roslyn C# 11+ caches static method-group conversions; language-version condition not stated. Instance method groups always allocate.
- stackalloc threshold 512 B stated bare: no rationale, no thread-stack/platform condition; stackalloc inside a loop grows the stack until the method returns; zero-init cost and SkipLocalsInit (attribute must be self-declared under .NET Standard 2.1, needs unsafe) not mentioned.
- 'foreach over Transform' listed as boxing: Transform.GetEnumerator returns a class enumerator, so it is an allocation, not boxing. 'params object[]' named, but params T[] of any T allocates the array.
- Camera.main caching is HARD, but Camera.main is internally cached since Unity 2020.2 (the repo's own gc-allocation/unity-api-allocations.md says so); rationale weaker on 6.6.
- 'NonAlloc physics' unconditional: Physics2D has no NonAlloc methods in current Unity (repo's physics/physics-colliders-2d.md line 10); scope to 3D or name ContactFilter2D + List/array overloads.
- Classification conflict: 'in for structs over 16 B' is [DEFAULT] here and in write-data-types.md but [HARD RULE] in csharp-language-rules.md §1 item 2.
- Missing conditions on 'in' over 16 B: needs a readonly struct (or readonly members) to avoid defensive copies; 16 B is ABI/arch-dependent (Win64 vs SysV x64 vs ARM64 HFA) and backend-dependent (Mono JIT vs IL2CPP C++ compiler).
- 'TryXxx instead of throw' is [DEFAULT] here while write-data-types.md says 'throw never on hot paths' under [DEFAULT]: strength wording mismatch.
- Hot-path definition duplicated in write-scope.md and precedence-and-applicability.md with different lists.
- 'domain reload off (the Play default in Unity 6.6...)': a default applies to new projects' Enter Play Mode settings; upgraded projects keep theirs. Not stated (verify against 6.6 docs).
- Bans ?./?? on UnityEngine.Object but not C# 9 'is null' / 'is not null' patterns, which also bypass the overloaded == operator.
- Named but unlinked: 'optimization ladder' (compiler-runtime/optimization-ladder.md), 'L5 unsafe ... its topic', 'design reuse topic', 'documentation and XML doc tags topics'. Only 2 links in the file.
- 'end each line with <br/>' contradicts documentation.md example, where the last summary line has none.
- No backend (Mono/IL2CPP/Burst) or CPU-architecture condition anywhere in the file.

### knowledge/csharp-rules/INDEX.md: C# / Unity rules

Classification: info (category index)

Techniques:
- One-line scope: write-time hard rules, precedence, universal rules, XML docs
- Links all 17 topics with keyword summaries
- 'Open only the topics that match the task'

Issues:
- 2400 B of the 2560 B category-index budget (validator): 160 B left, so roughly 1-2 more entries fit; new low-level topics need a new category or trimming.
- Scope sentence omits the e-book style/naming topics it lists.
- Entry 'C#/Unity language hard rules' while the file's own title claims Go/C++/Java/Lua too.
- No locked lines; free to edit.
- No link from this index to compiler-runtime, memory-layout, span-simd-concurrency or jobs-burst-dots (the areas holding low-level rules).

### knowledge/csharp-rules/csharp-language-rules.md: Language-specific hard rules (C#/Unity · Go · C++ · Java · Lua)

Classification: items 1-3 [HARD RULE] (bold inline), items 4-6 [DEFAULT], item 7 untagged

Rule IDs: §1 item 1, §1 item 2, §1 item 3, §1 item 4, §1 item 5, §1 item 6, §1 item 7

Techniques:
- Hot paths hit GC Alloc = 0 B within a frame
- Five allocation sources checked: strings, LINQ, closures, temp collections, boxing
- Closure capture: require static lambda or explicit state
- Three-tier buffers: stackalloc <=512 B, ArrayPool/ListPool, resident pre-allocation
- Boxing: struct as interface, enum dictionary key on legacy Mono, params
- Structs over 16 B passed with in
- Generic constraint (where T : IEffect) instead of interface parameter
- Cache GetComponent/Camera.main; NonAlloc physics; CompareTag
- No Find/SendMessage on hot paths
- Cache coroutine yield objects; prefer UniTask/Awaitable for new code
- Properties: O(1) side-effect-free reads; else method (Load…/Calc…)
- readonly struct with readonly fields as default form
- No mutable structs as dictionary values or property returns
- Expected failures return bool TryXxx(out) or Result
- try/catch acceptable on hot path, throw not
- Subscriptions paired with unsubscription in OnEnable/OnDisable
- async void only in event handlers; else async UniTask/Task

Issues:
- Title promises Go/C++/Java/Lua but the file holds only §1 C#/Unity (other languages live in other-languages/). Title line is preservation-locked.
- 'Beyond the four universal pillars': term undefined in this area (five-goals has five goals; universal rules have 11).
- Near-total duplicate of write-zero-alloc-*.md, write-data-types.md, write-unity-api.md, write-lifecycle.md and the core rule.
- Item 2 'in' over 16 B is [HARD RULE] here vs [DEFAULT] in write-data-types.md and core rule.
- Item 7 untagged; the same rule is [HARD RULE] in write-lifecycle.md and core.
- 'enum used as a dictionary key on legacy Mono': the legacy (.NET 3.5) Mono runtime does not ship in Unity 6.6; repo's gc-allocation/boxing.md says modern Mono/IL2CPP do not box enum keys. Stale for 6.6.
- 'params' listed as boxing: params arrays allocate for any element type; boxing only applies to value types passed into object[].
- 'try/catch on a hot path is acceptable' unconditional: Mono JIT may skip inlining/enregistration around EH regions; IL2CPP emits C++ exception handling; WebGL Enable Exceptions setting changes cost. No backend/platform condition.
- Item 7 'async UniTask/Task' omits Awaitable (Unity 6) and conflicts with write-zero-alloc-pools-boxing-logging.md, which prefers Awaitable/UniTask; Task allocates per call.
- Item 1 says 0 B within a frame; universal-hard-rules-1-7.md rule 2 says only 'no unexpected allocation': strength differs.
- Lines 1,3,5,7,9-15 are preservation-locked: rewording needs evals/content-preservation.json updated in the same change.

### knowledge/csharp-rules/documentation.md: Documentation [HARD RULE]

Classification: [HARD RULE] (file-wide, in heading)

Techniques:
- /// <summary> on every type and member, any visibility
- Serialized inspector fields use [Tooltip] instead
- Overrides/interface implementations undocumented unless behavior differs
- <param> for every parameter; <returns> except void/Task/UniTask
- <see cref> for every type/member/keyword type; <see langword> for keywords
- <c> for unlinkable code (locals, numbers, strings)
- Field-exposing property summary is <see cref="field"/>.
- <br/> separates lines; <i> side notes; <b> warnings (IDE hover rendering)
- Events state when fired with cref; each argument on its own line
- Booleans: 'True if …, false otherwise.'
- Full sentences, third person, period; tooltips same without tags
- Inline // only for why; TODO format; comment on own line above code
- No commented-out code, banners, change journals, bylines
- Re-read affected docs after every change

Issues:
- Not performance-related; no perf issues.
- <returns> exemption lists void, Task, UniTask but omits non-generic Awaitable (Unity 6) and ValueTask.
- Overrides undocumented can trigger CS1591 when XML doc generation is on; xml-doc-tags.md explains the inheritdoc trade-off but this file does not link the condition.
- Almost every line (1,3,5-14,16,18-29) is preservation-locked.

### knowledge/csharp-rules/five-goals.md: C# coding standards: goals

Classification: untagged; 'The goals must be met' (mandatory without a tag)

Rule IDs: goal 1, goal 2, goal 3, goal 4, goal 5

Techniques:
- Choose optimal order of magnitude before coding
- Precompute instead of runtime compute
- Incremental instead of full recompute
- Event-driven instead of polling
- Choose structures by access pattern; allocate by budget
- Pre-set predictable capacities
- Caches need a cap and invalidation policy
- Zero allocation within a frame: no boxing, closures, LINQ, concat, temp collections
- Single responsibility, one-directional dependencies
- Names carry semantics, units and direction

Issues:
- 'what can be event-driven isn't polled' unconditional: event += reallocates invocation lists, ordering and signal-trust audits (universal rule 10) cost; polling can be cheaper for values that change every frame.
- Section numbering '## 1.' is a leftover from the pre-split source doc.
- Duplicates universal rules, core rule and zero-alloc topics.
- Lines 3,5,7-11 preservation-locked.

### knowledge/csharp-rules/naming-namespaces-events.md: Namespaces, types, events and where the e-book differs

Classification: untagged (style reference; plugin rules win over e-book)

Techniques:
- PascalCase namespaces, dot sub-namespaces, may mirror folders
- Use using directives; prefix only for clashing names
- MonoBehaviour file name matches class; one MonoBehaviour per file
- Interfaces: I + ability adjective (IDamageable<T>)
- Classes nouns, methods verbs, no Hungarian notation
- Event names: present participle before, past tense after
- System.Action for most gameplay events (0-16 params)
- Custom EventArgs only when needed (read-only struct example)
- Table of e-book vs plugin differences (m_, k_, s_, handlers, delegates)

Sources:
- https://unity.com/resources/c-sharp-style-guide-unity-6 (p11-22)

Issues:
- Not performance-related.
- No note that event Action += / -= allocates (covered in write-zero-alloc-strings-closures-buffers.md); no link.
- Opens with ## heading while siblings vary between # and ##.
- Only line 20 preservation-locked.

### knowledge/csharp-rules/precedence-and-applicability.md: C# coding standards: precedence (section '## 0. Precedence and applicability')

Classification: info (defines [HARD RULE] vs [DEFAULT] tiers)

Rule IDs: §0

Techniques:
- Project conventions beat skill defaults
- Look for .editorconfig, analyzers, gofmt, .clang-format, checkstyle, CLAUDE.md, .mdc
- Citing project clauses requires verbatim line number
- [HARD RULE] violation fails review; [DEFAULT] applies without project convention
- Hot paths: frame loop, combat, network, high QPS, every-interaction paths
- Cold-path exemption: editor tooling, one-off scripts, initialization

Issues:
- Hot-path list differs from write-scope.md and core rule (lacks UI refresh, coroutine loops, spawn/despawn peaks; adds server term 'high QPS'): one fact in three places.
- 'initialization code' as cold conflicts with spawn peaks being hot and pool warm-up during loading; load hitches are not addressed.
- Multi-language references (gofmt, .clang-format, checkstyle) inside the C# area.
- Lines 3,5,7,9 preservation-locked.

### knowledge/csharp-rules/static-reset-no-domain-reload.md: Static state with Domain Reload off

Classification: untagged in file (made [HARD RULE] by write-lifecycle.md and core rule)

Techniques:
- Non-serialized fields, statics, static event subscribers persist between Play sessions
- [ExecuteAlways]/[ExecuteInEditMode] get no extra OnDisable/OnEnable
- [OnEnteringPlayMode]/[OnExitingPlayMode] on static methods; reset on exit usually
- [AutoStaticsCleanup] resets field on entering Play; [NoAutoStaticsCleanup] opts out
- Containing type must be partial (UAL0012)
- Enable analyzer via .globalconfig build_property.UnityEnableAutoStaticsCleanupAnalysis
- Events/delegates/lists/object refs auto-cleaned; ID counters, GUIStyle/GUIContent kept
- Non-readonly inline initializer re-runs; readonly collection gets Clear()
- Static constructors do not re-run; explicit cctor + AutoStaticsCleanup is UAL0014
- Parameterless Dispose called before reset; make struct Dispose safe on default
- Edit-mode scripts: OnDisable/OnDestroy skipped, unsuitable for reset

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/code-reload-serialization/code-reload/code-reloading-editor/domain-reloading
- https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/scripting-backends/mono

Issues:
- No minimum-version condition for [OnEnteringPlayMode], [AutoStaticsCleanup] and the UAL analyzers (Unity 6.x-only); plugin is meant to be project-agnostic, older projects need RuntimeInitializeOnLoadMethod(SubsystemRegistration).
- 'domain reload is off by default on Play': new-project default vs existing/upgraded projects not distinguished.
- Mono scripting-backend page cited without a claim that uses it.
- No note that players/builds (IL2CPP or Mono) always start with fresh statics; this is an Editor-only concern.
- No classification tag in the file itself.
- No locked lines; free to edit.

### knowledge/csharp-rules/style-formatting-declarations.md: Formatting, declarations and properties [DEFAULT]

Classification: [DEFAULT] (file-wide, in heading)

Techniques:
- One indentation and brace style shared via .editorconfig
- Braces on every if/for/while, also single-line bodies
- Spacing rules for commas, operators, flow-control parentheses
- Line width 80-120; break long lines
- No column alignment except bit flags/data-heavy structs
- Minimal vertical spacing; related methods together
- switch: indented cases plus default that logs or throws
- One declaration per line; drop redundant initializers
- Consistent explicit/implicit private
- var only when right-hand side names the type (plugin rule)
- No special characters, jokes or puns in identifiers
- Expression-bodied read-only property; private setter where needed
- Simple get/set is a property; computation is a method

Sources:
- https://unity.com/resources/c-sharp-style-guide-unity-6 (p11, p13-16, p24-25, p27-34)

Issues:
- Not performance-related.
- switch default rule duplicated in write-lifecycle.md (with the hot-path exception only there).
- Property-vs-method rule duplicated in write-data-types.md and csharp-language-rules.md §1 item 4.
- No locked lines.

### knowledge/csharp-rules/universal-hard-rules-1-7.md: Universal hard rules (heading '## 2. Universal hard rules')

Classification: [HARD RULE] on all 7 (bullet prefix)

Rule IDs: 1, 2, 3, 4, 5, 6, 7

Techniques:
- Hot-path functions with >=2 nesting levels or collections state complexity and N
- No unexpected allocation within a frame or request
- One-directional dependencies; reverse via event/interface pushed down
- Single responsibility expressible in one sentence
- Errors never silent: no empty catch, feedback or explicit comment
- Magic numbers named; find authoritative definition first
- No globally writable singletons, public mutable fields, bare cross-thread sharing

Issues:
- Rule 1 trigger (>=2 nesting or collections, no allocation profile) is narrower than core rule/write-scope.md (all hot-path code, plus allocation profile): conflicting duplicate.
- Rule 2 'no unexpected allocation' is weaker than 0 B/frame [HARD RULE] elsewhere.
- Rules 3-7 duplicated in write-lifecycle.md and core rule.
- Rule 7 bans 'bare cross-thread sharing' but gives no allowed primitives (lock, Interlocked, immutability); concurrency guidance absent in area.
- 'within a request' is server terminology in a Unity area.
- Heading level ## with '2.' numbering leftover; sibling 8-11 file uses #.
- Lines 1,3,5-11 preservation-locked.

### knowledge/csharp-rules/universal-hard-rules-8-11.md: Universal hard rules (continued)

Classification: 8 [DEFAULT], 9 [HARD RULE], 10 [HARD RULE], 11 [DEFAULT]

Rule IDs: 8, 9, 10, 11

Techniques:
- Functions <=50 lines, <=4 params, <=3 nesting; comments explain why
- Check abort paths for every async process x state flag
- Liveness guard on first line of outliving callbacks
- ?. banned on UnityEngine.Object
- In-flight protection on tap requests, reset on success and failure
- Review cleanup order (base before self, Clear() before iterating)
- Bidirectional audit of event signals for false negatives/positives
- Global broadcasts checked subscriber by subscriber
- Twin implementations: list feature points, compare item by item

Issues:
- Rule 9 bans only ?. while write-lifecycle.md and core rule also ban ?? on UnityEngine.Object: inconsistent.
- 'Cleanup order must be reviewed — base before self, Clear() before iterating, and similar patterns are done but ineffective' is ambiguous: reads as if those orders are the anti-patterns without saying the correct order.
- Duplicates write-lifecycle.md lines 5 and 14 and core rule.
- Lines 3-6, 8 preservation-locked.

### knowledge/csharp-rules/write-algorithms.md: Algorithms first (largest payoff)

Classification: lines 3-5 [HARD RULE] (bullet suffix); lines 6-7 untagged

Techniques:
- Complexity x call frequency x max N; O(N) per frame = O(60N)/s
- No hidden O(N) in loops: Contains/Remove/IndexOf to HashSet/Dictionary
- Mark-then-compact or swap-remove instead of Remove(item)
- Hoist invariants (GetComponent, config lookups) out of loops
- Cache plus dirty flag across frames
- Precompute, update incrementally, react to events not polling
- No full per-frame sort of growable list; incremental order or top-K heap
- Early-out on success; coarse spatial pass first
- sqrMagnitude instead of sqrt/magnitude on hot paths

Issues:
- 'O(60N) per second' assumes 60 fps (30/90/120 Hz targets differ) and misuses big-O (constants drop).
- 'No hidden O(N) → HashSet/Dictionary' HARD and unconditional: no small-N threshold, ignores hashing cost and memory; swap-remove changes order (not stated).
- 'compare sqrMagnitude, never sqrt/magnitude' unconditional: true distance is needed for normalization/falloff; sqrt latency is hardware-dependent; Burst equivalents math.distancesq/lengthsq not named.
- No loop-level rules (for vs foreach on arrays/List<T>/Span, copying fields/Length into locals because JITs cannot prove no aliasing, bounds-check elimination).
- Duplicates core rule line 12 and unity-api/antipatterns-b10-b17.md (sqrMagnitude); no link to algorithms/ or compiler-runtime/.
- Lines 1,3-7 preservation-locked.

### knowledge/csharp-rules/write-data-types.md: Data and types

Classification: mixed: line 3 [DEFAULT] plus untagged 'Never' clause; line 4 untagged; line 5 [DEFAULT]

Techniques:
- Structs over 16 B passed with in
- readonly struct as default form
- No mutable structs as dictionary values or property returns
- Generic constraint (where T : IEffect) instead of interface parameter
- Mark classes sealed when not designed for inheritance
- Avoid virtual or interface calls in inner loops
- No throw on hot paths; expected failures return bool TryXxx(out)
- Properties O(1) side-effect-free; heavier work becomes Load…/Calc… method

Issues:
- 'in' over 16 B lacks the readonly-struct condition (defensive copies on non-readonly members); the repo's own gc-allocation/extension-methods-hot-paths.md states it.
- 16 B threshold is ABI/arch- and backend-dependent (Win64 passes >8 B structs by reference anyway; ARM64 HFA up to 4 floats in registers; Mono JIT vs IL2CPP C++).
- 'sealed' benefit is backend-conditional (IL2CPP emits direct calls for sealed/non-virtual methods; Mono JIT devirtualizes little); not stated. Duplicates compiler-runtime/devirtualization.md without link.
- Generic-constraint advice lacks IL2CPP condition: value-type instantiations are specialized, reference types share code, full generic sharing fallback is slower (compiler-runtime/il2cpp-generics-limits.md, unlinked).
- 'throw never' wording under a [DEFAULT] tag: strength mismatch; [DEFAULT] vs csharp-language-rules [HARD RULE] for in.
- 'readonly struct + in' duplicated in compiler-runtime/function-pointers.md and memory-layout/struct-layout.md.
- Lines 1,3-5 preservation-locked.

### knowledge/csharp-rules/write-lifecycle.md: Lifecycle and correctness [HARD RULE]

Classification: [HARD RULE] (file-wide heading); last bullet [DEFAULT]

Techniques:
- Every subscription has matching unsubscription (OnEnable/OnDisable)
- Borrowed/started things returned on completion, abort, repeat trigger, destruction
- Manager-tracked objects unregister in OnDestroy
- Callback targets get manager reference at spawn, not global lookup
- Liveness check on first line; no ?./?? on UnityEngine.Object
- In-flight protection on tap requests
- Reset session-state statics with domain reload off (3 mechanisms)
- Enter Play Mode Options: Domain Reload and Scene Reload toggles
- Re-enable toggles to confirm build-vs-editor differences
- No empty catch or logging-and-continuing
- switch default logs/throws; hot path uses Debug.Assert or [Conditional] log
- One-directional deps, no circular references, single responsibility
- Expose interfaces/plain data across modules; smallest capability parameters
- Named constants; no global writable singletons or public mutable fields
- One spelling per element; units in names; positive booleans; honest verbs
- [DEFAULT] functions <=50 lines, <=4 params, <=3 nesting

Issues:
- Heavy duplicate of universal-hard-rules-1-7/8-11 and core rule (errors, deps, SRP, constants, shared state, sizes, liveness).
- Static reset 'Play default in Unity 6.6' without new-project vs existing-project distinction.
- No 'is null'/'is not null' caveat for UnityEngine.Object (C# 9).
- Naming rules sit under a file-wide [HARD RULE]; elsewhere naming is design guidance.
- Lines 6,7,9 unlocked; 1,3-5,8,10-14 preservation-locked.

### knowledge/csharp-rules/write-scope.md: Unity C# write-time rules

Classification: info plus one [HARD RULE] (line 10)

Techniques:
- Apply whenever writing/editing Unity C#
- Repository conventions beat [DEFAULT]; [HARD RULE] fails review
- Hot path definition list
- Cold paths (editor tools, one-off scripts, initialization) favor readability
- State scope first: hot or cold, followed conventions
- Hot-path code ships complexity, max N, allocation profile
- New modules state responsibility, dependency direction, interface surface

Issues:
- Hot-path definition duplicated in core rule and precedence-and-applicability.md with differing lists.
- Initialization labelled cold without load-hitch caveat.
- Lines 1,3,5,7,9-11 preservation-locked.

### knowledge/csharp-rules/write-unity-api.md: Unity API discipline [HARD RULE]

Classification: [HARD RULE] (file-wide heading)

Techniques:
- Cache GetComponent, Camera.main, Transform outside loops
- Never Find*, FindObjectOfType, SendMessage on hot paths
- NonAlloc physics with pre-allocated buffers
- GetComponents(List<T>), Mesh.GetVertices(List<T>), CompareTag, Input.GetTouch(i)
- Avoid .tag/.name reads
- Animator.StringToHash/Shader.PropertyToID once into static readonly int
- MaterialPropertyBlock instead of renderer.material
- ObjectPool<T> with maxSize cap, warmed during loading, references cleared
- No synchronous Resources.Load on interaction paths
- Thousands of Update objects move to one manager loop

Issues:
- MaterialPropertyBlock 'instead of renderer.material' unconditional: contradicts core rule line 15 and rendering-engine/draw-call-method-choice.md (in URP/HDRP an MPB breaks SRP Batcher and GPU Resident Drawer). Wrong for SRP projects, the Unity 6.6 template default.
- FindObjectOfType is obsolete since Unity 2023.1; Unity 6.6 names are FindFirstObjectByType/FindAnyObjectByType/FindObjectsByType.
- 'NonAlloc physics family' unconditional: Physics2D has no NonAlloc methods (physics/physics-colliders-2d.md); batched RaycastCommand/OverlapSphereCommand jobs not mentioned.
- Input.GetTouch is the legacy Input Manager API: condition (Active Input Handling = Input Manager/Both) missing; Input System (EnhancedTouch) equivalent absent.
- Camera.main internally cached since 2020.2; HARD rationale outdated.
- 'Avoid .tag/.name reads' gives no reason (each read allocates a managed string).
- TryGetComponent (no Editor allocation for a missing component) not mentioned.
- 'Thousands of objects' threshold vague and uncited.
- UnityEngine.Pool has no prewarm API (defaultCapacity only sizes the internal store); how to warm (Get N then Release N) not stated.
- Duplicates unity-api/antipatterns-b1-b9.md and gc-allocation/unity-api-allocations.md; no links to them.
- Lines 1,3-7 preservation-locked (all content lines).

### knowledge/csharp-rules/write-zero-alloc-pools-boxing-logging.md: Zero allocation on hot paths (continued) [HARD RULE: 0 B/frame]

Classification: [HARD RULE: 0 B/frame] (file-wide heading)

Techniques:
- Pre-size predictable collections; doubling growth leaves garbage arrays
- Resident memory budget: owner, cap, over-cap behavior per pool/cache/buffer
- Pool warm-up = realistic simultaneous peak, created during loading
- Pool maxSize = hard alive upper bound; cap below peak causes churn
- Boxing sources: struct as interface/object, params object[], Debug.Log(value)
- Boxing: enum dictionary keys on legacy Mono
- foreach over interface-typed collection, Transform, non-generic IEnumerable
- Iterate concrete types; childCount/GetChild(i) for children
- Cache WaitForSeconds and yield objects; yield return null is free
- Prefer Awaitable (Unity 6+) or UniTask; hot async completes synchronously
- async void only in event handlers
- Hot-path logs via [Conditional] method stripped in Release
- Verify the symbol is undefined in Release

Issues:
- 'Resident memory has a budget' sits under a '0 B/frame' tag: mis-classified (it is a memory-budget rule, not per-frame allocation).
- Enum keys on legacy Mono: runtime absent in Unity 6.6; gc-allocation/boxing.md says modern Mono/IL2CPP do not box. Stale.
- Transform/non-generic IEnumerable listed as boxing: these are enumerator object allocations (plus element boxing only for value types).
- Debug.Log(value) also allocates strings regardless of boxing; framing incomplete.
- 'cache … other yield objects' unconditional: WaitForSecondsRealtime keeps internal timing state, so sharing one instance across concurrent coroutines is unsafe (verify per version).
- 'hot async must usually complete synchronously' vague, no condition or threshold.
- [Conditional] is resolved at the call site's compile: the symbol must be undefined in each calling assembly (asmdef defines), only partly stated.
- Lines 3-8 preservation-locked.

### knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md: Zero allocation on hot paths [HARD RULE: 0 B/frame]

Classification: [HARD RULE: 0 B/frame] (file-wide heading)

Techniques:
- No per-frame concat, interpolation, string.Format
- Update text only on value change
- TMP SetText("Gold: {0}", gold), cached number-string table, ZString
- StringComparison.Ordinal comparisons
- Convert hot string keys to int IDs at startup
- LINQ banned on hot paths; no per-frame iterator allocations
- Long-lived single coroutine is fine
- for loops and reused lists
- Capturing lambdas and method-group conversions allocate; cache delegates in fields
- static lambdas with explicit state
- event +=/-= reallocates invocation list; keep off hot paths
- stackalloc + Span<T> up to 512 B
- ArrayPool<T>.Shared, ListPool<T>, UnityEngine.Pool collection pools, returned in finally/using
- Resident pre-allocated buffers for large long-lived data

Issues:
- Method-group allocation stated without C# version condition (C# 9 allocates; C# 11+ caches static method groups).
- 'lambdas that capture allocate every call': precisely, the closure object is allocated on entry to the scope declaring the captured variable, even if the lambda never runs.
- '≤512 B in the current frame' ambiguous: stack frame vs game frame; stack memory lives until the method returns; no stack-size/platform condition.
- ArrayPool.Rent returns an array of at least the requested length, possibly dirty: track length and clear when needed. Not stated.
- ZString is third-party (Cysharp): suggestion should go through the package catalog/yes rule; no link.
- Lines 1,3-6 preservation-locked.

### knowledge/csharp-rules/xml-doc-tags.md: XML doc tags: which one when

Classification: info (companion to binding documentation.md)

Techniques:
- Tag table: summary, param, typeparam, returns, paramref, typeparamref
- exception cref for contract throws only
- see cref, see href (not <a>), seealso, see langword
- <c> for unlinkable code; <tt> deprecated
- <br/>, <i>, <b> for hover rendering
- remarks, list, example+code, value, para usage
- Not used: inheritdoc (except shipped XML doc files), include, u
- Escape < and > as &lt; &gt;

Sources:
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags

Issues:
- 'The compiler checks every cref and <param> name and warns' only when XML documentation output is enabled (GenerateDocumentationFile / -doc in csc.rsp); Unity builds do not enable it by default (verify); IDEs like Rider flag independently. Condition missing.
- '<tt> is deprecated' unsourced (<tt> is not a recommended C# doc tag at all).
- Not performance-related.
- Only line 6 preservation-locked.

### Conventions
- Two-level index: knowledge/INDEX.md links each category INDEX.md; validator (scripts/validate-skills.cjs) requires every file in a category folder to be linked from that category's INDEX.md and every relative link to resolve.
- Byte budgets enforced by validator: topic file <= 3584 B (workflows exempt), category INDEX <= 2560 B (workflows 6144), top INDEX <= 3072 B, rules/unity-csharp-core.md <= 3584 B. csharp-rules/INDEX.md is at 2400 B, core rule at 3578 B.
- Content preservation: lines of the pre-split skill references are hashed in evals/content-preservation.json (non-blank, trailing whitespace trimmed, link targets emptied); rewording a locked line requires updating the record in the same change (README.md lines 363-366). 15 of 19 in-scope files contain locked lines; INDEX.md, static-reset-no-domain-reload.md, style-formatting-declarations.md have none.
- Committed dist/ bundle must match CI rebuild (README); changes to knowledge need a dist rebuild.
- Category INDEX format: H1 title, one scope sentence, then '- [Title](file.md): short keyword summary' bullets.
- Topic files: kebab-case names, 5-31 lines, 629-2905 B; plain-English imperative bullets; bold lead-in labels ('**Strings:**', '**Boxing:**').
- Heading level inconsistent: some topics start with '#', others with '##'; leftover source numbering ('## 0.', '## 1.', '## 2.', '§1').
- Classification tags: [HARD RULE], [DEFAULT], variant [HARD RULE: 0 B/frame]. Placement varies: file-wide in heading, bullet prefix, bullet suffix, or bold inline; several bullets untagged.
- No stable rule IDs in csharp-rules (only positional numbers: universal 1-11, §1 items 1-7, goals 1-5); other areas use IDs (algorithms A1-A12, unity-api B1-B24).
- Cross-links are relative Markdown links ('../zero-gc/pool-family.md'); csharp-rules links only to design, gc-allocation, zero-gc, algorithms (and core to packages); never to compiler-runtime, memory-layout, span-simd-concurrency, jobs-burst-dots, unity-api, physics, rendering-engine.
- Sources: trailing 'Sources: url, url' line with bare URLs and optional page ranges '(p11-22)'; Unity docs pinned to version path (docs.unity.com/en-us/engine/6000.6/...); xml-doc-tags uses an inline Markdown link. Only 4 of 18 csharp-rules files cite sources.
- Evidence notation: none. No measurements, benchmarks, 'verified on backend/version' notes; numeric thresholds (16 B, 512 B, 50 lines, 60 fps) stated bare.
- Version/backend notes appear inline in parentheses ('Unity 6.6, version-dependent', 'Unity 6+', 'legacy Mono'); no Mono vs IL2CPP vs Burst conditioning in the area.
- Code: inline backticks for APIs; one fenced csharp block (documentation.md); tables for comparisons (e-book vs plugin, XML tags).
- Core rule file: YAML frontmatter paths: ["**/*.cs"], one tagged bullet per rule, links via '../knowledge/...'.
- E-book-derived topics state 'Plugin rules win' and list differences in a table.

### Gaps
- No backend conditioning anywhere in the area (Mono JIT vs IL2CPP vs Burst) and no CPU-architecture conditioning (x64 vs ARM64 ABI, cache line 64 B vs 128 B on Apple silicon).
- No language/API-surface statement for Unity 6.6: C# 9 + .NET Standard 2.1 means no System.Runtime.Intrinsics, no CollectionsMarshal, SkipLocalsInitAttribute must be self-declared, no C# 11 method-group delegate caching, no params Span.
- Struct keys in Dictionary/HashSet without IEquatable<T>/GetHashCode override fall back to ValueType reflection-based Equals/GetHashCode (boxing): absent repo-wide.
- Defensive copies: in on non-readonly struct, readonly field of mutable struct type, C# 8 readonly members, ref readonly returns: missing here (only in gc-allocation/extension-methods-hot-paths.md).
- Static constructors vs beforefieldinit: IL2CPP class-initialization checks on static access: absent repo-wide.
- Loop codegen: for vs foreach over arrays/List<T>/Span, List<T> indexer bounds and version checks, copying fields/Length to locals (aliasing), bounds-check elimination, IL2CPP null/bounds check stripping (Il2CppSetOption): exists in compiler-runtime/ but not linked.
- Inlining: AggressiveInlining on Mono vs IL2CPP, ThrowHelper pattern to keep hot methods inlinable: exists in compiler-runtime/inlining.md, unlinked.
- Branch prediction and branchless code: compiler-runtime/branch-optimization.md, unlinked.
- Memory layout: field ordering/padding, StructLayout, bool size, AoS to SoA, false sharing: memory-layout/, unlinked.
- SIMD: Unity.Mathematics + Burst, Burst intrinsics, System.Numerics.Vector<T> acceleration conditional on Mono/IL2CPP: span-simd-concurrency/simd.md, unlinked.
- Numerics: float vs double, Mathf vs Unity.Mathematics math, int/float conversion cost, division by constants/reciprocal, denormals, FMA, Burst FloatMode/FloatPrecision, cross-platform determinism, checked arithmetic, decimal cost, Mathf.Approximately: absent repo-wide (no FloatMode/denormal/FMA mentions).
- Concurrency: lock/Monitor, Interlocked, volatile and the weak ARM64 memory model, ThreadStatic/ThreadLocal cost, concurrent collection allocations, main-thread-only Unity API, WebGL without threads, big.LITTLE/heterogeneous cores (absent repo-wide); area only says 'bare cross-thread sharing rejected'.
- Unsafe/interop: fixed and pinning, GCHandle, blittable types, P/Invoke marshalling cost, DllImport vs IL2CPP __Internal, UnsafeUtility, NativeArray vs managed arrays, C# 9 function pointers: P/Invoke/blittable absent repo-wide; unsafe/function pointers exist in compiler-runtime/, unlinked.
- Exception cost model per backend and WebGL Enable Exceptions setting: absent.
- Generics on IL2CPP: value-type specialization, shared reference-type code, full generic sharing slow path, constrained calls, EqualityComparer<T>.Default: compiler-runtime/il2cpp-generics-limits.md, unlinked.
- Enum costs: Enum.HasFlag boxing (verify per backend), Enum.ToString/GetValues reflection and allocation: absent repo-wide.
- Allocation-free string building: int.TryFormat into Span<char>, string.Create, StringBuilder reuse, interning: thin here (partly zero-gc/string-system.md).
- Collections: TryGetValue single lookup vs ContainsKey + indexer, capacity vs load factor, RemoveAt(last): algorithms/collection-internals.md, not linked from write-algorithms.md.
- params T[] allocation for non-object element types: missing (only framed as boxing).
- C# 9 'is null' / 'is not null' bypassing UnityEngine.Object equality: absent.
- GC model consequences (Boehm, non-generational, incremental, non-moving, fragmentation): gc-allocation/gc-modes-heap-behavior.md, unlinked.
- Build/compiler configuration affecting performance: Editor Code Optimization Debug vs Release, IL2CPP Compiler Configuration (Debug/Release/Master), IL2CPP code generation (faster runtime vs smaller builds), managed stripping; editor-Debug measurements misleading: not in area.
- Reflection, GetType, Activator.CreateInstance costs; AOT limits on IL2CPP: compiler-runtime/aot-prohibitions.md, unlinked.
- Mono JIT limits (small IL inlining budget, weak struct promotion, no tiered compilation) that make manual hoisting matter: absent.
- Hardware topics: cache hierarchy, prefetching, TLB, mobile thermal throttling and core scheduling: thin repo-wide.

### Duplicates
- Hot-path definition: rules/unity-csharp-core.md line 9, write-scope.md line 5, precedence-and-applicability.md line 9 (three different lists).
- Complexity/N declaration: core line 11, write-scope.md line 10, universal-hard-rules-1-7.md rule 1 (narrower trigger, no allocation profile).
- Zero-alloc clause set: core line 14, csharp-language-rules.md §1.1, write-zero-alloc-strings-closures-buffers.md, write-zero-alloc-pools-boxing-logging.md, five-goals.md goal 3, universal rule 2; outside: gc-allocation/*, zero-gc/three-tier-buffers.md.
- stackalloc <=512 B: core line 14, csharp-language-rules.md §1.1, write-zero-alloc-strings-closures-buffers.md line 6; outside: zero-gc/three-tier-buffers.md, memory-layout/advanced-allocation.md, compiler-runtime/function-pointers.md.
- in over 16 B / readonly struct: core line 21, csharp-language-rules.md §1.2 and §1.5, write-data-types.md line 3; outside: compiler-runtime/function-pointers.md, gc-allocation/extension-methods-hot-paths.md, memory-layout/struct-layout.md, cost-model.md, hotpath-structure.md (16 B). Classification conflicts (HARD vs DEFAULT).
- Generic constraint vs interface parameter: csharp-language-rules.md §1.2, write-data-types.md line 4.
- sealed/virtual calls: write-data-types.md line 4, compiler-runtime/devirtualization.md.
- Unity API caching/Find/SendMessage/NonAlloc/CompareTag: core line 15, csharp-language-rules.md §1.3, write-unity-api.md; outside: unity-api/antipatterns-b1-b9.md, gc-allocation/unity-api-allocations.md, physics/physics-colliders-2d.md.
- MaterialPropertyBlock: core line 15 (conditional) vs write-unity-api.md line 5 (unconditional, contradicting); outside: rendering-engine/draw-call-method-choice.md, drawcalls-batching.md, gpu-resident-drawer-conditions.md.
- Boxing sources: core line 14, csharp-language-rules.md §1.1, write-zero-alloc-pools-boxing-logging.md line 6; outside gc-allocation/boxing.md (which says modern runtimes do not box enum keys).
- Pools warm-up/cap: core line 15, write-unity-api.md line 6, write-zero-alloc-pools-boxing-logging.md line 5; outside zero-gc/pool-family.md.
- Properties O(1)/method naming: csharp-language-rules.md §1.4, write-data-types.md line 5, style-formatting-declarations.md line 23.
- Exceptions/TryXxx: core line 21, csharp-language-rules.md §1.6, write-data-types.md line 5.
- Subscription pairing: core line 17, csharp-language-rules.md §1.7, write-lifecycle.md line 3.
- async void only for event handlers: csharp-language-rules.md §1.7, write-zero-alloc-pools-boxing-logging.md line 7.
- Liveness and ?./??: core line 17, write-lifecycle.md line 5, universal rule 9 (?. only).
- Static reset: core line 17, write-lifecycle.md line 6, static-reset-no-domain-reload.md.
- Errors never silent: core line 19, write-lifecycle.md line 8, universal rule 5.
- Dependencies/SRP: core line 19, write-lifecycle.md line 10, universal rules 3-4, five-goals goal 4.
- Magic numbers and shared mutable state: core line 19, write-lifecycle.md line 12, universal rules 6-7.
- Function size limits: core line 21, write-lifecycle.md line 14, universal rule 8.
- Naming units/booleans: core line 19, write-lifecycle.md line 13, five-goals goal 5.
- XML docs: core line 20, documentation.md, universal rule 8, xml-doc-tags.md.
- Hidden O(N)/hoisting: core line 12, write-algorithms.md lines 4-5; algorithms/ area.
- sqrMagnitude: write-algorithms.md line 7, unity-api/antipatterns-b10-b17.md.
- switch default: style-formatting-declarations.md line 12, write-lifecycle.md line 9.

## Unity-Performance knowledge: workflows/ (13 topics), design/ (22), unity-api/ (12), platforms/ (C#/CPU/IL2CPP/GC/threading subset: 10 of 18). All 4 INDEX.md read. Read-only; nothing edited.

### knowledge/workflows/perf-review.md: Performance review or optimization of project code

Classification: none (all steps declared mandatory once workflow applies)

Rule IDs: refs A1–A12, refs B1–B24, steps 1–4

Techniques:
- Read acceptance criteria and five iron rules first
- Confirm target assembly, platform and scope
- Explore with review-method operators before checklists
- Read runtime compatibility before runtime-dependent recommendations
- Read optimization ladder before choosing optimization layer
- Final omission sweep against A1–A12 and B1–B24
- Folder targets: Glob plus size stats, rank by size x frequency
- Merge cross-file common problems into one entry
- Parallel subagents by file/dimension, one wave, synthesize personally
- Token economy: structural scans, batched multi-pattern evidence greps
- Scale report and verification to target size (<3k lines compact)

Issues:
- Orchestration sentence ('dispatch in one wave, wait for all of them, synthesize personally' + non-delivery rule) duplicated verbatim in zero-gc-execution.md
- Runtime premise list delegated to review method, which omits CPU architecture and Burst (see perf-review-method)

### knowledge/workflows/perf-review-method.md: Review method (exploration operators, coverage dimensions, coverage inventory)

Classification: none (mandatory method)

Rule IDs: six operators (unnumbered), six coverage layers table

Techniques:
- Lifecycle symmetry audit over four paths incl. repeat trigger
- Interrogate underlying cost: JNI, disk flush, stack capture, tree walk
- Follow fan-out setter chains one hop into helpers
- Timeline simulation at action, business cycle, one-hour scales
- Reachability/zero-reference carriers: GUIDs, AddComponent, reflection, link.xml
- Reverse reachability: skip optimizing paths never produced
- Contract consistency: grep every call site of a found convention
- Adversarial self-check before delivery
- Algorithms first: reduce logic to algorithmic essence, compare complexity
- Redundant computation: cache+dirty flag, incremental, event-driven, reversed precompute
- Small n: constants and cache friendliness over complexity
- User-perceived latency ledger (fixed waits, serial waits, throttling)
- Engine layer checks: Animator, tweens, timeouts, VFX residency, newer Unity features
- Push homogeneous work to Jobs+Burst+NativeArray or ECS
- Introduce UniTask, ZString, ZLinq, MemoryPack, LitMotion with rationale
- Six-layer coverage inventory: code, prefabs, imports, settings, build, framework
- Establish premises: backend, unsafe allowed, C# version, graphics API

Issues:
- WRONG for Unity 6.6: 'without unsafe, Span and stackalloc are off the table entirely' — Span<T>, ReadOnlySpan<T> and `Span<T> x = stackalloc T[n]` are safe code (C# 7.2+, .NET Standard 2.1, Unity 2021.2+); only pointer-typed stackalloc needs unsafe. Same error in compiler-runtime/runtime-compatibility.md row 'Span / stackalloc / ArrayPool … Constrained by allowUnsafeCode'
- Execution premises omit CPU architecture (ARM64/x64/Wasm), Burst availability/version, IL2CPP Code Generation mode, managed stripping level, incremental GC, API compatibility level
- 'Hand-rolled loops replacing the BCL can be a regression under an interpreter' correct but no condition for IL2CPP/Mono (where hand-rolled can also lose to vectorized BCL Span helpers)
- Frontier library list unversioned, no AOT/IL2CPP condition in this file (delegated to library-selection)
- 12.3 KB: far above 3.5 KB topic budget (workflows exempt)

### knowledge/workflows/diagnosis.md: Symptom diagnosis

Classification: none

Rule IDs: steps 1–3

Techniques:
- Read acceptance criteria, five iron rules, diagnosis tree
- Narrow via measurement topics or implicated subsystem category
- Runtime compatibility before runtime-dependent recommendations
- Escalate to perf review when it becomes code optimization

Issues:
- Thin pointer file (5 lines); no CPU-bound vs GPU-bound vs GC triage step of its own

### knowledge/workflows/device-acceptance.md: Device acceptance or live incidents

Classification: none (both measures mandatory)

Rule IDs: steps 1–2

Techniques:
- Editor-only view not acceptable for acceptance
- On-device baselines: mean FPS, jank/BigJank, PSS peak, temperature, current
- Baselines per target device tier
- Mark which metric each fix should improve
- Interpret crash rate, ANR, OOM, stutter reports
- Symbolicate IL2CPP builds
- Top-N live remediation; feed live symptoms into diagnosis tree

Issues:
- Tooling China-centric only (PerfDog/WeTest, Bugly/CrashSight); no Android vitals, Firebase Crashlytics, Backtrace, Unity Diagnostics, Xcode Organizer alternatives
- BigJank 'definition' referenced but neither defined nor linked here

### knowledge/workflows/finding-validation.md: Pseudo-optimization checks

Classification: none (mandatory before reporting)

Rule IDs: checks 1–5

Techniques:
- Reachability: call sites incl. reflection, hot-update, UnityEvent
- Reachability: unbound serialized fields, constant branches, upstream gates
- Already handled below: TMP text setter equal-value early-out
- Already handled below: SetActive same-value early-out, importer max size, ASTC default
- Already handled below: non-boxing enum comparer on target runtime
- Self-consistent prescription: [Conditional] useless when macro defined
- Order-of-magnitude truth: per-frame vs event, cap vs live peak
- Magnitude doubt downgrades, never deletes
- Fix side effects: pooling breaks reference-equality skip checks
- Fix side effects: static caches vs hot-update table replacement
- Fix side effects: reused buffers not reentrant
- Don't move closure staleness token into instance field
- Keep perf list separate from correctness red flags

Issues:
- TMP setter early-out stated unconditionally; depends on TMP/uGUI 2.0 version
- SetActive early-out still costs a managed-to-native call; not stated

### knowledge/workflows/perf-reporting.md: Output specification (performance reporting)

Classification: none (mandatory output format)

Rule IDs: three sections, three fix tiers

Techniques:
- Three sections: algorithms/redundancy, allocation, engine/structure
- file:line + problem + fix + estimated gain, sorted by gain
- Algorithmic modeling section: problem, complexity, candidates, recommendation
- Three tiers: direct small diffs, safe cleanups, structural recommendations
- Static conclusions marked needs on-device Profiler confirmation
- Panorama before action; largest-magnitude finding leads body
- Already-meets-the-bar after consistency audit and cost decomposition
- Unverified only for unreachable layers, name the blocker
- Runtime-added components (base-class AddComponent) checked
- Separate correctness red flags section
- Self-check: six operators x coverage dimensions

Issues:
- Verification metrics only frame time, GC Alloc, DrawCalls, PerfDog; no CPU-level evidence (markers per function, IL2CPP release-player timing, variance/warmup)
- No requirement to measure on the shipping backend (IL2CPP vs Editor Mono)

### knowledge/workflows/allocation-inventory.md: 3. Design reminders (allocation inventory)

Classification: none

Techniques:
- Inventory number-to-string display endpoints (text=/SetText)
- Small domain lookup table; large domain dictionary + LRU
- Value dirty check avoids string rebuild and UGUI/TMP rebuild
- Quote critical config premises verbatim; assume worst case
- Compute less before allocating less: version-keyed cache
- Rate log statements by costliest argument expression
- Full-set allocation axes: non-generic enumerators, method groups, strings
- Audit-bucket decisions per specific hit, not category
- Audit bucket is not an exemption bucket
- Per-frame code inherited via mounted components and base classes
- Follow component GUIDs into package cache sources
- Grep repo by stable identifier for copy-pasted hot logic
- Read implementation before claiming allocation (no signature accounting)
- Frequency claims need call-site evidence
- Reachability and multiplier filters before listing
- Third-party SDK allocs: isolate, reduce frequency, GC.Collect on loading
- Pools must have caps; watch memory peak curve

Issues:
- Orphan heading number '## 3.' from pre-split monolith
- 'Deliberate GC.Collect on the loading screen' lacks condition: Boehm is non-compacting, incremental GC slices, Web GC only at frame end
- Method-group delegate allocation not tied to C# version (Unity C# 9 allocates per conversion; C# 11 caching unavailable)
- 10.9 KB

### knowledge/workflows/zero-gc-plan.md: Zero-GC engineering plan, inventory or remediation

Classification: none (steps mandatory; guardrails non-negotiable)

Rule IDs: steps 1–5, rollout steps 1–5, L1/L2/L3

Techniques:
- Declare L1/L2/L3 commitment and acceptance boundary
- Follow committed call chain, classify every allocation site
- Baseline: on-device Profiler, sort GC Alloc, top 20
- Stop bleeding: strings, LINQ, closures, Instantiate, NonAlloc
- Structural replacement: pool family, tiered buffers, alloc-free events
- Library upgrades: UniTask/Awaitable, ZString, ZLinq, MemoryPack, LitMotion
- Guardrails: analyzer severity tiers, CI allocation assertions, PR checklist
- No runtime: rank by frequency, multiplier, allocation shape
- Static lists marked pending on-device confirmation

Issues:
- Orphan heading '## 2.'
- 'Missing NonAlloc overloads' lacks Physics2D caveat (no NonAlloc in Unity 6; ContactFilter2D + List/array overloads)
- Library list unversioned; will date

### knowledge/workflows/zero-gc-execution.md: Execution strategy (zero-GC)

Classification: none

Techniques:
- Rank heavy-allocating files by per-frame path x size
- Fan out subagents by file or sub-chain, one wave
- Missing evidence yields labeled unverified inference
- Ruling clean requires reading pool/cache implementation to bottom
- Pattern x file matrix closure across seven allocation patterns
- Pattern x hit lists; one guardrail template plus apply list

Issues:
- Duplicates perf-review.md orchestration discipline sentence

### knowledge/workflows/zero-gc-reporting.md: Output specification (zero-GC)

Classification: none

Rule IDs: items 1–5

Techniques:
- Lead with tier and scope; state rollout step
- Remediation list: site + bytes/frame, approach, expected result
- Every remediation lands a guardrail (CI assertion or analyzer error dir)
- Acceptance trio: 0 B GC Alloc, GC.CollectionCount soak delta, memory peak
- Selection rationale before third-party library

Issues:
- GC.CollectionCount delta as acceptance metric not qualified for incremental GC (slices) or Web (frame-end only)

### knowledge/workflows/zero-gc-independent-review.md: Independent adversarial final review

Classification: none (mandatory for plans; skippable for rough lead list)

Rule IDs: items 1–3

Techniques:
- Independent subagent re-review with reserved slot
- Pseudo-optimization checks per item
- Opposing-case argument for high-allocation/per-frame items
- Cross-reconcile gates, root-cause groups, double counting
- Append disposition count line

Issues:
- Cross-reconciliation near-duplicate of code-review.md step 3 (gate swallowing, cluster by repair action)

### knowledge/workflows/define-standards.md: Defining standards

Classification: none

Techniques:
- Read precedence and universal hard rules 1–11 first
- Survey repo: keep / add / correct columns
- Deliverable includes toolchain configuration
- State scope when writing code: language, hot/cold, conventions
- Hot-path deliverables carry complexity declaration and allocation profile
- New modules declare responsibility, dependency direction, interface

Issues:
- Orphan heading '## 3.'
- Toolchain config not specified here (analyzers/.editorconfig live in zero-gc/analyzer-severity)

### knowledge/workflows/code-review.md: Code review on design and standards / C# coding standards (Unity client)

Classification: none (protocol steps mandatory; preserves HARD RULE vs DEFAULT)

Rule IDs: Steps 0–4, perspectives A–D, false-positive checks 1–7, P0–P3, three rating anchors

Techniques:
- Step 0 recon: file list, entry-point callers, standards paths
- Four parallel perspective subagents, one wave
- Enumerate full review-object set before judging
- A: data flow and protocol contracts, three-state DTO fields
- B: lifecycle and async ordering, reset moments
- C: asset/config evidence, open serialized files
- D: cross-module consistency, dead code, event pub/sub
- Merge/dedupe by file:line + substance
- Cross-reconciliation: gate swallowing, exclusive symptoms, repair clusters
- Seven false-positive checks
- File-level coverage inventory of zero-finding files
- P0/P1 opposing-case argument; no evidence-free kills
- No findings cap; three closing sections; disposition line
- Severity P0–P3 with three anchors; evidence discipline

Issues:
- Two H1 headings (merged files); 18 KB, largest in scope
- No performance perspective in design review (perf delegated elsewhere)
- Duplicate cross-reconciliation logic with zero-gc-independent-review.md
- Unsourced meta-claim that first six checks are 'systematic blind spots of the model'

### knowledge/design/casing.md: Naming and style: five-language casing quick reference

Classification: HARD RULE (one spelling per element per repo); DEFAULT (C++ column)

Rule IDs: §1

Techniques:
- C#/Go/C++/Java casing table
- C# interfaces prefixed I
- Private fields _camelCase; Unity m_ per project
- Namespaces mirror folder path under assembly root
- One primary type per file, file named after it
- Constants PascalCase or UPPER_SNAKE per project
- Generic params T or T+semantic name

Issues:
- Title says five-language, heading says 'Four-language', table has 4 languages
- No sources; no perf content

### knowledge/design/clean-code-habits.md: Clean-code habits, smells and a test loop

Classification: none

Techniques:
- Use existing Unity features (UnityEngine.Pool, Hex Tilemap)
- Fix root cause, not null-guard symptom
- YAGNI and KISS
- Incremental daily cleanup to production standard
- Consistency over preference
- Clean is not compact: split by responsibility
- DRY = one copy of logic; parameterize differences
- Smell table: naming, god object, fragility, immobility, copy-paste
- Optional test-driven loop with Unity Test Framework

Sources:
- https://unity.com/resources/c-sharp-style-guide-unity-6 (p6-8, p38-47, p54-55, p62-63)

Issues:
- No perf content

### knowledge/design/cohesion.md: High cohesion, low coupling: actionable criteria and refactoring moves

Classification: none

Rule IDs: §1

Techniques:
- What changes together lives together
- Manager/Util/Misc names signal undivided responsibility
- Field-method usage matrix splits false cohesion
- Slice vertically by feature, not lifecycle phase
- Extract steps of long functions
- Data clump into struct/record
- Move domain-bound utilities into domain type
- Metric trends: field sharing, files touched per PR

Issues:
- 'struct/record' with no struct-vs-class condition; C# 9 `record` is a heap class (record struct is C# 10, unavailable in Unity 6.6) — may add allocation on hot paths
- No sources

### knowledge/design/coupling.md: §2 Coupling criteria

Classification: HARD RULE items 1–3; DEFAULT items 4–6

Rule IDs: §2 items 1–6

Techniques:
- No reverse dependencies; invert via lower-layer interfaces
- No circular dependencies; split assemblies
- Narrow surface: interfaces or plain data across boundaries
- Minimum capability parameters (IEnumerable/span/slice)
- Law of Demeter, chain <= 1, DTOs exempt
- Constructor injection; no Instance grabs in methods
- Make temporal coupling explicit or eliminate via types

Issues:
- Item 3 'take IEnumerable' conflicts with B2 on hot paths: foreach over IEnumerable<T> boxes struct enumerators and dispatches via interface; needs hot-path condition (ReadOnlySpan<T>, indexed IReadOnlyList<T>, concrete List<T>)
- Lowercase 'span' ambiguous
- No sources

### knowledge/design/coupling-review-checklist.md: §5 Review quick checklist

Classification: none

Rule IDs: §5

Techniques:
- Why did one requirement touch N modules
- New reverse or cross-layer usings
- Newly public members that could be internal
- Event publishes fact or command
- New Instance calls or global mutable state

Issues:
- Restates coupling.md items (intentional checklist duplicate)

### knowledge/design/decoupling-moves.md: §4 Refactoring moves

Classification: none

Rule IDs: §4 items 1–5

Techniques:
- Extract interface downward
- Extract shared dependency to break cycle
- Parameterize away globals via composition root
- Componentize god class; no partial-class padding
- Anti-corruption layer; MonoBehaviour as thin shell

### knowledge/design/design-anti-patterns.md: §2 Anti-patterns

Classification: none

Rule IDs: §2

Techniques:
- Singleton plague -> DI/composition root
- God class -> componentize
- Anemic model + Util -> logic into type
- Over-abstraction -> YAGNI, abstract at second impl
- Inheritance for reuse -> composition, Liskov
- Event spaghetti -> commands as direct calls
- Config switches carry expiry date
- No layer-by-layer DTO hand copying

Issues:
- Singleton guidance duplicated in unity-api B23, scenes-lifetime.md, scriptableobjects.md, coupling item 5

### knowledge/design/documentation-all-languages.md: Code documentation in every language

Classification: HARD RULE

Techniques:
- Same doc coverage as C# in every language
- File header comment unless single same-named type
- Document params, returns, throws, side effects
- Native format table (JSDoc, PEP 257, Doxygen, Go, Javadoc, LuaLS, PS, shell, HLSL)
- Generated files not edited
- Note:/Warning: prefixes

Issues:
- No perf content

### knowledge/design/module-communication.md: §3 Choosing inter-module communication

Classification: none

Rule IDs: §3

Techniques:
- Upper uses lower: direct call
- Lower notifies upper: events; allocation-free bus on hot paths
- Peers: mediator or orchestrator above
- Cross-tier: pure-data protocol package, versioned fields
- Data-driven config; table knows nothing of module
- Events are past-tense facts, not commands

### knowledge/design/naming-rulings.md: §3 Frequent rulings

Classification: none

Rule IDs: §3

Techniques:
- Units in names (delaySec)
- State-bearing booleans
- GetOrCreate honesty
- No history in names
- Public fields -> properties or private _field
- Go package naming; C++ shadowing -Wshadow
- No redundant type-name prefixes
- Singular enum names; [Flags] plural with None = 0

Issues:
- No perf content

### knowledge/design/patterns-architecture.md: Architecture level (game-oriented)

Classification: DEFAULT (one job per component, 200–300 line soft limit, thin MonoBehaviours)

Techniques:
- Composition over inheritance; >=3-deep cross-cutting tree -> components
- ECS/DoD with SoA for thousands+ entities
- One job per component; RequireComponent + GetComponent in Awake
- Soft 200–300 lines per class
- Thin MonoBehaviours, rules in plain C#
- MVC/MVP/MVVM only for large UIs
- Dirty flag: mark dirty, flush once at frame end

Issues:
- 'thousands+' ECS threshold unconditional (depends on per-entity work, platform)
- 'Refreshing immediately on every assignment is banned' absolute

### knowledge/design/patterns-branching.md: Design patterns: selection criteria and anti-patterns

Classification: DEFAULT (explicit state machine for game behaviour)

Rule IDs: §1

Techniques:
- Patterns only for existing problems; indirection cost
- Data-driven lookup table first
- Strategy interface registered in map
- Hot fixed set: switch over sealed types or enum
- Explicit state machine; >=3 related bools = hidden FSM
- State instances stateless or pooled

Issues:
- 'C# interface calls may box' imprecise: calling through an interface reference never boxes; boxing happens only converting a struct to the interface
- 'switch over sealed types' (isinst chain) not necessarily cheaper than one virtual call; IL2CPP devirtualizes sealed targets; missing generic-constraint alternative
- No link to compiler-runtime/devirtualization.md

### knowledge/design/patterns-collaboration.md: Module collaboration

Classification: none

Techniques:
- Observer: facts only, paired unregistration OnDisable/OnDestroy
- Allocation-free event bus on hot paths
- Command: pooled objects, never new per frame
- Adapter/anti-corruption layer by what I need
- Decorator: prefer additive modifier data
- Template method or delegate injection, hierarchy <= 2
- Facade must not become god-shell

### knowledge/design/patterns-creation.md: Object creation

Classification: none

Techniques:
- Object pool default for high-frequency create/destroy
- Pools need cap and leak detection
- Factory/Builder only when creation logic is worth it
- Flyweight: share immutable, externalize mutable
- Builder at >=5 params; produced object immutable

Issues:
- Pool 'the default' stated unconditionally; trade-offs (resident memory, stale state) live in finding-validation

### knowledge/design/patterns-state-command.md: State, command and event patterns in practice

Classification: DEFAULT (FSM shape, history cap, UnityEvent vs C# events)

Techniques:
- IState Enter/Tick/Exit; serializable plain machine
- States built once in constructor
- States own their exits; no switch in machine
- Hierarchical FSM <= 2 deep
- Transitions as objects on events/SO channels
- Few states: enum + switch
- Undo/redo stacks or list+index
- Cap history with ring buffer
- Pooled command Init carries all params
- UnityEvent only for designer wiring
- event Action/Action<T>, not custom delegate types
- Event queue/command buffer to spread or drop surplus

Issues:
- 'UnityEvent is slower than a C# event' unconditional, no magnitude or source
- 'not custom delegate types' wrong as absolute: Action<T> cannot take Span<T>/ref struct type args or ref/in/out params; custom delegates required there

### knowledge/design/reuse-and-extensions.md: Reuse first: shared helpers and extension methods

Classification: HARD RULE (search before you write); DEFAULT (placement, project-agnostic, package-first, estimate reuse, one static class per type)

Techniques:
- Search order: project, packages, engine/BCL
- find_helper tool, LSP hover, helper-index CLI fallback
- Shared logic in lowest-layer utilities
- Package-first modes: disabled/local/contributor/maintainer
- Extract on second use
- One static class per extended type
- Names state cost (SqrDistanceTo)
- No domain behaviour on foreign types
- Extension methods follow hot-path zero-alloc rules

Issues:
- 3579/3584 B: at topic byte budget
- Embeds tooling commands in knowledge topic

### knowledge/design/scriptableobjects-patterns.md: ScriptableObject patterns: runtime sets, extendable enums, input, debugging

Classification: none

Techniques:
- Runtime set replaces Find*/singleton lists
- HashSet membership O(1), not List.Contains
- Ordered: List with stored index, swap-remove
- Expose struct enumerator; no interface exposure
- No join/leave during iteration
- Clear set at session start (domain reload off)
- Extendable enum assets with stable serialized ids
- Input reader SO re-raises C# events
- Custom editor Raise button for channels

Issues:
- HashSet iteration order unspecified; not noted

### knowledge/design/scriptableobjects-runtime.md: ScriptableObjects at runtime

Classification: none

Techniques:
- SO callback timing (Awake, OnEnable, OnDisable, OnDestroy)
- Per-instance copies via Instantiate once at spawn
- Creator owns and destroys runtime SOs
- Null references before Destroy; managed shell persists
- FromJsonOverwrite into SO
- Convert text data to SO at build time
- Validate player-editable files

Issues:
- 'Reading an SO asset … allocates no parse garbage' overstated: deserialization still allocates managed field objects

### knowledge/design/scriptableobjects.md: ScriptableObjects as data and architecture

Classification: DEFAULT (shared data); HARD RULE (Editor persistence trap; one field one meaning)

Techniques:
- Flyweight shared data; verify with Memory Profiler
- InitialValue + [NonSerialized] RuntimeValue
- Owner resets at session start
- Event channel; iterate listeners backwards
- Strategy as SO asset; per-user state on caller
- Type object per variant
- Prefab vs SO decision
- SO instead of DontDestroyOnLoad singleton
- Cast serialized interface once in Awake

Issues:
- 'One field one meaning' and 'interfaces aren't serialized' duplicated in unity-api/serialization.md

### knowledge/design/semantic-naming.md: §2 Semantic rules

Classification: HARD RULE 1–3; DEFAULT 4–10

Rule IDs: §2 rules 1–10

Techniques:
- Units and coordinate systems in names
- Positive question-form booleans
- Honest verb+object; no IO in properties
- Symmetric pairs
- No information-free words
- Abbreviation rules (HttpClient)
- Scope-proportional name length
- Plural collection names
- No history in names
- Event triad DoorOpened/OnDoorOpened/OpenDoor

### knowledge/design/solid.md: §3 SOLID in practice

Classification: DEFAULT (abstract base vs interface)

Rule IDs: §3

Techniques:
- S/O/L/I/D one-line criteria
- Hot-path exemption: flat data, concrete types inside frame loop
- Abstraction boundary at system assembly time
- Abstract base for is-a core; interfaces for cross-cutting
- Default interface members hold no instance fields

Issues:
- Hot-path exemption omits zero-cost abstraction options (sealed, struct generic constraints) — see compiler-runtime/devirtualization.md
- Default interface members need runtime support (Unity 2021.2+); no version note

### knowledge/design/style-clauses.md: §4 Style clauses

Classification: HARD RULE (formatter); DEFAULT (rest)

Rule IDs: §4

Techniques:
- Mandatory formatter (dotnet format/.editorconfig)
- Initialize at declaration near first use
- Early return guard clauses
- One thing per line; no nested ternaries
- No hidden side effects in query-named methods
- out/ref only as single-purpose output
- No bool mode parameters
- Few overloads, different arity
- Member order; no #region; var only when type named

Issues:
- 'out/ref only when output is single purpose' lacks perf exception for `in`/`ref` large-struct passing and caller-provided Span destination buffers

### knowledge/unity-api/antipatterns-b1-b9.md: Baseline anti-patterns, group B (B1–B9)

Classification: none (baseline checklist; no tags)

Rule IDs: B1, B2, B3, B4, B5, B6, B7, B8, B9

Techniques:
- B1 cache GetComponent/Camera.main/Find; index serialized arrays not names
- B2 for loops; no LINQ or interface foreach on hot paths
- B3 cache text, reuse StringBuilder, alloc-free number formatting
- B4 cache delegates, static lambdas, no hot-path subscribe
- B5 generic APIs; enum key comparer on old runtimes
- B6 UnityEngine.Pool.ObjectPool<T> for high-frequency objects
- B7 NonAlloc / preallocated buffer / RaycastCommand
- B8 sharedMaterial or MaterialPropertyBlock
- B9 Animator.StringToHash / Shader.PropertyToID

Issues:
- B1 'lookup APIs only permitted during initialization' absolute; Camera.main cached internally since 2020.2, so stale for Unity 6.6
- B2 overbroad: foreach over concrete List<T>/arrays doesn't allocate; problem is interface-typed/non-generic collections
- B3 'allocation-free APIs' unnamed (TMP SetText, int.TryFormat(Span<char>) in .NET Standard 2.1)
- B4 'static lambdas' (C# 9) only enforce no-capture; non-capturing lambdas already cached; method-group conversion allocates per conversion in C# 9 — not stated
- B5 'concatenating an int into a string': verify — modern Roslyn emits ToString() for `+` of primitives (string alloc, no box); C# 9 `$"{i}"` lowers to string.Format(object) and boxes
- B7 missing Physics2D caveat (no NonAlloc in Unity 6; ContactFilter2D + List/array overloads)
- No sources; duplicates csharp-rules/write-unity-api.md, gc-allocation/unity-api-allocations.md, gc-allocation/boxing.md, gc-allocation/closures-delegates.md

### knowledge/unity-api/antipatterns-b10-b17.md: Baseline anti-patterns, group B (B10–B17)

Classification: none

Rule IDs: B10, B11, B12, B13, B14, B15, B16, B17

Techniques:
- B10 CompareTag instead of .tag
- B11 sqrMagnitude vs squared threshold
- B12 one manager instead of many tiny Updates
- B13 cache yield object or Awaitable/UniTask
- B14 Canvas toggling/CanvasGroup instead of SetActive trees
- B15 Addressables async; InstantiateAsync (2022.3.20+)
- B16 [Conditional] log wrappers or #if; no projection in log args
- B17 explicit access interface; cached delegate or source generator

Issues:
- B11 sqrt cost stated unconditionally (matters only in large inner loops)
- B16 missing conditions: method must return void; symbol evaluated at call-site assembly (asmdef defines); doesn't strip delegate invocations
- B17 missing AOT condition: under IL2CPP use Delegate.CreateDelegate, not Expression.Compile/Reflection.Emit (no JIT; interpreter fallback); stripping needs link.xml/[Preserve]; source generators need Unity 2021.2+
- B12 duplicates update-architecture.md, event-function-cost.md, code-hygiene.md; B13 duplicates gc-allocation/coroutine-cost-lifetime.md
- No sources

### knowledge/unity-api/antipatterns-b18-b20.md: Baseline anti-patterns, group B (B18–B20)

Classification: none

Rule IDs: B18, B19, B20

Techniques:
- B18 no async void + Task.Delay for Unity object timing
- B18 Task.Delay ignores timeScale; liveness check after await
- B18 coroutine + destroy guard or UniTask + destroy token
- B19 Play(state,0,0f) idle state instead of Rebind/enable toggle
- B20 waiting utility: null check, enabled check, timeout
- B20 prefer event-driven completion (TaskCompletionSource, callbacks)

Issues:
- B18 omits first-party Awaitable + destroyCancellationToken (in code-hygiene.md instead) — split duplicate
- 'Exceptions from async void have no receiver' imprecise: rethrown on UnitySynchronizationContext and logged, but uncatchable by caller
- B19 animation-specific; duplicates animation/animator-binding.md
- No sources

### knowledge/unity-api/antipatterns-b21-b22.md: Baseline anti-patterns, group B (B21–B22)

Classification: none

Rule IDs: B21, B22

Techniques:
- B21 generation guard (seq) in timeout closures
- B21 cancel timeout on success path
- B21 one handle per wait class (cached Coroutine/CTS)
- B22 cache process-invariant values (device ID) once
- B22 no explicit PlayerPrefs.Save/sync IO on critical frames
- B22 defer clipboard reads; audit critical-frame call chain

Issues:
- 'Can block for hundreds of ms on iOS' unsourced number
- No sources

### knowledge/unity-api/antipatterns-b23-b24.md: Baseline anti-patterns, group B (B23–B24)

Classification: none

Rule IDs: B23, B24

Techniques:
- B23 guard singleton reads with HasInstance()
- B23 grep all call sites once a guard convention exists
- B24 extract needed scalars, null large message reference

Issues:
- B24 'the Mono heap only rises' backend/version dependent: Boehm on both Mono and IL2CPP; Unity can release empty heap sections; IL2CPP not named
- B23 duplicates design-anti-patterns.md singleton plague and scenes-lifetime.md

### knowledge/unity-api/code-hygiene.md: Code hygiene: callbacks, transforms, logging, async

Classification: none

Techniques:
- Delete empty Unity callbacks
- No runtime AddComponent; instantiate configured prefab
- Instantiate with parent/pose
- SetPositionAndRotation over separate writes
- Flat hierarchies for parallel transform update
- Strip Debug.DrawLine/DrawRay via [Conditional]
- Release Stack Trace None
- Regex: static readonly instance or span parsing
- destroyCancellationToken on MonoBehaviour awaits; let OCE end method

Issues:
- 'Deep hierarchies also cost … GC' unsourced/dubious
- Regex 'RegexOptions.Compiled where runtime supports it' doesn't name backends: ignored under IL2CPP/AOT, Reflection.Emit startup cost on Mono; no Regex source generator in .NET Standard 2.1
- 'No AddComponent at runtime' absolute
- Duplicates B12, B16, B18; no sources

### knowledge/unity-api/event-function-cost.md: Event function cost and Player loop

Classification: none

Techniques:
- Native-to-managed cost per Update/FixedUpdate/LateUpdate
- Update manager pays off at hundreds/thousands, many early returns
- Register only while work is needed
- Manager iteration vs unregister (iterate backwards)
- Prefab MonoBehaviour count raises Instantiate cost
- Empty OnGUI adds IMGUI per frame
- Physics in FixedUpdate; LateUpdate only for post-animation
- Awake before any Start; cross-object order arbitrary
- PlayerLoop insert/remove systems at startup

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/scripting/managing-update-order/events-per-frame-optimization
- https://docs.unity.com/en-us/engine/6000.6/manual/scripting/managing-update-order/event-functions
- https://docs.unity.com/en-us/engine/6000.6/manual/scripting/managing-update-order/player-loop-customizing

Issues:
- Overlaps update-architecture.md and B12

### knowledge/unity-api/navmesh.md: NavMesh setup (AI Navigation package)

Classification: none

Techniques:
- One NavMeshSurface per agent type
- Rebake after agent settings change
- Limit object collection to walkable ground
- NavMeshModifier/Obstacle/ModifierVolume exclusions

Issues:
- Not C#/CPU; misfiled under unity-api for this goal

### knowledge/unity-api/scenes-lifetime.md: Scenes and object lifetime

Classification: none

Techniques:
- Persistent scene + additive loads instead of DontDestroyOnLoad
- Boot scene as composition root
- playModeStartScene forces boot scene
- Owner destroys what it owns; entity reports events
- Clean shutdown: no statics, tasks, static subscriptions survive
- Light Awake/OnEnable/Start; continue after first frame

Issues:
- Cites 'SOLID e-book' without URL; uses '(unverified: …)' marker

### knowledge/unity-api/serialization.md: Serialization and Inspector data

Classification: none

Techniques:
- FormerlySerializedAs on rename
- SerializeReference for polymorphic plain C#
- Interfaces via SerializeReference or Object + OnValidate check
- Cheap side-effect-free OnValidate
- One serialized field one purpose
- Serialized enums: explicit values, append only
- [Range] on bounded numbers
- Group data in [Serializable] struct/class

Issues:
- Duplicates scriptableobjects.md rules
- SerializeReference serialization/load cost not mentioned
- No sources

### knowledge/unity-api/time-delta-handling.md: Frame time variation: maximumDeltaTime, smoothDeltaTime, unscaled time

Classification: none

Techniques:
- Spike causes: computation, GC, competing processes, blocking loads
- maximumDeltaTime cap (0.3333 s) and Time.time lag
- smoothDeltaTime lags ~8 frames after spike
- Unscaled time for UI during slow motion
- Fixed update cadence above/below fixed rate
- Simulate hitches testing

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/scripting/managing-time-and-frame-rate/time-handling-variations
- https://docs.unity.com/en-us/engine/6000.6/manual/scripting/managing-time-and-frame-rate/fixed-updates

### knowledge/unity-api/update-architecture.md: 3. Update architecture

Classification: none

Techniques:
- Manager loop calling Tick(dt) over List<Unit>
- Time-slice 1/N per frame; rate-reduce by distance
- Port manager loop to Job later
- Stop updating invisible objects
- Set targetFrameRate explicitly (mobile 30)

Issues:
- 'Eats several milliseconds (regardless of the function body)' unconditional; no count, device, backend or source
- Orphan heading '## 3.'
- Duplicates B12, event-function-cost.md; 'mobile defaults to 30' duplicates mobile.md and guides/project-settings-runtime.md

### knowledge/platforms/mobile.md: Mobile (iOS and Android)

Classification: none (no platform tag in title)

Techniques:
- Spend ~65% of frame time for thermal headroom
- Default 30 fps; lower targetFrameRate for static scenes
- Device-enforced vsync: near miss costs full interval
- Disable accelerometer frequency
- Forward default; Forward+ for GPU Resident Drawer
- Each camera up to ~1 ms CPU on low-end
- ASTC; PVRTC/ETC2 fallbacks
- 22,050 Hz SFX
- Adaptive Performance thermal scaling
- Short profiling bursts, 10–15 min cooldown, min/max devices
- Native tools; FTrace/Perfetto for CPU frequency scaling

Issues:
- No Sources line though figures come from e-books (65%, ~1 ms/camera) and are unconditional
- Adaptive Performance Samsung-only claim self-flagged possibly outdated
- No CPU-side rules (big.LITTLE, ARM64, IL2CPP)

### knowledge/platforms/android-runtime.md: Android: threads, startup, game mode, Vulkan [Android]

Classification: none (platform tag [Android])

Techniques:
- Keep default thread affinity/priority unless targeting devices
- Launch args for main/jobworker/gfx priority and affinity
- -job-worker-count
- Big core = capacity >= 2x slowest; cpucapacity-threshold
- reportFullyDrawn manual call
- Game state hinting (Android 13+)
- Game mode Battery/Performance adaptation
- Vulkan pre-rotation
- Vulkan device filtering / hardware profiles
- Foldables, App Category = Game

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/thread-configuration
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/optimize-application-startup
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/game-state-hinting
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/optimize-for-user-preferences
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/graphics/vulkan-swapchain-pre-rotation
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/graphics/vulkanapi-graphics-jobs-configuration
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/large-screen-and-foldable-support

Issues:
- 3581/3584 B: at topic budget
- No note on runtime JobsUtility.JobWorkerCount or big.LITTLE effect on job scheduling

### knowledge/platforms/console.md: Console (Xbox and PlayStation)

Classification: none

Techniques:
- Budget from lowest-spec retail RAM share (~80%)
- Addressables: uncompressed, CRC off, filename naming
- PlayStation IL2CPP: fast dev levels; Optimized Compile/Remove Unused Code/Optimized link
- XMA / ATRAC9 audio
- Graphics Jobs Split
- Avoid tessellation; compute over geometry shaders
- Wavefront occupancy, Async Compute
- PIX, Razor, Superluminal

Issues:
- No Sources line; PlayStation option names unverifiable publicly
- 'Graphics Jobs Split (DX12 and Vulkan)' on console page: PlayStation uses neither API; platform condition unclear

### knowledge/platforms/pc.md: PC (Windows, macOS, Linux standalone)

Classification: none

Techniques:
- BC7 / DXT1 textures
- 44.1 kHz audio
- Use Fast Midphase
- Graphics Jobs Split on DX12/Vulkan
- Windows Addressables LZ4, CRC
- Run In Background for Frame Debugger
- CPU profilers: Superluminal, VTune, uProf, Samply, PIX

Issues:
- No Sources line
- No CPU ISA guidance (SSE/AVX2 baseline, Burst target selection, Apple silicon ARM64)

### knowledge/platforms/web.md: Web (Unity Web / WebGL)

Classification: none

Techniques:
- targetFrameRate -1; Safari caps 60
- WebAssembly overhead: profile
- Brotli; decompression fallback off
- Strip Engine Code on
- Enable Exceptions None or WebAssembly 2023
- WebAssembly 2023 (BigInt, bulk memory, SIMD)
- Code Optimization Disk Size with LTO for release
- Firefox Profiler, Chrome DevTools

Issues:
- No Sources line
- No statement that managed C# threads are unavailable on Web or that Wasm SIMD is 128-bit only

### knowledge/platforms/web-memory-loading.md: Web: memory, GC, loading, caching [Web]

Classification: none (platform tag [Web])

Techniques:
- Contiguous heap up to 16 GB; growth can crash
- Initial Memory Size for mobile browsers
- Max Memory > 4 GB slows runtime (larger pointers)
- GC only at frame end; linear garbage -> quadratic memory
- Preallocate StringBuilder/List capacity; TrimExcess
- Avoid per-frame delegate/event registration
- Burst/NativeArray bypass GC
- Unload bundles promptly; main-thread decompression
- Strip bundle-only classes via manifest path
- Data Caching / cacheControl
- Background tab throttling
- Non-Burst jobs on main thread; Burst 1.8.26+ workers; Complete late
- devicePixelRatio for fill rate

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/memory
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/performance
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/caching
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/building-distribution/assetbundles
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/web-multithreading/burst
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/canvas-size

Issues:
- 'NativeArray<T> (Temp allocator) bypass the GC' imprecise: every allocator bypasses GC
- 16 GB / >4 GB heap lacks version condition (older Unity Web capped lower)

### knowledge/platforms/mobile-build-size.md: Android and iOS: build size and delivery [mobile]

Classification: none (platform tag [mobile])

Techniques:
- Split APKs per architecture / AAB
- Split Application Binary (OBB / asset packs)
- Compression method trade-off
- Minify (ProGuard) with keep rules
- Xcode Archive; 200 MB OTA margin
- Strip Engine Code, Fast but no exceptions, .NET Standard
- Avoid generic containers with value types
- Test stripped build in simulator
- App thinning, ODR, app slicing

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/building-and-delivering/optimize-distribution-size
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/iphone/ios-developing/performance/player-size-optimization
- https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/iphone/ios-building-and-delivering/app-thinning/ios-app-slicing

Issues:
- 'Avoid generic containers with value types' unconditional; conflicts with boxing/zero-GC guidance; trade-off only when size-bound; IL2CPP Code Generation 'Faster (smaller) builds' (full generic sharing) not mentioned; compiler-runtime/aot-prohibitions.md states it conditionally
- 'Fast but no exceptions' risk (any exception crashes) not stated

### knowledge/platforms/xr.md: XR (VR, AR, MR)

Classification: none

Techniques:
- 72/90/120 fps budgets
- Judge worst frames, not average
- Single Pass Instanced
- Foveated rendering (OpenXR, PSVR2)
- Meta tools plus Arm tools on Quest
- visionOS URP foveation, depth writes
- Comfort: teleport, snap turn, vignette
- Quest setup: OpenXR, ASTC, Performant, one lightmap

Issues:
- No Sources line; CPU side limited to frame budget

### knowledge/platforms/xr-resolution-foveation.md: XR: resolution control, foveation, frame timing [XR]

Classification: none (platform tag [XR])

Techniques:
- renderViewportScale per-frame lever
- URP Dynamic Resolution with post-processing
- Never change Render Scale per frame
- Fixed/gaze foveation; dynamic foveation requirements
- XR.WaitForGPU: GPU-bound vs CPU-bound
- Missed frame -> repeat/reproject/half rate

Sources:
- https://docs.unity.com/en-us/engine/6000.6/manual/xr/graphics/resolution-scaling
- https://docs.unity.com/en-us/engine/6000.6/manual/xr/graphics/foveated-rendering/introduction
- https://docs.unity.com/en-us/engine/6000.6/manual/xr/graphics/foveated-rendering/enable
- https://docs.unity.com/en-us/engine/6000.6/manual/xr/graphics/foveated-rendering/support
- https://docs.unity.com/en-us/engine/6000.6/manual/xr/graphics/vrframe-timing

### knowledge/platforms/xr-meta-vr-glasses.md: XR: Meta VR Glasses and Quest, quad views, subsampled layout [XR]

Classification: none (platform tag [XR])

Techniques:
- Device facts: tiles, 37 ppd
- Re-evaluate FFR when porting
- Gaze foveation vs Quad Views benchmark
- Quad Views adds CPU cost; profile
- Subsampled layout (Vulkan)
- Dynamic resolution + Adaptive Performance
- Ship IL2CPP + ARM64; 32-bit only for iteration

Sources:
- https://unity.com/resources/build-xr-with-unity-meta-xr (p7-8, p29-31, p33, p52-56)

### Conventions
- Two-level index: knowledge/INDEX.md -> <category>/INDEX.md -> topic; category INDEX line format '- [Title](file.md): comma keyword list'; workflows INDEX lists entry workflows with owning skill in parentheses plus a 'Read only when a workflow step says so' line
- Hard budgets enforced by scripts/validate-skills.cjs: topic <= 3584 B (workflows exempt), category INDEX <= 2560 B (workflows INDEX 6144 B), top INDEX <= 3072 B; every topic must be linked from its category INDEX; all relative links must resolve (none broken in scope)
- Near-cap files: design/INDEX.md 2540/2560 B (20 B headroom — new design topics need INDEX trimming), design/reuse-and-extensions.md 3579/3584 B, platforms/android-runtime.md 3581/3584 B
- Content preservation: evals/content-preservation.json holds SHA-256 hashes of pre-split lines; each must still exist verbatim somewhere (link targets normalized). Rewording/deleting an existing line (e.g. the wrong Span/unsafe sentence) fails validation unless the hash record is updated
- Classification tags '[HARD RULE]' / '[DEFAULT]' defined in knowledge/INDEX.md (HARD RULE violation fails review; DEFAULT yields to project convention); placed as bullet prefix in bold or as suffix after a bold lead; present only in design (casing, coupling, documentation, patterns-*, reuse, scriptableobjects, semantic-naming, solid, style-clauses); absent from all unity-api, workflows and platforms topics
- Platform tags in H2 title suffix: [Android], [Web], [mobile], [XR] — inconsistent casing, missing on mobile.md, xr.md, web.md, console.md, pc.md; platform files start with 'Open only when…' / 'Open when:' trigger line
- Rule IDs: unity-api B1–B24 as tables '| # | Anti-pattern | Problem | Fix |' split across 5 files; algorithms A1–A12 referenced; design uses orphan §1–§5 section numbers and 'item N'/'rule N' cross-refs; workflows use P0–P3, L1–L3, step/check numbers
- Heading inconsistency from pre-split monoliths: some topics start with H1, many with H2 or H3, orphan numbering ('## 3. Update architecture', '## 2. The five-step rollout', '## 3. Design reminders', '## 4. Review execution protocol'); code-review.md has two H1s
- Citations: trailing 'Sources: url, url' line; Unity manual URLs pinned to docs.unity.com/en-us/engine/6000.6/…; e-books cited with page ranges '(p7-8, p29-31)'; most unity-api, design and all workflow topics have no Sources line
- Evidence/hedge notation: '(unverified: …)', 'the manual's example', 'the book says', 'per the manual', 'may be outdated; check …'; trade-off clauses 'Cost:', 'When not to:', 'Not for …'
- Style: terse imperative bullets with bold lead phrase; tables for rulings/anti-patterns; minimal C# code blocks; link to the owning topic instead of restating ('Each fact in one place')
- Out of CPU/C# scope, filename only: platforms/web-assets-media.md, xr-setup.md, xr-shaders.md, xr-interaction.md, xr-hands-eyes-input.md, xr-visionos-polyspatial.md, xr-multiview-tiles.md (one line: Quest profile defaults IL2CPP/ARM64), xr-urp-untethered.md (one line: GPU Resident Drawer only if strictly CPU-bound); unity-api/navmesh.md also non-C#

### Gaps
- platforms: no CPU-architecture topic — ARM64 vs x86-64 vs Wasm32/64: NEON vs SSE4/AVX2 availability, Burst target ISA per platform, 64- vs 128-byte cache lines (Apple silicon), weak ARM memory ordering, big.LITTLE effect on Job System worker count/scheduling, armv7 deprecation
- platforms/web: no rule that managed C# threads are unavailable, Wasm SIMD is 128-bit only, Burst-on-Web SIMD limits, i64/pointer cost under Wasm64
- platforms: no per-platform backend matrix (where Mono vs IL2CPP-only/AOT applies: iOS, consoles, Web, Quest) and IL2CPP Code Generation mode / full generic sharing trade-offs
- platforms: no sustained-performance/thermal CPU APIs (Android sustained performance mode, iOS thermalState) beyond Adaptive Performance
- unity-api: no UnityEngine.Object null-check cost (overloaded ==, implicit bool, ?./?? pitfalls, `is null` semantics)
- unity-api: no transform property cost rules (position/rotation getters walk hierarchy; cache locals; GetPositionAndRotation/SetLocalPositionAndRotation; TransformAccessArray)
- unity-api: no Vector3/Quaternion operator call overhead under Mono/IL2CPP vs manual component math, Mathf vs System.MathF vs Unity.Mathematics + Burst
- unity-api: no hoisting of property calls in loops (Count/Length/Time.deltaTime), TryGetComponent vs GetComponent, GetComponentsInChildren(List<T>)
- unity-api: no main-thread-only API rule for threads/jobs; UnityEngine.Random vs Unity.Mathematics.Random thread safety
- unity-api: no NativeArray-based engine APIs (Mesh.MeshData, SetVertexBufferData, AcquireReadOnlyMeshData) or RaycastCommand/batched query detail
- workflows: no C# microbenchmark workflow (Performance Testing package Measure.Method, warmup, iterations, variance, release IL2CPP player vs Editor Mono, Stopwatch resolution)
- workflows: no codegen inspection step (IL2CPP-generated C++ under Library/Bee, Burst Inspector, native profiler disassembly) to verify inlining, bounds checks, vectorization
- workflows: runtime premises omit CPU arch, Burst version, IL2CPP codegen mode, stripping level, incremental GC, API compatibility level, Enter Play Mode options
- workflows: no review dimension for concurrency correctness (data races, Interlocked/lock cost, false sharing, async context) or numeric precision/determinism
- design: no struct vs class selection rule (size, copy cost, defensive copies; readonly struct; in parameters); C# 9 record is a class
- design: no sealed-by-default / generic-constraint dispatch guidance linking compiler-runtime/devirtualization.md from patterns-branching and solid hot-path exemption
- design: no zero-alloc API-shape rules (TryX + out, caller-provided Span<T> destinations, struct enumerators, IReadOnlyList exposure cost)
- design: no exceptions-as-control-flow cost rule (and IL2CPP/Web exception-disabled builds)
- design: no IEquatable<T>/GetHashCode rules for struct dictionary keys
- General low-level topics absent from these four areas (expected in other categories): loops (bounds-check elimination, Il2CppSetOption, unrolling, hoisting), branch prediction/branchless code, numerics (float vs double on ARM, denormals/FTZ, FMA, integer division by constants, Burst FloatMode), unsafe/interop (blittable marshaling, P/Invoke on IL2CPP, MonoPInvokeCallback, GCHandle/fixed pinning)

### Duplicates
- Update manager / per-object callback cost: unity-api B12 = update-architecture.md = event-function-cost.md = code-hygiene.md (empty callbacks)
- Log argument stripping: B16 = code-hygiene.md (Debug.DrawLine [Conditional]) = workflows/allocation-inventory.md (rate logs by costliest argument) = finding-validation check 3
- Async lifetime: B18 fix = code-hygiene.md destroyCancellationToken section; B20/B21 overlap on wait guards
- Singletons: B23 = design-anti-patterns.md 'Singleton plague' = coupling.md item 5 = scenes-lifetime.md = scriptableobjects.md 'Instead of a DontDestroyOnLoad singleton'
- Serialization: serialization.md 'One serialized field, one purpose' and 'Interfaces are not serialized' = scriptableobjects.md HARD RULE 'One field, one meaning', 'Editor persistence trap', 'Interfaces aren't serialized'
- Pooling: B6 = patterns-creation.md object pool = clean-code-habits.md (UnityEngine.Pool) = patterns-collaboration.md command pooling
- Allocation-free events: module-communication.md = patterns-collaboration.md = patterns-state-command.md events = scriptableobjects.md event channel
- targetFrameRate mobile 30: update-architecture.md = mobile.md = guides/project-settings-runtime.md
- Graphics Jobs Split: console.md = pc.md
- Orchestration discipline sentence verbatim: workflows/perf-review.md = workflows/zero-gc-execution.md
- Cross-reconciliation (gate swallowing, cluster by repair action, double counting): workflows/code-review.md step 3 = workflows/zero-gc-independent-review.md
- Reachability/dead-code evidence bar: perf-review-method.md = finding-validation.md check 1 = code-review.md check 7 = allocation-inventory.md two filters
- Cross-category: B9/B10 = csharp-rules/write-unity-api.md = gc-allocation/unity-api-allocations.md; B7 = csharp-rules/write-unity-api.md + physics/physics-colliders-2d.md; B5 = gc-allocation/boxing.md; B4 = gc-allocation/closures-delegates.md; B11 = csharp-rules/write-algorithms.md; B13 = gc-allocation/coroutine-cost-lifetime.md; B18 async void = csharp-rules/csharp-language-rules.md rule 7; B19 = animation/animator-binding.md; mobile-build-size value-type generics = compiler-runtime/aot-prohibitions.md
- Wrong Span/stackalloc-needs-unsafe claim appears in both workflows/perf-review-method.md and compiler-runtime/runtime-compatibility.md

## knowledge/algorithms/ (INDEX + 8 topics) and knowledge/memory-layout/ (INDEX + 7 topics), Unity-Performance plugin, read-only audit for Unity 6.6 (C# 9, .NET Standard 2.1, Mono, IL2CPP, Burst)

### knowledge/algorithms/INDEX.md: Algorithms and data structures

Classification: info (category index)

Techniques:
- Index of complexity, selection, space, cache, containers, collections topics
- Lists anti-patterns A1-A12 split over two files

Issues:
- Advertises a per-language container table (C#, Go, C++, Java, Lua) inside a Unity C# category although an other-languages category exists
- Not hash-locked; 1191 B of the 2560 B index budget

### knowledge/algorithms/antipatterns-a1-a6.md: Baseline anti-pattern checklist (review safety net, a floor, not a ceiling) / Group A

Classification: untagged checklist table (review fallback); no [HARD RULE]/[DEFAULT] tags

Rule IDs: A1, A2, A3, A4, A5, A6

Techniques:
- A1 nested-loop pairing replaced by Dictionary/HashSet index
- Pre-allocate and reuse the index container, no per-frame allocation
- A2 List.Contains/Find/IndexOf membership switched to HashSet above n about 16
- A2 alternative: keep sorted order and binary-search
- A3 cache invariant results behind a dirty flag
- A3 invalidate on events instead of polling and comparing
- A4 cache repeated expensive calls within a frame (local or frame stamp)
- A4 pass computed results down the call chain
- A5 incremental update via dirty list or change-set events
- A6 top-1 by linear scan, top-K by heap
- A6 maintain nearly-sorted data by insertion

Issues:
- Intro cites '#8' as an example ID; group B rows are numbered 1-24 without a 'B' prefix (unity-api/antipatterns-b1-b9.md), so '#8' is ambiguous
- A2 crossover n about 16 stated without source or evidence level; depends on element type, comparer (EqualityComparer<T>.Default behavior differs Mono vs IL2CPP), key hashing cost (strings), and cache residency
- A1/A2 hash-index advice omits the struct-key condition: keys need IEquatable<T> or a custom IEqualityComparer<T>, otherwise ValueType.Equals/GetHashCode box or use reflection on Mono/IL2CPP
- A6 omits O(n) selection (quickselect/introselect) for unordered top-K; a heap only wins for K much smaller than N
- Duplicates collection-internals.md (n about 16, top-K heap), data-structure-selection.md, complexity-discipline.md items 3-4, csharp-rules/write-algorithms.md
- No citations, no evidence levels
- All 11 lines hash-locked in evals/content-preservation.json

### knowledge/algorithms/antipatterns-a7-a12.md: Baseline anti-patterns, group A (continued)

Classification: untagged table rows; closing paragraph called 'The hard rule' in bold prose without a [HARD RULE] tag

Rule IDs: A7, A8, A9, A10, A11, A12, (unnumbered) group A meets zero GC hard rule

Techniques:
- A7 result dedup table keyed cache with cap and invalidation
- A8 replace high-frequency polling with events or callbacks
- A8 throttle unavoidable polling to a 0.2-0.5 s tick
- A9 reverse iteration: precompute feasible set once into HashSet/bitset
- A9 mark feasible set dirty when source data changes
- A10 ulong bitset for small-integer domains up to 64
- A10 uint for domains up to 32, Span<ulong> segments beyond
- A11 memoize subproblems and prune with upper/lower bounds
- A11 hang shared result cache off the single mutation choke point
- A12 count heavy-function executions per user action across call chains
- A12 converge cascading refreshes onto one dirty-driven entry point
- Algorithmic auxiliary structures must be pre-allocated, reused, capped

Issues:
- Closing 'hard rule' is not tagged [HARD RULE], inconsistent with the tag convention defined in knowledge/INDEX.md
- Closing rule is a near-verbatim duplicate of measurement/five-iron-rules.md item 4
- A10 Span<ulong> is a ref struct and cannot be stored in a field; persistent larger sets need ulong[] or Unity.Collections types (NativeBitArray/UnsafeBitArray, BitField64), none mentioned
- A10 bit iteration/popcount: System.Numerics.BitOperations (.NET Core 3.0+) is not in .NET Standard 2.1; Unity.Mathematics math.countbits/tzcnt/lzcnt (Burst intrinsics) not mentioned; managed Mono/IL2CPP cost of a software popcount unverified
- A10 'uint for domains up to 32' has no speed benefit on 64-bit targets, storage only; condition unstated
- A8 0.2-0.5 s tick is an unsourced heuristic; no mention of staggering/time-slicing ticks across frames to avoid spikes
- No citations, no evidence levels
- 9 of 10 lines hash-locked

### knowledge/algorithms/cache-friendly-layout.md: §4 Cache friendliness and data layout (the last notch of squeezing)

Classification: untagged

Rule IDs: §4 (legacy section number, positional)

Techniques:
- Sequential access over contiguous memory beats clever single-point algorithms
- Needed only for per-frame batches of thousands of items or more
- SoA: put fields a pass touches in their own array
- Hot/cold split into two structs linked by index
- Pre-bucket hot-loop conditions into separate lists (alive/dead)
- Branchless arithmetic in hot loops
- Concrete-type dispatch instead of virtual in million-iteration loops
- Hand SIMD, false sharing, prefetching, Burst/Jobs to unity-performance
- Clean complexity, containers and space discipline before layout work

Issues:
- Heading keeps legacy '§4' numbering from the split algorithm-efficiency.md reference; calls layout the 'last notch' while the optimization ladder places it at L2 before compiler/SIMD
- 'Thousands of items or more' threshold unconditional; layout also matters at smaller N when the working set exceeds cache or the pass repeats
- Recommends branchless arithmetic without the predictability condition stated in compiler-runtime/branch-optimization.md (only unpredictable branches; Mono/IL2CPP's C++ compiler may already emit cmov/csel)
- Mentions prefetching, but no topic in the repo covers it; managed C# on Mono/IL2CPP has no prefetch intrinsic and a Burst prefetch intrinsic is unverified
- '90% of slow algorithms die from the wrong container' statistic is unsourced
- Duplicates aos-to-soa.md, hotpath-structure.md (cache locality), compiler-runtime/branch-optimization.md, compiler-runtime/devirtualization.md, design/solid.md hot-path exemption
- All 6 lines hash-locked

### knowledge/algorithms/collection-internals.md: 2. Collection internals and selection

Classification: untagged Fact/Optimization table

Rule IDs: 2 (legacy section number from span-collections-simd.md)

Techniques:
- Pass predictable capacity to List/Dictionary/StringBuilder constructors
- Prefer int/enum keys over string keys in hot dictionaries
- Pre-hash string keys or switch to integer IDs
- TryGetValue single lookup instead of indexer that throws
- CollectionsMarshal.GetValueRefOrNullRef for look-up-then-modify
- HashSet membership above n about 16; List scan at n up to 8
- Never upcast collections to IEnumerable<T> before hot foreach
- FrozenDictionary/FrozenSet for read-only hot lookup tables
- Ring buffer (array plus head/tail) instead of Queue<T>
- Channel<T> for multiple producers
- In-place Span.Sort/Array.Sort; avoid OrderBy
- Heap for top-K instead of full sort

Issues:
- Growth row inaccurate: referencesource/CoreFX StringBuilder (verify Unity's Mono BCL) grows by linking chunks, not new array plus full copy; Dictionary resize rebuckets into the next prime of at least 2x, not only a copy
- GetValueRefOrNullRef (CollectionsMarshal, .NET 6+) is not in the .NET Standard 2.1 surface, so it is likely unavailable in Unity 6.6 (verify the .NET Framework profile); no Unity fallback given, unlike span-family.md
- FrozenDictionary/FrozenSet are .NET 8 BCL types; in Unity 6.6 only through the NuGet System.Collections.Immutable 8.x netstandard2.0 build (external dependency, Mono/IL2CPP speedup unverified, IL2CPP code size); row says only '.NET 8+'
- Queue<T> is already an array ring buffer; the actual benefit of a custom one (fixed capacity, no growth/version checks, overwrite semantics) is not stated, so the row misleads
- Channel<T> is not in Unity's BCL (NuGet System.Threading.Channels); Unity options ConcurrentQueue<T> and NativeQueue<T>.ParallelWriter for jobs not mentioned
- Span.Sort (MemoryExtensions.Sort, .NET 5+) is not in .NET Standard 2.1; Unity alternatives Array.Sort(array, index, length), List<T>.Sort, Unity.Collections NativeArray/NativeList Sort missing; unstable introsort and Comparison<T>/delegate comparer allocation caveats missing
- Enum-key boxing on older Mono covered only in gc-allocation/boxing.md; struct keys need IEquatable<T>; neither stated here
- String key hashing cost differs (CoreCLR randomized Marvin vs non-randomized Mono/IL2CPP); condition missing
- n about 16 / up to 8 thresholds unsourced (evidence E0 at best)
- Missing the common ContainsKey-then-indexer double-lookup anti-pattern
- Duplicates span-family.md (CollectionsMarshal), data-structure-selection.md, A2/A6, container-costs.md, gc-allocation/enumerator-boxing-coverage.md, gc-allocation/linq-iterators.md, csharp-rules/write-zero-alloc-pools-boxing-logging.md (pre-size)
- All 11 lines hash-locked

### knowledge/algorithms/complexity-discipline.md: Algorithmic efficiency and space discipline / §1 Complexity discipline

Classification: items 1-3 [HARD RULE]; items 4-6 [DEFAULT]; preamble scopes every algorithms clause to hot paths, cold paths write the clearest code

Rule IDs: §1.1, §1.2, §1.3, §1.4, §1.5, §1.6 (positional numbering, not stable IDs)

Techniques:
- Choose correct structure and complexity up front; measure before optimizing
- Clauses apply to hot paths only (frame, combat, network, bulk)
- Review per-call complexity x call frequency x upper bound of N
- No hidden O(N) (Contains, Remove(item), erase, Lua head remove) in loops
- Fixes: hash/set, mark then compact once, swap-remove
- Hoist loop-invariant calls (GetComponent, config lookups, length queries)
- Cross-frame invariants: cache plus dirty flag
- No full per-frame sort of growable N; insertion sort on nearly-sorted data
- Bucket/radix by key distribution or top-K heap
- Explicit early-outs and coarse-then-precise spatial queries
- Compare squared distances, no sqrt on hot paths
- Amortize one-time costs; comment rebuild trigger and owner

Issues:
- H1 title 'Algorithmic efficiency and space discipline' does not match the file's scope (space discipline lives in space-discipline.md); the hot-path scoping preamble that governs all algorithms topics lives only here
- §1.1 'O(N x 60)/second' assumes 60 FPS; frame rate is project and platform dependent (30, 90, 120, XR)
- §1.5 'no sqrt' unconditional: squared compares need overflow/precision care (int deltas above 46340 overflow; float precision at large magnitudes); sqrt is one hardware instruction on x64/ARM64 so the gain is benchmark-dependent; normalization still needs sqrt/rsqrt (math.rsqrt under Burst)
- §1.4 insertion sort is O(N) only when inversions are O(N); radix sort needs fixed-width integer keys and a scratch buffer (allocation) - conditions missing
- §1.2 mixes Lua and C++ examples into C# rules
- Near-duplicate of csharp-rules/write-algorithms.md (same three HARD RULEs) and A3/A6
- No citations, no evidence levels
- All 9 lines hash-locked

### knowledge/algorithms/container-costs.md: §5 Container cost quick reference per language (hot-path landmines)

Classification: untagged table

Rule IDs: §5 (legacy section number)

Techniques:
- C# cheap: arrays, pre-allocated List<T>, Span<T>, struct enumerators
- C# expensive: LINQ chains, interface-typed foreach (enumerator boxing)
- C# expensive: temporary Dictionary, string concatenation
- Go, C++, Java, Lua cheap/expensive container rows

Issues:
- No Unity-native containers (NativeArray, NativeList, NativeHashMap, UnsafeList, FixedList*Bytes, FixedString) or their Editor safety-check cost vs player
- No List<T> indexer vs array vs Span access cost on Mono/IL2CPP (List bounds check plus array bounds check, version field)
- Four non-C# rows overlap the other-languages category; the plugin's target is Unity C#
- Duplicates collection-internals.md (enumerator boxing, LINQ), gc-allocation/linq-iterators.md, gc-allocation/strings.md, unity-api group B row 2
- Legacy '§5' heading
- All 8 lines hash-locked

### knowledge/algorithms/data-structure-selection.md: §2 Data structure selection table (by access pattern, not by habit)

Classification: table untagged; closing pre-allocation rule [HARD RULE]

Rule IDs: §2 (legacy section number), closing [HARD RULE] (unnumbered)

Techniques:
- Sequential iteration/tail ops: array, List<T>, vector, slice, not linked list
- Key lookup, large N (> ~16): hash table with estimated capacity
- Key lookup, small hot N (up to ~8): sorted array or linear scan
- Small-range integer/enum key: direct array indexing
- Both-end insert/remove: ring buffer or deque
- Sorted iteration plus lookup: sorted array plus binary search
- Membership on small-integer keys: bitmap/bitset over HashSet
- Priority extraction: fixed-capacity array binary heap
- Spatial queries: uniform grid before quadtree/KD-tree
- Insert/remove plus iteration: swap-remove or tombstones plus compaction
- Predictable-capacity containers must be pre-allocated

Issues:
- 'Linked list is almost always wrong' lacks the condition: index-based intrusive lists/free lists inside arrays are cache-friendly
- ~8/~16 thresholds unsourced, duplicated in collection-internals.md and A2
- 'Bitmap compresses space 64x' has no stated baseline (64x vs 64-bit per element; 8x vs bool[]; more vs HashSet<int>)
- Binary heap: .NET 6 PriorityQueue is not in .NET Standard 2.1, so Unity needs a hand-rolled heap; C# has no BCL Deque; neither stated
- Direct enum indexing assumes dense, non-negative, contiguous enum values
- Spatial row misses spatial hashing for unbounded worlds, Morton/Z-order sorting, sort-and-sweep, and jobified grids (NativeParallelMultiHashMap)
- 'SortedDictionary often loses' unsourced
- Closing HARD RULE duplicates collection-internals.md row 1 and csharp-rules/write-zero-alloc-pools-boxing-logging.md ('Pre-size', untagged); tension with space-discipline §3.1 budget (over-reservation) not addressed
- Multi-language examples (vector, make, reserve, Java, Lua) inside a C# rule
- All 14 lines hash-locked

### knowledge/algorithms/space-discipline.md: §3 Space discipline (extreme space efficiency = spending to a budget)

Classification: item 1 [HARD RULE]; items 2-5 [DEFAULT]; item 6 untagged

Rule IDs: §3.1, §3.2, §3.3, §3.4, §3.5, §3.6 (positional)

Techniques:
- Budget table for resident pools/caches/buffers: owner, cap, over-limit policy
- Order struct fields by size to compress padding
- Record sizeof of hot structs in a comment; recheck on change
- Pack bool groups into [Flags] enum, bitfield or bitset
- Smallest sufficient integer type for stored state fields
- No micro-optimizing single locals or stack temporaries
- Flyweight: shared immutable config, instances hold differences
- Interning or string tables for heavily repeated strings
- Sparse data in Dictionary; dense data in arrays
- Binary serialization (MemoryPack, proto, Span reader/writer), no JSON on hot protocols
- Varints for fields; additive-only versioning

Issues:
- §3.2 'doubles and references first' assumes declared order is kept; CoreCLR auto-lays out structs containing references, Mono/IL2CPP behavior unverified; 32-bit targets (Web wasm32, ARMv7) use 4 B references so the optimal order differs; 'can save an entire cache line' unconditional
- §3.3 [Flags] enums: Enum.HasFlag boxes on Mono (IL2CPP unverified), use bitwise tests; byte/short fields promote to int in arithmetic (extension cost) - storage-only benefit not stated
- §3.5 Dictionary<coord, entity> needs a struct key with IEquatable<T>/custom comparer and a good GetHashCode, else ValueType.Equals/GetHashCode reflection/boxing on Mono/IL2CPP
- §3.6 MemoryPack Unity version requirement (2022.3.12+ per zero-gc/library-selection.md) not stated; varint CPU vs size trade-off unstated; versioning clause is not a performance rule
- §3.4 omits the string.Intern caveat (process-wide, never collected) that only advanced-allocation.md carries
- Duplicates memory-layout/struct-layout.md (field order, bool flags), memory-layout/advanced-allocation.md (string dedup), csharp-rules/write-zero-alloc-pools-boxing-logging.md (budget, untagged), zero-gc/serialization-packets.md (no JSON)
- All 7 lines hash-locked

### knowledge/memory-layout/INDEX.md: Memory and data layout

Classification: info (category index)

Techniques:
- Index of cost model, struct layout, AoS to SoA, false sharing
- Index of advanced allocation, hot-path structure, data-oriented pipeline

Issues:
- Advanced-allocation topic overlaps zero-gc (three-tier buffers, pool reset, CI assertions) but the index gives no cross-category pointer
- Not hash-locked; 915 B of 2560 B budget

### knowledge/memory-layout/advanced-allocation.md: 5. Advanced allocation strategy / 6. Verification methods

Classification: untagged

Rule IDs: 5, 6 (legacy section numbers from memory-gc-internals.md)

Techniques:
- Tiered buffers: stackalloc up to 512 B, ArrayPool, resident pre-allocation
- Single utility method so tier choice is not re-decided
- Hold structs directly in List<T> (contiguous, no headers)
- CollectionsMarshal.AsSpan(list)[i].Field to mutate struct elements
- Pool release path clears reference fields (managed leak)
- Load-time string dedup through Dictionary<string,string>
- string.Intern caution: process-wide, never collected
- Assert Unsafe.SizeOf<T>() in a unit test
- BenchmarkDotNet HardwareCounters(CacheMisses) for cache behavior
- Data-scaling test: 4x data taking >4x time means out of cache
- Zero-allocation assertion via GetAllocatedBytesForCurrentThread delta
- dotnet-counters for GC behavior

Issues:
- CollectionsMarshal.AsSpan (.NET 5+) is not in .NET Standard 2.1, likely unavailable in Unity 6.6 (verify .NET Framework profile); fallback is only 'or an array'; no Unity alternative (NativeList<T> ElementAt/ref access, own array-plus-count list) and no warning against Add/Remove while the span is held
- 'Single utility method' is impossible for the stackalloc tier: stackalloc memory cannot escape the method (CS8352), the caller must stackalloc; stackalloc requires unmanaged T, is barred from async/iterator methods, and in loops grows the stack; 512 B threshold unsourced and thread-stack dependent (job worker threads)
- Unsafe.SizeOf<T> needs System.Runtime.CompilerServices.Unsafe (availability in Unity's BCL unverified); Unity-native UnsafeUtility.SizeOf<T>() not mentioned
- BenchmarkDotNet attribute syntax is [HardwareCounters(HardwareCounter.CacheMisses)]; BDN runs on CoreCLR/.NET Framework/stock Mono, not Unity's Mono or IL2CPP, so results do not transfer; Unity-side counters need platform profilers (VTune, AMD uProf, Xcode Instruments, simpleperf/Arm Streamline)
- dotnet-counters (EventPipe) does not attach to Unity's Mono/IL2CPP runtime
- GC.GetAllocatedBytesForCurrentThread support under IL2CPP unverified; Unity Performance Testing / ProfilerRecorder('GC.Alloc') alternatives live in zero-gc/ci-allocation-assertions.md (duplicate)
- Scaling heuristic is confounded by TLB, algorithmic and branch effects
- 'Often saves tens of megabytes' unsourced
- Duplicates zero-gc/three-tier-buffers.md, csharp-rules/csharp-language-rules.md item 1, csharp-rules/write-zero-alloc-strings-closures-buffers.md, zero-gc/pool-family.md ('Clear references on return'), span-family.md, zero-gc/ci-allocation-assertions.md
- All 9 lines hash-locked

### knowledge/memory-layout/aos-to-soa.md: 3. AoS → SoA (the core move of data-oriented design)

Classification: untagged; scoped by 'When it applies' prose

Rule IDs: 3 (legacy section number)

Techniques:
- Split entity fields into per-field arrays (SoA)
- Scan only touched columns sequentially, prefetcher-friendly
- Isolate cold data (names) in a separate column
- SoA as prerequisite for SIMD (L4)
- Unity equivalent: ECS archetype chunks / NativeArray
- Apply only to bulk homogeneous column-processed data
- Not for scattered business objects (readability cost)
- Hot/cold separation: smaller hot struct, more per cache line

Issues:
- 'AoS (array of structs)' example is a List of classes (array of references plus object headers), conflating AoS with pointer chasing; no true struct-AoS baseline
- Calls SoA the SIMD prerequisite yet keeps Vector3[] (xyz interleaved, 12 B stride); lane-wise SIMD needs per-component arrays or AoSoA (e.g. float4 blocks of x/y/z); Burst can vectorize some AoS with shuffles
- '100% cache-line utilization' and 'prefetcher at full speed' unconditional: hold only when a pass reads each element of every touched column; many simultaneous columns add prefetch streams and TLB pressure; passes touching all fields favor AoS
- No AoSoA/hybrid layout; ECS chunk layout details (per-archetype SoA inside fixed-size chunks) not stated
- Units is a mutable struct with reference fields (copy-semantics trap per csharp-rules)
- Duplicates algorithms/cache-friendly-layout.md, hotpath-structure.md (cache locality), span-simd-concurrency/simd.md prerequisite
- No citations, no evidence levels
- All 18 lines hash-locked

### knowledge/memory-layout/cost-model.md: Extreme optimization at the memory layer: GC internals, struct layout, cache friendliness / 1. Cost model

Classification: info, untagged

Rule IDs: 1 (legacy section number)

Techniques:
- Memory waiting dominates arithmetic; lay data out for the CPU
- Small-object allocation about 10 ns pointer bump; cost is collection
- Gen0 cost proportional to survivors; avoid promotion
- Gen2/full GC millisecond pauses; mid-life objects hurt most
- 64-bit object header 16 B; class Point really 24 B+
- L1/L2/RAM about 4/12/200+ cycles; sequential beats random
- LOH: arrays from 85 KB, uncompacted, Gen2-only; rent or reuse
- POH via GC.AllocateArray<T>(pinned: true) on .NET 5+
- Unity Boehm: non-generational, non-compacting, rarely returns memory
- Control the peak; zero-allocation discipline holds on both
- Incremental GC amortizes pause, not volume

Issues:
- Cost table rows (pointer-bump allocation, Gen0/Gen2, promotion, mid-life objects) describe CoreCLR, not Unity's Boehm GC; Unity scoping only appears in a later bullet so the table reads as universal; Boehm allocates from size-class free lists, not a bump pointer
- 16 B header and 8 B references are 64-bit only; Web (wasm32) and 32-bit ARMv7 Android use 8 B headers and 4 B references; Boehm granule rounding (verify size) may make Point 32 B
- Cache latencies (4/12/200+ cycles) are architecture and device dependent (mobile ARM cores differ; L3 omitted); no source
- LOH threshold is 85,000 B; LOH and POH do not exist in Unity Mono/IL2CPP; POH advice is moot in Unity because Boehm never moves objects, so pinning blocks no compaction
- 'Almost never returns memory to the OS' conflicts with gc-allocation/gc-strategy.md ('only grows and never shrinks'); neither cites the Unity 6.6 manual
- 'Incremental GC on by default since 2019.1' version history unverified (2019.1 introduced it); Web lacks incremental GC and write-barrier cost (in gc-strategy.md) omitted
- Missing Boehm facts with layout consequences: each collection marks the whole live heap (cost proportional to reachable references), reference-free arrays can be allocated pointer-free and not scanned, conservative stack scanning
- Duplicates gc-allocation/gc-strategy.md and gc-allocation/gc-modes-heap-behavior.md
- All 14 lines hash-locked

### knowledge/memory-layout/data-oriented-pipeline.md: Data-oriented design: data first, code as a pipeline

Classification: untagged; explicitly conditional ('Costs appear when these patterns sit on a hot path; they are not universal')

Techniques:
- Let the data's shape dictate code structure
- Flat arrays over hierarchies and graphs
- Add pointer/index links only when needed
- Code as pipeline: start state, end state, separable steps
- Transform once into a cheaper intermediate form
- Compute redundant data once in an earlier step
- Merge steps that read the same data
- Process elements in bulk, not one by one
- Per-step data ownership exposes concurrency (jobs)
- Profile every step; fix the biggest first
- Code cache: call functions from few places, one loop per frame
- Per-object MonoBehaviour event calls hurt code locality
- OOP costs: scattered objects, delegation chains, virtual calls, lifetimes
- Budget memory/CPU/GPU/storage/network early per feature and platform

Sources:
- https://unity.com/resources/introduction-to-dots-ebook (p6-7, p43, p45-47); 'Unity's DOTS e-book (2022 LTS edition), appendix'

Issues:
- Source is the 2022 LTS edition; currency for Unity 6.6 / Entities 1.x not verified
- 'Loaded at most about once per frame' simplifies i-cache/ITLB behavior; no code-size or inlining trade-off, no measurement guidance
- Virtual-call inlining note ('some JITs may inline at runtime') lacks backend specifics (IL2CPP devirtualizes sealed/non-virtual, Mono weak, Burst has no managed virtuals) covered in compiler-runtime/devirtualization.md
- Step merging (loop fusion) vs splitting (fission) trade-off (register pressure, vectorization) unstated
- Overlaps unity-api/event-function-cost.md (custom update manager) and measurement/frame-budgets.md
- No evidence levels; not hash-locked (0/28); 2883 B of 3584 B budget (about 700 B headroom)

### knowledge/memory-layout/false-sharing.md: 4. False sharing — the invisible killer of multithreaded performance

Classification: untagged

Rule IDs: 4 (legacy section number)

Techniques:
- Threads writing different variables in one 64-byte line thrash coherence
- Pad per-thread counters to a cache line (Explicit, Size = 64)
- Prefer thread-local accumulation with one write-back
- Detect: low or negative parallel speedup without lock contention

Issues:
- Cache line hardcoded to 64 B; Apple ARM64 (M-series, A-series) uses 128 B lines and Intel adjacent-line prefetch makes 128 B padding safer; architecture conditions missing
- Example uses Parallel.For; Unity's recommended route is the Job System (span-simd-concurrency/concurrency-async.md says so); no Unity variant ([NativeSetThreadIndex] per-thread slots, JobsUtility.CacheLineSize, NativeStream, ParallelWriter)
- Padding costs memory and cache capacity; read-only sharing is harmless; conditions not stated
- Explicit Size padding fixes stride, not alignment; managed array data is not line-aligned
- '8 threads' assumes core count; no source or evidence level
- Overlaps concurrency-async.md and jobs-burst-dots/job-rules-and-scaling.md
- All 14 lines hash-locked

### knowledge/memory-layout/hotpath-structure.md: 2. Structure and data layout

Classification: untagged (the same rules are [HARD RULE] in csharp-language-rules.md and [DEFAULT] in write-data-types.md / rules/unity-csharp-core.md)

Rule IDs: 2 (legacy section number from csharp-hotpath.md)

Techniques:
- Structs for small, short-lived data processed in groups
- Pass by value up to 16 B; larger by in plus readonly struct
- Avoid copying large mutable structs
- stackalloc into Span<T> for small temporary buffers
- ReadOnlySpan<char> slicing instead of Substring for parsing
- Jagged T[][] or flattened 1-D array over T[,]
- SoA plus sequential iteration for homogeneous bulk data
- No throw-based control flow on hot paths; TryGetValue

Issues:
- 16 B threshold is ABI-dependent and unsourced (Windows x64 passes structs over 8 B by hidden reference; SysV x64 up to 16 B in registers; ARM64 HFAs up to four floats/doubles; wasm differs)
- Classification conflict across files: struct passing is [HARD RULE] in csharp-rules/csharp-language-rules.md item 2, [DEFAULT] in csharp-rules/write-data-types.md and rules/unity-csharp-core.md, untagged here
- 'try/catch itself is free' is not universal: Web/wasm exception-support modes add overhead to try regions; Mono JIT may skip inlining or enregistration in methods with EH; IL2CPP maps to C++ EH - backend/platform conditions missing
- Jagged vs T[,] claim unconditional: jagged adds a pointer chase and loses row locality; Mono/IL2CPP multi-dimensional access implementations differ; flattened 1-D is the robust choice, rest benchmark-dependent
- 'An order of magnitude faster' SoA claim unconditional
- stackalloc zero-initializes; SkipLocalsInitAttribute is not in .NET Standard 2.1 (must be declared, backend honoring unverified)
- 'Modern Mono' vague; Span/stackalloc into Span needs Unity 2021.2+
- Duplicates csharp-language-rules.md items 2 and 6, write-data-types.md, span-family.md, aos-to-soa.md, compiler-runtime/inlining.md (ThrowHelper)
- All 6 lines hash-locked

### knowledge/memory-layout/struct-layout.md: 2. Controlling struct layout

Classification: untagged

Rule IDs: 2 (legacy section number; duplicates hotpath-structure.md's '2.')

Techniques:
- Order fields by size descending to cut padding
- StructLayout Sequential with Pack for binary layouts
- Verify with Unsafe.SizeOf<T>() or sizeof(T)
- Layout savings scale with array element count
- Merge bools into a byte of bit flags
- Sequential/Explicit required for interop, serialization, overlap
- Explicit plus FieldOffset unions for float/int reinterpretation
- BitConverter.SingleToInt32Bits / Unsafe.As as modern alternative

Issues:
- Factual error: C# structs default to LayoutKind.Sequential (compiler-emitted); only classes default to Auto. The 'Auto layout' Bad struct is 24 B precisely because it is sequential (auto layout would reorder it). CoreCLR treats structs with reference fields as auto anyway; Mono/IL2CPP behavior must be verified
- Pack = 4 'mandatory for network/file binary layouts' overstated: wire formats should be written explicitly with defined endianness (BinaryPrimitives, in .NET Standard 2.1); Pack below natural alignment creates unaligned fields (faults for some ARMv7 instructions and atomics, penalties elsewhere)
- Unsafe.SizeOf availability in Unity unverified; Unity-native UnsafeUtility.SizeOf<T>() not mentioned; no warning that Marshal.SizeOf returns the marshaled size
- bool is 1 B managed but 4 B (Win32 BOOL) when marshaled; not stated
- Explicit unions cannot overlap reference and value fields (TypeLoadException); Burst/Unity.Mathematics math.asint/asfloat not mentioned
- 'Saves 33% of memory bandwidth' holds only for bandwidth-bound streaming of whole elements
- Duplicates algorithms/space-discipline.md §3.2-§3.3
- All 15 lines hash-locked

### Conventions
- Two-level progressive index: knowledge/INDEX.md links each category INDEX.md; each category INDEX has an H1 title, one scope sentence ending 'Open only the topics that match the task.', then bullets '- [Topic title](file.md): comma-separated keywords'
- scripts/validate-skills.cjs enforces: every file in a category folder linked from its INDEX; topic files max 3584 B, category INDEX max 2560 B (workflows 6144), top INDEX max 3072 B; all local Markdown links resolve
- Content preservation: canonicalized lines of the pre-split references are SHA-256-hashed in evals/content-preservation.json and must exist verbatim somewhere in the docs. In scope, every original line is locked (e.g. aos-to-soa 18/18, struct-layout 15/15, data-structure-selection 14/14, antipatterns-a7-a12 9/10); only data-oriented-pipeline.md (0/28) and both INDEX files are free. Corrections must add qualifying lines or move a line verbatim elsewhere, or need an owner-approved record update
- Classification tags: '[HARD RULE]' (violation fails review) and '[DEFAULT]' (yields to a project convention), semantics defined in knowledge/INDEX.md; written as a bold prefix on numbered items ('1. **[HARD RULE] ...**') in algorithms files or as a trailing tag in csharp-rules; repo totals 98 [DEFAULT], 69 [HARD RULE]
- Most scope files carry no tags (tables, code blocks, prose); one 'hard rule' is written in bold prose without the tag (antipatterns-a7-a12.md)
- Platform tags exist elsewhere ([mobile], [PC], [XR], [Web], [URP], [HDRP]) but no backend or architecture tags ([Mono], [IL2CPP], [Burst], [ARM64]) exist anywhere
- Rule IDs: only group A carries stable IDs (A1-A12 in the table's '#' column); group B rows use bare numbers 1-24 although indexes call them B1-B24; other clauses use positional numbering (§1 item 3, '5.' sections) inherited from the original reference files
- Headings are mixed: some files open with an H1 (complexity-discipline, cost-model, antipatterns-a1-a6), others with an H2 that keeps legacy section numbers ('§2', '§4', '2.', '5.'); two files both start '## 2.'
- Tables are the main rule format: '| # | Anti-pattern | Problem | Fix |', '| Fact | Optimization |', '| Access pattern | Choose | Don't choose | Notes |', '| Operation | Order of magnitude | Implication |'
- Code examples are fenced ```csharp with ✗ (bad) and ✓ (good) comment markers and inline explanatory comments
- Cross-references are relative Markdown links with plain-word link text (e.g. [AoS → SoA](../memory-layout/aos-to-soa.md)); skill handoffs named in bold (**unity-performance**)
- Citations: only newer files cite. Format: a 'Source: <document, edition>' line under the H2 plus a trailing 'Sources: <url> (page refs)' line with comma-separated plain URLs (Unity docs use docs.unity.com/en-us/engine/6000.6/... paths). 61 of about 296 topic files carry a Sources line; in scope only data-oriented-pipeline.md
- No evidence levels (E0-E5) appear anywhere in knowledge/; research/README.md defines them for findings files only
- Version requirements appear inline in parentheses: '(.NET 5+)', '(.NET 6+)', '(.NET 8+)', '(2021.2+)'; no shared compatibility matrix besides compiler-runtime/runtime-compatibility.md
- Style: English, bold for key claims, em dashes, '~' for approximations, Unicode symbols (≤, ×, →, ✗/✓); topic files 998-2883 B in scope, one technique cluster per file

### Gaps
- No backend/architecture/API-profile conditions on any rule in scope: Mono vs IL2CPP vs Burst, x64 vs ARM64 vs wasm32/ARMv7, and .NET Standard 2.1 availability (CollectionsMarshal, GetValueRefOrNullRef, FrozenDictionary, PriorityQueue, MemoryExtensions.Sort, BitOperations, Channel<T>, Unsafe) unstated or wrong
- No evidence levels or primary citations for numeric claims (thresholds 8/16/512 B/16 B, latencies, 64x, 33%, 90%, 'order of magnitude')
- Cache-line size per architecture (64 B vs 128 B Apple ARM64, adjacent-line prefetch), data alignment, aligned native allocation (UnsafeUtility.Malloc alignment, NativeArray alignment)
- AoSoA/hybrid layouts and per-component SoA for SIMD lanes; ECS chunk layout specifics
- TLB and page effects, cache associativity and power-of-two stride conflicts (4K aliasing), hardware prefetcher limits (stream count, page boundaries), software prefetch availability (none in managed Mono/IL2CPP; Burst unverified)
- Memory bandwidth vs latency bound analysis; store buffers, write combining, non-temporal stores (Burst)
- Loop-level layout transforms: loop interchange for row-major traversal, tiling/blocking, fusion vs fission trade-offs
- Boehm-specific layout consequences: full-heap mark cost proportional to live reference graph, pointer-free (unscanned) arrays of unmanaged structs, conservative scanning and false retention, granule/size-class rounding, pinning being cheap because Boehm never moves objects
- Index-based handles (generational indices/slot maps) instead of object references to cut pointer chasing and GC scan cost
- Struct equality and hashing for keys: IEquatable<T>, custom IEqualityComparer<T>, GetHashCode quality, System.HashCode, enum-key comparers on Mono/IL2CPP
- Hash table design alternatives: open addressing, Robin Hood, perfect hashing for static tables (Unity substitute for FrozenDictionary), NativeHashMap/UnsafeParallelHashMap
- Unity-native containers and their costs: NativeArray/NativeList/NativeHashMap, UnsafeList, FixedList*Bytes, FixedString, BitField32/64, NativeBitArray; Editor safety-check overhead vs player
- Access cost of List<T> indexer vs array vs Span on Mono and IL2CPP (double bounds check, version field); ref locals/ref returns for large struct arrays
- Sorting details: radix sort with packed key+index ulong, stable vs unstable sort, struct IComparer<T> to avoid Comparison<T> allocation, generic sharing on IL2CPP, sorting networks for small N, NativeArray Sort
- Selection and search: quickselect/introselect for top-K, branchless binary search, Eytzinger layout
- Spatial structures: spatial hashing, Morton/Z-order sorting for locality, sort-and-sweep broadphase, BVH, grid cell sizing, jobified grids
- Bit manipulation primitives in Unity: popcount/tzcnt/lzcnt via Unity.Mathematics (math.countbits/tzcnt/lzcnt) under Burst vs managed fallbacks
- Numerics inside algorithms: squared-distance overflow/precision, integer division by constants, fixed-point, cross-backend float determinism (Mono vs IL2CPP vs Burst FloatMode)
- Data compression for bandwidth: quantization (half, normalized shorts), delta encoding, bit packing in hot arrays
- 32-bit target cost model (Web wasm32, ARMv7): 4 B references, 8 B headers, different padding
- Unity-side verification of layout and cache: UnsafeUtility.SizeOf, Performance Testing package Measure.Method with size sweeps, platform hardware-counter profilers for IL2CPP builds (VTune, uProf, Instruments, simpleperf, Arm Streamline), Burst Inspector
- Jobs-specific concurrency layout: per-thread slots via [NativeSetThreadIndex], JobsUtility.CacheLineSize/thread count, NativeStream, ParallelWriter, Interlocked on native memory
- Fixed-size inline buffers in structs (unsafe fixed arrays, FixedList) as alternatives to array references; InlineArray (C# 12) unavailable

### Duplicates
- HashSet/Dictionary crossover n≈16 and linear scan up to ≈8: antipatterns-a1-a6.md A2, collection-internals.md row 4, data-structure-selection.md rows 2-3
- No full sort / top-K heap: antipatterns-a1-a6.md A6, complexity-discipline.md §1.4, collection-internals.md sorting row, data-structure-selection.md priority row, csharp-rules/write-algorithms.md
- Complexity x frequency, hidden O(N), hoisting invariants, no sqrt: complexity-discipline.md §1.1-§1.3, §1.5 vs csharp-rules/write-algorithms.md (same HARD RULEs)
- Cache plus dirty flag: antipatterns A3, complexity-discipline.md §1.3, design/patterns-architecture.md
- Pre-allocate predictable capacity: data-structure-selection.md [HARD RULE], collection-internals.md row 1, csharp-rules/write-zero-alloc-pools-boxing-logging.md 'Pre-size' (untagged)
- Resident memory budget: space-discipline.md §3.1 [HARD RULE] vs csharp-rules/write-zero-alloc-pools-boxing-logging.md (untagged)
- Algorithmic auxiliary structures pre-allocated, reused, capped: antipatterns-a7-a12.md closing rule vs measurement/five-iron-rules.md item 4 (near verbatim)
- SoA / hot-cold split: algorithms/cache-friendly-layout.md, memory-layout/aos-to-soa.md, memory-layout/hotpath-structure.md, span-simd-concurrency/simd.md prerequisite
- Branch elimination and virtual dispatch on hot loops: cache-friendly-layout.md vs compiler-runtime/branch-optimization.md, compiler-runtime/devirtualization.md, design/solid.md hot-path exemption, csharp-rules/write-data-types.md
- Struct field ordering and bool-to-bit-flags: space-discipline.md §3.2-§3.3 vs memory-layout/struct-layout.md; bitsets also A10
- String dedup/interning: space-discipline.md §3.4 vs memory-layout/advanced-allocation.md
- Three-tier buffers (stackalloc up to 512 B, ArrayPool, resident): advanced-allocation.md vs zero-gc/three-tier-buffers.md, csharp-rules/csharp-language-rules.md item 1, csharp-rules/write-zero-alloc-strings-closures-buffers.md
- Pool release must clear references: advanced-allocation.md vs zero-gc/pool-family.md
- stackalloc/Span slicing and CollectionsMarshal: hotpath-structure.md, advanced-allocation.md, collection-internals.md vs span-simd-concurrency/span-family.md (only span-family has a Unity availability caveat)
- in plus readonly struct over 16 B: hotpath-structure.md (untagged) vs csharp-language-rules.md item 2 ([HARD RULE]) vs write-data-types.md and rules/unity-csharp-core.md ([DEFAULT]) vs compiler-runtime/function-pointers.md, gc-allocation/extension-methods-hot-paths.md - classification conflict
- No throw on hot paths / TryGetValue: hotpath-structure.md, collection-internals.md vs csharp-language-rules.md item 6, write-data-types.md, compiler-runtime/inlining.md
- Struct enumerators and interface boxing: collection-internals.md, container-costs.md vs gc-allocation/enumerator-boxing-coverage.md, unity-api group B row 2
- LINQ/OrderBy on hot paths: collection-internals.md, container-costs.md vs gc-allocation/linq-iterators.md
- Ring buffers: collection-internals.md, data-structure-selection.md vs zero-gc/pool-family.md, zero-gc/serialization-packets.md, zero-gc/allocation-free-events.md
- Thread-local accumulation vs false sharing: false-sharing.md vs span-simd-concurrency/concurrency-async.md
- Boehm peak/never-shrinks and incremental GC: cost-model.md vs gc-allocation/gc-strategy.md and gc-modes-heap-behavior.md (inconsistent 'almost never' vs 'never shrinks')
- Zero-allocation assertion via GetAllocatedBytesForCurrentThread: advanced-allocation.md vs zero-gc/ci-allocation-assertions.md
- No JSON on hot protocols: space-discipline.md §3.6 vs zero-gc/serialization-packets.md
- Per-MonoBehaviour update overhead: data-oriented-pipeline.md vs unity-api/event-function-cost.md
