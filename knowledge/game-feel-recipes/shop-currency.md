# Recipes: purchase with confirmation, sale, currency going up, not enough money

What the player sees when money moves. The rules behind it (one step for money and item, prices as `long`, requests to a server) come first: [items and currency](../coding/items-currency.md), real money: [purchases](../coding/purchases.md). Words and columns: [reading recipes](reading-recipes.md).

## Item purchase with confirmation (buy, shop, craft, upgrade)

**Perception**: "I paid this much, and the thing is mine." **Fits / not**: shop, crafting, upgrades. Ask for confirmation only if the purchase cannot be undone and is rare or expensive (premium or real money, unique item). Everyday goods: buy at once and offer to give them back.
**Trigger**: `0` = the purchase is booked, on this machine or by the server. The button answers earlier, on the press.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **button answers and locks** against a second purchase | press | pressed look | pressed look | pressed look |
| sign that it works, on the button | 1 s after the press, if no answer yet | dots | ring | ring |
| **balance drops**, "-250" beside it | 0 | at once | runs 0.3 s | runs 0.3 s, one pulse 5 % |
| **item changes to "owned"** or flies to the bag | 0 | at once | 0.3 s | 0.4 s, short light |
| **sound**: payment, then item | 0 and 0.1 s | one soft sound | coin and item | coin, item, short chord |
| particles on the item | 0 | none | none | 8 to 12 |

**Build**: money and item change in one step in the rules or on the server, and only its success starts the show. Without a server `0` is the click, and lock and sign are not needed. The confirmation names object, price and what is left: "Buy Iron Sword for 250? You keep 40." The button says "Buy for 250", not "OK". Show what gets better ("damage 12 to 15") before the payment. In the window the focus stands on "Cancel" if the purchase is final [taste]. Keep the gamepad focus while the button is locked: [focus](../game-feel/interface.md#gamepad-and-keyboard-focus).
**Repeat, cancel**: several of one kind: choose the amount first, one purchase, one sound. Shop closed while waiting: the purchase goes on, the result comes as a notification. Refused: button free again, balance untouched, reason at the button; if the price rose meanwhile, show the new one and let the player press again. **No answer is not a refusal**: do not say "failed", ask again with the same request id ([requests](../coding/player-requests.md#the-same-request-twice-late-or-out-of-order)) and show what the server says.
**Mistakes**: celebration before the server has agreed; confetti for spending; the running balance decides what is payable, not the real one; asking again for each potion.
**Check**: press again while it waits: one purchase. Cut the connection while it waits: after the reconnect, do balance and item show what the server booked?

## Item sale (sell, dismantle, quick sell)

**Perception**: "It is gone, and I got this for it." **Fits / not**: selling and dismantling; no confirmation for common goods, a question or a lock mark for equipped, rare and marked items.
**Trigger**: `0` = the sale is booked.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **price of the sale stands at the item** | before the press | text | text | text and comparison |
| **item leaves the slot** | 0 | fades, 0.1 s | shrinks, 0.15 s | moves to the merchant, 0.25 s |
| **balance rises**, "+60" beside it | 0 | at once | runs 0.3 s | runs 0.5 s with 3 to 5 coins |
| **sound** | 0 | one coin | coins by amount (3 steps) | coins and purse |
| the list closes the gap, focus on the next item | 0.1 s | at once | 0.12 s | 0.15 s |

**Build**: a buy-back list instead of a question: the last 10 or so sold items at the price the shop paid, until it closes; if the rules have none, offer it instead of adding it. "Sell all junk" shows number and sum before, and one total after.
**Repeat, cancel**: after a sale, presses on the list count again when it has come to rest (0.2 s), so a double click sells one item and not its neighbour. Ten sales in a row become one running counter and at most 4 coin sounds per second.
**Mistakes**: the list moves up under a double click and the wrong item is sold; a gain effect for a sale far below the value.
**Check**: sell ten items as fast as you can, then buy them all back: are balance and bag as before?

## Currency increase (coins, gems, experience to the counter)

**Perception**: "I got money, this much, from there." **Fits / not**: rewards, pickups, sales. For coins picked up every second only the counter and a quiet sound.
**Trigger**: `0` = the amount is booked. The number in the model is right from here on.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **"+250"** | 0 | at the counter, 0.8 s | at the source, 1 s | at the source, 1.2 s, larger with the amount |
| coins fly to the counter | 0 | none | 8, for 0.6 s | 12, for 0.7 s |
| **counter runs to the new number** | 0, or first coin arrives | 0.3 s | 0.5 s | 0.8 s |
| counter pulses once | first coin arrives | none | 5 %, 0.15 s | 10 %, 0.2 s |
| **sound** | 0 or arrival | one | ticks with rising pitch, at most 10 per second | ticks and a final tone |

**Build**: flight, coordinates and pooling: [coins to a counter](../particle-recipes/ui-collection.md). The number of coins is decoration, the amount stands in the text. Counter code that ends on the exact number: [counter](../game-feel/interface.md#counters-money-score-experience). Hidden HUD: show the counter for 2 s.
**Repeat, cancel**: a new amount starts from the number on the screen and joins the running text ("+250" becomes "+400"). Leaving the screen or opening the shop sets the counter to the real number at once and removes the coins.
**Mistakes**: money booked by the arriving coin; the run starts at 0; one tick per unit for 10,000 gold; coins in front of the thing the player has to look at.
**Check**: three rewards in one second, then open the shop during the flight: is the number right, can you spend it at once?

## Insufficient currency (cannot afford, not enough money)

**Perception**: "I need 40 more." **Fits / not**: every price the player cannot pay. The same form for materials and energy.
**Trigger**: the price is shown (state); the press on it (answer). `0` = the press.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **price marked** as not payable: color and sign | shown | yes | yes | yes |
| **what is missing**: "40 gold short" at the price | 0 | 2 s | 2 s | 2 s, with a way to earn it |
| price or balance moves sideways and back | 0 | none | 4 units, 2 swings, 0.15 s | 6 units, 3 swings, 0.2 s |
| **own sound**, dull, lower than a click | 0 | none | short | short, two tones |

**Build**: payable or not follows the real balance, not the running label. Leave the button pressable, so that it can explain; if it must be gray, the missing amount stands beside it from the start. General form of a refusal: [failed interaction](doors-breaking-use.md).
**Repeat, cancel**: a new press restarts the movement from rest and does not stack; sound at most every 0.4 s. As soon as the balance is enough, the mark disappears without a press.
**Mistakes**: red as the only sign; a window that has to be closed; opening the store for real money by itself; the same tone as for a purchase.
**Check**: gray picture, sound off: is it clear which price is payable and what is missing? Earn the missing gold with the shop open.
