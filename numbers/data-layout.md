# Numbers: data layout, AoS against SoA, 2D arrays, merged passes

Measurements behind [data layout](../knowledge/coding/data-layout.md) and [AoS, SoA, AoSoA](../knowledge/coding/aos-soa.md), for doubts about a rule. You do not need them to apply it. Setup unless stated: Windows x64 Mono and IL2CPP players, i7-5930K (Haswell-E, 32 KB L1D, 256 KB L2), one thread. Where a line names only IL2CPP Master, Release was not timed. The particle passes over all fields, the blocks and the hot/cold split ran on IL2CPP Release, the passes over 1 or 2 fields on Master.

## Objects, references and virtual calls

Rule: [struct or class](../knowledge/coding/data-layout.md#struct-or-class).

- In cache layout still counts: at 1,000 entities (Windows x64 Mono and IL2CPP Master players, IL2CPP Release not timed, small components) entity objects holding component references with a virtual `Update` ran 1.9x (Mono) and 2.0x (IL2CPP) slower than per-type struct arrays, references alone 1.25x and 1.16x; at 1,000,000 entities 2.7x and 4.6x in allocation order, 38x and 77x once the entity order no longer matched the heap.
- In hot loops replace virtual dispatch with concrete-type dispatch ([SOLID in practice](../knowledge/coding/systems.md#hot-paths-concrete-types-instead-of-abstractions), hot-path exemption): per-type struct arrays of small components ran 1.6-2.2x faster than one base-class array with virtual calls in allocation order (1.6-1.8x already at 1,000 elements in cache) and 3.1-15.5x with mixed type order; dispatch alone cost 1.09-1.46x.
- Virtual calls: Against a direct call to the same sealed-class objects in the same order it cost 1.46x at 1,000 elements and 1.09-1.22x at a million (small update bodies, Windows x64 Mono and IL2CPP Master players, Release not timed); a mixed type order adds a mispredicted indirect call, 5.7-6.0 ns per call on both backends.
- Structs behind an interface: Hot calls on struct implementations use a generic constraint (`where T : IEffect`), not an interface-typed parameter, which boxes the struct on every call (32 B; 91 ns on Mono and 83 ns on IL2CPP Master per call in Windows x64 players, Release not timed). Each value-type instantiation of the constrained generic gets its own code, so the call is direct and inlinable (0.51 and 0.29 ns inlined in a loop; a class through the interface 2.0 and 2.3 ns).
- `sealed`: It makes IL2CPP type tests against the class one compare and reference stores into arrays of the class cheaper: with Incremental GC off 2.9 against 3.7 ns per store on Mono and 0.63 against 4.6 ns on IL2CPP Master, which emits no store check; with it on (the default) the write barrier, about 13 ns (Mono) and 9 ns (IL2CPP) per reference store, shrinks the saving to 4% and 25%.

Test notes on class arrays against struct arrays (the example was a `List<T>` of a class with a `Vector3`, a `float`, an `int` and a `string`):

```csharp
// ✗ AoS: batch-processing one attribute drags every unrelated field into cache. This example is a List of class
//   instances, AoS plus pointer chasing; a true AoS baseline is an array of structs. The pointer hop alone: summing
//   Tuple<int,int>[] against ValueTuple<int,int>[] (Windows x64 Mono and IL2CPP Master players) cost 1.15-1.2x at
//   100 elements, 2.5-3.0x at 4 million in allocation order and 18-23x after shuffling the references.
```

## Array of structs against struct of arrays

Rules: [per backend and fields used](../knowledge/coding/aos-soa.md#per-backend-and-fields-used).

- For particles the backend decides (Windows x64 players, i7-5930K): a full-field pass was faster over a lean struct in Mono and IL2CPP (SoA 1.2-1.75x slower; IL2CPP SoA pays 7 null and bounds checks per particle against 1), while in Burst SoA beat AoS `float3` 1.4-4.5x. Passes over 1 or 2 of 6 fields are where SoA pays: in Burst 3-12x over the lean struct and 8-20x over a 64-byte record; on IL2CPP at most 2.3x (one-field read 1.3-2.3x at every size, two-field update 1.8x in DRAM and within 15% in cache, where pointer blocks of 4 were faster still); on Mono never against the lean struct (two-field update about 6 ns per particle in every layout, one-field read 0.61-1.0x the lean struct's speed).
- The pass over all fields, per baseline: against the 24-byte struct SoA was 1.5-1.9x slower on Mono and 1.2-1.75x slower on IL2CPP Release (the 1.75x in DRAM, where the SoA runs spread from 6.11 to 8.33 ns per particle). Against the 64-byte record, which also holds the cold fields, it ran at 0.66-0.71x the speed on Mono and at 0.89-1.22x on IL2CPP Release.
- Passes over 3 to 5 fields were not timed.

Test notes on SoA and SIMD:

```csharp
// it is also the prerequisite for SIMD across elements (L4): the same field of several elements per vector
//   (per-component float arrays or AoSoA blocks, not Vector3[]). Mono does not auto-vectorize; IL2CPP only through
//   clang (not MSVC) once null and bounds checks are gone. Burst vectorized x, y, z float arrays 8 per iteration
//   on AVX2 and kept float3/float4 AoS loops at one element per iteration; plain-float AoS loops reading 3
//   fields to one output, or scaling all, vectorized on X64_SSE4 and AVX2, 2.3-6.4x over float3; updating two
//   3-float groups in place, plain-float or Vector3 loops form interleaved groups on AVX2 only (not X64_SSE4), 2.0x
//   slower than float3 in L1 and 1.5x in L2. SoA ran 2.3-10.5x faster than every AoS form in L1 (float3: 2.7x on
//   X64_SSE4, 5.2x on AVX2) and 1.6-2.8x in L2 (Burst 2.0.0, Windows x64 Mono players, i7-5930K).
```

## Blocks

Rule: [blocks (AoSoA)](../knowledge/coding/aos-soa.md#blocks-aosoa).

- Burst asm (6000.6.11f1; X64_SSE2, X64_SSE4, AVX2, ARMV8A): `fixed float[8]` blocks unroll to one 256-bit op per field on AVX2, `float4` blocks stay 128-bit (also on AVX2), AoS `float3` stays one element per iteration on every target.
- Timed (particle update, one thread, i7-5930K), both block forms cost 1.1-1.5x SoA's time in Burst and ran at about the same speed, so `float4` blocks are enough; on IL2CPP `fixed float[8]` blocks walked through a pointer were the fastest managed layout (unsafe code).

## Hot and cold fields

Rule: [hot and cold fields](../knowledge/coding/aos-soa.md#hot-and-cold-fields).

- A particle update over a 64-byte record against its 24-byte hot half (one thread, Windows x64 players, i7-5930K) ran 1.5-2.2x faster split in L3 and DRAM on IL2CPP and Burst, at most 1.33x on Mono, and 1.0-1.25x inside L2.
- With the update split over 6 parallel Burst jobs on DRAM-sized data, where SoA, the lean struct and blocks came within 6% of each other, the split still gave 2.6x: once memory bandwidth binds, bytes per element decide.

## Dead elements

Rule: [data layout](../knowledge/coding/data-layout.md#array-of-structs-or-one-array-per-field-aos-soa).

- **Branch elimination**: pre-bucket the `if` inside a hot loop by condition (separate lists for alive and dead objects) when a sizable share is dead or the array is DRAM-sized: against a per-element alive flag (random dead slots, Windows x64 Mono and IL2CPP Master players, IL2CPP Release not timed) the packed loop was within 7% either way at 10% dead in cache, 1.15-1.19x faster at 10% dead over 128 MB, 1.8-2.7x at 50% dead and 3.4-7.2x at 90%, before the swaps that keep it packed (not measured).

## 2D arrays

Rule: [grids](../knowledge/coding/data-layout.md#grids-2d-arrays-and-sparse-data).

- Sums over 4,096 `int`s in Windows x64 players: flat beat `T[,]` 2-2.3x on Mono and 1.1-1.3x on IL2CPP Master and Release, and rank 3 (`T[,,]`) 6.2x on Mono, 1.7x in Master and 3x in Release, where `GetAt(i, j, k)` stays a call per element.
- Read `GetLength` into locals before the loop: in a loop condition it cost about 17 ns per evaluation on Mono and raised IL2CPP Release from 0.874 to 3.00 ns per element.

## Passes merged or split

Rule: [several steps over the same data](../knowledge/coding/data-layout.md#several-steps-over-the-same-data).

- Steps that re-read the same records: merge them wholly or partly, by hand (Burst 2.0 runs no loop fusion, distribution, interchange or unroll-and-jam; Mono and IL2CPP do not fuse either, not probed); in Mono and IL2CPP code when the array exceeds the cache.
- Three steps over a 128 MB array of structs ran 1.7x (16-byte record) and 2.2x (64-byte) faster fused on IL2CPP Master and 1.1x and 1.6x on Mono (Windows x64 players; IL2CPP Release not timed); in cache (64 KB) split and fused were within 10%, and steps over disjoint SoA arrays ran 1.14-1.19x faster split in DRAM.
- In one Burst job fusing paid in cache too: 1.5-1.6x at 64 KB, 2.4-2.7x at 128 MB, disjoint SoA arrays within 5% (Burst 2.0.0, AVX2, Windows x64 Mono player, i7-5930K; IL2CPP Master within 4% at 64 KB).
