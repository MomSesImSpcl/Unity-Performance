# SD2: Probe: capture, serialize, load, commit, regions, kill tests, file and thread checks, one file on two backends

- URL: none (own probe, scratch project)
- Retrieved: 2026-12-25; Unity 6000.7.1f1, MemoryPack 1.22.0, Collections of the same Editor
- License: own code
- Status: done

@SETUP@

## Findings

@TIMED@

### SD2-F05: A program that dies while it overwrites the save in place leaves no usable save; delete and move leaves only the temp file; `File.Replace` with a backup name leaves a whole save at every point
- Topics: strings-serialization
- Claim: a 8 MB save (header, version, xxHash3 over the payload) exists as v1; a second process writes v2 and kills itself (`Process.Kill` on itself, exit 9) at a named point; a third process checks what is there.

| Killed after | overwrite in place | temp, delete, move | temp, `File.Replace` with backup |
| --- | --- | --- | --- |
| file opened | save empty | not run | save v1, temp broken |
| half written | save broken | save v1, temp broken | save v1, temp broken |
| all written | save v2 | not run | save v1, temp v2 |
| flushed | not run | save v1, temp v2 | save v1, temp v2 |
| old file deleted | not run | **no save**, temp v2 | does not exist |
| swapped | not run | not run | save v2, backup v1 |
| not killed | save v2 | save v2 | save v2, backup v1 |

- Conditions: Windows 10, NTFS. A killed program, not a power cut: what the program handed to Windows survives. Nothing here shows that `Flush(true)` is enough for a power cut; that rests on SD1-F04 and SD1-F05.
- Applies to: IL2CPP and CoreCLR, the same table on both
- Unity 6.7: measured
- Evidence: E4 (runtime check, one run per point and backend)
- Overlaps: none

### SD2-F06: `File.Replace` in a player: overwrites an older backup, accepts `null` as backup, throws without touching a file when the save is missing, read-only or open in another program; `File.Move` refuses an existing target
- Topics: strings-serialization
- Claim: target missing: `FileNotFoundException` (so the first save needs `File.Move`). Target open for reading without `FileShare.Delete`: `IOException`, both files unchanged. Open with `FileShare.Delete`: works. Target read-only: `UnauthorizedAccessException`, both files unchanged. `File.Move` onto an existing file: `IOException`.
- Conditions: Windows 10, NTFS, both files in one folder. Unix not run (SD1-F03 is read from source).
- Applies to: IL2CPP and CoreCLR, same results
- Evidence: E4 (runtime check)

### SD2-F07: A release player does not stop engine calls from a worker thread: `persistentDataPath`, `PlayerPrefs`, `Transform.position`, `GameObject.name`, `Time` and even `new GameObject` return without an error; the Editor throws for each of them
- Topics: concurrency, unity-compat
- Claim: called once from `Task.Run`. Release players (IL2CPP Master, CoreCLR): no exception, no log line, plausible values. Editor 6000.7.1f1: `UnityException: … can only be called from the main thread` for all of these. `JsonUtility` on plain classes and on a ScriptableObject, reading a `NativeArray` and `Debug.Log` work in all three.
- Mechanism: the release player leaves the thread check out (likely, not isolated); the call then runs unsynchronized next to the main thread.
- Conditions: one call each, main thread idle. "Returns a value" is not "is safe". Development players not run.
- Evidence: E4 (runtime check); that such a call races is E1 (Unity documents these APIs as main-thread only)
- Overlaps: SD1-F17

### SD2-F08: MemoryPack file written by one backend and read by the other: only `DateTimeOffset` comes back wrong, without an error; `int?`, `decimal`, `Guid`, `DateTime`, `TimeSpan`, an own unmanaged struct and everything behind them are right
- Topics: strings-serialization
- Claim: one `[MemoryPackable]` class with a value before and after these members, 89 bytes from either backend. Same backend: all members right. Other backend, both directions: `DateTimeOffset` is off by 639,337,877,999,999,940 ticks, all others right.
- Mechanism: the bytes show it: CoreCLR stores the offset in minutes first (`3C-00-00-00`, padding, ticks), IL2CPP the ticks first. MemoryPack copies the struct as memory, both are 16 bytes, so nothing notices.
- Conditions: Windows x64, MemoryPack 1.22.0. `int?` has the same layout on both; its gap bytes are not defined, so two equal states can give different bytes.
- Evidence: E5 (reproducible, both directions, byte dump)
- Overlaps: SD1-F11

## Excluded

- Power-cut test: needs a machine or virtual disk that can be cut; proposal in `research/systems-integration.md`.
