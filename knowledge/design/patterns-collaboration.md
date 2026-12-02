### Module collaboration

| Situation | Pattern | Discipline |
|------|------|------|
| Lower notifies upper, one-to-many broadcast | **Observer / events** | Publish *facts*, never *commands* ([choosing inter-module communication](module-communication.md)); every registration needs a matching unregistration (bound to the lifecycle; in Unity, pair it in OnDisable/OnDestroy); on C# hot paths use an allocation-free event bus |
| Requests need queueing / undo / replay / recording | **Command pattern** | The standard answer for lockstep input and editor undo; pool the command objects, never `new` per frame |
| Wrapping a third party / the engine / a legacy interface | **Adapter / anti-corruption layer** | See [refactoring moves against coupling](decoupling-moves.md) item 5; define the interface by "what I need," not by "what it offers" |
| Layering capabilities onto an object (buffs, equipment affixes) | **Decorator, or composed data** | In games, prefer "additive data" (summing a list of modifiers) over "nested objects" — nesting depth is uncontrollable and hard to serialize |
| Fixed algorithm skeleton with variable steps | **Template method or delegate injection** | Prefer passing a function/delegate (composition); if you use the inheritance form, keep the hierarchy ≤2 deep |
| Funneling a complex subsystem | **Facade** | One narrow interface outward, freedom inward; a facade must not become a god-shell that forwards everything |
