# Networking

Multiplayer netcode rules: authority, bandwidth, latency hiding, testing. Open only when the project is networked, and only the topics that match the task. Library-specific pages are tagged; open them only when the project uses that library. Zero-GC send/receive: [serialization and network packets](../coding/bytes-files.md). What the server checks in an RPC: [requests from players](../coding/player-requests.md). Who owns which state: [who decides](../coding/who-decides.md).

- [Authority, validation and topology](authority-topology.md): server owns state, validate every request, state sync versus RPC, dedicated/listen/distributed/P2P trade-offs
- [Tick rate, latency budget, bandwidth, interest](tick-bandwidth-interest.md): tick rate per genre, RTT budgets, data culling, delta compression, interest management
- [Interpolation, prediction, rollback](latency-prediction.md): remote interpolation, input/state ring, reconciliation, determinism
- [Float determinism per backend](float-determinism.md): Mono double-precision adds, fixed point or Burst `FloatMode.Deterministic`, NaN and signed-zero bits, subnormal snaps in decaying loops
- [Testing and debugging](testing-debugging.md): bad-network values and tools, connection test matrix, tick + client ID logging, command-line roles
- [Netcode for GameObjects](ngo.md) **[NGO]**: NetworkVariable, NetworkList, Rpc, NetworkTransform axes, anticipation, Multiplayer Play Mode
- [Unity multiplayer by game type](unity-multiplayer-game-types.md): reliable vs unreliable, server receive queue, co-op, competitive, turn-based
