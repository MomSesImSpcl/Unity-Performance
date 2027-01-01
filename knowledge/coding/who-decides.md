# Who decides: planning a multiplayer game, an online economy or a persistent world

Read this page when you plan where state lives and who may change it: a new multiplayer game or mode, co-op, a shared or persistent world, an online shop or ranking, host migration, "client or server authoritative", dedicated server or player as host. The code for single requests: [requests from players](player-requests.md).

## What kind of project it is

Find out from the project (netcode package, backend, store) or ask once. The rules of the other pages name these kinds:

| Kind | Who decides | What to build |
| --- | --- | --- |
| offline single player | the player's machine | robust saves and files, no checks against the player, no server |
| co-op among friends | the host's machine | host checks requests, against bugs and late messages; joining by invitation |
| competitive multiplayer | a server no player controls | server simulates and decides, hidden information stays there |
| shared, lasting economy | backend with a database | transactions, request ids, ledger |
| real money, public web API | backend | the above, receipts checked with the store, login, permissions, limits, audit |

A game can be two kinds at once: an offline campaign next to a ranked mode. Keep their progress apart; what was earned offline has no value in the ranked mode.

**Not your decision**: an online requirement, a paid anti-cheat product, kernel drivers, collecting data about players, bans or limits for players. Offer them with a reason and wait for the owner of the project.

## Seven questions per piece of state

Answer them before writing the class (one line each in the design or in the class comment):

| Question | Example: gold | Example: position |
| --- | --- | --- |
| Who owns it? | backend | game server |
| Who may see it? | only that player | who can see the character |
| Who may ask for a change? | the player, quests, admins | the player (input), abilities |
| Who checks? | `Wallet.TrySpend` | movement on the server |
| Who makes the change final? | database transaction | server tick |
| Who is told? | the player | clients in range |
| Who can undo it, and how? | support, by a ledger entry | server correction |

- **One owner and one method for the change**, with a private setter. If the check stands in the caller, the next caller forgets it.
- **Forbidden unless allowed**: an unknown role, phase or message does nothing.
- **States as an explicit machine** (lobby, running, finished): each request names the states in which it is valid.

## Server, host or client authoritative: topologies and what they cannot promise

| Who runs the simulation | Fits | What nobody can promise |
| --- | --- | --- |
| dedicated server | competitive games, shared economies | that clients play without help (aim assistance, bots), or do not read what was sent to them |
| dedicated server on the machine of a player or a rented one | communities, private worlds, mods | anything against its host, who can change the program, its data and its clock |
| player as host | co-op, private matches | anything against the host, who sees and decides everything and can end the match |
| distributed authority (each client owns part) | casual co-op with many objects | that an owner reports the truth about its objects |
| deterministic lockstep or rollback between peers | fighting, strategy | hidden information: every peer has the whole state. Changed results show up as different checksums |
| serverless function (Cloud Code) | turn-based, idle, shops, rewards | anything about the seconds between two calls |

**Less trust in the host without paying for servers:**

- Ranked results, items and currency are given only by the backend, never by the host's word. Private matches and hosted worlds count for nothing outside them.
- All clients report the result; the backend accepts agreement and marks differences for a look. It does not help when all players of the match work together.
- The backend checks what is possible: match started, long enough, score below the maximum per minute.
- For deterministic games: store inputs and simulate disputed matches again.
- Host migration: every client could have changed the state it hands over. Lasting things are not taken from it.

## What protects nothing on the player's machine

Access modifiers, disabled buttons, encrypted `PlayerPrefs`, "obscured" numbers in memory, a hash in the save file, IL2CPP instead of Mono, values hidden in a ScriptableObject. They prevent mistakes by your own code or slow somebody down. The code and its keys are on the player's machine. For state that matters to others the answer is always: the server owns it.

Closed setters are worth it all the same: against bugs they are the best tool there is.

## By type of game

For the online version of each type. Without other players, trading or a shared ranking the player's machine decides and nothing has to be hidden, also in idle, card and strategy games.

| Type | What has value | Who decides, what to check | What must stay hidden |
| --- | --- | --- | --- |
| shooter, battle royale | hits, position, ranking | dedicated server: movement, fire rate, ammunition, hits with limited rewind | enemies behind walls, loot, others' equipment |
| fighting | inputs, result | rollback with checksums; ranked result from both sides | nothing in the match |
| racing, sports | time, position | server or host: checkpoints in order, speed; ghosts and records as replayable inputs | ghosts of others before the race |
| card, board, turn-based | deck, hand, random results | server or serverless, one command per turn against the rules | hands, deck order, coming draws |
| strategy | orders, resources | lockstep: every peer checks every order; or server | the map under fog, which lockstep cannot hide |
| survival, sandbox, persistent world | items, buildings, land | server with one owner per region; transactions for items | containers, bases out of sight |
| MMO | items, currency, progress | server and database, [transactions](transactions.md) and ledger | others' private data |
| co-op, roguelike | progress of the run | host; lasting unlocks separately | little: usually send everything |
| shop, management, simulation, offline | the save | the player | nothing |
| mobile, idle | currency, time, purchases | backend for time, rewards, purchases; offline earnings by a server formula with a maximum | odds of coming rewards |
| social, user content | names, uploads, reports | backend: limits, moderation, rights | contact data, blocked players |

## Open only if

- you look for the netcode library itself: [choosing netcode](../guides/netcode-choice.md)
- somebody asks for anti-cheat software, protected values in memory, cheat detection: [detection](cheat-detection.md)
- a backend, login or admin tools are part of it: [accounts and web API](accounts-api.md), [running servers](server-hosting.md)
