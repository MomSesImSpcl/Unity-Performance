using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Checks real URP post-processing and finite Volume contracts in a disposable scene.</summary>
public static class PostProbeBuiltins
{
    /// <summary>Runs a small verified increment without benchmarking or claiming every effect.</summary>
    public static void Run()
    {
        int exit = 0;
        try
        {
            using (var fixture = new Fixture())
            {
                Color neutral = fixture.Capture("neutral");
                fixture.Grade.postExposure.Override(1f);
                Color exposed = fixture.Capture("exposure-plus-one");
                Check(exposed.g > neutral.g + 0.05f, "Post exposure must brighten the actual camera output");
                fixture.Grade.postExposure.Override(0f); fixture.Vignette.intensity.Override(0.65f);
                fixture.Vignette.smoothness.Override(0.5f);
                Color vignetteCenter = fixture.Capture("vignette");
                Check(fixture.LastEdge.g < fixture.NeutralEdge.g * 0.8f, "Vignette must darken an edge region");
                Check(vignetteCenter.g > fixture.LastEdge.g, "Vignette must retain a brighter center");
                VerifyVolumes(fixture.Profile, fixture.Volume);
                File.WriteAllText("Evidence/builtins.txt", "Unity=" + Application.unityVersion + "\nAPI=" + SystemInfo.graphicsDeviceType + "\nGPU=" + SystemInfo.graphicsDeviceName + "\nNeutral=" + neutral + "\nExposurePlusOne=" + exposed + "\nVignetteCenter=" + vignetteCenter + "\nVignetteEdge=" + fixture.LastEdge + "\nPassed: real camera post exposure/vignette, profile clone isolation, local priority/weight, overrideState and camera layer mask.");
            }
            Debug.Log("POST_BUILTINS_PASSED");
        }
        catch (Exception exception) { Debug.LogException(exception); exit = 1; }
        EditorApplication.Exit(exit);
    }

    /// <summary>Checks effective stack values rather than only assigned profile properties.</summary>
    private static void VerifyVolumes(VolumeProfile shared, Volume baseVolume)
    {
        VolumeProfile clone = baseVolume.profile;
        Check(clone != shared && baseVolume.HasInstantiatedProfile(), "Profile must be cloned");
        clone.TryGet(out ColorAdjustments cloneGrade); shared.TryGet(out ColorAdjustments sharedGrade);
        cloneGrade.saturation.Override(-20f); Check(sharedGrade.saturation.value == 0f, "Shared asset must remain unchanged");
        baseVolume.profile = null; DestroyProfile(clone);
        var localObject = new GameObject("LocalVolume"); localObject.layer = 8;
        var trigger = new GameObject("Trigger"); var localProfile = ScriptableObject.CreateInstance<VolumeProfile>();
        VolumeStack stack = VolumeManager.instance.CreateStack();
        try
        {
            var collider = localObject.AddComponent<BoxCollider>(); collider.size = Vector3.one * 2; collider.isTrigger = true;
            var local = localObject.AddComponent<Volume>(); local.isGlobal = false; local.priority = 100; local.weight = 0.5f; local.blendDistance = 1;
            local.sharedProfile = localProfile; local.UpdateColliders(); Physics.SyncTransforms();
            var grade = localProfile.Add<ColorAdjustments>(); grade.saturation.Override(-80f);
            VolumeManager.instance.Update(stack, trigger.transform, 1 << 8);
            Check(Mathf.Abs(stack.GetComponent<ColorAdjustments>().saturation.value + 40f) < 0.01f, "Local priority and half weight");
            trigger.transform.position = Vector3.right * 4;
            VolumeManager.instance.Update(stack, trigger.transform, 1 << 8);
            Check(Mathf.Abs(stack.GetComponent<ColorAdjustments>().saturation.value) < 0.01f, "Outside local blend region");
            trigger.transform.position = Vector3.zero; grade.saturation.overrideState = false;
            VolumeManager.instance.Update(stack, trigger.transform, 1 << 8);
            Check(Mathf.Abs(stack.GetComponent<ColorAdjustments>().saturation.value) < 0.01f, "Disabled override state");
            grade.saturation.overrideState = true; VolumeManager.instance.Update(stack, trigger.transform, 0);
            Check(Mathf.Abs(stack.GetComponent<ColorAdjustments>().saturation.value) < 0.01f, "Camera mask excludes Volume");
        }
        finally
        {
            VolumeManager.instance.DestroyStack(stack); UnityEngine.Object.DestroyImmediate(localObject); UnityEngine.Object.DestroyImmediate(trigger); DestroyProfile(localProfile);
        }
    }

    /// <summary>Destroys only the owned runtime component copies and profile.</summary>
    private static void DestroyProfile(VolumeProfile profile)
    {
        for (int i = 0; i < profile.components.Count; i++) UnityEngine.Object.DestroyImmediate(profile.components[i]);
        profile.components.Clear(); UnityEngine.Object.DestroyImmediate(profile);
    }

    /// <summary>Stops on an observable contract failure.</summary>
    private static void Check(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }

    /// <summary>Owns one finite camera scene and all its disposable resources.</summary>
    internal sealed class Fixture : IDisposable
    {
        /// <summary>Owned camera object.</summary>
        private readonly GameObject cameraObject;
        /// <summary>Owned source geometry.</summary>
        private readonly GameObject quad;
        /// <summary>Owned Volume object.</summary>
        private readonly GameObject volumeObject;
        /// <summary>Owned source material.</summary>
        private readonly Material material;
        /// <summary>Owned capture target.</summary>
        private readonly RenderTexture target;
        /// <summary>Cached camera component.</summary>
        private readonly Camera camera;
        /// <summary>Owned mutable profile.</summary>
        public VolumeProfile Profile { get; }
        /// <summary>Cached source Volume.</summary>
        public Volume Volume { get; }
        /// <summary>Cached grade override.</summary>
        public ColorAdjustments Grade { get; }
        /// <summary>Cached vignette override.</summary>
        public Vignette Vignette { get; }
        /// <summary>Most recent finite edge sample.</summary>
        public Color LastEdge { get; private set; }
        /// <summary>Neutral edge sample for an A/B assertion.</summary>
        public Color NeutralEdge { get; private set; }

        /// <summary>Builds a controlled orthographic scene with explicit post-processing.</summary>
        public Fixture()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            cameraObject = new GameObject("PostProbeCamera"); camera = cameraObject.AddComponent<Camera>();
            camera.transform.position = new Vector3(0, 0, -3); camera.orthographic = true; camera.orthographicSize = 0.65f;
            camera.allowHDR = true; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.12f, 0.2f, 0.3f);
            var data = cameraObject.AddComponent<UniversalAdditionalCameraData>(); data.renderPostProcessing = true;
            data.volumeLayerMask = 1 << 8; data.volumeTrigger = camera.transform; data.antialiasing = AntialiasingMode.None; data.dithering = false;
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Probe/Color.shader");
            Check(shader != null && !ShaderUtil.ShaderHasError(shader), "Source shader import");
            material = new Material(shader); quad = GameObject.CreatePrimitive(PrimitiveType.Quad); quad.GetComponent<Renderer>().sharedMaterial = material;
            volumeObject = new GameObject("PostProbeVolume"); volumeObject.layer = 8; Volume = volumeObject.AddComponent<Volume>();
            Profile = ScriptableObject.CreateInstance<VolumeProfile>(); Volume.sharedProfile = Profile; Volume.isGlobal = true; Volume.priority = 20; Volume.weight = 1;
            Grade = Profile.Add<ColorAdjustments>(true); Vignette = Profile.Add<Vignette>(true);
            var tone = Profile.Add<Tonemapping>(); tone.mode.Override(TonemappingMode.None);
            target = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGBHalf); target.Create(); Directory.CreateDirectory("Evidence");
        }

        /// <summary>Explicitly renders and inspects actual camera post output.</summary>
        public Color Capture(string name)
        {
            RenderPipeline.SubmitRenderRequest(camera, new RenderPipeline.StandardRequest { destination = target });
            RenderTexture.active = target; var image = new Texture2D(256, 256, TextureFormat.RGBAFloat, false, true);
            try
            {
                image.ReadPixels(new Rect(0, 0, 256, 256), 0, 0); image.Apply();
                LastEdge = image.GetPixel(10, 128); if (name == "neutral") NeutralEdge = LastEdge;
                File.WriteAllBytes("Evidence/" + name + ".png", image.EncodeToPNG()); return image.GetPixel(128, 128);
            }
            finally { RenderTexture.active = null; UnityEngine.Object.DestroyImmediate(image); }
        }

        /// <summary>Releases only resources created by this fixture.</summary>
        public void Dispose()
        {
            UnityEngine.Object.DestroyImmediate(volumeObject); DestroyProfile(Profile);
            UnityEngine.Object.DestroyImmediate(quad); UnityEngine.Object.DestroyImmediate(material); UnityEngine.Object.DestroyImmediate(cameraObject);
            target.Release(); UnityEngine.Object.DestroyImmediate(target);
        }
    }
}
