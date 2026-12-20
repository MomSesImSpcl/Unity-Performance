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
    public string[]  name;              // cold data isolated, not polluting cache
}
// Where the gain comes from: 100% cache-line utilization plus the elimination of pointer hops;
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

When it applies: **bulk, homogeneous, column-processed** data (units, particles, orders, market quotes). Don't SoA scattered business objects — the readability cost isn't worth it. SoA is a per-access-pattern choice: split fields processed apart or searched (keep search keys such as times or ids in their own array); keep fields always used together (x, y, z) in one struct unless the loop vectorizes across elements, since splitting them costs three cache lines per element; data with frequent insertion and deletion fits plain SoA poorly. For particles the backend decides (Windows x64 players, i7-5930K): a full-field pass was faster over a lean struct in Mono and IL2CPP (SoA 1.2-1.75x slower; IL2CPP SoA pays 7 null and bounds checks per particle against 1), while in Burst SoA beat AoS `float3` 1.4-4.5x. Passes over 1 or 2 of 6 fields are where SoA pays: in Burst 3-12x over the lean struct and 8-20x over a 64-byte record; on IL2CPP at most 2.3x (one-field read 1.3-2.3x at every size, two-field update 1.8x in DRAM and within 15% in cache, where pointer blocks of 4 were faster still); on Mono never against the lean struct (two-field update about 6 ns per particle in every layout, one-field read 0.61-1.0x the lean struct's speed).

The generalization of hot/cold separation: store hot fields (touched every frame) apart from cold ones (touched occasionally). The smaller the hot struct, the more elements fit in a cache line.
