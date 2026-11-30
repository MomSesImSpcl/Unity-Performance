## 3. Common measurement traps

| Trap | Symptom | Avoidance |
|------|------|------|
| Measuring in the Debug configuration | Every conclusion is void (no optimization, all bounds checks on) | Release / IL2CPP Master |
| No warm-up | The first iteration includes JIT and a cold cache, unfairly blaming the new implementation | Frameworks have warm-up built in; when measuring by hand, run it empty first |
| Dead code elimination | Absurdly fast (nanosecond scale) | Consume the return value |
| Constant folding | The input is a compile-time constant and the whole thing is precomputed | Take the input from a field or parameter, not a literal |
| Measuring at a scale that doesn't match production | Wins on small data and loses on large (or vice versa) | Cover the real scale with `[Params]` |
| Concluding from a single run | Dominated by scheduler and downclocking noise | Take statistics over many runs; on a laptop, plug it in and use the high-performance power plan |
| Wins in the microbenchmark, imperceptible in the real scene | That function isn't on the hot path at all | Go back to the profiler: confirm its share first, then optimize |
