## 2. On the Unity side: the Performance Testing package + ProfilerMarker

In Unity use this, not [BenchmarkDotNet](benchmarkdotnet.md):

```csharp
// com.unity.test-framework.performance package
[Test, Performance]
public void PathfindBench()
{
    Measure.Method(() => Pathfinder.Find(map, a, b))
        .WarmupCount(10)          // warm-up: Mono JIT, IL2CPP metadata init, Editor Burst compile, caches, statics
                                  // keep it: with MeasurementCount, 6.7.0 runs no warm-up without it
        .MeasurementCount(50)
        .IterationsPerMeasurement(100)
        // no .GC() here: it forces a GC.Collect() per sample and changes the timing (see below)
        .Run();
}
```

- The conclusion must come from the shipping backend in an **on-device Player**: IL2CPP, plus Mono if Mono ships (the editor is Mono plus editor overhead — its numbers are directional only). Burst code runs as Burst code under either backend: Windows x64 Mono and IL2CPP Master players both shipped `lib_burst_generated.dll`, reported `BurstCompiler.IsEnabled` true, left a `[BurstDiscard]` marker unset in Burst jobs and ran the same Burst jobs within 3% of each other.
- In CI this doubles as a performance-regression gate (threshold assertions), but Test Runner players are always Development builds (Test Framework 1.9.0 adds `BuildOptions.Development`) and built with the Checked managed code variant and explicit null checks whatever the project sets, while the run info shows only `Development`, so their timings are not shipping timings. For release timings register a test player build modifier ([recipe](release-test-players.md)), or build a non-development player from an Editor script that runs its own suite. The headless Linux Editor for Docker has no graphics device: Play mode tests there render nothing and `WaitForEndOfFrame` fails, so time rendering in a built player and skip GPU tests on `GraphicsDeviceType.Null`.
- With `MeasurementCount` set, each sample is the total time of all `IterationsPerMeasurement` calls (probing without it records per-call averages): divide yourself, compare only identical settings, and size it for samples of at least 1 ms, preferably 10 to 100 ms (the timer counts in 100 ns steps). `WarmupCount` without `MeasurementCount` throws.
- Allocation checks: [allocation checks in performance tests](test-allocation-checks.md).
- For a quick manual check without the package dependency, wrap the old and new implementations in a `ProfilerMarker`, run each tens of thousands of times, and compare in the Profiler — less precise than the above, use it only for rough screening. Markers record only in the Editor and Development players and a pair costs 13-45 ns idle, up to about 200 ns while recording (Windows x64, one machine), so a marker around each short call measures the marker: wrap the whole batch in one marker. Spread passes over frames: samples beyond 512K per thread per frame are dropped silently.
- Performance Testing ships with the Editor (6.7.0 in 6000.7.1f1), and package versions change results: 6.7.0 fixed open `Measure.Scope()` measurements losing samples at test end, `DynamicMeasurementCount` outlier removal reordering samples and zero samples from late-frame markers. Never compare figures across package versions: identify runs by Editor version and changeset, re-baseline when either changes, and read that version's or the local docs, never `@latest`.
- When timing Burst code in the Editor, set `CompileSynchronously = true`, or the first round runs managed code (no effect in players).
