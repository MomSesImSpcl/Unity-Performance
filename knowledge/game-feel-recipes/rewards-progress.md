# Recipes: reward reveal, level-up, achievement, progress completed

The show around something the player has already received. Why, how big, what may be skipped, honest rewards: [rewards](../game-feel/rewards.md). Words and columns: [reading recipes](reading-recipes.md).

## Reward reveal (chest, loot, item presentation, pack opening)

**Perception**: "This is what I got, and this is how good it is." **Fits / not**: chests, quest rewards, end of a level. Common finds during play need only name and picture at the edge of the screen. Draws paid with real money: no build-up and no light, and the odds stand before the payment ([honest rewards](../game-feel/rewards.md#honest-rewards)).
**Trigger**: `0` = the player opens it. The item is drawn, booked and saved before the show; online the server has answered, until then only the first row plays.

| Part | Start | Calm | Standard | Strong, rare only |
| --- | --- | --- | --- | --- |
| **answer to the press**: lid, seal, card moves | 0 | 0.1 s | 0.1 s | 0.15 s |
| build-up: inward light, rising sound | 0.1 s | none | 0.2 s | 1 s, music steps back |
| **item appears**, sound and flash in the same frame | after the build-up | fade, 0.15 s | from 0.6 to 1.1 to 1, 0.35 s | same, 0.45 s, ring and stars |
| **name, amount, rarity** as text and symbol | with the item | at once | 0.1 s later | 0.2 s later |
| light beam, rays, confetti | after the item | none | rays, faint | beam 1 to 2 s, confetti once |
| **what changes**, next step | 0.3 s after the item | text | text and arrow | text and arrow |

**Build**: beam, ring and stars: [reward effects](../particle-recipes/rewards.md); rays and scale: [reward highlight](../shader-recipes/ui-controls.md); cards: [card reveal](../particle-recipes/card-reveal.md); paper: [confetti](../particle-recipes/confetti.md). Several items: 0.1 s apart, ordered from common to rare, then all stand still together.
**Repeat, cancel**: a press during the build-up shows the item, the next press closes. The second time the same kind of chest is opened, use the calm column; ten at once are one screen. Closed or crashed in the middle: nothing is lost.
**Mistakes**: the item is hard to see behind its own light; gold light for a common item; the first press is not accepted; a duplicate celebrated like a new one.
**Check**: open twenty in a row by pressing one button quickly: how long does it take, and do you know afterwards what you got?

## Level-up (rank up, new skill, experience bar full)

**Perception**: "I am stronger now, in this." **Fits / not**: rare levels with a real change. If levels come every minute, use the calm column.
**Trigger**: `0` = the level has risen.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **sound of its own**, used for nothing else | 0 | short tone | short phrase, 0.8 s | phrase, 1.5 s, music steps back |
| **"Level 5"** near the figure or at the edge | 0 | 1.5 s | 2 s | 2.5 s |
| ring and streaks upward at the figure | 0 | none | 0.5 s | 0.8 s, light |
| **what is new**: "health 100 to 110", new skill | 0.3 s | in the menu | under the text | under the text |
| mark on the menu: points to spend | 0 | dot | dot and number | dot and number |
| vibration: [tick, short pulse](../game-feel/haptics.md#start-values-for-a-gamepad-and-what-the-recipes-mean) | 0 | none | tick | short pulse |

**Build**: effect at the figure: [level-up in reward effects](../particle-recipes/rewards.md). In a fight everything stays short and off the enemies, and the choice waits until the player opens it. If the game gives full health on level-up, the health bar shows it as healing.
**Repeat, cancel**: three levels at once: one message "Level 4 to 7", one sound. Death in the same moment: the message moves to the next calm screen.
**Mistakes**: a window over the running fight; time stops without need; only the number is told, not what it brings; same phrase as for an achievement.
**Check**: level up in the middle of a fight: do you get hit because of it? Afterwards, can you say what became better?

## Achievement unlock (trophy, milestone, collection entry)

**Perception**: "The game noticed what I did." **Fits / not**: rare deeds. If the platform (Steam, console) shows its own message, add none of your own for the same thing.
**Trigger**: `0` = unlocked, or the next calm moment.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **message slides in** at the edge, away from the fight | 0 | fade, 0.15 s | 0.25 s | 0.3 s |
| **picture, name, for what** | 0 | text | picture and text | picture, text, rarity in % |
| **sound** | 0 | none or quiet | short, soft | short phrase |
| sweep over the picture | 0.3 s | none | once | once, few sparks |
| stays, then leaves | | 3 s | 4 s | 5 s |

**Build**: one queue for all messages, equal ones merged: [notifications](../game-feel/interface.md#tooltips-waiting-notifications). The whole list can be read later in a menu, so nobody has to catch it.
**Repeat, cancel**: several at once: one after the other, at most 3, then "and 4 more". Pause, cutscene, dialogue and boss hold the queue. Scene change does not delete it.
**Mistakes**: it covers dialogue, chat or the map; a sound that the player takes for danger; praise for the first press of a button.
**Check**: unlock five in one second in a fight: is the fight still readable, and is every one in the list?

## Progress completion (experience bar, quest step, collection complete)

**Perception**: "That brought me this far, and this part is done." **Fits / not**: bars and lists after a level, quest steps, crafting, download with a real end.
**Trigger**: `0` = progress has changed; `full` = the bar reaches its end.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **bar fills from the old to the new value**, new part in a lighter color | 0 | 0.3 s | 0.6 s | 0.9 s |
| **gain as a number**: "+120", "3 of 5" | 0 | text | text | text runs |
| rising tone while it fills | 0 | none | quiet | clear, stops with the bar |
| **full: sign changes** (check mark, new frame) | full | 0.1 s | 0.2 s, flash in the bar 0.1 s | 0.3 s, flash and 8 stars |
| **sound of completion** | full | tick | tone | tone and tail |
| next goal appears | full + 0.3 s | at once | fade | fade |

**Build**: bar: [meters](../shader-recipes/ui-meters.md). More than one level: fill to the end, empty at once, go on; the whole run takes at most 1.5 s, so the speed rises with the number of levels. Steady speed or slow end, never past the value and back.
**Repeat, cancel**: a press sets everything to the end. New progress during the run extends the goal and keeps going. A quest step in a fight ticks quietly; the list opens later.
**Mistakes**: a bar that starts at 0 each time, so the gain cannot be seen; the bar shows full before the reward can be taken; endless new bars after each other.
**Check**: gain three levels at once and press once: right level, right rest in the bar? Sound off: is it clear that it is complete?
