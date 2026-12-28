# GF-D14: Improving ranged combat in The Last of Us Part II (talk notes), Derek Mattson (Naughty Dog), 2024

- Source: https://media.gdcvault.com/gdc2024/Slides/GDC+slide+presentations/Mattson_Derek_ASecondShot_Notes.pdf
- Read: whole speaker notes (text extracted; images not seen)
- Kind: first-party developer
- Checked against the original: yes, read from the file text

## Findings
### GF-D14-F01: Weapon feel is mostly the target's hit reaction; build that before effects
- Evidence: practice
- Says: The speaker argues that reaction animation and hit detection matter most; added VFX, sound and haptics only add noise over a weak base.
- When: Shooting characters. Opinion of a shipped team, no measurement.
- Where: Weapon Feel section, takeaways
- For: combat, animation, orchestration

### GF-D14-F02: Fit hit volumes to the animated body
- Evidence: practice
- Says: Several horizontal capsules on spine joints replaced rigid torso boxes; the thigh was split so near-knee shots count as leg hits.
- When: Location-based reactions.
- Where: character collision
- For: combat

### GF-D14-F03: Judge hitscan shots against what the player saw, not the current frame
- Evidence: practice
- Says: At 30 fps the picture can trail input by up to 3 frames (engine pipeline). Reticle overlap is buffered for the past frames; only on a miss, the past overlap gives a hit chance.
- When: Single player with render latency. Not for competitive play.
- Where: hitscan section
- For: input, combat, accessibility

### GF-D14-F04: Round near-certain shots up to certain
- Evidence: practice
- Says: A curve maps high overlap (example 91.84 percent) to 100 percent, so a visibly good shot does not miss.
- When: Single player.
- Where: hit chance curve
- For: combat, accessibility

### GF-D14-F05: Trace projectiles from the camera through the reticle and solve a second path from the character
- Evidence: practice
- Says: Sphere casts instead of rays; an invisible camera probe plus a character probe that hits only enemies; a ray stops wall cheating. Arrow gravity is off for the first frames and blends in.
- When: Third-person, single player. In multiplayer it allows hits from behind cover.
- Where: projectiles
- For: combat, camera

## Conflicts
- Player-favoring hits against strict server authority (GF-D20).

## Follow up
- Forrest Smith, Adventures with Guns in a Third Person Shooter (linked in the talk, URL not in notes)
