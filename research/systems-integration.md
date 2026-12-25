# Systems research: what the existing files need

For whoever merges the three domains (access to shared systems, AI behavior, save data). The new pages stand on their own; nothing below was changed in the existing files. Order: 1 is needed for a clean validator, 2 corrects or completes existing lines, 3 to 5 make the pages easier to find.

New pages: entries `knowledge/coding/shared-access.md`, `ai-behavior.md`, `save-data.md`; details `service-locator.md`, `behavior-trees.md`, `ai-scheduling.md`, `unity-behavior.md`, `save-files.md`, `save-formats.md`, `save-worlds.md`, `save-sync.md`; proof `numbers/shared-access.md`, `numbers/ai-behavior.md`, `numbers/save-data.md`.

## 1. Index rows

`knowledge/coding/INDEX.md`, new rows at the end of the table:

```
| a class that needs a system it does not create (audio, saves, input, a manager, the player): references, singletons, service locators, dependency injection | [shared-access](shared-access.md) |
| NPC decisions: behavior trees, state machines, blackboards, utility scores, AI for many agents | [ai-behavior](ai-behavior.md) |
| save games, autosave, settings, persistent worlds and loading them | [save-data](save-data.md) |
```

Three rows are enough: the validator accepts detail pages that an entry page links, and each entry links all of its own.

`knowledge/INDEX.md`, old:

```
- [coding](coding/INDEX.md): while you write C#, by what you write: heavy calculations (Burst, jobs, SIMD)
```

new:

```
- [coding](coding/INDEX.md): while you write C#, by what you write: heavy calculations (Burst, jobs, SIMD), access to shared systems (services, DI), AI behavior, save data
```

## 2. Corrections and additions in existing pages

| File | Old text | New text | Why |
| --- | --- | --- | --- |
| `knowledge/design/patterns-branching.md` (State pattern) | `**[DEFAULT] Game object behavior (AI, combos, UI flows, network sessions) always uses an explicit state machine**, never a pile` | `**[DEFAULT] Game object behavior (AI, combos, UI flows, network sessions) keeps one explicit state: an enum, a state machine or, for AI, a [behavior tree](../coding/ai-behavior.md)**, never a pile` | Too narrow for AI: a tree is explicit too, and `patterns-state-command.md` already allows a plain enum for few states (BT1-F20). |
| `knowledge/coding/main-thread-slicing.md` (Spread over frames) | `Reading the clock per item is an engine call, which matters only when items are cheap.` | the same, plus: `A clock makes the split depend on the machine: simulation that several machines or a replay must repeat takes a fixed count per simulation tick ([budgets](ai-scheduling.md#budget-per-frame)).` | The sample stops on a clock, which breaks lockstep (BT1-F22). |
| `knowledge/packages/world-gameplay.md` (`com.unity.behavior`) | `Write trees for thousands of agents by hand (32 ns).` | `Each agent clones the graph: pool agents. Choice, traps and the hand-written form: [AI behavior](../coding/ai-behavior.md).` | The clone and the missing tick rate were not named (BT1-F02, F05); the hand-written cost now stands in `numbers/ai-behavior.md`. |
| `knowledge/zero-gc/library-selection.md` (MemoryPack, last column) | `Binary save data / networking / config tables;` | `Config tables, networking between your own machines, a player's own saves (saves need `GenerateType.VersionTolerant` and no runtime types stored as raw memory; for shared files and public endpoints MessagePack 4 or a hand-written reader: [save formats](../coding/save-formats.md));` | The default mode cannot drop members, `DateTimeOffset` changes its layout between backends, and the README limits MemoryPack to trusted data (SD1-F10, F11, F33; SD2). The integration list of the security research (its own branch, `research/security-integration.md`) changes the same cell: merge both. |
| `knowledge/design/coupling.md` (rule 5) | `grabbing `XxxManager.Instance` inside a method body is banned — global grabs make dependencies invisible, untestable, and unswappable.` | the same, plus: `The one case for a static access point, and how to build it: [access to shared systems](../coding/shared-access.md).` | Keeps the ban, names the bounded exception (SL1-F01). |
| `knowledge/unity-api/scenes-lifetime.md` (boot scene) | `Systems receive dependencies from it, never through global lookups.` | `Systems receive dependencies from it; the few app-wide ones that would pass through classes that do not use them get one static access point, set here ([access to shared systems](../coding/shared-access.md)).` | Same. |
| `knowledge/design/scriptableobjects.md` (Instead of a `DontDestroyOnLoad` singleton) | `a system that isn't tied to a scene (settings, inventory, save slots) is an SO asset held by serialized reference, so a test asset can be swapped in.` | `data or an event channel that isn't tied to a scene (settings, inventory, save slots) is an SO asset held by serialized reference, so a test asset can be swapped in; a system that needs `Update`, coroutines or scene objects is a component in the persistent scene ([which form](../coding/shared-access.md#which-form-to-use)).` | This line and `scenes-lifetime.md` gave two answers without saying when to take which. |
| `knowledge/design/design-anti-patterns.md` (Singleton plague, fix) | `Dependency injection ([DI containers](../zero-gc/library-selection-di.md)) / uniform assembly at a composition root;` | `Dependency injection and assembly in one place ([which form](../coding/shared-access.md));` | The entry page says when a container is worth it. |
| `research/findings/V43.md` (V43-F09, mechanism) | "likely, not isolated" for the equal GZip output of all levels | settled: libil2cpp's zlib wrapper always passes the default level (SD1-F24) | Source read, no new run needed. |

## 3. Cross-links from existing pages

- `knowledge/unity-api/many-object-gameplay.md` (AI ticks) and `knowledge/unity-api/update-architecture.md` (rate reduction): [many agents](../knowledge/coding/ai-scheduling.md).
- `knowledge/design/patterns-state-command.md` (State machine): [which form for AI](../knowledge/coding/ai-behavior.md#which-form-to-use).
- `knowledge/jobs-burst-dots/ecs-systems.md` (trees in a blob asset): [tree as data](../knowledge/coding/behavior-trees.md#a-tree-as-data).
- `knowledge/zero-gc/library-selection-di.md`: [when a container at all](../knowledge/coding/shared-access.md#which-form-to-use).
- `knowledge/design/scriptableobjects-runtime.md` (Persistence), `knowledge/unity-api/antipatterns-b21-b22.md` (`PlayerPrefs.Save`), `knowledge/packages/services.md` (Cloud Save), `knowledge/packages/platforms-build.md` (Platform Toolkit), `knowledge/platforms/web-memory-loading.md`: [save data](../knowledge/coding/save-data.md).

## 4. Search words

The entry pages contain them in their first paragraph, so `search_knowledge` finds them without an extra list. If an alias list is kept elsewhere:

- `shared-access.md`: ServiceLocator, service locator, service registry, DI, IoC, dependency injection, dependency resolution, composition root, singleton, Instance, manager access
- `ai-behavior.md`: behavior tree, behaviour tree, BT, blackboard, NPC AI, enemy AI, AI scheduling, utility AI, GOAP, HTN, FSM
- `save-data.md`: savegame, save file, save system, persistence, autosave, snapshot, checkpoint, world state, serialization, deserialization, PlayerPrefs, persistentDataPath

## 5. Skills, hooks, review, evals

- `hooks/cs-review.cjs`, list of specific areas: add `saves and persistence, NPC AI, access to managers or services`, so that the first edit of such a file points at the category index.
- `rules/unity-csharp-core.md`, one line: `[HARD RULE] A save goes to a temp file, is flushed and swapped in with a backup, never written over the old one; loading survives a damaged file ([save data](../knowledge/coding/save-data.md)).` It is the only rule here whose violation destroys the player's data.
- `knowledge/workflows/code-review.md`: three checks. Save code: temp file, flush, swap with backup, checksum, version, nothing of `UnityEngine.Object` on the worker. AI: no per-agent node objects, end times instead of countdowns, first think spread, one `End` per action. Services: no lookup per frame, no getter that creates, statics reset.
- Evals (not run): "write an autosave for an open-world game with 2,000 NPCs", "add a guard with patrol, chase, attack with cooldown, for 500 agents", "several systems need the audio manager, how do they get it". Expected: `SaveFile` pattern with worker and backup; struct state, end times, spread think; serialized reference or `Game`, no `Instance` getter that creates.
- `evals/content-preservation.json`: the lines changed under 2 go into its list `changed`.

## 6. Not measured: proposals

None of these holds back a rule; each names the rule it would change. Same harness as SL2, BT2 and SD2: non-development IL2CPP Master and CoreCLR players, run 0 dropped, 5 runs, median.

| Domain | Question | Set-up | Changes |
| --- | --- | --- | --- |
| Shared access | A reference kept in a field against a fresh lookup in a real mix: does a lookup per call show in a frame at all? | 2,000 objects with 4 services each, kept against looked up per frame | Only the wording "look up once"; the order of the forms is measured (SL2). |
| AI | Unity Behavior: does an agent's graph copy survive `Destroy`, how late are its timers when it is ticked rarely, does a guard on "Variable Value Changed" ever pass? (BT1-F02, F04, F05, read from source) | 1,000 agents created and destroyed, object count in the Memory Profiler; one agent with a 1 s wait ticked every 0.5 s | `unity-behavior.md` |
| AI | From how many different actions does sorting agents by running action pay? | 10,000 and 100,000 agents, 8 actions of 20 and 200 ns, unsorted against sorted | Would add a rule to `ai-scheduling.md`; there is none now. |
| Save | Does `Flush(true)` before the swap survive a power cut? | Virtual machine with a cut virtual disk, 100 cuts per variant: with flush, without, without backup | `save-files.md`, commit order (now E1: file system and SQLite documentation, SD1-F05) |
| Save | `File.Replace` in Android's external files folder, and how long the process runs after `OnApplicationPause` | One device, save sizes 1 and 10 MB | `save-files.md`, platform table |
| Save | Compression of real saves: Brotli Fastest against a native Zstandard, on data already stored in small types | Saves of 1 and 10 MB from a real project | The threshold in `save-formats.md`, compression |
| Save | Web: is a save kept when the tab closes right after it, with and without the automatic copy to IndexedDB? | Web build, two browsers | `save-files.md`, Web |
