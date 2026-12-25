# Items and currency: inventory, shop, crafting, loot, trading, auctions, mail

Read this whole page before you write the code. It applies to everything that creates, moves, uses up or prices something a player owns: inventory slots and stacks, chests and shared storage, gold and gems, shops with fixed or changing prices, crafting, loot, dropping and picking up, trading between players, auctions, mail, quest items.

**Kind of project.** The rules for changes in one step, stacks and prices hold in single player too: they prevent duplicated and lost items, the most common bugs here. Players may do what they like with their offline game; add no checks against them. As soon as other players see or trade the items, the server owns them and the client only asks ([requests from players](player-requests.md)). If they last longer than a match: [transactions](transactions.md).

## Change everything in one step

One class owns the balance and the items of a player, with private setters. Every way to change them (shop, quest, chat command, trade, test) goes through its `TryX` methods. Each checks everything first and then changes; between the first and the last change nothing may fail, `await`, raise an event or call foreign code.

```csharp
public BuyResult TryBuy(ItemDefinition item, int count)
{
    if (count < 1 || count > item.MaxPerPurchase) return BuyResult.BadCount; // -3 potions would add gold
    long cost = (long)item.Price * count;            // the price comes from the game's data; long before the product
    if (cost > Gold) return BuyResult.TooExpensive;
    if (!items.CanAdd(item, count)) return BuyResult.NoSpace;
    Gold -= cost;
    items.Add(item, count);
    Changed?.Invoke();                               // events only when both changes are done
    return BuyResult.Done;
}
```

- **Moving is one method that holds both sides**: check the source has it and the target has room, then change both. Never "remove here" in one method and "add there" in a later one, frame or message.
- **Source and target can be the same** slot, stack or chest. Test it: merging a stack with itself doubles or deletes it. Return early.
- **Split and merge**: the split count is 1 to size - 1; a merge moves `Math.Min(count, room)` and leaves the rest where it was.
- **Dropping, picking up, equipping, mailing** are moves as well: the item on the ground is created in the step that takes it out of the bag, and marked as taken in the step that puts it into the next one.
- **Crafting**: inputs away and output there in one step. For crafting that takes time, take the inputs at the start, store the end time, hand out the result once at the end ([time](rewards-time.md)).
- **A unique item has one place**: an id and one field that says where it is (owner, container, slot). Two lists that can both contain it will at some point both contain it.
- **Item values are never read from the client**: it sends slot and count; damage, rarity and price come from the server's own data.

## Prices and balances

- **`long` in the smallest unit** (cents, copper). `float` is exact only up to 16,777,216 and adds up errors. Give every balance an upper limit and check it before adding.
- **Percentages in whole numbers, once, at the end**, rounded so that nobody gains by splitting a purchase. Prices to pay go up: `(total * (100 - discount) + 99) / 100`; refunds and sales go down: `total * percent / 100`. Everything in `long`, the discount from 0 to 100. Rounded down, one copper at 50 % off costs nothing.
- **Buying and selling in a circle must not earn anything**, with every discount, bonus and rounding applied. A test over all items finds it.
- **Changing prices**: the request carries the price the player saw as a limit. The server takes its own current price and refuses when it is higher.
- **Coupons, discounts and sales** are sent as a code or id; the server looks up what it is worth and counts its use in the same step as the purchase.

## Trades between two players

1. The server holds the trade: both offers, a version number and two confirmations.
2. Every change of an offer raises the version and clears both confirmations. A confirmation names the version the player saw; an older one is ignored. Otherwise an item is swapped in the last moment.
3. Offered items are reserved: they cannot be used, sold, dropped or offered twice.
4. With both confirmations the server checks everything again (both have it, both have room) and swaps in one step.
5. Leaving, dying, changing the scene or losing the connection ends the trade and frees the reservations.

Auctions and mail work the same way, with the server as holder: the item leaves the seller when it is offered, and comes back or goes on exactly once.

## Loot and random results

Where others see or can trade the result: roll on the server and store the result before it is shown, so that leaving and coming back does not roll again. What a chest holds is sent when it is opened. Offline the game rolls itself, and whether loading a save rolls again is a design choice. Generators for both: [random results](rewards-time.md#random-results).

## Economy shared between players

- Every creation and destruction has a reason and a source: quest 12, vendor, admin name ([ledger](transactions.md#ledger)). Admin gifts use the same `TryX` methods.
- Add up per hour and kind what enters and leaves. A jump without a new feature is a duplication bug; the reasons show where.
- Undoing one bad purchase or one duplicated item needs these records; without them only restoring a backup for everybody is left.

## Tests

- **Nothing appears or vanishes**: run some thousand random moves, splits, merges, drops and trades with a fixed seed; the number of each item and the sum of all balances stay as they were.
- After every refused call the state equals the one before.
- Count 0, -1, `int.MaxValue`; full bag; same slot as source and target; two buyers of the last piece; the same request twice.

Copyable base: [`templates/RequestTests.cs`](../../templates/RequestTests.cs).

## Open only if

- items or currency are kept in a database or a cloud service, or several servers can change them: [transactions](transactions.md)
- players pay with real money: [purchases](purchases.md)
- the inventory is written into a save file: [save data](save-data.md)
