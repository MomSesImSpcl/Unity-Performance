## §3 Choosing inter-module communication

| Relationship | Mechanism | Criterion |
|------|------|------|
| Upper uses lower | Direct call | Naturally legal; dependency direction is correct |
| Lower notifies upper | Event / callback / observer | The lower layer knows nothing of the upper; on C# hot paths use an allocation-free event bus (see [allocation-free events and callbacks](../zero-gc/allocation-free-events.md)) |
| Peer modules collaborating | Messages / mediator, or lift it to a shared orchestrator above | Peers may not hold references to each other; two gameplay systems calling each other means an orchestrator above them is missing |
| Cross-tier (client ↔ server) | Protocol layer of pure data (proto / structs); both sides depend only on the protocol package | The protocol package may not contain business logic; field semantic changes go through versioning, never by reusing an old field |
| Module and configuration | Data-driven: the module reads the table, the table knows nothing of the module | Adding a new kind of config entry should not require changing core code (open-closed is cheapest on the data side) |

Event discipline: **an event is "what happened" (past tense, `UnitDied`), not "please do this."** Using events to issue commands (`PlayEffectRequest` flying everywhere) shatters control flow into untraceable spaghetti — commands use direct calls, and whoever is responsible makes the call.
