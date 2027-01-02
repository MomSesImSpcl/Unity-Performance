using System;
using NUnit.Framework;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;

/// <summary>Edit Mode tests of <see cref="FlowFieldJob"/> and <see cref="Horde"/>. They use the Dijkstra of <see cref="GridPathsTests"/>, so copy both files.</summary>
public sealed class HordeTests
{
    /// <summary>Seconds per step.</summary>
    private const float Dt = 1 / 30f;

    /// <summary>The setting of the editor before the tests.</summary>
    private bool _wasSynchronous;

    /// <summary>Jobs must not change from managed code to Burst in the middle of a test: both round differently.</summary>
    [OneTimeSetUp]
    public void CompileFirst()
    {
        _wasSynchronous = BurstCompiler.Options.EnableBurstCompileSynchronously;
        BurstCompiler.Options.EnableBurstCompileSynchronously = true;
    }

    /// <summary>Puts the setting back.</summary>
    [OneTimeTearDown]
    public void Restore() => BurstCompiler.Options.EnableBurstCompileSynchronously = _wasSynchronous;

    /// <summary>A map with a goal, its flow field and one horde.</summary>
    private sealed class World : IDisposable
    {
        /// <summary>The map.</summary>
        public GridMap Map;

        /// <summary>The memory for the field.</summary>
        public GridSearch Search;

        /// <summary>The field.</summary>
        public NativeArray<byte> Field;

        /// <summary>The units.</summary>
        public Horde Horde;

        /// <summary>Their goal.</summary>
        public float2 Goal;

        /// <summary>Builds the map from a picture.</summary>
        /// <param name="capacity">The most units.</param>
        /// <param name="rows">One text per row, the first one is y = 0. <c>#</c> is a wall, a digit n an extra cost of 20 n.</param>
        public World(int capacity, params string[] rows)
        {
            Map = new GridMap(new int2(rows[0].Length, rows.Length));
            for (int i = 0; i < Map.Cost.Length; i++)
            {
                char c = rows[i / Map.Size.x][i % Map.Size.x];
                Map.Cost[i] = c == '#' ? GridMap.Blocked : c == '.' ? (byte)0 : (byte)((c - '0') * 20);
            }
            GridPathsTests.Edit(Map, 0, Map.Size - 1);
            Search = new GridSearch(Map.Cost.Length);
            Field = new NativeArray<byte>(Map.Cost.Length, Allocator.Persistent);
            Horde = new Horde(capacity, Map.Cost.Length);
        }

        /// <summary>Sends the horde to a new goal.</summary>
        /// <param name="goal">The goal.</param>
        public void Send(float2 goal)
        {
            Goal = goal;
            new FlowFieldJob { Map = Map, Search = Search, Goal = Map.Index((int2)goal), Field = Field }.Run();
            Horde.SetOff();
        }

        /// <summary>Does steps and checks after each that nobody is in a wall or outside.</summary>
        /// <param name="steps">How many.</param>
        /// <param name="speed">Metres per second.</param>
        public void Walk(int steps, float speed = 4)
        {
            for (int s = 0; s < steps; s++)
            {
                Horde.Step(Map, Field, Goal, speed, Dt, default).Complete();
                for (int i = 0; i < Horde.Count; i++)
                {
                    float2 p = Horde.Position[i];
                    bool inside = p.x >= 0 && p.y >= 0 && p.x < Map.Size.x && p.y < Map.Size.y; // also false for NaN
                    if (!inside || Map.Cost[Map.Index((int2)p)] == GridMap.Blocked) Assert.Fail($"step {s}: unit {i} is at {p}");
                }
            }
        }

        /// <summary>Adds units at random places with a way to a cell.</summary>
        /// <param name="random">The source of chance.</param>
        /// <param name="count">How many.</param>
        /// <param name="goal">The cell.</param>
        public void Fill(System.Random random, int count, int goal)
        {
            while (count > 0)
            {
                var p = new float2((float)random.NextDouble() * Map.Size.x, (float)random.NextDouble() * Map.Size.y);
                if (!math.all((int2)p < Map.Size) || Map.Region[Map.Index((int2)p)] != Map.Region[goal]) continue;
                Horde.Add(p);
                count--;
            }
        }

        /// <summary>Counts the units that stand.</summary>
        /// <returns>The number.</returns>
        public int Standing()
        {
            int n = 0;
            for (int i = 0; i < Horde.Count; i++) n += Horde.Arrived[i];
            return n;
        }

        /// <summary>Frees everything.</summary>
        public void Dispose()
        {
            Map.Dispose();
            Search.Dispose();
            Field.Dispose();
            Horde.Dispose();
        }
    }

    /// <summary>Draws a random map.</summary>
    /// <param name="random">The source of chance.</param>
    /// <param name="size">Cells per side.</param>
    /// <param name="walls">Walls in percent.</param>
    /// <returns>The rows.</returns>
    private static string[] RandomRows(System.Random random, int size, int walls)
    {
        string[] rows = new string[size];
        for (int y = 0; y < size; y++)
        {
            char[] row = new char[size];
            for (int x = 0; x < size; x++) row[x] = random.Next(100) < walls ? '#' : random.Next(4) == 0 ? (char)('1' + random.Next(9)) : '.';
            rows[y] = new string(row);
        }
        return rows;
    }

    /// <summary>A map without walls.</summary>
    /// <param name="size">Cells per side.</param>
    /// <returns>The rows.</returns>
    private static string[] OpenRows(int size)
    {
        string[] rows = new string[size];
        Array.Fill(rows, new string('.', size));
        return rows;
    }

    /// <summary>Every step that the field names is legal and the first one of a cheapest way; no direction exactly at the goal, in walls and without a way.</summary>
    [Test]
    public void FieldFollowsCheapestWays()
    {
        var random = new System.Random(1);
        for (int round = 0; round < 60; round++)
        {
            using var world = new World(1, RandomRows(random, random.Next(1, 14), random.Next(50)));
            int goal = random.Next(world.Map.Cost.Length);
            world.Send(world.Map.Cell(goal) + new float2(0.5f));
            int[] costs = GridPathsTests.Dijkstra(world.Map, goal, true);
            for (int i = 0; i < costs.Length; i++)
            {
                string where = $"map {round}, {i} to {goal}";
                Assert.AreEqual(i == goal || costs[i] == GridPathsTests.NoWay, world.Field[i] == FlowFieldJob.None, where);
                if (world.Field[i] == FlowFieldJob.None) continue;
                int2 a = world.Map.Cell(i), b = a + GridMap.Direction(world.Field[i]);
                Assert.IsTrue(GridPathsTests.IsLegal(world.Map, a, b), where);
                Assert.AreEqual(costs[i], GridPathsTests.StepCost(world.Map, a, b) + costs[world.Map.Index(b)], where);
            }
        }
    }

    /// <summary>Two hordes with goals of their own on one map, scheduled at the same time, together with a third search. The safety system of the editor throws if jobs share something that one of them writes.</summary>
    [Test]
    public void TwoHordesOnOneMap()
    {
        using var world = new World(50, OpenRows(20));
        using var second = new Horde(50, world.Map.Cost.Length);
        using var secondSearch = new GridSearch(world.Map.Cost.Length);
        using var secondField = new NativeArray<byte>(world.Map.Cost.Length, Allocator.Persistent);
        float2 goal = new float2(2.5f, 2.5f), secondGoal = new float2(17.5f, 17.5f);
        var random = new System.Random(2);
        world.Fill(random, 50, 0);
        for (int i = 0; i < 50; i++) second.Add(world.Horde.Position[i]);
        JobHandle a = new FlowFieldJob { Map = world.Map, Search = world.Search, Goal = world.Map.Index((int2)goal), Field = world.Field }.Schedule();
        JobHandle b = new FlowFieldJob { Map = world.Map, Search = secondSearch, Goal = world.Map.Index((int2)secondGoal), Field = secondField }.Schedule();
        for (int s = 0; s < 600; s++)
        {
            a = world.Horde.Step(world.Map, world.Field, goal, 4, Dt, a);
            b = second.Step(world.Map, secondField, secondGoal, 4, Dt, b);
            if (s % 3 == 2) JobHandle.CompleteAll(ref a, ref b); // several steps may wait in a row
        }
        JobHandle.CompleteAll(ref a, ref b);
        for (int i = 0; i < 50; i++)
        {
            Assert.Less(math.distance(world.Horde.Position[i], goal), 6);
            Assert.Less(math.distance(second.Position[i], secondGoal), 6);
        }
    }

    /// <summary>While the jobs of a step run, the state before it can be read.</summary>
    [Test]
    public void OldStateIsReadableDuringAStep()
    {
        using var world = new World(1, OpenRows(8));
        world.Horde.Add(new float2(1.5f, 1.5f));
        world.Send(new float2(6.5f, 1.5f));
        JobHandle step = world.Horde.Step(world.Map, world.Field, world.Goal, 3, Dt, default);
        Assert.AreEqual(new float2(1.5f, 1.5f), world.Horde.Next[0]);
        Assert.AreEqual(0, world.Horde.NextArrived[0]);
        step.Complete();
        Assert.AreEqual(1.6f, world.Horde.Position[0].x, 1e-5f);
        Assert.AreEqual(1.5f, world.Horde.Position[0].y, 1e-5f);
    }

    /// <summary>Nobody ends up in a wall or outside, also with crowds on one spot and a speed above the limit of 0.3 m per step.</summary>
    /// <param name="speed">Metres per second.</param>
    [Test]
    public void NobodyInAWall([Values(4f, 30f)] float speed)
    {
        var random = new System.Random(3);
        for (int round = 0; round < 12; round++)
        {
            using var world = new World(200, RandomRows(random, 20, 25));
            int goal;
            do goal = random.Next(world.Map.Cost.Length);
            while (world.Map.Cost[goal] == GridMap.Blocked);
            world.Fill(random, 100, goal);
            for (int i = 0; i < 100; i++) world.Horde.Add(world.Horde.Position[i % 2]); // all on two places
            world.Send(world.Map.Cell(goal) + new float2(0.5f));
            world.Walk(300, speed);
        }
    }

    /// <summary>On a map with walls everybody arrives: one at the goal, the others in a heap around it that comes to rest without overlaps worth seeing.</summary>
    [Test]
    public void HeapComesToRest()
    {
        string[] rows = OpenRows(30);
        for (int y = 5; y < 25; y++) rows[y] = y == 12 ? rows[y] : rows[y].Remove(18, 1).Insert(18, "#"); // a long wall with a door
        using var world = new World(200, rows);
        world.Fill(new System.Random(4), 200, 0);
        world.Send(new float2(8.5f, 15.5f));
        world.Walk(1800);
        Assert.AreEqual(200, world.Standing());
        float2[] before = world.Horde.Position.ToArray();
        world.Walk(30);
        float nearest = float.MaxValue, farthest = 0, moved = 0, closest = float.MaxValue;
        for (int i = 0; i < 200; i++)
        {
            float2 p = world.Horde.Position[i];
            nearest = math.min(nearest, math.distance(p, world.Goal));
            farthest = math.max(farthest, math.distance(p, world.Goal));
            moved = math.max(moved, math.distance(p, before[i]));
            for (int j = 0; j < i; j++) closest = math.min(closest, math.distance(p, world.Horde.Position[j]));
        }
        string result = $"nearest {nearest}, farthest {farthest}, moved {moved}, closest pair {closest}";
        TestContext.WriteLine(result);
        Assert.Less(nearest, 0.8f, result);
        Assert.Less(farthest, 9.5f, result); // the area of 200 units is a circle of 5.7 m
        Assert.Less(moved, 0.05f, result);
        Assert.Greater(closest, Horde.Radius * 1.5f, result);
    }

    /// <summary>A queue at a door goes through: those who wait behind others that still move do not stop there.</summary>
    [Test]
    public void QueueAtADoorGoesThrough()
    {
        string[] rows = OpenRows(20);
        for (int y = 0; y < 20; y++) rows[y] = y == 10 ? rows[y] : rows[y].Remove(8, 1).Insert(8, "#");
        using var world = new World(60, rows);
        for (int i = 0; i < 60; i++) world.Horde.Add(new float2(1 + i % 6, 5 + i / 6));
        world.Send(new float2(15.5f, 10.5f));
        world.Walk(1800);
        Assert.AreEqual(60, world.Standing());
        for (int i = 0; i < 60; i++) Assert.Greater(world.Horde.Position[i].x, 9, $"unit {i} never got through the door");
    }

    /// <summary>A unit that stands is not pushed by one that walks.</summary>
    [Test]
    public void StandingIsNotPushed()
    {
        using var world = new World(2, OpenRows(12));
        world.Horde.Add(new float2(6.5f, 6.5f));
        world.Send(new float2(6.5f, 6.5f));
        world.Walk(5);
        Assert.AreEqual(1, world.Standing());
        float2 place = world.Horde.Position[0];
        world.Horde.Add(new float2(2.5f, 6.4f));
        int steps = 0;
        for (; world.Horde.Arrived[1] == 0 && steps < 300; steps++)
        {
            world.Walk(1);
            if (world.Horde.Arrived[1] == 0) Assert.AreEqual(place, world.Horde.Position[0], $"step {steps}");
        }
        Assert.Greater(steps, 45, "a meter per 7.5 steps, and a second at the other unit");
        Assert.Less(steps, 300, "the second one never stopped");
    }

    /// <summary>After <see cref="Horde.SetOff"/> all walk to the new goal; without it they stand.</summary>
    [Test]
    public void SetOffToANewGoal()
    {
        using var world = new World(40, OpenRows(24));
        world.Fill(new System.Random(5), 40, 0);
        world.Send(new float2(4.5f, 4.5f));
        world.Walk(900);
        Assert.AreEqual(40, world.Standing());
        world.Send(new float2(19.5f, 19.5f));
        Assert.AreEqual(0, world.Standing());
        world.Walk(900);
        Assert.AreEqual(40, world.Standing());
        for (int i = 0; i < 40; i++) Assert.Less(math.distance(world.Horde.Position[i], world.Goal), 5);
    }

    /// <summary><see cref="Horde.SetOff"/> also forgets how near the units came to the old goal. Otherwise they would stop at once where they touch the first one that stands.</summary>
    [Test]
    public void SetOffForgetsTheOldGoal()
    {
        using var world = new World(2, OpenRows(16));
        world.Horde.Add(new float2(2.5f, 2.5f));
        world.Horde.Add(new float2(3.5f, 2.5f));
        world.Send(new float2(2.6f, 2.5f)); // not exactly where a unit stands: a distance of 0 counts as none yet
        world.Walk(150);
        Assert.AreEqual(2, world.Standing());
        world.Send(new float2(12.5f, 2.5f));
        int touching = 0;
        for (int s = 0; s < 300 && world.Standing() < 2; s++)
        {
            world.Walk(1);
            if (world.Standing() == 1 && math.distance(world.Horde.Position[0], world.Horde.Position[1]) < 2.05f * Horde.Radius) touching++;
        }
        Assert.AreEqual(2, world.Standing());
        Assert.Greater(touching, 20, "steps next to the one that stands; about a second is right");
    }

    /// <summary>Removing a unit moves the last one to its place, with all that belongs to it; a unit added there starts fresh.</summary>
    [Test]
    public void AddAndRemove()
    {
        using var world = new World(3, OpenRows(16));
        world.Horde.Add(new float2(2.5f, 2.5f));
        world.Horde.Add(new float2(13.5f, 2.5f));
        world.Horde.Add(new float2(8.5f, 8.5f));
        world.Send(new float2(8.5f, 8.5f));
        world.Walk(2);
        float2 first = world.Horde.Position[0], last = world.Horde.Position[2];
        Assert.AreEqual(1, world.Horde.Arrived[2]);
        world.Horde.RemoveAt(1);
        Assert.AreEqual(2, world.Horde.Count);
        Assert.AreEqual(first, world.Horde.Position[0]);
        Assert.AreEqual(last, world.Horde.Position[1]);
        Assert.AreEqual(1, world.Horde.Arrived[1]);
        world.Horde.RemoveAt(1);
        world.Horde.Add(new float2(13.5f, 13.5f));
        Assert.AreEqual(0, world.Horde.Arrived[1]);
        world.Walk(1);
        Assert.AreEqual(4 * Dt, math.distance(world.Horde.Position[1], new float2(13.5f, 13.5f)), 1e-4f);
        world.Horde.RemoveAt(0);
        world.Horde.RemoveAt(0);
        Assert.AreEqual(0, world.Horde.Count);
        world.Walk(1);
    }

    /// <summary>The same result, bit for bit, on one thread and on all.</summary>
    [Test]
    public void SameResultWithAnyNumberOfThreads()
    {
        float2[] Play(int workers)
        {
            int before = JobsUtility.JobWorkerCount;
            JobsUtility.JobWorkerCount = workers;
            try
            {
                var random = new System.Random(6);
                using var world = new World(1000, RandomRows(random, 40, 10));
                int goal = world.Map.Index(new int2(20, 20));
                world.Map.Cost[goal] = 0;
                GridPathsTests.Edit(world.Map, 20, 20);
                world.Fill(random, 1000, goal);
                world.Send(new float2(20.5f));
                world.Walk(300);
                return world.Horde.Position.ToArray();
            }
            finally
            {
                JobsUtility.JobWorkerCount = before;
            }
        }

        CollectionAssert.AreEqual(Play(0), Play(JobsUtility.JobWorkerMaximumCount));
    }
}
