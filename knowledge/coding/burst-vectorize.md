# Burst loops: array of structs, aliasing, conditional stores, short arrays

For loops that need more than the basic conditions in [heavy calculations](burst-jobs.md#simd-loops-that-burst-can-vectorize). To see why a loop stays scalar: [vectorization diagnostics](vectorization-diagnostics.md).

## Array of structs: which fields

- SoA comes first, whatever the loop does: store x, y and z as separate arrays or as `float4` packs (one `float4` holds the x of four elements), faster than every AoS form ([AoS to SoA](data-layout.md#array-of-structs-or-one-array-per-field-aos-soa), [numbers](../../numbers/burst.md#fields-in-array-of-struct-loops)). The rest of this section is for data that must stay an array of structs.
- In AoS loops `float3` fields stay one element per iteration (Burst loads each `float3` as one 12-byte vector, which the loop vectorizer does not group); the loop shape decides the rest.
- **Loops that read a few fields per element into one output, or scale every field**: plain `float` fields. They vectorized on X64_SSE4 (4 per iteration) and AVX2 (8), `float3` fields did not; `Vector3` fields were not tested in these loops.
- **Loops that update two groups of 3 floats in place**: no field type is the better choice. Plain `float` or `Vector3` fields vectorize on the AVX2 target only, in a slow form that lost to the `float3` loop; on X64_SSE4 they ran slightly faster than `float3`.

## Aliasing

When Burst may assume that two pointers never overlap.

- **May-alias loops**: an affine loop over pointers that may alias still vectorizes behind runtime overlap checks, which run on every loop entry, and each may-alias pointer pair raises the trip count below which the scalar loop runs; values reloaded from memory the loop may write block vectorization outright. Mark written raw pointers `[NoAlias]` when they cannot overlap, and copy pointers and bounds held in a struct passed by `ref` into locals.
- **Non-inlined helpers**: keep hot loops in the job's `Execute` or in helpers Burst inlines. A job's no-alias facts do not reach a non-inlined helper that takes its containers or pointers, so the helper gets runtime overlap checks; a call site with distinct locals is covered, because Burst clones the callee there. When the loop must live in such a helper, give it `[NoAlias]` parameters, only when true; on an `AggressiveInlining` helper they survive inlining.

## Wrong results: Burst helper called from a static method

- **Static callers (Burst 2.0.0 bug)**: never call a non-inlined Burst helper with one by-value struct that holds a pointer (a `NativeArray` or your own struct) and one raw pointer from a static `[BurstCompile]` method when the two can point into overlapping memory. Burst gives the raw pointer `noalias` in the copy of the helper compiled for that caller, the loop vectorizes without an overlap check, and overlapping inputs give a wrong result, without an error. The `NativeArray` form was correct in the Editor with safety checks on, so an Editor test can pass while the bug remains ([test](../../numbers/burst.md#aliasing-bug)).
- Called from a job's `Execute`, the same helper kept its overlap check and gave the correct result. Pass both as pointers or both as containers, or guard the helper with `Aliasing.ExpectAliased`. IL2CPP with a static caller, X64_SSE2 and X64_SSE4, `FunctionPointer<T>` calls and ARM64 not run.

## Conditional stores

- **Select stores**: the select-store form (load inputs unconditionally, write `o[i] = c ? a[i] : o[i]` or `math.select`) needs the whole range to be valid memory and no other thread writing those elements, because it rewrites every element.
- Conditional loads block vectorization on SSE4 and NEON (ARMV8A is the default Arm64 target; the 6.6 default x64 targets are X64_SSE2 and AVX2, and SSE2 was not probed), and conditional stores become a branch and a scalar store per lane there; on AVX2 they become masked stores, which are microcode (about 12 cycles each) on AMD Zen 1 to Zen 4. Where stores are rare the per-lane branch form can win; byte and short data get no masked store even on AVX2.

## Reductions and bit counts

- Integer reductions are split automatically only in loops Burst vectorizes: a `math.countbits` sum on X64_SSE4 stays one `popcnt` chain, and four accumulators ran it 2x faster.
- Where Burst does not split the reduction (float sums in the default mode, hand-written vector loops, loops that stay scalar): Use several independent accumulators, combined pairwise after the loop: one (or unrolling into one) is a single dependency chain, which Burst does not reassociate or unroll, intrinsics included; likewise for scalar sums on Mono and IL2CPP ([loop transforms](managed-loops.md#several-accumulators)). In Burst do the horizontal step once after the loop as a shuffle tree (`math.csum` is one; for 256-bit data add the halves first, as x86 horizontal adds work per 128-bit half); dot products and min/max trees: [Burst SIMD](burst-intrinsics.md#dot-products-minimum-and-maximum-across-lanes).

## Short arrays and loop tails

- In order of preference: pad data to a multiple of the vector width; re-process an overlapping last vector for idempotent out-of-place work (search, contains, `dst = f(src)`); mask the overlapped lanes to the identity for reductions; a scalar remainder loop last.
- **Measured on 24 to 96 floats**: Burst's own loop over data padded to 8 beat every hand-written `float4` form, and an overlapping last `float4` beat a scalar tail when a remainder is left ([numbers](../../numbers/burst.md#loop-tails)).
- **Short records**: padded 16-byte slots were at least 1.6x faster than a scalar tail, a variable-length `UnsafeUtility.MemCpy` tail copy slower; a masked load into self-allocated slack beat padding except Mono AVX2 at 4-24 B ([numbers](../../numbers/burst.md#loop-tails)).
- On Burst's X64_SSE4 and ARMV8A targets a 32-bit loop needs 8 elements before any vector code runs and has no vector epilogue, and below 16 iterations a loop vectorizes only if no scalar tail is needed (AVX2 folds the tail into one masked operation), so size small fixed arrays in multiples of 4 (SSE4, NEON) or 8 (AVX2).
- Test the small-input case first, check the length before unsigned `length - width` arithmetic, and take start references with `MemoryMarshal.GetReference` (safe for empty buffers).
- Masked loads and stores are native only on AVX2 (32- and 64-bit lanes); on SSE and Neon they are emulated.
