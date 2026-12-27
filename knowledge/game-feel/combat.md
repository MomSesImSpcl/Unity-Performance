# Combat: attacks, telegraphs, hit reactions, group fights, hit stop and slow motion

Open when you build or change an attack, a hit, a block, a dodge, an enemy that attacks, or anything that sets `Time.timeScale`. Single interactions with values: [melee hits](../game-feel-recipes/melee-hits.md), [defense and damage](../game-feel-recipes/defend-damage.md), [deaths and bosses](../game-feel-recipes/deaths-bosses.md), [shooting and explosions](../game-feel-recipes/shooting-explosion.md).

## Anatomy of an attack: wind-up, active frames, recovery

| Phase | Attack of the player | Attack of an enemy |
| --- | --- | --- |
| wind-up | short: light 0.05 to 0.1 s, heavy 0.15 to 0.35 s [start]. Something moves in the frame of the input | it is the message to the player: long enough to see, decide and act |
| active (can hit) | 0.05 to 0.15 s [start] | short, often only 2 to 4 frames in one measured action game. A long one punishes a dodge that was right |
| recovery | the price, longer for stronger attacks | the opening for the player: a clear end pose, then the way back |

- **The rules own these times in seconds**, the clip is fitted to them. A clip length, a blend or an Animation Event must not decide when damage happens: the documentation does not say what becomes of events in blends, interruptions and long frames [engine]. Events may drive sounds and dust.
- **Input-driven transitions have no Exit Time**, or the attack waits for a point in the old clip [engine]: [animation](animation-motion.md).
- **Being locked in is accepted if the player chose a strong move** and sees why; a heavy punch in a classic fighting game takes control for about 0.75 s. Keep light attacks short or cancellable. Write per attack from when a dodge, the next attack and movement may cancel it. Presses during the attack are buffered: [input](input-response.md).
- **Fast blades skip bodies.** 0.06 s are three physics steps of 0.02 s. Test the volume between the last and the present position, not only the present pose ([shape casts](../coding/physics.md#queries-rays-overlaps-shape-casts)). Each target counts once per swing.
- **Contact pose**: cut to it without a blend and show it for about 0.04 s [start], also at 120 frames per second, where a single frame is too short to see.
- **A miss** gets the swing, its quiet sound and the recovery, nothing more. The strong effects belong to the hit: [feedback plan](feedback-plan.md).

**Weight** comes from contrast: a hold at the end of the wind-up, a fast strike on a wide arc, a clear contact pose, a larger reaction of the target, a longer recovery. It does not come from a slow start: the first movement still answers the press. Weapons differ in rhythm, sound and target reaction before they differ in particles. Damage must agree: an attack that looks heavy and needs ten hits feels weak. Order of changes: [make an attack feel heavier](../game-feel-recipes/melee-hits.md#make-an-existing-attack-feel-heavier-more-impact).

## Telegraphs: enemy attacks the player can read

- **Begin with a change**: from still to moving, together with a sound. The start of a movement draws the eye, movement that goes on does not [study, laboratory].
- **One pose per attack**, readable as a silhouette, weapon away from the body. The same sign always means the same attack.
- **Length**: at least about 0.35 s from the sign to the hit, taken from one measured action game [start]. Add the start-up of the player's dodge and the input delay. Longer for a new move and for an attacker off screen.
- **The defense sets the length.** If striking first is the only answer, short wind-ups are fine. Adding a dodge or parry means longer and larger signs on all enemies, not only on new ones.
- **Say which answer fits** (block, parry, dodge, leave the area): own shape and own sound for each, not color alone.
- **A marked area on the ground is the hit volume**, neither larger nor smaller. Nothing may look easier to dodge than it is.
- **Put the warning on the attacker or its target.** Busy people miss signs that do not resemble what they watch, even in the middle of the screen [study, not in games].
- **The player's own effects stay below the enemy's signs** in brightness, size and time. Clutter lowers search performance, for experts too (58 people, game pictures) [study].

## Hit reaction: the target first

Look for the cause of a weak hit in the reaction of the target and in the hit volumes first. Effects, sound and vibration on a weak base only add noise.

1. In the contact frame the target snaps into a hit pose, pushed away from the blow.
2. Two or three steps: **flinch** on an additive layer, does not interrupt; **stagger**, interrupts; **knockdown or launch**. All channels step together.
3. **What interrupts is a rule, not decoration.** Decide who can be interrupted by what, and show armor differently: no pose change, duller sound, other sparks. Without a limit, fast attacks lock an enemy in place for good; the same holds for the player.
4. Move the picture (a child object), never the hit volume or the collider.
5. Location-based reactions need volumes that follow the bones: several capsules on the spine, the thigh split so that shots near the knee count as leg hits.

## Hit confirmation: which hit was it

The player must tell these apart with the eyes on the next enemy, so sound and shape carry them, never color alone.

| Outcome | Target | Sound | Extra |
| --- | --- | --- | --- |
| hit | flinch or stagger | clear impact, by strength | sparks along the blow |
| critical, weak point | larger pose | a sound only this event has | own shape or number style |
| blocked | small jolt, stays | dull or metallic, shorter | sparks at the shield |
| immune, armored | no reaction | dry click | own sign that says "no effect" |
| kill | falls, leaves | closing sound | one step above the hit |
| miss | none | only the swing | none |

- Enemies with a lot of health need a visible state (bar, cracks, posture). An effect that says "shield" without saying how much is left was reworked in a shipped shooter.
- Damage numbers only where the player decides by numbers. Else they are clutter.

## Fights against groups

- **Attack token**: only the enemy who holds it may attack; the others move, threaten and wait. Pass it on when the holder is too far away or staggers. Begin with one token for the melee group [start].
- **Off screen**: attackers there have lower priority and a longer wind-up, with a sound from their direction.
- After a successful dodge the group waits briefly, so that the player can use the opening.
- Do not raise difficulty with health first, and let ordinary enemies parry rarely: both make hits feel useless.
- A camera further away with less shake helps to follow several enemies, a close one gives force [taste]: [camera](camera.md).

## Fair hit volumes

- **In doubt for the player**, single player and co-op: the volume of the player's weapon may be a little larger than it looks, that of an enemy attack a little smaller or active up to 0.05 s later. A larger target area and shots bent toward the target worked in tests with shooters [study]. Shape casts instead of rays for bullets and arrows.
- A shot that covers the target almost fully should hit. Judge it by what the player saw: the picture can be some frames behind the input.
- **Between players**: exact, the same for everyone, no hidden help; [multiplayer](multiplayer.md).
- Test with volumes drawn on screen, frame by frame: weapon tip, crouched target, target in the back of the player.

## Hit stop (freeze frame): when and how long

A hit stop holds the contact pose for a moment. It shows force; it does not repair a weak pose or a missing reaction.

| Event | Whole game stops [start] |
| --- | --- |
| rapid fire, damage over time, many small hits | none |
| light hit | none; 0.03 to 0.05 s where melee is the core of the game |
| heavy hit, critical hit, parry | 0.06 to 0.1 s |
| last enemy of a fight | 0.15 s, then 0.5 s at scale 0.3 |

- **No proven length exists.** Shipped games go from about 0.02 s per hit in a shooter, over 0.05 to 0.1 s in a platformer, to a ceiling near 0.5 s in a fighting series, where only the two fighters stop. A stop of the two figures may be longer than one of the whole game.
- Too long turns unpleasant: in one small test (16 players, only the dying enemy slowed) near 0.54 s [study].
- Scale it with damage, with a factor per attack and a cap. Weak edges and projectiles get less, a blocked hit less than the same hit unblocked.
- Seconds, not frames: 0.03 s are two frames at 60 fps and one at 30. A new `timeScale` acts from the next frame [engine], so the contact frame is still drawn normally.
- **Not** in rhythm games or against a real clock (use the local form below), not where aiming goes on during the hit. In VR very short and with vibration: a long stop of the hand lowers the feeling of control [study].
- Longer than about 0.1 s: keep a little motion (target moves on into the pain pose, attacker creeps, or scale 0.05 instead of 0), or it looks like a stutter.

**Several at once**: the strongest wins, never the sum: `end = max(end, now + length)`. One swing through five enemies is one stop. Leave at least 0.1 s of play between two stops [start]; in this gap only a stronger step gets through. Where other fighters can act during the stop, keep it short.

**Slow motion** is for moments that come a few times per session. It eases in and out ([values and look](../post-processing-recipes/gameplay-time.md)), a hit stop cuts.

**Player option**: one strength setting for stops and slow motion, down to off. Wishes for the strength of hit feedback differed by a factor of six [study]. The hit must read without them: [options](comfort-options.md).

## What keeps running while `Time.timeScale` is 0

| Part | Rule |
| --- | --- |
| input | read and buffered; a press during the stop counts after it. `Update` runs, `FixedUpdate` does not [engine]: read it in `Update` |
| rules | damage, death and score happen at contact, not after the stop |
| target | shakes on the spot, sideways on the ground, vertically in the air, fading to 0 over the stop; only the picture moves |
| flash, camera shake | unscaled time, or the target stays white for the whole stop. Cinemachine impulses follow `Time.time` unless `CinemachineImpulseManager.Instance.IgnoreTimeScale` is set [engine] |
| sparks | Particle Systems follow scaled time and stay on their first frame; `main.useUnscaledTime` for the contact burst [engine] |
| sound, vibration | sound is not slowed or stopped by `timeScale` [engine]; end vibration by unscaled time |
| physics | no steps, no collision messages [engine]. Knockback begins after the stop |
| interface | unscaled; Animators there need `AnimatorUpdateMode.UnscaledTime` [engine] |

At scale 0.3 the physics steps come only 15 times per real second (0.02 s step). Interpolate the bodies in view, or scale `Time.fixedDeltaTime` as well and let the same owner set it back [engine].

## `Time.timeScale`: one owner, never save, set and restore

A hit saves 1 and sets 0. The player opens the menu, which saves 0 and sets 0. The hit ends and sets 1: the game runs behind the menu. The menu closes and sets 0: the game is frozen for good.

- **One component writes `timeScale`** (and `fixedDeltaTime`). Others hand in a request: scale, and a length or "until I release it". Each frame it decides anew: pause menu open: 0; else the lowest scale of all living requests; else the base speed, which is a value too if the game has a speed option.
- **Unscaled clock for the end of a request**, standing still while the pause menu is open. `WaitForSeconds` never returns at scale 0 [engine].
- **The owner outlives the figures.** An enemy that dies during a stop started by its own coroutine takes the end with it.
- Scene change, restart and return to the title drop all requests; statics are reset for play without domain reload.
- `Time.timeScale == 0` is not "paused": keep an own pause flag, or a hit stop closes and opens things that listen for pause.

**Only the two figures** (needed in multiplayer, good with crowds): `Animator.speed` 0 on both. It does not stop their particles, sounds or physics [engine]: multiply own movement with the same factor and start the knockback afterwards. Here too the speed is computed (base speed times stop factor), not saved and restored.

**Multiplayer**: never `timeScale`. Freeze only the picture of the two figures, only on the screen of the player who hit; everybody else sees normal movement. Players of a VR tennis game found the stop of the other one uncomfortable, and seeing only their own kept the force of the hit [study]. The simulation runs on and the pose catches up: [multiplayer](multiplayer.md).

**Check**: open the menu during the stop; destroy the target during the stop; ten hits in one second; load a scene during slow motion; 30 and 120 fps. Afterwards the game runs at base speed.

## Open only if

- several kinds of feedback compete, or everything feels too strong: [feedback plan](feedback-plan.md)
- a server confirms the hits: [multiplayer](multiplayer.md)
- the enemy has to choose its attack: [AI behavior](../coding/ai-behavior.md)
- you build the effect itself: [slash](../particle-recipes/sword-slash.md), [impacts](../particle-recipes/muzzle-impact.md), [hit on the screen](../post-processing-recipes/speed-impact.md)

Sources: Unity 6000.7 [Time.timeScale](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Time-timeScale.html), [Animator.speed](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Animator-speed.html), [transitions](https://docs.unity3d.com/6000.7/Documentation/Manual/class-Transition.html); Sakurai, Thinking About Hitstop, 2015 (fan translation), https://sourcegaming.info/2015/11/11/thoughts-on-hitstop-sakurais-famitsu-column-vol-490-1/; SmashWiki, Hitlag, https://www.ssbwiki.com/Hitlag; Berry, Thorson, Celeste player code, https://github.com/NoelFB/Celeste; Nijman, The Art of Screenshake, https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games; Tomizawa, Ishikawa, Dynamic Hit Stop, 2024, https://www.scitepress.org/Papers/2024/124614/124614.pdf; abstracts: Ban, Ujitoko, Hit-Stop in VR, 2021, https://doi.org/10.1109/WHC49131.2021.9517129, Noguchi et al., 2024, https://doi.org/10.18974/tvrsj.29.4_239, Seki, Ishikawa, 2026, https://doi.org/10.1145/3772363.3798911; Pichlmair, Johansen, Designing Game Feel, 2020, https://arxiv.org/abs/2011.09201; Anatomy of an Enemy Attack in Dark Souls 3, https://www.gamedeveloper.com/game-platforms/anatomy-of-an-enemy-attack-in-dark-souls-3; Mattson, A Second Shot, GDC 2024, https://media.gdcvault.com/gdc2024/Slides/GDC+slide+presentations/Mattson_Derek_ASecondShot_Notes.pdf; God of War combat discussed by developers, https://blog.playstation.com/2022/10/04/game-developers-explain-what-makes-god-of-war-2018s-combat-tick/; Napoli, Recalling the Leviathan Axe, https://gamedeveloper.com/design/recalling-the-leviathan-axe; Couture, Dead Cells weapons, https://www.gamedeveloper.com/design/designing-each-of-the-50-weapons-in-i-dead-cells-i-to-feel-distinctive; Spider-Man AI, https://www.gamedeveloper.com/programming/designing-ai-to-do-anything-a-spider-can-in-i-marvel-s-spider-man-i-; The Last of Us Part II melee, https://www.gamedeveloper.com/design/how-naughty-dog-defined-melee-attacks-and-behaviors-in-i-the-last-of-us-part-ii-i-; Ghost of Tsushima combat, https://blog.playstation.com/?p=344024; Riot Games, Clarity in League, https://www.leagueoflegends.com/en-us/news/dev/clarity-in-league/; Halo Infinite season 1 outcomes, https://www.halowaypoint.com/news/season-1-outcomes-report; abstracts: Simons, Chabris, 1999, https://doi.org/10.1068/p281059, Abrams, Christ, 2003, https://doi.org/10.1111/1467-9280.01458, Delmas et al., 2022, https://doi.org/10.1016/j.apergo.2021.103628, Vicencio-Moreira et al., 2014, https://doi.org/10.1145/2556288.2557308; Swink, Game Feel, chapters 2, 4, 9, 11, 15 and 16; Williams, The Animator's Survival Kit, sections on anticipation and accents; Thomas, Johnston, The Illusion of Life, chapter 3.
