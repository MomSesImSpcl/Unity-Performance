## 2. On the Unity side: the Performance Testing package + ProfilerMarker

BenchmarkDotNet can't run inside Unity; the standard substitute:

```csharp
// com.unity.test-framework.performance package
[Test, Performance]
public void PathfindBench()
{
    Measure.Method(() => Pathfinder.Find(map, a, b))
        .WarmupCount(10)          // warm-up: skip JIT and first-time cache misses
        .MeasurementCount(50)
        .IterationsPerMeasurement(100)
        // no .GC() here: it forces a GC.Collect() per sample and changes the timing (see below)
        .Run();
}
```

- The conclusion must come from the shipping backend in an **on-device Player**: IL2CPP, plus Mono if Mono ships (the editor is Mono plus editor overhead — its numbers are directional only). Burst code runs as Burst code under either backend: Windows x64 Mono and IL2CPP Master players both shipped `lib_burst_generated.dll`, reported `BurstCompiler.IsEnabled` true, left a `[BurstDiscard]` marker unset in Burst jobs and ran the same Burst jobs within 3% of each other.
- In CI this doubles as a performance-regression gate (threshold assertions), but Test Runner players are always Development builds (Test Framework 1.8.0 adds `BuildOptions.Development`), so their timings are not shipping timings. For release timings register an `ITestPlayerBuildModifier` that clears `Development`, `ConnectToHost` and `AutoRunPlayer`, keeps `IncludeTestAssemblies` and sets the output path, a `[PostBuildCleanup]` that exits the Editor and a player-side `[assembly: TestRunCallback]` that writes `result.ToXml(true)` and calls `Application.Quit`; or build a non-development player from an Editor script that runs its own suite. The modifier route ran every test kind (`[UnityTest]` and `Measure.Method` included) in non-development Windows x64 Mono and IL2CPP Master players and saved the NUnit XML in 3 of 3 runs each (IL2CPP Release not built).
- Check allocations in a separate test with `Is.Not.AllocatingGCMemory()` in the Editor or a Development player: in those non-development players it passed an allocating canary (a Development control failed it). `.GC()` counts allocation calls on the current thread, not bytes, integer-divided by the call count (amortized allocations can read 0), and forces a blocking `GC.Collect()` before each timed region, so timings with and without it are not comparable.
- For a quick manual check without the package dependency, wrap the old and new implementations in a `ProfilerMarker`, run each tens of thousands of times, and compare in the Profiler — less precise than the above, use it only for rough screening.
- When benchmarking Burst code, set `CompileSynchronously = true`, otherwise the first round measures the unoptimized version.
