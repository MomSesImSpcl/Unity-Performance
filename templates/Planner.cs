// Plans sequences of actions (GOAP): facts are bits, actions need some and promise others, and the planner finds the cheapest sequence to a goal.
//
//   const ulong HasAxe = 1ul << 0, HasWood = 1ul << 1, FireBurns = 1ul << 2, AxeInShed = 1ul << 3;   // 1ul, not 1: 1 << 32 is bit 0 again
//   static readonly PlanAction[] Actions =
//   {
//       new PlanAction(2, need: AxeInShed, needNot: HasAxe, set: HasAxe, clear: 0),                  // 0: take the axe
//       new PlanAction(4, need: HasAxe, needNot: 0, set: HasWood, clear: 0),                         // 1: cut wood
//       new PlanAction(1, need: HasWood, needNot: 0, set: FireBurns, clear: HasWood),                // 2: light the fire
//   };
//   PlanRule[] table = new Planner().Build(Actions, FireBurns, FireBurns, 1000, out bool complete);  // once at load, for all agents of this kind
//   ...
//   if (PlanTable.Find(table, facts, out PlanRule rule) && rule.Action != PlanTable.GoalReached) Do(rule.Action);   // at each think; no search, no garbage
//
// Read the facts from the real state of the game before each decision. What an action promises is only for planning.
using System;
using System.Collections.Generic;

/// <summary>An action as the planner sees it: what it needs, what it promises, what it costs.</summary>
public struct PlanAction
{
    /// <summary>The facts that the action looks at.</summary>
    public ulong NeedMask;

    /// <summary>Which of them must be true; the others must be false.</summary>
    public ulong Need;

    /// <summary>The facts that the action promises to change.</summary>
    public ulong SetMask;

    /// <summary>Which of them become true; the others become false.</summary>
    public ulong Set;

    /// <summary>Its cost, 0 or more. You may write it before each <see cref="Planner.Search"/>.</summary>
    public float Cost;

    /// <summary>Describes an action. Facts are bits, written as <c>1ul &lt;&lt; n</c>.</summary>
    /// <param name="cost">0 or more.</param>
    /// <param name="need">Facts that must be true.</param>
    /// <param name="needNot">Facts that must be false.</param>
    /// <param name="set">Facts that it promises to make true.</param>
    /// <param name="clear">Facts that it promises to make false.</param>
    /// <exception cref="ArgumentException">The cost is negative or no number, or a fact is both true and false.</exception>
    public PlanAction(float cost, ulong need, ulong needNot, ulong set, ulong clear)
    {
        if (!(cost >= 0) || (need & needNot) != 0 || (set & clear) != 0) throw new ArgumentException("negative cost, or a fact both true and false");
        NeedMask = need | needNot;
        Need = need;
        SetMask = set | clear;
        Set = set;
        Cost = cost;
    }
}

/// <summary>In every state where <c>(facts &amp; Mask) == Value</c>: do <see cref="Action"/> next. 24 bytes, only numbers, so it also fits into a <c>NativeArray</c> for Burst.</summary>
public struct PlanRule
{
    /// <summary>The facts that the rest of the plan depends on.</summary>
    public ulong Mask;

    /// <summary>The values that they must have.</summary>
    public ulong Value;

    /// <summary>All that is left to the goal, with this action.</summary>
    public float Cost;

    /// <summary>Index of the action, or <see cref="PlanTable.GoalReached"/>.</summary>
    public int Action;
}

/// <summary>Reads the table that <see cref="Planner.Build"/> makes. All agents and threads can share one.</summary>
public static class PlanTable
{
    /// <summary>The value of <see cref="PlanRule.Action"/> when nothing is left to do.</summary>
    public const int GoalReached = -1;

    /// <summary>Finds the next action of the cheapest plan. The rules are sorted by cost, so the first match is the cheapest. Without a plan it reads the whole table.</summary>
    /// <param name="table">The rules.</param>
    /// <param name="facts">The state of the agent now.</param>
    /// <param name="rule">Receives the rule.</param>
    /// <returns><see langword="false"/> if there is no plan.</returns>
    public static bool Find(PlanRule[] table, ulong facts, out PlanRule rule)
    {
        for (int i = 0; i < table.Length; i++)
            if ((facts & table[i].Mask) == table[i].Value)
            {
                rule = table[i];
                return true;
            }
        rule = default;
        return false;
    }
}

/// <summary>Plans backwards from a goal, cheapest first. It keeps its lists, so after the first calls <see cref="Search"/> makes no garbage. One per thread, not per agent.</summary>
public sealed class Planner
{
    /// <summary>Rules that were found but may still be beaten by cheaper ones.</summary>
    private readonly List<PlanRule> _open = new List<PlanRule>();

    /// <summary>Final rules, sorted by cost.</summary>
    private readonly List<PlanRule> _done = new List<PlanRule>();

    /// <summary>Plans for all states at once. Call it at load and keep the table.</summary>
    /// <param name="actions">What agents of this kind can do. <see cref="PlanRule.Action"/> is an index in here.</param>
    /// <param name="goalMask">The facts that the goal is about.</param>
    /// <param name="goal">The values that they must have.</param>
    /// <param name="maxRules">The most rules, 1,000 to 3,000: how many there are depends on how freely the actions combine.</param>
    /// <param name="complete"><see langword="false"/> if <paramref name="maxRules"/> was too few. The table is still right for every state that it answers, but states far from the goal have no rule.</param>
    /// <returns>The table for <see cref="PlanTable.Find"/>.</returns>
    public PlanRule[] Build(PlanAction[] actions, ulong goalMask, ulong goal, int maxRules, out bool complete)
    {
        complete = Run(actions, goalMask, goal, maxRules, false, 0);
        return _done.ToArray();
    }

    /// <summary>Plans for one agent, now. Only for costs that differ per agent; otherwise a table is much faster.</summary>
    /// <param name="actions">See <see cref="Build"/>.</param>
    /// <param name="goalMask">See <see cref="Build"/>.</param>
    /// <param name="goal">See <see cref="Build"/>.</param>
    /// <param name="facts">The state of the agent.</param>
    /// <param name="maxRules">See <see cref="Build"/>. It also limits the time of a search without a result, the most expensive one.</param>
    /// <param name="rule">Receives the next action. It stays right while <c>(facts &amp; rule.Mask) == rule.Value</c>.</param>
    /// <returns><see langword="false"/> if there is no plan, or <paramref name="maxRules"/> was too few.</returns>
    public bool Search(PlanAction[] actions, ulong goalMask, ulong goal, ulong facts, int maxRules, out PlanRule rule)
    {
        bool found = Run(actions, goalMask, goal, maxRules, true, facts);
        rule = found ? _done[_done.Count - 1] : default;
        return found;
    }

    /// <summary>Goes from the goal backwards, cheapest first, and leaves the rules in <see cref="_done"/>.</summary>
    /// <param name="actions">See <see cref="Build"/>.</param>
    /// <param name="goalMask">See <see cref="Build"/>.</param>
    /// <param name="goal">See <see cref="Build"/>.</param>
    /// <param name="maxRules">See <see cref="Build"/>.</param>
    /// <param name="oneState">Whether to stop at the first rule that answers <paramref name="facts"/>.</param>
    /// <param name="facts">See <see cref="Search"/>.</param>
    /// <returns>For one state whether it has a rule, otherwise whether the table is complete.</returns>
    private bool Run(PlanAction[] actions, ulong goalMask, ulong goal, int maxRules, bool oneState, ulong facts)
    {
        _open.Clear();
        _done.Clear();
        _open.Add(new PlanRule { Mask = goalMask, Value = goal & goalMask, Action = PlanTable.GoalReached });
        while (_open.Count > 0)
        {
            int best = 0;
            for (int i = 1; i < _open.Count; i++)
                if (_open[i].Cost < _open[best].Cost) best = i;
            PlanRule r = _open[best];
            _open[best] = _open[_open.Count - 1];
            _open.RemoveAt(_open.Count - 1);

            if (Covered(r)) continue;
            if (_done.Count == maxRules) return false;
            _done.Add(r);
            if (oneState && (facts & r.Mask) == r.Value) return true;

            for (int a = 0; a < actions.Length; a++)
            {
                PlanAction x = actions[a];
                ulong hit = x.SetMask & r.Mask;
                if (hit == 0 || (hit & (x.Set ^ r.Value)) != 0) continue; // changes nothing we want, or breaks it
                ulong keep = r.Mask & ~x.SetMask;
                if ((keep & x.NeedMask & (r.Value ^ x.Need)) != 0) continue; // needs the opposite of what must stay
                var before = new PlanRule { Mask = keep | x.NeedMask, Value = (r.Value & keep) | x.Need, Cost = r.Cost + x.Cost, Action = a };
                if (!Covered(before)) _open.Add(before);
            }
        }
        return !oneState;
    }

    /// <summary>Tells whether a cheaper rule already answers every state of this one.</summary>
    /// <param name="r">The rule.</param>
    /// <returns><see langword="true"/> if it does.</returns>
    private bool Covered(in PlanRule r)
    {
        for (int i = 0; i < _done.Count; i++)
        {
            PlanRule d = _done[i];
            if ((r.Mask & d.Mask) == d.Mask && ((r.Value ^ d.Value) & d.Mask) == 0) return true;
        }
        return false;
    }
}
