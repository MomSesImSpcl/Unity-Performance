# Measurement and diagnosis

Acceptance targets, iron rules, diagnosis tree, profiling, benchmarking. Open only the topics that match the task.

- [Performance acceptance criteria](perf-acceptance-criteria.md): frame budget, zero GC, algorithmic order, passes on device
- [Five iron rules](five-iron-rules.md): measure first, on device, no show-off changes, no new debt, verify config
- [Diagnosis tree](diagnosis-tree.md): from symptom (low FPS, spikes, memory) to the bound subsystem
- [Profiling tool matrix](profiling-tools.md): which tool for which question
- [Standard data capture procedure](capture-procedure.md): on-device Development Build capture steps
- [CPU-bound vs GPU-bound](cpu-vs-gpu-bound.md): the first split
- [Permanent instrumentation: ProfilerMarker](profiler-marker.md): marking your own code
- [Memory leak localization](memory-leak-snapshots.md): Memory Profiler two-snapshot method
- [Frame budgets and acceptance definition](frame-budgets.md): per target device
- [BenchmarkDotNet](benchmarkdotnet.md): .NET-side benchmarking standard
- [Unity Performance Testing package](unity-performance-testing.md): measuring in Unity with ProfilerMarker
- [Common measurement traps](measurement-traps.md): Debug builds, warm-up, dead code, constant folding, scale, single runs
- [Performance regression guardrails](perf-regression-guardrails.md): repeatable benchmarks in CI, hotspot header comments
