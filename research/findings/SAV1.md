# SAV1: Saving scene objects, blocks of several systems, save slots

- URL: own measurements and tests; public pages per finding
- Retrieved: 2026-12-27; Unity 6000.7.1f1
- License: own code
- Status: done

Setup: Windows 10 x64 release players (IL2CPP Master, CoreCLR), i7-5930K, GTX 1080 Ti (driver 32.0.15.7640), D3D12, 32 GB; Unity 6000.7.1f1, URP 17.7. Garbage is counted on CoreCLR: an IL2CPP release player reads only the growth of its heap, which hides small garbage; files on an NVMe drive, in the cache of the system. The printed `SaveParts`, `SavedObject`, `SaveRegistry`, `SavedWorld`, `SaveSlots`. Tables: `numbers/save-data.md`.

## Findings

### SAV1-F01: Create all objects first, then remove, then hand out state and references: loading works in the running scene
- Claim: an object in both keeps its instance, one only in the save is spawned, one spawned later goes; references in both directions, to placed, spawned and child objects are right after loading.
- Evidence: test in both players with a save, changes, load; the same after a reload of the scene.

### SAV1-F02: Damaged files are refused without an exception
- Claim: 300 files with one changed byte and one file cut off at every 97th byte, given to the reader past the checksum: 0 exceptions, no cut file accepted.
- Conditions: lengths and counts are checked by the reader against what is left of the block. A changed byte that is still a valid value is loaded: only the checksum of the file finds that.
- Evidence: player test.

### SAV1-F03: Blocks that nobody claims must stay in the save
- Claim: a save loaded and saved again by a build that lacks one prefab and one system still held the 300 objects and the state of the system.
- Evidence: player test.

### SAV1-F04: `OnValidate` can give copies a new id and leave the original its own
- Claim: duplicate in a scene, copied scene file, both open at the same time, prefab instance: ids as the page says, given one editor tick later (`EditorApplication.delayCall`), because values set in `OnValidate` during a load are not marked for saving; the build check refuses an instance without its own id and two prefabs with the same number.
- Evidence: Editor test. Callbacks: [Build.IProcessSceneWithReport.OnProcessScene](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Build.IProcessSceneWithReport.OnProcessScene.html), [Build.IPreprocessBuildWithReport.OnPreprocessBuild](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Build.IPreprocessBuildWithReport.OnPreprocessBuild.html).

### SAV1-F05: `OnDestroy` cannot tell "removed by play"
- Claim: it runs on scene unload and at quit, and only for objects that were active before.
- Evidence: [MonoBehaviour.OnDestroy](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/MonoBehaviour.OnDestroy.html).

### SAV1-F06: A `CharacterController` that is on keeps its old place when the Transform is set
- Claim: the next `Move` goes on from the old place, unless it was off while the place was set, or `Physics.SyncTransforms` ran in between.
- Evidence: player test; [Physics.SyncTransforms](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Physics.SyncTransforms.html).

### SAV1-F07: `NavMeshAgent.Warp` for a jump
- Evidence: [AI.NavMeshAgent.Warp](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AI.NavMeshAgent.Warp.html).

### SAV1-F08: A slot menu that reads only the front block of each file takes about a quarter of the time
- Conditions: 100 files of 1 MB in the cache of the system; on a cold drive the whole files cost more than in the table.
- Evidence: `numbers/save-data.md`, "Slots".

### SAV1-F09: A small copy on the GPU, `AsyncGPUReadback` and an encoder on a worker keep the picture of a slot off the main thread
- Claim: `EncodeArrayToJPG` may run on a worker, `EncodeNativeArrayToJPG` is for the main thread only.
- Evidence: [ImageConversion.EncodeArrayToJPG](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ImageConversion.EncodeArrayToJPG.html), [ImageConversion.EncodeNativeArrayToJPG](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ImageConversion.EncodeNativeArrayToJPG.html), [Rendering.AsyncGPUReadback](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Rendering.AsyncGPUReadback.html); times in `numbers/save-data.md`, "Slots".

### SAV1-F10: Edge cases of the world block
- Claim: an id that now belongs to another prefab is spawned anew; an object destroyed without `Remove` is reported and leaves the save readable; a slot of which only the backup is left is listed and loads; NaN and infinity are refused at writing; a part number used twice throws at the start.
- Evidence: player tests `save same_id_other_prefab`, `save destroyed_without_remove`, `slots only_backup_left`; the last two are read from the code.
