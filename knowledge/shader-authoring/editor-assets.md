# Create shaders, graphs and materials from a script or as an agent

Unity 6.7. Open when files are written from outside the Editor or an Editor script builds materials and prefabs.

**Shader file**: write the `.shader` or `.hlsl` into `Assets/` ([templates](templates.md)). Unity compiles it on the next import; a file on disk proves nothing. Then render it: [render, look, fix](validation.md).

**Shader Graph**: do not write or edit the JSON of a `.shadergraph` by hand; its format is not documented and a wrong id breaks the asset. Instead:
1. Copy a graph template to `Assets/`, as the template browser does. Templates of the package: `Packages/com.unity.shadergraph/GraphTemplates/Cross Pipeline/` (`0_Lit Basic`, `1_Lit Full`, `Unlit Simple`, `0_Particle Unlit`, `UGUI Canvas Basic`, `UGUI Canvas Meter` and others); for sprites, full screen and UI Toolkit `Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/GraphTemplates/`.
2. Put the effect into one HLSL function as a [reflected node](subgraphs-functions.md).
3. Tell the user which node to add and which ports to connect, by exact names. Say that these steps are open.

If nobody can connect nodes, write a ShaderLab shader instead.

**Material and graph from an Editor script**

```csharp
using System.IO;
using UnityEditor;
using UnityEngine;

public static class FoilAssets
{
    const string ShaderPath = "Assets/Foil/Foil.shader";
    const string MaterialPath = "Assets/Foil/Foil.mat";
    const string Template = "Packages/com.unity.shadergraph/GraphTemplates/Cross Pipeline/Unlit Simple.shadergraph";

    [MenuItem("Tools/Foil/Create Material")]
    static void CreateMaterial()
    {
        AssetDatabase.ImportAsset(ShaderPath, ImportAssetOptions.ForceSynchronousImport);
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath);
        foreach (ShaderMessage message in ShaderUtil.GetShaderMessages(shader))
            Debug.Log($"{message.severity} {message.file}:{message.line} {message.message}");

        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material == null) // keep an existing asset: its GUID is referenced elsewhere
            AssetDatabase.CreateAsset(material = new Material(shader), MaterialPath);
        material.SetFloat("_Strength", 0.5f);
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/Foil/Create Graph")]
    static void CreateGraph()
    {
        const string target = "Assets/Foil/Foil.shadergraph";
        if (File.Exists(target)) return;
        File.WriteAllText(target, File.ReadAllText(Path.GetFullPath(Template)));
        AssetDatabase.ImportAsset(target);
    }
}
```

- Run it without a window: `Unity -batchmode -quit -projectPath <project> -executeMethod Class.Method`; the method must be static, and errors are in the log file.
- Materials used by a prefab must be saved assets; a `new Material` in memory is lost when the prefab is saved.
- Textures: write the PNG, `ImportAsset`, then set `TextureImporter` fields (`sRGBTexture`, `textureType`, `wrapMode`) and `SaveAndReimport()`.
- Keywords and blend state of URP/Lit materials: [materials](materials.md). Prefabs and import rules: [asset pipeline](../authoring/asset-pipeline-prefabs.md).

Sources: Shader Graph `GraphUtil.cs` (`NewGraphFromTemplateAction`); Scripting Reference `AssetDatabase`, `ShaderUtil.GetShaderMessages`.
