# GF-U12: Netcode: hiding latency and one-shot effects under rollback, 2026

- Source: https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@3.2/manual/index.html (3.2.1) ; https://docs.unity3d.com/Packages/com.unity.netcode@7.2/manual/index.html (com.unity.netcode 7.2.0, the Netcode for Entities package of 6000.7)
- Read: client anticipation, NetworkTransform interpolation, ghost spawning, prediction notes
- Kind: official docs
- Checked against the original: yes

## Findings
### GF-U12-F01: Netcode for GameObjects has anticipation, not full prediction
- Evidence: engine
- Says: AnticipatedNetworkVariable and AnticipatedNetworkTransform show a client value at once (Anticipate, AnticipateMove/Rotate) while the server stays authoritative. No built-in rollback and replay.
- When: server-authoritative games needing instant response
- Where: client-anticipation
- For: multiplayer

### GF-U12-F02: Plan the correction: stale data and smoothing
- Evidence: engine
- Says: Mispredictions snap by default; use Smooth to blend. StaleDataHandling Ignore skips older server data; Reanticipate rolls back and calls OnReanticipate with the rollback time in seconds.
- When: anticipated values that others can change too
- Where: client-anticipation
- For: multiplayer, animation

### GF-U12-F03: Remote objects are interpolated, so they are shown late; teleport explicitly
- Evidence: engine
- Says: NetworkTransform Interpolate is on by default and buffers updates. Use Teleport or SetState to avoid a visible glide.
- When: remote players, respawns
- Where: components/helper/networktransform
- For: multiplayer, movement

### GF-U12-F04: Netcode for Entities: fire one-shot effects only when IsFirstTimeFullyPredictingTick
- Evidence: engine
- Says: Prediction re-runs the same tick on rollback, so sounds, VFX, rumble and predicted spawns must be guarded or they repeat. Interpolated ghosts run outside the prediction loop, where the flag is false: do not guard them with it.
- When: predicted systems
- Where: ghost-spawning; prediction pages
- For: multiplayer, audio, particles, haptics

### GF-U12-F05: Predicted spawning shows the projectile without round trip
- Evidence: engine
- Says: Spawn inside PredictedSimulationSystemGroup from the same logic as the server, on predicted ghost prefabs.
- When: player-fired bullets and rockets
- Where: ghost-spawning
- For: multiplayer, combat

### GF-U12-F06: Prediction errors are smoothed, large ones should snap
- Evidence: engine
- Says: GhostPredictionSmoothingSystem spreads corrections; MaxSmoothingDistance stops interpolation across teleports.
- When: visible corrections
- Where: prediction-smoothing references
- For: multiplayer

## Conflicts
- None found.

## Follow up
- Netcode for Entities prediction-smoothing and intro-to-prediction pages.
