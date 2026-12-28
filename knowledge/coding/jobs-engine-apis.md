# Engine APIs that run as jobs: raycasts, overlap checks, Transforms, path queries, meshes

Parallel work without writing the job yourself. Own jobs: [heavy calculations](burst-jobs.md).

## Batched queries

| API | Replaces | Situation |
|-----|------|------|
| `RaycastCommand.ScheduleBatch` | A loop of Physics.Raycast | Many rays per frame (vision, bullets, landing points); tune its `minCommandsPerJob` and `maxHits` parameters |
| `OverlapSphereCommand` and friends (2022.2+) | A loop of Overlap calls | Batched range queries |
| `SpherecastCommand`, `BoxcastCommand`, `CapsulecastCommand`, `ClosestPointCommand` | A loop of shape casts or `ClosestPoint` calls | Batched shape queries |
| `Unity.AI.Navigation.LowLevel.NavWorld` | Synchronous pathfinding; `Experimental.AI.NavMeshQuery` (obsolete: warnings, no automatic migration) | Many path or reachability queries per frame, in jobs (below) |
| Physics 2D Multithreading settings | — | 2D physics: its Project Settings have a Multithreading group; 3D physics has only a choice between multi-threaded and single-threaded simulation ([simulation threading](physics-settings.md#simulation-mode-manual-steps-and-games-without-physics)); [Physics Core 2D](physics-core-2d.md) creates bodies and shapes from jobs |

Other engine APIs that work with jobs or native arrays: `ParticleSystemJobs.IJobParticleSystem`, `Animations.IAnimationJob` (animation C# jobs), `Rendering.AsyncGPUReadback`, `Texture2D.GetPixelData` (pixels as a `NativeArray`).

## Many Transforms

- **Moving many Transforms**: `IJobParallelForTransform` over a `TransformAccessArray`. For root objects that get a new position every frame it took half the time of a plain main-thread loop over a `Transform[]` on Mono and the same time on IL2CPP; copying positions to a `NativeArray`, a Burst loop and copying back was slower than the job on both ([numbers](../../numbers/jobs.md#transforms)). Deep hierarchies and rotations were not measured.
- `Schedule` runs a shared root on one thread; `ScheduleReadOnly` skips sorting and filtering: check `isValid`. Each property is a native call: use `Get/SetPositionAndRotation`.
- **`TransformHandle`** (`GetTransformHandle`) is no faster: a Burst loop over handles on the main thread took twice as long as a plain `Transform[]` loop on IL2CPP and about as long on Mono, likely because each get and set is still a native call. Use it to keep transforms in native containers for Burst-only code, not for speed.
- **Never touch a `TransformHandle` inside a job**: Release players run it without an error (a data race). A Mono Development player threw `UnityException: Internal_GetPosition can only be called from the main thread`, and after `Run()` its later main-thread `Transform.position` reads threw too.

## Procedural meshes

- **Built once**: `Mesh.AllocateWritableMeshData`, a Burst job, `Mesh.ApplyAndDisposeWritableMeshData`. Slower: a Burst job plus `SetVertexBufferData`; far slower and with garbage: `Vector3[]` arrays ([numbers](../../numbers/jobs.md#procedural-meshes), measured at 160,000 and 1,000,000 vertices).
- **Deformed every frame**: a compute shader writing the mesh's own vertex buffer (`vertexBufferTarget |= GraphicsBuffer.Target.Raw`, one cached `GetVertexBuffer()`). Where the CPU needs the result (collision, gameplay) or compute is missing: Burst plus `SetVertexBufferData`, not a MeshData rebuild (it replaces the whole mesh, indices included).

## Path queries: `NavWorld` in jobs

**`NavWorld` in jobs**: get `NavWorld.GetDefaultWorld()` once, keep it and `Dispose` it when done (handles fetched only for `AddDependency` too) instead of requesting one every frame. Queries without pathfinding need only the world; a path search keeps its state in a `NavQueryBuffer` (`maxNodesToVisit`, default 1024; a search that visits more returns a partial path): one buffer per concurrent search. Slice long searches: `BeginFindPath`, `ContinueFindPath` with a node cap per call while the status is in progress, then `EndFindPath` and `GetResultFromFindPath`. After `Schedule`, call `world.AddDependency(handle)` so NavMesh data does not change while the job reads it, and check `handle.IsCompleted` next frame instead of completing at once. It pays off for many queries per frame; for a few agents `NavMeshAgent` is simpler.

**Own movement on a NavMesh** (thousands of units, own avoidance): keep a `NavLocation` per unit and move it with `MoveLocation`, many with `MoveLocations`: the result stays on the surface and stops at its edge. Walls for the avoidance: the edges from `GetEdgesAndNeighbors` that no polygon in `neighbors` belongs to (`edgeIndices` says which edge; a NavMesh Link is in the list too, `GetNodeType` tells it apart). Corners of a path inside a job: `GetPortalPoints` for each pair of polygons, then pull the path tight; the next two or three corners are enough, the rest is outdated before the unit gets there.
