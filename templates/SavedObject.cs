// The id of an object in the save. Used with SavedWorld.cs, SaveRegistry.cs, SaveParts.cs and, in an Editor folder, SaveBuildCheck.cs.
// After you add it to a prefab, open and save every scene that already holds the prefab: only then are the ids stored.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Sits on the root of everything that play can change, spawn or remove. The <see cref="ISavePart"/> components beside it hold its state;
/// each of them needs another <see cref="ISavePart.Number"/>.
/// </summary>
[DisallowMultipleComponent]
public sealed class SavedObject : MonoBehaviour
{
    // Public and without an underscore, so that ids in existing scenes and prefabs keep their names. A lost id is a lost object in every save.

    /// <summary>Above 0 for an object placed in a scene, set in the Editor. Below 0 for a spawned one, set by <see cref="SavedWorld"/>. 0 in a prefab.</summary>
    [Tooltip("Set by itself. Never change it: saves refer to it.")]
    public int Id;

    /// <summary>Number of the prefab in <see cref="SaveRegistry"/>.</summary>
    [Tooltip("Set by Fill of the save registry. Never change it: saves refer to it.")]
    public int Prefab;

    /// <summary>Children and components inside this object that others may refer to, by index.</summary>
    [Tooltip("Children and components that others may refer to in a save, by index. Only add at the end.")]
    public Component[] Targets;

    /// <summary>The components with state, once they are looked up.</summary>
    private ISavePart[] _parts;

    /// <summary>The components with state.</summary>
    public ISavePart[] Parts => _parts ??= GetComponents<ISavePart>();

#if UNITY_EDITOR
    /// <summary>Who has which id, to notice copies.</summary>
    private static readonly Dictionary<(Scene, int), SavedObject> EditorIds = new Dictionary<(Scene, int), SavedObject>();

    /// <summary>Unity also calls this while it loads a scene or builds, and forgets what is set then. So the id comes a moment later.</summary>
    private void OnValidate() => UnityEditor.EditorApplication.delayCall += GiveId;

    /// <summary>Gives a placed object an id of its own. A copied object gets a new one, the original keeps its own, and a prefab has none.</summary>
    private void GiveId()
    {
        if (this == null || Application.isPlaying) return;
        Scene scene = gameObject.scene;
        if (!scene.IsValid() || UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(gameObject) != null)
        {
            if (Id == 0) return;
            Id = 0;
            UnityEditor.EditorUtility.SetDirty(this);
            return;
        }
        if (Id > 0 && (!EditorIds.TryGetValue((scene, Id), out SavedObject owner) || owner == null || owner == this))
        {
            EditorIds[(scene, Id)] = this;
            return;
        }
        do Id = Random.Range(1, int.MaxValue);
        while (EditorIds.ContainsKey((scene, Id)));
        EditorIds[(scene, Id)] = this;
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
    }
#endif
}
