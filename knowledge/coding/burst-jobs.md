# Heavy calculations over many elements: Burst, jobs, SIMD

Read this whole page before you write the code. Where it applies: large volumes of **homogeneous** computation — batched raycasts and pathfinding, procedural mesh generation, large-scale unit simulation, custom particle and cloth simulation, image and data processing. Also grids (heat, fluids, influence maps, flow fields) and crowds (boids, flocking, thousands of agents). Move numeric heavy lifting into a `[BurstCompile]` Job with `Unity.Mathematics` (float4 / math.xxx), and Burst vectorizes automatically with per-platform SIMD (including NEON; the Web target has none). Use Burst for SIMD work. On Mono and IL2CPP, `Vector<T>` and plain C# loops stay scalar apart from a few cases ([SIMD without Burst](managed-simd.md)).

## Which form to use

- **A few microseconds of work**: a single small computation isn't worth turning into a Job: an empty job costs about 0.15 µs with `Run()` and about 3 µs with `Schedule().Complete()` while the workers are awake ([numbers](../../numbers/jobs.md#dispatch-cost)). Keep work of a few microseconds in `Run()` or a direct Burst call; schedule parallelizable work large enough to repay the dispatch, measured on the shipping backend.
- **A light loop over about 10,000 elements**: `IJobFor.Run(n)` or a direct `[BurstCompile]` call. A copy of 10,000 floats was 2.6-3x faster this way than spread over threads with the best of three batch sizes ([numbers](../../numbers/jobs.md#batch-size)). A direct call runs in Burst only if the method is static and non-generic and its non-generic type also has `[BurstCompile]`; anything else silently stays managed ([calling Burst](burst-compiler.md#calling-burst-from-managed-code)).
- **Heavier work per element, or many more elements**: `IJobFor.ScheduleParallel` or `IJobParallelFor` with a fitting [batch size](#schedule-and-complete). Loops that mostly move memory can be faster on fewer threads ([scaling limits](jobs-scheduling.md#scaling-limits)).
- **Nothing waits for the result this frame** ([collected in a later frame](#schedule-and-complete)): one `IJob.Schedule()` over the whole grid. The same gas step split into rows with `ScheduleParallel` (16 or 32 rows per batch) cost the main thread the same but took about 3 times the processor time over all threads (512 x 512 and 4 times as many cells, 20 steps a second, IL2CPP and CoreCLR players, Windows x64). Split it only when one worker is not done before the next step is due.
- **Raycasts, overlap checks, path queries, moving many Transforms, meshes**: the engine has ready batch jobs: [engine APIs](jobs-engine-apis.md).
- **Work that cannot be a job**: [spread it over frames, a background thread or a lower rate](main-thread-slicing.md).

## Example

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

`float3` keeps the example short; for a hot loop store x, y and z as separate arrays (next section), and give work this light larger batches than 64 ([batch size](#schedule-and-complete)).

## SIMD: loops that Burst can vectorize

- **Prerequisite: contiguous SoA data** (see [AoS → SoA](data-layout.md#array-of-structs-or-one-array-per-field-aos-soa)), otherwise gather overhead can eat the gain. Store x, y and z as separate arrays, or as `float4` packs in which one `float4` holds the x of four elements (not one `float4` per element): `float3` array-of-struct loops do not vectorize across elements. Array of structs must stay: [which fields](burst-vectorize.md#array-of-structs-which-fields).
- **Counter**: a unit-step `int` counter bounded by a count computed before the loop. `i += 2`, `i += 3` and `while (p < end)` pointer walks stay scalar; a short fixed inner loop inside a per-element loop blocks the outer loop until written out.
- **Loop body**: keep the inner loop branch-free or use `math.select`, keep data contiguous in a NativeArray, and keep iterations independent so they can be parallelized. Writing only some elements: [conditional stores](burst-vectorize.md#conditional-stores).
- **Early exits**: searches vectorize only when LLVM sees the memory size and a constant maximum bound (`static readonly` arrays, `math.min(n, C)`-capped stack buffers); otherwise write multi-vector compares with `math.any` by hand.
- **Reductions**: float reductions stay one serial chain in the default float mode on x86 (an in-order reduction on ARM): use several `float4` accumulators or `FloatMode.Fast` where the order may change. Fast also removes checks written with `math.isfinite`, `math.isinf` or `x != x`, and `FloatMode.Deterministic` turns loop vectorization off ([float modes](burst-compiler.md#float-modes)). Integer sums and bit counts: [reductions](burst-vectorize.md#reductions-and-bit-counts).
- **Aliasing**: keep hot loops in the job's `Execute` or in helpers Burst inlines. Raw pointers: mark written pointers `[NoAlias]` when they cannot overlap, copy struct-held pointers into locals ([why, and helpers that are not inlined](burst-vectorize.md#aliasing)). In a static `[BurstCompile]` method, never pass a non-inlined helper one `NativeArray` (or other struct that holds a pointer) and one raw pointer that can overlap: [wrong results](burst-vectorize.md#wrong-results-burst-helper-called-from-a-static-method).
- **Math**: `Unity.Mathematics` instead of `Mathf` and `Vector3`: [Burst math](burst-math.md).
- **Short arrays**: size them in multiples of the vector width: [loop tails](burst-vectorize.md#short-arrays-and-loop-tails).
- **Check it**: confirm the vector instructions of every hot loop in the Burst Inspector ([how to read it](vectorization-diagnostics.md)). If you time it, do so in a player: the Editor runs Mono with Burst safety checks on by default.

## Schedule and complete

- **Result not needed this frame: collect it in a later frame.** Schedule, call `JobHandle.ScheduleBatchedJobs()`, let the frame go on and call `Complete()` only when the next step is due (simulations with a fixed rate, path finding, influence maps). `Complete()` right after `Schedule()` holds the main thread until the whole job is done.
  - Trade-off: the game reads the previous result, one step old. Not for a result this frame depends on (a hit, a position drawn now).
  - Two buffers: the job writes one, the game reads the other, swap after `Complete()`. Collect changes from the game (a new wall, a new source) and apply them before the next `Schedule()`.
  - `Allocator.Persistent`, since `TempJob` memory must be disposed within four frames. In `OnDestroy` call `Complete()` first, then dispose.
- **Complete as late as the result allows**: when the result is needed this frame, schedule as soon as the inputs are ready and complete as late as possible (for example in LateUpdate); otherwise collect it in a later frame. In 6.6 `Schedule` only queues the job locally: workers see it after `JobHandle.ScheduleBatchedJobs()` or when something completes it, so to let jobs run in parallel with main-thread work call `ScheduleBatchedJobs()` once after scheduling a group and before long main-thread work, not after every job in a loop.
- **Batch size** (the `64` in the example): small batches spread uneven work, large ones cut per-batch cost; start at 1 and raise it until the gain stops. On asymmetric cores (Apple performance and efficiency cores) keep many more batches than workers: about one batch per worker is a static split, and the job waits for workers on slower cores. Light work wants large batches: of the three sizes tested on a 10,000-float copy, 1,024 per batch was fastest and 64 slowest ([numbers](../../numbers/jobs.md#batch-size)).
- **Dependencies**: chain dependencies with `JobHandle` (`job2.Schedule(dependsOn: h1)`) rather than completing one and then scheduling the next. Only the main thread schedules and completes jobs; completing the last job of a chain completes the whole chain.

## Data and safety

- Data goes only into **Unity.Collections containers such as NativeArray/NativeList** (unmanaged memory, safe across threads). Choose `Allocator.TempJob` (≤4 frames) or `Persistent` by lifetime, and **you must Dispose when done**: the Editor reports leaks, Development players log "Leak Detected" at quit, other players nothing. Which allocator, and its limits: [containers](jobs-containers.md).
- **Read-only inputs**: marking read-only data `[ReadOnly]` lets multiple Jobs read it in parallel.
- **Writing a whole row or any index**: To let a parallel job write any index of a container, mark the field `[NativeDisableParallelForRestriction]` (the Unity 6 e-book wrongly names `[NativeDisableContainerSafetyRestriction]`).
- **Safety checks run only in the Editor**: in players a race, an out-of-range write or a use after `Dispose` passes silently ([containers](jobs-containers.md#native-or-unsafe)). Run every job in the Editor with the checks on.
- **No managed objects**: no classes, `new` arrays, strings or changing statics in Burst code; no `catch`, and a `throw` aborts players unless it is guarded with `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]`: [what Burst code may contain](burst-compiler.md#what-burst-code-may-contain).
- **[HARD RULE] No I/O inside jobs**: no file reads/writes, no network send/receive. Blocking calls stall a worker thread and waste the cores the job system exists to fill; call async APIs from the main thread or use ordinary C# threads for I/O.
- **Random numbers**: one generator per index with `Random.CreateFromIndex(index)`, never one copied into parallel jobs: [random numbers](burst-math.md#random-numbers).
- **Several threads writing counters or sums next to each other**: [false sharing](false-sharing.md).

## Open only if

- you schedule jobs from many places, split work over many cores or check where jobs wait: [workers and scaling](jobs-scheduling.md)
- you call Burst code directly from C#, use function pointers or change the float mode: [Burst code and its settings](burst-compiler.md)
- a Burst loop does not vectorize: [see why](vectorization-diagnostics.md); to have the compiler check it, `Loop.ExpectVectorized()` in [Burst build settings](burst-build-settings.md#compile-time-check-loopexpectvectorized)
- you build bit masks from bytes, take a dot product, minimum or maximum across lanes, or write SIMD instructions by hand: [Burst intrinsics](burst-intrinsics.md)
