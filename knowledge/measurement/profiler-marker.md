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
- `ProfilerUnsafeUtility.Timestamp` also times release players, on the main thread, in managed jobs and inside Burst jobs: in Windows x64 Mono and IL2CPP Master players it returned real 100 ns ticks, agreed with `Stopwatch` within 0.1% from 1 ms up and was the cheaper read (20.7 against 30.8 ns on Mono, 17.0 against 20.7 ns on IL2CPP Master, one machine; IL2CPP Release not timed). Convert it with `TimestampToNanosecondsConversionRatio`, and never subtract a `Timestamp` value from a `Stopwatch` value: IL2CPP's `Stopwatch` reads the same clock, but Mono's counts from process start and `Timestamp` from boot. To time a job across frames, store it at `Schedule` and read it when `IsCompleted` turns true: for Burst jobs of 4-45 ms that measured 1.001-1.006 times the in-job time, adding a 14-29 µs start delay and a 10-17 µs poll delay (one batch-mode frame), so use it for jobs of milliseconds, not microseconds.
