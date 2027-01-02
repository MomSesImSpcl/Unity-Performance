# Save slots: list of saves, picture, play time, overwrite, delete

Detail page of [save data](save-data.md). For a menu in which the player chooses between saves.

- **File name: a number or a GUID** and an ending of its own (`3.sav`), never the text the player typed: it can hold `/`, `..`, `CON` or 300 letters. Title, date and play time stand in the file.
- **The menu reads only the front of each file**: one block with title, date, play time and picture, with its own checksum, before the world. 100 slots of 1 MB: 19 / 7.6 ms instead of 72 / 30 ms for the whole files (in the file cache, IL2CPP / CoreCLR) ([numbers](../../numbers/save-data.md#slots)). Read on a worker.
- **Show a damaged slot, do not hide it**: with its number and the date of the file, and offer the backup (`.bak`). A slot that is missing from the list looks like a deleted game.
- **Overwrite with the normal swap** (`SaveFile.Write`), after a question; never delete first.
- **Delete**: ask, then rename to an ending the list does not show and delete old ones later, or delete the file, `.bak` and `.tmp`: `SaveFile.Read` would otherwise bring the backup back.
- Autosave and quick save have slots of their own, two or three in turn, so that an autosave in a hopeless place does not cost the last good one.
- Date in UTC, shown in local time; the list is sorted by it. Which of two copies of **one** slot is newer (backup, cloud) is decided by the counter in the header, because clocks are changed.

## The slot files in code

Copy [`templates/SlotInfo.cs`](../../templates/SlotInfo.cs) unchanged, unless the project has its own (tests: [`SaveTests.cs`](../../templates/SaveTests.cs)). It needs `SaveFile.cs` and `SaveParts.cs` with the files that belong to it ([scene objects](save-objects.md)).

- **Write**: `new SlotInfo { Title = title, SavedAt = DateTime.UtcNow, PlayTime = seconds, Picture = jpg }.Write(writer)`, right behind `SaveFile.HeaderSize`, before everything else. The block lies in front of the payload and holds 64 KB at most. A picture that is too large is left out and a title over 1,000 letters is cut: neither must stop the save.
- **Menu**: `List<SlotInfo> slots = await Task.Run(() => SlotInfo.List(folder))` lists every `*.sav` of the folder, the newest first. After the load of a damaged slot only its `.bak` may be left: it is listed too.
- `slot.Damaged`: show it, offer the backup, never hide it. `slot.Path` goes into `SaveFile.Read`.

A capture is then: `info.Write(writer)`, after it the world with the same `SaveWriter`. The loader skips the block: its first `int` is its size without the 8 bytes in front.

## Picture of the slot

Copy [`templates/SlotPicture.cs`](../../templates/SlotPicture.cs): `SlotPicture.Take(jpg => …)` after `WaitForEndOfFrame`, with the menu hidden. The JPG comes on the main thread some frames later, `null` after an error.

A 320 x 180 JPG, about 10 to 20 KB. The GPU makes the frame small, the copy arrives some frames later, and the encoder runs on a worker. The main thread is held for 0.031 / 0.040 ms by the request and for 0.045 / 0.12 ms when the copy arrives. `ReadPixels` with `EncodeToPNG` at full size: 37 ms at 1280 x 720 ([numbers](../../numbers/save-data.md#slots)).

- Take it when the player opens the menu, before the menu shows, not when the save is written.
- `ImageConversion.EncodeArrayToJPG` with a `byte[]` may run on a worker; the `NativeArray` form only on the main thread, says its page.
