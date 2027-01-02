// A* and movement range over the cells of a GridMap, without garbage and without clearing anything between two searches.
//
//   var search = new GridSearch(map.Cost.Length);                                 // once per worker thread that searches, not one per unit
//   var path = new NativeList<int>(256, Allocator.Persistent);
//   ... in a job with [BurstCompile] that has the map as [ReadOnly], behind the last GridEdit:
//   if (Map.Region[start] == Map.Region[goal] && Search.Run(Map, start, goal) >= 0)   // without the first test a goal without a way costs a search of everything
//       Search.Path(Map, start, goal, Path);                                      // from the goal back to the start
//   ...
//   Search.Run(Map, unit, -1, movePoints);                                        // movement range: 10 points per straight step, 14 per diagonal one
//   for (int i = 0; i < Map.Cost.Length; i++) if (Search.Reached(i)) ...          // Path to any of these cells works without a new search
//   ...
//   search.Dispose();
//
// Needs GridMap.cs, the packages Burst, Collections and Mathematics, and "Allow unsafe code" in the assembly.
using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

/// <summary>One search at a time. It takes 16 bytes per cell, so have one per worker thread, not one per unit. Copies share the memory. <br/>
/// Open cells wait in a ring of lists by cost instead of a heap: with whole numbers as costs an open cell is never more than two of the dearest steps ahead. Each cell holds the number of the search that touched it last, so nothing is cleared in between.</summary>
public struct GridSearch : IDisposable
{
    /// <summary>What the search knows about a cell.</summary>
    private struct Node
    {
        /// <summary>Cost from the start to here.</summary>
        public int Cost;

        /// <summary>The next open cell in the same bucket, or -1.</summary>
        public int Next;

        /// <summary>The one before it, or <c>~bucket</c> for the first one.</summary>
        public int Prev;

        /// <summary>The number of the search that touched the cell last.</summary>
        public ushort Search;

        /// <summary>Direction of the last step into this cell.</summary>
        public byte From;
    }

    /// <summary>Length of the ring, a power of two. It must be more than two of the dearest steps: 2 * (14 + 254).</summary>
    private const int Buckets = 1024;

    /// <summary>One per cell.</summary>
    private NativeArray<Node> _nodes;

    /// <summary>The first open cell of each bucket, or -1. The last entry is the number of the current search, so that all copies of the struct share it.</summary>
    private NativeArray<int> _first;

    /// <summary>Takes the memory. No cell counts as reached before the first search.</summary>
    /// <param name="cells">Number of cells of the map. A search on a larger map writes outside the memory.</param>
    public GridSearch(int cells)
    {
        _nodes = new NativeArray<Node>(cells, Allocator.Persistent);
        _first = new NativeArray<int>(Buckets + 1, Allocator.Persistent);
        _first[Buckets] = 1; // the cells hold 0
    }

    /// <summary>Frees the memory. Complete all jobs that use it first.</summary>
    public void Dispose()
    {
        _nodes.Dispose();
        _first.Dispose();
    }

    /// <summary>Tells whether the last search touched a cell. After a search without a goal these are exactly the cells within the limit. One with a goal ends early, so it touches only the cells that it had to look at.</summary>
    /// <param name="cell">Index of the cell.</param>
    /// <returns><see langword="true"/> if it did.</returns>
    public bool Reached(int cell) => _nodes[cell].Search == _first[Buckets];

    /// <summary>The cost from the start to a cell. After a search with a goal, cells beside the path may hold a higher cost than necessary.</summary>
    /// <param name="cell">A cell that is <see cref="Reached"/>; others hold the value of an older search.</param>
    /// <returns>The cost.</returns>
    public int CostTo(int cell) => _nodes[cell].Cost;

    /// <summary>The direction of the last step into a cell, see <see cref="GridMap.Direction"/>. It has no meaning for the start.</summary>
    /// <param name="cell">A cell that is <see cref="Reached"/>.</param>
    /// <returns>0 to 7.</returns>
    public int From(int cell) => _nodes[cell].From;

    /// <summary>Searches the cheapest way to a goal, or all cells in reach. It only looks at <see cref="GridMap.Links"/> and <see cref="GridMap.Cost"/>, so run <see cref="GridEdit"/> after changes.</summary>
    /// <param name="map">The map.</param>
    /// <param name="start">Index of the first cell. <b>It must lie inside the map: the search works on raw pointers and nothing checks it.</b></param>
    /// <param name="goal">Index of the goal, or -1 to visit every cell that costs at most <paramref name="limit"/>.</param>
    /// <param name="limit">The highest cost of a way.</param>
    /// <param name="toStart"><see langword="true"/> if the units walk towards the start, as in a flow field: then each step pays for the cell nearer to it.</param>
    /// <returns>The goal, or -1 if there is no way within the limit. Always -1 without a goal.</returns>
    public unsafe int Run(in GridMap map, int start, int goal, int limit = int.MaxValue / 2, bool toStart = false)
    {
        int number = _first[Buckets] + 1;
        var node = (Node*)_nodes.GetUnsafePtr();
        var head = (int*)_first.GetUnsafePtr();
        var links = (byte*)map.Links.GetUnsafeReadOnlyPtr();
        var extra = (byte*)map.Cost.GetUnsafeReadOnlyPtr();
        if (number > ushort.MaxValue)
        {
            UnsafeUtility.MemClear(node, (long)_nodes.Length * sizeof(Node));
            number = 1;
        }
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
            while (head[f & Buckets - 1] < 0) f++; // an open cell is never more than Buckets - 1 ahead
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
                    if (n.Cost <= cost) continue; // always so for closed cells: the estimate never falls too fast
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

    /// <summary>Takes an open cell out of its bucket.</summary>
    /// <param name="node">All nodes.</param>
    /// <param name="head">The buckets.</param>
    /// <param name="cell">The cell.</param>
    private static unsafe void Remove(Node* node, int* head, int cell)
    {
        ref Node n = ref node[cell];
        if (n.Next >= 0) node[n.Next].Prev = n.Prev;
        if (n.Prev >= 0) node[n.Prev].Next = n.Next;
        else head[~n.Prev] = n.Next;
    }

    /// <summary>The cost between two cells without walls and extra costs. It is never more than the true cost, or the path would not be the cheapest.</summary>
    /// <param name="a">One cell.</param>
    /// <param name="b">The other.</param>
    /// <returns>The cost.</returns>
    private static int Estimate(int2 a, int2 b)
    {
        int2 d = math.abs(a - b);
        return 10 * math.cmax(d) + 4 * math.cmin(d);
    }

    /// <summary>Writes the way that the last search found.</summary>
    /// <param name="map">The map of that search, unchanged in size.</param>
    /// <param name="start">The start of that search. With another one the way back never ends.</param>
    /// <param name="goal">Its goal, or any reached cell after a search without a goal.</param>
    /// <param name="path">Receives the cells from the goal back to the start, both included. Empty if the search did not reach the goal.</param>
    public void Path(in GridMap map, int start, int goal, NativeList<int> path)
    {
        path.Clear();
        if (!Reached(goal)) return;
        for (int cell = goal; ; cell -= map.Step(_nodes[cell].From))
        {
            path.Add(cell);
            if (cell == start) return;
        }
    }
}
