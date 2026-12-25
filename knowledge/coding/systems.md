# Systems of several classes: dependencies, communication, patterns

Read this whole page before you write the code. It applies when a feature needs more than one class or talks to other systems: managers and services, inventory, shop, quests, combat, abilities, AI, UI screens, game flow, saves, event bus, message or signal systems, dependency injection, state machines, SOLID. Each class also follows [new class](new-class.md).

The hard rule comes first: **a pattern solves a problem that has already appeared; it is not adopted to look professional.** Every pattern you introduce adds a layer of indirection, and the cost of that indirection (readability, number of jumps, virtual dispatch on hot paths) must be smaller than the duplication or coupling it removes. When the criteria don't hold, write the most direct code.

## Dependencies: who may reference whom

**The test: dependencies must be one-directional and point toward the more stable side; changing A should not force B to recompile or retest unless B genuinely depends on A's semantics.**

The layering order is inviolable (and is the same on client and server):

```
Presentation / interface layer (UI, handlers) → business layer (gameplay, services) → domain data layer (models, protocols) → infrastructure (network, storage, logging)
```

1. **[HARD RULE] No reverse dependencies**: the data layer importing UI, the protocol layer calling business logic, infrastructure knowing about a specific game mode — all rejected. When a lower layer needs to *notify* an upper layer, use events, callbacks, or interfaces (interface defined in the lower layer, implemented in the upper — dependency inversion).
2. **[HARD RULE] No circular dependencies**: modules A↔B referencing each other means they are actually one module — either merge them, or extract a third module C (the shared abstraction or data) that both A and B depend on. The Go compiler rejects package cycles outright; enforce the same standard in every other language (splitting C# assemblies; C++ forward declarations merely conceal the cycle — do the real split).
3. **[HARD RULE] Keep the surface that depends on concrete types narrow**: across a module boundary expose only interfaces or plain data, never implementation classes; function parameters take the *minimum capability set* (if you're going to iterate, take `IEnumerable<T>` / `ReadOnlySpan<T>` / a slice — not an entire `List` plus a `Manager`). `IEnumerable<T>` only off hot paths: a `foreach` over it allocates a boxed enumerator per loop and makes two interface calls per element. Hot paths take `ReadOnlySpan<T>` or the concrete type (`T[]`, `List<T>`); an indexed `IReadOnlyList<T>` still costs an interface call per element.
4. **[DEFAULT] Knowledge chain ≤ 1**: `a.GetB().GetC().DoThing()` is rejected (Law of Demeter) — either A offers `DoThing` semantics directly, or the caller holds C directly. Plain data structures (DTOs, config trees) are exempt.
5. **[DEFAULT] Inject dependencies at construction time**; grabbing `XxxManager.Instance` inside a method body is banned — global grabs make dependencies invisible, untestable, and unswappable. More than four dependencies is an alarm that the class does too much, not a justification for bundling parameters. Business logic depends on abstractions, and concrete implementations are assembled at the composition root (the entry point). Genuinely global things (logging, clock) are funneled down to a small number and injected as interfaces so tests can substitute them. Objects that must call back into their manager get the reference when they are spawned or created ([lifecycle](lifecycle.md)). A `MonoBehaviour` has no usable constructor: [how it gets them](#how-a-monobehaviour-gets-its-dependencies). DI containers: [which one](dependency-injection.md).
6. **[DEFAULT] Make temporal coupling explicit**: APIs that must be called in order (`Init` before `Use`) should be eliminated by the type system where possible (construction completes means it's usable; a Builder produces an immutable object). Where it can't be eliminated, assert the state at the entry point and report a clear error.

**Data that crosses layers**: when the semantics are the same across layers, pass it straight through; where isolation is genuinely needed, convert once in an anti-corruption layer, no hand-copying field by field, layer by layer.

### How a MonoBehaviour gets its dependencies

[DEFAULT] Unity creates the component, so constructor injection does not work. Logic that needs no Unity callbacks goes into a plain C# class with a constructor. For the component itself use the project's existing way, otherwise the first that fits:

1. **The other object is in the same prefab or scene, or is an asset**: a `[SerializeField]` reference set in the Inspector.
2. **The component is created by code**: the creator calls `Init(...)` right after `Instantiate` or `AddComponent`. On an active object `Awake` and `OnEnable` have already run by then, so they must not use what `Init` passes; `Start` may. If they need it, keep the prefab inactive: `Instantiate`, `Init`, then `SetActive(true)`. Pooled objects get lasting references once, when the pool creates them, and only the values that differ on each `Get`.
3. **Long-lived systems**: the [boot scene](scenes.md) calls each `Init` in a fixed order, because the order of `Awake` between objects is arbitrary.
4. **The project already uses a DI container**: an `[Inject]` method ([DI containers](dependency-injection.md)). Never add a container only for this.

Check in `Start` that `Init` was called and log a clear error if not. No `Find...` calls and no `Instance` inside methods as a shortcut.

## Direct call, event or mediator

| Relationship | Mechanism | Criterion |
|------|------|------|
| Upper uses lower | Direct call | Naturally legal; dependency direction is correct |
| Lower notifies upper | Event / callback / observer | The lower layer knows nothing of the upper; on C# hot paths use an allocation-free event bus (see [allocation-free events and callbacks](timers-events.md#events)) |
| Peer modules collaborating | Messages / mediator, or lift it to a shared orchestrator above | Peers may not hold references to each other; two gameplay systems calling each other means an orchestrator above them is missing |
| Cross-tier (client ↔ server) | Protocol layer of pure data (proto / structs); both sides depend only on the protocol package | The protocol package may not contain business logic; field semantic changes go through versioning, never by reusing an old field |
| Module and configuration | Data-driven: the module reads the table, the table knows nothing of the module | Adding a new kind of config entry should not require changing core code (open-closed is cheapest on the data side) |

- Event discipline: **an event is "what happened" (past tense, `UnitDied`; [one raised before the change](new-class.md#what-names-say): rule 10), not "please do this."** Using events to issue commands (`PlayEffectRequest` flying everywhere) shatters control flow into untraceable spaghetti — commands use direct calls, and whoever is responsible makes the call.
- **A value is not an event.** An event is for something that happens once. A value that others show or check (health, score, selected item) lives in one model with a getter and a changed event, and a listener reads the getter once right after it subscribes. Otherwise a screen that opens later stays empty until the next change.
- **No listener reads what another listener of the same event changes**: their order depends on who subscribed first. The owner changes its state first and then raises its own event with the new value (`EnemyDied`, then the score model, then `ScoreChanged`, then the UI). Waiting one frame only hides the problem. If a fixed order is needed, one method calls the steps in order.
- **No bus and no channel** for one sender with one receiver, for something that needs an answer or a fixed sequence of receivers, or for the events of a single object (one enemy's health): use a call, or a C# event on that component. A bus is for facts that several unrelated systems want. A handler that raises further events on the same bus must not be able to start a loop.
- **Every registration needs a matching unregistration**, bound to the lifecycle; in Unity, pair it in OnDisable/OnDestroy.
- `UnityEvent`, C# event or interface list: [which mechanism](timers-events.md#which-mechanism). Event channel as an asset: [ScriptableObjects](scriptableobjects.md#event-channel).

## Many variants of one thing: table, strategy or state machine

The aim: adding another "thing of the same kind" (a new skill, item, or command) doesn't change existing code — achieved with a registry or data-driven design, not by punching holes through inheritance. Escalate in order and stop as early as you can.

**Leave a `switch` alone** while it is the only place that asks for the type, or while it sits in the one factory. When a second file needs the same cases, move the values into the asset or table and the behaviour into a strategy instead of writing the second `switch`. Not meant: a state `enum` that several systems read, and one or two operations that are no core task of the type ([visitor](design-patterns.md#chain-of-responsibility-or-visitor-usually-not-needed)). For a closed `enum` that returns a value, use a `switch` expression without `_`: the compiler then names a value nobody handles (CS8509). When all names are handled it still warns about unnamed values (CS8524): switch off only that one with `#pragma warning disable CS8524` around the method, never with a `_` arm, which hides CS8509 too. An unhandled value throws at run time.


1. **Data-driven (lookup table)**: the branches differ only in values or configuration → a table (config file / dictionary / array) plus one piece of generic logic. This is the first choice in game development: adding a new item, buff, or level should not require changing code.
2. **Strategy pattern**: the branches genuinely differ in behavior → an interface with one implementation per branch, registered into a map. Watch out on hot paths: an interface call dispatches virtually, and converting a struct to the interface type boxes it (the call through the interface reference does not box). When the set is fixed and performance-sensitive, a `switch` over an enum or over sealed types can replace the interface call. A switch over sealed types is a chain of type tests (on IL2CPP each test against a sealed class is one pointer compare), and an override called through a sealed type stays a vtable call on Unity 6.6 IL2CPP and Mono: for a direct call make the hot method non-virtual, or use a struct type argument constrained to the interface. Whether a type-test switch beats one virtual call has not been measured.
3. **State pattern**: the branch is determined by "which phase we are in" and there are transition rules → an explicit state machine. **[DEFAULT] Game object behavior (AI, combos, UI flows, network sessions) keeps an explicit state, one per [independent dimension](state-machines.md#state-machine): an enum, a state machine or, for AI, a [behavior tree](ai-behavior.md)**, never a pile of `isXxx` booleans fighting each other — three or more related booleans *is* a hidden state machine, so make it explicit. State instances should hold no member data or be pooled and reused; never `new` on every transition ([hot paths](new-class.md#hot-paths-in-c-and-unity)). Few states that will not grow: a plain enum and `switch` is enough. Shape of the states and the machine: [state machine](state-machines.md#state-machine).

Variants that designers add or swap in the Inspector: [type object or strategy asset](scriptableobjects.md#type-object-strategy-asset-or-subclass).

**Switches between old and new logic** (`if(config.useNewLogic)`) carry an expiry date; delete the old branch as soon as the rollout completes. Two branches surviving more than one release cycle is rejected.

## Hot paths: concrete types instead of abstractions

**Hot-path exemption**: abstraction has a runtime cost (virtual dispatch, boxing, cache unfriendliness). In the inner frame loop, SOLID yields to data layout and direct calls — draw the abstraction boundary outside the frame (at system assembly time) and run flat data with concrete types inside it. This is not a violation of the standard; it **is** the standard (see [cache friendliness and data layout](data-layout.md#struct-or-class) and the L2/L3 rungs in the [optimization ladder](optimization-ladder.md)).

**Static dispatch that keeps the abstraction**: make the hot methods non-virtual; write generic code over `where T : struct, IInterface`, which Burst, Mono's JIT and IL2CPP with the default `OptimizeSpeed` code generation specialize per struct type (`OptimizeSize`, full generic sharing, loses this); or keep one struct array per concrete type with direct calls. `sealed` alone does not make an override call direct on Unity 6.6 IL2CPP or Mono.

## Abstract base class or interface

**Abstract base or interface** [DEFAULT]: an abstract base class carries the shared core (fields, constructors, protected members, common logic) for a true is-a family; interfaces add peripheral abilities that cut across families (`ISwitchable` on a robot NPC). A class has one base but many interfaces, so capabilities that can combine freely are interfaces.

- **Liskov**: subclasses substitute for the base class invisibly; violation signals are empty subclass implementations, throwing NotSupported, and callers branching on `is` / `instanceof`.
- **Narrow interfaces**: interfaces are narrowed to what the caller needs; an interface with 10+ methods where implementers leave most of them empty should be split. The abstraction is defined on the consumer's side.
- **Default interface members** can share a little behaviour without a base class, but on a struct they run on a boxed copy: changes to `this` are lost and calls can allocate. Read [default interface members](design-patterns.md#default-interface-members) before you use one.
- An `IDamageable` or other interface field does not show in the Inspector: [how to serialize it](scriptableobjects.md#interfaces-in-the-inspector).
- **Event methods in a base component**: every event method the base uses (`Awake`, `OnEnable`, `Start`, `Update`, `OnDisable`, `OnDestroy`) is `protected virtual`. Overrides call `base.` first in `Awake`, `OnEnable` and `Start`, and last in `OnDisable` and `OnDestroy`. A `private` one in the base is skipped without a warning as soon as a subclass has a method of the same name, so its registrations never happen.

## ScriptableObject, component or singleton

- **Values that several prefabs or scenes share, or of which there are many variants** [DEFAULT] (faction stats, item definitions) live once in a ScriptableObject; each component keeps only its own state plus the reference. Values of one prefab only stay serialized fields on it ([details](scriptableobjects.md#scriptableobject-or-component-field)).
- **[HARD RULE] Never write a serialized field of a ScriptableObject asset at runtime**: the change stays in the asset in the Editor, but is lost in a build at the next launch. Runtime values go into a `[NonSerialized]` field that the owner resets when a session starts, or each user works on its own copy from `Instantiate(asset)` ([how](scriptableobjects.md#runtime-changes-and-the-editor-persistence-trap)).
- **Settings, inventory, save slots and other systems that aren't tied to a scene**: an asset held by serialized reference instead of a `DontDestroyOnLoad` singleton; keep it referenced by a scene that stays loaded, or its runtime values are lost ([details](scriptableobjects.md#scriptableobject-or-dontdestroyonload-singleton)).
- **Services, audio, input, save system and other long-lived objects**: a persistent scene that stays loaded, not `DontDestroyOnLoad`. The boot scene (build index 0) is the composition root: it creates the long-lived systems and wires their references, so they need no global lookups; the few app-wide ones that many classes need get one access point ([scenes and lifetime](scenes.md)).

Before you write a ScriptableObject type, read [ScriptableObjects](scriptableobjects.md).

## Shared code

**[HARD RULE] Search before you write**: look for an existing helper, type or package first. [DEFAULT] Logic needed in two or more places, or clearly general, becomes one shared helper in the lowest layer that needs it, so no lower layer has to reach upward: [reuse](reuse.md).

## Open only if

- you choose between several ways to build it, or the choice ends up in scenes, assets, saves or most signatures: [architecture decisions](architecture.md)
- you build undo or replay, wrap an SDK, stack buffs, share an algorithm skeleton, hide a subsystem behind one class, choose MVC, MVP or MVVM for UI, or think about entities instead of components: [design patterns](design-patterns.md)
- you write any ScriptableObject type, event channel or runtime set: [ScriptableObjects](scriptableobjects.md)
- existing classes reference each other in circles, call `Instance` everywhere or have grown too large: [refactoring](refactoring.md)
- you are about to add a singleton or an interface with one implementation, or you review existing code: [design anti-patterns](review.md#anti-patterns)
- you create many objects, pool them or build them from config: [object creation](spawning.md)
- derived data is recomputed too often: [dirty flag](timers-events.md#dirty-flag-recompute-once-after-many-changes)
- the same work runs for hundreds or thousands of objects every frame: [one manager loop](timers-events.md#many-objects-that-update-every-frame) first, with [data layout](data-layout.md#struct-or-class)
- that loop holds tens of thousands of similar entities with regular logic and the team accepts a new programming model: [ECS / DOTS](ecs.md#when-entities-is-the-better-choice-and-when-not); for hundreds to a thousand a manager with Burst jobs is usually enough. The count is an indicator, not a threshold
