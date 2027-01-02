# Unity Handbook

> Based on [tianzhiying/Unity-perf](https://github.com/tianzhiying/Unity-perf) (MIT).

A Claude Code and Codex plugin for **Unity / C# game development**: performance
optimization, zero-GC engineering, code standards and review, content and editor
how-to, finding your way in an existing project, and a catalog of Unity packages.
The folder [`utilities/`](utilities/README.md) holds a Unity package with ready-made
helpers, which you install on its own.

Up to 2.28.0 it was called Unity-Performance (`unity-perf`): [what to change](MIGRATION.md).

It works for any target: PC, console, mobile, web and XR. Rules that only apply
to one platform are tagged and live in their own topics, so a PC project never
loads mobile budgets and a mobile project gets thermal throttling, IL2CPP
constraints and memory budgets on low-end hardware.

**Unity version:** the rules describe Unity 6000.7 (Unity 6.7, C# 9.0), named in
`plugin.config.json` under `unity`; v2.16.0 is the last release for Unity 6.6.
The target moves to a newer Unity version only after its rules are rechecked
against the sources in `research/sources.md`, by the owner's decision, not
automatically with each Unity release. At session start
the plugin gives Claude a one-line project profile: the project's Unity version,
the scripting backend set per platform, whether Burst and Entities are installed,
and a warning when the project is on a Unity version the rules do not target.

## Changes from the original

- **C# rules grouped by what you write.** At session start Claude gets a table
  "You write X, read Y": one page for a loop, one for a new class, one for things
  that spawn, and so on. The page holds the rules most code of that kind needs and
  names detail pages with the case each is for. Measurements that only prove a rule
  stand apart in `numbers/`. See [Layout](#layout).
- **Everything else behind a two-level index.** Rendering, shaders, effects,
  platforms and packages: Claude reads a short top index, opens one category index,
  then only the matching topics. More than 700 topic files in all.
- **Automatic write-time checks.** The core rulebook is in context from the start, and a `PostToolUse` hook has Claude check every `.cs` edit
  against it. Without a hook, Claude loaded `code-standards`
  on few C# tasks (see [Code-standards hook](#code-standards-hook-claude-code)).
- **Hot code written fast from the start.** For per-frame code, the rules and
  the pages have Claude work through the optimization ladder while writing
  (algorithm, allocation, data layout, compiler, Burst/SIMD) and apply every
  layer that fits, suggesting packages or plugins that would help and adding one only after you say yes. Profiling, a
  `unity-performance` pass and a `csharp-zero-gc` plan stay on request; Claude
  only suggests them.
- **Write-time core rules.** `rules/unity-csharp-core.md` condenses the C#/Unity
  hard rules needed while writing code; the full wording lives in `knowledge/coding/`.
- **Workflows on request only.** Full reviews, zero-GC plans, diagnosis and
  device acceptance live in `knowledge/workflows/` and load only when that
  workflow is asked for. All technical rules are preserved and checked by
  `scripts/validate-skills.cjs`.
- **Documentation rules.** Every C# type and member gets XML docs in one
  consistent style (`<see cref>` for every reference, `<br/>`, `<i>`, `<b>`),
  overrides only when they change behavior, and Claude re-checks affected docs
  after every change.
- **Stricter zero-GC tests.** Allocation tests must prove the measured code ran.
- **Content and editor how-to, by area.** `knowledge/authoring/` covers
  animation, Timeline, Cinemachine, shaders, lighting, post-processing, VFX,
  2D, XR, level design, NPC navigation, Input System, editor tools,
  the asset pipeline and Build Profiles. Hooks have Claude search the topics
  with each request in a Unity project, and open the area an edited asset
  touches (see [Authoring hooks](#authoring-hooks-claude-code)).
- **Work in an existing project.** `knowledge/project-guide/` covers how to find your way,
  what a change can break (also prefabs, saves, other programs), old code, a project map and
  handing work over. A project that names its map gets it at every session start, with the
  lines whose paths no longer exist (see [Project settings](#project-settings-optional)).
- **Game feel without asking for it.** A request for a jump, a hit, a shop
  button or an effect also leads to `knowledge/game-feel/`: what the player must
  notice, how strong, and when adding nothing is right (see
  [Game feel](#game-feel)).
- **On-demand guides.** `knowledge/guides/` (Unity with Git, project settings
  checklist, choosing netcode, script templates) opens only when asked for.
- **Package catalog and project overrides.** `knowledge/packages/` lists every
  Unity package with its docs, so Claude checks for one before writing a new
  system; a project can name its own replacements (see
  [Package overrides](#package-overrides-optional)).

What changed per version: [MIGRATION.md](MIGRATION.md).

Shader creation for Unity 6.7 is separate from the GPU and performance rules:
[recipes by effect name](knowledge/shader-recipes/INDEX.md) (materials, nature, toon, magic,
sprites, cards, UI, full screen), the [techniques](knowledge/shader-techniques/INDEX.md) they
combine, and [foundations](knowledge/shader-authoring/INDEX.md) with start values for a good
look and a render, look, fix routine. Ask in everyday words ("make the lake look cartoony with
foam at the shore"); Claude searches for the matching recipe. [Copy-ready shaders and scripts](templates/shaders/)
cover URP lit, unlit, toon, sprite, particle, Canvas UI and full screen. What was checked in Unity
and what was not: [research notes](research/shader-authoring/README.md).

## Skills

| Skill | Triggers on | What it does |
| :---- | :---------- | :----------- |
| `unity-performance` | stutter, frame drops, low FPS, overheating, GC allocation, memory leaks, DrawCalls, overdraw, slow loading, build size, profiling, crash rates — or just "optimize X" | Sets non-negotiable acceptance targets, then walks profiling → diagnosis → fix → verification. Topics cover profiling, engine/rendering, UGUI + TMP, memory & GC internals, C# hot paths, Span/SIMD, Jobs/Burst/DOTS, IL2CPP tricks, benchmarking, baseline anti-patterns, and on-device acceptance plus live-ops triage. |
| `csharp-zero-gc` | "make X zero-GC", zero allocation, GC spikes, per-frame allocation budgets, object pooling, GC regression guards | Produces an *engineering plan*, not a one-off fix: commitment tiers, acceptance criteria, a zero-alloc pattern library, library selection, and Analyzer + CI guardrails so the result survives six months of commits. |
| `unity-authoring` | creating content or editor tooling: animations and the Animator, Timeline, Cinemachine, shaders, materials, decals, lighting, post-processing, VFX, 2D, XR, level design, ProBuilder, Terrain, NavMesh, Input System, game feel, custom Inspectors and editor windows, Presets, Build Profiles; or one of the on-demand guides | Opens only the authoring topic for the area the task touches, plus the performance topics it links. The guides (Git setup, project settings review, netcode choice, script templates) open only on request. |
| `project-guide` | finding something or its owner in an unfamiliar or large project; what a rename, move, delete or replaced system would break; migrating old code in steps; a project map; handover or resuming; an architecture audit | Opens one page of `knowledge/project-guide/` for the situation. Reads the project's map first if it has one, and creates documents only after you say yes. |
| `game-protection` | only an explicit request for protection: audit theft risks, compare obfuscators or DRM, secure a confidential demo or playtest, plan an IP strategy, switch protection methods on or off | Opt-in. Threat model, audit, options with trade-offs, and a switch per protection method. All off by default; see [Game protection](#game-protection-optional). |
| `code-standards` | writing or editing any Unity C# script, coding standards, "write it to spec", cohesion & coupling, design pattern selection, naming conventions, design-dimension code review | Writing Unity C# applies the core write rules (`rules/unity-csharp-core.md`) so code is fast and allocation-free from the start. Can also define standards or run a multi-perspective review protocol. Primary language is C#/Unity; an optional category carries Go, C++, Java and Lua rules. |

## Layout

```
skills/<skill>/SKILL.md          when to use the skill, which index or workflow to open (2–3 KB)
rules/unity-csharp-core.md       core C# write rules, in every Unity session and for every .cs edit
knowledge/INDEX.md               top index: one line per category
knowledge/<category>/INDEX.md    one line per topic: title + a few words
knowledge/<category>/<topic>.md  one technique or rule (half of them under 3.5 KB)
knowledge/coding/INDEX.md        table "You write X, read Y"; Claude gets it at the start of every session in a Unity project
knowledge/coding/                C# rules grouped by what you write; an entry page per activity links its detail pages
knowledge/project-guide/         work in an existing project: find your way, change safely, project map, handover
numbers/                         measurements behind the rules, linked from them, not searched
knowledge/workflows/             review, diagnosis, acceptance and plan procedures
knowledge/authoring/             content and editor how-to, opened by area
knowledge/game-feel/             what the player does, sees, hears and feels: which feedback, how strong, when none
knowledge/game-feel-recipes/     about 50 interactions from jump to reward, each calm, standard and strong
knowledge/particle-authoring/    Unity 6.7 modules, art, assets, generation, troubleshooting
knowledge/particle-techniques/   composable VFX building blocks
knowledge/particle-recipes/      25 effect families with labeled starting configurations
knowledge/lighting-recipes/      light for places, hours, weather, 2D; lamp values; light and shadow faults
knowledge/post-processing-recipes/    looks and screen effects with values
knowledge/post-processing-authoring/  from a wish to values, set-up, own effects, faults
knowledge/shader-authoring/      build shaders for any look: setup, templates, look values, render checks
knowledge/shader-techniques/     building blocks: noise, masks, distortion, lighting models
knowledge/shader-recipes/        50 effects by everyday name
knowledge/guides/                step-by-step project guides, on request only
knowledge/packages/              Unity package catalog: one line per package with its docs, by group
optional/game-protection/        opt-in: protect a game against copying and leaks; not searched; the session start
                                 reads only the switches a project turned on
AGENTS.md                        how to extend this repository (projects that use the plugin never load it)
templates/package-overrides.md   template for a project's own package choices
templates/project-docs/          project map, system page, decision, handover
templates/shaders/               copy-ready URP shaders and ShaderPreview.cs, which renders a shader to pictures
templates/EffectCapture.cs       Editor script that renders a particle prefab at several times into one picture
templates/FeelCapture.cs         saves consecutive frames around a moment in Play mode as one picture, with frame times
templates/PostLook.cs            Editor script that builds a look as a Volume Profile and takes a picture of it
templates/LightLook.cs           Editor script that lights a scene in a few lines, with before and after picture
templates/LightMotion.cs         flicker, pulse, flash, rotation and curves for lights
templates/DayNight.cs            clock for sun, moon, sky colors, fog, street lamps
templates/PostEffect*            own screen effect to copy: shader, Volume component, renderer feature
templates/CachedLampShadows.*    shadows of lamps that never move, drawn once: component and shader
templates/SoundPlayer.cs         sounds from cue assets (SoundCue.cs) with a voice pool; Music.cs, MusicPart.cs: music in step
templates/UprightSprite.cs       2D character as an upright card in a 3D scene, with shadow; shader in shaders/
templates/PlantField.cs          plants in a side view that bend and swing back; PlantStrip.cs, shader in shaders/
templates/RequestGuard.cs        limits how often a player may ask for something, for servers and hosts; RequestTests.cs: tests for your own requests
templates/ModLoader.cs           data mods: finds, checks and orders them, switches off broken ones, starts without mods after a crash
templates/SaveFile.cs            save file with checksum and backup that survives a crash; AutoSave.cs writes it on a worker; SaveTests.cs
templates/SaveParts.cs           several systems and the objects of a scene in one save: SavedWorld.cs, SavedObject.cs, SaveRegistry.cs, SaveBuildCheck.cs
templates/SlotInfo.cs            title, date and picture for the menu with the save slots; SlotPicture.cs takes the picture
templates/SpringStep.cs          exact spring for recoil, buttons and squash, the same at every frame rate
templates/CameraShake.cs         camera shake that several sources feed; GameTime.cs: hit stop, slow motion and pause in one place
templates/VariableList.cs        uGUI list with rows of different height: chat, feed, wheels, with jump, glide and snap
templates/GridMap.cs             grid of cells to walk on; GridSearch.cs: A* and movement range without garbage
templates/Horde.cs               flow field and thousands of units that push each other and stop at the goal
templates/Planner.cs             plans sequences of actions (GOAP) as a table that agents read without a search
utilities/                       Unity package com.momsesimspcl.utilities in its own small Unity project
dist/helper-index.cjs            find_helper MCP server and helper index (built from tools/helper-index/)
```

Five skills share one knowledge tree; the sixth, `game-protection`, is opt-in
and does not use it. Claude opens the top index, the
one category index that matches, then only the matching topics. Workflows
(full performance review, symptom diagnosis, device acceptance, zero-GC plan,
code review, defining standards) load only when the task calls for one; once
one applies, its review, validation and acceptance steps stay mandatory. The
pseudo-optimization checks live in one file
(`knowledge/workflows/finding-validation.md`) shared by unity-performance and
csharp-zero-gc.

The map from old to new page paths: [MIGRATION.md](MIGRATION.md).

### Game feel

"Implement a double jump" or "add a purchase confirmation" says nothing about
feedback, yet the player judges it. A core rule and a row in the table that every
Unity session starts with lead such work to the [game feel pages](knowledge/game-feel/INDEX.md)
and to [recipes](knowledge/game-feel-recipes/INDEX.md) for whole interactions. After an
edit, the `.cs` hook names the page for what the code does (a hit, a drag, a time
scale), each page once per session; code that no player notices stays quiet.
Unasked, Claude builds only the basic response with what the project has and names
further ideas in one line. Every value is marked as a start value, an engine fact or
measured with players. What was tested, and what only a person can judge:
[research](research/game-feel/README.md).

### Particle and VFX creation (Unity 6.7)

Start with the matching [effect recipe](knowledge/particle-recipes/INDEX.md),
then open only its linked [techniques](knowledge/particle-techniques/INDEX.md)
and [authoring details](knowledge/particle-authoring/INDEX.md). The library
covers Shuriken modules, VFX Graph 17.7, art direction, textures/materials/meshes,
runtime and Editor generation, pooling, quality tiers and symptom-based fixes.
Recipes label suggested settings and assumptions; they are not universal
production presets. Existing performance rules remain authoritative.

Ask in everyday words ("make it snow", "the explosion looks flat"); Claude
searches for the pages it needs. Effects are
checked by eye with [EffectCapture.cs](templates/EffectCapture.cs), which renders a
prefab at several times. What was tested: [coverage](research/particles/coverage.md).

### Looks and screen effects

For "make it look moodier", "the colours are washed out" or "the screen should go
red when I am hit" there are [recipes](knowledge/post-processing-recipes/INDEX.md)
and [creation pages](knowledge/post-processing-authoring/INDEX.md). A recipe
gives light, fog and colour values that are visible, one own trait, and what to
change if the picture is too much of something. [PostLook.cs](templates/PostLook.cs)
builds a look and takes a picture, so the agent looks at the result and corrects
it. Own effects start from the tested files `templates/PostEffect*`. What was
rendered: [coverage](research/post-processing-authoring/coverage.md).

### Lighting a scene

For "light this tavern", "make it a moonlit forest" or "my shadows look wrong" there
are [lighting recipes](knowledge/lighting-recipes/INDEX.md): places, hours, weather,
firelight, night cities, 2D moods, each with a code block whose values were rendered
and looked at. One page gives the formula for how bright a lamp must be at which
distance. [LightLook.cs](templates/LightLook.cs) sets the lights and saves a before and
an after picture; [LightMotion.cs](templates/LightMotion.cs) and
[DayNight.cs](templates/DayNight.cs) move light while the game runs. What was
rendered and what was not: [research](research/lighting-recipes/README.md).

### Slow lights and shadows

"My frame rate drops when I add torches" or "the shadows get blocky" opens the
[first steps](knowledge/lighting/lighting-profiling.md): what you see, which
setting to change, how much it saved in a test and what it does to the picture.
The rule is one setting, then measure, then code. The figures come from one
desktop PC (GTX 1080 Ti); phones were not measured:
[measurements](research/lighting-shadow-performance/measurements.md).

### Optional content

Sixteen categories serve only some projects or tasks: `2d`, `platforms` (open
only for the platforms a project targets), `other-languages` (Go, C++, Java,
Lua rules, cross-language protocol contracts), `shaders` (HLSL, ShaderLab,
compute and GPU execution), `post-processing` (cost of full-screen effects),
`post-processing-recipes` and `post-processing-authoring` (creating looks and
screen effects), `lighting-recipes` (lighting scenes),
`shader-authoring`, `shader-techniques` and `shader-recipes` (creating shaders),
`particle-authoring`, `particle-techniques` and `particle-recipes` (creating visual
effects with particles), `authoring` and `packages`.
Installed as-is each costs only its line in `knowledge/INDEX.md`; Claude opens
it only when a task is about it. The `tencent-ecosystem` category (UPA, PerfDog/WeTest, Bugly/CrashSight
field practice) was removed in this fork. To remove an optional category, delete its folder and run
`node scripts/validate-skills.cjs`: it skips the content checks for deleted
optional folders and lists the remaining links to them (in `knowledge/INDEX.md`,
the code-standards `SKILL.md` and two workflow files) for you to remove. Two folders need more:
`hooks/authoring-areas.cjs` names pages of `2d`, and the validator does not run without `packages`, so keep that one.

## Install

```bash
/plugin marketplace add MomSesImSpcl/Unity-Handbook
/plugin install unity-handbook@unity-handbook
```

Then start a new session (or run `/reload-plugins`). The core rules are there in every
Unity project; `code-standards` with the longer rules loads only when Claude finds it useful. `unity-performance`, `csharp-zero-gc`,
`unity-authoring` and `project-guide` load when your request matches them (stutter, FPS,
zero-GC, content or editor work, an unfamiliar project and so on), `game-protection` only when you ask
for protection. To call one explicitly:

```
/unity-handbook:unity-performance
/unity-handbook:csharp-zero-gc
/unity-handbook:code-standards
/unity-handbook:unity-authoring
/unity-handbook:project-guide
/unity-handbook:game-protection
```

### Core rules without the plugin (optional)

With the plugin installed, the session-start hook already gives Claude the core rules
and the table of pages in every Unity project; you need no copy. For a project whose
people work without the plugin, copy the rules into the project's rules folder. Their
`paths: ["**/*.cs"]` frontmatter makes Claude Code load them automatically for
`.cs` files, and only then:

```bash
mkdir -p .claude/rules && cp <plugin>/rules/unity-csharp-core.md .claude/rules/
```

If you copied `unity-write-rules.md` from an earlier version, replace it with
this file: the old path no longer exists.

The copy doesn't update with the plugin; copy it again after upgrading. Its links lead into the plugin's
`knowledge/` folder and do not work in the copy: read those pages on GitHub.

### Package overrides (optional)

If your project replaces a Unity package with its own choice (another input
library instead of the Input System, an Inspector library instead of custom
Inspectors), tell the plugin once per
project:

```bash
mkdir -p .unity-handbook && cp <plugin>/templates/package-overrides.md .unity-handbook/
```

Then add one row per replacement with your own docs link, and commit the file.
Claude reads it before suggesting or using a Unity package; the project's choice
always wins. Plugin updates never touch this copy, and Claude never edits it
unless you ask. How the hooks use it: [Package catalog and project
overrides](#package-catalog-and-project-overrides).

### Game protection (optional)

Help with protecting your own game, its code, art and unreleased content against copying, repackaging and AI-assisted
cloning. Each method has its own switch in the project's `unity-handbook.json`, and all are off by default:

```json
{
  "protection": {
    "build": true,
    "code": { "il2cpp": true, "obfuscation": false }
  }
}
```

A method that is on is applied by the agent in the work it fits, without asking again. `true` on a category switches on all
its methods; what is missing is off. Ask the agent to switch a method on, or edit the file; it counts from the next session on.

| Category | Methods |
| :--- | :--- |
| `build` | `leaveOutUnreleased`, `contentCheck`, `cleanRelease`, `separateDemo` |
| `code` | `il2cpp`, `stripping`, `obfuscation` |
| `content` | `signedDownloads`, `signedManifest`, `encryptedBundles`, `encryptedPreload` |
| `server` | `serverLogic` |
| `ownership` | `codeSigning`, `steamDrm`, `ownershipCheck`, `platformIntegrity`, `commercialDrm` |
| `leaks` | `testerMarks` |
| `studio` | `secretsAndAccess`, `agentLimits` |

What each one does, costs and conflicts with: [switches](optional/game-protection/switches.md). For an audit, a plan or a
comparison of products, ask for it or call `/unity-handbook:game-protection`; that needs no switch and changes nothing. The agent
never buys anything, creates accounts or accepts terms.

In Codex, which runs no hooks of this plugin, also add this line to the project's `AGENTS.md`: "Protection switches are on in
unity-handbook.json: before changing code, assets, build or release settings, read them with the game-protection skill."

To remove the module, delete `optional/game-protection/`, `skills/game-protection/`,
`research/game-protection/`, `hooks/session-protection.cjs` with its entry in `hooks/hooks.json`,
`scripts/validate-game-protection.cjs` with the line that runs it in `.github/workflows/validate.yml`, and what this
README and `AGENTS.md` say about it. What is documented, measured, only claimed by a vendor or open:
[research](research/game-protection/README.md).

### Project settings (optional)

**Your defaults for every project (Claude Code):** the plugin has four options,
set when you enable it and stored under `pluginConfigs` in your user `settings.json`:
*Package-first mode*, *Package-first* (legacy on/off), *Shared package* and
*Shared package repository*. They are stored per user, so every Unity project you
open uses them without a file in the project. Other people who install the plugin
keep their own options (mode `disabled` by default).

Settings for one project live in `unity-handbook.json` at the project root
(the folder that holds `Assets/`). Commit it; each field it sets overrides your
plugin options (for example `"mode": "disabled"` turns it off in one project).
Without file and options every setting keeps its default. Codex has no plugin
options, so there only this file turns it on. A project that still has the old
`unity-perf.json` keeps working: it is read while the new file is missing. The file
holds three settings, `protection` (see [Game protection](#game-protection-optional)),
the project map and package-first development:

```json
{
  "map": "Docs/project-map.md",
  "promotion": {
    "mode": "maintainer",
    "package": "com.momsesimspcl.utilities",
    "repo": "MomSesImSpcl/Unity-Handbook"
  }
}
```

- `map`: the path of the [project map](knowledge/project-guide/project-map.md), one page that says
  where each feature is and who owns its state. The session-start hook names it, also after a long
  conversation was shortened, together with the lines whose paths no longer exist. Without a map it adds
  nothing, except in a project with 500 scripts or more: there Claude suggests one.
- `promotion.mode` (default `disabled`): where new project-agnostic code goes
  (no types from the project's own assemblies, no project rules). With any other
  mode, Claude decides before writing and puts it straight into the shared package,
  edited in its git submodule: at `Packages/<package>` when the package is at the
  repository root, else anywhere (for example `External/<repo>`) with a `file:`
  dependency in `Packages/manifest.json`, which Unity uses in place. The project
  then commits the updated submodule.
  - `disabled`: use the package, never change it.
  - `local`: commit on a branch in the submodule; no upstream PR.
  - `maintainer`: one upstream PR per helper group; run the package tests and enable
    auto-merge, so the PR merges once its required checks pass. Needs a
    repository ruleset on `main` with a required status check (the package's
    test job); without one, auto-merge would merge untested, so Claude leaves
    the merge to you. Claude never changes the repository rules or required checks.

  The mode `contributor` is gone and counts as `local`, as does the legacy
  `promotion.enabled: true`; `false` means `disabled`; `mode` wins when both are set. The full rule:
  [reuse and extension methods](knowledge/coding/reuse.md).
- `promotion.package` and `promotion.repo`: the package name and its Git
  repository. Use your own; if either is missing, Claude asks instead of guessing.

The hooks read the options and this file (they never write it) and name the
package only when the mode is not `disabled`. At session start the hook checks
the submodule: not installed, installed but not a submodule, uncommitted
changes, or commits ahead of or behind upstream `main`. It has Claude suggest
the fix in one line (adding or converting the submodule only after you say yes).

### Utilities package (optional)

[`utilities/`](utilities/README.md) is a small Unity project with the package
`com.momsesimspcl.utilities`: extension methods, data types, components and editor helpers
in the style of these rules. The plugin does not need it. Install it in the Package Manager
with *Add package from git URL*:

```
https://github.com/MomSesImSpcl/Unity-Handbook.git?path=/utilities/Packages/com.momsesimspcl.utilities
```

Only the owner and collaborators add to it. It has its own version and releases
(`utilities-vX.Y.Z`), apart from the plugin's (`vX.Y.Z`).

### Try it without installing

```bash
git clone https://github.com/MomSesImSpcl/Unity-Handbook.git
claude --plugin-dir ./Unity-Handbook
```

## Requirements

A host that supports skills and the corresponding plugin manifest. This package
contains Markdown guidance, JSON metadata, small hook scripts and one MCP server
(the helper index below), all run with `node` on `PATH`. Some preserved
workflows require host capabilities such as independent subagents, repository
inspection and access to profiling evidence.

### Helper index and `find_helper` (Claude Code)

Claude should find existing code by what it does, and the existing helper before
writing a new one. The plugin starts a small MCP server (`dist/helper-index.cjs`, declared under
`mcpServers` in `.claude-plugin/plugin.json`) with one tool, `find_helper(query)`.
It indexes every type, method, property and field (private and protected ones
marked `private`; `include_private: false` leaves them out) in the
Unity project's `Assets/`, `Packages/` and `Library/PackageCache/` and in packages
that `Packages/manifest.json` loads through `file:` (test folders and Unity's `~`
folders skipped), with its signature, `<summary>` text and
`file:line`, and ranks them by BM25 keyword search over name, signature,
summary and the doc comment's `<remarks>`, `<param>` and `<returns>` text
(searched, not shown: a hit shows its summary). Claude then confirms a match with LSP hover (if a C# language server,
such as the `csharp-lsp` plugin of [knowledge-index](https://github.com/MomSesImSpcl/knowledge-index#language-servers), is installed) and reads the file.

- **Where the index lives:** `Library/UnityPerfIndex/index.json` in the Unity
  project, so it stays per machine and out of Git (Unity's `.gitignore` excludes
  `Library/`). The server builds it in the background at startup and refreshes
  changed files by modification time on each query.
- **Duplicate warning:** once the index exists, the `.cs` hook updates the edited
  file's entries and names any added method whose signature and summary closely
  match an existing method ("Probable duplicate helper: ... closely matches ...").
  It compares name, signature and summary only, the text its threshold was measured on.
- **Project root:** the server looks for `Assets/` and `ProjectSettings/` at or
  above its working directory, else one folder below it. Without a Unity project,
  `find_helper` says so and Claude falls back to grep.
- **Cost, measured on a Unity 6 project with 5,001 source files (59,519
  entries, before private members were indexed; expect more entries now):** full build 33 s (once, in the background), index 13 MB. Each
  query: 0.6 s to check files for changes plus 3 ms of search; after a change the
  search structure is rebuilt once (0.5 s). The hook takes 0.16 s per `.cs` edit
  without an index, 0.7 s with this one, and 1.1 to 1.4 s with one of 22 MB. Indexing `<remarks>`, `<param>` and
  `<returns>` made the index 11% larger on another project (5,328 files, 20.4 to
  22.7 MB) and left the build time unchanged (about 21 s).
- **Used without being asked:** the server is declared with `alwaysLoad`, so
  `find_helper` is in Claude's tool list from the start instead of behind tool
  search. A `SessionStart` hook (`hooks/session-start.cjs`) adds one line in a
  Unity project, before any code is written: search code with `find_helper`
  first, before grep, and always before writing a helper. The tool description
  says the same. Outside a Unity project it adds nothing.
- **Without it:** if `node` is missing, the server fails to start, or the index
  is not built yet, the rules fall back to grep and the hook skips the duplicate
  check.

Codex: plugins can bundle MCP servers there too (a root `mcp.json`), but the
Codex docs name no plugin-folder variable for MCP commands, so this plugin does
not declare the server for Codex. Codex users can run the same search in a shell:
`node <plugin>/dist/helper-index.cjs find "<query>" [projectDir]` (it writes the
index like the server does).

### Knowledge search with knowledge-index (recommended)

`knowledge-index.json` at the plugin root marks `knowledge/` for the
[knowledge-index](https://github.com/MomSesImSpcl/knowledge-index) MCP server. When that server is
installed, Claude can search the knowledge topics by section with `search_knowledge` and gets only the
matching sections, within a token budget, instead of opening `INDEX.md` and whole topic files.

It is recommended: the search line of the [authoring hooks](#authoring-hooks-claude-code) sends Claude to this
search with every request. Without it the same line sends Claude to `knowledge/INDEX.md`, and Claude opens the
category index and the topic itself. That works less well: in a small test the right topic was used in 4 of 6
runs instead of 10 of 12, with 5.2 instead of 3.3 turns per run.

### Code-standards hook (Claude Code)

Claude often writes simple Unity scripts without loading `code-standards`, however
the description is worded. So the plugin ships a `PostToolUse` hook
(`hooks/hooks.json`, `hooks/cs-review.cjs`): after Claude writes or edits a `.cs`
file, it tells Claude to check the change against `rules/unity-csharp-core.md`,
including the documentation rules, and to read the matching page of the table
"While you write C#" if it wrote the code without it. It also names the pages for
what the new code uses (tweens, UI, spawning, saves, physics and others), each once
per session and only while Claude has not opened it. The rules and the table are
already in context: the session-start hook adds them in every Unity project, in
separate commands, because Claude Code cuts hook text over 10,000 characters.
An agent that Claude starts gets neither, so a `SubagentStart` hook gives it a
short pointer to both (about 0.7 KB) and its own full message on its first edit. For code the
player notices the hook also names the [game feel](#game-feel) page. The
`.cs` hook suggests packages that would help (adding one only after you say yes)
and runs no profiling, benchmark or review unless asked.
When package-first development is on (see [Project
settings](#project-settings-optional)), the message also names the package and the
steps for its mode. The full message (about 0.8 KB) goes out on the
first `.cs` edit of a session; later edits get a one-line reminder (about
0.25 KB), tracked with a marker file per session in the system temp folder.
Other files are ignored, and so is every edit outside Unity: the session or the
edited file must be in a Unity project, which goes for all hooks here. It needs
`node` on `PATH`. Codex does not run it.

A second hook (`hooks/doc-review.cjs`) covers source files in other languages
(JavaScript and TypeScript, `.jslib`, Python, C and C++, Go, Java, Kotlin, Lua,
PowerShell, shell scripts and shaders): after an edit, it tells Claude to
document the change to the same standard as C#, in the language's own doc
comment format (`knowledge/coding/other-languages-style.md`). Generated
files under `dist/` or `node_modules/` and `.min.js` files are skipped. Same
once-per-session full message and later one-line reminder.

### Authoring hooks (Claude Code)

Without a reminder Claude mostly answers from memory, even with the knowledge
installed. Two more hooks point it to the topics:

- `hooks/prompt-route.cjs` (`UserPromptSubmit`) adds one line to every request
  in a Unity project: search the topics with `search_knowledge` first, or open
  `knowledge/INDEX.md` if that tool is missing (see [Knowledge
  search](#knowledge-search-with-knowledge-index-recommended)). Outside a Unity
  project it says nothing. [Measured](research/search-line.md).
- `hooks/asset-route.cjs` (`PostToolUse`) reacts to edits of Unity asset files
  such as `.anim`, `.controller`, `.shadergraph`, `.vfx` or `.inputactions` and
  names the topic files of that area, at most once per area and session (marker
  file in the system temp folder). Its table is `hooks/authoring-areas.cjs`: a
  bare file name is an authoring topic; a path with a folder is relative to
  `knowledge/`.

Codex does not run them; there, the `unity-authoring` skill opens the authoring
index and names the game feel pages, and `code-standards` opens the core rules and
the table that lead to them. Reminders after an edit exist only in Claude Code.

### Package catalog and project overrides

`knowledge/packages/` lists every Unity built-in module and registry package with
one line and its docs, in one file per group, so Claude checks for an existing
package before writing a new system. A request for new functionality ("add a
crafting system") gets one line pointing to the catalog, once per session.

A project can replace a Unity package with its own choice (for example another
input library instead of the Input System): copy `templates/package-overrides.md` to
`.unity-handbook/package-overrides.md` in the project, commit it, and add rows with
your own docs links. The hooks read that file: the catalog line names every
override, and an asset edit names those for its area, each with its link; a row
without a link makes Claude ask for one. The file lives in your project, so plugin updates never touch it, and no
hook writes it (the validator checks this).

## Also works with Codex

The repo ships a `.codex-plugin/plugin.json` manifest alongside the Claude Code
one, so the same skill set can be loaded by Codex-compatible hosts.

## Development

How to add or change knowledge, and what the repository is for: [AGENTS.md](AGENTS.md).

Check skill metadata, the two-level index (every topic listed in its category
index; in `coding/` on its entry page, every category in the top index), local links, content
preservation, manifest JSON and the hook from the repository root:

```bash
node scripts/validate-skills.cjs
```

`node scripts/validate-game-protection.cjs` checks the opt-in protection module: silent when
nothing is switched on, every switch in every place it must stand, removable.

CI (`.github/workflows/validate.yml`) runs both checks on every pull request. Two more
workflows, `utilities-tests.yml` and `utilities-release.yml`, belong to the package in
[`utilities/`](utilities/AGENTS.md).

After changes to the pages on requests, items, rewards or outside data, also run
`node scripts/check-security-activation.cjs`: search and table must lead to them, and
unrelated tasks must stay light. It needs the knowledge-index plugin, so CI skips it.

After changes to the game feel pages, the hooks or the table, run
`node scripts/check-game-feel-activation.cjs`: ordinary requests such as a jump or a
shop button must lead to them, internal work must not. It checks what is offered, not
whether an agent uses it. Its search part needs the knowledge-index plugin.

The helper index is built from `tools/helper-index/src/` into `dist/` (the
bundle plus the tree-sitter WASM runtime and C# grammar). Plugins have no install
step, so `dist/` is committed; rebuild and test it after changing the source:

```bash
cd tools/helper-index && npm ci && npm run build && npm test
```

CI rebuilds it, fails if the committed `dist/` differs, and runs the tests
against the bundle with the C# fixture project in `test/fixtures/`.

Content preservation compares every line of the pre-split reference files,
recorded as hashes in `evals/content-preservation.json`, with the current docs.
If you change a rule's wording on purpose, the check names the file; update the
record in the same change. The validator also runs the hooks: the search
line (sent in a Unity project, silent elsewhere) and sample asset edits.

Name, version and description live in four files: `plugin.config.json`,
`.claude-plugin/plugin.json`, `.codex-plugin/plugin.json` and the plugin entry
of `.claude-plugin/marketplace.json` (no version there). Nothing generates
them; edit all of them together. `scripts/validate-skills.cjs` fails when they
differ. Then also run:

```bash
claude plugin validate . --strict
```

## License

MIT — see [LICENSE](LICENSE).
