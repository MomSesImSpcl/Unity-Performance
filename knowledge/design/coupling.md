## §2 Coupling criteria (what must stay apart)

**The test: dependencies must be one-directional and point toward the more stable side; changing A should not force B to recompile or retest unless B genuinely depends on A's semantics.**

The layering order is inviolable (and is the same on client and server):

```
Presentation / interface layer (UI, handlers) → business layer (gameplay, services) → domain data layer (models, protocols) → infrastructure (network, storage, logging)
```

1. **[HARD RULE] No reverse dependencies**: the data layer importing UI, the protocol layer calling business logic, infrastructure knowing about a specific game mode — all rejected. When a lower layer needs to *notify* an upper layer, use events, callbacks, or interfaces (interface defined in the lower layer, implemented in the upper — dependency inversion).
2. **[HARD RULE] No circular dependencies**: modules A↔B referencing each other means they are actually one module — either merge them, or extract a third module C (the shared abstraction or data) that both A and B depend on. The Go compiler rejects package cycles outright; enforce the same standard in every other language (splitting C# assemblies; C++ forward declarations merely conceal the cycle — do the real split).
3. **[HARD RULE] Keep the surface that depends on concrete types narrow**: across a module boundary expose only interfaces or plain data, never implementation classes; function parameters take the *minimum capability set* (if you're going to iterate, take `IEnumerable<T>` / `ReadOnlySpan<T>` / a slice — not an entire `List` plus a `Manager`). `IEnumerable<T>` only off hot paths: a `foreach` over it allocates a boxed enumerator per loop and makes two interface calls per element. Hot paths take `ReadOnlySpan<T>` or the concrete type (`T[]`, `List<T>`); an indexed `IReadOnlyList<T>` still costs an interface call per element.
4. **[DEFAULT] Knowledge chain ≤ 1**: `a.GetB().GetC().DoThing()` is rejected (Law of Demeter) — either A offers `DoThing` semantics directly, or the caller holds C directly. Plain data structures (DTOs, config trees) are exempt.
5. **[DEFAULT] Inject dependencies at construction time**; grabbing `XxxManager.Instance` inside a method body is banned — global grabs make dependencies invisible, untestable, and unswappable. More than four dependencies is an alarm that the class does too much, not a justification for bundling parameters.
6. **[DEFAULT] Make temporal coupling explicit**: APIs that must be called in order (`Init` before `Use`) should be eliminated by the type system where possible (construction completes means it's usable; a Builder produces an immutable object). Where it can't be eliminated, assert the state at the entry point and report a clear error.
