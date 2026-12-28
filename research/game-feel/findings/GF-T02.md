# GF-T02: The Art of Screenshake, Jan Willem Nijman (Vlambeer), 2013

- Source: https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games
- Read: whole (automatic transcript, including audience questions)
- Kind: talk
- Checked against the original: Game Developer article of January 2014 (title, speaker, Control Conference Amsterdam, November 2013, INDIGO Classes, about 30 tweaks, 33 % explosion chance, camera kick). The video was not compared. The step order and the 20 ms pause rest on the transcript alone.

## Findings
### GF-T02-F01: The steps in order, each added to a running action platform shooter
- Evidence: practice
- Says: 1 basic animation and sound; 2 lower enemy health; 3 higher fire rate; 4 more enemies; 5 bigger bullets; 6 muzzle flash (a circle as the bullet's first frame); 7 faster bullets; 8 less accuracy (spread); 9 impact effects on walls and enemies; 10 enemy hit reaction (white flash, changed pose); 11 enemy knockback; 12 corpses stay; 13 smoothed camera follow; 14 camera shifted ahead toward where the player shoots; 15 screen shake; 16 player knockback from shooting; 17 short pause on impact; 18 gun sprite lags behind the character; 19 gun kicks back; 20 strafing (keep facing while walking back); 21 shell casings stay; 22 more bass in sounds; 23 triple shot; 24 random enemy explosions; 25 faster enemies; 26 more enemies; 27 even higher fire rate; 28 camera kick; 29 bigger explosions; 30 lingering smoke; 31 meaning: enemies can kill the player, with game over.
- When: Fast action shooters. Several steps (health, fire rate, enemy count, spread, strafe, knockback, death) change gameplay, not just presentation. Numbering is this file's, not the speaker's.
- Where: whole talk
- For: combat, camera, particles, audio, orchestration, genre

### GF-T02-F02: Pause the game very briefly on impact
- Evidence: start value
- Says: About 20 ms when an enemy is hit, and also on death. The speaker's untested theory: it goes unnoticed but gives the player time to register the moment.
- When: Moments that should carry weight. No upper bound or rule for rapid fire given.
- Where: "sleep" step
- For: combat

### GF-T02-F03: Camera kick opposes the shot, on top of shake
- Evidence: practice
- Says: The camera jumps back opposite to the firing direction instead of only shaking randomly.
- When: Directional impulses such as gunfire.
- Where: camera kick step
- For: camera, combat

### GF-T02-F04: Frame where the action is, not where the player is
- Evidence: practice
- Says: In a shooter, shift the camera toward the aim or facing direction. In Luftrausers it also dips near water and drifts toward the centre of incoming bullets, hinting at off-screen threats.
- When: The player acts on things ahead of them.
- Where: camera steps
- For: camera

### GF-T02-F05: Permanence records what happened
- Evidence: taste
- Says: Corpses, casings, debris and smoke remain, props react to missed shots, and returning players can read where fights took place.
- When: The speaker assumes hardware keeps any amount for free; that needs a budget in a real project.
- Where: permanence steps
- For: environment, particles

### GF-T02-F06: Give the fire button a cost so pressing it is a choice
- Evidence: practice
- Says: Knockback that slows forward movement and facing lock while firing give reasons to release the button; knockback also lets the player hover by shooting.
- When: Games with a fire button that would otherwise be held forever.
- Where: player knockback and strafing steps
- For: combat, movement

### GF-T02-F07: Offer a screen shake off switch and test on fresh players
- Evidence: practice
- Says: Nuclear Throne got a disable option because some players felt very nauseous. Developers get used to shake and keep raising it; watch other people play.
- When: Any game with shake.
- Where: questions
- For: accessibility, camera, evaluation

### GF-T02-F08: A player can feel strong while scoring badly
- Evidence: practice
- Says: Luftrausers aimed for every player to feel powerful from the start, independent of skill and score; steering was tuned for a long time.
- When: Arcade action meant to be accessible.
- Where: questions
- For: genre, input

## Conflicts
- The claim that nearly every game, puzzles included, gains from shake conflicts with GF-T05 (mistake 43) and GF-T03 (restraint).
- A third-party anecdote about fixing a weak gun with a 12 dB bass boost is hearsay; treat as anecdote, not a value.
- The pause is given as about 20 ms, barely more than one frame at 60 FPS.

## Follow up
- GF-T01 (Jonasson, Purho).
- Jonatan "Cactus" Soderstrom, IGS 2009 talk on making games feel good.
