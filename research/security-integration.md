# Security pages: what has to change in existing files

Written against the regrouped docs (last checked with commit `00323ec`). Each "Old" text stands exactly once in its file; replace it by "New". Text in blocks is literal.

New pages, all in `knowledge/coding/`: entry pages `player-requests`, `items-currency`, `rewards-time`, `outside-data`, `mods`, `accounts-api`, `who-decides`; detail pages `netcode-permissions`, `movement-hits`, `transactions`, `purchases`, `server-hosting`; on demand `cheat-detection`. Also new: `numbers/security.md`, `templates/RequestTests.cs`, `scripts/check-security-activation.cjs`, `research/findings/SEC1.md` to `SEC9.md`.

**No hook changes.** The session-start hook puts the table into the context, the prompt hook sends every Unity request to the search, and the review hook points to the table. All three pick up the new pages through the rows below. No new category, no new skill.

## Needed so that the pages are found

### 1. `knowledge/coding/INDEX.md`: rows for what is written often

Old:

```text
| network messages, save files, binary or large text files, config tables, a serializer (`JsonUtility`, System.Text.Json, MemoryPack, protobuf) | [bytes-files](bytes-files.md) |
```

New:

```text
| anything a player triggers in multiplayer: RPC, command, network message handler, pick up, use, shoot, move, chat | [player-requests](player-requests.md) |
| items or currency that are gained, spent, moved or traded: inventory, shop, crafting, trading, dropping, mail | [items-currency](items-currency.md) |
| rewards, waiting times and chance: daily login, cooldowns over sessions, offline earnings, quests, leaderboard, season, loot, dealing cards | [rewards-time](rewards-time.md) |
| network messages, save files, binary or large text files, config tables, a serializer (`JsonUtility`, System.Text.Json, MemoryPack, protobuf) | [bytes-files](bytes-files.md); if somebody else wrote the data or can change it (other players, shared files, downloads, a web API) also [outside-data](outside-data.md) |
```

### 2. `knowledge/coding/INDEX.md`: rows for tasks about it

Old:

```text
| no new code: a review of existing code or a pull request, or a clean-up | [review](review.md) |
```

New:

```text
| mods, Steam Workshop, custom levels, images or archives from players, uploads | [mods](mods.md) |
| login, accounts, tokens, a web API or cloud function, admin commands, debug menu or developer console | [accounts-api](accounts-api.md) |
| the plan of a multiplayer game, online economy or persistent world: who owns which state, server, host or client | [who-decides](who-decides.md) |
| no new code: a review of existing code or a pull request, or a clean-up | [review](review.md) |
```

### 3. `knowledge/coding/INDEX.md`: detail pages

Old:

```text
- a helper, extension method or shared utility: [reuse](reuse.md)
```

New:

```text
- a helper, extension method or shared utility: [reuse](reuse.md)
- who may call an RPC, who sees an object, connection approval in Netcode for GameObjects, Netcode for Entities, Mirror, FishNet, Fusion: [netcode-permissions](netcode-permissions.md)
- movement, shots, hits and abilities over the network, lag compensation, enemies behind walls: [movement-hits](movement-hits.md)
- items or currency in a database, shared between servers or players: transactions, repeated requests, ledger: [transactions](transactions.md)
- purchases with real money, receipts, refunds: [purchases](purchases.md)
- running dedicated servers: containers, secrets, deployment: [server-hosting](server-hosting.md)
- cheat detection, anti-cheat products, bans; only when asked for: [cheat-detection](cheat-detection.md)
```

### 4. `knowledge/INDEX.md`

Old:

```text
files, physics, UI, Burst, jobs, SIMD, ECS, IL2CPP, libraries, code review
```

New:

```text
files, physics, UI, Burst, jobs, SIMD, ECS, IL2CPP, libraries, code review, requests from players, items and rewards, mods, accounts
```

### 5. `knowledge/networking/INDEX.md`

Old:

```text
Zero-GC send/receive: [serialization and network packets](../coding/bytes-files.md).
```

New:

```text
Zero-GC send/receive: [serialization and network packets](../coding/bytes-files.md). What the server checks in an RPC: [requests from players](../coding/player-requests.md). Who owns which state: [who decides](../coding/who-decides.md).
```

### 6. `rules/unity-csharp-core.md`: one core rule

It is the only rule that has to be known without opening a page: leaving out a check, or removing one for speed, shows no error.

Old:

```text
- [HARD RULE] No silent errors;
```

New:

```text
- [HARD RULE] Data from outside the build (network messages, files others can change, downloads, mods) is checked before use: lengths and counts before allocating, indexes and enums in range, floats finite ([outside data](../knowledge/coding/outside-data.md)). In multiplayer the client asks and the server or host decides, except where the project accepts owner authority (co-op among friends); the sender comes from the connection, not from the message ([requests](../knowledge/coding/player-requests.md)). Never remove such a check for speed. Offline games need no server and no checks against their own player.
- [HARD RULE] No silent errors;
```

### 7. `skills/code-standards/SKILL.md`: for Codex, which does not run the hooks

Old:

```text
as well as the hot path. Open a detail page
```

New:

```text
as well as the hot path, and the pages on requests, items, rewards and outside data when players, servers or foreign files are involved, also if the user does not mention security. Open a detail page
```

## Corrections in existing pages

### 8. `knowledge/networking/ngo.md`: the recommended RPC form drops the owner check (SEC2-F01, F02)

Old:

```text
`[Rpc(SendTo.Server)]` for client-to-server requests; the method name must end in `Rpc` (e.g. `UseItemRpc`).
```

New:

```text
`[Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]` for client-to-server requests about the caller's own object. **Always state `InvokePermission`**: the default of `[Rpc]` lets every client call the method on every object, unlike the old `[ServerRpc]`; messages of the server to clients need `RpcInvokePermission.Server`. It exists since NGO 2.7; before that compare the sender with `OwnerClientId` in the method ([permissions](../coding/netcode-permissions.md)). The method name must end in `Rpc` (e.g. `UseItemRpc`).
```

### 9. `knowledge/networking/latency-prediction.md`: lag compensation needs no determinism (SEC2-F08, SEC8-F05)

Old:

```text
- **[HARD RULE] True rollback, re-simulation and lag compensation need a deterministic simulation**: the same inputs
```

New:

```text
- **Lag compensation needs a history of positions on the server, not determinism**: [hits](../coding/movement-hits.md#hits).
- **[HARD RULE] True rollback and re-simulation need a deterministic simulation**: the same inputs
```

### 10. `knowledge/networking/authority-topology.md`: link to the how

Old:

```text
Example: the server picks the spawn point from a fixed set; the client never chooses it.
```

New:

```text
Example: the server picks the spawn point from a fixed set; the client never chooses it. The checks and their order: [requests from players](../coding/player-requests.md); movement and hits: [movement and hits](../coding/movement-hits.md).
```

### 11. `knowledge/coding/bytes-files.md`: MemoryPack is for trusted data (SEC3-F01, F02)

The authors of MemoryPack state it since version 1.22.0.

Old:

```text
- **Binary data elsewhere** (save files, config, rare messages): MemoryPack, the fastest library both ways on Mono, IL2CPP and CoreCLR.
```

New:

```text
- **Binary data elsewhere** (own save files, config, rare messages from your own server): MemoryPack, the fastest library both ways on Mono, IL2CPP and CoreCLR. **Only for data you trust**, as its authors state: for messages from other players and files that players exchange, use a hand-written reader with checks or MessagePack for C# v4 ([data from outside](outside-data.md#serializers)).
```

### 12. `knowledge/coding/bytes-files.md`: the example casts a packet of any length

Old:

```text
// packetBytes.Length is a whole number of Quotes first.
```

New:

```text
// packetBytes.Length is a whole number of Quotes first, and not more of them than your own limit.
```

### 13. `knowledge/coding/bytes-files.md`: link from the checks

Old:

```text
- **Validate on the byte**: range-check
```

New:

```text
- **Validate on the byte** (all checks for foreign data, with a reader that cannot run past the end: [data from outside](outside-data.md)): range-check
```

### 14. `knowledge/coding/data-libraries.md`

Old:

```text
- **Later versions**: version tolerance rules must be designed per the docs (adding/removing fields).
```

New:

```text
- **Trusted data only**, as its authors state: not for messages from other players or files that players exchange ([serializers for foreign data](outside-data.md#serializers)).
- **Later versions**: version tolerance rules must be designed per the docs (adding/removing fields).
```

### 15. `knowledge/coding/libraries.md`: two places

Old:

```text
- **Binary** (saves, networking, config tables): **MemoryPack** on every backend; on the hottest paths a hand-written reader and writer (1.2-1.8x faster on IL2CPP Master).
```

New:

```text
- **Binary** (own saves, config tables, messages from your own server): **MemoryPack** on every backend; on the hottest paths, and for messages from other players, a hand-written reader and writer (1.2-1.8x faster on IL2CPP Master). For foreign data that is not hot also MessagePack for C# v4 ([why](outside-data.md#serializers)).
```

Old:

```text
MemoryPack (frame command and snapshot serialization)
```

New:

```text
MemoryPack (own snapshots; commands of other players through a hand-written reader)
```

### 16. `knowledge/coding/struct-layout.md`

Old:

```text
(a hand-rolled Span reader-writer on hot paths, else MemoryPack; protobuf only for interop)
```

New:

```text
(a hand-rolled Span reader-writer on hot paths and for messages from other players, else MemoryPack; protobuf only for interop)
```

### 17. `knowledge/coding/random-picks.md`

Old:

```text
For code that picks one of several entries by weight.
```

New:

```text
For code that picks one of several entries by weight. Where the result has value for other players (loot, card draws, paid packs) the server rolls, with another generator: [random results](rewards-time.md#random-results).
```

### 18. `knowledge/coding/review.md`: a part of the review

Old:

```text
## uGUI screens
```

New:

```text
## Requests from players and data from outside

Only when the change touches network messages, items, rewards, foreign files, mods, accounts or a web API. The rules behind them: [requests](player-requests.md), [items](items-currency.md), [rewards](rewards-time.md), [data from outside](outside-data.md), [accounts](accounts-api.md).

1. Does the sender come from the connection, and does every RPC state who may call it?
2. Is each value checked before it is used (count before allocation, index, enum, NaN)? Did the change remove or move a check?
3. Is there an `await`, an event or a second method between the check and the change?
4. What happens when the same request arrives twice, or at the same time?
5. Does a client get something it may not know (hidden enemies, hands, seeds, others' data)?
6. Is price, reward, damage or time taken from the message?
7. Is a secret, a test account or a debug command in the build?

A refactoring or optimization of such code keeps every check; the tests with damaged and repeated input run before and after it.

## uGUI screens
```

### 19. `knowledge/coding/save-sync.md` (from the branch with the save pages)

Old:

```text
- Never load a client's local save into server state.
```

New:

```text
- Never load a client's local save into server state.
- Isolation levels, repeated requests, changes outside the database, ledger: [transactions](transactions.md).
```

## With the change

- `evals/content-preservation.json`: no change. The validator, run on a merged copy (regrouped docs, save pages, these pages, all edits above), reports nothing for them.
- `research/sources.md`: this branch adds a section "Security" at the end. Other branches add at the same place: keep all of them.
- `README.md`, section "Development": `node scripts/check-security-activation.cjs` next to the validator. It needs the knowledge-index plugin, so it is not for CI as it is.
- `plugin.config.json` and the manifests: version, by whoever merges.
- `MIGRATION.md`: nothing, no page moved.
- `knowledge/coding/enum-text.md` says that `Enum.IsDefined` costs hundreds of ns. In CoreCLR players it was 15 ns, with garbage as well (SEC9-F03). The rule stays, the figure is worth a condition.
- The optional game protection module covers copying and repackaging and stays out of these pages. The pages do not link to it.

## Not measured, ready to run

None of these decides a rule today; the pages name no figures for them.

| Question | Set-up | What would change |
| --- | --- | --- |
| Checks of many requests in a Burst job against a loop on the main thread | 64, 512 and 4,096 movement or fire requests per tick, positions and cooldowns in `NativeArray`s, commit on one thread; IL2CPP and CoreCLR | a number of requests from which a job is worth it, on `player-requests` |
| Visibility: rays, rays with a grid first, table between level cells | 10, 64 and 128 players, 1 and 10 levels of detail in walls, time per tick and memory of the table | which one to start with, on `movement-hits` |
| `GhostRelevancyMode.SetIsRelevant` and `NetworkObject.NetworkHide` with many objects | 1,000 and 10,000 objects, 32 connections, share that changes per tick | an upper limit per tick, on `netcode-permissions` |
| MessagePack for C# v4 with its default limits against the reader on `outside-data` | same message of 64 entities, valid and damaged, both backends | the row "messages from players" in the table of serializers |
| Serializable transactions against conditional `UPDATE`s | PostgreSQL, 1, 16 and 64 clients on the same and on different rows | nothing in the rule, only the advice for busy rows on `transactions` |

## Decisions and proposals

1. **Core rule (edit 6)**: decided by the owner, it goes in.
2. **Parts of the prompt left short on purpose.** An agent that writes Unity code needs their result, not their method:
   - Choosing a database product: the rules on `transactions` (check inside the `UPDATE`, unique request id, isolation) hold for every SQL database.
   - Threat-modelling methods such as STRIDE: `who-decides` asks the same questions per value (who decides, who may see it).
   - Data protection law: differs per country and changes; an agent must not give legal advice. `accounts-api` keeps what is always right: collect little, set an end date, deletion and export.
   - Comparison of anti-cheat products: out of date quickly and mostly vendor claims. `cheat-detection` holds the questions to ask.
3. **Anti-cheat product in a build (proposal)**: Easy Anti-Cheat only, in an empty test project (SEC8-F10). To find out: does it start with IL2CPP and with CoreCLR in Unity 6000.7, start time and frame time with and without it, behaviour when the service is down, clean removal. Needs an Epic developer account, which only the owner can create.
4. **Test with agents (proposal)**: together with the test of the regrouped pages, scored separately. Six multiplayer requests that do not mention security (pickup, shop, shooting, daily reward, loading a mod, chat) and two offline ones that must stay free of server rules. Pass: the page was opened, and the finished code refuses the hostile cases of `templates/RequestTests.cs`.
