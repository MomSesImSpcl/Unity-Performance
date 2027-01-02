# Saving scene objects: placed and spawned objects, references between them, several systems in one file

Detail page of [save data](save-data.md), which has the file and the autosave (`SaveFile`, `AutoSave`). For worlds in which play moves, changes, spawns and removes GameObjects, and for quick load in the running scene.

**The code is in `templates/`** (tests: [`SaveTests.cs`](../../templates/SaveTests.cs)). Copy these files unchanged, unless the project has its own: [`templates/SaveParts.cs`](../../templates/SaveParts.cs), [`templates/SavedObject.cs`](../../templates/SavedObject.cs), [`templates/SaveRegistry.cs`](../../templates/SaveRegistry.cs), [`templates/SavedWorld.cs`](../../templates/SavedWorld.cs), and [`templates/SaveBuildCheck.cs`](../../templates/SaveBuildCheck.cs) into an `Editor` folder. `SaveParts.cs` refers to the world and the objects, so all of them go together.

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

In [`templates/SaveParts.cs`](../../templates/SaveParts.cs):

- **`ISavePart`**: `Number` (fixed for ever, one per class, per scene for `SavedWorld`, never used again), `Version` (of this block alone), `Write(SaveWriter)`, `Read(ref SaveReader)`. The version of the block in the file is in `SaveReader.Version`.
- **`SaveWriter`**: `Int`, `Float`, `Vector`, `Bytes` (without a length), `Reference(savedObject)`; grows its buffer, no garbage when it is kept. NaN and infinity are written as 0 with an error, because the reader refuses them: for "not set" write a flag. A destroyed target counts as none.
- **`SaveReader`**: the same names, `Int(min, max)` for every count, index and enum, and `More`. Reads past the end or outside the limits set `Failed` and give 0, they never throw: so loops over a count check `Failed`.
- **`SaveParts`**: `new SaveParts(world)`, `Add(part)` before or after `Read` (`false`: its block is damaged), `Remove(part)`, `Write(writer)`, `Read(payload)` (`false`: damaged; then read the backup the same way, it replaces what this one has set). The world is always the first part, since the others may refer to its objects.

`AutoSave.Capture` is then `_writer.Restart(buffer, SaveFile.HeaderSize); parts.Write(_writer); buffer = _writer.Buffer; return _writer.Position - SaveFile.HeaderSize;` with a kept `SaveWriter`, and loading is `parts.Read(new ReadOnlySpan<byte>(file, SaveFile.HeaderSize, file.Length - SaveFile.HeaderSize))`; when that is false, the same with `SaveFile.Load(path + ".bak")`.

## Objects: id per GameObject, prefab registry, load in three passes

### `SavedObject`: the id

[`templates/SavedObject.cs`](../../templates/SavedObject.cs) goes on the root of everything that play can change, spawn or remove. The `ISavePart` components beside it hold its state.

- `Id`: above 0 for objects placed in a scene, given by the Editor. Below 0 for spawned ones, given by `SavedWorld`.
- `Prefab`: its number in the registry.
- `Targets`: children and components others may refer to, by index. Only append.

### `SaveRegistry`: a number for each prefab

[`templates/SaveRegistry.cs`](../../templates/SaveRegistry.cs) is an asset: create one, run **Fill** from its context menu. Every prefab with a `SavedObject` gets a number, and the number of a deleted prefab never comes back. Two prefabs with the same number (a copy of one) stop `Fill`: set it to 0 on the newer one.

### `SavedWorld`: write, load, spawn, remove

[`templates/SavedWorld.cs`](../../templates/SavedWorld.cs) is one part of the save and no component: it outlives the objects.

```csharp
var world = new SavedWorld(registry);
foreach (GameObject root in scene.GetRootGameObjects())                          // once the scene is loaded, inactive ones too
    foreach (SavedObject o in root.GetComponentsInChildren<SavedObject>(true)) world.AddPlaced(o);
SavedObject arrow = world.Spawn(arrowPrefab, position, rotation);                // instead of Instantiate
world.Remove(arrow);                                                             // instead of Destroy, also for placed objects
SavedObject found = world.Find(id);                                              // null if there is none
```

- A placed object that is removed is only switched off, so that a load in the running scene can bring it back.
- An object destroyed without `Remove` (as a child of a removed one) is reported with an error, and the rest is saved.
- Objects whose prefab this version lacks are kept and written back. A placed object that the save does not know is new in this version of the game: it stays.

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
- `OnValidate` gives a copied object a new id and leaves the original its own. **After you add `SavedObject` to a prefab, open and save every scene that already holds it**: only then are the ids stored. A build check catches the rest (`IProcessSceneWithReport` runs for builds and when Play Mode starts, `IPreprocessBuildWithReport` fills the registry): [`templates/SaveBuildCheck.cs`](../../templates/SaveBuildCheck.cs).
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
