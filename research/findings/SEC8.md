# SEC8: Hidden information, lag compensation, anti-cheat products, detection, enforcement

- URL: per finding
- Retrieved: 2026-12-25
- License: articles and documentation, described in own words
- Status: done; Epic's anti-cheat page needs JavaScript and was not read, no detection papers read (the page gives no method or threshold)

## Findings

### SEC8-F01: VALORANT sends the position of an enemy only shortly before it can be seen
- Claim: line-of-sight checks per tick from each actor to each player; single rays failed at corners, so the bounding box is extended by velocity times a look-ahead longer than the expected ping; final version with precomputed visibility between map cells instead of rays. Until relevant, nothing about the enemy is sent; a hidden actor is told to become invisible, because its last position is out of date.
- Conditions: competitive shooter on dedicated servers; sounds and other events must not reveal the position either. Events sent while an enemy was hidden are missing afterwards (an enemy defusing was shown in the default pose); a general mechanism now restarts and fast-forwards running effects when an enemy comes into view.
- Source: https://technology.riotgames.com/news/demolishing-wallhacks-valorants-fog-war. Evidence: production report

### SEC8-F02: Steam's own advice: servers hold the game state and send only what a player needs; bans only for cheating in multiplayer, with a clear message
- Claim: VAC and game bans; a banned account cannot join secure servers of the app, the ban is public on the profile, family sharing also hits the owner.
- Source: https://partner.steamgames.com/doc/features/anticheat. Evidence: E1

### SEC8-F03: Play Integrity gives verdicts for a server to judge, as one signal of several
- Claim: app unchanged, account licensed, device genuine; the documentation says not to use it as the only means and to look at the data before acting on it.
- Source: https://developer.android.com/google/play/integrity/overview. Evidence: E1 (vendor)

### SEC8-F04: Fusion: `RpcSources` filters who may send; static RPCs have no filter
- Claim: `[Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]` is the form for requests; `RpcSources.All` lets every client send; `RpcInfo.Source` names the sender.
- Source: https://doc.photonengine.com/fusion/current/manual/data-transfer/rpcs. Evidence: E1

### SEC8-F05: Lag compensation is a history on the server, no deterministic simulation
- Claim: the server keeps past positions, places the other players where the shooter saw them at the time of the shot, tests the hit there and applies the result now. The price: a player can be hit after reaching cover.
- Source: https://www.gabrielgambetta.com/lag-compensation.html. Evidence: recommendation; same method in SEC2-F08
- Overlaps: `networking/latency-prediction.md` says lag compensation needs a deterministic simulation

### SEC8-F06: App Attest: the server checks the attestation, and the app must work where it is not supported
- Claim: a key of the app instance is certified by Apple's servers and signs requests; the app's own logic cannot be trusted to check it; not every device and extension type supports it.
- Source: https://developer.apple.com/documentation/devicecheck/establishing-your-app-s-integrity. Evidence: E1 (vendor)

### SEC8-F07: Client anti-cheat products run with high rights on the player's machine
- Claim: one paid product describes itself as kernel-based with scans of the running system and global bans by account (vendor claim).
- Source: the vendor's page, name left out on purpose. Evidence: vendor claim

### SEC8-F08: Easy Anti-Cheat on Linux and Steam Deck: possible, has to be switched on, and changing in 2026
- Claim: Epic added Linux, Mac and Proton support in 2021; the developer switches it on per game. Reports of 2026 name a second Linux version that depends on Secure Boot features which Steam Deck does not support. Not confirmed on Epic's own pages.
- Source: https://onlineservices.epicgames.com/news/epic-online-services-launches-anti-cheat-support-for-linux-mac-and-steam-deck, https://phoronix.com/news/Easy-Anti-Cheat-Better-Linux (search results, pages not read in full). Evidence: E0 until checked

### SEC8-F09: Share of false hits depends on how many cheat
- Claim: 100,000 honest players, 1 % false alarms: 1,000 wrong hits. With 100 cheaters, all found: 1,000 of 1,100 hits are wrong (91 %).
- Evidence: E0, arithmetic

### SEC8-F10: Easy Anti-Cheat has a free tier in Epic Online Services, and the EOS plugin for Unity can build with it
- Claim: Epic says its online services cost nothing and deeper anti-cheat tiers need a paid agreement. The plugin's guide describes a switch in its settings, two key files from the developer portal and a separate start program; it names Windows for the test and says nothing about IL2CPP or CoreCLR.
- Conditions: needs an Epic developer account. A forum post of January 2026 reports compile errors when importing the plugin's samples in Unity 6, without an answer read here. Tried on 2026-12-26: SEC10.
- Source: https://onlineservices.epicgames.com/llms.txt, https://github.com/EOS-Contrib/eos_plugin_for_unity (`easy_anticheat_configuration.md`), https://forums.unrealengine.com/t/error-installing-anti-cheat-samples-for-unity-6/2858440. Evidence: E1, vendor claim for the price
