# PF1: Grid paths, flow fields and crowds with one goal

- URL: own measurements and tests; public pages per finding
- Retrieved: 2026-12-27; Unity 6000.7.1f1
- License: own code
- Status: done

Setup: Windows 10 x64 release players (IL2CPP Master, CoreCLR), i7-5930K, GTX 1080 Ti (driver 32.0.15.7640), D3D12, 32 GB; Unity 6000.7.1f1, URP 17.7. Garbage is counted on CoreCLR: an IL2CPP release player reads only the growth of its heap, which hides small garbage. Burst jobs with the printed `GridMap`, `GridEdit`, `GridSearch` and `Horde`; no other Unity work in the scene. Tables: `numbers/paths.md`.

## Findings

### PF1-F01: A* over byte arrays with link bits, a bucket queue and search numbers finds the cheapest path, and only legal steps
- Claim: same cost as a plain Dijkstra, the same "no way", no step through a wall or across a blocked corner.
- Conditions: integer costs, 10 and 14 per step plus the extra cost of the cell.
- Evidence: test in both players: 400 random maps, 1,255 paths, 201 goals without a way, 0 differences.

### PF1-F02: Region numbers answer "is there a way" at once; without them an impossible goal costs a search of the whole area
- Evidence: `numbers/paths.md`, columns "goal without a way" and "the same with the region test".

### PF1-F03: Compared with the NavMesh, the kind of map decides
- Claim: rooms: `NavMesh.CalculatePath` needs less than half the time of the grid. A wall on every fifth cell: the grid is several times as fast, and `NavMesh.CalculatePath` gave 71 of 200 paths back as incomplete although there was a way.
- Conditions: 256 x 256 m, agent radius 0.25 m, voxel 0.125 m, 200 pairs with a way between them.
- Evidence: `numbers/paths.md`, "One path". The search of `CalculatePath` ends after a number of nodes; `NavWorld` with 65,535 nodes is the last column.

### PF1-F04: One flow field costs as much as ten to twenty paths between walls and hundreds or more on open ground
- Conditions: open ground lets A* walk almost straight to the goal, a field always covers the whole map.
- Evidence: `numbers/paths.md`, "Flow field".

### PF1-F05: Units with one goal never all arrive unless a unit may stop at others that stand
- Claim: 100 `NavMeshAgent`s that started within 6 m of their goal: none had arrived after 25 s. With the rule "touches one that stands, and no closer to the goal for a second" 1,000 and 10,000 units of the printed `Horde` all stopped walking, none in a wall; 73 of the 10,000 were still pushed about by their neighbors at the end.
- Conditions: agent radius 0.4 m, stopping distance 0, high quality avoidance; the horde 300 s at 30 steps per second. Tried and dropped: touch alone (queues at doors stopped for good), no progress alone (units behind the crowd stopped), a circle around the goal that grows with the number of units (never filled next to walls).
- Evidence: `numbers/paths.md`, "Crowd with one goal".

### PF1-F06: The result of a horde step does not depend on threads, because every unit reads old positions and writes only its own new one
- Evidence: follows from the code of the two jobs; not tested on its own.

### PF1-F07: A new path when the target has moved by a tenth of its distance
- Claim: the direction to the target is then at most asin(0.1) = 5.7 degrees off on open ground; the number of requests falls with the distance.
- Conditions: open ground. Between walls the old path can lead through another door; it still ends near the target.
- Evidence: geometry, no measurement.

### PF1-F08: Own movement on a NavMesh with `NavWorld`
- Claim: `MoveLocation` gives the reachable place next to the wish and stops at the edge; `GetEdgesAndNeighbors` gives the edges of a polygon, its neighbours and which edge belongs to which neighbour, NavMesh Links included; `GetPortalPoints` gives the shared edge of two polygons.
- Evidence: [Unity.AI.Navigation.LowLevel.NavWorld.MoveLocation](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Unity.AI.Navigation.LowLevel.NavWorld.MoveLocation.html), [Unity.AI.Navigation.LowLevel.NavWorld.GetEdgesAndNeighbors](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Unity.AI.Navigation.LowLevel.NavWorld.GetEdgesAndNeighbors.html), [Unity.AI.Navigation.LowLevel.NavWorld.GetPortalPoints](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Unity.AI.Navigation.LowLevel.NavWorld.GetPortalPoints.html). Documentation only, not measured.
