## Hiding latency: interpolation, prediction, rollback

Library-agnostic. Server authority costs one round trip before the client sees the result of its own input; these techniques hide that.

### Interpolation (remote objects)

- **[DEFAULT] Interpolate objects the local player doesn't control** (other players, NPCs, server-driven objects). The client renders about half an RTT behind the server already; add a small intentional delay and buffer incoming ticks, then render a state interpolated between the **two most recent server ticks**. This hides jitter and irregular arrival.
- Don't interpolate the locally controlled object: the extra delay lands on the player's own input. It gets prediction (below) or, where acceptable, owner authority ([authority](authority-topology.md)).

### Client-side prediction and reconciliation

- The client applies its input immediately, sends it to the server, and compares the server's authoritative state with its own prediction when it arrives.
- Keep a fixed-size history of **input + predicted state per tick**: a ring buffer, preallocated ([ring buffers](../coding/lookups.md#queues-and-ring-buffers)).
- **[DEFAULT] Ignore small differences.** On a real desync, roll back to the last authoritative state and re-simulate every stored input up to the present tick.
- **[HARD RULE] Budget the re-simulation CPU**: one frame may re-run several ticks, so the predicted simulation must cost a fraction of the tick budget. Measure the worst case at the highest supported RTT.
- **[DEFAULT] Smooth visible corrections** over a short duration instead of snapping.

### Determinism

- **Lag compensation needs a history of positions on the server, not determinism**: [hits](../coding/movement-hits.md#hits).
- **[HARD RULE] True rollback and re-simulation need a deterministic simulation**: the same inputs must give the same results on client and server. Plain `float` math is not reproducible across backends or machines: keep matching state in fixed-point integers or in Burst with `FloatMode.Deterministic`, and canonicalize NaN and signed zeros before hashing raw float bits ([float determinism](float-determinism.md)).
- **[HARD RULE] Hashes compared across processes or machines** (state checksums, replay checks, message IDs) **use a defined, stable algorithm**: XXH64 or `xxHash3.Hash64` over a canonical serialized form. `System.HashCode`, `HashCode.Combine` and `ValueTuple.GetHashCode` took a different value in every process (22 Windows x64 player processes, Unity 6000.1.3f1 to 6000.6.11f1, Mono and IL2CPP Master), and Burst compiles `HashCode` with seed 0, so a job and the main thread disagree. `string.GetHashCode` and `Hash128` gave identical values across those versions, backends and processes, but that stability is not documented.
- Unity's built-in physics (PhysX) is **not deterministic**; don't build rollback on it. Unity Physics (DOTS) is deterministic and Havok Physics is offered as its alternative backend **[DOTS]**.
- Without determinism, use a simpler anticipation model: show the predicted value, accept the server value when it arrives, smooth the difference.
