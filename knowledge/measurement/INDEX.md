# Measurement and diagnosis

Acceptance targets, iron rules, diagnosis tree, profiling, benchmarking. Open only the topics that match the task.

- [Performance acceptance criteria](perf-acceptance-criteria.md): frame budget, zero GC, algorithmic order, passes on device
- [Five iron rules](five-iron-rules.md): measure first, on device, no show-off changes, no new debt, verify config
- [Diagnosis tree](diagnosis-tree.md): from symptom (low FPS, spikes, memory) to the bound subsystem
- [Profiling tool matrix](profiling-tools.md): which tool for which question
- [Native profilers](native-profilers.md): free counter tools, counters by OS and CPU vendor, symbols per backend, Mono JIT frames
- [Standard data capture procedure](capture-procedure.md): on-device Development Build capture steps
- [CPU-bound vs GPU-bound](cpu-vs-gpu-bound.md): the first split
- [Permanent instrumentation: ProfilerMarker](profiler-marker.md): marking your own code
- [Memory leak localization](memory-leak-snapshots.md): Memory Profiler two-snapshot method
- [Frame budgets and acceptance definition](frame-budgets.md): per target device
- [BenchmarkDotNet](benchmarkdotnet.md): .NET-side benchmarking standard
- [BenchmarkDotNet results](benchmarkdotnet-results.md): columns, versions, disassembly
- [Unity Performance Testing package](unity-performance-testing.md): measuring in Unity with ProfilerMarker
- [Common measurement traps](measurement-traps.md): Debug builds, warm-up, dead code, constant folding, scale, single runs
- [More measurement traps](measurement-traps-more.md): Burst off, `NoOptimization`, timers, code placement, allocation timing
- [Performance regression guardrails](perf-regression-guardrails.md): repeatable benchmarks in CI, hotspot header comments
- [Deep profiling](deep-profiling.md): when to use it, cheaper alternatives, build flag, command line, ring buffer size
- [Profiler practice](profiler-practice.md): healthy capture signs, sampling vs instrumentation, Standalone Profiler, Profile Analyzer techniques
- [Memory budgets](memory-budgets.md): per-platform and per-team budgets, Memory Profiler caveats
- [Profiling cadence](profiling-cadence.md): prototype to end-of-sprint checkpoints, automated capture into CI
- [Project Auditor](project-auditor.md): static allocation and settings checks, CI gate, Domain Reload, shader variants
- [FrameTimingManager](frame-timing-manager.md): delay, release builds, counters, platform gaps
- [Rendering and GPU profiling tools](rendering-profiler-gpu-tools.md): counters, GPU module, RenderDoc
