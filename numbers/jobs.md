# Numbers: jobs, containers, Transforms, false sharing

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Burst 2.0.0, Windows x64 Mono and IL2CPP Master players (AVX2 code), i7-5930K.

## Dispatch cost

- A single small computation isn't worth turning into a Job: in Burst 2.0.0 Windows x64 Mono and IL2CPP Master players (AVX2 code, i7-5930K, workers awake) an empty job cost 0.14-0.16 µs with `Run()` and 2.8-2.9 µs with `Schedule().Complete()`.

## Batch size

Rule: [heavy calculations](../knowledge/coding/burst-jobs.md#schedule-and-complete).

- Light work wants large batches: in those players a 10,000-float copy took 4.39-4.49 µs with `ScheduleParallel(n, 1024).Complete()`, 5.33-5.87 µs at 256 and 6.18-6.37 µs at 64, all slower than `IJobFor.Run(n)` (1.69-1.72 µs) or a direct `[BurstCompile]` call (1.44-1.46 µs).

## Workers and scaling

- By default the job system keeps one worker thread per logical processor minus one (12 logical processors, 6 cores with SMT: 11 workers in Mono and IL2CPP release players on Windows x64; other platforms and big.LITTLE not checked).
- Threads share memory bandwidth: a task that splits across 10 threads rarely runs 10x faster; the e-book suggests 5-7x as more realistic, depending on the case.

## Transforms

Figures: 10,000 root Transforms (no renderers, no hierarchy) given a new position each frame, 6000.7.1f1 Windows x64 Release players (IL2CPP Master and Mono), Burst 2.0.0, i7-5930K; 0 B per frame in every variant. Deep hierarchies and rotations were not measured.

- **`IJobParallelForTransform` over a `TransformAccessArray`**: 0.42-0.43 ms on both backends. A plain main-thread loop over a `Transform[]` tied it on IL2CPP (0.42 ms) and took twice as long on Mono (0.84 ms); copying positions to a `NativeArray`, a Burst loop and copying back cost 0.60 ms on IL2CPP and 0.88 ms on Mono.
- **`TransformHandle`** (`GetTransformHandle`): no faster. A Burst loop over handles on the main thread was the slowest variant on IL2CPP (0.89 ms) and tied the managed loops on Mono (0.88 ms), likely because each get and set is still a native call. Use it to keep transforms in native containers for Burst-only code, not for speed.

## Procedural meshes

**Procedural meshes** (1,000,000 vertices, position and normal; 6000.7.1f1 IL2CPP Master, i7-5930K, GTX 1080 Ti, D3D12; same order on CoreCLR and at 160,000):

- **Built once**: `Mesh.AllocateWritableMeshData`, a Burst job, `Mesh.ApplyAndDisposeWritableMeshData`: 6.0 ms, against 10.6 ms for a Burst job plus `SetVertexBufferData` and 84 ms plus 48 MB of garbage for `Vector3[]` arrays.
- **Deformed every frame**: a compute shader writing the mesh's own vertex buffer (`vertexBufferTarget |= GraphicsBuffer.Target.Raw`, one cached `GetVertexBuffer()`): 0.27 ms per frame. Where the CPU needs the result (collision, gameplay) or compute is missing: Burst plus `SetVertexBufferData` (8.6 ms), not a MeshData rebuild (10.7 ms: it replaces the whole mesh, indices included).

## Native containers

- The `NativeList` wrapper: In Burst jobs in Windows x64 Release players (6000.6.11f1, Collections 6.6.0 compiled from package source) this showed no gap (`NativeList`, `UnsafeList` and `NativeArray` reads and `Add` were equal), but managed player code still paid for the wrapper in places: `NativeList` index reads 1.29 against 0.776 ns per element for `UnsafeList` on Mono (equal on IL2CPP Master), `NativeList.Add` 2.86 against 0.854 ns on IL2CPP Master (2.41 against 2.28 on Mono).

## Task.Run against jobs

- Neither route is free from the main thread (heap bytes in Windows x64 Mono and IL2CPP Master players): each `BackgroundThreadAsync()` switch is an unpooled `Task.Run` that copies the main-thread context (about 1.0-1.1 kB per round trip; `MainThreadAsync()` back adds about nothing), and `Task.Run` copies the execution and synchronization context (about 860 B on Mono and 780 B on IL2CPP more than with flow suppressed).
- Jobs against `Task.Run` (same players, i7-5930K, 12 logical CPUs, 11 job workers; managed jobs, Burst not measured): 1,000 `Task.Run` units from the main thread took 4.1x (Mono) and 7.9x (IL2CPP Master) as long as 1,000 jobs scheduled and completed one by one, 17x and 36x as a batch, 12x and 21x as a dependency chain; each task allocated about 1.1 kB, each job 0 B.

## False sharing

- "Below" is the example in [false sharing](../knowledge/coding/false-sharing.md#when-to-pad). The cost depends on the write and the data (Mono and IL2CPP x64, i7-5930K, threads on different physical cores; on hyper-thread siblings no effect): for instance slots in one line `Interlocked.Increment` cost 1.8-3.4x and IL2CPP `Volatile.Write` about 2x, while plain stores and Mono volatile stores barely changed (a plain `counts[i]++` as below 1.1-1.5x in Mono and IL2CPP Release players; Burst keeps that loop's slot in a register and writes it once); for two static fields of one class `Interlocked.Increment` cost 5.1-5.6x and IL2CPP `Volatile.Write` 5.9x (Windows x64 Mono and IL2CPP Master players).
- On the i7-5930K a 64-byte stride was enough (128 B gained nothing; Apple ARM64 not measured).
- Mono and IL2CPP keep a class's statics in one small block next to other runtime allocations; IL2CPP places the blocks of small classes 16 bytes apart in one line, so separate unpadded holder classes cost as much as one class (30.3 against 5.39 ns per contended `Interlocked.Increment` padded, IL2CPP Master; Mono's blocks happened to land on separate lines, not guaranteed).
- Give each static that several threads write its own holder class whose static is a padded explicit-layout struct (size 128, value at offset 64), and keep it out of classes whose other statics are read on hot paths: a `Volatile.Read` loop beside a contended counter in one class slowed 5.3x on Mono and 3.8x on IL2CPP Master.
