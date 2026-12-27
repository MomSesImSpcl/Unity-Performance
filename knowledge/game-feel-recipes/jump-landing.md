# Jump, double jump, landing, heavy landing

Four moments of one motion. Arc, gravity, coyote time and code: [jump](../game-feel/jump.md). Buffer: [input response](../game-feel/input-response.md). All scaling is done on a visual child, never on the collider.

## Jump (take-off, hop)

**Perception**: "I pushed myself off the ground, exactly when I pressed." **Fits / not**: every character that jumps. No crouch before the take-off for the player's own character; enemies need one as a warning.
**Trigger**: the frame in which the press is accepted, or the landing step if the press was buffered. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **upward speed**, full at once | 0 | from height and time | the same | the same |
| **take-off pose**, legs push | 0 | clip, blend 0.05 s | clip, no blend | clip, no blend |
| **sound** of foot or cloth | 0 | quiet | clear, pitch varied by 5 % | with a short voice, one in three jumps |
| stretch in height, narrower by the same volume | 0 | none | 10 %, back in 0.15 s | 25 %, back in 0.25 s (Celeste: 40 %) |
| dust at the feet | 0 | none | 3 to 5 puffs | 6 to 8 |
| rising pose, then falling pose | speed changes sign | blend 0.15 s | 0.1 s | 0.1 s, arms trail |

**Build**: physics follows in the next `FixedUpdate`; pose, sound and dust start in `Update`. Drive rise and fall from the vertical speed, not from a clip length, because the height varies. Dust stays where the foot was: [ground contact](../particle-recipes/ground-contact.md).
**Repeat, cancel**: a jump right after landing starts from the current scale. No shake, no vibration: jumps come too often.
**Mistakes**: pose waits for the end of the run clip; dust hangs in the air after a coyote jump (leave it out when the ground is more than a hand's width away); the same grunt each time.
**Check**: step through the recording: the feet leave the ground at most one physics step after the first pose, two with `Interpolate`. Tap and full press differ clearly in height.

## Double jump (air jump)

**Perception**: "I had one more, and now it is used up." **Fits / not**: games with an air jump. Not as a hidden safety: use coyote time for that.
**Trigger**: accepted press in the air. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **vertical speed replaced** | 0 | 80 % of the first height | 80 to 100 % | 100 % and a turn toward the stick |
| **own pose**: tuck, flip, wing beat | 0 | small tuck | flip 0.3 s | flip 0.35 s |
| **sound**, clearly other than the first jump | 0 | soft air | air and higher pitch | air and a bright tone |
| ring or puff below the feet | 0 | none | 1 ring, 0.25 s | ring and 6 streaks |
| mark that it is used up (color of shoes, wings, trail) | 0 | none | until landing | until landing |

**Build**: speed up the flip at its start and slow it at its end; turn around the body's center, together with everything the figure holds: a weapon that stays level while the body turns looks like a mistake [trial]. The ring stays in the world and does not follow the character.
**Repeat, cancel**: attack, dash and wall contact cut the flip at once. Landing brings the jump back; show the return only if it can happen in the air (item, wall).
**Mistakes**: speed is added instead of replaced, so that it does nothing in a fall; same sound as the ground jump; the flip hides which way the character faces.
**Check**: with eyes closed you can tell first and second jump apart. Pressing a third time gives a short refusal or nothing, always the same.

## Landing (touching the ground, short fall)

**Perception**: "I am down, and I can go on at once." **Fits / not**: every landing above a small threshold (strength 0.4). Curbs and stairs get a step sound only.
**Trigger**: the first grounded step after the air. Strength = fall speed before contact / landing speed of a full jump, at most 1 ([why not terminal speed](../game-feel/jump.md#landing-strength-fall-speed-and-height)). `0` = contact. Scale all rows with the strength.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **knees bend or squash**, back without overshoot | 0 | 5 %, 0.12 s | up to 15 %, 0.2 s | up to 35 %, 0.3 s (Celeste: up to 60 %) |
| **sound** by surface | 0 | soft step | louder with strength | with a low layer |
| dust to both sides | 0 | none or 3 | 4 to 8 | 8 to 16 |
| vibration | 0 | none | none | tick at full strength |
| camera height follows | after contact | 0.4 s | 0.3 s | 0.2 s |

**Build**: play it over the running animation (upper layer or impulse on a crouch value), so that no landing clip has to end. The character moves during all of it. Surfaces: [footsteps and surfaces](surfaces-appear.md).
**Repeat, cancel**: a buffered jump starts in the same step and replaces the squash with the stretch. Bunny hops: dust and sound smaller from the second landing within 0.5 s.
**Mistakes**: movement locked "for weight"; two sounds, because the animation event and the ground check both play it; squash on the collider, so that the feet sink; sound before contact because a ray looked ahead.
**Check**: run, jump, land, run: speed over the ground does not change at contact. Hold the jump key and hop ten times: no pile of dust.

## Heavy landing (long fall, slam)

**Perception**: "That was a long fall, I hit the ground hard." **Fits / not**: rare long falls, a slam attack, large characters, stealth games with noise. Not in fast platformers, where a long fall is routine: use the landing above.
**Trigger**: contact after a fall of more than 2.5 jump heights, measured from the top of the arc: at the terminal speed a fall of 6 m is as fast as one of 30 m. A slam attack triggers it by the move. `0` = contact.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **deep landing pose**, hand on the ground | 0 | 0.25 s | 0.4 s | 0.6 s |
| **sound**: hit, then cloth and gear | 0 and 0.08 s | clear | low layer | low layer, tail with room |
| control back, only if the design has a lock: dodge and jump, then walking | after | 0.1 s, 0.15 s | 0.2 s, 0.3 s | 0.3 s, 0.45 s |
| dust ring | 0 | 6 puffs | 12 and small stones | 20, stones, crack decal |
| camera dips down, then back | 0 | none | 0.05 m, 0.25 s | 0.15 m and a short shake of 0.3 |
| vibration, low motor | 0 | none | 0.4 for 0.1 s | 0.8 for 0.2 s |

**Build**: without a lock, which is a rule of the game, the same picture: leave the pose as soon as the stick moves. A roll pressed in the buffer before contact replaces it: [roll](dash-roll-sprint.md). Damage from the fall is counted at contact, before any animation.
**Repeat, cancel**: being hit, dying and a dodge end it at once. A second one within 1 s starts smaller.
**Mistakes**: triggered by time in the air, so that a wide jump counts, or by a routine jump because the threshold is a share of the terminal speed; the crack decal stays behind when a lift moves.
**Check**: the player can say before the landing whether it will be a heavy one. Fall from the lowest height that triggers it and from just below: both look right.
