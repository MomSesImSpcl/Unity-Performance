## Permanent instrumentation: ProfilerMarker

Mark hotspots in your own systems so the Profiler shows business names instead of one lump of `Update()`, at a cost that depends on the build (below):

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

Paired with `ProfilerRecorder` you can read metrics at runtime (frame time, GC, DrawCalls) for water-level monitoring and automated performance tests.

- In Development players each marker pair costs, idle, 19-30 ns on Mono (`Auto()` 22-26, `Profiler.BeginSample(string)` 38-45) and about 13 ns on IL2CPP (`BeginSample` 24); about 72-81 ns (Mono) and 65 ns (IL2CPP) with a `ProfilerRecorder` attached; about 50-200 ns while recording (Windows x64, 6000.6.11f1, i7-5930K). Mark blocks of several microseconds to keep marker cost under a few percent, and compare within one run: markers in hot, frequent calls add up and make marked code look costlier.
- Release players with the Release managed code variant drop `Begin`/`End` (0 ns), but the `using (...Auto())` form above still costs about 4 ns (Mono) and 3 ns (IL2CPP Master) per pair. With the Instrumented variant a release player records nothing (no Profiler connection), yet pays 12.6 ns (Mono) and 5.2 ns (IL2CPP Master) per plain pair (same machine).
- Metadata markers built on `ProfilerUnsafeUtility` (`CreateMarker` with a metadata count, `SetMarkerMetadata`, `BeginSampleWithMetadata`) cost per pair in idle Development players (Release variant) 25.2 and 43.8 ns on Mono, 15.5 and 14.8 ns on IL2CPP Master for one and three values (plain 19.6 and 12.6); while recording, one value adds 17-19 ns and three values 26 (IL2CPP Master) to 62 ns (Mono), with the player pinned to three cores; captures carry the value. Release-variant release players cost 0-0.3 ns with the bodies under `#if ENABLE_PROFILER`; Instrumented ones pay 18-36 ns (Mono) and 7-9 ns (IL2CPP Master) for nothing. Check `CreateMarker`'s result for zero before `SetMarkerMetadata`: non-development players return zero, and `SetMarkerMetadata` on it crashed Instrumented Mono and IL2CPP Master players at scene load. Profiling Core 1.0.3's `ProfilerMarker<T…>` and `ProfilerCounter<T>` constructors skip that check (guard with `#if DEVELOPMENT_BUILD || UNITY_EDITOR`); its markers cost the same in Development players.
- Markers are the way to see a real allocation cost (GC.Alloc sample times are artificial) and to go deeper where [deep profiling](deep-profiling.md) is too slow; adding one and rebuilding often beats reaching the scene with deep profiling on.
- `ProfilerUnsafeUtility.Timestamp` also times release players, on the main thread and in managed and Burst jobs: in Windows x64 Mono and IL2CPP Master players it returned real 100 ns ticks, agreed with `Stopwatch` within 0.1% from 1 ms up and was the cheaper read (20.7 against 30.8 ns on Mono, 17.0 against 20.7 ns on IL2CPP Master, one machine; IL2CPP Release not timed). Convert it with `TimestampToNanosecondsConversionRatio`, and never subtract a `Timestamp` from a `Stopwatch` value: IL2CPP's `Stopwatch` reads the same clock, but Mono's counts from process start and `Timestamp` from boot. To time a job over frames, store it at `Schedule`, read it when `IsCompleted` turns true: for Burst jobs of 4-45 ms that measured 1.001-1.006 times the in-job time, adding 14-29 µs start and 10-17 µs poll delays (one batch-mode frame), so use it for jobs of milliseconds, not microseconds.
