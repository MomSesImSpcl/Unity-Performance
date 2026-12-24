## Tick rate, latency budget, bandwidth and interest management

Library-agnostic. Packet encoding and 0 B send/receive: [serialization and network packets](../zero-gc/serialization-packets.md).

### Tick rate

- **Server tick rate** (state updates per second), **client send/update rate** (how often data is exchanged) and **client frame rate** are separate settings with separate purposes; they do not need to match. Don't tie the simulation tick to the render frame.
- **Pacing a dedicated server's loop**: `Application.targetFrameRate` (60 gave 59.7 updates per second on IL2CPP and CoreCLR; Windows server players, 6000.7.1f1). [LogicLooper](https://github.com/Cysharp/LogicLooper) 1.7.0 (MIT; 56.6 / 60.6) only for several independent loops off the main thread; pass each the measured elapsed time, its ticks are no clock.
- **[DEFAULT] Tick rate by genre**: fast FPS ≥60 Hz, RTS ~30 Hz, large-scale MMO/strategy ~10 Hz (more concurrent players). A higher rate improves responsiveness at the cost of server CPU and bandwidth; pick the lowest rate the design tolerates.

### Latency budget (round-trip time, RTT)

- Players notice degradation at about **200 ms** RTT. FPS plays best **under 100 ms**; RTS tolerates up to about **500 ms**. Set the target per game and test against it ([testing](testing-debugging.md)).
- Latency is not only network: input detection, render pipeline hiccups and **vsync** add to it. Count them in the input-to-photon budget.

### Bandwidth

- **[HARD RULE] Data culling: send only what gameplay needs.** Sync only the axes that matter (e.g. position plus Y rotation for an upright character, no scale), and trigger VFX, sounds and cosmetic animation locally from a replicated event instead of streaming their state.
- **[DEFAULT] Delta compression**: send only what changed since the last update the receiver has, not the full state every tick.
- **[DEFAULT] Non-networked components run locally on every instance**: character controller, animator, input handling. Replicate only the inputs that drive them and the outputs that matter to others, not their internal state.

### Interest management

- **[DEFAULT] Prioritize what each client receives** by spatial relevance (distance, visibility), staleness (objects not sent recently rise in priority until updated) and interaction (objects that recently interacted with the player or likely will soon).
- Send nothing for objects irrelevant to that client. Bandwidth then scales with what one player can perceive, not with world size.
