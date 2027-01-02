# What changed, and what to do after an update

From 2.27.0 on. Nothing older asks anything of you today; the
[full list up to 3.13.1](https://github.com/MomSesImSpcl/Unity-Handbook/blob/v3.13.1/MIGRATION.md) is kept with that version.

## Sixty-fifth follow-up: long samples are tested files now

3.15.0. No page moved and no heading changed. The save format is the same: files that the old sample wrote still load.

- The code of nine pages is in `templates/` with tests: saving (`save-data.md`, `save-objects.md`, `save-slots.md`), `springs.md`, `shake-hitstop.md`,
  `ugui-variable-lists.md`, `grid-paths.md`, `crowds.md`, `ai-planning.md`. The pages keep the rules, the numbers and how to use it.
- If you copied the samples before, these faults are worth taking over:
  - **Saving**: a damaged save could become the backup while a virus scanner or cloud client had the file open, and a save failed at once when Windows
    refused the access for a moment. Both are tried again now. A title that is too long is cut instead of stopping the save.
  - `GameTime`: slow motion with scale 0 set the fixed time step to almost 0.
  - `VariableList`: it jumped when several rows above the view got their real height in one frame and when rows were inserted during a glide,
    kept old heights after a new width, and threw in `SetHeight` before the panel was ever open.
- **If you replace your copy**: `AutoSave` asks for the format version as `protected override int Version => 3;` instead of a constant in the file. Everything
  stored in your scenes, prefabs and the registry keeps its value.

## Sixty-fourth follow-up: hooks only in Unity projects

3.14.0. Nothing to do for you: no page moved and no setting changed.

- The hooks after a request or an edit are silent when neither the session nor the edited file is in a Unity project. Before, a
  website project was told to look at Unity packages, and a web server's C# got the Unity rules.
- Agents that Claude starts get a short pointer to the core rules, the table "While you write C#", `search_knowledge` and
  `find_helper`. Before, they got nothing. Their first edit brings the full message, whatever the main conversation was told.
- This file begins at 2.27.0. What was measured about the search line is in [research](research/search-line.md).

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
