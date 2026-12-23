using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
#if PROBE_URP || PROBE_URP2D
using UnityEngine.Rendering.Universal;
#endif
#if PROBE_HDRP
using UnityEngine.Rendering.HighDefinition;
#endif

/// <summary>Initializes an isolated version-matched shader creation probe.</summary>
public static class ShaderProbeBootstrap
{
    /// <summary>Creates public pipeline assets and verifies the first unlit shader increment.</summary>
    public static void Prepare()
    {
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
#if PROBE_URP || PROBE_URP2D || PROBE_HDRP
            PlayerSettings.colorSpace = ColorSpace.Linear;
#else
            PlayerSettings.colorSpace = ColorSpace.Gamma;
#endif
#if PROBE_URP || PROBE_URP2D
#if PROBE_URP2D
            var renderer = ScriptableObject.CreateInstance<Renderer2DData>();
#else
            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
#endif
            AssetDatabase.CreateAsset(renderer, "Assets/Probe/Renderer.asset");
            var pipeline = UniversalRenderPipelineAsset.Create(renderer);
            pipeline.msaaSampleCount = 1; pipeline.supportsCameraDepthTexture = true; pipeline.supportsCameraOpaqueTexture = true;
            AssetDatabase.CreateAsset(pipeline, "Assets/Probe/Pipeline.asset");
            GraphicsSettings.defaultRenderPipeline = pipeline; QualitySettings.renderPipeline = pipeline;
#endif
#if PROBE_HDRP
            var pipeline = ScriptableObject.CreateInstance<HDRenderPipelineAsset>();
            AssetDatabase.CreateAsset(pipeline, "Assets/Probe/Pipeline.asset");
            GraphicsSettings.defaultRenderPipeline = pipeline; QualitySettings.renderPipeline = pipeline;
#endif
            AssetDatabase.SaveAssets();
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/Authoring.shader");
            if (shader == null || ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Initial shader compilation failed");
            string record = "Unity=" + Application.unityVersion + "\nGPU=" + SystemInfo.graphicsDeviceName + "\nAPI=" + SystemInfo.graphicsDeviceType + "\nColorSpace=" + QualitySettings.activeColorSpace;
            File.WriteAllText("configuration.txt", record); Debug.Log("SHADER_PREPARED " + record); EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }
}
