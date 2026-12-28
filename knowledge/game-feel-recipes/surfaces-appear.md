# Footsteps, water splash, surface impact, destruction, something appears or disappears

Six interactions between things and the world around them. One table of surfaces for all of them, wind and weather: [environment](../game-feel/environment.md). Which effect for which message: [visual feedback](../game-feel/visual-feedback.md).

## Footsteps (walk, run, sneak)

**Perception**: "I walk here, on this ground, this fast." **Fits / not**: every visible or first-person walker. A small figure in a strategy or management view needs none, or one quiet sound per group. Landing: [jump and landing](jump-landing.md).
**Trigger**: the foot touches the ground, from the phase of the walk (its [rate](../game-feel/animation-motion.md#feet-that-do-not-slide-gait-by-distance)) or from an Animation Event, never both. `0` = contact.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **sound** by surface, 3 to 5 variants | 0 | quiet | walk quiet, run clear | run with a low layer |
| dust, only loose ground | 0 | none | run: 3 puffs, 0.3 s | walk 2, run 5 |
| drops, only wet ground | 0 | none | 3 | 6 |
| print in snow, sand, mud | 0 | soft, 10 s | 30 s | 60 s |
| equipment, cloth | 0 to 0.05 s | none | every step, very quiet | clear when running |
| camera bob in first person | with the phase | none | 0.01 m | 0.02 m |

**Build**: code that reads the surface, blend trees, Terrain: [footsteps as a system](../game-feel/environment.md#footsteps-as-a-system). Dust: [ground contact](../particle-recipes/ground-contact.md). Prints are pooled decals, left and right, turned to the walking direction. Bob follows its own [setting](../game-feel/comfort-options.md).
**Repeat, cancel**: the most frequent sound of the game, so it is the quietest that still counts. Shuffled variants, no vibration, no shake, except steps of giants (0.3 near them). Stopping plays no late step. In the air the phase stands still and landing starts it anew.
**Mistakes**: steps from a timer, which go on against a wall; steps of twenty companions at full volume; the same step on wood and grass.
**Check**: walk across a border of two surfaces with the picture off: can you name both? Walk against a wall, stop, turn on the spot.

## Water splash (something falls into water)

**Perception**: "This went in, this heavy, this fast." **Fits / not**: characters, stones, tools, bullets. Not for wading: rings and a wake while moving.
**Trigger**: the object crosses the surface downward. Strength from 0 to 1 = falling speed / speed of a high fall, times a size factor. `0` = crossing. Scale all rows with the strength.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **sound**: entry | 0 | drop or plop | splash | splash with a low layer |
| **ring** on the surface, opens and fades | 0 | 1, 0.6 s | 2, 0.8 s | 3, 1.2 s |
| drops thrown up and to the sides | 0 | 4 | 12 to 16, 0.5 s | 30, 0.8 s |
| crown or sheet of water | 0 | none | from middle strength | 0.3 s, as high as the object |
| column in the middle, second small splash | 0.15 to 0.3 s | none | none | only heavy things |
| foam, bubbles | 0.1 s | none | 1 s | 2 s |
| wet look, drops on the body | leaving the water | none | 3 s | 8 s |

**Build**: a pebble gives a thin splash, a heavy rock a wide one with a column that rises after the impact; that order shows the weight. Drops, crown and wake: [liquids](../particle-recipes/liquids.md). Position at the height of the visible wave, not at the flat plane of the collider: [water](../shader-recipes/water.md). When the camera itself goes under: change picture and sound in the same frame.
**Repeat, cancel**: one splash per object until it was out by its own height; things that float up and down cross the surface all the time. Many objects at once become one splash. Leaving: smaller, drops fall from the body.
**Mistakes**: drops additive and glowing; rings float above waves or on land near the shore; every size sounds the same.
**Check**: let a pebble, a crate and the character fall from two heights: can the six be told apart? Swim on the spot for ten seconds: no series of splashes.

## Surface impact (something hits wood, stone, metal, glass, flesh)

**Perception**: "It hit there, and that is made of metal." **Fits / not**: bullets, tools, weapons against walls, dropped things. Hits on enemies are a message of their own: [hits](melee-hits.md). Explosions: [shooting](shooting-explosion.md).
**Trigger**: contact with point, normal, surface and strength. For physics `Collision.impulse` divided by the mass, with a lower limit so that lying things stay silent. `0` = contact.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **sound** by surface | 0 | quiet | clear, two strengths | three strengths, room tail |
| **particles** by surface | 0 | 2 to 3 | 6 to 10 | 15 |
| flash at the point, only metal and stone | 0 | none | 0.05 s | 0.06 s, light |
| hole, scratch, dent | 0 | none | pooled, 32 at most | 128 at most |
| the thing itself wobbles or rolls back | 0 | small | visible | visible |
| tool or weapon bounces off | 0 | none | 0.1 s | 0.15 s |

| Surface | Particles | Sound |
| --- | --- | --- |
| metal | streaks, bright, fall fast | high, rings on |
| stone | chips and dust | hard, short |
| wood | few long splinters | dull, dry |
| earth, sand | low dust, clods | soft, low |
| glass | flat glittering pieces | very high, pieces after it |
| cloth, plants | fibers, leaves | rustle |

**Build**: particles per material: [impacts](../particle-recipes/muzzle-impact.md); one shared system: [code](../game-feel/visual-feedback.md#an-effect-built-entirely-by-c-or-an-editor-script). Along the normal, leaning a little toward the way it came from. The sound changes what the thing seems to be made of, so change both together.
**Repeat, cancel**: rapid fire: sound capped at three voices, holes replace the oldest. Decals on moving things are children of the thing and go with it.
**Mistakes**: gray puff for everything; a pile of crates that rattles for ever; holes hanging in the air after the wall is gone; decal on glass (URP decals do not appear on transparent surfaces).
**Check**: shoot at every material with the sound off, then with the picture off. A wall under rapid fire for ten seconds: can you still see an enemy in front of it?

## Environmental destruction (wall, bridge, tree, building)

**Perception**: "The place itself has changed, and I can use it or must get away." **Fits / not**: planned, rare breaks of large parts. Crates and vases: [breaking an object](doors-breaking-use.md). Not as decoration behind a fight: it draws the eye away from the enemies.
**Trigger**: the last hit or the script. `0` = the moment in which it gives way. The warning lies before it.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **warning**: cracks, creaking, dust falls | before 0 | 1.5 s | 1 s | 0.7 s, longer if it can hit the player |
| **the piece gives way**, slowly at first | 0 | 1 s | 1 to 1.5 s | 1.5 to 2.5 s |
| **sound**: break, falling, impact | 0 and impact | one, soft | three layers | low layer, others ducked |
| impact of the main mass | end of the fall | small | dust ring, shake 0.3 | dust ring, shake 0.6, vibration 0.6 |
| small pieces | 0 and impact | 5 | 15 | 40, in two waves |
| dust hides the exchange of the models | 0 to impact | thin | medium | thick, free after 1.5 s |
| new way or danger becomes visible | after the dust | light | light, view free | light, camera turns once if the player lets it |

**Build**: big parts by animation or prepared pieces, small ones by particles; both share speed and direction. Large things fall slowly for their size; a fast bridge looks like a toy. Way and collider change at one fixed moment that the player can see, and a place where somebody stands gets a safe answer (push out, damage by rule). Dust: [explosion](../particle-recipes/explosion.md). The state is saved at `0`.
**Repeat, cancel**: once. Loading a save, skipping, dying in the middle: end state at once, without the show. Several at a time: only the nearest gets shake and low layer.
**Mistakes**: dust hides an attack; pieces block the way that was meant to open; rubble looks like cover but is none; shake as long as the fall instead of at the impact.
**Check**: does somebody new go to the opening without help? Stand under it, on it and behind it. Frame time at the impact.

## Object spawning (appear, materialize, enemy or item enters)

**Perception**: "This is new, here, and from now on it counts." **Fits / not**: enemies, items, buildings, summoned things in view. Off screen: spawn without a show. A list of things at the start of a level: one common entrance, not fifty.
**Trigger**: the rule decides that it appears. `0` = first sign. The thing counts from the row "ready", and that moment must be visible.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **sign at the place** (mark, light, shadow); enemies always | 0 | 0.2 s | 0.3 s, enemy 0.5 s | 0.5 s, enemy 0.8 s |
| **sound**, from the place | 0 | soft | rising | rising, then a low hit |
| **thing appears** by scale, dissolve or a fall | after the sign | 0.2 s, fast start | 0.3 s, 5 % overshoot | 0.4 s, 10 % overshoot |
| burst at the ground | full size | none | 8 | 20 and a ring |
| light | full size | none | none | 0.15 s |
| **ready**: idle pose, collider on, can be taken or attacks | end | 0.4 s | 0.6 s, enemy 0.8 s | 0.9 s, enemy 1.2 s |

**Build**: scale from the ground up, from 0.2 instead of 0, on a visual child. Dissolve: [teleport look](../shader-recipes/dissolve-burning.md); particles that gather: [disintegration in reverse](../particle-recipes/disintegration.md); summoning circle: [portal](../particle-recipes/portal.md). Items that fly out of a chest or an enemy land beside the player, never behind a wall. Realistic style: no scaling and no light; it comes through a door, falls or is unpacked.
**Repeat, cancel**: groups 0.05 to 0.1 s apart, with one common sound and the full burst only for the first. Choose a free place before the sign shows; taken at "ready": wait or push out gently. Pool: scale, dissolve value and collider back to the start.
**Mistakes**: an enemy hits during its entrance, or can be killed before it is visible; it appears behind the player without a sound; every pickup with the entrance of a boss.
**Check**: look away and listen: do you know where? The first attack of an enemy still shows its full [telegraph](../game-feel/combat.md) after "ready".

## Object disappearance (despawn, collected, dissolve, vanish)

**Perception**: "It is gone, for this reason, and I need not look for it." **Fits / not**: collected, used up, time over, dead, teleported. Pickup: [objects](objects.md). Death: [deaths](deaths-bosses.md). Clean-up far away or behind the player: no show at all.
**Trigger**: the rule takes it away. `0` = that frame; from now on it can not be touched, hit or taken, also while it is still visible.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **warning if time runs out**: pales, sinks or blinks | 3 s before 0 | paler | 2 blinks per second | 2, in the last second 3 |
| **collider and highlight off** | 0 | at once | at once | at once |
| **it leaves**: shrinks, sinks, dissolves or flies away | 0 | 0.15 s | 0.2 to 0.3 s | dissolve 0.6 to 1 s |
| **sound** with the reason | 0 | soft, falling | clear | clear, with tail |
| particles from its shape | 0 | none | 6 | 20, drift away |
| something stays: mark, shadow, dust | end | none | 0.5 s | 2 s |

**Build**: the way of leaving names the reason: to the player = collected; upward and light = released; into the ground = cleaned up; into pieces = broken; edge of light = magic. Shrinking and sinking start slowly and end fast ([easing](../game-feel/easing.md)), so the sound answers first. Dissolve: [burning, teleport](../shader-recipes/dissolve-burning.md), parts that fly off: [disintegration](../particle-recipes/disintegration.md). A fade by transparency shows the inside of 3D models and changes sorting; dissolve, shrinking and sinking do not.
**Repeat, cancel**: comes back in the middle (undo, respawn): from the current state backward. Many at once: 0.03 s apart, one sound. Object destroyed or scene change: effects that should finish run on their own pooled object.
**Mistakes**: gone from one frame to the next, so that people search for it; an enemy that vanishes looks as if it fled; the shadow stays; many things blink at once over a large area.
**Check**: ask somebody who watched: why did it go away? Run through the place in the frame after `0`.

Sources: Williams, The Animator's Survival Kit (how materials fall and splash); Jonasson, Purho, Juice It or Lose It, 2012, https://www.gdcvault.com/play/1016487/juice-it-or-lose; Swink, Game Feel, chapters 8, 12 and 15; Unity, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Collision-impulse.html.
