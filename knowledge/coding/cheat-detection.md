# Cheat detection, anti-cheat products and bans

Read this only when somebody asks for it: cheat detection, suspicious players, statistics on aim or progress, reports, bans, appeals, Easy Anti-Cheat, VAC, Play Integrity, App Attest, protected ("obscured") values against memory editors, speed hack and wall hack detectors. What the server refuses anyway stands in [requests from players](player-requests.md), and that comes first: whatever the server decides itself needs no detection.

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
| program on the PC | Easy Anti-Cheat | some use a kernel driver; which platforms, Linux and Steam Deck are supported and how they are switched on; what is collected; [in a Unity build](#easy-anti-cheat-in-a-unity-build) |
| toolkit inside the game | protected values, protected saves and detectors, bought or written yourself | slows down memory editors and edited saves, also in an offline game whose owner wants that; [its limits](#protected-values-and-detectors-inside-the-game) |

Ask the vendor, and test in your own build: all target platforms and architectures, IL2CPP or CoreCLR, start time and frame time, behaviour when the service is down, mods and overlays, development and test builds, what players are told, costs, how to leave again. Statements about how much a product catches are advertising until measured in your game.

## Protected values and detectors inside the game

One paid toolkit tried in Unity 6000.7 on Windows, CoreCLR and IL2CPP. Another one or your own code can behave differently: check the same points there.

- **Protect a few long-lived values** (money, health, score). Not locals, loops or large arrays: a change costs 25 to 80 ns instead of 2 to 3 ns ([numbers](../../numbers/security.md#protected-values)). Never in a Burst job: the player build fails, and the Editor only logs it.
- **A report repairs nothing**: the changed value is used all the same, and your code decides what happens. After its first report the detector for changed values stays silent until it is disposed and started again.
- **Honest play can cause a report**, so it never deletes a save or bans anyone by itself. Causes: `Time.timeScale` set directly instead of through the toolkit's own call, also by other assets; a protected `Vector2` or `Vector3` with NaN or infinity; a protected value shared by threads without a lock; a list of known assemblies that is older than the build (CoreCLR; on IL2CPP this check does not exist).
- Protected `int`, `float` and vectors make no garbage. Protected text, `decimal` (IL2CPP), `BigInteger` and protected prefs make some with every read: show a plain copy and touch the protected one when the value changes.
- **Many saved values: one protected file kept in memory, not one protected pref each.** A write takes 0.05 to 0.2 µs instead of 18 µs and a read makes no garbage. Saving writes the whole file (2 to 4 ms for 1,000 entries): do it at a checkpoint, a pause or a loading screen, not with every change. A crash loses what changed since then.
- Loading a protected file: check the result of the load before you use the data, a changed file still hands it over. Clear protected prefs with the toolkit's own call; `PlayerPrefs.DeleteAll()` also deletes its key, and what is saved after that is gone at the next start.
- The clock check asks a third party's server unless you give it your own. No Internet is an error there, not cheating.
- **Hash of the game files:** compute it at a loading screen (0.2 to 0.4 s in the background, but one frame of about 50 ms on CoreCLR) and compare it on a server. A comparison inside the game is removed together with the change.
- All detectors except the one for injected code together cost about 0.03 ms per frame in a nearly empty scene ([numbers](../../numbers/security.md#protected-values)): decide by false reports, not by frame time.

## Easy Anti-Cheat in a Unity build

Tried with the EOS plugin 6.3.2 in Unity 6000.7, CoreCLR and IL2CPP, Windows x64.

- Players start the launcher, not the game's exe. Started directly, `GetAntiCheatClientInterface()` returns null: handle it.
- Every start takes longer: about 9 s more from the click to the first frame in a nearly empty test scene, with the service already installed ([numbers](../../numbers/security.md#start-with-easy-anti-cheat)).
- **Without Internet and without the module of an earlier start, the launcher starts the game unprotected**, and nothing in the game shows it. Who may play is decided by the server of the protected session, never by the client's "it is running".
- **Unity reports the build as succeeded although signing failed.** Let the release build stop unless `BuildSummary.totalErrors` is 0 and `EasyAntiCheat/Certificates` holds `base.bin`, `base.cer` and `runtime.conf`.
- A changed game file is reported through `AddNotifyClientIntegrityViolated`, and the game runs on: your code reacts.

## Tests

- Record honest matches with 0, 100 and 300 ms, with loss, with good players, each input device: no rule leads to a consequence.
- Replay recorded cases after every change of a rule and compare the hits.
- A false hit is taken back completely: access, rank, items.
- Provider not reachable: the game does what was decided for this case.
