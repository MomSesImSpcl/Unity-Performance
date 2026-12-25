# Transactions for items and currency: databases, repeated requests, ledgers, several servers

Detail page of [items and currency](items-currency.md). For a persistent economy: balances and items in a database or cloud service, changed by a backend or by several game servers. Not needed for single player, or for a match whose state ends with it.

## One change, one transaction

Everything that belongs together (balance, item, stock, the id of the request, the ledger entry) is written in one database transaction. Two saves, or a save and a message, always leave a moment in which a crash doubles or loses something.

```sql
BEGIN;
-- 0 rows: this request was already carried out. ROLLBACK, compare params_hash, return the stored result.
INSERT INTO requests (player_id, request_id, params_hash, result) VALUES (@p, @r, @h, 'bought')
  ON CONFLICT (player_id, request_id) DO NOTHING;
UPDATE wallets SET gold = gold - @cost WHERE player_id = @p AND gold >= @cost;  -- 0 rows: too expensive, ROLLBACK
UPDATE shop_stock SET remaining = remaining - @n WHERE item_id = @i AND remaining >= @n;  -- 0 rows: sold out, ROLLBACK
INSERT INTO items (item_uid, owner_id, item_id, amount) VALUES (@uid, @p, @i, @n);
INSERT INTO ledger (player_id, request_id, delta_gold, reason) VALUES (@p, @r, -@cost, 'shop');
COMMIT;
```

(PostgreSQL. `params_hash` covers the kind of request and all its parameters.)

- **The check is part of the `UPDATE`** (`AND gold >= @cost`), and the number of changed rows is looked at. `SELECT gold`, compare in the program, `UPDATE ... SET gold = @new` lets two purchases spend the same gold: the default isolation level of PostgreSQL (Read Committed) does not prevent it.
- **Rules the database can keep, it keeps**: `CHECK (gold >= 0)`, a unique key on `(player_id, request_id)`, one row per unique item with one `owner_id`. They also hold for the script somebody runs by hand.
- **Checks across several rows** ("at most 5 guild officers"): lock the parent row with `SELECT ... FOR UPDATE`, or use Serializable. Repeatable Read and Serializable end one of two conflicting transactions with error 40001, a deadlock ends one with 40P01: run the whole transaction again, a few times, with a short random pause.
- **Lock in a fixed order**, for example the smaller player id first, or two trades in opposite directions block each other.
- **Never wait for a player, a web request or the disk inside a transaction.** Ask first, then open it.

## The same request again

- The client creates the id per action (a random 128-bit id) and repeats it after a timeout. The server finds the stored id, checks that player and parameters are the same, and returns the stored result. The same id with other parameters is refused, or an expensive purchase passes as the repeat of a cheap one.
- A refused request was rolled back and is not stored: its repeat is a new try.
- Check the permission before you return a stored result.
- Keep the ids longer than any client or queue repeats. After that a repeat counts as a new request.
- "Exactly once" exists only inside one database with a unique key. Across a network it is "at least once, and the second time has no effect".

## Changes outside the database

- **Tell another system** (mail, match server, statistics): write the message into an outbox table in the same transaction; a worker sends and marks it. It can be sent twice, so receivers keep the ids they have handled.
- **Work across two databases or services**: a chain of steps, each with its own request id and a step that undoes it. Take first, give last, so that a crash in between leaves something owed and never something doubled. A job looks for chains that hang.
- **The answer to the player** comes after `COMMIT`. A connection that breaks during the commit leaves the result unknown: ask with the request id, do not repeat blindly.

## Game servers with the state in memory

- **One owner per player or region.** The server that holds it takes requests one after the other, which needs no locks at all. A lease with an end time and a number that grows with every new owner; the database refuses writes with an older number, so a server that hung cannot overwrite the new one.
- **Moving to another server**: write, release, then the next one loads. Never load while the old one can still write.
- **What may be written later**: position, health, durability. **What must be in the database before the player sees it**: purchases, trades, rare items, currency.
- A cache in front of the database is for showing. Decisions about spending go to the database.

## Cloud services instead of an own database

- **Unity Cloud Save**: send the `writeLock` of the last read with every change of an existing value (a new one has none yet); without it the later save wins. What belongs together goes into one item.
- **Deny direct writes**: Unity Gaming Services let a signed-in client write to Cloud Save (default and public data) and Leaderboards until an access policy forbids it for `Player`. Cloud Code that checks a purchase protects nothing before that. Use the policy, or the protected access class that only server code can write ([cloud saves](save-sync.md)).
- Key-value stores: conditional write on a version field, or a transaction over the items if the store has one.

## Ledger

For an economy shared between players, one row per change: who, what, how much, why, request id, time. Rows are only added; a correction is a new row.

- The balance is the sum of the rows. Keep it in its own column as well, and let a job compare both.
- It answers "where did this sword come from" and makes it possible to take back one duplicated item with everything bought from it, instead of a rollback for all players.
- Backups of accounts and of the world are kept apart, and restoring one has been tried.

## Tests

Against a real database of the same kind, not a mock: twenty purchases at the same time with gold for one; the same request id from two connections at once; the process killed between two statements; two trades in opposite directions. Afterwards: no negative balance, sum of the ledger equals the balances, every item has one owner.
