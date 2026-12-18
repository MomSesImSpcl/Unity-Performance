# Job System / Burst / ECS: moving heavy computation off the main thread and vectorizing it

Where it applies: large volumes of **homogeneous** computation — batched raycasts and pathfinding, procedural mesh generation, large-scale unit simulation, custom particle and cloth simulation, image and data processing. A single small computation isn't worth turning into a Job (scheduling has its own overhead; rule of thumb: consider it only when the main-thread cost exceeds 0.5 ms and the work is parallelizable).

## 1. C# Job System (multithreading without touching thread primitives)

```csharp
using Unity.Jobs;
using Unity.Collections;
using Unity.Burst;
using Unity.Mathematics;

[BurstCompile]
struct DistanceJob : IJobParallelFor
{
    [ReadOnly] public NativeArray<float3> positions;
    public float3 origin;
    public NativeArray<float> distances;   // each index writes only its own slot → naturally race-free

    public void Execute(int i) => distances[i] = math.distance(positions[i], origin);
}

// Scheduling (main thread):
var job = new DistanceJob { positions = pos, origin = o, distances = dist };
JobHandle h = job.Schedule(pos.Length, 64);   // 64 = items per batch
// …the main thread can do other work first…
h.Complete();                                  // wait only where you need the result
```

Key points:

- Data goes only into **Unity.Collections containers such as NativeArray/NativeList** (unmanaged memory, safe across threads). Choose `Allocator.TempJob` (≤4 frames) or `Persistent` by lifetime, and **you must Dispose when done** (leaks are reported by the safety checks).
- Marking read-only data `[ReadOnly]` lets multiple Jobs read it in parallel; chain dependencies with `JobHandle` (`job2.Schedule(dep: h1)`) rather than completing one and then scheduling the next.
- **Don't Complete on the same frame**: after scheduling, let it run in parallel with rendering and collect the result in LateUpdate or the next frame — that's how you actually get the parallel benefit.
- For bulk Transform operations use `IJobParallelForTransform` + `TransformAccessArray`.
- **[HARD RULE] No I/O inside jobs**: no file reads/writes, no network send/receive. Blocking calls stall a worker thread and waste the cores the job system exists to fill; call async APIs from the main thread or use ordinary C# threads for I/O.
- **[DEFAULT] `Native*` collections over their `Unsafe*` twins** (`NativeList` vs `UnsafeList`, `NativeHashMap` vs `UnsafeHashMap`): only `Native*` run the disposal and thread-safety checks (in the Editor only). Use the `Unsafe*` twin where the `Native*` wrapper cost shows in a Burst profile or in managed player code, accepting the lost safety checks. Per-frame scratch data uses `Allocator.Temp` (freed automatically at the end of the frame or job; can't be passed into jobs; not free in Burst). Checks, wrapper and Temp costs: [Native and Unsafe containers](native-containers.md).
