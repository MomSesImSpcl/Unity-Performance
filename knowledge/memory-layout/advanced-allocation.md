## 5. Advanced allocation strategy (on top of [pooling](../gc-allocation/pooling.md))

- **Tiered buffer strategy**: ≤512 B uses `stackalloc`; medium uses `ArrayPool<T>.Shared` rent/return (on Mono it re-allocates after every GC, on IL2CPP a 64 KB `byte[]` after some, so per-frame buffers stay resident); very large and long-lived uses a one-time pre-allocation plus reuse. Write it as a single utility method so the team doesn't decide anew each time.
- **Hold structs directly in collections**: `List<StructItem>` beats `List<ClassItem>` (contiguous memory, no object headers). Note that `list[i].Field = x` won't compile (the indexer returns a copy) — use `CollectionsMarshal.AsSpan(list)[i].Field = x` (.NET 5+) or an array.
- **The "reset" trap of object reuse**: a pooled object whose reference fields aren't cleared leaves the old references pinned by the pool — a managed leak. The pool's Release path must clear reference fields explicitly.
- **String deduplication**: with masses of duplicate strings in configuration and protocol data, build a manual dedup table at load time (normalize through a `Dictionary<string,string>`) — this often saves tens of megabytes. Use `string.Intern` with care (it's process-wide and never collected).

## 6. Verification methods

- **Layout**: assert `Unsafe.SizeOf<T>()` in a unit test so a later contributor adding a field can't silently break it.
- **Cache behavior**: BenchmarkDotNet's `[HardwareCounters(CacheMisses)]` (Windows, requires administrator); on the Unity side, corroborate by scaling (if 4× the data takes more than 4× the time, you've fallen out of cache).
- **GC behavior**: `dotnet-counters` / assert zero allocation from the before-and-after delta of `GC.GetAllocatedBytesForCurrentThread()` (this can go into a unit test: run the hot function, assert the allocation delta == 0).
