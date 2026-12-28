# Game feel: anything the player does, sees, hears or feels

Open when you build or change something a player triggers or notices: a jump, an attack, a hit, a pickup, a door, a button, a card, a reward, a camera, an effect, a sound. Requests rarely say "feedback" or "polish"; the thing itself decides. Leave it closed for internal code, tools, builds and servers. Unity 6.7.

## The basic response: build this unasked, and no more

1. **Look first.** What must the player know at this moment, and what already tells them? If it reads clearly, add nothing. Otherwise match the speed, strength and style of a similar event in the project. A calm game stays calm.
2. **Answer in the frame that handles the input**, visibly or audibly, even if the action has a wind-up, waits for a server or is refused. Read presses in `Update`, not in `FixedUpdate`.
3. **The thing itself moves, and one sound.** Pose, scale, offset or color; often: 5 to 10 % for 0.1 to 0.2 s, rare and important: up to 25 % for 0.2 to 0.5 s [start]. Fast start, slow end. The sound starts in the same frame, without silence at the start of the clip, and varies a little if it repeats. Motion that the rule causes anyway (a jump goes up) does not count as this response. Where the player must tell two cases apart, such as a block and a perfect parry, each gets its own pose and sound.
4. **The result is stronger than the attempt**: hit above swing, purchase above click; all of it starts in the frame of the contact. Shake, freeze, slow motion, screen flash and vibration are not part of the basic response: only for strong, rare events, and after reading their page.
5. **Rules do not wait for it.** Damage, items and money change at once. Feedback never changes rules, difficulty or gameplay random numbers. Online, show a reward, a hit marker or a new balance only when it is confirmed.
6. **One owner, clean end.** One place starts the feedback of an event. The rest value stands in a field; a second start begins at the current value; the end is exactly the rest value; `OnDisable` resets. It survives ten starts in two seconds, cancel, pause, pooling and scene change. Menus run on unscaled time.
7. **Readable for everyone.** The next decision (enemy, telegraph, landing place, price) stays visible. Nothing important through one sense or by color alone. Shake, flashes and vibration follow the player's [options](comfort-options.md); at most three flashes in any second over the whole screen.

Use what the project has (tween, audio, camera, effects): no new package, no feedback manager. Start it from a component that is already on the object, with the references it already has: a new component that someone must add by hand is not seen until then. Name further ideas in one line instead of adding them; removing an effect can be the answer too. Missing sound or art: a serialized field, silent when empty, and say so. What you did not see or hear while the game ran, name as open. **The last line of your answer** says what the player now sees and hears at that moment, or why you added nothing.

**Asked for more** ("heavier", "juicier", "feels late"): take the recipe or the page below, and change timing and the reaction of the target before you add effects.

## Pages

**First the recipe of your interaction**: [recipes](../game-feel-recipes/INDEX.md) give timing and values from calm to strong; the bold rows are the basic response. Then what the recipe leaves open:

| You build | Read |
| --- | --- |
| several channels for one event, how strong, how long, what wins when much happens at once | [feedback-plan](feedback-plan.md) |
| reading input for an action: buffer, coyote time, hold, cancel, delay, touch | [input-response](input-response.md) |
| aiming, picking a target, snapping, stick dead zones and curves, sensitivity | [aim-selection](aim-selection.md) |
| walking, running, dashing, rolling, sliding, climbing, knockback, weight, vehicles, objects moved by physics | [movement](movement.md) |
| jumping, falling, landing | [jump](jump.md) |
| character animation in play: wind-up, blending, interruption, root motion | [animation-motion](animation-motion.md) |
| a value that moves over time: easing, durations, overshoot, springs, smoothing | [easing](easing.md) |
| attacks, hits, blocks, dodges, enemy telegraphs, bosses, deaths | [combat](combat.md) |
| hit stop, slow motion, pause, anything that sets `Time.timeScale` | [hit-stop-time](hit-stop-time.md) |
| a camera that follows, frames, zooms, shakes, kicks or changes field of view | [camera](camera.md) |
| particles, flashes, trails, decals, overlays in play | [visual-feedback](visual-feedback.md) |
| what sounds when, layers, variation, ducking | [sound](sound.md) |
| controller or phone vibration | [haptics](haptics.md) |
| buttons, menus, dragging, bars, counters, notifications | [interface](interface.md) |
| rewards, loot, level-up, score, combos, failure | [rewards](rewards.md) |
| grass, water, weather, footsteps, props that react | [environment](environment.md) |
| feedback for actions that a server confirms | [multiplayer](multiplayer.md) |
| options: reduced motion, shake, flash limits, second sense, XR comfort | [comfort-options](comfort-options.md) |
| a project you do not know yet: its own direction; what genre and style bear | [genres-styles](genres-styles.md) |
| checking the result: frames, delay, stress cases, playtest; what a symptom such as "floaty" means | [check-feel](check-feel.md) |

How to build the effect itself: [particles](../particle-recipes/INDEX.md), [shaders](../shader-recipes/INDEX.md), [screen effects](../post-processing-recipes/INDEX.md), [lighting](../lighting-recipes/INDEX.md); code rules: [while you write C#](../coding/INDEX.md).

## Marks in these pages

No mark = established practice of shipped games. **[study]** = measured with players. **[engine]** = documented or checked Unity behavior. **[start]** = a value to begin tuning from, never a law. **[taste]** = a preference. **[trial]** = tried, not established.
