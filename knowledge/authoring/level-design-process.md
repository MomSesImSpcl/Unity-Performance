# Level design process: preproduction, blockout, pathing

Open when: planning, blocking out or playtesting a level, or testing procedural layouts. Tools: [level tools](level-tools.md).

## Preproduction

- **References**: reference games, images and real places per level; note the target audience.
- **3Cs** (camera, character, control): Camera height and FOV size doors and ceilings; abilities (double jump height and distance) size gaps; play on every target device (a stick turns slower than a mouse: wider corridors).
- **Metrics page before building**: write down the numbers the level must respect (walk/run speed, jump height and distance, crouch height of model and hitbox, min cover height, door width, step height, max slope). 1 Unity unit = 1 m; 2D keeps a consistent tile scale. When a metric changes, every space built on it needs a review (cover that no longer hides the player).
- **Paper design**: sketch layout, encounters and puzzles; most useful before a controller or level tools exist.
- **Gyms/zoos**: one small test scene per mechanic (doorways for camera height, winding paths for control, slopes incl. the first unclimbable one, jump distances, triggers). Share with QA, design and tech art; rerun all gyms when the character controller changes.
- **Pacing**: plot a timeline of gameplay beats; alternate intensity with breathers; time limits create urgency, none invites exploration. Teach a mechanic in small steps and let the player perform it about 3 times before combining or subverting it.
- **Environmental storytelling**: props, lighting and set dressing answer why, what, where, when and how something happened.

## Whiteboxing / blockout

- Simple shapes only (ProBuilder or primitives); no detailed art until the layout is approved.
- **Descriptive names with sizes**: `P_Wall_200x300cm` (prefab, type, size) or `wall_interior_w2_h4_l6`; one format team-wide, so artists know what each block becomes.
- **Colour code** by function with one shared palette: e.g. interactive, destructible (red), non-playable space, cover. Add floating 3D text (TextMeshPro) and custom GameObject icons for spawns, secrets, start/end.
- A concept-art paintover of a screenshot gets buy-in without 3D art.

## Player pathing

- **Critical path**: the route through all content you ship; test it end to end. **Golden path**: the most rewarding route; playtest it for frustration. Secondary/tertiary paths (side quests, secrets, shortcuts) per play style; put a reward at every dead end and avoid unrewarded backtracking.
- **Sightlines and blind spots**: check where the player sees and is seen (cover, firefights); spawn enemies and hide secrets in blind spots.
- **Signposting**: lighting toward the goal, landmarks visible from afar, colours with global meaning (red = danger), sound cues paired with visual ones for deaf players. Mark invisible boundaries. Spawn the player facing the intended direction.
- **Checkpoints and soft-locks**: test every checkpoint and save point. Soft-lock cases: respawn inside a collider, checkpoint where the player can neither progress nor backtrack, reload into unavoidable death. Place saves after long cutscenes and between back-to-back hard challenges.
- **Instrument**: debug readouts (distance to target), fail heat map.

## Procedural generation testing

- Rules the player can read; anchor generated areas with recognisable landmarks.
- Run the generator automatically over hundreds of seeds and assert the rules (start reaches exit, no unreachable rooms, size limits); log failing seeds to reproduce them.
