# State machines, commands with undo and redo, resetting an Animator

Which pattern fits: [patterns for branch explosion](systems.md#many-variants-of-one-thing-table-strategy-or-state-machine) and [module collaboration](design-patterns.md). Events between objects: [events](timers-events.md#events).

## State machine

- **Shape** [DEFAULT]: `interface IState { void Enter(); void Tick(); void Exit(); }`, one class per state. The machine is a plain `[Serializable]` class (not a `MonoBehaviour`) held as a field by the controller; it builds every state once, in its constructor, passing the dependencies they need (the controller, the machine itself). `TransitionTo(next)` calls `current.Exit()`, swaps, calls `next.Enter()` and raises a state-changed event for UI, audio and animation.
- **States own their exits**: each state checks its own transition conditions in `Tick` and calls `TransitionTo`; the machine holds no `switch` over states. Adding a state leaves the others untouched.
- **Hierarchical FSM**: when several states share behaviour (walking and running can both jump and duck), put it in a superstate (`GroundedState`) and derive the substates from it, overriding only what differs. Keep the hierarchy ≤2 deep, as with any template base.
- **Transitions as objects**: for flows driven from outside (game flow, menus, scene loading), model each transition as a small object that fires on a C# event or SO event channel ([ScriptableObjects](scriptableobjects.md#event-channel)) instead of polling inside `Tick`.
- Few states that will not grow → a plain enum and `switch` is enough; the pattern pays off once states multiply.

## Command, undo and redo

- **Undo/redo**: executing pushes onto the undo stack and clears the redo stack; undo pops, calls `Undo()` and pushes onto redo. Alternative: one list plus a current index (before the index = undoable, after = redoable; a new command truncates after the index).
- **Cap the history** [DEFAULT]: keep the last N commands (ring buffer or list with a cap); unbounded undo history is a memory leak.
- **The command carries all it needs**: every parameter is set at creation (constructor, or an `Init` call when the command is pooled, as [module collaboration](design-patterns.md#undo-replay-or-queued-requests-command) requires); the invoker only calls `Execute`/`Undo`.
- Static undo stacks reset under domain reload off, per [lifecycle and correctness](static-state.md).

## Reset an animation (Animator)

- **Don't use `Animator.Rebind()` as "reset the animation"** (calling it on every playback or every phase), and don't flip `animator.enabled = false→true` as a reset: re-enabling likewise triggers rebinding and resets to default values, at comparable cost. Rebind is one of Animator's most expensive calls: it rebuilds every binding cache and resets controlled properties to their defaults, which often forces the caller to write compensating "save → restore" logic (with incidental temporary array allocation).
- **Instead**: add an explicit Idle/Reset empty state in the AnimatorController and return to it with `Play("Idle", 0, 0f)`. `Play(stateHash, layer, 0f)` already force-plays from the start, so most situations don't even need a reset. Reserve Rebind for cases where the skeleton or binding structure genuinely changed.
- What else triggers a rebind: [Animator binding](../animation/animator-binding.md).
