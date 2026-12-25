# Array of structs, struct of arrays, blocks (AoS, SoA, AoSoA): which one per backend

For the layout of many equal elements in a hot loop. The short rules and the code: [data layout](data-layout.md#array-of-structs-or-one-array-per-field-aos-soa). The figures are from a particle update in Windows x64 players, one thread ([numbers](../../numbers/data-layout.md#array-of-structs-against-struct-of-arrays)). "Lean struct" is an array of a struct that holds only the hot fields, here 6 floats.

## Per backend and fields used

| The loop uses | Burst | IL2CPP | Mono |
| --- | --- | --- | --- |
| all 6 fields | SoA: 1.4-4.5x faster than AoS with `float3` | lean struct: SoA is slower (7 null and bounds checks per particle against 1) | lean struct: SoA is slower |
| 1 or 2 of 6 fields | SoA: 3-12x faster than the lean struct, 8-20x faster than a 64-byte record | SoA against the lean struct: a one-field read 1.3-2.3x faster at every size; a two-field update 1.8x in DRAM and within 15% in cache, where blocks of 4 walked through a pointer were faster still | lean struct: SoA was never faster |

- **In short**: particles with 6 hot fields, one thread, Windows x64 players: in Burst SoA was 1.4-4.5x faster than an array of structs for a pass over all fields and 3-20x for a pass over 1 or 2 fields. In managed loops, against a struct that holds only the hot fields, SoA was 1.2-1.9x slower for a pass over all fields; for a pass over 1 or 2 fields it was at most 2.3x faster on IL2CPP and never faster on Mono ([numbers](../../numbers/data-layout.md#array-of-structs-against-struct-of-arrays)).
- Burst SoA needs x, y and z as separate `float` arrays (or blocks), not `Vector3[]` or `float3` arrays: SIMD across elements takes the same field of several elements per vector, and Burst kept loops over arrays of structs with `float3` or `float4` fields at one element per iteration. An array of structs must stay: [which fields](burst-vectorize.md#array-of-structs-which-fields).
- Mono does not auto-vectorize; IL2CPP does only through clang (not MSVC), once null and bounds checks are gone.
- Without SIMD the gain comes from bytes that are not loaded and pointer hops that are gone, so a pass or random access that uses the whole record favors AoS.

## SoA arrays in Burst: job fields

- SoA arrays in a struct passed by `ref` to a static `[BurstCompile]` method get overlap checks for every array pair and vectorize only from 20-32 elements; as job fields they do not.

## Blocks (AoSoA)

- **Hybrid AoSoA** (blocks of 4 or 8 elements per field, `struct { float4 px, py, pz, vx, vy, vz; }` or `fixed float px[8]`) serves code that needs both SIMD width and random access to whole elements.
- **Burst**: both block forms cost 1.1-1.5x SoA's time and ran at about the same speed, so `float4` blocks are enough.
- **IL2CPP**: `fixed float[8]` blocks walked through a pointer were the fastest managed layout (unsafe code).
- Entities chunks hold SoA per component type within 16 KiB.

## Hot and cold fields

- The generalization of hot/cold separation: store hot fields (touched every frame) apart from cold ones (touched occasionally).
- The split pays mostly once the walked array leaves L2 ([numbers](../../numbers/data-layout.md#hot-and-cold-fields)).
- **Parallel jobs on DRAM-sized data**: the split gained even more there. With 6 parallel Burst jobs SoA, the lean struct and blocks came within 6% of each other, while splitting off the cold fields still gave 2.6x: once memory bandwidth binds, bytes per element decide.
