## Git for a Unity project: repository setup

Use when: the user asks to set up or review Git for a Unity project. Day-to-day habits: [Git workflow](unity-git-workflow.md).

Inspect each item, fix what is missing, report what was already fine. Ask before anything that rewrites history, re-saves many assets or must run on every team member's machine.

### Steps

1. **Text serialization.** Check `ProjectSettings/EditorSettings.asset` → `m_SerializationMode: 2` (Force Text), so scenes and prefabs are diffable, mergeable YAML. If not, switch in Project Settings > Editor > Asset Serialization. Switching re-saves every asset: one huge commit on a clean tree, owner approves first.
2. **Visible meta files.** Check `ProjectSettings/VersionControlSettings.asset` → `m_Mode: Visible Meta Files` (older versions: `EditorSettings.asset` → `m_ExternalVersionControlSupport`). A `.meta` holds the asset's GUID and import settings, so every file and folder under `Assets/` needs its `.meta` tracked. List assets whose `.meta` is missing from `git ls-files`.
3. **What to commit.** Only `Assets/`, `Packages/` (`manifest.json`, `packages-lock.json`) and `ProjectSettings/`; Unity regenerates the rest. `.gitignore` (start from GitHub's `Unity.gitignore`; anchor paths to the Unity project folder if it is not the repo root) must cover `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `Build/`, `Builds/`, `*.csproj`, `*.sln`, `.vs/`, `.idea/`, crash dumps (`mono_crash.*`), player builds (`*.apk`, `*.aab`, `*.exe`) and generated Gradle/Xcode projects. Already tracked generated files: `git rm -r --cached <path>` (others' copies vanish on pull; harmless for `Library/`, ask for anything else).
4. **Git LFS for binaries.** Check `.gitattributes` and `git lfs env`. Track with `git lfs track "*.ext"`: textures (`png`, `jpg`, `psd`, `tga`, `tif`, `exr`), audio (`wav`, `mp3`, `ogg`), models (`fbx`, `blend`, `obj`), video (`mp4`, `mov`), fonts (`ttf`, `otf`), `*.unitypackage` (the GitHub template ignores it: keep one rule). An `.asset` file that does not start with `%YAML` is binary (e.g. baked lighting data): track it by path, not `*.asset`. Owner decides: host LFS quota and cost. Binaries already in history need `git lfs migrate import`, which rewrites history and forces everyone to re-clone: never without explicit approval.
5. **Smart Merge for scenes and prefabs.** Committed `.gitattributes` lines: `*.unity merge=unityyamlmerge`, `*.prefab merge=unityyamlmerge`, `*.asset merge=unityyamlmerge`. The driver lives in each clone's Git config, so document it in the README:
   ```
   git config merge.unityyamlmerge.name "Unity SmartMerge"
   git config merge.unityyamlmerge.driver '"<UnityYAMLMerge>" merge -p --force %O %B %A %A'
   ```
   `<UnityYAMLMerge>`: Windows `C:\Program Files\Unity\Hub\Editor\<version>\Editor\Data\Tools\UnityYAMLMerge.exe`, macOS `/Applications/Unity/Hub/Editor/<version>/Unity.app/Contents/Helpers/UnityYAMLMerge`, Linux `~/Unity/Hub/Editor/<version>/Editor/Data/Tools/UnityYAMLMerge`. The path changes with every editor upgrade. Without `--force` it merges only `.unity`, `.prefab` and `.meta`. Unity's manual documents the `git mergetool` form instead (`merge -p "$BASE" "$REMOTE" "$LOCAL" "$MERGED"`); test the driver on a throwaway conflict.
6. **Empty folders.** Git does not track them: the folder's `.meta` gets committed alone and Unity deletes it on other machines. Add a `.gitkeep`, or create folders only when they get content.
