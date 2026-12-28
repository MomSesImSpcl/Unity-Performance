# Save games and other state that must survive a restart

Read this whole page before you write the code. Where it applies: savegames and save files, save slots, autosave, checkpoints, progress, inventories, settings, persistent world state, server state written to a disk; also when you serialize and deserialize game state for any of these.

## Which form to use

- **A few settings** (volume, language): `PlayerPrefs` ([limits](save-files.md#playerprefs)). Nothing a player would miss.
- **Progress or a world that is written into memory within the frame** (10,000 plain C# objects: 0.7 ms on a desktop with a hand-written writer; reading Transforms and other engine objects costs more): one file per slot with everything in it, the two classes below. One file always agrees with itself. No save manager, provider interface, region layer or database on top: they solve size or several writers.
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

```csharp
public static unsafe class SaveFile
{
    const uint Magic = 0x31564153;
    [StructLayout(LayoutKind.Sequential)]
    struct Header { public uint Magic; public int Version, Length; public uint Counter; public ulong Hash; } // 24 bytes, no gaps
    public const int HeaderSize = 24;

    // Runs on a worker. buffer: HeaderSize free bytes, then the payload. The save counts once this returns.
    public static void Write(string path, byte[] buffer, int payload, int version, uint counter)
    {
        int size = HeaderSize + payload;
        fixed (byte* b = buffer)
        {
            var h = (Header*)b;
            *h = new Header { Magic = Magic, Version = version, Length = payload, Counter = counter };
            h->Hash = Hash(b, size);
        }
        using (var s = new FileStream(path + ".tmp", FileMode.Create, FileAccess.Write, FileShare.None, 1))
        {
            s.Write(buffer, 0, size);
            s.Flush(true);                        // through the system's cache to the disk
        }
        Commit(path);
    }

    // The newest whole file: save, unfinished swap or backup. null: there is none; if path + ".broken" exists, there was one.
    // Throws when a file cannot be opened: that is not "no save". Then look at Version: a file newer than the game
    // is refused with a message and kept, no AutoSave.Init with its path.
    public static byte[] Read(string path)
    {
        byte[] main = Load(path), tmp = Load(path + ".tmp");
        if (main == null && File.Exists(path))    // damaged: out of the way, or the next swap makes it the backup
            Try(() => { File.Delete(path + ".broken"); File.Move(path, path + ".broken"); });
        byte[] best = main ?? Load(path + ".bak");
        if (tmp == null || Counter(tmp) <= Counter(best)) return best;
        Try(() => Commit(path));
        return tmp;
    }

    // One file, null if missing or damaged. For path + ".bak" when a file with a right checksum cannot be parsed.
    public static byte[] Load(string file)
    {
        if (!File.Exists(file)) return null;
        byte[] f = File.ReadAllBytes(file);
        return IsWhole(f) ? f : null;
    }

    public static int Version(byte[] file) => BitConverter.ToInt32(file, 4);
    public static uint Counter(byte[] file) => file == null ? 0 : BitConverter.ToUInt32(file, 12);

    static void Commit(string path)
    {
        for (int tries = 0; ; tries++)
            try
            {
                if (File.Exists(path)) File.Replace(path + ".tmp", path, path + ".bak");
                else File.Move(path + ".tmp", path);
                return;
            }
            catch (IOException) when (tries < 5) { Thread.Sleep(20); } // a virus scanner or cloud client has the file open
    }

    // Repairs while loading: the data is already in memory, the next load tries again.
    static void Try(Action repair)
    {
        try { repair(); } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { }
    }

    static bool IsWhole(byte[] f)
    {
        if (f.Length < HeaderSize) return false;
        fixed (byte* b = f)
        {
            var h = (Header*)b;
            ulong hash = h->Hash;
            if (h->Magic != Magic || h->Length != f.Length - HeaderSize) return false;
            h->Hash = 0;
            bool ok = Hash(b, f.Length) == hash;
            h->Hash = hash;
            return ok;
        }
    }

    static ulong Hash(byte* p, int n) { var h = xxHash3.Hash64(p, n); return h.x | (ulong)h.y << 32; } // Unity.Collections
}
```

Why each step is there, and what differs per platform: [save files](save-files.md). Without `unsafe` or Collections: `BinaryPrimitives` and another [checksum](hashing.md), same steps.

## Autosave

```csharp
// Captures on the main thread, writes on one worker, never two writes at once.
// One per slot, in the persistent scene: a second one on the same path would write the same temp file.
public abstract class AutoSave : MonoBehaviour
{
    const int Version = 3;
    byte[] buffer = new byte[64 * 1024];
    string path;
    uint counter;
    bool wanted;
    Task running;                                 // null: nothing to wait for or to look at

    // True while the state must not be saved: until Init, during a load, while it is half changed.
    // Not enabled = false: a disabled component still gets OnApplicationQuit.
    public bool Hold { get; set; } = true;
    public bool Saving => wanted || running != null;
    public Exception Error { get; private set; }  // of the last save; null: it is on the disk

    // Main thread: writes the state behind SaveFile.HeaderSize, grows the buffer if needed, returns the payload size.
    protected abstract int Capture(ref byte[] buffer);

    // Call when the loaded or new state is complete. path: from Application.persistentDataPath, read on the main thread.
    // counter: SaveFile.Counter of the loaded file.
    public void Init(string path, uint counter) { this.path = path; this.counter = counter; Hold = false; }

    public void Request() => wanted = true;       // requests during a running save become one save after it

    void Update()
    {
        if (running != null && running.IsCompleted) Finish();
        if (running == null && wanted && !Hold) Save(background: true);
    }

    void OnApplicationPause(bool paused) { if (paused && Application.isMobilePlatform) SaveNow(); } // the last certain call there
    void OnApplicationQuit() => SaveNow();

    void SaveNow()
    {
        if (running != null) Finish();
        if (Hold) return;
        Save(background: false);
        Finish();
    }

    void Save(bool background)
    {
        int size = Capture(ref buffer);
        wanted = false;
        byte[] bytes = buffer;
        uint number = ++counter;
        Action write = () => SaveFile.Write(path, bytes, size, Version, number);
#if UNITY_WEBGL && !UNITY_EDITOR
        background = false;                       // no managed threads
#endif
        running = background ? Task.Run(write) : RunHere(write);
    }

    static Task RunHere(Action write)
    {
        try { write(); return Task.CompletedTask; } catch (Exception e) { return Task.FromException(e); }
    }

    // Waits if the save still runs.
    void Finish()
    {
        Error = null;
        try { running.Wait(); } catch (AggregateException e) { Error = e.InnerException; Debug.LogException(Error); }
        running = null;
    }
}
```

- One writer per slot, one waiting request. A queue of snapshots only writes states that are out of date.
- Show "saved" when `Saving` turns false and `Error` is null, not when the save was requested. Tell the player about an error; the next request tries again.
- `Hold = true` while a save is being loaded and while the state is half changed (a cutscene that moves items, a scene change). Without it, quitting in that moment swaps a half state over the good save.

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
