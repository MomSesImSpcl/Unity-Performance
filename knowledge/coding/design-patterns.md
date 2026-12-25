# Design patterns and architecture: which one, and when not

Command, adapter, decorator, template method, facade, composition over inheritance, ECS, MVC / MVP / MVVM, default interface members. A pattern is only for a problem that has already appeared; that rule, and the choice of lookup table, strategy or state machine, of call or event, and of base class or interface: [systems](systems.md).

## Components or an inheritance tree

- **Component pattern (composition over inheritance)**: assemble entity capabilities from components rather than an inheritance tree. Unity works this way natively; design in-house frameworks the same. An inheritance tree ≥3 deep with cross-cutting capabilities (the FlyingSwimmingEnemy problem) means switch to composition immediately.
- **A group of fields that is empty on most prefabs** is a component of its own: put it only on the prefabs that need it and let the owner ask once with `TryGetComponent`.
- How small each component gets: [one job per class](new-class.md#one-job-per-class).

## Components or entities (ECS)

- **ECS / DoD**: many entities batch-processed every frame, where the count that pays depends on the work per entity and the target platform → lay data out in arrays (SoA) and turn logic into Systems that scan arrays. Entities are the wrong structure for hierarchies and ordered relationships, fine-grained data such as mesh vertices (packed arrays) and data with complex relations (trees, hash maps, lists or graphs hung off an entity: [ECS systems](ecs.md#data-shapes-and-allocators)). Criteria and payoff: [cache friendliness and data layout](data-layout.md#array-of-structs-or-one-array-per-field-aos-soa), [ECS / DOTS](ecs.md#when-entities-is-the-better-choice-and-when-not).

## Plain component or MVC, MVP, MVVM for UI

- **MVC / MVP / MVVM (UI)**: the View only displays and forwards input, logic lives in the Presenter/Model, and the Model knows nothing of the View (the dependency-direction hard rule). The test: if you strip out the UI framework and the business tests still run, the split is correct.
  - When not to: MVP/MVVM pay off for large or long-lived UIs and where they make logic testable; a small screen or simple script stays a plain component. MVVM data binding adds setup per binding (source, path, mode, converters), so use it only for large UIs. Not for gameplay components: movement or rendering does not divide into model, view and presenter. Large screens of one project all use the same split; look at an existing one before you name the classes, because "controller" and "presenter" mean different things in different projects.

## Undo, replay or queued requests: command

- **When**: requests need queueing / undo / replay / recording → **Command pattern**. The standard answer for lockstep input and editor undo; pool the command objects, never `new` per frame. Stacks, caps and parameters: [command, undo and redo](state-machines.md#command-undo-and-redo).

## Third-party SDK, engine or legacy types: adapter

- **When**: wrapping a third party / the engine / a legacy interface → **Adapter / anti-corruption layer**. Define the interface by "what I need," not by "what it offers". SDK, engine, and ORM types may not seep into business signatures. Existing code: [moves against coupling](refactoring.md#moves-against-coupling), item 5.

## Buffs and equipment: list of modifiers or decorator

- **When**: layering capabilities onto an object (buffs, equipment affixes) → **Decorator, or composed data**. In games, prefer "additive data" (summing a list of modifiers) over "nested objects" — nesting depth is uncontrollable and hard to serialize.
- **Fixed order**, the one the game design names; if it names none: (base + sum of the additions) × (1 + sum of the percentages) × each multiplier, then the limits, whatever the order of pick-up. Each modifier stores stat, operation, value and source, so unequipping removes by source. Recalculate when the list changes and keep the result; never undo a modifier by calculating backwards.

## Chain of responsibility or visitor: usually not needed

- **Chain of responsibility** only if links change at runtime or several of them change one result (shield, armour, resistance): then it is a list that each hit walks through, with a defined result when nobody reacts. If each link only asks "is this for me?", write a `switch` or a dictionary.
- **Visitor** only for a closed set of types with many operations. For one or two, a `switch` over the types; for something the object does itself, an interface method.

## Fixed steps with variable parts: delegate or template method

- **When**: fixed algorithm skeleton with variable steps → **Template method or delegate injection**. Prefer passing a function/delegate (composition); if you use the inheritance form, keep the hierarchy ≤2 deep. On hot paths a capturing lambda allocates on every call, and at C# 9 a method group converted to a delegate allocates on every evaluation: use a non-capturing lambda or cache the delegate in a field ([closures](garbage.md#lambdas-closures-and-delegates)).

## One entry to a complex subsystem: facade

- **When**: funneling a complex subsystem → **Facade**. One narrow interface outward, freedom inward; a facade must not become a god-shell that forwards everything.

## Expensive derived data: dirty flag

- **Dirty flag**: when it pays, per-element choices, uses beyond UI: [dirty flag](timers-events.md#dirty-flag-recompute-once-after-many-changes).

## Default interface members

- C# 8 default interface members (they compile and run on Unity 6.6 Mono and IL2CPP; through a class the call is ordinary interface dispatch, [numbers](../../numbers/structure.md#default-interface-members)) can share a little behaviour without a base class, but hold no instance fields.
- **On a struct** a default member the struct does not implement runs on a boxed copy of `this`, so changes it makes are lost; called through a constrained generic it boxes the struct on every call (32 B; always on Mono; on IL2CPP Master only when the default body uses `this`), so in hot struct code implement the member in the struct.
- Adding an abstract member to an interface breaks classes compiled against the older version (a precompiled plugin) differently per backend: Mono throws `TypeLoadException` when the class is created; IL2CPP creates it, runs its other members (default ones included) and throws `EntryPointNotFoundException` only when the missing member is called.
