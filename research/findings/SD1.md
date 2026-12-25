# SD1: Save data, serialization and persistent game state

- URL: several, listed per finding
- Retrieved: 2026-12-25; version/revision: per finding; local bits are Unity 6000.7.1f1
- License: per finding
- Status: done

Method: IL of the shipped class libraries (`MonoBleedingEdge/lib/mono/unityaot-win32|linux|macos/mscorlib.dll`, dumped with the Editor's own `ikdasm`), the shipped `il2cpp/libil2cpp` C++ sources, the shipped Web build tools, UnityCsReference tag 6000.7.1f1 (ad217d70), dotnet/runtime tag v10.0.0 and the CoreCLR player's native binaries. No Unity player was run for this file: behaviour read from code is E1/E4 as marked, everything timed is cited from other findings.

## Findings

### SD1-F01: `File.Replace` is the only atomic overwrite a Unity 6.7 script has: it calls `ReplaceFileW` on Windows and `rename` on Unix; `File.Move` has no overwrite overload and refuses an existing target
- Topics: unity-compat, interop-unsafe, concurrency
- Claim: in the class library that IL2CPP converts, `File.Replace(src, dst, backup)` goes to `FileSystem.ReplaceFile`. Windows: `ReplaceFileW(dst, src, backup, flags, 0, 0)` with flags 0, or 2 (`REPLACEFILE_IGNORE_MERGE_ERRORS`) when `ignoreMetadataErrors` is true. Linux, macOS, Android, iOS and Web: with a backup name `unlink(backup)`, `link(dst, backup)` (or a byte copy, F03), then `rename(src, dst)`; without a backup name `stat(dst)` and `rename`. `File.Move(src, dst)` is `MoveFileExW` with only `MOVEFILE_COPY_ALLOWED` on Windows, and on Unix `rename` only when `dst` does not exist, else `link`, which fails with "exists". CoreCLR players (.NET 10) run the same design (`FileSystem.Windows.cs:88`, `FileSystem.Unix.cs:122`); the `File.Move(src, dst, overwrite)` overload exists only there and is not in .NET Standard 2.1.
- Mechanism: a rename swaps the directory entry in one step, so a reader sees the old or the new file, never a half-written one. A write into the live file (`File.WriteAllBytes(path)`, `FileMode.Create`) truncates it first and has no old version left when the process dies.
- Conditions: `File.Replace` throws `FileNotFoundException` when `dst` does not exist, on both systems. So the first save of a slot needs `File.Move(tmp, dst)`, every later one `File.Replace(tmp, dst, bak)`. Same directory for all three names: `ReplaceFileW` requires one volume, and `File.Move` across volumes silently becomes copy plus delete (not atomic) on both systems.
- Applies to: IL2CPP and Mono (Mono class library), CoreCLR (.NET 10); all platforms with a file system
- Unity 6.7: available as is
- Evidence: E4 (IL of `FileSystem::ReplaceFile`, `MoveFile`, `LinkOrCopyFile`, `File::Move` in `unityaot-win32` and `unityaot-linux`; the `macos` and `linux` libraries declare the same P/Invokes); E1 (dotnet/runtime v10.0.0, MIT)
- Overlaps: none

### SD1-F02: always give `File.Replace` a backup name: with `null`, one documented `ReplaceFileW` failure leaves no file under the save's name, and with a backup the old save can end up only under the backup name, so the loader must try main, backup, then temp
- Topics: unity-compat, concurrency
- Claim: Microsoft documents three partial failures. 1175: the old file could not be removed, both files keep their names. 1176: the new file could not be renamed; with a backup name both keep their names, without one the replaced file no longer exists and only the replacement (temp) file is left. 1177: the new file could not be moved; the old file exists only under the backup name. Every other error leaves both files as they were. The Mono class library and .NET turn all of these into a plain `IOException` whose `HResult` holds the code.
- Mechanism: `ReplaceFileW` is several renames plus a merge of attributes, ACLs and streams, not one atomic step. The documentation promises names after an error, not atomicity after power loss.
- Conditions: never delete the temp file in a `catch` before the main file was checked. Load order: main, then backup, then a temp file that passes its checksum; take the first valid one. The replacement (temp) file is opened without any sharing mode, so a virus scanner or sync client that still has the fresh temp file open gives a sharing violation: retry a few times with a short delay on the worker thread, then report. `ReplaceFileW` keeps the old file's creation time, ACLs and attributes; if the merge fails (for example no `WRITE_DAC` right), pass `ignoreMetadataErrors: true`.
- Applies to: Windows, all backends
- Unity 6.7: available as is
- Evidence: E1 (MicrosoftDocs/sdk-api `nf-winbase-replacefilew.md` at 656e9656, CC BY 4.0); E4 (IL: error goes through `Win32Marshal.GetExceptionForWin32Error`)
- Overlaps: none

### SD1-F03: with a backup name `File.Replace` hard-links the old save on Unix, and copies it byte for byte where links are not possible (Android's external files folder, exFAT); on every Unix system the save's name never disappears
- Topics: unity-compat
- Claim: `LinkOrCopyFile` tries `link` and falls back to a stream copy on EXDEV, EACCES, EPERM, ENOTSUP, EMLINK and ENOSYS. The main name is only touched by the final `rename`. So on Unix the 1176/1177 states of F02 do not exist; the one weak moment is the backup: it is unlinked before the new one is made, so a crash there leaves main plus temp and no backup.
- Mechanism: a hard link is a second name for the same data and costs no data write; the copy rewrites the whole old save (write amplification 2x) and is not flushed.
- Conditions: `Application.persistentDataPath` on Android is `getExternalFilesDir` (F08), served through FUSE, where hard links are normally refused, so expect the copy there (not run). To avoid it on big files, use two alternating slot files instead of a backup (F06), or keep the backup by rename: `Move(main, bak)` then `Move(tmp, main)`, with a loader that accepts "only bak exists".
- Applies to: Linux, macOS, Android, iOS, Web (Mono class library and .NET 10)
- Unity 6.7: available as is
- Evidence: E4 (IL `FileSystem::ReplaceFile`, `LinkOrCopyFile` in `unityaot-linux`; `libil2cpp/os/ClassLibraryPAL/pal_io.cpp:466,570`); E0 for the Android FUSE behaviour
- Overlaps: none

### SD1-F04: `FileStream.Flush(true)` does reach the disk API on every backend, but on IL2CPP and Mono its result is thrown away: a failed flush raises no exception, so the checksum and the backup have to cover it
- Topics: unity-compat, interop-unsafe
- Claim: `Flush()` and `Dispose()` only write the managed buffer to the OS. `Flush(true)` also calls `MonoIO.Flush`, which is `FlushFileBuffers` on Windows and `fsync` on every Unix target in libil2cpp. The IL calls it and then executes `pop`: the `bool` and the error code are ignored. Failed writes (disk full, quota) do throw, from `MonoIO.Write`. In a CoreCLR player the failure of the flush throws an `IOException` (Windows ignores only "access denied" on read-only handles; Unix ignores EROFS, EINVAL, ENOTSUP).
- Mechanism: the class library treats the flush as best effort. On Unix `close()` errors are ignored too (`os/Posix/File.cpp:796`). Reading the temp file back does not help: the read is served from the same OS cache, so it proves the content, not that the drive has it (derived).
- Conditions: `File.WriteAllBytes` and `StreamWriter` never flush to disk. Without the flush the rename can reach the disk before the data does, which after a power loss gives a file with the right name and wrong or zero content (F05). A process crash alone does not lose written bytes: the OS still has them.
- Applies to: IL2CPP, Mono; CoreCLR differs as stated
- Unity 6.7: available as is
- Evidence: E4 (IL `FileStream::Flush(bool)` in `unityaot-win32` and `unityaot-linux`; `il2cpp/libil2cpp/os/Win32/File.cpp:538`, `os/Posix/File.cpp:1083`); E1 (`FileStreamHelpers.Windows.cs:39`, `FileStreamHelpers.Unix.cs:40` at dotnet/runtime v10.0.0; the "errors are swallowed on Unix" bug of early .NET 10 was fixed in 10.0.14, PR 135261, and 6000.7.1f1 ships 10.0.17, V44)
- Overlaps: none

### SD1-F05: temp file, `Flush(true)`, rename gives "old or new, never half" after a power loss; without the flush the file system decides, and no C# API can flush the directory entry, so the newest save may vanish but the older one stays whole
- Topics: unity-compat, concurrency
- Claim: SQLite's rules for real disks: sector writes are not atomic, a file's size can reach the disk before its content (an appended area may hold garbage), and the only ordering tool is a flush between two steps. SQLite therefore flushes the journal before it touches the database and also syncs the directory on Unix. ext4 (Linux default) detects "write temp, rename over" and "truncate, rewrite" and writes the data out before the rename commits (`auto_da_alloc`, on by default), so ext4 hides a missing flush; other file systems need not.
- Mechanism: the rename is metadata. A journaling file system keeps metadata consistent, not file content. With the flush done first, the metadata step that follows can only point to complete data. If the rename itself is not yet on disk, the old directory entry still points to the old, complete file.
- Conditions: flush every save that matters; skip it only for saves the player can lose (a rolling autosave next to a flushed manual save). Durability is best effort anyway: drives may report a flush early (SQLite names consumer USB sticks and drives), and Apple calls even `F_FULLFSYNC` best effort. A checksum plus a second file is what covers the rest.
- Applies to: all platforms with a file system
- Unity 6.7: available as is
- Evidence: E1 (sqlite.org `atomiccommit.html` sections 2, 5.2, 6.2, 9.2, `howtocorrupt.html` 3.1, public domain; kernel.org `admin-guide/ext4.html`; Apple "Reducing disk writes"); E0 for the Unity player itself (probe P1)
- Overlaps: none

### SD1-F06: on Apple systems IL2CPP's `Flush(true)` is a plain `fsync`, which only reaches the drive's cache; a CoreCLR Mac player asks for `F_FULLFSYNC`
- Topics: unity-compat
- Claim: `libil2cpp/os/Posix/File.cpp:1091` calls `fsync(fd)` on every Unix target; `F_FULLFSYNC` and `F_BARRIERFSYNC` appear nowhere in the shipped sources. .NET's `SystemNative_FSync` calls `fcntl(fd, F_FULLFSYNC)` on macOS and falls back to `fsync`; the machine code in the CoreCLR Mac player's `libSystem.Native.dylib` does exactly that (command 51, then `fsync`).
- Mechanism: Apple documents that `fsync` moves data to the drive while the drive may keep and reorder it; `F_BARRIERFSYNC` adds ordering, `F_FULLFSYNC` waits for the permanent write.
- Conditions: matters for sudden power loss (desktop Macs, dead batteries), not for a crash or kill of the game. Apple advises against frequent full flushes. The cheap answer is the checksum and backup of F02, not a native plugin; a native `fcntl(fd, F_BARRIERFSYNC)` helper is an option for a game that must not lose the last save.
- Applies to: IL2CPP on macOS, iOS, tvOS, visionOS; CoreCLR on macOS
- Unity 6.7: available as is
- Evidence: E4 (`il2cpp/libil2cpp` source; arm64 instructions of `_SystemNative_FSync` in `MacStandaloneSupport/Variations/CoreCLRShared/arm64`); E1 (Apple "Reducing disk writes", man pages `fsync(2)`, `fcntl(2)`)
- Overlaps: none

### SD1-F07: Web: files under `persistentDataPath` live in memory until the page copies them to IndexedDB; in 6000.7 that copy is off by default for file writes, runs after the frame, gives C# no result, and rewrites every changed file whole
- Topics: unity-compat
- Claim: the player mounts Emscripten's IDBFS at `/idbfs` with `autoPersist` taken from `config.autoSyncPersistentDataPath` in the page template. The default template has the line commented out. Without it a script must call `JS_FileSystem_Sync()` (a `.jslib` function that calls it) after the save; the call works but logs that it is deprecated and will be removed. With it, closing a changed file, rename, delete and create all queue a sync. Both paths end in `IDBFS.queuePersist`: a `setTimeout(0)`, one sync at a time, a second one queued while the first runs.
- Mechanism: a sync lists every file under the mount, compares time stamps with IndexedDB and stores each changed file completely in one read-write transaction. So several files changed in one frame become visible together, and a page closed before the transaction ends shows the state of the previous sync. Errors (quota, private mode) are passed to an internal callback that ignores them, and `File.Replace`, `Flush(true)` and backups only act on the memory copy.
- Conditions: set `config.autoSyncPersistentDataPath = true` in the template for new projects. Keep the number and size of files under the path small: each sync walks all of them, and one changed byte stores the whole file again. Save on state changes, not on quit: `OnApplicationQuit` is not supported on Web. For a success signal write your own `.jslib` that calls `FS.syncfs(false, callback)`. The path contains an MD5 of the page's directory URL: moving the game to another URL starts with empty saves.
- Applies to: Web player (Emscripten 4.0.20 in 6000.7.1f1)
- Unity 6.7: available as is
- Evidence: E4 (shipped `prejs/IdbFs.js`, `lib/FileSystem.js`, `Emscripten/emscripten/src/lib/libidbfs.js`, `WebGLTemplates/Base/Default/index.html:109-115`); E1 (Manual "Web templates build configuration", `Application.persistentDataPath`, `MonoBehaviour.OnApplicationQuit`)
- Overlaps: knowledge/platforms/web-memory-loading.md (asset caching only)

### SD1-F08: `Application.persistentDataPath` must be read on the main thread and cached; per platform it is a different promise (empty on tvOS, removable-storage API on Android, backed up on iOS and Android with limits)
- Topics: unity-compat, concurrency
- Claim: the binding of `persistentDataPath` and `temporaryCachePath` has no `IsThreadSafe` flag, while `streamingAssetsPath` in the same file has it. The 6000.7 page states: tvOS not supported, returns an empty string; Android `Context.getExternalFilesDir` (`/storage/emulated/<user>/Android/data/<package>/files`); iOS the app's Documents folder; Windows `LocalLow`; Web F07.
- Mechanism: iOS puts Documents in iCloud and device backups unless a file is flagged; `iOS.Device.SetNoBackupFlag(path)` sets the flag and must be called again after each save, because the flag belongs to the file and every commit creates a new one. Android Auto Backup includes the external files folder, is on by default, keeps one backup of at most 25 MB per app, and stops completely while the data is larger.
- Conditions: keep caches, logs and downloaded content out of the save folder (use `temporaryCachePath` or a flagged folder), otherwise they push an Android game over 25 MB and the saves are not backed up either. Uninstalling removes the folder on Android and iOS. On tvOS store small data in `PlayerPrefs` or a cloud service.
- Applies to: all backends
- Unity 6.7: available as is
- Evidence: E1 (UnityCsReference 6000.7.1f1 `Application.bindings.cs:203-222`, reference-only licence; Scripting Reference 6000.7; developer.android.com "Auto Backup"); E4 (`iOSSupport/Trampoline/Classes/Unity/Filesystem.mm`)
- Overlaps: none

### SD1-F09: on mobile the last certain chance to save is `OnApplicationPause(true)`, and the write must be finished when that call returns; iOS gives a few seconds and Unity asks for no extra background time
- Topics: unity-compat, concurrency
- Claim: on iOS Unity's app controller runs one last player loop in `applicationWillResignActive`, which delivers `OnApplicationPause(true)`, then stops the engine; the trampoline never calls `beginBackgroundTask`. The app gets only a few seconds after entering the background, then its threads are frozen, and a frozen app can be killed without another callback. Unity's pages: `OnApplicationQuit` is not called on iOS when the app is suspended, may not be called on mobile, is not supported on Web; `Application.quitting` is not raised for a forced quit or a crash, and not for a paused Android app; `wantsToQuit` cannot stop termination on iOS.
- Mechanism: a worker thread keeps running only until the process is frozen; a save that is "running in the background" at that moment is lost. The temp-and-rename commit makes that loss harmless for the old save.
- Conditions: in `OnApplicationPause(true)`: capture, then wait for the save worker with a time limit (or write on the calling thread). Budget well under one second: iOS sends the same pause for a phone call or the control centre, and the player sees the freeze. Keep the pause save small (F16, F18), and autosave during play so that this save is a top-up. On desktop save in `Application.wantsToQuit` or `OnApplicationQuit` and join the worker there: a background thread is killed at process exit.
- Applies to: iOS, Android, Web, desktop as stated
- Unity 6.7: available as is
- Evidence: E4 (`iOSSupport/Trampoline/Classes/UnityAppController.mm:674-723`, no `beginBackgroundTask` in `Classes`); E1 (Scripting Reference 6000.7 pages named above; Apple Energy Efficiency Guide "Work Less in the Background"; developer.android.com activity lifecycle: use `onStop`, not `onPause`, for heavier saves)
- Overlaps: none

### SD1-F10: what each format survives when the save type changes: MemoryPack's default only accepts new members at the end, its unmanaged structs are frozen forever, MessagePack v4 with integer keys can even keep fields it does not know, `JsonUtility` ignores and defaults silently
- Topics: strings-serialization, unity-compat
- Claim:

  | Format | add a field | remove a field | newer file in an older build | change a type or a plain struct |
  | --- | --- | --- | --- | --- |
  | MemoryPack 1.22.0 `[MemoryPackable]` (default) | at the end only; old data gives `default`, or the initializer with `[SuppressDefaultInitialization]` | no | no (more members than known) | no |
  | MemoryPack `GenerateType.VersionTolerant` with `[MemoryPackOrder(n)]` | yes | yes, never reuse the number | yes | no: struct members and member types stay frozen; slower, larger |
  | MessagePack 4.1.2 `[Key(n)]` | yes, missing keys keep the initializer | yes, never reuse the number | yes, and one `MessagePackUnknownMembers` member writes unknown fields back | no; gaps in the numbers cost one nil each |
  | Protocol Buffers | yes | yes, reserve the number | yes, unknown fields are kept | limited |
  | JSON (`JsonUtility`, System.Text.Json) | yes, default value | yes, ignored | yes, but unknown fields are lost at the next save (System.Text.Json keeps them with a `[JsonExtensionData]` member) | by a custom step |
  | hand-written reader with a file version | yes, `if (version >= n)` | read and drop | only if every block has a length to skip | by a migration step |

- Mechanism: a format without names, numbers or lengths can only be read by code that knows the exact writer. An unmanaged struct is copied as memory, so its layout is the format.
- Conditions: whichever serializer is used, keep an own header with a version (F12): a serializer can tolerate a missing field, not a changed meaning (seconds that became ticks). For a MemoryPack save use `VersionTolerant` on the root and on every class that will change, and never a plain `[MemoryPackable]` struct for data that will grow.
- Applies to: IL2CPP, CoreCLR, Mono
- Unity 6.7: available as is (third-party libraries: MIT)
- Evidence: E1 (MemoryPack README "Version tolerant" at 239ffa0d; MessagePack-CSharp README "Unknown members" and versioning at 687aad2c, release 4.1.2 of 2026-12-22; protobuf.dev proto3 guide, which allows only a list of wire-compatible type changes; Unity Manual "JSON Serialization")
- Overlaps: knowledge/zero-gc/library-selection.md:10 (says "version tolerance rules must be designed"), J05-F01, V43-F07 (speed)

### SD1-F11: raw memory of runtime types is not a file format: `DateTimeOffset` has three different layouts, so a save written by an IL2CPP player is read wrong by a CoreCLR player of the same game, without an error
- Topics: strings-serialization, memory-layout, unity-compat
- Claim: MemoryPack writes `DateTimeOffset` and other unmanaged types as their bytes. Its README lists the layouts: Unity `long utcTicks, short offsetMinutes`; .NET 9 and lower `short, long`; .NET 10 `int, long`. Files from one runtime decode to garbage in another, silently (issue 473). 1.22.0 adds the fixed types `Net10DateTimeOffset`, `UnityDateTimeOffset` and `SafeNullable<T>` and the warning `MEMPACK043`. `Nullable<T>` and any struct with gaps also write uninitialized padding: the same state gives different bytes, so a checksum or "did it change" comparison over them is useless, and stray memory ends up in the file.
- Mechanism: the runtime owns the layout of its types and may change it. The same holds for your own structs: field order, `bool`/`char` size choices, `Pack`, enum base type and 64-bit alignment are part of the file. All Unity targets are little-endian, so byte order is the one part that does not vary.
- Conditions: a block copy (`MemoryMarshal.AsBytes`, `MemoryMarshal.Cast`, MemoryPack arrays) is fine for arrays of your own structs that have an explicit size, no padding (pad by hand), only fixed-size number fields, and a name with a version (`NpcV3`). Store times as `long` ticks UTC, decimals and GUIDs through their own bytes. Never write `Entity`, pointers, `EntityId`, `FixedString` buffers with leftover bytes, `Vector`-like types of other packages, or a Unity type whose layout is not yours.
- Applies to: all backends; the switch from IL2CPP or Mono to CoreCLR is where it breaks
- Unity 6.7: available as is
- Evidence: E1 (MemoryPack README and issue 473, release 1.22.0 of 2026-11-11, MIT); E4 (IL: `DateTimeOffset` in `unityaot-win32/mscorlib.dll` declares `DateTime _dateTime`, `int16 _offsetMinutes`); the cross-backend file test ran: `DateTimeOffset` wrong in both directions, `Nullable<int>` right (SD2-F08)
- Overlaps: J05-F02, knowledge/zero-gc/serialization-packets.md:3

### SD1-F12: every save file starts with an own fixed header (magic, format version, content version, lengths, checksum); the checksum covers header and stored payload and is checked before anything is parsed
- Topics: strings-serialization, algorithms-collections
- Claim: a header that all versions can read: magic (4 bytes, also tells the compression, as OpenTTD does with `OTTN`/`OTTZ`/`OTTX`), format version (`int`), content or game version, a rising save counter, UTC ticks, flags, stored length, unpacked length, 64-bit hash. Hash the bytes as stored (after compression), with the hash field itself left out or zero. OpenTTD, at save version 369, refuses a file that is newer than the program and attaches "from version" and "to version" to each field.
- Mechanism: the hash over stored bytes rejects a torn or damaged file before the decompressor and the deserializer see it. The counter tells main and backup apart without trusting file times (cloud tools and copies change them).
- Conditions: migrate step by step (`v3 to v4`, `v4 to v5`), each step on the data shape of its own version, then save in the newest format. Keep one real file of every released version as a test. Never overwrite a file that was refused as "too new" or "damaged": copy it aside and tell the player. A hash finds accidents, not cheaters: whoever edits the file can recompute it. Hash choice and cost: knowledge/algorithms/content-hashing.md.
- Applies to: all backends
- Unity 6.7: available as is
- Evidence: E2 (OpenTTD `src/saveload/saveload.cpp:3045-3060, 2854-2857, 3168`, `saveload.h:426-428, 923` at fadc162f, GPL-2.0); E1 (SQLite's per-page checksum for the same reason, `atomiccommit.html` 6.2)
- Overlaps: knowledge/algorithms/content-hashing.md

### SD1-F13: treat a save as untrusted input: players share files, so check every length against the bytes that are left, cap the unpacked size, and never create a type from a name in the file
- Topics: strings-serialization, unity-compat
- Claim: MessagePack v4 is safe by default (nesting 500, 64 MB unpacked, lengths larger than the remaining data rejected); its `Typeless` mode with `LoadAnyType` is not. MemoryPack checks that a collection's count is not larger than the remaining bytes, hardened its string and array readers only in 1.22.0, and has no depth check in its reader; use 1.22.0 or newer. `GZipStream`/`BrotliStream` have no output limit: read into a buffer of the length the header states and stop at an own maximum.
- Mechanism: a 4-byte count of two billion allocates before the data runs out; a few kilobytes of Deflate or Brotli unpack to gigabytes; a type name from the file runs that type's constructor and setters.
- Conditions: a hand-written reader needs three checks: `count >= 0`, `count <= remaining / minimumElementSize`, index and enum ranges when the value is used. Wrap the whole load in one `catch` that goes on to the backup (F02).
- Applies to: all backends
- Unity 6.7: available as is
- Evidence: E1 (MessagePack README "Security" at 687aad2c; MemoryPack 1.22.0 `MemoryPackReader.cs:296-308`, pull request 477)
- Overlaps: knowledge/zero-gc/library-selection.md:10

### SD1-F14: `BinaryFormatter` still runs in an IL2CPP player and always throws in a CoreCLR player: old saves in that format must be converted while the game still ships on IL2CPP or Mono
- Topics: strings-serialization, unity-compat
- Claim: the Mono class library has the working implementation; since .NET 9 every call throws `PlatformNotSupportedException`, and a compatibility switch no longer helps. Unity's own analyzer flags it (UAC0023) with the note that Unity's runtime will not support it.
- Mechanism: the format stores .NET type names and lets the file choose which types are built, which cannot be made safe.
- Conditions: migration path: one release on IL2CPP that reads the old file once, writes the new format, and keeps the old file aside. Microsoft's separate package brings the code back, unsupported and as unsafe as before: not in a shipped game.
- Applies to: IL2CPP, Mono, CoreCLR as stated
- Unity 6.7: available with the stated differences
- Evidence: E1 (Manual "Incompatible .NET APIs", learn.microsoft.com BinaryFormatter migration guide); E4 (IL of `BinaryFormatter.Deserialize` present in `unityaot-win32`)
- Overlaps: A02-F19, N04, knowledge/zero-gc/library-selection.md:10

### SD1-F15: Unity gives no id that is stable across runs in a player; the save needs own ids for prefabs, placed objects and spawned objects, and a list of destroyed placed objects
- Topics: unity-compat, dod
- Claim: `GlobalObjectId` cannot be used in Play mode or players and changes when an object moves to another scene. `EntityId` (the former instance id) is an implementation detail of the running session, and its page says not to serialize it. `JsonUtility` writes references to Unity objects as exactly such session ids, so a save that contains a `UnityEngine.Object` field is broken in the next run.
- Mechanism: object ids are handles to memory; only data that was written at edit time survives a restart.
- Conditions: three id kinds. Content (prefab, item, quest): a stable number or GUID in the asset, collected in a registry built in the Editor; save the number, not the asset path or name. Placed scene object: an id serialized on the component, filled in `OnValidate` and checked for duplicates at build time (a duplicated object copies the id). Spawned object: content id plus a number from a counter that is itself saved. Save placed objects as changes: changed state by id, plus the ids of the destroyed ones; everything not mentioned keeps its scene state. References between objects are saved as ids and connected in a second pass, after all objects exist. Unknown content id (removed item, missing mod): keep the raw bytes and write them back at the next save instead of dropping them.
- Applies to: all backends
- Unity 6.7: available as is
- Evidence: E1 (Scripting Reference 6000.7 `GlobalObjectId`, `EntityId`, `JsonUtility.ToJson`; UnityTechnologies/open-project-1 `SaveSystem.cs:73-80` saves item GUIDs, 608eac98, Apache-2.0); the unknown-content rule is E0 (design)
- Overlaps: knowledge/design/scriptableobjects-runtime.md (no saving in `ScriptableObject` assets)

### SD1-F16: with a binary writer the serialization is the snapshot: write uncompressed into a reused buffer on the main thread, then compress, hash, write, flush and rename on one worker; a copy of the object graph for the worker is only worth it when that write no longer fits the frame
- Topics: concurrency, allocation-gc, strings-serialization
- Claim: OpenTTD does this: the main thread dumps the whole game into 128 KB memory blocks, a thread compresses and writes them. V43 gives the rates for Unity 6.7: entity-shaped data (names, small arrays) 1.4 GB/s with MemoryPack and 2.3 GB/s by hand on IL2CPP, 2.9 and 7.0 GB/s on CoreCLR, plain struct arrays 12-50 GB/s. Calculated from those: 100 KB takes under 0.1 ms, 1 MB 0.4-0.8 ms, 10 MB 4-8 ms on IL2CPP. JSON (System.Text.Json, about 0.1 GB/s if V43's small object is about 100 bytes) needs about 10 ms per MB, so there the graph copy or a smaller save is needed.
- Mechanism: a snapshot must be taken while nothing changes the state. Building a second object graph allocates and touches every object, which is most of the cost of writing it. The slow steps (compression 20-490 MB/s, flush in milliseconds) work on bytes nobody else touches.
- Conditions: sizes in cache, warm code, desktop CPU (i7-5930K); a 10-100 MB graph misses the cache and will be slower (probe P2). If the write does not fit the frame: (1) keep the persistent state in arrays of plain structs and block-copy them, (2) save in independent parts, one part per frame, with everything that must agree in the same part (F18), (3) copy on write: a part is immutable while the saver holds it, a writer clones the part first. Not possible in Unity: Factorio's `fork` (F20). ECS: `EntityManager.CopyAndReplaceEntitiesFrom` into a second world is a ready-made snapshot step (cost not measured).
- Applies to: all backends; on Web the later steps also run on the main thread (F17)
- Unity 6.7: available as is
- Evidence: E2 (OpenTTD `saveload.cpp:104-193, 3045-3135` at fadc162f); E4 for the rates (V43-F07, F08, F09, F10); the per-size times are calculated, E0
- Overlaps: V43-F07 to F10, knowledge/coding/main-thread-slicing.md

### SD1-F17: what may run off the main thread in 6000.7: `JsonUtility`, all `System.IO`, compression, hashing and own serializers may; `Application.persistentDataPath`, `PlayerPrefs` and every `UnityEngine.Object` member may not; on Web nothing managed runs off the main thread
- Topics: concurrency, unity-compat
- Claim: `JsonUtility.ToJson`/`FromJson`/`FromJsonOverwrite` are bound with `IsThreadSafe = true` and documented for background threads; the `PlayerPrefs` and `persistentDataPath` bindings have no such flag. `JsonUtility` on a `MonoBehaviour` or `ScriptableObject` is legal to call but reads fields the main thread may be changing: hand it plain data only.
- Mechanism: the binding flag removes the main-thread check. `async` file methods do not mean "off the main thread": `File.ReadAllBytesAsync` blocked its caller for most of a cached read (V50-F10), and an `await` continues on the main thread.
- Conditions: use one worker (a dedicated thread, or one `Task.Run`/`Awaitable.BackgroundThreadAsync` per save) with plain synchronous `FileStream` calls. On Web an awaited `Task.Run` never starts (knowledge/platforms/web-simd-threads.md:12): keep the same pipeline but call it on the main thread, small and in steps. Pass byte buffers to the worker, not `NativeArray`s that jobs still write.
- Applies to: all backends
- Unity 6.7: available as is
- Evidence: E1 (UnityCsReference 6000.7.1f1 `JsonUtility.bindings.cs:65-69`, `PlayerPrefs.bindings.cs:18-76`, `Application.bindings.cs:210`; Scripting Reference `JsonUtility.ToJson`); E4 (V50-F10; release players do not stop the forbidden calls: SD2-F07)
- Overlaps: V50-F10, knowledge/coding/main-thread-slicing.md:26-29

### SD1-F18: one writer per save slot and one waiting place: a new autosave request while a save runs replaces the waiting one or is dropped; a player's own save is never dropped silently
- Topics: concurrency
- Claim: OpenTTD drops an autosave while one is being written and shows an error for a manual save; loading waits until the running save is done. Emscripten's file sync works the same way (states idle, running, "run again").
- Mechanism: two writers on one temp name destroy each other's file; a queue of full snapshots only writes states that are already outdated and holds a buffer for each.
- Conditions: at most two buffers per slot (being written, waiting). Finish order must equal request order. Return the buffer to the pool only after the rename, on the worker. A cancel may stop before the rename, never after it. Report "saved" to the player after the rename, not after the request.
- Applies to: all backends
- Unity 6.7: available as is
- Evidence: E2 (OpenTTD `saveload.cpp:3319-3327`; Emscripten `libidbfs.js` `queuePersist`)
- Overlaps: none

### SD1-F19: a full snapshot stays the best choice while it can be captured within the frame budget; split by region when it cannot, not because the file is "big"
- Topics: dod, algorithms-collections
- Claim: OpenTTD and Factorio, both with large worlds, write one full file. Splitting changes three numbers: write amplification (full: file size divided by changed bytes; region: region size divided by changed bytes), read amplification (full: everything at start; region: only what is near the player; log: snapshot plus all records), and recovery work (full: none; region files: a common commit point; log: replay and cut the bad tail).
- Mechanism: a full file is always consistent with itself. Every split adds the question "do these parts belong together after a crash".
- Conditions: use seed plus changes for generated worlds: store seed, generator version and only changed cells or regions; a changed generator needs a new version number or the old code, else edits sit in different terrain. Leave out what can be computed again (caches, paths, meshes, UI). Compact encoding beats a stronger compressor: Factorio's packed positions and palettes cut its zipped test saves by 53%, and less data also compresses faster.
- Applies to: all backends
- Unity 6.7: available as is
- Evidence: E2 (OpenTTD as F16; Factorio Friday Facts 66 as quoted by the site search, vendor number; FFF-408); the size threshold is E0 (probe P3)
- Overlaps: none

### SD1-F20: forking the process to save without a pause (Factorio on Linux and macOS) has no equivalent in Unity
- Topics: concurrency, unity-compat
- Claim: Factorio's hidden non-blocking save calls `fork`: the child holds a frozen copy of memory and writes it, the game goes on. Its developers state macOS and Linux only, a significant amount of extra RAM, and an unsolved freeze at the end of the process.
- Mechanism: the operating system copies memory pages only when one side writes them. After `fork` only the calling thread exists in the child, so an engine with job, render, audio and garbage collector threads cannot run managed code there (likely, not tried). Windows, consoles, mobile and Web have no usable `fork`.
- Conditions: the same idea works at the level of own data: immutable or copy-on-write regions (F16).
- Applies to: all backends
- Unity 6.7: unavailable
- Evidence: E1 (factorio.com FFF-408); the statement about Unity's threads is E0
- Overlaps: none

### SD1-F21: region saves: mark regions dirty on write, commit all of one save together through a manifest that is renamed last; Minecraft's in-place region file shows the cost of not doing so
- Topics: dod, algorithms-collections
- Claim: Minecraft's region file holds 32 x 32 chunks: an 8 KiB header (1,024 entries of 3-byte sector offset and 1-byte sector count, then 1,024 time stamps), 4 KiB sectors, per chunk a length, a compression id and the data; a chunk that outgrows its place moves to free sectors or the end, and chunks over 255 sectors go to a file of their own. Luanti keeps each 16-cubed block as a database row, collects the blocks with a "modified" mark every 5.3 s (15 s on Android) and writes them in one transaction.
- Mechanism: sector alignment lets one chunk change without rewriting its neighbours. But header and data are separate writes in the same live file: a crash between them leaves an entry that points to old or half-written data, and there is no old version left.
- Conditions: simplest safe form: one file per region under a name with the save counter (`r.3.-2.g57`), each with header and checksum; write the changed ones, flush each, then write a manifest (region, generation, checksum) by temp and rename; delete unreferenced files afterwards. The manifest rename is the only commit point. Size a region so that a normal play minute touches few of them and one region compresses well (tens to hundreds of KB; E0). Copy the dirty mark and clear it at capture time, and set it again when the write failed. With thousands of files prefer a database (F23): open and close dominate, more so with a virus scanner.
- Applies to: all backends; not good on Web (F07 walks all files)
- Unity 6.7: available as is
- Evidence: E1 (minecraft.wiki "Region file format", CC BY-NC-SA); E2 (Luanti `servermap.cpp:510-578`, `server.cpp:1117-1133`, `defaultsettings.cpp:488-492, 573-574` at 15baa450, LGPL-2.1-or-later); the manifest scheme is E0 (follows from F01 and F05)
- Overlaps: none

### SD1-F22: append-only log: record = length, sequence number, payload, hash; on load replay until the first bad record and cut there; write a new snapshot when the log passes the snapshot's size
- Topics: algorithms-collections, concurrency
- Claim: a log makes each save proportional to the change (write amplification near 1) and is what SQLite's WAL does: append, checkpoint back at about 1,000 pages (4 MB), sync at each commit (`FULL`) or only at the checkpoint (`NORMAL`, where the last commits may roll back after a power loss).
- Mechanism: file size can reach the disk before the content, so the tail after a crash may hold garbage of the right length; only a hash per record tells.
- Conditions: good for frequent small facts that must survive a crash (server inventory changes, unlocks, a permadeath run). Bad for state that changes everywhere (positions). Records must be readable by newer versions too, so log facts ("item 12 added to slot 3") and not method calls. A checkpoint commits as in F01: new snapshot with the last sequence number, rename, then a new log file; a reader skips records with a number the snapshot already contains.
- Applies to: all backends
- Unity 6.7: available as is
- Evidence: E1 (sqlite.org `wal.html`, `atomiccommit.html`); the game rules are E0
- Overlaps: none

### SD1-F23: SQLite in Unity: right for thousands of independently changed records and for servers, not for one save object; put every batch in one transaction, use WAL with `synchronous=NORMAL`, and close the database before anything copies it
- Topics: strings-serialization, unity-compat
- Claim: Unity ships no SQLite library for players (`Mono.Data.Sqlite.dll` in the class library has no native part). Bindings: CsSqlite 1.2.0 (MIT; bundles SQLite 3.50.4 for Windows and Android only, uses the system library elsewhere, no Web; Z901-F04) and gilzoide/unity-sqlite-net 1.3.3 (MIT; SQLite 3.53.4 with sqlite-net 1.9.172; Windows, Linux, macOS, iOS, tvOS, visionOS, Android, and Web through its own IndexedDB file layer). SQLite itself is public domain. No package covers consoles. A statement outside a transaction costs about 70 us even for a read, inside one 0.5-2.4 us (V50-F08).
- Mechanism: each transaction takes file locks and, when it writes, flushes. WAL needs shared memory and works on one machine only. Its state is three files (`.db`, `-wal`, `-shm`).
- Conditions: Luanti writes modified blocks in one transaction, `synchronous` FULL on desktop and NORMAL on Android. Copy a database only with `VACUUM INTO` or the backup API, or after closing it: a copy or cloud upload of `.db` without `-wal` loses commits or is corrupt. Never rename or delete an open database. Do not link a second SQLite into the process on Linux or macOS. For blobs around 10 KB SQLite's own test reads them about 35% faster than single files (vendor test in C); larger ones belong in files.
- Applies to: IL2CPP and CoreCLR; platforms as listed
- Unity 6.7: needs a third-party package
- Evidence: E1 (sqlite.org `wal.html`, `howtocorrupt.html`, `fasterthanfs.html`; gilzoide README at 34340bf9); E4 (V50-F08); E2 (Luanti `database-sqlite3.cpp:142`)
- Overlaps: knowledge/zero-gc/library-selection-more-costs.md:5, V50-F08, Z901-F04

### SD1-F24: compress a save for its size, never for speed: every codec in Unity is slower than the disk; the built-in `GZipStream` on IL2CPP always uses level 6, so use Brotli Fastest or a native Zstandard
- Topics: strings-serialization, unity-compat
- Claim: libil2cpp's zlib wrapper calls `deflateInit2` with `Z_DEFAULT_COMPRESSION` and takes no level, which settles V43-F09's open point why `Fastest` and `Optimal` gave the same bytes. The zlib and Brotli sources are part of libil2cpp without a platform condition that was found, so they should work on Web and consoles too (not run). V43 rates (IL2CPP): Brotli Fastest 171-199 MB/s, GZip 21-24, Zstandard 3 164-186, LZ4 about 490. For 10 MB that is about 58, 470, 61 and 20 ms of worker time (calculated).
- Mechanism: an SSD writes gigabytes per second, so uncompressed is the shortest save. Smaller files pay where bytes are limited: cloud quotas and upload at exit, Android's 25 MB backup, whole-file rewrites to IndexedDB on Web.
- Conditions: compress on the worker, never on the main thread except on Web. Save the unpacked length in the header (F13). Data that is already random or compressed grows slightly: keep the raw form when the result is not at least about 10% smaller, and say so in a flag. Zstandard and LZ4 need NativeCompressions (no Web, no consoles, Z483-F12). System.IO.Compression has no Zstandard before .NET 11.
- Applies to: IL2CPP, Mono; CoreCLR honours the level (V43-F10)
- Unity 6.7: available as is (Brotli, GZip, Deflate)
- Evidence: E4 (`il2cpp/libil2cpp/mono/MonoPosixHelper.cpp:96`, `os/ClassLibraryPAL/brotli`; V43-F09, F10); incompressible data not measured (probe P4)
- Overlaps: V43-F09, V43-F10, knowledge/zero-gc/library-selection-more.md

### SD1-F25: Steam Cloud syncs whole files before the game starts and after the process ends: keep temp and backup files out of the pattern, one self-contained file per slot, and no machine settings in it
- Topics: unity-compat
- Claim: Auto-Cloud (file patterns in Steamworks, no code) and `ISteamRemoteStorage` share the same quota per game and user (bytes and file count). Changed files are uploaded after exit. `FileWrite` fails above 100 MiB, over quota, or on a disk error. `BeginFileWriteBatch`/`EndFileWriteBatch` mark writes that belong together. With Dynamic Cloud Sync (Steam Deck suspend) files may change while the game runs, reported by `RemoteStorageLocalFileChange_t`.
- Mechanism: the client compares files, it does not know the save format. Two files of one save can come from different sessions after a conflict or a cut-off upload.
- Conditions: pattern `*.sav`, with temp and backup under other extensions. If a save needs several files, put a common save id in each and check it at load. Split by how often data changes (profile, world), because an unchanged file is not uploaded again. Put play time, counter and date in the header so that a conflict can be shown to the player. Graphics settings go to a file outside the pattern. The process must end only after the worker's rename (F09), otherwise Steam uploads the previous save. Steam's page does not describe how conflicts are resolved.
- Applies to: Windows, Linux, macOS
- Unity 6.7: needs the Steamworks API or only the configuration (Auto-Cloud)
- Evidence: E1 (partner.steamgames.com "Steam Cloud" and "ISteamRemoteStorage")
- Overlaps: none

### SD1-F26: Unity Cloud Save: always send the `writeLock` from the last read; a save without it overwrites whatever another device wrote
- Topics: unity-compat
- Claim: every read and write returns a `writeLock` per key. Sent back with the next write, a mismatch gives an error; `null` skips the check. Limits: 2,000 keys and 5 MB in total per player and access class, 20 items per batch, 600 requests per minute per player (429 above it); Files: 1 GB and 200 files per player.
- Mechanism: optimistic concurrency: no lock is held, the version is compared at write time.
- Conditions: on a conflict read again, merge by meaning (larger play time, because a sum counts the common past twice; union of unlocks, newer settings, never "larger file wins"), write with the new lock. Local file first, cloud second: the game must save without a network. Batch keys, and send at checkpoints, not per change. Data a cheater must not change belongs in the protected access class, written by server code.
- Applies to: all platforms
- Unity 6.7: package `com.unity.services.cloudsave`
- Evidence: E1 (docs.unity.com "Write locks", "Cloud Save Player Data", "Cloud Save Data Client API" and "Files Client API"; limits as of 2026-12-25)
- Overlaps: knowledge/packages/services.md:8

### SD1-F27: server-owned state: change it in one database transaction with a revision number, and give every request an id that is stored in the same transaction, so a repeated request changes nothing
- Topics: concurrency
- Claim: three rules carry it. (1) A trade between two inventories is one transaction, never two saves. (2) `UPDATE ... SET data = @d, rev = rev + 1 WHERE id = @id AND rev = @seen`; zero changed rows means someone else was first: read and apply again. (3) A client that got no answer sends again; the server looks up the request id and returns the stored result.
- Mechanism: a crash or lost packet between "take" and "give" otherwise duplicates or destroys items. Same optimistic idea as F26.
- Conditions: valuable changes (trade, purchase, currency) are written before the server confirms them; positions and moods are saved every few seconds and may be lost. One server process owns a world region at a time; ownership needs a lease with an expiry so that a hung server cannot write later. Restoring a world backup must not undo purchases: keep account data and world data in separate stores. Never load a client's local save into server state.
- Applies to: dedicated servers
- Unity 6.7: architecture rule, no engine API
- Evidence: E0 (general database practice; F23 and F26 show the two mechanisms in their documentation)
- Overlaps: none

### SD1-F28: `PlayerPrefs` is for a few settings: `Save()` runs on the main thread and is documented to cause hiccups, automatic saving happens only at `OnApplicationQuit`, Web allows 1 MB in total
- Topics: unity-compat
- Claim: stored in the Windows registry (HKCU), a macOS preferences plist, Android SharedPreferences, iOS NSUserDefaults, a file on Linux, IndexedDB on Web. `SetX` throws `PlayerPrefsException` when the value cannot be stored. There is no version, no checksum, no backup, no way to list keys and no transaction over several keys.
- Mechanism: values are kept in memory and written out at `Save()` or at quit. Mobile and Web do not reach the quit event reliably (F09), so changes are lost there without a `Save()`.
- Conditions: call `Save()` when a settings screen closes and in `OnApplicationPause(true)`, not per change. On Windows the values are not in the save folder, so Steam Auto-Cloud and a player's backup miss them. It is the fallback store on tvOS (F08). Progress belongs in a save file.
- Applies to: all platforms
- Unity 6.7: available as is
- Evidence: E1 (Scripting Reference 6000.7 `PlayerPrefs`, `PlayerPrefs.Save`; UnityCsReference `PlayerPrefs.bindings.cs:22-76`)
- Overlaps: knowledge/unity-api/antipatterns-b21-b22.md:6

### SD1-F29: Entities' `SerializeUtility.SerializeWorld` is a build format, not a save format: any change to any stored component type, or a new package version, makes the file unreadable
- Topics: dod, burst-jobs, unity-compat
- Claim: the file stores chunks as memory plus a `StableTypeHash` per component type. The hash covers name, namespace, assembly, fields, offsets, size and pack. Loading looks the hash up and throws `ArgumentException` when no type matches; `CurrentFileFormatVersion` is 79 in Entities 6.7.0. `DeserializeWorld` needs a completely empty world.
- Mechanism: no field names or numbers are stored, so there is nothing to migrate from.
- Conditions: usable for snapshots that the same build reads again (quick restart, bug reports, rollback). For player saves write the persistent components through an own versioned format: one block per component type with count and version, entity references as own ids (F15), written from a job over the chunks.
- Applies to: Entities 6.7.0
- Unity 6.7: available as is
- Evidence: E1 (`com.unity.entities` 6.7.0 as shipped with 6000.7.1f1: `Serialization/SerializeUtility.cs:583, 672-681, 1025-1040`, `Types/TypeHash.cs:31-34, 164-223`; Unity Companion License)
- Overlaps: none

### SD1-F30: do not start with `com.unity.serialization`: 6000.7 lists it as "no longer supported on this editor version"
- Topics: strings-serialization, unity-compat
- Claim: the Editor manifest marks 6.5.0 as deprecated with that text. The package has JSON and binary formats with migration hooks on top of `Unity.Properties` and is still bundled; no other bundled package lists it as a dependency.
- Conditions: existing saves: read them with the package once and convert.
- Applies to: all backends
- Unity 6.7: bundled, deprecated
- Evidence: E1 (`Resources/PackageManager/Editor/manifest.json:653-657`, package `Documentation~/index.md`, 6000.7.1f1)
- Overlaps: A10 (6.6 manifest)

### SD1-F31: consoles: files are not the documented way; Unity's Platform Toolkit package offers saves with an explicit `Commit` and is the public API to code against
- Topics: unity-compat
- Claim: `com.unity.platformtoolkit` 1.2 (6000.3 and newer) has a saving system per signed-in account or local: open a save for writing, write named files into it, `Commit`; a new save exists only after a successful commit. Only one handle per save name, names of `a-z`, `0-9` and `-`, separate errors for signed-out account, full storage and changed-from-outside. Packages for Steam and Google Play Games exist.
- Mechanism: console systems mount save containers per user and require their own commit call; the details are under NDA and not researched.
- Conditions: put storage behind one small interface (`Write(slot, bytes)`, `Read(slot)`, `Delete`, `List`) with a file version (F01 to F05) and a Platform Toolkit version. Format, header, migration and worker stay the same.
- Applies to: consoles, Steam, Android, desktop
- Unity 6.7: package
- Evidence: E1 (docs.unity3d.com Platform Toolkit 1.0-1.2 pages as summarized by the site search, not read in full; `manifest.json:1462-1471`)
- Overlaps: knowledge/packages/platforms-build.md:9

### SD1-F32: public save code to learn from: Luanti's `safeWriteToFile` is the complete commit; Unity's own Open Project shows the common mistake
- Topics: concurrency, unity-compat
- Claim: Luanti writes a temp file in the same folder, flushes with `FlushFileBuffers` or `fdatasync` ("ofstream flush" did not reach the disk in their experience), then renames; on Windows it tries the rename five times with 1 ms pauses, because the search indexer and virus scanners open new files. Unity's Open Project moves the save to `.bak` and then writes the new one directly under the live name, and its loader never looks at the `.bak`.
- Mechanism: a backup nobody reads is no backup, and a crash during the direct write leaves a broken live file.
- Conditions: five tries of 1 ms is Luanti's choice; a cloud sync client can hold a file longer, so back off to a total of some 100 ms on the worker (E0).
- Applies to: all platforms with a file system
- Unity 6.7: shape available through F01 and F04
- Evidence: E2 (Luanti `src/filesys.cpp:897-990` at 15baa450, LGPL-2.1-or-later; UnityTechnologies/open-project-1 `FileManager.cs:13, 50-60`, `SaveSystem.cs:42-51` at 608eac98, Apache-2.0)
- Overlaps: none

### SD1-F33: MemoryPack is for trusted data only, says its own README since 1.22.0: not for files that come from other people; MessagePack for C# v4 is named for those
- Topics: strings-serialization
- Claim: the README no longer recommends MemoryPack where input can come from an untrusted party, "such as public network endpoints or user-supplied files", and points to MessagePack for C# v4. Advisory GHSA-4pfq-6gc2-qch5 (high, 2026-12-23): reads outside the buffer on negative sizes in versions before 1.22.0.
- Mechanism: the format trusts lengths and layouts written by the same code; checks were added later one by one (F13).
- Conditions: a save that only this game writes for this player stays in its scope from 1.22.0 on, also when Steam Cloud or Cloud Save carries it to the player's other devices, as long as nobody else can write there. Saves that players download, share or edit (workshop, mods, forums) are user-supplied files: a hand-written reader with the checks of F13, or MessagePack v4.
- Applies to: all backends
- Unity 6.7: available as is
- Evidence: E1 (README at 239ffa0d; the repository's published security advisory, both read 2026-12-25); where the line between own and shared saves runs is E0
- Overlaps: knowledge/zero-gc/library-selection.md:10

## Coverage audit

- Covered before this file, reused here: serializer speed and allocation for small messages and plain arrays (V43-F07, F08, F10; knowledge/zero-gc/serialization-packets.md, serialization-packets-libraries.md), codec speed (V43-F09, F10; library-selection-more.md), whole-file reads (V50-F10), SQLite and in-memory table lookups (V50-F08, library-selection-more-costs.md:5), hashes (algorithms/content-hashing.md), background threads and slicing (coding/main-thread-slicing.md:26-29, platforms/web-simd-threads.md:12), `PlayerPrefs.Save()` on critical frames (unity-api/antipatterns-b21-b22.md:6).
- Missing before this file (no hit in `knowledge/`, `rules/`, `skills/`, `research/findings/`): `File.Replace`, `File.Move`, `Flush(true)`, commit order, backups, `syncfs`, `GlobalObjectId`, `OnApplicationPause` as the save point, Steam Cloud, write locks, `SerializeUtility`, dirty regions, save headers and migrations. `persistentDataPath` appears once (authoring/cameras-stacking-capture.md, screenshots).
- To correct or extend: knowledge/zero-gc/library-selection.md:10 recommends MemoryPack for "binary save data" without the limits of F10 and F11 (default mode cannot drop members; `DateTimeOffset`, `Nullable<T>` and own structs are raw memory). V43-F09's "likely, not isolated" on the ignored GZip level is settled by F24. No contradiction in a measured value was found.

## Decision facts

| Situation | Choice | Why | Findings |
| --- | --- | --- | --- |
| Any save the player would miss | temp file in the same folder, `Flush(true)`, close, `File.Replace(tmp, main, bak)`; first save `File.Move(tmp, main)`; load main, bak, tmp | old or new, never half | F01, F02, F04, F05 |
| Losing the newest autosave is acceptable | same, without `Flush(true)` | saves the flush, keeps the order on common file systems | F05 |
| Game state up to about 1 MB, binary | serialize on the main thread into a reused buffer, rest on one worker | under 1 ms; no second object graph | F16, F17 |
| State too big for one frame | regions captured one per frame, or plain struct arrays copied as blocks | bounded frame cost, each part consistent | F16, F19, F21 |
| Generated world | seed, generator version, changes | file grows with play, not with world size | F19 |
| Large hand-made or simulated world that fits the capture budget | one full file | no recovery rules, no mixed versions | F19 |
| Many regions, few changed | generation-named region files plus manifest, or SQLite from thousands of records | write cost follows the change | F21, F23 |
| Small facts that must survive a crash (server, permadeath) | append-only log with snapshot, or SQLite WAL | one small flush per fact | F22, F23 |
| Save class changes between releases | own header version plus MemoryPack `VersionTolerant` or MessagePack `[Key(n)]`; migration steps for changed meaning | field numbers survive, meaning needs code | F10, F12 |
| Large numeric arrays | versioned plain struct without padding, block copy | 12-50 GB/s, layout is yours | F11, F16 |
| Settings | `PlayerPrefs` or a small JSON file | tiny, no migration | F28 |
| Players share or edit files, mods | length checks, unpacked limit, no type names, keep unknown content | no crash, no code from data | F13, F15 |
| Compression | none by default; Brotli Fastest or Zstandard 3 when a quota, upload or IndexedDB counts | codecs are slower than the disk | F24 |
| Web | `autoSyncPersistentDataPath = true`, few small files, save on change, all on the main thread | memory file system, no quit event, no threads | F07, F09, F17 |
| Mobile | small synchronous top-up save in `OnApplicationPause(true)`; folder under 25 MB | frozen afterwards | F08, F09 |
| Cloud with one owner | one file per slot, counter and play time in the header | whole-file sync | F25, F26 |
| Several writers or valuable items | server database, transaction, revision, request id | local file rules do not apply | F27 |
| ECS world | own per-component blocks; `SerializeWorld` only within one build | type hashes change | F29 |
| When not to build a system | one small object saved at checkpoints: header, one serializer call, F01's commit; no manager, provider or region layer | everything else solves problems of size or of several writers | F16, F19 |

## Probes wanted

- P1 `File.Replace` and flush edge cases, IL2CPP and CoreCLR, Windows: `dst` missing; backup `null` and given; temp held open by a second handle (`FileShare.Read`, `None`); main held open without delete sharing; read-only main; backup on another volume. Record exception type, `HResult` and which files exist afterwards. Add: `Flush(true)` on a read-only handle, which makes `FlushFileBuffers` fail (shows whether the error is silent). Outcome: exact catch and retry code for F02, F04.
- P2 capture: hand writer, MemoryPack default and `VersionTolerant`, MessagePack, `JsonUtility`, System.Text.Json on 10 KB, 1 MB, 10 MB, 100 MB of NPC and inventory data; JSON only to 10 MB. Buffer reused against new (page faults), and block copy of struct arrays. Outcome: the size at which direct main-thread serialization stops (F16 claims about 1 MB for 1 ms).
- P3 full snapshot against dirty regions at 1%, 10% and 100% changed, 10 and 100 MB, region 64 KB and 1 MB, each region a file against one SQLite transaction. Outcome: threshold for F19, F21, F23.
- P4 codecs on random and on already quantized data, plus the size of the result; commit time per stage (write, flush, replace) at 10 KB, 1 MB, 100 MB with the virus scanner on. Outcome: F24's "10% smaller" rule and the budget for F09.
- P5 kill the process at each stage and load. Limit: a killed process keeps its written bytes in the OS cache, so this tests order and loader logic, not flushes or power loss. Add made-up damaged states to the same test: temp truncated, temp of right length but zeroed, main missing with only `.bak`, main and `.bak` damaged with a good temp. Outcome: the loader rule of F02.
- P6 one file written by an IL2CPP player and read by a CoreCLR player: MemoryPack class with `DateTimeOffset`, `int?`, `decimal`, `Guid`, an enum and an own struct. Outcome: list of member types allowed in saves (F11).
- Not decisive enough for now: Web tab closed directly after a save with and without auto sync; hard links in Android's external files folder (needs a device).

## Remaining uncertainties

- No real power loss was or can be tested here; F05 rests on file system and SQLite documentation.
- Which class library Web, iOS, macOS and Linux IL2CPP builds convert was not checked in a build response file (Windows and Android are, see knowledge/compiler-runtime/unity-baseline.md:7). The Unix statements read `unityaot-linux` and libil2cpp's Posix files.
- Android: whether `link` is refused in the external files folder, and how long the process runs after `OnApplicationPause`.
- When Windows writes `PlayerPrefs` to the registry between `SetX` and `Save` was not found in public sources.
- Platform Toolkit pages were read as search summaries; its behaviour on a crash between write and commit is documented only as "exists after commit".
- `EntityManager.CopyAndReplaceEntitiesFrom` as a snapshot step: cost and structural side effects not checked.
- Steam's conflict handling is not described on the pages read.

## Discovered sources

- Luanti `doc/world_format.md`: https://github.com/luanti-org/luanti/blob/master/doc/world_format.md (versioned block format with per-version field notes)
- idbvfs: https://github.com/gilzoide/idbvfs (SQLite file layer over IndexedDB, used by the Web build of unity-sqlite-net)
- Apple "Reducing disk writes": https://developer.apple.com/documentation/xcode/reducing-disk-writes (barrier against full flush)
- dotnet/runtime pull request 135261 and issue 124722 (flush errors swallowed on Unix, truncated files on network shares)

## Excluded

- Cap'n Proto, ZeroFormatter, Newtonsoft.Json, FlatBuffers for saves: no advantage over the measured picks for a file that is read completely; not evaluated further; FlatBuffers and protobuf speed are in V43-F07.
- Bit packing, varints, quantization, string tables: covered by the packet pages and J05; for saves only F19's "encode compactly before compressing" is new.
- Event sourcing, content-addressed storage, sharding, database choice, distributed persistence: server architecture without a Unity code decision; F22 and F27 hold the parts that change code.
- catlikecoding persistence tutorials: teaching material, not read; hand-written versioned readers are the last row of F10's table.
- Encryption and anti-cheat: a client-side key protects nothing; server ownership is F27.
- Console storage details: under NDA.
- GDC talks on saving: none searched, the source code above answered the same questions.
