# AI behavior: NPC decisions, behavior trees, state machines

Read this whole page before you write the code. Where it applies: NPC and enemy AI, companions, animals, bosses, traffic and other agents that choose what to do: patrol, chase, attack choice, flee, cooldowns, alarms; behavior trees (behaviour trees, BT), blackboards, state machines (FSM), utility AI, planners. Movement, steering and perception are separate steps.

## Which form to use

- **One action, or a scripted scene**: nothing to choose, no tree. Timeline or a coroutine for cutscenes.
- **A few rules in a fixed priority, no action that lasts**: a chain of `if`, highest priority first.
- **A few modes that exclude each other** (idle, combat, dead): an `enum` and a `switch`.
- **Modes with their own start and end work and clear transitions**: a [state machine](state-machines.md).
- **Most states would need a way into most others, priorities decide, actions last**: a behavior tree. It has no transitions: a reactive tree asks again on each tick, from the top, what is most important.
  - **Programmers own it**: written as code, [below](#example). The fastest form, readable, and ready for Burst.
  - **Designers edit it, up to a few hundred agents**: [Unity Behavior](unity-behavior.md).
  - **Designers edit it or it is loaded, for more agents than that**: [a tree as data](behavior-trees.md#a-tree-as-data).
- **Many options valid at once that differ by degree** (which target, which weapon, which cover): a score per option, at that one decision inside a tree or state. Keep the choice until it ends or another option beats it by a margin.
- **Sequences of actions nobody wrote down** (find a weapon, load it, attack; gather, craft, eat): a planner (GOAP), only when many actions combine in more ways than you want to write and the design accepts plans that nobody chose. With up to 64 yes or no facts, plan once at load into a table that answers every state: no search per agent ([AI planning](ai-planning.md)). With a search per agent, plan rarely. Check each step before it runs. HTN when designers keep control: they write how a task splits into steps.

Common mix: a state machine for the modes, a tree or plain code inside each.

## Example

```csharp
public enum Act : byte { None, Flee, Reload, Attack, Chase, Patrol }

public struct Guard                       // state of one agent; an array of these for many
{
    public Act Active;
    public int Ammo;
    public double Until, NextAttackAt;    // end times, not countdowns
}

public struct GuardSenses { public float Health; public bool SeesPlayer; }

public static class GuardBrain
{
    // now: Time.timeAsDouble. true: another action began, the caller starts its animation, movement and sound.
    public static bool Tick(ref Guard g, in GuardSenses s, double now)
    {
        if (g.Active != Act.None && now >= g.Until) End(ref g, now, finished: true);
        Act next = Decide(g, s, now);
        if (next == g.Active) return false;
        if (g.Active != Act.None) End(ref g, now, finished: false);
        Begin(ref g, next, now);
        return true;
    }

    // Death, disable, back to the pool.
    public static void Stop(ref Guard g, double now) { if (g.Active != Act.None) End(ref g, now, finished: false); }

    // Highest priority first. Reads only, changes nothing.
    static Act Decide(in Guard g, in GuardSenses s, double now)
    {
        if (s.Health < 0.2f) return Act.Flee;
        if (g.Active == Act.Reload || g.Active == Act.Attack) return g.Active;  // goes on until it ends or a line above wins
        if (s.SeesPlayer && g.Ammo == 0) return Act.Reload;
        if (s.SeesPlayer && now >= g.NextAttackAt) return Act.Attack;
        return s.SeesPlayer ? Act.Chase : Act.Patrol;
    }

    static void Begin(ref Guard g, Act a, double now)
    {
        g.Active = a;
        g.Until = a switch { Act.Reload => now + 2, Act.Attack => now + 0.5, _ => double.PositiveInfinity };
        if (a == Act.Attack) g.Ammo--;
    }

    // The only place that stops an action.
    static void End(ref Guard g, double now, bool finished)
    {
        if (g.Active == Act.Attack) g.NextAttackAt = now + 1;                   // also when interrupted
        if (g.Active == Act.Reload && finished) g.Ammo = 6;                     // before the next decision reads it
        g.Active = Act.None;
    }
}
```

## Rules

- **Three steps per tick**: decide without side effects, end the old action, start the new one. Never the new one first: the old one's clean-up would undo it.
- **Every started action ends exactly once**, through one method; also when the agent dies, is disabled or goes back to its pool. What it achieved (ammo refilled) is in the state before the next decision reads it, else the same action starts again on the old value.
- **State outside the tree**: one small struct per agent; the logic is static code or one shared tree. No node objects per agent: 2 to 4 times slower than one shared tree at 10,000 agents, and 1.3 KB and more for each ([numbers](../../numbers/ai-behavior.md#one-reactive-tree-in-nine-forms)).
- **Values the decision reads are fields of a struct**, filled before by a perception step at its own rate. No `Dictionary<string, object>` as blackboard: 35 to 90 times the cost of struct fields, and 24 B of garbage per number written ([numbers](../../numbers/ai-behavior.md#blackboard)).
- **Times are end times in `double`, compared with a `now` that is passed in.** Right at any think rate, in jobs, in tests and in pause.
- **Think every 0.1 to 0.2 s, not every frame**, with the first think spread over the agents; movement and aim stay per frame. Damage, death and stun trigger a decision at once. At 60 frames per second that saves 6 to 12 times, with any form. Rates, budgets, jobs: [many agents](ai-scheduling.md).
- **Costs of the tree itself** if 1,000 agents decide in the same frame, from the top (conditions that do real work come on top): about 0.02 ms as code and 0.06 ms with one shared tree of node objects, 8 branches each; 10 ms with Unity Behavior, 31 nodes ([numbers](../../numbers/ai-behavior.md)). For fewer than about a hundred agents choose the form by who edits it, not by speed.
- **Log the decision, not every tick**: agent, old action, new action, reason; one line per change in development builds.

## Open only if

- you need sequences, parallel, repeat, random choices, a blackboard for a group, or the tree is data: [behavior tree rules](behavior-trees.md)
- some hundred agents or more, a time budget, lockstep, Burst or ECS: [many agents](ai-scheduling.md)
- the project uses `com.unity.behavior`: [Unity Behavior](unity-behavior.md)
- an NPC has to find sequences of actions by itself (GOAP: goals, costs, preconditions, effects): [AI planning](ai-planning.md)
