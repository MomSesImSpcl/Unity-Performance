## Choosing netcode and hosting

Use when: the user asks which netcode library or hosting to use, or a networked project has not decided yet. The decision belongs to the project owner: gather inputs, lay out options with trade-offs, record the decision. Never pick one silently.

### Steps

1. **Check what exists.** `Packages/manifest.json`: `com.unity.netcode.gameobjects`, `com.unity.netcode` (Netcode for Entities), `com.unity.entities`, `com.unity.transport`, `com.unity.services.multiplayer`; third-party folders under `Assets/`; earlier decision records. A library already in use turns the question into a migration, which costs far more.
2. **Gather inputs** (ask; don't assume): players per session and per server; networked NPCs and objects; genre and tick rate; tolerable latency ([tick, latency, bandwidth](../networking/tick-bandwidth-interest.md)); competitiveness and cheat risk ([authority](../networking/authority-topology.md)); need for client-side prediction, rollback, lag compensation or determinism ([prediction](../networking/latency-prediction.md)); offline, solo or couch mode; target platforms (web included?); server budget; team experience with ECS.
3. **Compare libraries** (Unity multiplayer e-book 2024 p22-25, DOTS e-book 2025):
   - **Netcode for GameObjects**: MonoBehaviour-based; Unity's recommendation for casual co-op and newcomers; suited to small player counts; only limited prediction (anticipation); client-server and distributed authority. Rules: [NGO](../networking/ngo.md).
   - **Netcode for Entities**: server-authoritative with full client-side prediction, interpolation and lag compensation; scales better and optimizes bandwidth better; for fast competitive games. Requires ECS/DOTS, and moving GameObject code to entities is usually an invasive rewrite.
   - **Unity Transport + own netcode**: low-level UDP layer with reliability, encryption, cross-platform and WebGL support; both Unity netcodes use it. Full control, but replication, prediction and tooling are yours to build.
   - **Third-party**, as the e-book describes them: Photon PUN for high concurrent user counts, Mirror (free, open source, UNet-derived, simple), DarkRift 2 (performance, low-level control), Forge Networking Remastered (open source, customizable). Fish-Net and others: not evaluated. Check license, maintenance and hosting model before proposing one.
   - The 2025 DOTS e-book says prediction for GameObjects was in development: check current NGO release notes before relying on that gap.
4. **Pick a topology** with the trade-off table in [authority and topology](../networking/authority-topology.md): dedicated server, listen server, distributed authority (beta for NGO in the 2024 source), peer-to-peer.
5. **Unity Multiplayer Services** (`com.unity.services.multiplayer`): a sessions system combining Relay and Lobby; players join by join code, session list or quick join. Relay connects players through a join code without exposing IP addresses or needing a dedicated server; Lobby lets players find, configure and join games; Matchmaker groups players by rules such as skill, region and latency; Multiplay Hosting runs dedicated server fleets. Prices and availability change: check them current, the owner approves any paid service.
6. **Prove it.** Before committing, prototype the riskiest scenario (target player count, simulated bad network: [testing](../networking/testing-debugging.md)).
7. **Record the decision** with its inputs and rejected options where the project records decisions.
