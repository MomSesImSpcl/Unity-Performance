# Saves in the cloud and on a server

Detail page of [save data](save-data.md). The local file always comes first: the game must save and load without a network.

## Steam Cloud and other file sync

- Whole files are compared and copied before the start and after the end of the process. One file per slot that needs no second file; only saves in the pattern (`*.sav`), temp and backup files under other endings.
- Machine settings (graphics, resolution) go into a file outside the pattern. Data that changes at different rates (profile, world) goes into separate files: an unchanged file is not uploaded again. Files that belong together carry the same save id, checked at load.
- Put play time, save counter and date into the header, so that a conflict can be shown to the player.
- The process may end only after the last save is swapped in, else the previous one is uploaded.

## Unity Cloud Save

- Send the `writeLock` you got with the last read. A mismatch then gives an error instead of overwriting what another device saved; `null` skips the check. On a conflict read again, merge by meaning (union of unlocks, larger play time, newer settings, never "the larger file wins"), write with the new lock.
- Send at checkpoints and in batches, not per change: 600 requests per minute, 20 items per batch, 2,000 keys and 5 MB per player and access class (December 2026). Larger saves: Cloud Save Files.
- Values a cheater must not change belong in the protected access class, written by server code.

## Server

- **A trade is one database transaction**, never two saves: a crash between "take" and "give" duplicates or destroys the item.
- **Optimistic lock**: `UPDATE … SET data = @d, rev = rev + 1 WHERE id = @id AND rev = @seen`. No changed row means somebody else was first: read, apply again, write.
- **Every request that changes something carries an id** that is stored in the same transaction: a client without an answer sends again, and the server returns the stored result instead of doing it twice.
- Write purchases, trades and currency before confirming them. Positions and moods can be saved every few seconds and may be lost.
- One process owns a world region at a time, through a lease that expires, so that a hung server cannot write later.
- Account data and world data in separate stores: restoring a world backup must not undo purchases.
- Never load a client's local save into server state.
- Isolation levels, repeated requests, changes outside the database, ledger: [transactions](transactions.md).
