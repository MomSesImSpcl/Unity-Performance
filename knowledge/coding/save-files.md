# Save files on the disk: commit, platforms, when to save

Detail page of [save data](save-data.md), which has the code (`SaveFile`, `AutoSave`).

## Writing without losing the old save

- **Never write into the live file** (`File.WriteAllBytes(path)`, `FileMode.Create` on the save itself, delete and then move): it is empty or half written until the last byte, and a crash there loses both states ([kill tests](../../numbers/save-data.md#killed-while-saving)). Write a temp file **in the same folder**, flush it, then swap it in.
- **Swap**: `File.Replace(tmp, path, bak)`; for the first save, when `path` does not exist yet, `File.Move(tmp, path)`. `File.Replace` throws `FileNotFoundException` without a target, `File.Move` throws `IOException` on an existing one, and an overload that overwrites is not in .NET Standard 2.1. In another folder on another drive `File.Move` silently becomes copy and delete.
- **Always pass a backup name.** With `null` Windows can fail in a way that leaves no file under the save's name.
- **`FileStream.Flush(true)` before the swap**, for every save the player would miss. `File.WriteAllBytes`, `Flush()` and `Dispose()` only hand the bytes to the system: after a power cut the new name can point to missing or zeroed data. Without the flush only a power cut or system crash is a risk, not a crash of the game; skip it for a rolling autosave the player can lose.
- **The flush is not a guarantee**: IL2CPP and Mono report no failed flush (a full disk does throw, from `Write`), and on Apple systems IL2CPP's flush can stop at the drive's cache. The checksum and the backup cover that: keep both.
- **The target can be open elsewhere** (virus scanner, search indexer, cloud client): `File.Replace` then throws `IOException` and both files stay as they were. Try again a few times with a short pause on the worker, then report it.
- **Loading**: take the main file if its checksum is right, else the backup; a whole temp file with a higher save counter is an unfinished swap, finish it. Decide by the counter in the header, not by file times: cloud tools and copies change them. Move a damaged main file aside before the next save, or that save pushes it over the good backup.
- **Never overwrite a file you refused** (damaged, or from a newer version of the game): keep it under another name and tell the player.

## Where and when, per platform

Read `Application.persistentDataPath` on the main thread and keep it: a worker may not call it.

| Platform | Folder | What to know |
| --- | --- | --- |
| Windows, macOS, Linux | per user | Save in `Application.wantsToQuit` or `OnApplicationQuit` and wait for the worker there: background threads die with the process. |
| iOS | `Documents`, in the device backup | Files that can be downloaded or computed again do not belong there: `temporaryCachePath`, or `iOS.Device.SetNoBackupFlag(path)` again after every save, because each swap makes a new file. |
| Android | external files folder of the app | Auto Backup covers at most 25 MB per app and stops completely above it: keep caches, logs and downloads out of the folder. |
| Web | memory, copied to IndexedDB | [below](#web) |
| tvOS | none, the path is empty | `PlayerPrefs` for small data, else a cloud service. |
| Consoles | no plain files | Save through the platform's own system; Unity's public API is `com.unity.platformtoolkit` (write named files, then `Commit`). Keep format, header and worker, and put only read, write, delete and list behind an interface. |

Deinstalling the game deletes the folder on iOS and Android.

- **Mobile: `OnApplicationPause(true)` is the last certain call.** The system freezes the app within seconds and may kill it without another callback; `OnApplicationQuit` often never comes. Capture and write before that method returns; a save still running on a worker is lost (the old one survives). Phone calls and the control centre send the same event, so keep it well under a second.
- **Save at events that matter** (checkpoint, level end, purchase, menu closed) and on a timer in between, not per change and not only at quit.

## Web

- Set `config.autoSyncPersistentDataPath = true` in the page template: it is off by default, and without it files written by C# never reach IndexedDB unless a `.jslib` calls the deprecated `JS_FileSystem_Sync`.
- The copy runs after the frame, C# gets no result, and errors (quota, private window) are swallowed. For a "saved" message write a `.jslib` function that calls `FS.syncfs(false, callback)`.
- Every copy walks all files under the path and stores each changed file whole: few, small files.
- There is no quit event and no managed thread: save when the state changes, on the main thread, and keep it small. An awaited `Task.Run` never starts.
- The storage belongs to the page's address: the same game under another URL starts without saves.

## PlayerPrefs

For a handful of settings only: no version, checksum, backup, list of keys or common commit of several keys, 1 MB in total on Web, and on Windows it lies in the registry, where cloud sync and a player's backup of the save folder miss it. Values are kept in memory until `Save()` or `OnApplicationQuit`; call `Save()` when the settings screen closes and in `OnApplicationPause(true)`. It writes on the main thread and can hitch, so never during play.
