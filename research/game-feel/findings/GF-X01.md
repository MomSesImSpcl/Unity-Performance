# GF-X01: Xbox Accessibility Guidelines 103 (additional channels) and 110 (haptic feedback), Microsoft, 2023

- Source: https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-103-additional-cues and /xag-110-haptic-feedback (archive copies under https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/103 and /110)
- Read: whole (archive copies; XAG version 3.2)
- Kind: guideline
- Checked against the original: no

## Findings
### GF-X01-F01: Every gameplay-critical visual or audio cue needs at least one other sensory channel
- Evidence: practice
- Says: Critical visuals get a second sense (spatial audio, haptics, narration); critical sounds get a visual that shows type and direction. Two visual encodings (shape plus position) are still one sense and are not enough for blind players.
- When: information whose miss has a negative consequence (incoming fire, damage, objectives). Not required for decoration.
- Where: XAG 103, implementation guidelines
- For: accessibility, audio, ui, combat, orchestration

### GF-X01-F02: Haptics are never the only carrier of information
- Evidence: practice
- Says: Pair haptics with visual and audio indicators. Mouse, adaptive controllers and players who switch vibration off receive nothing.
- When: always
- Where: XAG 103 notes; XAG 110 overview and guidelines
- For: haptics, accessibility

### GF-X01-F03: Offer haptics off and a strength setting
- Evidence: practice
- Says: Players must be able to disable vibration and adjust intensity below the default. Some find it distracting or painful (sensory processing disorders, chronic pain).
- When: any game that uses haptics
- Where: XAG 110, implementation guidelines
- For: haptics, accessibility

### GF-X01-F04: Color alone never carries information; color-coded meaning should be configurable
- Evidence: practice
- Says: Add shape, pattern, icon or text. Where color is the primary code (team, rarity), let players pick presets or, better, free colors. A greyed-out disabled control also needs a second signal such as a lock icon or text.
- When: critical content coded by color
- Where: XAG 103, implementation guidelines
- For: accessibility, ui, rewards

### GF-X01-F05: Text-only dialogue names the speaker and where they are
- Evidence: practice
- Says: Dialogue without a voice track shows the speaker's name and an indication of their position relative to the player.
- When: text-only dialogue
- Where: XAG 103, last guideline
- For: ui, accessibility

## Conflicts
- None found.

## Follow up
- XAG 104 (subtitles and captions), XAG 105 (audio accessibility).
