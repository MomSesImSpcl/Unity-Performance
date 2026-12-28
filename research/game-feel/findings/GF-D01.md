# GF-D01: Celeste and Forgiveness, plus the published player code, Maddy Thorson / Noel Berry, n.d.

- Source: https://www.maddymakesgames.com/articles/celeste_and_forgiveness/ and https://github.com/NoelFB/Celeste/blob/master/Source/Player/Player.cs (MIT license, copyright 2018 Noel Berry; values recorded as facts, no code copied)
- Read: whole article; Player.cs read through a summarizing fetch
- Kind: first-party developer
- Checked against the original: no (read through a summarizing fetch). Units (px, s, px/s) are inferred from use in the code

## Findings
### GF-D01-F01: Give a short jump grace after leaving a ledge and buffer a jump pressed before landing
- Evidence: practice
- Says: Celeste lets the player jump shortly after walking off a ledge (grace constant 0.1 s) and fires an early jump press on the exact landing frame.
- When: Precise platformers. The article gives no buffer length.
- Where: article; JumpGraceTime
- For: input, movement, accessibility

### GF-D01-F02: Lower gravity near the jump apex while jump is held
- Evidence: practice
- Says: Gravity is halved around the peak when the button is held (vertical speed threshold 40 px/s, base gravity 900 px/s2, fall cap 160 px/s, fast fall 240 px/s). It buys time to steer the landing.
- When: Only while held, so a tap still gives a short hop.
- Where: article; HalfGravThreshold, Gravity, MaxFall, FastMaxFall
- For: movement

### GF-D01-F03: Variable jump height by hold time
- Evidence: start value
- Says: Jump speed 105 px/s upward with a hold window of 0.2 s; horizontal boost 40 px/s added on jump. Screen is 320x180, tile 8 px.
- When: Scale by tile size; values belong to this game.
- Where: JumpSpeed, VarJumpTime, JumpHBoost
- For: movement

### GF-D01-F04: Run acceleration is high and air control is a fraction of ground control
- Evidence: start value
- Says: Max run 90 px/s, acceleration 1000 px/s2, deceleration of excess speed 400 px/s2, air multiplier 0.65. Top speed is reached in under 0.1 s.
- When: Responsive platformer; not for heavy characters.
- Where: MaxRun, RunAccel, RunReduce, AirMult
- For: movement

### GF-D01-F05: Nudge around corners instead of stopping the player
- Evidence: practice
- Says: A head bump on a corner shifts the player sideways (up to 4 px), and a sideways dash that clips a ledge pops up onto it (4 px; semi-solid platforms similar, 6 px nudge).
- When: Where the near miss reads as success to the player.
- Where: article; UpwardCornerCorrection, DashCornerCorrection, DashHJumpThruNudge
- For: movement, accessibility

### GF-D01-F06: Accept wall actions at a distance and keep platform momentum for a few frames
- Evidence: practice
- Says: Wall jump works 2 to 3 px away from the wall; the wall jump out of an upward dash about 5 px (author hedges). Momentum of a moving platform stays available briefly after it stops.
- When: Same genre condition.
- Where: article; WallJumpCheckDist
- For: movement

### GF-D01-F07: Refund a cost when the input arriving just after shows another intent
- Evidence: practice
- Says: A climb jump that costs stamina is converted to a wall jump, stamina refunded, if the player presses away from the wall shortly after.
- When: Two actions share a button and differ by direction.
- Where: article
- For: input, movement

### GF-D01-F08: Freeze frames are short and reserved for big verbs
- Evidence: start value
- Says: Dash start freezes 0.05 s with a 0.2 s directional shake along the dash and strong medium rumble; a launch by explosion freezes 0.1 s. Run, jump and landing get squash and stretch and no freeze.
- When: The dash freeze is skipped when the game is already slowed (time rate 0.25 or lower).
- Where: DashBegin, ExplodeLaunch, DashCoroutine
- For: camera, haptics, animation, orchestration

### GF-D01-F09: Squash and stretch scales with the event and returns at a fixed rate
- Evidence: start value
- Says: Jump scales the sprite to (0.6, 1.4); landing squash goes up to (1.6, 0.4) in proportion to fall speed; scale returns to 1 at 1.75 units per second.
- When: 2D sprite; the collider stays unscaled.
- Where: Sprite.Scale assignments
- For: animation, movement

## Conflicts
- A 0.05 s dash freeze is shorter than the hit stop fighting games use for attacks (GF-D08, GF-D09).

## Follow up
- Rest of Player.cs for climb constants defined outside the parts read
