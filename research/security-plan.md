# Security and anti-cheat rules: audit and design

Working notes of the security research (2026-12-25). Findings: `findings/SEC*.md`. What the existing files need: [security-integration.md](security-integration.md).

## Audit: what the repository said before

Read at `fed55b9` plus the regrouped C# pages and the save data pages of the two neighbour branches. "Nothing" means no rule in `knowledge/`, `rules/`, `skills/` or `hooks/`.

| Domain of the prompt | What exists | Gap |
| --- | --- | --- |
| 1 Secure architecture | `coding/systems.md`: layers, one-directional dependencies, explicit state machines, commands as direct calls | nothing says who may change state, who checks and where the one place for it is; nothing by kind of project (offline, co-op, competitive, economy) |
| 2 Unity-specific | `ScriptableObject` and `PlayerPrefs` are no save storage; `UNITY_SERVER`; safety checks of native containers run only in the Editor; bundle CRC on consoles and PC | client build contents (keys, debug commands), development builds, that CRC and private fields protect against nothing on purpose |
| 3 Authority and RPCs | `networking/authority-topology.md`: server owns state, validate every request (one line), topology table; `ngo.md`: "validates every RPC argument" | how: sender, permission against object ownership, phase, repeated and late requests, rate, stale objects; the defaults of each library; what is sent to whom |
| 4 Movement, combat | prediction, reconciliation, interpolation | server checks for movement and hits, bounds of lag compensation, genres |
| 5 Inventory, economy | `coding/save-sync.md` (neighbour): trade in one transaction, revision column, request ids, region leases | in-memory inventory and shop code, prices, integers, isolation levels, ledger, outbox, real money |
| 6 Time, rewards, randomness | `save-sync.md`: nothing; `random-picks.md`: weighted picks and speed only | which clock for what, claims, leaderboards, who draws, predictable generators |
| 7 Input, serialization, memory | `coding/bytes-files.md`: enum, length and `bool` checks; `save-formats.md` (neighbour): count checks, no type names from files; `serializers.md`: FlatSharp Greedy | NaN and infinity, products that overflow, nesting, decompression, budgets per message, the untrusted-data settings of MessagePack, MemoryPack and JSON, no half-applied state, use of pooled memory |
| 8 Login, permissions, backend | package list only | everything |
| 9 Mods, user content | one line in `coding/scriptableobjects.md` ("validate every value") | everything |
| 10 Products, detection | nothing | everything |
| 11 Servers, deployment | nothing (server loop pacing only) | everything |
| 12 Cost of checks | range tests instead of `Enum.IsDefined`, bounds checks, `[BurstCompile]` float modes | order of checks, NaN test that survives Burst, rate limiter storage, checks that may never be optimised away |
| 13 Correctness tests | bad-network values and connection matrix | tests for repeated requests, conservation, broken input, permissions |
| 14 Activation | prompt hook sends every Unity request to the search; `.cs` hook names "networking" and "serialization" | search words of these pages; rows in the table; one core rule; review checks |

Contradictions and weak spots found:

1. `networking/latency-prediction.md` says lag compensation needs a deterministic simulation. It needs a history of past positions on the server, not determinism; deterministic simulation is what lockstep and rollback between peers need. Prediction with server correction works without it too, only with more corrections.
2. `networking/ngo.md` recommends `[Rpc(SendTo.Server)]` without saying who may call it. To be checked against the package source (SEC2).
3. `coding/save-sync.md` holds the server rules for trades because no other page did. They stay there for saves; the full rules get their own page and both link to each other.
4. `coding/bytes-files.md` gives good single checks, but the example copies a whole packet into structs without a limit for the count.

## Neighbours

- Save files (format, checksum, versions, sync): `systems-research`. Here only: what a server may take from a save.
- Copying, repackaging, reverse engineering, obfuscation: `protection-research`, optional and off. Here nothing about it and no link to it.

## Design

Pages follow what someone writes. No `security/` or `anti-cheat/` category: nobody who writes an inventory opens one. All pages stand in `knowledge/coding/`; the first sentence of each names the features in everyday words, because that is what search and the table match.

| Someone writes | Entry page | Detail pages, opened by the entry page's "Open only if" |
| --- | --- | --- |
| a multiplayer feature: RPC, command, pickup, door, chat, ability, card hand, fog of war | `player-requests.md` | `netcode-permissions.md` (what NGO, Netcode for Entities, Mirror, FishNet, Fusion check and what not), `movement-hits.md` (server checks for movement, shots, lag compensation) |
| inventory, items, shop, currency, crafting, loot, trade, auction | `items-currency.md` | `transactions.md` (database: isolation, repeated requests, ledger, outbox), `purchases.md` (real money) |
| daily reward, cooldown, offline progress, quest, achievement, leaderboard, season, loot roll, card dealing | `rewards-time.md` | |
| reader for packets, files, downloads; parser; remote config; anything that comes from outside | `outside-data.md` | |
| mods, Workshop, user levels, uploaded images | `mods.md` | |
| login, accounts, sessions, guild rights, admin and debug commands, web API, calls to a backend | `accounts-api.md` | `server-hosting.md` (containers, secrets, admin ports, logs, backups, build pipeline) |
| the architecture of a multiplayer game or an online economy: who owns what | `who-decides.md` | |
| on demand: anti-cheat product, detection, bans, incident | `cheat-detection.md` | |

12 pages for 14 domains. Left out as pages of their own, with the place of their rules: secure architecture (`who-decides.md`), testing (section "Tests" on the page whose code is tested, plus one template), performance (next to each check), secrets and logging (`accounts-api.md`, `server-hosting.md`), genres (one table in `who-decides.md`), save files (neighbour).

**The common page** `who-decides.md` holds what is true everywhere: for each piece of state who owns it, who may ask, who checks, who commits, who sees the result, who can undo it; the kinds of project; topologies with what they cannot guarantee.

**Kinds of project.** Every rule that is not always right names its kind, always with these words:

| Kind | What applies |
| --- | --- |
| offline single player | outside data is checked so that the game does not crash or lose a save; no rule against the player changing their own game |
| trusted co-op (friends, host is a player) | the host checks requests so that bugs and late messages cannot break the session; no promises against the host |
| competitive multiplayer | a server that no player controls decides results; hidden information is not sent |
| persistent economy (items or progress shared between players) | the above, plus transactions, request ids and a ledger |
| real money, public backend | the above, plus receipts checked by the server, login, permissions, rate limits, audit |

Nothing here may add an online requirement, a commercial anti-cheat, kernel parts, telemetry or limits for players: the pages offer them as a question to the project's owner.

**Entry rules** (their breach fails silently, so they stand on entry pages): sender from the connection; permission for the action, not ownership of the object; comparisons that let NaN through; count checked before allocation; check and change in one step without an `await` between; a repeated request; reward time from the client clock; hidden data sent and only not shown; a check that only runs in the Editor.

**Activation.** Table rows, a short sentence in the core rules, search words in the first paragraphs. No new hook: the prompt hook already sends every Unity request to the search, for Codex the same sentence stands in the skill. The test script `scripts/check-security-activation.cjs` runs the prompt lists of the task against the search and the hooks.

**Order of the work:** player requests, items, transactions, outside data, rewards; then movement, mods, accounts; then products, hosting; then measurements, tests, activation, independent check.
