# Purchases with real money: in-app purchase, receipt validation, premium currency, DLC, refunds

Read this when money from a store turns into something in the game: in-app purchases, coin packs, premium currency, battle pass, subscription, DLC ownership, Steam microtransactions, refunds and chargebacks. The booking itself is a normal credit: [transactions](transactions.md). The package: [Unity IAP](../packages/monetization-mobile.md).

**Kind of project.**

- **Bought things that only count on this device** (remove ads, extra levels in an offline game): the store library with its local check is enough. Do not add a server for it.
- **Premium currency, tradable items, anything a server hands out**: the server checks the purchase. Without a server do not sell currency that has value for other players.

## Order of steps

1. The client asks for a product id. Price and content are never sent by the client; the content of each product stands in the server's table.
2. The store handles the payment and gives the client a proof (receipt, signed transaction, purchase token).
3. The client sends the proof to your server. It says "please look", not "I have paid".
4. The server checks it with the store's service: signature or answer of the store, your own app id, product id, state "paid", not refunded. Look at the environment as well: a test purchase never counts in the economy of real players, but Apple reviews your release build in the test environment, so accept it there for the reviewing account instead of failing.
5. **One database transaction**: insert the store's transaction id with a unique constraint, together with the account, and credit the content. If the insert fails because the id exists: same account, answer "already delivered"; another account, refuse. For permanent products the owner of the project decides whether a restore may move them to another game account.
6. Only then the client confirms the purchase to the store (Unity IAP 5: `ConfirmPurchase` of the pending order). If the game closes in between, the store reports the purchase again at the next start, and step 5 makes the repetition harmless.

Confirming before the credit loses purchases that were paid. Crediting without the unique id gives them twice, or to several accounts with one receipt.

## Per store

| Store | What the server uses |
| --- | --- |
| Apple | the signed transaction (`OrderInfo.Apple.jwsRepresentation` in Unity IAP); the old app receipt is deprecated |
| Google Play | the purchase token, asked through the Play Developer API |
| Steam | your server creates the order with its own order id (`InitTxn`) and completes it (`FinalizeTxn`); grant after its success. The callback in the client is only a hint |
| other stores, consoles | the store's server interface; if there is none, treat the purchase like one on this device |

- Keys of the stores (publisher key, service account, private key) stay on the server, never in the build ([why](accounts-api.md#tokens-in-the-player)).
- Attach your own account id to the purchase where the store allows it, so that a proof cannot be moved to another account.
- Store unreachable: keep the purchase as "pending" and try again. Neither grant nor refuse on a timeout. Not for long: Google Play refunds a purchase that is not acknowledged within three days.

## Refunds, subscriptions, ownership

- Refunds and chargebacks arrive later: take the store's server notifications, or fetch its report (Steam: at least daily). Book them as a new ledger entry that takes the content back; decide what happens when it is already spent (negative balance, blocked trade). That is a decision for the owner of the project.
- Subscription: store the end date from the store, not "is subscriber". Ask the store again after the end.
- DLC and ownership: ask the platform (Steam: on the server with the verified account), do not store it in the save as the only source.
- A way to restore permanent products belongs into the game; the App Store requires it.
- Premium and earned currency in separate accounts: refunds, laws and store rules treat them differently.

## Tests

With the stores' test environments, never with real payments: proof sent twice, at the same time, by a second account; proof of another app or another product; test proof against the live server; game closed after payment and before the credit; server closed between credit and answer; refund before and after spending.
