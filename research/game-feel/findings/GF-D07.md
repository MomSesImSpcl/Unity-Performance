# GF-D07: Hitlag (community documentation of Smash formulas), SmashWiki, n.d.

- Source: https://www.ssbwiki.com/Hitlag
- Read: whole (through a summarizing fetch)
- Kind: survey (community datamining, not first-party)
- Checked against the original: no

## Findings
### GF-D07-F01: Ultimate: frames = floor((damage x 0.65 + 6) x modifiers), capped at 30
- Evidence: experimental
- Says: Community formula, floored in stages. Electric 1.5x, shield 0.67x, crouch cancel 0.67x (cap 20 for that victim). Extra reduction applies with many players. A 15 percent hit gives about 15 frames at 60 fps.
- When: Reference shape for a damage-scaled freeze, not a rule.
- Where: Ultimate section
- For: combat

### GF-D07-F02: Melee used floor(damage / 3 + 3) frames, cap 20
- Evidence: experimental
- Says: The same 15 percent hit gives 8 frames. The division sign was lost in the fetch: unsure.
- When: Shows that series values grew between titles.
- Where: Melee section
- For: combat

## Conflicts
- None.

## Follow up
- None
