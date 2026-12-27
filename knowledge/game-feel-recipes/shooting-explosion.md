# Shooting and explosions: firing a weapon, muzzle flash, recoil, reload, projectile, magic projectile, explosion

Everything that hits from a distance. Aiming: [aim](../game-feel/aim-selection.md); hits and hit volumes: [combat](../game-feel/combat.md). Form of the recipes: [reading recipes](reading-recipes.md).

## Weapon firing (shot, muzzle flash, recoil, automatic fire)

**Perception**: "It fired, now, and with force." **Fits / not**: guns, bows, turrets. The shot is an attempt: the strongest answer belongs to the hit, or it covers what the player wants to know.
**Trigger**: the rules let the shot go. `0` = the frame of the press; no wind-up on ordinary weapons.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **shot sound**, hard start, cut silence | 0 | soft | clear, 3 to 5 variants | with low layer |
| **weapon kicks back**, slow return | 0 | 2 cm, 0.1 s | 5 cm, 0.15 s | 8 cm, 0.2 s |
| **muzzle flash**, small in automatic fire (see Repeat) | 0 | 0.04 s | 0.05 s, new angle each shot | 0.06 s with light |
| tracer or projectile | 0 | thin | clear | bright |
| camera kick against the shot | 0 | none | 0.3°, back in 0.1 s | 0.8°, back in 0.15 s |
| smoke, casing | 0.03 s | none | 1 puff, casing | 3 puffs, casing |
| vibration | 0 | none | tick | 0.6 for 0.06 s |
| hit sign at the target | impact | small | spark, sound, marker | same, stronger |

**Recoil that moves the aim is a rule**, the kick of the picture is not: keep two values. For sustained fire let the sideways part come back faster than the upward one, so that it settles into a climb the player can learn to counter.
**Build**: [muzzle flash, tracer, impact](../particle-recipes/muzzle-impact.md); light 0.06 s: [flash light](../lighting-recipes/moving-lights.md#flicker-flash-pulse-beacon). Impact smoke lasts longer and is denser than muzzle smoke, so that both are told apart. The flash sits beside the aim point, not on it.
**Repeat, cancel**: automatic fire: first shot full, from the third on 60 %, camera offset with a ceiling; one loop with an end sound, or a cap of voices. Vibration as one weak continuous signal, not a pulse per shot. More than three shots per second pass the [flash limit](../game-feel/comfort-options.md#flash-limits-photosensitive-epilepsy): keep all muzzle flashes visible at the same time under about 1 % of the screen together, or flash at most three times per second and show the other shots by kick, smoke and sound. The light on the surroundings then stays steady and weak instead of flashing; no full-screen flash, no exposure change. Weapon switched or player dead: loop, vibration and light end in this frame.
**Empty**: a dry click at the press and the ammunition display moves; never silence.
**Mistakes**: every shot shakes like an explosion; flash hides the target; the sound of the hit is lost under the next shot; fire presses are ignored during the cooldown without a sign.
**Check**: hold the trigger for five seconds: can you still aim, and do you hear which shots hit?

## Weapon reload (magazine, shells, recharge)

**Perception**: "Not ready, not ready, ready." **Fits / not**: weapons with a magazine; for short cooldowns a small ring at the crosshair is enough.
**Trigger**: press, or automatically after the last shot. `0` = press. T = length from the rules.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **weapon goes down** | 0 | 0.1 s | 0.08 s | 0.08 s |
| **steps with their own sounds**: magazine out, in | 0.2 T, 0.6 T | two clicks | clicks by material | with a jolt of the weapon |
| **ready**: bolt or lock, weapon comes up | 0.9 T | click | click, 0.1 s | click with overshoot |
| ammunition display | when the magazine is in | number | number pops 10 % | and the bar fills |
| vibration | same | none | tick at "ready" | tick at "in" and "ready" |

**Build**: rounds are added in the moment "magazine in", which is a time in the rules, not an Animation Event. Several short clips or steps with a spring kick instead of one long clip make variation and interruption cheap. With eyes on the enemy the sound must tell the progress.
**Repeat, cancel**: pressing again does nothing. Sprint, dodge, weapon switch cancel: before "in" nothing is gained, after it the rounds stay. Shell by shell: each one counts, fire ends the loop. A fire press in the last 0.1 s is kept and fires on "ready" ([buffer](../game-feel/input-response.md)).
**Mistakes**: display full at the start or only after the last movement of the hand; the clip is longer than the rule; reload cannot be broken off when an enemy appears.
**Check**: look at the enemy, not at the weapon: do you fire at the first possible moment?

## Projectile and magic projectile, from launch to impact (fireball, arrow, spell, rocket)

**Perception**: "I sent it, there it goes, it struck." **Fits / not**: everything with a visible flight. Bullets faster than the eye: line and impact, see above.
**Trigger**: press for the cast, release for the flight, contact for the impact. Each phase has one owner.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **cast pose** and gathering light | press | 0.05 s | 0.1 s | 0.25 s, heavy spells |
| **launch**: burst at the hand, sound, recoil of the arm | release | sound | small burst | burst, light, camera kick 0.5° |
| **core and tail**, direction readable in a still picture | flight | core, short tail | tail 0.3 s | tail 0.5 s, light |
| flight sound, bound to the object | flight | none | quiet | clear, rises when it comes near |
| **impact**: sound and burst along the surface | contact | small | burst, target reacts | burst, ring; heavy spells 0.06 s stop |
| rest: embers, scorch mark | after contact | none | 0.5 s | 2 s |
| vibration | launch, contact | none | tick, 0.5 for 0.1 s | 0.6 for 0.06 s, 0.8 for 0.16 s |

**Build**: effect by element: [magic projectile](../particle-recipes/magic-projectile.md). The visible size of the core is the hit volume; a halo beyond it is much weaker. Press and launch need a complete answer of their own, because the impact comes later. The tail is detached at the impact and fades alone. Returning or homing objects: limit the time of the way (one shipped game: 1.5 s) by raising the speed.
**Projectiles of enemies**: slower, in the color reserved for danger, with a dark or light edge that stands out from every ground; launch sound from their direction.
**Repeat, cancel**: interrupted during the cast: light collapses in 0.1 s, no launch. End of the range: shrinks and fades without the impact. Teleport or reuse from the pool: clear the trail first.
**Mistakes**: the impact plays at the centre of the target instead of at the contact point; a white ball without direction; full explosion for a miss against a wall; the tail disappears with the projectile.
**Check**: stop the video in mid-flight: from where to where? Two projectiles of friend and enemy in gray: which one is dangerous?

## Explosion (grenade, barrel, ground slam)

**Perception**: "Big, there, stay away", and shortly after "I can see again". **Fits / not**: rare and strong events; a chain of small ones uses the calm column.
**Trigger**: the rules apply the area damage. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **warning** if it can hurt the player: true radius on the ground, sound | before | 1 s | 0.8 s | 0.8 s |
| **flash and fireball** | 0 | 0.3 s | 0.45 s | 0.6 s |
| **sound**: sharp start, low body, tail | 0 | one layer | two | three, others lowered 0.4 s |
| **things nearby react**: enemies thrown, props pushed | 0 | small push | push by distance | push, ragdoll |
| ring | 0.02 s | none | 0.3 s | 0.3 s and [shockwave](../post-processing-recipes/shockwave.md) |
| camera shake by distance: full near, none at four radii | 0 | none | 0.4 | 0.7 |
| debris, then smoke | 0.03 s, 0.12 s | puff | 6 pieces, 1.5 s | 10 pieces, 2.5 s |
| [light](../lighting-recipes/moving-lights.md#flicker-flash-pulse-beacon), full at once, then falling to 0 | 0 | none | 0.5 s | 0.5 s, brighter |
| stop | 0 | none | none | 0.06 s, only the player's own |
| vibration by distance | 0 | 0.3 for 0.1 s | 0.6 for 0.2 s | 1 for 0.35 s |

**Build**: layers and materials: [explosion](../particle-recipes/explosion.md); picture close by: [screen part](../post-processing-recipes/speed-impact.md). The ring ends at the radius of the damage, the fire **as it is seen** at about half of it: at a third it looked weak inside its ring, at 0.6 to 0.7 it hid the enemy beside it [trial]. Soft textures show only about half of what the values say: let spawn radius + way + half the particle size add up to about the whole radius of the damage, and look at a picture. After about 0.3 s the middle is thin enough to see enemies behind it, and the smoke is drawn behind the characters or stays thin. Damage does not depend on particles. Throwing characters is a rule ([knockback](../game-feel/movement.md)); props and loose parts may always fly.
**Repeat, cancel**: chain: one full, the others within 0.2 s smaller; add shake only up to the ceiling; one screen flash.
**Mistakes**: smoke hides the fight for two seconds; the same strength at 5 m and at 50 m; the drawn radius is smaller than the damage; sound a little earlier than the picture.
**Check**: throw three in a row into a group: do you still know where the enemies are, and who died?

Sources: Chmielarz, Making the gun come to life, https://www.theastronauts.com/2019/03/making-gun-come-to-life/; Nijman, The Art of Screenshake, https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games; Rosen, An Indie Approach to Procedural Animation, GDC 2014, https://gdcvault.com/play/1020049/Animation-Bootcamp-An-Indie-Approach; Napoli, Recalling the Leviathan Axe, https://gamedeveloper.com/design/recalling-the-leviathan-axe; Riot Games, Clarity in League, https://www.leagueoflegends.com/en-us/news/dev/clarity-in-league/.
