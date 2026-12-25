# AI behavior: NPC decisions, behavior trees, state machines

Read this whole page before you write the code. Where it applies: NPC and enemy AI, companions, animals, bosses, traffic and other agents that choose what to do: patrol, chase, attack choice, flee, cooldowns, alarms; behavior trees (behaviour trees, BT), blackboards, state machines (FSM), utility AI, planners. Movement, steering and perception are separate steps.

## Which form to use

- **One action, or a scripted scene**: nothing to choose, no tree. Timeline or a coroutine for cutscenes.
- **A few rules in a fixed priority, no action that lasts**: a chain of `if`, highest priority first.
- **A few modes that exclude each other** (idle, combat, dead): an `enum` and a `switch`.
- **Modes with their own start and end work and clear transitions**: a [state machine](../design/patterns-state-command.md#state-machine).
- **Most states would need a way into most others, priorities decide, actions last**: a behavior tree. It has no transitions: each decision asks again, from the top, what is most important.
  - **Programmers own it**: written as code, [below](#example). The fastest form, readable, and ready for Burst.
  - **Designers edit it, up to a few hundred agents**: [Unity Behavior](unity-behavior.md).
  - **Designers edit it or it is loaded, for more agents than that**: [a tree as data](behavior-trees.md#a-tree-as-data).
- **Many options valid at once that differ by degree** (which target, which weapon, which cover): a score per option, at that one decision inside a tree or state. Keep the choice until it ends or another option beats it by a margin.
- **Sequences of actions nobody wrote down** (GOAP, HTN): a planner, only when the design wants surprising plans. Plan rarely, check each step before it runs.

Common mix: a state machine for the modes, a tree or plain code inside each.

## Example

```csharp
public enum Act : byte { None, Flee, Reload, Attack, Patrol }

public struct Guard                       // state of one agent; an array of these for many
{
    public Act Active;
    public float Until, NextAttackAt;     // end times, not countdowns
}

public struct GuardSenses { public float Health; public int Ammo; public bool SeesPlayer; }

public static class GuardBrain
{
    public static void Tick(ref Guard g, in GuardSenses s, float now)
    {
        if (g.Active != Act.None && now >= g.Until) End(ref g, now, finished: true);
        Act next = Decide(g, s, now);
        if (next == g.Active) return;
        if (g.Active != Act.None) End(ref g, now, finished: false);
        g.Active = next;
        g.Until = Begin(next, now);
    }

    // Highest priority first. Reads only, changes nothing.
    static Act Decide(in Guard g, in GuardSenses s, float now)
    {
        if (s.Health < 0.2f) return Act.Flee;
        if (g.Active == Act.Reload) return Act.Reload;                     // goes on until it ends or a line above wins
        if (s.SeesPlayer && s.Ammo == 0) return Act.Reload;
        if (s.SeesPlayer && (g.Active == Act.Attack || now >= g.NextAttackAt)) return Act.Attack;
        return Act.Patrol;
    }

    static float Begin(Act a, float now) => a switch                       // start animation, movement, sound here
    {
        Act.Reload => now + 2f,
        Act.Attack => now + 0.5f,
        _ => float.PositiveInfinity,
    };

    static void End(ref Guard g, float now, bool finished)                 // the only place that stops an action
    {
        if (g.Active == Act.Attack) g.NextAttackAt = now + 1f;             // also when interrupted
        g.Active = Act.None;
    }
}
```

## Rules

- **Three steps per tick**: decide without side effects, end the old action, start the new one. Never the new one first: the old one's clean-up would undo it.
- **Every started action ends exactly once**, through one method; also when the agent dies, is disabled or goes back to its pool.
- **State outside the tree**: one small struct per agent; the logic is static code or one shared tree. No node objects per agent: 2 to 4 times slower than one shared tree at 10,000 agents, and 1.3 KB and more for each ([numbers](../../numbers/ai-behavior.md#one-reactive-tree-in-nine-forms)).
- **Values the decision reads are fields of a struct**, filled before by a perception step at its own rate. No `Dictionary<string, object>` as blackboard: 35 to 90 times the cost of struct fields, and 24 B of garbage per number written ([numbers](../../numbers/ai-behavior.md#blackboard)).
- **Times are end times compared with a `now` that is passed in.** Right at any think rate, in jobs, in tests and in pause.
- **Think every 0.1 to 0.2 s, not every frame**, with the first think spread over the agents; movement and aim stay per frame. Damage, death and stun trigger a decision at once. This saves more than any faster tree. Rates, budgets, jobs: [many agents](ai-scheduling.md).
- **Costs** if 1,000 agents decide in the same frame, from the top of the tree: about 0.02 ms as code, 0.06 ms with one shared tree of node objects, 10 ms with Unity Behavior ([numbers](../../numbers/ai-behavior.md)). For fewer than about a hundred agents choose the form by who edits it, not by speed.
- **Log the decision, not every tick**: agent, old action, new action, reason; one line per change in development builds.

## Open only if

- you need sequences, parallel, repeat, random choices, a blackboard for a group, or the tree is data: [behavior tree rules](behavior-trees.md)
- some hundred agents or more, a time budget, lockstep, Burst or ECS: [many agents](ai-scheduling.md)
- the project uses `com.unity.behavior`: [Unity Behavior](unity-behavior.md)
