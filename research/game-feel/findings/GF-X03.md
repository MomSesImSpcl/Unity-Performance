# GF-X03: Xbox Accessibility Guidelines 107 (input) and 116 (time limits), Microsoft, 2023

- Source: https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107 and /116 (current copies at https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-107-input and /xag-116-time-limits)
- Read: whole (archive copies)
- Kind: guideline
- Checked against the original: no

## Findings
### GF-X03-F01: Mashing, long holds and two-button chords need an alternative or a bypass
- Evidence: practice
- Says: Avoid QTE-style repeated presses, holds required before input registers, and simultaneous presses. Where kept, offer a less demanding input (hold instead of tap, toggle) or let the player skip.
- When: gameplay and menus
- Where: XAG 107, implementation guidelines
- For: input, accessibility

### GF-X03-F02: Activate UI on release, allow cancel by sliding off; gameplay may act on press
- Evidence: practice
- Says: Pointer and touch controls fire on the up event so a mistaken press can be cancelled. Actions for which the down event is essential (shooting, instrument play) are exempt.
- When: clicks and touch
- Where: XAG 107, single-pointer guidance
- For: input, ui

### GF-X03-F03: Full remapping, digital fallback for analog, sensitivity range of at least 50 % each way
- Evidence: practice
- Says: All controls remappable with prompts that show the new binding; everything works with digital input; per-control analog sensitivity adjustable at least 50 % above and below default; no mechanic requires two sticks.
- When: all games
- Where: XAG 107
- For: input, accessibility

### GF-X03-F04: Default touch targets: 15 mm on phones, 24 mm on tablets
- Evidence: start value
- Says: Square side or diameter, scaled with DPI, spaced against accidental hits; let players move and resize them.
- When: touch games, default layout
- Where: XAG 107, mobile guidelines
- For: input, ui

### GF-X03-F05: Time limits on UI are adjustable up to 10x or removable; core gameplay timers are exempt
- Evidence: practice
- Says: For UI timers: change before encountering up to at least 10x the default, or turn off, or warn at least 20 s before expiry with a simple extend action usable at least 10 times. On-screen duration of tutorials, dialogue and notifications is adjustable to at least 10x, or they wait for input.
- When: not race clocks, match timers or multiplayer lobby countdowns
- Where: XAG 116
- For: ui, accessibility, rewards

## Conflicts
- "Activate on release" conflicts with lowest-latency advice for gameplay; XAG itself exempts essential down events.

## Follow up
- XAG 108 (difficulty options).
