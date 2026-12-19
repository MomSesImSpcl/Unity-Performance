## 3. Common measurement traps

| Trap | Symptom | Avoidance |
|------|------|------|
| Measuring in the Debug configuration | Every conclusion is void: optimization is off (bounds checks are not the difference, they stay on in Release too) | Release; on IL2CPP the C++ Compiler Configuration you ship (Master adds link-time optimization and builds much slower than Release; use it to ship when that build time is acceptable) |
| No warm-up | The first iteration pays one-time costs on every backend (first-call JIT on Mono, metadata initialization on IL2CPP, background Burst compilation in Editor runs, cold caches, lazy static initialization), unfairly blaming the new implementation | Frameworks have warm-up built in; when measuring by hand, run it empty first |
| Dead code elimination | Absurdly fast (nanosecond scale): an unused loop was deleted whole by Burst, down to its bounds-check loop by IL2CPP Master, and not at all by Mono's JIT | Consume the return value. On IL2CPP Master that is not enough: a pure computation whose result was stored to a field between two timestamp reads moved in front of the start read, so keep the timed code behind a `[MethodImpl(NoInlining)]` call or a delegate (as `Measure.Method` does), or read its input from a mutable field after the start stamp |
| Constant folding | The input is a compile-time constant and the whole thing is precomputed; on IL2CPP Master also a `[MethodImpl(NoInlining)]` pure method whose caller passes a constant (the call was hoisted out of the repetition loop) | Take the input from a mutable (non-readonly) field or vary it per call, not a literal; a parameter is not enough when its caller passes a constant |
| Measuring at a scale that doesn't match production | Wins on small data and loses on large (or vice versa) | Cover the real scale with `[Params]` |
| Concluding from a single run | Dominated by scheduler and downclocking noise; back-to-back samples share machine state (one Editor case shifted up to 2x between rounds of one launch while each round's spread stayed tight) | Interleave A and B, use the round or process launch as the sample unit and compare per-round medians; record CPU, power plan and (mobile) thermal state; on a laptop, plug it in and use the high-performance power plan |
| Wins in the microbenchmark, imperceptible in the real scene | That function isn't on the hot path at all | Go back to the profiler: confirm its share first, then optimize |

The per-backend behaviour in the dead-code and constant-folding rows was seen in Windows x64 Mono and IL2CPP Master players with Burst jobs (IL2CPP built by MSVC with link-time code generation); IL2CPP Release was not checked.

More traps (Burst off, `NoOptimization`, timers, code placement, allocation timing): [more measurement traps](measurement-traps-more.md).
