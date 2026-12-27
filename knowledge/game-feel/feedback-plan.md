# Feedback plan: which channels, how strong, how long, and what wins when much happens at once

Open when one event gets more than one kind of feedback (picture, sound, camera, vibration), or when effects compete, repeat quickly or feel like too much.

## Choose the level first

The level follows importance and how often the event comes, not how easy an effect is to add. All values are [start].

| Level | Example | Motion | Camera | Particles, light | Sound | Vibration | Length |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ambient | wind, idle | slow, steady, no sudden starts | none | few, dim | quiet bed | none | endless |
| routine: many times a minute | step, hover, coin, swing | small | none | 0 to 6 particles | short, quiet, varied | none or a tick | up to 0.15 s |
| minor | light hit, pickup, button press | scale or offset by 5 to 10 % | none | one small burst | clear | tick | 0.1 to 0.3 s |
| significant: a few per minute | heavy hit, kill, purchase | 10 to 25 % | slight | burst and a short light | two layers | short pulse | 0.2 to 0.5 s |
| major: a few per session | boss phase, level-up | staged | clear, once | several stages | ducks the rest | strong, short | 0.5 to 2 s |
| exceptional: once or twice per game | boss death, ending | scene of its own | staged | staged | music reacts | staged | 2 s and more, can be skipped |

- Both ends lose. In one action RPG, players had less fun and played worse with no effects and with extreme effects than with a medium or high amount (3,018 players) [study]. Between medium and high, the study reports no difference: stay off the ends, then work on timing and fit.
- **Give the amplification to the result, not to the attempt.** Strong effects on every sword swing, hit or miss, lowered the feeling of competence below plain feedback; the same effects only on a hit raised it (1,699 players, one game) [study]. The attempt keeps a plain, immediate answer. Scale kill above hit above swing.
- Shake, freeze and slow motion say "great force". Keep them for the upper three levels, so that something is left for the boss.
- If the event already reads clearly, add nothing. If a second effect repeats what the first says, take one away.
- Match the strongest comparable event in the project. A new pickup louder than the old kill is wrong however good it looks.

## One event, several channels

1. **One lead channel** says what happened. For something at one place on the screen: the object itself (pose, flash, scale). For something off screen: sound plus a mark on the screen.
2. **Supporting channels** add what the lead cannot: sound for force and material, camera for size, particles for direction and surface, vibration for contact.
3. All say the same thing: same direction, same strength step, same material. A light tap with a heavy boom reads as a fault. Step all channels together when the event gets stronger.
4. Order of work: motion of the object, then sound, then particles, then camera and vibration. Stop as soon as it reads.

## When each part starts

| Moment | What belongs there |
| --- | --- |
| before the action | what can be done or is coming: highlight, telegraph, wind-up of enemies |
| the frame that handles the input | a cheap answer: pose, sound, pressed state. The full result may follow |
| contact | the strongest frame: hit pose, flash, sound, burst, shake, vibration, all in this frame |
| confirmation (server, save, shop) | only what would be a lie before: reward, hit marker, new balance: [multiplayer](multiplayer.md) |
| after | slow end: debris, smoke, counter, health bar |
| recovery | nothing new; the player must see that control is back |

- **Sound is never early.** Viewers notice sound about 45 ms before the picture but forgive about 125 ms after it (speech on television; aim tighter for hits) [study]. Cut silence from the start of the clip. The same holds for vibration.
- An effect that peaks in the middle of its time feels late. Peak in the first third, then fall slowly.
- An input answer that has to wait for a wind-up, a server or a file: show the cheap part now.

## Many events at the same time

Decide per channel what happens at the second event, or ten at once add up to noise:

| Channel | Rule |
| --- | --- |
| hit stop, slow motion, screen flash, vignette | the strongest wins, never the sum |
| camera shake | add up to a ceiling; small events have a lower ceiling than large ones |
| sound | cap per clip group, vary, merge equal ones in a few milliseconds to one slightly louder: [sound](sound.md) |
| vibration | the strongest per motor |
| particles | cap per kind; merge hits close together into one burst |
| numbers and messages | merge into one that counts up; queue only what must be read |
| animation of one object | restart from the current pose, never queue |

**Priority when they compete:** danger to the player, then the answer to their own input, then the result for others, then rewards, then ambience. Lower the unimportant ones instead of raising the important one. Reserve one color, one sound and one shape for danger, and use them for nothing else.

**Repeats:** make the first one full, the next ones smaller and shorter, and let a pause of about 1 s [start] bring the full one back. A combo goes the other way: small steps upward with a ceiling. Random variety keeps a sound from tiring but did not raise curiosity or motivation in the one study that tested it [study].

**A cue that must work the hundredth time** (low health, incoming attack): keep its meaning (color, shape) and change its motion a little; identical warnings lose attention [study, not in games]. It must resemble what the player is watching for or start to move: people busy with a task miss other things, even in the middle of the screen [study].

## Build it without a new framework

- Use what the project has: its tween, audio, camera and pooling code. No feedback manager, event bus or package for this.
- Gameplay decides and raises the event once, with strength from 0 to 1, position, direction and surface. Presentation listens and never changes the result: [systems](../coding/systems.md).
- One owner per event. An animation event, a collision and the damage code that all play the hit sound play it three times.
- Tuning values are serialized with unit and range; feel random numbers do not come from the gameplay random source.
- **Every ending is planned**: cancel, second start, pause, death, scene change, return to the pool. Each sets the value back to rest: [clean end of effects](../post-processing-authoring/effect-lifecycles.md).
- Test: the same event ten times in two seconds, with another strong one in between, then in pause. Can you still see what to do next? [Check](check-feel.md).

Sources: Kao, The Effects of Juiciness in an Action RPG, 2020, https://doi.org/10.1016/j.entcom.2020.100359 (abstract); Kao, Ballou, Gerling, Breitsohl, Deterding, How does Juicy Game Feedback Motivate?, 2024, https://doi.org/10.1145/3613904.3642656; Hicks, Dickinson, Holopainen, Gerling, Good Game Feel, 2018, https://dl.digra.org/index.php/dl/article/view/936/; ITU-R BT.1359-1, 1998; Anderson et al., 2016, https://doi.org/10.1080/07421222.2016.1243947 (abstract); Simons, Chabris, 1999, https://doi.org/10.1068/p281059 (abstract); Abrams, Christ, 2003, https://doi.org/10.1111/1467-9280.01458 (abstract); Riot Games, Clarity in League, https://www.leagueoflegends.com/en-us/news/dev/clarity-in-league/; Swink, Game Feel, chapters 9, 12, 15 and 19; Norman, The Design of Everyday Things, chapters 1 and 5.
