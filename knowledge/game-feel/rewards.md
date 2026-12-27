# Rewards, loot, chests, level-up, score, combos, failure and retry

Open when the player gains, unlocks, completes or loses something and the game shows it. What is given, when and by which odds: [rewards and time](../coding/rewards-time.md), [random picks](../coding/random-picks.md). Interactions with values: [reward recipes](../game-feel-recipes/rewards-progress.md), [currency](../game-feel-recipes/shop-currency.md).

## How big: frequent and small, rare and large

Choose the [level](feedback-plan.md#choose-the-level-first) by how often the player will see it, then:

| Reward | Form |
| --- | --- |
| many times a minute: coin, wood, experience | sound and counter, no stop, no window |
| a few per minute: common item, quest step | name and picture at the edge for 2 to 3 s [start] |
| a few per session: rare item, level, chest | reveal at the place, can be skipped |
| once or twice per game: ending, last boss | scene of its own, can be skipped |

- **Rarity changes what is shown, not only its color**: a longer build-up, one more sound layer, another shape or symbol. The common step has no build-up at all, or the rare one has nothing left to add.
- Two rewards of the same worth look the same everywhere. A new effect louder than the old top reward devalues that one.
- **Spend the work on what is won, not on ten versions of confetti.** In one casual game, more different rewards raised interest, and no type of reward beat another [study]; random variety of effects did not raise motivation: [feedback plan](feedback-plan.md#many-events-at-the-same-time).
- **Say what was done well**: "no damage taken", "personal best" beside or instead of another coin. In 128 experiments, mostly not games, expected rewards such as money or prizes lowered later free interest and positive feedback raised it [study]; whether items in a game act like prizes was not tested. True praise only.

## Anticipation, reveal, result, back to play

1. **Granted first.** The item is in the bag and saved before the show begins. A crash, a skip or a closed window loses nothing.
2. **Anticipation**: 0 to 0.3 s for normal rewards, up to 1.5 s for the rarest [start]. The tension lies before the reveal: with loot boxes, arousal rose before the content was visible [study]. A longer wait for a common item only delays.
3. **Reveal**: one clear moment with flash, sound and shape in the same frame. The effect stands behind the item, not on it.
4. **Result**: name, picture, amount and what changes ("damage 12 to 15"). Readable without motion, for as long as the player wants; no timer hides it.
5. **Back to play** with one press. The next useful step stands there: equip, continue, next chest.

No study was found on how long a reveal should take. Effects: [reward effects](../particle-recipes/rewards.md), [card reveal](../particle-recipes/card-reveal.md), [confetti](../particle-recipes/confetti.md).

## The hundredth time: shorten, skip, merge

- **First time full, then short.** Per kind of reward the long version plays once; later the reveal starts at step 3.
- **Every press skips**: the first ends the current part and shows its final state, the next one goes on. No button that says "skip" after 2 s, no locked input. It skips the show, never the result.
- **Merge**: ten chests are one screen with ten items, the best one last or largest; three levels at once are one message "level 4 to 7". Offer "open all".
- In a fight show only the short form; the ceremony waits for a calm moment or the end of the level.
- Reduced motion: result at once with a fade, no flash: [options](comfort-options.md).

**Never skipped**: the price before paying, a choice that cannot be undone, the information what was won.

## Honest rewards

They also hold when a request only says "more exciting". If it asks for one of these patterns by name, say what it does to the player and offer the honest form.

- **Win effects only for a real gain, never on a loss.** When a slot machine celebrated a payout smaller than the stake, the bodies of beginners reacted as to a real win (40 people) [study, slot machine]. A payout below the stake, a refund, a duplicate or a consolation gets its own plain signal and is named as such: "20 of 50 back".
- **No staged near misses.** Levels of a match game lost just before the goal frustrated most and gave the strongest urge to play again (60 players) [study]. Show closeness only where it is true and skill decides: "boss at 4 %". In a game of chance the picture stops where the roll stops: no wheel that crawls past the main prize, no card back in the color of a rarity that does not come.
- **The build-up tells the truth or nothing.** If the light turns gold, the item is gold.
- **Value and odds stand before the show and before the payment**, from the same table that rolls: [random results](../coding/rewards-time.md#random-results).
- **Random draws paid with real money, or with a currency bought for it, get no build-up**, no rays and no "again" as the marked button. With loot boxes the rarer content went together with a stronger urge to open the next one [study]; that build-up adds to it was not tested, but it can only serve the sale.
- No false countdown, no "only today" that returns tomorrow, no loss shown as the price of leaving.

## Level-up, score, combos

- **Level-up**: say what is new, not only the number. In a fight a ring, a sound and the number; choices (skill points) wait until the player opens them. Never a window over an enemy.
- **Score**: the number appears where it was earned and goes to the total. Merge many small ones into one that counts up: [counter](interface.md#counters-money-score-experience).
- **Combo**: grows in small steps with a ceiling (pitch, size, color per tier), so that step 5 and step 50 are both readable. The time left is visible. The end of a combo is told quietly, with the result.
- **Multiplier and chain reaction**: show the cause of each step, 0.12 to 0.2 s apart at first, faster with length [start]; the game accepts input meanwhile.
- **Personal best**: compare with the player's own value, once, at the moment it is passed or at the end, not at each further point.

## Failure and quick retry

- **Say why**: the last hit, its source and direction stay visible for a moment before the screen changes. A death without a cause feels unfair.
- **From death to control in about 1 s where a try is short** [start]: fade, place, control. The press for "again" works from the first frame.
- Long stretches need less loss, not a shorter animation: a nearer checkpoint, a kept collectible, no walk and no dialogue again.
- Show real progress: "best try 62 %". No mocking, no offer to buy at the moment of defeat.
- Failure is seen often, so it varies and stays small. Giving up and settings are reachable from the retry screen.

Check: see the reward ten times in a row. What did you want to press away at the third? Is the loudest one the best reward of the game? Lose on purpose: does anything look or sound like a win?

Sources (all read as abstracts only): Larche et al., on opening loot boxes, 2019, https://doi.org/10.1007/s10899-019-09913-5; Larche, Musielak, Dixon, on near misses in Candy Crush, 2016, https://doi.org/10.1007/s10899-016-9633-7; Dixon et al., on losses disguised as wins, 2010, https://doi.org/10.1111/j.1360-0443.2010.03050.x; Phillips et al., on reward types and variety, 2018, https://doi.org/10.1145/3242671.3242713; Deci, Koestner, Ryan, meta-analysis on rewards and motivation, 1999, https://doi.org/10.1037/0033-2909.125.6.627.
