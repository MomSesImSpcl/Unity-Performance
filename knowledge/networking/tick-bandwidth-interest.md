## Tick rate, latency budget, bandwidth and interest management

Library-agnostic. Packet encoding and 0 B send/receive: [serialization and network packets](../coding/bytes-files.md).

### Tick rate

- **Server tick rate** (state updates per second), **client send/update rate** (how often data is exchanged) and **client frame rate** are separate settings with separate purposes; they do not need to match. Don't tie the simulation tick to the render frame.
- **Pacing a dedicated server's loop**: `Application.targetFrameRate` (60 gave 59.7 updates per second on IL2CPP and CoreCLR; Windows server players, 6000.7.1f1). [LogicLooper](https://github.com/Cysharp/LogicLooper) 1.7.0 (MIT; 56.6 / 60.6) only for several independent loops off the main thread; pass each the measured elapsed time, its ticks are no clock.
- **[DEFAULT] Tick rate by genre**: fast FPS ≥60 Hz, RTS ~30 Hz, large-scale MMO/strategy ~10 Hz (more concurrent players). A higher rate improves responsiveness at the cost of server CPU and bandwidth; pick the lowest rate the design tolerates.

### Latency budget (round-trip time, RTT)

- Players notice degradation at about **200 ms** RTT. FPS plays best **under 100 ms**; RTS tolerates up to about **500 ms**. Set the target per game and test against it ([testing](testing-debugging.md)).
- Latency is not only network: input detection, render pipeline hiccups and **vsync** add to it. Count them in the input-to-photon budget.

### Bandwidth

- **[HARD RULE] Data culling: send only what gameplay needs.** Sync only the axes that matter (e.g. position plus Y rotation for an upright character, no scale), and trigger VFX, sounds and cosmetic animation locally from a replicated event instead of streaming their state.
- **[DEFAULT] Delta compression**: send only what changed since the last update the receiver has, not the full state every tick. [What the receiver has](#changes-over-an-unreliable-channel) is not what was sent last.
- **Many receivers of the same bytes** (own layer): write a component once per tick and audience (everybody, owner, all but the owner), then copy the bytes into the packet of each connection. One datagram per connection, channel and tick instead of one per message. Only with changes against the last sent state plus full values in turns: with [acknowledged states](#changes-over-an-unreliable-channel) every receiver has a baseline and bytes of its own. A client that starts to see an object gets the full state first.
- **[DEFAULT] Non-networked components run locally on every instance**: character controller, animator, input handling. Replicate only the inputs that drive them and the outputs that matter to others, not their internal state.

### Changes over an unreliable channel

Taking changes against the last **sent** state fails silently: a value whose packet got lost stays wrong until it changes again. With 5 % loss 4 % of the values were still wrong 10 s after the last change ([simulation](../../numbers/networking.md#changes-over-a-lossy-channel)). Two ways that repair themselves:

- **Against the last acknowledged state**: the receiver confirms packet numbers, the sender keeps the states of the last packets and compares with the newest confirmed one. Rarely wrong while playing, but every change is sent until it is confirmed, about 5 times in the simulation (200 ms round trip, 30 Hz).
- **Against the last sent state plus a full value in turns**: without acknowledgements; each value goes out whole once per second, spread over the ticks, and once reliably when it comes to rest. Less data, wrong for up to a second.
- Unreliable also means unordered: put a tick number in the packet and drop older ones, or a late packet overwrites a newer value.
- Netcode for GameObjects and Netcode for Entities do this inside `NetworkTransform` and snapshots; the rule is for own layers and own messages.

### Fewer bits: compress positions and rotations

- **Round, never cut off.** 1 cm steps: at most 5 mm wrong when rounded, 10 mm and always toward the origin when cast to `int`. With 16 bits signed that covers 327 m to each side; a larger world sends positions relative to a cell.
- **Rotation**: leave out the largest of the four components (2 bits say which one, its sign made positive), the other three lie between -0.7071 and 0.7071. 10 bits each, 32 in total: 0.08° mean error, 0.23° at most; 9 bits (29): 0.17° and 0.45°; 15 bits (47): below 0.01°. Upright characters: one angle in 8 to 16 bits.
- **Clamp before the root** when reading: `w = Mathf.Sqrt(Mathf.Max(0, 1 - x*x - y*y - z*z))`. Damaged or foreign bytes give a negative number in 3.5 % of the cases, and NaN then spreads through the physics. Then `.normalized`: with such bytes the four numbers are up to 1.22 long.
- **Test for a change on the rounded value**, the one that is sent. A threshold finer than the step sends packets with the same numbers, a coarser one loses slow movement.
- Predicted objects: the server's own simulation goes on with the unrounded state, so a rounded state makes each prediction a little wrong. Compare with a tolerance above the step, use finer steps than for objects that are only shown, or round the state on both sides before each tick.

([Errors by bits](../../numbers/networking.md#rounded-positions-and-rotations))

### Interest management: visibility range, show and hide objects

- **[DEFAULT] Prioritize what each client receives** by spatial relevance (distance, visibility), staleness (objects not sent recently rise in priority until updated) and interaction (objects that recently interacted with the player or likely will soon).
- Send nothing for objects irrelevant to that client. Bandwidth then scales with what one player can perceive, not with world size.
- **Hide later than you show** (show at 100 m, hide at 110 m): an object at the border otherwise appears and disappears again and again, and appearing is the most expensive message. For units walking about at random the 10 m saved a quarter of these events ([simulation](../../numbers/networking.md#appearing-and-disappearing-at-the-border)); it is worth more where units stay near the border.
- **Gone from view is not dead**: libraries despawn the object on the client in both cases. Death effects, loot and score come from an own message, not from the despawn callback.
- **Cheap conditions first**: match, scene, team and owner change by events and need no check per tick; distance is checked only for what is left, a slice of the objects per tick.
- **A player who hosts** has every object in its process: hidden means switching off renderers, colliders, sounds and scripts there, not only the renderer.
