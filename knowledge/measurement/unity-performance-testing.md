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
        .GC()                     // record GC allocation per iteration
        .Run();
}
```

- The conclusion must come from an **IL2CPP on-device Player** (the editor is Mono plus editor overhead — its numbers are directional only). In CI this doubles as a performance-regression gate (threshold assertions).
- For a quick manual check without the package dependency, wrap the old and new implementations in a `ProfilerMarker`, run each tens of thousands of times, and compare in the Profiler — less precise than the above, use it only for rough screening.
- When benchmarking Burst code, set `CompileSynchronously = true`, otherwise the first round measures the unoptimized version.
