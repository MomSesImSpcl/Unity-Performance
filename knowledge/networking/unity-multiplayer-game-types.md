## Unity multiplayer stack by game type

Library-agnostic rules stay in [tick, bandwidth, interest](tick-bandwidth-interest.md); this page adds Unity's per-genre guidance. Package choice: [netcode choice](../guides/netcode-choice.md).

### Delivery mode

- Unity Transport supports reliable and unreliable delivery. Choose per data type: reliable for state that must arrive, unreliable where occasional loss is acceptable. On servers size `receiveQueueCapacity` above the packets expected per update: with the default 512 a server took only 256 of 320 packets per tick, without an error or warning, and all of them with 2,048 (Unity Transport 6.7.0, 6000.7.1f1; cause not isolated).

### Per game type

- **Casual co-op**: client-host topology fits a small player count when not all state must sync in real time. Netcode for GameObjects (default transport: Unity Transport) can also use distributed authority, which Unity says can improve performance and lower latency by spreading authority over objects; trade-offs: [topology](authority-topology.md).
- **Competitive** (FPS, fighting, battle royale): with many players and real-time sync of all state, Unity suggests a dedicated server (client-server). Recommended: Unity Netcode (`com.unity.netcode`, built on ECS: server authority, client prediction, lag compensation) with Unity Transport. Its testing tools: Network Profiler and thin clients.
- **Turn-based**: players do not need all state in real time, so Unity suggests Cloud Code (serverless game logic in the cloud) to manage game state and turn mechanics; sessions and matchmaking go through the Multiplayer Services SDK.

### Testing

- Multiplayer Play Mode also simulates network conditions in the Editor. Player count and Multiplayer Tools: [NGO](ngo.md); other tools: [testing](testing-debugging.md).
- The Multiplayer Center (Window > Multiplayer > Multiplayer Center) recommends packages from the game specification. Installing adds or upgrades packages but never removes existing ones, so back up first and remove conflicting multiplayer packages in the Package Manager.
- The Dedicated Server package switches one project between the server and client roles, without a second project.

Sources: https://docs.unity.com/en-us/multiplayer/game-types/co-op-games, https://docs.unity.com/en-us/multiplayer/game-types/competitive-games, https://docs.unity.com/en-us/multiplayer/game-types/turn-based-games, https://docs.unity.com/en-us/multiplayer/multiplayer-center, https://docs.unity.com/en-us/multiplayer/netcode/networking-utilities
