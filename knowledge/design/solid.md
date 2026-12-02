## §3 SOLID in practice (one-line criteria)

- **S**: see [cohesion criteria](cohesion.md) — exactly one reason to change.
- **O**: adding another "thing of the same kind" (a new skill, item, or command) doesn't change existing code — achieved with a registry or data-driven design, not by punching holes through inheritance.
- **L**: subclasses substitute for the base class invisibly; violation signals are empty subclass implementations, throwing NotSupported, and callers branching on `is` / `instanceof`.
- **I**: interfaces are narrowed to what the caller needs; an interface with 10+ methods where implementers leave most of them empty should be split.
- **D**: business logic depends on abstractions, the abstraction is defined on the consumer's side, and concrete implementations are assembled at the composition root.

**Hot-path exemption**: abstraction has a runtime cost (virtual dispatch, boxing, cache unfriendliness). In the inner frame loop, SOLID yields to data layout and direct calls — draw the abstraction boundary outside the frame (at system assembly time) and run flat data with concrete types inside it. This is not a violation of the standard; it **is** the standard (see [cache friendliness and data layout](../algorithms/cache-friendly-layout.md) and the L2/L3 rungs in the [optimization ladder](../compiler-runtime/optimization-ladder.md)).

**Abstract base or interface** [DEFAULT]: an abstract base class carries the shared core (fields, constructors, protected members, common logic) for a true is-a family; interfaces add peripheral abilities that cut across families (`ISwitchable` on a robot NPC). A class has one base but many interfaces, so capabilities that can combine freely are interfaces. C# 8 default interface members can share a little behaviour without a base class, but hold no instance fields.
