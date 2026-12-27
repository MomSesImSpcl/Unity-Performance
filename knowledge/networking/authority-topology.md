## Authority, validation and topology

Library-agnostic. Zero-GC rules for the send/receive path live in [serialization and network packets](../coding/bytes-files.md): network send/receive is a hot path, 0 B per frame.

### Authority

- **[HARD RULE] The server owns gameplay state** when players compete or keep something of lasting value. Exceptions by [kind of project](../coding/who-decides.md#what-kind-of-project-it-is): co-op among friends, where the host is the server and may accept owner authority; deterministic lockstep and rollback, where every peer simulates; offline games, which need no server. Clients send inputs and requests; the server simulates, enforces the rules, resolves conflicts and sends back the result.
- **[HARD RULE] Validate every client request on the server** (range, cooldown, ownership, legality) and never accept a client-computed outcome (hit, damage, position, score, spawn point) as fact. Example: the server picks the spawn point from a fixed set; the client never chooses it. The checks and their order: [requests from players](../coding/player-requests.md); movement and hits: [movement and hits](../coding/movement-hits.md).
- **[DEFAULT] Client/owner authority only for state that does not affect fairness or the shared outcome** (cosmetics, local-only effects) or when the design explicitly accepts cheating risk. Owner authority removes the round-trip latency but any modded client can write whatever it wants; in competitive online games players cheat when they can.
- Decide per object and per action, at design time, who owns it. Retrofitting multiplayer into a single-player design is usually more expensive than designing for it from the start.

### State sync versus one-shot messages

- **[HARD RULE] Continuous state** (position, health, score, door open/closed, inventory contents) goes through replicated state: the latest value wins, late joiners receive it.
- **[HARD RULE] One-off events** (shoot, use ability, pick up, game start/won) go through messages/RPCs.
- Never send continuous state as a stream of RPCs (no latest-value semantics, late joiners miss it, wasted bandwidth), and never model a one-off event as a synced variable (it is lost or replayed when the value is overwritten or re-sent).
- Common split: the RPC announces the action, the replicated variable holds the resulting state (combat: RPC applies damage, health is a synced value).

### Topology trade-offs

| Topology | Strength | Cost |
|---|---|---|
| Dedicated server (headless, no rendering) | Strongest anti-cheat, best for competitive/FPS, scales on cloud hardware | Hosting cost; every state change makes a server hop |
| Listen server (a player hosts) | No hosting cost | Host has a latency advantage, host machine also renders (degraded server performance), residential upload bandwidth is usually low, the host is trusted |
| Distributed authority (each client owns part of the state, a light relay routes traffic) | Cheaper, lower input latency | No single authority validates actions: cheat-prone; unsuited to precise simulation or high competitiveness |
| Peer-to-peer | No server at all | Fairness, consistent latency and security are hard without a central authority |
