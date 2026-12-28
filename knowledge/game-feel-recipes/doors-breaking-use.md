# Opening a door, breaking an object, successful and failed interaction

Things that are used. Which object the button means: [picking a target](../game-feel/aim-selection.md#picking-one-of-several-targets-lock-on-interact-button-auto-aim).

## Opening a door (gate, chest lid, hatch, drawer)

**Perception**: "I opened it, and I know what it is made of." **Fits / not**: doors with meaning (new room, danger, secret). Doors on a way used all the time open quickly or by themselves.
**Trigger**: the use is accepted. `0` = that frame. The way is free in the rules when the opening is wide enough, not when the animation ends.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **handle, latch or lock moves** | 0 | 0.08 s | 0.12 s | 0.3 s, several bolts |
| **sound of the latch** | 0 | click | click by material | heavy bolt |
| **leaf turns**, starts slowly if heavy | after the latch | 0.3 s | 0.45 s | 1.2 s and more |
| **sound of the movement, then the stop** | with the leaf, at the stop | quiet | hinge, stop | grinding, low stop |
| overshoot at the stop, back | stop | none | 2 degrees | none, but dust falls |
| air, light, sound of the other room | opening | sound fades in 0.3 s | and light | and dust in the light |
| shake | stop | none | none | 0.3, gates only |

**Build**: body as a kinematic `Rigidbody` moved in `FixedUpdate` ([moving bodies](../coding/physics.md#moving-bodies)). It opens away from the player, or stops at the player instead of pushing through. Enemies and paths see the state, not the angle. Hand on the handle only if the camera shows it, and never at the price of moving the player around for more than 0.2 s.
**Repeat, cancel**: pressing during the movement turns it around from the current angle with the same speed. Loading behind the door starts at `0`, or earlier when the player comes near; if it takes longer, the latch part gets longer, not the empty pause after it.
**Mistakes**: control taken away for each cupboard; one sound for the whole movement that does not fit when the door is stopped; door hits the player; a door that looks like all others but cannot be opened.
**Check**: open and close quickly, stand in the way on both sides, walk through while it opens, let an enemy use it.

## Breaking an object (crate, vase, window, wall)

**Perception**: "It broke because of me, there, and this is what it was made of." **Fits / not**: things that shall invite breaking. If it looks breakable, it is, or it says why not. Large parts of the level: [destruction](surfaces-appear.md).
**Trigger**: hit points at 0, or a hit above the threshold. `0` = the contact that broke it.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **earlier hits** show damage: cracks, wobble | before | none | 1 to 2 stages | 2 to 3 stages, pieces fall |
| **whole object replaced by pieces** | 0 | 4 to 6 | 6 to 12 | 12 to 25 |
| **pieces fly** away from the hit | 0 | 1 to 2 m/s | 2 to 4 m/s | 4 to 7 m/s |
| **sound** by material: break, then pieces falling | 0 and landings | one | two | low layer in addition |
| dust | 0 | 3 | 8 | 16, thin after 1 s |
| content becomes visible | 0.05 s | at once | pops up | pops up, small light |
| pieces disappear: sink or shrink | after | 1.5 s | 3 s | 6 s |
| shake | 0 | none | none | 0.3 |

**Build**: pieces are prepared beforehand and come from the pool ([spawning](../coding/spawning.md)); same position, rotation and velocity as the whole object, plus the direction of the hit. The collider for the player goes off at `0`; pieces do not collide with characters and are a little darker than live objects, so that nobody takes them for one. Rewards are decided by the rules, not by the pieces. Dust and splinters: [explosion and debris](../particle-recipes/explosion.md), [impacts by material](../particle-recipes/muzzle-impact.md).
**Repeat, cancel**: ten crates in one swing: full sound for the first two, the others quieter with 0.03 s between them, a common limit for live pieces, oldest go first. Saved as broken at `0`.
**Mistakes**: pieces start from the center and ignore the hit; player stuck on small pieces; glass that bounces like rubber; pieces blink before they vanish; the pool returns pieces with the old speed.
**Check**: break the same object from four sides: the pieces fly away from you each time. Break twenty at once and look at the frame time.

## Successful interaction (use, switch, activate, unlock)

**Perception**: "It worked, and this is what changed." **Fits / not**: levers, terminals, talking, crafting table, scanning. Pure menu buttons: [buttons](buttons-drag.md).
**Trigger**: two moments: the press (`0`) and the success (`S`). For a switch both are the same frame; for hold, minigame or server they are not.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| prompt or outline when in reach | before | outline 0.1 s | outline and key | and slight pulse |
| **answer to the press** on the object: moves, lights up | 0 | 2 % | 5 %, 0.08 s | 8 %, 0.1 s |
| progress for a hold | 0 until S | ring | ring, tone rises | ring, tone, vibration rises |
| **object shows its new state** and keeps it | S | color and shape | light, position | sequence of 0.5 s |
| **sound of success**, other than the press | S | soft tone | two rising tones | tone and machine sound |
| **what changed elsewhere** | S + 0.1 s | sound from there | sound and light or marker | camera shows it, can be skipped |

**Build**: the state belongs to the object, so that a returning player still sees it. The place of the change matters more than the lever: a sound with position, a light along the cable, a mark. Take the camera away only for rare changes that are far off, once, in single player, and give control back at any input. Prompt shows the binding of the device in use.
**Repeat, cancel**: letting go during a hold: progress runs back in 0.3 s instead of jumping to 0. Already used: the prompt is gone or says so. Several players: the one who used it gets the full answer, others see the object change.
**Mistakes**: success sound at the press although the result can still fail; long animation of the character for each small switch; prompt covers the object; nothing visible changes on the lever itself.
**Check**: use it, turn away, come back: can you tell that it is done? Ask somebody what the lever did.

## Failed interaction (locked, refused, not possible)

**Perception**: "Understood, not now, because of this." **Fits / not**: each refused press: locked door, no stamina, full bag, on cooldown, wrong place. Not for a missed attack: the miss itself is the answer.
**Trigger**: the refusal, in the frame of the press. `0` = that frame. If the reason is known earlier, show it before the press (gray prompt with a symbol).

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **object or bar answers**: small shake to the sides, back | 0 | 2 times, 0.12 s | 3 times, 0.2 s | 3 times, 0.25 s, larger |
| **sound**, dull and short, only for refusal | 0 | soft knock | knock by material | knock and low tone |
| **reason** at the place: lock, bar, number that is missing | 0 | symbol 0.6 s | symbol 1 s | symbol and short text 1.5 s |
| way to solve it (key color, place) | 0.2 s | none | on the second try | on the first try |
| vibration | 0 | none | none | two short ticks |

**Build**: keep it below the strength of success; it explains, it does not punish. No red flash over the screen, no message window that must be closed. The amount on the screen that is too small (stamina, ammo, money) moves itself. The movement of the character does not stop. For steps by the server: play the small press answer first, then this one if the server refuses.
**Repeat, cancel**: pressing again within 0.4 s starts the shake from the current position and plays the sound at most three times, then only the picture. Never queue.
**Mistakes**: silence, so that the player presses harder and reports a fault; the same buzz for "no money", "too far" and "wrong time"; refusal by color only; a sound so loud that nobody tries things out.
**Check**: a player who does not know the game says the reason after one press. Mash the button for 3 s: it stays quiet enough to ignore.
