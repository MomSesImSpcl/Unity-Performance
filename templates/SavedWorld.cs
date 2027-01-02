// The placed and spawned objects of a scene as one part of the save. Used with SaveParts.cs, SavedObject.cs and SaveRegistry.cs.
//
//   after the scene is loaded, before the save is read:
//   foreach (GameObject root in scene.GetRootGameObjects())
//       foreach (SavedObject o in root.GetComponentsInChildren<SavedObject>(true)) world.AddPlaced(o);
//   SavedObject arrow = world.Spawn(arrowPrefab, position, rotation);             // instead of Instantiate
//   world.Remove(arrow);                                                          // instead of Destroy, also for placed objects
using System.Collections.Generic;
using UnityEngine;

/// <summary>Writes the living objects when a save is made, and loads them in three passes. Not a component: it outlives the objects.</summary>
public sealed class SavedWorld : ISavePart
{
    /// <summary>More objects than this in a file are refused.</summary>
    private const int MaxObjects = 1 << 20;

    /// <summary>The prefabs of spawned objects.</summary>
    private readonly SaveRegistry _registry;

    /// <summary>All objects by id. Removed placed ones stay in here, switched off.</summary>
    private readonly Dictionary<int, SavedObject> _objects = new Dictionary<int, SavedObject>();

    /// <summary>Ids of placed objects that play took away.</summary>
    private readonly HashSet<int> _removed = new HashSet<int>();

    /// <summary>Ids in the save that is being read.</summary>
    private readonly HashSet<int> _seen = new HashSet<int>();

    /// <summary>Objects whose prefab this version lacks. They go back into the next save.</summary>
    private readonly List<byte[]> _unknown = new List<byte[]>();

    /// <summary>Objects to take out of <see cref="_objects"/> after a loop over it.</summary>
    private readonly List<SavedObject> _gone = new List<SavedObject>();

    /// <summary>Id of the last spawned object. Counts down from 0.</summary>
    private int _lastSpawned;

    /// <inheritdoc/>
    public int Number { get; }

    /// <inheritdoc/>
    public int Version => 1;

    /// <summary>Creates an empty world.</summary>
    /// <param name="registry">The prefabs of spawned objects.</param>
    /// <param name="number">Fixed number of the block. One per scene if several are loaded at a time, not the build index.</param>
    public SavedWorld(SaveRegistry registry, int number = 1)
    {
        _registry = registry;
        Number = number;
    }

    /// <summary>Looks up an object.</summary>
    /// <param name="id"><see cref="SavedObject.Id"/>.</param>
    /// <returns>The object, or <see langword="null"/> if there is none.</returns>
    public SavedObject Find(int id) => _objects.TryGetValue(id, out SavedObject found) ? found : null;

    /// <summary>Takes in an object of the scene. Call it for each one, inactive ones too, once the scene is loaded.</summary>
    /// <param name="placed">The object.</param>
    public void AddPlaced(SavedObject placed) => _objects.Add(placed.Id, placed);

    /// <summary>Creates an object that the save will know.</summary>
    /// <param name="prefab">A prefab in the registry.</param>
    /// <param name="position">Where.</param>
    /// <param name="rotation">How it is turned.</param>
    /// <returns>The new object.</returns>
    public SavedObject Spawn(SavedObject prefab, Vector3 position, Quaternion rotation) => Create(prefab, --_lastSpawned, position, rotation);

    /// <summary>
    /// The only way in which play removes an object. Not <c>OnDestroy</c>: that also runs when a scene unloads or the game quits.
    /// Call it first for objects with an id that this one carries.
    /// </summary>
    /// <param name="target">The object. A placed one is kept switched off, so that a load in the running scene can bring it back.</param>
    public void Remove(SavedObject target)
    {
        target.gameObject.SetActive(false);
        if (target.Id > 0)
        {
            _removed.Add(target.Id);
            return;
        }
        _objects.Remove(target.Id);
        Object.Destroy(target.gameObject);
    }

    /// <inheritdoc/>
    public void Write(SaveWriter writer)
    {
        DropDestroyed();
        writer.Int(_lastSpawned);
        writer.Int(_removed.Count);
        foreach (int id in _removed) writer.Int(id);
        int countAt = writer.Position;
        int count = _unknown.Count;
        writer.Int(0);
        foreach (SavedObject saved in _objects.Values)
        {
            if (_removed.Contains(saved.Id)) continue;
            count++;
            int start = writer.Position;
            writer.Int(0);
            writer.Int(saved.Id);
            writer.Int(saved.Id > 0 ? 0 : saved.Prefab);
            saved.transform.GetPositionAndRotation(out Vector3 position, out Quaternion rotation);
            writer.Vector(position);
            writer.Vector(rotation.eulerAngles);
            foreach (ISavePart part in saved.Parts) writer.Part(part);
            writer.IntAt(start, writer.Position - start - 4);
        }
        foreach (byte[] bytes in _unknown)
        {
            writer.Int(bytes.Length);
            writer.Bytes(bytes);
        }
        writer.IntAt(countAt, count);
    }

    /// <summary>
    /// Loads into the running scene: an object in both keeps its instance, one only in the save is spawned, one spawned later goes.
    /// A placed object that the save does not know is new in this version of the game and stays as it is.
    /// </summary>
    /// <param name="reader">The block.</param>
    public void Read(ref SaveReader reader)
    {
        DropDestroyed();
        ReadRemoved(ref reader);
        int count = reader.Int(0, MaxObjects);
        SaveReader again = reader; // the same bytes for the last pass
        if (!CreateAll(ref reader, count)) return;

        foreach (SavedObject saved in _objects.Values)
        {
            if (saved.Id < 0 && !_seen.Contains(saved.Id)) _gone.Add(saved);
        }
        foreach (SavedObject saved in _gone) Remove(saved);
        _gone.Clear();

        if (!ReadStates(ref again, count)) reader.Failed = true;
    }

    /// <summary>Brings all placed objects back, then removes those that the save names.</summary>
    /// <param name="reader">The block.</param>
    private void ReadRemoved(ref SaveReader reader)
    {
        foreach (int id in _removed)
        {
            SavedObject placed = Find(id);
            if (placed) placed.gameObject.SetActive(true);
        }
        _removed.Clear();
        _unknown.Clear();
        _seen.Clear();
        _lastSpawned = reader.Int(int.MinValue, 0);
        for (int left = reader.Int(0, MaxObjects); left > 0 && !reader.Failed; left--)
        {
            SavedObject placed = Find(reader.Int());
            if (!placed) continue; // no longer in the scene of this version
            _removed.Add(placed.Id);
            placed.gameObject.SetActive(false);
        }
    }

    /// <summary>First pass: every object exists before anything refers to it.</summary>
    /// <param name="reader">The block, at the first object. Fails if the data is damaged.</param>
    /// <param name="count">The number of objects.</param>
    /// <returns><see langword="false"/> if the data is damaged, <see langword="true"/> otherwise.</returns>
    private bool CreateAll(ref SaveReader reader, int count)
    {
        for (int i = 0; i < count; i++)
        {
            System.ReadOnlySpan<byte> bytes = reader.Bytes(reader.Int());
            var entry = new SaveReader(bytes);
            int id = entry.Int();
            int number = entry.Int();
            Vector3 position = entry.Vector();
            Quaternion rotation = Quaternion.Euler(entry.Vector());
            if (reader.Failed || entry.Failed)
            {
                reader.Failed = true;
                return false;
            }
            SavedObject saved = Find(id);
            if (saved && id < 0 && saved.Prefab != number) // after a load the ids of later objects are given out again
            {
                Remove(saved);
                saved = null;
            }
            if (saved)
            {
                saved.transform.SetPositionAndRotation(position, rotation);
            }
            else
            {
                SavedObject prefab = id < 0 ? _registry.Find(number) : null;
                if (!prefab)
                {
                    _unknown.Add(bytes.ToArray());
                    continue;
                }
                Create(prefab, id, position, rotation);
            }
            _seen.Add(id);
        }
        return true;
    }

    /// <summary>Last pass: state and references.</summary>
    /// <param name="reader">The block, at the first object again.</param>
    /// <param name="count">The number of objects.</param>
    /// <returns><see langword="false"/> if the data is damaged, <see langword="true"/> otherwise.</returns>
    private bool ReadStates(ref SaveReader reader, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var entry = new SaveReader(reader.Bytes(reader.Int()), 0, this);
            SavedObject saved = Find(entry.Int());
            entry.Int();
            entry.Vector();
            entry.Vector();
            while (saved && entry.More)
            {
                SaveReader content = entry.Part(out int number);
                foreach (ISavePart part in saved.Parts)
                {
                    if (part.Number != number) continue;
                    part.Read(ref content);
                    break;
                }
                entry.Failed |= content.Failed;
            }
            if (entry.Failed) return false;
        }
        return true;
    }

    /// <summary>Takes out objects that were destroyed without <see cref="Remove"/>, for example as a child of a removed one. Reports them, so that the rest is saved.</summary>
    private void DropDestroyed()
    {
        _gone.Clear();
        foreach (SavedObject saved in _objects.Values)
        {
            if (!saved) _gone.Add(saved);
        }
        foreach (SavedObject saved in _gone)
        {
            _objects.Remove(saved.Id);
            if (!_removed.Contains(saved.Id)) Debug.LogError($"Saved object {saved.Id} was destroyed without SavedWorld.Remove");
        }
        _gone.Clear();
    }

    /// <summary>Creates an object with an id. <c>Awake</c> and <c>OnEnable</c> run in here, before its state is read.</summary>
    /// <param name="prefab">The prefab.</param>
    /// <param name="id">The id.</param>
    /// <param name="position">Where.</param>
    /// <param name="rotation">How it is turned.</param>
    /// <returns>The new object.</returns>
    private SavedObject Create(SavedObject prefab, int id, Vector3 position, Quaternion rotation)
    {
        SavedObject created = Object.Instantiate(prefab, position, rotation);
        created.Id = id;
        _objects.Add(id, created);
        return created;
    }
}
