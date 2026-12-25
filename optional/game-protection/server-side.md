# Keep logic and data on a server

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Code and data that never reach the player's device cannot be read from it. This is the strongest protection for logic, and the most expensive for players and studio. It also decides who is right about scores, items and money; those are two different reasons, keep them apart.

## Decide

**Move it** when the game is online anyway, the answer may take a network round trip, and either cheating on it hurts others or the rule itself is worth hiding.

**Keep it on the device** when the game is offline, when it must react within a frame, or when anybody can work out the rule by playing. A solo game does not get a server for protection alone: the connection becomes a reason for bad reviews, the server costs money for as long as the game is sold, and the game dies with it.

| System | Server fits | What players can still work out |
| :--- | :--- | :--- |
| Purchases, entitlements, inventory, trading, currency | Always, in an online game | Prices and results |
| Loot, rewards, progression | Yes; roll and grant on the server | Chances, from many observations |
| Leaderboards | Check plausibility on the server; full proof needs a replay or server simulation | – |
| Matchmaking, anti-fraud rules | Yes, and never explain a refusal in detail | Rough behavior |
| Economy simulation, dynamic prices, market formulas | Good fit: rare updates, small results | Trends; a patient player approximates the formula |
| Procedural generation | When a level is needed only once and may take a moment. Send the result, not the seed, if the seed plus known rules gives it away | The style of the results |
| NPC and customer decisions, behavior trees | Slow, strategic decisions: yes. Movement and reactions: no | Behavior is visible by nature |
| Quests, events, world state | Conditions and future steps stay on the server; send the current step | What was played is documented by fans |
| Proprietary data sets | Yes, with queries that return little | Everything that can be asked for, one query at a time |
| Physics, camera, input, combat feel | No, except in competitive multiplayer, where the server simulates and the client predicts | – |

**Between the two:** the client predicts and shows at once, the server confirms or corrects. The client then needs a simplified rule. Give it only what the display needs, not the full formula.

## Rules when you do it

1. **Send what the player may know now.** Hidden cards, positions behind walls, the next wave and other players' data must not be in the message. Anything sent and hidden by the interface is public. In Netcode for GameObjects `CheckObjectVisibility` decides which client receives an object; Netcode for Entities sends the relevant ghosts only.
2. **Trust no value from the client.** It sends what the player wants to do, not the new state. The server checks sign-in, right, range, cost and rate for each request, and that the object belongs to this player.
3. **Close the direct way.** Unity Gaming Services allow players to call service endpoints directly by default. Deny direct writes with access control and allow them through Cloud Code only.
4. **No server secrets in the game**: no admin token, publisher key, database address with password. Steam's ownership check needs the publisher key and is therefore a call between servers. The game sends a session ticket, your server checks it.
5. **Keep server code out of the client.** A dedicated server build defines `UNITY_SERVER`. Put server logic into its own assembly with this define constraint, then search the client build for its class names. The optimization setting for dedicated servers removes assets from the *server*; it does not remove server code from the client.
6. **Limit expensive and valuable calls** per account, not only per address. The platform's own limits protect the platform, not your economy.
7. **Log** who asked for what at money and item changes, without storing more personal data than needed.
8. Hosting (GameLift, Agones, PlayFab, Nakama, own machines) does not make a game authoritative. The code does.

## What it costs

| Cost | Question before you start |
| :--- | :--- |
| Delay | Which actions may wait for a round trip, also from another continent? |
| Outage | What can a player still do when the server is away? A grace period or offline mode avoids refunds |
| Running costs | Cost per active player and month, over the years of sale, not only at launch |
| Regions | Where are the players? Several regions multiply cost and work |
| Operation | Who reacts at night? Who updates the server when the client changes? |
| End of service | Prepare a last version that runs without the server, or that players can host. Plan it at the start, since a license or a server-only system may forbid it later |

**Law on the end of service** (state of 2026-12-25): the European Commission answered the citizens' initiative "Stop Destroying Videogames" in June 2026 and, according to the press, proposes no binding law. A California bill that would require an offline version or refunds was pending. Ask a lawyer before you sell a game that needs a server.

**Check:** with a changed client you own, an invented reward, a foreign item and a repeated request are all refused; the client build contains no server class name; captured messages of a test account contain nothing hidden.
**Undo:** hard. Data formats and accounts depend on it. Try it on one system first.

*Evidence: [findings](../../research/game-protection/findings/server-authority.md) V-F01 to V-F17. Netcode statements come from package manuals of versions 2.7 and 1.9.3. The first table and the cost questions are reasoning.*
