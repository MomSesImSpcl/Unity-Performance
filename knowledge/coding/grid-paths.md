# Grid pathfinding: A*, movement range, reachable cells for tower defense, RTS, turn-based and tile worlds

Read this whole page before you write the code. It applies when units walk on cells: tiles, a building grid, hexes made of tiles, chess-like rules, a map that players change. Many units with one goal, hordes, units that stop in a heap: [crowds](crowds.md).

## Grid or NavMesh

- **[NavMesh](navmesh.md)**: free walking on 3D ground, slopes, several floors, few changes of the ground. It gives corners, radius and avoidance; with a grid you write these yourself.
- **Own grid**: the game already thinks in cells (building, digging, turn-based movement), rules per cell decide who may enter, or the ground changes by cells many times per second.
- **Neither**: enemies on a fixed path use waypoints or a spline; a few that walk straight at the player in open ground need no path.
- **Speed decides only at the extremes.** 256 x 256 m with rooms: 225 / 226 µs per path on the grid, 98 / 96 µs with `NavMesh.CalculatePath` (IL2CPP / CoreCLR). A wall on every fifth cell: 151 / 152 against 894 / 886 µs, and 71 of 200 NavMesh paths came back incomplete although there was a way. A few large obstacles suit the NavMesh, very many small ones the grid ([numbers](../../numbers/paths.md)).

## The map

Three arrays by cell index: `Cost` (what play changes), `Links` (one bit per direction a unit may step in) and `Region` (one number per connected area). The search then reads one byte per cell instead of testing eight neighbours, their walls and the border.

- **Ask for the region first.** Different numbers: there is no way, and without this test the search visits everything before it says so (2.7 / 2.6 ms on 256 x 256 cells instead of under 0.001). For a click on a wall or an island take the nearest cell with the unit's own number.
- `Links` and `Region` hold for one kind of unit. Units that swim, fly or are two cells wide need a set of their own; for wide units mark each cell as blocked from which the unit would not fit.
- Costs are integers: 10 straight, 14 diagonal, plus the cell's extra cost, never below 0. A **lower** price (roads) is made by raising all others, else the estimate is wrong and paths are too.

### `GridMap` and `GridEdit`: cells, links, regions

Copy [`templates/GridMap.cs`](../../templates/GridMap.cs) (tests: [`GridPathsTests.cs`](../../templates/GridPathsTests.cs)) unless the project has its own grid. It needs Burst, Collections, Mathematics and "Allow unsafe code" in the assembly.

```csharp
var map = new GridMap(new int2(256, 256));                       // once; all cells open, no extra cost
map.Cost[map.Index(cell)] = GridMap.Blocked;                     // a wall
new GridEdit { Map = map, Min = 0, Max = map.Size - 1 }.Run();   // once for the whole map, before the first search
bool way = map.Region[a] != 0 && map.Region[a] == map.Region[b];

// After every batch of changes to Cost. Min and Max: the changed cells, both included.
JobHandle edit = new GridEdit { Map = map, Min = min, Max = max }.Schedule(searches);
```

| `GridMap` | |
| --- | --- |
| `Size` | `int2`, number of cells |
| `Cost` | `NativeArray<byte>`, the only array the game writes: extra cost to enter a cell, 0 to 254; `GridMap.Blocked` (255): wall |
| `Links` | `NativeArray<byte>`, bit d: a unit may step from here in direction d. Diagonal only when both sides are open: no cutting of corners |
| `Region` | `NativeArray<int>`, equal numbers: a way exists; 0: wall. An edit can change all numbers, so do not keep them |
| `GridMap.Direction(d)`, `Step(d)` | direction 0 east, 1 north-east, 2 north ... 7 south-east: odd is diagonal, `d ^ 4` is the opposite; as `int2` and as difference of the index |
| `Index(cell)`, `Cell(index)` | `int2` to index and back, without a test of the border |
| `Dispose()` | when no job uses the map any more |

## The search

A* over arrays, in a Burst job. One path through rooms and doors: 58 µs on 128 x 128 cells, 225 / 226 on 256 x 256, 3,919 / 3,900 on 1,024 x 1,024; on open ground 8.4 µs on 256 x 256 (IL2CPP / CoreCLR). In managed code the same method takes 1.2 to 2.0 times as long.

- **Bucket queue instead of a heap**: with small integer costs an open cell is never more than two of the dearest steps ahead, so a ring of lists by cost replaces the priority queue. `float` costs: the [binary heap](sorting-queues.md).
- **Nothing is cleared between searches**: each cell holds the number of the search that touched it last.
- One `GridSearch` per worker thread that searches (16 bytes per cell), not one per unit. Many requests in one job: a list of requests, handled one after another; the results are read in a later frame.

### `GridSearch`: A* and movement range (cells a unit can reach)

Copy [`templates/GridSearch.cs`](../../templates/GridSearch.cs) (tests: [`GridPathsTests.cs`](../../templates/GridPathsTests.cs)) unless the project has its own search. It needs `GridMap.cs`.

```csharp
[BurstCompile]
struct PathJob : IJob                                            // new GridSearch(map.Cost.Length) once per lane
{
    [ReadOnly] public GridMap Map;
    public GridSearch Search;                                    // one search at a time
    public int Start, Goal;
    public NativeList<int> Path;                                 // from the goal back to the start, both included; empty: no way

    public void Execute()
    {
        Path.Clear();
        if (Map.Region[Start] == Map.Region[Goal] && Search.Run(Map, Start, Goal) >= 0) Search.Path(Map, Start, Goal, Path);
    }
}
```

- `Run(map, start, goal, limit, toStart)`: with `goal >= 0` the cheapest way there, returns the goal or -1. With `goal` -1 it visits every cell that costs at most `limit`. `toStart: true`: the units walk towards start ([flow field](crowds.md)), so each step pays for the cell nearer to it.
- **`start` must lie inside the map, and the map must not have more cells than the search was made for**: raw pointers, nothing checks it.
- `Reached(cell)`, `CostTo(cell)`, `From(cell)` (direction of the last step into this cell) and `Path` read the last search. Ask `Reached` first: other cells hold values of older searches. `Path` needs the start of that same search.
- **Movement range in turn-based games**: `Run(map, unit, -1, movePoints)`, then every cell with `Reached`. A straight step costs 10, a diagonal one 14, so 5 steps are 50 points. `Path` from the same search gives the way to the cell under the cursor without a new one. Before it, set the cells of enemies to `Blocked`, except the unit's own, and run `GridEdit`: the search only looks at the links. "May walk through friends" and "may stop here" are two tests: friends stay open for the search and are left out when the cells are marked.
- **Corners for smooth walking**: from the last corner find the farthest cell of the path to which a straight line crosses only open links; the next two are enough, the rest is computed when the unit gets there. Do not cut across cells with extra cost.
- The [tests](../../templates/GridPathsTests.cs) compare it with a plain Dijkstra on small random maps: same cost, only legal steps, the same "no way". Copy them too, and keep them green when you change the search or the rules for a step.

## Changes while units walk

- Collect the changes of a frame and run one `GridEdit` for their rectangle. The links around it are cheap, the regions are a pass over the map (0.38 / 0.39 ms for one changed cell on 256 x 256, 7.3 / 7.1 ms on 1,024 x 1,024). On maps near a million cells run it at most a few times per second.
- **No locks**: the edit job gets the handles of all running searches as dependency, later searches get the handle of the edit.
- **Paths already handed out**: each unit tests the next cells of its path before it enters them and asks again when one is closed. Do not search for everybody after each change.
- **Building that must not close the way** (tower defense): set the cells to `Blocked` in a copy, run `GridEdit`, compare the regions of entrance and exit, then keep or drop the copy. Units inside the new wall need the test too.
