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
// it is also the prerequisite for SIMD (L4).
// The Unity equivalent: ECS archetype chunks / NativeArray — the same idea, engineered.
```

When it applies: **bulk, homogeneous, column-processed** data (units, particles, orders, market quotes). Don't SoA scattered business objects — the readability cost isn't worth it.

The generalization of hot/cold separation: store hot fields (touched every frame) apart from cold ones (touched occasionally). The smaller the hot struct, the more elements fit in a cache line.
