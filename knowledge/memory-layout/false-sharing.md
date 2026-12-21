## 4. False sharing — the invisible killer of multithreaded performance

When multiple threads write **different variables within the same 64-byte cache line**, the cache coherence protocol moves that line between cores on every write. 64 B is the unit on current Intel cores and the value of `JobsUtility.CacheLineSize` on every platform; Apple ARM64 (iOS, macOS) keeps cores coherent in 128-byte lines, so 64-byte padding can still false-share there, but its L1 data cache fills 64-byte lines, so keep data one thread uses together within one 64-byte line (the other half of a 128-byte line is a second L1 miss; Apple not measured); on x86 a 128-byte stride only hedges against the spatial prefetcher fetching line pairs: use it for hot per-thread slots where measured to matter. The cost depends on the write and the data (Mono and IL2CPP x64, i7-5930K, threads on different physical cores; on hyper-thread siblings no effect): for instance slots in one line `Interlocked.Increment` cost 1.8-3.4x and IL2CPP `Volatile.Write` about 2x, while plain stores and Mono volatile stores barely changed (a plain `counts[i]++` as below 1.1-1.5x in Mono and IL2CPP Release players; Burst keeps that loop's slot in a register and writes it once); for two static fields of one class `Interlocked.Increment` cost 5.1-5.6x and IL2CPP `Volatile.Write` 5.9x (Windows x64 Mono and IL2CPP Master players). So the parallel version ends up slower than the serial one only with atomics or fences: pad slots written with `Interlocked` on any backend or with `Volatile.Write` on IL2CPP.

```csharp
// ✗ Parallel counting: adjacent elements of counts share a cache line and 8 threads trample each other
long[] counts = new long[8];
Parallel.For(0, 8, i => { for (…) counts[i]++; });

// ✓ Isolate each thread onto its own cache line
[StructLayout(LayoutKind.Explicit, Size = 64)]
struct PaddedLong { [FieldOffset(0)] public long Value; }
PaddedLong[] counts = new PaddedLong[8];
// Or: accumulate in a thread-local variable and write back once at the end
// (optimal, and it eliminates the coherence traffic as a bonus)
```

Pad only data that different threads write at high rates (per-thread counters, queue indices, per-worker accumulators); elsewhere padding wastes memory and cache, and per-thread accumulation merged once avoids the problem. On the i7-5930K a 64-byte stride was enough (128 B gained nothing; Apple ARM64 not measured). `Size = 64` fixes the stride, not the alignment: 64-bit Mono and IL2CPP array data starts 32 B into the object and is only 16-byte aligned, so 64-byte elements can straddle two lines; for line alignment allocate with `UnsafeUtility.Malloc(size, alignment, allocator)`.

Statics and small objects share lines too: [statics and small objects](false-sharing-statics.md).

Detection signal: parallel speedup far below the core count, or even negative, with no lock contention → inspect the memory layout of the shared writes.
