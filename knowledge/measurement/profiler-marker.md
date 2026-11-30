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
