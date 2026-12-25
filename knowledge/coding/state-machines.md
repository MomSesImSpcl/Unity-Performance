# State machines, commands with undo and redo, resetting an Animator

Which pattern fits: [patterns for branch explosion](systems.md#many-variants-of-one-thing-table-strategy-or-state-machine) and [module collaboration](design-patterns.md). Events between objects: [events](timers-events.md#events).

## State machine

- **Shape** [DEFAULT]: `interface IState { void Enter(); void Tick(); void Exit(); }`, one class per state. The machine is a plain `[Serializable]` class (not a `MonoBehaviour`) held as a field by the controller; it builds every state once, in its constructor, passing the dependencies they need (the controller, the machine itself). `TransitionTo(next)` stores the request. If no `Tick` and no change is running, the machine applies it at once, otherwise right after that `Tick` or change: `current.Exit()`, swap, `next.Enter()`, then a state-changed event for UI, audio and animation, and again while a new request is waiting. Limit the loop (for example 8) and log an error, so two states that send each other back do not hang the game. A newer request replaces a waiting one, but never a final state such as `Dead`.
- **States own their exits**: each state checks its own transition conditions in `Tick` and calls `TransitionTo`; the machine holds no `switch` over states. Adding a state leaves the others untouched.
- **Hierarchical FSM**: when several states share behaviour (walking and running can both jump and duck), put it in a superstate (`GroundedState`) and derive the substates from it, overriding only what differs. Keep the hierarchy ≤2 deep, as with any template base. Check the parent's exits first: in `Tick` a substate calls `base.Tick()` and returns if a request is waiting. Only [transitions modelled as objects](#state-machine) are kept in a list, first match wins. If most states need an exception from "from any state" rules, priorities decide and not states: [AI behavior](ai-behavior.md).
- **Independent dimensions get one machine each** (movement and weapon, body and upper body). State names that join two things (`RunningReloading`) are the sign. Where one blocks the other, it asks the other machine for its state.
- **A change that takes time is its own state** (`EnteringVehicle`) with its own exits for success, cancel and death. Do not `await` inside a transition: until it ends, no state runs and nothing can interrupt it.
- **Stack of states**: only when a state interrupts any other and must return to it (pause, dialog, stun). Then each state needs `Pause` and `Resume` besides `Enter` and `Exit`, which stop and restart its input, timers and subscriptions, because a covered state was not left.
- **Transitions as objects**: for flows driven from outside (game flow, menus, scene loading), model each transition as a small object that fires on a C# event or SO event channel ([ScriptableObjects](scriptableobjects.md#event-channel)) instead of polling inside `Tick`.
- Few states that will not grow → a plain enum and `switch` is enough; the pattern pays off once states multiply.

## Command, undo and redo

- **Snapshot or command**: if a copy of the whole state, times the number of steps you keep, is small (a board, a form), copy it before each step and restore the copy; no action needs its own undo code. If the state is large and each step changes little, use commands that store the old values. Replay records commands or input and needs a simulation that gives the same result again; prediction and rollback in multiplayer follow [their own page](../networking/latency-prediction.md). With commands every change to that state goes through a command, or the history is cleared. Copy lists when you save the snapshot and again when you restore it.
- **Undo/redo**: executing pushes onto the undo stack and clears the redo stack; undo pops, calls `Undo()` and pushes onto redo. Alternative: one list plus a current index (before the index = undoable, after = redoable; a new command truncates after the index).
- **Cap the history** [DEFAULT]: keep the last N commands (ring buffer or list with a cap); unbounded undo history is a memory leak.
- **The command carries all it needs**: every parameter is set at creation (constructor, or an `Init` call when the command is pooled, as [module collaboration](design-patterns.md#undo-replay-or-queued-requests-command) requires); the invoker only calls `Execute`/`Undo`.
- Static undo stacks reset under domain reload off, per [lifecycle and correctness](static-state.md).

## Reset an animation (Animator)

- **Don't use `Animator.Rebind()` as "reset the animation"** (calling it on every playback or every phase), and don't flip `animator.enabled = false→true` as a reset: re-enabling likewise triggers rebinding and resets to default values, at comparable cost. Rebind is one of Animator's most expensive calls: it rebuilds every binding cache and resets controlled properties to their defaults, which often forces the caller to write compensating "save → restore" logic (with incidental temporary array allocation).
- **Instead**: add an explicit Idle/Reset empty state in the AnimatorController and return to it with `Play("Idle", 0, 0f)`. `Play(stateHash, layer, 0f)` already force-plays from the start, so most situations don't even need a reset. Reserve Rebind for cases where the skeleton or binding structure genuinely changed.
- What else triggers a rebind: [Animator binding](../animation/animator-binding.md).
