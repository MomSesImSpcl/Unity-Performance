# How to read the game feel recipes, and what holds for all of them

Read once before the first recipe. Each recipe is one section and stands alone.

## The parts of a recipe

- **Perception**: the one sentence the player should have in mind. If your build does not say it, no value below helps.
- **Fits / not**: where to use it and where to leave it out.
- **Trigger**: the moment in code that starts it. One owner; nobody else plays the same feedback.
- **Timing table**: rows are parts in the order they start; `0` is the trigger or the contact, as the recipe says. Columns:
  - **Calm**: restrained games (cozy, simulation, management, puzzle) and everything that happens many times a minute.
  - **Standard**: begin here if the project gives no direction.
  - **Strong**: arcade and action, or a rare event. Not a goal; the calm column is as finished as this one.
- **Basic response**: the rows in bold. Without a wish from the user build only these, and name the others in one line.
- **Build**: what is special about the implementation, with links to the pages that hold the code.
- **Repeat, cancel**: what a second start, an interruption and the pool do.
- **Mistakes** and **Check**: what usually goes wrong, and how you see that it works.

**Every number is a value to begin tuning from [start]**, unless a mark says something else ([marks](../game-feel/INDEX.md#marks-in-these-pages)). Values belong together: change timing first, then strength, one at a time. Units: seconds, metres, degrees; "10 %" means of the object's own size; shake and vibration from 0 to 1.

## What holds for every recipe

- **Existing look first.** Read a similar interaction in the project and take over its speed, curves and strength. A recipe never overrides that.
- **The rules do not wait for the feedback.** Damage, item and money change at once; animation shows it. Exception: the design says that the wind-up is part of the rule.
- **Code**: pooled objects, no allocation per event, cached references, frame-rate-independent movement: [while you write C#](../coding/INDEX.md), [tweens](../coding/tweens.md), [spawning](../coding/spawning.md). Particles, shaders and screen effects come from their own recipes.
- **Interruption**: keep the rest pose in a field, start from the current value, end exactly on the rest value. `OnDisable` resets everything the feedback changed: [clean end](../post-processing-authoring/effect-lifecycles.md).
- **Pause**: feedback of the game stops with it, feedback of menus runs on unscaled time.
- **Everyone**: the message arrives through at least two senses, never by color alone; shake, flash, zoom and vibration follow the player's [options](../game-feel/comfort-options.md). At most three flashes in any second.
- **Multiplayer**: own input answers at once, results only when they are true, and nothing plays twice: [multiplayer](../game-feel/multiplayer.md).

## Verify any recipe

1. Play it once: does an onlooker say the sentence under "Perception" without being told?
2. Ten times in a few seconds: still readable, no growing offset, volume or particle count?
3. Interrupt it at every stage (cancel, damage, pause, death, scene change): is everything back at rest?
4. Sound off, then vibration and shake off, then in gray: is the message still there?
5. Record it and step through the frames: does the first change come in the frame that handles the input, does everything of the contact start in one frame? [Check](../game-feel/check-feel.md).

## Example: how a recipe looks

```markdown
## Lever pulled (switch, interact)

**Perception**: "I moved something heavy, and it did something over there." **Fits / not**: rare levers; not for light switches used all the time.
**Trigger**: the frame in which the interaction is accepted. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **lever turns**, fast start, hard stop | 0 | 0.25 s | 0.3 s | 0.4 s with 5 % overshoot |
| **sound**: grip at once, stop at the end | 0 and end | quiet | clear | with low layer |
| dust at the joint | end | none | 4 particles | 10 particles |

**Build**: ... **Repeat, cancel**: ... **Mistakes**: ... **Check**: ...
```
