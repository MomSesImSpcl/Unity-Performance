## 4. False sharing — the invisible killer of multithreaded performance

When multiple threads write **different variables within the same 64-byte cache line**, the cache coherence protocol moves that line between cores on every write. 64 B is the unit on current Intel cores and the value of `JobsUtility.CacheLineSize` on every platform; Apple ARM64 (iOS, macOS) has 128-byte lines, so 64-byte padding can still false-share there, and on x86 a 128-byte stride only hedges against the spatial prefetcher fetching line pairs: use it for hot per-thread slots where measured to matter. The cost depends on the write and the data (Mono and IL2CPP x64, i7-5930K, threads on different physical cores; on hyper-thread siblings no effect): for instance slots in one line `Interlocked.Increment` cost 1.8-3.4x and IL2CPP `Volatile.Write` about 2x, while plain stores and Mono volatile stores barely changed (a plain `counts[i]++` as below 1.1-1.5x in Mono and IL2CPP Release players); for two static fields of one class `Interlocked.Increment` cost 5.1-5.6x and IL2CPP `Volatile.Write` 5.9x (Windows x64 Mono and IL2CPP Master players). So the parallel version ends up slower than the serial one only with atomics or fences: pad slots written with `Interlocked` on any backend or with `Volatile.Write` on IL2CPP.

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

**Statics and small objects share lines too.** Unity's Boehm heap hands out small objects 32 bytes apart, also when two threads allocate at the same moment, so separate counter objects do not separate their lines. Mono and IL2CPP keep a class's statics in one small block next to other runtime allocations; IL2CPP places the blocks of small classes 16 bytes apart in one line, so separate unpadded holder classes cost as much as one class (30.3 against 5.39 ns per contended `Interlocked.Increment` padded, IL2CPP Master; Mono's blocks happened to land on separate lines, not guaranteed). On IL2CPP volatile reads and writes fence, so they false-share like atomics (not on Mono). Give each static that several threads write its own holder class whose static is a padded explicit-layout struct (size 128, value at offset 64), and keep it out of classes whose other statics are read on hot paths: a `Volatile.Read` loop beside a contended counter in one class slowed 5.3x on Mono and 3.8x on IL2CPP Master. Statics written once and then only read need no padding.

Detection signal: parallel speedup far below the core count, or even negative, with no lock contention → inspect the memory layout of the shared writes.
