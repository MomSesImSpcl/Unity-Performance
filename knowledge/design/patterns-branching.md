# Design patterns: selection criteria and anti-patterns

The hard rule comes first: **a pattern solves a problem that has already appeared; it is not adopted to look professional.** Every pattern you introduce adds a layer of indirection, and the cost of that indirection (readability, number of jumps, virtual dispatch on hot paths) must be smaller than the duplication or coupling it removes. When the criteria don't hold, write the most direct code.

## §1 Common situations → pattern selection

### Branch explosion (switch/if dispatching on type)

Escalate in order and stop as early as you can:

1. **Data-driven (lookup table)**: the branches differ only in values or configuration → a table (config file / dictionary / array) plus one piece of generic logic. This is the first choice in game development: adding a new item, buff, or level should not require changing code.
2. **Strategy pattern**: the branches genuinely differ in behavior → an interface with one implementation per branch, registered into a map. Watch out on hot paths: an interface call dispatches virtually, and converting a struct to the interface type boxes it (the call through the interface reference does not box). When the set is fixed and performance-sensitive, a `switch` over an enum or over sealed types can replace the interface call. A switch over sealed types is a chain of type tests (on IL2CPP each test against a sealed class is one pointer compare), and an override called through a sealed type stays a vtable call on Unity 6.6 IL2CPP and Mono: for a direct call make the hot method non-virtual, or use a struct type argument constrained to the interface. Whether a type-test switch beats one virtual call has not been measured.
3. **State pattern**: the branch is determined by "which phase we are in" and there are transition rules → an explicit state machine. **[DEFAULT] Game object behavior (AI, combos, UI flows, network sessions) always uses an explicit state machine**, never a pile of `isXxx` booleans fighting each other — three or more related booleans *is* a hidden state machine, so make it explicit. State instances should hold no member data or be pooled and reused; never `new` on every transition (see zero-GC).
