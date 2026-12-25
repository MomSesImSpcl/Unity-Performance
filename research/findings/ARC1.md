# ARC1: Structure of a Unity project: folders, assemblies, scenes, prefabs, loaded assets, packages

- Retrieved: 2026-12-25
- Status: done (open points: see "Not verified")
- License: Unity documentation and e-books: not stated, own words only. Boss Room: Unity Companion License, only its folder list was read. Microsoft Learn: CC BY 4.0
- Sources:
  - **M**: Unity Manual, offline, 6000.6.11f1 (built 2026-11-24) and 6000.7.1f1 (built 2026-12-14). The converted text of all pages marked M6/M7 has the same length and no differing lines in both versions. Page names are file names below `Documentation/en/Manual/`.
  - **EB**: Unity e-book "Best practices for project organization and version control (Unity 6 edition)", 2024-10-17, https://unity.com/resources/best-practices-version-control-unity-6 (page numbers of the PDF)
  - **HT**: https://unity.com/how-to/organizing-your-project (no date; same content as EB p13-26)
  - **FS**: "Why folder structures matter", Jose Mendez, Unity, 2023-12-28, https://unity.com/blog/engine-platform/why-folder-structures-matter
  - **SP**: "How to author scenes and prefabs with a focus on version control", Adrian Woods, Unity, 2024-07-15, https://unity.com/blog/author-scenes-and-prefabs-with-verson-control
  - **SC**: "Scaling Unity workflows: Lessons from medium to large projects", Matthew Wojtechko (Mega Cat Studios) on Unity's blog, 2026-03-31, https://unity.com/blog/scaling-workflows-lessons-from-medium-to-large-projects
  - **AR**: "How to architect code as your project scales", Mikael Kalms (Fall Damage), Unity, May 2019, https://unity.com/how-to/how-architect-code-your-project-scales
  - **BR**: Unity's sample Boss Room, repository `Unity-Technologies/com.unity.multiplayer.samples.coop`, commit 1299ba4fc9 (2025-10-23), folder list; architecture page of Netcode for GameObjects 2.2.0, https://mp-docs.dl.it.unity3d.com/netcode/2.2.0/learn/bossroom/bossroom-architecture/
  - **AD**: Addressables 4.2 manual, https://docs.unity3d.com/Packages/com.unity.addressables@4.2/manual/content-build-systems.html and `convert-prefabs.html`
  - **T1**: git-amend, "Unity Assembly Definitions Explained (Architecture, Not Just Compile Times)", https://www.youtube.com/watch?v=OqKEaiQrDHY (transcript)
  - **T2**: git-amend, "Get Started with Custom Unity Packages (Step by Step)", https://www.youtube.com/watch?v=f2xW24xyDEg (transcript)
  - **T3**: git-amend, "Loading Scenes On Demand Has Never Been Easier!", https://www.youtube.com/watch?v=jDdq8hG0xqk (transcript)
  - **T4**: git-amend, "The Architecture Behind Roombattle's DLC Content Loader", https://www.youtube.com/watch?v=qr09VXuWv9I (transcript)
  - **MS**: https://learn.microsoft.com/en-us/dotnet/standard/assembly/reference-assemblies (updated 2026-03-30)
  - **CP**: own compile probe, 2026-12-25: `csc` of the SDK 10.0.303 that ships with Unity 6000.7.1f1, `-langversion:9.0 -deterministic`, against its `netstandard.dll` 2.1; no Unity run

Retrieval notes: the web articles FS, SP, SC, AR, HT, BR (architecture page) and AD were read through a summarizing fetch tool, not as raw pages. EB, M, the transcripts and the Boss Room folder list were read directly.

## Findings: folders

### ARC1-F01: There is no single correct folder structure; the project's own one counts
- Topics: csharp-general
- Claim: EB p13-16 and HT: define a structure and naming as a team, write it down, be consistent. Both examples in EB and the Unity Hub templates split by asset type.
- Conditions: SC groups by type first, then by purpose. Boss Room does the same: `Animations`, `Fonts`, `GameData`, `Material`, `Models`, `Prefabs`, `Scenes`, `Scripts`, `Shaders`, `Sounds`, `Tests`, `Textures`, `VFX` below `Assets`, and domains (`ApplicationLifecycle`, `Audio`, `ConnectionManagement`, `Gameplay`, `Infrastructure`, `Navigation`, `UnityServices`, `Utils`) below `Scripts`.
- Evidence: E1 (EB, HT); E3 (BR folder list)
- Overlaps: none

### ARC1-F02: Assets that are used and loaded together belong together; feature folders split shared assets badly
- Claim: FS ranks by-purpose folders above by-type and by-feature. By type is easy to search but hides what belongs together. By feature follows teams, not the way the game loads data; a shared asset ends in the folder of the first feature that used it. Addressables groups should mirror the folders.
- Conditions: the argument is about content that is bundled and downloaded. FS does not discuss small games with everything in the build.
- Evidence: E1 (an engineer's opinion, no measurement)
- Overlaps: none

### ARC1-F03: Own assets apart from third-party ones; sandbox apart from production; no spaces in names
- Claim: EB p13-14: third-party content has its own structure, which often cannot be changed, so keep it separate; a root folder named after the project does this (p17). If you change third-party code, version control shows after an update which of your changes were overwritten. Non-production scenes and experiments get their own folder. No spaces in file and folder names (HT: Unity's command line tools have problems with them).
- Evidence: E1
- Overlaps: knowledge/guides/unity-git.md (empty folders, `.gitignore`)

### ARC1-F04: Source files of art tools outside `Assets`
- Claim: SP: keep Maya, 3ds Max, Blender and Photoshop source files outside `Assets`, so that Unity does not import them, and mirror the folder structure.
- Conditions: for teams with an export step. Cost: a second tree and masks or a second repository for people who do not need it.
- Evidence: E1

### ARC1-F05: Reserved folder names and their effect on the build
- Claim (M6/M7 `SpecialFolders`, `script-compile-order-folders`, `assembly-definitions-intro`, `assets-resources-system-load`, `LoadingResourcesatRuntime`, `StreamingAssets`):
  - `Editor`: any number, any depth; scripts go to `Assembly-CSharp-Editor`, not into players; components in it cannot be attached. Below a folder with an `.asmdef` the name loses its effect: the scripts go into that assembly.
  - `Resources`: any number, any depth, also in packages; everything in it and everything it references ships, used or not. A `Resources` folder inside an `Editor` folder does not ship. All are merged; two assets with the same relative path: which one loads is not defined. 10,000 assets take several seconds of start-up on low-end mobile devices; memory for the index grows with the number of objects.
  - `StreamingAssets`: only `Assets/StreamingAssets`, exact spelling; copied unchanged; read-only at run time; on Android and Web `Application.streamingAssetsPath` is a URL, read with `UnityWebRequest`; no `.unity`, `.prefab`, `.asset` files; scripts and DLLs in it are not compiled.
  - `Plugins`: runtime scripts in it compile first, into `Assembly-CSharp-firstpass`, and cannot use types of `Assembly-CSharp`.
  - `Gizmos`, `Editor Default Resources`: only directly below `Assets`; images for `Gizmos.DrawIcon` and files for `EditorGUIUtility.Load`.
  - Ignored by the import: names that start with `.` or end with `~`, `cvs`, `*.tmp`.
- Evidence: E1
- Overlaps: knowledge/rendering-engine/assets-memory.md (`Resources` ships wholesale)

### ARC1-F06: A namespace part with the name of an engine type hides that type
- Claim: with `using UnityEngine;` at the top of the file and a namespace `Game.Camera` anywhere in the referenced code, `Camera.main` inside any `Game.*` namespace is an error (CS0234), because the enclosing namespaces are searched before the `using` directives of the file. With `Game.Cameras` it compiles.
- Mechanism: C# name lookup
- Conditions: hits projects that mirror folders in namespaces and have a folder `Camera`, `Input`, `Animation` and the like
- Evidence: E4 (CP)
- Overlaps: knowledge/coding/new-class.md, "Names" (namespaces mirror the folders; does not mention this trap)

## Findings: assemblies

### ARC1-F07: When the default assembly is enough and what an own assembly gives
- Claim: M6/M7 `assembly-definitions-intro`: one predefined assembly works acceptably for small projects. Drawbacks as code grows: every change recompiles all scripts, every script can use every type, everything compiles for all platforms. BR: assemblies enforce separation of concerns and reduce recompiles. T1, SC: the compile time is the advertised gain, the enforced direction of references the larger one. SC: prototype first, modular structure when the project leaves the prototype phase.
- Conditions: a changed script always causes a code reload in the Editor (M7 `code-reload`); assemblies shorten only the compile before it.
- Evidence: E1; no source gives a number for the time saved
- Overlaps: knowledge/coding/build-settings.md, "Script compile time: assembly definitions"; A01-F20, A05-F16

### ARC1-F08: Tests force the first assembly
- Claim: M7 `test-framework/edit-mode-vs-play-mode-tests`: a test assembly cannot reference `Assembly-CSharp`; code under test must be in a custom assembly.
- Evidence: E1
- Overlaps: knowledge/guides/script-templates.md step 6

### ARC1-F09: Rules for references
- Claim: M6/M7 `assembly-definitions-referencing`: predefined assemblies see every custom assembly with Auto Referenced on; custom assemblies can never reference a predefined one; cycles are errors. T1: references are not transitive.
- Conditions: consequence for a project that starts to split: begin with the code that uses no other project code; third-party scripts without an `.asmdef` are in `Assembly-CSharp` and get out of reach.
- Evidence: E1; not transitive: E4 (CP: `A` uses a member that `B.Mid` inherits from `C.Base`, without a reference to `C`: CS0012)
- Overlaps: A05-F16

### ARC1-F10: Few assemblies along lines of change, not one per folder or feature
- Claim: T1: split by responsibility and stability; do not copy the folder tree; dozens of tiny assemblies make dependencies harder to manage without a real gain in compile time; code that always changes together stays together; introduce one at a time. SC on the other hand recommends many small assemblies. BR: 199 `.cs` files in 14 assemblies below `Assets/Scripts`; one of them, `Gameplay`, holds 137 of the files, because that code is tightly coupled.
- Conditions: no source has a threshold or a measured cost per assembly in a current version. An old Unity issue (assembly definitions slow down common Editor actions, reported for 2018.3, listed as fixed in 2019.1 and 2019.2) was only seen as a search result.
- Evidence: E1, E3 (BR file count from the repository list)

### ARC1-F11: Editor code below an assembly definition needs its own assembly
- Claim: M6/M7 `assembly-definitions-intro`, `-creating`, T1: an `.asmdef` above an `Editor` folder takes those scripts in. Give each such folder an Editor-only `.asmdef`, or an `.asmref` that points to one shared Editor assembly.
- Evidence: E1
- Overlaps: knowledge/authoring/editor-tooling.md, "Where editor code lives" (own asmdef; not the trap)

### ARC1-F12: `internal` is a border only with assembly definitions; `InternalsVisibleTo` for tests
- Claim: without assembly definitions all game code is one assembly, so `internal` hides nothing. With them, `internal` members are out of reach of other assemblies; `[assembly: InternalsVisibleTo("<name>")]` opens them to one named assembly. M6 `assembly-definition-metadata`: put assembly attributes into `AssemblyInfo.cs` next to the `.asmdef`.
- Evidence: E4 (CP: access to an internal field fails with CS1061 and compiles with the attribute)

### ARC1-F13: Dependents compile against reference assemblies, so changes in method bodies do not change what they see
- Claim: Unity 6.6 passes `-refout` to every assembly compile (A05-F10), and the response file of `Assembly-CSharp` references the `*.ref.dll` of the other assemblies. In the probe the reference assembly stayed byte-identical when a method body, a private or an internal method changed, and changed with a public method. With an `InternalsVisibleTo` attribute it also changed with an internal method. MS describes the same rules.
- Conditions: that Unity's build program then really skips the dependents was not run here.
- Evidence: E4 for the reference assemblies (CP; `.rsp` of a local project), E0 for the skipped compile

### ARC1-F14: Options of an assembly definition
- Claim (M6/M7 `class-AssemblyDefinitionImporter`, `assembly-definitions-referencing`, `assembly-definition-includes`, `assembly-definition-file-format`): Auto Referenced off: predefined assemblies neither see it nor recompile with it. Use GUIDs: renaming the assembly keeps references; names and GUIDs cannot be mixed in one list. Override References: list precompiled DLLs by hand, so an update of an unrelated DLL does not recompile this assembly. No Engine References: no `UnityEngine` and `UnityEditor`. Define Constraints: the assembly compiles only when all symbols are set. Version Defines: set a symbol when a package or Unity version is present; valid only inside that assembly. `includePlatforms` and `excludePlatforms` exclude each other.
- Evidence: E1
- Overlaps: A01-F20, A05-F08, A05-F16 (findings only, no rule in `knowledge/`)

### ARC1-F15: What a move into another assembly breaks
- Claim: references to components and ScriptableObject types survive, because assets store the GUID of the script file (M6/M7 `assets-direct-reference`). `[SerializeReference]` data stores namespace, class and assembly name; if the type is not found, the field is `null`, and the data stays in the asset (ScriptReference `SerializationUtility.HasManagedReferencesWithMissingTypes`).
- Conditions: `UnityEngine.Scripting.APIUpdating.MovedFromAttribute` is public in 6000.6.11f1 with the constructor `(bool autoUpdateAPI, string sourceNamespace = null, string sourceAssembly = null, string sourceClassName = null)`; the offline documentation has no page for it. Unity issue reports name it as the way to map moved `[SerializeReference]` types and list bugs with prefab overrides in versions before 2022.2.
- Evidence: E1; constructor E4 (reflection); effect of the attribute not tested
- Overlaps: knowledge/coding/serialized-fields.md (type triple of managed references; not the consequence of a move)

### ARC1-F26: Client, server and shared assemblies per feature did not pay in Boss Room
- Claim: BR (architecture page): the team first split the code into client, server and shared assemblies and went back to assemblies by domain. Reasons: chains of callbacks, client and server classes that are tightly coupled and need bridge classes against cycles, single classes that were simpler than split ones, and Netcode for GameObjects does not support stripping `NetworkBehaviour`s.
- Conditions: both sides built from one Unity project with Netcode for GameObjects. An assembly without engine references for a separate .NET server is another case (F14).
- Evidence: E3 (report of the team)

## Findings: files and version control

### ARC1-F16: Do not write Unity YAML by hand
- Claim: M6/M7 `UnityYAML`: avoid generating or editing Unity YAML files directly, use Unity's API. `yaml-prefab-serialization` names manual work on such files for merge conflicts and for scripts that run outside the Editor. `.asmdef` files are plain JSON and may be edited directly (`assembly-definition-file-format`); `cus-asmdef` recommends the Editor because it validates.
- Evidence: E1
- Overlaps: none in `knowledge/`

### ARC1-F17: `.meta` files, moves and renames
- Claim: M6/M7 `AssetMetadata`: a move or rename outside the Editor must take the `.meta` along, else the asset gets a new ID and every reference to it breaks. `naming-scripts`: Unity finds a `MonoBehaviour` or `ScriptableObject` class also when the file has another name; with several classes in a file it takes the one with the file's name; a partial component can only be attached through the file with its name.
- Evidence: E1
- Overlaps: knowledge/guides/unity-git.md steps 2-3, unity-git-workflow.md steps 1-2; new-class.md, "Names"

## Findings: scenes and prefabs

### ARC1-F18: What belongs in a scene
- Claim: SP: lighting, lightmaps, environment settings and other data of this place belong in the scene, nearly all else in prefabs. A small scene that one person edits may hold everything. Not every object needs a prefab: things that exist once in one scene can stay plain GameObjects. EB p22, HT, SC, AR: split large levels into smaller scenes and load them additively, because one large scene does not work with several editors.
- Conditions: a reference from one scene to an object in another cannot be saved (ScriptReference `EditorSceneManager.preventCrossSceneReferences`), so every split needs another way to connect them.
- Evidence: E1
- Overlaps: knowledge/guides/unity-git-workflow.md step 4, knowledge/coding/scenes.md

### ARC1-F19: Only scenes in the Scene List are in the build
- Claim: M6/M7 `assets-managing-introduction`: Unity puts only the scenes of the Scene List and the assets they reference into the player; exceptions are `Resources`, AssetBundles, content directories and Addressables.
- Evidence: E1

### ARC1-F20: Nesting and variants
- Claim: SP: keep prefab nesting below about 5 to 7 levels (performance, overrides that nobody finds). Variants for the same core with simple differences; a change to the base reaches all variants; not for complex character customization. Edit in Prefab Mode, else the override lands in the wrong prefab or the scene. Everything in a prefab is created with it: attachments that are used now and then are added from a pool.
- Evidence: E1 (experience, no measurement)
- Overlaps: knowledge/authoring/asset-pipeline-prefabs.md, "Prefabs for teams"

### ARC1-F21: File locks for scenes when no work may be lost
- Claim: SP: Smart Merge handles changes to different objects; if lost work is not acceptable, lock files. Git needs Git LFS for locks. SC: name an owner per scene or prefab.
- Evidence: E1
- Overlaps: knowledge/guides/unity-git.md step 5 (Smart Merge)

## Findings: assets loaded at runtime

### ARC1-F22: A direct reference loads everything behind it
- Claim: M6/M7 `assets-direct-reference`: Unity follows all direct references recursively and loads the whole graph with the object that holds them; the same graph goes into the build. A ScriptableObject can serve as a catalogue with direct references.
- Conditions: consequence, stated by T4 as the reason for its design: a catalogue of prefabs with direct references loads all of them. T4 keeps data in the ScriptableObject and the prefab behind an `AssetReference`, loads all definitions by label and the prefab only when needed.
- Evidence: E1

### ARC1-F23: Which way of loading Unity recommends when
- Claim: M6/M7 `assets-managing-introduction`: direct references for small applications with fixed content; `Resources` for prototypes and small projects whose assets are needed all the time; content directories for new projects with local extra content (optional DLC); AssetBundles for existing projects or remote content. Addressables is meant for content that is updated over time; with fixed content in the first download, direct references or `Resources` are the better choice. `LoadingResourcesatRuntime` allows `Resources` for small, always needed content and for a minimal bootstrap.
- Claim: AD: in Unity 6.6 and later, new projects without remote content use the content directory build system of Addressables; AssetBundles for remote delivery and content updates; do not mix, shared dependencies are built twice.
- Conditions: SC recommends Addressables instead of `Resources` for medium and large projects, to load only what is needed. T4 calls its loader too much for a small game. T3: you can start with one group and reorganize later.
- Evidence: E1
- Overlaps: contradicts the general wording in knowledge/rendering-engine/assets-memory.md and knowledge/coding/unity-api-calls.md (see "Contradictions")

### ARC1-F24: One asset in the player and in an Addressables group exists twice
- Claim: AD `convert-prefabs`: a scene in the build copies the data of a prefab it uses, whether the prefab is Addressable or not. M6/M7 `assets-avoid-duplication`: the same for `Resources` and for content builds.
- Evidence: E1
- Overlaps: knowledge/rendering-engine/asset-bundles-content.md (between bundles)

## Findings: packages

### ARC1-F25: Layout and limits of a package of your own
- Claim (M6/M7 `cus-layout`, `cus-asmdef`, `cus-tests`, `cus-location`, `cus-naming`, `cus-samples`, `upm-git`, `upm-embed`): `package.json` (lower case), `Runtime`, `Editor`, `Tests/Editor`, `Tests/Runtime`, `Samples`, `Documentation`. The folder names are only convention: scripts in a package compile only with an `.asmdef`, and only its platform list keeps Editor code out of the build. A package in the project's `Packages` folder needs no manifest entry and lives in the same repository; for several projects put it outside. Tests of a package outside the `Packages` folder run only when it is listed under `testables`. A `package.json` cannot name a Git URL as a dependency. The name has three or four parts, lower case, without `unity`. Export renames `Samples` to `Samples~`.
- Claim: T2: every file and folder needs its `.meta`; an assembly per `Runtime`, `Editor` and test folder; the required fields are name and version.
- Evidence: E1
- Overlaps: knowledge/coding/reuse.md, "Package-first development"

## Contradictions

- **Addressables against `Resources`**: `rendering-engine/assets-memory.md` said that Addressables replaces `Resources` entirely, without a condition (the condition was added while this file was written); `coding/unity-api-calls.md` says to use Addressables and preloading instead of a synchronous `Resources.Load` on interaction paths. The Manual (F23) recommends direct references or `Resources` for fixed content in the first download. Both agree that a `Resources.Load` during play is bad; they differ on what replaces it in a small game: a direct reference.
- **How many assemblies**: SC "many small", T1 "not dozens of tiny ones", BR one large plus small ones (F10).
- **By feature**: FS advises against, T1 and BR split code by domain. No conflict when type rules at the top and domains inside `Scripts`.

## Not verified

- Time saved by assembly definitions, and the cost of each one, in 6000.6 or 6000.7.
- Whether Unity skips dependents when only a method body changed (F13).
- `MovedFrom` for a `[SerializeReference]` type that moved to another assembly (F15).
- SP's limit of 5 to 7 nesting levels: no measurement.
- Whether a package installed by Git URL hides a folder named `Samples` without the tilde.

## Discovered sources
- Content directories: M7 `content-directories-introduction`, `content-directories-examples` (ScriptableObject catalogues with `Loadable<T>`), Unity 6.6 and later
- Script compilation with MSBuild and NuGet packages, experimental in 6.7: M7 `script-compilation-msbuild-unity`

## Excluded
- EB p24-95 (presets, script templates, Asset Manager, Build Automation, choice of a version control system, Unity Version Control): covered by the Git guides or not about structure.
- `.unitypackage` export (T2), Cloud Content Delivery set-up (T3), Addressables menu steps (T3).
- BR's use of a dependency injection container: `coding/dependency-injection.md`.
- MSBuild pipeline: experimental, "not suitable for production use".
