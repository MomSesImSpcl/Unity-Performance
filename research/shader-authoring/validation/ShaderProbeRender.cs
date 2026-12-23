using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Renders the original gradient through the actual selected pipeline.</summary>
public static class ShaderProbeRender
{
    /// <summary>Checks visible color independently from import/process success.</summary>
    public static void Run()
    {
        GameObject cameraObject = null, quad = null; Material material = null;
        RenderTexture target = null; Texture2D image = null; int exitCode = 0;
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/Authoring.shader");
            if (shader == null || ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Probe shader errors");
            cameraObject = new GameObject("ProbeCamera"); var camera = cameraObject.AddComponent<Camera>();
            camera.transform.position = new Vector3(0f, 0f, -3f); camera.orthographic = true; camera.orthographicSize = 0.65f;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.02f, 0.02f, 0.02f);
            material = new Material(shader); quad = GameObject.CreatePrimitive(PrimitiveType.Quad); quad.GetComponent<Renderer>().sharedMaterial = material;
            target = new RenderTexture(256, 256, 24);
            if (GraphicsSettings.currentRenderPipeline == null) { camera.targetTexture = target; camera.Render(); camera.targetTexture = null; }
            else RenderPipeline.SubmitRenderRequest(camera, new RenderPipeline.StandardRequest { destination = target });
            RenderTexture.active = target; image = new Texture2D(256, 256, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0f, 0f, 256f, 256f), 0, 0); image.Apply(); RenderTexture.active = null;
            Color center = image.GetPixel(128, 128), corner = image.GetPixel(0, 0), left = image.GetPixel(60, 128), right = image.GetPixel(196, 128);
            if (Vector3.Distance(new Vector3(center.r, center.g, center.b), new Vector3(corner.r, corner.g, corner.b)) < 0.15f || right.g <= left.g) throw new InvalidOperationException("Expected gradient was not visibly rendered");
            Directory.CreateDirectory("Evidence"); File.WriteAllBytes("Evidence/gradient.png", image.EncodeToPNG());
            File.WriteAllText("Evidence/gradient.txt", "Unity=" + Application.unityVersion + "\nCenter=" + center + "\nLeft=" + left + "\nRight=" + right);
            Debug.Log("SHADER_RENDER_PASSED center=" + center + " left=" + left + " right=" + right);
        }
        catch (Exception exception) { Debug.LogException(exception); exitCode = 1; }
        finally
        {
            RenderTexture.active = null;
            if (image != null) UnityEngine.Object.DestroyImmediate(image);
            if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
            if (quad != null) UnityEngine.Object.DestroyImmediate(quad);
            if (material != null) UnityEngine.Object.DestroyImmediate(material);
            if (cameraObject != null) UnityEngine.Object.DestroyImmediate(cameraObject);
        }
        EditorApplication.Exit(exitCode);
    }
}
