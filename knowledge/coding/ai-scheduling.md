# Many agents: think rate, budgets, jobs

Detail page of [AI behavior](ai-behavior.md). For some hundred agents and more, or when AI shows in a profile.

## Think less often

- **Decisions every 0.1 to 0.2 s, movement every frame.** That is below human reaction time. Per frame stay: moving, steering, aiming, the running action. Damage, death, stun and scripted orders do not wait: they set the agent's wake time to now.
- **Spread the first think** evenly (`index * interval / count`), else agents spawned together think in one frame for ever ([timers](../unity-api/many-object-gameplay.md#many-timers-with-the-same-interval)).
- **Pass `now` into the tick** and compare end times; never add up a frame's delta.

## Skip agents that have nothing to decide

- One loop over all agents: `if (a.Dirty == 0 && now < a.WakeAt) continue;`. Setters of the fields the conditions read set a bit when the **result** changes (enemy in range flips), not on every new distance. A running action sets `WakeAt` to its end time.
- Worth it when inputs change rarely; the check itself is one comparison per agent ([numbers](../../numbers/ai-behavior.md#only-agents-whose-inputs-changed)). Never run the decision inside the setter: an action that writes a field would restart the tree while it is walked.
- This is all that "event-driven" trees offer in speed. A library that keeps a timer per waiting node walks those timers every frame.

## Budget per frame

- **Fixed count from a ring**: `n` agents per frame, the cursor goes on where it stopped. Nobody starves, the longest wait is `count / n` frames, and every machine does the same: the form for lockstep, replays and predicted servers.
- **Time budget** (stop after x ms): adapts to the load, but which agents think then depends on the machine. Always at least one agent per frame.
- **Priorities grow with waiting time** (importance × time since the last think), else unimportant agents never think.
- **Expensive requests** (paths, many raycasts) go into a queue: one request per agent, a newer one replaces it, the agent keeps its old path until the answer is there. Batch them: [engine APIs](jobs-engine-apis.md).

## Detail by importance

Not by distance alone: an agent off screen still has to arrive, heal, reload and die. Far or unseen agents think less often and skip what only shows (look-at, barks, animation layers); they keep every state change that gameplay reads.

## Jobs and Burst

- **When**: thousands of agents whose decision reads only numbers. A parallel job pays once the pass over all agents takes about 50 µs on one thread: from about 1,000 agents with a jump table, from several thousand with decisions written as code. Below that plain code: Burst on one thread did not speed up early exits ([numbers](../../numbers/ai-behavior.md#one-reactive-tree-in-nine-forms)).
- **Shape**: decisions are a chain of early exits, which Burst does not vectorize by itself. The form that does: one array per value, four agents at a time as `float4`, all branches computed, then selected from the lowest priority to the highest (`math.select`), so that the first match wins ([packs](burst-vectorize.md)). 1.4 to 3 times faster on the same threads when agents decide differently, no gain when nearly all take the same way.
- **No engine objects in the job**: it writes what the agent wants (action, target position, animation id) into the state; a main-thread step applies changes only where the action changed.
- **Entities**: the state in one component, the tree as code or as a jump table in a blob asset shared by all agents, `IJobEntity.ScheduleParallel`. No component added or removed per decision: that moves the entity to another chunk; use a field, or enableable components. No maintained open-source behavior tree for Entities 1.x or 6.x was found (December 2026).
