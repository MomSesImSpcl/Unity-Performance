# Save games and other state that must survive a restart

Read this whole page before you write the code. Where it applies: savegames and save files, save slots, autosave, checkpoints, progress, inventories, settings, persistent world state, server state written to a disk; also when you serialize and deserialize game state for any of these.

## Which form to use

- **A few settings** (volume, language): `PlayerPrefs` ([limits](save-files.md#playerprefs)). Nothing a player would miss.
- **Progress or a world that is written into memory within the frame** (10,000 plain C# objects: 0.7 ms on a desktop with a hand-written writer; reading Transforms and other engine objects costs more): one file per slot with everything in it, the two classes `SaveFile` and `AutoSave` below. One file always agrees with itself. No save manager, provider interface, region layer or database on top: they solve size or several writers.
- **More than that, or a large world of which little changes**: [parts, regions, logs, SQLite](save-worlds.md).
- **A generated world**: seed, version of the generator, and only what the player changed ([regions](save-worlds.md#regions-only-what-changed)).
- **State that belongs to a server, several players or real value**: a database transaction, not a file ([server](save-sync.md#server)).
- **Cloud saves**: the same local file first, then [sync](save-sync.md).

**Who writes the bytes:**

- **A hand-written writer straight from the live objects** into a reused `byte[]`: no copy of the state, no garbage, a third or less of the time of filling save objects and serializing them ([numbers](../../numbers/save-data.md#capture-write-load)). For everything with many entries.
- **A serializer** for small or often changing save types: less code, versions built in, but a second set of objects to fill unless the live types are the save types. MemoryPack `VersionTolerant` for a player's own saves, MessagePack 4 for saves that players share ([versions and limits](save-formats.md)).
- **JSON (`JsonUtility`)** only for small files a person edits: 1,000 objects take 4 to 5 ms and 0.9 MB of garbage, 30 times MemoryPack or more, in a file 2.6 times as large.

## Pipeline

1. **Capture on the main thread, in one go**: write the bytes into the reused buffer. The written bytes are the snapshot; the game goes on afterwards. No copy of the object graph for a worker.
2. **On one worker**: compress if [size counts](save-formats.md#compression), checksum, write, flush, swap. The disk part takes 10 to 30 ms for 10 KB to 10 MB on a fast SSD ([numbers](../../numbers/save-data.md#commit-and-caller)) and never runs on the main thread, except on Web and in the last save before the app stops.
3. `async` file methods are no replacement for the worker: they hold the calling thread for half a millisecond or more to open the file, and on CoreCLR for the whole write (100 MB: 0.1 s); `Task.Run` for 0.02 ms.

## The file

Copy [`templates/SaveFile.cs`](../../templates/SaveFile.cs) unchanged, unless the project has its own (tests: [`SaveTests.cs`](../../templates/SaveTests.cs)). It needs "Allow 'unsafe' code" and `com.unity.collections`.

| Member | What it does |
| --- | --- |
| `SaveFile.Write(path, buffer, payload, version, counter)` | On a worker. `buffer`: `HeaderSize` (24) free bytes, then the payload. Header with checksum, temp file, flush to the disk, swap with a backup. The save counts once it returns |
| `SaveFile.Read(path)` | The newest whole file: save, unfinished swap or backup; the payload begins at `HeaderSize`. `null`: there is none; if `path + ".broken"` exists, there was one. **Throws when a file cannot be opened: that is not "no save"** |
| `SaveFile.Load(file)` | One file, `null` if missing or damaged. For `path + ".bak"` when a file with a right checksum cannot be parsed |
| `SaveFile.Version(file)`, `SaveFile.Counter(file)` | From the header. A file newer than the game is refused with a message and kept: no `AutoSave.Init` with its path |

```csharp
byte[] file = SaveFile.Read(path);
if (file != null && SaveFile.Version(file) > SaveVersion) { ShowNewerSave(); return; }   // keep it, AutoSave stays on Hold
if (file != null) Parse(new ReadOnlySpan<byte>(file, SaveFile.HeaderSize, file.Length - SaveFile.HeaderSize));
else StartNewGame();
autoSave.Init(path, SaveFile.Counter(file));
```

Why each step is there, and what differs per platform: [save files](save-files.md). If you write it yourself without `unsafe` or Collections: `BinaryPrimitives` and another [checksum](hashing.md), same steps.

## Autosave

Copy [`templates/AutoSave.cs`](../../templates/AutoSave.cs) unchanged. It captures on the main thread and writes on one worker, never two writes at once. One component per slot, in the scene that stays loaded: a second one on the same path would write the same temp file. Derive from it:

```csharp
public sealed class GameSave : AutoSave
{
    protected override int Version => 3;          // of the format; raise it with each change

    // Main thread: writes the state behind SaveFile.HeaderSize, grows the buffer if needed, returns the payload size.
    protected override int Capture(ref byte[] buffer)
    {
        _writer.Restart(buffer, SaveFile.HeaderSize);   // SaveWriter from templates/SaveParts.cs, or your own writer
        _writer.Int(_gold);
        buffer = _writer.Buffer;
        return _writer.Position - SaveFile.HeaderSize;
    }

    private readonly SaveWriter _writer = new SaveWriter(new byte[1024], 0);
    private int _gold;
}
```

- `Init(path, counter)` when the loaded or new state is complete; until then `Hold` is `true` and nothing is saved. `path` from `Application.persistentDataPath`, `counter` from `SaveFile.Counter` of the loaded file.
- `Request()` at a checkpoint or on a timer. Requests during a running save become one save after it.
- It saves by itself in `OnApplicationQuit` and, on phones, in `OnApplicationPause`: the last certain call there. On the Web it writes on the main thread, which has no managed threads beside it.
- One writer per slot, one waiting request. A queue of snapshots only writes states that are out of date.
- Show "saved" when `Saving` turns false and `Error` is null, not when the save was requested. Tell the player about an error; the next request tries again.
- `Hold = true` while a save is being loaded and while the state is half changed (a cutscene that moves items, a scene change). Without it, quitting in that moment swaps a half state over the good save. Not `enabled = false`: a disabled component still gets `OnApplicationQuit`.

## What to save

- **Data, not objects**: numbers and ids, no references. Unity has no id to save in a player: `EntityId` and instance ids change with every start, names are not unique, `GlobalObjectId` is for the Editor.
  - Content (prefab, item, quest): a fixed number or GUID in the asset, looked up in a registry built in the Editor.
  - Objects placed in a scene: an id stored on the component, filled in the Editor and checked for duplicates (a copied object copies its id).
  - Spawned objects: the content id plus a number from a counter that is saved too.
- **Placed objects**: save only the changed ones, and the ids of the destroyed ones, else collected items come back.
- **An id the game no longer knows** (removed item, missing mod): keep its bytes and write them back, do not drop them silently.
- Leave out what can be computed again.
- `ScriptableObject` assets are not storage: a player forgets changes to them.

## What may run on the worker

- Yes: `System.IO`, compression, hashing, your own writer over plain data, serializers, `JsonUtility` on plain classes.
- No: `Application.persistentDataPath`, `PlayerPrefs`, `Time`, and every member of `UnityEngine.Object`. **The Editor throws**; IL2CPP and CoreCLR release players run these calls without a message and race with the main thread (development players not tested) ([test](../../numbers/save-data.md#unity-api-on-a-worker)). So run every save path once in the Editor.

## Open only if

- you write the file code yourself, build for mobile, Web or consoles, or use `PlayerPrefs`: [save files](save-files.md)
- the save type will change, you pick a serializer, compress, or read files players can edit: [save formats](save-formats.md)
- the capture is too slow, the world is large, or loading freezes: [large worlds](save-worlds.md)
- saves go to a cloud or a server: [sync and servers](save-sync.md)
- play moves, spawns or removes GameObjects, saves refer to other objects, or several systems write into one save: [scene objects](save-objects.md)
- a menu with several saves, pictures of the saves, overwrite and delete: [save slots](save-slots.md)
