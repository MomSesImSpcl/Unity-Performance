## 3. SIMD vectorization (L4)

One instruction computes 4/8/16 values. **Prerequisite: the data is already laid out contiguously as SoA** (see [AoS → SoA](../memory-layout/aos-to-soa.md)), otherwise gather overhead eats the entire gain.

### Route A: portable SIMD (first choice for .NET servers and tooling)

```csharp
using System.Numerics;

// Vector<T>: width follows the hardware (AVX2 = 8×float, NEON = 4×float) — one codebase, every platform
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
// .NET 7+ gives finer control: the cross-platform Vector128/256/512<T> APIs
// (Shuffle, Blend, and friends all have portable versions)
```

Check the BCL first: `Span.IndexOf` / `SequenceEqual` / `Fill`, and `TensorPrimitives` (.NET 8+, with dot products, distances, and activation functions all vectorized) — don't hand-write what the BCL already vectorized.

### Route B: hardware intrinsics (x86 Sse/Avx, Arm AdvSimd)

Only for extreme cases (specific shuffles, saturating arithmetic); you write one version per architecture plus a scalar fallback, which is expensive to maintain. Dispatch on `Vector128.IsHardwareAccelerated`. **Not available under IL2CPP/Mono.**

### Route C: Unity → Burst (the only right answer)

Hand-written `Vector<T>` in Unity managed code essentially never vectorizes. Move numeric heavy lifting into a `[BurstCompile]` Job with `Unity.Mathematics` (float4 / math.xxx), and Burst vectorizes automatically with per-platform SIMD (including NEON). Writing tips: keep the inner loop branch-free or use `math.select`, keep data contiguous in a NativeArray, and keep iterations independent so they can be parallelized — then check the Burst Inspector to confirm vector instructions were emitted.
