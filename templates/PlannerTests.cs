using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

/// <summary>Edit Mode tests of <see cref="Planner"/>: random small worlds, compared with a calculation over all states that goes forwards and knows nothing of rules.</summary>
public sealed class PlannerTests
{
    /// <summary>Number of facts in a random world.</summary>
    private const int Facts = 7;

    /// <summary>A world with a goal.</summary>
    private struct World
    {
        /// <summary>What can be done.</summary>
        public PlanAction[] Actions;

        /// <summary>See <see cref="Planner.Build"/>.</summary>
        public ulong GoalMask;

        /// <summary>See <see cref="Planner.Build"/>.</summary>
        public ulong Goal;
    }

    /// <summary>Makes a world. Costs are whole numbers, so that sums are exact in any order, and some are 0.</summary>
    /// <param name="random">The source of chance.</param>
    /// <returns>The world.</returns>
    private static World RandomWorld(Random random)
    {
        ulong Few(int most)
        {
            ulong bits = 0;
            for (int n = random.Next(most + 1); n > 0; n--) bits |= 1ul << random.Next(Facts);
            return bits;
        }

        var world = new World { Actions = new PlanAction[random.Next(4, 16)], GoalMask = Few(2) | 1ul << random.Next(Facts) };
        world.Goal = (ulong)random.Next(1 << Facts) & world.GoalMask;
        for (int i = 0; i < world.Actions.Length; i++)
        {
            ulong need = Few(3), set = Few(2);
            world.Actions[i] = new PlanAction(random.Next(6), need, Few(2) & ~need, set, Few(2) & ~set);
        }
        return world;
    }

    /// <summary>Tells whether an action can begin.</summary>
    /// <param name="action">The action.</param>
    /// <param name="facts">The state.</param>
    /// <returns><see langword="true"/> if all needs are met.</returns>
    private static bool CanDo(PlanAction action, ulong facts) => (facts & action.NeedMask) == action.Need;

    /// <summary>What an action leaves behind if it keeps its promise.</summary>
    /// <param name="action">The action.</param>
    /// <param name="facts">The state before.</param>
    /// <returns>The state after.</returns>
    private static ulong After(PlanAction action, ulong facts) => facts & ~action.SetMask | action.Set;

    /// <summary>The cheapest cost from every state to the goal: repeats "best action plus what is left after it" until nothing changes.</summary>
    /// <param name="world">The world.</param>
    /// <returns>The cost by state, infinity without a plan.</returns>
    private static float[] CostOfAllStates(World world)
    {
        float[] costs = new float[1 << Facts];
        for (int s = 0; s < costs.Length; s++) costs[s] = ((ulong)s & world.GoalMask) == world.Goal ? 0 : float.PositiveInfinity;
        for (bool changed = true; changed;)
        {
            changed = false;
            for (int s = 0; s < costs.Length; s++)
                foreach (PlanAction action in world.Actions)
                {
                    if (!CanDo(action, (ulong)s)) continue;
                    float cost = action.Cost + costs[After(action, (ulong)s)];
                    if (cost >= costs[s]) continue;
                    costs[s] = cost;
                    changed = true;
                }
        }
        return costs;
    }

    /// <summary>Table and search find a plan exactly where there is one, with the lowest cost, and following the table gets to the goal at that cost.</summary>
    [Test]
    public void CheapestPlanInEveryState()
    {
        var random = new Random(1);
        var planner = new Planner();
        int plans = 0, none = 0;
        for (int round = 0; round < 150; round++)
        {
            World world = RandomWorld(random);
            float[] costs = CostOfAllStates(world);
            PlanRule[] table = planner.Build(world.Actions, world.GoalMask, world.Goal, 100_000, out bool complete);
            Assert.IsTrue(complete);
            for (int s = 0; s < costs.Length; s++)
            {
                string where = $"world {round}, state {s}";
                bool found = PlanTable.Find(table, (ulong)s, out PlanRule rule);
                Assert.AreEqual(!float.IsPositiveInfinity(costs[s]), found, where);
                Assert.AreEqual(found, planner.Search(world.Actions, world.GoalMask, world.Goal, (ulong)s, 100_000, out PlanRule searched), where);
                if (!found)
                {
                    none++;
                    continue;
                }
                plans++;
                Assert.AreEqual(costs[s], rule.Cost, where);
                Assert.AreEqual(costs[s], searched.Cost, where);
                Assert.AreEqual(rule.Action, searched.Action, where);
                Assert.AreEqual(costs[s], Follow(world, table, (ulong)s, where), where);
            }
        }
        Assert.IsTrue(plans > 5000 && none > 5000, $"{plans} states with a plan, {none} without: the worlds must give both");
    }

    /// <summary>Does what the table says until the goal is reached.</summary>
    /// <param name="world">The world.</param>
    /// <param name="table">Its table.</param>
    /// <param name="facts">The first state.</param>
    /// <param name="where">Text for a failure.</param>
    /// <returns>The cost of all actions.</returns>
    private static float Follow(World world, PlanRule[] table, ulong facts, string where)
    {
        float cost = 0;
        for (int step = 0; step <= table.Length; step++)
        {
            Assert.IsTrue(PlanTable.Find(table, facts, out PlanRule rule), where);
            if (rule.Action == PlanTable.GoalReached)
            {
                Assert.AreEqual(world.Goal, facts & world.GoalMask, where);
                return cost;
            }
            Assert.IsTrue(CanDo(world.Actions[rule.Action], facts), where);
            cost += world.Actions[rule.Action].Cost;
            facts = After(world.Actions[rule.Action], facts);
        }
        Assert.Fail($"{where}: the plan goes in a circle");
        return 0;
    }

    /// <summary>With too few rules the table says so, and is still right where it answers.</summary>
    [Test]
    public void TooFewRules()
    {
        var random = new Random(2);
        var planner = new Planner();
        int cut = 0, missing = 0;
        for (int round = 0; round < 100; round++)
        {
            World world = RandomWorld(random);
            float[] costs = CostOfAllStates(world);
            int all = planner.Build(world.Actions, world.GoalMask, world.Goal, 100_000, out _).Length;
            Assert.AreEqual(all, planner.Build(world.Actions, world.GoalMask, world.Goal, all, out bool complete).Length);
            Assert.IsTrue(complete, "just enough rules");
            if (all == 1) continue;
            cut++;
            PlanRule[] table = planner.Build(world.Actions, world.GoalMask, world.Goal, all - 1, out complete);
            Assert.IsFalse(complete);
            Assert.AreEqual(all - 1, table.Length);
            for (int s = 0; s < costs.Length; s++)
            {
                bool found = PlanTable.Find(table, (ulong)s, out PlanRule rule);
                Assert.AreEqual(found, planner.Search(world.Actions, world.GoalMask, world.Goal, (ulong)s, all - 1, out _));
                if (found) Assert.AreEqual(costs[s], rule.Cost);
                else if (!float.IsPositiveInfinity(costs[s])) missing++;
            }
        }
        Assert.IsTrue(cut > 50 && missing > 50, $"{cut} tables cut, {missing} states without a rule");
    }

    /// <summary>Actions that make no sense are refused.</summary>
    [Test]
    public void InvalidActions()
    {
        Assert.Throws<ArgumentException>(() => new PlanAction(-1, 0, 0, 1, 0));
        Assert.Throws<ArgumentException>(() => new PlanAction(float.NaN, 0, 0, 1, 0));
        Assert.Throws<ArgumentException>(() => new PlanAction(1, 3, 2, 1, 0));
        Assert.Throws<ArgumentException>(() => new PlanAction(1, 0, 0, 3, 2));
        Assert.DoesNotThrow(() => new PlanAction(0, 1, 2, 2, 1));
    }

    /// <summary>All 64 bits can be used, and an array of costs that changes is seen by the next search.</summary>
    [Test]
    public void LastFactAndNewCosts()
    {
        const ulong near = 1ul << 32, last = 1ul << 63;
        PlanAction[] actions = { new PlanAction(1, near, 0, last, 0), new PlanAction(5, 0, 0, last, 0), new PlanAction(1, 0, near, near, 0) };
        var planner = new Planner();
        Assert.IsTrue(planner.Search(actions, last, last, 0, 100, out PlanRule rule));
        Assert.AreEqual((2, 2f), (rule.Action, rule.Cost));
        actions[1].Cost = 1;
        Assert.IsTrue(planner.Search(actions, last, last, 0, 100, out rule));
        Assert.AreEqual((1, 1f), (rule.Action, rule.Cost));
    }

    /// <summary>A decision never makes garbage, a search none after the first one.</summary>
    [Test]
    public void NoGarbage()
    {
        World world = RandomWorld(new Random(3));
        var planner = new Planner();
        PlanRule[] table = planner.Build(world.Actions, world.GoalMask, world.Goal, 1000, out _);
        Assert.That(() =>
        {
            for (ulong s = 0; s < 1 << Facts; s++)
            {
                PlanTable.Find(table, s, out _);
                planner.Search(world.Actions, world.GoalMask, world.Goal, s, 1000, out _);
            }
        }, Is.Not.AllocatingGCMemory());
    }

    /// <summary>The example of the handbook: how a guard gets rid of an intruder.</summary>
    private static class GuardPlan
    {
        /// <summary>The guard sees the intruder.</summary>
        public const ulong SeesIntruder = 1ul << 0;

        /// <summary>He has the gun.</summary>
        public const ulong HasGun = 1ul << 1;

        /// <summary>It is loaded.</summary>
        public const ulong Loaded = 1ul << 2;

        /// <summary>He has a clip.</summary>
        public const ulong HasClip = 1ul << 3;

        /// <summary>He stands next to the intruder.</summary>
        public const ulong AtIntruder = 1ul << 4;

        /// <summary>The goal.</summary>
        public const ulong IntruderGone = 1ul << 5;

        /// <summary>Set by the game only.</summary>
        public const ulong GunInRack = 1ul << 6;

        /// <summary>Set by the game only.</summary>
        public const ulong ClipsInBox = 1ul << 7;

        /// <summary>The actions, in the order of <see cref="Actions"/>.</summary>
        public enum Do { TakeGun, TakeClip, Reload, Search, RunToIntruder, Shoot, Strike }

        /// <summary>What he can do.</summary>
        public static readonly PlanAction[] Actions =
        {
            new PlanAction(3, need: GunInRack, needNot: HasGun, set: HasGun, clear: 0),
            new PlanAction(2, need: ClipsInBox, needNot: HasClip, set: HasClip, clear: 0),
            new PlanAction(1, need: HasGun | HasClip, needNot: Loaded, set: Loaded, clear: HasClip),
            new PlanAction(5, need: 0, needNot: SeesIntruder, set: SeesIntruder, clear: 0),
            new PlanAction(4, need: SeesIntruder, needNot: 0, set: AtIntruder, clear: 0),
            new PlanAction(1, need: HasGun | Loaded | SeesIntruder, needNot: 0, set: IntruderGone, clear: 0),
            new PlanAction(6, need: AtIntruder, needNot: 0, set: IntruderGone, clear: 0)
        };
    }

    /// <summary>The plans that the handbook states for the guard.</summary>
    /// <param name="facts">The state.</param>
    /// <param name="cost">The stated cost.</param>
    /// <param name="plan">The stated actions.</param>
    [TestCase(GuardPlan.SeesIntruder | GuardPlan.GunInRack | GuardPlan.ClipsInBox, 7, "Reload Shoot TakeClip TakeGun")]
    [TestCase(GuardPlan.SeesIntruder | GuardPlan.GunInRack, 10, "RunToIntruder Strike")]
    [TestCase(GuardPlan.SeesIntruder | GuardPlan.HasGun | GuardPlan.Loaded, 1, "Shoot")]
    [TestCase(GuardPlan.IntruderGone, 0, "")]
    public void Guard(ulong facts, float cost, string plan)
    {
        PlanRule[] table = new Planner().Build(GuardPlan.Actions, GuardPlan.IntruderGone, GuardPlan.IntruderGone, 1000, out bool complete);
        Assert.IsTrue(complete);
        Assert.IsTrue(PlanTable.Find(table, facts, out PlanRule rule));
        Assert.AreEqual(cost, rule.Cost);
        var done = new List<string>();
        while (rule.Action != PlanTable.GoalReached)
        {
            done.Add(((GuardPlan.Do)rule.Action).ToString());
            facts = After(GuardPlan.Actions[rule.Action], facts);
            Assert.IsTrue(PlanTable.Find(table, facts, out rule));
        }
        done.Sort(StringComparer.Ordinal); // gun and clip may be taken in either order
        Assert.AreEqual(plan, string.Join(" ", done));
    }
}
