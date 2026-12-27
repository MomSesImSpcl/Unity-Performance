# Project structure: folders, assembly definitions, scenes, prefabs, loaded assets, own packages

Read this whole page before you write the code. It applies when you start a new Unity project or feature, create a folder, put a script in a new place, add an assembly definition (`.asmdef`), a test assembly, a scene, a prefab, a `Resources` folder, an asset that is loaded at runtime or a package of your own, and when you move or rename files. One class: [new class](new-class.md). Which class may know which: [systems](systems.md).

## Existing project, new project, next step

- **[HARD RULE] Existing project**: a new file goes where files of its kind already are, with the namespace and assembly that apply there. Never move, rename or split existing folders, scenes or assemblies unasked. If a split would help, suggest it in one line.
- **New project**: start with the first row, also when a large game is planned. The other rows do not depend on each other: take one when its condition is met, not before.

| Structure | Worth it when |
| --- | --- |
| Folders and namespaces, all scripts in the default assembly (`Assembly-CSharp`), one scene per level or screen, direct references to assets | from the start; enough for a prototype and for a small game by one person |
| One assembly for the game rules, one for its tests | the rules are worth a test: a test assembly cannot reference the default assembly |
| Own assemblies for gameplay, UI and Editor code | the compile after small changes takes noticeably long; or references appear that must not exist, such as rules that use UI; or several people write code |
| A persistent scene plus content scenes that are loaded additively (changes how every scene starts: recommend it and ask first) | systems outlive a level, or two people need the same scene at the same time |
| Addressables | content is too large to stay in memory all the time, or it is downloaded, updated or sold after release |
| A package of its own | a second project uses the code, or [package-first development](reuse.md#package-first-development) is on |

Later downloads or DLC are the exception: plan Addressables from the start, because every direct reference to such content has to be replaced later. Which choices to ask about first: [architecture decisions](architecture.md#decide-yourself-or-ask-first).

## Folders: by type or by feature

[DEFAULT] for a new project; there is no single correct structure:

- **One folder of your own below `Assets`**, named like the project, as soon as there are third-party assets. Inside it by type, as in Unity's templates: `Art`, `Audio`, `Data`, `Prefabs`, `Scenes`, `Scripts`, `Settings`, `Tests`.
- **Inside `Scripts` by feature or domain** (`Combat`, `Items`, `UI`), not by kind of class (`Managers`, `Interfaces`).
- **A feature folder that also holds its prefabs, art and data**: only when the feature is loaded, delivered or removed as one unit (level pack, minigame, DLC), or one person or team owns all of it. Cost: assets that several features use need a shared folder, and someone has to move them there.
- **Create a folder with its first file**, not a tree of empty ones ([empty folders in Git](../guides/unity-git.md)). No spaces in file and folder names: Unity's command line tools have problems with them.
- **Namespaces mirror the folders** ([names](new-class.md#names)), so never give a script folder the name of an engine type or of a class inside it. With `using` lines at the top of the file, a namespace `Game.Camera` hides the type `Camera` in every `Game.*` namespace (CS0118, CS0234); the same goes for `Input`, `Animation` and a class `Inventory` in `Game.Inventory`. Use `Cameras`, `PlayerInput`, `Items`. In a namespace that ends with `.Editor`, write the base class as `UnityEditor.Editor`.

| What | Where |
| --- | --- |
| Third-party assets and code | apart from your own, their inner structure unchanged. If you must change them, commit the original first: after an update the diff shows which changes were lost |
| Editor code | an `Editor` folder beside the code it serves |
| Render pipeline assets, input actions, volume profiles, presets | `Settings` |
| ScriptableObjects | the class with the scripts of its feature, the `.asset` files in `Data` |
| Scenes for experiments and tests | a sandbox folder, never in the Scene List |
| Source files of art tools (`.blend`, `.max`, `.ma`) | outside `Assets` when the team exports from them, because Unity imports everything below `Assets` |

## Special folder names: Resources, StreamingAssets, Editor, Plugins

Use these names only for their purpose:

| Name | Where | Effect |
| --- | --- | --- |
| `Editor` | any depth | not in the build; components in it cannot be attached. Below a folder with an `.asmdef` the name has no effect on scripts: [Editor code](#editor-code-and-assembly-definitions) |
| `Resources` | any depth, also in packages | everything in it and everything it references is in every build, used or not (except a `Resources` folder inside an `Editor` folder), and adds to start-up time and memory. Two assets with the same relative path: which one loads is not defined |
| `StreamingAssets` | only `Assets/StreamingAssets` | copied into the build unchanged: JSON, video, files of plug-ins. Read-only. On Android and Web the path is a URL: read it with `UnityWebRequest`, not `File`. No `.unity`, `.prefab` or `.asset` files; scripts in it are not compiled |
| `Plugins` | scripts: only `Assets/Plugins`; libraries: any depth | without an `.asmdef` its scripts compile first, into `Assembly-CSharp-firstpass`, and cannot use types of the default assembly. Libraries in it get default platform settings from the path. For native libraries and third-party code only |
| `Gizmos`, `Editor Default Resources` | directly below `Assets` | images for `Gizmos.DrawIcon`, files for `EditorGUIUtility.Load` |
| names that end with `~` or start with `.` | anywhere except below `StreamingAssets` | Unity does not import them |

## Assembly definitions: when to split and which way references point

Without an `.asmdef` nearly all runtime scripts are in `Assembly-CSharp`: every change recompiles all of them, and every class can use every other. An own assembly recompiles alone, plus the ones that use it, and the compiler rejects a reference you did not list. It does not shorten the code reload that follows each compile. Cost of each one: a reference list to maintain, a decision for every new script, and errors as soon as two assemblies need each other.

- **Few, along lines of change** [DEFAULT]: rules, gameplay, UI, Editor, tests. Not one per folder or per feature; code that always changes together stays in one. Unity's Boss Room sample has 199 scripts in 14 assemblies, 137 of them in one gameplay assembly.
- **Folders**: an `.asmdef` covers a folder with everything below it, so with own assemblies the first level below `Scripts` is the assembly and the feature comes below it: `Scripts/Rules/Combat`, `Scripts/Gameplay/Combat`. In a project sorted by feature, put new rules into a new `Scripts/Rules` folder and leave the rest.
- **References point to the more stable side**: UI to gameplay, gameplay to rules, Editor and tests to runtime code, never back. An error about a cycle means the split is wrong: move the shared type down, use an event or an interface in the lower assembly, or merge the two ([moves against coupling](refactoring.md#moves-against-coupling)).
- **Never the other way round**: an own assembly cannot reference `Assembly-CSharp`, while `Assembly-CSharp` sees every own assembly by itself. So start with the code that uses no other project code, and leave the rest where it is. Third-party scripts without an `.asmdef` are in `Assembly-CSharp` too: your assembly can use them only after they get one.
- **References are not inherited**: if you use a member that comes from assembly C through a type of B, list both B and C, or the compiler reports CS0012.
- **`internal`** hides something only from other assemblies: without an `.asmdef` it equals `public` for all runtime code, but Editor scripts cannot see it, because they are in `Assembly-CSharp-Editor`. In an own assembly make types `internal` and only what others use `public`. Tests get in with `[assembly: InternalsVisibleTo("Company.Game.Rules.Tests")]` in an `AssemblyInfo.cs` beside the `.asmdef`. Not between two runtime assemblies: that removes the border.
- **Name**: `Company.Game.Part`, unique in the project; set the same Root Namespace.
- **[DEFAULT] Ask before the first `.asmdef` in an existing project** and before you split one: what a move breaks is listed in [assemblies and packages](assemblies-packages.md#split-an-existing-project-into-assemblies).

An `.asmdef` is plain JSON and may be written as text. Omitted fields keep their defaults:

```json
{
    "name": "Company.Game.Gameplay",
    "rootNamespace": "Company.Game.Gameplay",
    "references": ["Company.Game.Rules", "Unity.InputSystem"]
}
```

### Editor code and assembly definitions

An `.asmdef` takes in all scripts below it, also those in `Editor` folders. They then compile into the runtime assembly, and the player build fails on `UnityEditor`. Every `Editor` folder below an `.asmdef` needs an assembly of its own with `"includePlatforms": ["Editor"]` and a reference to the runtime assembly. Several such folders can share one through an Assembly Definition Reference, an `.asmref` file with one field: `{ "reference": "Company.Game.Editor" }`. What goes into it: [editor tooling](../authoring/editor-tooling.md#where-editor-code-lives).

## Code that can be tested without a scene

- Rules and calculations are plain C# classes or structs. They get time, random values, input and settings as parameters, not from `Time`, `Random`, `Input` or a singleton. A thin `MonoBehaviour` reads those values, calls the rule and applies the result.
- They live in an own assembly, because a test assembly cannot reference `Assembly-CSharp`. In a new project with rules worth a test, create it with the first rule: later all code that it uses has to move too.
- Edit Mode tests need no scene and no frame; Play Mode tests only for what needs frames, physics or a scene. Details: [test assemblies](../guides/script-templates.md), [Unity Test Framework](../authoring/unity-test-framework.md). The Edit Mode assembly:

```json
{
    "name": "Company.Game.Rules.Tests",
    "references": ["Company.Game.Rules", "UnityEngine.TestRunner", "UnityEditor.TestRunner"],
    "includePlatforms": ["Editor"],
    "overrideReferences": true,
    "precompiledReferences": ["nunit.framework.dll"],
    "autoReferenced": false,
    "defineConstraints": ["UNITY_INCLUDE_TESTS"]
}
```

## What belongs in a scene

- **In the scene**: what belongs to this place: layout, lighting and its baked data, environment settings, spawn points. **In prefabs**: what is used more than once, created by code, or edited by someone else than the scene. A small scene that only one person edits may hold everything, and an object that exists once needs no prefab.
- **What every level needs** (player, HUD, managers) is not copied into each scene: a prefab when it starts fresh with each level, a persistent scene with a boot scene when it must survive the change ([scenes](scenes.md)).
- **Add a new scene to the Scene List** of the build profile (or make it Addressable), in an Editor script through `EditorBuildSettings.scenes`. Otherwise it is missing in the build and loading it fails there.
- **Several people on one level**: split it into scenes by who edits them, for example layout, gameplay and lighting, and load them additively. Cost: objects in different scenes cannot hold saved references to each other ([how to connect them](scenes.md)). Without a split, agree on one owner per scene or lock the file, in Git with Git LFS ([Git workflow](../guides/unity-git-workflow.md)).
- **Flat hierarchy**: a parent only for objects that move, are switched or are deleted together ([why](unity-api-calls.md#transforms)).

## Prefab, nested prefab or variant

- **Nested prefab**: a part that is reused or edited on its own. Keep the nesting below about five to seven levels, a rule of thumb from Unity: overrides deeper down are hard to find.
- **Variant**: the same object with other values or looks. A change to the base reaches every variant, so no variants for characters that are put together freely from parts: use components or data for those.
- **Only values differ and no parts**: one prefab and one ScriptableObject per kind ([prefab or ScriptableObject](scriptableobjects.md#prefab-or-scriptableobject)).
- Change a prefab in the prefab itself, not in one instance in a scene. Models, overrides and conflicts: [prefabs for teams](../authoring/asset-pipeline-prefabs.md#prefabs-for-teams).

## Assets loaded at runtime: direct reference, Addressables or Resources

- **A direct reference loads everything behind it.** With a scene, prefab or ScriptableObject Unity loads every asset it references, and what those reference, and keeps it at least as long as the holder is loaded. A list of 200 item prefabs in one ScriptableObject puts all their textures, meshes and sounds into memory at once.

| Use | When | Cost |
| --- | --- | --- |
| **Direct reference** (`[SerializeField]`) | [DEFAULT]: content that ships with the game and is needed while its holder is loaded, or is small | loads and unloads only with its holder |
| **Addressables** with `AssetReference` | large content of which only a part is needed at a time; content that is downloaded, updated or added after release | asynchronous code, a `Release` for every load, a content build besides the player build. Project-wide: ask first |
| **`Resources`** | a few small assets that are always needed and must be found by name, such as one settings asset for start-up; a prototype | always in the build; a wrong path fails only at run time. No synchronous `Resources.Load` during play ([rule](unity-api-calls.md#loading-assets)) |
| **`StreamingAssets`** | files you read yourself in their own format | your own reading code |

- **Large catalogue** (items, cosmetics, levels): the ScriptableObject holds small data (ID, name, icon) directly and an `AssetReference` to the heavy prefab. The definitions are always loaded, the prefab only when it is needed.
- **Never both**: an asset that is Addressable and also referenced by a scene in the Scene List or by a `Resources` folder is in the build twice and can be in memory twice.
- **One content system per project**: assets that two of them share are built twice. In Unity 6.6 and later Addressables can build AssetBundles, needed for downloads and updates, or content directories, for new projects whose content all ships with the game.
- Groups, content directories, unloading: [assets and memory](../rendering-engine/assets-memory.md), [AssetBundles and content directories](../rendering-engine/asset-bundles-content.md). Packages: [asset delivery](../packages/assets-delivery.md).

## Create, move, rename and delete files

- **Scenes, prefabs, `.asset` and `.mat` files: through the Editor API, not as text.** Unity advises against writing its YAML by hand: IDs and references must match across files. Use a short Editor script (`EditorSceneManager`, `PrefabUtility.SaveAsPrefabAsset`, `AssetDatabase.CreateAsset`) in the open Editor or in batch mode with `-executeMethod`. If no Editor can run, give the user the steps, or change only the value of a field that already exists, and say that it is untested.
- **The `.meta` file belongs to its file.** It holds the ID that all references use. Move, rename and delete both together: `git mv A.cs B.cs` and `git mv A.cs.meta B.cs.meta`, or do it in the Editor. A move without it breaks every reference in scenes and prefabs. For a new file Unity writes the `.meta` at the next import: commit it with the file, never copy one from another file.
- **Rename a component or ScriptableObject class**: class, `.cs` file and `.cs.meta` in one step; references survive. A plain class stored in `[SerializeReference]` fields is different: a new class name, namespace or assembly makes those fields `null` ([what to do](assemblies-packages.md#split-an-existing-project-into-assemblies)). Renamed fields: [serialized fields](serialized-fields.md).
- **Under version control**: `Assets`, `Packages`, `ProjectSettings`. Not `Library`, `Temp`, `Logs`, `UserSettings` and builds. For a new project set up `.gitignore` and Git LFS before the first commit: [Git setup](../guides/unity-git.md).

## Open only if

- you add platform-specific code, code for an optional package or rules shared with a server; use Auto Referenced, Override References, Define Constraints or Version Defines; split an existing project into assemblies; or create a package: [assemblies and packages](assemblies-packages.md)
- you write the boot scene or load and unload scenes: [scenes](scenes.md)
- you decide between singleton, reference, event, ScriptableObject or Entities for the whole project: [architecture decisions](architecture.md)
- you write a helper that other features or projects could use: [reuse](reuse.md)
- you set import rules or presets for a folder: [asset pipeline](../authoring/asset-pipeline-prefabs.md)
- you set up `.gitignore`, Git LFS or Smart Merge, or resolve conflicts in scenes and prefabs: [Git setup](../guides/unity-git.md), [Git workflow](../guides/unity-git-workflow.md)
