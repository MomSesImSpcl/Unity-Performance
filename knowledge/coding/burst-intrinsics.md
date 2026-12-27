# Burst SIMD intrinsics: ladders, gathers, dot products, byte masks

For SIMD instructions written by hand in Burst code (`Sse2`, `Avx2`, `Neon`, `v128`, `v256`). Only for extreme cases (specific shuffles, saturating arithmetic); you write one version per architecture plus a scalar fallback, which is expensive to maintain. A loop that [Burst vectorizes itself](burst-jobs.md#simd-loops-that-burst-can-vectorize) comes first.

## Widths and availability

- In Unity 6.6 `float4`/`int4` are 128-bit (4 floats) on every target and Mathematics has no 8-wide float type: 8 float lanes come only from auto-vectorized loops on the Burst AVX2 target or `v256` intrinsics, and no Unity route has 16 (no AVX-512 target, no `Vector512`).
- Unity's Burst intrinsics (x86 up to AVX2 with FMA, F16C, BMI1/2, POPCNT; Arm Neon v8.0-v8.2) compile everywhere but accelerate only under Burst. Exception: some Arm intrinsics fail to compile in Burst code for some targets, the default ARMV8A (Android, iOS) included: [Burst targets](burst-targets.md). .NET intrinsics are not available on Mono and IL2CPP: [SIMD without Burst](managed-simd.md).

## The ladder of `IsXxxSupported` tests

- Burst intrinsics need an `IsXxxSupported` test on every tier and in every helper method that calls one (else BC1200), and a plain C# last tier (else a target with no true test silently skips the work).
- **Test outside the loop, one loop per tier** (dispatch at the Burst entry point): in Burst 2.0.0 a ladder in a loop can turn the whole method into `burst_abort`, silently, and players crash, also on CPUs with AVX2 ([cases](../../numbers/burst.md#ladders-that-abort)). An in-loop `else if (Sse2.IsSse2Supported)` is no fix.
- Search each shipped target's Inspector output (ARM64 too) for `burst_abort`.

## Gathers

- Explicit AVX2 gathers do not pay: `Avx2.mm256_i32gather_ps` was slower than scalar indexed loads (`o[i] = t[idx[i]]`) with a small table and equal from 256 KB up, on the one Intel CPU measured ([numbers](../../numbers/burst.md#gathers)).

## Dot products, minimum and maximum across lanes

- Combine the lanes of a vector once, after the loop, or better not at all: an SoA dot has no horizontal step and was about 3x faster than `math.dot` ([numbers](../../numbers/burst.md#horizontal-steps)).
- **Dot**: `math.dot(float4, float4)` is a multiply plus a shuffle tree on X64_SSE2, X64_SSE4 and AVX2, never `dpps`; `Sse4_1.dp_ps` was 2.5x slower than `math.dot`.
- **Minimum of a `float4`**: `math.cmin`/`math.cmax` on a `float4` is a chain of three dependent steps: where inputs are NaN-free or the operand chosen for NaN and -0 may change, the tree `math.min(v.xy, v.zw)`, then `math.min(t.x, t.y)`, was 1.2x faster.
- **Minimum of `ushort` data**: keep the plain `math.min` loop (Burst vectorizes it with several accumulators), a hand `Sse4_1.min_epu16` loop with one accumulator was slower; use `Sse4_1.minpos_epu16` (one `phminposuw`) only for the final value and position.

## Byte masks

- A C# loop that sets bit i from byte i (`m |= (ulong)(p[i] == c ? 1u : 0u) << i`) vectorizes into long widening and shift code, never `pmovmskb`, and ran at least 3.5x slower than `Sse2.cmpeq_epi8` plus `movemask_epi8` or `Avx2.mm256_cmpeq_epi8` plus `mm256_movemask_epi8` ([numbers](../../numbers/burst.md#byte-masks)). Write byte masks with these intrinsics inside an `IsXXXSupported` ladder tested outside the block loop, one loop per tier, the C# loop as its last, plain branch ([`burst_abort`](#the-ladder-of-isxxxsupported-tests)).

## `math.any` guards

- **Keep cheap lane logic branch-free** (`math.select`), but wrap a masked block in `if (math.any(mask))` when it costs clearly more per vector than a mispredict: an expensive block gained, a cheap one lost with random outcomes ([numbers](../../numbers/burst.md#mathany-guards)). For cheap blocks keep select unless the outcome is predictable (sorted or clustered data).
- If you measure it: benchmark guards on data larger than the branch predictor can learn.
