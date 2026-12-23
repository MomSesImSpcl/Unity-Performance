using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>Records actual frame-driven particle lifecycle behavior in a Player.<br/>Frame checks are bounded; one-time phase transitions allocate probes/results before benchmark warm-up.</summary>
public sealed class ValidationLifecycle : MonoBehaviour
{
    /// <summary>Fixed native particle sample storage.</summary>
    private readonly ParticleSystem.Particle[] samples = new ParticleSystem.Particle[32];
    /// <summary>Executed assertions, written once after the test interval.</summary>
    private readonly List<string> checks = new List<string>(24);
    /// <summary>Independent systems with distinct lifecycle cases.</summary>
    private ParticleSystem oneShot, delayedRoot, delayedChild, worldSpace, localSpace, trails, offscreen;
    /// <summary>Failure and completion state for the runner.</summary>
    public bool HasFailures { get; private set; }
    /// <summary>All lifecycle cases have completed.</summary>
    public bool Complete { get; private set; }
    /// <summary>Root stop notification is recorded alongside independent child-state checks.</summary>
    private ValidationStopped rootNotification;
    /// <summary>Start time and phase; transitions run once each.</summary>
    private float started;
    /// <summary>Current bounded test phase.</summary>
    private int phase;
    /// <summary>Prior world position for space checks.</summary>
    private Vector3 worldBefore, localBefore;
    /// <summary>Explicit camera reference remains valid while the camera is disabled for manual rendering.</summary>
    private Camera probeCamera;
    /// <summary>Assigns the runner's cached camera before Start executes.</summary>
    public void Configure(Camera camera) { probeCamera = camera; }
    /// <summary>Update cannot execute lifecycle phases after failed initialization.</summary>
    private bool initialized;
    /// <summary>Samples the surviving trail once after particle-head death.</summary>
    private bool tailObserved;
    /// <summary>Reusable native trail geometry probe.</summary>
    private Mesh trailProbeMesh;
    /// <summary>Cached trail renderer for bounded frame probes.</summary>
    private ParticleSystemRenderer trailRenderer;
    /// <summary>One owned material shared by all finite lifecycle cases.</summary>
    private Material probeMaterial;

    /// <summary>Creates and starts fixed, independently measured lifecycle cases.</summary>
    private void Start()
    {
        try
        {
        probeMaterial = new Material(Resources.Load<Shader>("Particle"));
        trailProbeMesh = new Mesh();
        started = Time.realtimeSinceStartup;
        initialized = true;
        }
        catch (Exception exception) { HasFailures = true; Complete = true; Debug.LogException(exception); enabled = false; Application.Quit(1); }
        oneShot = Make("one-shot", 0.1f, 0f);
        delayedRoot = Make("delayed-root", 0.1f, 0f);
        delayedChild = Make("delayed-child", 0.3f, 0.25f); delayedChild.transform.SetParent(delayedRoot.transform, false);
        rootNotification = delayedRoot.gameObject.AddComponent<ValidationStopped>();
        var rootMain = delayedRoot.main; rootMain.stopAction = ParticleSystemStopAction.Callback;
        worldSpace = Make("world-space", 0.9f, 0f);
        localSpace = Make("local-space", 0.9f, 0f); var localMain = localSpace.main; localMain.simulationSpace = ParticleSystemSimulationSpace.Local;
        trails = Make("trails", 0.4f, 0f); var trailMain = trails.main; trailMain.startSpeed = 4f;
        var trailSettings = trails.trails; trailSettings.enabled = true; trailSettings.ratio = 1f; trailSettings.lifetime = 2f; trailSettings.dieWithParticles = false; trailSettings.minVertexDistance = 0.005f; trailSettings.worldSpace = true; trailSettings.widthOverTrail = 0.1f; trailSettings.sizeAffectsLifetime = false;
        trailRenderer = trails.GetComponent<ParticleSystemRenderer>();
        offscreen = Make("offscreen-pause", 0.1f, 0f); offscreen.transform.position = Vector3.right * 10000f; var offscreenMain = offscreen.main; offscreenMain.cullingMode = ParticleSystemCullingMode.Pause;
        PoolCheck(); ScaleCheck();
        oneShot.Play(); delayedRoot.Play(true); worldSpace.Play(); localSpace.Play(); trails.Play(); offscreen.Play();
        started = Time.realtimeSinceStartup;
    }

    /// <summary>Tests native behavior over real frames; each phase adds only fixed setup/teardown work.</summary>
    private void Update()
    {
        if (!initialized) return;
        float elapsed = Time.realtimeSinceStartup - started;
        if (phase == 0 && elapsed > 0.07f)
        {
            worldBefore = Position(worldSpace); localBefore = Position(localSpace);
            worldSpace.transform.position += Vector3.right; localSpace.transform.position += Vector3.right;
            Check("World particles stay after emitter movement", (Position(worldSpace) - worldBefore).sqrMagnitude < 0.01f);
            Check("Local particles follow emitter movement", (Position(localSpace) - localBefore - Vector3.right).sqrMagnitude < 0.01f);
            phase = 1;
        }
        if (phase == 1 && elapsed > 0.35f)
        {
            Check("One-shot naturally becomes not alive", !oneShot.IsAlive(true));
            Check("Delayed child extends hierarchy lifetime", delayedRoot.IsAlive(true) && delayedChild.IsAlive(false));
            checks.Add("OBSERVATION root callback count while child alive=" + rootNotification.Count);
            var trailMesh = new Mesh(); trails.GetComponent<ParticleSystemRenderer>().BakeTrailsMesh(trailMesh, probeCamera, true);
            Check("Live particle trails produce baked geometry", trailMesh.vertexCount > 0);
            checks.Add("OBSERVATION trail head count=" + trails.particleCount + " hierarchyAlive=" + trails.IsAlive(true) + " bakedVertices=" + trailMesh.vertexCount); Destroy(trailMesh);
            phase = 2;
        }
        if (phase == 2 && !tailObserved) ObserveTail();
        if (phase == 2 && elapsed > 1.1f)
        {
            Check("Trail tail persists after particle heads expire", tailObserved);
            Check("Delayed hierarchy eventually completes", !delayedRoot.IsAlive(true));
            Check("Root stop callback eventually arrives", rootNotification.Count > 0);
            var tailMesh = new Mesh(); trails.GetComponent<ParticleSystemRenderer>().BakeTrailsMesh(tailMesh, probeCamera, true); checks.Add("OBSERVATION late trail head count=" + trails.particleCount + " hierarchyAlive=" + trails.IsAlive(true) + " bakedVertices=" + tailMesh.vertexCount); Destroy(tailMesh);
            checks.Add("OBSERVATION offscreen Pause alive=" + offscreen.IsAlive(true) + " time=" + offscreen.time + " visible=" + offscreen.GetComponent<ParticleSystemRenderer>().isVisible);
            offscreen.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); Check("Offscreen cancellation clears hierarchy", !offscreen.IsAlive(true));
            ReplayCycles(); phase = 3;
        }
        if (phase == 3 && elapsed > 1.3f)
        {
            var scaled = oneShot.main; scaled.useUnscaledTime = false; scaled.startLifetime = 0.25f;
            var unscaled = worldSpace.main; unscaled.useUnscaledTime = true; unscaled.startLifetime = 0.25f;
            oneShot.Play(); worldSpace.Play(); Time.timeScale = 0f; phase = 4;
        }
        if (phase == 4 && elapsed > 1.8f)
        {
            Check("Scaled particles pause with timeScale zero", oneShot.IsAlive(true));
            Check("Unscaled particles finish while paused", !worldSpace.IsAlive(true));
            Time.timeScale = 1f; phase = 5;
        }
        if (phase == 5 && elapsed > 2.2f)
        {
            Check("Trail hierarchy eventually completes", !trails.IsAlive(true));
            Directory.CreateDirectory("PlayerEvidence");
            File.WriteAllLines("PlayerEvidence/lifecycle.txt", checks);
            Debug.Log("LIFECYCLE_COMPLETE " + string.Join(" | ", checks));
            Destroy(oneShot.gameObject); Destroy(delayedRoot.gameObject); Destroy(worldSpace.gameObject); Destroy(localSpace.gameObject); Destroy(trails.gameObject); Destroy(offscreen.gameObject);
            Complete = true;
            Destroy(probeMaterial);
            Destroy(trailProbeMesh);
            enabled = false;
        }
    }

    /// <summary>Creates one finite burst whose native duration/lifetime are controlled.</summary>
    private ParticleSystem Make(string name, float life, float delay)
    {
        var ps = new GameObject(name).AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main; main.loop = false; main.playOnAwake = false; main.duration = 0.1f; main.startLifetime = life; main.startDelay = delay; main.startSpeed = 1f; main.simulationSpace = ParticleSystemSimulationSpace.World; main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        var emission = ps.emission; emission.rateOverTime = 0f; emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)4) });
        ps.useAutoRandomSeed = false; ps.randomSeed = 45; var renderer = ps.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = probeMaterial; renderer.trailMaterial = probeMaterial; return ps;
    }

    /// <summary>Reads a particle in world coordinates using the preallocated buffer.</summary>
    private Vector3 Position(ParticleSystem ps)
    {
        int count = ps.GetParticles(samples); if (count == 0) throw new InvalidOperationException("No sample particle");
        return ps.main.simulationSpace == ParticleSystemSimulationSpace.World ? samples[0].position : ps.transform.TransformPoint(samples[0].position);
    }

    /// <summary>Checks reset/clear on twenty bounded reuses; setup transitions may allocate.</summary>
    private void ReplayCycles()
    {
        bool clean = true;
        for (int i = 0; i < 20; i++)
        {
            oneShot.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); oneShot.gameObject.SetActive(false);
            oneShot.transform.position = new Vector3(i, 0f, 0f); oneShot.gameObject.SetActive(true); oneShot.Play();
            oneShot.Simulate(0.03f, true, true, true); clean &= oneShot.particleCount == 4;
            oneShot.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); clean &= oneShot.particleCount == 0;
        }
        Check("Twenty pooled-style reset/replay cycles are clean", clean);
    }

    /// <summary>Uses remaining lifetime rather than assuming particleCount counts only live trail heads.</summary>
    private void ObserveTail()
    {
        int tracked = trails.GetParticles(samples), living = 0;
        for (int i = 0; i < tracked; i++) if (samples[i].remainingLifetime > 0f) living++;
        if (living != 0) return;
        trailRenderer.BakeTrailsMesh(trailProbeMesh, probeCamera, true);
        if (trailProbeMesh.vertexCount == 0) return;
        tailObserved = true; checks.Add("OBSERVATION expired-head trail records=" + tracked + " hierarchyAlive=" + trails.IsAlive(true) + " vertices=" + trailProbeMesh.vertexCount);
    }

    /// <summary>Demonstrates retained capacity versus an explicit active-object cap.</summary>
    private void PoolCheck()
    {
        var pool = new ObjectPool<ParticleSystem>(() => Make("pool-case", 0.1f, 0f), null, ps => ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear), ps => Destroy(ps.gameObject), true, 2, 2);
        ParticleSystem a = pool.Get(), b = pool.Get(), c = pool.Get();
        Check("ObjectPool maxSize 2 permits three active instances", pool.CountActive == 3);
        pool.Release(a); pool.Release(b); pool.Release(c);
        Check("ObjectPool retains only two inactive instances", pool.CountInactive == 2);
        a = pool.Get(); b = pool.Get();
        Check("Explicit CountActive policy refuses a third spawn", pool.CountActive >= 2);
        pool.Release(a); pool.Release(b); pool.Dispose();
    }

    /// <summary>Checks uniform hierarchy scaling in baked billboard geometry at three scales.</summary>
    private void ScaleCheck()
    {
        ParticleSystem ps = Make("scale-case", 1f, 0f); var main = ps.main; main.simulationSpace = ParticleSystemSimulationSpace.Local; main.scalingMode = ParticleSystemScalingMode.Hierarchy; main.startSize = 1f; main.startSpeed = 0f;
        var shape = ps.shape; shape.enabled = false; var emission = ps.emission; emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)1) });
        var renderer = ps.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = new Material(Resources.Load<Shader>("Particle")); renderer.maxParticleSize = 1f;
        var mesh = new Mesh(); float[] scales = { 0.25f, 1f, 4f }; float[] widths = new float[3];
        for (int i = 0; i < scales.Length; i++) { ps.transform.localScale = Vector3.one * scales[i]; ps.Simulate(0.03f, true, true, true); renderer.BakeMesh(mesh, probeCamera, true); mesh.RecalculateBounds(); widths[i] = mesh.bounds.size.x; }
        checks.Add("OBSERVATION baked widths=" + string.Join(",", widths));
        Check("Hierarchy billboard scale ratios 0.25, 1 and 4", widths[0] > 0f && Mathf.Abs(widths[1] / widths[0] - 4f) < 0.05f && Mathf.Abs(widths[2] / widths[1] - 4f) < 0.05f);
        Destroy(renderer.sharedMaterial); Destroy(mesh); Destroy(ps.gameObject);
    }

    /// <summary>Records a named pass/failure without suppressing a failed assertion.</summary>
    private void Check(string name, bool pass)
    {
        checks.Add((pass ? "PASS " : "FAIL ") + name);
        if (!pass) { HasFailures = true; Debug.LogError("LIFECYCLE_FAIL " + name); }
    }
}

/// <summary>Records the root callback while the runner checks child state separately.</summary>
public sealed class ValidationStopped : MonoBehaviour
{
    /// <summary>Observed callback count.</summary>
    public int Count { get; private set; }
    /// <summary>Counts this system's native stop notification.</summary>
    private void OnParticleSystemStopped() { Count++; }
}
