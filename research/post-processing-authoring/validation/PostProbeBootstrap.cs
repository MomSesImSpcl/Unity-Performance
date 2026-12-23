using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Creates isolated version-matched URP pipeline assets for post-authoring checks.</summary>
public static class PostProbeBootstrap
{
    /// <summary>Prepares only the first native increment; no user project assets are touched.</summary>
    public static void Prepare()
    {
        try
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;
#if POST_PROBE_2D
            var renderer = ScriptableObject.CreateInstance<Renderer2DData>();
#else
            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            renderer.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
#endif
            AssetDatabase.CreateAsset(renderer, "Assets/Probe/Renderer.asset");
            var pipeline = UniversalRenderPipelineAsset.Create(renderer);
            pipeline.msaaSampleCount = 1; pipeline.supportsCameraDepthTexture = true; pipeline.supportsCameraOpaqueTexture = false;
            pipeline.colorGradingMode = ColorGradingMode.HighDynamicRange; pipeline.colorGradingLutSize = 32;
            AssetDatabase.CreateAsset(pipeline, "Assets/Probe/Pipeline.asset");
            GraphicsSettings.defaultRenderPipeline = pipeline; QualitySettings.renderPipeline = pipeline;
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory("Evidence");
            File.WriteAllText("Evidence/configuration.txt", "Unity=" + Application.unityVersion + "\nGPU=" + SystemInfo.graphicsDeviceName + "\nAPI=" + SystemInfo.graphicsDeviceType + "\nColorSpace=" + QualitySettings.activeColorSpace + "\nRenderer=" + renderer.GetType().Name);
            Debug.Log("POST_PREPARED " + renderer.GetType().Name); EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }
}
