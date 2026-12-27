# False sharing: threads that write next to each other

When multiple threads write **different variables within the same 64-byte cache line**, the cache coherence protocol moves that line between cores on every write. Detection signal: parallel speedup far below the core count, or even negative, with no lock contention → inspect the memory layout of the shared writes.

## When to pad

- The parallel version ends up slower than the serial one only with atomics or fences: pad slots written with `Interlocked` on any backend or with `Volatile.Write` on IL2CPP. Plain stores and Mono volatile stores barely changed: the plain `counts[i]++` below cost 1.1-1.5x in Mono and IL2CPP Release players, and Burst keeps that loop's slot in a register and writes it once; threads on the two halves of one core (hyper-threading) showed no effect ([numbers](../../numbers/jobs.md#false-sharing)).
- Pad only data that different threads write at high rates (per-thread counters, queue indices, per-worker accumulators); elsewhere padding wastes memory and cache, and per-thread accumulation merged once avoids the problem.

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

## How far apart

- 64 B is the unit on current Intel cores and the value of `JobsUtility.CacheLineSize` on every platform; Apple ARM64 (iOS, macOS) keeps cores coherent in 128-byte lines, so 64-byte padding can still false-share there, but its L1 data cache fills 64-byte lines, so keep data one thread uses together within one 64-byte line (the other half of a 128-byte line is a second L1 miss; Apple not measured); on x86 a 128-byte stride only hedges against the spatial prefetcher fetching line pairs: use it for hot per-thread slots where measured to matter.
- On the measured x86 desktop a 64-byte stride was enough. `Size = 64` fixes the stride, not the alignment: 64-bit Mono and IL2CPP array data starts 32 B into the object and is only 16-byte aligned, so 64-byte elements can straddle two lines; for line alignment allocate with `UnsafeUtility.Malloc(size, alignment, allocator)`.

## Statics and small objects

- Unity's Boehm heap hands out small objects 32 bytes apart, also when two threads allocate at the same moment, so separate counter objects do not separate their lines.
- Mono and IL2CPP keep a class's statics in one small block next to other runtime allocations; IL2CPP places the blocks of small classes 16 bytes apart in one line, so separate unpadded holder classes cost as much as one class (Mono's blocks happened to land on separate lines, not guaranteed; [numbers](../../numbers/jobs.md#false-sharing)). On IL2CPP volatile reads and writes fence, so they false-share like atomics (not on Mono).
- Give each static that several threads write its own holder class whose static is a padded explicit-layout struct (size 128, value at offset 64), and keep it out of classes whose other statics are read on hot paths: a `Volatile.Read` loop beside a contended counter in one class ran about 4 to 5 times slower.
- Statics written once and then only read need no padding.
