# Combat: attacks, telegraphs, hit reactions, group fights

Open when you build or change an attack, a hit, a block, a dodge, or an enemy that attacks. Single interactions with values: [melee hits](../game-feel-recipes/melee-hits.md), [defense and damage](../game-feel-recipes/defend-damage.md), [deaths and bosses](../game-feel-recipes/deaths-bosses.md), [shooting and explosions](../game-feel-recipes/shooting-explosion.md).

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

## Open only if

- the hit should freeze the picture for a moment, or anything sets `Time.timeScale`: [hit stop and slow motion](hit-stop-time.md)
- several kinds of feedback compete, or everything feels too strong: [feedback plan](feedback-plan.md)
- a server confirms the hits: [multiplayer](multiplayer.md)
- the enemy has to choose its attack: [AI behavior](../coding/ai-behavior.md)
- you build the effect itself: [slash](../particle-recipes/sword-slash.md), [impacts](../particle-recipes/muzzle-impact.md), [hit on the screen](../post-processing-recipes/speed-impact.md)

Sources: Unity 6000.7 [Time.timeScale](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Time-timeScale.html), [Animator.speed](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Animator-speed.html), [transitions](https://docs.unity3d.com/6000.7/Documentation/Manual/class-Transition.html); Nijman, The Art of Screenshake, https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games; Pichlmair, Johansen, Designing Game Feel, 2020, https://arxiv.org/abs/2011.09201; Anatomy of an Enemy Attack in Dark Souls 3, https://www.gamedeveloper.com/game-platforms/anatomy-of-an-enemy-attack-in-dark-souls-3; Mattson, A Second Shot, GDC 2024, https://media.gdcvault.com/gdc2024/Slides/GDC+slide+presentations/Mattson_Derek_ASecondShot_Notes.pdf; God of War combat discussed by developers, https://blog.playstation.com/2022/10/04/game-developers-explain-what-makes-god-of-war-2018s-combat-tick/; Napoli, Recalling the Leviathan Axe, https://gamedeveloper.com/design/recalling-the-leviathan-axe; Couture, Dead Cells weapons, https://www.gamedeveloper.com/design/designing-each-of-the-50-weapons-in-i-dead-cells-i-to-feel-distinctive; Spider-Man AI, https://www.gamedeveloper.com/programming/designing-ai-to-do-anything-a-spider-can-in-i-marvel-s-spider-man-i-; The Last of Us Part II melee, https://www.gamedeveloper.com/design/how-naughty-dog-defined-melee-attacks-and-behaviors-in-i-the-last-of-us-part-ii-i-; Ghost of Tsushima combat, https://blog.playstation.com/?p=344024; Riot Games, Clarity in League, https://www.leagueoflegends.com/en-us/news/dev/clarity-in-league/; Halo Infinite season 1 outcomes, https://www.halowaypoint.com/news/season-1-outcomes-report; abstracts: Simons, Chabris, 1999, https://doi.org/10.1068/p281059, Abrams, Christ, 2003, https://doi.org/10.1111/1467-9280.01458, Delmas et al., 2022, https://doi.org/10.1016/j.apergo.2021.103628, Vicencio-Moreira et al., 2014, https://doi.org/10.1145/2556288.2557308; Swink, Game Feel, chapters 2, 4, 9, 11, 15 and 16; Williams, The Animator's Survival Kit, sections on anticipation and accents; Thomas, Johnston, The Illusion of Life, chapter 3.
