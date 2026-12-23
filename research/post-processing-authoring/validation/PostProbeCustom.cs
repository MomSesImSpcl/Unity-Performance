using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>Checks an original Volume-controlled effect through actual URP Render Graph execution.</summary>
public static class PostProbeCustom
{
    /// <summary>Compiles the original assets and checks neutral, active and restored camera output.</summary>
    public static void Run()
    {
        int exit = 0;
        try
        {
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Probe/Renderer.asset");
            var feature = ScriptableObject.CreateInstance<PostAuthoringFeature>(); feature.name = "Post Authoring Grayscale";
            var serialized = new SerializedObject(feature); serialized.FindProperty("shader").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Probe/PostGrayscale.shader");
            serialized.ApplyModifiedPropertiesWithoutUndo(); feature.Create(); feature.Create();
            renderer.rendererFeatures.Add(feature); AssetDatabase.AddObjectToAsset(feature, renderer); EditorUtility.SetDirty(renderer); AssetDatabase.SaveAssets();
            using (var fixture = new PostProbeBuiltins.Fixture())
            {
                PostAuthoringVolume effect = fixture.Profile.Add<PostAuthoringVolume>();
                Color neutral = fixture.Capture("custom-neutral");
                effect.Blend.Override(1f); Color gray = fixture.Capture("custom-grayscale");
                if (Mathf.Abs(gray.r - gray.g) > 0.015f || Mathf.Abs(gray.g - gray.b) > 0.015f || Vector4.Distance(gray, neutral) < 0.05f)
                    throw new InvalidOperationException("Render Graph grayscale did not transform actual camera output");
                effect.Blend.Override(0f); Color restored = fixture.Capture("custom-restored");
                if (Vector4.Distance(restored, neutral) > 0.015f) throw new InvalidOperationException("Neutral endpoint failed");
                File.WriteAllText("Evidence/custom-render-graph.txt", "Unity=" + Application.unityVersion + "\nAPI=" + SystemInfo.graphicsDeviceType + "\nNeutral=" + neutral + "\nGrayscale=" + gray + "\nRestored=" + restored + "\nPassed actual single-final-Base-camera URP Render Graph, private serialized Volume parameter, repeated Create and neutral/active/restore. No camera-stack/XR/dynamic-resolution acceptance claimed.");
            }
            Debug.Log("POST_CUSTOM_PASSED");
        }
        catch (Exception exception) { Debug.LogException(exception); exit = 1; }
        EditorApplication.Exit(exit);
    }
}
