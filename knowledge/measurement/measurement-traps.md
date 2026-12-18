## 3. Common measurement traps

| Trap | Symptom | Avoidance |
|------|------|------|
| Measuring in the Debug configuration | Every conclusion is void: optimization is off (bounds checks are not the difference, they stay on in Release too) | Release; on IL2CPP the C++ Compiler Configuration you ship (Master adds link-time optimization and builds much slower than Release; use it to ship when that build time is acceptable) |
| No warm-up | The first iteration pays one-time costs on every backend (first-call JIT on Mono, metadata initialization on IL2CPP, background Burst compilation in Editor runs, cold caches, lazy static initialization), unfairly blaming the new implementation | Frameworks have warm-up built in; when measuring by hand, run it empty first |
| Dead code elimination | Absurdly fast (nanosecond scale) | Consume the return value |
| Constant folding | The input is a compile-time constant and the whole thing is precomputed | Take the input from a field or parameter, not a literal |
| Measuring at a scale that doesn't match production | Wins on small data and loses on large (or vice versa) | Cover the real scale with `[Params]` |
| Concluding from a single run | Dominated by scheduler and downclocking noise; back-to-back samples share machine state (one Editor case shifted up to 2x between rounds of one launch while each round's spread stayed tight) | Interleave A and B, use the round or process launch as the sample unit and compare per-round medians; record CPU, power plan and (mobile) thermal state; on a laptop, plug it in and use the high-performance power plan |
| Wins in the microbenchmark, imperceptible in the real scene | That function isn't on the hot path at all | Go back to the profiler: confirm its share first, then optimize |
| Burst silently off | In the Editor, Burst jobs and direct calls run as Mono code without error while Enable Compilation is off, a per-user preference shared by all projects | Assert `BurstCompiler.IsEnabled` and run a `[BurstDiscard]` marker (it runs only as managed code) before timing |
| Mixed `[MethodImpl(NoOptimization)]` | Burst compiles a marked method unoptimized, Mono only stops inlining it | Never compare marked with unmarked methods; keep results in a sink (a field read after timing) instead |
| Wall-clock timers | `DateTime.UtcNow`/`Now`, `Environment.TickCount` and `Thread.Sleep` are no timers: on Windows `UtcNow` steps with the timer period (15.625 ms by default), `TickCount` 15-16 ms, `Sleep(1)` took 3-30 ms | Time with `Stopwatch.GetTimestamp` |
| Code placement | A few-percent change after an unrelated edit: loop-head alignment differs (Burst x64 16 bytes, Mono x64 8, ARM64 none, IL2CPP MSVC only some loops), and on Skylake-family Intel the unmitigated JCC erratum hits about 7-10% of jumps in Burst and IL2CPP code | Confirm across several builds or on an unaffected CPU (Ice Lake or later Intel, AMD Zen) |
