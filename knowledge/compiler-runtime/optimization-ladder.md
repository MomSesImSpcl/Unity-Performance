## The C# extreme-optimization ladder and runtime guardrails

The ladder only answers "which layer to squeeze first." What you use at each layer is up to you; frontier techniques are fair game as long as they clear the evidence and order-of-magnitude checks.

| Layer | Direction | Typical gain | Fallback reference |
|----|------|---------|------|
| L0 Algorithms | Complexity, precomputation, result caching, incremental updates | 10–1000× | group A [anti-patterns A1–A6](../algorithms/antipatterns-a1-a6.md) and [A7–A12](../algorithms/antipatterns-a7-a12.md) |
| L1 Allocation | Zero GC: pooling, Span, stackalloc, struct | Eliminates GC spikes, 2–10× | See csharp-zero-gc for the engineering plan |
| L2 Layout | Cache friendliness: SoA, struct field ordering, sequential access, false-sharing elimination | 2–20× | [memory and data layout](../memory-layout/INDEX.md) |
| L3 Compiler | Inlining, devirtualization, bounds-check elimination, branch elimination, IL2CPP check stripping | 1.2–3× | [compiler and runtime](INDEX.md) |
| L3 Loops | Hoist invariants, one loop per mode, several accumulators, no run-time `%` or `/` per element; hand unrolling only where measured | none to 16× (measured, Mono and IL2CPP) | [loop transforms and division](loop-transforms.md) |
| L4 Vectorization | SIMD (Burst and Unity.Mathematics preferred), parallelism | 4–16× | [Span, SIMD and concurrency](../span-simd-concurrency/INDEX.md) |
| L5 unsafe | Pointers, fixed buffers, bypassing safety checks | 1.1–2× | [unsafe: the last resort (L5)](unsafe.md) |

**Work the layers in order.** Reaching for L4 while L2 is undone (data jumping randomly through memory) is wasted — the CPU is waiting on memory and the vector units idle. Caching and skip-style optimizations need two levels of follow-up: after skipping unchanged frames, can the changed frames themselves be diffed (apply only the delta instead of replaying everything)? And the "no external interference" assumption a cache rests on must either be proven by auditing the full call surface or given an explicit invalidation API as an escape hatch — one of the two is mandatory. For benchmarking method, see [benchmarking methodology](../measurement/benchmarkdotnet.md): BenchmarkDotNet measures CoreCLR and Unity's Mono (standalone or, with workarounds and not advised, in a Mono player), not IL2CPP (0.15.8 measured, 0.16.0-preview.2 by IL read) or Burst, and its MemoryDiagnoser reads 0 on Unity's standalone Mono; measure Unity code with the [Performance Testing package](../measurement/unity-performance-testing.md).
