# SIMD without Burst: `Vector<T>`, `Vector4`, text and byte search

For code that cannot run in Burst, for the CoreCLR player and for .NET servers and tools. In Unity use Burst for SIMD work: [heavy calculations](burst-jobs.md).

## What vectorizes where

- **`Vector<T>`** vectorizes only in the CoreCLR player ([measured](coreclr-player.md#speed)): on Mono and IL2CPP it is a 16-byte software type (`IsHardwareAccelerated` false), and a library whose `Vector<T>` path skips that check runs slower than its scalar path ([numbers](../../numbers/managed-simd.md#vector-types)).
- **`System.Numerics.Vector4` on Mono x86-64**: loops made only of lane-wise operations (multiply-add, `Min`/`Max`, per-lane square root) compile to SSE and ran at least 5x faster than the same loops over `UnityEngine.Vector4`, `float4` or a plain struct, but IL2CPP keeps them scalar, up to 4x slower than `UnityEngine.Vector4`. `Dot` gained nothing; a per-field dot was the fastest dot on every backend. So keep `Vector4` only in managed code that runs on Mono x86-64 alone; do not port Unity math to `System.Numerics` for speed.
- **IL2CPP plain loops**: MSVC (Windows IL2CPP, 14.52 Release `/Ox`) never auto-vectorizes a C# loop, because il2cpp emits loops as `goto` blocks, even with checks off or `fixed` pointers. NDK clang (ARM64, r27c) in Unity's default Android Master build (ThinLTO) leaves array `for`/`foreach` sums scalar but vectorizes a `Span<T>` loop over the same array (IL2CPP LTO Mode Full restores the array loops); Release (`-Os`) vectorizes none. Use Burst for SIMD work.
- **.NET hardware intrinsics (`Sse`, `Avx`, `AdvSimd`)**: **Not available in Unity**, also not for the CoreCLR player: its scripts compile against .NET Standard 2.1 ([language and class library](build-runtime.md)). In .NET servers and tools dispatch on `Vector128.IsHardwareAccelerated`, only for extreme cases: you write one version per architecture plus a scalar fallback.
- In Windows x64 players Mono and IL2CPP code is legacy SSE/SSE2 (IL2CPP compiles without `/arch`; the AVX code in `GameAssembly.dll` is runtime-dispatched library routines that carry `vzeroupper`), so SSE/AVX transition stalls do not come from managed code; a native AVX plug-in that returns without `vzeroupper` can cause them, while Burst's AVX2 target emits it itself.

## Portable SIMD for .NET servers and tools

```csharp
using System.Numerics;

// .NET: Vector<T> width follows the hardware (AVX2 = 8×float, NEON = 4×float) — one codebase, every platform
// Unity: scripts compile against a Vector<T> with no ReadOnlySpan<T> constructor, so this sample does not compile there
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

Check the class library first (next section). One accumulator is a single dependency chain: [several accumulators](burst-vectorize.md#reductions-and-bit-counts). Loop ends: [loop tails](burst-vectorize.md#short-arrays-and-loop-tails).

## Searching bytes and text

In .NET servers and tools, check the BCL first: `Span.IndexOf` / `SequenceEqual` / `Fill`, and `TensorPrimitives` (.NET 8+, with dot products, distances, and activation functions all vectorized) — don't hand-write what the BCL already vectorized. `TensorPrimitives` cannot be used in Unity scripts, also not for the CoreCLR player. Unity's own class library (Mono, IL2CPP) runs the scalar paths (string and span equality 8 bytes per step, `IndexOf(char)` a 4-way unrolled loop, span `IndexOf(span)` a one-character filter).

On Mono and IL2CPP time the hand loop against the class-library call per backend and, on IL2CPP, per C++ Compiler Configuration. The first three results are from Mono and IL2CPP Master players ([numbers](../../numbers/managed-simd.md#searching)):

- **A sequence (substring) in a large text or buffer**: a hand SWAR first-and-last-byte filter, at least 2x faster than span `IndexOf(span)`.
- **A short fixed token**: compare its characters one by one instead of `span.SequenceEqual`.
- **Any character of a small set**: a pointer-walked `bool[128]` table, many times faster than a span `IndexOfAny(values)` slice loop in a text where about one character in six was a hit.
- **One value**: the result depends on backend, IL2CPP configuration and size. For bytes, a `ulong` SWAR loop beat the plain loop from 16 B on every backend and was fastest from 256 B (hit near the end). `AsSpan().IndexOf` beats a plain loop only in IL2CPP Master (`/LTCG` inlines its helpers); it is slower in Release and, for `int`, on Mono. `Array.IndexOf<byte>` beats the plain loop on long data, not at 16 B.
- Write the SWAR loop over a `fixed` `ulong*`; without unsafe code, `MemoryMarshal.Cast<byte, ulong>` is the fallback: 2.4x the plain loop's time at 16 B on Mono, about 1.3x the pointer form's at 256 B on Mono and IL2CPP Master, equal from 4 KB on IL2CPP. Locate the hit from the lowest flag of the zero-byte test (`math.tzcnt(mask) >> 3` or a bytewise scan of the hit word): only that flag is exact (correctness, not speed).
- **Bitset iteration** and bit counting outside Burst: [Bit operations](bit-operations.md#bitset-iteration).

## Text encoding checks

- **UTF-8 validation**: use a strict `new UTF8Encoding(false, true)` (`GetCharCount` throws `DecoderFallbackException` on invalid input). It was at least 1.5x faster than a hand-written strict validator, even one with the ASCII skip below, and allocated nothing for valid input ([numbers](../../numbers/managed-simd.md#text-encoding)).
- **ASCII skip**: in a hand-written scanner or validator the class library does not provide, test 8 bytes per step on mostly-ASCII text (`(*(ulong*)(p + i) & 0x8080808080808080) == 0`, then a byte tail), or two words ORed per 16 bytes. The 16-byte step was faster still (about 1.3x on Mono, 2x on IL2CPP). The skip made a validator several times faster on ASCII text and more than 2x at 1% non-ASCII, but not on Cyrillic text ([numbers](../../numbers/managed-simd.md#text-encoding)).
