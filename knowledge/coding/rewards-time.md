# Rewards, time and random results: daily login, cooldowns, offline earnings, quests, leaderboards, seasons, loot, card dealing

Read this whole page before you write the code. It applies to everything that is given out once, at a certain time or by chance: daily reward and login streak, energy and build timers, idle and offline earnings, quests, achievements, experience, battle pass, season and event, leaderboard and high score, loot table, gacha, shuffling and dealing cards.

**Kind of project.** Offline single player: the device's clock and `UnityEngine.Random` are fine; whoever changes the clock changes only their own game. The code must merely survive it (see "Offline"). As soon as others see the result or it can be traded, the server's clock, the server's roll and the server's reward table count.

## Time

- **Store the moment, not the remaining time**: `readyAt` as UTC in Unix milliseconds (`long`). Not remaining seconds, not local time: time zones and daylight saving shift it.
- **The server compares with its own clock when the request arrives.** The countdown on the client is a display: take the server's `readyAt` and the measured difference of the clocks. A client that asks too early gets a refusal with the right `readyAt`.
- **Durations inside one session**: `Time.timeAsDouble` when pausing stops them, `Time.realtimeSinceStartupAsDouble` when it does not; the latter includes time asleep on desktop, web and mobile, on consoles that differs. `DateTime.UtcNow` can jump while the game runs.
- **"Daily" is a day number**, not "24 hours since": one fixed hour in UTC, stored as the last day claimed. Claiming twice is then impossible without extra code.

```csharp
public struct DailyReward
{
    public int LastDay, Streak;

    // nowMs: the clock of the machine that decides. Online that is the server, and offline is false.
    public bool TryClaim(long nowMs, int resetHourUtc, bool offline)
    {
        int day = (int)((nowMs - resetHourUtc * 3_600_000L) / 86_400_000L);
        if (offline && day < LastDay) LastDay = day;   // device clock was set back: no lock until the old date
        if (day <= LastDay) return false;
        Streak = day == LastDay + 1 ? Streak + 1 : 1;
        LastDay = day;
        return true;           // the caller books the reward in the same transaction
    }
}
```

- **Offline earnings**: `seconds = Math.Clamp((now - lastSeen) / 1000, 0, maxSeconds)`, times the rate that was stored when the player left; `lastSeen = now` in the same transaction as the credit, or two requests are paid twice.
- **End of a season or event**: the server decides by the arrival time; write down whether a claim shortly after the end still counts.

**Offline**: the clock can go backwards (battery, travel, player). A stored moment in the future must not lock the player out for years: `if (lastSeen > now) lastSeen = now;` and `readyAt = Math.Min(readyAt, now + duration);`. No punishment, no demand for a connection.

## Rewards

- **The client says what it did, never what it gets.** `ClaimQuest(id)`, not `AddGold(500)` and not `CompleteQuest(id, reward)`. The amount comes from the server's table.
- **The server counts progress itself** from events it decided (kills, crafted items, finished matches). A counter the client reports is a wish.
- **"Claimed" and the reward are one transaction**, with a unique key per player and reward (`player, quest`, `player, season, level`). A repeated request then finds the entry and returns the same answer. See [items and currency](items-currency.md).
- **The reward goes into the balance the game plays with, and that one is on the server.** Booked on the account while the running game shows its own number, the player gets nothing. Credited into a local save from the answer, it can be claimed again by editing the save.
- Rewards that depend on others (first kill, best of the day): decided at one place, after the match is final.
- Nothing of value may depend on platform achievements that the client sets.

**The server does not see the game** (single-player level with an online ranking or online reward):

1. `StartRun(level)`: the server stores player, level, start time, version and a run id.
2. `FinishRun(runId, score, …)`: accepted once, for the same level, not faster than possible, score not above the possible maximum.
3. For the top places keep more evidence, such as the inputs, and simulate the run again if the game is deterministic.

This refuses the impossible, not the unlikely. Say so to whoever plans prizes for it.

## Leaderboards

- **With a server or backend, only it writes.** Many services let clients write by default: on Steam set the board's "Writes" to `Trusted`, in Unity Gaming Services deny players the write access ([how](transactions.md#cloud-services-instead-of-an-own-database)).
- **Without one, leave the clients' write access on** and accept that scores can be forged: with `Trusted` a client on Steam can no longer upload at all. Whether a ranking is worth a server is a decision of the project's owner.
- One entry per run id; rank and display name come from the server.
- Store with each entry what allows a check later: version, duration, run id. Remove entries by a flag, not by deleting them.
- A board for friends or a local list needs none of this.

## Random results

Where others see the result or it can be traded:

- **The server rolls after the request was accepted and paid**, and stores the result before anyone sees it. Otherwise the player breaks the connection when the result is bad and rolls again.
- **The client never gets a seed, the order of the deck, the next results or other players' cards**, not even hidden in the UI: it gets each card when it may see it.
- **With value for others: `RandomNumberGenerator.GetInt32(max)`** from `System.Security.Cryptography`: shuffling, loot, matches with stakes, invitation codes, session ids. It is even over the range, which `value % max` is not. It costs about 0.1 µs on CoreCLR and IL2CPP ([numbers](../../numbers/security.md#range-test-limit-random-number)): fine per card, too much per particle.
- **`UnityEngine.Random`, `Unity.Mathematics.Random`, `System.Random`** are for effects, AI, offline games and levels everybody may know. Who knows the seed knows every later value, so a seed from the time or the match number is a public one.
- **Two generators** when a level is built from a seed that clients need: one for the level, another on the server for loot.

```csharp
public static void Shuffle(int[] deck)   // server only
{
    for (int i = deck.Length - 1; i > 0; i--)
    {
        int j = RandomNumberGenerator.GetInt32(i + 1);
        (deck[i], deck[j]) = (deck[j], deck[i]);
    }
}
```

- Paid random items: the App Store requires that the odds are shown before the purchase; check the rules of every store and country you sell in. Show them from the same table the server rolls with.
- Loot table: whole-number weights with their sum, version of the table stored with the result. A guarantee counter ("rare after 50 tries") is part of the player's state and changes in the same transaction.
- Offline game where loading a save should not give a new roll: store the generator's state in the save. A design choice, not protection.
- **No server at all** (two peers): each sends the SHA-256 of its player id and a secret random number of 16 bytes or more. Only when both hashes have arrived, both reveal, check the other's hash and combine the numbers. Without the id in it, one could copy the other's hash; a small number could be guessed from its hash. One can still leave after seeing the result, so leaving needs a rule.

Fast picks from weights and lists: [random picks](random-picks.md).

## Tests

- Claim twice, claim twice at the same time, claim one millisecond before and after the reset hour, streak over a missed day.
- Clock one year ahead, one year back, `lastSeen` in the future: no negative and no endless earnings, no lock.
- Finish without start, finish twice, finish another level, too fast, score above the maximum.
- 1,000,000 rolls: share of each entry near its weight, no entry with weight 0, sum of weights 0 refused.
- What the client received before the reveal contains neither seed nor result.

## Open only if

- the reward is an item or currency others can get: [items and currency](items-currency.md), [transactions](transactions.md)
- you write the request itself: [requests from players](player-requests.md)
- somebody wants suspicious scores to be found: [detection](cheat-detection.md)
