# Cheat detection and anti-cheat products

Read this only when somebody asks for it: cheat detection, suspicious players, statistics on aim or progress, reports, Easy Anti-Cheat, VAC, Play Integrity, App Attest, protected ("obscured") values against memory editors, speed hack and wall hack detectors. What the server refuses anyway stands in [requests from players](player-requests.md), and that comes first: whatever the server decides itself needs no detection.

**This page is about noticing.** What a game does with a report is decided by its owner.

**Kind of project.** Competitive multiplayer and shared economies. In offline games and co-op among friends only the [checks inside the game](#kinds-of-checks-inside-the-game), and only if the owner asks for them. Collecting data about players, a product on their machine and every penalty are decisions of the owner of the project: propose them with the reasons, do not build them in unasked.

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
| result of a product or platform check | one signal of several | never proof on its own |

- **Think of the honest majority**: a rule that is wrong for 1 % of honest players hits 1,000 of 100,000. If 100 of them cheat and all are found, more than 9 of 10 hits are wrong.
- Compare with the game's own data per mode, input device, weapon, rank and latency. No limit taken from another game. Very good players, accessibility devices and macros of the keyboard look unusual too.
- One match is too little; name the smallest number of observations in the rule.
- **A new rule only records at first.** Somebody looks at its hits, only then is it used. Rules have a version, and each hit stores it.
- A learned model gives a score like any other statistic: the same limits, plus a reason a person can follow.

## Recording without slowing the server

Counters per connection in a plain struct at the place where the check refuses anyway (`counters.OutOfRange++`), sent once per match or minute. Details (tick, position, target, latency) for the last seconds in a ring buffer of fixed size, written out only when something is flagged. No text and no allocation in the tick. Evidence comes from the server's own data, with an end date for storing it.

## Products

They make changes on the player's machine harder and replace none of the server's checks. The client's report "all is well" comes from the client; only a result that the server gets from the provider, bound to the player and the match, counts.

| Kind | Examples | To know before choosing |
| --- | --- | --- |
| platform bans | VAC and game bans on Steam | only for multiplayer; a ban is public and also affects the owner of a shared library |
| proof of app and device | Play Integrity, App Attest | the server judges it; old, rooted and unsupported devices exist, so plan the answer "unknown" |
| program on the PC | Easy Anti-Cheat | some use a kernel driver; which platforms, Linux and Steam Deck are supported and how they are switched on; what is collected; [in a Unity build](#easy-anti-cheat-in-a-unity-build) |
| toolkit inside the game | protected values, protected saves and detectors, bought or written yourself | slows down memory editors and edited saves, also in an offline game whose owner wants that; [kinds of checks](#kinds-of-checks-inside-the-game), [limits of a toolkit](#protected-values-and-detectors-inside-the-game) |

Ask the vendor, and test in your own build: all target platforms and architectures, IL2CPP or CoreCLR, start time and frame time, behaviour when the service is down, mods and overlays, development and test builds, what players are told, costs, how to leave again. Statements about how much a product catches are advertising until measured in your game.

## Kinds of checks inside the game

Against memory editors, speed tools, wall hacks, edited saves and a changed clock. They cost an attacker time and replace no check of a server. Times are from own tests on Windows x64 (IL2CPP and CoreCLR) with two memory tools and two speed tools; a tool written for one game gets past all of them.

| Check | Notices | Does not notice | How sure is a report |
| --- | --- | --- | --- |
| protected numbers (money, health, score) | a value overwritten from outside, in under 0.1 s | foreign code that calls the game's own methods | strong. Honest cause: use from another thread |
| sealed save (HMAC over the bytes) | every changed byte, a save of another account | an older save copied back, a seal made with the key taken from the game | strong for "changed"; damaged files look the same |
| speed check (game time against a second clock) | double speed in 2 to 3 s, 5 to 10 % faster in 5 to 6 s | somebody who changes the check | strong, if every pause and slow motion of the game goes through it |
| wall check (does a wall still hide what is behind it) | see-through walls, mostly in 2 to 3 s | a program that only reads positions | strong |
| watching the memory for searches | a tool that searches all of it | a tool that knows its addresses | weak: crash dumps and debuggers read it too |
| code check (game or engine code changed, foreign DLL) | changed methods and loaded DLLs, in about 2 s | a method that is only called, a cheat in the kernel | changed game code: strong. foreign DLLs: weak, the Steam overlay and OBS load some too. Changed engine code: better, the overlays of NVIDIA, Discord and Steam and OBS changed none (Direct3D 12), other tools may |
| clock of a server for daily rewards | a changed date | nothing without a server: a date set forward cannot be noticed offline | no answer is no cheating |
| hash of the game files, compared on a server | one changed byte | a cheat that sends the right hash, changes in memory | mods and overlays add files |

- **Which ones:** protected numbers, sealed save and speed check are enough for most offline games. They never get a server or an online requirement for this. Rankings, trades and real money: the server decides.
- **Write them for this game.** The handbook has no ready code: one ready-made cheat would fit every game that copied it.
- **Code check only with IL2CPP** for the game's own code: with CoreCLR and Mono it is compiled while the game runs, so there is nothing fixed to compare. The code of the engine can be compared on every backend.
- **Noticing is not preventing**: in the tests double speed was reported, but still happened.
- **Keep secrets out of the client**: loot that is drawn when the chest opens cannot be read before. In multiplayer the server does not send what the player must not know ([hidden enemies](movement-hits.md#what-the-client-gets-to-see)).
- Coins and unlocked levels belong into the sealed save, not into `PlayerPrefs`: there a changed value simply works. Bind a save to an account or to nothing, never to a device: a new PC would cost honest players their progress.
- **Netcode for Entities:** protect in the server world and never in predicted systems, which run one tick several times. It only matters where a player hosts.
- On phones, macOS, Linux, Web and consoles nothing is tested: let reports only go to a log there at first.
- Before release play for some hours with pauses, slow motion, stutters, overlays and recording tools: every report is a false one.

## Protected values and detectors inside the game

One paid toolkit tried in Unity 6000.7 on Windows, CoreCLR and IL2CPP. Another one or your own code can behave differently: check the same points there.

- **Protect a few long-lived values** (money, health, score). Not locals, loops or large arrays: a change costs 25 to 80 ns instead of 2 to 3 ns ([numbers](../../numbers/security.md#protected-values)). Never in a Burst job: the player build fails, and the Editor only logs it.
- **A report repairs nothing**: the changed value is used all the same, and your code decides what happens.
- **Honest play can cause a report.** Causes: `Time.timeScale` set directly instead of through the toolkit's own call, also by other assets; a protected `Vector2` or `Vector3` with NaN or infinity; a protected value shared by threads without a lock; a list of known assemblies that is older than the build (CoreCLR; on IL2CPP this check does not exist).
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

- Record honest matches with 0, 100 and 300 ms, with loss, with good players, each input device: no rule reports anybody.
- Replay recorded cases after every change of a rule and compare the hits.
- Provider not reachable: the game does what was decided for this case.
