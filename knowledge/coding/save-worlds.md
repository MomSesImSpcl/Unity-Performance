# Large worlds and frequent saves: parts, regions, logs, SQLite

Detail page of [save data](save-data.md). Open it when writing the whole state into memory no longer fits the frame, when little of a large state changes between saves, or when single facts must survive a crash.

## The capture no longer fits the frame

In this order:

1. **Leave out what can be computed again**: caches, paths, meshes, UI state, everything a seed or an asset gives back.
2. **Keep the state in arrays of plain structs** and copy them as blocks: the capture is then a memory copy ([when structs may be stored raw](save-formats.md#raw-memory-in-files)).
3. **One part per frame**, with everything that must agree in the same part: an item that moves between two parts during the save is otherwise in both or in none. One header with one save counter over all parts.
4. **Copy on write**: a part is frozen while the saver holds it; code that wants to change it clones it first. Only for few, large parts that seldom change.

A full copy of the object graph for a worker is not on the list: building the copy costs at least as much as writing the bytes and makes garbage.

## Regions: only what changed

For worlds in which one save changes a small share. A region set needs a rule which files belong together after a crash; a full file does not. Do not split because a file is "big": 16 MB in one commit took a third of the time of 8 region files with a commit each ([numbers](../../numbers/save-data.md#regions-and-logs)).

- Mark a region dirty when it changes, copy and clear the marks when the save starts, set them again when it failed.
- **A few hundred regions**: one file per region with the save counter in the name (`r.3.-2.g57`), each with header and checksum. Write the changed ones, flush each, then write a manifest (region, counter, checksum) the way `SaveFile` writes a save: its swap is the only commit. Delete files afterwards that neither the manifest nor its backup names. (A design from the rules above; its speed and crashes were not tested.)
- **Thousands of small regions, or values looked up one by one**: SQLite. Every file with its own commit costs about 10 ms, however small it is: 256 regions of 64 KB took 2.4 s, in one file with one flush 14 ms.
- Never change a region inside one shared live file: header and data are separate writes, and a crash between them leaves neither the old nor the new region.
- Region size: a normal minute of play touches few of them, and one is large enough to compress (tens to hundreds of KB).
- **Generated worlds**: a changed generator gets a new version number and the old code stays, else player edits hang in different terrain.
- Web: no region files, every copy to IndexedDB walks all of them.

## Log: single facts that must survive

Unlocks, purchases, a permadeath run, a server's inventory changes. Append a record (length, sequence number, data, hash), flush, done: the cost follows the change, not the state.

- Load: snapshot, then every record with a higher number; stop at the first bad record and cut the file there.
- Write a new snapshot when the log has grown past the snapshot's size: snapshot with the last number, swap it in, then start a new log.
- Records state facts ("item 12 in slot 3"), not method calls, because newer versions have to read them.
- Not for state that changes everywhere (positions).

## SQLite

For thousands of records that change on their own, and for servers. Not for one save object. It comes from a package ([costs and packages](../zero-gc/library-selection-more-costs.md)); consoles have none.

- Every batch in **one transaction**: each one locks and flushes.
- `PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;`: after a power cut the last transactions may be missing, the file stays valid. `FULL` where a confirmed purchase must not be lost.
- The state is three files (`.db`, `-wal`, `-shm`). Close the database, or use `VACUUM INTO`, before anything copies it: a cloud upload of the `.db` alone loses data.

## Loading without a freeze

1. Read, check, decompress and parse on a worker, into plain data.
2. Create the objects on the main thread [over several frames](main-thread-slicing.md), or from pools.
3. Set references by id in a second pass, when all objects exist.
4. Only then enable behaviour: an `Awake` or `OnEnable` that already looks for its neighbours finds half a world.

Regions: load around the player first, the rest while the game runs.
