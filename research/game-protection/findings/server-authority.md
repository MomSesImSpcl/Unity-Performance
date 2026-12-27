# Server authority
Read 2026-12-25. Source IDs: see ../sources.md.

## Findings
### V-F01: A server that relies on client-side enforcement can be bypassed
- Claim: CWE-602: if the server relies on the client to apply a protection meant to protect the server, an attacker may bypass it by modifying the client.
- Source: T07 (description, extended description)
- Evidence: E1
- Use: Validate on the server every rule that matters: currency, inventory, scores, unlocks, ownership.

### V-F02: Unity defines server authority as logic the server enforces
- Claim: With server authority, clients cannot directly change elements such as scores or achievement unlocks. It takes work to implement.
- Source: V01
- Evidence: E1
- Use: Code and data that exist only on the server are not in the player build, so they cannot be copied from it (E0, from V-F01 and V-F02). This is the protection that works against cloning of game logic.

### V-F03: UGS lets clients call service endpoints by default
- Claim: By default player applications may call Unity Gaming Services endpoints directly. Access control can deny player access per endpoint and allow writes only through Cloud Code; service credentials give a server access. Players must authenticate to use most features.
- Source: V02
- Evidence: E1
- Use: Before release, add access control policies that deny direct writes.

### V-F04: Cloud Code has per-player rate and size limits
- Claim: Client API: 600 requests per minute per player; 12,000 per minute per service account. Admin API: 60 per second and 1000 per thirty minutes per project and IP. Request body up to 1 MB, response up to 2 MiB, script run up to 15 seconds.
- Conditions: Cloud Code 3.2 limits page.
- Source: V57
- Evidence: E1
- Use: A platform limit is not an application rate limit; add your own limits for abusive actions such as grants or redemption (E0).

### V-F05: OWASP API Top 10 2023 names authorization failures first-class risks
- Claim: The list includes object-property level authorization (excessive data exposure and mass assignment together) and unrestricted access to sensitive business flows.
- Source: V03
- Evidence: E1
- Use: Return only the fields a player may see; never accept a whole client object as new state; limit flows such as purchases and rewards.

### V-F06: Authorization follows least privilege and is checked server side
- Claim: The OWASP cheat sheet warns that authorization bypasses arise from both mistakes and attacks and advises least privilege from the design phase on.
- Source: V04
- Evidence: E1
- Use: Authorize each request on the server for that player and object (E0, with V-F01).

### V-F07: Secrets need management, not embedding
- Claim: The OWASP secrets cheat sheet covers central management, short-lived dynamic credentials and TLS for secret retrieval, and points to client-side memory inspection risks.
- Source: V05
- Evidence: E1
- Use: No server keys, publisher keys or admin tokens in a player build. Anything shipped to the client is readable by its owner (E0, from V-F01).

### V-F08: Netcode for GameObjects visibility decides what a client receives
- Claim: A NetworkObject visible to a client is spawned there and gets its network traffic. A hidden one does not. `NetworkObject.CheckObjectVisibility` sets this per client.
- Conditions: Netcode for GameObjects 2.7. Visibility covers network data, not prefabs and assets already in the client build.
- Source: V24
- Evidence: E3
- Use: Use visibility to keep hidden information (other hands, unrevealed content) off clients.

### V-F09: Netcode for Entities sends only relevant ghosts
- Claim: Each client holds copies of its relevant server ghosts and gets a subset of their state in each snapshot.
- Conditions: Netcode for Entities 1.9.3 page. The ghost relevancy page was not read.
- Source: V67
- Evidence: E3
- Use: Relevancy can serve as data minimisation.

### V-F10: Dedicated Server builds define UNITY_SERVER
- Claim: A Dedicated Server build (script: subtarget `StandaloneBuildSubtarget.Server`) defines `UNITY_SERVER`. The Manual suggests conditional compilation and separate classes for server and player code.
- Conditions: Unity 6000.7. Client builds contain server code unless it is excluded this way or lives in assemblies the client build does not include (E0).
- Source: D73 (Manual: dedicated-server-build, dedicated-server-optimizations)
- Evidence: E1
- Use: Wrap server-only logic in `#if UNITY_SERVER` (or a separate assembly) and check the client build output for it.

### V-F11: Dedicated server optimizations strip server assets, not client ones
- Claim: `PlayerSettings.dedicatedServerOptimizations` removes assets such as shaders and fonts that the server build does not need. It can break code that references them.
- Source: D73 (Scripting: PlayerSettings.dedicatedServerOptimizations)
- Evidence: E1
- Use: This reduces the server build. It does nothing to keep server code out of the client.

### V-F12: The Dedicated Server package splits content by multiplayer role
- Claim: Multiplayer roles choose which GameObjects and components are present in client and server builds, including automatic removal by component type.
- Conditions: Dedicated Server package 2.0 docs. With Netcode for Entities, roles do not affect baking of entities in subscenes.
- Source: V25
- Evidence: E3
- Use: Mark server-only components as server role so they are removed from client content.

### V-F13: Steam's ownership check needs a secret publisher key
- Claim: `CheckAppOwnership` requires the publisher API key of the app and must be called from a secure server, never by clients.
- Source: V27
- Evidence: E1
- Use: Put ownership checks on your backend. The key never ships.

### V-F14: Steam session tickets prove identity to a backend
- Claim: Steam offers session tickets for authentication between clients, game servers and backends; the Web API call `AuthenticateUserTicket` is served from the partner API host.
- Source: P08, V26
- Evidence: E1
- Use: Authenticate players to your services with a ticket checked server side, then check ownership (V-F13). Services then refuse unowned copies; offline game content is not affected (E0).

### V-F15: Hosted backends run your server logic, at different levels
- Claim: Nakama's server runtime is for code you would not run on clients and can run authoritative logic. PlayFab CloudScript can use Azure Functions. Agones hosts and scales dedicated game servers on Kubernetes. GameLift Servers is AWS's managed game server hosting with its own pricing.
- Source: V21, V13, V12, V11
- Evidence: E1
- Use: Hosting a server does not make it authoritative; the game must be written so (E0).

### V-F16: The EU will not require games to stay playable after shutdown
- Claim: The European Commission replied on 2026-06-16 to the "Stop Destroying Videogames" initiative (over 1.29 million signatures, thresholds met in 24 states). Press reporting says it proposes no binding law and will work towards a voluntary code of conduct.
- Conditions: EU. The Commission's own reply text was not read; the official page only confirms adoption.
- Source: V55, V60
- Evidence: E1 for adoption, press report (V) for content
- Use: No EU duty to patch out server checks as of 2026-12-25 from this initiative. Consumer and contract law may still apply to shutdowns; ask a lawyer before selling an online-only game.

### V-F17: California and US federal bills on shutdowns were pending
- Claim: California AB 1921 (Protect Our Games Act) passed the Assembly 43 to 16 on 2026-05-27; it would require, for paid online-dependent games, an offline version, a patch or refunds. A search summary showed it in the Senate on 2026-07-01 with no later report. A federal bill of the same name was introduced by Rep. Frost.
- Conditions: US. Secondary reporting only. Sources disagree on the start date for covered games (2027-01-01 or 2028-01-01).
- Source: V68 (search results, not read in full)
- Evidence: V
- Use: Check the bill's current status before relying on this; plan an end-of-service build for online-only games.

## Open
- Final status of AB 1921: leginfo.legislature.ca.gov refused automated reading; searches found nothing after early summer 2026.
- Unity Cloud Save access classes and Cloud Code secrets: pages moved (404); not read.
- Netcode for Entities ghost relevancy and client or server world stripping: relevancy page 404.
- What UGS, PlayFab, Nakama or GameLift docs say about offline play, price at scale and service shutdown: not found in the overview pages read.
