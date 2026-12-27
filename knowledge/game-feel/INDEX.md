# Game feel: anything the player does, sees, hears or feels

Open when you build or change something a player triggers or notices: a jump, an attack, a hit, a pickup, a door, a button, a card, a reward, a camera, an effect, a sound. Requests rarely say "feedback" or "polish"; the thing itself decides. Leave it closed for internal code, tools, builds and servers. Unity 6.7.

## Decide before you write

1. **Meaning.** What must the player know at this moment, and what already tells them? Look at a similar action in the project and match its speed, strength and style. A calm game stays calm.
2. **Answer first.** Every input shows a visible or audible answer in the frame that handles it, even if the action itself has a wind-up, waits for a server or is refused.
3. **Level.** Rare and important may be strong; frequent must be small. Pick the level before the effects: [feedback plan](feedback-plan.md).
4. **Readable.** The next decision of the player (enemy, telegraph, landing place, price) stays visible while the effect runs.
5. **Everyone.** Nothing important through one sense only; shake, flashes and vibration can be turned down: [options](comfort-options.md).
6. **Clean.** It survives repetition, overlap, cancel, pause, pooling and scene change, and never changes rules, damage, difficulty or gameplay random numbers.

**How far to go unasked:** build the basic response with what the project has (its tween, audio, camera and effect code; no new package or manager). Name further ideas in one line instead of adding them. A finished request that needs nothing more is a good result; removing an effect can be one too. Missing sounds or art: leave serialized fields for them and say so.

## Pages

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
| reduced motion, shake, flashes, color, XR comfort | [comfort-options](comfort-options.md) |
| how much of all this fits the genre and style; the project's own direction | [genres-styles](genres-styles.md) |
| checking the result: latency, frames, video, playtest | [check-feel](check-feel.md) |

One interaction from start to end (timing, values, variants): [recipes](../game-feel-recipes/INDEX.md). How to build the effect itself: [particles](../particle-recipes/INDEX.md), [shaders](../shader-recipes/INDEX.md), [screen effects](../post-processing-recipes/INDEX.md), [lighting](../lighting-recipes/INDEX.md); code rules: [while you write C#](../coding/INDEX.md).

## Marks in these pages

No mark = established practice of shipped games. **[study]** = measured with players. **[engine]** = documented or checked Unity behavior. **[start]** = a value to begin tuning from, never a law. **[taste]** = a preference. **[trial]** = tried, not established.
