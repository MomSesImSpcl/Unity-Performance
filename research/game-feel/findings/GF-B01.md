# GF-B01: Game Feel: A Game Designer's Guide to Virtual Sensation, Steve Swink, 2009

- Source: Book: Morgan Kaufmann (Elsevier), 1st edition, 2009, ISBN 978-0-12-374328-2
- Read: whole (introduction and chapters 1 to 19; index skipped; figures only through their captions, the playable examples were not run)
- Kind: book (author is a working game designer; almost no controlled player data)
- Checked against the original: numbers and page references were read in the book text. Three claims were compared with outside sources, listed under "Checked outside the book".
- Origin of each number is given in the Evidence line: `author's reading` = the author derived it from playing, from rebuilt clones or from his own tuning, without stated method or error; `cited` = he takes it from a named source; `opinion` = his judgement.

Page numbers are the printed ones.

## Findings

### GF-B01-F01: Game feel needs three parts at once: real-time control, a simulated space, and polish that stresses the interactions
- Evidence: practice (opinion, a definition)
- Says: Remove one part and a recognisable fault remains. Control plus polish without real collision looks like a trick, because the effects claim a contact that the motion does not show. Control plus collision without effects works but gives little sense of weight. Effects without control are only watched.
- When: Use it to name what is missing in a weak prototype. Click-to-order games (strategy, many action RPGs) fall outside the definition; for them mainly the polish part applies.
- Where: ch. 1, p. 2-9
- For: orchestration, evaluation, movement

### GF-B01-F02: A feel prototype cannot be judged before it has input mapping, a basic layout and a camera
- Evidence: practice (opinion)
- Says: The author calls these three the minimum for a test. Speed and turning mean nothing without objects to compare against, and the camera sets the impression of speed. Effects are not in the minimum.
- When: First playable of any directly controlled character or vehicle.
- Where: ch. 1, p. 25-26
- For: movement, camera, evaluation

### GF-B01-F03: Continuous control is an unbroken correction loop of about 240 ms on the player's side
- Evidence: study (cited: Card, Moran and Newell, Model Human Processor; no n or setup given in the book)
- Says: 240 ms is the sum of typical cycle times: perceiving 100 ms (50-200), thinking 70 ms, moving 70 ms. The three stages overlap, so the player notices delay long before 240 ms. From this the author sets three limits for the machine: more than 10 images per second for motion to fuse, response below 240 ms for control to exist at all, and a steady update of 100 ms or less.
- When: Read these as limits below which control breaks down, not as targets. He says himself that 10 fps and 200 ms feel bad, that 20 fps is better and 30 fps is where motion starts to look smooth.
- Where: ch. 2, p. 35-47, summary p. 59; ch. 4, p. 70
- For: input, evaluation

### GF-B01-F04: Response bands in the book: about 50 ms feels immediate, above 100 ms is noticed, about 200 ms feels sluggish
- Evidence: practice (partly cited: Mick West's articles on responsiveness for 50-100 ms as "tight"; the rest is opinion). Outdated as a limit, see Conflicts
- Says: The change is gradual, with no single point where tight becomes sluggish, and mapping and effects shift the impression. He treats three frames of delay as practically unavoidable, which is 50 ms at 60 fps.
- When: Only as a rough scale for diagnosis. Do not use 100 ms as proof that a response is fast enough, least of all for aiming or fast targets.
- Where: ch. 2, p. 43-45
- For: input, evaluation

### GF-B01-F05: What counts is when the first visible change appears, not how long the full response takes
- Evidence: practice (opinion, with his reading of the Halo vehicle)
- Says: A long ramp still feels responsive if something obvious happens within 70 to 100 ms of the input; he goes as far as a 10 s ramp. A ramp whose first part is too small to see feels unresponsive even though the value already changes.
- When: Heavy or floaty movement, vehicles, wind-ups. Give the first frames a visible step (speed, lean, pose, sound) and put the slowness later. See Conflicts for the 100 ms figure.
- Where: ch. 7, p. 124-125; ch. 17, p. 300-301
- For: input, movement, animation

### GF-B01-F06: A lock-out is accepted when the player chose it and it fits the character; an unexplained one breaks control
- Evidence: practice (author's reading of two games)
- Says: A heavy punch in Street Fighter II takes control away for about 750 ms, and players accept it as the price of a strong move they started themselves. In the first Prince of Persia, going from standing to running blocks input for almost 900 ms, while the crouch hop takes about 150 ms and is the move players choose for precise timing. All of them react within 100 ms, so the difference is the lock, not the delay.
- When: Attacks, dodges, landings. Keep locks short on basic movement, and longer only on moves with a clear cost and gain. Being able to act in another way during the lock (attack while in the air) softens it.
- Where: ch. 2, p. 47; ch. 4, p. 71-75
- For: combat, animation, input

### GF-B01-F07: Look for a feel fault in six separate layers: input device, response, context, polish, metaphor, rules
- Evidence: practice (opinion, the working method of the book)
- Says: Input is the physical device; response is what the code makes of the signal; context is collision and spacing; polish is every effect that could be removed without changing the simulation; metaphor is what the thing seems to be; rules are the invented relations such as damage and rewards. Any of them can change how the same movement feels.
- When: Reviewing a complaint such as "floaty" or "weak". Check response and context first, because effects cannot repair them; this order is an inference from the examples, not a rule stated by the author.
- Where: ch. 5, p. 84-100
- For: evaluation, orchestration

### GF-B01-F08: Describe each control as an envelope: attack, decay, sustain, release
- Evidence: practice (author's method, borrowed from sound synthesis)
- Says: Attack is the time from input to full value, sustain the held value such as top speed, release the time back to zero after letting go. Draw one envelope per input and parameter. Two games with different code but the same envelope feel alike, so the envelope is what to compare.
- When: Copying a reference feel, reviewing a tuning change, writing a specification for movement.
- Where: ch. 7, p. 121-127, 137-138
- For: movement, input, evaluation

### GF-B01-F09: The attack shape explains most feel words
- Evidence: practice (author's reading, no player test)
- Says: Long attack: floaty or loose. Short attack with a curve: tight and responsive. Short and straight: twitchy. No attack and no release: stiff but exact. A strong first step followed by a long ramp gives both quick response and a soft, organic motion. The author's small demo uses a quarter second of attack.
- When: Turn player words into a change of the curve. None of these is wrong in itself: a stiff envelope suits exact positioning, a loose one suits expressive motion.
- Where: ch. 7, p. 124-129
- For: movement, evaluation

### GF-B01-F10: An overshoot above the held speed is usually a bug that players exploit
- Evidence: practice (author's reading)
- Says: If a fresh input is briefly faster than the held one, players must keep tapping to stay fast, which tires the hand. In early Counter-Strike builds, alternating forward and sideways gave about one and a half times the intended speed and had to be removed.
- When: Check top speed after adding inputs: diagonal movement, strafe switching, dash cancel. An intended burst (dash) should be its own action.
- Where: ch. 7, p. 126-127
- For: movement, multiplayer

### GF-B01-F11: Setting position gives exact but stiff motion; adding to a stored velocity gives curved, organic motion
- Evidence: practice (author's reading of several classics)
- Says: Games that write the position each frame (Donkey Kong, Ghosts and Goblins, Bionic Commando on the ground) start and stop at once. Games that keep a velocity and change it by acceleration (Asteroids, Super Mario Bros.) ramp up and glide out. Which parameters exist decides which feels can be tuned at all.
- When: Choose the model before tuning. Exact platforming, grids and cursors: direct. Expressive traversal: velocity.
- Where: ch. 7, p. 127-129, 136-137; ch. 17, p. 306
- For: movement

### GF-B01-F12: Record inputs, states and events per frame in a scrolling overlay to find control faults
- Evidence: practice (cited: Mick West, "Pushing Buttons")
- Says: The tool stores watched values every frame (button state, physics flags) and marks events such as jump, land, fall and late jump. It draws them as lines, and the graph can be scrolled and zoomed while the game is paused. A vague complaint then becomes a fact, for example a jump press 57 ms after leaving the ledge.
- When: Any action game in tuning. The number is an example, not a recommended grace time.
- Where: ch. 5, p. 83-84
- For: evaluation, input

### GF-B01-F13: Measure real response time by filming controller and screen together
- Evidence: practice (cited: Mick West, "Measuring Responsiveness in Video Games")
- Says: A cheap camera at 60 fps that shows the thumb and the display is enough to count frames between press and first change. It covers the whole chain, including the display.
- When: Comparing with a reference game or checking a build on target hardware. At 60 fps one frame is 16.7 ms, so the result is coarse; a faster camera gives finer steps (this note is arithmetic, not from the book).
- Where: ch. 2, p. 45
- For: evaluation, input

### GF-B01-F14: Measure movement in character heights, tiles and seconds, not in engine units
- Evidence: practice (author's method)
- Says: No unit is shared between games, and even a displayed speed in miles per hour cannot be compared. He uses the character's height or a tile as ruler and notes jump height for a tap and a full hold, jump distance, time to top speed, time to stop, and air time.
- When: Copying a reference or writing level rules. The numbers matter through their relations: jump height to ledge height, speed to turn rate, walk to run.
- Where: ch. 8, p. 141-145; ch. 13, p. 212, 216; ch. 15, p. 256
- For: movement, environment, evaluation

### GF-B01-F15: Expression comes from the device or from the response; at least one must be rich
- Evidence: practice (opinion with demo)
- Says: Simple buttons with a rich response (Super Mario Bros.) feel expressive. A rich stick with an on/off response (Donkey Kong) wastes the device. Large arm gestures that only start a fixed animation feel worse than a button press; gestures pay off when speed and rotation of the movement change the result, as in Wii bowling.
- When: Choosing between buttons, sticks, touch, motion and hand tracking. If the result is binary, prefer a button.
- Where: ch. 7, p. 135-137; ch. 19, p. 323-324, 331
- For: input

### GF-B01-F16: For steering with a stick, make the outer range stronger than the inner range
- Evidence: practice (author's reading of Grand Theft Auto 4)
- Says: The turn amount rises more than in proportion to stick travel; half travel still gives a small turn. This separates small corrections from hairpin turns and makes oversteer harder.
- When: Vehicles and aiming on a stick. No exponent is given. A straight curve feels twitchier, which some driving games want.
- Where: ch. 7, p. 132
- For: input, movement

### GF-B01-F17: Unity's old input axes add a hidden ramp to keys
- Evidence: engine (the book lists the values; behaviour confirmed in the Unity 6000.6 documentation)
- Says: The jeep in Raptor Safari used axis gravity 3 and sensitivity 3 for driving and sensitivity 2 for turning. These are speeds in units per second, so a key press needs about 0.33 s (driving) or 0.5 s (turning) to reach full value, before any physics (times calculated from the values). Snap resets the axis to zero on the opposite key.
- When: Projects that still use `Input.GetAxis`. If a character feels late with keys but not with a stick, check this first; `Input.GetAxisRaw` has no smoothing. Unity marks the Input Manager as legacy and recommends the Input System package for new projects.
- Where: ch. 16, p. 281-282; Unity Manual, Input Manager; Scripting API, Input.GetAxisRaw
- For: input, movement

### GF-B01-F18: Two buttons pressed "together" never arrive together, so near-simultaneous combinations need a defined winner
- Evidence: practice (cited: Mick West; example confirmed by the author)
- Says: In Super Mario 64, jump then crouch gives a ground pound and crouch then jump gives a backflip or long jump. Pressing both at once gives one of them seemingly at random. The game sees an order of a few milliseconds that the player neither intends nor perceives, and the player blames the controls.
- When: Any chord or order-dependent pair on the same buttons. Treat presses inside a short window as simultaneous and give that case one result; the window and the rule are left open in the book. Keyboards add another case that a D-pad excludes: left and right held at the same time.
- Where: ch. 5, p. 87-88; ch. 15, p. 268; ch. 17, p. 298-299
- For: input

### GF-B01-F19: The same button may do different things per state only if the state is plain to see
- Evidence: practice (opinion)
- Says: Reduced steering in the air is accepted because anyone sees that the character is airborne. With six states, a different meaning for each of 12 buttons and chords on top, as in Tony Hawk's Underground, newcomers cannot tell what changed; results look random and they start mashing.
- When: Combat stances, vehicles, build modes. Show the switch in pose, sound or UI, and bring states in one at a time.
- Where: ch. 7, p. 130-131; ch. 13, p. 220; ch. 17, p. 299
- For: input, animation, ui

### GF-B01-F20: Asteroids: separate facing from travel, and combine crisp rotation with loose thrust
- Evidence: practice (author's reading; timings approximate and not consistent within the chapter)
- Says: Thrust adds a vector along the nose to the existing velocity instead of replacing it, so the ship can turn freely while drifting. Rotation reaches full speed in about a quarter to a third of a second. Thrust needs about 3 s to top speed and the ship coasts for more than 4 s. Overwriting the velocity instead turns the ship into a car on rails.
- When: Space and hover craft, drift modes. The loose thrust works because rotation is exact; loosening both loses control.
- Where: ch. 12, p. 190-196
- For: movement, genre

### GF-B01-F21: Super Mario Bros. horizontal movement: the walk-to-run ratio carries the impression of speed
- Evidence: practice (author's reading through a rebuilt clone; no absolute values)
- Says: It needs separate values for ground acceleration, deceleration and top speed, a second set of acceleration and top speed while run is held, and a lower air acceleration. The run feels fast only beside the walk; scaling both keeps the impression. In the air the player keeps the take-off speed and loses only part of the ability to change it.
- When: 2D and 3D platformers. Do not cut air speed on take-off if you only want less air control.
- Where: ch. 13, p. 206-210
- For: movement, genre

### GF-B01-F22: Super Mario Bros. jump: starting values and structure
- Evidence: start value (author's reading through a rebuilt clone)
- Says: Upward velocity is set at once on the press, so the first frame already moves. A one-frame tap reaches about 1.5 tiles, a full hold of about half a second about 5 tiles, for a character one tile high. Gravity is about three times stronger while falling than while rising, and fall speed is capped. Taking off above walking speed adds a small fixed height bonus.
- When: Side-view platformers with variable jumps. With equal gravity up and down the jump felt too long and too light to him. Super Mario 64 is described with about double gravity after the top. Without a fall cap long drops feel wrong; a very low cap feels like a parachute.
- Where: ch. 13, p. 210-216; ch. 15, p. 247, 258-259
- For: movement, genre

### GF-B01-F23: Cut a jump short by clamping upward velocity to one fixed small value, not to zero
- Evidence: practice (author's reading)
- Says: When the button is released early and upward speed is still above a threshold, it is set once to the same low upward value. Every jump then ends in the same rounded arc and only the height differs. Without the clamp even a tap jumps high, because the full start velocity has already been applied. In his illustration a jump starts at 100 and the clamp value is 20.
- When: Variable-height jumps. The clamp applies only while rising and only above the threshold, or it would push the character up.
- Where: ch. 13, p. 212-215
- For: movement

### GF-B01-F24: Reset vertical velocity on floor and ceiling contact, or the fall and the head bump go wrong
- Evidence: practice (author's reading)
- Says: If gravity keeps adding while the character stands, walking off a ledge drops them like a stone. If upward velocity survives a ceiling hit, the character sticks to the ceiling until it runs out.
- When: Hand-written character controllers.
- Where: ch. 13, p. 218
- For: movement

### GF-B01-F25: Let bodies slide along obstacles almost without friction where flow matters
- Evidence: practice (author's reading of platformers and racing games)
- Says: Mario, the Mario 64 capsule and most racing cars glance off walls instead of catching. Players need not steer exactly, and small contacts do not end a run. Full physical friction would be more correct and more annoying.
- When: Traversal and arcade racing. Counter-example: Raptor Safari made contact stickier on purpose so that hits on targets feel meaty, and paid with dead stops at trees. A photorealistic car that slides off walls looks wrong (F41).
- Where: ch. 8, p. 148; ch. 13, p. 217-218; ch. 15, p. 255; ch. 16, p. 291
- For: movement, environment, genre

### GF-B01-F26: Place ledges a little below the highest jump and keep that rule through all levels
- Evidence: start value (author's reading of level layouts)
- Says: Super Mario Bros. reaches about 5 tiles but mostly places platforms 4 tiles up, so the character lands on the flat top of the arc. Gaps are 2 to 6 tiles wide, 6 already feels risky, although about 10 is possible at full speed. Super Mario 64 matches ledge heights and gaps to each jump type, so players learn to judge them by eye.
- When: Platformers with fixed jump values. Fix jump values before building levels, or build both together (F36).
- Where: ch. 13, p. 221-222; ch. 15, p. 249, 269-270
- For: environment, movement, genre

### GF-B01-F27: In 3D, make landing targets wide and long jumps predictable
- Evidence: practice (author's reading of Super Mario 64)
- Says: Players are rarely asked to land on anything narrower than about five character widths, and a shadow under the character marks the landing point. Special jumps ignore how long the button is held and always give the same arc, which takes one unknown out of a hard 3D judgement; they can still be steered in the air. A move that stops all horizontal speed and drops straight down adds precision.
- When: Third-person 3D platforming. In 2D, narrower targets are fine.
- Where: ch. 15, p. 249, 258-260
- For: movement, environment, camera, accessibility

### GF-B01-F28: Super Mario 64 ground movement: speed from the stick, direction eased, sharp reversals as their own state
- Evidence: practice (author's reading; angles approximate)
- Says: The stick sets running speed directly, relative to the camera. From standstill the character faces the new direction at once; when moving, the current direction is blended toward the wanted one, which gives a small carve. A change of more than about 90 degrees triggers a planted foot, a short slide and a turn, with its own jump. Slopes above about 45 degrees slow the climb and at about 75 degrees the character slides back.
- When: Third-person characters. Blending a fixed share per frame, as described, depends on frame rate; in Unity scale it with delta time (this note is not from the book). Slopes that make you slip also work as a soft level border instead of an invisible wall.
- Where: ch. 15, p. 248, 254-257, 270-271
- For: movement, animation, environment

### GF-B01-F29: A hard move becomes usable when the input direction is natural and the window is generous
- Evidence: practice (author's reading; number unsure)
- Says: The Mario 64 wall kick asks for speed, wall contact, stick away from the wall and jump, yet it works because the stick points where the player wants to go, jump stays the jump button, and the kick still wins after the crash animation has started. For the window the same page gives 20 ms and then a fifth of a second; the second fits the described ease.
- When: Wall jumps, parries, cancels. Do not take 20 ms from this source.
- Where: ch. 15, p. 261-262
- For: input, movement, combat

### GF-B01-F30: A fixed animation can feel like physics if the timing is right and the player can leave it with intent
- Evidence: practice (author's reading of Bionic Commando)
- Says: The swing is a fixed set of frames (he counts 10) with a position per frame, played closer together at the turning points; only gravity after release is simulated. Holding the direction key does nothing until the last frame of the swing, but players feel that they push the pendulum. Rope length scales the arc width and not its duration.
- When: Swings, climbs, grabs, finishers. Full simulation is not needed; needed are eased extremes, a clear exit, and accepting a held input before the exit frame.
- Where: ch. 14, p. 230-236, 245
- For: movement, animation, input

### GF-B01-F31: Camera: hold still inside a dead zone, and change that zone with the state
- Evidence: practice (author's reading; the Mario 64 part cited from a talk by Yoshiaki Koizumi)
- Says: Bionic Commando leaves about the middle third of the screen free horizontally while running, less vertically, and widens the zone to nearly the full width while swinging. He expects nausea if the camera followed the swing at all times. Super Mario 64 holds the camera still during jumps unless the character is about to leave the screen, because repeated vertical scrolling caused discomfort, and it drifts to show what lies ahead of the running direction.
- When: Side view and third person. Move the camera no more than needed, move it smoothly, and hand control to the player where automatic behaviour fails.
- Where: ch. 1, p. 26; ch. 14, p. 237-239; ch. 15, p. 265-268
- For: camera, accessibility

### GF-B01-F32: Arcade car: rays as suspension, separate motor speed, more side grip than forward grip
- Evidence: practice (author's own Unity project, Raptor Safari)
- Says: Four downward rays push the body up in proportion to compression. Damping is required or the car rocks itself into the air. Motor speed is kept apart from real speed, so revving in mid-air takes effect on landing. Side friction above forward friction makes the car carve; when motor speed exceeds real speed by a threshold, both frictions drop and the tyres slip. The car gets extra gravity of its own, a shifted centre of mass and smoothed wheel positions over curbs.
- When: Arcade driving. The shifted centre of mass bought stable driving at the price of odd-looking tumbles in the air.
- Where: ch. 16, p. 283-289
- For: movement, genre

### GF-B01-F33: Speed exists only against nearby reference objects; field of view adds to it
- Evidence: practice (author's demo and opinion)
- Says: A car followed by a camera at the same speed appears to stand still, whatever its speed value, until a ground texture is added. Trees, fences and other near objects raise the impression, and widening the field of view with speed raises it again. Distance and height of the camera lower it.
- When: Before raising a speed value, add ground detail and near objects or change the camera. A wider or changing field of view can cause discomfort, so offer a switch (this caution is not in the book).
- Where: ch. 8, p. 141-144
- For: camera, environment, movement

### GF-B01-F34: Large creatures must move slowly for their size; effects cannot make up for wrong speed
- Evidence: practice (author's comparison of three games)
- Says: The giants in Shadow of the Colossus seem slow from afar and quick up close, and dust, deep sound and shake follow each step. Bosses of similar size in Painkiller and Serious Sam had comparable sound and shake but moved fast, and read as small creatures scaled up.
- When: Bosses, vehicles, buildings. Lower playback speed and add follow-through before adding particles and shake.
- Where: ch. 8, p. 144-145; ch. 9, p. 152
- For: animation, camera, audio

### GF-B01-F35: Spacing against speed and turn rate sets difficulty and mood
- Evidence: practice (author's reading)
- Says: Wide spacing relative to speed makes travel empty and dreamy, tight spacing makes it tense. As space opens up, the exact movement values matter less. Raising character speed later in a series forced its designers to spread the levels out as well. A swing move that needs room feels cramped on a single fixed screen.
- When: Whenever movement speed, turn rate or character size changes: check the layout again.
- Where: ch. 5, p. 92-94; ch. 8, p. 145-147; ch. 14, p. 237, 240; ch. 19, p. 336
- For: environment, movement

### GF-B01-F36: Tune movement in a test garden with many shapes, distances and slopes
- Evidence: practice (author's team, and reported for Super Mario 64)
- Says: Build one test level with varied heights, gaps, walls and slopes and tune the character there, while the spacing rules for later levels emerge at the same time. His team tuned a jeep on gentle terrain only; as soon as an artist built sharper hills it bottomed out and lost all speed.
- When: From the first playable on. Include the worst terrain the level artists may build.
- Where: ch. 15, p. 269; ch. 19, p. 335
- For: movement, environment, evaluation

### GF-B01-F37: Check polish by going from effect to impression to physical property, and look for contradictions
- Evidence: practice (author's method, shown on Gears of War and Castlevania: Dawn of Sorrow)
- Says: List every effect of one action under animation, visual effect, sound, camera and touch. Note what each suggests, such as heavy, quick or metallic, then derive mass, material and friction. Gears of War agrees almost everywhere; in Dawn of Sorrow the character floats in one animation and strikes with great force in the next.
- When: Reviewing an action that has effects but no clear character. Remove or change the effect that contradicts, before adding a new one.
- Where: ch. 9, p. 152-155, 163-170
- For: orchestration, evaluation

### GF-B01-F38: When cues disagree, motion wins over looks; for particles, movement matters more than the picture
- Evidence: practice (opinion with thought experiments and examples)
- Says: An object that looks like a bowling ball but flies off like a beach ball is read as light. Cartoon stars sell an impact if they burst out fast and fade, although they make no physical sense. A shader that only squashed a ball turned it, for players, from stone to paint without any physics change.
- When: Spend the first effort on speed, spread and timing of an effect, then on texture. Realism is not required for a believable hit.
- Where: ch. 1, p. 6, 30-32; ch. 9, p. 156-159
- For: particles, animation

### GF-B01-F39: Test an action with sound before changing its animation
- Evidence: practice (demo by Kyle Gabler; report from God of War designer Derek Daniels)
- Says: Two balls that cross on screen appear to pass through each other; with a bounce sound at the crossing they appear to rebound, with identical motion. A God of War attack felt weak and was about to be re-animated; adding the sound fixed it. Echo or its absence also tells the size of the room.
- When: Before judging the weight of a hit. Use placeholder sound early.
- Where: ch. 9, p. 159-160
- For: audio, combat, evaluation

### GF-B01-F40: Grade impacts in a few tiers and step all senses together
- Evidence: practice (author's reading of Mario 64 and Asteroids, and his own project)
- Says: Mario 64 has light, medium and hard impacts, each with its own animation, effect and sound. Raptor Safari has three collision tiers by speed plus a special one for parts breaking off, and picks at random within a tier to avoid fatigue. Asteroids gives larger rocks deeper sounds. A jump sound whose pitch rises with the character joins sound and motion. Tyre sound follows turn angle and friction force.
- When: Anything that happens often with varying strength. Reserve the top tier for rare events.
- Where: ch. 12, p. 197; ch. 13, p. 225; ch. 15, p. 271-273; ch. 16, p. 291-292
- For: audio, particles, orchestration, combat

### GF-B01-F41: Match abstraction across looks, sound, motion and rules; almost real is worse than stylised
- Evidence: practice (opinion with game comparisons)
- Says: Realistic visuals make players expect realistic behaviour. Cars that bounce off each other softly disturb in Project Gotham Racing 3 and are fine in Mario Kart Wii, although the collision is similar. Realistic rooms with thin gun sounds and spinning props hurt Doom 3. A stylised look lowers expectations and leaves room to exceed them.
- When: Choosing art direction and effects. If the simulation cannot keep up with the look, stylise the look.
- Where: ch. 1, p. 32; ch. 10, p. 171-177; ch. 17, p. 306-308
- For: orchestration, audio, animation

### GF-B01-F42: Screen shake, freeze and slow motion say "great force", so use them for that only
- Evidence: practice (author's reading; the freeze length is a guess)
- Says: Shake makes any contact read as huge; film taught viewers a short delay between explosion and shake. Fighting games pause the action briefly on strong hits; he guesses 20 ms, about one frame at 60 fps. His own game used slow motion and zoom on target hits and big jumps. Mario 64 keeps its shake gentle so as not to jar the player.
- When: Rare, strong events. Do not take 20 ms as a start value from this source; look for frame data.
- Where: ch. 9, p. 161; ch. 15, p. 273; ch. 16, p. 292
- For: camera, combat, orchestration

### GF-B01-F43: Rumble works when few things trigger it; strong force feedback tires the player
- Evidence: practice (opinion and his own trial of one device)
- Says: Continuous rumble for automatic fire and a single pulse for a single shot are strong if shooting is the only trigger. A low constant rumble can carry a surface. Force feedback used as an occasional jolt feels like fighting the controller, while a steady signal tied to state (like engine pitch) informs. About ten minutes with a force device hurt his wrist.
- When: Gamepads, wheels, haptic triggers. Large response for small effort is part of the pleasure.
- Where: ch. 9, p. 162; ch. 19, p. 324-327
- For: haptics, accessibility

### GF-B01-F44: Effects on everything stop meaning anything; a few that agree beat many loud ones
- Evidence: practice (opinion)
- Says: When every object throws particles at a touch, as he sees in Peggle or Super Mario Galaxy, the physical impression gets lost. Small dust at a sliding foot is easy to understand. Asteroids conveys mass with a handful of consistent sounds and a few lines.
- When: Adding effects late in production. Ask which impression the effect supports; if none, leave it out.
- Where: ch. 12, p. 197; ch. 19, p. 339-340
- For: orchestration, particles

### GF-B01-F45: Rules, repetition and failure change feel without touching the movement code
- Evidence: practice (opinion with examples)
- Says: Hits needed to destroy an enemy set how solid it seems, so damage must agree with size and animation. Low health or a carried flag makes the same movement feel tense. Too many pickups with a trivial use feel like vacuuming. The same punch animation loses its appeal through repetition; small variation from simulation keeps it fresh. Players spend much time failing, so failure should be varied and good to watch.
- When: Movement is fine but interactions feel flat or tiring.
- Where: ch. 11, p. 179-186; ch. 17, p. 303-305
- For: rewards, combat, animation

## Conflicts
- **100 ms is not a safe limit.** The book treats response inside one perceptual cycle as instantaneous. Later game studies found no such flat zone:
  - Spjut, Boudaoud and Kim 2021 (first-person aiming, n = 8, 400 trials per condition, 240 Hz): median task time 1.348 s at 12 ms local latency and 1.530 s at 20 ms, significant over all trials, but only three of eight players improved individually.
  - Liu and Claypool 2022 (first-person navigation, n = 30): score and experience fell in a straight line from 25 to 375 ms total latency, with scores over 25 % better at 25 ms than at 375 ms.
  - Long and Gutwin 2018, as summarised by Liu and Claypool: fast targets suffer from 50 ms, slow targets tolerate up to 150 ms. The limit depends on target speed.
- **10, 20 or 30 fps** as thresholds describe seeing motion, not playing well. Do not use them as frame rate targets.
- **The book contradicts itself on the limit:** 240 ms for response in chapter 2, 100 ms in chapter 4, 70 to 100 ms in chapter 17. The first is where control ends, the others are where it feels immediate.
- **Swapped ranges:** the book gives 30-100 ms for the cognitive and 25-170 ms for the motor processor. The usual figures from Card, Moran and Newell are the other way round (cognitive 25-170 ms, motor 30-100 ms). The typical values of 70 ms are not affected.
- **Misprinted conversion:** the text for frames to milliseconds is garbled. Correct is frames divided by frame rate times 1000, so three frames at 60 fps are 50 ms.
- **Asteroids rotation ramp:** a third of a second in the text, a quarter in the figure caption. **Prince of Persia start to run:** almost 900 ms in the text; the caption counts 16 frames at 30 fps, 0.53 s.
- **Mario 64 wall kick window:** 20 ms against a fifth of a second on the same page. Speedrunning pages name about 5 frames at 30 fps (about 167 ms), seen only in search results (`unsure`).
- **Mario 64's simulation** is called built from special cases in chapter 15 and built from a general system in chapter 19.
- Values for commercial games come from clones and play, not from their source code. Treat them as ratios and starting points.
- The claim that motion always beats looks and sound (F38) stands against his own ball demo (F39), where sound decided how an ambiguous motion was seen. Both fit if sound settles unclear motion and clear motion wins otherwise; that reading is an inference.

## Checked outside the book
- Model Human Processor ranges: https://en.wikipedia.org/wiki/Human_processor_model
- Latency: https://arxiv.org/abs/2105.10498 (values read in the full text) and https://web.cs.wpi.edu/~claypool/papers/nav-chi-22/paper-draft.pdf (relevant passages read in the author's draft)
- Unity: https://docs.unity.com/en-us/engine/6000.6/manual/input/legacy/class-input-manager.md and https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/input/getaxisraw.md

## Follow up
- Mick West, "Programming Responsiveness", http://cowboyprogramming.com/2008/05/27/programming-responsiveness/
- Mick West, "Measuring Responsiveness in Video Games", http://cowboyprogramming.com/2008/05/30/measuring-responsiveness-in-video-games/
- Mick West, "Pushing Buttons" (Game Developer), address printed in the book: http://cowboyprogramming.com/2007/01/02/pushhing-buttons/
- Derek Daniels, "Why Some Games Feel Better Than Others", http://lowfierce.blogspot.com/2006/05/why-some-games-feel-better-than-others.html
- Yoshiaki Koizumi, talk at the Montreal International Games Summit (reported by Gamasutra), camera and motion sickness in Mario games
- Card, Moran and Newell, The Psychology of Human-Computer Interaction (Model Human Processor)
- Michael Long and Carl Gutwin 2018, "Characterizing and Modeling the Effects of Local Latency on Game Performance and Experience"
- Zenja Ivkovic, Ian Stavness, Carl Gutwin and Steven Sutcliffe 2015, "Quantifying and Mitigating the Negative Effects of Local Latencies on Aiming in 3D Shooter Games"
- Robert J. K. Jacob 1996, "The Future of Input Devices" (source of the input device categories)
