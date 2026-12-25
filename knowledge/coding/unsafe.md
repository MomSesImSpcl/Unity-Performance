# `unsafe` code: pointers, `fixed`, `Unsafe.As`, fixed buffers

The last resort (layer L5 of the [optimization ladder](optimization-ladder.md)). Entry conditions: its layers L2–L4 are done and you're still short of the last stretch, and the function has complete test coverage.

## Before you use it

- Pointers, `fixed`, pointer `stackalloc` and function pointers need an unsafe context, enabled per assembly: Allow 'unsafe' Code in Player Settings (predefined assemblies such as Assembly-CSharp) or `allowUnsafeCode` in the asmdef. `Span<T>` with `stackalloc` does not need it.
- **Is the safe API slower at all?** That depends on the API and backend. In Windows x64 players:
  - span indexing matched arrays on IL2CPP, not on Mono ([spans](managed-loops.md#spans));
  - bit converters (`BitConverter.SingleToInt32Bits`) cost the same as `Unsafe.As` or a pointer cast on both;
  - a `BinaryPrimitives` read cost 18x `Unsafe.As` on Mono, 1.2x on IL2CPP ([reading messages](bytes-files.md#read-messages-and-binary-files)).
- **A network packet or file as an array of structs** needs no `unsafe`: [`MemoryMarshal.Cast`](bytes-files.md#read-messages-and-binary-files), with its length and `bool` checks.

**Discipline**: unsafe code must

1. be wrapped in the smallest possible function that exposes a safe signature outward (taking a Span, not a pointer);
2. document its safety preconditions in a comment;
3. keep a safe reference implementation alongside it (with a unit test cross-checking that both produce the same result);
4. only be reached for after you've confirmed the safe Span/MemoryMarshal APIs can't do it;
5. get only lengths and indexes that were checked, when they come from a message or a foreign file ([security before speed](project-conventions.md#security-before-speed)).

## Pointer loops, toolbox, fixed buffers

```csharp
// A pointer scan that bypasses repeated bounds checks:
// pin once outside the loop, not per iteration.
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
// [InlineArray(N)] fails with CS9171 in Unity 6.6; for elements a fixed buffer cannot hold, N fields plus a span:
struct V3x8 { public Vector3 e0, e1, e2, e3, e4, e5, e6, e7;
    public static Span<Vector3> AsSpan(ref V3x8 b) => MemoryMarshal.CreateSpan(ref b.e0, 8); } // static at C# 9
// Contiguous, range-checked per index (Mono, IL2CPP Master); assert UnsafeUtility.SizeOf<V3x8>() == 96 and never let
// the span outlive the struct (its lifetime is not compiler-checked).
```

What a pin per iteration costs: [numbers](../../numbers/bytes-files.md#pinning-inside-a-loop). When a pointer loop beats an array loop: [bounds checks](managed-loops.md#bounds-checks). Pointers in Burst code: [aliasing](burst-vectorize.md#aliasing).

## Never write read-only data

**Never write read-only data through unsafe code** (`static readonly` fields, string literals, RVA static data): the result differs per backend. Data that changes after initialization is plain `static`, `SharedStatic<T>` for Burst, or a `NativeArray`. What each backend read back: [numbers](../../numbers/bytes-files.md#read-only-data-written-through-a-pointer).
