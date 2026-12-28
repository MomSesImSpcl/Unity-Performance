# Item pickup, object placement, grabbing and throwing, merging objects

Things in the world that the player takes, puts down, carries and joins. Cards and inventory slots: [buttons and drag](buttons-drag.md), [cards](cards.md). Item code that never loses or doubles anything: [items and currency](../coding/items-currency.md).

## Item pickup (coin, ammo, loot, collectible)

**Perception**: "Mine. I know what it was." **Fits / not**: everything that is collected. Coins many times a minute: calm column. Rare items: Standard, then the [reward reveal](rewards-progress.md) if it deserves one.
**Trigger**: the item is credited. `0` = that frame. On a server: at once it only reacts a little (small hop, soft sound); it leaves, and counter and name appear, after the answer: [multiplayer](../game-feel/multiplayer.md).

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **item leaves the world**: moves to the player, shrinks to 0.3, gone | 0 | 0.1 s | 0.15 s | 0.25 s, small hop first |
| **sound** by kind of item | 0 | short, quiet | clear | two layers |
| small burst at the place | 0 | none | 4 sparks | 8 sparks and a ring |
| counter or name in the display | arrival | number changes | number, 8 % pulse 0.15 s | flying icons, then pulse |
| attraction before contact | within 1.5 m | none | speeds up over 0.2 s | radius 3 m |
| vibration | 0 | none | none | tick |

**Build**: credit first, then release the item and move a visual copy; the collider goes off in the same frame. Flying icons: [coins to a counter](../particle-recipes/ui-collection.md). Attraction is a rule (it changes reach): only if the design wants it, for things the player always takes, not through walls, not with a full bag.
**Repeat, cancel**: coins in a row: raise the pitch by one step each up to eight, back after 1 s without a coin; equal sounds within 0.05 s become one. The counter pulse restarts, it does not add up. Full bag: the item stays, with one short [refusal](doors-breaking-use.md#failed-interaction-locked-refused-not-possible) per approach, not per frame.
**Mistakes**: money arrives with the animation, so that a scene change loses it; item vanishes without going anywhere; a fanfare for every coin; rarity shown by color only.
**Check**: collect 20 coins in 2 s: one rising phrase, no noise. Can you say what you picked up without reading?

## Object placement (building, furniture, trap, tile)

**Perception**: "It sits, solid, exactly there." **Fits / not**: building games, puzzles, traps. During a chase the short form only.
**Trigger**: valid placement confirmed. `0` = that frame. The preview belongs to the time before.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **preview** valid or not: shape or symbol, then color | before | outline | tinted object | tinted object and footprint |
| preview snaps to the grid | before | 0.05 s | 0.06 s | 0.08 s |
| **object lands** from slightly above | 0 | 0.05 m, 0.1 s | 0.1 m, 0.12 s | 0.3 m, 0.18 s |
| **sound** of the material, at contact | contact | soft | clear, by weight | low layer |
| squash at contact, back | contact | none | 6 %, 0.15 s | 12 %, 0.25 s |
| dust at the edges | contact | none | 4 | 10 |
| neighbors connect (walls, pipes) | 0.05 s | at once | small pulse | pulse running outward |

**Build**: the object counts as placed at `0`; collider, saving and paths do not wait for the landing. Snapping and leaving the grid: [snapping](../game-feel/aim-selection.md#snapping-and-small-things). Heavy things fall shorter and squash less than light ones. Undo is better than a question before.
**Repeat, cancel**: a whole row by dragging: play the landing for each, sound at most every 0.06 s, dust only for the first and last. Cancel returns the object to where it was in 0.15 s and gives the cost back.
**Mistakes**: the preview differs from what is built; red and green as the only sign; sound at the click, but the object lands later; the reason for a refused place stays unknown.
**Check**: build 30 pieces without a pause: nothing slows you down. Place something at the last allowed position: preview and result agree.

## Grabbing and throwing (pick up, carry, throw, catch)

**Perception**: "I have it in my hand, it has this weight, and I sent it there." **Fits / not**: physics games, party games, stealth distractions. For things that only get used, take the pickup.
**Trigger**: three moments: grab accepted, release pressed, impact. `0` = each of them.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **grab**: object comes to the hand | 0 | 0.15 s | 0.12 s | 0.08 s, hand reaches out |
| **grab sound** by material | contact with the hand | soft | clear | with gear |
| carrying: object trails the hand | while held | hardly | light 0.05 m, heavy 0.2 m | heavy 0.3 m, body leans |
| line or spot where it will land | aiming | dots | dots and spot | spot only |
| wind-up before the release | 0 | none | 0.06 s | 0.12 s, charged longer on purpose |
| **release**: object leaves fast, arm follows through | after the wind-up | 0.2 s | 0.25 s | 0.35 s |
| **sound of air** | release | none | short | by speed |
| **impact**: sound, dust by strength | contact | sound | sound, 4 to 8 | burst, shake 0.3 |

**Build**: carrying code and values: [props that physics moves](../game-feel/movement.md#props-that-physics-moves-push-carry-throw). Throw velocity = aim direction × throw speed + the velocity of the thrower along the aim. Collision between object and thrower off for 0.2 s. Gravity of the held body off until the release, `Interpolate` on until the end of the flight. The shown path uses the same gravity and speed as the throw, with a fixed number of points. Impact strength from `Collision.impulse`. No blend into the pose of release and catch.
**Repeat, cancel**: hit, death and scene change drop the object with the speed it has; it never stays without gravity. A thrown object that comes back (axe, boomerang) flies faster from far away, so that the way has an upper time (God of War: 1.5 s).
**Mistakes**: heavy shown by a late reaction instead of slow acceleration; object pushed through walls while carried (hold it by forces, not by its Transform); object hits the thrower at the release; every small contact makes a sound.
**Check**: throw a light and a heavy thing with the sound off: which was heavier? Walk against a wall while carrying. Throw while running forward and backward.

## Merging objects (combining, fusing two into one)

**Perception**: "Two became one better one, because I put them together." **Fits / not**: merge and puzzle games, crafting on a table. Hundreds of merges per minute (chains): calm column, strength for the last one.
**Trigger**: the match is accepted. The new object exists in the rules from then on. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **possible partner shows itself** while dragging | before | outline | outline, 5 % scale | leans toward the other |
| **both move to the meeting point**, speeding up | 0 | 0.08 s | 0.12 s | 0.2 s, pulled apart a little first |
| flash that hides the change of the model | contact | none, short crossfade | 0.06 s, local | 0.1 s, local |
| **new object** pops up | contact | from 0.9, 0.12 s | from 0.7 to 1.1 to 1, 0.25 s | from 0.5 to 1.2 to 1, 0.4 s |
| **sound**: contact, then tone of the level | contact | one tone | tone rises with level | two layers and a short tail |
| particles from the contact outward | contact | none | 6 | 12 and a ring |
| neighbors are pushed or nod | contact | none | 3 % | 6 % |

**Build**: remove both, create one and update the score in one step, then animate three visuals from the pool. Meeting point = the one that did not move, or the center if both did. Effect for rare fusions: [card merge](../particle-recipes/card-reveal.md).
**Repeat, cancel**: chain: each step begins 0.12 to 0.2 s after the last, tone one step higher up to eight steps, particles not more; input stays open or the chain can be skipped. A grab of the new object during the pop ends the pop at size 1.
**Mistakes**: the old two are still visible beside the new one; the chain cannot be followed because all starts together; collider grows with the scale animation and pushes others around; growth beyond 1 before the player saw what it is.
**Check**: chain of five: can you point to where it began? Drag the result away at once: no jump, no second sound.
