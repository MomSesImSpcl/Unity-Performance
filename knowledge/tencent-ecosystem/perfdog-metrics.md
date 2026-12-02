# On-device acceptance and live-ops remediation: WeTest (PerfDog) + Bugly/CrashSight

The Profiler during development can only prove "there's no problem on my machine." A complete performance system has three layers:

```
Development: Unity Profiler / Memory Profiler                        → attribute to functions and assets (see [profiling tool matrix](../measurement/profiling-tools.md))
Acceptance:  PerfDog on-device baselines + a cloud low-end device matrix → quantified pass/fail (§1 below, [PerfDog acceptance baselines](perfdog-baselines.md))
Production:  Bugly/CrashSight crash · ANR · OOM + the PerfSight performance dashboard → real users' problems flowing back ([Bugly / CrashSight integration](bugly-integration.md), [field remediation loop](field-remediation-loop.md))
```

The three layers feed each other: PerfDog surfaces a symptom → go back to the Profiler to attribute it; a top production stack → reproduce on a cloud device → attribute → fix → re-measure on PerfDog. **Optimizing only at the first layer is self-congratulation.**

## §1 PerfDog metric definitions (the shared language you must agree on before reading a report)

| Metric | Precise definition (official) | How to use it |
|------|-------------------|--------|
| FrameTime | The interval between two displayed frames | The waveform matters more than the mean: a 33 ms mean with a sawtooth shape still *feels* stuttery |
| **Jank** | A single frame that is both >2× the average of the previous three frames **and** >83.33 ms (two film frames, 1000/24×2) | A count of perceptible small hitches; reports give it as occurrences per 10 minutes |
| **BigJank** | Same, but >125 ms (three film frames) | Perceptibly severe stutter — this is the one to watch during acceptance |
| Stutter rate | The cumulative Jank duration as a share of total duration | For comparing across versions and devices |
| Avg(FPS) / Var(FPS) / Drop(FPS) | Mean / variance / dropped-frame count | High variance = unstable, which hurts the feel more than a low mean |
| CPU Usage (App/Total) | Non-normalized utilization; **Normalized** is normalized against the current clock | On phones that throttle heavily you must read Normalized, otherwise "CPU isn't high yet it stutters" gets misjudged |
| Memory (Android) | The **PSS** measure, consistent with the Java API and meminfo | Not the same thing as the Unity Profiler's managed heap: PSS = managed + native + graphics driver + .so. OOM is judged on this |
| Memory (iOS) | Footprint / Real Memory | iOS Jetsam kills processes by Footprint |
| Battery temperature / current | Heat and power draw | The temperature ramp determines the throttled frame drops thirty minutes in (thermal throttling — see [frame budgets and acceptance definition](../measurement/frame-budgets.md)) |
