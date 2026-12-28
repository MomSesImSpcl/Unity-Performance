# GF-B03: The Animator's Survival Kit, Richard Williams, year unsure (not seen on the pages read)

- Source: Book: The Animator's Survival Kit (publisher and edition not checked)
- Read: selected pages of a 346-page scan; printed pages 1-2, contents, 35-39, 85-86, 90-91, 97, 110, 178, 180, 191, 214-215, 218, 223, 225, 228, 253, 258-259, 261, 264, 266, 272, 274-275, 277-278, 281-287, 292, 295, 297, 299, 301, 303, 310, 312. The dialogue, acting, animal and most walk pages were not read.
- Kind: book
- Checked against the original: page images read directly

Frame counts are at 24 per second (1 frame = 41.7 ms) and are start values. Notes marked "Games:" are this reader's transfer, not the book's.

## Findings

### GF-B03-F01: Timing is when things hit; spacing is where the pictures sit between
- Evidence: practice
- Says: The same 1 s move looks completely different with even spacing and with a gradual ease out and ease in. Positions cluster at the slow parts of an arc and spread at the fast parts.
- When: Every tween: choose duration and curve separately.
- Where: pp. 35-38
- For: animation, ui

### GF-B03-F02: A rigid shape with good spacing reads well; heavy squash looks like rubber
- Evidence: taste
- Says: A bouncing coin works without deformation if the spacing is right. A hard ball should not deform; overdone squash and stretch makes everything look like rubber.
- When: Hard props, realistic styles, restrained UI.
- Where: p. 39
- For: animation, ui

### GF-B03-F03: An anticipation of 1-3 frames adds snap and is felt, not seen
- Evidence: practice
- Says: Move in the opposite direction for only 1-3 frames (42-125 ms), often 1-2, before the action. It is too short to see but gives the action punch; it can also precede a normal anticipation.
- When: Fast reactions. Games: the main tool for keeping anticipation on player input; the first picture still changes immediately. Trigger gameplay on the input, not on the end of this pose.
- Where: pp. 283-284
- For: input, animation, combat

### GF-B03-F04: Full anticipation is opposite, usually slower than the action, and sets expectation
- Evidence: practice
- Says: Go the other way first (down before up, back before forward); the preparation is usually slower and less violent than the fast action. It tells the viewer what will happen, which also allows a surprise when something else follows.
- When: Enemy and boss telegraphs, charge attacks, scripted moments. Not on the player's basic verbs, where it adds latency.
- Where: pp. 274-275, 277, 281-282
- For: combat, animation, input

### GF-B03-F05: Anticipate, do it, show that it happened
- Evidence: practice
- Says: The result is a third phase of its own: a released bow vibrates and settles, a slingshot flops.
- When: Any hit, shot or confirm: give the aftermath its own feedback. Games: the aftermath must be cancellable.
- Where: pp. 274, 284
- For: combat, audio, particles, ui

### GF-B03-F06: A take is about 0.6-0.7 s and its extreme lasts 1-2 frames
- Evidence: start value
- Says: Reaction pattern: compress down, shoot up to an accent, settle. One studio timing runs 16 frames (667 ms) with the accent shown 2 frames; a shorter cartoon timing runs 14 frames (about 580 ms) with a jump straight from the squash to the extreme. The pose the viewer reads is the settled one.
- When: Surprise, damage flinch, UI pop. Games: peak scale or pose 40-80 ms, readable state after it.
- Where: pp. 285-287
- For: animation, ui, combat

### GF-B03-F07: A hard accent bounces back; a soft accent carries on
- Evidence: practice
- Says: Both accelerate into the accent pose. A hard hit then recoils about 4 frames (167 ms) from the extreme (or stops dead); a soft one continues in the same direction and eases out. The accent is felt on the extreme even though the eye keeps the end pose.
- When: Hard: impacts, button clicks, stamps. Soft: gentle menus, calm feedback.
- Where: p. 295
- For: animation, ui, combat

### GF-B03-F08: A snap needs one frame before it to lead the eye; its sound comes a frame after
- Evidence: start value
- Says: In a whip crack the snap is shown for 1 frame (42 ms), with one in-between before the impact so the eye follows, the sound placed 1 frame after the snap, and the thong slack on the next frame.
- When: Very fast strikes. Games: at high frame rates hold the impact pose for about 40 ms, not one rendered frame.
- Where: p. 301
- For: combat, audio, animation

### GF-B03-F09: Picture level with the sound or slightly ahead, never late
- Evidence: practice
- Says: Animate level with the sound, then judge; advancing the picture by 1, 2 or 3 frames (up to 125 ms) is often better, and 2 frames is a crude rule of thumb, not a law. A late picture is never better. For musical hits he names the 2-frame lead, and the editors' lead of a third of the beat (4 frames on a 12-frame beat), but prefers adjusting by eye.
- When: Speech, rhythm feedback, cutscenes. Games: never let the hit flash follow its sound.
- Where: pp. 272, 310, 312
- For: audio, animation

### GF-B03-F10: Gait reference: about 2 steps per second walking, 4 running
- Evidence: start value
- Says: A natural walk takes 12 frames per step (500 ms, 2 steps/s); a run or very fast walk 6 frames (250 ms); a very fast run 4 frames (6 steps/s); slow or tired gaits 16-24 frames per step.
- When: Matching footstep audio and clip speed to move speed.
- Where: p. 110
- For: movement, animation, audio

### GF-B03-F11: On a run the body rises at most about half a head
- Evidence: start value
- Says: Raise the body only a third to half a head height at the top of a run, never a whole head. Fast runs leave fewer pictures for body twist and head motion than walks.
- When: Run cycles and camera bob derived from them.
- Where: pp. 178, 180
- For: movement, animation, camera

### GF-B03-F12: A natural standing jump spends about 0.4 s before leaving the ground
- Evidence: start value
- Says: In a jump of about 1.5 s the crouch is lowest at frame 7 (250 ms) and the takeoff stretch comes around frames 11-12 (420-460 ms); landing absorbs into a deep crouch and recovers over about 10-14 frames. Loosening it adds more compression, stretch and delayed parts.
- When: Cutscenes and NPCs. Conflicts with player jumps, which must leave at once: keep only a 1-3 frame dip or play the crouch as an overlay (reader's inference).
- Where: pp. 214-215
- For: movement, input, animation

### GF-B03-F13: Parts stop in turn and each shows its own weight
- Evidence: practice
- Says: Whatever was moving tries to keep going (arms, head, hair, cloth), so a stop happens in pieces. A foot landing is followed by a weight shift rather than nothing. Delaying parts (head, arm) makes even a small turn lively.
- When: Secondary motion after movement ends or turns; cancellable.
- Where: pp. 228, 264
- For: movement, animation

### GF-B03-F14: Weight is shown by action: effort to move, turn and stop, and the body's counter-pose
- Evidence: practice
- Says: A heavy load lowers the body, keeps knees bent and feet wide and shuffling, and the load barely bobs. Lifting it needs an anticipation, a slow lift and a jerk free; throwing needs a second dip. A feather changes nothing in the body.
- When: Carry states, heavy weapons. Communicate weight with posture and camera where input must stay fast.
- Where: pp. 258-259, 264, 266
- For: movement, animation, combat

### GF-B03-F15: Material sets timing and shape of falls
- Evidence: practice
- Says: A leaf or paper drifts slowly in loops; cardboard leads with a corner and falls fast; mud goes straight to a flat shape with no in-betweens; a pebble gives a thin splash, a heavy rock a large one with a rebound column after impact and ripples that travel far.
- When: Debris, pickups, splash and impact effects.
- Where: p. 261
- For: environment, particles

### GF-B03-F16: Most motion arcs; straight lines give power
- Evidence: practice
- Says: Paths are mostly wave-like or figure-eight arcs, with wrist leading and hand dragging; limbs keep their length, so rotate them, do not interpolate end points. A short fast shot flies straight, a long one arcs.
- When: Use straight paths on purpose for thrusts and short projectiles. In engine blends, interpolate rotations.
- Where: pp. 90-91
- For: animation, combat

### GF-B03-F17: The breakdown pose between two keys gives character; off-centre beats halfway
- Evidence: practice
- Says: A middle pose placed exactly halfway is correct but dull; bias it toward the start or end, or move it elsewhere. Used without restraint it produces busy, over-animated motion; a settling hand often wants the plain in-between.
- When: Animation curves and tweens; keep calm settles plain.
- Where: pp. 218, 223, 225
- For: animation, ui

### GF-B03-F18: Shake by interleaving two offset motion paths
- Evidence: practice
- Says: A vibration is built by alternating frames from two slightly offset copies of one move; plain back-and-forth looks mechanical and improves with varied spacing.
- When: Trembling, charge-up, stagger. Games: alternate offsets on top of the base motion instead of pure noise.
- Where: pp. 297, 299
- For: animation, ui, camera

### GF-B03-F19: Very fast exits can be shown by what is left behind
- Evidence: practice
- Says: Drawn speed lines began as a painted transparent blur and became a cliche as black lines; an alternative is to remove the subject and leave a few small objects or bubbles along its path.
- When: Dashes, teleports, pickups vanishing.
- Where: p. 97
- For: particles, movement

## Conflicts
- "Use big anticipation" (quoted from a mime, p. 274) conflicts with responsive input; the 1-3 frame form and GF-B02 notes on fast reactions are the way out.
- Squash and stretch: restraint here, heavier use in GF-B02.
- Sound sync: GF-B02 reports 3 frames as usual; here level first.

## Follow up
- Preston Blair, How to Animate Film Cartoons (named p. 2, not read).
