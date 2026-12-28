# GF-D09: Recalling the Leviathan Axe, Vince Napoli, 2018

- Source: https://gamedeveloper.com/design/recalling-the-leviathan-axe
- Read: whole (through a summarizing fetch)
- Kind: first-party developer (author describes work on the shipped mechanic; role not confirmed in what was read: unsure)
- Checked against the original: no

## Findings
### GF-D09-F01: Cap the travel time of a returning weapon
- Evidence: practice
- Says: If the return at base speed would take more than 1.5 s, speed is raised to meet 1.5 s.
- When: Recall or homing actions over variable distance.
- Where: return
- For: combat, input

### GF-D09-F02: Keep pre-release delay tiny
- Evidence: practice
- Says: A 0.1 s wiggle before the axe breaks free sells resistance; the longer first version was cut because players found the return slow.
- When: Anticipation on a player-triggered action.
- Where: wiggle
- For: animation, input

### GF-D09-F03: Cut to the pose on recall and catch, with no blend
- Evidence: practice
- Says: Zero transition time on those key moments reads sharper and heavier.
- When: Impact moments only.
- Where: animation
- For: animation

### GF-D09-F04: Separate rumble for trigger, flight and catch
- Evidence: practice
- Says: Three distinct vibrations mark the phases.
- When: Multi-phase actions on a gamepad.
- Where: rumble
- For: haptics

## Conflicts
- None found.

## Follow up
- None
