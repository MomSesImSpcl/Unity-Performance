# While you write C#

Read the matching page before you write the code, not after. Several can match. Each page names its detail pages and when to open them.

| You write | Read first |
| --- | --- |
| heavy calculations over many elements: grids, simulations, crowds, meshes, images (Burst, jobs, SIMD) | [burst-jobs](burst-jobs.md) |
| code that uses the engine's batch jobs: many raycasts, overlap checks, path queries, moved Transforms, generated meshes | [jobs-engine-apis](jobs-engine-apis.md) |
| long work spread over frames, `Task.Run`, `Awaitable` background work | [main-thread-slicing](main-thread-slicing.md) |
| counters or sums written by several threads | [false-sharing](false-sharing.md) |
| byte or text search, UTF-8 checks, `Vector<T>` outside Burst | [managed-simd](managed-simd.md) |
