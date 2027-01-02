# AI planning: GOAP, action planner, sequences an NPC finds itself

Where it applies: goal oriented action planning (GOAP), an NPC, companion or villager that puts a sequence of actions together by itself (find a weapon, load it, attack; gather, craft, cook, eat), plans that change when the world changes, a planner with goals, costs, preconditions and effects. Behavior trees, scores and state machines, and which of them fits: [AI behavior](ai-behavior.md#which-form-to-use).

## Planner, behavior tree or scores

- **A planner pays off when** many small actions combine in more ways than you want to write down, actions are added often, and the design accepts plans that nobody chose.
- **Two or three known sequences**: branches of a behavior tree (`no ammo: reload`, `no weapon: fetch one`). Shorter, and the designer sees the order.
- **Designers must control the steps**: HTN or a tree. A planner takes any path that is cheaper, also one that looks silly; costs are the only way to steer it.
- **A planner finds the way to one goal.** Which goal counts now (eat, flee, guard) is a priority or a [score](ai-behavior.md#which-form-to-use), decided before.
- It does not know places. "Which tree do I cut" is a search for the nearest target when the action begins, not one action per tree.

## Facts as bits

- **One `ulong` of yes or no facts per agent**, up to 64 for one kind of agent. An action needs some true, some false, and promises to change some. Write the bits as `1ul << n`: `1 << 32` is bit 0 again, without an error.
- **Amounts become a threshold**: "has 5 wood", not a number. The action repeats until the game sets the bit.
- **Facts that exclude each other** (at the shop, at home): the action that sets one also clears the others.
- **Facts that no action promises** are conditions of the world: shop open, path exists, cooldown over, failed a moment ago. Put them into the needs; the plan goes around them.
- **Read the facts from the real state before each decision.** What an action promises is only for planning. Never write it into the facts: the reload may have been interrupted.
- Facts that hold for the whole group (alarm, shop open) are worked out once and joined with the agent's own: `facts = group | own`.

## Plan table: plan once at load for every state (GOAP without a search per agent)

Planned backwards from the goal, a plan is a list of rules: "if these bits have these values, do this action next, and this much cost is left". One table answers **every** state, so agents never search. A decision is one short loop over the rules, without garbage. For 12 facts and 15 actions: 42 rules, 0.026 / 0.046 ms to build, 9.5 / 5.8 ns per decision (IL2CPP / CoreCLR), against 1,065 / 3,682 ns for a search per agent.

Copy [`templates/Planner.cs`](../../templates/Planner.cs) (tests: [`PlannerTests.cs`](../../templates/PlannerTests.cs)) unless the project has its own planner. This section is about the table, the next one about the planner that builds it.

```csharp
PlanAction[] actions = { new PlanAction(cost: 3, need: GunInRack, needNot: HasGun, set: HasGun, clear: 0), /* ... */ };
PlanRule[] table = new Planner().Build(actions, goalMask: IntruderGone, goal: IntruderGone, maxRules: 1000, out bool complete);   // at load
if (PlanTable.Find(table, facts, out PlanRule rule) && rule.Action != PlanTable.GoalReached) Begin(rule.Action);                  // at each think
```

- `PlanAction`: needs `need` true and `needNot` false, and promises to make `set` true and `clear` false. A negative cost, or a fact that is both true and false, throws `ArgumentException`.
- `PlanRule`: in every state where `(facts & Mask) == Value` do `Action` next (the index in `actions`, or `PlanTable.GoalReached`, -1). `Cost` is all that is left to the goal.
- `PlanTable.Find`: the rules are sorted by cost, so the first match is the cheapest plan. `false`: no plan.
- **One table per kind of agent and goal**, built at load, read only, shared by all agents and threads. 24 bytes per rule. The structs hold only numbers, so a `NativeArray<PlanRule>` works in a Burst job.
- **Build it again** when costs or actions change for all agents (difficulty, a new recipe). Costs that differ per agent: [search](#search-per-agent-when-its-costs-differ).
- **A decision without a plan reads the whole table**: 90 / 63 ns with 100 rules, 782 / 571 ns with 1,000.

## Build the plan table or search: the planner

Both methods of `Planner` in [`templates/Planner.cs`](../../templates/Planner.cs) go from the goal backwards, cheapest first:

- `PlanRule[] Build(actions, goalMask, goal, maxRules, out complete)`: for all states at once.
- `bool Search(actions, goalMask, goal, facts, maxRules, out rule)`: for one agent, now. `false`: no plan, or `maxRules` was too few.

`goalMask` names the facts the goal is about, `goal` the values they must have.

- **Always give `maxRules`**: 1,000 to 3,000. The number of rules depends on how freely the actions combine, not only on the number of facts: 20 random worlds with 24 facts and 30 actions gave 6 rules in the middle and 816 at most; the slowest took 9.1 / 4.6 ms.
- **`complete` is false**: the table is still right for every state it answers, the cheapest ones, but states far from the goal have no rule. Show an error in development. Then split the goal (first "is armed", then "intruder gone"), or remove facts that no goal needs.
- Each step leads to a rule further up in the table, so a plan cannot go in a circle as long as the actions keep their promises.

## Search per agent, when its costs differ

Only if the cost of an action depends on the agent at this moment (distance to its nearest target) **and** that must change the kind of action. Otherwise use average costs in the table and pick the nearest target when the action begins.

- Write the costs into the action array, then call `Search`. One `Planner` per thread, not per agent; after the first calls it makes no garbage. It took 1,065 / 3,682 ns for 12 facts and 15 actions and 92 / 51 µs where the table has 816 rules.
- **Plan again only when the action ended or failed, or `(facts & rule.Mask) != rule.Value`**: the rule holds every fact that the rest of the plan needs. After "no plan" wait for a changed fact or about a second: a search without a result is the most expensive one.
- Many agents: [a budget per frame](ai-scheduling.md).

## Example: a guard gets rid of an intruder

```csharp
// A small world for the planner: how a guard gets rid of an intruder.
public static class GuardPlan
{
    public const ulong SeesIntruder = 1ul << 0, HasGun = 1ul << 1, Loaded = 1ul << 2, HasClip = 1ul << 3, AtIntruder = 1ul << 4, IntruderGone = 1ul << 5,
        GunInRack = 1ul << 6, ClipsInBox = 1ul << 7;                                     // set by the game only: no action promises them

    public enum Do { TakeGun, TakeClip, Reload, Search, RunToIntruder, Shoot, Strike }

    static readonly PlanAction[] actions =                                           // same order as Do
    {
        new PlanAction(3, need: GunInRack, needNot: HasGun, set: HasGun, clear: 0),
        new PlanAction(2, need: ClipsInBox, needNot: HasClip, set: HasClip, clear: 0),
        new PlanAction(1, need: HasGun | HasClip, needNot: Loaded, set: Loaded, clear: HasClip),
        new PlanAction(5, need: 0, needNot: SeesIntruder, set: SeesIntruder, clear: 0),
        new PlanAction(4, need: SeesIntruder, needNot: 0, set: AtIntruder, clear: 0),
        new PlanAction(1, need: HasGun | Loaded | SeesIntruder, needNot: 0, set: IntruderGone, clear: 0),
        new PlanAction(6, need: AtIntruder, needNot: 0, set: IntruderGone, clear: 0),
    };

    static readonly PlanRule[] table = new Planner().Build(actions, IntruderGone, IntruderGone, 1000, out _);

    // Ask again when an action ends or fails and at each think. False: nothing to do, or nothing helps.
    public static bool Next(ulong facts, out Do action)
    {
        bool found = PlanTable.Find(table, facts, out PlanRule rule) && rule.Action != PlanTable.GoalReached;
        action = (Do)rule.Action;
        return found;
    }
}
```

With a gun in the rack and clips in the box the guard takes the gun, a clip, reloads and shoots (cost 7). With no clips he runs up and strikes (cost 10). Nobody wrote either sequence.

## Carry out the plan: failed actions, replanning, claimed targets

- **Ask the table at each think and whenever an action ends or fails.** Same answer: go on. Other answer: end the old action, begin the new one, as in the [example for a tree](ai-behavior.md#example). An action that must not be cut (reload) finishes first. There is no stored plan that can become out of date.
- **An action has failed** when its path is blocked, its target is gone, its time is over, or it ended without what it promised: the fact is not true, and for an amount that takes several rounds nothing was added. Set a fact "blocked" for this agent and this action until a time a few seconds ahead, and let the action need it false. Without it the table names the same action again at once, forever.
- **Claim the target when the action begins** (this tree, this seat) and release it in the one method that ends actions, else ten agents run to the same tree.
- **No plan**: do something harmless (idle, patrol) or take the next goal. It is a normal case, not an error.
- **Show the plan in a debug view**: take a copy of the facts, apply `facts = facts & ~SetMask | Set` of the action, look up again, until `GoalReached`.

## Open only if

- some hundred agents or more, a time budget, Burst: [many agents](ai-scheduling.md)
- actions, ends and interruptions in one struct per agent: [AI behavior](ai-behavior.md)
