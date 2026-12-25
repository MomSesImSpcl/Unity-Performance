# Cheat detection, anti-cheat products and bans

Read this only when somebody asks for it: cheat detection, suspicious players, statistics on aim or progress, reports, bans, appeals, Easy Anti-Cheat, BattlEye, VAC, Play Integrity, App Attest. What the server refuses anyway stands in [requests from players](player-requests.md), and that comes first: whatever the server decides itself needs no detection.

**Kind of project.** Competitive multiplayer and shared economies. Not for offline games and co-op among friends. Collecting data about players, a product on their machine and every penalty are decisions of the owner of the project: propose them with the reasons, do not build them in unasked.

## What is left for detection

After the server owns state, movement, hits and visibility, there remain: aim assistance, bots, several accounts, agreements between players, bought accounts, and exploits nobody knows yet. None of them can be recognised with certainty from one event.

## Signals

| Signal | Says | Use |
| --- | --- | --- |
| a value that no unchanged client sends (NaN, enum or index out of range) | changed client or a bug of your own | count per kind and version. Many players at once: your bug |
| refused requests (range, cooldown, balance, object gone or not theirs any more) | often latency | only the rate over time, compared with players of the same latency |
| server corrections of movement | packet loss or speed changes | together with measured loss |
| statistics (hit rate, reaction time, distance, income per hour) | unusual, not forbidden | a reason to look |
| economy (credits without source, one-sided trades, many new accounts to one) | misuse or farming | stop the transfer, look at the ledger |
| reports by players | a wish to look, also misused | order of the review |
| result of a product or platform check | one signal of several | never the only reason for a penalty |

- **Think of the honest majority**: a rule that is wrong for 1 % of honest players hits 1,000 of 100,000. If 100 of them cheat and all are found, more than 9 of 10 hits are wrong.
- Compare with the game's own data per mode, input device, weapon, rank and latency. No limit taken from another game. Very good players, accessibility devices and macros of the keyboard look unusual too.
- One match is too little; name the smallest number of observations in the rule.
- **A new rule only records at first.** Somebody looks at its hits, only then does it have consequences. Rules have a version, and each hit stores it.
- A learned model gives a score like any other statistic: the same limits, plus a reason a person can follow.

## Recording without slowing the server

Counters per connection in a plain struct at the place where the check refuses anyway (`counters.OutOfRange++`), sent once per match or minute. Details (tick, position, target, latency) for the last seconds in a ring buffer of fixed size, written out only when something is flagged. No text and no allocation in the tick. Evidence comes from the server's own data, with an end date for storing it.

## Consequences

From mild to hard, always the mildest one that does the job:

1. Refuse or correct the action. No message about why, but the player's game must not break.
2. Result does not count, reward waits for review.
3. Not in ranked mode, or time-limited exclusion.
4. Permanent exclusion: only with evidence a person has looked at, or with certain proof (such as a verified changed client or a duplicated item in the ledger with intent).

- **Never a permanent ban automatically from a statistic.** Never punish what an honest player with bad latency or an old version can cause.
- The player gets a clear message, the length, and a way to object; somebody else than the first person decides on it. Every step can be undone, and what was taken away can be restored.
- Bans by account. Hardware ids and addresses hit families, internet cafés and bought used devices.
- Penalties in batches or with a delay make it harder to find out what was noticed; damage in the economy is stopped at once.
- Being new or playing on Linux is not a signal.

## Products

They make changes on the player's machine harder and replace none of the server's checks. The client's report "all is well" comes from the client; only a result that the server gets from the provider, bound to the player and the match, counts.

| Kind | Examples | To know before choosing |
| --- | --- | --- |
| platform bans | VAC and game bans on Steam | only for multiplayer; a ban is public and also affects the owner of a shared library |
| proof of app and device | Play Integrity, App Attest | the server judges it; old, rooted and unsupported devices exist, so plan the answer "unknown" |
| program on the PC | Easy Anti-Cheat, BattlEye | some use a kernel driver; which platforms, Linux and Steam Deck are supported and how they are switched on; what is collected |

Ask the vendor, and test in your own build: all target platforms and architectures, IL2CPP or CoreCLR, start time and frame time, behaviour when the service is down, mods and overlays, development and test builds, what players are told, costs, how to leave again. Statements about how much a product catches are advertising until measured in your game.

## Tests

- Record honest matches with 0, 100 and 300 ms, with loss, with good players, each input device: no rule leads to a consequence.
- Replay recorded cases after every change of a rule and compare the hits.
- A false hit is taken back completely: access, rank, items.
- Provider not reachable: the game does what was decided for this case.
