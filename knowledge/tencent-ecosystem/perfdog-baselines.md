## §2 Acceptance baselines and usage discipline

**Example baseline (a mid-to-heavy 30 FPS mobile game — calibrate it to your genre and device tiers at project kickoff and freeze it into a table; don't use this one as-is):**

| Metric | Low-end (e.g. the Snapdragon 680 tier) | Mid-to-high-end |
|------|----------------------|--------|
| Avg(FPS) | ≥ 27 | ≥ 29 (30 FPS target) |
| BigJank (/10 min) | ≤ 5 | ≤ 2 |
| PSS peak | ≤ 1.2 GB (on a 4 GB device) | ≤ 1.8 GB |
| Battery temperature | ≤ 42 °C at 30 minutes | Same |
| First-screen / enter-combat load | ≤ 25 s / ≤ 8 s | ≤ 15 s / ≤ 5 s |

Discipline:

1. **Capture with a fixed script**: same device, same scene route, same duration (≥10 min, including the thermal ramp), otherwise cross-version comparison is meaningless.
2. **Low-end devices have veto power**: the acceptance matrix must include the low-end tier that a large share of your users are on; high-end numbers don't represent the population.
3. **Run it every version and store the trend**: export and archive PerfDog data, and compare across versions to find regressions. Where possible, wire PerfDog Service/API into CI and turn the baseline assertions into a release gate (the same idea as the benchmark guardrails in [performance regression guardrails](../measurement/perf-regression-guardrails.md)).
4. **A symptom → attribution table:**

| PerfDog symptom | Likely cause | Where to attribute it |
|--------------|-----------|---------------|
| Periodic Jank at regular intervals | GC.Collect | [GC allocation sources](../gc-allocation/INDEX.md) (zeroing allocation) |
| BigJank on entering a scene or opening a view | Synchronous loading / an Instantiate spike / shader compilation | [startup and scene transitions](../rendering-engine/startup-scene-transitions.md) (async loading, InstantiateAsync, warm-up) |
| High CPU App + low frame rate | A logic hotspot | The [diagnosis tree](../measurement/diagnosis-tree.md) |
| High GPU usage + low FPS | A rendering bottleneck | [DrawCalls and batching](../rendering-engine/drawcalls-batching.md), [GPU load](../rendering-engine/gpu-load.md) |
| PSS climbing steadily without dropping back | An asset or managed leak | The Memory Profiler two-snapshot method in [memory leak localization](../measurement/memory-leak-snapshots.md) |
| Fine for the first ten minutes, then frame drops with high temperature | Thermal throttling | [quality tiers and adaptation](../rendering-engine/quality-tiers.md) / Adaptive Performance |

WeTest's deep performance analysis (derived from the UPA capability built with Unity) can give you function-level timings, GC allocation attribution, asset redundancy (duplicate textures and meshes), and overdraw on cloud devices — effectively a "Profiler in the cloud." Use it for device-specific problems you can't reproduce locally. **The specific optimization criteria and cases published officially by UPA/Bugly have been compiled into [Tencent ecosystem](INDEX.md)** (the memory three-way split, the CPU attribution four-way split, the 200 ms stutter criterion, and the five OOM dimensions); read deep reports according to that handbook.
