# Melee hits: light hit, heavy hit, critical hit, making an attack feel heavier

Swords, fists, clubs, claws, from the press to the reaction of the target. Why it works, telegraphs: [combat](../game-feel/combat.md); [hit stop](../game-feel/hit-stop-time.md). Form of the recipes: [reading recipes](reading-recipes.md).

## Light melee hit (quick attack, punch, slash)

**Perception**: "I hit it." **Fits / not**: attacks that land many times a minute; not for poison, auras and other damage without a blow.
**Trigger**: the rules report a landed hit, once per target and swing. `0` = contact; the swing itself starts in the frame of the press.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **swing** reaches the contact pose | press | 0.12 s | 0.1 s | 0.07 s |
| **target flinches** away from the blow, does not interrupt it | 0 | 0.1 s, 5 % of its size | 0.15 s, 10 % | 0.2 s, 10 % |
| **hit sound**, different from the swing | 0 | soft | clear, 3 to 5 variants | with a short second layer |
| flash of the target | 0 | none | 0.08 s, half strength | 0.08 s, peak 0.9 |
| sparks or chips along the blow | 0 | none | 4 | 8 |
| vibration | 0 | none | 0.3 for 0.06 s | short pulse, 0.5 for 0.1 s |
| stop | 0 | none | none | 0.03 s, only if melee is the core |

No camera effect: it is kept for heavy hits. Miss: swing sound and recovery, nothing else.

**Build**: flinch on an additive Animator layer, entered without Exit Time. Trail and contact: [slash](../particle-recipes/sword-slash.md); surface: [impacts](../particle-recipes/muzzle-impact.md); sprite flash: [hit flash](../shader-recipes/sprite-color.md). Sweep the weapon volume between two positions.
**Repeat, cancel**: a second hit during the flinch starts it again from the current pose; the flash restarts, it does not get brighter. In a combo raise pitch and strength in small steps up to the last blow. Attacker interrupted before the contact: no hit, trail emission off.
**Mistakes**: the arc of light is stronger than the hit; the sound plays at the press instead of the contact; the hit volume moves with the flinch.
**Check**: five quick hits on one target: five contacts to count with the eyes closed, and the target stands where it stood.

## Heavy melee hit (charged attack, hammer, finisher)

**Perception**: "That had weight, and it moved him." **Fits / not**: slow or charged attacks, last blow of a combo; not for an attack used every second.
**Trigger**: landed hit of a heavy attack. `0` = contact.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **wind-up**, the last part held | press | 0.25 s, held 0.05 s | 0.35 s, held 0.1 s | 0.5 s, held 0.15 s |
| **strike**, wide arc | after the hold | 0.08 s | 0.06 s | 0.05 s |
| **target staggers**, then slides back, fast start, slow end | 0; slide after the stop | 0.3 s, 0.2 m | 0.4 s, 0.6 m | 0.6 s, 1.2 m |
| **sound**: sharp start and a low body | 0 | one layer | two layers | two layers and a tail |
| stop | 0 | none | 0.06 s | 0.1 s |
| sparks, dust at the feet | 0 | few | 10 | 16 and a ring |
| vibration | 0 | 0.4 for 0.08 s | 0.8 for 0.16 s | 1 for 0.2 s |
| camera kick in the direction of the blow | 0 | none | 0.5°, in 2D 0.1 m | 1°, in 2D 0.2 m |
| recovery of the attacker | 0 | 0.25 s | 0.35 s | 0.5 s |

**Build**: something moves in the frame of the press (shoulder, weapon back). Stagger, slide and recovery are rules: if the game has no such rule, only the picture of the target slides and leans, stays there while the weapon rests in the contact pose, and comes back slowly in the time of the stagger; offer the rest. The stop asks the owner of `Time.timeScale`, it does not set it: [hit stop](../game-feel/hit-stop-time.md#timetimescale-one-owner-never-save-set-and-restore). Screen part: [heavy hit](../post-processing-recipes/speed-impact.md).
**Repeat, cancel**: one swing through several targets: one stop, one kick, the loudest sound once, a reaction for each target. Interrupted in the wind-up: no trail, no sound of the strike, back to idle in 0.1 s. Dodge may cancel the wind-up in fast games; in slow ones the player is bound, and should see why.
**Mistakes**: the wind-up delays the answer to the press; the same reaction as for the light hit with more particles; the camera shakes in all directions, so the direction is lost; the target slides in a frozen pose during the stop.
**Check**: sound off, effects off: is it still clearly the heavier attack? If not, go on with the [order below](#make-an-existing-attack-feel-heavier-more-impact).

## Critical hit (weak point, backstab, lucky hit)

**Perception**: "That one was special." **Fits / not**: rare hits, best if the player earned them. If every third hit is critical, it is routine: only the sound and the number.
**Trigger**: the rules mark the hit as critical. `0` = contact.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **the reaction of the normal hit**, one step higher; a stagger only if the rules allow it | 0 | flinch | stagger | stagger |
| **a sound only this event has**, on top of the hit sound | 0 | light chime | bright, 0.2 s | bright, with a tail |
| **own mark**: number style, icon or shape of the sparks | 0 | number 10 % larger | number 30 % larger, own shape | and a star of light, 0.1 s |
| stop | 0 | none | 0.06 s | 0.1 s |
| vibration | 0 | none | two ticks | two pulses, 0.7 for 0.06 s each |

**Build**: change one thing nobody else uses instead of making everything larger. The number only if the game shows damage numbers. Multiplayer: the client shows a normal spark, the critical sign comes with the confirmation.
**Repeat, cancel**: several within a second: one sound and one stop. On a killing blow the [death](deaths-bosses.md) wins, the sound of the critical hit stays.
**Mistakes**: only the color of the number changes, which is lost in a crowd and for color-blind players; slow motion for a lucky roll ten times a minute.
**Check**: eyes on another enemy: do you still know that it was critical?

## Make an existing attack feel heavier (more impact)

**Perception**: "Same attack, but now it lands." For requests such as "the attack feels weak", "more punch", "no impact". Look first at what there is: does the target react at all, is the sound late, do rules and picture agree?

Change in this order; later steps cannot replace earlier ones. With someone watching: one step at a time at full speed, and stop as soon as it reads. **Cannot watch the result yourself: build steps 1 to 6**, each with the standard values of the [heavy hit](#heavy-melee-hit-charged-attack-hammer-finisher) and each to be switched off with 0. Stopping after the poses lost against a version with freeze, push and camera kick, although its hit was easier to read [trial].

1. **Timing.** Hold the end of the wind-up 0.05 to 0.15 s, make the strike itself shorter (0.03 to 0.07 s), the recovery 0.1 s longer. The first movement stays in the frame of the press. Total time and the moment of the hit are rules: they change damage per second, combos and dodges. Take the hold out of the strike and the slow start, or say what you changed.
2. **Pose.** Wider arc, body goes along, contact pose without a blend and visible for about 0.04 s. Then the weapon stops hard or pulls the body with it.
3. **Reaction of the target.** A larger pose, away from the blow, held longer. Stagger instead of flinch, or knockback, changes who is interrupted: only if the rules allow it, else let only the picture slide away 0.2 to 0.3 m and come back over 0.3 to 0.4 s. A target that springs back to its place at once takes the weight away again [trial].
4. **Sound.** Contact clearly louder and different from the swing; short sharp start plus a low body: [impact layers](../game-feel/sound.md). Cut silence from the start of the clip.
5. **Freeze.** 0.06 to 0.1 s, target trembles for that time. Then a burst at the contact point, if the place is unclear.
6. **Camera and vibration last**, small, in the direction of the blow.

- Lower the neighbors before you go beyond the values above: a light attack with less effect makes the heavy one heavier.
- The rules must agree: number of hits to kill, damage, stamina cost. A heavy look with little damage stays weak.
- Not asked: new damage values. Name them as a suggestion.

**Mistakes**: beginning with step 6; slowing the whole clip down, which feels like delay and not like weight; a stop for an attack that hits four times a second.
**Check**: play old and new without telling the tester which is which, then a short video of both. A video alone hides added delay.

Sources: Mattson, A Second Shot, GDC 2024, https://media.gdcvault.com/gdc2024/Slides/GDC+slide+presentations/Mattson_Derek_ASecondShot_Notes.pdf; God of War combat discussed by developers, https://blog.playstation.com/2022/10/04/game-developers-explain-what-makes-god-of-war-2018s-combat-tick/; Couture, Dead Cells weapons, https://www.gamedeveloper.com/design/designing-each-of-the-50-weapons-in-i-dead-cells-i-to-feel-distinctive; Williams, The Animator's Survival Kit, sections on anticipation and accents.
