# Job System / Burst / ECS: moving heavy computation off the main thread and vectorizing it

Where it applies: large volumes of **homogeneous** computation — batched raycasts and pathfinding, procedural mesh generation, large-scale unit simulation, custom particle and cloth simulation, image and data processing. A single small computation isn't worth turning into a Job: in Burst 2.0.0 Windows x64 Mono and IL2CPP Master players (AVX2 code, i7-5930K, workers awake) an empty job cost 0.14-0.16 µs with `Run()` and 2.8-2.9 µs with `Schedule().Complete()`. Keep work of a few microseconds in `Run()` or a direct Burst call; schedule parallelizable work large enough to repay the dispatch, measured on the shipping backend.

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
- **Batch size** (the `64` above): small batches spread uneven work, large ones cut per-batch cost; start at 1 and raise it until the gain stops. Light work wants large batches: in those players a 10,000-float copy took 4.39-4.49 µs with `ScheduleParallel(n, 1024).Complete()`, 5.33-5.87 µs at 256 and 6.18-6.37 µs at 64, all slower than `IJobFor.Run(n)` (1.69-1.72 µs) or a direct `[BurstCompile]` call (1.44-1.46 µs).
- **Don't Complete on the same frame**: after scheduling, let it run in parallel with rendering and collect the result in LateUpdate or the next frame — that's how you actually get the parallel benefit.
- For bulk Transform operations use `IJobParallelForTransform` + `TransformAccessArray`.
- **[HARD RULE] No I/O inside jobs**: no file reads/writes, no network send/receive. Blocking calls stall a worker thread and waste the cores the job system exists to fill; call async APIs from the main thread or use ordinary C# threads for I/O.
- **[DEFAULT] `Native*` collections over their `Unsafe*` twins** (`NativeList` vs `UnsafeList`, `NativeHashMap` vs `UnsafeHashMap`): only `Native*` run the disposal and thread-safety checks (in the Editor only). Use the `Unsafe*` twin where the `Native*` wrapper cost shows in a Burst profile or in managed player code, accepting the lost safety checks. Per-frame scratch data uses `Allocator.Temp` (freed automatically at the end of the frame or job; can't be passed into jobs; not free in Burst). Checks, wrapper and Temp costs: [Native and Unsafe containers](native-containers.md).
