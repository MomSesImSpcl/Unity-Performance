# Design and naming

Cohesion, coupling, design patterns, anti-patterns, SOLID, naming and style. Open only the topics that match the task.

- [Cohesion criteria](cohesion.md): what changes together lives together; symptoms, rulings, fixes
- [Coupling criteria](coupling.md): layering, no cycles, narrow surfaces, Demeter, injection, temporal coupling
- [Choosing inter-module communication](module-communication.md): calls, events, mediators, protocols, data-driven config
- [Refactoring moves against coupling](decoupling-moves.md): extract interface, shared dependency, injection, god class, anti-corruption layer
- [Cohesion and coupling review checklist](coupling-review-checklist.md): five quick PR questions
- [Patterns for branch explosion](patterns-branching.md): data-driven, strategy, state machine
- [Patterns for object creation](patterns-creation.md): pool, factory/builder, flyweight
- [Patterns for module collaboration](patterns-collaboration.md): observer, command, adapter, decorator, template, facade
- [Architecture-level patterns](patterns-architecture.md): components, one job each, thin MonoBehaviours, ECS, MVC/MVP/MVVM, dirty flag
- [Design anti-patterns](design-anti-patterns.md): singletons, god class, over-abstraction, config switches
- [SOLID in practice and the hot-path exemption](solid.md): one-line criteria
- [Casing quick reference](casing.md): C#, Go, C++, Java casing table; one spelling per repo
- [Semantic naming rules](semantic-naming.md): units, booleans, honest verbs, symmetric pairs, abbreviations
- [Frequent naming rulings](naming-rulings.md): anti-examples with fixes
- [Style clauses](style-clauses.md): formatter, initialization, early return, one thing per line
- [State, command and event patterns](patterns-state-command.md): FSM shape, hierarchical states, undo/redo, UnityEvent vs Action, event queue
- [ScriptableObjects](scriptableobjects.md): shared data, Editor persistence trap, event channels, strategy and type object assets, serializing interfaces
- [ScriptableObjects at runtime](scriptableobjects-runtime.md): callbacks, per-instance copies, destroying, JSON and mods
- [ScriptableObject patterns](scriptableobjects-patterns.md): runtime sets, extendable enums, input reader, channel debugging
- [Reuse and extension methods](reuse-and-extensions.md): search order, shared helpers, opt-in promotion to a helper package
- [Clean-code habits and smells](clean-code-habits.md): DRY, smells, test loop
- [Code docs in every language](documentation-all-languages.md): C# coverage, native format
