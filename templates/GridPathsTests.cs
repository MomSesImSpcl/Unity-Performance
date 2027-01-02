using System;
using NUnit.Framework;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

/// <summary>Edit Mode tests of <see cref="GridMap"/>, <see cref="GridEdit"/> and <see cref="GridSearch"/>: many small random maps with walls and extra costs, compared with a plain Dijkstra that only knows <see cref="GridMap.Cost"/>.</summary>
public sealed class GridPathsTests
{
    /// <summary>The cost of a cell that cannot be reached.</summary>
    internal const int NoWay = int.MaxValue;

    /// <summary>One search as a game runs it.</summary>
    [BurstCompile(CompileSynchronously = true)]
    private struct SearchJob : IJob
    {
        /// <summary>The map.</summary>
        [ReadOnly]
        public GridMap Map;

        /// <summary>The memory.</summary>
        public GridSearch Search;

        /// <summary>See <see cref="GridSearch.Run"/>.</summary>
        public int Start;

        /// <summary>See <see cref="GridSearch.Run"/>.</summary>
        public int Goal;

        /// <summary>See <see cref="GridSearch.Run"/>.</summary>
        public int Limit;

        /// <summary>See <see cref="GridSearch.Run"/>.</summary>
        public bool ToStart;

        /// <summary>Receives the way to the goal.</summary>
        public NativeList<int> Path;

        /// <summary>Receives the result of the search.</summary>
        public NativeReference<int> Result;

        /// <summary>Searches.</summary>
        public void Execute()
        {
            Result.Value = Search.Run(Map, Start, Goal, Limit, ToStart);
            if (Goal >= 0) Search.Path(Map, Start, Goal, Path);
        }
    }

    /// <summary>Runs one search.</summary>
    /// <param name="burst">In a Burst job or in managed code.</param>
    /// <param name="map">See <see cref="GridSearch.Run"/>.</param>
    /// <param name="search">The memory.</param>
    /// <param name="start">See <see cref="GridSearch.Run"/>.</param>
    /// <param name="goal">See <see cref="GridSearch.Run"/>.</param>
    /// <param name="limit">See <see cref="GridSearch.Run"/>.</param>
    /// <param name="toStart">See <see cref="GridSearch.Run"/>.</param>
    /// <param name="path">Receives the way to the goal.</param>
    /// <returns>The result of the search.</returns>
    private static int Run(bool burst, GridMap map, GridSearch search, int start, int goal, int limit, bool toStart, NativeList<int> path)
    {
        using var result = new NativeReference<int>(Allocator.TempJob);
        var job = new SearchJob { Map = map, Search = search, Start = start, Goal = goal, Limit = limit, ToStart = toStart, Path = path, Result = result };
        if (burst) job.Run();
        else job.Execute();
        return result.Value;
    }

    /// <summary>Makes a map with walls and extra costs, and edits it once.</summary>
    /// <param name="random">The source of chance.</param>
    /// <param name="size">Number of cells.</param>
    /// <returns>The map.</returns>
    private static GridMap RandomMap(System.Random random, int2 size)
    {
        var map = new GridMap(size);
        int walls = random.Next(0, 60), dearest = new[] { 1, 30, 255 }[random.Next(3)];
        for (int i = 0; i < map.Cost.Length; i++) map.Cost[i] = random.Next(100) < walls ? GridMap.Blocked : (byte)random.Next(dearest);
        Edit(map, 0, size - 1);
        return map;
    }

    /// <summary>Runs a <see cref="GridEdit"/>.</summary>
    /// <param name="map">The map.</param>
    /// <param name="min">See <see cref="GridEdit.Min"/>.</param>
    /// <param name="max">See <see cref="GridEdit.Max"/>.</param>
    internal static void Edit(GridMap map, int2 min, int2 max) => new GridEdit { Map = map, Min = min, Max = max }.Run();

    /// <summary>The rule for a step, written down a second time: next to each other, no wall, and no wall at the sides of a diagonal one.</summary>
    /// <param name="map">The map.</param>
    /// <param name="a">From this cell.</param>
    /// <param name="b">To this cell; it may lie outside the map.</param>
    /// <returns><see langword="true"/> if a unit may do it.</returns>
    internal static bool IsLegal(GridMap map, int2 a, int2 b)
    {
        bool Free(int x, int y) => x >= 0 && y >= 0 && x < map.Size.x && y < map.Size.y && map.Cost[x + map.Size.x * y] != GridMap.Blocked;
        return !a.Equals(b) && Math.Abs(a.x - b.x) <= 1 && Math.Abs(a.y - b.y) <= 1 && Free(a.x, a.y) && Free(b.x, b.y) && Free(a.x, b.y) && Free(b.x, a.y);
    }

    /// <summary>What a legal step costs.</summary>
    /// <param name="map">The map.</param>
    /// <param name="a">From this cell.</param>
    /// <param name="b">To this cell.</param>
    /// <returns>The cost.</returns>
    internal static int StepCost(GridMap map, int2 a, int2 b) => (a.x != b.x && a.y != b.y ? 14 : 10) + map.Cost[b.x + map.Size.x * b.y];

    /// <summary>Plain Dijkstra without a queue.</summary>
    /// <param name="map">The map. Only the costs are read.</param>
    /// <param name="start">Index of the first cell.</param>
    /// <param name="toStart">Whether units walk to the start instead of away from it.</param>
    /// <returns>The cost of each cell, or <see cref="NoWay"/>.</returns>
    internal static int[] Dijkstra(GridMap map, int start, bool toStart)
    {
        int[] costs = new int[map.Cost.Length];
        bool[] closed = new bool[costs.Length];
        Array.Fill(costs, NoWay);
        costs[start] = 0;
        while (true)
        {
            int cell = -1;
            for (int i = 0; i < costs.Length; i++)
                if (!closed[i] && costs[i] != NoWay && (cell < 0 || costs[i] < costs[cell])) cell = i;
            if (cell < 0) return costs;
            closed[cell] = true;
            var at = new int2(cell % map.Size.x, cell / map.Size.x);
            for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    int2 to = at + new int2(x, y);
                    if (!IsLegal(map, at, to)) continue;
                    int next = to.x + map.Size.x * to.y;
                    costs[next] = Math.Min(costs[next], costs[cell] + (toStart ? StepCost(map, to, at) : StepCost(map, at, to)));
                }
        }
    }

    /// <summary>The order of the directions, which flow fields and other code rely on.</summary>
    [Test]
    public void Directions()
    {
        int2[] expected = { new int2(1, 0), new int2(1, 1), new int2(0, 1), new int2(-1, 1), new int2(-1, 0), new int2(-1, -1), new int2(0, -1), new int2(1, -1) };
        using var map = new GridMap(new int2(7, 5));
        for (int d = 0; d < 8; d++)
        {
            Assert.AreEqual(expected[d], GridMap.Direction(d));
            Assert.AreEqual(-expected[d], GridMap.Direction(d ^ 4));
            Assert.AreEqual(map.Index(new int2(3, 2) + expected[d]), map.Index(new int2(3, 2)) + map.Step(d));
        }
        Assert.AreEqual(new int2(6, 3), map.Cell(map.Index(new int2(6, 3))));
    }

    /// <summary>Links are exactly the legal steps, and two cells have the same region exactly if there is a way.</summary>
    [Test]
    public void LinksAndRegions()
    {
        var random = new System.Random(1);
        for (int round = 0; round < 200; round++)
        {
            using GridMap map = RandomMap(random, new int2(random.Next(1, 13), random.Next(1, 13)));
            for (int i = 0; i < map.Cost.Length; i++)
            {
                for (int d = 0; d < 8; d++) Assert.AreEqual(IsLegal(map, map.Cell(i), map.Cell(i) + GridMap.Direction(d)), (map.Links[i] >> d & 1) != 0, $"map {round}, cell {i}, direction {d}");
                Assert.AreEqual(map.Cost[i] == GridMap.Blocked, map.Region[i] == 0);
            }
            int start = random.Next(map.Cost.Length);
            if (map.Cost[start] == GridMap.Blocked) continue;
            int[] costs = Dijkstra(map, start, false);
            for (int i = 0; i < costs.Length; i++) Assert.AreEqual(costs[i] != NoWay, map.Region[i] == map.Region[start], $"map {round}, {start} to {i}");
        }
    }

    /// <summary>The way to a goal: the same cost as Dijkstra, only legal steps, and the same "no way".</summary>
    /// <param name="burst">In a Burst job or in managed code.</param>
    [Test]
    public void CheapestWay([Values] bool burst)
    {
        var random = new System.Random(2);
        using var path = new NativeList<int>(Allocator.Persistent);
        int ways = 0, none = 0;
        for (int round = 0; round < 300; round++)
        {
            int2 size = round < 295 ? new int2(random.Next(1, 13), random.Next(1, 13)) : new int2(50, 40); // some large enough to go around the ring of buckets
            using GridMap map = RandomMap(random, size);
            using var search = new GridSearch(map.Cost.Length);
            for (int pair = 0; pair < 6; pair++)
            {
                int start = random.Next(map.Cost.Length), goal = random.Next(map.Cost.Length);
                int expected = Dijkstra(map, start, false)[goal];
                int result = Run(burst, map, search, start, goal, int.MaxValue / 2, false, path);
                string where = $"map {round}, {start} to {goal}";
                Assert.AreEqual(expected == NoWay ? -1 : goal, result, where);
                if (expected == NoWay)
                {
                    none++;
                    Assert.AreEqual(0, path.Length, where);
                    continue;
                }
                ways++;
                Assert.AreEqual(expected, search.CostTo(goal), where);
                Assert.AreEqual(goal, path[0], where);
                Assert.AreEqual(start, path[path.Length - 1], where);
                int cost = 0;
                for (int i = path.Length - 1; i > 0; i--)
                {
                    Assert.IsTrue(IsLegal(map, map.Cell(path[i]), map.Cell(path[i - 1])), where);
                    cost += StepCost(map, map.Cell(path[i]), map.Cell(path[i - 1]));
                }
                Assert.AreEqual(expected, cost, where);
                if (expected == 0) continue;
                Assert.AreEqual(goal, Run(burst, map, search, start, goal, expected, false, path), "a limit that is just enough");
                Assert.AreEqual(-1, Run(burst, map, search, start, goal, expected - 1, false, path), "a limit that is one too low");
                Assert.AreEqual(0, path.Length, where);
            }
        }
        Assert.IsTrue(ways > 300 && none > 300, $"{ways} ways, {none} without: the maps must give both");
    }

    /// <summary>Movement range and flow field: exactly the cells within the limit, each with its cost, in both directions of walking.</summary>
    /// <param name="burst">In a Burst job or in managed code.</param>
    /// <param name="toStart">Whether units walk to the start.</param>
    [Test]
    public void CellsInReach([Values] bool burst, [Values] bool toStart)
    {
        var random = new System.Random(3);
        using var path = new NativeList<int>(Allocator.Persistent);
        for (int round = 0; round < 200; round++)
        {
            using GridMap map = RandomMap(random, new int2(random.Next(1, 13), random.Next(1, 13)));
            using var search = new GridSearch(map.Cost.Length);
            for (int pass = 0; pass < 3; pass++)
            {
                int start = random.Next(map.Cost.Length), limit = pass == 0 ? int.MaxValue / 2 : random.Next(0, 400);
                int[] costs = Dijkstra(map, start, toStart);
                Assert.AreEqual(-1, Run(burst, map, search, start, -1, limit, toStart, path));
                for (int i = 0; i < costs.Length; i++)
                {
                    string where = $"map {round}, {start} to {i}, limit {limit}";
                    Assert.AreEqual(costs[i] <= limit, search.Reached(i), where);
                    if (costs[i] > limit) continue;
                    Assert.AreEqual(costs[i], search.CostTo(i), where);
                    search.Path(map, start, i, path);
                    int cost = 0;
                    for (int k = path.Length - 1; k > 0; k--)
                    {
                        int2 a = map.Cell(path[k]), b = map.Cell(path[k - 1]);
                        Assert.IsTrue(IsLegal(map, a, b), where);
                        cost += toStart ? StepCost(map, b, a) : StepCost(map, a, b);
                    }
                    Assert.AreEqual(costs[i], cost, where);
                }
            }
        }
    }

    /// <summary>A new search has reached nothing.</summary>
    [Test]
    public void NothingReachedBeforeTheFirstSearch()
    {
        using var search = new GridSearch(20);
        for (int i = 0; i < 20; i++) Assert.IsFalse(search.Reached(i));
    }

    /// <summary>The number of a search has 16 bits. When it starts again, cells of the searches long ago must not count as reached.</summary>
    [Test]
    public void SearchNumberStartsAgain()
    {
        using var map = new GridMap(new int2(4, 1));
        Edit(map, 0, map.Size - 1);
        using var search = new GridSearch(4);
        for (int i = 0; i < 10; i++) search.Run(map, 0, -1); // these numbers come back later
        for (int i = 0; i < ushort.MaxValue + 20; i++)
        {
            search.Run(map, 0, -1, limit: 10);
            if (!search.Reached(0) || !search.Reached(1) || search.Reached(2) || search.Reached(3)) Assert.Fail($"search {i}");
        }
        Assert.AreEqual(3, search.Run(map, 0, 3));
        Assert.AreEqual(30, search.CostTo(3));
    }

    /// <summary>An edit of the changed rectangle gives the same links and regions as one of the whole map.</summary>
    [Test]
    public void EditOfARectangle()
    {
        var random = new System.Random(4);
        for (int round = 0; round < 60; round++)
        {
            var size = new int2(random.Next(1, 16), random.Next(1, 16));
            using GridMap map = RandomMap(random, size);
            using var whole = new GridMap(size);
            NativeArray<byte> cost = map.Cost; // a using variable cannot be written through
            for (int change = 0; change < 8; change++)
            {
                var min = new int2(random.Next(size.x), random.Next(size.y));
                int2 max = math.min(min + new int2(random.Next(4), random.Next(4)), size - 1);
                for (int y = min.y; y <= max.y; y++)
                    for (int x = min.x; x <= max.x; x++) cost[map.Index(new int2(x, y))] = random.Next(2) == 0 ? GridMap.Blocked : (byte)random.Next(255);
                Edit(map, min, max);
                whole.Cost.CopyFrom(map.Cost);
                Edit(whole, 0, size - 1);
                CollectionAssert.AreEqual(whole.Links.ToArray(), map.Links.ToArray(), $"map {round}, change {change}");
                CollectionAssert.AreEqual(whole.Region.ToArray(), map.Region.ToArray(), $"map {round}, change {change}");
            }
        }
    }
}
