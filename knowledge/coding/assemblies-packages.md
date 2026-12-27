# Assemblies and packages: `.asmdef` options, splitting an existing project, layout of an own package

For platform-specific or optional code in its own assembly, client and server assemblies, rules shared with a server, `Auto Referenced`, `Override References`, `Define Constraints`, `Version Defines`, moving existing scripts into assembly definitions, and creating a custom package (UPM, `package.json`). When an own assembly is worth it, and which way references point: [project structure](project-structure.md#assembly-definitions-when-to-split-and-which-way-references-point).

## Assembly definition options: Auto Referenced, No Engine References, constraints

Leave the defaults unless the case applies:

| Option (JSON key) | Set it when | Watch out |
| --- | --- | --- |
| Auto Referenced off (`"autoReferenced": false`) | only other own assemblies use this one: `Assembly-CSharp` no longer recompiles with it | scripts without an `.asmdef` cannot use it any more |
| No Engine References (`"noEngineReferences": true`) | rules that also run on a .NET server or in a tool: the compiler proves that they are free of Unity | no `Vector3`, `Mathf`, `Debug`, `MonoBehaviour` or ScriptableObject in it |
| Platforms (`includePlatforms` or `excludePlatforms`, never both) | code or an SDK for some platforms only | the assembly does not exist on the others: code that compiles there may list it, but use its types only inside `#if`. For more than a few calls, put an interface into a lower assembly and register the implementation with a static `[RuntimeInitializeOnLoadMethod]` method in the platform assembly; in a package or DLL also `[assembly: AlwaysLinkAssembly]`, or stripping can remove it |
| Version Defines (`versionDefines`) with Define Constraints (`defineConstraints`) | code for a package that may be missing: the version define sets a symbol when the package is installed, the constraint compiles the assembly only then | the symbol is valid only inside this assembly, not in the ones that use it |
| Override References (`"overrideReferences": true` and `precompiledReferences`) | the project has many DLLs that change: the assembly then recompiles only for the listed ones | every DLL it uses must be listed, with `.dll` |
| Use GUIDs (references as `"GUID:..."`) | the Editor writes the references: a renamed assembly keeps them | never mix names and GUIDs in one list; when you write the file as text in a project without a convention, use names, which people can read |

An assembly for an optional package, here Addressables:

```json
{
    "name": "Company.Game.Content.Addressables",
    "references": ["Company.Game.Content", "Unity.Addressables", "Unity.ResourceManager"],
    "defineConstraints": ["GAME_HAS_ADDRESSABLES"],
    "versionDefines": [
        { "name": "com.unity.addressables", "expression": "2.0.0", "define": "GAME_HAS_ADDRESSABLES" }
    ]
}
```

`"2.0.0"` means that version or newer; `[1.0,2.0)` is a range; no spaces.

## Client and server code in multiplayer projects

Do not split every feature into a client, a server and a shared assembly when both sides are built from one Unity project with Netcode for GameObjects. Unity's Boss Room sample did so and went back to assemblies by domain: client and server classes of one feature are tightly coupled and needed bridge classes to avoid cycles, and `NetworkBehaviour`s cannot be stripped from one side anyway. Large components are two classes in the same assembly there, small ones a single class. An assembly of its own is worth it for rules and messages that a separate .NET server also compiles.

## Split an existing project into assemblies

Only when the user asked for it or agreed. One assembly at a time, each in its own commit, and a compile between two steps.

1. **Start at the bottom**: helpers and rules that use no other project code. An own assembly cannot reference `Assembly-CSharp`, so everything it uses has to move first or with it, third-party scripts too.
2. **Put the `.asmdef` into the folder that already holds the scripts.** Scripts elsewhere join it with an Assembly Definition Reference (`.asmref`), so no file has to move.
3. **List the packages it uses** (`Unity.InputSystem`, `Unity.TextMeshPro` and so on): `Assembly-CSharp` saw them all by itself, an own assembly sees only what it lists.
4. **Give every `Editor` folder below it an Editor-only assembly** ([why](project-structure.md#editor-code-and-assembly-definitions)).
5. **Cycles**: do not solve them by merging everything again. See [moves against coupling](refactoring.md#moves-against-coupling).

What breaks without a compile error, because the assembly name is stored as text. Search for it before the move:

- **`[SerializeReference]` data**: scenes, prefabs and assets store the assembly name with the class. If the type is not found there, the field is `null` after loading; the data stays in the file. `[MovedFrom(true, sourceAssembly: "Assembly-CSharp")]` (`UnityEngine.Scripting.APIUpdating`) maps it: the engine reads the attribute when it loads such data. There is no reference page for it, and users report overrides on prefab instances that stayed lost. Try it under version control on one asset and one prefab instance with overrides; if the field stays `null`, also give the old `sourceNamespace` and `sourceClassName`. Save all affected assets again (`AssetDatabase.ForceReserializeAssets`) before you remove it. Check with `SerializationUtility.HasManagedReferencesWithMissingTypes`.
- **UnityEvent listeners set in the Inspector** whose method takes an asset or component of a moved type: the type name is stored with the assembly, and the listener is skipped without an error. Search scenes, prefabs and assets for `m_ObjectArgumentAssemblyTypeName` with `Assembly-CSharp` and select the method again.
- **Names in code and settings**: `Type.GetType("X, Assembly-CSharp")`, `<assembly fullname="Assembly-CSharp">` in `link.xml` ([stripping](build-settings.md#managed-stripping-and-linker-files)), save files that contain type names.

References to components and ScriptableObject classes survive: they use the ID in the `.meta` file, not the assembly.

## Create a package of your own: when and layout

Worth it when a second project uses the code, or the project works [package-first](reuse.md#package-first-development). Inside one project an assembly gives the same border without a manifest, a version and a changelog.

- **Where**: `Packages/com.company.name/` in the project while only this project uses it: same repository, no entry in `manifest.json`. Used by several projects: a repository of its own, added by Git URL or as a submodule.
- **Name**: `com.company.name`, lower case, without `unity` in it.
- **Layout**, as Package Manager > `+` > Create package makes it:

```
com.company.name/
  package.json            name and version are required
  README.md  CHANGELOG.md  Third Party Notices.md
  Runtime/                Company.Name.asmdef
  Editor/                 Company.Name.Editor.asmdef, Editor only
  Tests/Editor/           Company.Name.Editor.Tests.asmdef
  Tests/Runtime/          Company.Name.Tests.asmdef
  Samples/  Documentation/
```

- Add `LICENSE.md` yourself, or set `license` in `package.json`.
- **`Runtime`, `Editor` and `Tests` are only a convention in a package** (`Resources` and names ending with `~` keep their effect): scripts compile only below an `.asmdef`, and only its platform list keeps `Editor` code out of the build.
- **Nothing from the project**: a package cannot use `Assembly-CSharp` and must not reference the game's assemblies. What it needs from the game comes in as an interface, a delegate or a parameter.
- **Dependencies** on other packages stand in `package.json`, and the assemblies in the `.asmdef`: both are needed. A `package.json` cannot name a Git URL: the project's `manifest.json` has to list such a package itself.
- **Every file and folder needs its `.meta`** in the repository, except names that start with `.` or end with `~` and what is inside such folders. An installed package is read-only, so Unity cannot create a missing one there.
- **Tests** of a package outside the project's `Packages` folder run only when the project's `manifest.json` lists it under `testables`.
- **Samples and documentation**: exporting the package renames `Samples` to `Samples~`, which hides it until someone imports it. A package added by Git URL or as a submodule is never exported: name the folder `Samples~` in the repository and use that name for `path` in `package.json`. Rename `Documentation` to `Documentation~` yourself before you share the package.
- **A package from a registry is read-only.** To change one, copy it into `Packages/`: that copy wins over the installed version and gets no updates.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/script-compilation/assembly-definition-files, https://docs.unity3d.com/6000.6/Documentation/Manual/class-AssemblyDefinitionImporter.html, https://docs.unity3d.com/6000.6/Documentation/Manual/assembly-definition-includes.html, https://docs.unity3d.com/6000.6/Documentation/Manual/cus-layout.html, https://docs.unity3d.com/6000.6/Documentation/Manual/upm-git.html, https://mp-docs.dl.it.unity3d.com/netcode/2.2.0/learn/bossroom/bossroom-architecture/
