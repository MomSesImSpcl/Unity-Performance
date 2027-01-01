# Requests from players: RPCs, commands, pickups, doors, abilities, chat, trades

Read this whole page before you write the code. It applies to every multiplayer feature where one player asks for something and others see the result: an RPC, command or network message, picking up or dropping an item, opening a door or chest, using an ability, buying in a shop, joining a team, chat, votes, a hand of cards, fog of war. Server, host or serverless function: "server" below is whoever decides.

**Kind of project.** In co-op among friends the same checks keep late messages, double clicks and bugs from breaking the session; they promise nothing against the host, and a character may be moved by the client that owns it. In competitive games and shared economies the server must be one that no player controls ([who decides](who-decides.md)). Single player needs none of this.

## The method that receives a request

The client sends what the player wants to do, never the result: "pick up this item", not "I now have 5 potions"; "fire in this direction", not "I hit player 7 for 80".

```csharp
// On the item, which the server owns, so every player may ask. InvokePermission: NGO 2.7 and later.
[Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
public void PickUpRpc(RpcParams rpc = default)
{
    if (!players.TryGet(rpc.Receive.SenderClientId, out Player player)) return; // who: from the connection
    if (!player.PickUpLimit.Allow(Time.unscaledTimeAsDouble, perSecond: 5, burst: 10)) return;
    if (taken || !player.CanAct) return;                                        // state on the server, now
    if (!((player.Position - transform.position).sqrMagnitude <= Reach * Reach)) return; // this form rejects NaN too
    taken = true;                                                               // before anything can call back in here
    if (!player.Inventory.TryAdd(itemId, 1)) { taken = false; return; }         // last check and change in one step
    NetworkObject.Despawn();                                                    // an item placed in the scene: Despawn(false)
}
```

Check in this order, cheapest first, and change the state only after the last check:

1. **Who**: the sender comes from the connection (`SenderClientId`, `SourceConnection`, the `conn` parameter that the library fills). A player id in the message is only a number the client chose.
2. **How often**: a [limit](#limits-per-player) per player and kind of request.
3. **Does the target still exist, and is it the one meant**: a late message can name an object that is gone, and libraries use ids again.
4. **May this player do this, now**: alive, not stunned, their turn, right phase of the match, member of the guild today. An answer kept from an earlier check ends when role, team or owner changes. Owning the network object is not the same: the owner of a character may move it, not heal it.
5. **Values**: index and enum in range, counts at least 1 with an upper limit, floats finite, text length ([data from outside](outside-data.md)).
6. **World**: distance, line of sight, cooldown, ammunition, cost, all from the server's own state.

What fails silently if you leave it out:

- **`[Rpc(SendTo.Server)]` in Netcode for GameObjects lets every client call the method on every object.** The old `[ServerRpc]` allowed only the owner. State it (NGO 2.7 and later): `InvokePermission = RpcInvokePermission.Owner` for actions of the own character, `Everyone` plus the checks above for shared objects. Before 2.7 the server checks nothing for `[Rpc]`: compare `SenderClientId` with `OwnerClientId` in the method.
- **A message from the server to clients needs `InvokePermission = RpcInvokePermission.Server`.** Without it any client can send "match won" to all others through the server. Defaults of the other libraries: [netcode permissions](netcode-permissions.md).
- **An `await` between check and change**: two requests both pass the check. Check again after the `await`, or reserve first (`taken = true`) and undo on failure.
- **A rule that only the UI enforces** (greyed-out button, client cooldown) does not exist for the server. The client may check the same rule first for a quick answer; put it into one method that both call.
- **One rule in one place**: the RPC, the chat command, the quest reward and the test all go through the same `TryX` method of the class that owns the state. A check inside the RPC body is missing on the next path.

## The same request twice, late, or out of order

Reliable delivery means that a message arrives once per connection. It does not cover a double click, a client that repeats after a timeout, or a reconnect.

- **State answers most of it**: `taken`, "door is open", "already voted". Prefer requests that name the wanted state (`SetOpen(true)`) to toggles.
- **Where a repeat would give or cost something again** (buy, craft, open a pack, claim): the client creates an id per click and sends it with every repeat; the server keeps the ids it has carried out with parameters and result. A repeat gets the stored result, the same id with other parameters is refused. In memory for a match, in the same database transaction for lasting items ([transactions](transactions.md#the-same-request-again)).
- **Where a repeat must do nothing and the match keeps the state** (ability, purchase within a round, vote): the client counts its requests of one kind and sends the number, a repeat keeps its number. [`templates/RequestGuard.cs`](../../templates/RequestGuard.cs) lets each number through once, refuses those 64 or more behind the newest, and holds the limit per player as well. It remembers no result: answer a repeat with the current state. A new connection gets a new guard.
- **Sequence numbers** for inputs and for state where only the newest counts: ignore everything not newer, compared as `(int)(a - b) > 0` for `uint` and `(short)(a - b) > 0` for `ushort`, so that wrap-around works.
- **Reconnect**: the account keeps its state, the connection does not. End the old connection of the account before the new one gets rights, look the player up by connection for every request, and store no permission in the client's message.
- **Disconnect in the middle** of a trade or craft: the server finishes or undoes it by itself.

## Send each client only what it may know

Everything that reaches a client can be read there, whether the UI shows it or not: other hands, the order of the deck, loot in closed chests, enemies in the fog, the next wave, other players' inventories, a spectator's full view.

- **Decide on the server and send only the visible part**: the own hand to its owner, for the others the number of cards. A drawn card is sent when it is drawn, not the shuffled deck.
- **Netcode for GameObjects**: every object goes to every client by default. `NetworkVariableReadPermission.Owner` for what only the owner may know, `CheckObjectVisibility` or `NetworkHide` for objects. **Netcode for Entities**: `GhostRelevancyMode.SetIsRelevant`; the default sends all ghosts.
- **Side channels**: sounds, effects, damage numbers and object names of a hidden enemy give the position away too. Send them only to those who see or hear it.
- **Enemies behind walls and fog of war** in games with movement in real time: [what the client gets to see](movement-hits.md#what-the-client-gets-to-see).
- **Hiding is worth it only against players who would look**: in friendly co-op send everything and save the work.
- Replays and spectators of a running match: delayed, or with the view of one team.

## Limits per player

One small struct per player and kind of request: no allocation, no timer, no dictionary per message. **Keep it in a plain field or an array element.** In a property, a `readonly` field or a `List<T>` the call changes a copy, compiles, and limits nothing. Requests with a number use `RequestGuard` instead, whose file already contains this struct.

```csharp
public struct RateLimit
{
    float tokens;
    double last;

    // Make a new one when a player joins or takes over a slot. now: running time of the server, never the wall clock.
    public RateLimit(double now, float burst) { last = now; tokens = burst; }

    // burst: how many may arrive at once after a network hiccup; at least 1, or nothing ever passes.
    public bool Allow(double now, float perSecond, float burst)
    {
        tokens = Math.Min(burst, tokens + (float)(now - last) * perSecond);
        last = now;
        if (tokens < 1f) return false;
        tokens -= 1f;
        return true;
    }
}
```

- Pick the rate from what a fast human or the game's cooldown can do, with a burst of one or two seconds, but at least 1: after a lag spike honest clients deliver everything at once.
- **Inside a match limit by player, not by IP address**: a household or a dormitory shares one.
- **Buying, chatting and opening windows need a limit too**, and no answer to requests that make no sense now (shop closed). Each answer is work and traffic that a client can order for free.
- Limits also for what costs the server much: path queries, spawns, text filters, database calls. Queues between network and simulation have a fixed size and drop the oldest input.
- **Many requests per tick**: check what is independent (values, range, cooldown) in one pass over arrays, in a job if there are very many, and change the state on one thread in the order of arrival. That step checks again what an earlier request of the same tick can have changed: balance, `taken`, free slot.

## A request that is refused

- Leave the state as it was and send the true state back if the client has already shown something else.
- **A refused request is no proof of cheating**: latency, lost packets and bugs cause most of them. Count them per player and kind; only the rate over time says something ([detection](cheat-detection.md)).
- No log line with a built string per refused message: a client could fill the disk and cost more than the request. Count, and log the sum.

## Tests

Call the `TryX` method without a network: the same request twice, two players in the same frame, wrong phase, dead player, target gone, foreign object, `NaN`, negative and huge counts, and after each refused call the state is equal to the one before. One test per hidden value: what a second client receives does not contain it. Copyable base: [`templates/RequestTests.cs`](../../templates/RequestTests.cs).

## Open only if

- you set up RPC attributes or ownership in Netcode for GameObjects, Netcode for Entities, Mirror or FishNet: [netcode permissions](netcode-permissions.md)
- the request moves a character, fires a weapon or hits something: [movement and hits](movement-hits.md)
- it changes items or currency: [items and currency](items-currency.md)
- it is about rewards, cooldowns over days, scores or random results: [rewards and time](rewards-time.md)
- the topology or the owner of the state is still open: [who decides](who-decides.md)
