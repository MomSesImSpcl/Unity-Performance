using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

/// <summary>Checks selected installed sample imports and current-API default pass compilation.</summary>
public static class ShaderProbeSamples
{
    /// <summary>Imports the staged dependency set without modifying its graph topology.</summary>
    public static void Run()
    {
        try
        {
            var rows = new List<Row>(16);
            foreach (string line in File.ReadAllLines("Assets/Probe/sample-selection.txt"))
            {
                string asset = line.Trim(); if (asset.Length == 0) continue;
                AssetDatabase.ImportAsset(asset, ImportAssetOptions.ForceSynchronousImport);
                if (asset.EndsWith(".shadersubgraph"))
                {
                    if (AssetDatabase.LoadMainAssetAtPath(asset) == null) throw new InvalidOperationException("Subgraph import failed " + asset);
                    rows.Add(new Row(asset, "subgraph import", Array.Empty<string>(), Array.Empty<string>())); continue;
                }
                rows.Add(Compile(asset));
            }
            rows.Add(Compile("Assets/Resources/URPTemplate.shader"));
            Directory.CreateDirectory("Evidence");
            File.WriteAllText("Evidence/sample-compilation.json", JsonUtility.ToJson(new Report(rows.ToArray()), true));
            Debug.Log("SAMPLE_COMPILE_PASSED records=" + rows.Count); EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    /// <summary>Compiles each supported pass of one material's current default variant.</summary>
    private static Row Compile(string asset)
    {
        Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(asset);
        if (shader == null || !shader.isSupported) throw new InvalidOperationException("Unsupported/missing shader " + asset);
        var material = new Material(shader);
        try
        {
            var passes = new string[material.passCount];
            for (int i = 0; i < passes.Length; i++) { ShaderUtil.CompilePass(material, i, true); passes[i] = material.GetPassName(i); }
            foreach (ShaderMessage message in ShaderUtil.GetShaderMessages(shader))
                if (message.severity == ShaderCompilerMessageSeverity.Error) throw new InvalidOperationException(asset + ": " + message.message);
            if (ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Shader errors " + asset);
            var properties = new string[shader.GetPropertyCount()]; for (int i = 0; i < properties.Length; i++) properties[i] = shader.GetPropertyName(i);
            Debug.Log("SAMPLE_COMPILED " + asset + " passes=" + passes.Length);
            return new Row(asset, shader.name, passes, properties);
        }
        finally { UnityEngine.Object.DestroyImmediate(material); }
    }

    /// <summary>Serializable private result with no public mutable state.</summary>
    [Serializable] private sealed class Row
    {
        /// <summary>Imported asset path.</summary>
        [SerializeField, Tooltip("Imported asset path")] private string asset;
        /// <summary>Resolved shader or subgraph result.</summary>
        [SerializeField, Tooltip("Resolved shader name")] private string shader;
        /// <summary>Compiled pass names in the current material variant.</summary>
        [SerializeField, Tooltip("Default-variant pass names")] private string[] passes;
        /// <summary>Actual material property references.</summary>
        [SerializeField, Tooltip("Actual property references")] private string[] properties;
        /// <summary>Initializes a finite immutable-to-callers evidence row.</summary>
        public Row(string assetPath, string shaderName, string[] passNames, string[] propertyNames) { asset = assetPath; shader = shaderName; passes = passNames; properties = propertyNames; }
    }

    /// <summary>Versioned compilation evidence, not a visual acceptance score.</summary>
    [Serializable] private sealed class Report
    {
        /// <summary>Executed Editor version.</summary>
        [SerializeField, Tooltip("Executed Unity version")] private string unity;
        /// <summary>Graphics API active for this run.</summary>
        [SerializeField, Tooltip("Executed graphics API")] private string api;
        /// <summary>All finite import/compilation cases.</summary>
        [SerializeField, Tooltip("Compiled/imported cases")] private Row[] rows;
        /// <summary>Captures runtime identity with the result set.</summary>
        public Report(Row[] values) { unity = Application.unityVersion; api = SystemInfo.graphicsDeviceType.ToString(); rows = values; }
    }
}
