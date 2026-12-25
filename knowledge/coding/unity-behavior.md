# Unity Behavior (`com.unity.behavior`)

Detail page of [AI behavior](ai-behavior.md). Version 1.0.17, the one for Unity 6000.7. Fits behavior that designers edit in a graph, up to a few hundred agents; Unity limits its work on the package to bug and stability fixes. Costs: [numbers](../../numbers/ai-behavior.md#unity-behavior).

- **Agents tick every frame; there is no rate setting.** For a lower rate disable the component and call `agent.Update()` from a manager. `Wait` and `Time Out` subtract one frame's `Time.deltaTime` per tick and then run too long; `Cooldown` stays right. Own actions store an end time from `Time.time`.
- **Cheap while an action runs, expensive when many nodes finish in one tick.** Let actions run for many frames instead of finishing at once and being repeated.
- **Pool agents.** Each one clones the whole graph in `Awake`, and the package never destroys the clone. Back into the pool: `End()`, then disable (disabling alone ends no action). Out of the pool: `Restart()`, and reset the blackboard values by hand.
- **Sequence and Try In Order resume**: earlier children are not looked at again. To interrupt, set the abort target on Conditional Guard, Priority Abort, Conditional Branch or Repeat While, as a direct child of the composite. An abort restarts the whole composite from its first child: inside a Sequence that repeats the steps already done, so put the watched node under a Try In Order inside the Sequence. It reaches only children of the same composite, and only branches that already ran since the composite started.
- **Watched conditions are polled every tick**, also those that never change. Few of them, and cheap.
- **"Variable Value Changed" never passes in a guard or as an abort condition** that watches a lower priority: it resets when the node starts. Use a comparison of the current value. Own conditions: `IsTrue` without side effects, it may run twice.
- **Blackboard from code**: fetch `BlackboardVariable<T>` once with `GetVariable` and keep it; reading and writing by name compares strings over the whole list every time. Fetch again after assigning a new `Graph`. Changing the contents of a list raises no event: call `InvokeValueChanged()`. Own struct types implement `IEquatable<T>`, else every write boxes.
- **Shared variables** live in the asset, for all agents and scenes: a player keeps their values across scene loads. Set them at the start of a match.
- Renaming a node or variable class breaks the graph assets that use it: choose the name once.
