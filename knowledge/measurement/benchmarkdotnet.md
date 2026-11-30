# Benchmarking methodology: no numbers, no optimization

Intuition about micro-optimization is wrong at an extremely high rate: tiered JIT compilation, dead code elimination, out-of-order execution, and cache warm-up all lead a hand-rolled stopwatch to completely wrong conclusions. This file specifies the only trustworthy way to measure.

## 1. On the .NET side: BenchmarkDotNet (the single standard)

```csharp
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

[MemoryDiagnoser]                 // always on: emits the Allocated column (bytes per call)
[DisassemblyDiagnoser]            // optional: emits the JIT's assembly, to verify inlining/vectorization really happened
public class ParseBench
{
    private string _input = "12345,67890,11111";

    [Benchmark(Baseline = true)]  // baseline: the old implementation being replaced
    public int Split() { var parts = _input.Split(','); int s = 0; foreach (var p in parts) s += int.Parse(p); return s; }

    [Benchmark]                   // candidate: the new implementation
    public int SpanParse()
    {
        int s = 0; ReadOnlySpan<char> rest = _input;
        while (true) {
            int c = rest.IndexOf(',');
            s += int.Parse(c < 0 ? rest : rest[..c]);
            if (c < 0) return s;
            rest = rest[(c + 1)..];
        }
    }
}
// Run in the Release configuration: BenchmarkRunner.Run<ParseBench>();
```

Discipline for reading the results:

- Read **Mean + Ratio (relative to baseline) + Allocated**; ignore single absolute values. If the error column (StdDev) exceeds the difference itself, the conclusion is invalid.
- **The return value must be consumed** (returned or passed to `Consume`), otherwise dead code elimination deletes the code under test entirely and you measure a "0.0001 ns" myth.
- Parameterize with `[Params(10, 1000, 100000)]`: many optimizations hold only within a size range (stackalloc wins on small buffers and loses on large ones, for instance).
- With DisassemblyDiagnoser installed, verify the key assumptions: did it inline (the `callq` disappears), did it vectorize (`vmovups` / `vpaddd` and friends appear), were bounds checks eliminated (no `cmp` + `jae` pairs)?
