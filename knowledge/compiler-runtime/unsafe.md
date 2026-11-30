## 6. unsafe: the last resort (L5)

Entry conditions: L2–L4 are done and you're still short of the last stretch, and the function has complete test coverage.

```csharp
// Legitimate use 1: reinterpreting bulk data (network packet → struct array), zero copy:
ReadOnlySpan<Quote> quotes = MemoryMarshal.Cast<byte, Quote>(packetBytes);

// Legitimate use 2: a pointer scan that bypasses repeated bounds checks:
unsafe {
    fixed (float* p = data) {
        float* end = p + data.Length;
        for (float* cur = p; cur < end; cur++) sum += *cur;
    }
}

// Toolbox: Unsafe.As / Unsafe.Add / MemoryMarshal.GetReference / GetArrayDataReference
// Fixed buffers (a fixed-length array embedded in a struct): public unsafe fixed byte Name[32];
// — for interop and network packet layout
```

**Discipline**: unsafe code must — (1) be wrapped in the smallest possible function that exposes a safe signature outward (taking a Span, not a pointer); (2) document its safety preconditions in a comment; (3) keep a safe reference implementation alongside it (with a unit test cross-checking that both produce the same result); (4) only be reached for after you've confirmed the safe Span/MemoryMarshal APIs can't do it (in 90% of cases the safe API is already the same speed).
