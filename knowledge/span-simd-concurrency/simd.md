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

On CoreCLR, check the BCL first: `Span.IndexOf` / `SequenceEqual` / `Fill`, and `TensorPrimitives` (.NET 8+, with dot products, distances, and activation functions all vectorized) — don't hand-write what the BCL already vectorized. Unity's class library runs the scalar paths (string and span equality 8 bytes per step, `IndexOf(char)` a 4-way unrolled loop, span `IndexOf(span)` a one-character filter) and has no `TensorPrimitives`. In Unity 6.6 Windows x64 players (Mono / IL2CPP, i7-5930K): a hand SWAR first-and-last-byte filter searched 64 KB 2.3x faster than span `IndexOf(span)` over bytes (26.8 / 11.4 against 62.2 / 26.1 µs) and 3.2x / 5.2x faster than over chars (2-8x on Mono x64 on another text); a 4-char token took 28.4 / 2.0 ns with `span.SequenceEqual` against 1.6 / 1.3 ns for four char compares; a pointer-walked `bool[128]` table scanned for a 5-char set 7.5x / 22.5x faster than a span `IndexOfAny(values)` slice loop (65,536 warm chars, about one in six a member). Time the hand loop against the class-library call per backend and, on IL2CPP, per C++ Compiler Configuration (the IL2CPP figures above are from Master players): for a hit near the end of 4,096 elements, `AsSpan().IndexOf` ran 2.4x faster than a plain loop in IL2CPP Master (`/LTCG` inlines its helpers), 3.5-5x slower in Release and 1.5x slower for `int` on Mono; `Array.IndexOf<byte>` and a `ulong` SWAR loop beat the plain loop on all three.

### Route B: hardware intrinsics (x86 Sse/Avx, Arm AdvSimd)

Only for extreme cases (specific shuffles, saturating arithmetic); you write one version per architecture plus a scalar fallback, which is expensive to maintain. Dispatch on `Vector128.IsHardwareAccelerated`. **Not available under IL2CPP/Mono.**

### Route C: Unity → Burst (the only right answer)

Hand-written `Vector<T>` in Unity managed code essentially never vectorizes. Move numeric heavy lifting into a `[BurstCompile]` Job with `Unity.Mathematics` (float4 / math.xxx), and Burst vectorizes automatically with per-platform SIMD (including NEON). Writing tips: keep the inner loop branch-free or use `math.select`, keep data contiguous in a NativeArray, and keep iterations independent so they can be parallelized — then check the Burst Inspector to confirm vector instructions were emitted.
