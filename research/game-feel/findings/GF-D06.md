# GF-D06: Thinking About Hitstop (column, fan translation), Masahiro Sakurai, 2015

- Source: https://sourcegaming.info/2015/11/11/thoughts-on-hitstop-sakurais-famitsu-column-vol-490-1/
- Read: part 1, whole (through a summarizing fetch)
- Kind: first-party developer (unofficial translation)
- Checked against the original: no

## Findings
### GF-D06-F01: Hit stop scales with damage, with a per-attack modifier and a cap
- Evidence: practice
- Says: Attacker and victim freeze equally long; sweet spots get more, weak edges less, projectiles less, electric more. A maximum length matters for the strongest attacks.
- When: Smash series.
- Where: column 490
- For: combat

### GF-D06-F02: Do not lengthen hit stop much when third parties can act
- Evidence: practice
- Says: In free-for-all another player can walk into the freeze and attack, so length is restrained compared with one-on-one fighters.
- When: Multiplayer brawls, crowds.
- Where: column 490
- For: combat, multiplayer

### GF-D06-F03: Shake the model, not the hurtbox, and shrink the shake across the freeze
- Evidence: practice
- Says: Victim vibrates, attacker slightly; hurtboxes stay. Grounded characters shake sideways (vertical would push feet into the floor), airborne ones vertically. Amplitude starts large and decays over the known duration, and is larger when the camera is far.
- When: Any 2D or side-view hit stop.
- Where: column 490
- For: combat, animation, camera

### GF-D06-F04: Keep a little motion during the freeze
- Evidence: practice
- Says: The victim blends from the first flinch frame into a pain pose over 4 frames, and the attacker creeps slowly, then snaps back.
- When: Longer freezes, so they do not read as a stall.
- Where: column 490
- For: animation, combat

## Conflicts
- None found.

## Follow up
- Sakurai, Creating Games, hit stop videos (not read; no transcript seen)
