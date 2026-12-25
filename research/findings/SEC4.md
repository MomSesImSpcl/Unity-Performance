# SEC4: Items, currency, transactions, purchases

- URL: per finding
- Retrieved: 2026-12-25; version/revision: PostgreSQL "current" manual, Steamworks and Unity documentation of that day
- License: documentation, described in own words
- Status: done

## Findings

### SEC4-F01: PostgreSQL's default isolation level does not protect a read followed by a write
- Claim: Read Committed is the default: every statement sees its own snapshot. An `UPDATE` waits for a concurrent change of the row and then checks its `WHERE` clause again on the new version, so a conditional update (`... SET gold = gold - 50 WHERE id = 1 AND gold >= 50`) is safe, and a `SELECT` followed by an `UPDATE` with a value computed in the program is not.
- Conditions: Repeatable Read and Serializable end a conflicting transaction with SQLSTATE 40001; the program must run the whole transaction again.
- Source: https://www.postgresql.org/docs/current/transaction-iso.html. Evidence: E1

### SEC4-F02: Lock several rows always in the same order, and never wait for a person inside a transaction
- Claim: two transactions that update the same two rows in opposite order block each other until the database aborts one; row locks are taken by plain updates too. Open transactions hold their locks.
- Use: a trade locks both players in the order of their ids; the confirmation of the players happens before the transaction starts.
- Source: https://www.postgresql.org/docs/current/explicit-locking.html. Evidence: E1

### SEC4-F03: A request key returns the stored result; the time it is kept has to be longer than the retries
- Claim: Stripe stores status and body of the first request per key, compares the parameters of a repeat and rejects a difference, keeps keys at least 24 hours; after that the same key is a new request. Requests that fail validation before the work starts are not stored.
- Source: https://docs.stripe.com/api/idempotent_requests. Evidence: E1

### SEC4-F04: Outbox: the message to another system is written in the same transaction as the change; receivers must expect it twice
- Claim: a database commit and a message to a broker or another service cannot be made one step; the message goes into a table of the same transaction and a relay sends it, sometimes more than once, so receivers keep the ids they have handled.
- Source: https://microservices.io/patterns/data/transactional-outbox.html. Evidence: recommendation

### SEC4-F05: Unity Cloud Save: a missing or null write lock overwrites
- Claim: a save with the `writeLock` of the last read fails when another device saved in between; without it, or with null, the value is overwritten.
- Source: https://docs.unity.com/en-us/cloud-save/concepts/write-locks. Evidence: E1. Overlaps: `coding/save-sync.md`

### SEC4-F06: Unity Gaming Services: a player's client may write to the services until an access policy forbids it
- Claim: the default allows player clients to call the endpoints directly; server rules in Cloud Code protect nothing while `cloud-save` and `leaderboards` accept writes from the principal `Player`. Access Control denies them per resource; reads can stay open.
- Source: https://docs.unity.com/en-us/cloud-code/3.2/server-access-control. Evidence: E1

### SEC4-F07: Store receipts: check on the server, once per transaction id
- Claim: Unity IAP documents local checks as weaker because the player can change the code on the device, and server checks as recommended for all purchases and essential for currency and content delivered by a server; there is no built-in server check. One valid receipt can be sent for several accounts or several times.
- Use: the server stores the store's transaction id with a unique constraint and the account it was used for. Apple: check `OrderInfo.Apple.jwsRepresentation`; the older app receipt check is deprecated.
- Source: https://docs.unity.com/en-us/iap/receipt-validation. Evidence: E1

### SEC4-F08: Steam purchases run between Steam and your server; refunds have to be fetched
- Claim: the server creates the order with its own unique 64-bit order id (`InitTxn`), the player confirms in the overlay, the server calls `FinalizeTxn` and grants after its success. The client's callback only tells the server to look. `GetReport` has to be called at least daily for refunds and chargebacks; the item is then to be revoked. The publisher key stays on the server.
- Source: https://partner.steamgames.com/doc/features/microtransactions/implementation. Evidence: E1

### SEC4-F09: Unity IAP 5: a pending order is confirmed with `ConfirmPurchase` after the content was granted
- Source: https://docs.unity.com/en-us/iap/upgrade-to-iap-v5, https://docs.unity.com/en-us/iap/purchases. Evidence: E1

### SEC4-F10: Google Play refunds a purchase that is not acknowledged within three days
- Source: https://developer.android.com/google/play/billing/integrate. Evidence: E1

### SEC4-F11: Apple: the app is in the test environment while it is in review; restorable purchases need a restore mechanism
- Claim: the page on receipts names the test address for the sandbox and "while your app is in review" and advises an order that works in both. The review guidelines require a restore mechanism for restorable purchases.
- Source: https://developer.apple.com/documentation/storekit/validating-receipts-with-the-app-store, https://developer.apple.com/app-store/review/guidelines/. Evidence: E1, requirement of the store

## Own derivations (E0, standard arithmetic)
- Currency in `long` in the smallest unit: `float` holds whole numbers exactly only up to 2^24 = 16,777,216, `double` up to 2^53. `price * count` in `int` overflows from 2^31; `checked` or `long` with an upper limit for the count.
