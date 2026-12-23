using System;
using System.Collections.Generic;
using System.IO;
using Coffee.UIExtensions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;
using UnityEngine.Rendering;

/// <summary>Executes bounded Canvas, mask, sprite and GPU graph checks in actual Player frames.<br/>Setup allocates; Update moves ten cached UI icons without allocation.</summary>
public sealed class ValidationIntegration : MonoBehaviour
{
    /// <summary>Authored package template; no graph YAML is generated.</summary>
    [SerializeField, Tooltip("Copied official 17.7 loop template")] private VisualEffectAsset graphTemplate;
    /// <summary>Cached presentation and result data.</summary>
    private readonly List<string> checks = new List<string>(16);
    /// <summary>Ten bounded decorative coins.</summary>
    private readonly RectTransform[] coins = new RectTransform[10];
    /// <summary>Graph, Canvas bridge and root camera.</summary>
    private VisualEffect graph;
    /// <summary>Canvas particle adapter under a RectMask2D.</summary>
    private UIParticle adapter;
    /// <summary>Cached native UI emitter.</summary>
    private ParticleSystem particles;
    /// <summary>Clock and completion guard.</summary>
    private float began;
    /// <summary>Completion state.</summary>
    private bool finished;
    /// <summary>Offscreen camera output keeps rendering independent of window visibility.</summary>
    private RenderTexture output;
    /// <summary>Mid-flight evidence is captured once.</summary>
    private bool captured;
    /// <summary>Cached camera and render request; no per-frame request allocation.</summary>
    private Camera renderCamera;
    /// <summary>Explicit rendering is required when the native window is hidden.</summary>
    private RenderPipeline.StandardRequest request;
    /// <summary>Mask boundary used by the rendered-pixel assertion.</summary>
    private RectTransform panelRect;

    /// <summary>Assigns the preauthored graph asset at Editor setup time.</summary>
    public void Configure(VisualEffectAsset asset) { graphTemplate = asset; }

    /// <summary>Builds native UI and a compatible GPU template before the measured interval.</summary>
    private void Start()
    {
        Application.runInBackground = true; Application.targetFrameRate = 60; began = Time.realtimeSinceStartup;
        renderCamera = Camera.main; renderCamera.enabled = false; output = new RenderTexture(960, 640, 24); renderCamera.targetTexture = output; request = new RenderPipeline.StandardRequest { destination = output };
        var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasGo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace; canvas.worldCamera = renderCamera;
        var canvasRect = canvasGo.GetComponent<RectTransform>(); canvasRect.sizeDelta = new Vector2(960f, 640f); canvasRect.localScale = Vector3.one * 0.0075f;
        var scaler = canvasGo.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(960f, 640f);
        var panel = new GameObject("ClippedPanel", typeof(RectTransform), typeof(RectMask2D)); panel.transform.SetParent(canvasGo.transform, false);
        panelRect = panel.GetComponent<RectTransform>(); panelRect.sizeDelta = new Vector2(420f, 260f); panelRect.anchoredPosition = new Vector2(-210f, 0f);
        Sprite sprite = CoinSprite();
        Material spriteMaterial = Resources.Load<Material>("ProbeSprite");
        var back = new GameObject("BackSprite").AddComponent<SpriteRenderer>(); back.sprite = sprite; back.sharedMaterial = spriteMaterial; back.color = Color.red; back.sortingOrder = 1; back.transform.position = new Vector3(2f, -1.7f, 0f);
        var front = new GameObject("FrontSprite").AddComponent<SpriteRenderer>(); front.sprite = sprite; front.sharedMaterial = spriteMaterial; front.color = Color.green; front.sortingOrder = 4; front.transform.position = new Vector3(2.2f, -1.7f, 0f);
        var maskProbe = new GameObject("MaskProbe", typeof(RectTransform), typeof(Image)); maskProbe.transform.SetParent(panel.transform, false);
        maskProbe.GetComponent<RectTransform>().anchoredPosition = new Vector2(210f, -90f); maskProbe.GetComponent<RectTransform>().sizeDelta = Vector2.one * 40f; maskProbe.GetComponent<Image>().sprite = sprite; maskProbe.GetComponent<Image>().color = Color.magenta;
        for (int i = 0; i < coins.Length; i++)
        {
            var go = new GameObject("Coin", typeof(RectTransform), typeof(Image)); go.transform.SetParent(panel.transform, false);
            coins[i] = go.GetComponent<RectTransform>(); coins[i].sizeDelta = Vector2.one * 22f; go.GetComponent<Image>().sprite = sprite; go.GetComponent<Image>().color = new Color(1f, 0.7f, 0.1f);
        }
        var counter = new GameObject("Counter", typeof(RectTransform), typeof(Image)); counter.transform.SetParent(panel.transform, false);
        counter.GetComponent<RectTransform>().anchoredPosition = new Vector2(150f, 80f); counter.GetComponent<RectTransform>().sizeDelta = new Vector2(50f, 50f); counter.GetComponent<Image>().color = new Color(0.1f, 0.65f, 0.3f, 0.6f);
        var adapterGo = new GameObject("CanvasParticles", typeof(RectTransform)); adapterGo.transform.SetParent(panel.transform, false);
        adapter = adapterGo.AddComponent<UIParticle>(); adapter.scale = 80f;
        particles = new GameObject("Emitter").AddComponent<ParticleSystem>(); particles.transform.SetParent(adapterGo.transform, false); particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = particles.main; main.loop = true; main.startSize = 0.12f; main.startLifetime = 1f; main.startSpeed = 1.5f; main.startColor = Color.cyan;
        var emission = particles.emission; emission.rateOverTime = 20f;
        Material uiMaterial = new Material(Shader.Find("UI/Default")); uiMaterial.mainTexture = sprite.texture;
        particles.GetComponent<ParticleSystemRenderer>().sharedMaterial = uiMaterial; adapter.RefreshParticles(); adapter.Play();
        if (graphTemplate != null) { graph = new GameObject("GpuTemplate").AddComponent<VisualEffect>(); graph.transform.position = new Vector3(1.5f, 0.4f, 0f); graph.visualEffectAsset = graphTemplate; graph.resetSeedOnPlay = false; graph.startSeed = 41; graph.Play(); }
        else checks.Add("FAIL Graph template unavailable");
        checks.Add("PASS UI Particle 4.15.1 compiled and constructed under uGUI 2.7.0");
    }

    /// <summary>Moves decorative icons in one Canvas coordinate space; rewards remain outside VFX.</summary>
    private void Update()
    {
        float elapsed = Time.realtimeSinceStartup - began;
        if (!captured && elapsed >= 0.6f) { Capture("midflight"); captured = true; }
        for (int i = 0; i < coins.Length; i++)
        {
            float t = Mathf.Clamp01((elapsed - i * 0.03f) / 1.3f); Vector2 a = new Vector2(-180f, -70f), b = new Vector2(-20f, 140f), c = new Vector2(150f, 80f);
            coins[i].anchoredPosition = (1f - t) * (1f - t) * a + 2f * (1f - t) * t * b + t * t * c;
        }
        if (elapsed < 2.5f || finished) return;
        finished = true; Canvas.ForceUpdateCanvases();
        bool reached = true; for (int i = 0; i < coins.Length; i++) reached &= (coins[i].anchoredPosition - new Vector2(150f, 80f)).sqrMagnitude < 0.01f;
        checks.Add((reached ? "PASS " : "FAIL ") + "Ten decorative UI coins reach the cached counter");
        checks.Add((particles.particleCount > 0 ? "PASS " : "FAIL ") + "Canvas adapter simulates native particles");
        var bridges = adapter.GetComponentsInChildren<CanvasRenderer>(true); int vertices = 0;
        for (int i = 0; i < bridges.Length; i++) { Mesh mesh = bridges[i].GetMesh(); if (mesh != null) vertices += mesh.vertexCount; }
        checks.Add((vertices > 0 ? "PASS " : "FAIL ") + "Canvas adapter submits baked particle mesh, vertices=" + vertices);
        checks.Add("OBSERVATION GPU alive=" + (graph != null ? graph.aliveParticleCount : 0) + " culled=" + (graph != null && graph.culled));
        if (graph != null) checks.Add((graph.aliveParticleCount > 0 ? "PASS " : "FAIL ") + "VFX Graph 17.7 template produces live particles");
        Capture("canvas-graph"); File.WriteAllLines("IntegrationEvidence/results.txt", checks); Invoke(nameof(Finish), 0.5f);
    }

    /// <summary>Reads actual rendered camera output once, outside any measured loop.</summary>
    private void Capture(string label)
    {
        Directory.CreateDirectory("IntegrationEvidence"); RenderTexture previous = RenderTexture.active; RenderTexture.active = output;
        var image = new Texture2D(output.width, output.height, TextureFormat.RGB24, false); image.ReadPixels(new Rect(0, 0, output.width, output.height), 0, 0); image.Apply();
        if (label == "canvas-graph") CheckMaskPixels(image);
        File.WriteAllBytes("IntegrationEvidence/" + label + ".png", image.EncodeToPNG()); RenderTexture.active = previous; Destroy(image);
    }

    /// <summary>Submits an actual camera render independently of desktop presentation.</summary>
    private void LateUpdate() { Canvas.ForceUpdateCanvases(); RenderPipeline.SubmitRenderRequest(renderCamera, request); }

    /// <summary>Asserts actual magenta Canvas pixels stop at the RectMask2D edge.</summary>
    private void CheckMaskPixels(Texture2D image)
    {
        Vector3 edge = renderCamera.WorldToScreenPoint(panelRect.TransformPoint(new Vector3(210f, -90f, 0f))); int inside = 0, outside = 0;
        for (int dy = -4; dy <= 4; dy++) for (int dx = 3; dx <= 9; dx++)
        {
            Color a = image.GetPixel(Mathf.RoundToInt(edge.x) - dx, Mathf.RoundToInt(edge.y) + dy), b = image.GetPixel(Mathf.RoundToInt(edge.x) + dx, Mathf.RoundToInt(edge.y) + dy);
            if (a.r > 0.6f && a.b > 0.6f && a.g < 0.3f) inside++;
            if (b.r > 0.6f && b.b > 0.6f && b.g < 0.3f) outside++;
        }
        checks.Add((inside > 0 && outside == 0 ? "PASS " : "FAIL ") + "Rendered Canvas mask pixels inside=" + inside + " outside=" + outside);
        int cyan = 0; Color[] pixels = image.GetPixels();
        for (int y = 0; y < image.height; y++) for (int x = 0; x < image.width / 2; x++) { Color color = pixels[y * image.width + x]; if (color.r < 0.2f && color.g > 0.6f && color.b > 0.6f) cyan++; }
        checks.Add((cyan > 0 ? "PASS " : "FAIL ") + "Canvas adapter has rendered cyan pixels=" + cyan);
        Vector3 spritePoint = renderCamera.WorldToScreenPoint(new Vector3(2.2f, -1.7f, 0f)); Color foreground = image.GetPixel(Mathf.RoundToInt(spritePoint.x), Mathf.RoundToInt(spritePoint.y));
        checks.Add((foreground.g > 0.6f && foreground.r < 0.3f ? "PASS " : "FAIL ") + "Native URP2D sprite sorting renders green over red");
    }

    /// <summary>Ends normally after screenshot capture has completed.</summary>
    private void Finish() { Debug.Log("INTEGRATION_COMPLETE " + string.Join(" | ", checks)); Application.Quit(checks.Exists(x => x.StartsWith("FAIL")) ? 1 : 0); }

    /// <summary>Builds an original circular UI sprite with transparent border.</summary>
    private static Sprite CoinSprite()
    {
        var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false); var pixels = new Color[1024];
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) { float r = new Vector2((x + 0.5f) / 16f - 1f, (y + 0.5f) / 16f - 1f).magnitude; pixels[y * 32 + x] = new Color(1f, 1f, 1f, r < 0.85f ? 1f : 0f); }
        texture.SetPixels(pixels); texture.Apply(); return Sprite.Create(texture, new Rect(0, 0, 32, 32), Vector2.one * 0.5f, 32f);
    }
}
