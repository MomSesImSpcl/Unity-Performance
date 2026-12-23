### Engine-supplied batch Job APIs (parallelism without writing a Job yourself)

| API | Replaces | Situation |
|-----|------|------|
| `RaycastCommand.ScheduleBatch` | A loop of Physics.Raycast | Many rays per frame (vision, bullets, landing points); tune its `minCommandsPerJob` and `maxHits` parameters |
| `OverlapSphereCommand` and friends (2022.2+) | A loop of Overlap calls | Batched range queries |
| `SpherecastCommand`, `BoxcastCommand`, `CapsulecastCommand`, `ClosestPointCommand` | A loop of shape casts or `ClosestPoint` calls | Batched shape queries |
| `Unity.AI.Navigation.LowLevel.NavWorld` | Synchronous pathfinding; `Experimental.AI.NavMeshQuery` (obsolete: warnings, no automatic migration) | Many path or reachability queries per frame, in jobs (below) |
| Physics 2D Multithreading settings | — | 2D physics only: its Project Settings have a Multithreading group; the 3D Physics settings have no multithreading setting; [Physics Core 2D](../physics/physics-core-2d.md) creates bodies and shapes from jobs |

**Procedural meshes** (1,000,000 vertices, position and normal; 6000.7.1f1 IL2CPP Master, i7-5930K, GTX 1080 Ti, D3D12; same order on CoreCLR and at 160,000):
- **Built once**: `Mesh.AllocateWritableMeshData`, a Burst job, `Mesh.ApplyAndDisposeWritableMeshData`: 6.0 ms, against 10.6 ms for a Burst job plus `SetVertexBufferData` and 84 ms plus 48 MB of garbage for `Vector3[]` arrays.
- **Deformed every frame**: a compute shader writing the mesh's own vertex buffer (`vertexBufferTarget |= GraphicsBuffer.Target.Raw`, one cached `GetVertexBuffer()`): 0.27 ms per frame. Where the CPU needs the result (collision, gameplay) or compute is missing: Burst plus `SetVertexBufferData` (8.6 ms), not a MeshData rebuild (10.7 ms: it replaces the whole mesh, indices included).

Other engine APIs that work with jobs or native arrays: `ParticleSystemJobs.IJobParticleSystem`, `Animations.IAnimationJob` (animation C# jobs), `Rendering.AsyncGPUReadback`, `Texture2D.GetPixelData` (pixels as a `NativeArray`).

**`NavWorld` in jobs**: get `NavWorld.GetDefaultWorld()` once, keep it and `Dispose` it when done (handles fetched only for `AddDependency` too) instead of requesting one every frame. Queries without pathfinding need only the world; a path search keeps its state in a `NavQueryBuffer` (`maxNodesToVisit`, default 1024; a search that visits more returns a partial path): one buffer per concurrent search. Slice long searches: `BeginFindPath`, `ContinueFindPath` with a node cap per call while the status is in progress, then `EndFindPath` and `GetResultFromFindPath`. After `Schedule`, call `world.AddDependency(handle)` so NavMesh data does not change while the job reads it, and check `handle.IsCompleted` next frame instead of completing at once. It pays off for many queries per frame; for a few agents `NavMeshAgent` is simpler.
