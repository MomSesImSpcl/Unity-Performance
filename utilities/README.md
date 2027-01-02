# MomSesImSpcl Utilities

Extension methods, data types, components and editor helpers for Unity, as the UPM package `com.momsesimspcl.utilities`. Everything is in the `MomSesImSpcl.Utilities` namespace (editor code in `MomSesImSpcl.Utilities.Editor`).

## Contents

All paths are under [`Packages/com.momsesimspcl.utilities`](Packages/com.momsesimspcl.utilities).

| Area | Where |
|---|---|
| Numeric, vector, quaternion and color extensions (`FloatExtensions`, `Vector3Extensions`, `ColorExtensions`, …) | `Runtime/Extensions` |
| Collection, string and reflection extensions (`IListExtensions`, `SpanExtensions`, `StringExtensions`, `TypeExtensions`, …) | `Runtime/Extensions` |
| Unity object and UI extensions (`TransformExtensions`, `CameraExtensions`, `GameObjectExtensions`, `RectTransformExtensions`, TMP and Selectable helpers) | `Runtime/Extensions` |
| Data types: `SelectableList`, `Optional`, `SerializedTuple`, `ShuffleBag`, `WeightedShuffleBag`, `ObservableDictionary`, `PooledArray`, `InterfaceReference`, … | `Runtime/Data` |
| Utilities: random helpers on `Unity.Mathematics.Random` (`SharedRandom`, `RandomExtensions`), `MathUtility`, `Easing`, `DebugDraw`, `PlayerLoopHelper`, `PlatformDetector`, logging (`UnityLogger`, `RichTextColor`) | `Runtime/Utilities` |
| Components: `Letterbox`, `CameraHelper`, `FPS`, `TransformViewer`, `EditorComponent`, `InspectorComment`, … | `Runtime/Components` |
| Attributes and editor helpers: `[EditorTooltip]` and `[EditorHeader]` (texts that never get into a build), `[AsEnum]`, `[ChildLabel]`, `[ElementName]`, `[TupleLabels]`, drawers for `Optional`, `SelectableList` and `InterfaceReference`, the editor `ProgressBar`, build-time stripping of `EditorComponent`s | `Runtime/Attributes`, `Editor` |

## Requirements and installation

Unity 6000.6 or newer. The only required dependency is `com.unity.mathematics`.

Package Manager → *+* → *Add package from git URL*:

```
https://github.com/MomSesImSpcl/Unity-Handbook.git?path=/utilities/Packages/com.momsesimspcl.utilities
```

To pin a release, add its tag:

```
https://github.com/MomSesImSpcl/Unity-Handbook.git?path=/utilities/Packages/com.momsesimspcl.utilities#utilities-v5.0.1
```

The package had a repository of its own, `MomSesImSpcl/Utilities`, up to 5.0.1. That repository is gone and its address no longer works: replace it with the one above.

## Assemblies and optional integrations

Reference `MomSesImSpcl.Utilities` from your asmdef, and `MomSesImSpcl.Utilities.Editor` for the editor helpers. Code that needs an optional Unity package (uGUI/TextMeshPro, Animation, Particle System) compiles when that package is installed.

Optional integrations compile only when their plugin is installed:

| Assembly | Plugin |
|---|---|
| `MomSesImSpcl.Utilities.Netcode` | Netcode for GameObjects (`com.unity.netcode.gameobjects`) 2.11.0 or newer; older versions don't compile on Unity 6000.6 |
| `MomSesImSpcl.Utilities.FMOD` | FMOD for Unity as the package `com.fmod.fmod-for-unity.v204` (the 2.04 tarball from fmod.com), `com.fmod.fmod-for-unity` or `com.firelight.fmod-for-unity`, version 2.3.0 or newer. For a folder install in `Assets/Plugins/FMOD` (Asset Store 2.03), add `FMOD` to *Player Settings → Scripting Define Symbols*; remove it again if you remove FMOD. |
| `MomSesImSpcl.Utilities.Odin.Editor` | Odin Inspector (`ODIN_INSPECTOR`): a `[ChildLabel]` drawer for Odin, and `[EditorTooltip]` and `[EditorHeader]` shown like Unity's own (5.1.1 or newer). Odin sets the define itself, but it stays after Odin is removed: remove it from *Scripting Define Symbols* together with Odin, or this assembly fails to compile. |

`[AsEnum]` also works on fields of any struct that converts to and from an integer, with no setup. The other plugin helpers of v4 were dropped; [MIGRATION.md](Packages/com.momsesimspcl.utilities/MIGRATION.md) (*Third-party integrations*) lists what to use instead.

## Design rules

The code follows the [Unity Handbook](../README.md) rules: zero GC allocations on hot paths, and Unity or .NET built-ins first, so a helper exists only where the platform has none. Package-specific rules, such as one namespace per assembly, are in [AGENTS.md](AGENTS.md).

The package does not depend on the handbook plugin: it builds, runs and is extended without it. With the plugin installed in Claude Code, its `find_helper` tool also indexes this package, and its opt-in package-first mode automates the steps in [Extending from your project](#extending-from-your-project).

## Tests

Open the folder `utilities` in Unity (it is a Unity project with the package embedded) and run *Window → General → Test Runner*:

- **EditMode:** `MomSesImSpcl.Utilities.Tests.Editor`, plus `MomSesImSpcl.Utilities.Tests.Performance` when `com.unity.test-framework.performance` is installed.
- **Integrations:** `MomSesImSpcl.Utilities.FMOD.Tests` (EditMode) and `MomSesImSpcl.Utilities.Netcode.Tests` (PlayMode) compile only when FMOD or Netcode for GameObjects is installed in the project.

Every pull request that changes this folder also runs the EditMode tests in CI ([AGENTS.md](AGENTS.md)).

To run them in another project, add `"testables": ["com.momsesimspcl.utilities"]` to its `Packages/manifest.json`.

## Extending from your project

To add to or fix the package while you work on a game, edit it in place instead of in a separate checkout:

1. Add this repository as a git submodule outside `Packages/` (the package is in a subfolder): `git submodule add https://github.com/MomSesImSpcl/Unity-Handbook.git External/Unity-Handbook`. In `Packages/manifest.json`, set `"com.momsesimspcl.utilities": "file:../External/Unity-Handbook/utilities/Packages/com.momsesimspcl.utilities"`. Unity uses a `file:` package in place, so edits take effect directly. If the project uses knowledge-index, list its own document folders in a `knowledge-index.json` at its root (`{ "folders": ["Docs"] }`); otherwise a search also finds the handbook's pages in the submodule, a second time beside the plugin's.
2. In `Packages/com.momsesimspcl.utilities`, create a branch, make the change with tests, and commit. Commit the updated submodule in your project too, so every machine uses the same package commit.
3. Push the branch to your fork; your project keeps using it. With write access to this repository, open a pull request instead, following [AGENTS.md](AGENTS.md). Before the next change, merge upstream `main` into it.

Never edit the copy in `Library/PackageCache`: Unity replaces it.

## Contributing

Only the owner and collaborators add to the package; the license lets everyone else use, change and extend a copy. The rules are in [AGENTS.md](AGENTS.md): it links the shared coding standards and lists what is specific to this package.

## Upgrading from v4

See [MIGRATION.md](Packages/com.momsesimspcl.utilities/MIGRATION.md) for every API change and the upgrade steps, and [CHANGELOG.md](Packages/com.momsesimspcl.utilities/CHANGELOG.md) for the changes per version.

## License

[MIT](LICENSE).
