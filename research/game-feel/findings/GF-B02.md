# GF-B02: The Illusion of Life: Disney Animation, Frank Thomas and Ollie Johnston, year unsure (not seen on the pages read)

- Source: Book: The Illusion of Life: Disney Animation (publisher and edition not checked)
- Read: whole chapter 3 (principles of animation, about pp. 47-70); effects section (about pp. 251-259); weight pages (about pp. 346-350); timing with beats (about pp. 290-291); sound sync and dialogue rules (about pp. 461-464); Pluto notes in the appendix (about pp. 541-544). All other chapters only skimmed by keyword search. Not read: story, character design, studio history.
- Kind: book
- Checked against the original: no (OCR text of a scan; page numbers are approximate)

Frame counts below are film frames at 24 pictures per second (1 frame = 41.7 ms). They are start values. Notes marked "Games:" are this reader's transfer, not the book's.

## Findings

### GF-B02-F01: Squash and stretch keeps volume constant
- Evidence: practice
- Says: A deformed shape may flatten or lengthen but must keep its apparent volume, like a partly filled sack. Rigid objects do not deform; living forms do. Without it motion looks stiff.
- When: Organic or elastic things. Not rigid props. Games: scale one axis up and the others down, on a visual child, never on the collider. Costs no input time, so it fits interactive motion as it is.
- Where: ch. 3, pp. 47-50
- For: animation, ui, rewards

### GF-B02-F02: Anticipation tells the viewer what comes next, down to a change of expression
- Evidence: practice
- Says: A move in preparation (crouch, draw back, raised arm) precedes each major action so the viewer expects it; without it actions read as abrupt and weak. Its size can range from a facial change to the whole body. A surprise works only if something else was anticipated.
- When: Actions the viewer must read, such as enemy attacks and hazards. Games: on player input a long wind-up delays the answer; see GF-B03 for 1-3 frame anticipation.
- Where: ch. 3, pp. 51-53
- For: animation, combat, input

### GF-B02-F03: Staging: show one idea at a time and test it in silhouette
- Evidence: practice
- Says: Present one action so it cannot be misread, then the next. Camera distance fits the action (no close shot for a kick, no long shot for a face). A pose should read as a flat silhouette: keep hands away from face and body. Nothing else moving should compete with it.
- When: Telegraphs, pickups, reward moments, UI attention. Restraint: a second effect at the same moment weakens the first.
- Where: ch. 3, pp. 53-56
- For: camera, ui, particles, combat, orchestration

### GF-B02-F04: Parts stop at different times (follow through, overlapping action)
- Evidence: practice
- Says: Appendages keep moving after the body stops; body parts arrive one after another, with the parts that show the feeling stopping first and the rest settling a few frames later; loose flesh and cloth move slower than the skeleton. The ending after an action often says more about weight and character than the action.
- When: After the gameplay-relevant pose. Games: secondary bones, springs or additive layers that a new input may cut; they must not lock the character. Fits interactive motion as it is.
- Where: ch. 3, pp. 59-62
- For: animation, movement, camera, ui

### GF-B02-F05: A moving hold keeps a pose alive; 8-16 frames is enough to read it
- Evidence: practice
- Says: A pose held for about 8-16 frames (333-667 ms) lets the viewer take it in. A frozen drawing looks flat, so the hold drifts from the pose to a slightly stronger version of it.
- When: Victory poses, reward cards, idle after an impact. Games: never gate input on the hold.
- Where: ch. 3, pp. 61-62
- For: animation, ui, rewards

### GF-B02-F06: Slow in and slow out; too much of it looks mechanical
- Evidence: practice
- Says: Most in-between pictures sit near the two key poses with one fleeting picture between them, so the eye sees the poses and the character snaps between them. Overusing it gives a mechanical result.
- When: Pose changes and UI transitions. Games: ease-in on the start of a player-driven move delays visible response; ease-out alone keeps the first frame large (reader's inference).
- Where: ch. 3, pp. 62-63
- For: animation, ui, input

### GF-B02-F07: Living things move on arcs; straight interpolation destroys the action
- Evidence: practice
- Says: Most organic motion follows a curved path. In-betweens placed halfway on a straight line between poses flatten the movement. A hit or throw may be straight, while its start sweeps in on an arc and its follow through curls.
- When: Characters, thrown items, flying UI pickups. Not machines. Check that runtime blends and tweens do not cut the arc.
- Where: ch. 3, pp. 62-64
- For: animation, ui

### GF-B02-F08: A secondary action stays subordinate and happens before or after the main move
- Evidence: practice
- Says: A side action (wiping a tear while turning) supports the main idea; if it dominates it is wrong. A change of expression placed in the middle of a large move goes unnoticed.
- When: Layering feedback: put the detail before or after the big motion, not inside it.
- Where: ch. 3, pp. 64-65
- For: orchestration, animation, rewards

### GF-B02-F09: Duration alone changes meaning
- Evidence: practice
- Says: The same two head poses read as a violent blow with no in-between, as a tic with one, and as ever calmer actions (an order, an invitation, considering, stretching) as more in-betweens are added up to ten. Contrast of fast, short moves with smooth ones keeps motion from getting monotonous.
- When: Choosing clip and tween lengths: decide the meaning first, then the duration.
- Where: ch. 3, pp. 57-58, 64-65
- For: animation, ui, combat

### GF-B02-F10: Animate every frame where the camera or the contact point moves
- Evidence: practice
- Says: One drawing per two frames (12 per second) passes for most normal action, but very fast actions, accents and any shot with a moving camera need all 24, or the character jitters or slides against the background.
- When: Games: stepped or low-rate character animation under a smoothly moving camera or moving platform. Root and camera update every rendered frame.
- Where: ch. 3, pp. 65-66
- For: animation, camera

### GF-B02-F11: Exaggerate the essence while keeping it believable
- Evidence: taste
- Says: Make the chosen feeling or event stronger (sadder, wilder) rather than adding distortion; what reads as fake is rejected. Real-looking traced motion tends to read as weak or stiff.
- When: Amount depends on the style of the game.
- Where: ch. 3, pp. 65-66
- For: animation, combat, genre

### GF-B02-F12: Weight shows in the effort to start, stop and turn
- Evidence: practice
- Says: A heavy object rolls evenly and does not change speed or direction abruptly. Weight is read from how much it takes to move, stop or redirect it, shown by timing, arcs and squash; a turning character plants a leg out, leans and skids.
- When: Heavy characters and props. Conflicts with instant direction change on a responsive controller: keep velocity crisp and put the weight into lean, plant and settle layers (reader's inference).
- Where: about pp. 346-350
- For: movement, animation

### GF-B02-F13: A heavier character needs more anticipation, deeper recovery and longer cycles
- Evidence: start value
- Says: For a heavy dog the notes ask for more anticipation before run and jump, more stretch and recovery on landing, and a run cycle half again as long as a light dog's. A very fast reaction must skip the slow anticipation and show the weight afterwards.
- When: Scaling one move set across light and heavy units. In games the last sentence is the usual case for player input.
- Where: appendix, about pp. 541-544
- For: movement, animation, combat

### GF-B02-F14: Contact time signals the kind of impact
- Evidence: start value
- Says: A bouncing ball touches the ground for one frame (42 ms); a man landing and jumping again stays for 6-8 frames (250-333 ms).
- When: Landing and bounce feedback. Games: the chain-jump window must accept input during the contact, not after it (reader's inference).
- Where: about p. 290
- For: movement, animation

### GF-B02-F15: Picture should lead its sound slightly, with no fixed number
- Evidence: practice
- Says: Animators found accents looked on the beat when the action was 3 frames (125 ms) ahead of the sound; a lead of 3-4 frames for dialogue accents, 4-5 for strong ones and 1-2 for soft ones. The same studio reports a scene where 3 frames failed and another that needed 8: they shift until it matches.
- When: Pre-made sequences. Games: the lead is a film finding; at minimum do not let the hit picture trail its sound, and account for device audio latency (reader's inference).
- Where: about pp. 461-464
- For: audio, animation, evaluation

### GF-B02-F16: Water, smoke and rain are designed, not copied; vary speed and size across the mass
- Evidence: practice
- Says: Water was the hardest effect: it was reduced to a design built from study of real footage. If every part of a large body moves by the same amount at the same speed it forms a rhythm that kills realism. Bubbles must move as if full of air, however good their colour is.
- When: Water, smoke and particle systems: randomize speed, size and phase; check motion before rendering.
- Where: about pp. 257-258
- For: environment, particles

### GF-B02-F17: Effects scale the scene, ground the character and stay under the main action
- Evidence: practice
- Says: Without a contact shadow characters appear to float however much weight is animated in. Large bubbles around a small figure gave the sea its scale. Effects artists are warned that a showy splash can destroy the character animation it accompanies.
- When: Always keep a contact shadow on jumpers. Tone effects down where they compete with a character or telegraph.
- Where: about pp. 252-255
- For: particles, environment, movement

## Conflicts
- Long anticipation before every major action versus instant answer to player input (compare GF-B03 invisible anticipation).
- Weight by slow start and stop versus tight controls.
- Sync lead: 3 frames here; GF-B03 says level first, then 1-3 frames as judged.
- Squash and stretch everywhere; GF-B03 warns that much of it looks like rubber.

## Follow up
- Skimmed only chapters on acting, live action reference and staging in layout; low expected value for runtime rules.
