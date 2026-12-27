# Coverage audit and design

State of the repository on 2026-12-25 (2.26.0, before this module). It answers two questions: what already exists about protection, and how knowledge reaches an agent today, so that the module can stay out of that path.

## How knowledge reaches an agent

| Path | What it does | Can it carry protection advice into normal work? |
| :--- | :--- | :--- |
| `hooks/session-start.cjs` | In a Unity project: helper search line, project profile, state of the shared package | Only if the hook is changed |
| `hooks/prompt-route.cjs` | With every request in a Unity project: "call `search_knowledge` first", else open `knowledge/INDEX.md`; once per session the package catalog | Yes, for every page the search can find. This is the main risk |
| `hooks/cs-review.cjs`, `doc-review.cjs`, `asset-route.cjs` | After edits: core rules, doc rules, the topics of the edited asset's area | Only through the lists in `authoring-areas.cjs` |
| `search_knowledge` (knowledge-index plugin) | Searches the folders that `knowledge-index.json` names: `knowledge` | Yes, for every page below `knowledge/` |
| `knowledge/INDEX.md` | Read when the search tool is missing | Yes, for every category it lists |
| Skills | Claude Code puts name and description of each skill into every session; Codex puts the names, and up to 0.175 also the descriptions | The description is always visible; the body only after the skill is opened |
| `rules/unity-csharp-core.md` | Loaded for `.cs` files | Only if it is changed |

## Why an optional category is not enough

The categories below "Only when the task is about them" in `knowledge/INDEX.md` are optional for the reader, not for the search. They sit in `knowledge/`, so a request such as "optimize Addressables" or "build a Steam demo" would return protection pages by word match. A page that is found is read as a binding topic. A line in the index would also be loaded in every fallback. An opt-in module therefore has to live outside `knowledge/`.

## Design

- **Place:** `optional/game-protection/`. `knowledge-index.json` limits the search to `knowledge`, so the pages are not indexed: not from an installed plugin, and not in this repository itself.
- **Entry:** the skill `game-protection`. Its description is the only text that a normal session sees. It names what the skill is for and lists the everyday tasks it is not for.
- **Switches:** `protection` in the project's `unity-perf.json`, one switch per method, grouped by category. `settings.cjs` reads them. Everything missing, false or misspelled is off. A method has its own switch when it has its own cost, risk or effect on players; harmless steps that belong together share one. Law, clone search, the choice of a playtest service and product comparison have none: they are decisions, nothing an agent applies while it writes code.
- **One list:** the `### name` headings of `switches.md` are the switches, and the first paragraph of each is the rule that the session start gives. A method that a later version adds goes into a new category: `true` on a category switches on everything in it, so an old `true` would otherwise switch on a method nobody decided on.
- **No binding tags:** the pages do not use the `[HARD RULE]` and `[DEFAULT]` tags. Reviews enforce those, and nothing here may be enforced.
- **Removal:** delete `optional/game-protection/`, `skills/game-protection/`, `research/game-protection/`, `hooks/session-protection.cjs` with its entry in `hooks/hooks.json`, and `scripts/validate-game-protection.cjs` with the line that runs it in `.github/workflows/validate.yml`. The hook is silent when only the module is gone.

Rejected: a keyword hook that opens the module (this repository replaced its fixed word table by one search line in 2.22.0, because fixed words missed everyday wording and fired on unrelated requests), and `disable-model-invocation: true` in the skill (no cost in normal sessions, but a request in plain words would then not open it; decided in [integration.md](integration.md)).

`node scripts/validate-game-protection.cjs` checks all of this, including a control search that proves the module would be found if it were listed.

## What exists already

Existing pages stay the owner of their topic. The module links to them and adds only the protection side.

| Topic | Existing coverage | Gap |
| :--- | :--- | :--- |
| IL2CPP, stripping, `link.xml`, CoreCLR player | `compiler-runtime`: speed, size, what breaks | What a build still reveals about the code |
| Symbols, stack traces | Build settings and their cost | Which files must stay private, private crash symbolication |
| Addressables, AssetBundles, Resources | `rendering-engine`, `authoring`: loading, grouping, memory | Unreleased content in a build, access before purchase, integrity |
| Build Profiles, demo build | `authoring`: how to create them | Proof that a demo holds only demo content |
| Networking | `networking`: authority against cheating, bandwidth, prediction | Authority to keep algorithms and data off the client |
| Git for Unity | `guides`: repository set-up | Access control, build secrets, contractors, coding agents |
| Threats, obfuscators, DRM, attestation, watermarks, clone detection, law, modding trust | None | All of it |
