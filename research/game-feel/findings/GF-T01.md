# GF-T01: Juice It or Lose It, Martin Jonasson and Petri Purho, 2012

- Source: https://www.gdcvault.com/play/1016487/juice-it-or-lose
- Read: whole (automatic transcript of a recording)
- Kind: talk
- Checked against the original: GDC Vault listing (title, speakers, GDC Europe 2012, Independent Games Summit). A search result says the recording also circulates from a 2012 Nordic Game Indie Night; unsure, page not opened, and unsure which recording the transcript is. Slides, demo code and video not compared.

## Findings
### GF-T01-F01: Juice is large, layered response to small input; it can be added without changing game rules
- Evidence: practice
- Says: Each event answers with several stacked channels (motion, scale, rotation, colour, sound, particles, shake). In the live Breakout demo every effect is added and toggled separately while the rules stay the same.
- When: Action feedback. The speakers claim it always improves a game; that is an unmeasured opinion.
- Where: introduction and demo
- For: orchestration

### GF-T01-F02: Smooth a value by moving it a fixed fraction of the remaining distance each step
- Evidence: start value
- Says: x += (target - x) * 0.1 every frame: fast at first, slowing near the target.
- When: Cheap follow or settle motion where no tween with a fixed duration is needed. As shown it is per frame, so its speed changes with frame rate.
- Where: tweening section
- For: animation, camera, ui

### GF-T01-F03: Tween position, rotation and scale with shaped curves and random start delays
- Evidence: practice
- Says: Spawning blocks fall in with ease-out, overshoot or bounce curves instead of linear motion. A small random delay per object breaks the lockstep.
- When: Level intros, lists, spawns. Game state does not wait for the look.
- Where: tweening section
- For: animation, ui

### GF-T01-F04: Squash, stretch, flash and wobble tied to state and impacts
- Evidence: practice
- Says: Stretch the paddle from its offset to the pointer and the ball from its velocity; on impact scale the ball up and ease back, flash it white, let it wobble, and give the other blocks and the lines a small bounce. Stretch reads better on a round shape and with gravity.
- When: Visual children only; collision shapes are not discussed.
- Where: squash and stretch section
- For: animation

### GF-T01-F05: Sound is the cheapest large gain
- Evidence: practice
- Says: Two circles crossing look as if they pass through each other without sound and as if they bounce with an impact sound. Separate sounds for wall, block and paddle plus music turn the bare demo into something that feels like a game.
- When: Every interaction with a gameplay meaning.
- Where: sound section
- For: audio

### GF-T01-F06: Destroyed objects should leave visibly, and stay distinct from live ones
- Evidence: practice
- Says: A hit block is pushed away by the ball, spins, falls and shatters instead of vanishing; particles and a ball trail are added. Darken debris so it cannot be mistaken for live blocks.
- When: Readability rule applies whenever debris stays on screen.
- Where: particles section
- For: particles, animation

### GF-T01-F07: Small personality cues carry a lot for little work
- Evidence: taste
- Says: Eyes that blink and track the ball, and a mouth that reacts to where the ball is, turn a paddle into a character.
- When: Only where the tone allows it.
- Where: last section
- For: animation, environment

### GF-T01-F08: Screen shake is strong; add it with care
- Evidence: taste
- Says: A short shake on ball hits makes a light ball feel heavy; raising it soon dominates the screen.
- When: Impacts. No values given.
- Where: particles and screen shake section
- For: camera

## Conflicts
- The claim that juice always helps conflicts with restraint: GF-T03 (too much shake is bad), GF-T05 (shake causes simulation sickness, needs a setting).
- The demo speakers note the full effect stack still hurts the frame rate of their demo.
- The per-frame fraction is frame-rate dependent; see GF-T03-F06.

## Follow up
- Demo source code, reported by a secondary page as github.com/grapefrukt/juicy-breakout (unsure, not opened).
- Steve Swink, "Game Feel" (book).
- Folmer Kelly, "Don't Juice It or Lose It" (GDC Europe counter-talk, seen only in search results).
