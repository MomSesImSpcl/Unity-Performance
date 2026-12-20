# Benchmarking methodology: no numbers, no optimization

Measure micro-optimizations instead of trusting intuition or a hand-rolled stopwatch: JIT tiering (CoreCLR's; Unity's Mono compiles each method once at first call, IL2CPP and Burst have no tiers), warm-up and dead code elimination can skew a manual timing, while a harness manages warm-up, iterations and statistics. This file covers BenchmarkDotNet, the standard way to measure on CoreCLR; its results do not transfer to Unity's backends, and of Unity's backends it reaches only Mono (below).

## 1. On the .NET side: BenchmarkDotNet (the standard for CoreCLR)

A CoreCLR, .NET Framework or stock Mono result is not Unity evidence. Where it runs in Unity (BenchmarkDotNet 0.15.8 unless named, Unity 6000.6.11f1, Windows x64):

- **Unity's Mono, standalone** (no engine, non-incremental Boehm): out of process from a .NET Framework host with a custom Mono path and `MonoBclPath` set to Unity's `unityjit` class library, or in process inside the hosted runtime; 0.16 previews also run with the host itself on Unity's Mono.
- **Mono player**: possible, not advised over a Unity harness. `InProcessNoEmitToolchain` ran in a Mono release player (Minimal stripping) with the full `netstandard2.0` NuGet closure (21 plugin DLLs) reached only through reflection, plus Unity's Mono 4.5 `CustomMarshalers.dll` kept by `link.xml` (UnityLinker IL1005 otherwise); it took 19.5-27.5 s per benchmark and matched a Unity harness within 1% on one 0.75 µs kernel (i7-5930K); set `DontEnforcePowerPlan()` (see the sample).
- **Not IL2CPP or Burst**: an IL2CPP Master player builds but runs no iteration: `Console.CancelKeyPress` throws first, and past it the in-process executor reads `Process.PriorityClass`, which IL2CPP does not support, before any setting can skip it; 0.16.0-preview.2 reads it first too (read from its IL, not built). The Editor was not tested. Use a [Unity harness](unity-performance-testing.md).

```csharp
using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

[MemoryDiagnoser]                 // opt-in: Allocated column, managed bytes per operation; reads 0 on standalone Unity Mono
[DisassemblyDiagnoser]            // optional: RyuJIT code of CoreCLR/.NET Framework jobs; never IL2CPP or Burst code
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
// The default job switches the whole machine's Windows power plan to High performance for the run;
// add DontEnforcePowerPlan() to the job to keep the plan in use, and record the plan with the results.
```

Discipline for reading the results (columns, sinks, versions, disassembly): [reading BenchmarkDotNet results](benchmarkdotnet-results.md).
