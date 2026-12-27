# GF-D19: Sound limits and aggregation in Factorio (Friday Facts 341 and 396), Wube, 2020 and 2024

- Source: https://factorio.com/blog/post/fff-341 ; https://factorio.com/blog/post/fff-396
- Read: whole (through a summarizing fetch)
- Kind: first-party developer
- Checked against the original: no

## Findings
### GF-D19-F01: Cap concurrent instances and give interface and player-action sounds priority
- Evidence: practice
- Says: Beyond a limit, repeats are culled or lowered; GUI and building sounds get resources first and several enemy sounds were lowered in priority.
- When: Simulation or strategy games with hundreds of emitters.
- Where: FFF 396
- For: audio, orchestration, genre

### GF-D19-F02: A global cap that is too low cuts important loops
- Evidence: practice
- Says: An ambient cap of 15 cut sounds such as the radar when the player moved; 50 fixed many cases at the cost of more clutter to mix.
- When: Tune cap and per-sound audible distance together; silent machines should not emit.
- Where: FFF 341
- For: audio, environment

### GF-D19-F03: Ambience and attenuation follow zoom and state
- Evidence: practice
- Says: Different wind beds cross-fade with zoom, vehicle idle fades into driving sound with speed, ambient layers have random gaps.
- When: Zoomable view.
- Where: FFF 396
- For: audio, environment, camera

## Conflicts
- None found.

## Follow up
- None
