# GF-X02: Xbox Accessibility Guidelines 117 (visual distractions and motion) and 118 (photosensitivity), Microsoft, 2023

- Source: https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-117-visual-distractions-motion and /xag-118-photosensitivity
- Read: whole
- Kind: guideline
- Checked against the original: current pages compared with the archive copies on Microsoft Learn; limits agree

## Findings
### GF-X02-F01: Camera shake, head bob, weapon sway and motion blur need an off switch, better a slider
- Evidence: practice
- Says: Avoid these effects or let players reduce or disable them; avoid repetitive side-to-side or up-and-down movement that is not core gameplay. Shipped examples use 0 to 100 % sliders.
- When: camera and screen effects not caused by the player
- Where: XAG 117, implementation guidelines
- For: camera, accessibility

### GF-X02-F02: Camera settings players need
- Evidence: practice
- Says: Adjustable field of view, separate horizontal and vertical sensitivity, a switch for automatic camera movement such as auto-centering, and a choice of first or third person.
- When: 3D games with a player-controlled camera
- Where: XAG 117
- For: camera, input, accessibility

### GF-X02-F03: Moving or blinking decoration on screens with text can be paused, hidden or disabled
- Evidence: practice
- Says: Animated menu backgrounds, blinking and auto-updating content next to text get a pause, stop or hide control. Background motion during active gameplay is outside this rule; an adjustable opaque plate behind gameplay text helps there.
- When: UI screens with text or key information
- Where: XAG 117
- For: ui, accessibility

### GF-X02-F04: Flash limit: about 3 flashes per second over about 20 % of the screen
- Evidence: practice
- Says: A flash is a luminance change of 10 % of white with the darker state below 0.8. Failure: more than about three per second on about 20 % or more of the screen; weaker flashing can also fail if it lasts long. Fix by lowering contrast, rate or size. Reducing risk, not a medical guarantee.
- When: all games, including those without intended flashing; test them all
- Where: XAG 118, luminance flash failure
- For: particles, ui, camera, accessibility

### GF-X02-F05: Saturated red flashes have their own, lower threshold
- Evidence: practice
- Says: Applies when one extreme has R/(R+G+B) of 0.8 or more; a flash is a change of more than 20 in (R-G-B) x 320. Same about 3 per second and about 20 % area. Desaturate the red first.
- When: damage flashes, warning vignettes, explosions
- Where: XAG 118, red flash failure
- For: combat, ui, particles, accessibility

### GF-X02-F06: High-contrast stripe patterns over a large area also fail
- Evidence: practice
- Says: Alternating bands with more than 10 % contrast difference covering about 20 % or more of the screen. Lower contrast or shrink.
- When: textures, transitions, shader effects
- Where: XAG 118, spatial pattern failure
- For: particles, environment, accessibility

### GF-X02-F07: Remove triggers from the content; a warning screen is not the fix
- Evidence: practice
- Says: Microsoft prefers removing risky content over splash warnings, because players often do not know they are sensitive. It names the Harding FPA test as a tool.
- When: all releases
- Where: XAG 118, overview and resources
- For: accessibility, evaluation

## Conflicts
- Area threshold differs: about 20 % of the screen here, 25 % in gameaccessibilityguidelines (GF-X04), 25 % of a 10 degree field in WCAG (GF-X06).

## Follow up
- Harding FPA, https://www.hardingfpa.com/
