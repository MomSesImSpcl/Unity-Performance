# Saving scene objects: placed and spawned objects, references between them, several systems in one file

Detail page of [save data](save-data.md), which has the file and the autosave (`SaveFile`, `AutoSave`). For worlds in which play moves, changes, spawns and removes GameObjects, and for quick load in the running scene.

How it works: every object that can change has an id, its components write their own block, and one object that is no component walks the living objects when a save is made. Nothing is recorded while the game runs, except which placed objects were removed.

- **Load in three passes**: create all objects, remove what the save does not know, then hand out state and references. A reference to an object that comes later in the file is otherwise empty.
- **Load without reloading the scene** is the same call: an object in both keeps its instance and gets the saved state, one only in the save is spawned, one spawned later goes. A system, component or placed object without an entry in the save keeps the state it has: so load only saves of the same playthrough this way. For another slot load the scene again and make the systems new.
- **Reference = the id of the object.** To a child or component inside it: id plus the index in `Targets`, a list on the prefab that only grows at the end.
- **"Removed" is written by the code that removes** (`world.Remove(o)`, first for the objects with an id that it carries). `OnDestroy` cannot tell it: it also runs when the scene is unloaded and when the game quits, and never for an object that was never active.
- **Order**: `Instantiate` runs `Awake` and `OnEnable` at once, then comes `Read`, and `Start` finds the loaded state. So defaults go into field initializers or `Awake`: a default set in `Start` overwrites the loaded value. Searches for neighbours and what is derived from the state go into `Start`; after a load in the running scene it does not run again, so there `Read` refreshes them itself. Loading over several frames: create under an inactive parent; `Awake` then runs after `Read`, so `Read` must not need it and it must set no defaults.
- **Lists of another length**: clear and add, or reuse the first entries; never expect the saved length.
- **Kinds of effects, items or quest steps with a common base class**: a number per class in a `switch` that creates it. Never the type name: it changes with a rename, and a file must not choose what is created.
- **Prefabs with much content**: the registry refers to all of them, so all are in memory with it. From some hundred large prefabs store an Addressables key per number instead.
- Not for thousands of simple things (blocks, trees, items on the ground): those are rows in an array, not objects with components ([large worlds](save-worlds.md)).

1,000 objects with references, 70 bytes each: 0.36 / 0.63 ms to write, without garbage; 0.44 / 1.6 ms to load into the objects that are there, 7.9 / 16 ms when all have to be made (IL2CPP / CoreCLR, [numbers](../../numbers/save-data.md#scene-objects)).

## Blocks: several systems in one file

Each system (world, inventory, quests) writes a block with a number, a version of its own and its length. Use this only when several systems write; one system is simpler with one method. It stays one file with one commit: blocks in files of their own would no longer agree after a crash.

- **Raise the version of the file (`AutoSave.Version`) with the version of any block.** The version of a block is for reading old saves; only the version of the file makes an older game refuse a newer save instead of cutting it down.
- **Unknown blocks of systems stay in the save**: from a missing mod or a scene that is not loaded. `Remove` keeps the state of a system that ends, `Add` gives it back.
- **Never save before the load has been tried**: "no file" is a new game, "file refused" is not. A store that starts empty and saves at quit wipes the progress of everybody whose file could not be read once (`AutoSave.Hold`).

### `SaveParts`: blocks with number, version and length

```csharp
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using UnityEngine;

/// One block of the save, written and read by the system or component that owns the state.
public interface ISavePart
{
    int Number { get; }                 // fixed for ever, one per class (per scene for SavedWorld), never used again
    int Version { get; }                // of this block alone; Read gets the version of the file in SaveReader.Version
    void Write(SaveWriter w);
    void Read(ref SaveReader r);
}

public sealed class SaveWriter
{
    public byte[] Buffer;
    public int Position;
    public SaveWriter(byte[] buffer, int start) { Buffer = buffer; Position = start; }

    public void Int(int value) => BinaryPrimitives.WriteInt32LittleEndian(Space(4), value);
    public void IntAt(int position, int value) => BinaryPrimitives.WriteInt32LittleEndian(Buffer.AsSpan(position), value);
    public void Float(float value)      // the reader refuses NaN and infinity: for "not set" write a flag
    {
        if (!float.IsFinite(value)) { Debug.LogError("NaN or infinity in the save, 0 written"); value = 0; }
        Int(BitConverter.SingleToInt32Bits(value));
    }
    public void Vector(Vector3 v) { Float(v.x); Float(v.y); Float(v.z); }
    public void Bytes(ReadOnlySpan<byte> bytes) => bytes.CopyTo(Space(bytes.Length));
    public void Reference(SavedObject target) => Int(target ? target.Id : 0);     // a destroyed target counts as none

    // number, version, length, content: a reader can skip or keep what it does not know
    public void Part(ISavePart part)
    {
        Int(part.Number);
        Int(part.Version);
        Int(0);
        int start = Position;
        part.Write(this);
        IntAt(start - 4, Position - start);
    }

    Span<byte> Space(int size)
    {
        if (Position + size > Buffer.Length) Array.Resize(ref Buffer, Math.Max(Buffer.Length * 2, Position + size));
        Position += size;
        return Buffer.AsSpan(Position - size, size);
    }
}

/// Reads past the end or outside the limits set Failed and give 0, so loops check it.
public ref struct SaveReader
{
    ReadOnlySpan<byte> rest;
    readonly SavedWorld world;
    public readonly int Version;
    public bool Failed;
    public SaveReader(ReadOnlySpan<byte> data, int version = 0, SavedWorld world = null) { rest = data; Version = version; this.world = world; Failed = false; }
    public bool More => !Failed && rest.Length > 0;

    public int Int() { var b = Bytes(4); return b.Length == 4 ? BinaryPrimitives.ReadInt32LittleEndian(b) : 0; }
    public int Int(int min, int max) { int v = Int(); if (v >= min && v <= max) return v; Failed = true; return min; }
    public float Float() { float v = BitConverter.Int32BitsToSingle(Int()); if (float.IsFinite(v)) return v; Failed = true; return 0; }
    public Vector3 Vector() => new Vector3(Float(), Float(), Float());
    public SavedObject Reference() => world.Find(Int());
    public ReadOnlySpan<byte> Bytes(int size)
    {
        if (size < 0 || size > rest.Length) { Failed = true; rest = default; return default; }
        var b = rest.Slice(0, size);
        rest = rest.Slice(size);
        return b;
    }
    public SaveReader Part(out int number)
    {
        number = Int();
        int version = Int();
        return new SaveReader(Bytes(Int()), version, world);
    }
    public byte[] Rest() => rest.ToArray();
}

/// All systems in one file with one commit. Blocks nobody asks for (newer version, missing mod, unloaded scene) stay in the save.
public sealed class SaveParts
{
    readonly List<ISavePart> parts = new List<ISavePart>();
    readonly List<(int number, int version, byte[] bytes)> waiting = new List<(int, int, byte[])>();
    readonly SavedWorld world;
    public SaveParts(SavedWorld world) { this.world = world; parts.Add(world); }      // first: the others may refer to its objects

    // Before or after Read. False: its block is damaged.
    public bool Add(ISavePart part)
    {
        if (parts.Exists(p => p.Number == part.Number)) throw new ArgumentException($"two parts with the number {part.Number}");
        parts.Add(part);
        int i = waiting.FindIndex(w => w.number == part.Number);
        if (i < 0) return true;
        var r = new SaveReader(waiting[i].bytes, waiting[i].version, world);
        waiting.RemoveAt(i);
        part.Read(ref r);
        return !r.Failed;
    }

    // The system ends (its scene is unloaded), its state stays.
    public void Remove(ISavePart part)
    {
        parts.Remove(part);
        var w = new SaveWriter(new byte[1024], 0);
        part.Write(w);
        waiting.Add((part.Number, part.Version, w.Buffer.AsSpan(0, w.Position).ToArray()));
    }

    public void Write(SaveWriter w)
    {
        foreach (var part in parts) w.Part(part);
        foreach (var (number, version, bytes) in waiting) { w.Int(number); w.Int(version); w.Int(bytes.Length); w.Bytes(bytes); }
    }

    // False: damaged. Then read the backup the same way; it replaces what this one has set.
    public bool Read(ReadOnlySpan<byte> payload)
    {
        waiting.Clear();
        var r = new SaveReader(payload, 0, world);
        while (r.More)
        {
            var content = r.Part(out int number);
            if (r.Failed) return false;
            var part = parts.Find(p => p.Number == number);
            if (part == null) { waiting.Add((number, content.Version, content.Rest())); continue; }
            part.Read(ref content);
            if (content.Failed) return false;
        }
        return !r.Failed;
    }
}
```

`AutoSave.Capture` is then `var w = new SaveWriter(buffer, SaveFile.HeaderSize); parts.Write(w); buffer = w.Buffer; return w.Position - SaveFile.HeaderSize;` with a kept `SaveWriter`, and loading is `parts.Read(new ReadOnlySpan<byte>(file, SaveFile.HeaderSize, file.Length - SaveFile.HeaderSize))`; when that is false, the same with `SaveFile.Load(path + ".bak")`.

## Objects: id per GameObject, prefab registry, load in three passes

### `SavedObject`: the id

```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// On the root of everything that play can change, spawn or remove. The ISavePart components beside it hold its state.
[DisallowMultipleComponent]
public sealed class SavedObject : MonoBehaviour
{
    public int Id;                      // placed in a scene: above 0, set below. Spawned: below 0, from SavedWorld
    public int Prefab;                  // its number in SaveRegistry
    public Component[] Targets;         // children and components others may refer to, by index: only append
    ISavePart[] parts;
    public ISavePart[] Parts => parts ??= GetComponents<ISavePart>();

#if UNITY_EDITOR
    static readonly Dictionary<(Scene, int), SavedObject> editorIds = new Dictionary<(Scene, int), SavedObject>();
    // Unity also calls this while it loads a scene or builds, and forgets what is set then. So the id comes a moment later.
    void OnValidate() => UnityEditor.EditorApplication.delayCall += GiveId;

    void GiveId()
    {
        if (this == null || Application.isPlaying) return;
        var scene = gameObject.scene;
        if (!scene.IsValid() || UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(gameObject) != null)   // a prefab has none
        {
            if (Id != 0) { Id = 0; UnityEditor.EditorUtility.SetDirty(this); }
            return;
        }
        if (Id > 0 && (!editorIds.TryGetValue((scene, Id), out var owner) || owner == null || owner == this)) { editorIds[(scene, Id)] = this; return; }
        do Id = Random.Range(1, int.MaxValue); while (editorIds.ContainsKey((scene, Id)));   // new, or a copy: the original keeps its id
        editorIds[(scene, Id)] = this;
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
    }
#endif
}
```

### `SaveRegistry`: a number for each prefab

```csharp
using System.Collections.Generic;
using UnityEngine;

/// Number to prefab.
[CreateAssetMenu]
public sealed class SaveRegistry : ScriptableObject
{
    [SerializeField] List<SavedObject> prefabs = new List<SavedObject>();
    [SerializeField] int lastNumber;                       // so that the number of a deleted prefab never comes back
    Dictionary<int, SavedObject> byNumber;

    public SavedObject Find(int number)
    {
        if (byNumber == null)
        {
            byNumber = new Dictionary<int, SavedObject>(prefabs.Count);
            foreach (var prefab in prefabs) byNumber.Add(prefab.Prefab, prefab);
        }
        return byNumber.TryGetValue(number, out var found) ? found : null;
    }

#if UNITY_EDITOR
    [ContextMenu("Fill")]
    public void Fill()
    {
        prefabs.Clear();
        byNumber = null;
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:Prefab"))
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<SavedObject>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
            if (prefab == null) continue;
            var twin = prefabs.Find(p => p.Prefab == prefab.Prefab);
            if (prefab.Prefab > 0 && twin != null) throw new System.InvalidOperationException($"{prefab.name} and {twin.name} have the same number: set it to 0 on the newer one, fill again");
            if (prefab.Prefab == 0) { prefab.Prefab = ++lastNumber; UnityEditor.EditorUtility.SetDirty(prefab); }
            lastNumber = Mathf.Max(lastNumber, prefab.Prefab);
            prefabs.Add(prefab);
        }
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.AssetDatabase.SaveAssets();
    }
#endif
}
```

### `SavedWorld`: write, load, spawn, remove

```csharp
using System.Collections.Generic;
using UnityEngine;

/// The placed and spawned objects of a scene as one part of the save. Not a component: it outlives the objects.
public sealed class SavedWorld : ISavePart
{
    readonly SaveRegistry registry;
    readonly Dictionary<int, SavedObject> objects = new Dictionary<int, SavedObject>();
    readonly HashSet<int> removed = new HashSet<int>(), seen = new HashSet<int>();    // removed: placed objects that play took away
    readonly List<byte[]> unknown = new List<byte[]>();                               // objects whose prefab this version lacks
    readonly List<SavedObject> gone = new List<SavedObject>();
    int lastSpawned;
    public SavedWorld(SaveRegistry registry, int number = 1) { this.registry = registry; Number = number; }
    public int Number { get; }
    public int Version => 1;
    public SavedObject Find(int id) => objects.TryGetValue(id, out var o) ? o : null;

    public void AddPlaced(SavedObject o) => objects.Add(o.Id, o);        // each SavedObject of the scene, inactive ones too, once it is loaded
    public SavedObject Spawn(SavedObject prefab, Vector3 position, Quaternion rotation) => Create(prefab, --lastSpawned, position, rotation);

    // The only way play removes one. Not OnDestroy: that also runs when a scene unloads or the game quits.
    public void Remove(SavedObject o)
    {
        o.gameObject.SetActive(false);
        if (o.Id > 0) { removed.Add(o.Id); return; }                      // kept, so that a load in the running scene can bring it back
        objects.Remove(o.Id);
        Object.Destroy(o.gameObject);
    }

    // Destroyed without Remove, for example as a child of a removed object: report it, and save the rest.
    void DropDestroyed()
    {
        gone.Clear();
        foreach (var o in objects.Values) if (!o) gone.Add(o);
        foreach (var o in gone)
        {
            objects.Remove(o.Id);
            if (!removed.Contains(o.Id)) Debug.LogError($"Saved object {o.Id} was destroyed without SavedWorld.Remove");
        }
        gone.Clear();
    }

    public void Write(SaveWriter w)
    {
        DropDestroyed();
        w.Int(lastSpawned);
        w.Int(removed.Count);
        foreach (int id in removed) w.Int(id);
        int countAt = w.Position, count = unknown.Count;
        w.Int(0);
        foreach (var o in objects.Values)
        {
            if (removed.Contains(o.Id)) continue;
            count++;
            int start = w.Position;
            w.Int(0);
            w.Int(o.Id);
            w.Int(o.Id > 0 ? 0 : o.Prefab);
            o.transform.GetPositionAndRotation(out var position, out var rotation);
            w.Vector(position);
            w.Vector(rotation.eulerAngles);
            foreach (var part in o.Parts) w.Part(part);
            w.IntAt(start, w.Position - start - 4);
        }
        foreach (var bytes in unknown) { w.Int(bytes.Length); w.Bytes(bytes); }
        w.IntAt(countAt, count);
    }

    public void Read(ref SaveReader r)
    {
        DropDestroyed();
        foreach (int id in removed) Find(id)?.gameObject.SetActive(true);
        removed.Clear(); unknown.Clear(); seen.Clear();
        lastSpawned = r.Int(int.MinValue, 0);
        for (int n = r.Int(0, 1 << 20); n > 0 && !r.Failed; n--)
        {
            var o = Find(r.Int());
            if (o == null) continue;                                       // no longer in the scene of this version
            removed.Add(o.Id);
            o.gameObject.SetActive(false);
        }
        int count = r.Int(0, 1 << 20);
        var again = r;                                                     // the same bytes for the second pass

        // 1: every object exists before anything refers to it
        for (int i = 0; i < count; i++)
        {
            var bytes = r.Bytes(r.Int());
            var e = new SaveReader(bytes);
            int id = e.Int(), number = e.Int();
            var position = e.Vector();
            var rotation = Quaternion.Euler(e.Vector());
            if (r.Failed || e.Failed) { r.Failed = true; return; }
            var o = Find(id);
            if (o != null && id < 0 && o.Prefab != number) { Remove(o); o = null; }   // after a load the ids of later objects are given out again
            if (o != null) o.transform.SetPositionAndRotation(position, rotation);
            else if (id < 0 && registry.Find(number) is SavedObject prefab) Create(prefab, id, position, rotation);
            else { unknown.Add(bytes.ToArray()); continue; }
            seen.Add(id);
        }

        // 2: spawned after the save: goes. A placed one the save does not know is new in this version of the game: stays
        foreach (var o in objects.Values) if (o.Id < 0 && !seen.Contains(o.Id)) gone.Add(o);
        foreach (var o in gone) Remove(o);

        // 3: state and references
        for (int i = 0; i < count; i++)
        {
            var e = new SaveReader(again.Bytes(again.Int()), 0, this);
            var o = Find(e.Int());
            e.Int(); e.Vector(); e.Vector();
            while (o != null && e.More)
            {
                var content = e.Part(out int number);
                foreach (var part in o.Parts)
                    if (part.Number == number) { part.Read(ref content); break; }
                e.Failed |= content.Failed;
            }
            if (e.Failed) { r.Failed = true; return; }
        }
    }

    SavedObject Create(SavedObject prefab, int id, Vector3 position, Quaternion rotation)
    {
        var o = Object.Instantiate(prefab, position, rotation);
        o.Id = id;
        objects.Add(id, o);
        return o;
    }
}
```

### A component with state, and the check before a build

```csharp
public sealed class Chest : MonoBehaviour, ISavePart
{
    [SerializeField] SavedObject key;
    bool open;
    readonly List<int> items = new List<int>();

    public int Number => 10;
    public int Version => 2;
    public void Write(SaveWriter w)
    {
        w.Int(open ? 1 : 0);
        w.Reference(key);
        w.Int(items.Count);
        foreach (int item in items) w.Int(item);
    }
    public void Read(ref SaveReader r)
    {
        open = r.Int(0, 1) == 1;
        key = r.Version >= 2 ? r.Reference() : null;      // new in version 2
        items.Clear();
        for (int n = r.Int(0, 1000); n > 0 && !r.Failed; n--) items.Add(r.Int());
    }
}
```

- On one object every component has another `Number`. A block that no component of its object claims is not kept.
- `OnValidate` gives a copied object a new id and leaves the original its own. **After you add `SavedObject` to a prefab, open and save every scene that already holds it**: only then are the ids stored. A build check catches the rest (`IProcessSceneWithReport` runs for builds and when Play Mode starts, `IPreprocessBuildWithReport` fills the registry):

```csharp
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

sealed class SaveBuildCheck : IPreprocessBuildWithReport, IProcessSceneWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:SaveRegistry")) AssetDatabase.LoadAssetAtPath<SaveRegistry>(AssetDatabase.GUIDToAssetPath(guid)).Fill();
    }

    // Also runs when Play Mode starts.
    public void OnProcessScene(Scene scene, BuildReport report)
    {
        var ids = new HashSet<int>();
        foreach (var root in scene.GetRootGameObjects())
            foreach (var o in root.GetComponentsInChildren<SavedObject>(true))
                if (o.Id <= 0 || !ids.Add(o.Id)) throw new BuildFailedException($"{scene.name}: {o.name} has no save id of its own");
    }
}
```

- **Several scenes loaded at a time**: one `SavedWorld` per scene, with a fixed number that no other part has (not the build index). Before a scene is unloaded: `parts.Remove(world)`. After it is loaded again: a new `SavedWorld` with the same number, `AddPlaced` for its objects, `parts.Add(world)`. References work inside one `SavedWorld`. Other systems can refer to objects of the world that `SaveParts` was made with: take the one that is never unloaded.
- Pooled objects: `Spawn` and `Remove` take from and return to the [pool](spawning.md) instead of `Instantiate` and `Destroy`; the number of the prefab stays on the object, the id is new each time.

## Restoring components

| Component | How |
| --- | --- |
| `CharacterController` | `controller.enabled = false`, set position and rotation, `enabled = true`. Set while it is on, the place is lost: the next `Move` goes on from the old one, unless `Physics.SyncTransforms()` comes in between |
| `Rigidbody` | `rb.position` and `rb.rotation`, then `linearVelocity` and `angularVelocity`; a kinematic body has no velocity to set |
| `NavMeshAgent` | `agent.Warp(position)`, then `SetDestination` with the saved goal; the path itself is not saved |
| `Animator` | state hash and `normalizedTime` per layer, `animator.Play(hash, layer, time)`, parameters first; triggers are not saved |
| `ParticleSystem`, `TrailRenderer` | not saved; `Clear()` after the jump, or a trail runs across the map |
| Timers, cooldowns, buffs | the **remaining** time, never `Time.time`: it starts at 0 in the next run |
| Random numbers | the state only if the result must repeat (generated levels, no re-roll by loading): own generator with a saved state |
