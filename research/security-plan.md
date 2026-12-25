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
