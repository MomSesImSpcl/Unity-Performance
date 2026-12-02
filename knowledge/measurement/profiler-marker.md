## Permanent instrumentation: ProfilerMarker

Mark the hotspots in your own systems — it costs nothing (automatically stripped in Release) and makes the Profiler show business names instead of one lump of `Update()`:

```csharp
using Unity.Profiling;

static readonly ProfilerMarker s_SimMarker = new("Game.BattleSim");

void Update()
{
    using (s_SimMarker.Auto())
    {
        // code under measurement
    }
}
```

Paired with `ProfilerRecorder` you can read metrics at runtime (frame time, GC, DrawCalls) for performance water-level monitoring and automated performance test assertions.

- In Development builds each marker costs about 10 ns (platform-dependent): cheap enough for hotspots, but markers in very hot, very frequent calls add up, and code with many marked calls looks costlier than it is.
- Markers are the way to see a real allocation cost (GC.Alloc sample times are artificial) and to go deeper where [deep profiling](deep-profiling.md) is too slow; adding one and rebuilding is often faster than reaching the scene with deep profiling on.
