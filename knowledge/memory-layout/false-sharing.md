## 4. False sharing — the invisible killer of multithreaded performance

When multiple threads write **different variables within the same 64-byte cache line**, the cache coherence protocol invalidates that line repeatedly across cores, and the parallel version ends up slower than the serial one:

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

Detection signal: parallel speedup far below the core count, or even negative, with no lock contention → inspect the memory layout of the shared writes.
