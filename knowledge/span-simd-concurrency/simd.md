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

Use several independent accumulators, combined pairwise after the loop: one (or unrolling into one) is a single dependency chain, which Burst does not reassociate or unroll, intrinsics included; likewise for scalar sums on Mono and IL2CPP ([loop transforms](../compiler-runtime/loop-transforms.md)).

On CoreCLR, check the BCL first (`Span.IndexOf`, `SequenceEqual`, `TensorPrimitives`); Unity's class library against hand SWAR loops per backend: [SIMD patterns in managed code](simd-patterns.md).

### Route B: hardware intrinsics (x86 Sse/Avx, Arm AdvSimd)

Only for extreme cases (specific shuffles, saturating arithmetic); you write one version per architecture plus a scalar fallback, which is expensive to maintain. Dispatch on `Vector128.IsHardwareAccelerated`. **Not available under IL2CPP/Mono.**

In Windows x64 players Mono and IL2CPP code is legacy SSE/SSE2 (IL2CPP compiles without `/arch`; the AVX code in `GameAssembly.dll` is runtime-dispatched library routines that carry `vzeroupper`), so SSE/AVX transition stalls do not come from managed code; a native AVX plug-in that returns without `vzeroupper` can cause them, while Burst's AVX2 target emits it itself.

### Route C: Unity → Burst (the only right answer)

Hand-written `Vector<T>` in Unity managed code never vectorizes: on Mono and IL2CPP it is a 16-byte software type (`IsHardwareAccelerated` false), and a library whose `Vector<T>` path skips that check runs slower than its scalar path. The exception is `System.Numerics.Vector4` on Mono x86-64: loops made only of lane-wise operations (multiply-add, `Min`/`Max`, per-lane square root) compile to SSE and ran 5-49x faster than the same loops over `UnityEngine.Vector4`, `float4` or a plain struct in a Windows x64 Mono player (i7-5930K), but IL2CPP keeps them scalar: as fast as or up to 1.8x slower than `UnityEngine.Vector4` in an IL2CPP Master player, 2.0-4.2x slower in Release (MSVC, x64 SSE2 baseline). `Dot` gained nothing; a per-field dot was the fastest dot on every backend. So keep `Vector4` only in managed code that runs on Mono x86-64 alone; do not port Unity math to `System.Numerics` for speed. Move numeric heavy lifting into a `[BurstCompile]` Job with `Unity.Mathematics` (float4 / math.xxx), and Burst vectorizes automatically with per-platform SIMD (including NEON). Writing tips: keep the inner loop branch-free or use `math.select`, keep data contiguous in a NativeArray, and keep iterations independent so they can be parallelized; then confirm vector instructions in the Burst Inspector. Burst-only results: [Burst SIMD](burst-intrinsics.md).
