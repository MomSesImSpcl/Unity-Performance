### Engine-supplied batch Job APIs (parallelism without writing a Job yourself)

| API | Replaces | Situation |
|-----|------|------|
| `RaycastCommand.ScheduleBatch` | A loop of Physics.Raycast | Dozens to hundreds of rays per frame (vision, bullets, landing points) |
| `OverlapSphereCommand` and friends (2022.2+) | A loop of Overlap calls | Batched range queries |
| `NavMeshQuery` (experimental) | Synchronous pathfinding | Batched pathfinding |
| Physics multithreaded solver | — | Turn it on directly in Project Settings |
