# GF-D20: Latency compensating methods in client/server games, Yahn Bernier (Valve), 2001

- Source: https://www.gamedevs.org/uploads/latency-compensation-in-client-server-protocols.pdf
- Read: whole
- Kind: first-party developer
- Checked against the original: yes, read the PDF

## Findings
### GF-D20-F01: Play predicted sounds and effects only the first time a command is simulated
- Evidence: practice
- Says: Unacknowledged commands are re-run every frame, so footsteps and muzzle effects would repeat; mark new commands and emit only for them, and stop the server sending that client the effects it predicts.
- When: Any prediction with resimulation.
- Where: Client side prediction
- For: multiplayer, audio, particles

### GF-D20-F02: Predict own movement, firing, switching and holstering with shared code
- Evidence: practice
- Says: Own actions feel immediate while the server stays authoritative; results of shots still lag.
- When: Authoritative server.
- Where: weapon prediction
- For: multiplayer, input, combat

### GF-D20-F03: A hit tone on server confirmation tells the truth about hits
- Evidence: practice
- Says: Quake 3 played a short tone on confirmed hits, which players used to learn their lead.
- When: Without lag compensation; still the honest signal for confirmed hits.
- Where: weapon prediction
- For: multiplayer, audio, combat

### GF-D20-F04: Lag compensation trades the shooter's accuracy for victim paradoxes
- Evidence: practice
- Says: Server rewinds targets by latency plus interpolation, so a laggy shooter (around 500 ms) can hit someone already behind cover. Half-Life did not rewind projectiles.
- When: Design decision; mostly unnoticed in head-on fights.
- Where: lag compensation
- For: multiplayer

### GF-D20-F05: Render others in the past and do not interpolate teleports
- Evidence: practice
- Says: Half-Life interpolated over 100 ms at 20 updates per second; extrapolation was capped at 100 ms in QuakeWorld. Flag teleports and snap.
- When: Remote entities.
- Where: display of targets
- For: multiplayer, animation

## Conflicts
- None found.

## Follow up
- https://developer.valvesoftware.com/wiki/Source_Multiplayer_Networking (not fetched: 403)
