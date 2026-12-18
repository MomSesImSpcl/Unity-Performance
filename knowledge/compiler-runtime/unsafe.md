## 6. unsafe: the last resort (L5)

Entry conditions: L2–L4 are done and you're still short of the last stretch, and the function has complete test coverage.

Pointers, `fixed`, pointer `stackalloc` and function pointers need an unsafe context, enabled per assembly: Allow 'unsafe' Code in Player Settings (predefined assemblies such as Assembly-CSharp) or `allowUnsafeCode` in the asmdef. `Span<T>` with `stackalloc` does not need it.

```csharp
// Legitimate use 1: reinterpreting bulk data (network packet → struct array), zero copy:
ReadOnlySpan<Quote> quotes = MemoryMarshal.Cast<byte, Quote>(packetBytes);
// Cast throws if either type is or contains a reference, and silently drops a tail shorter than one Quote: check that
// packetBytes.Length is a whole number of Quotes first.
// Never read a bool field of Quote: validate the raw byte first (raw != 0, or reject anything but 0 and 1). A byte of 2
// takes if (b) but is unequal to true on Mono and in IL2CPP fields and array elements, an IL2CPP bool parameter turned
// b ? 1 : 0 into 2 (MSVC; other C++ compilers may differ), and Burst read a NativeArray<bool> element of 2 as false.

// Legitimate use 2: a pointer scan that bypasses repeated bounds checks:
// pin once outside the loop: a pin per iteration cost up to 2.1 ns more on Mono and 0.65 ns on IL2CPP (Windows x64 players).
// fixed (T* p = arr) gives null for a null or empty array (the span form for an empty span); fixed (T* p = &arr[0]) throws on an empty array.
unsafe {
    fixed (float* p = data) {
        float* end = p + data.Length;
        for (float* cur = p; cur < end; cur++) sum += *cur;
    }
}

// Toolbox: Unsafe.As / Unsafe.Add / MemoryMarshal.GetReference (MemoryMarshal.GetArrayDataReference is missing in
// Unity 6.6: use MemoryMarshal.GetReference(array.AsSpan()) or fixed)
// Unity-native: UnsafeUtility.As / AsRef / AddressOf / ReadArrayElement / MemCpy; NativeArray: GetUnsafePtr (NativeArrayUnsafeUtility)
// Fixed buffers (a fixed-length array embedded in a struct): public unsafe fixed byte Name[32];
// — for interop and network packet layout; without unsafe code: FixedString and FixedList (Collections package)
```

**Discipline**: unsafe code must — (1) be wrapped in the smallest possible function that exposes a safe signature outward (taking a Span, not a pointer); (2) document its safety preconditions in a comment; (3) keep a safe reference implementation alongside it (with a unit test cross-checking that both produce the same result); (4) only be reached for after you've confirmed the safe Span/MemoryMarshal APIs can't do it (in 90% of cases the safe API is already the same speed. In Windows x64 players span indexing matched arrays on IL2CPP, not on Mono ([spans](bounds-check-elimination.md)); bit converters (`BitConverter.SingleToInt32Bits`) cost the same as `Unsafe.As` or a pointer cast on both; a `BinaryPrimitives` read cost 18x `Unsafe.As` on Mono, 1.2x on IL2CPP ([packets](../zero-gc/serialization-packets.md))).

**Never write read-only data through unsafe code** (`static readonly` fields, string literals, RVA static data): the result differs per backend. After `Unsafe.AsRef(in V) = 7` on `static readonly int V = 42` (Windows x64 players), Mono returned 42 from a method compiled before the write and 7 from one first compiled after it, IL2CPP 7 from both, and a Burst job 42; an element of a `static readonly` array written at run time was seen by Mono and IL2CPP, not by Burst. Data that changes after initialization is plain `static`, `SharedStatic<T>` for Burst, or a `NativeArray`.
