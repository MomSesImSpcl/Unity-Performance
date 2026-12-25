# Numbers: Burst, math, intrinsics

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Figures: Burst 2.0.0 (built into Unity 6.6), AVX2 target, Windows x64 Mono and IL2CPP Master players (same Burst code), i7-5930K (Haswell-E), unless stated; other CPUs, X64_SSE2 and Arm not timed.

## How much Burst gains

The gain has no fixed factor (the common "10–100×" is an unmeasured rule of thumb): it depends on whether loops vectorize, on aliasing, on the IL2CPP settings it is compared against and on where it is measured (the Editor runs Mono with Burst safety checks On by default, so Editor ratios differ from player ratios), and branchy scalar code with random memory access gains far less. Unity's DOTS e-book example (a nearest-target search, 342.9 ms on Mono and 1.4 ms as a Burst-compiled job) is one historical Editor measurement of main-thread Mono code against a job, not a Burst-versus-Mono codegen ratio. State the baseline backend and re-measure per workload on the target backend.

## Calling from managed code

- Each call is an interop transition, so a small function can be slower than plain C#: pass a batch per call, never one element, and prefer jobs (in the Burst manual's sqrt kernel a plain `IJobParallelFor` beat a batched function pointer 1.26x and an unbatched one 1.93x).
- With `FunctionPointer<T>`, call `BurstCompiler.CompileFunctionPointer` once per method into a `static readonly` field (each call repeats reflection and, with Burst disabled, pins the delegate with a `GCHandle` that is never freed) and cache `Invoke` in a static field: each read creates a new delegate (in Windows x64 players 160 B per read on Mono, 146 B on IL2CPP Master and Release).

## Fields in array-of-struct loops

Rule: [which fields](../knowledge/coding/burst-vectorize.md#array-of-structs-which-fields).

- Loops that read a few fields per element into one output, or scale every field, vectorized over plain `float` fields on X64_SSE4 (4 per iteration) and AVX2 (8) and ran 2.3-3.7x (length of 3 fields) and 2.3-6.4x (scale) faster than over `float3` (Mono players, i7-5930K; `Vector3` not run there): where AoS must stay, plain fields are the better choice for them.
- An in-place update of records of two 3-float groups vectorizes plain `float` or `Vector3` fields as interleaved groups on the AVX2 target only (not on X64_SSE4), the slow form: on an i7-5930K it ran 2.0x slower than the `float3` loop in L1 and 1.5x in L2, while on X64_SSE4 plain floats and `Vector3` ran 1.04-1.2x faster than `float3` (Mono players; IL2CPP Master, AVX2, within 3% in L1); there no AoS field type is the better choice.
- SoA comes first either way: store x, y and z as separate arrays or `float4` packs, 2.3-10.5x faster than every AoS form in L1 in the update loop and 1.5-2.7x faster than plain fields in the length loop ([AoS to SoA](../knowledge/coding/data-layout.md#array-of-structs-or-one-array-per-field-aos-soa)).
- For Burst AoS the loop shape decides: plain-`float`-field loops reading 3 fields into one output, or scaling all, vectorized on X64_SSE4 and AVX2, 2.3-3.7x and 2.3-6.4x faster than `float3`; updating two 3-float groups in place ran 1.5-2.0x slower than `float3` on AVX2, unvectorized on X64_SSE4; SoA was fastest (Burst 2.0.0, Windows x64 Mono players, i7-5930K).

## Aliasing bug

- Burst gives the raw pointer `noalias` in the copy of the helper compiled for that caller, the loop vectorizes without an overlap check, and overlapping inputs give a wrong result: a shift loop returned `0,0,1,2,3,...` instead of all zeros in a Windows x64 Mono player and in the 6000.6.11f1 Editor JIT with safety checks on and off, also when both pointers came in as parameters of the entry point (a `NativeArray` form was correct with Editor safety checks on).

## Reductions

- Integer reductions are split automatically only in loops Burst vectorizes: a `math.countbits` sum on X64_SSE4 stays one `popcnt` chain, and four accumulators ran it 2x faster (in cache, i7-5930K).

## Loop tails

- **Loop tails** ([order](../knowledge/coding/burst-vectorize.md#short-arrays-and-loop-tails)), X64_SSE4 and AVX2, Mono players: on 24-96 floats in L1 an overlapping last `float4` beat a scalar tail 1.08-1.35x if a remainder is left, and Burst's own loop padded to 8 beat every hand `float4` form 1.1-2.2x. Short records in padded 16-byte slots ran 1.8-5.8x faster than a scalar tail (IL2CPP Master 1.6-3.1x), a variable-length `UnsafeUtility.MemCpy` tail copy 1.2-1.7x slower; a masked load into self-allocated slack beat padding except Mono AVX2 at 4-24 B.

## Math outside Burst

- Outside Burst `math` gains nothing over `Mathf`: its transcendentals and rounding call `System.Math` in double, `float4x4` products run scalar, and on Mono every `float3`/`float4` operator is a struct-returning call evaluated in double, about 9 ns per operator, so managed loops over them ran 3-5x slower (Mono player, i7-5930K): prefer `math` in Burst code.
- **`System.Numerics` in Burst**: Burst AOT resolves the player's `System.Numerics` 4.0.0.0 class library, and `Vector2/3/4` and `Matrix4x4` compile to packed code: `Vector4` loops were instruction-identical to `float4` loops and as fast (0.237-0.239 ns per float).

## Random numbers

IL2CPP and CoreCLR players, i7-5930K, 100,000 values per run.

- `Unity.Mathematics.Random`: It is xorshift32: a zero state returns 0 forever (the Editor throws on a zero seed, players do not check), small consecutive seeds give near-zero first draws (hash the seed), and it fails BigCrush and PractRand; where quality matters use [NRandom](https://github.com/nuskey8/NRandom)'s `Xoshiro256StarStar` struct (1.3 ns in Burst, 2.0-2.2 managed, against 1.7-1.8).
- On CoreCLR `System.Random()` is faster without a seed (4.5 against 8.6 ns).

## Ladders that abort

- Test outside the loop, one loop per tier (dispatch at the Burst entry point): in Burst 2.0.0 a ladder in a loop can turn the whole method into `burst_abort`, silently; an X64_SSE4-only Mono player crashed, and so did a default-target non-development Mono player on an AVX2 CPU (one shape, 3 of 3 runs, exit code 0x80000003, "burst will now abort the Application"; 6000.6.11f1, Windows x64, i7-5930K), so it is not limited to older CPUs.
- All aborted shapes had an unguarded lower tier holding a loop; not all such shapes aborted.
- An in-loop `else if (Sse2.IsSse2Supported)` is no fix: an AVX2, SSE2, Neon, plain C# ladder still aborted on ARM64; hoisted, every tested ladder compiled on all 7 x64/Arm targets (Inspector, Arm compile only).

## Gathers

- **Gathers**: the gather overhead in [SIMD vectorization](../knowledge/coding/burst-jobs.md#simd-loops-that-burst-can-vectorize) holds for explicit AVX2 gathers: `Avx2.mm256_i32gather_ps` was 1.6x slower than scalar indexed loads (`o[i] = t[idx[i]]`) with an L1-resident 4 KB table and within 2% from 256 KB to 64 MB tables. The i7-5930K is not hit by Gather Data Sampling; CPUs with its microcode fix not measured.

## Horizontal steps

- **Horizontal steps**, once after the loop: `math.dot(float4, float4)` is a multiply plus a shuffle tree on X64_SSE2, X64_SSE4 and AVX2, never `dpps`; `Sse4_1.dp_ps` was 2.5x slower than `math.dot`, and an SoA dot (no horizontal step) 3.2x faster. `math.cmin`/`math.cmax` on a `float4` is a chain of three dependent steps: where inputs are NaN-free or the operand chosen for NaN and -0 may change, the tree `math.min(v.xy, v.zw)`, then `math.min(t.x, t.y)`, was 1.21x faster in throughput and 1.26x in a latency chain. For a `ushort` minimum keep the plain `math.min` loop (Burst vectorizes it with several accumulators): a hand `Sse4_1.min_epu16` loop with one accumulator was 1.5x slower; use `Sse4_1.minpos_epu16` (one `phminposuw`) only for the final value and position.

## Byte masks

- **Byte masks**: a C# loop that sets bit i from byte i (`m |= (ulong)(p[i] == c ? 1u : 0u) << i`) vectorizes into long widening and shift code, never `pmovmskb`; from 4 KB to 4 MB it ran 3.5-6.2x slower than `Sse2.cmpeq_epi8` plus `movemask_epi8` and 4-8.7x slower than `Avx2.mm256_cmpeq_epi8` plus `mm256_movemask_epi8`. Write byte masks with these intrinsics inside an `IsXXXSupported` ladder tested outside the block loop, one loop per tier, the C# loop as its last, plain branch ([`burst_abort`](../knowledge/coding/burst-intrinsics.md#the-ladder-of-isxxxsupported-tests)).

## `math.any` guards

- **`math.any` guards**: keep cheap lane logic branch-free (`math.select`), but wrap a masked block in `if (math.any(mask))` when it costs clearly more per vector than a mispredict. No single break-even agreement rate: under the guard an expensive block (8 dependent square-root steps per lane) ran 7% (0% lane agreement) to 1.7x (100%) faster at 4 lanes, while around a cheap 4-lane block (about one mispredict per vector) the guard lost 3-29% from 50% random agreement up. For cheap blocks keep select unless the outcome is predictable (sorted or clustered data). Benchmark guards on data larger than the branch predictor can learn (here 1 MB arrays in random order; Mono player only).
