## 6. Verification methods

Verification for [advanced allocation strategy](advanced-allocation.md) and [struct layout](struct-layout.md).

- **Layout**: assert `Unsafe.SizeOf<T>()` in a unit test so a later contributor adding a field can't silently break it.
- **Cache behavior**: BenchmarkDotNet's `[HardwareCounters(CacheMisses)]` (Windows, requires administrator, out of process only in 0.15.8, so not on the in-process Mono-player route; not tried with a Mono job, whose JIT frames it would not symbolize) measures CoreCLR, not IL2CPP or Burst; on the Unity side, scaling is only a hint (4× the data taking more than 4× the time can also come from TLB reach, branches or the algorithm), so a cache-miss claim needs profiling evidence.
- **GC behavior**: assert zero allocation in a unit test with the Test Framework's `Is.Not.AllocatingGCMemory()`, the Performance Testing package's GC sample group, or a `ProfilerRecorder` on the "GC.Alloc" marker; count collections with `ProfilerRecorder` on the built-in counters, the Unity Profiler or `GC.CollectionCount(0)`. `GC.GetAllocatedBytesForCurrentThread()` always returns 0 on Unity's Mono and IL2CPP, so a zero-delta test passes for every input, and `dotnet-counters` (the .NET diagnostics stack) does not work with Unity's players or the Editor.
