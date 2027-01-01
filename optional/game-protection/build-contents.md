# What is in a build: find it, leave it out, keep it out

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Content that is not in the build cannot be taken from it. This is the one asset measure without a remaining gap, and players do not notice it. Compiled code and debug files: [code in a build](code-exposure.md).

## How content gets in without anyone choosing it

| Way in | Why it ships | Keep it out |
| :--- | :--- | :--- |
| `Resources` folders, also inside packages and plug-ins | Always included, even when nothing refers to them | Move assets out of `Resources`; load by reference or Addressables |
| `StreamingAssets` | Copied unchanged, readable as the original file | Only final delivery files. Never notes, source tables, layered art |
| A serialized reference on a scene object, prefab or `ScriptableObject` | The whole chain behind it comes along. One "all items" list pulls in every unreleased item | Split lists per release; refer to unreleased content only from unreleased content |
| Preloaded Assets in the Player settings | Loaded at start and kept | Review the list for each release |
| Always Included Shaders in the Graphics settings | Ship without a scene using them | Review the list; remove shaders of unreleased effects |
| Addressables groups | A group is built with everything in it, used or not | One group set per release; leave the others out of the build |
| Shared bundles and shared store depots | One unreleased asset in a shared bundle ships with it | Give unreleased content its own bundle and depot |
| Localization tables | A table holds all entries, also those for unannounced quests and items | Separate tables per release. Texts give away more than art |
| Audio banks | A bank contains every event assigned to it; event names tell a story too | Separate banks per release |
| `TextAsset`, CSV and JSON | Ship as plain text | Convert to runtime data at build time and drop columns that only designers need |

A feature that is switched off by a flag, a hidden menu entry or a locked level is still in the build.

## Check the build against a list

Settings and folder rules fail silently. Compare the finished build with an approved list instead, on the build machine, and stop the release on a difference.

1. After a **clean** build (`BuildOptions.CleanBuildCache`), `BuildReport.packedAssets` names each asset that went into the Player. In a build that reuses earlier content the list can be empty: that means not checked, not clean. `BuildReport.GetFiles()` names the files. The template lists `Assets/StreamingAssets`. Files that a package or build script adds (`BuildPlayerContext.AddAdditionalPathToStreamingAssets`) are only in the output: list the `StreamingAssets` folder of the finished build too.
2. Compare with a list in the repository. New entries need a person's yes in the review of that list.
3. Also search the finished files for names that must not appear: code names, unannounced characters, partner names, internal hosts. Search in UTF-8 and UTF-16, and in the names of files, bundles and catalogs.
4. Do the same with the files that you really upload (after the store packaging), because packaging steps copy too.

[BuildContentCheck.cs](templates/BuildContentCheck.cs) does step 1 and 2 for a Player build. Copy it into an `Editor` folder only when the user approved that measure. The files of a failed build stay on disk, so the upload step must depend on the result of the build.

### Tools stay in the Editor, and know what is already public

- **Generators, balancing tools and source tables** lie in an `Editor` folder or an Editor assembly. The game gets only the finished values. In `ProjectSettings/ReleaseCheck.txt` a line such as `editor-only Assets/Balancing/*` lets [ReleaseCheck.cs](templates/ReleaseCheck.cs) stop a release build that contains one of them, script or asset.
- **Telling names:** a line such as `word Falcon` does the search of step 3. It reports a hit and renames nothing. Each spelling needs its own line.
- **List of public versions:** what one public build showed stays known, also after an update. Protection therefore starts with the first public build, demo and playtest included. After publishing, *Tools > Release Check > Last Build Was Published* adds the version, its telling names and the assets that no earlier version had to `ProjectSettings/PublicVersions.txt`. Keep this file private.

Content that is built apart from the Player needs its own compare:

- **Own AssetBundles:** `BuildReport.GetLatestReport()` right after `BuildPipeline.BuildAssetBundles`, then `packedAssets`.
- **Content directories** (6000.7): `BuildReport.contentSummary` or `ContentLayout.json`; `packedAssets` is empty there.
- **Addressables:** turn on the Build Layout report, and take groups of later releases out of the build (*Include In Build*).
- The callbacks for the end of a build do not run for bundles of the Scriptable Build Pipeline, which Addressables uses. Start this compare from your build script.

**Limit of a search:** compressed bundles hide names from a plain text search. Search the uncompressed output, or rely on the asset list for them.

## What to exclude from the originals

What a player's device needs is less than what your tools need:

- Deliver flattened, compressed textures at the size that is shown. Layered files, high-resolution sources and unused channels stay in the art repository.
- Deliver optimized meshes and baked animation clips. Rigs with controls, sculpts and export files stay internal.
- Deliver shader variants that are used. Shader Graph files and include files with comments stay internal.
- Deliver mixed audio. Project files and stems stay internal.
- Deliver the numbers a client needs to show. The balancing table behind them stays internal or on a server.

These steps also make the build smaller, and none of them lowers the quality that players see. A screenshot-sized texture can still be copied; what the copier lacks is the source they need to develop it further.

**Check:** the list compare passes, and the search for forbidden names finds nothing in the uploaded files.
**Undo:** remove the check script. The list is a plain text file without effect on the Player.

*Evidence: [findings](../../research/game-protection/findings/assets.md) S-F01, S-F02, S-F04 to S-F07, S-F09. Localization, audio banks, depots and the list of originals are reasoning.*
