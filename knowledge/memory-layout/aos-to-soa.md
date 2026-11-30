## 3. AoS → SoA (the core move of data-oriented design)

```csharp
// ✗ AoS (array of structs): batch-processing one attribute drags every unrelated field into cache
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
