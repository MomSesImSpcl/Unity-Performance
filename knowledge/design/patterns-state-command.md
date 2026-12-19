## State, command and event patterns in practice

Shapes for the patterns chosen in [patterns for branch explosion](patterns-branching.md) and [module collaboration](patterns-collaboration.md).

### State machine

- **Shape** [DEFAULT]: `interface IState { void Enter(); void Tick(); void Exit(); }`, one class per state. The machine is a plain `[Serializable]` class (not a `MonoBehaviour`) held as a field by the controller; it builds every state once, in its constructor, passing the dependencies they need (the controller, the machine itself). `TransitionTo(next)` calls `current.Exit()`, swaps, calls `next.Enter()` and raises a state-changed event for UI, audio and animation.
- **States own their exits**: each state checks its own transition conditions in `Tick` and calls `TransitionTo`; the machine holds no `switch` over states. Adding a state leaves the others untouched.
- **Hierarchical FSM**: when several states share behaviour (walking and running can both jump and duck), put it in a superstate (`GroundedState`) and derive the substates from it, overriding only what differs. Keep the hierarchy ≤2 deep, as with any template base.
- **Transitions as objects**: for flows driven from outside (game flow, menus, scene loading), model each transition as a small object that fires on a C# event or SO event channel ([ScriptableObjects](scriptableobjects.md)) instead of polling inside `Tick`.
- Few states that will not grow → a plain enum and `switch` is enough; the pattern pays off once states multiply.

### Command, undo and redo

- **Undo/redo**: executing pushes onto the undo stack and clears the redo stack; undo pops, calls `Undo()` and pushes onto redo. Alternative: one list plus a current index (before the index = undoable, after = redoable; a new command truncates after the index).
- **Cap the history** [DEFAULT]: keep the last N commands (ring buffer or list with a cap); unbounded undo history is a memory leak.
- **The command carries all it needs**: every parameter is set at creation (constructor, or an `Init` call when the command is pooled, as [module collaboration](patterns-collaboration.md) requires); the invoker only calls `Execute`/`Undo`.
- Static undo stacks reset under domain reload off, per [lifecycle and correctness](../csharp-rules/write-lifecycle.md).

### Events

- **`UnityEvent` vs C# events** [DEFAULT]: `UnityEvent` only where a designer wires the response in the Inspector. What it adds over a C# event ([costs](../zero-gc/allocation-free-events.md)): a liveness check before each listener whose target is a `UnityEngine.Object`; Inspector listeners built by reflection on the first invoke and after any change (a possible hitch); Inspector listeners with a static argument box value types on every invoke; `AddListener`/`RemoveListener` allocate and rebuild the list. It matters for many invokes per frame or often-changing listener sets. Code-to-code events use `event Action` / `Action<T>`; a custom delegate type only for signatures `Action<T>` cannot express (`ref`/`in`/`out` parameters, `Span<T>` or another ref struct). Frequent events follow [allocation-free events](../zero-gc/allocation-free-events.md).
- **Event queue**: when one event would make many objects react at once (a thousand sounds), queue the events and play them back over time or drop the surplus (e.g. a cap on concurrent sounds) with a command buffer.
- **Logic/presentation split**: game logic writes facts into a buffer, queue or bus that the presentation layer reads; one bus per purpose (audio, VFX, UI), never one bus for everything.
