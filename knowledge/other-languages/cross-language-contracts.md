## §6 Cross-language collaboration clauses (client C#/Lua ↔ server Go/C++/Java)

1. **The protocol is the only contract**: field naming, units, and value ranges follow the protocol definition, with each side generating or mapping from it — never hand-copying fields. Protocol changes go through "add a field + version tolerance," never by changing the meaning of an old field ([choosing inter-module communication](../coding/systems.md#direct-call-event-or-mediator)).
2. **Time is uniformly an integer millisecond UTC timestamp** over the wire; display time zones are converted only in the presentation layer.
3. **Currency and resource quantities use integer minimal units** (cents, coppers) — no floats over the wire; deterministic data such as random seeds and logic frame numbers use integers.
4. All tiers share one error-code table (a generated artifact); magic-number error codes scattered around are banned.
