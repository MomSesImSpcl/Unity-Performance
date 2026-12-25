# SEC2: What the netcode libraries check for you

- URL: per finding; packages from the Unity registry, GitHub clones
- Retrieved: 2026-12-25; version/revision: Netcode for GameObjects (NGO) 3.3.1, Unity Netcode 7.3.0, Mirror ff17fbd (2026-11-18), FishNet 0b89e8b (2026-12-17)
- License: Unity Companion License (NGO, Netcode), MIT (Mirror), FishNet licence of the repository; described in own words
- Status: done for NGO, Netcode, Mirror, FishNet permission code; Photon Fusion from its documentation only (SEC8-F04)

Method: package source read, nothing run. Evidence E1 means documentation, "source" means the shipped C# source of the named version. The attributes and settings named on the pages compile in Unity 6000.7.1f1 against the packages that ship with it (NGO 3.2.1, Netcode 7.2.0); their behaviour in a running session was not tested.

## Findings

### SEC2-F01: NGO: `[Rpc(SendTo.Server)]` can be called by every connected client, on objects it does not own
- Claim: `RpcAttribute.InvokePermission` defaults to `RpcInvokePermission.Everyone`. The receiving side compares sender and permission before the method runs: `Owner` compares with the object's `OwnerClientId`, `Server` with the server's id; a message without permission is logged and dropped. The legacy `[ServerRpc]` defaulted to `Owner`, so a one-to-one move from `[ServerRpc]` to `[Rpc(SendTo.Server)]` removes the check without a warning.
- Conditions: `InvokePermission` exists since NGO 2.7.0; 3.x makes `RequireOwnership` a compile error. In 2.0.0, 2.3.2 and 2.6.0 `RequireOwnership` of `[Rpc]` is false by default, and even when set it is compared only in the sending code (`__beginSendRpc`); the generated receiver checks it for `[ServerRpc]` only, and the proxy message has no check. A changed client can therefore skip it.
- Evidence: source (3.3.1: `RpcAttributes.cs:91`, `RpcMessages.cs:67`, `NetworkBehaviourILPP.cs:1544`; 2.7.0: CHANGELOG #3731, `RpcMessages.cs:78`, `ProxyMessage.cs:51`; 2.0.0 to 2.6.0: `NetworkBehaviour.cs:311-331`, `NetworkBehaviourILPP.cs:2886-2889`)
- Overlaps: `knowledge/networking/ngo.md` recommends the attribute without the permission

### SEC2-F02: NGO: a server-to-clients RPC without `InvokePermission = Server` can be sent by any client to all others
- Claim: a client may send an RPC to other clients; the server receives a proxy message, checks only the permission, stamps the sender id and forwards it to the targets that observe the object. With the default `Everyone`, a method meant as an announcement of the server (`SendTo.ClientsAndHost`, `SendTo.NotServer`) runs on other clients when one client sends it.
- Conditions: client-server topology; the forwarded message carries the real sender id, so receivers could check it.
- Evidence: source (`ProxyMessage.cs:30-95`)

### SEC2-F03: NGO: the sender id is taken from the connection
- Claim: `RpcParams.Receive.SenderClientId` is filled from the network context of the connection, not from the payload. A client id passed as a parameter is only a number the client chose.
- Evidence: source (`RpcMessages.cs`, `ServerRpcMessage.Handle`)

### SEC2-F04: NGO: write permission of a `NetworkVariable` is checked on the server, read permission defaults to everyone
- Claim: the server drops a delta from a client that has no write permission. The defaults are `NetworkVariableReadPermission.Everyone` and server write; `Owner` read permission keeps the value from other clients.
- Evidence: source (`NetworkVariableDeltaMessage.cs:147, 270`, `NetworkVariablePermission.cs`)

### SEC2-F05: NGO: visibility decides what a client gets, and everything is visible by default
- Claim: `SpawnWithObservers` is true and `CheckObjectVisibility` null by default, so every client gets every object. `CheckObjectVisibility` or `NetworkHide` keep the object, its variables and its RPCs from a client; hiding despawns it there. A hidden object is still handled by the server when the client sends an RPC for its id: the receive path looks the object up in the spawned list and does not ask whether the sender observes it.
- Evidence: source (`NetworkObject.cs:1578-1604, 2467-2490`, `RpcMessages.cs:40-70`)

### SEC2-F06: NGO: connection approval is optional; its payload is what the client says
- Claim: without `NetworkConfig.ConnectionApproval` and a callback every client that speaks the protocol joins. The callback gets the raw payload and the client id; a ticket in it has to be verified by the game.
- Evidence: source (`NetworkConnectionManager.cs:857`, `NetworkManager.cs:1390-1403`)

### SEC2-F07: Netcode (Entities): RPCs are for everybody, commands only for the owner
- Claim: a received RPC is an entity with `ReceiveRpcCommandRequest.SourceConnection`; no ownership or permission is checked, the system that consumes it has to. `ICommandData`/`IInputComponentData` for a ghost is accepted only when the ghost's `GhostOwner.NetworkId` is the sender's and `AutoCommandTarget` is enabled; else it is dropped with a log line. The values inside a command are not checked.
- Evidence: source (`CommandReceiveSystem.cs:352-384`, `RpcCommandRequest.cs`)

### SEC2-F08: Netcode (Entities): the lag compensation delay comes from the client
- Claim: `CommandDataInterpolationDelay.Delay` is the interpolation delay the client reported in its acknowledgement. The history holds at most 32 ticks (about 530 ms at 60 Hz); the documentation advises to keep 250 to 500 ms.
- Use: cap the delay with the game's own limit before the history lookup.
- Evidence: source (`CommandReceiveSystem.cs:169`, `NetworkSnapshotAck.cs:192`), E1 (`server-rewind.md`)

### SEC2-F09: Netcode (Entities): relevancy is off by default, approval is off by default
- Claim: `GhostRelevancyMode.Disabled` sends every ghost to every connection (importance only orders them). `SetIsRelevant` sends only listed ghosts. `NetworkStreamDriver.RequireConnectionApproval` makes a client send `IApprovalRpcCommand` first; the `NetworkId` is assigned only after approval, with a timeout of 5 s by default.
- Evidence: source (`GhostRelevancy.cs:10-34, 102`), E1 (`network-connection.md:139-176`)

### SEC2-F10: Mirror and FishNet check ownership by default, both can be switched off per method
- Claim: Mirror `[Command]` has `requiresAuthority = true` and drops a command from a connection that does not own the object; FishNet `[ServerRpc]` has `RequireOwnership = true`. With `requiresAuthority = false` or `RequireOwnership = false` every client may call it. The real sender is then the optional last parameter (`NetworkConnectionToClient sender = null` in Mirror, `NetworkConnection conn = null` in FishNet), filled by the library.
- Evidence: source (`Attributes.cs:28`, `NetworkServer.cs:396`, FishNet `Attributes.cs:50, 133`)

### SEC2-F11: NGO: object ids are used again after 120 s
- Claim: `NetworkConfig.RecycleNetworkIds` is true and `NetworkIdRecycleDelay` 120 s by default. A late or stored request can name an id that now belongs to another object; the check of kind, owner and distance on arrival covers it.
- Evidence: source (`NetworkConfig.cs:136, 142`)

### SEC2-F12: Private values: one setting per library
- Claim: Netcode `GhostComponentAttribute.OwnerSendType` is `SendToOwnerType.All` by default; Mirror `NetworkBehaviour.syncMode` is `SyncMode.Observers`; FishNet SyncTypes know `ReadPermission.OwnerOnly`.
- Evidence: source (`GhostComponentAttribute.cs:30`, Mirror `NetworkBehaviour.cs:15, 42`, FishNet `NetworkBehaviour.SyncTypes.cs:276`)

### SEC2-F13: Position authority: Mirror and FishNet give it to the owning client by default
- Claim: Mirror `NetworkTransformBase.Reset()` sets `SyncDirection.ClientToServer`; FishNet `NetworkTransform` and `NetworkAnimator` have `_clientAuthoritative = true`. NGO's `NetworkTransform` is server-authoritative.
- Evidence: source (`NetworkTransformBase.cs:446-450`, FishNet `NetworkTransform.cs:415`, `NetworkAnimator.cs:324`)

### SEC2-F14: Limits of the settings
- Claim: NGO: with distributed authority `RpcInvokePermission.Server` throws for a client that is not the server, and connection approval is not supported. Netcode for Entities: `OwnerSendType` is ignored without a `GhostOwner` on the ghost; the package sets `Application.targetFrameRate` in server builds itself.
- Evidence: source (NGO 3.3.1 `NetworkBehaviour.cs:401`, `ConnectionApprovedMessage.cs:284`; Netcode 7.3.0 `GhostCollectionSystem.cs:1014-1021`, `NetcodeTimeTracker.cs:198`)

## Excluded
- Transport encryption settings: see SEC6.
