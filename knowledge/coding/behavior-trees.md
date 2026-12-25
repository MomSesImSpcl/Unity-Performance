# Behavior trees: rules every tree needs, and trees as data

Detail page of [AI behavior](ai-behavior.md), which has the hand-written form.

## Meaning of the nodes

The same names mean different things per library. Decide and write down, per tree or in the shared base code:

- **Resume or reactive.** A sequence that resumes tests a guard once, on entry, and never again while the action runs. A reactive one tests the guards before the running child on every tick. A guard that has to end a running action ("target still visible") must be reactive.
- **What a sequence does after a failure and after an interruption**: start at the first child (usual) or at the failed one.
- **Selector**: first child that does not fail, in priority order. Its earlier children are tested again on every tick only when it is reactive.

## Running, ending, interrupting

- **Decide, then end, then start.** (1) Test conditions without side effects and pick the action, (2) if it differs from the running one, end that, (3) start the new one. Starting first lets the old action's clean-up undo what the new one just set (NavMeshAgent target, animator trigger, reserved cover).
- **Every started action ends exactly once**, through one method, with the reason (finished or interrupted). It is called when the action finishes, when another one is picked, and when the agent dies, is disabled or goes back to its pool. Never start another branch from inside it.
- **Cooldowns and timeouts are end times in the agent's state** (`now >= state.NextAttackAt`), with `now` passed into the tick: right at any think rate, in jobs, in tests and in pause. Not a countdown by `Time.deltaTime` inside the node: it runs late when the agent does not think every frame. Decide what an interruption does to the cooldown; if it clears it, a flickering condition restarts the attack every few frames.
- **Random and weighted choices are drawn once**, when the branch is entered, and stored in the state. Drawing on every tick changes the action every tick. One random state per agent, so that results do not depend on the order of agents or threads.
- **Repeat** returns "running" after each round and goes on at the next tick; else a child that finishes at once is an endless loop inside one frame.
- **Parallel** only when needed: with it an agent has a set of running actions instead of one. One action plus side work on its own timer (aim, look, barks) covers most cases. If you need it, fix the rules: when it succeeds, when it fails, which result wins in the same tick, and that every child still running is ended before the node returns.

## State and blackboard

- **The tree is shared and never changes; the state is one small struct per agent**: running action, its end time, cooldown end times, chosen random child, random state. No node objects per agent: a tree of objects per agent was 2 to 4 times slower at 10,000 agents and cost 1.3 KB and more each ([numbers](../../numbers/ai-behavior.md#one-reactive-tree-in-nine-forms)).
- **Blackboard = fields of a struct.** No `Dictionary<string, object>`: a lookup per read, garbage per written number ([numbers](../../numbers/ai-behavior.md#blackboard)). Names only where the tree is data: turn them into slot numbers of one array per type when the tree is loaded.
- **Knowledge of a group** (alarm, last known player position) lives once per group, is written by one owner before the agents think, and is read-only while they think. Agents hand in requests; the owner merges them.
- **Conditions have no side effects** and read the agent's own data or a snapshot of the world. Costly ones (raycast, path length) are computed by the perception step at its own rate and stored as fields.

## A tree as data

Only when designers edit the tree or it is loaded; otherwise write it as code.

- **On the main thread: one tree of node objects per kind of agent**, built when it is loaded, never changed afterwards, shared by all its agents: `Tick(ref AgentState state, float now)`. A condition or action can be any class, and no other form was faster on both backends ([numbers](../../numbers/ai-behavior.md#one-reactive-tree-in-nine-forms)).
- **In Burst jobs: a jump table**, because jobs cannot hold objects. One entry per condition and action, in priority order; a condition holds the index to go on with when it is true and the one when it is false, an action ends the walk. Composites vanish when the table is built. The tick is one loop over one array, no recursion, no virtual call:

```csharp
public struct Step { public byte Kind, Slot; public short OnTrue, OnFalse; public float Limit; }

static int Decide(ReadOnlySpan<Step> tree, ReadOnlySpan<float> values)     // values: the blackboard, by slot number
{
    for (int i = 0; ;)
    {
        ref readonly Step x = ref tree[i];
        bool ok;
        switch (x.Kind)
        {
            case 0: ok = values[x.Slot] < x.Limit; break;
            case 1: ok = values[x.Slot] > x.Limit; break;
            default: return x.Slot;         // action number
        }
        i = ok ? x.OnTrue : x.OnFalse;
    }
}
```

- Outside jobs the jump table was up to 1.8 times faster than shared node objects on CoreCLR, but up to 2.1 times slower on IL2CPP. A recursive walk over an array of nodes was never faster.
- Check the table when it is built: every index inside the array, every path ends at an action, indices only grow (then no walk can loop).
- Subtrees are copied into the table when it is built.
- Actions that report "failed" while running, and sequences that resume, need the index to go on with in the agent's state; keep that to the few places that need it.
