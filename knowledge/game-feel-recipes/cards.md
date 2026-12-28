# Recipes: drawing, selecting, placing and combining cards

For card games and card-like menus. The rules (deck, hand, costs) change at once; the pictures follow. Look of the card: [frames](../shader-recipes/card-borders.md), [tilt and hover](../shader-recipes/card-tilt-interaction.md). Shuffling and what the client may know: [random results](../coding/rewards-time.md#random-results). Words and columns: [reading recipes](reading-recipes.md).

## Card draw (deal, opening hand, card to hand)

**Perception**: "This card came from the deck and is now in my hand." **Fits / not**: every draw. In a digital solitaire or a fast auto-battler use the calm column or no flight at all.
**Trigger**: `0` = the card belongs to the hand.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **card flies** from deck to its place, slight arc, ease out | 0 | 0.15 s | 0.25 s | 0.35 s |
| **hand makes room** | 0 | 0.15 s | 0.2 s | 0.25 s |
| card turns its face up | during the flight | none, face up at once | in the middle of the flight | at the end, 0.2 s |
| **sound** of paper | 0 | quiet | varied, 3 clips | and a tone for a rare card |
| several cards one after the other | per card | 0.04 s | 0.08 s | 0.12 s |

**Build**: compute the place of each card in the fan from index and count and let every card move toward its own place; then draw, play and discard all use the same motion and may overlap. Flip: [card layers](../shader-recipes/card-depth.md). A whole hand is there within 0.8 s, however many cards.
**Repeat, cancel**: a card can be pointed at and played while others still fly. A card played during its flight goes on from where it is. Drawing ten at once: shorten the gap, one sound per 0.05 s at most.
**Mistakes**: input locked until the last card lies; all cards start from the same spot in the same frame; cards fly over the enemy's intent; online the face is known to the client before it may be seen.
**Check**: draw five and play the first at once. End the turn during the flight: is each card where the rules say?

## Card selection (hover, focus, pick up a card from the hand)

**Perception**: "This one, and this is what it does." **Fits / not**: hands, deck lists, rewards with a choice of three.
**Trigger**: pointer enters or focus arrives; press or click selects. `0` = that moment.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **card rises and grows, drawn in front** | hover, 0 | up 4 % of its height, 0.08 s | up 8 %, scale 1.06, 0.12 s | up to full reading size, 0.12 s |
| neighbours move aside | hover, 0 | none | 0.12 s | 0.12 s |
| tilt toward the pointer, sheen | hover | none | none | up to 12 degrees |
| **selected**: steady line around the card | click, 0 | line | line, stays up | line and slow glow |
| **targets it can go to** light up | click or drag, 0 | border | border | border and pulse |
| sound | hover / click | none / tick | quiet tick / click | tick / click by kind |

**Build**: values and code for hover, tilt and "not playable": [tilt and hover](../shader-recipes/card-tilt-interaction.md). The hit area stays where the card lies at rest; if it rises with the card, the card trembles at its lower edge. Touch: press shows it large, sliding goes on to the neighbours, letting go puts it back. Gamepad focus looks the same as hover.
**Repeat, cancel**: moving quickly over ten cards: each starts back from its current height, at most one tick per 0.08 s. Selected card clicked again, right click or Escape: back to the hand in 0.15 s. No selection survives the end of the turn.
**Mistakes**: the enlarged card covers the target; cost or text unreadable while it moves; playable shown by color only.
**Check**: sweep over the whole hand ten times: no trembling, no card left standing up. Select with the gamepad, then move the mouse: is only one card marked?

## Card placement (play a card, summon, put on the table)

**Perception**: "I played it here, and it works." **Fits / not**: playing on a field or target. Cards without a place (spells) go to the middle or straight to the target.
**Trigger**: `0` = the move is accepted by the rules, usually the release.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **place under the card shows** that it fits, and what it will do | while dragging | border | border and preview | preview with numbers |
| **card drops to its place** | 0 | 0.1 s | 0.12 s, from scale 1.1, hard stop | 0.18 s, from scale 1.25, hard stop |
| **sound of contact** | arrival | card on cloth | card with body | heavy, by cost of the card |
| dust or light at the edge | arrival | none | 4 to 6 particles | ring and 10 particles |
| neighbours on the table nod | arrival | none | none | 2 %, 0.1 s |
| camera | arrival | none | none | slight, only for the strongest cards |
| **cost is paid**, effect of the card starts | 0 / 0.1 s after arrival | at once | at once | at once |

**Build**: cost, hand and field change in the same step at `0`. The effect of the card (damage, draw) is a separate event after the contact, so that cause and result can be told apart. Special arrival of a rare card: [summon and other transitions](../shader-recipes/card-transitions.md).
**Repeat, cancel**: refused (no mana, wrong target): back to the hand in 0.2 s, reason at the cost or target. The next card may be taken during the drop. Long effects of several cards queue and speed up when more than two wait; a press shows the end state. Online: the card lies in place in a waiting look until confirmed, the effect follows then: [multiplayer](../game-feel/multiplayer.md).
**Mistakes**: every card shakes the screen; the arrival of the card covers what it did; the preview shows another number than the result.
**Check**: play three cards in two seconds: can an onlooker say what each did? Drop outside the field: nothing is paid.

## Card combination (merge, fuse, upgrade, combo of cards)

**Perception**: "These became this, and it is better." **Fits / not**: merging and upgrades. For a set that only scores (pair, flush) let the cards nod one after the other and add up the points instead.
**Trigger**: `0` = the combination is accepted; the result already exists in the rules.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **matching card shows itself** while one is held | before | border | border, leans in 2 % | and thin link between them |
| **cards move together** | 0 | 0.12 s | 0.2 s | 0.35 s, turning toward each other |
| flash that hides the change | contact | none, crossfade 0.1 s | 0.1 s, card only | 0.15 s, card only |
| **result appears** | contact | 0.1 s | from 0.8 to 1.05 to 1, 0.25 s | from 1.2 to 1, 0.4 s, glow fades |
| **what is better** is marked: number, frame, level | result | number | number counts up | number, new frame, one sweep |
| sound | 0 and contact | one tone | paper, then tone by level | build-up, hit, tail |

**Build**: the strong form with shader is [merge two cards](../shader-recipes/card-transitions.md), the particles [card reveal](../particle-recipes/card-reveal.md). The result appears where the player's eye is: at the card that did not move.
**Repeat, cancel**: many merges in a row: calm form, full form for the last or for a new level. The result can be dragged at once; that ends the animation at rest size. Undo only where the rules have it, no other player has seen the result and nothing was drawn by chance.
**Mistakes**: both cards vanish and the result comes from elsewhere; white flash over the whole screen; the player has to compare from memory.
**Check**: merge three pairs quickly. Is it clear without sound what was won?
