# Combat: attacks, telegraphs, hit reactions, group fights

Open when you build or change an attack, a hit, a block, a dodge, or an enemy that attacks. Single interactions with values: [melee hits](../game-feel-recipes/melee-hits.md), [defense and damage](../game-feel-recipes/defend-damage.md), [deaths and bosses](../game-feel-recipes/deaths-bosses.md), [shooting and explosions](../game-feel-recipes/shooting-explosion.md).

## Anatomy of an attack: wind-up, active frames, recovery

| Phase | Attack of the player | Attack of an enemy |
| --- | --- | --- |
| wind-up | short: light 0.05 to 0.1 s, heavy 0.2 to 0.5 s with the hold at its end [start]. Something moves in the frame of the input | it is the message to the player: long enough to see, decide and act |
| active (can hit) | 0.05 to 0.15 s [start] | short, often only 2 to 4 frames in one measured action game. A long one punishes a dodge that was right |
| recovery | the price, longer for stronger attacks | the opening for the player: a clear end pose, then the way back |

- **The rules own these times in seconds**, the clip is fitted to them. A clip length, a blend or an Animation Event must not decide when damage happens; events may drive dust and cloth sounds: [animation](animation-motion.md), also for transitions without Exit Time.
- **Being locked in is accepted if the player chose a strong move** and sees why. Keep light attacks short or cancellable. Write per attack from when a dodge, the next attack and movement may cancel it. Presses during the attack are buffered: [input](input-response.md).
- **Fast blades skip bodies.** 0.06 s are three physics steps of 0.02 s. Test the volume between the last and the present position, not only the present pose ([shape casts](../coding/physics.md#queries-rays-overlaps-shape-casts)). Each target counts once per swing.
- **Contact pose**: cut to it without a blend and show it for at least 0.04 s [start], in seconds: a single frame at 144 fps is too short to see.
- **A miss** gets the swing, its quiet sound and the recovery, nothing more. The strong effects belong to the hit: [feedback plan](feedback-plan.md).

**Weight** comes from contrast: a hold at the end of the wind-up, a fast strike on a wide arc, a clear contact pose, a larger reaction of the target, a longer recovery. It does not come from a slow start: the first movement still answers the press. Weapons differ in rhythm, sound and target reaction before they differ in particles. Damage must agree: an attack that looks heavy and needs ten hits feels weak. Order of changes: [make an attack feel heavier](../game-feel-recipes/melee-hits.md#make-an-existing-attack-feel-heavier-more-impact).

## Telegraphs: enemy attacks the player can read

- **Begin with a change** from still to moving, together with a sound, on the attacker or its target and in the danger color of the game. Busy players miss other signs, even in the middle of the screen: [feedback plan](feedback-plan.md).
- **One pose per attack**, readable as a silhouette, weapon away from the body. The same sign always means the same attack.
- **Length**: at least about 0.35 s from the sign to the hit [start] (measured by an outside analyst in one hard action game). Add the start-up of the player's dodge and the input delay; for an area on the ground, the time to walk out of its center. Longer for a new move, an attacker off screen, beginners and touch controls.
- **The defense sets the length.** If striking first is the only answer, short wind-ups are fine. Adding a dodge or parry means longer and larger signs on all enemies, not only on new ones.
- **Say which answer fits** (block, parry, dodge, leave the area): own shape and own sound for each, not color alone.
- **A marked area on the ground is the hit volume**, neither larger nor smaller. Nothing may look easier to dodge than it is.
- **The player's own effects stay below the enemy's signs** in brightness, size and time: [visual feedback](visual-feedback.md).

## Hit reaction: the target first

Look for the cause of a weak hit in the reaction of the target and in the hit volumes first. Effects, sound and vibration on a weak base only add noise.

1. In the contact frame the target snaps into a hit pose, pushed away from the blow.
2. Two or three steps: **flinch** on an additive layer, does not interrupt; **stagger**, interrupts; **knockdown or launch**. All channels step together.
3. **What interrupts or moves the target is a rule, not decoration.** If the game has no stagger or knockback, let only the picture jolt and offer the rest ([knockback](movement.md)). Decide who can be interrupted by what, with a limit, or fast attacks lock an enemy (or the player) in place for good. Show armor differently: no pose change, duller sound, other sparks.
4. Feedback moves the picture (a child object), never the hit volume or the collider.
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

- Enemies with a lot of health need a visible state (bar, cracks, posture). A shield shows how much of it is left, not only that it is there.
- Damage numbers only where the player decides by numbers. Else they are clutter.

## Fights against groups

- **Attack token**: only the enemy who holds it may attack; the others move, threaten and wait. Pass it on when the holder is too far away or staggers. Begin with one token for the melee group [start].
- **Off screen**: attackers there have lower priority and a longer wind-up, with a sound from their direction.
- After a successful dodge the group waits briefly, so that the player can use the opening.
- Do not raise difficulty with health first, and let ordinary enemies parry rarely: both make hits feel useless.
- A camera further away with less shake helps to follow several enemies, a close one gives force [taste]: [camera](camera.md).

## Fair hit volumes

- **In doubt for the player**, single player and co-op: the volume of the player's weapon may be a little larger than it looks, that of an enemy attack a little smaller or active up to 0.05 s later. Help for shots: [aim assist](aim-selection.md).
- **Between players**: exact, the same for everyone, no hidden help: [multiplayer](multiplayer.md).
- Test with volumes drawn on screen, frame by frame: weapon tip, crouched target, target in the back of the player.

## Open only if

- the hit should freeze the picture for a moment, or anything sets `Time.timeScale`: [hit stop and slow motion](hit-stop-time.md)
- several kinds of feedback compete, or everything feels too strong: [feedback plan](feedback-plan.md)
- a server confirms the hits: [multiplayer](multiplayer.md)
- the enemy has to choose its attack: [AI behavior](../coding/ai-behavior.md)
- you build the effect itself: [slash](../particle-recipes/sword-slash.md), [impacts](../particle-recipes/muzzle-impact.md), [hit on the screen](../post-processing-recipes/speed-impact.md)

Sources: Anatomy of an Enemy Attack in Dark Souls 3, https://www.gamedeveloper.com/game-platforms/anatomy-of-an-enemy-attack-in-dark-souls-3; Mattson, A Second Shot, GDC 2024, https://media.gdcvault.com/gdc2024/Slides/GDC+slide+presentations/Mattson_Derek_ASecondShot_Notes.pdf; Pichlmair, Johansen, Designing Game Feel, 2020, https://arxiv.org/abs/2011.09201; Spider-Man AI, https://www.gamedeveloper.com/programming/designing-ai-to-do-anything-a-spider-can-in-i-marvel-s-spider-man-i-; Ghost of Tsushima combat, https://blog.playstation.com/?p=344024.
