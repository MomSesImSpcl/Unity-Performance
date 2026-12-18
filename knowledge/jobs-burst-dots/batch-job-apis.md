### Engine-supplied batch Job APIs (parallelism without writing a Job yourself)

| API | Replaces | Situation |
|-----|------|------|
| `RaycastCommand.ScheduleBatch` | A loop of Physics.Raycast | Many rays per frame (vision, bullets, landing points); tune its `minCommandsPerJob` and `maxHits` parameters |
| `OverlapSphereCommand` and friends (2022.2+) | A loop of Overlap calls | Batched range queries |
| `SpherecastCommand`, `BoxcastCommand`, `CapsulecastCommand`, `ClosestPointCommand` | A loop of shape casts or `ClosestPoint` calls | Batched shape queries |
| `Experimental.AI.NavMeshQuery` | Synchronous pathfinding | Obsolete in 6.6 ("Use NavWorld instead"): use `Unity.AI.Navigation.LowLevel.NavWorld` |
| Physics 2D Multithreading settings | — | 2D physics only: its Project Settings have a Multithreading group; the 3D Physics settings have no multithreading setting |

Other engine APIs that work with jobs or native arrays: `Mesh.AllocateWritableMeshData` (mesh data jobs), `ParticleSystemJobs.IJobParticleSystem`, `Animations.IAnimationJob` (animation C# jobs), `Rendering.AsyncGPUReadback`, `Texture2D.GetPixelData` (pixels as a `NativeArray`).
