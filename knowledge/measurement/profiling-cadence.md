## Profiling cadence and automated capture

### When to profile

- **Before** a major change (baseline), **during** development (catch regressions), **after** (prove the effect).
- **Prototype**: prove the design's scale on the target platform (e.g. if the design calls for 10,000 enemies on screen, profile a prototype that shows it). If it fails, change the design.
- **Early**: baseline per hardware tier on a selection of target devices; rough memory figure from the Memory Profiler to check scope against device limits.
- **End of sprint**: run a fixed suite on the release candidate (CPU, GPU, memory, rendering, physics), record results in a standard format (database or sheet), and diff against the last RC with the Profile Analyzer and Memory Profiler snapshot comparison.

### Automated capture

- Capture from the command line: `Player.exe -profiler-enable -profiler-log-file profile1.raw -profiler-capture-frame-count 2000`; or switch to a new log file every 300–2000 frames or at checkpoints of an automated playthrough.
- Convert `.raw` to CSV with a batch-mode Editor script that loads it with `ProfilerDriver.LoadProfile` and reads frames through `RawFrameDataView` or `HierarchyFrameDataView`, then push to a dashboard (e.g. Grafana) per nightly, weekly or sprint build. Not UTJ ProfilerReader (commit 5d073dd): on 6000.6 captures it exits 0 with no warning but writes wrong CSVs (frame times, sample nesting, no script samples).
- Record memory counters in the player with `ProfilerRecorder` (e.g. Total Reserved Memory, System Used Memory) and send them to CI; chart footprint per device, sprint and release.
- Assertions and thresholds in CI: [Unity Performance Testing package](unity-performance-testing.md), [regression guardrails](perf-regression-guardrails.md), [Project Auditor](project-auditor.md).
