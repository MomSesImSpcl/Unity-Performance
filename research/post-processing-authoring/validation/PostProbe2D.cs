using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Checks actual SpriteRenderer color grading on the URP 2D Renderer.</summary>
public static class PostProbe2D
{
    /// <summary>Renders an original sprite with neutral and desaturated camera output.</summary>
    public static void Run()
    {
        GameObject cameraObject = null, spriteObject = null, volumeObject = null; Texture2D texture = null;
        Sprite sprite = null; Material material = null; RenderTexture target = null; VolumeProfile profile = null; int exit = 0;
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Version-pinned equivalent of Renderer2D's Editor post-processing inclusion toggle.
            var rendererData = AssetDatabase.LoadAssetAtPath<Renderer2DData>("Assets/Probe/Renderer.asset");
            var serializedRenderer = new SerializedObject(rendererData);
            SerializedProperty postData = serializedRenderer.FindProperty("m_PostProcessData");
            if (postData == null) throw new InvalidOperationException("2D renderer serialization contract changed");
            postData.objectReferenceValue = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
            serializedRenderer.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(rendererData); AssetDatabase.SaveAssets();
            cameraObject = new GameObject("2DPostCamera"); var camera = cameraObject.AddComponent<Camera>();
            camera.transform.position = new Vector3(0, 0, -3); camera.orthographic = true; camera.orthographicSize = 0.65f;
            camera.allowHDR = true; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            var data = cameraObject.AddComponent<UniversalAdditionalCameraData>(); data.renderPostProcessing = true; data.volumeLayerMask = 1 << 8;
            texture = new Texture2D(8, 8, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point };
            for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++) texture.SetPixel(x, y, new Color(0.2f, 0.6f, 0.1f, 1));
            texture.Apply(); sprite = Sprite.Create(texture, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8);
            spriteObject = new GameObject("OriginalSprite"); var renderer = spriteObject.AddComponent<SpriteRenderer>(); renderer.sprite = sprite;
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>("Packages/com.unity.render-pipelines.universal/Shaders/2D/Sprite-Unlit-Default.shader");
            if (shader == null) throw new InvalidOperationException("Installed sprite shader missing");
            material = new Material(shader); renderer.sharedMaterial = material;
            volumeObject = new GameObject("2DVolume"); volumeObject.layer = 8; var volume = volumeObject.AddComponent<Volume>(); volume.isGlobal = true;
            profile = ScriptableObject.CreateInstance<VolumeProfile>(); volume.sharedProfile = profile;
            var grade = profile.Add<ColorAdjustments>(); grade.saturation.Override(0);
            var tone = profile.Add<Tonemapping>(); tone.mode.Override(TonemappingMode.None);
            target = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGBHalf); target.Create(); Directory.CreateDirectory("Evidence");
            Color neutral = Capture(camera, target, "sprite-neutral"); grade.saturation.Override(-100);
            Color gray = Capture(camera, target, "sprite-grayscale");
            if (neutral.g < neutral.r + 0.1f || Mathf.Abs(gray.r - gray.g) > 0.02f || Mathf.Abs(gray.g - gray.b) > 0.02f)
                throw new InvalidOperationException("2D post output mismatch: " + neutral + "," + gray);
            File.WriteAllText("Evidence/sprite-2d.txt", "Unity=" + Application.unityVersion + "\nAPI=" + SystemInfo.graphicsDeviceType + "\nRenderer2DData, actual SpriteRenderer, orthographic camera.\nNeutral=" + neutral + "\nGrayscale=" + gray + "\nNo 2D depth/motion/SSR/feature compatibility or pixel-camera acceptance claimed.");
            Debug.Log("POST_2D_PASSED");
        }
        catch (Exception exception) { Debug.LogException(exception); exit = 1; }
        finally
        {
            RenderTexture.active = null;
            foreach (UnityEngine.Object asset in new UnityEngine.Object[] { volumeObject, cameraObject, spriteObject, material, sprite, texture }) if (asset != null) UnityEngine.Object.DestroyImmediate(asset);
            if (profile != null) { foreach (VolumeComponent component in profile.components) UnityEngine.Object.DestroyImmediate(component); profile.components.Clear(); UnityEngine.Object.DestroyImmediate(profile); }
            if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(exit);
    }

    /// <summary>Explicitly captures the camera, retaining numeric values for assertions.</summary>
    private static Color Capture(Camera camera, RenderTexture target, string name)
    {
        RenderPipeline.SubmitRenderRequest(camera, new RenderPipeline.StandardRequest { destination = target });
        RenderTexture.active = target; var image = new Texture2D(256, 256, TextureFormat.RGBAFloat, false, true);
        try { image.ReadPixels(new Rect(0, 0, 256, 256), 0, 0); image.Apply(); File.WriteAllBytes("Evidence/" + name + ".png", image.EncodeToPNG()); return image.GetPixel(128, 128); }
        finally { RenderTexture.active = null; UnityEngine.Object.DestroyImmediate(image); }
    }
}
