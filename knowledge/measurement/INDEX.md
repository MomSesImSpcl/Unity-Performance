# Measurement and diagnosis

Acceptance targets, iron rules, diagnosis tree, profiling, benchmarking. Open only the topics that match the task.

- [Performance acceptance criteria](perf-acceptance-criteria.md): frame budget, zero GC, algorithmic order, on-device pass
- [Five iron rules](five-iron-rules.md): measure first, on device, no show-off changes or new debt, verify config
- [Diagnosis tree](diagnosis-tree.md): symptom (low FPS, spikes, memory) to bound subsystem
- [Profiling tool matrix](profiling-tools.md): which tool per question
- [Native profilers](native-profilers.md): free tools, counters by OS and CPU vendor, symbols per backend, Mono JIT frames
- [Standard data capture procedure](capture-procedure.md): on-device Development Build steps
- [CPU-bound vs GPU-bound](cpu-vs-gpu-bound.md): the first split
- [Permanent instrumentation: ProfilerMarker](profiler-marker.md): marking your code, costs, recorders
- [Timestamp timing](profiler-timestamp.md): release players and jobs
- [Memory leak localization](memory-leak-snapshots.md): two Memory Profiler snapshots
- [Frame budgets and acceptance definition](frame-budgets.md): per device
- [BenchmarkDotNet](benchmarkdotnet.md): .NET benchmarking standard
- [BenchmarkDotNet results](benchmarkdotnet-results.md): columns, versions, disassembly
- [Unity Performance Testing package](unity-performance-testing.md): measuring in Unity, ProfilerMarker
- [Allocation checks in tests](test-allocation-checks.md): `Is.Not.AllocatingGCMemory`, `.GC()` limits
- [Release test players](release-test-players.md): Test Framework build modifier, deferred exit
- [Common measurement traps](measurement-traps.md): Debug builds, warm-up, dead code, constant folding, scale, single runs
- [More measurement traps](measurement-traps-more.md): Burst off, `NoOptimization`, timers, code placement, allocation timing
- [GC measurement traps](measurement-traps-gc.md): Editor GC, heap counters, incremental collection counts
- [Performance regression guardrails](perf-regression-guardrails.md): repeatable CI benchmarks, median interval comparison, numeric-equivalence tests, hotspot header comments
- [Deep profiling](deep-profiling.md): when to use, cheaper options, build flag, command line, ring buffer size
- [Profiler practice](profiler-practice.md): healthy capture signs, sampling vs instrumentation, Standalone Profiler
- [Profile Analyzer](profile-analyzer.md): median vs longest frame, depth filter, versions
- [Memory budgets](memory-budgets.md): per-platform and per-team, Memory Profiler caveats
- [Profiling cadence](profiling-cadence.md): prototype to end-of-sprint checkpoints, automated CI capture
- [Project Auditor](project-auditor.md): static allocation and settings checks, CI gate, Domain Reload, shader variants
- [FrameTimingManager](frame-timing-manager.md): delay, release builds, counters, platform gaps
- [Rendering and GPU profiling tools](rendering-profiler-gpu-tools.md): counters, GPU module, RenderDoc
