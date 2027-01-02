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

```csharp
using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

/// The walkable grid. Write Cost, then run GridEdit; searches read all three arrays.
public struct GridMap : IDisposable
{
    public const byte Blocked = 255;
    public int2 Size;
    public NativeArray<byte> Cost;      // extra cost to enter a cell, 0 to 254; Blocked: wall
    public NativeArray<byte> Links;     // bit d: a unit may step from here in direction d
    public NativeArray<int> Region;     // equal numbers: a way exists; 0: wall

    public GridMap(int2 size)
    {
        Size = size;
        Cost = new NativeArray<byte>(size.x * size.y, Allocator.Persistent);
        Links = new NativeArray<byte>(size.x * size.y, Allocator.Persistent);
        Region = new NativeArray<int>(size.x * size.y, Allocator.Persistent);
    }

    // 0 east, 1 north-east, 2 north ... 7 south-east: odd is diagonal, d ^ 4 is the opposite
    public static int2 Direction(int d) => new int2((d + 1 & 7) < 3 ? 1 : (d + 5 & 7) < 3 ? -1 : 0, (d & 7) == 0 || d == 4 ? 0 : d < 4 ? 1 : -1);
    public int Step(int d) { int2 s = Direction(d); return s.y * Size.x + s.x; }
    public int Index(int2 cell) => cell.y * Size.x + cell.x;
    public int2 Cell(int index) => new int2(index % Size.x, index / Size.x);
    public void Dispose() { Cost.Dispose(); Links.Dispose(); Region.Dispose(); }
}

/// After every batch of changes to Cost. Min and Max: the changed cells, both included.
[BurstCompile]
public struct GridEdit : IJob
{
    public GridMap Map;
    public int2 Min, Max;

    public void Execute()
    {
        int2 a = math.max(Min - 1, 0), b = math.min(Max + 1, Map.Size - 1);
        for (int y = a.y; y <= b.y; y++)
            for (int x = a.x; x <= b.x; x++) Map.Links[y * Map.Size.x + x] = LinksOf(new int2(x, y));
        Regions();
    }

    byte LinksOf(int2 cell)
    {
        if (!Open(cell)) return 0;
        int links = 0;
        for (int d = 0; d < 8; d += 2) if (Open(cell + GridMap.Direction(d))) links |= 1 << d;
        for (int d = 1; d < 8; d += 2)          // diagonal only when both sides are open: no cutting of corners
            if ((links >> d - 1 & 1) != 0 && (links >> (d + 1 & 7) & 1) != 0 && Open(cell + GridMap.Direction(d))) links |= 1 << d;
        return (byte)links;
    }

    bool Open(int2 c) => math.all(c >= 0 & c < Map.Size) && Map.Cost[Map.Index(c)] != GridMap.Blocked;

    void Regions()
    {
        Clear(Map.Region);
        var stack = new NativeList<int>(1024, Allocator.Temp);
        int region = 0;
        for (int i = 0; i < Map.Region.Length; i++)
        {
            if (Map.Region[i] != 0 || Map.Cost[i] == GridMap.Blocked) continue;
            Map.Region[i] = ++region;
            stack.Add(i);
            while (stack.Length > 0)
            {
                int cell = stack[stack.Length - 1];
                stack.Length--;
                for (int d = 0; d < 8; d += 2)
                {
                    if ((Map.Links[cell] >> d & 1) == 0) continue;
                    int next = cell + Map.Step(d);
                    if (Map.Region[next] != 0) continue;
                    Map.Region[next] = region;
                    stack.Add(next);
                }
            }
        }
    }
    static unsafe void Clear(NativeArray<int> a) => UnsafeUtility.MemClear(a.GetUnsafePtr(), (long)a.Length * 4);
}
```

## The search

A* over arrays, in a Burst job. One path through rooms and doors: 58 µs on 128 x 128 cells, 225 / 226 on 256 x 256, 3,919 / 3,900 on 1,024 x 1,024; on open ground 8.4 µs on 256 x 256 (IL2CPP / CoreCLR). In managed code the same method takes 1.2 to 2.0 times as long.

- **Bucket queue instead of a heap**: with small integer costs an open cell is never more than two of the dearest steps ahead, so a ring of lists by cost replaces the priority queue. `float` costs: the [binary heap](sorting-queues.md).
- **Nothing is cleared between searches**: each cell holds the number of the search that touched it last.
- One `GridSearch` per worker thread that searches (16 bytes per cell), not one per unit. Many requests in one job: a list of requests, handled one after another; the results are read in a later frame.

### `GridSearch`: A* and movement range (cells a unit can reach)

```csharp
/// One search at a time. 16 bytes per cell, so one lane per worker thread, not one per unit.
public struct GridSearch : IDisposable
{
    struct Node { public int Cost, Next, Prev; public ushort Search; public byte From; }
    const int Buckets = 1024;               // more than two of the dearest steps, 2 * (14 + 254)
    NativeArray<Node> nodes;
    NativeArray<int> first;                 // bucket: its first open cell; the last entry counts the searches

    public GridSearch(int cells)
    {
        nodes = new NativeArray<Node>(cells, Allocator.Persistent);
        first = new NativeArray<int>(Buckets + 1, Allocator.Persistent);
        first[Buckets] = 1;                 // the cells hold 0: none is reached before the first search
    }
    public void Dispose() { nodes.Dispose(); first.Dispose(); }

    public bool Reached(int cell) => nodes[cell].Search == first[Buckets];
    public int CostTo(int cell) => nodes[cell].Cost;
    public int From(int cell) => nodes[cell].From;       // direction of the last step into this cell

    // start must lie inside the map: raw pointers, nothing checks it.
    // goal >= 0: cheapest way there, returns the goal or -1. goal -1: every cell that costs at most limit.
    // toStart: the units walk towards start (flow field), so each step pays for the cell nearer to it.
    public unsafe int Run(in GridMap map, int start, int goal, int limit = int.MaxValue / 2, bool toStart = false)
    {
        int number = first[Buckets] + 1;
        var node = (Node*)nodes.GetUnsafePtr();
        var head = (int*)first.GetUnsafePtr();
        var links = (byte*)map.Links.GetUnsafeReadOnlyPtr();
        var extra = (byte*)map.Cost.GetUnsafeReadOnlyPtr();
        if (number > ushort.MaxValue) { UnsafeUtility.MemClear(node, (long)nodes.Length * sizeof(Node)); number = 1; }
        UnsafeUtility.MemSet(head, 0xFF, Buckets * sizeof(int));
        head[Buckets] = number;
        int2* step = stackalloc int2[8];
        for (int d = 0; d < 8; d++) step[d] = GridMap.Direction(d);
        int2 target = goal < 0 ? 0 : map.Cell(goal);

        int open = 1, f = goal < 0 ? 0 : Estimate(map.Cell(start), target);
        node[start] = new Node { Search = (ushort)number, Next = -1, Prev = ~(f & Buckets - 1) };
        head[f & Buckets - 1] = start;
        while (open > 0)
        {
            while (head[f & Buckets - 1] < 0) f++;       // an open cell is never more than Buckets - 1 ahead
            int cell = head[f & Buckets - 1];
            Remove(node, head, cell);
            open--;
            if (cell == goal) return goal;
            int here = node[cell].Cost;
            int2 at = map.Cell(cell);
            for (int m = links[cell]; m != 0; m &= m - 1)
            {
                int d = math.tzcnt(m), next = cell + step[d].y * map.Size.x + step[d].x;
                int cost = here + ((d & 1) == 0 ? 10 : 14) + extra[toStart ? cell : next];
                if (cost > limit) continue;
                ref Node n = ref node[next];
                if (n.Search == number)
                {
                    if (n.Cost <= cost) continue;        // always so for closed cells: the estimate never falls too fast
                    Remove(node, head, next);
                    open--;
                }
                int bucket = cost + (goal < 0 ? 0 : Estimate(at + step[d], target)) & Buckets - 1;
                n.Search = (ushort)number;
                n.Cost = cost;
                n.From = (byte)d;
                n.Next = head[bucket];
                n.Prev = ~bucket;
                if (n.Next >= 0) node[n.Next].Prev = next;
                head[bucket] = next;
                open++;
            }
        }
        return -1;
    }

    static unsafe void Remove(Node* node, int* head, int cell)
    {
        ref Node n = ref node[cell];
        if (n.Next >= 0) node[n.Next].Prev = n.Prev;
        if (n.Prev >= 0) node[n.Prev].Next = n.Next; else head[~n.Prev] = n.Next;
    }

    static int Estimate(int2 a, int2 b) { int2 d = math.abs(a - b); return 10 * math.cmax(d) + 4 * math.cmin(d); }

    // Cells from the goal back to the start, both included. Empty if the search did not reach the goal.
    public void Path(in GridMap map, int start, int goal, NativeList<int> path)
    {
        path.Clear();
        if (!Reached(goal)) return;
        for (int cell = goal; ; cell -= map.Step(nodes[cell].From)) { path.Add(cell); if (cell == start) return; }
    }
}
```

- **Movement range in turn-based games**: `Run(map, unit, -1, movePoints)`, then every cell with `Reached`. A straight step costs 10, a diagonal one 14, so 5 steps are 50 points. `Path` from the same search gives the way to the cell under the cursor without a new one. Before it, set the cells of enemies to `Blocked`, except the unit's own, and run `GridEdit`: the search only looks at the links. "May walk through friends" and "may stop here" are two tests: friends stay open for the search and are left out when the cells are marked.
- **Corners for smooth walking**: from the last corner find the farthest cell of the path to which a straight line crosses only open links; the next two are enough, the rest is computed when the unit gets there. Do not cut across cells with extra cost.
- Test it against a plain Dijkstra on small random maps: same cost, only legal steps, the same "no way".

## Changes while units walk

- Collect the changes of a frame and run one `GridEdit` for their rectangle. The links around it are cheap, the regions are a pass over the map (0.38 / 0.39 ms for one changed cell on 256 x 256, 7.3 / 7.1 ms on 1,024 x 1,024). On maps near a million cells run it at most a few times per second.
- **No locks**: the edit job gets the handles of all running searches as dependency, later searches get the handle of the edit.
- **Paths already handed out**: each unit tests the next cells of its path before it enters them and asks again when one is closed. Do not search for everybody after each change.
- **Building that must not close the way** (tower defense): set the cells to `Blocked` in a copy, run `GridEdit`, compare the regions of entrance and exit, then keep or drop the copy. Units inside the new wall need the test too.
