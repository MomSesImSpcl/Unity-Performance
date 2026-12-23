using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.VFX;

/// <summary>Builds the isolated Canvas/2D/GPU integration Player.</summary>
public static class ValidationIntegrationBuild
{
    /// <summary>Copies an official graph template and builds its live runtime test scene.</summary>
    public static void Build()
    {
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            const string Target = "Assets/Validation/ProbeLoop.vfx";
            if (AssetDatabase.LoadAssetAtPath<VisualEffectAsset>(Target) == null && !AssetDatabase.CopyAsset("Packages/com.unity.visualeffectgraph/Editor/Templates/Simple_Loop.vfx", Target)) throw new InvalidOperationException("Template copy failed");
            AssetDatabase.ImportAsset(Target, ImportAssetOptions.ForceSynchronousImport);
            const string SpriteMaterial = "Assets/Resources/ProbeSprite.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(SpriteMaterial) == null)
            {
                Shader spriteShader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"); if (spriteShader == null) throw new InvalidOperationException("2D sprite shader unavailable");
                AssetDatabase.CreateAsset(new Material(spriteShader), SpriteMaterial); AssetDatabase.SaveAssets();
            }
            var camera = new GameObject("Camera").AddComponent<Camera>(); camera.tag = "MainCamera"; camera.transform.position = new Vector3(0f, 0f, -7f); camera.orthographic = true; camera.orthographicSize = 3f; camera.backgroundColor = new Color(0.03f, 0.04f, 0.06f); camera.clearFlags = CameraClearFlags.SolidColor;
            new GameObject("IntegrationDriver").AddComponent<ValidationIntegration>().Configure(AssetDatabase.LoadAssetAtPath<VisualEffectAsset>(Target));
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Validation/Integration.unity"); Directory.CreateDirectory("IntegrationBuild");
            var options = new BuildPlayerOptions { scenes = new[] { "Assets/Validation/Integration.unity" }, locationPathName = "IntegrationBuild/Integration.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.Development };
            BuildReport report = BuildPipeline.BuildPlayer(options); if (report.summary.result != BuildResult.Succeeded) throw new InvalidOperationException("Integration build " + report.summary.result);
            Debug.Log("INTEGRATION_BUILD_PASSED"); EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }
}
