# GF-D12: Enemy attack anatomy and feel thresholds (Dark Souls 3 analysis), author not noted, n.d.

- Source: https://www.gamedeveloper.com/game-platforms/anatomy-of-an-enemy-attack-in-dark-souls-3
- Read: whole (through a summarizing fetch)
- Kind: survey (outside analyst measuring a shipped game, not FromSoftware)
- Checked against the original: no

## Findings
### GF-D12-F01: An attack is telegraph pose, transition, short active window, end pose, recovery
- Evidence: experimental
- Says: Hitbox often active only 2 to 4 frames; the recovery to idle is the player's opening.
- When: Readable melee.
- Where: phases
- For: combat, animation

### GF-D12-F02: Leave at least about 340 ms from attack signal through the hit
- Evidence: start value
- Says: Longer for unfamiliar moves; few shorter for difficulty. End pose at least 240 ms when used as bait, 170 ms before return. Medium roll invincibility 433 ms from its first frame.
- When: Observed in Dark Souls 3; the opening pose adds warning before this.
- Where: timing section
- For: combat

### GF-D12-F03: Input response under 100 ms feels tight, around 200 ms sluggish
- Evidence: experimental
- Says: Cites Mick West: 50-100 ms tight, over 100 ms noticeable; the author measured about 60-100 ms in the game.
- When: General target; depends on frame rate and display.
- Where: response section
- For: input, evaluation

## Conflicts
- None found.

## Follow up
- Mick West, response lag articles
