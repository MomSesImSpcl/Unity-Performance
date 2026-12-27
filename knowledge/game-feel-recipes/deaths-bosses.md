# Deaths and bosses: enemy death, boss death, boss phase transition, transformation

Endings and turning points of a fight. Group rules: [combat](../game-feel/combat.md); [hit stop and slow motion](../game-feel/hit-stop-time.md). Form of the recipes: [reading recipes](reading-recipes.md).

## Enemy death (kill, defeat, destroyed enemy)

**Perception**: "It is gone, and I did that." **Fits / not**: every enemy that leaves the fight; in swarms the calm column, whatever the style.
**Trigger**: the rules say dead. `0` = that frame, the same as the last contact. In this frame it stops being a target, an obstacle and a danger; score and loot are booked.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **last pose**, thrown in the direction of the blow | 0 | 0.3 s, sinks down | 0.5 s, falls | 0.8 s, flies 1.5 m |
| **closing sound**, one step above the hit | 0 | soft | clear | two layers |
| **body leaves**: fade, dissolve, sink | after the fall | 0.3 s | 1 s wait, 0.6 s | stays, darker, up to a cap |
| burst at the body | 0 | 4 puffs | 12 | 20 and debris |
| stop | 0 | none | 0.06 s | 0.1 s |
| last enemy of the fight | 0 | none | 0.1 s stop | 0.15 s, then 0.5 s at scale 0.3 |
| loot appears | 0.2 s | place | small arc | arc and light |
| vibration | 0 | none | 0.4 for 0.1 s | 0.7 for 0.15 s |

**Build**: leaving: [disintegration](../particle-recipes/disintegration.md), [dissolve](../shader-recipes/dissolve-burning.md); robots and barrels: [explosion](shooting-explosion.md#explosion-grenade-barrel-ground-slam). Ragdoll at once for extreme hits only; after others play the hit pose for 0.1 to 0.2 s first. A figure that is only knocked down must look different from a dead one. The death effect belongs to a pooled object, not to the enemy, or it vanishes with it. Offer a setting that replaces blood.
**Repeat, cancel**: ten deaths within 0.2 s: one stop, two or three sounds, bursts merged. Hits on the dying body do nothing. Back to the pool: pose, material, collider and speed at their start values.
**Mistakes**: still blocks shots while it falls; corpses look like living enemies; the stop of each kill makes a swarm stutter; loot hides in the smoke.
**Check**: kill one of three enemies standing close together: is it clear at once which two are left?

## Boss death (final blow, end of a boss fight)

**Perception**: "It is over. I won." **Fits / not**: once or a few times per game; for a stronger normal enemy use the strong column above.
**Trigger**: health of the boss reaches 0. `0` = last contact. Save, reward and door are booked now, not after the show: a player who quits in the middle has still won.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **danger ends**: attacks, projectiles and helpers of the boss vanish, the player cannot die any more | 0 | same | same | same |
| **final contact** | 0 | pose held 0.2 s | stop 0.15 s, 0.5 s at 0.3 | stop 0.2 s, 1 s at 0.25 |
| **music ends** or turns | 0 | fades 1 s | cut, then silence 0.5 s | cut, silence 1 s |
| **boss breaks down** in stages, pauses between them | 0.7 s | 1 s, one stage | 2 s, two stages | 4 s, three stages, growing |
| camera shows the boss | 0.7 s | stays with the player | slight pull out | shot of its own, 2 s |
| last burst, body leaves | end of the stages | fade | burst, light | large, screen lit up to 0.3 s |
| rest: nothing new | after | 1 s | 1.5 s | 2 s |
| reward, name, exit | after the rest | same | same | same |

**Build**: one owner runs the stages (Timeline or a short coroutine on a manager, not on the boss); unscaled time where slow motion runs. Skipping jumps to the end state, also for the save. Pieces: [disintegration](../particle-recipes/disintegration.md), [explosion](../particle-recipes/explosion.md), [shockwave](../post-processing-recipes/shockwave.md).
**Repeat, cancel**: second damage event at 0 health: ignored. Player and boss die in the same frame: decide it in the rules, not by the order of calls. On a repeated fight half as long, or skippable from the first second.
**Mistakes**: the player dies to a projectile of a dead boss; all stages equally strong, so there is no peak; five flashes in a row (at most three per second); control locked without a sign.
**Check**: quit during the scene and load: is the victory there? Skip at each stage: the same end state?

## Boss phase transition, transformation (second phase, enrage, power-up form)

**Perception**: "It has changed, now other rules hold." **Fits / not**: a new set of attacks or a new form, also for the player's own transformation. More damage alone does not need it.
**Trigger**: a health limit or a rule. `0` = the running attack is stopped and its signs and hit volumes are gone.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **break**: attack stops, boss staggers | 0 | 0.3 s | 0.5 s | 0.6 s with stop 0.1 s |
| **gathering**: crouches, light and particles move inward, rising sound | after the break | 0.5 s | 1 s | 1.5 s |
| **change** in one moment: new silhouette, new color, roar | after gathering | 0.2 s | 0.2 s | 0.2 s with shockwave |
| **invulnerable** and shown as such: other sound, sparks slide off | 0 to end | same | same | same |
| surroundings change (light, music, floor) | with the change | music layer | music, light | and arena |
| camera | with the change | none | slight pull out | shake 0.5, pull out |
| **first new attack** with a long sign | 0.5 s after | 1.5 x | 1.5 x | 1.5 x |

**Build**: the new look stays for the whole phase, readable as a silhouette, or players forget which rules hold. Excess damage of the last hit: limit health to the value of the phase, so that no phase is skipped by accident. Material and dissolve: [dissolve](../shader-recipes/dissolve-burning.md), [energy](../shader-recipes/energy.md); light: [boss arena](../lighting-recipes/boss-arena.md). If a wave pushes the player away, announce it and do no damage without a warning.
**Repeat, cancel**: at the second try shorter, or let the player move freely during it. Death of the player in the transition resets material, light and music. Transformation of the player: control stays, or comes back within 0.5 s.
**Mistakes**: hits do nothing and nobody says why; old projectiles still fly; the peak comes late in the scene; only the color changes.
**Check**: one picture before, one after, in gray: which phase is it? Beat the limit with one very strong hit: is the transition still right?

Sources: Pichlmair, Johansen, Designing Game Feel, 2020, https://arxiv.org/abs/2011.09201; Nijman, The Art of Screenshake, https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games; Rosen, An Indie Approach to Procedural Animation, GDC 2014, https://gdcvault.com/play/1020049/Animation-Bootcamp-An-Indie-Approach; Riot Games, Clarity in League, https://www.leagueoflegends.com/en-us/news/dev/clarity-in-league/; AbleGamers, Accessible Player Experiences, https://accessible.games/accessible-player-experiences/; Xbox Accessibility Guideline 118, https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-118-photosensitivity; Tomizawa, Ishikawa, 2024, https://www.scitepress.org/Papers/2024/124614/124614.pdf.
