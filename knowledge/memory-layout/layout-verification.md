## 6. Verification methods

Verification for [advanced allocation strategy](advanced-allocation.md) and [struct layout](struct-layout.md).

- **Layout**: assert `Unsafe.SizeOf<T>()` in a unit test so a later contributor adding a field can't silently break it.
- **Cache behavior**: BenchmarkDotNet's `[HardwareCounters(CacheMisses)]` (Windows, requires administrator); on the Unity side, corroborate by scaling (if 4× the data takes more than 4× the time, you've fallen out of cache).
- **GC behavior**: `dotnet-counters` / assert zero allocation from the before-and-after delta of `GC.GetAllocatedBytesForCurrentThread()` (this can go into a unit test: run the hot function, assert the allocation delta == 0).
