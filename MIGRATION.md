# Skill structure migration

## Sixty-third follow-up: faults found by the review

3.13.1. Templates are copies in your project: copy the ones you use again.

- **Templates**: `PostEffectFeature` keeps its effect when the shader changes, `SoundPlayer` accepts an empty cue, a lamp with `LightMotion` follows `DayNight`, `CachedLampShadows` leaves the lamps to URP on OpenGL ES and with a wrong tile size.
- **Game protection**: `ReleaseCheck` also finds `.map` and `.cs` files, `SignContent` refuses a list that no game would accept, `TesterMark` fits numbers with up to 9 digits.
- **Samples on pages**, if you copied them: `crowds.md`, `grid-paths.md`, `logging.md`, `scenes.md` (the boot scene also made Play Mode tests hang), `mod-scripts.md`, `lighting-models.md`, `timers-events.md` (`Channel<T>` has `Add` and `Remove` now), `save-slots.md`.
- **Rules that changed**: a serialized field may stand in `#if UNITY_EDITOR`; scripts for the CoreCLR player cannot use `CollectionsMarshal`, `TensorPrimitives` or hardware intrinsics; small changes do not need the full review.

## Sixty-second follow-up: mods with scripts

3.13.0. Nothing to do for existing projects.

- New page `knowledge/coding/mod-scripts.md`: functions for modders and their versions, rights, a Lua example with limits, multiplayer and joining,
  progress with mods, what belongs in a mod kit.
- `knowledge/coding/mods.md`: which kind to offer. Data first, Lua as the default for logic, WebAssembly for code from strangers.
- `knowledge/other-languages/embedded-scripting.md`: what has to be switched on before foreign scripts run, from a trial with hostile mods
  (`research/findings/MOD1.md`).
- **Worth a look in existing projects with Lua mods**: a limit for steps alone does not stop every mod. It also needs a limit for time and for the
  depth of calls, and some functions of the string library must go.

## Sixty-first follow-up: a loader for data mods

3.12.0. Nothing to do for existing projects.

- New files to copy: `templates/ModLoader.cs` with tests. One folder per mod with a `mod.json`; the loader checks and orders the mods, switches off a
  broken one and starts without mods after a crash.
- `knowledge/coding/mods.md`: how to use it, and the rules for ids, versions, order, saves and hashes.
- **Worth a look in existing projects**: `JsonUtility` ends the whole game on a small file with very many brackets inside each other. It matters
  wherever you read JSON from players, mods or the web (`knowledge/coding/outside-data.md`, Nesting).

## Sixtieth follow-up: what answers and tables give away

3.11.0. Only for games that use the protection module. Nothing to do.

- `server-side.md`: what players can work out from the answers of a server, and values and keys that come from your server on the day.
- `content-delivery.md`: values calculated in advance instead of a formula, with a measured trial: much faster, but a simple formula can be worked
  out from the table.
- `options.md`: two new columns (how long a measure lasts, what it gains without a copier), seven measures that were missing, and which ones to combine.

## Fifty-ninth follow-up: EditorTooltip and EditorHeader are the default

3.10.0. Nothing to do for existing code.

- New code uses `[EditorTooltip]` and `[EditorHeader]` instead of Unity's `[Tooltip]` and `[Header]`, whose texts can be read in the finished game.
  They come from the Utilities package (5.1.1 or newer) or from three copied files. The rule is in `knowledge/coding/serialized-fields.md`, section
  Tooltips and headers.
- To keep Unity's attributes, say so in your project's own rules. They win.

## Fifty-eighth follow-up: stripping does not remove tooltips for sure

3.9.2. Nothing to do for you: only advice changed.

- `optional/game-protection/obfuscation.md`: IL2CPP with stripping High keeps the texts of all tooltips as soon as any code, also a plugin, uses the
  tooltip class at run time. `[EditorTooltip]` and `[EditorHeader]` passed a test in a real game. Inspector extensions can need a small addition for them.

## Fifty-seventh follow-up: tooltips and headers that stay in the Editor

3.9.1. Nothing to do for you: only advice changed.

- `optional/game-protection/obfuscation.md` recommends `[EditorTooltip]` and `[EditorHeader]` from the Utilities package for protected games: same look in
  the Inspector, no text in the build. Everywhere else `[Tooltip]` and `[Header]` stay the rule.

## Fifty-sixth follow-up: servers that players host

3.9.0. Nothing to do for you: only advice changed.

- `optional/game-protection/server-side.md` has a new section for games whose server program is in the hands of players: what must not be in it, how to
  protect it like the client, and how to protect the players from the host. The switch `serverLogic` no longer excludes such games.
- `knowledge/coding/accounts-api.md` says how a player joins such a server without giving a login to the host.
- `knowledge/authoring/build-profiles.md` names the glibc version that a Linux server needs.

## Fifty-fifth follow-up: tester number for playtests

3.8.0. Nothing to do for you: the code runs only in a project that copies it.

- New template `optional/game-protection/templates/TesterMark.cs` with its assembly definition and tests: shows the number of a tester over the
  picture of a playtest build and writes it into the log and the crash report. Release builds do not contain it.
- The switch `testerMarks` and the page on leak tracing name it.

## Fifty-fourth follow-up: signed downloads

3.7.0. Nothing to do for you: the code runs only in a project that copies it.

- New templates `optional/game-protection/templates/SignedContent.cs` and `SignContent.cs` with tests, for games that load content from their own
  server. A new version counts only if its list is signed, not older than the last one, and every file fits its hash.
- The switch `signedManifest` and the page on content delivery name them.

## Fifty-third follow-up: a guard for requests from players

3.6.0. Nothing to do for you: the guard runs only in a project that copies it.

- New template `templates/RequestGuard.cs` with tests, for the server of a multiplayer game. It limits requests per player and lets each
  numbered request through once. `knowledge/coding/player-requests.md` says when to use it and when a request id in the database is needed.

## Fifty-second follow-up: a check for release builds

3.5.0. Nothing to do for you: the check runs only in a project that copies it.

- New template `optional/game-protection/templates/ReleaseCheck.cs` with tests. It stops a release build with debug files, unsuitable settings,
  editor-only tools or the default keys of Obfuz, reports telling names, and keeps a list of what each public version showed.
- The switch `cleanRelease` names it, and the pages on build contents, code in a build and obfuscation point to it.

## Fifty-first follow-up: overlays and the code check

3.4.1. Nothing to do for you. Corrected in `knowledge/coding/cheat-detection.md`: four common overlays and recording tools load DLLs into a
game, but did not change the code of the engine.

## Fiftieth follow-up: cheat detection without advice on penalties

3.4.0. Nothing to do for you: no page moved and no setting changed.

- `knowledge/coding/cheat-detection.md` is only about noticing. The section on penalties, bans and appeals is gone: what a game does
  with a report is decided by its owner.
- New there: kinds of checks inside the game, what each one notices and misses, and how sure a report is. Tested on Windows x64 only.
- The templates for encrypted bundles of 3.3.0 are gone. Copies in your project keep working; change them for your game.

## Forty-ninth follow-up: obfuscation and encrypted assets, measured

3.3.0. Nothing to do for you: no page moved and no setting changed. Everything here is in the opt-in module `optional/game-protection/`,
off by default, and tested on Windows x64 only.

- `obfuscation.md`: what two free obfuscators do with plain C#, `MonoBehaviour` code, Netcode for GameObjects, Entities and Netcode for
  Entities on IL2CPP and CoreCLR, what breaks, the cost of each step, and what it costs an attacker: twelve of twelve runs
  of an AI agent got through, so it only delays. New: naming rules, inspector texts, both tools in one build, a check that the tool did
  something at all.
- `content-delivery.md`: what encrypted bundles, scenes and Addressables do and cost. The handbook has no ready code for it.
- The evidence is in `research/game-protection/findings/`: O-F24 to O-F38 and S-F23 to S-F26.

## Forty-eighth follow-up: techniques for common game features

3.2.0. Nothing to do for you: no page moved and no setting changed.

- New pages in `knowledge/coding/`: `ai-planning`, `grid-paths`, `crowds`, `springs`, `shake-hitstop`, `haptics`, `damage-numbers`,
  `ugui-variable-lists`, `save-objects`, `save-slots`. In other folders: `animation/clips-by-code`, `audio/sounds-from-code`,
  `audio/music-occlusion`, `shader-recipes/sprite-status`, `shader-recipes/upright-sprites`.
- New sections on networking, input, logging, editor tools, timers, particles, lightning, flying icons, sprite glow and plants in a
  side view. New templates: a sound player with cue assets, music in step, upright sprites, plants.
- The game feel pages say when a feedback is needed and how strong; the new pages hold the code and link there.
- Corrected: the low health pulse in `shader-recipes/ui-meters.md` starts at 35 %, as on the other pages; it still said 25 %.

## Forty-seventh follow-up: game feel

3.1.0. Nothing to do for you: no page moved and no setting changed.

- New categories `knowledge/game-feel/` (when an action needs feedback, how strong, when not, per topic) and
  `knowledge/game-feel-recipes/` (single interactions from start to end, calm to strong). The basic response is built unasked,
  anything more is named in one line. The evidence is in `research/game-feel/`.
- Work the player notices leads there without the words "game feel": a core rule, a row in the table of entry pages, the
  hook after `.cs` edits and the hook for asset types name the fitting page, each page once per session.
- `knowledge/authoring/game-feel.md` keeps its path and now holds only the tools Unity offers. Corrected there: hit stop
  through `Time.timeScale` without an owner, "Avoid linear motion" without its exceptions, a sound and several layers for
  every small interaction.
- Corrected on older pages: a flash is a pair of light changes, and flashes can be switched off completely; the "Invincible" sprite blinks
  3 instead of 6 times per second; screen effects of a hit stand still during pause; not every hit gets a hit stop; Unity 6000.7 comes
  with Cinemachine 6.7, which uses the class names of version 3.
- New template `templates/FeelCapture.cs` (consecutive frames of Play mode in one picture) and new check
  `scripts/check-game-feel-activation.cjs`.
- A dash widens the field of view by at most 6 degrees; `post-processing-recipes/speed-impact.md` still said 12.
- The texts of the Utilities package describe what `[AsEnum]` works on (any struct that converts to and from an integer) without naming a product.

## Unity Handbook: new name, project guide, Utilities package

3.0.0 joins three repositories: Unity-Performance (this one), Unity-Project-Architecture and Utilities.

**What you have to do**

| You have | Do |
| --- | --- |
| the plugin installed as `unity-perf` | update the marketplace (`/plugin marketplace update gqy-plugins`). Claude Code moves the plugin and its options to the new name `unity-handbook`; the marketplace keeps its old name on your machine and still updates |
| a project whose `.claude/settings.json` names `unity-perf@gqy-plugins` | replace both entries by the new ones below. The old ones work only on machines that already have the plugin; a new machine cannot install it from them |
| Codex | add the marketplace again and install `unity-handbook` |
| `unity-perf.json` in a project | rename it to `unity-handbook.json`. The old name is still read while the new file is missing |
| `.unity-perf/package-overrides.md` | move it to `.unity-handbook/`. The old folder is still read while the new file is missing |
| `promotion.mode: "contributor"` or `enabled: true` | it now counts as `local`: commits stay in your submodule, no pull requests. For the old behavior with merges by your own repository's checks set `maintainer` |
| text or commands with `/unity-perf:…` | `/unity-handbook:…`; the skill names after the colon are the same |
| the plugin Unity-Project-Architecture | uninstall it: its guide is part of this plugin |
| the package from `MomSesImSpcl/Utilities` | new address: `https://github.com/MomSesImSpcl/Unity-Handbook.git?path=/utilities/Packages/com.momsesimspcl.utilities`. As a submodule: add this repository instead, the package lies in `utilities/Packages/` |

```json
{
  "extraKnownMarketplaces": {
    "unity-handbook": { "source": { "source": "github", "repo": "MomSesImSpcl/Unity-Handbook" } }
  },
  "enabledPlugins": { "unity-handbook@unity-handbook": true }
}
```

**What is new**

- `knowledge/project-guide/` and the skill `project-guide`: find your way in an existing project, change it safely, trace
  assets, owners, old code, project map, handover, audit on request. It comes from Unity-Project-Architecture; what the
  coding pages already said is linked, not repeated.
- New setting `map`: the session start names the project's map and the lines in it whose paths no longer exist, also after a
  long conversation was shortened. A project with 500 scripts or more and no map gets one line that suggests one.
- `templates/project-docs/`: project map, system page, decision, handover.
- `utilities/`: the package `com.momsesimspcl.utilities` 5.0.1, code unchanged, with its tests and releases
  (`utilities-vX.Y.Z`). Only the owner and collaborators add to it, so the mode `contributor` is gone.
- The settings of a project count wherever in it the session starts; before, `promotion` was read only when it started in the
  project root.
- The check for a package behind its upstream counts only commits that touch the package.
- The `.cs` hook names the coding pages for what the new code uses (tweens, UI, spawning, saves, physics and others), each once per session and only
  while Claude has not opened it. In our test in a large project agents opened few pages, and one left out a rule that stood on such a page.
- `ugui-lists.md` no longer recommends a library for rows of different height and grids; it says how to extend the own recycler.
- Loading a text file on a worker (`text-parsing.md`): a second load is remembered and started afterwards; the page used to say refuse it, which left the
  data of the wrong file in the game. `async-threads.md` says what a second call may do while the first still runs.
- The project map also has a table by task and names what breaks without a compile error (template and page).
- New section on removing dead or unused code in `project-guide/change-safely.md`; the tween page names the TextMeshPro setting that blurs scaled text.
- `find_helper` also searches packages that `Packages/manifest.json` loads through `file:`, for example from a submodule in
  `External/`.

## Forty-sixth follow-up: security, shared systems, AI, saves, opt-in game protection

- 2.28.0: new pages in `knowledge/coding/` for requests from players, items and currency, rewards and time, data from outside,
  mods, accounts and web APIs, and who decides in a multiplayer game, each naming the kinds of project it applies to. The core
  rules say that data from outside is checked before use, and that security rules win over performance rules.
- Corrected: `[Rpc(SendTo.Server)]` states its permission, because every client may call it on every object by default;
  MemoryPack is recommended for trusted data only.
- New pages in `knowledge/coding/`: access to shared systems (references, one static access point, service locators, scopes,
  start-up order), AI behavior (behavior trees, AI for many agents, Unity Behavior) and save data (file swap with backup,
  autosave on a worker, versions, large worlds, cloud and server). The core rules say how a save is written. "How a
  MonoBehaviour gets its dependencies" moved from `systems.md` to `shared-access.md`.
- Corrected: MemoryPack for saves needs `GenerateType.VersionTolerant`; `GZipStream` on IL2CPP ignores the level.
- New check `scripts/check-security-activation.cjs`: search and table lead to these pages, unrelated tasks stay light.
- New skill `game-protection` and module `optional/game-protection/`, off by default. It is not in `knowledge/` and
  not in the doc search. New setting `protection` in `unity-perf.json` with a switch per method; a session-start hook of its own gives only the
  rules of switches that are on, so projects without one see no change.
- New check `scripts/validate-game-protection.cjs`: isolation, setting, hooks, search, removal; with `--live claude|codex` also
  real sessions.

## Forty-fifth follow-up: rules grouped by what you write

- 2.27.0: pages that are used together while writing code now stand together in `knowledge/coding/`. An entry page per
  activity holds the rules most code of that kind needs and links detail pages with the case each is for. All C# pages
  moved: 215 pages in 12 folders became 121 in one, and one page on other languages went to `other-languages/`. The rules moved word for word where possible. Every
  sentence of the old pages is either in the new ones, reworded with the same conditions, or dropped as repetition,
  background or test setup.
- The session-start hook puts the table of entry pages (`knowledge/coding/INDEX.md`) and the core rules into the context
  of every Unity session, so they shape the first draft. It runs as three commands (project notes, `table`, `rules`),
  because Claude Code keeps at most 10,000 characters of each; the validator checks the length. The `.cs` hook became shorter: it names the table and the core
  rules instead of the optimization ladder and the old folders.
- Structure and architecture have rows of their own in the table (new classes, systems, static state, ScriptableObjects),
  so they are read while writing, like the speed rules.
- A second reader compared every group with the old pages. Rules that were wrong or too broad in the old pages and are
  corrected now: `SetActive` does not run `Awake` again, a kinematic body moves with `Rigidbody.Move`, jobs cannot make
  structural changes, `Allocator.TempJob` can be slower than `Persistent`, `in` pays from other sizes on Mono and IL2CPP.
- `AGENTS.md` says what the repository is for and how to extend it.
- New folder `numbers/`: measurements behind the rules, linked from the rule they support. It is outside the search
  folders, so searches return rules first.
- No page, section or rule file has a size limit. The validator only prints sections over 3.5 KB as a hint to add a heading.
- `evals/content-preservation.json` has a new list `changed`: recorded lines whose text was changed on purpose, with the
  file that carries their rule now.
- Old and new paths (some content of a page can stand in a second new page):

  | Old page | New page |
  | --- | --- |
  | `zero-gc/analyzer-severity.md` | `coding/allocation-analyzers.md` |
  | `memory-layout/layout-verification.md`, `zero-gc/ci-allocation-assertions.md`, `zero-gc/ci-allocation-validity.md` | `coding/allocation-checks.md` |
  | `memory-layout/soa-when-it-pays.md` | `coding/aos-soa.md` |
  | `gc-allocation/coroutines-async.md`, `span-simd-concurrency/async-method-costs.md`, `span-simd-concurrency/concurrency-async.md`, `unity-api/antipatterns-b18-b20.md` | `coding/async-threads.md` |
  | `compiler-runtime/bit-operations.md` | `coding/bit-operations.md` |
  | `memory-layout/copy-clear-fill.md` | `coding/block-copies.md` |
  | `compiler-runtime/branch-layout.md`, `compiler-runtime/branch-optimization.md` | `coding/branches.md` |
  | `zero-gc/three-tier-buffers.md` | `coding/buffers.md` |
  | `compiler-runtime/aot-prohibitions.md`, `compiler-runtime/il2cpp-generics-limits.md` | `coding/build-runtime.md` |
  | `compiler-runtime/il2cpp-compile-time.md`, `compiler-runtime/managed-stripping.md` | `coding/build-settings.md` |
  | `jobs-burst-dots/burst-build-settings.md` | `coding/burst-build-settings.md` |
  | `jobs-burst-dots/burst.md`, `jobs-burst-dots/burst-hpc-subset.md` | `coding/burst-compiler.md` |
  | `span-simd-concurrency/burst-intrinsics.md`, `span-simd-concurrency/simd-intrinsics.md` | `coding/burst-intrinsics.md` |
  | `jobs-burst-dots/job-scheduling.md`, `jobs-burst-dots/job-system.md`, `span-simd-concurrency/burst-autovec.md` | `coding/burst-jobs.md` |
  | `jobs-burst-dots/burst-math.md`, `jobs-burst-dots/burst-math-porting.md` | `coding/burst-math.md` |
  | `jobs-burst-dots/burst-targets.md` | `coding/burst-targets.md` |
  | `jobs-burst-dots/burst-aliasing.md` | `coding/burst-vectorize.md` |
  | `zero-gc/serialization-packets.md` | `coding/bytes-files.md` |
  | `memory-layout/advanced-allocation.md` | `coding/collection-pools.md` |
  | `physics/physics-collider-choice.md`, `physics/physics-colliders-2d.md` | `coding/colliders.md` |
  | `compiler-runtime/coreclr-player.md`, `compiler-runtime/coreclr-player-costs.md` | `coding/coreclr-player.md` |
  | `algorithms/cache-friendly-layout.md`, `algorithms/space-discipline.md`, `csharp-rules/write-data-types.md`, `memory-layout/aos-to-soa.md`, `memory-layout/data-oriented-pipeline.md`, `memory-layout/hotpath-structure.md`, `memory-layout/oop-costs.md` | `coding/data-layout.md` |
  | `zero-gc/library-selection-costs.md`, `zero-gc/library-selection-more-costs.md` | `coding/data-libraries.md` |
  | `gc-allocation/closures-delegates.md` | `coding/delegates.md` |
  | `zero-gc/library-selection-di.md` | `coding/dependency-injection.md` |
  | `design/patterns-architecture.md`, `design/patterns-collaboration.md` | `coding/design-patterns.md` |
  | `span-simd-concurrency/division-cost.md` | `coding/division.md` |
  | `jobs-burst-dots/ecs-chunk-design.md` | `coding/ecs-chunks.md` |
  | `jobs-burst-dots/dots-2022-lts-ecosystem.md`, `jobs-burst-dots/ecs-library-choice.md` | `coding/ecs-ecosystem.md` |
  | `jobs-burst-dots/ecs-baking.md`, `jobs-burst-dots/ecs-bulk-changes.md`, `jobs-burst-dots/ecs-dots.md`, `jobs-burst-dots/ecs-events.md`, `jobs-burst-dots/ecs-systems.md` | `coding/ecs.md` |
  | `csharp-rules/enum-text.md` | `coding/enum-text.md` |
  | `memory-layout/false-sharing.md`, `memory-layout/false-sharing-statics.md` | `coding/false-sharing.md` |
  | `span-simd-concurrency/float-text.md` | `coding/float-text.md` |
  | `unity-api/time-delta-handling.md` | `coding/frame-time.md` |
  | `compiler-runtime/function-pointers.md` | `coding/function-pointers.md` |
  | `csharp-rules/write-zero-alloc-pools-boxing-logging.md`, `csharp-rules/write-zero-alloc-strings-closures-buffers.md`, `gc-allocation/boxing.md`, `gc-allocation/enumerator-boxing-coverage.md`, `gc-allocation/extension-methods-hot-paths.md`, `gc-allocation/managed-allocation-checklist.md` | `coding/garbage.md` |
  | `gc-allocation/gc-modes-heap-behavior.md`, `memory-layout/heap-regions.md` | `coding/gc-modes.md` |
  | `gc-allocation/gc-strategy.md`, `gc-allocation/incremental-gc-costs.md` | `coding/gc-strategy.md` |
  | `gc-allocation/gchandle-weak-lookups.md` | `coding/gchandle.md` |
  | `algorithms/content-hashing.md` | `coding/hashing.md` |
  | `compiler-runtime/il2cpp-check-stripping.md` | `coding/il2cpp-checks.md` |
  | `compiler-runtime/il2cpp-generic-virtual-depth.md` | `coding/il2cpp-generics.md` |
  | `zero-gc/library-selection-more-io-costs.md` | `coding/io-libraries.md` |
  | `jobs-burst-dots/native-containers.md` | `coding/jobs-containers.md` |
  | `jobs-burst-dots/batch-job-apis.md`, `jobs-burst-dots/job-transforms.md` | `coding/jobs-engine-apis.md` |
  | `jobs-burst-dots/job-rules-and-scaling.md` | `coding/jobs-scheduling.md` |
  | `zero-gc/library-adoption.md`, `zero-gc/library-combinations.md`, `zero-gc/library-selection.md`, `zero-gc/library-selection-more.md` | `coding/libraries.md` |
  | `zero-gc/library-selection-adoption.md` | `coding/library-licenses.md` |
  | `csharp-rules/write-lifecycle.md`, `unity-api/antipatterns-b21-b22.md` | `coding/lifecycle.md` |
  | `gc-allocation/linq-iterators.md` | `coding/linq-foreach.md` |
  | `ui/localization.md` | `coding/localization.md` |
  | `unity-api/code-hygiene-logging-async.md` | `coding/logging.md` |
  | `algorithms/collection-internals.md`, `algorithms/collection-lookup-costs.md`, `algorithms/container-costs.md`, `algorithms/data-structure-costs.md`, `algorithms/data-structure-selection.md`, `zero-gc/frame-data-structures.md` | `coding/lookups.md` |
  | `algorithms/antipatterns-a1-a6.md`, `algorithms/antipatterns-a7-a12.md`, `algorithms/collection-iteration.md`, `algorithms/complexity-discipline.md`, `csharp-rules/write-algorithms.md` | `coding/loops.md` |
  | `jobs-burst-dots/main-thread-scheduling.md` | `coding/main-thread-slicing.md` |
  | `compiler-runtime/bounds-check-elimination.md`, `compiler-runtime/loop-transforms.md`, `compiler-runtime/vector3-operators.md` | `coding/managed-loops.md` |
  | `span-simd-concurrency/simd.md`, `span-simd-concurrency/simd-loops.md`, `span-simd-concurrency/simd-patterns.md` | `coding/managed-simd.md` |
  | `unity-api/many-object-gameplay.md` | `coding/many-object-gameplay.md` |
  | `memory-layout/random-access.md` | `coding/memory-access.md` |
  | `memory-layout/cost-model.md` | `coding/memory-cost.md` |
  | `compiler-runtime/devirtualization.md`, `compiler-runtime/inlining.md`, `compiler-runtime/inlining-mono-il2cpp.md` | `coding/method-calls.md` |
  | `design/naming-rulings.md` | `coding/naming.md` |
  | `compiler-runtime/function-pointers-interop.md` | `coding/native-plugins.md` |
  | `unity-api/navmesh.md` | `coding/navmesh.md` |
  | `csharp-rules/csharp-language-rules.md`, `csharp-rules/documentation.md`, `csharp-rules/five-goals.md`, `csharp-rules/universal-hard-rules-1-7.md`, `csharp-rules/universal-hard-rules-8-11.md`, `csharp-rules/write-scope.md`, `design/casing.md`, `design/cohesion.md`, `design/semantic-naming.md`, `design/style-clauses.md` | `coding/new-class.md` |
  | `compiler-runtime/optimization-ladder.md` | `coding/optimization-ladder.md` |
  | `design/documentation-all-languages.md` | `coding/other-languages-style.md` |
  | `physics/physics-2d-bodies.md` | `coding/physics-2d.md` |
  | `physics/physics-contacts-moves.md` | `coding/physics-contacts.md` |
  | `physics/physics-core-2d.md` | `coding/physics-core-2d.md` |
  | `physics/physics-stepping-diagnosis.md` | `coding/physics-settings.md` |
  | `physics/physics.md`, `physics/physics-rigidbody-modes.md` | `coding/physics.md` |
  | `csharp-rules/naming-namespaces-events.md`, `csharp-rules/precedence-and-applicability.md`, `csharp-rules/style-formatting-declarations.md` | `coding/project-conventions.md` |
  | `algorithms/weighted-random-picks.md` | `coding/random-picks.md` |
  | `design/clean-code-habits.md`, `design/decoupling-moves.md` | `coding/refactoring.md` |
  | `design/reuse-and-extensions.md` | `coding/reuse.md` |
  | `design/coupling-review-checklist.md`, `design/design-anti-patterns.md`, `ui/ui-acceptance-checklist.md`, `zero-gc/pr-checklist.md` | `coding/review.md` |
  | `compiler-runtime/runtime-compatibility.md`, `compiler-runtime/unity-baseline.md` | `coding/runtime-compatibility.md` |
  | `unity-api/scenes-lifetime.md` | `coding/scenes.md` |
  | `design/scriptableobjects.md`, `design/scriptableobjects-patterns.md`, `design/scriptableobjects-runtime.md` | `coding/scriptableobjects.md` |
  | `unity-api/serialization.md`, `unity-api/serialization-loading.md` | `coding/serialized-fields.md` |
  | `zero-gc/serialization-packets-libraries.md` | `coding/serializers.md` |
  | `span-simd-concurrency/span-family.md` | `coding/spans.md` |
  | `design/patterns-creation.md`, `gc-allocation/pooling.md`, `zero-gc/pool-family.md` | `coding/spawning.md` |
  | `design/patterns-state-command.md` | `coding/state-machines.md` |
  | `csharp-rules/static-init-players.md`, `csharp-rules/static-reset-no-domain-reload.md`, `unity-api/antipatterns-b23-b24.md` | `coding/static-state.md` |
  | `memory-layout/struct-passing-copies.md`, `memory-layout/struct-returns.md` | `coding/struct-copies.md` |
  | `memory-layout/struct-layout.md` | `coding/struct-layout.md` |
  | `design/coupling.md`, `design/module-communication.md`, `design/patterns-branching.md`, `design/solid.md` | `coding/systems.md` |
  | `span-simd-concurrency/string-parsing.md` | `coding/text-parsing.md` |
  | `gc-allocation/strings.md`, `zero-gc/string-system.md` | `coding/text.md` |
  | `ui/textmeshpro.md` | `coding/textmeshpro.md` |
  | `span-simd-concurrency/concurrency-async-costs.md`, `span-simd-concurrency/concurrency-locks.md`, `span-simd-concurrency/concurrency-memory-model.md` | `coding/thread-sync.md` |
  | `design/patterns-dirty-flag.md`, `gc-allocation/coroutine-cost-lifetime.md`, `unity-api/event-function-cost.md`, `unity-api/update-architecture.md`, `zero-gc/allocation-free-events.md`, `zero-gc/event-costs.md` | `coding/timers-events.md` |
  | `algorithms/triangulation.md` | `coding/triangulation.md` |
  | `zero-gc/library-selection-tweens.md` | `coding/tweens.md` |
  | `ui/ui-gpu-cost.md`, `ui/ui-masks.md` | `coding/ugui-effects.md` |
  | `ui/raycasts-scroll-lists.md` | `coding/ugui-lists.md` |
  | `ui/canvas-splitting.md`, `ui/rebuild-triggers.md` | `coding/ugui.md` |
  | `ui/ui-toolkit-binding.md`, `ui/ui-toolkit-binding-cost.md` | `coding/ui-toolkit-binding.md` |
  | `ui/ui-toolkit-custom-controls.md` | `coding/ui-toolkit-controls.md` |
  | `ui/ui-toolkit-filters-materials.md` | `coding/ui-toolkit-effects.md` |
  | `ui/ui-toolkit-hiding-pooling.md`, `ui/ui-toolkit-lists-picking.md` | `coding/ui-toolkit-lists.md` |
  | `ui/ui-toolkit-runtime-atlas-profiling.md` | `coding/ui-toolkit-rendering.md` |
  | `ui/ui-toolkit-styling.md` | `coding/ui-toolkit-styling.md` |
  | `ui/ui-toolkit-text-localization.md` | `coding/ui-toolkit-text.md` |
  | `ui/ui-toolkit.md` | `coding/ui-toolkit.md` |
  | `gc-allocation/unity-api-allocations.md` | `coding/unity-api-allocations.md` |
  | `csharp-rules/write-unity-api.md`, `unity-api/antipatterns-b1-b9.md`, `unity-api/antipatterns-b10-b17.md`, `unity-api/code-hygiene.md` | `coding/unity-api-calls.md` |
  | `compiler-runtime/unsafe.md`, `compiler-runtime/unsafe-read-only-data.md` | `coding/unsafe.md` |
  | `jobs-burst-dots/vectorization-diagnostics.md` | `coding/vectorization-diagnostics.md` |
  | `csharp-rules/xml-doc-tags.md` | `coding/xml-docs.md` |
  | `zero-gc/commitment-tiers.md`, `zero-gc/mopping-up-spikes.md`, `zero-gc/runtime-water-level.md` | `coding/zero-gc-tiers.md` |

## Forty-fourth follow-up: gaps found by timing agents' solutions

- 2.26.0: eight gameplay tasks were solved with and without the plugin and timed in IL2CPP and CoreCLR players. The rules
  below were missing or easy to overlook.
- Jobs: "collect the result in a later frame" was half a sentence at the end of a topic. It now opens
  `jobs-burst-dots/job-scheduling.md`, with its trade-off (data one step old) and what it needs (two buffers, memory that
  lives long enough), and stands in the core rules.
- New topic `unity-api/many-object-gameplay.md`: different first delays for timers with the same interval, and when not to
  use them. It also leads searches for projectiles, area damage and status effects to the C# rules; before, some of them
  showed no C# topic among the first hits, only content topics such as particles and shaders.
- Core rules: on hot paths they win over "write less code"; elsewhere the shortest clear code that keeps them is preferred.
- `rules/unity-csharp-core.md` no longer has a size budget (decided by the project owner). In a trial with shortened
  rules, half of the job rule was lost and its solutions were slower.

## Forty-third follow-up: shadows of lamps that never move

- 2.25.0: `templates/CachedLampShadows.cs` with its shader and the page `lighting/cached-lamp-shadows.md`. URP draws every
  lamp shadow again in every frame and has no switch against it. The component draws static casters once per lamp and only
  the moving ones per frame. Hall with 40 torches, median frame: 7.5 to 3.6 ms at 1920x1080, 12.4 to 10.5 ms at 3840x2160,
  where the soft filter is the larger cost. The picture is URP's, only slightly softer when few lamps are in view.
- Tested against URP's picture: moved lamp, moved static object, lamps switched on, full atlas, component off and on,
  spot lights, hard shadows, a sun, static batching. Forward and Forward+ only; it warns in Deferred and Deferred+.
- `lighting/custom-shadows.md` keeps how such a cache works, for changing the script.
- Corrected figures of 2.23.0: the single settings were measured at 1920x1080, the pages said 3840x2160. GPU times of
  scenes that wait for the CPU counted empty samples of `FrameTimingManager` (0): measured again without them.
  `measurement/frame-timing-manager.md` says how to notice this.
- Corrected: the page about the 2D Renderer asset no longer names defaults of two settings that do nothing.

## Forty-second follow-up: lighting recipes

- 2.24.0: new category `knowledge/lighting-recipes/` (an index and 20 pages) for requests such as "light this tavern",
  "make it a moonlit forest" or "my shadows look wrong": places, hours, weather, firelight, night cities, 2D moods,
  characters, boss fights, moving light, light patterns, and one heading per light or shadow fault. Every code block and
  every variant with numbers was rendered in 6000.7.1f1 and looked at:
  [what was rendered and what was not](research/lighting-recipes/README.md).
- New: `templates/LightLook.cs` lights a scene in a few lines and saves a picture before and after,
  `templates/LightMotion.cs` flickers, pulses, flashes and turns a light, `templates/DayNight.cs` is a clock for sun,
  moon, sky, fog and street lamps. `LightLook.Bounce` bakes the light that walls throw back, with probes and a reflection.
- Lamp values follow one formula, taken from the falloff in URP's source: intensity = brightness x distance² / 0.879,
  range = 2 x distance. It is in `lighting-recipes/lamp-brightness.md`.
- Corrected: `2d/2d-animation-lights.md` said that 2D lights light every 3D mesh. They light only meshes with the shader
  Mesh2D-Lit-Default; the 2D Renderer draws URP Lit without light.
- Cost and limits stay in `lighting/`, color grading and screen effects in `post-processing-recipes/`; the pages link there.

## Forty-first follow-up: lighting and shadow performance

- 2.23.0: 14 new topics in `lighting/` for Unity 6.7 / URP 17.7: rendering paths, many lights, the shadow atlas, casters,
  cascades, bias, soft and cached shadows, cheaper light cues, lightmap memory, probes and reflections.
- `lighting/lighting-profiling.md` is the way in: a table from what you see to the setting to change, its measured effect
  and the risk for the picture. Measured in 6000.7.1f1 players on one desktop (i7-5930K, GTX 1080 Ti), not on phones. In a
  forest with 13,700 shadow casters two settings (GPU Resident Drawer, small-mesh culling per cascade) beat two
  hand-written solutions, so the rule is: one setting, measure, then code.
- Corrected on older pages: Forward+ does not ignore the light modes (Disabled removes additional lights, Per Vertex
  removes their shadows); Probe Blending is not always on in Forward+; APV Disk Streaming needs GPU Streaming, not the
  other way round; Max Light and Max Shadow Render Textures of the 2D Renderer do nothing; 2D "Light Batches" is the number
  of light draws.
- New in the pages: Depth Bias Mode of 6.7 (0 to 1 in new projects, 0 to 10 in upgraded ones) and the reason why one point
  light with default settings already loses half its shadow resolution.
- Sources, measurements and what was not read: [research](research/lighting-shadow-performance/README.md).

## Fortieth follow-up: one search line instead of the request word table

- 2.22.0: `hooks/prompt-route.cjs` no longer matches the words of a request. In a Unity project it adds one fixed line
  to every request: call `search_knowledge` with a query in Unity terms before answering or coding, or open
  `knowledge/INDEX.md` if that tool is missing. The package catalog hint is unchanged.
- Removed: the word patterns of all 136 areas, the 112 areas that no asset type points to, `matchAreas()` and their
  validator sentences. `hooks/asset-route.cjs` gives the same output as before for every file type it knows.
- Why, measured on 40 requests in everyday words (2.20.0, knowledge-index 0.4.0): the table named an expected topic for
  6 and only the right index for 5; it was silent for 24 and wrong for 5. The search returned an expected topic for 21
  with the raw request and for 38 with a query that an agent had worded.
- Live, 6 requests with 2 runs each, runs that used an expected topic: 10 of 12 with the line, 8 of 12 with the table,
  0 of 12 with the search installed but no hook. Average turns 3.3, 4.1 and 4.1; output tokens 2,085, 2,507 and 2,170.
  Of 4 requests without a topic one led to a search (a unit test request).
- Without knowledge-index the line led to an expected topic in 4 of 6 runs, with 5.2 turns on average. The request for
  an editor window led to an expected topic in no set-up.
- Limits: few runs, so 10 against 8 means "not worse", not "better". One model (Opus 5.5), a small test project, read-only
  tools, one request per session. The effect of the line over a long session and while writing code was not measured.
- A project's package overrides are now named by the catalog hint and on asset edits only, no longer for a request that
  merely mentions the area ("add rebinding"). `knowledge/packages/INDEX.md` still tells Claude to read them.

## Thirty-ninth follow-up: sub-emitters in the effect capture

- 2.21.2: `templates/EffectCapture.cs` draws the children of sub-emitters. `ParticleSystem.Simulate` on the parent creates
  them, but leaves their renderers without anything to draw, so the capture counted them, reported them INVISIBLE and
  framed the effect too tightly. Checked in 6000.7.1f1 with a Death and a Birth sub-emitter; pictures of effects without
  sub-emitters are unchanged.

## Thirty-eighth follow-up: glow of the particle recipes

- 2.21.1: the glowing effects of 19 particle recipes rendered with the corrected `templates/EffectCapture.cs` in
  6000.7.1f1 (URP 17.7, bloom threshold 1). The recipes hold no brightness numbers of their own; they use the start
  values in `particle-authoring/urp-material-script.md`. These said 2–4 for everything, which turned flames and fireballs
  into a white area: their overlapping cards add up. They now start at 1, everything else stays at 2–4.
- `campfire.md` and `explosion.md` say so at the layer. The other 17 kept shape and color at 2 and at 4.
- What was rendered and how: [coverage](research/particles/coverage.md).

## Thirty-seventh follow-up: last measured results for Unity 6.7

- 2.21.0: results measured in 6000.7.1f1 IL2CPP and CoreCLR players on one desktop (i7-5930K, GTX 1080 Ti). Two new
  topics: `jobs-burst-dots/ecs-events.md` (events between ECS systems: buffer or list singleton, `NativeStream` for very
  many) and `ui/ui-masks.md` (uGUI masks, a hole in a dim, per-element colour).
- New measured picks: CsvHelper for CSV, Unio for file reads that must not block, Zmij.NET for exact `double` text,
  BurstLinq for sums and searches over number arrays, NRandom's xoshiro struct where random quality matters,
  `Graphics.RenderSpriteInstanced` for many sprite ghosts, `Application.targetFrameRate` for a server loop. Strings
  that never reach TextMeshPro: ZString on IL2CPP, a cached `StringBuilder` on CoreCLR, `string.Create` where hot.
- Corrected: on Web an awaited `Task.Run` waits forever, only blocking on it freezes the page; equal uGUI `Mask`s
  batch, `RectMask2D`s do not; MasterMemory is for ranges, not faster than a `Dictionary`; `string.Create` is fast for text
  with numbers. New traps: `PreserveAttribute` instances are gone at Medium stripping, a Web player without built-in
  modules halts at start, `NativeLibrary.TryLoad` and HTTP/3 on CoreCLR.
- `templates/EffectCapture.cs` renders into a half-float target, so brightness above 1 reaches bloom and tone mapping.
  The particle recipes were tuned with the older, cut-off pictures; they were not rendered again.

## Thirty-sixth follow-up: creating looks and screen effects

- 2.20.0: two new optional categories for Unity 6.7 / URP 17.7, about how to create a look or a screen effect; cost
  rules stay in `knowledge/post-processing/`. `post-processing-recipes/` holds looks (cozy, film noir, horror, neon,
  old film and others) and effects (damage, underwater, transitions, shockwave, vision modes and others);
  `post-processing-authoring/` holds set-up, the way from a wish to values, own effects and faults.
- Every look gives light, fog and colour values that are visible, one own trait, and what to change if the picture is
  too much of something. The last step is always: render, look, correct.
- `templates/PostLook.cs` builds a look as a Volume Profile and takes a picture. `templates/PostEffect.shader`,
  `PostEffectVolume.cs` and `PostEffectFeature.cs` are one own effect to copy; each recipe gives only its own part.
- One broad prompt route names the recipe and creation indexes for any request about the look of the picture, in
  technical or everyday words. The performance review opens only if the request is about speed. Look pages and shader
  pages share everyday words, so a request opens one side: the shader pages for an object or a surface, the look pages
  for the whole picture. On 28 fresh requests 23 went where expected and none opened both sides.
- Corrected in existing topics: replacing `cameraColor` in a renderer feature breaks camera stacks; the menu
  entry is Create > Scripting > URP Renderer Feature Script.
- What was rendered and what was not: [coverage](research/post-processing-authoring/coverage.md).

## Thirty-fifth follow-up: creating shaders

- 2.19.0: 101 new topics in three optional categories for Unity 6000.7.1f1 and the 17.7 graphics packages:
  `shader-authoring` (26 foundations), `shader-techniques` (25) and `shader-recipes` (50). They say how to build a
  good looking shader for any kind of game; the existing GPU topics stay the authority for performance.
- The recipe index lists effects by everyday names. Each recipe names the matching Unity node, setting or shipped sample
  first, then the formula, visible start values and the usual mistakes.
- `templates/shaders/`: copy-ready URP shaders (unlit, lit, toon, sprite, particle, Canvas UI, full screen), a noise
  include, small control scripts and `ShaderPreview.cs`, which renders a shader to pictures. `templates.md` describes them.
- New `look-values.md` (brightness, contrast against the subject, pattern sizes, motion, metal colors) and a render,
  look, fix routine in `validation.md`.
- Prompt routing for shader looks works by everyday nouns plus a look word instead of effect names. On 24 everyday
  requests that were not used for tuning, the right recipe opened for 22 (2 with the routes of 2.17.15); false alarms
  on 35 unrelated requests fell from 3 to 1. Validator cases cover both directions.
- Corrected on the way: the direction into Refract in `shaders-water-refraction.md`, and URP volumetric fog in
  `screen-space-effects.md` (its code is not compiled as shipped).
- [Research notes](research/shader-authoring/README.md) keep the source findings, limits and Unity checks; raw lists,
  test pictures and probe code stay in the Git history only.

## Thirty-fourth follow-up: ObjectPool limit

- 2.18.1: the core rule on `ObjectPool<T>` now says that `maxSize` caps idle objects only. Active objects are not
  limited: with `maxSize` 2, a test in 6000.7.1f1 had 3 active objects and kept 2 after release.

## Thirty-third follow-up: creating particle effects

- 2.18.0: three new optional categories for Unity 6.7, about how to create effects; cost rules stay in `knowledge/vfx/`.
  `particle-authoring/` (modules, look, materials, generation, troubleshooting), `particle-techniques/` (building
  blocks) and `particle-recipes/` (25 effect families with suggested starting values).
- One broad prompt route names the three indexes for any request to create or judge an effect, and the agent picks
  the pages. Effect words in programming requests ("explosion damage") no longer open the VFX topic.
- `templates/EffectCapture.cs` renders a particle prefab at several times into one picture and flags layers that
  draw nothing; [render check](knowledge/particle-authoring/render-check.md) explains how to use and judge it.
- Corrected in existing topics: the URP 17.7 Universal Renderer does give VFX Graph the camera's depth and color.
- What was tested and what was not: [coverage](research/particles/coverage.md).

## Thirty-second follow-up: post-processing bug notes checked

- 2.17.16: research notes only, no change to topics, skills or hooks. The three post-processing bug drafts that had no
  isolated repro project (stale Volume defaults, a stray `else` in `TemporalAA.hlsl`, the Kawase bloom Scatter jump) are
  each confirmed with one; the documentation error is reported to Unity.

## Thirty-first follow-up: library comparisons and package catalog for Unity 6.7

- 2.17.15: results measured in 6000.7.1f1 IL2CPP and CoreCLR players (some also Mono) on one desktop (i7-5930K,
  GTX 1080 Ti). Four new topics: `jobs-burst-dots/ecs-library-choice.md` (Entities `IJobEntity` against Arch),
  `jobs-burst-dots/ecs-bulk-changes.md` (spawning and destroying many entities; the EntityCommandBuffer rules
  moved here from `ecs-chunk-design.md`), `other-languages/embedded-scripting.md` (a Lua
  engine per scripting backend: xLua, NuLua, Lua-CSharp) and `algorithms/triangulation.md`
  (BurstTriangulator, quadratic refinement).
- New measured picks in existing topics: VYaml for YAML, Moira for weighted picks, a flat Burst grid over trees,
  `UnityEngine.Pool`, a hand recycler for fixed-height uGUI lists, the
  built-in `Shadow` and `Outline`, a camera-canvas ParticleSystem for UI particles, ORCA for crowds on open
  ground, and mesh routes for building once or deforming every frame. New costs without a pick: transport CPU
  time, `NavMeshAgent` avoidance quality, serialized dictionaries (`HashSet` fields are not serialized),
  `ICollisionEventsJob`, chunk culling.
- Package catalog: descriptions checked against the 6.7 docs and the bundled `package.json` files, two packages
  added (AI Assistant, Player Accounts), four replacement rows (HDRP, Advertisement Legacy, Cloud Diagnostics,
  Economy), and where to find an installed package's offline docs.

## Thirtieth follow-up: post-processing and full-screen effects

- 2.17.14: new optional category `knowledge/post-processing/` (20 topics for Unity 6.7, URP first, one line in
  the top index): review checklist, pass architecture, the URP 17.7 post pipeline, custom Render Graph effects,
  CPU side, bandwidth and formats, blur and resampling filters, half resolution, compute or fragment, bloom,
  depth of field and motion blur, per-pixel effects, screen-space effects, temporal AA and upscaling, grading,
  platforms, diagnosis. A prompt route opens the checklist and architecture topics. Effect costs measured on one
  desktop GPU carry their rig; the rest is source-read or cited. Existing post, SSAO, Render Graph, URP settings,
  warm-up and stripping lines corrected from the 17.7 source.

## Twenty-ninth follow-up: knowledge and helper search

- 2.17.13: `knowledge-index.json` at the plugin root marks `knowledge/` for the optional
  [knowledge-index](https://github.com/MomSesImSpcl/knowledge-index) MCP server, which then searches the
  knowledge topics by section without any setup. Without that server nothing changes. No knowledge file changes.
  `find_helper` also searches the `<remarks>`, `<param>` and `<returns>` text of doc comments (results still
  show the summary only; the duplicate check still compares name, signature and summary). The index format is now
  version 3, so an existing `Library/UnityPerfIndex/index.json` is rebuilt once.

## Twenty-seventh follow-up: shaders, HLSL and GPU knowledge

- 2.17.11: new optional category `knowledge/shaders/` (27 topics for Unity 6.7, one line in the top index,
  nothing loaded for C# tasks): a GPU optimization ladder G0-G6 beside the CPU ladder, a shader review
  checklist, the compile path per graphics API (FXC, DXC, HLSLcc) with pragmas and `UNITY_DEVICE_SUPPORTS_*`
  keywords, feature support, correctness and numerics rules, ShaderLab render state, precision, arithmetic,
  approximations with error bounds, procedural math, control flow, GPU memory layout, texture sampling,
  stages and interpolators, compute dispatch, groupshared memory, synchronization and atomics, wave intrinsics with their
  fallback, parallel algorithms and sorting, desktop and tile-based GPUs, Shader Graph performance,
  verification and code inspection. Rules state their bottleneck, conditions and counter-cases; figures
  only with a named source.
- Routing: `hooks/authoring-areas.cjs` adds three areas: shader performance (`.shader`, `.hlsl`, `.cginc`,
  `.raytrace`), compute shaders (`.compute`) and Shader Graph performance (`.shadergraph`,
  `.shadersubgraph`), each with request words; the validator checks that a `.compute` edit names
  `compute-dispatch.md`.
- Research behind it in `research/shaders/` (sources, findings per domain with evidence levels, rejected
  techniques, the Unity 6.7 compatibility matrix, compile-only probes on 6000.7.1f1, open questions).
- Existing topics corrected where the research or a probe contradicts them (absolute rankings, async compute
  on D3D12, Shader Graph Branch and keyword cost, the DXC path, GPU Resident Drawer conditions, Intel GPA end
  of life, `half` precision, a WebGPU depth-pyramid issue and more): one line per change, with its finding,
  in `research/shaders/fixes-applied.md`; three `gpu-load.md` hash locks updated.

## Twenty-sixth follow-up: Unity 6.7 target

- 2.17.0: the rules target Unity 6000.7 (C# 9.0; `plugin.config.json` `unity`); v2.16.0 is the last
  Unity 6.6 release. `compiler-runtime/unity66-baseline.md` is renamed `unity-baseline.md` (the file names
  the version) and adds the iOS .NET Preview level. New topics `compiler-runtime/coreclr-player.md` (the
  experimental CoreCLR desktop player: compile surface, GC, pinning, backend `#if` chains, profiling) and
  `compiler-runtime/managed-stripping.md` (stripping moved out of `il2cpp-compile-time.md`, plus the 6.7
  `link.substitutions.xml` and `link.attributes.xml`). `runtime-compatibility.md` gains a CoreCLR column,
  `function-pointers-interop.md` adds `__InternalDynamic`. The session-start profile names CoreCLR
  backends.
- 2.17.1: `knowledge/packages/` names the package versions the Unity 6000.7.1f1 Editor bundles (core
  packages 6.7 and 17.7, Addressables 4.2, Netcode for Entities 7.2 as a registry package, Netcode for
  GameObjects 3.2, Project Auditor rules 3.2, XR Plug-in Management 6.0) and links 6000.7 docs; adds the
  Localization Runtime, Smart Strings, Metal FX, Sprite Mask and Sprite Atlas modules, 2D Physics Core,
  OpenXR Spatial Entities and the Figma connector; drops Oculus XR and WebGL Publisher. The module list
  is split in three: new `knowledge/packages/modules-web-xr.md`. `guides/netcode-choice.md` and
  `networking/ngo.md` cover Netcode for GameObjects 3.x and Netcode for Entities 7.x.
- 2.17.2: `knowledge/rendering-engine/` and `authoring/cameras-stacking-capture.md` corrected for Unity 6.7
  (dynamic batching advice removed, static batching off in new projects, Renderer Shader User Value,
  baked occlusion culling deprecated, URP Scaling Mode and Upscaler Priority, GTAO, URP SSR, render
  graph pass types, Tile-Only Deferred, `RenderMeshInstanced` structs, `backgroundLoadingPriority`,
  texture streaming budget, PVRTC fallback dropped). New topics `gpu-resident-drawer-analysis.md`,
  `urp-upscaling.md`, `urp-ao-ssr.md`, `shader-build-settings.md` and `asset-bundles-content.md`.
- 2.17.3: lighting, VFX and lighting and shader authoring topics updated for Unity 6.7 (Enlighten and
  Progressive GPU deprecated, Mixed light cost, URP light caps on Web and OpenGL Core, Shadowmask and
  Rendering Layer limits, runtime light probes, ambient occlusion as a Volume override, Shader Graph
  stencil overrides, terrain and Particle System cost levers). New topics `lighting/surface-cache-gi.md`
  and `vfx/particle-system-cost.md`. Splits: `lighting/urp-shadows.md` takes the URP shadow lines of
  `cameras-lights-shadows.md`, `authoring/level-terrain.md` the Terrain section of `level-tools.md`,
  `authoring/shaders-urp-hlsl.md` the HLSL and porting sections of `shaders-shader-graph.md`.
- 2.17.4: `knowledge/measurement/` corrected for Unity 6.7 (Project Auditor with bundled rules 3.2.0,
  Critical severity, suppressed rule IDs, code reload issues, Upgrade and Migrate to CoreCLR analyses;
  Rendering Profiler draw-call chart and per-path release counters; Rendering Debugger and render graph
  markers need the Debug or Checked managed code variant; New Timeline job view; Memory Profiler Roots &
  Impact and automated snapshots; native allocator settings and the 6.7 memory counters; Performance
  Testing 6.7.0 and Test Framework 1.9.0; headless Docker Editor; `UnityScriptingBackend`; dynamic
  resolution limits; Profiler buffer default confirmed). New topics `project-auditor-analyses.md`,
  `profiler-modules.md` and `rendering-debug-tools.md`.
- 2.17.5: `knowledge/platforms/`, `authoring/build-profiles.md` and `authoring/asset-pipeline-prefabs.md`
  corrected for Unity 6.7 (Web Code Optimization measured per level, WebAssembly 2023 off deprecated,
  PVRTC fallback dropped, Android core clusters and start records, Vulkan hardware profiles, URP XR
  rendering path, foveation skip and support list, D3D12 filters, DirectStorage, `/MD` runtime, Dedicated
  Server stripping, cached build callbacks, out-of-process import). New topics `build-size-modules.md`,
  `web-graphics.md` and `xr-urp-support-tps.md`; `android-startup-jni.md` (startup section from
  `android-runtime.md`).
- 2.17.6: C# rules, allocation, memory, Unity API and zero-GC topics retargeted to Unity 6.7. New topics
  `zero-gc/library-selection-tweens.md` (LitMotion row moved there; PrimeTween pool capacity and callbacks,
  DOTween per-start allocation, vendor benchmarks), `zero-gc/library-selection-di.md` (VContainer, Reflex,
  Extenject: resolve costs, stripping, version floors), `span-simd-concurrency/async-method-costs.md`
  (`ValueTask` and `Awaitable` lines moved there; forwarders, rethrow per await level) and
  `unity-api/serialization-loading.md` (serialized dictionaries, TypeTrees); the generic interface cast
  section moved from `gc-allocation/boxing.md` to `extension-methods-hot-paths.md`. New 6.7 projects start
  with domain reload off and the statics analyzer reports warnings; CoreCLR player tags on GC and heap lines.
- 2.17.7: `knowledge/jobs-burst-dots/` corrected for Unity 6.7 (containers in `UnityEngine.ManagedKernelModule`
  and `link.xml`; container checks Editor-only in every player variant; leak reports in Development players;
  Temp, TempJob and Domain allocator limits; `TransformHandle`; `NavWorld` in jobs; Burst auto-layout structs;
  8-byte-aligned `Entity` padding, archetype and query budgets, single-playback ECBs, managed components as
  errors; New Timeline job view; LLVM 22). New topic `burst-math-porting.md`; `authoring/npc-navigation.md`
  links `NavWorld`.
- 2.17.8: UI, audio and Input System topics retargeted to Unity 6.7 (hidden-canvas costs and rebuild markers, layout-pending
  waits, `textWrappingMode` and static text scale, Panel Renderer presenter, built-in Localization and Smart Strings,
  Sample Rate Setting on Vorbis). New topics: `ui/localization.md` (Localization section moved from
  `ui-toolkit-text-localization.md`), `ui/ui-toolkit-binding-cost.md` (Binding cost section moved from
  `ui-toolkit-binding.md`), `ui/ui-toolkit-filters-materials.md`, `ui/ui-toolkit-lists-picking.md`,
  `audio/audio-runtime-costs.md`, `audio/video-playback.md` and `authoring/input-timing.md`.
- 2.17.9: physics, 2D and animation topics retargeted to Unity 6.7. New topics `physics/physics-core-2d.md`
  (Physics Core 2D: definitions, batches, job-safe body and shape creation, world settings, callbacks),
  `physics/physics-2d-bodies.md` (Rigidbody 2D cost, tilemap collider regeneration, 2D Profiler counters),
  `physics/physics-contacts-moves.md` (contact modification, `ComputePenetration`, trigger exits, `Rigidbody.Move`)
  and `2d/2d-lights-profiling.md` (2D light batch breakers, variant stripping, 2D Graphics Profiler). Sprite
  batching rewritten from a 6.7 measurement: sprites still batch dynamically.
- 2.17.10: one measured pick per job: tweens PrimeTween plus a hand easing loop for hot paths
  (`zero-gc/library-selection-tweens.md`), DI VContainer with its source generator (`zero-gc/library-selection-di.md`,
  re-timed on 6.7), 2D physics Physics Core 2D, async UniTask (`Awaitable` only where idle cost or allocation
  decides), TMP text through `SetText` or a hand span writer, LINQ LinqGen, events a cached `Action` or interface
  list with R3 as the library (new `zero-gc/event-costs.md`), binary MemoryPack behind a hand writer, JSON
  System.Text.Json 10.0.8 (moved to `serialization-packets-libraries.md`), compression NativeCompressions;
  `library-adoption.md` rule 1 puts the measured pick before the official API; MessagePipe, ZLinq and `Awaitable`
  leave the selection tables. 6000.7.1f1 re-timings for copies and clears, Mono math calls, weak
  lookups, Burst hash maps, `List<T>` predicate methods, `fixed` loops, await-chain rethrows, analyzer loading, UI
  Toolkit bindings and Managed Stripping; IL2CPP null checks on `this`; mesh dynamic batching gone, sprites still
  batch; the remaining Manual links point to 6000.7. CoreCLR player measured: `ENABLE_CORECLR`, `IL1009` for
  unresolved plugin references, the `GCMode` setter throws, JIT warm-up and `AggressiveOptimization`, pin, call,
  `Vector<T>`, `lock`, string hash and GC costs, Medium stripping dropping CoreLib's ReadyToRun code, PrimeTween's
  capacity hitch, VContainer and ObservableCollections costs; the Balanced power plan's clock drops; IL2CPP pauses
  with Incremental GC off. 6000.7.1f1 engine timings:
  `TransformHandle` (no faster, never in jobs), MeshCollider cooking options and `BakeMesh` in a job, Delaunay
  tilemap colliders and tile edits, Friction Type, `Rigidbody.Move`, Physics Core 2D against Physics 2D, light
  probe tetrahedralization, paused and started audio sources, streamed seeks, Smart Strings, the Input System
  update, `RenderMeshInstanced` instances per batch (454, not 511), Physics GameObject SDK None build sizes, Fast
  Build's GPU cost, GTAO against SSAO, inactive AO overrides that keep running, Surface Cache GI GPU, memory and
  toggling costs, Web Code Optimization CPU kernels and `Task.Delay`; audio, light probe, 2D physics and Smart
  Strings figures re-timed under the High performance power plan. New topics
  `algorithms/weighted-random-picks.md` (weighted random picks moved from `data-structure-costs.md`, plus prefix
  array against alias table), `compiler-runtime/coreclr-player-costs.md` (measuring section moved from
  `coreclr-player.md`), `jobs-burst-dots/job-transforms.md`, `lighting/light-probe-updates.md` (moved from
  `cameras-lights-shadows.md`), `audio/audio-main-thread.md` (moved from `audio-runtime-costs.md`) and
  `lighting/surface-cache-gi-tuning.md` (costs, tuning and runtime changes moved from `surface-cache-gi.md`).

## Twenty-fifth follow-up: Unity target and project profile

- 2.16.0: `plugin.config.json` names the Unity version the rules target (`unity`: 6000.6, C# 9.0); the
  target changes only by the owner's decision after a recheck. `hooks/session-start.cjs` adds a one-line
  project profile in Unity projects: Unity version, scripting backend set per platform, Burst and Entities,
  and a warning when the project's Unity version is not the target. No knowledge file changes.

## Twenty-fourth follow-up: verified knowledge fixes

- 2.15.4: eight `knowledge/gc-allocation/` topics corrected for Unity 6.6 (delegates and `Sort`,
  coroutine and `Awaitable`/UniTask costs, heap shrinking and write barriers, `StringBuilder`
  numbers and ZString, Physics2D and material APIs); no file added or renamed.
- 2.15.5: five `knowledge/measurement/` topics corrected for Unity 6.6 (Development and
  Deep Profiling Support player costs, `-deepprofiling` and the Android activity, Profiler
  frame count and `Others`, Project Auditor as a built-in module with its rules package,
  critical context and CI gate, measurement traps, VTune on non-Intel CPUs); new topic
  `knowledge/measurement/native-profilers.md` (free counter tools, symbols per backend,
  Mono JIT frames).
- 2.15.6: seven `knowledge/unity-api/` topics corrected for Unity 6.6 (`Camera.main` and lookup
  caching, delegate and interpolation allocation, Physics2D queries, `[Conditional]` limits,
  `Task.Delay` timers, Update, transform and `Instantiate` costs, stack trace defaults, token
  cancellation cost, float precision). New topic `knowledge/unity-api/code-hygiene-logging-async.md`
  takes the logging, Regex and async sections of `code-hygiene.md`.
- 2.15.7: four `knowledge/zero-gc/` topics corrected for Unity 6.6 (library conditions for UniTask,
  Awaitable, ZString, ZLinq, MemoryPack, R3 and `ArrayPool`; number cache, ZString buffer and
  `DEBUG` in Development players; analyzer loading, `.globalconfig` tiers and the HAA successor;
  static channel reset). New topic `zero-gc/library-selection-costs.md` (linked from the
  zero-gc index) holds the library conditions the selection table has no room for.
- 2.15.7: new topic `zero-gc/library-selection-adoption.md` (linked from the zero-gc index) lists each
  selection-table library's license and lowest Unity version, read from its repository on 2026-12-18.
- 2.15.8: four `knowledge/csharp-rules/` topics corrected for Unity 6.6 (`params` and enum keys,
  `stackalloc` on Mono, Mono exception regions, Physics2D and `Awaitable`, statics cleanup errors
  and `.globalconfig`, `Transform` loops, `WaitForSecondsRealtime`, `[Conditional]` symbols, loop
  hoisting per backend); no file added or renamed.
- 2.15.9: six `knowledge/jobs-burst-dots/` topics corrected for Unity 6.6 (job worker
  count and safety checks, batch query commands and obsolete `NavMeshQuery`, background
  thread costs, Entities 6.6 labels and chunk capacity); new topic
  `knowledge/jobs-burst-dots/ecs-chunk-design.md`; no file renamed.
- 2.15.10: seven `knowledge/platforms/` topics corrected for Unity 6.6 (Web exceptions, WebAssembly
  2023 default and Code Optimization trade-off, Web heap limits and native containers, Android job
  worker count, Adaptive Performance providers, mobile figures without a source softened, VTune,
  symbols and Mono JIT frames on PC, iOS script call optimization and generic sharing); new topics
  `knowledge/platforms/web-simd-threads.md` (SIMD128 per setting, managed threads on Web), and,
  split for size, `knowledge/platforms/mobile-profiling.md` (from `mobile.md`) and
  `knowledge/platforms/android-graphics.md` (from `android-runtime.md`).
- 2.15.11: seven `knowledge/design/` topics corrected for Unity 6.6 (interface calls, boxing
  and `sealed` dispatch, `UnityEvent` costs and custom delegates, records, default interface
  members, `IEnumerable<T>` parameters on hot paths, pool trade-offs, `HashSet` order); no file
  added or renamed.
- 2.15.12: six `knowledge/zero-gc/` topics corrected for Unity 6.6 (C# 9 feature list, Unity 6
  memory counters and the `GC Allocated In Frame` byte counter, `ArrayPool<T>.Shared` limits,
  MemoryPack's 2022.3.12f1 minimum, `ObjectPool` `maxSize` and reference-slot clearing, prefab
  keys without `GetInstanceID()`, ECS structural changes, `Task` against UniTask and `Awaitable`
  suspension, the `GCMode.Disabled` soak check); unsourced figures removed and the single pool API
  worded as a recommended default; no file added or renamed.
- 2.15.13: six `knowledge/workflows/` topics and two `knowledge/physics/` topics corrected for Unity 6.6
  (method-group delegates under C# 9, GC conditions for a loading-screen collect, TMP `text` setter,
  release-player verification, runtime premises and `Span<T>` without unsafe, Physics2D NonAlloc,
  `ContactEvent` against callbacks); no file added or renamed.
- 2.15.15: eight `knowledge/measurement/` topics corrected for Unity 6.6 (Development player
  timings, Burst as a third code generator, frame-rate rows and battery wording, the resolution
  test and Highlights module, plug-in memory and `GC Allocated In Frame`, heap shrinking per
  backend, periodic spikes, peak memory per platform, sampling overhead, Profile Analyzer 1.4.2);
  no file added or renamed.
- 2.15.16: `compiler-runtime`, `algorithms`, `authoring`, `guides`, `packages` and `span-simd-concurrency`
  topics corrected for Unity 6.6 (Emit and expression trees under IL2CPP, source-generator setup,
  generic virtual calls and the generic depth limit, complexity conditions, build symbols for asserts
  and diagnostics, Mono-capable targets, write-barrier cost, Mathematics docs, `Vector<T>` in Unity).
  New topics `compiler-runtime/il2cpp-generic-virtual-depth.md` and `authoring/unity-test-framework.md`
  (the Test Framework section moved out of `authoring/debugging-testing.md`).
- 2.15.17: ten `knowledge/csharp-rules/` topics corrected for Unity 6.6 (`Camera.main` cost, obsolete
  `FindObjectOfType` and Physics2D NonAlloc, closures at scope entry and C# 9 method groups,
  `stackalloc` on Mono, `ArrayPool<T>.Shared` trimming and locks, returning pooled buffers, `is null`
  on Unity objects, `<returns>` exemptions, cold-path and threading defaults); no file added or renamed.
- 2.15.18: README topic count updated to 306 (median 2.4 KB) after the verified-fix
  PRs added new topics.
- 2.15.19: nineteen `csharp-rules/`, `gc-allocation/`, `memory-layout/`, `workflows/` and `zero-gc/`
  topics corrected from Unity 6.6 player probes (`ArrayPool<T>.Shared` re-allocates after every GC on
  Mono, on IL2CPP a 64 KB `byte[]` after some, UniTask pools keep a burst's peak until capped, GC
  trigger, heap growth steps and growth under a garbage burst, partial and full collections, `CollectIncremental` only with Incremental GC on, `class Point` size, array
  scanning, class field order per backend, struct `GetHashCode` allocation, `GC.CollectionCount` per
  GC mode); no file added or renamed.
- 2.15.20: ten `csharp-rules/`, `design/`, `gc-allocation/`, `span-simd-concurrency/`, `unity-api/`,
  `workflows/` and `zero-gc/` topics corrected from Unity 6.6 string probes (culture-defaulting calls run
  Mono's collator on IL2CPP too, the `CompareOrdinal` equality form is Mono-only, hand search loops
  against span helpers per backend, `RegexOptions.Compiled` buys nothing by default, `[SerializeReference]`
  cost, ScriptableObject load allocation, invariant-culture integer parse and format, Utf8StreamReader
  and its pooled buffer); no file added or renamed.
- 2.15.21: seven `algorithms/`, `jobs-burst-dots/`, `networking/` and `span-simd-concurrency/` topics
  corrected from Unity 6.6 collection probes (struct-key comparers, scan-or-hash crossovers per key type
  and backend, Frozen collections without a package, `Span<T>.Sort` missing and sort allocation, hand and
  span-keyed hash tables, sparse sets, binary search, B-trees, membership filters, counting-sort grids,
  the `NativeList` wrapper cost in managed player code, `Allocator.Temp` in Burst, multi-substring search,
  stable hashes for networked state). New topics `algorithms/collection-lookup-costs.md`,
  `algorithms/data-structure-costs.md` and `jobs-burst-dots/native-containers.md` (the `Native*` default's
  detail moved out of `job-system.md` to stay under the size limit). README topic count updated to 309
  (median 2.5 KB).
- 2.15.22: six `compiler-runtime/`, `memory-layout/` and `zero-gc/` topics
  corrected from Unity 6.6 interop and serialization probes (bool and enum validation before
  `MemoryMarshal.Cast`, `BinaryPrimitives` and bit-converter cost per backend, the `decimal` bits note,
  function-pointer cost and identity per backend, `[UnmanagedCallersOnly]` on Windows x64, pinning cost,
  writing `static readonly` data, IL2CPP callbacks from native threads, MasterMemory 4.0.0 on IL2CPP, the
  unsafe context per assembly and the function-pointer snippet's `unsafe` block, `GetArrayDataReference`
  missing in 6.6, the `MemoryMarshal.Cast` reference check and dropped tail, Unity-native unsafe helpers
  and `FixedString`/`FixedList`).
  New topics `zero-gc/serialization-packets-libraries.md` (FlatSharp modes and `UnityNativeArray` vectors,
  protobuf-net on IL2CPP), `zero-gc/library-selection-more-costs.md` (MasterMemory install and limits, split
  to keep the table under the size limit), `csharp-rules/enum-text.md` (enum text cost and generated
  methods) and `algorithms/content-hashing.md` (`Hash128`, XXH64 and `xxHash3` per backend). The
  "Returning buffers" bullet moved from `write-zero-alloc-strings-closures-buffers.md` to
  `write-zero-alloc-pools-boxing-logging.md` to make room for the enum-text link. README topic count
  updated to 313 (median 2.5 KB).
- 2.15.23: seventeen `authoring/`, `compiler-runtime/`, `csharp-rules/`, `gc-allocation/`, `memory-layout/`
  and `zero-gc/` topics corrected from Unity 6.6 compiler and runtime probes (struct passing by value
  against `in` per ABI and backend, `sealed` not devirtualizing on IL2CPP or Mono, `AggressiveInlining`
  and throw helpers per backend, conditional moves and hot/cold helpers under MSVC Release and Master,
  class-init tests and static fields in loops, small lookup tables, System.Linq code size per site,
  delegate invoke cost per shape, `UNITY_64` replaced by `sizeof(IntPtr)`, UniTask runners on IL2CPP,
  block copies, `GCHandle` and weak lookups). New topics `compiler-runtime/inlining-mono-il2cpp.md`
  (inlining limits, Mono math calls, `static readonly` folding and throw helpers per backend, split to
  keep `inlining.md` under the size limit) and `compiler-runtime/function-pointers-interop.md` (P/Invoke
  marshaling and native call cost per backend, split to keep `function-pointers.md` under the size
  limit). The UniTask cancellation and PlayerLoop figures left `zero-gc/library-selection-costs.md` to
  make room; they stay in `gc-allocation/coroutines-async.md`. README topic count updated to 315
  (median 2.5 KB).
- 2.15.24: eleven `algorithms/`, `compiler-runtime/`, `csharp-rules/`, `memory-layout/`, `networking/`,
  `span-simd-concurrency/` and `workflows/` topics corrected from Unity 6.6 loop probes (`List<T>` loop cost
  per IL2CPP build and interface-typed loops, span checks under `Il2CppSetOption` and span indexing per
  backend, span `for` against `foreach`, struct copies in loops, `T[,]`, `GetLength` and jagged rows, scalar
  float accumulators, span search per C++ Compiler Configuration, Mono adding floats in double precision).
  New topics `compiler-runtime/loop-transforms.md` (unswitching, unrolling, accumulators, division and modulo
  per backend; linked from a new L3 Loops row of the optimization ladder) and `networking/float-determinism.md`
  (float facts per backend and NaN canonicalization, split to keep `latency-prediction.md` under the size
  limit). README topic count updated to 317 (median 2.5 KB).
- 2.15.25: nine `compiler-runtime/`, `memory-layout/` and `span-simd-concurrency/` topics corrected from Unity 6.6
  memory-layout probes (a reference overlapped by a value field loads on both backends, IL2CPP object, array
  and string sizes, operator copies of large structs, pointer chasing against struct arrays, index against
  reference links, C# 9 inline storage with `[InlineArray]` failing, array copy, clear and fill APIs per
  backend, power-of-two distances and 4K aliasing, false sharing per case and for statics, `Volatile` and
  `Interlocked` cost per backend). New topics `memory-layout/struct-passing-copies.md` (struct vs class,
  by-value limits and struct copies, split to keep `hotpath-structure.md` under the size limit),
  `memory-layout/layout-verification.md` (verification methods, split from `advanced-allocation.md`) and
  `compiler-runtime/unsafe-read-only-data.md` (writes to read-only data per backend, split from `unsafe.md`).
  README topic count updated to 320 (median 2.6 KB).
- 2.15.26: seven `algorithms/`, `compiler-runtime/`, `csharp-rules/`, `design/`, `memory-layout/` and `unity-api/`
  topics and `rules/unity-csharp-core.md` corrected from Unity 6.6 data-oriented design probes (when merging passes
  pays, virtual call cost per backend, alive and dead lists, layout cost in and out of cache, recompute-all against a
  dirty flag or list by change rate with the dirty flag no longer a hard rule, the one-`int` handle wrapper on Mono,
  `Transform` span methods, `SetGameObjectsActive` not a speed-up). New topic `memory-layout/oop-costs.md` (code
  cache friendliness and the costs of OOP-heavy code, split to keep `data-oriented-pipeline.md` under the size
  limit). README topic count updated to 321 (median 2.6 KB).
- 2.15.27: seven `compiler-runtime/`, `csharp-rules/`, `design/` and `gc-allocation/` topics corrected from Unity 6.6
  C# language probes (which LINQ calls allocate and how much, default interface members running on both backends
  with struct boxing per backend and a per-backend binary mismatch failure, struct functor and interface call costs
  on IL2CPP, sealed classes and array store checks with and without Incremental GC, write barrier cost confirmed
  in Master players, module initializer order in players). New topic `csharp-rules/static-init-players.md` (players
  start with fresh statics, `[AutoStaticsCleanup]` in players, module initializers per backend; split to keep
  `static-reset-no-domain-reload.md` under the size limit). README topic count updated to 322 (median 2.6 KB).
- 2.15.28: four `measurement/` and `zero-gc/` topics corrected from Unity 6.6 measurement probes (IL2CPP Master
  moving a pure computation in front of the start timestamp and hoisting a `NoInlining` call with a constant
  argument, what an unused loop loses per backend, the Burst "Enable Compilation" preference not reaching a Mono
  player build, allocation timing by heap content and incremental mode, `ProfilerUnsafeUtility.Timestamp` in
  release players and Burst jobs, the release Test Runner player route run, `.GC()` kept out of timing tests, and
  `Is.Not.AllocatingGCMemory()` passing falsely in non-development players). New topic
  `measurement/measurement-traps-more.md` (Burst off, `NoOptimization`, timers, code placement and allocation
  timing, split to keep `measurement-traps.md` under the size limit). README topic count updated to 323 (median
  2.6 KB).
- 2.15.29: six `gc-allocation/`, `jobs-burst-dots/`, `measurement/`, `span-simd-concurrency/` and `zero-gc/` topics
  corrected from Unity 6.6 concurrency probes (the `Sleep(1)` fallback of `ReaderWriterLockSlim` and `SpinWait` is one
  timer period, the spin unit per backend and IL2CPP configuration, `ValueTask` and `Awaitable` player timings,
  `BackgroundThreadAsync` and main-thread `Task.Run` heap bytes on Mono and IL2CPP Master with the context copy about
  860 / 780 B, not 670, `Task.Run` against managed jobs, `Sleep(1)` timings with their timer period and machine load).
  New topic `span-simd-concurrency/concurrency-async-costs.md` (Unity costs behind the concurrency and async comments,
  split to keep `concurrency-async.md` under the size limit). README topic count updated to 324 (median 2.6 KB).
- 2.15.30: three `compiler-runtime/`, `networking/` and `span-simd-concurrency/` topics corrected from Unity 6.6
  numeric probes (`Vector3` operators inlined on IL2CPP Master and Release with per-component writes slower there
  and faster on Mono, NaN literals and the kept NaN payload per backend compiler on x64, subnormal floats in
  decaying loops with the snap form per backend, double `"R"` round-trip failure rates and `"G17"`, the float
  digit path per platform). `compiler-runtime/loop-transforms.md` links to the subnormal rule in
  `networking/float-determinism.md`. No file added or renamed.
- 2.15.31: `span-simd-concurrency/simd.md` corrected from Unity 6.6 SIMD probes (`Vector<T>` is a software type on
  Mono and IL2CPP; lane-wise `System.Numerics.Vector4` loops run as SSE on Mono x86-64 but stay scalar and slower than
  `UnityEngine.Vector4` in IL2CPP Master and Release players). New topic `span-simd-concurrency/simd-patterns.md`
  (bitset iteration with a De Bruijn table against `math.tzcnt(ulong)` outside Burst, strict `UTF8Encoding`
  validation and the SWAR ASCII skip, plus the class-library search paragraph split out of `simd.md` to keep it under
  the size limit). README topic count updated to 325 (median 2.6 KB).
- 2.15.32: two topics extended from Unity 6.6 CPU-architecture probes (machine code read, not timed):
  `memory-layout/struct-passing-copies.md` covers struct returns (IL2CPP Windows x64 returns non-inlined structs over
  8 B through a hidden buffer written narrow and read back wide; `ref`/`out` avoids it; the Mono cases), and the
  Route B section of `span-simd-concurrency/simd.md` says Mono and IL2CPP player code is legacy SSE, so SSE/AVX
  transition stalls come from native AVX plug-ins, not managed code. No file added or renamed.
- 2.15.33: three `algorithms/`, `jobs-burst-dots/` and `span-simd-concurrency/` topics corrected from Unity 6.6
  loop, numeric and string probes (byte search per size from 16 B to 64 KB with the `fixed` `ulong*` SWAR loop first
  and `MemoryMarshal.Cast` as the safe fallback with its cost, locating the hit with `math.tzcnt` for correctness,
  Burst direct calls and `FunctionPointer<T>` with a new delegate per `Invoke` read on Mono and IL2CPP, cryptographic
  hash allocations per provider in `algorithms/content-hashing.md`). New topic `compiler-runtime/bit-operations.md`
  (managed `math.lzcnt` and `math.countbits` against hand forms per backend, plus the bitset iteration item, split to
  keep `span-simd-concurrency/simd-patterns.md` under the size limit). README topic count updated to 326 (median
  2.6 KB).
- 2.15.34: five `compiler-runtime/` and `measurement/` topics corrected from Unity 6.6 machine-code and build probes
  (nothing timed): `compiler-runtime/loop-transforms.md` says MSVC unrolls and unswitches il2cpp loops only when the
  body has no bounds or null check left and stores nothing, `compiler-runtime/branch-optimization.md` gains `if`/`else`
  arm order on Mono and IL2CPP, `compiler-runtime/il2cpp-generics-limits.md` the IL2CPP build failure of
  `Unsafe.Unbox<T>` over a generic T, `compiler-runtime/runtime-compatibility.md` the class library per backend, and
  `measurement/native-profilers.md` what `--emit-source-mapping` changes in the build. No file added or renamed.
- 2.15.35: seven topics corrected from Unity 6.6 player probes: `gc-allocation/extension-methods-hot-paths.md` gives
  the struct size from which `in` pays per backend, `zero-gc/allocation-free-events.md` says which event `+=` and
  `-=` allocate and gains `UnityEvent` costs (linked from `design/patterns-state-command.md`),
  `csharp-rules/static-init-players.md` the `[AutoStaticsCleanup]` first-use cost,
  `gc-allocation/gc-modes-heap-behavior.md` field-store barrier costs and why not to test
  `ENABLE_SCRIPTING_GC_WBARRIERS`, and `span-simd-concurrency/string-parsing.md` keeps the first-character prefilter as
  an option for rare first characters. No file added or renamed.
- 2.15.36: five `measurement/` and `zero-gc/` topics corrected from Unity 6.6 profiler and test-player probes:
  `measurement/capture-procedure.md` names `Profiler.CollectLegacyStats` instead of `Profiler.CollectGlobalStats`,
  `measurement/profiler-marker.md` gives marker costs per build kind, metadata-marker costs and the `CreateMarker`
  zero check, `measurement/unity-performance-testing.md` and `zero-gc/ci-allocation-assertions.md` say that test
  players are built with the Checked variant and how to reset it, what `.GC()` and the canary do in release test
  players and that samples are totals, and `zero-gc/allocation-free-events.md` drops an unsourced clause. No file
  added or renamed.
- 2.15.37: three topics corrected from Unity 6.6 player timing and build-size probes:
  `compiler-runtime/loop-transforms.md` gives the hand-unroll gain on unchecked IL2CPP loops (small for `int`, 2-3x
  for `float` with separate accumulators), marks the IL2CPP unswitch figure as bounds-checked and splits the
  accumulator factors by bounds checks, `compiler-runtime/branch-optimization.md` says arm order moved time by at most
  about one cycle per predictable decision, so order arms for readability, and `platforms/mobile-build-size.md` says
  the API Compatibility Level alone does not change size and Managed Stripping Level shrinks only the managed part. No
  file added or renamed.
- 2.15.38: four topics corrected from Unity 6.6 player probes of ZLinq and Profiling Core:
  `packages/profiling-testing.md` warns that Profiling Core 1.0.3's parametric `ProfilerMarker` and `ProfilerCounter<T>`
  constructors crash Instrumented-variant non-development players and how to guard them, `measurement/profiler-marker.md`
  names those constructors and says the package's markers cost the same in Development players (wording tightened to
  fit), `compiler-runtime/il2cpp-generic-virtual-depth.md` adds ZLinq's code size per site and the IL2CPP Master figures,
  and `zero-gc/library-selection-costs.md` gives ZLinq's captured-lambda bytes and states that its speed against
  System.Linq and a loop depends on element type and count (wording tightened to fit). No file added or renamed.
- 2.15.39: eleven topics corrected from Unity 6.6 Editor and player probes: `compiler-runtime/loop-transforms.md`
  gives the hand-unswitch gains on unchecked IL2CPP loops (`bool` and `switch` tests, none for store bodies; wording
  tightened to fit), `measurement/profiler-practice.md` gives Profile Analyzer 1.5.0's depth numbering per capture kind
  and the `.dll!` name filter, `measurement/profiling-cadence.md` replaces UTJ ProfilerReader with a batch-mode
  `ProfilerDriver.LoadProfile` script, `gc-allocation/coroutine-cost-lifetime.md` states the `activeInHierarchy`
  stop condition and that a stopped coroutine does not resume, `csharp-rules/documentation.md` and `xml-doc-tags.md`
  say the XML doc warnings need `-doc`, `csharp-rules/static-reset-no-domain-reload.md`, `write-lifecycle.md`,
  `guides/project-settings-runtime.md` and `authoring/editor-productivity.md` drop the domain-reload default claim
  (check Enter Play Mode Settings), the static-reset topic also says what a field set only in a static constructor
  comes back as, and `csharp-rules/static-init-players.md` adds the Editor's once-per-domain module initializer. No
  file added or renamed.
- 2.15.40: six topics corrected from Unity 6.6 Burst 2.0.0 Editor and player probes: `zero-gc/allocation-free-events.md`
  gives the size from which a struct event by `in` pays per backend (Mono, IL2CPP, Burst),
  `gc-allocation/extension-methods-hot-paths.md` adds the Burst by-value copy cost, `measurement/measurement-traps-more.md`
  adds the Editor's batch fallback after a Burst error and the other per-user Burst preferences,
  `compiler-runtime/branch-optimization.md` says how the Editor and player builds react to the negated-compare error.
  `jobs-burst-dots/burst.md` is split: new topic `jobs-burst-dots/burst-hpc-subset.md` (the constraints list, now with
  `static readonly` arrays, the `static readonly string` player crash, reference-type job fields and the Editor's
  exception handling) and new topic `jobs-burst-dots/burst-build-settings.md` (the Inspector with safety checks and the
  Editor checks-on timings, `Loop.ExpectVectorized`, the player safety-check variable, `OptimizeFor` and Native Debug
  Mode); `burst.md` keeps the overview and direct calls and links both. README topic count updated to 328.
- 2.15.41: ten topics and the core rules corrected from Unity 6.6 Editor probes: `zero-gc/analyzer-severity.md` says
  Microsoft.Unity.Analyzers suppressions show only in the Editor log and IDE and CA rules need their analyzers imported,
  `measurement/project-auditor.md` gives the rules 3.2.0 compile cost, `measurement/measurement-traps.md` names the
  Editor's Debug code optimization and Script Debugging players, `measurement/profiler-practice.md` drops the Profile
  Analyzer version from the depth filter, `compiler-runtime/il2cpp-compile-time.md` gives the size and IL2CPP build
  time at Managed Stripping Level High, `platforms/mobile-build-size.md` adds the UnityLinker failure for Framework-only
  `csc.rsp` references, `zero-gc/library-selection-adoption.md` adds ZLinq's drop-in generator package and scope, and
  the domain-reload lines name the bundled Hub templates (off) and `-createProject` and upgraded projects (reload)
  (`csharp-rules/static-reset-no-domain-reload.md`, `write-lifecycle.md`, `guides/project-settings-runtime.md`,
  `measurement/project-auditor.md`), while `rules/unity-csharp-core.md` drops its version claim. No file added or
  renamed.
- 2.15.42: five topics corrected from Unity 6.6 Burst 2.0.0 player and Editor probes, and one added: new topic
  `span-simd-concurrency/burst-intrinsics.md` (explicit AVX2 gathers, `math.dot` against `dpps`, `cmin` trees and
  `minpos`, byte masks with movemask, the `math.any` guard cost condition, `System.Numerics` in Burst), listed in the
  category INDEX and linked from `span-simd-concurrency/simd.md`, whose `Vector4` advice now says managed code;
  `jobs-burst-dots/burst.md` adds the Editor JIT target, `memory-layout/struct-passing-copies.md` the Burst struct-return
  cost, and `jobs-burst-dots/burst-build-settings.md` and `measurement/unity-performance-testing.md` limit
  `CompileSynchronously` to the Editor. README topic count updated to 329.
- 2.15.43: six topics corrected from Unity 6.6 Burst 2.0.0 player and Editor probes, and two added: new topic
  `span-simd-concurrency/simd-loops.md` takes the Route A section (portable `Vector<T>` example, accumulators, the
  class-library check) of `span-simd-concurrency/simd.md` and adds the loop-tail order, and new topic
  `memory-layout/random-access.md` covers batched independent lookups and `Common.Prefetch` in Burst; both are listed
  in their category INDEX. `jobs-burst-dots/burst-hpc-subset.md` and `memory-layout/aos-to-soa.md` say AoS loops form
  interleaved groups on AVX2 only and run slower than `float3`, `memory-layout/data-oriented-pipeline.md` adds the
  Burst fusion timing, `zero-gc/three-tier-buffers.md` the stack sizes per platform and the Editor's Burst `stackalloc`
  overflow, and `span-simd-concurrency/burst-intrinsics.md` the Burst tail timings. README topic count updated to 331.
- 2.15.44: six topics corrected from Unity 6.6 Burst 2.0.0 player and Editor probes; no file added or renamed.
  `jobs-burst-dots/job-system.md` replaces the unsourced 0.5 ms break-even with the measured job dispatch cost and
  adds batch-size guidance, `memory-layout/random-access.md` adds the prefetch distance and the loop-body condition,
  `jobs-burst-dots/burst-build-settings.md` adds the Editor fallback (one failing Burst job makes the jobs compiled
  with it run managed; check the Editor log), which `measurement/measurement-traps-more.md` links,
  `compiler-runtime/function-pointers-interop.md` adds the Burst `DllImport` part (`SetLastError` ignored,
  `Marshal.GetLastWin32Error` unbindable, vector types by `ref`), and `compiler-runtime/runtime-compatibility.md` the
  function-pointer conditions and the C# 9 features measured in Burst.
- 2.15.45: four topics corrected from Unity 6.6 Mono and IL2CPP Master player probes; no file added or renamed.
  `compiler-runtime/bit-operations.md` adds the managed speed of the `math` bit functions against per-bit loops
  (`reversebits`, `ceilpow2` and `rol`/`ror` added), `compiler-runtime/runtime-compatibility.md` that records and
  `init` with an internal `IsExternalInit` work in Mono and IL2CPP Master players, `measurement/measurement-traps.md`
  that `RuntimeHelpers.PrepareMethod` is no warm-up, and `design/cohesion.md` the `IsExternalInit` condition for
  positional records.
- 2.15.46: five topics corrected from Unity 6.6 Entities 6.6.0 and IL2CPP Master player probes, and one added: new
  topic `jobs-burst-dots/ecs-baking.md` takes the baking and subscenes section of `jobs-burst-dots/ecs-systems.md`
  and is listed in the jobs-burst-dots INDEX. `compiler-runtime/il2cpp-compile-time.md` drops "speeds loading" for
  High stripping (no measurable start-up gain, batch mode and windowed), `jobs-burst-dots/ecs-systems.md` adds the
  in-place relabel of whole-query tag changes with measured costs and that `ScheduleParallel` parallelism stops at
  the number of matching chunks, `jobs-burst-dots/ecs-chunk-design.md` the entity-state cost by flip rate and the
  `ComponentLookup` cost per read, `jobs-burst-dots/ecs-dots.md` the deprecated managed components and the
  `UnityObjectRef.Value` cost per read, and `gc-allocation/unity-api-allocations.md` that a `TransformAccessArray`
  job was not faster for flat root Transforms. README topic count updated to 332.
- 2.15.47: seven topics corrected from Unity 6.6 BenchmarkDotNet player probes and source reads, and one added: new
  topic `measurement/benchmarkdotnet-results.md` takes the result-reading discipline of `measurement/benchmarkdotnet.md`
  and is listed in the measurement INDEX. `measurement/benchmarkdotnet.md` scopes BenchmarkDotNet to CoreCLR and
  Unity's Mono (standalone, or a Mono player with workarounds, not advised; no IL2CPP or Burst run, 0.15.8 measured and
  0.16.0-preview.2 read from its IL), marks `MemoryDiagnoser` opt-in and the power-plan switch of the default job;
  the results topic corrects the Error/StdDev test, `Consume`, the version-dependent overhead default and the
  disassembly signs. `measurement/unity-performance-testing.md`, `measurement/perf-regression-guardrails.md`,
  `compiler-runtime/optimization-ladder.md`, `compiler-runtime/inlining.md`, `memory-layout/layout-verification.md`
  and `zero-gc/library-adoption.md` state the same limits. README topic count updated to 333.
- 2.15.48: four topics corrected from Unity 6.6 Burst 2.0.0 probes (Windows x64 Mono players and Burst Inspector
  compiles for x64 and Arm targets); no file added or renamed. `span-simd-concurrency/simd.md` adds the Burst
  `burst_abort` caution for `IsXxxSupported` ladders written inside a loop, with the fix (test outside the loop, one
  loop per tier, a test on every tier, a plain C# last tier, search every shipped target's Inspector output, ARM64
  included) and the loop-shape condition for AoS vectorization; `span-simd-concurrency/burst-intrinsics.md` points
  its byte-mask ladder to that fix; `jobs-burst-dots/burst-hpc-subset.md` and `memory-layout/aos-to-soa.md` state
  when plain `float` AoS fields vectorize and beat `float3` and when they do not.
- 2.15.49: `span-simd-concurrency/simd.md` split by topic: Route B (.NET intrinsics, Burst `IsXxxSupported`
  guards and ladders, `burst_abort`, SSE/AVX transitions) moves to the new topic `span-simd-concurrency/simd-intrinsics.md`,
  which now limits "not available under IL2CPP/Mono" to .NET intrinsics, names Burst's intrinsic sets and the BC1200
  guard in helper methods, and adds that the `burst_abort` crash also hit a default-target player on an AVX2 CPU;
  `simd.md` states the lane counts per Unity route. The Test Framework build-modifier recipe of
  `measurement/unity-performance-testing.md` moves to the new topic `measurement/release-test-players.md`, which adds
  that the post-build cleanup must exit the Editor on the next update (an immediate exit left the Checked variant saved
  in the project). `jobs-burst-dots/burst-hpc-subset.md` corrects the `static readonly string` read (access violation in
  release players, `NullReferenceException` in the Editor); `jobs-burst-dots/burst.md` notes that the ARMV9A crypto
  error also shows in the Burst Inspector. README topic count updated to 335.
- 2.15.50: open verified fixes for `knowledge/compiler-runtime/`, with three splits. `branch-optimization.md` keeps
  branchless code and predictable branches (bit-mask overflow precondition, min/max/clamp NaN and signed-zero rules
  per target, the sort cost condition) and moves hot/cold separation and arm order to the new topic
  `compiler-runtime/branch-layout.md`, which adds Burst `Hint` effects and predictor sizes per core;
  `runtime-compatibility.md` moves its class-library and Burst paragraphs to the new topic
  `compiler-runtime/unity66-baseline.md` (C# 9 baseline, missing APIs) and corrects the xLua, `Span`, SIMD intrinsics,
  dynamic codegen and generic-instantiation cells and pins the matrix to Unity 6.6; the `Vector3` operator figures
  move from `inlining.md` to the new topic `compiler-runtime/vector3-operators.md`, and `inlining.md` adds the native
  call floor and Burst's inline attributes. The small lookup table item moves from `il2cpp-check-stripping.md` to
  `bit-operations.md`; `il2cpp-check-stripping.md` adds the NDK clang reach and the division default.
  `bounds-check-elimination.md`, `devirtualization.md`, `function-pointers.md`, `il2cpp-compile-time.md` and
  `optimization-ladder.md` add their backend splits and conditions (Mono and MSVC/clang bounds checks, IL2CPP
  specialization limits, stackalloc zeroing and a self-declared `SkipLocalsInit`, `in` copies, LTO per target, SoA
  and lane figures); the ladder's unsourced L0, L1, L3 and L5 gains become conditions without figures. README topic
  count updated to 338.
- 2.15.51: open verified fixes for `knowledge/memory-layout/`, with four splits. `aos-to-soa.md` adds hybrid AoSoA
  blocks, the GC scan of reference columns and the access-pattern condition of the SoA gain; its "when it applies"
  and hot/cold paragraphs move to the new topic `memory-layout/soa-when-it-pays.md`, which adds the hot/cold timings.
  `cost-model.md` drops the unsourced cache-latency figures, replaces the CoreCLR pointer bump with Unity's bdwgc
  allocation path and adds the mark-phase and 32-bit conditions; its heap-region list moves to the new topic
  `memory-layout/heap-regions.md`, which marks the LOH and POH as CoreCLR only and adds Unity's large-object, pool
  and unmapping limits. The statics paragraph of `false-sharing.md` moves to the new topic
  `memory-layout/false-sharing-statics.md`; `false-sharing.md` adds when padding pays, stride against alignment and
  Burst's register accumulation. The copy, clear and fill bullets of `advanced-allocation.md` move to the new topic
  `memory-layout/copy-clear-fill.md`; `advanced-allocation.md` adds the stack bounds, the `stackalloc` scope and the
  missing `CollectionsMarshal`. `hotpath-structure.md`, `layout-verification.md`, `oop-costs.md` and
  `struct-layout.md` add their conditions and backend splits (exception regions per backend, Unity allocation tests
  and counters, code size against inlining, declaration-order padding, marshalled `bool` and `Marshal.SizeOf`).
  README topic count updated to 342.
- 2.15.52: open verified fixes for `knowledge/gc-allocation/` and `knowledge/zero-gc/`, with four splits.
  `boxing.md` corrects the C# 9 concatenation and enum-key lines, the interface conversion and the unconstrained
  `Equals(T)` fix, and adds default struct equality costs, `Dictionary` struct keys and generic-to-interface casts.
  `pooling.md` adds `defaultCapacity`, the `using` return condition, array clearing, the `maxSize` scope, the
  Editor-only double-release check and main-thread-only pools. `linq-iterators.md` and
  `managed-allocation-checklist.md` add more struct enumerators, `params` with `Array.Empty<T>()` and allocation
  analyzers; its GCHandle bullet moves to the new topic `gc-allocation/gchandle-weak-lookups.md`.
  `gc-modes-heap-behavior.md` names `GarbageCollector.CollectIncremental`; its incremental-cost bullet moves to the
  new topic `gc-allocation/incremental-gc-costs.md`. `ci-allocation-assertions.md` replaces the
  `GC.GetAllocatedBytesForCurrentThread` and `Measure.Scope` templates and conditions the collection-count check;
  its validity bullets move to the new topic `zero-gc/ci-allocation-validity.md`. The README claims of
  `library-selection-more.md` give way to measured costs in `library-selection-more-costs.md` and the new topic
  `zero-gc/library-selection-more-io-costs.md`. `library-selection-costs.md`, `three-tier-buffers.md`,
  `library-adoption.md`, `pr-checklist.md` and `serialization-packets.md` add ArrayPool, UniTask, `stackalloc`
  scope, AOT-heuristic, method-group and JSON conditions. README topic count updated to 346.
- 2.15.53: open verified fixes for `knowledge/measurement/`, `knowledge/span-simd-concurrency/`,
  `knowledge/platforms/`, `knowledge/csharp-rules/` and `knowledge/lighting/`, with six new topics.
  `concurrency-async.md` moves lock behavior to the new topic `span-simd-concurrency/concurrency-locks.md` and
  memory ordering with the `Volatile`/`Interlocked` costs to `span-simd-concurrency/concurrency-memory-model.md`,
  and conditions `Parallel.For` and the thread count. `string-parsing.md` moves float text to the new topic
  `span-simd-concurrency/float-text.md` (inexact parsers, `Utf8Formatter` float allocations) and conditions
  interpolated string handlers and `string.Intern`. `simd.md` adds IL2CPP C++-compiler vectorization and links the
  new topic `span-simd-concurrency/burst-autovec.md` (Burst auto-vectorization and select-store conditions);
  `simd-loops.md` and `span-family.md` add `Vector512`, horizontal steps, CoreCLR-only `CollectionsMarshal` and
  ref struct limits. `profiler-marker.md` adds recorder conditions and moves `Timestamp` to the new topic
  `measurement/profiler-timestamp.md`; `profiler-practice.md` moves the Profile Analyzer section to the new topic
  `measurement/profile-analyzer.md`; `perf-regression-guardrails.md` and `unity-performance-testing.md` add
  interval comparisons, a numeric-equivalence step, warm-up and marker conditions. `mobile.md`,
  `cameras-lights-shadows.md` drop unsourced figures; `android-runtime.md`, `mobile-build-size.md` and
  `write-unity-api.md` add big.LITTLE, `CS0006` and IL2CPP class-init conditions. Also: `unity66-baseline.md`
  gains the .NET Standard 2.1, polyfill and `EntityId` player facts, `struct-layout.md` the Pack alignment
  warning, `serialization-packets.md` a recommended pooled-`byte[]` default with resident buffers, and the
  `zero-gc/INDEX.md` and `measurement/INDEX.md` budgets rise to 3072 B in `scripts/validate-skills.cjs`. README topic
  count 352, median 2.75 KB.
- 2.15.54: open verified fixes for `knowledge/algorithms/` and `knowledge/jobs-burst-dots/`, with six new topics.
  `collection-internals.md` corrects `StringBuilder` growth, `GetValueRefOrNullRef` and `Channel<T>` for Unity 6.6,
  conditions the ring buffer and moves iteration costs to the new topic `algorithms/collection-iteration.md`.
  `data-structure-costs.md` adds priority queues, slot-pool holes and weighted random picks (scan or branch-free
  Fenwick tree); `data-structure-selection.md`, `space-discipline.md`, `cache-friendly-layout.md` and both
  anti-pattern tables add the missing conditions. `burst.md` replaces the 10-100x rule of thumb with what the gain
  depends on, adds the safety-check menu and float modes, and moves targets to the new topic
  `jobs-burst-dots/burst-targets.md` (default AOT targets, Arm levels, Editor JIT target, ARMV9A crypto, Neon FP16
  vector intrinsics that fail with BC0102 in Burst 2.0.0, intrinsic rules). `burst-hpc-subset.md` moves math and
  random numbers to the new topic `jobs-burst-dots/burst-math.md` (why `math` wins only in Burst,
  `Unity.Mathematics.Random` pitfalls) and adds `decimal` and `char`. New topic `jobs-burst-dots/burst-aliasing.md`:
  overlap checks, non-inlined helpers and the static-caller `noalias` bug. `job-system.md` conditions leak reports,
  fixes `dependsOn`, names `[NativeDisableParallelForRestriction]` and moves batch size and completion to the new
  topic `jobs-burst-dots/job-scheduling.md` (`ScheduleBatchedJobs`). `ecs-chunk-design.md` adds the
  10,000-entity figures, `ecs-dots.md` names Entities 6.6.0. Also: `string-parsing.md` words the `string.Intern`
  cost, and `unity-performance-testing.md` adds that `WarmupCount` without `MeasurementCount` throws and moves
  allocation checks to the new topic `measurement/test-allocation-checks.md`. README topic count 358.
- 2.15.55: `job-system.md` conditions the `IJobParallelForTransform` line: `Schedule` runs transforms sharing a root
  on one thread, `ScheduleReadOnly` skips sorting and filtering (check `isValid`), and every `TransformAccess`
  property is a native call (use the combined `Get/SetPositionAndRotation`); no file added or renamed.
- 2.15.56: Apple silicon conditions from Apple's CPU optimization guide: `false-sharing.md` adds that the L1
  data cache fills 64-byte lines (keep data one thread uses together in one 64-byte line), `job-scheduling.md`
  keeps many more batches than workers on asymmetric cores, and `data-oriented-pipeline.md` notes that Apple
  speeds up reference chasing, not index walks (untimed); no file added or renamed.
- 2.15.57: the core rules (`rules/unity-csharp-core.md`) correct `foreach` over `Transform` (an enumerator
  allocation, not boxing) and `<br/>` (every doc line but the last), and add the C# 9 condition for method-group
  conversions, no `stackalloc` in loops, pools returned only once nothing else holds the buffer, `Camera.main`
  refreshed on scene loads or camera swaps, the `in` size per backend and 3D-only NonAlloc physics; its budget
  rises to 3,750 B. `patterns-architecture.md` replaces the ECS threshold "thousands+" with work per entity and
  target platform. New topic `memory-layout/struct-returns.md`
  takes the struct-return bullet of `struct-passing-copies.md` and adds that Apple ARM64 forwards narrow stores
  to a wider load (cost not measured).
- 2.15.58: `simd-loops.md` conditions the `Vector<T>` width comment to CoreCLR (Unity: 16 bytes, no
  `ReadOnlySpan<T>` constructor); `float-text.md` adds that Unity's `"R"` is not shortest; `burst.md` adds that
  float mode belongs to the entry point and what `FloatPrecision.Low` changes; `float-determinism.md` adds
  float-to-integer casts and FMA per backend; `cost-model.md` adds a native allocation row (mimalloc 3.3,
  C# allocator timings); `managed-allocation-checklist.md` adds `new T()` and finalizer costs;
  `memory-leak-snapshots.md` adds `WeakReference` leak tests, undisposed timers and finalization delay;
  `concurrency-async-costs.md` adds `ConcurrentDictionary` and timer costs; `concurrency-memory-model.md`
  adds that Burst `Interlocked` on ARMV8A_AARCH64 is not a full fence; `write-algorithms.md` adds exception
  cost per backend; `library-adoption.md` adds stripping for generic-heavy plugin DLLs; the core rules name
  `is null`/`is not null` in the liveness rule. New topics `measurement/measurement-traps-gc.md` (GC in the
  Editor, heap counters, incremental collection counts) and `span-simd-concurrency/division-cost.md`
  (x86 and Apple divide tables, reciprocal estimates). The `csharp-rules/INDEX.md` budget rises from 2560 to
  3072 B in `scripts/validate-skills.cjs` (decided by the project owner) so its write-algorithms entry can name
  exception cost.
- 2.15.59: new topic `jobs-burst-dots/vectorization-diagnostics.md` (how to see why a loop did not vectorize:
  Burst block labels and loop metadata, the partial `--dump=IRPassAnalysis` remarks, clang remarks through
  `--compiler-flags` and at link time under ThinLTO, MSVC `/Qvec-report:2` without `/GL`), linked from the
  jobs-burst-dots index and `burst-autovec.md`. `bounds-check-elimination.md` adds Android IL2CPP store loops
  in Release and Master. `design/patterns-architecture.md` splits: the dirty flag moves to the new topic
  `design/patterns-dirty-flag.md` (linked from the design index and `complexity-discipline.md`), and the ECS
  line adds the data entities fit badly (hierarchies, vertices, complex relations); the design index wording
  is shortened to fit the new entry.
- 2.15.60: `rules/unity-csharp-core.md` names `params` arguments as an allocation for any element type, not
  only `params object[]`, and that `stackalloc` buffers are zeroed on each call unless `[SkipLocalsInit]`; its
  budget rises from 3750 to 3800 B in `scripts/validate-skills.cjs` (decided by the project owner).
  `csharp-rules/write-zero-alloc-strings-closures-buffers.md` adds the `stackalloc`
  zeroing cost per backend and `[SkipLocalsInit]`. `gc-allocation/incremental-gc-costs.md` adds that
  Incremental GC shortens the collection frame for live finalizable objects and `WeakReference`s but does
  not slice their walk and runs more cycles. `string-parsing.md` says `ISpanParsable<T>` does not exist in
  Unity 6.6; `memory-leak-snapshots.md` uses the Memory Profiler 1.2.0 label Shortest Path To Root;
  `finding-validation.md` adds that a same-value `SetActive` still makes an internal call;
  `antipatterns-a7-a12.md` adds that `uint` costs no time against `ulong` on x64 (ARM64 not measured).
- 2.15.61: `rules/unity-csharp-core.md` adds two conditions to its complexity rule: for small N a linear scan
  can beat hashing (measure on the target), and hoisting covers fields, statics, lengths, `ref`/pointer reads
  and accumulators; its budget rises from 3800 to 3900 B in `scripts/validate-skills.cjs` (decided by the
  project owner). `workflows/allocation-inventory.md` and `gc-allocation/enumerator-boxing-coverage.md` tie
  method-group delegate allocation to Unity 6.6's C# 9 (C# 11's method-group caching does not apply).

## Twenty-third follow-up: Burst compiler bug warnings

- 2.15.2: `knowledge/jobs-burst-dots/burst.md` warns that Neon crypto intrinsics
  fail to compile for the experimental ARMV9A target in Burst 2.0.0 (Unity 6.6).
- 2.15.3: `knowledge/compiler-runtime/branch-optimization.md` warns that a negated
  comparison inside a larger expression stops Burst 2.0.0 (Unity 6.6), with the workaround.

## Twenty-second follow-up: package-first development

- Helper promotion (project PR, package PR, swap PR, `// promote:` markers) is
  replaced by package-first development: Claude decides before writing, and new
  project-agnostic code goes straight into the shared package, edited as a git
  submodule (`Packages/<package>`, or a `file:` dependency when the package
  repository is a whole Unity project). See `knowledge/design/reuse-and-extensions.md`.
- New setting `promotion.mode` (`disabled`, `local`, `contributor`, `maintainer`)
  in `unity-perf.json` and plugin option `promotion_mode`. `promotion.enabled`
  still works: `true` maps to `contributor`, `false` to `disabled`.
- The session-start hook reports the submodule state (not installed, not a
  submodule, uncommitted, ahead of or behind upstream `main`).
- 2.15.1: `maintainer` enables auto-merge only when the package repository's `main` has a required status check;
  otherwise the user merges.
- Existing `// promote:` markers in projects can stay or be removed; nothing reads them.

## Twenty-first follow-up: documentation in every language

- New topic `knowledge/design/documentation-all-languages.md`: every language is
  documented to the C# standard, in its own doc comment format (JSDoc, docstrings,
  Doxygen, comment-based help and so on).
- New `PostToolUse` hook `hooks/doc-review.cjs` reminds Claude of it after edits to
  non-C# source files.
- The plugin's own JavaScript (hooks, validator, helper index and its tests) is now
  documented that way; no code changed.

## Twentieth follow-up: namespaces mirror folders

- C# namespaces now mirror the folder path under the assembly root (was: "may
  mirror"). A package may opt out to one namespace per assembly if its own docs
  say so. See `knowledge/design/casing.md`.

## Nineteenth follow-up: packages added after a yes

- Rules, hooks, the package catalog and the README said "suggest, never add" for
  packages and plugins. They now say: suggest it in one line with why, and add it
  only after the user says yes. Same for installing the promotion package.

## Eighteenth follow-up: private members in the helper index

- **Index:** `find_helper` now also indexes private and protected members (and
  members of private types), marked `private` in each entry and in the results,
  so "where is X handled" finds the private method that does it. Index format
  version 2: existing `Library/UnityPerfIndex/index.json` files are rebuilt once.
- **`include_private`** (default `true`): pass `false` to search only code that
  can be called from elsewhere, e.g. for a helper to reuse.
- **Duplicate warning:** also compares new methods with private ones, so copied
  private logic is flagged as a shared-helper candidate.

## Seventeenth follow-up: `find_helper` for every code search

- **`SessionStart` hook** and the **`find_helper` description** now tell Claude to
  search C# code with `find_helper` first, before grep, whenever it looks for
  code (where something is handled, what an API offers), not only before writing
  a helper. The helper rule itself is unchanged.

## Sixteenth follow-up: helper search and promotion without asking

- **`SessionStart` hook** (`hooks/session-start.cjs`): in a Unity project it adds
  one line before any code is written: search with `find_helper` before writing a
  helper. When promotion is on and its package is not installed, Claude suggests
  installing it (never installs it). Silent outside a Unity project.
- **`alwaysLoad`** on the `find_helper` server, so the tool is in Claude's tool list
  from the start instead of behind tool search.
- **User-wide promotion defaults:** plugin options `promotion_enabled`,
  `promotion_package`, `promotion_repo` (`userConfig`, per user). A project's
  `unity-perf.json` overrides them field by field. Codex has no plugin options:
  there only the file turns promotion on.
- **Rule text:** the core rule names `find_helper`; the reuse topic adds the shell
  command for Codex.
- **Checks:** the validator covers the session-start messages, the install
  suggestion and the option/file merge.

## Fifteenth follow-up: helper index and `find_helper`

- **`find_helper` MCP server:** `dist/helper-index.cjs` (built with esbuild from
  `tools/helper-index/src/`, next to the tree-sitter WASM runtime and C# grammar)
  indexes public and internal members of `Assets/`, `Packages/` and
  `Library/PackageCache/` into `Library/UnityPerfIndex/index.json` and ranks them
  with BM25 over name, signature and `<summary>`. No embeddings: BM25 first,
  embeddings only if measured recall is poor. Declared under `mcpServers` in
  `.claude-plugin/plugin.json`; not declared for Codex (no documented plugin-folder
  variable for MCP commands), where the same search runs as a shell command.
- **Duplicate warning:** the `.cs` hook updates the edited file's entries and
  names added methods that closely match an existing one (BM25 score at least 0.6
  of the method's own; near-copies measured 0.60-0.71, unrelated methods up to 0.44).
- **Rule text:** search with `find_helper`, confirm with LSP hover, then read the
  file; without the tool, grep the three scope folders.
- **Checks:** Node tests with a C# fixture project; CI rebuilds the bundle, fails
  on a stale `dist/`, runs the tests; the validator checks the hook's duplicate
  warning and the server path in the manifest.

## Fourteenth follow-up: helper search order and opt-in promotion

- **Search before you write** now gives an order: the project's own code, the
  installed packages (including a configured shared helper package), then the
  engine and BCL API; a helper search tool is used first when available.
- **Project-agnostic helpers and promotion:** new [DEFAULT] rules in
  [reuse and extension methods](knowledge/coding/reuse.md). Only a
  project whose `unity-perf.json` sets `promotion.enabled` promotes new
  project-agnostic helpers to its shared package (project PR, package PR, swap
  PR); promotion is off by default.
- **`unity-perf.json`:** new per-project settings file at the project root,
  read (never written) by `hooks/project-config.cjs`; the `.cs` hook names the
  package only when promotion is on. Validator tests: no file, promotion off,
  invalid JSON, package named, missing package flagged, read-only reader.
- The extension-method hot-path rules moved unchanged to
  [their own topic](knowledge/coding/garbage.md#extension-methods-and-helpers-that-hot-code-calls) to keep
  the reuse topic within its size budget.

## Thirteenth follow-up: audit fixes

Template link, catalog line checks, validator temp cleanup, skill cross-links,
narrower `rider`/`dots` triggers, old routing evaluation files removed. The top
index budget rises from 2560 to 3072 B (decided by the project owner): it grows
with every category; category indexes stay at 2560 B and split when full, the
core rules stay at 3584 B.

## Twelfth follow-up: Unity package catalog and project overrides

- **New optional category `packages`:** 167 Unity built-in modules and registry
  packages in 15 group files, one line each with the owner-provided docs link,
  plus [replacements](knowledge/packages/replacements.md) the docs state
  (Input System, UnityWebRequest, Addressables for builds, OpenXR: Meta, Tracked
  Pose Driver, URP Pixel Perfect, Multiplayer Play Mode, Adaptive Performance).
  Five broken docs links were replaced with links from the owner.
- **New-feature hint:** a request to add or build a system, feature, tool or
  similar gets one line pointing to the catalog, once per session. Catalog groups
  also have area words. Core rules gain one [DEFAULT] line.
- **Project overrides:** `templates/package-overrides.md`, copied by the user to
  `.unity-perf/package-overrides.md`. `hooks/package-overrides.cjs` only reads
  it; the routing hooks name matching overrides with their docs link, or ask for
  a missing link. Areas list their packages so an override shows where it
  applies. Validator tests: catalog hint, override named, missing link flagged,
  no file no output, and no hook writes the file.

## Eleventh follow-up: more Cysharp libraries

All 50 Cysharp repositories checked for libraries that can replace a Unity or
C# default. New topic `zero-gc/library-selection-more.md` (linked from the
selection table): MessagePipe, ObservableCollections, ZLogger, MasterMemory,
Ulid, NativeCompressions, StructureOfArraysGenerator, NativeMemoryArray,
Utf8StreamReader, YetAnotherHttpHandler and UnitGenerator, each with what it
replaces, the README's own gain and its Unity setup limits. One routing area
opens it for requests about events buses, logging, master data, IDs,
compression, line reading or HTTP/2. Not added: archived repositories,
editor/build/CLI/test tools, server-only and non-Unity libraries.

## Tenth follow-up: Unity 6 manual sections and more guides

Rules from the Unity 6.6 manual (render pipelines, graphics performance and
profiling, lighting, visual effects, physics, scripting, audio, animation, 2D,
UI Toolkit, XR, platform-specific, multiplayer) and a gap check of the Unity
e-books used before. Only rules the plugin did not have were added, each topic
with a `Sources:` line, then checked against those sources by a second pass.

- **New categories:** `lighting`, `vfx`, `physics`, `audio`, and the optional
  `2d`. Their existing topics moved out of `rendering-engine` so each index stays
  within its budget; no rule wording changed.
- **New topics:** LOD, GPU Resident Drawer conditions, draw-call method choice,
  URP settings checklist, Tile-Only/VRS/depth fetch, mesh compression and async
  upload, render bottleneck causes (rendering-engine); GI systems and lightmap
  formats, shadow/probe/BiRP light cost (lighting); particle jobs and VFX
  settings, decals/lines/trails (vfx); Rigidbody modes, physics stepping,
  collider choice (physics); Audio Profiler and memory (audio); 2D Renderer and
  atlases, tilemap and material tips (2d); clip compression, skinned character
  budget (animation); event function cost, time delta (unity-api); coroutines,
  GC modes, allocation checklist (gc-allocation); IL2CPP generics (compiler-
  runtime); static reset without domain reload (csharp-rules); FrameTimingManager,
  rendering and GPU profiling tools (measurement); UI Toolkit hiding, pooling and
  atlas (ui); multiplayer by game type (networking); XR URP settings, foveation,
  multiview and shaders, Android runtime, mobile build size, Web memory and
  assets (platforms); bake backends (authoring).
- **Routing:** the area table in `hooks/authoring-areas.cjs` also names
  performance topics (paths relative to `knowledge/`), with new areas for
  physics, audio, LOD, batching, URP settings, GPU profiling, UI Toolkit,
  multiplayer, Android, iOS, Web and XR. The `.cs` hook names lighting,
  coroutines and Time, static state and IL2CPP generics as areas.
  `scripts/validate-skills.cjs` tests a sound request and a game "quest" that
  must not open XR topics.
- **E-book PDFs:** the nine e-books too large to fetch (DOTS, advanced VFX,
  Meta XR, mixed reality, URP, URP shader cookbook, mobile/XR/web and
  console/PC performance, C# style guide) were downloaded and read in full. New
  topics: Meta VR Glasses, visionOS PolySpatial, XR hands and eyes (platforms;
  XR and 2D how-to moved there and to `2d` from `authoring`); baked occlusion
  culling, Render Graph principles, URP assets and quality levels, overdraw and
  draw order, geometry density, Shader Graph compile log (rendering-engine);
  VFX data assets and Custom HLSL, compute particles and baked vertex animation
  (vfx); VFX Graph techniques, ray-march and noise shaders (authoring); job
  rules and scaling, DOTS ecosystem (jobs-burst-dots); data-oriented pipeline
  (memory-layout); formatting and declarations, namespaces and events
  (csharp-rules); clean-code habits (design). Cited by page.
- **Corrected (decided by the project owner):** `MaterialPropertyBlock` only in
  Built-in RP or for explicit instancing (URP/HDRP: Material Variants); 0 B per
  frame stays, the blanket `yield` ban goes; reset only statics that hold
  session state (domain reload off by default on Play in 6.6); keep
  incremental GC unless profiling proves otherwise; IL2CPP runtime generics run
  shared fallback code and reference-type sharing has no inherent slowdown;
  material GPU Instancing checkbox off in URP/HDRP; Opaque Downsampling 4x
  Bilinear by default; UI Toolkit hiding methods told apart; sample-rate
  settings only for PCM/ADPCM; fixed step for `Physics.Simulate`; kinematic
  Rigidbody for often-moved colliders; `maximumDeltaTime` default 0.3333 s;
  Reuse Collision Callbacks kept on; Auto Sync Transforms deprecated;
  `CookForFasterSimulation` kept on; foveation via OpenXR; GPU occlusion uses
  current and previous depth; FrameTimingManager limits; VRS hardware list;
  no fixed count for entity-synced GameObjects. Kept: GPU Resident Drawer's
  50% figure (as a benchmark), Animator culling, Forward for low-end mobile,
  Forward+ or Deferred+ (version-gated). 10 reworded lines recorded in
  `evals/content-preservation.json`.

## Ninth follow-up: authoring topics and on-demand guides

How-to for content and editor work, from the same Unity e-books, opened only
for the area a task touches.

- **New category:** `authoring` (31 topics): animation import, Animator,
  Animation Rigging and Timeline, Cinemachine and Recorder; Shader Graph,
  shader recipes, water and refraction, URP Renderer Features, decals and
  materials; lighting setup, probes and Rendering Layers, post-processing,
  camera stacking; Particle System, VFX Graph and VFX from gameplay; 2D art,
  tilemaps, 2D animation and lights; XR setup and interaction; level design
  process and tools, NPC navigation, Input System, game feel; editor tooling,
  editor windows and gizmos, editor productivity, debugging and testing,
  asset pipeline and prefabs, Build Profiles. Each topic links the performance
  topics that apply to its area.
- **New on-demand category:** `guides` (6 guides): Unity with Git (setup and
  daily workflow), project settings checklist (Player and runtime), choosing
  netcode, script templates. Never opened automatically.
- **New skill:** `unity-authoring`.
- **Routing:** `hooks/prompt-route.cjs` (`UserPromptSubmit`) matches area words
  in a request; `hooks/asset-route.cjs` (`PostToolUse`) matches edited Unity
  asset types (`.anim`, `.controller`, `.shadergraph`, `.vfx`, `.inputactions`
  and others). Both read `hooks/authoring-areas.cjs`, name only the area's one
  or two topic files, announce each area once per session and stay silent
  otherwise. `scripts/validate-skills.cjs` tests both hooks and checks that
  every routed file exists.
- **Index:** the top index was shortened to stay within 2560 B; no rule
  wording changed.
- **Worth checking in review:** some details come from general Unity knowledge
  rather than the e-books: a few ProjectSettings key names, the UnityYAMLMerge
  driver line, and some Cinemachine 3, XRI 3 and render graph APIs.

## Eighth follow-up: more Unity guides

Rules from twelve more Unity e-books (URP, HDRP, shaders and VFX, VFX Graph,
2D, XR, animation, multiplayer networking, DOTS, C# style guide, modular
ScriptableObject architecture, productivity), the Unity 6 UI Toolkit guide and
the project-configuration article.

- **New category:** `networking` (authority and validation, tick rate,
  bandwidth and interest management, interpolation and prediction, network
  testing; an [NGO] page for Netcode for GameObjects).
- **New topics:** URP settings, lighting and lightmaps, post-processing,
  instancing and GPU-driven rendering, particles and VFX Graph, 2D rendering
  (rendering-engine); UI Toolkit custom controls, styling, text and
  localization (ui); ScriptableObject runtime rules and patterns (design); ECS
  systems (jobs-burst-dots); NavMesh (unity-api); 2D animation (animation).
- **Corrected (decided by the project owner):** no fixed anti-aliasing cost
  ranking; Enable Instancing has no effect only where the SRP Batcher takes
  priority; Forward stays the low-end mobile starting point (Forward+ culls on
  the CPU, Deferred adds G-buffer cost); static batching and GPU Resident
  Drawer conflict per geometry, not per project; lightmap atlas size is a
  trade-off; event names in the documentation example follow the naming rule;
  DOTS adoption weighs more than entity count. Also: Bloom cost depends on the
  platform, Burst accepts most `Mathf`, UI Toolkit converter registration is
  sourced, binding update triggers are explicit. 9 reworded lines recorded in
  `evals/content-preservation.json`.
- **Routing:** the hook and the code-standards skill add networking, VFX and
  2D to the areas whose category opens only when the code touches them.

## Seventh follow-up: Unity e-books and context routing

Rules from four Unity 6 e-books (mobile/XR/web and console/PC performance, the
profiling guide, design patterns and SOLID), Unity's architecture articles and
the UI Toolkit manual, each checked against the source page.

- **New categories:** `animation` (culling, rigs, curves, rebinding) and the
  optional `platforms` (mobile, XR, web, console, PC; opened only for the
  platforms a project targets).
- **New topics:** ScriptableObjects, state and command patterns, reuse and
  extension methods (design); UI Toolkit and its data binding (ui); scenes and
  object lifetime, serialization, code hygiene (unity-api); physics colliders
  and 2D, textures and meshes, audio, cameras/lights/shadows (rendering-engine);
  deep profiling, profiler practice, memory budgets, profiling cadence, Project
  Auditor (measurement).
- **Corrected:** GPU-bound needs the render thread's present markers too; deep
  profiling distorts proportions; Autoconnect Profiler is optional (up to 10 s
  startup); mobile budget is 65% of the frame; incremental GC costs up to ~1 ms
  per frame; Mesh Compression saves disk only; a static collider may move
  without a Rigidbody. `evals/content-preservation.json` records the 11
  reworded lines.
- **Reuse rule** ([HARD RULE] in the core rules): search for an existing
  helper first; logic needed twice, or clearly general, becomes a shared helper
  or extension method.
- **Context routing:** the hook and the code-standards skill tell Claude to
  open only the category for the area the code touches (ScriptableObjects,
  serialization, scenes, UI, animation, physics, rendering, assets, a target
  platform). The hook's first message grew to about 1.9 KB; the core-rules
  budget is now 3.5 KB (file 3 KB).
- **Kept on purpose:** the SOLID e-book's singletons, `?.` on Unity objects and
  `Find*` lookups contradict this plugin's hard rules and were not adopted.

## Sixth follow-up: rules from a project

Two general Unity rules, first written for a game project using this plugin:

- **Static reset without domain reload** ([HARD RULE], `write-lifecycle.md`
  and the core rules): with Enter Play Mode Options and domain reload off,
  every static is reset in a `SubsystemRegistration` method.
- **Thin MonoBehaviours** ([DEFAULT], `patterns-architecture.md`): game rules in
  plain C#, components only wire Unity objects, input and networking to them.
- **One job per component** ([DEFAULT], `patterns-architecture.md`): split an
  entity into small components (movement, jump, pickup), not one controller.

## Fifth follow-up: audit fixes

- **Tencent ecosystem removed.** The optional `tencent-ecosystem` category
  (UPA, PerfDog/WeTest, Bugly/CrashSight field practice) was deleted in this
  fork, with the four links to it. One line that only pointed there is listed
  as dropped in `evals/content-preservation.json`; `other-languages` stays.
- **Old names resolved.** About 110 references in 55 topic files still named
  pre-split files ("see engine-rendering.md §5", `references/guardrails.md`,
  "this file"). Each now links the topic that holds that text, so
  `knowledge/old-names.md` is no longer needed and was removed. A few whole-file
  citations of the old `csharp-hotpath.md` now point at the gc-allocation index,
  because that file's content is spread over several categories.
- **Contradictions fixed.** These rules had copies that disagreed:
  - hash table vs linear scan: one cutoff now, hash above ~16 items, linear
    scan at ~8 or fewer, measure in between;
  - enum dictionary keys box only on legacy Mono (the hard rule said always);
  - `GCMode = Disabled` only in the L3 commitment tier;
  - performance reports have three sections, and every coverage dimension of
    the review maps into one of them (the report file said "three dimensions",
    the review method defines seven);
  - the `SkipLocalsInit` example uses a 512 B `stackalloc`, the tier cap
    stated everywhere else (it used 4096 B).
- **Duplicates.** Short copies of a rule (in `csharp-rules` and other summary
  topics) now link the full topic. They were not removed: the third follow-up
  found that merging different depths makes every route load more.
- **Content preservation.** Lines changed above were reworded on purpose, so
  `evals/content-preservation.json` now records the hash of the new wording
  (125 lines). No line was dropped.
- **Validator and CI.** The hook check uses a relative plugin root, so a clone
  path with a space no longer fails. The validator also checks that name,
  version and description match across the manifests. A GitHub Actions
  workflow runs it on every pull request and push to `main`.

## Fourth follow-up: topic files and a two-level index

Each reference file bundled 5–15 topics, so a narrow question loaded 5–16 KB.
The 37 reference files are now split into 134 topic files (median 1.3 KB, the
largest 3.2 KB) plus 13 workflow files, under one knowledge tree shared by the
three skills.

- **Two-level index.** `knowledge/INDEX.md` lists 13 categories and 2 optional
  ones, one line each. Each `knowledge/<category>/INDEX.md` lists its topics as
  title + a few words. `SKILL.md` files now only say which index or workflow to
  open (2–3 KB each, descriptions unchanged).
- **Core write rules.** `rules/unity-csharp-core.md` (2.4 KB, `paths:
  ["**/*.cs"]`) condenses the C#/Unity hard rules from `unity-write-rules.md`.
  The full wording lives in the `csharp-rules` topics.
- **Workflows.** Each workflow has one file that lists its steps, linked
  directly from `SKILL.md`: `perf-review`, `diagnosis`, `device-acceptance`,
  `zero-gc-plan`, `code-review`, `define-standards`. The steps are the old
  `SKILL.md` workflow steps; the files they open (review method, finding
  validation, reporting, allocation inventory and so on) are unchanged text.
- **Optional categories.** `other-languages` (the Go, C++, Java, Lua and
  cross-language sections, Lua naming) and `tencent-ecosystem` (the Tencent
  playbook and WeTest/Bugly field-operations files) are separate folders. See
  the README's Optional content section for removing them.
- **Hook.** It now points to `rules/unity-csharp-core.md` and the knowledge
  index instead of loading `code-standards`. The full message (941 B, was
  949 B) goes out on the first `.cs` edit of a session, later edits get a
  245 B reminder, tracked with a marker file per session in the system temp
  folder.
- **Unchanged:** plugin name, marketplace, install commands and the three skill
  names and descriptions.

### Breaking changes

- `skills/*/references/` no longer exists. Projects that copied
  `unity-write-rules.md` into `.claude/rules/` should replace it with
  `rules/unity-csharp-core.md` (shorter; the hook and topics carry the rest).
- Moved text still cites old file names and section numbers ("see
  engine-rendering.md", "cohesion §3"). `knowledge/old-names.md` maps every
  old file and cited section to its new folder or topic.

### Content preservation

The split moved whole lines; no rule text was reworded. Topic files that start
mid-section got a heading, and continued tables repeat their header row.
`evals/content-preservation.json` records a hash of every non-blank line of the
37 reference files at commit `6ceee6d` (navigation blocks excluded, link
targets ignored because they were rewritten to the new paths), and
`scripts/validate-skills.cjs` checks each one still exists in the docs. Nine
navigation-only lines were dropped and are listed in that file: the
`sibling-routing.md` list (now the last paragraph of the code-standards
`SKILL.md`) and the "Go deeper only when the task needs it" pointers of
`unity-write-rules.md` (now the indexes). The old `SKILL.md` routing text was
rewritten for the new layout; its rules (references are binding, conceptual
answers are not findings, the topics are a floor and not a ceiling,
other-language rules only on request) are kept in the new `SKILL.md` files.

The validator also checks that every topic is listed in its category index,
every category in the top index, the size budgets (top and category indexes
≤2.5 KB, topics ≤3.5 KB, core rules ≤3.5 KB, `SKILL.md` ≤4 KB), local links,
and the hook's output.

### Loaded sizes

Bytes of skill text an agent reads along the documented route for each task,
computed from the files (not measured agent runs). Before: the route through
`SKILL.md` and the reference files at commit `6ceee6d`. After: `SKILL.md`, the
indexes and the topics or workflow files named.

| Task | Before | After |
|---|---|---|
| Explain "a closure allocates in Update" | 17.3 KB (SKILL + csharp-hotpath) | 6.5 KB (SKILL + 2 indexes + 1 topic) |
| Explain foreach over Transform children | 17.8 KB (SKILL + allocation-inventory) | 8.4 KB (SKILL + 2 indexes + 2 topics) |
| C# constant naming question | 13.9 KB | 9.8 KB |
| UI question ("counter text causes rebuilds") | 14.0 KB | 9.0 KB |
| Diagnose UI stutter | 18.0 KB (SKILL + core-rules + diagnosis + ui-ugui-tmp) | 13.8 KB (SKILL + diagnosis workflow + 3 measurement topics + 2 indexes + 2 UI topics) |
| Write a new MonoBehaviour (first edit) | 15.8 KB (hook + SKILL + unity-write-rules) | 3.3 KB (hook + core rules) |
| Each later `.cs` edit in the session | 0.9 KB (hook) | 0.25 KB (hook) |
| Code review on design and standards | 37.5 KB | 26.9 KB |
| Performance review of project code | 35.9 KB | 33.6 KB |
| Zero-GC engineering plan | 46.7 KB | 41.1 KB |

Workflows shrink least: their procedure files are needed whole once a workflow
applies. The code review drops the Go, C++, Java and Lua rules it used to load
with `language-hard-rules.md`.

The routing evaluation of that time (since removed) described the earlier
structure; routing was not re-run for this change.

## Third follow-up: write-time rules

- New `code-standards/references/unity-write-rules.md` collects every C#/Unity
  hard rule needed while writing code (including the algorithm, space-budget,
  dependency and naming hard rules). For Unity C# writing tasks it replaces
  `core-rules.md` + `language-hard-rules.md`, which also carry review-only rules
  and four other languages. It has `paths: ["**/*.cs"]` frontmatter so it can be
  copied into a project's `.claude/rules/` and load for every `.cs` file.
- The code-standards description now triggers on writing or editing Unity C#.
- zero-GC guardrails: allocation tests must prove the measured path ran
  (per-branch counters plus a canary allocation).
- Tried and reverted: word targets for small-target reports. They cut report
  length by about a third but saved almost no tokens, and graders found lost
  details and one new factual error.
- Not changed: `csharp-hotpath.md`, `allocation-inventory.md` and
  `zero-alloc-patterns.md` cover different depths (point fixes, review method,
  architecture patterns), so merging them would make every route load more.

Write test (a wave spawner script, graded on 14 correctness and performance
checks, single runs):

| Version | Skill files read | Tokens | Checks passed |
|---|---|---|---|
| Before (core-rules + language-hard-rules + 4 references) | 7 | 118.3k | 13/14 |
| Write rules, final wording | 2 | 97.3k | 13/14 |

Intermediate versions scored 12/14: the first rulebook missed the space-budget
and lifecycle hard rules, and a pool-sizing sentence that mixed up warm-up count
and cap caused recurring Instantiate/Destroy churn. Both are fixed in the final wording.

## Second follow-up: deduplication and leaner workflow loads

- The pseudo-optimization checks now live in one file,
  `unity-performance/references/finding-validation.md`, shared with
  csharp-zero-gc (its own copy was removed; independent-review links to it).
- `exploration.md`, `coverage-dimensions.md` and `coverage-inventory.md` were
  merged into `unity-performance/references/review-method.md`.
- `runtime-ladder.md` is no longer read up front for every review; it is read
  before runtime-dependent recommendations or when choosing an optimization layer.
- The three `section-map.md` files and `reference-catalog.md` were removed.
  Cross-references now link files by name; the catalog's "when to read" notes
  moved into the unity-performance routing table.
- Some prohibitions in workflow references were reworded to give the reason.
  The three hash-checked technical references were not touched.
- Each description now states its boundary with the sibling skills.

Measured with four test prompts, each run once per version on its own subagent
(Claude Opus 5.5), using two small Unity fixtures. Every run passed all its graded
checks in both versions.

| Test | Skill files read (before → after) | Tokens (before → after) |
|---|---|---|
| Transform enumeration explanation | 2 → 2 | 65.6k → 65.7k |
| Inventory UI review | 14 → 11 | 115.6k → 116.2k |
| Combat zero-GC plan | 11 → 10 | 131.2k → 124.5k |
| Constant naming question | 2 → 2 | 66.6k → 65.8k |

Single runs only, so differences of a few thousand tokens are within run-to-run
noise. Most of each run's tokens are the agent's own reasoning and output, not
skill text.

## Follow-up: routing and validation

The counts below describe the initial migration, before the follow-up. Current
entry points add explicit routes for conceptual questions, diagnosis and project
work. Full reviews and engineering plans retain their original requirements.
Every reference now has a direct link from its skill entry point. The three
technical references over 100 lines have navigation-only contents lists; their
original content is verified by removing those lists and comparing SHA-256 hashes.
The other original technical references remain unchanged.

Run `node scripts/validate-skills.cjs` for repeatable structural checks.
No percentage here represents measured end-to-end token savings.

## Initial migration

The original technical rules, examples and review requirements are preserved. Entry points now route by workflow stage and topic; numbered sections have moved to references with a section map. Markdown link paths were adjusted for their new locations.

- unity-performance: 5426 → 489 entry-point words; 12 original sections retained; 12 technical references unchanged.
- csharp-zero-gc: 4309 → 341 entry-point words; 7 original sections retained; 3 technical references unchanged.
- code-standards: 3528 → 385 entry-point words; 6 original sections retained; 5 technical references unchanged.

Validation: every original numbered section was compared with its destination after adjusting relative links; existing technical reference contents were checked by SHA-256. These are structural and content-preservation checks, not a runtime evaluation of skill triggering or measured token savings.

Guide: https://resources.anthropic.com/hubfs/The-Complete-Guide-to-Building-Skill-for-Claude.pdf
