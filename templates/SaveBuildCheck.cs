// Copy into an Editor folder. Needs SavedObject.cs and SaveRegistry.cs.
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Fills each <see cref="SaveRegistry"/> before a build, and stops a build or Play Mode when a placed object has no save id of its own.</summary>
internal sealed class SaveBuildCheck : IPreprocessBuildWithReport, IProcessSceneWithReport
{
    /// <inheritdoc/>
    public int callbackOrder => 0;

    /// <summary>Fills the registries.</summary>
    /// <param name="report">Not used.</param>
    public void OnPreprocessBuild(BuildReport report)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:SaveRegistry"))
        {
            AssetDatabase.LoadAssetAtPath<SaveRegistry>(AssetDatabase.GUIDToAssetPath(guid)).Fill();
        }
    }

    /// <summary>Checks the ids of a scene. Also runs when Play Mode starts.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="report">Not used.</param>
    /// <exception cref="BuildFailedException">An object has no id, or the id of another one.</exception>
    public void OnProcessScene(Scene scene, BuildReport report)
    {
        var ids = new HashSet<int>();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (SavedObject saved in root.GetComponentsInChildren<SavedObject>(true))
            {
                if (saved.Id <= 0 || !ids.Add(saved.Id)) throw new BuildFailedException($"{scene.name}: {saved.name} has no save id of its own");
            }
        }
    }
}
