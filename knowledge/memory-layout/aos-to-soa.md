## 3. AoS → SoA (the core move of data-oriented design)

```csharp
// ✗ AoS: batch-processing one attribute drags every unrelated field into cache. This example is a List of class
//   instances, AoS plus pointer chasing; a true AoS baseline is an array of structs. The pointer hop alone: summing
//   Tuple<int,int>[] against ValueTuple<int,int>[] (Windows x64 Mono and IL2CPP Master players) cost 1.15-1.2x at
//   100 elements, 2.5-3.0x at 4 million in allocation order and 18-23x after shuffling the references.
class Unit { public Vector3 pos; public float hp; public int state; public string name; }
List<Unit> units;                       // plus an object header and a pointer hop per element

// ✓ SoA (struct of arrays): scan only the columns you use, sequentially, with the prefetcher at full speed
struct Units {
    public Vector3[] pos;               // the position system touches only these two columns
    public float[]   hp;
    public int[]     state;
    public string[]  name;              // cold data isolated, not polluting cache; still a reference array the GC
                                        //   marks through (only unmanaged-element arrays are pointer-free, skipped)
}
// Where the gain comes from, for a pass that reads the touched columns element by element: every byte of each
//   loaded line is used and the pointer hops are gone (a pass or random access using the whole record favors AoS);
// it is also the prerequisite for SIMD across elements (L4): the same field of several elements per vector
//   (per-component float arrays or AoSoA blocks, not Vector3[]). Mono does not auto-vectorize; IL2CPP only through
//   clang (not MSVC) once null and bounds checks are gone. Burst vectorized x, y, z float arrays 8 per iteration
//   on AVX2 and kept float3/float4 AoS loops at one element per iteration; plain-float AoS loops reading 3
//   fields to one output, or scaling all, vectorized on X64_SSE4 and AVX2, 2.3-6.4x over float3; updating two
//   3-float groups in place, plain-float or Vector3 loops form interleaved groups on AVX2 only (not X64_SSE4), 2.0x
//   slower than float3 in L1 and 1.5x in L2. SoA ran 2.3-10.5x faster than every AoS form in L1 (float3: 2.7x on
//   X64_SSE4, 5.2x on AVX2) and 1.6-2.8x in L2 (Burst 2.0.0, Windows x64 Mono players, i7-5930K).
// The Unity equivalent: ECS archetype chunks / NativeArray — the same idea, engineered.
```

When it applies, per access pattern and backend, and hot/cold splits: [when SoA pays](soa-when-it-pays.md).

**Hybrid AoSoA** (blocks of 4 or 8 elements per field, `struct { float4 px, py, pz, vx, vy, vz; }` or `fixed float px[8]`) serves code that needs both SIMD width and random access to whole elements. Burst asm (6000.6.11f1; X64_SSE2, X64_SSE4, AVX2, ARMV8A): `fixed float[8]` blocks unroll to one 256-bit op per field on AVX2, `float4` blocks stay 128-bit (also on AVX2), AoS `float3` stays one element per iteration on every target. Timed (particle update, one thread, i7-5930K), both block forms cost 1.1-1.5x SoA's time in Burst and ran at about the same speed, so `float4` blocks are enough; on IL2CPP `fixed float[8]` blocks walked through a pointer were the fastest managed layout (unsafe code). SoA arrays in a struct passed by `ref` to a static `[BurstCompile]` method get overlap checks for every array pair and vectorize only from 20-32 elements; as job fields they do not. Entities chunks hold SoA per component type within 16 KiB.
