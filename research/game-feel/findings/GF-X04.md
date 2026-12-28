# GF-X04: Game Accessibility Guidelines (flicker, camera motion, VR sickness, haptics, sound, timing), gameaccessibilityguidelines.com, n.d.

- Source: https://gameaccessibilityguidelines.com/full-list/ and the entry pages linked there
- Read: full list; entry pages on flicker, controller/camera movement, VR sickness, haptics
- Kind: guideline
- Checked against the original: no

## Findings
### GF-X04-F01: Flicker and pattern limits to stay under
- Evidence: practice
- Says: Avoid flash sequences over 5 s, more than 3 flashes per second over 25 % or more of the screen, moving repeated patterns over 25 % and static ones over 40 %. Repeated means more than 5 moving or 8 static high-contrast stripes. A flash includes hard cuts and changes to or from red. VR fills more of the view, so avoid these there altogether.
- When: typical screen viewing; not a safety guarantee
- Where: "Avoid flickering images and repetitive patterns"
- For: particles, ui, accessibility

### GF-X04-F02: Name the setting after the effect, never "epilepsy safe"
- Evidence: practice
- Says: Call it e.g. screen flash effects or effects intensity; no setting can remove seizure risk.
- When: options menu wording
- Where: same entry
- For: ui, accessibility

### GF-X04-F03: Every mismatch between control movement and camera movement can be disabled
- Evidence: practice
- Says: Sources: weapon or walk bob, motion blur, chromatic aberration, mouse smoothing, shake, tilt, and the view turning without input. Each added mismatch raises the risk of players being unable to play.
- When: first and third person, most of all VR
- Where: "Avoid (or provide option to disable) any difference between controller movement and camera movement"
- For: camera, accessibility

### GF-X04-F04: Haptics get a toggle and a strength slider, per purpose if purposes differ
- Evidence: practice
- Says: Separate settings for informative and ambient rumble, like separate audio volumes. A system-wide switch does not replace the in-game one. Rumble can aggravate repetitive strain injuries.
- When: any haptics
- Where: "Include toggle/slider for any haptics"
- For: haptics, accessibility

### GF-X04-F05: Separate volumes, distinct sounds, visual duplicate for important audio
- Evidence: practice
- Says: Provide separate volume or mute for effects, speech and music; no essential information by sound alone; key objects and events sound distinct; a stereo/mono toggle; captions or visuals for significant background sounds.
- When: all games
- Where: full list, hearing and vision entries
- For: audio, accessibility

### GF-X04-F06: Game speed option, no essential precise timing, self-paced text, 0.5 s input cool-down
- Evidence: practice
- Says: Listed guidelines: adjustable game speed; alternatives to precise timing (pause-and-act, skip); text advances at the player's pace; optional 0.5 s post-acceptance delay against accidental repeats; alternatives to holding and mashing.
- When: the cool-down is for menu-style repeat inputs, not a default for combat
- Where: full list
- For: input, accessibility, genre

### GF-X04-F07: VR comfort basics
- Evidence: practice
- Says: Offer teleport and 30 degree snap turn; camera follows the head; reduce peripheral view while moving; give a fixed frame and a constant horizon; minimize acceleration; hold a constant frame rate (60 to 90 fps depending on platform) and under 20 ms latency; no motion blur. Ship comfort mode as default if a design conflicts with it.
- When: VR
- Where: "Avoid VR simulation sickness triggers"
- For: camera, accessibility

## Conflicts
- 25 % area here against about 20 % in XAG 118 (GF-X02).

## Follow up
- OFCOM guidance on flashing images and regular patterns.
