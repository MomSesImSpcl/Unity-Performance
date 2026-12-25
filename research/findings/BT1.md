# BT1: Behavior trees and AI execution

- URL: see "Sources read" (one row per source; full rows for `research/sources.md` are in the session's `sources-BT1.md`)
- Retrieved: 2026-12-25
- License: per source, below
- Status: done (23 findings; open points only as probes P1 to P7 and in `## Remaining uncertainties`)

Method: source reading and documentation. No Unity run, no benchmark by this file. Measured numbers are quoted from V51A-F05 only. Every line number below is the file at the stated version.

## Findings

### BT1-F01: Unity Behavior 1.0.17: one tick is a work list over the active nodes, with a clock read per processed node and linear list operations
- Topics: unity-compat, algorithms-collections
- Claim: `BehaviorGraphAgent.Update` calls `BehaviorGraph.Tick`, which ticks the root module only (subgraphs are ticked by the node that runs them). A tick (1) adds every active node with status Running to `m_NodesToTick`, (2) evaluates the observer conditions of every active composite, (3) takes nodes from the front of the list (`List.RemoveAt(0)`), calls `Update`, and on success or failure ends the branch and puts the parent at the front (`Insert(0, ...)`). A node whose child runs returns `Waiting` and is not updated until the child ends. `Time.realtimeSinceStartupAsDouble` is read before every processed node; a tick of more than 1 s logs an exception, calls `Debug.Break` and gives up the rest of the tick.
- Mechanism: a running leaf costs one list pass, one clock read and one virtual call, whatever the tree size: that is why V51A-F05 measured about 0.3 us for a running leaf at 7 to 127 nodes. A finished node costs clock read, `List.Contains`, `Insert(0)`, `RemoveAt(0)`, two `HashSet` operations, an iterative branch end and virtual calls: that is the 7-12 us for a full walk of 31 nodes.
- Conditions: cheap while leaves run for many ticks; expensive when many leaves finish in the same tick. Infinite loops of instantly finishing children hang one frame for up to 1 s.
- Applies to: IL2CPP, CoreCLR, Editor; package `com.unity.behavior` 1.0.17
- Unity 6.7: available as is
- Evidence: E1 (package source read: `Runtime/Execution/BehaviorGraphModule.cs` 73-124, 131-153, 159-201, 247-272; `BehaviorGraph.cs` 80-83; `Components/BehaviorGraphAgent.cs` 726-746); costs E5 in V51A-F05
- Overlaps: `knowledge/packages/world-gameplay.md` (`com.unity.behavior`)

### BT1-F02: Unity Behavior: there is no tick rate setting, and its timers assume one tick per frame
- Topics: unity-compat
- Claim: the agent ticks every frame while enabled; nothing in the component sets an interval, an offset or a distance rule. `Wait`, `Time Out` subtract `Time.deltaTime` once per tick, `Cooldown` compares `Time.time`. Agents ticked by hand at a lower rate (component disabled, `BehaviorGraphAgent.Update()` or `BehaviorGraph.Tick()` called by a manager) therefore wait and time out too late by the factor of skipped frames, while cooldowns stay right.
- Mechanism: ticking every 4th frame subtracts one frame's delta per four frames.
- Conditions: only when the graph is not ticked every frame. Custom actions that must work at any rate store an end time taken from the game clock. `Update()` of the agent is public, starts the graph on first use and does not check `enabled`.
- Applies to: `com.unity.behavior` 1.0.17
- Unity 6.7: available as is
- Evidence: E1 (`Nodes/Actions/Delay/WaitAction.cs` 19-38, `Nodes/Decorators/TimeoutModifier.cs` 42-49, `Nodes/Decorators/CooldownModifier.cs` 22-53, `BehaviorGraphAgent.cs` 726-746); the slowdown factor is derived, not run

### BT1-F03: Unity Behavior: Sequence and Try In Order have memory; reactivity needs observer aborts, which poll and restart the whole parent composite
- Topics: unity-compat
- Claim: both composites keep `m_CurrentChild` and never look at earlier children again while a child runs. Since 1.0.15 the nodes Conditional Guard (Modifier), Priority Abort, Conditional Branch and Repeat While can watch their conditions with abort target Self, Lower Priority or Both, only as direct children of Sequence or Try In Order. The conditions are polled once per tick for every active composite, before any node updates. The first hit ends the whole parent composite (children first, `OnEnd` called), then starts it again from child 0 in the same tick; at most one abort per tick and graph module.
- Mechanism: "observer" here is not an event subscription: every watched condition is evaluated every tick, so cost grows with the watched conditions of the active composites.
- Conditions: (a) in a Sequence an abort runs the earlier steps again: put the watched node under Try In Order inside the Sequence. (b) A condition that changes because of a leaf in the same tick is seen in the next tick. (c) A watched node that has not run since the graph started or since its composite restarted is skipped (status Uninitialized), so only branches left of the running one can interrupt. (d) Deep reactivity needs a watched node at each level: an observer reaches only the siblings under its own parent.
- Applies to: `com.unity.behavior` 1.0.15 to 1.0.17
- Unity 6.7: available as is
- Evidence: E1 (`Composites/SequenceComposite.cs` 21-51, `Composites/SelectorComposite.cs` 20-49, `BehaviorGraphModule.cs` 598-693, `Authoring/.../GraphAssetProcessor.cs` 402-432; package docs `observer-abort-mechanics.md`, `observer-abort-troubleshoot.md`)

### BT1-F04: Unity Behavior: a guard on "Variable Value Changed" can never pass; the condition works only in nodes that keep watching while their child runs
- Topics: unity-compat
- Claim: the condition sets a flag from the variable's event, only between its `OnStart` and `OnEnd`; `OnStart` clears the flag and so does reading `IsTrue`. Conditional Guard (both variants) and Conditional Branch call `OnStart` on their conditions and test them immediately afterwards, so the test is always false. As a watched condition with target Lower Priority it also stays false: the node has ended, its conditions got `OnEnd`, and changes are no longer recorded.
- Conditions: usable in Fail and Restart (Flow/Abort), which start the child first and test on every tick. For guards and observer aborts use a test of the current value ("Variable Comparison" or a custom condition that reads the blackboard). The same applies to own conditions that consume an event: `IsTrue` must be free of side effects, because an abort check and the restarted node evaluate it one after the other.
- Applies to: `com.unity.behavior` 1.0.17
- Unity 6.7: available as is
- Evidence: E1 for the code paths (`Conditions/VariableValueChangedCondition.cs` 23-66; `Nodes/Decorators/ConditionalGuardModifier.cs` 53-70, 93-100; `Nodes/Actions/Conditional/ConditionalGuardAction.cs` 30-37; `Nodes/Composites/BranchingConditionComposite.cs` 66-80; `Nodes/Decorators/Aborts/AbortModifier.cs` 79-98, `RestartModifier.cs` 48-84); the outcome is derived, not run (P7)

### BT1-F05: Unity Behavior: every agent gets its own copy of the whole graph, and the copy is not destroyed with the agent
- Topics: allocation-gc, unity-compat
- Claim: `Init` (from `Awake`) calls `ScriptableObject.Instantiate` on the graph asset: all modules, nodes and blackboard variables are cloned as managed objects per agent, then a node set is built and `OnSetup` runs on every node. On destroy or graph change the instance is ended and `OnTeardown` runs, but the package contains no `Object.Destroy` for the instance: the cloned ScriptableObject stays until `Resources.UnloadUnusedAssets` or a scene change that triggers it. Disabling the agent neither ends nor resets the graph: the component has no `OnDisable`, a running node keeps its state and does not get `OnEnd`.
- Mechanism: V51A-F05 measured 0.1-0.4 ms and 10-13 KB managed per 31-node agent for this set-up.
- Conditions: pool agents instead of spawning them; when a pooled agent returns, call `End()` before disabling it (stops movement and other started work) and `Restart()` when it is reused; without `Restart()` an ended agent keeps ticking an empty graph and does nothing. Blackboard values are kept by both calls, reset them by hand.
- Applies to: `com.unity.behavior` 1.0.17
- Unity 6.7: available as is
- Evidence: E1 (`BehaviorGraph.cs` 141-155, 187-244; `BehaviorGraphAgent.cs` 166-169, 339-371, 672-720, 749-759; no `Object.Destroy` or `OnDisable` found in `Runtime/`); that the clone survives is derived from Unity's object rules, probe wanted (P6)

### BT1-F06: Unity Behavior blackboard: typed heap objects, per agent, found by name with a linear string search; shared variables add two lookups per read
- Topics: allocation-gc, unity-compat, algorithms-collections
- Claim: a blackboard is a `List<BlackboardVariable>` of class instances plus a dictionary from a 128-bit GUID. `BlackboardVariable<T>` stores a typed field; `Value` reads without boxing, the setter compares with `EqualityComparer<T>.Default` and raises `OnValueChanged` synchronously, inside the setter, only when the value differs. `ObjectValue` boxes and converts through `Convert.ChangeType`. `BehaviorGraphAgent.GetVariable(name)` and `SetVariableValue(name, value)` compare strings over the list; the setter by name always visits every module (it sets same-named variables of static subgraphs too), the one by GUID stops at the first hit. A shared variable resolves its source in the shared asset's dictionary on every `Value` read and write; its change event is forwarded to each graph only between `Start` and `End`.
- Conditions: at start fetch `BlackboardVariable<T>` once with `GetVariable`, keep it and use `.Value`; fetch again after assigning `Graph`, `Init` or `Deserialize`, which build new variables. Changing the contents of a list or class held by a variable raises no event: call `InvokeValueChanged()`. A struct type for `T` should implement `IEquatable<T>`, else the setter's comparison boxes. Shared variables live in the shared asset for all agents of all scenes; the package restores the authored values only when Play Mode ends in the Editor, so a player keeps them across scene loads and restarts of a match.
- Applies to: `com.unity.behavior` 1.0.17
- Unity 6.7: available as is
- Evidence: E1 (`Blackboard/BlackboardVariable.cs` 134-160, 192-196; `Blackboard/Blackboard.cs` 18-23, 95-160, 212-259; `Blackboard/SharedBlackboardVariable.cs` 22-39, 76-135; `BehaviorGraphAgent.cs` 541-580; `RuntimeBlackboardAsset.cs` 73-143); "a player keeps them" is derived from the Editor-only restore code
- Overlaps: `knowledge/design/scriptableobjects-runtime.md`

### BT1-F07: Unity Behavior: maintenance state: supported with bug and stability fixes, reduced investment, still released
- Topics: unity-compat
- Claim: the original team was let go in February 2025 (its own post). A Unity engineering manager answered on 2025-04-10 that the package stays a released Unity 6 package, limited to bug fixes and stability. Since then 1.0.9 to 1.0.17 came out; 1.0.15 (2026-02-02) even added observer aborts, 1.0.16 (2026-05-26) `OnSetup` and `OnTeardown`, 1.0.17 (2026-11-02) CoreCLR Editor fixes. No public statement about a successor was found. The source is readable in the package cache, under the Unity Terms of Service (not open source).
- Conditions: acceptable for designer-edited behavior of tens to a few hundred agents; plan for no new features. Known limits from the changelog: a renamed node or variable type breaks the graph asset (`SerializeReference`), runtime serialization does not restore shared variables and does not support dynamic subgraphs, condition checks see changes made in the same tick only in the next one.
- Applies to: Unity 6000.0 to 6000.7
- Unity 6.7: 1.0.17 is both the minimum and the recommended version in the package manifest of 6000.7.1f1
- Evidence: E1 (package `CHANGELOG.md`, `package.json`, `LICENSE.md`, `understand-limitations.md`; forum thread, retrieved 2026-12-25)

### BT1-F08: "Sequence" and "Selector" mean different things: which children are checked again differs per library
- Topics: csharp-general, algorithms-collections
- Claim: what each implementation really does while a later child is running:

  | Implementation | Earlier children checked again? | After a failure (sequence) | After an abort from above |
  | --- | --- | --- | --- |
  | BehaviorTree.CPP `Sequence`, `Fallback` | no | next run starts at child 0 | starts at child 0 |
  | BehaviorTree.CPP `ReactiveSequence`, `ReactiveFallback` | yes, every child from 0, every tick | child 0 | child 0 |
  | BehaviorTree.CPP `SequenceWithMemory` | no | next run starts at the child that failed | keeps its index too: `halt` deliberately does not reset it |
  | Unity Behavior `Sequence`, `Try In Order` | no; watched conditions restart the composite (F03) | child 0 | child 0 |
  | NPBehave `Sequence`, `Selector` | no; observing decorators stop it by event (`Stops`) | child 0 | child 0 |
  | Fluid Behavior Tree `Sequence`, `Selector` | no; no abort feature | child 0 after the tree resets | child 0 |
  | Behavior Designer composites | no, unless the composite's Abort Type watches its conditionals (default None) | not read | not read |
  | Unreal composites | no; decorators with Observer Aborts react to blackboard events | not read | not read |

- Mechanism: without memory or reactivity spelled out, a guard written as the first child of a plain sequence is tested once, on entry, and never while the action runs.
- Conditions: an agent that writes or ports a tree states for every composite: "resume" (memory) or "reactive", and what the index does on failure and on abort. "Sequence with memory" is not a synonym for "resumes the running child": in BehaviorTree.CPP the plain Sequence already does that.
- Applies to: any hand-written tree
- Unity 6.7: available as is (semantics)
- Evidence: E2 (BehaviorTree.CPP 4a4d1ca `src/controls/sequence_node.cpp` 32-103, `reactive_sequence.cpp` 25-96, `reactive_fallback.cpp` 25-96, `sequence_with_memory_node.cpp` 24-98; Fluid 2781317 `Sequence.cs` 7-19, `CompositeBase.cs` 5-14), E3 (NPBehave a1bc967 `Composite/Selector.cs` 16-60), E1 (Unity Behavior as in F03; Behavior Designer and Unreal documentation pages)
- Overlaps: none

### BT1-F09: Order at an interruption: most libraries end the old branch first, BehaviorTree.CPP's reactive nodes start the new one first
- Topics: csharp-general
- Claim: Unity Behavior ends the composite with all running children, then starts it again. NPBehave calls `Stop` on the running child and starts the next one only in `ChildStopped`. BehaviorTree.CPP's reactive nodes tick child i first, and only when it returns RUNNING halt all other children: `onStart` of the new action runs before `onHalted` of the old one.
- Mechanism: with new-before-old, two actions own the same resource for a moment (NavMeshAgent destination, animator trigger, reserved cover point), and the late clean-up of the old one undoes what the new one just set.
- Conditions: for hand-written trees split the tick in three: (1) evaluate conditions without side effects and pick the leaf, (2) if it differs from the active leaf, end the active leaf, (3) start the new one. This also keeps the condition pass free to run in a job.
- Applies to: any hand-written tree
- Unity 6.7: available as is
- Evidence: E1 (`BehaviorGraphModule.cs` 617-625), E3 (NPBehave `Composite/Selector.cs` 33-60, 78-89; `Node.cs` 113-169), E2 (BehaviorTree.CPP `reactive_fallback.cpp` 34-64, `src/action_node.cpp` 174-211)

### BT1-F10: Clean-up exactly once: libraries disagree whether the end callback also runs on normal completion
- Topics: csharp-general
- Claim: Unity Behavior and Fluid call one end method (`OnEnd`, `OnExit`) after success, failure and abort; Unity sets the status to Interrupted before an aborting `OnEnd`, so the node can tell. BehaviorTree.CPP calls `onHalted` only for a node that is still RUNNING when it is halted: on success or failure the action must clean up itself. NPBehave has no end callback: a node must call `Stopped(result)` exactly once, may do it later than the `Stop` request, and asserts on a double stop.
- Mechanism: a duplicate end is caught by a per-node running flag (`IsRunning` in Unity Behavior, `_exit` in Fluid, node state in NPBehave).
- Conditions: hand-written: one `EndLeaf(agent, leaf, reason)` function called from exactly two places (result other than Running; the active leaf changes or the agent is disabled, pooled or destroyed), and it sets the active leaf to "none" before it returns. Never start or end another branch from inside the end callback: Unity Behavior logs an error for it.
- Applies to: any hand-written tree
- Unity 6.7: available as is
- Evidence: E1 (Unity Behavior `Node.cs` 123-136, 203-213), E2 (BehaviorTree.CPP `src/action_node.cpp` 174-211; Fluid `Tasks/TaskBase.cs` 21-47, 71-104), E3 (NPBehave `Node.cs` 129-169)

### BT1-F11: Parallel: the policy, the treatment of finished children and the early exit differ, and a parallel ends the "one active leaf" model
- Topics: csharp-general, memory-layout
- Claim: BehaviorTree.CPP's `Parallel` uses thresholds (default: all must succeed, one failure fails), does not tick a finished child again until the parallel ends, and returns as soon as a threshold is met, so children further right are not ticked in that tick. Unity Behavior has four variants (all complete, any completes, any succeeds, any fails); on start, a child that finishes at once can end the node before the later children were ever started. Fluid remembers successes and fails on the first failure after ticking all children. Unreal has no general parallel: Simple Parallel (one main task plus a background subtree), services and observer aborts replace it, because full parallels make event-driven execution hard.
- Mechanism: with no parallel, one running leaf fixes the whole active path, so per-agent state is one leaf index. With a parallel the state is a set: a mask of running children plus a result mask per parallel node.
- Conditions: prefer "one action plus periodic side work" (a service with its own timer, or a separate system for aiming, perception and barks) over a parallel in trees for many agents. If a parallel is needed, write down: success and failure rule, which of two results in the same tick wins, that finished children are not ticked again, and that every still running child is ended before the node returns.
- Applies to: any hand-written tree
- Unity 6.7: available as is
- Evidence: E2 (BehaviorTree.CPP `src/controls/parallel_node.cpp` 24-131, Fluid `Composites/Parallel.cs` 10-56), E1 (Unity Behavior `Composites/ParallelAnyComposite.cs` 20-168; Unreal overview page, "Concurrent Behaviors")

### BT1-F12: Cooldown and timeout: from start or from end, fail or wait, kept or cleared by an abort: four libraries, four answers
- Topics: csharp-general
- Claim:

  | | Starts counting | While cooling | After an abort | Clock |
  | --- | --- | --- | --- | --- |
  | Unity Behavior Cooldown | at start, set again at normal end | fails | keeps the stamp taken at start | `Time.time` |
  | NPBehave Cooldown | at start (option: at end), random spread of 5 % each way by default | waits and starts the child when ready (option: fails) | ready again at once | its own clock, fed by `deltaTime` |
  | Unity Behavior Time Out | at start | - | restarts | sum of `Time.deltaTime` per tick (F02) |
  | BehaviorTree.CPP Timeout | at first tick | - | restarts | wall clock on a timer thread that halts the child from that thread, under a lock |
  | Unreal Cooldown, Time Limit | not stated, when the node gains focus | cannot run | observer aborts available on both | game time not stated |

- Mechanism: an abort that clears the cooldown lets a flickering condition restart an attack every few frames; a cooldown that only starts at the end never applies to an attack that was interrupted.
- Conditions: hand-written: keep an end time per agent and cooldown (`double` or tick number), compare with a `now` passed into the tick, never read a clock inside nodes. `now` from the caller works at any think rate, in jobs, in tests, in pause and in lockstep. Set the stamp at start and state in the rule what an abort does. Cooldown stamps and repeat counters outlive the active path: they do not belong into scratch data that is cleared when the leaf changes.
- Applies to: any hand-written tree
- Unity 6.7: available as is
- Evidence: E1 (Unity Behavior `CooldownModifier.cs`, `TimeoutModifier.cs`; Unreal decorator reference), E3 (NPBehave `Decorator/Cooldown.cs` 88-147, `Clock.cs` 25-28), E2 (BehaviorTree.CPP `src/decorators/timeout_node.cpp` 20-101)

### BT1-F13: Repeat over children that finish at once is an endless loop inside one tick; every library has its own brake
- Topics: algorithms-collections, csharp-general
- Claim: Unity Behavior repeats at most once per `Time.frameCount` by default and otherwise gives up after 1 s; Behavior Designer stops a tick before a task runs twice, or after a set number of task executions; BehaviorTree.CPP yields RUNNING between cycles only when the tree has a wake-up signal, otherwise it loops on.
- Mechanism: `Repeat Forever` over instantly finishing leaves never returns Running.
- Conditions: hand-written: a repeat returns Running after each completed child cycle and goes on at the next think; add a cap on evaluated nodes per agent and tick, which logs in development builds. Unity Behavior's frame check also means that ticking a graph several times in one frame does not advance a repeat.
- Applies to: any hand-written tree
- Unity 6.7: available as is
- Evidence: E1 (Unity Behavior `RepeaterModifier.cs` 32-66, `BehaviorGraphModule.cs` 90-95; Behavior Designer "Behavior Manager" page), E2 (BehaviorTree.CPP `src/decorators/repeat_node.cpp` 35-95)

### BT1-F14: Random and weighted choices are drawn once on entry and stored; a reactive restart draws again
- Topics: algorithms-collections, allocation-gc
- Claim: Unity Behavior's Random draws in `OnStart` from the global `UnityEngine.Random` and keeps the index until the child ends. NPBehave and Fluid shuffle an order on entry. Any abort that restarts the parent draws again, so a watched condition above a random node re-rolls the action. Two traps found: Fluid reorders the child list itself and creates a `System.Random` per shuffle (garbage on each reset); NPBehave's random composites walk the unshuffled child order when an observer stops lower priorities, but store the result as a position in the shuffled order.
- Mechanism: the draw is state; recomputing it each tick makes the agent switch action every tick.
- Conditions: hand-written: store the chosen child in the agent's state, draw only when it is "none", and use one random state per agent (`Unity.Mathematics.Random`, 4 bytes) so that results do not depend on agent order, thread or slicing. Shuffled order for N children up to 8: 3 bits each in one `uint`, no array. Weighted draw: see the existing page on weighted picks; for a handful of children one linear pass.
- Applies to: any hand-written tree
- Unity 6.7: available as is
- Evidence: E1 (Unity Behavior `RandomComposite.cs` 22-44), E2 (Fluid `Composites/SelectorRandom.cs` 13-49), E3 (NPBehave `Composite/RandomSelector.cs` 33-118); the bit packing is E0
- Overlaps: `knowledge/algorithms/weighted-random-picks.md`

### BT1-F15: The shape for many agents: one immutable flat tree in depth-first order with a subtree end index, plus a small state struct per agent
- Topics: dod, memory-layout, algorithms-collections
- Claim: EntitiesBT stores a tree as parallel arrays: node type, end index (index after the node's last descendant), data offset, default data. Its children are walked without child lists: first child = `i + 1`, next sibling = `end[child]`, stop at `end[i]`. Resetting a branch is one clear over `[i, end[i])`. The parent is found by scanning backwards for the first node whose end reaches past the child, so a stored parent index is worth its two bytes when results travel upwards. Game AI Pro (Champandard, Dunstan) describes the same split: shared static node data, separate transient data used like a stack, relative offsets instead of pointers, nodes allocated in traversal order.
- Mechanism: (derived) without parallels the active leaf index fixes every ancestor's current child, because exactly one child range contains it. The state per agent is then: active leaf (`ushort`), scratch for that leaf (end time, target, path handle), cooldown end times, repeat counters, random state. That is tens of bytes against 10-13 KB per agent for a cloned Unity Behavior graph (V51A-F05).
- Conditions: gives up editing the tree per agent at runtime, per-node objects with their own fields, and ready-made debugging views; needs a build step from authoring data and a validation (end indices, leaf types known). Subtree reuse becomes copying the subtree's nodes into the array at build time (as Unity Behavior bakes static subgraphs as extra modules), not a pointer jump, unless trees may change at runtime. Worth it only when the tree is data (designers edit it, or it is loaded); when programmers own a fixed tree, hand-written `switch` code has the same state struct and no interpreter (V51A-F05: 3-5 ns per agent with a running leaf, about 32 ns for a full 31-node walk).
- Applies to: managed, IL2CPP, Burst, ECS
- Unity 6.7: available as is (arrays, `NativeArray`, `BlobArray`)
- Evidence: E3 for the layout (EntitiesBT db85539 `Packages/essential/Runtime/Entities/NodeBlob.cs` 10-75, `Core/INodeBlob.cs` 30-54, `Core/VirtualMachine.cs` 18-41), E2 (Game AI Pro, chapter 6, sections 6.4.2 and 6.4.3); derived state size E0; cost of the interpreter not measured (P1)
- Overlaps: `knowledge/memory-layout/`, `knowledge/algorithms/cache-friendly-layout.md`, `knowledge/jobs-burst-dots/ecs-systems.md` line 26 (trees go into a BlobAsset)

### BT1-F16: Resume without losing reactivity: check only the guards that can interrupt the active leaf, then tick the leaf
- Topics: algorithms-collections, dod
- Claim: a full walk from the root re-evaluates everything left of the active leaf each tick; a pure resume index never notices a higher priority. The libraries sit in between: they evaluate only watched conditions of the active composites (Unity Behavior, by polling) or wait for events on them (NPBehave, Unreal).
- Mechanism: (derived) for a fixed tree, the guards that can interrupt leaf L are known at build time: every reactive condition on the path plus every "lower priority" condition left of it. Store per leaf a range into one flat guard array, in priority order; a tick is then "test that range, on the first change jump to the branch of that guard, else tick the leaf".
- Conditions: guards must be free of side effects and read only the agent's own data or a snapshot. The restart point is a decision: after a guard fires, the composite above it starts from the guarded child (NPBehave `LOWER_PRIORITY_IMMEDIATE_RESTART`) or from child 0 (Unity Behavior): choose and document one.
- Applies to: any backend
- Unity 6.7: available as is
- Evidence: E1 and E3 for the libraries (F03, F17); the guard range per leaf is E0, probe P1

### BT1-F17: Event-driven trees are cheaper only if waiting costs nothing: NPBehave still walks every timer every frame, boxes blackboard values and reacts one clock update late
- Topics: algorithms-collections, allocation-gc
- Claim: NPBehave has no root tick: nodes register timers with a clock and observers with a blackboard. Its clock keeps timers in a `Dictionary<Action, Timer>`, walks all of them on every update, and searches a timer pool linearly; one shared clock serves all agents, so idle agents with one `Condition` or `Service` timer each still cost a dictionary walk per agent and frame. `Blackboard` is `Dictionary<string, object>`: setting a value type boxes it, changed or not, and `GetFloat` looks it up twice. A changed value is queued and observers run from a zero-delay timer in a later clock update, not inside `Set`. Every timer call with a method group creates a new delegate.
- Mechanism: real savings come from three properties: sleeping agents are not visited, a write that does not change the condition's result wakes nobody, and all changes of one frame cause one evaluation.
- Conditions: get them without a framework: typed blackboard fields, a `dirty` bit mask per agent set by the setters that a guard reads, a `wakeTime` per agent, and one loop that skips agents with `dirty == 0 && now < wakeTime`. Wake on a changed result ("enemy in range" flips), not on every changed value (distance): Unreal offers both as Notify Observer (On Result Change, On Value Change). Do not run a branch change inside the setter: a leaf that writes the blackboard would restart the tree while the tree is being walked; every library read here buffers it (NPBehave with add and remove lists, Unity Behavior by restarting after its loop).
- Applies to: any backend
- Unity 6.7: available as is
- Evidence: E3 (NPBehave `Clock.cs` 50-82, 195-263, 289-315; `Blackboard.cs` 89-113, 132-140, 277-328; `UnityContext.cs` 42-47), E1 (Unreal decorator reference; Unity Behavior `BehaviorGraphModule.cs` 598-626)
- Overlaps: `knowledge/zero-gc/allocation-free-events.md`

### BT1-F18: Blackboard: plain struct fields by default; keys only where the tree is data
- Topics: memory-layout, allocation-gc
- Claim: the libraries' generic blackboards pay for authoring freedom: string lookup and boxing (NPBehave), one heap object per variable with a GUID dictionary (Unity Behavior, F06). Francis (Game AI Pro 3, chapter 9) reports a month or more of rework, at least twice, from a tree tied to a hierarchical blackboard and recommends logic that also runs on a plain struct with a handful of values.
- Conditions, by who names the variables:
  - Programmers own the tree: a struct per agent, fields read and written directly. Type-safe, no lookup, usable in Burst.
  - The tree is data: compile names to indices once at load. One array per type (`float`, `int`, `Entity` or object index), fixed slot numbers per tree, `values[agent * stride + slot]`. Names stay in the Editor and in the load step.
  - `Dictionary<string, object>`: only for tools and prototypes, or a few agents changed rarely.
  - Shared knowledge (squad target, alarm state, known player position): one struct per group or world, written by one owner before the agents think, read-only while they think. Not copied to each agent, not written by agents during the loop (order-dependent results, data race in jobs): agents append requests, the owner merges them.
- Applies to: any backend
- Unity 6.7: available as is
- Evidence: E3 (NPBehave), E1 (Unity Behavior), E2 (Game AI Pro 3, chapter 9, section 9.3.3); costs of the three shapes in Unity: P3
- Overlaps: `knowledge/algorithms/collection-internals.md`

### BT1-F19: Burst and ECS: integer dispatch over the shared array; no living open-source ECS behavior tree for Entities 1.x or 6.x was found
- Topics: burst-jobs, dod, unity-compat
- Claim:

  | Project | Tree and state | Execution | State on 2026-12-25 |
  | --- | --- | --- | --- |
  | EntitiesBT (MIT) | one blob per tree, runtime copy of node states and data per entity | managed delegates found through a dictionary by node type; the job that ticks chunks has no `[BurstCompile]`, nor has any file of its packages | package 1.4.0 on Entities 0.14 preview; last commit 2022-05; does not fit Entities 1.x |
  | DOTS-BehaviorTree (MIT) | one entity per node and agent, links and results as components | adds and removes components through a command buffer per step, so one node transition per frame and an archetype change each time; default path `WithoutBurst().Run()` | Entities 0.17, last commit 2021-09 |
  | Behavior Designer Pro (commercial) | not documented on the pages read | Burst jobs over Entities traverse the tree, also for GameObject tasks; entity tasks are structs | documented for Unity 2022.3.11 or newer with Entities 1.3.8; the vendor excludes Web; vendor advice: GameObject tasks below about 50 agents |
  | Trove Utility AI 0.3.5, State Machines 0.1.6 (MIT) | actions and considerations in dynamic buffers on the agent, no structural change | caller invokes the update from its own job and spreads agents over frames; state machines use generated polymorphic structs | Entities 1.4.2, last commit 2026-04 |
  | crashkonijn GOAP 3.1.2 (Apache-2.0) | planner graph | Burst `IJob` for the search, managed agents and actions | Unity 2022.3 or newer, last commit 2026-10 |

- Mechanism: Burst cannot call managed delegates or virtual methods; `FunctionPointer<T>` works but every call stops inlining. A `switch` on a small integer node type in one static method is compiled into the job.
- Conditions: own design for Entities: tree in a `BlobAssetReference` (held once per agent group, not per node), state in one `IComponentData`, `IJobEntity` with `ScheduleParallel`, no component added or removed on a branch change (an enum in the state, or enableable components when a system per action is wanted). Leaves in a job cannot touch GameObjects: they write an intent (move target, animation id, attack request) into the state or a queue, and a main-thread step after the job applies it. For GameObject games the same works with `NativeArray` state and `IJobParallelFor`; batches of 64 or more agents keep false sharing to the batch edges.
- Applies to: Burst; Entities 1.x and 6.x
- Unity 6.7: available as is (own code); listed ECS projects need checking against Entities 6.x
- Evidence: E3 (EntitiesBT `Core/MetaNodeRegister.cs` 100-170, `Entities/VirtualMachineSystem.cs` 27-108; DOTS-BehaviorTree a944c88 `Source/Systems/BTUpdateTreeSystem.cs` 21-185), E1 (package manifests, Trove `performance.md`, Opsive pages); repository search on GitHub, 2026-12-25
- Overlaps: `knowledge/coding/burst-compiler.md` 28-29, `knowledge/coding/false-sharing.md`, `knowledge/jobs-burst-dots/ecs-systems.md`, `ecs-chunk-design.md`

### BT1-F20: Which decision method: by the shape of the problem and by who edits it
- Topics: csharp-general
- Claim: Game AI Pro 1, chapter 4 compares them by structure: a state machine is trivial to extend at two to four states and gets hard when most states need transitions to most others; a hierarchical one removes shared transitions but not that growth; a behavior tree removes transitions altogether (the tree is asked again what to do), so a state need not know the others; utility scoring suits many valid options that differ in degree, at the price of less predictable behavior; planners (GOAP) let designers describe actions and find sequences nobody wrote, with less directorial control; hierarchical task networks keep control because people write the decompositions, and find nothing new. FINAL FANTASY XV nests both ways: state machines on top, behavior trees inside states, or the reverse, with one blackboard per layer.
- Conditions: see `## Decision facts`. Common combinations: a state machine for modes that exclude each other (idle, combat, dead, cutscene), a tree or plain code inside each mode; a utility score only at the node where options compete (which target, which attack), with the choice kept until it ends or another one beats it by a margin.
- Applies to: any
- Unity 6.7: available as is
- Evidence: E2 (Game AI Pro 1, chapter 4; Game AI Pro 3, chapters 9 and 11); the margin rule is common practice, E0
- Overlaps: `knowledge/design/patterns-state-command.md`, `patterns-branching.md`

### BT1-F21: Think rate: 5 to 10 decisions per second stay below human reaction time; what must stay per frame is movement and the execution of the current action
- Topics: algorithms-collections, concurrency
- Claim: Rabin (Game AI Pro 2, chapter 5) gives about 0.2 s for a simple expected reaction and about 0.4 s when friend and foe must be told apart. A think interval of 0.1-0.2 s therefore is not visible as slow reaction if the design wants human-like delays anyway. Behavior Designer's manager ticks per frame, per interval or manually; Unreal services run at their own interval inside the active subtree; Trove leaves the distribution to the caller and recommends spreading.
- Mechanism: with N agents, interval T and frame time f, each frame handles about N * f / T agents; the worst reaction is T plus one frame (plus the perception interval, if perception is older than the decision).
- Conditions:
  - Split: decision at T; the running leaf's movement, steering and aim per frame or at the physics rate; animation by the engine; perception at its own interval before the decision that reads it.
  - Pass the time since this agent's last think into the tick (not the frame's delta), and compare end times (F12).
  - Spread the first think evenly (`offset = T * index / count`), see the existing page on timers; agents spawned together otherwise think in one frame for ever.
  - Damage, death, stun and scripted commands do not wait for the interval: they set the dirty bit or end the leaf at once.
- Applies to: any
- Unity 6.7: available as is
- Evidence: E2 (Game AI Pro 2, chapter 5), E1 (Behavior Designer "Behavior Manager" page, Unreal overview page, Trove `performance.md`); formulas derived
- Overlaps: `knowledge/unity-api/many-object-gameplay.md`, `knowledge/unity-api/update-architecture.md`, `knowledge/coding/main-thread-slicing.md` (rate reduction)

### BT1-F22: Budgets: a ring queue gives a bounded wait, a time budget breaks determinism, distance alone is a poor level of detail
- Topics: algorithms-collections, concurrency
- Claim and rules:
  - Fixed count per frame from a ring cursor: every agent is reached after `ceil(N / perFrame)` frames, no starvation, same result on every machine.
  - Time budget (stop after B ms): adapts to load, but which agents think in which frame depends on the machine: not for lockstep, replays or server-authoritative results that clients predict. With mean cost c the wait is about `N * c / B` frames: compare it with the longest wait the design allows and raise the budget, or lower the cost, when it is exceeded. Always handle at least one agent per frame.
  - Priorities need ageing (importance times time since the last think), else unimportant agents never think.
  - Level of detail: Sunshine-Hill (Game AI Pro 1, chapter 14) chooses the detail per character and feature by how likely the player is to notice a flaw, in three kinds: wrong state now, a break in what the player remembers, and implausible long-term behavior; distance and visibility answer only the first. An agent off screen still has to arrive, heal, reload and die: lower its think rate and leave out cosmetic work, but keep state changes that gameplay reads.
  - Path requests: Rabin and Sturtevant (chapter 17) warn against advancing many searches side by side (memory and cache use of the open lists) and propose two queues, one for near and one for far goals. Agents keep their old path or walk straight until the answer is there; one request per agent, a newer one replaces it.
  - Assassin's Creed Unity (press report on the GDC 2015 talk) used three detail tiers for crowd characters by distance, with full AI only for the nearest.
- Applies to: any
- Unity 6.7: available as is
- Evidence: E2 (Game AI Pro 1, chapters 14 and 17), derived formulas E0; the Ubisoft item is second-hand
- Overlaps: `knowledge/coding/main-thread-slicing.md` (its sample is a time budget: fine for loading, not for lockstep AI), `knowledge/unity-api/update-architecture.md` (`CullingGroup`)

### BT1-F23: Third-party tools: execution model and state
- Topics: unity-compat
- Claim:

  | Tool | Licence | Model | Maintenance seen |
  | --- | --- | --- | --- |
  | NPBehave | MIT | event-driven, code only, one object tree per agent (F17) | release 1.3.0 of 2025-03, code last changed 2022-11 |
  | Fluid Behavior Tree | MIT | code builder, one object tree per agent, recursive walk from the root through the active composites, memory composites only, no conditional aborts (interrupt by `Reset()`, which ends active tasks) | release 2.3.0 of 2024-11, repository active 2026-05 |
  | Behavior Designer | commercial | manager ticks all trees; per frame, interval or manual; conditional aborts on composites | documentation online |
  | Behavior Designer Pro | commercial | Burst jobs over Entities, needs Entities also for GameObject tasks, not for Web by the vendor's page | documentation online |
  | NodeCanvas | commercial | behavior trees, state machines, dialogue; "Dynamic" option re-checks conditions of earlier children, not their actions | 3.4.2f lists Unity 6.6 support, no 6.7 entry seen |
  | Panda BT 2 | commercial | trees as text scripts, parsed once; tasks are C# methods | version and date not confirmed |

- Conditions: none was run here; costs unknown except Yggdrasil and Unity Behavior (V51A-F05). Choose by editing needs first.
- Applies to: managed Unity code
- Unity 6.7: unverified for all
- Evidence: E1 (vendor pages, changelog), E3 (NPBehave and Fluid source: `BehaviorTree/BehaviorTree.cs` 17-84, `Tasks/TaskBase.cs`); GitHub metadata of 2026-12-25
- Overlaps: `knowledge/packages/world-gameplay.md`

## Coverage audit

Covered already (not repeated above):
- Costs of Unity Behavior, Yggdrasil and a hand tree: V51A-F05; Yggdrasil's inner work: Z862-F47; one line in `knowledge/packages/world-gameplay.md` (`com.unity.behavior`).
- State machine shape, hierarchy depth, enum plus `switch` for few states: `knowledge/design/patterns-state-command.md`; escalation table, strategy, state: `patterns-branching.md`.
- One manager loop, `CullingGroup`: `knowledge/unity-api/update-architecture.md`. Different first delays: `many-object-gameplay.md`. Spread over frames, AI decisions at 0.1-0.5 s: `knowledge/coding/main-thread-slicing.md`.
- Batched raycasts, path queries in jobs (`NavWorld`): `knowledge/coding/jobs-engine-apis.md`. Grid for neighbours: `knowledge/algorithms/data-structure-selection.md`. Crowd costs: `knowledge/unity-api/navmesh.md`.
- Burst dispatch, function pointers, false sharing, ECS chunks, weighted picks, collection costs: the pages named under Overlaps.

Missing before this file: behavior tree semantics, aborts, blackboards, choice between decision methods, think rate and budgets for agents, ECS behavior trees. `knowledge/` has no page with the words "behavior tree"; `rules/` and `skills/` neither.

Contradictions and gaps in existing lines:
- `knowledge/design/patterns-branching.md` line 13: "Game object behavior (AI, combos, UI flows, network sessions) always uses an explicit state machine". Too narrow for AI: a tree or scored choice also is explicit, and one or two exclusive modes need only an enum. `patterns-state-command.md` ("Few states that will not grow: a plain enum and `switch` is enough") agrees with the second point. Proposed: "always uses explicit state (state machine, behavior tree, or an enum for few states), never a pile of booleans", with a link to the new page.
- `knowledge/coding/main-thread-slicing.md` "Time slicing": the sample stops on a clock; add one sentence that simulation shared by several machines slices by count (F22).
- `knowledge/packages/world-gameplay.md` (`com.unity.behavior`): the numbers stand; missing: per-agent clone, no tick rate, polling aborts (F02, F03, F05).

## Decision facts

| Situation | Choice | Why | Findings |
| --- | --- | --- | --- |
| A few rules in fixed priority, no action that lasts | plain `if` chain in priority order | reactive by nature, nothing to resume | F08, F20 |
| Few modes that exclude each other, few transitions, programmer-owned | enum plus `switch` | explicit state, smallest code | F20 |
| Modes with enter and exit work, own transitions | state machine; hierarchical when several states share transitions | clean-up in one place | F10, F20 |
| Most states would need a transition to most others; priorities decide; actions last | behavior tree | no transitions to maintain, interruption by priority | F20 |
| Many options valid at once, differing in degree (target, weapon, position) | utility score at that decision, inside a tree or state | a tree's fixed order cannot express "a bit better" | F20 |
| Action sequences depend on the world and should surprise | GOAP or HTN; HTN when designers must keep control | search instead of written order; costs a search, so plan rarely and validate each step | F20 |
| Designers edit the behavior, up to a few hundred agents | Unity Behavior (or a commercial graph tool) | editing and debugging tools outweigh 0.3-12 us per agent and tick | F01-F07, F23, V51A-F05 |
| Programmers own the tree, any number of agents | hand-written tick with a state struct | smallest cost measured, readable, Burst-ready | F15, V51A-F05 |
| Tree is data and there are thousands of agents | flat array with end index, state struct per agent | one copy of the tree, no objects | F15, F16 |
| Mostly long-running leaves, inputs change rarely | wake time plus dirty bits before the tick | idle agents cost one compare | F17 |
| Leaf decisions read only plain data, thousands of agents | Burst job over the state array, intents applied on the main thread | parallel, no managed calls | F19 |
| Entities project | blob tree plus one state component; or Trove for utility and state machines | no living open-source behavior tree found | F19 |
| No behavior tree at all | single script with one action, cutscenes (Timeline), pure steering | nothing to choose | F20 |

## Probes wanted

Comments on the planned probe (same tree in eight shapes, 1 to 100,000 agents):
- Equal meaning must be proven, not assumed: log per tick (active leaf, starts, ends, abort reason) into a hash and compare all shapes; include a tick where a leaf's result and an abort fall together, and a cooldown running across an abort.
- "Shared nodes with state array" and "nested virtual nodes" differ in two things (memory and dispatch). Allocate the per-agent objects both in order and shuffled, else the nested variant is measured at its best only.
- "Generated switch" and "hand-written code" are the same program if the generator is good. Drop one, or define generated as one `switch` over the node index with `goto case` or a loop.
- The Burst rows need the cost of applying results on the main thread; measure once with intents applied to a counter array and once without. Include scheduling cost at 1 and 100 agents: that decides from which count a job pays.
- "Conditions re-checked only on change" depends on the change rate: use 0, 1, 10 and 100 % of agents changed per tick.
- All agents in the same leaf is the best case for branch prediction: randomize leaves and trees with a fixed seed.

| ID | Question | Variants | Sizes | Rule per outcome |
| --- | --- | --- | --- | --- |
| P1 | Is an interpreter over the flat array good enough that a data tree need not become generated code? | flat array full walk; flat array with guard range per leaf (F16); hand-written switch; each managed on IL2CPP and CoreCLR, and Burst | 31 and 127 nodes; 1,000 and 10,000 agents; full walk, running leaf, 1 % interrupted | interpreter within 3 times the hand code: "data tree: flat array, no code generation"; more: name the agent count from which generation pays |
| P2 | From how many agents does a Burst job pay against the managed loop, with scheduling and applying intents? | managed loop, `IJob`, `IJobParallelFor` batch 64 | 100, 1,000, 10,000, 100,000; running leaf and full walk | gives the threshold for the decision table |
| P3 | Blackboard shapes | struct field, typed arrays with slot, `Dictionary<int, float>`, `Dictionary<string, object>`, `BlackboardVariable<float>.Value` with cached reference and by name | 8 and 32 variables, 1 write and 4 reads per tick | cost and bytes per access for F18; whether a cached Unity Behavior variable is fine in hot code |
| P4 | Sleep check: dirty bits plus wake time against ticking all | 0, 1, 10, 100 % of agents awake | 10,000 agents, 31 nodes | share of awake agents above which the check is not worth it |
| P5 | Sorting or bucketing agents by active leaf | unsorted, bucketed each frame, bucketed on change | 10,000 and 100,000 agents, 8 leaves of 20 ns and 200 ns | keep or drop the advice "group by leaf" (now E0, not in the findings as a rule) |
| P6 | Does Unity Behavior's cloned graph stay in memory after its agent is destroyed? | spawn and destroy 1,000 agents; count `BehaviorGraph` with `Resources.FindObjectsOfTypeAll` before and after `Resources.UnloadUnusedAssets` | 1,000 | if yes: rule "pool agents, or unload after waves" with the size per agent |
| P7 | Do Unity Behavior's Wait and Time Out run late when the agent is ticked every 4th frame, and does a guard with "Variable Value Changed" never pass? | functional, no timing | 1 agent | confirms F02 and F04 as warnings |

P1 to P3 decide rules; P6 and P7 are cheap functional checks; P4 and P5 only if time is left.

## Remaining uncertainties

- F04, F05 (clone survives) and F02 (late timers) are read from code, not run: P6, P7.
- Unreal's source is not public without an account, so its order of abort and start, its node memory and its search were not read; only documentation was used.
- Behavior Designer, NodeCanvas and Panda BT: vendor pages only; version and date of Panda BT 2 not confirmed.
- Trove, crashkonijn GOAP: manifest and documentation read, no compile test with Entities 6.x or Unity 6000.7.
- No independent Unity measurement of an interpreter over a flat tree, of event-driven against polled trees, or of ECS trees was found.
- The absence of a living open-source ECS behavior tree rests on GitHub keyword searches of one day.

## Discovered sources

- Behavior Trees in Robotics and AI (Colledanchise, Ögren): https://arxiv.org/abs/1709.00084 (formal definitions of nodes with memory; file too large for the fetch tool, not read)
- Game AI Pro Online Edition 2021, chapter 13, data-driven behavior trees with templates: http://www.gameaipro.com/ (C++ templates; not needed)
- Game AI Pro 2, chapter 13, Optimizing Practical Planning: http://www.gameaipro.com/ (for a GOAP page, not read)
- Massive Crowd on Assassin's Creed Unity, GDC 2015: https://www.gdcvault.com/play/1022141/ (recording; only press coverage read)
- Trove polymorphic structs and state machines: https://github.com/PhilSA/Trove (generated struct dispatch for Burst; worth a source read for an ECS state machine page)

## Excluded

- Bytecode interpreters, stackless traversal as a topic of its own: a flat array with an end index is that shape already (F15).
- Costs of virtual calls, delegates, closures, boxing, recursion in general: settled by existing pages.
- Animation, steering, navigation mesh set-up: other pages.
- Tencent behaviac and small GraphView editors on GitHub: no commits for years or no technique beyond the ones above.
- Neural networks, Monte Carlo tree search, HTN internals: not needed for the decision which method to use.
- Vendor statements about speed: none carried numbers with conditions.

## Sources read

| Source | Version | Licence |
| --- | --- | --- |
| com.unity.behavior (package source and its documentation) | 1.0.17 | Unity Terms of Service |
| BehaviorTree/BehaviorTree.CPP | 4a4d1ca18c2fba690e950ec2ef0a883c49162346 (2026-12-14; release 4.11.0, 2026-11-08) | MIT |
| meniku/NPBehave | a1bc9673823610ea19198fc3e7268f8da8910cd4 (2022-11-26; release 1.3.0, 2025-03-16) | MIT |
| ashblue/fluid-behavior-tree | 278131723445425fec62e4fb5b0462e2f4a1f754 (2025-02-02; release 2.3.0, 2024-11-09) | MIT |
| quabug/EntitiesBT | db85539ad601d80cecee0027f0e399afb49ff7c6 (2022-05-04) | MIT |
| SinyavtsevIlya/DOTS-BehaviorTree | a944c88d797c8a4b4d49f5a9b88e25030b4c5b36 (2021-09-01) | MIT |
| PhilSA/Trove | b59aaafa2cf32d6848c37903072b616202150948 (2026-04-14) | MIT |
| crashkonijn/GOAP | 7fb29cfe59dc61aa8cf1f69880d3ef95fc29126c (2026-10-21) | Apache-2.0 |
| Unreal Engine documentation: Behavior Tree Overview, Decorators reference | 5.9 pages | not stated |
| Opsive documentation: Behavior Manager, Conditional Aborts, Behavior Designer Pro overview, new tasks, requirements | 2026-12-25 | not stated |
| Game AI Pro 1 (chapters 4, 6, 14, 17), 2 (chapter 5), 3 (chapters 9, 11) | PDFs of gameaipro.com | copyright of the publisher, free to read |
| NodeCanvas change log and forum | 3.4.2f | not stated |
| Unity Discussions, "An update on Behavior" | posts of 2025-02-10 and 2025-04-10 | not stated |
