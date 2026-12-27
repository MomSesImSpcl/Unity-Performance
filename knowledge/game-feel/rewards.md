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
- Different rewards raised interest in a casual game, the type of reward did not [study]. Random variety of effects did not raise motivation [study]. So spend the work on what is won, not on ten versions of confetti.
- **Praise for how it was done**: "no damage taken", "personal best" tells more than another coin. Over 128 experiments, mostly outside games, expected material rewards lowered later free interest and honest positive feedback raised it [study].

## Anticipation, reveal, result, back to play

1. **Granted first.** The item is in the bag and saved before the show begins. A crash, a skip or a closed window loses nothing.
2. **Anticipation**: 0 to 0.3 s for normal rewards, up to 1.5 s for the rarest [start]. The tension lies before the reveal: in a study of opened loot boxes arousal rose before the content was visible [study]. A longer wait for a common item only delays.
3. **Reveal**: one clear moment with flash, sound and shape in the same frame. The effect stands behind the item, not on it.
4. **Result**: name, picture, amount and what changes ("damage 12 to 15"). Readable without motion, for as long as the player wants, never on a timer that hides it.
5. **Back to play** with one press. The next useful step stands there: equip, continue, next chest.

No study was found on how long a reveal should take. Effect parts: [reward effects](../particle-recipes/rewards.md), [card reveal](../particle-recipes/card-reveal.md), [confetti](../particle-recipes/confetti.md).

## The hundredth time: shorten, skip, merge

- **First time full, then short.** Per kind of reward the long version plays once; later the reveal starts at step 3.
- **Every press skips**: the first ends the current part and shows its final state, the next one goes on. No button that says "skip" after 2 s, no locked input. It skips the show, never the result.
- **Merge**: ten chests are one screen with ten items, the best one last or largest; three levels at once are one message "level 4 to 7".
- **Offer "open all"** and remember the choice.
- In a fight show only the short form; the ceremony waits for a calm moment or the end of the level.
- Reduced motion: result at once with a fade, no flash: [options](comfort-options.md).

**What can never be skipped**: a price before paying, a choice that cannot be undone, the information what was won. Everything else can.

## Honest rewards

- **Win effects only for a real gain.** When a slot machine celebrated a payout smaller than the stake, the skin response of beginners was that of a real win (40 people) [study]. A refund, a duplicate or a consolation gets its own plain signal and is named as such.
- **No staged near misses.** Being close pushes people to go on although it frustrates them (60 players of a match game) [study]. Show closeness only where it is true and skill decides: "boss at 4 %". A wheel that slows down beside the main prize, or a card back in the color of a rarity that does not come, uses that urge against the player.
- The build-up tells the truth or nothing. If the light turns gold, the item is gold.
- **Value and odds stand before the show and before the payment**, from the same table that rolls: [random results](../coding/rewards-time.md#random-results). No build-up on paid random draws: it raises the urge to open again.
- No false countdown, no "only today" that returns tomorrow, no loss shown as the price of leaving.

## Level-up, score, combos

- **Level-up**: say what is new, not only the number. In a fight a ring, a sound and the number; choices (skill points) wait until the player opens them. Never a window over an enemy.
- **Score**: the number appears where it was earned and goes to the total. Merge many small ones into one that counts up. Counter without wrong end value: [interface](interface.md#counters-money-score-experience).
- **Combo**: grows in small steps with a ceiling (pitch, size, color per tier), so that step 5 and step 50 are both readable. The time left is visible. The end of a combo is told quietly, with the result.
- **Multiplier and chain reaction**: show the cause of each step; 0.05 to 0.1 s apart [start], faster with length, and the game accepts input meanwhile.
- **Personal best**: compare with the player's own value, once, at the moment it is passed or at the end, not at each further point.

## Failure and quick retry

- **Say why**: the last hit, its source and direction stay visible for a moment before the screen changes. A death without a cause feels unfair.
- **From death to control in about 1 s where a try is short** [start]: fade, place, control. The press for "again" works from the first frame. Celeste puts the player back at the start of a short room, which makes death cheap enough to teach with.
- Long stretches need less loss, not a shorter animation: a nearer checkpoint, a kept collectible, no walk and no dialogue again.
- Show real progress: "best try 62 %". No mocking, no offer to buy at the moment of defeat.
- Failure is seen often, so it varies and stays small. A spectacular defeat fits a game that is played once.
- Give up and settings are reachable from the retry screen.

Check: see the reward ten times in a row. What did you want to press away at the third? Then compare the loudest one with the best reward of the game.

Sources: Larche et al., 2019, https://doi.org/10.1007/s10899-019-09913-5; Larche, Musielak, Dixon, 2016, https://doi.org/10.1007/s10899-016-9633-7; Dixon et al., 2010, https://doi.org/10.1111/j.1360-0443.2010.03050.x; Phillips et al., 2018, https://doi.org/10.1145/3242671.3242713; Deci, Koestner, Ryan, 1999, https://doi.org/10.1037/0033-2909.125.6.627 (all abstracts); Kao et al., 2024, https://doi.org/10.1145/3613904.3642656; Thorson, Designing Celeste, GDC 2017, https://gdcvault.com/play/1024307/Level-Design-Workshop-Designing-Celeste; Schell, Interactive Theme Park Rides, 2001, https://gamedeveloper.com/design/gdc-2001-interactive-theme-park-rides; Swink, Game Feel, chapters 11 and 17.
