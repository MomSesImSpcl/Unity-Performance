// Number to prefab, for objects that a save spawns again. Create one asset, run Fill from its context menu; SaveBuildCheck.cs fills it before each build.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// All prefabs with a <see cref="SavedObject"/>, by number. All of them are in memory with it: from some hundred large prefabs
/// store an Addressables key per number instead.
/// </summary>
[CreateAssetMenu]
public sealed class SaveRegistry : ScriptableObject
{
    [SerializeField, FormerlySerializedAs("prefabs"), Tooltip("Filled by the context menu entry Fill and before each build.")]
    private List<SavedObject> _prefabs = new List<SavedObject>();

    [SerializeField, FormerlySerializedAs("lastNumber"), Tooltip("The highest number ever given, so that the number of a deleted prefab never comes back.")]
    private int _lastNumber;

    /// <summary>The prefabs by number, built at the first search.</summary>
    private Dictionary<int, SavedObject> _byNumber;

    /// <summary>Looks up a prefab.</summary>
    /// <param name="number"><see cref="SavedObject.Prefab"/>.</param>
    /// <returns>The prefab, or <see langword="null"/> if this version of the game does not have it.</returns>
    public SavedObject Find(int number)
    {
        if (_byNumber == null)
        {
            _byNumber = new Dictionary<int, SavedObject>(_prefabs.Count);
            foreach (SavedObject prefab in _prefabs)
            {
                if (prefab) _byNumber.Add(prefab.Prefab, prefab); // empty: deleted since the last Fill
            }
        }
        return _byNumber.TryGetValue(number, out SavedObject found) ? found : null;
    }

#if UNITY_EDITOR
    /// <summary>Finds all prefabs with a <see cref="SavedObject"/> and gives new ones a number.</summary>
    /// <exception cref="System.InvalidOperationException">Two prefabs have the same number, as after a copy of one.</exception>
    [ContextMenu("Fill")]
    public void Fill()
    {
        _prefabs.Clear();
        _byNumber = null;
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:Prefab"))
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<SavedObject>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
            if (!prefab) continue;
            SavedObject twin = _prefabs.Find(p => p.Prefab == prefab.Prefab);
            if (prefab.Prefab > 0 && twin) throw new System.InvalidOperationException($"{prefab.name} and {twin.name} have the same number: set it to 0 on the newer one, fill again");
            if (prefab.Prefab == 0)
            {
                prefab.Prefab = ++_lastNumber;
                UnityEditor.EditorUtility.SetDirty(prefab);
            }
            _lastNumber = Mathf.Max(_lastNumber, prefab.Prefab);
            _prefabs.Add(prefab);
        }
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.AssetDatabase.SaveAssets();
    }
#endif
}
