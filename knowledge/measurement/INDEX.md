# Measurement and diagnosis

Acceptance targets, iron rules, diagnosis tree, profiling, benchmarking. Open only the topics that match the task.

- [Acceptance criteria](perf-acceptance-criteria.md): frame budget, zero GC, algorithmic order, on-device pass
- [Five iron rules](five-iron-rules.md): measure first, on device, no show-off or new debt, verify config
- [Diagnosis tree](diagnosis-tree.md): symptom to bound subsystem
- [Profiling tool matrix](profiling-tools.md): which tool per question
- [Profiler modules](profiler-modules.md): Web Requests, Asset Loading, UI Toolkit, 2D, script markers
- [Native profilers](native-profilers.md): free tools, counters, symbols per backend, Mono JIT frames
- [Capture procedure](capture-procedure.md): on-device Development Build steps
- [CPU-bound vs GPU-bound](cpu-vs-gpu-bound.md): the first split
- [ProfilerMarker](profiler-marker.md): marking code, costs, recorders
- [Timestamp timing](profiler-timestamp.md): release players and jobs
- [Memory leak localization](memory-leak-snapshots.md): two snapshots, Roots & Impact, automated captures
- [Frame budgets](frame-budgets.md): per-device acceptance
- [BenchmarkDotNet](benchmarkdotnet.md): .NET benchmarking standard
- [BenchmarkDotNet results](benchmarkdotnet-results.md): columns, versions, disassembly
- [Performance Testing package](unity-performance-testing.md): measuring in Unity, ProfilerMarker
- [Allocation checks in tests](test-allocation-checks.md): `Is.Not.AllocatingGCMemory`, `.GC()` limits
- [Release test players](release-test-players.md): build modifier, deferred exit, profiler attach
- [Measurement traps](measurement-traps.md): Debug builds, warm-up, dead code, folding, scale, single runs
- [More measurement traps](measurement-traps-more.md): Burst off, `NoOptimization`, timers, code placement, allocation timing
- [GC measurement traps](measurement-traps-gc.md): Editor GC, heap counters, incremental counts
- [Regression guardrails](perf-regression-guardrails.md): CI benchmarks, median intervals, equivalence tests, hotspot comments
- [Deep profiling](deep-profiling.md): when, cheaper options, build flag, command line, buffer size
- [Profiler practice](profiler-practice.md): healthy captures, job timeline, profiler overhead, Standalone Profiler
- [Profile Analyzer](profile-analyzer.md): median vs longest frame, depth filter, versions
- [Memory budgets](memory-budgets.md): per platform and team, snapshot caveats, native allocators
- [Profiling cadence](profiling-cadence.md): prototype to sprint-end checkpoints, CI capture
- [Project Auditor](project-auditor.md): allocation checks, hot paths, CI gate, rules to distrust
- [Project Auditor analyses](project-auditor-analyses.md): settings, code reload, upgrade, CoreCLR, shader variants
- [FrameTimingManager](frame-timing-manager.md): delay, release builds, counters, platform gaps
- [Rendering and GPU tools](rendering-profiler-gpu-tools.md): counters, GPU module, RenderDoc
- [Rendering debug tools](rendering-debug-tools.md): Stats overlay, Rendering Debugger, GRD analysis
