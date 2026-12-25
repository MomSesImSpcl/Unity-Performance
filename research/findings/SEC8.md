# SEC8: Hidden information, lag compensation, anti-cheat products, detection, enforcement

- URL: per finding
- Retrieved: 2026-12-25
- License: articles and documentation, described in own words
- Status: partial (EAC, BattlEye, Denuvo, App Attest, detection papers, lag compensation still to read)

## Findings

### SEC8-F01: VALORANT sends the position of an enemy only shortly before he can be seen
- Claim: line-of-sight checks per tick from each actor to each player; single rays failed at corners, so the bounding box is extended by velocity times a look-ahead longer than the expected ping; final version with precomputed visibility between map cells instead of rays. Until relevant, nothing about the enemy is sent; a hidden actor is told to become invisible, because its last position is out of date.
- Conditions: competitive shooter on dedicated servers; sounds and other events must not reveal the position either.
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
