using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Compiles selected installed 17.7 post Graphs without changing their topology.</summary>
public static class PostProbeGraphs
{
    /// <summary>Checks each selected material's current default variant passes.</summary>
    public static void Run()
    {
        int exit = 0;
        try
        {
            string[] names = { "PostProcessHalfTone", "PostProcessEdgeDetection", "PostProcessRainOnLens", "PostProcessUnderwater", "PostProcessVHS" };
            var report = new System.Text.StringBuilder("Unity=" + Application.unityVersion + "\nAPI=" + SystemInfo.graphicsDeviceType + "\n");
            foreach (string name in names)
            {
                string asset = "Assets/PostSamples/ProductionReady/PostProcess/" + name + ".shadergraph";
                AssetDatabase.ImportAsset(asset, ImportAssetOptions.ForceSynchronousImport);
                Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(asset);
                if (shader == null || !shader.isSupported) throw new InvalidOperationException("Unsupported/missing sample " + name);
                var material = new Material(shader);
                try
                {
                    for (int pass = 0; pass < material.passCount; pass++) ShaderUtil.CompilePass(material, pass, true);
                    if (ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Sample shader error " + name);
                    report.AppendLine(name + ": passes=" + material.passCount);
                }
                finally { UnityEngine.Object.DestroyImmediate(material); }
            }
            Directory.CreateDirectory("Evidence"); File.WriteAllText("Evidence/graphs.txt", report + "Default variant compilation only; no sample visual or all-variant/API acceptance. External CRT/Monochrome Graphs were not imported.");
            Debug.Log("POST_GRAPHS_PASSED count=5");
        }
        catch (Exception exception) { Debug.LogException(exception); exit = 1; }
        EditorApplication.Exit(exit);
    }
}
