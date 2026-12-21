## SIMD loops: portable `Vector<T>`, accumulators and tails

Split from [SIMD vectorization](simd.md), which holds the prerequisite and the Unity route (Burst, Route C); Route B: [SIMD intrinsics](simd-intrinsics.md).

### Route A: portable SIMD (first choice for .NET servers and tooling)

```csharp
using System.Numerics;

// CoreCLR: Vector<T> width follows the hardware (AVX2 = 8×float, NEON = 4×float) — one codebase, every platform
// Unity Mono and IL2CPP: Vector<T> is a fixed 16-byte software type (Vector<float>.Count 4 on every CPU)
// with no ReadOnlySpan<T> constructor, so this sample does not compile in Unity
public static float SumSimd(ReadOnlySpan<float> data)
{
    var acc = Vector<float>.Zero;
    int i = 0, w = Vector<float>.Count;
    for (; i <= data.Length - w; i += w)
        acc += new Vector<float>(data.Slice(i, w));
    float sum = Vector.Dot(acc, Vector<float>.One);    // horizontal sum
    for (; i < data.Length; i++) sum += data[i];        // scalar tail
    return sum;
}
// .NET 7+ gives finer control: the cross-platform Vector64/128/256<T> APIs (Vector512<T>: .NET 8+; none in Unity 6.6)
// (Shuffle, Blend, and friends all have portable versions)
```

Use several independent accumulators, combined pairwise after the loop: one (or unrolling into one) is a single dependency chain, which Burst does not reassociate or unroll, intrinsics included; likewise for scalar sums on Mono and IL2CPP ([loop transforms](../compiler-runtime/loop-transforms.md)).

In Burst do the horizontal step once after the loop as a shuffle tree (`math.csum` is one; for 256-bit data add the halves first, as x86 horizontal adds work per 128-bit half); dot products and min/max trees: [Burst SIMD](burst-intrinsics.md).

On CoreCLR, check the BCL first (`Span.IndexOf`, `SequenceEqual`, `TensorPrimitives`); Unity's class library against hand SWAR loops per backend: [SIMD patterns in managed code](simd-patterns.md).

### Loop tails

The example above ends in a scalar tail. In order of preference: pad data to a multiple of the vector width; re-process an overlapping last vector for idempotent out-of-place work (search, contains, `dst = f(src)`); mask the overlapped lanes to the identity for reductions; a scalar remainder loop last. On Burst's X64_SSE4 and ARMV8A targets a 32-bit loop needs 8 elements before any vector code runs and has no vector epilogue, and below 16 iterations a loop vectorizes only if no scalar tail is needed (AVX2 folds the tail into one masked operation), so size small fixed arrays in multiples of 4 (SSE4, NEON) or 8 (AVX2). Test the small-input case first, check the length before unsigned `length - width` arithmetic, and take start references with `MemoryMarshal.GetReference` (safe for empty buffers). Masked loads and stores are native only on AVX2 (32- and 64-bit lanes); on SSE and Neon they are emulated. Burst timings of these forms: [Burst SIMD](burst-intrinsics.md).
