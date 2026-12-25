# Netcode permissions: who may call an RPC, who sees an object, who may join

Read this when you write or change RPCs, commands, synced variables, spawning, visibility or the connection for one of these libraries. What the server checks after the permission: [requests from players](player-requests.md). The defaults below are from the source of the named versions; look at the project's version when it is older.

**Kind of project.** Trusted co-op may leave visibility and joining open. The permission of each RPC is set in every project: a wrong one is also a plain bug.

## Defaults that surprise

| Library | Who may call a client-to-server method by default | Real sender |
| --- | --- | --- |
| Netcode for GameObjects 2.7 and later, `[Rpc(SendTo.Server)]` | **everyone**, also for objects of others | `RpcParams` as last parameter, `rpcParams.Receive.SenderClientId` |
| NGO 2.0 to 2.6, `[Rpc(SendTo.Server)]` | **everyone**; `RequireOwnership = true` is checked only on the caller's machine, so compare the sender with `OwnerClientId` in the method | `RpcParams` |
| NGO, old `[ServerRpc]` | the owner | `ServerRpcParams` as last parameter |
| Netcode for Entities, `IRpcCommand` | **everyone**, nothing is checked | `ReceiveRpcCommandRequest.SourceConnection` |
| Netcode for Entities, `ICommandData`, `IInputComponentData` | the owner of the ghost (`GhostOwner`, `AutoCommandTarget`) | the connection |
| Mirror `[Command]` | the owner (`requiresAuthority = true`) | last parameter `NetworkConnectionToClient sender = null` |
| FishNet `[ServerRpc]` | the owner (`RequireOwnership = true`) | last parameter `NetworkConnection conn = null` |
| Photon Fusion `[Rpc]` | what `RpcSources` says: `InputAuthority` for requests about the own object; `All` lets everyone; static RPCs are not filtered | `RpcInfo.Source` |

The library compares the owner. It never checks whether the values make sense or whether the action is allowed now.

**Position**: `NetworkTransform` of Mirror and FishNet lets the owning client decide by default (`syncDirection`, `Client Authoritative`), that of NGO the server. In competitive games switch it, see [movement](movement-hits.md).

## Netcode for GameObjects

For the client-server topology, NGO 2.7 and later. With distributed authority there is no server: `RpcInvokePermission.Server` throws for every client, and connection approval is not called.

```csharp
[Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
void JumpRpc() { }                                    // about the caller's own object

[Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
void OpenDoorRpc(RpcParams rpcParams = default) { }   // object of the world: check the sender inside

[Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
void MatchEndedRpc(int winner) { }                    // an announcement of the server
```

- **Write `InvokePermission` on every `[Rpc]`.** Replacing `[ServerRpc]` by `[Rpc(SendTo.Server)]` removes the owner check without a warning.
- **Announcements of the server need `Server`.** Without it a client can send the call to all other clients through the server, and there it looks like the server's.
- `NetworkVariable`: only the server writes by default; everybody reads. For hand, gold, quest state: `NetworkVariableReadPermission.Owner`. `NetworkVariableWritePermission.Owner` means the client decides the value: for display only, or in trusted co-op.
- `ClientNetworkTransform` or owner authority: the client decides where it is. Right for co-op; otherwise [movement](movement-hits.md).
- **Visibility**: everything is visible to everyone until `NetworkObject.CheckObjectVisibility` or `NetworkHide` says otherwise. That saves bandwidth too. A hidden object is still handled when a client names its id in an RPC: the request needs its own test for range and sight.
- **Joining**: `NetworkConfig.ConnectionApproval = true` and `ConnectionApprovalCallback`. The payload is what the client claims: limit its length, check version and login ticket with whoever issued it ([accounts](accounts-api.md)), number of players, bans. Use the id from the ticket, not one from the payload.

## Netcode for Entities

- An RPC arrives as an entity. The system that reads it finds the player through `SourceConnection` (`NetworkId`, your own component with the player's entity), never through an id inside the RPC.
- Commands come only from the owner, but their values are unchecked: clamp directions, ignore unknown buttons.
- `GhostRelevancyMode.SetIsRelevant` sends only the ghosts you list. Importance only orders them, it hides nothing. `[GhostField]` of a component goes to every client that gets the ghost: use `GhostComponent(OwnerSendType = SendToOwnerType.SendToOwner)` for what only the owner may know; the ghost needs a `GhostOwner`, else the setting is ignored.
- `NetworkStreamDriver.RequireConnectionApproval` with an `IApprovalRpcCommand` keeps clients out until you add `ConnectionApproved`.
- The interpolation delay for lag compensation is reported by the client: limit it, see [hits](movement-hits.md#hits).

## Mirror, FishNet, Fusion

- `requiresAuthority = false` and `RequireOwnership = false` are for objects of the world. Then the sender parameter is not optional: read it and check it.
- Synced variables go to all observers by default. For what only the owner may know: Mirror `syncMode = SyncMode.Owner`, FishNet `ReadPermission.OwnerOnly` in the settings of the SyncType.
- What a client sees: interest management (Mirror), observer conditions (FishNet; often only the scene condition is set). Neither hides by distance or sight until you set it up. For Fusion look it up in its documentation.
- Where clients share the authority (distributed authority in NGO, shared mode in Fusion) the owner decides. No setting changes that, see [who decides](who-decides.md#topologies-and-what-they-cannot-promise).

## Tests

With two clients in one test: B calls each RPC of A's object and nothing happens; a client calls every announcement of the server and no other client reacts; a hidden object is absent on B, and B's request with its id is refused; joining with an empty, a too long and a wrong payload is refused.
