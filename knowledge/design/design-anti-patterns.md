## §2 Anti-patterns (name them directly in review)

| Anti-pattern | Symptom | Fix |
|--------|------|-----|
| **Singleton plague** | `XxxManager.Instance` everywhere; untestable, initialization-order hell, hidden dependencies | Dependency injection ([DI containers](../zero-gc/library-selection-di.md)) / uniform assembly at a composition root; genuinely global things (logging, clock) are funneled down to a small number and injected as interfaces so tests can substitute them |
| **God class** | A several-thousand-line `GameManager` that handles everything | Componentize per [refactoring moves against coupling](decoupling-moves.md) item 4 |
| **Anemic model + Util everywhere** | Data classes are bare public fields, and the logic that manipulates them is scattered across Util classes | Pull logic that only operates on that data back into the type itself; cross-type flows stay in a Service/System |
| **Over-abstraction** | An interface with one implementation, a wrapper layer that only forwards, extension points "we might need someday" | YAGNI: delete it and abstract on the day the second implementation appears. "How many implementations does this interface have right now?" is a legitimate review question |
| **Inheritance for reuse** | Inheriting to avoid rewriting fields; `protected` fields mutated arbitrarily by subclasses | Replace with composition; use inheritance only for a true is-a relationship satisfying Liskov substitution (a subclass may not weaken the base's promises, throw new exceptions, or empty-implement base methods) |
| **Event-driven spaghetti** | Events used to issue commands; nobody can follow the control flow | Convert commands to direct calls; keep events for broadcasting facts only ([choosing inter-module communication](module-communication.md)) |
| **Omnipotent config switches** | `if(config.useNewLogic)` forks coexisting indefinitely | Switches carry an expiry date; delete the old branch as soon as the rollout completes. Two branches surviving more than one release cycle is rejected |
| **DTO conversion layers** | The same data copied field-by-field three times through Proto→DO→VO | When the semantics are the same across layers, pass it straight through; where isolation is genuinely needed, convert once in an anti-corruption layer — no hand-copying layer by layer |
