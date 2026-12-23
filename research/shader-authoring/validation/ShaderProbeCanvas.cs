using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>Exercises the installed Canvas sample on an actual masked, fading uGUI Image.</summary>
public static class ShaderProbeCanvas
{
    /// <summary>Checks visible tint, rectangular clipping and inherited CanvasGroup alpha.</summary>
    public static void Run()
    {
        GameObject cameraObject = null, canvasObject = null; Material material = null; RenderTexture target = null; Texture2D full = null, faded = null; int exit = 0;
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/ProbeSamples/UGUIShaders/Examples/Buttons/Simple Button.shadergraph");
            if (shader == null || ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Canvas sample unavailable");
            material = new Material(shader); material.SetVector("_RectTransformInfo", new Vector4(180, 180, 1, 100));
            material.SetVector("_Dimensions", new Vector4(0.9f, 0.9f, 0, 0));
            cameraObject = new GameObject("CanvasProbeCamera"); var camera = cameraObject.AddComponent<Camera>();
            camera.transform.position = new Vector3(0, 0, -10); camera.orthographic = true; camera.orthographicSize = 1;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            target = new RenderTexture(256, 256, 24); target.Create(); camera.targetTexture = target;
            canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
            var canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            var clipObject = new GameObject("Clip", typeof(RectTransform), typeof(RectMask2D)); clipObject.transform.SetParent(canvas.transform, false);
            var clipRect = clipObject.GetComponent<RectTransform>(); clipRect.sizeDelta = new Vector2(100, 100); clipRect.anchoredPosition = Vector2.zero;
            var imageObject = new GameObject("Sample", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)); imageObject.transform.SetParent(clipRect, false);
            var imageRect = imageObject.GetComponent<RectTransform>(); imageRect.sizeDelta = new Vector2(180, 180); imageRect.anchoredPosition = Vector2.zero;
            var graphic = imageObject.GetComponent<Image>(); graphic.material = material; graphic.color = new Color(1, 0.2f, 0.1f, 1);
            Directory.CreateDirectory("Evidence");
            full = Capture(camera, target, "canvas-full");
            Color center = full.GetPixel(128, 128), outside = full.GetPixel(195, 128);
            if (center.r < 0.2f || center.r < center.g * 1.5f || outside.maxColorComponent > 0.03f) throw new InvalidOperationException("Canvas tint/rect clip mismatch: " + center + "," + outside);
            canvasObject.GetComponent<CanvasGroup>().alpha = 0.5f; graphic.SetVerticesDirty();
            faded = Capture(camera, target, "canvas-faded");
            float ratio = faded.GetPixel(128, 128).r / center.r;
            if (ratio < 0.3f || ratio > 0.85f) throw new InvalidOperationException("Canvas inherited alpha mismatch ratio=" + ratio);
            File.WriteAllText("Evidence/canvas.txt", "Unity=" + Application.unityVersion + "\nAPI=" + SystemInfo.graphicsDeviceType + "\nScreen Space Camera; installed 17.7 Simple Button graph; real RectMask2D and Image tint; CanvasGroup alpha 1 to 0.5; captured red ratio=" + ratio + ". Overlay/world-space, stencil Mask/nesting, resize, text and UITK remain untested.");
            Debug.Log("CANVAS_PASSED ratio=" + ratio);
        }
        catch (Exception exception) { Debug.LogException(exception); exit = 1; }
        finally
        {
            RenderTexture.active = null;
            foreach (UnityEngine.Object asset in new UnityEngine.Object[] { canvasObject, cameraObject, material, full, faded }) if (asset != null) UnityEngine.Object.DestroyImmediate(asset);
            if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(exit);
    }

    /// <summary>Forces layout and an explicit render request before reading the UI output.</summary>
    private static Texture2D Capture(Camera camera, RenderTexture target, string name)
    {
        Canvas.ForceUpdateCanvases();
        RenderPipeline.SubmitRenderRequest(camera, new RenderPipeline.StandardRequest { destination = target });
        RenderTexture.active = target; var image = new Texture2D(256, 256, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, 256, 256), 0, 0); image.Apply(); RenderTexture.active = null;
        File.WriteAllBytes("Evidence/" + name + ".png", image.EncodeToPNG()); return image;
    }
}
