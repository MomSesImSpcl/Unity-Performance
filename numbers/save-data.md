# Numbers: save data

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Unity 6000.7.1f1, MemoryPack 1.22.0, Windows 10 x64 non-development players (IL2CPP Master, CoreCLR), i7-5930K, NVMe disk, NTFS; median of 5 runs, of 3 for disk rows; values are IL2CPP / CoreCLR. Other programs were running; where the lowest run was more than 15 % below the median it stands in brackets.

## Capture, write, load

Rules: [which form to use](../knowledge/coding/save-data.md#which-form-to-use). Objects with id, position, health, flags, a name and 0 to 8 item stacks, about 96 bytes each: plain C# objects in the cache, no Transforms or other engine objects. MemoryPack in its default mode; `VersionTolerant` is slower and larger. In ms:

| Objects | hand-written from the live objects | fill save objects | then MemoryPack | then `JsonUtility` |
| --- | --- | --- | --- | --- |
| 100 | 0.008 / 0.004 | 0.016 / 0.005 | 0.015 / 0.008 | 0.37 / 0.51 |
| 1,000 | 0.069 / 0.030 | 0.12 / 0.029 | 0.12 / 0.057 | 3.8 / 5.2 |
| 10,000 | 0.70 / 0.29 | 1.3 / 0.31 | 1.2 / 0.55 | 49 / 67 |
| 100,000 | 7.9 / 3.3 | 15 / 10 | 12 / 5.7 | 708 / 804 |

- Garbage for 1,000 objects: hand-written and MemoryPack 0, save objects 126 KB, JSON 866 KB. File: 96, 101 and 264 KB.
- Loading 1,000 objects back into live ones: 0.24 / 0.07 ms by hand, 0.45 / 0.20 (0.11) MemoryPack, 3.6 / 4.7 JSON.
- xxHash3 over the 1,000 objects: 0.008 / 0.013 ms.

## Commit and caller

Rules: [pipeline](../knowledge/coding/save-data.md#pipeline). In ms:

| Size | write only | write and `Flush(true)` | temp file, flush, `File.Replace` |
| --- | --- | --- | --- |
| 10 KB | 0.55 / 0.44 | 3.3 (1.6) / 3.2 (1.6) | 10.8 / 10.2 |
| 1 MB | 0.93 / 0.75 | 5.9 (3.3) / 6.0 (2.1) | 12.8 / 12.9 (9.6) |
| 10 MB | 4.2 / 6.2 (4.0) | 19 (14) / 23 (10) | 27 (21) / 32 (18) |
| 100 MB | 91 / 97 | 95 / 137 (93) | 102 / 151 (101) |

How long the calling thread is held:

| Size | `FileStream.WriteAsync` | `File.WriteAllBytesAsync` | `Task.Run` around the whole commit |
| --- | --- | --- | --- |
| 10 KB | 0.51 / 0.40 | 0.48 / 0.43 | 0.02 / 0.02 |
| 1 MB | 0.63 / 0.72 | 0.60 / 0.76 | 0.02 / 0.01 |
| 10 MB | 1.3 / 4.1 | 1.3 / 5.4 | 0.02 / 0.01 |
| 100 MB | 8.7 / 111 (87) | 8.7 / 130 | 0.03 / 0.01 |

## Regions and logs

Rules: [regions](../knowledge/coding/save-worlds.md#regions-only-what-changed), [log](../knowledge/coding/save-worlds.md#log-single-facts-that-must-survive). A 16 MB world of 256 regions of 64 KB, in ms:

| Changed regions | whole world, one commit | one file per region, each with its own commit | all changed appended to one log, one flush |
| --- | --- | --- | --- |
| 8 | 23 / 21 | 74 / 71 | 2.2 / 1.9 |
| 256 | 23 / 21 | 2,442 / 2,377 | 14 / 14 |

- About 9 ms per commit of a small file.
- Written in place in one region file with one flush: 2.6 / 2.3 for 8 regions, 14 / 14 for 256. Not safe against a crash.
- One log record of 1 KB: 1.0 / 1.0 with a flush, 0.03 / 0.03 without.

## Killed while saving

Rule: [save files](../knowledge/coding/save-files.md). A process overwrites an 8 MB save and kills itself at a named point; another one looks at what is left. The same on both backends:

| Killed after | overwrite in place | temp file, delete, move | temp file, `File.Replace` with backup |
| --- | --- | --- | --- |
| file opened | save empty | not run | old save |
| half written | save broken | old save | old save |
| old file deleted | not run | no save, only the temp file | does not happen |
| swapped | not run | not run | new save, old one as backup |

A killed program, not a power cut: what `Flush(true)` adds was not tested.

## One file, two backends

Rule: [save formats](../knowledge/coding/save-formats.md). A MemoryPack file with `int?`, `decimal`, `Guid`, `DateTime`, `DateTimeOffset`, `TimeSpan` and a struct of plain fields, written by one backend and read by the other: only `DateTimeOffset` came back wrong, in both directions, without an error. IL2CPP stores the ticks first, CoreCLR the offset.

## Unity API on a worker

Rule: [what may run on the worker](../knowledge/coding/save-data.md#what-may-run-on-the-worker). Called once from `Task.Run`: `Application.persistentDataPath`, `PlayerPrefs`, `Transform.position`, `GameObject.name`, `Time`, `new GameObject`. The Editor threw for each; both release players returned a value without a message. `JsonUtility` on plain classes and `Debug.Log` worked everywhere.

## Scene objects

Rule: [saving scene objects](../knowledge/coding/save-objects.md). 998 objects, each with its place, a health value, a reference to another object and a short list, 69,872 bytes; placed and spawned ones mixed.

| | IL2CPP / CoreCLR |
| --- | --- |
| write into a kept buffer | 0.36 / 0.63 ms, 0 B |
| load into the objects that are there | 0.44 / 1.6 ms |
| load into an empty scene, all objects made anew | 7.9 / 16 ms |

300 files with one changed byte, read past the checksum: none threw an exception.

## Slots

Rule: [save slots](../knowledge/coding/save-slots.md). 100 slots of 1 MB with a picture of 12 KB each, files in the cache of the system.

- Read only the front of each file: 19 / 7.6 ms. Read all files: 72 / 30 ms.
- Picture at 1280 x 720: small copy on the GPU and `AsyncGPUReadback` 0.031 / 0.040 ms, callback 0.045 / 0.12 ms, the encoder on a worker. `ReadPixels` and `EncodeToPNG` at full size: 37 ms on the main thread.
