# SD2: Probe: capture, serialize, load, commit, regions, kill tests, file and thread checks, one file on two backends

- URL: none (own probe, scratch project)
- Retrieved: 2026-12-25; Unity 6000.7.1f1, MemoryPack 1.22.0, Collections of the same Editor
- License: own code
- Status: done

Setup of the timed parts: Windows 10 x64 non-development players (IL2CPP Master, CoreCLR), i7-5930K, High performance plan, Samsung 970 EVO Plus (NVMe), NTFS, `Application.persistentDataPath`. 15 samples per run (7 for 100,000 objects, 5 for 100 MB, 10 for regions, 50 for log records), median; first run dropped, median of 5 runs, of 3 for everything that touches the disk. Warm-up 1 s per row on CoreCLR. World: objects with id, prefab number, position, rotation, health, flags, a name (about 25 characters) and 0 to 8 item stacks; 96 bytes per object in the hand-written format.

Noise: other programs used 8-85 % of the processor. The runs of one row spread (highest minus lowest, divided by the median) by up to 98 % on IL2CPP and 171 % on CoreCLR, mostly upwards; the lowest run is given in brackets where it is more than 15 % below the median and matters.

## Findings

### SD2-F01: Writing the bytes straight from the live objects takes a third or less of the time of filling save objects and serializing them with MemoryPack, and makes no garbage; `JsonUtility` takes 25 to 140 times as long as MemoryPack and makes a file 2.6 times as large
- Topics: strings-serialization, allocation-gc
- Claim: ms, IL2CPP / CoreCLR, into a reused buffer:

| Objects | hand-written, from live objects | fill save objects | then MemoryPack | then `JsonUtility` and UTF-8 |
| --- | --- | --- | --- | --- |
| 100 | 0.008 / 0.004 | 0.016 / 0.005 | 0.015 / 0.008 | 0.37 / 0.51 |
| 1,000 | 0.069 / 0.030 | 0.12 / 0.029 | 0.12 / 0.057 | 3.8 / 5.2 |
| 10,000 | 0.70 / 0.29 | 1.3 / 0.31 | 1.2 / 0.55 | 49 / 67 |
| 100,000 | 7.9 / 3.3 | 14.7 / 10.1 | 12.0 / 5.7 | 708 / 804 |

- Garbage for 1,000 objects: hand-written and MemoryPack 0 B, save objects 126 KB, `JsonUtility` 866 KB (exact on CoreCLR). File: 96 KB, 101 KB (MemoryPack), 264 KB (JSON).
- xxHash3 over the result: 1,000 objects 0.008 / 0.013 ms, 100,000 objects 0.79 / 1.3 ms.
- Conditions: MemoryPack in its default mode, not `VersionTolerant`, which writes more (SD1-F10). Warm caches, plain C# objects; reading Transforms or other engine objects during the capture costs more and is not included. MemoryPack from live types that are the save types needs no save objects.
- Applies to: IL2CPP, CoreCLR, Windows x64
- Evidence: E5

### SD2-F02: Loading: the hand-written reader takes about half the time of MemoryPack, `JsonUtility` 7 to 33 times as long as MemoryPack
- Topics: strings-serialization
- Claim: ms, IL2CPP / CoreCLR, bytes to live objects, all lengths checked by the hand-written reader:

| Objects | hand-written | MemoryPack | `JsonUtility` |
| --- | --- | --- | --- |
| 100 | 0.029 / 0.009 | 0.052 / 0.015 | 0.39 / 0.49 |
| 1,000 | 0.24 / 0.070 | 0.45 / 0.20 (0.11) | 3.6 / 4.7 |
| 10,000 | 2.6 / 0.73 | 4.7 / 2.2 (1.1) | 42 / 52 |
| 100,000 | 27 / 20 | 51 / 40 | 446 / 588 |

- Conditions: MemoryPack and `JsonUtility` include the copy from save objects to live objects. Creating GameObjects is not included.
- Evidence: E5

### SD2-F03: One safe commit (temp file, flush, `File.Replace` with backup) takes about 10 ms however small the file is; the async file methods hold the caller for the write itself on CoreCLR
- Topics: strings-serialization, concurrency
- Claim: ms, IL2CPP / CoreCLR, median (lowest run):

| Size | write only | write and `Flush(true)` | temp, flush, replace |
| --- | --- | --- | --- |
| 10 KB | 0.55 / 0.44 | 3.3 (1.6) / 3.2 (1.6) | 10.8 / 10.2 |
| 1 MB | 0.93 / 0.75 | 5.9 (3.3) / 6.0 (2.1) | 12.8 / 12.9 (9.6) |
| 10 MB | 4.2 / 6.2 (4.0) | 19 (14) / 23 (10) | 27 (21) / 32 (18) |
| 100 MB | 91 / 97 | 95 / 137 (93) | 102 / 151 (101) |

How long the calling thread is held:

| Size | `FileStream.WriteAsync` | `File.WriteAllBytesAsync` | `Task.Run` around the whole commit |
| --- | --- | --- | --- |
| 10 KB | 0.51 / 0.40 | 0.48 / 0.43 | 0.016 / 0.018 |
| 1 MB | 0.63 / 0.72 | 0.60 / 0.76 | 0.016 / 0.014 |
| 10 MB | 1.3 / 4.1 | 1.3 / 5.4 | 0.018 / 0.015 |
| 100 MB | 8.7 / 111 (87) | 8.7 / 130 (117) | 0.026 / 0.013 |

- Mechanism (derived from the times): opening the file runs on the caller in both async forms. The write goes into the system's file cache; on CoreCLR it finished before the call returned (the held time equals the time of a plain write), on IL2CPP only part of it is on the caller.
- Conditions: one fast NVMe disk, Windows; a hard disk, a phone or a disk under load is slower. The async forms here do not flush.
- Evidence: E5

### SD2-F04: Every separate commit costs about 9 ms, so 256 changed regions as 256 files take 2.4 s, in one file with one flush 14 ms; a flushed log record of 1 KB takes 1 ms
- Topics: strings-serialization
- Claim: world of 16 MB in 256 regions of 64 KB, ms, IL2CPP / CoreCLR:

| Changed | whole file, one commit | one file per region, each committed | in place in one file, one flush | appended to a log, one flush |
| --- | --- | --- | --- | --- |
| 8 | 23 / 21 | 74 / 71 | 2.6 / 2.3 | 2.2 / 1.9 |
| 256 | 23 / 21 | 2,442 / 2,377 | 13.6 / 14.3 | 13.8 / 13.6 |

- One log record of 1 KB: 1.05 / 0.96 with a flush, 0.035 / 0.026 without.
- Conditions: each region file went through temp, flush and `File.Replace`; writing region files under new names with one flush each and a single manifest commit was not run. In place is fast but not safe (SD1-F21).
- Evidence: E5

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
