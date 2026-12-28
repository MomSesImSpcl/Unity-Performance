## Netcode for GameObjects (NGO) **[NGO]**

Open only when the project uses Netcode for GameObjects. The library-agnostic rules in this folder still apply; this page maps them to NGO APIs. NGO 3.x (Unity 6.7) renames assemblies and moves `NetworkTime`, `NetworkTimeSystem` and `NetworkTickSystem` to `Unity.Netcode.GameObjects.Timing`. `NetworkObject.InScenePlaced` replaces `IsSceneObject` since 2.13; in 3.2 the old name no longer compiles.

### Spawning and roles

- **[HARD RULE] Gate by role in `OnNetworkSpawn`**, not `Awake`/`Start`: when `!IsOwner`, disable the player's input, camera follow and local controllers (`PlayerInput`, `CharacterController`); when `!IsServer`, disable server-only behaviours (`enabled = false`) so authoritative logic (spawn placement, rule checks) runs only on the server.
- Only the server spawns and despawns `NetworkObject`s; the server owns them unless spawned with ownership (`SpawnWithOwnership`).
- **Objects placed in the scene: `Despawn(false)`**, and `gameObject.SetActive(false)` in `OnNetworkDespawn`. `Despawn()` also destroys the server's object, and a player who joins later loads the scene with a copy that does nothing.

### State and messages

- **`NetworkVariable<T>`** for continuous state; by default only the server writes it, clients read. Subscribe `OnValueChanged` in `OnNetworkSpawn` and unsubscribe in `OnNetworkDespawn`.
- **`NetworkList<T>`** for collections such as a player inventory; RPCs announce the pick-up/use events.
- **RPCs**: `[Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]` for client-to-server requests about the caller's own object. **Always state `InvokePermission`**: the default of `[Rpc]` lets every client call the method on every object, unlike the old `[ServerRpc]`; messages of the server to clients need `RpcInvokePermission.Server`. It exists since NGO 2.7; before that compare the sender with `OwnerClientId` in the method ([permissions](../coding/netcode-permissions.md)). The method name must end in `Rpc` (e.g. `UseItemRpc`). `[ServerRpc]`/`[ClientRpc]` are the legacy syntax; don't use them in new code. The server validates every RPC argument before writing state ([authority](authority-topology.md)).

### NetworkTransform

- **[HARD RULE] Untick every axis gameplay doesn't need** (typically all scale, X and Z rotation for an upright character). Every synced axis costs bandwidth.
- **[DEFAULT] Enable Interpolate** on transforms of remote objects ([interpolation](latency-prediction.md)).
- `NetworkTransform` is server-authoritative by default. An owner-authoritative `ClientNetworkTransform` (override `OnIsServerAuthoritative` to return `false`, or the Boss Room samples' prebuilt one) is cheat-prone and has known flaws: the server can't reject client updates, ownership transfer can make objects jump or desync, no child under a server-managed `NetworkTransform`, the server can't move the object at instantiation. Use it only where client authority is acceptable.

### Latency

- NGO has no rollback prediction built in; an own layer can [replay `Rigidbody` ticks](latency-prediction.md#replaying-with-rigidbody-physics). Use client anticipation: `AnticipatedNetworkVariable<T>` (scalars, colors, health, score) and `AnticipatedNetworkTransform`.
- `StaleDataHandling.Ignore` keeps the anticipated value against server updates older than the last request (stops flicker on fast-changing state); `StaleDataHandling.Reanticipate` treats them as normal updates and replays inputs.
- Call `Smooth(from, to, duration)` to blend server corrections instead of snapping.

### Tools

- Multiplayer Play Mode (Unity 6): up to 4 players (main Editor + 3 virtual) from one project without builds.
- Multiplayer Tools: Network Simulator, Runtime Network Stats Monitor (on-screen live network statistics), Network Scene Visualization (traffic and ownership in the Scene view).
