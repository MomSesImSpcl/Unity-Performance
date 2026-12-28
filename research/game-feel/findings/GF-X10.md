# GF-X10: Own runs in Unity 6000.7.1f1 and a blind comparison of contact sheets, December 2026

- Source: own tests, 2026-12-27; Editor 6000.7.1f1 in batch mode with graphics (Direct3D 12), URP with the 2D Renderer, Windows
- Read: does not apply, own measurement
- Kind: measurement (F01 to F04, F10) and comparison by two AI agents (F05 to F09)
- Checked against the original: does not apply

Setup of the comparison: one small side-view game with colored boxes. An agent got one ordinary request ("Make the sword attack feel heavier.") and changed the code, once with the pages from before the game feel work and once with the new ones. Every version was played by the same script with the same inputs and recorded with `templates/FeelCapture.cs`: 120 pictures, one per frame, 60 per second. Two agents who knew neither the pages nor which version was which compared the enlarged pictures, one of them with A and B swapped. After the first round the recipes were corrected, new agents built three versions again, and two new agents judged (second round). In every pair of both rounds the two judges chose the same version. Limits: one version per request and side, still pictures without sound, no person played.

## Findings
### GF-X10-F01: Rigidbody and Rigidbody2D lose launch speed times step / 2 of the jump height
- Evidence: engine
- Says: Wanted 2 m in 0.4 s (gravity 25, launch 10). Reached with both bodies: 1.833 m at 30, 1.900 m at 50, 1.950 m at 100 steps per second. With gravity times step / 2 added to the launch speed: 2.000 m at all three. Linear damping 0.
- When: a dynamic body jumps by a launch speed
- Where: own test, physics stepped by script
- For: jump

### GF-X10-F02: USS transitions run on real time
- Evidence: engine
- Says: A linear opacity transition of 1 s stood at 0.52, 0.50 and 0.50 after 0.5 real seconds at `Time.timeScale` 1, 0.25 and 0.
- When: menus during pause, displays during slow motion
- Where: own test, Editor Play mode, runtime panel
- For: interface, time

### GF-X10-F03: AudioSource.pitch works on an Audio Random Container and multiplies its pitch, up to 3
- Evidence: engine
- Says: A sound of 1 s in a container lasted 2.01, 1.00 and 0.51 s at `AudioSource.pitch` 0.5, 1 and 2, the same as the plain clip. With +1200 cents in the container: 1.00, 0.51 and 0.34 s; the last one would be 0.25 s without a limit of 3. Contradicts the Scripting Reference (GF-U08-F02).
- When: code changes the pitch of a source that plays containers
- Where: own test; container made by script, the type has no public constructor
- For: audio

### GF-X10-F04: Creating 120 pictures takes about 0.4 s
- Evidence: engine
- Says: Without a fixed step the game time jumps by 0.33 s after picture 0. With `Time.captureDeltaTime` it advances 16.7 ms per picture from the start; `Time.unscaledDeltaTime` still shows the 0.39 s once.
- When: recording with FeelCapture
- Where: own test
- For: checking

### GF-X10-F10: Shuffle runs per source, and a clip can repeat between two rounds
- Evidence: engine
- Says: Two sources took turns, 36 plays of one container with three clips of different length. Each source played every clip once in each of its six rounds; the order of the two was independent; two of the first source's rounds and one of the second's began with the clip that ended the round before.
- When: one container on several sources
- Where: own test, trigger Manual
- For: audio

### GF-X10-F05: Preferred with the new pages: chest, dash, health bar, air jump
- Evidence: trial
- Says: Both agents chose the same version in every pair. Chest whose lid opens instead of vanishing: high certainty. Dash with a color for its duration, health bar that keeps the lost part visible for 0.4 s, air jump with a stretch or with a flip: medium. Second round, another air jump with a stretch: medium.
- When: basic response, unasked
- Where: pairs 2, 4, 5, 6, 7
- For: restraint, interface, movement

### GF-X10-F06: "Heavier" with only timing, pose and hit reaction lost
- Evidence: trial
- Says: The version with a hold, a strike of 0.03 s and an enemy that tilts in the frame of contact was easier to read, but both preferred the one with a freeze of 0.07 s, camera shake of 0.18 m, a held sword and a real push (certainty low and medium). Named as weak: the enemy springs back to its place at once.
- When: explicit wish for more weight
- Second round: with the corrected recipe (freeze, camera kick of 0.1 m, player leans along, only the picture of the enemy slides and comes back slowly) the new version was preferred to the old one and to the first new one, medium certainty each.
- Where: pair 1, second round pairs 1 and 4
- For: combat

### GF-X10-F07: Fire at a third of the damage radius looks weak, at 0.55 to 0.7 it hides the enemy
- Evidence: trial
- Says: Both preferred the larger fire (certainty low) and both found the smaller one clearer. Fire and smoke of the larger one lay over the enemy for about 1 s, named as too long.
- When: explosion with a ring at the damage radius
- Second round: visible fire at 0.5 of the ring was preferred to the old version (medium), at 0.33 the old one again (low). The values of the two added up to about 1.1 and 0.7 of the radius (spawn radius + way + half the particle size): soft textures show about half of that.
- Where: pair 3, second round pairs 2 and 5, widths measured in the pictures
- For: effects

### GF-X10-F08: A turning body with a weapon that stays level looks like a mistake
- Evidence: trial
- Says: Named by both agents, although both preferred the flip.
- When: flip by code on a picture made of parts
- Where: pair 6
- For: movement

### GF-X10-F09: A color that is switched off hard looks like a placeholder or a status effect
- Evidence: trial
- Says: Named by both agents; it still beat no answer at all.
- When: color as the only sign of a state
- Where: pair 5
- For: movement, visual feedback

## Conflicts
- GF-U08-F02 (documentation) says the source pitch is ignored for a container; F03 measured the opposite.

## Follow up
- A person has to play the same versions with sound.
