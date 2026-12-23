using System;
using System.Collections.Generic;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Measures bounded original effect fixtures in a Windows Player.<br/>Sampling is O(1) per frame, with at most sixteen cached systems and 0 B driver allocation per sampled frame.</summary>
public sealed class ValidationPlayer : MonoBehaviour
{
    /// <summary>Warm-up and sample window in frames; measurements describe this finite fixture.</summary>
    private const int WarmupFrames = 120, SampleFrames = 360;
    /// <summary>Collected rows; serialization happens after capture.</summary>
    private readonly List<Row> rows = new List<Row>(80);
    /// <summary>One fixed preallocated sample window.</summary>
    private readonly double[] times = new double[SampleFrames];
    /// <summary>Cached GPU frame timing request buffer.</summary>
    private readonly FrameTiming[] timing = new FrameTiming[1];
    /// <summary>Prepared inactive fixtures; switching does not recreate materials.</summary>
    private GameObject[] effects;
    /// <summary>Systems of the active fixture, cached outside the sample window.</summary>
    private ParticleSystem[] systems;
    /// <summary>Active pose driver, cached when switching recipes.</summary>
    private ValidationActor actor;
    /// <summary>Sub-emitter-only children are never started independently.</summary>
    private bool[] independent;
    /// <summary>Original continuous rates, cached once per recipe for tier comparisons.</summary>
    private float[][] baseRates;
    /// <summary>Native simulation restart uses elapsed time, not an assumed frame rate.</summary>
    private float restarted;
    /// <summary>Active recipe/tier/frame and current pose time.</summary>
    private int recipe = -2, tier, frame;
    /// <summary>Functional checks finish before benchmark warm-up.</summary>
    private ValidationLifecycle lifecycle;
    /// <summary>One setup-time clock; lifecycle checks finish before measurement.</summary>
    private float started;
    /// <summary>Sample totals; GPU zero means unavailable, not zero GPU cost.</summary>
    private double gpuTotal, allocationTotal;
    /// <summary>Number of valid GPU measurements.</summary>
    private int gpuSamples;
    /// <summary>Optional native memory counter.</summary>
    private ProfilerRecorder allocations;
    /// <summary>Optional process memory counter, sampled with fixed storage.</summary>
    private ProfilerRecorder memory;
    /// <summary>Observed memory peak over the measured windows.</summary>
    private long peakMemoryBytes;
    /// <summary>Native camera frames are rendered even with a hidden desktop window.</summary>
    private RenderTexture outputTexture;
    /// <summary>Cached native camera and request; no render-request allocation in sampling.</summary>
    private Camera renderCamera;
    /// <summary>Reusable SRP render request.</summary>
    private RenderPipeline.StandardRequest request;
    /// <summary>Fast functional-check mode does not enter the benchmark.</summary>
    private bool lifecycleOnly;
    /// <summary>Destination controlled by the validation runner.</summary>
    private string output;

    /// <summary>Allocates original fixture resources once before warm-up.</summary>
    private void Start()
    {
        Application.runInBackground = true; Application.targetFrameRate = 120; QualitySettings.vSyncCount = 0;
        renderCamera = Camera.main; renderCamera.enabled = false; outputTexture = new RenderTexture(960, 640, 24); renderCamera.targetTexture = outputTexture; request = new RenderPipeline.StandardRequest { destination = outputTexture };
        started = Time.realtimeSinceStartup; output = Directory.GetCurrentDirectory() + "/PlayerEvidence"; Directory.CreateDirectory(output);
        lifecycle = gameObject.AddComponent<ValidationLifecycle>(); lifecycle.Configure(renderCamera); lifecycleOnly = Array.IndexOf(Environment.GetCommandLineArgs(), "-lifecycleOnly") >= 0;
        effects = new GameObject[ValidationEffects.Names.Length];
        baseRates = new float[effects.Length][];
        for (int i = 0; i < effects.Length; i++) { effects[i] = ValidationEffects.Build(ValidationEffects.Names[i]); ParticleSystem[] cached = effects[i].GetComponentsInChildren<ParticleSystem>(true); baseRates[i] = new float[cached.Length]; for (int j = 0; j < cached.Length; j++) baseRates[i][j] = cached[j].emission.rateOverTime.constant; effects[i].SetActive(false); }
        allocations = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame", 1);
        memory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory", 1);
        started = Time.realtimeSinceStartup;
        Debug.Log("PLAYER_DEVICE " + SystemInfo.graphicsDeviceName + " " + SystemInfo.graphicsDeviceType + " " + Screen.width + "x" + Screen.height);
    }

    /// <summary>Captures one sample per actual rendered frame, with fixed work and storage.</summary>
    private void Update()
    {
        if (lifecycle.Complete && lifecycleOnly) { Application.Quit(lifecycle.HasFailures ? 1 : 0); enabled = false; return; }
        if (!lifecycle.Complete && Time.realtimeSinceStartup - started > 15f) { Debug.LogError("Lifecycle precheck timed out"); Application.Quit(1); enabled = false; return; }
        if (Time.realtimeSinceStartup - started < 4f || !lifecycle.Complete) return;
        if (recipe == -2) Next();
        if (recipe >= effects.Length) return;
        frame++;
        if (tier == 0 && frame == (recipe >= 0 && ValidationEffects.Names[recipe] == "muzzle-impact" ? 5 : 30)) Capture();
        if (recipe >= 0 && Time.realtimeSinceStartup - restarted >= 3f) Restart();
        FrameTimingManager.CaptureFrameTimings();
        if (frame > WarmupFrames)
        {
            int index = frame - WarmupFrames - 1; times[index] = Time.unscaledDeltaTime * 1000.0;
            if (allocations.Valid) allocationTotal += allocations.LastValue;
            if (memory.Valid) peakMemoryBytes = Math.Max(peakMemoryBytes, memory.LastValue);
            if (FrameTimingManager.GetLatestTimings(1, timing) > 0 && timing[0].gpuFrameTime > 0) { gpuTotal += timing[0].gpuFrameTime; gpuSamples++; }
        }
        if (frame == WarmupFrames + SampleFrames) FinishRow();
    }

    /// <summary>Restarts independent emitters for a three-second visual cycle; no new buffers are created.</summary>
    private void Restart()
    {
        restarted = Time.realtimeSinceStartup;
        actor.Restart();
        for (int i = 0; i < systems.Length; i++)
        {
            if (!independent[i]) continue;
            systems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); systems[i].Play(false);
        }
    }

    /// <summary>Changes one fixture or tier outside the sampled interval.</summary>
    private void Next()
    {
        if (recipe >= 0 && recipe < effects.Length) effects[recipe].SetActive(false);
        recipe++;
        if (recipe == -1) { frame = 0; gpuTotal = 0; allocationTotal = 0; gpuSamples = 0; return; }
        if (recipe == effects.Length || (tier > 0 && recipe == 5))
        {
            if (tier < 2) { tier++; recipe = 0; }
            else { Save(); return; }
        }
        effects[recipe].SetActive(true); systems = effects[recipe].GetComponentsInChildren<ParticleSystem>(true); actor = effects[recipe].GetComponent<ValidationActor>(); independent = new bool[systems.Length];
        for (int i = 0; i < systems.Length; i++) independent[i] = systems[i].name != "death-starburst";
        float factor = tier == 0 ? 0.4f : tier == 1 ? 1f : 2f;
        for (int i = 0; i < systems.Length; i++) { var emission = systems[i].emission; emission.rateOverTime = baseRates[recipe][i] * factor; }
        frame = 0; gpuTotal = 0; allocationTotal = 0; gpuSamples = 0; Restart();
    }

    /// <summary>Summarizes a fixed sample window; sorting/row allocation happens at the boundary.</summary>
    private void FinishRow()
    {
        Array.Sort(times); double sum = 0; for (int i = 0; i < times.Length; i++) sum += times[i];
        int overBudget = 0; for (int i = 0; i < times.Length; i++) if (times[i] > 1000.0 / 60.0) overBudget++;
        rows.Add(new Row { id = recipe < 0 ? "empty-scene" : ValidationEffects.Names[recipe], tier = tier, meanFrameMs = sum / SampleFrames, medianFrameMs = times[SampleFrames / 2], p95FrameMs = times[(int)(SampleFrames * 0.95)], maxFrameMs = times[SampleFrames - 1], over60HzBudgetFrames = overBudget, meanGpuMs = gpuSamples > 0 ? gpuTotal / gpuSamples : -1, meanGcBytes = allocations.Valid ? allocationTotal / SampleFrames : -1 });
        Debug.Log("MEASURED " + rows[rows.Count - 1].id + " tier=" + tier);
        Next();
    }

    /// <summary>Writes measured fixture data and exits the Player normally.</summary>
    private void Save()
    {
        var report = new Report { unity = Application.unityVersion, gpu = SystemInfo.graphicsDeviceName, api = SystemInfo.graphicsDeviceType.ToString(), backend = Type.GetType("Mono.Runtime") != null ? "Mono" : "other", development = Debug.isDebugBuild, width = outputTexture.width, height = outputTexture.height, peakSystemMemoryBytes = memory.Valid ? peakMemoryBytes : -1, rows = rows.ToArray() };
        File.WriteAllText(output + "/performance.json", JsonUtility.ToJson(report, true));
        Debug.Log("PLAYER_VALIDATION_COMPLETE " + output); allocations.Dispose(); memory.Dispose(); Application.Quit(lifecycle.HasFailures ? 1 : 0); enabled = false;
    }

    /// <summary>Releases the native recorder if the run is interrupted.</summary>
    private void OnDestroy() { allocations.Dispose(); memory.Dispose(); }

    /// <summary>Renders once per sampled frame even when Windows hides the native window.</summary>
    private void LateUpdate() { if (GraphicsSettings.currentRenderPipeline == null) renderCamera.Render(); else RenderPipeline.SubmitRenderRequest(renderCamera, request); }

    /// <summary>Persists one warm-up frame per fixture to verify actual Player rendering.</summary>
    private void Capture()
    {
        RenderTexture previous = RenderTexture.active; RenderTexture.active = outputTexture;
        var image = new Texture2D(outputTexture.width, outputTexture.height, TextureFormat.RGB24, false); image.ReadPixels(new Rect(0, 0, outputTexture.width, outputTexture.height), 0, 0); image.Apply();
        File.WriteAllBytes(output + "/" + (recipe < 0 ? "inactive-fixtures" : ValidationEffects.Names[recipe]) + ".png", image.EncodeToPNG()); RenderTexture.active = previous; Destroy(image);
    }

    /// <summary>One finite measurement case; negative counters mean unavailable.</summary>
    [Serializable] private sealed class Row
    {
        /// <summary>Stable recipe name.</summary>
        public string id;
        /// <summary>0/1/2 emission multiplier tier; not a universal quality preset.</summary>
        public int tier;
        /// <summary>Wall frame mean/median/p95, GPU time and recorded GC bytes.</summary>
        public double meanFrameMs, medianFrameMs, p95FrameMs, maxFrameMs, meanGpuMs, meanGcBytes;
        /// <summary>Frames exceeding 16.667 ms within this finite sample.</summary>
        public int over60HzBudgetFrames;
    }
    /// <summary>Machine and fixture-scoped measurement evidence.</summary>
    [Serializable] private sealed class Report
    {
        /// <summary>Runtime and graphics identity.</summary>
        public string unity, gpu, api, backend;
        /// <summary>Build type is recorded rather than inferred from process success.</summary>
        public bool development;
        /// <summary>Rendered Player resolution.</summary>
        public int width, height;
        /// <summary>Peak observed System Used Memory, or minus one if unavailable.</summary>
        public long peakSystemMemoryBytes;
        /// <summary>All finite sample windows.</summary>
        public Row[] rows;
    }
}
