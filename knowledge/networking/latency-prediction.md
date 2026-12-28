## Hiding latency: interpolation, prediction, rollback

Library-agnostic. Server authority costs one round trip before the client sees the result of its own input; these techniques hide that.

### Interpolation (remote objects)

- **[DEFAULT] Interpolate objects the local player doesn't control** (other players, NPCs, server-driven objects). The client renders about half an RTT behind the server already; add a small intentional delay and buffer incoming ticks, then render a state interpolated between the **two most recent server ticks**. This hides jitter and irregular arrival. Keep the buffer at its length by playing it slightly faster or slower (Netcode for Entities: 0.85 to 1.1 times), and empty it on a teleport, or the object slides across the map.
- Don't interpolate the locally controlled object: the extra delay lands on the player's own input. It gets prediction (below) or, where acceptable, owner authority ([authority](authority-topology.md)).

### Client-side prediction and reconciliation

- The client applies its input immediately, sends it to the server, and compares the server's authoritative state with its own prediction when it arrives.
- Keep a fixed-size history of **input + predicted state per tick**: a ring buffer, preallocated ([ring buffers](../coding/lookups.md#queues-and-ring-buffers)).
- **[DEFAULT] Ignore small differences.** On a real desync, roll back to the last authoritative state and re-simulate every stored input up to the present tick.
- **[HARD RULE] Budget the re-simulation CPU**: one frame may re-run several ticks, so the predicted simulation must cost a fraction of the tick budget. Measure the worst case at the highest supported RTT.
- **[DEFAULT] Smooth visible corrections** over a short duration instead of snapping. Only the drawn model is smoothed: a child object without a collider. The body jumps to the corrected state at once, else hits and the next prediction start from a place where nobody is.
- **[HARD RULE] A replayed tick shows and creates nothing.** Rollback runs the same code again, several times per second: sounds, effects, spawns, animation triggers and statistics belong behind "this tick runs for the first time" (Netcode for Entities: `NetworkTime.IsFirstTimeFullyPredictingTick`; an own layer passes a flag into the tick method).
- **The client's clock follows the server's input buffer** (own prediction layer; Netcode for Entities does it). The server runs one input per tick, so a queue that grew in a stall never gets shorter by itself: after a stall of 0.5 s at 30 Hz, 15 inputs were still waiting 20 s later, half a second of delay for good. The server tells each client how many of its inputs wait, the client runs its ticks 0.9 times as fast while more than about 2 wait and 1.1 times while fewer do. The server also keeps [only a few](../coding/movement-hits.md#movement) and drops the rest; the clock keeps the queue short without dropping. Not two inputs per tick on the server: that is a way to move faster. ([Simulation](../../numbers/networking.md#input-queue-after-a-stall))

### Replaying with `Rigidbody` physics

`Physics.Simulate` moves the whole scene, not only the predicted body.

- **[DEFAULT] Give the predicted body a physics scene of its own** (`SceneManager.CreateScene(name, new CreateSceneParameters(LocalPhysicsMode.Physics3D))`) with copies of the colliders it can touch, and replay with `scene.GetPhysicsScene().Simulate(tickLength)`. Ten ticks took 0.61 / 0.69 ms however many bodies the game has; in the shared scene 2.7 ms with 100 other moving bodies and 8.6 / 8.5 ms with 1,000 (IL2CPP / CoreCLR, [numbers](../../numbers/networking.md#replay-with-rigidbody-physics)).
- That scene never runs by itself: call `Simulate` for every normal tick too. And `Physics.Raycast`, triggers and pickups of the main scene do not see the body: leave a kinematic copy there that follows it.
- **In the shared scene all other bodies move on with every replay**, several times per second. If the body has to stay there, make the others kinematic for the replay and give them their velocities back: 4.1 / 4.3 ms with 1,000.
- **State of a tick**: position, rotation, `linearVelocity` and `angularVelocity`; forces come again from the stored inputs. PhysX keeps more than that (contacts, sleep), so the replay comes close and is not equal.
- **Replay only above a tolerance**, here 5 cm: 28 replays instead of 3,590 in a minute with pushes that the client did not know of, and the body was 0.8 cm off in the median instead of 0.5 cm. Without any correction it was kilometres off.

### Determinism

- **Lag compensation needs a history of positions on the server, not determinism**: [hits](../coding/movement-hits.md#hits).
- **What decides is whether server state arrives.** Prediction against a server that sends its state: no determinism needed, the replay only has to come close, because every received state replaces what the client got wrong. PhysX is fine there.
- **[HARD RULE] Lockstep and rollback between peers need a deterministic simulation**: only inputs travel, nothing ever corrects a difference, so the same inputs must give the same results on every machine. Plain `float` math is not reproducible across backends or machines: keep matching state in fixed-point integers or in Burst with `FloatMode.Deterministic`, and canonicalize NaN and signed zeros before hashing raw float bits ([float determinism](float-determinism.md)).
- **[HARD RULE] Hashes compared across processes or machines** (state checksums, replay checks, message IDs) **use a defined, stable algorithm**: XXH64 or `xxHash3.Hash64` over a canonical serialized form. `System.HashCode`, `HashCode.Combine` and `ValueTuple.GetHashCode` took a different value in every process (22 Windows x64 player processes, Unity 6000.1.3f1 to 6000.6.11f1, Mono and IL2CPP Master), and Burst compiles `HashCode` with seed 0, so a job and the main thread disagree. `string.GetHashCode` and `Hash128` gave identical values across those versions, backends and processes, but that stability is not documented.
- Unity's built-in physics (PhysX) is **not deterministic** across machines; no lockstep or peer rollback on it. Unity Physics (DOTS) is deterministic and Havok Physics is offered as its alternative backend **[DOTS]**.
- Where a replay is too much (turn-based, slow games, single values such as a door or a counter): show the predicted value, accept the server value when it arrives, smooth the difference.
