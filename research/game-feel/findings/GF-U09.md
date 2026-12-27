# GF-U09: Particle System and VFX Graph triggering from code, 2026

- Source: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.Emit.html ; https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/index.html (17.7.0)
- Read: Emit, Play, TriggerSubEmitter, SendEvent API; VFX component API and Output Event pages
- Kind: official docs
- Checked against the original: yes

## Findings
### GF-U09-F01: Emit for pooled bursts, Play to restart an effect
- Evidence: engine
- Says: Emit(count) spawns immediately and EmitParams overrides per burst (position, color), so one system serves many hits. Play resets playback time to 0 (resumes if paused); calling it every frame can stop a low-rate system from ever emitting.
- When: impacts, footsteps, dust
- Where: ParticleSystem.Emit, Play
- For: particles

### GF-U09-F02: VisualEffect.SendEvent is processed at the next VisualEffect update, after LateUpdate
- Evidence: engine
- Says: Sent from Update or LateUpdate it is handled that same frame. Pass data by VFXEventAttribute; cache the event id with Shader.PropertyToID. Several events per frame are allowed.
- When: VFX Graph bursts
- Where: VFX ComponentAPI; SendEvent
- For: particles

### GF-U09-F03: Output Events report spawns back to C#
- Evidence: engine
- Says: The Output Event context sends a CPU spawn event to the component; handle with VFXOutputEventAbstractHandler to play sound or impulses. Docs state no delay figure. GPU particle events (collisions, deaths) do not come back this way.
- When: syncing audio or camera to graph timing
- Where: Context-OutputEvent, OutputEventHandlers
- For: particles, audio, orchestration

### GF-U09-F04: aliveParticleCount is up to a second old
- Evidence: engine
- Says: Do not use it to decide when to return an effect to a pool in the same moment.
- When: pooling
- Where: VFX ComponentAPI
- For: particles

## Conflicts
- None found.

## Follow up
- VFX GPU Events (experimental per Contexts page).
