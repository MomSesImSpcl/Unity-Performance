# Save formats: versions, migrations, limits of each serializer

Detail page of [save data](save-data.md).

## Old save after an update: what survives a changed save type, by save version and format

| Format | Add a field | Remove a field | Newer file in an older build |
| --- | --- | --- | --- |
| hand-written with a version | `if (version >= n)`, else a default | read and drop | only if every block states its length |
| MemoryPack `[MemoryPackable(GenerateType.VersionTolerant)]` with `[MemoryPackOrder(n)]` | yes | yes, never use the number again | yes |
| MemoryPack `[MemoryPackable]` (default) | only at the end | no | no |
| MessagePack 4 with `[Key(n)]` | yes | yes, never use the number again | yes; a `MessagePackUnknownMembers` member even writes unknown fields back |
| JSON | yes | yes | yes, but unknown fields are lost at the next save |

No format survives a changed **meaning** (seconds became ticks) or a changed plain struct: an unmanaged struct is stored as its memory, in MemoryPack too, in every mode.

- **MemoryPack only for a player's own saves**, version 1.22.0 or later: its authors call it a format for trusted data, not for files from users or public endpoints. Files that come from other people (downloads, workshop, mods): a hand-written reader or MessagePack 4. The player's own files synced by Steam Cloud or Cloud Save count as own files, as long as nobody else can write there.
- **MemoryPack for saves means `VersionTolerant`** on the root and on every class that will change; the default mode fits data that is written and read by the same build. Put fields that will grow into classes, not into plain structs.
- **Own header in front, whatever the serializer**: magic number, format version, length, save counter, checksum over header and stored bytes, checked before anything is parsed. `SaveFile` on the entry page has them.
- **Migrate step by step** (3 to 4, 4 to 5), each step on the data of its own version; then the game knows only the newest type. Save in the newest format afterwards. Keep one real file of every released version in the tests.
- **A file newer than the game** is refused with a message, not read halfway.

## Raw memory in files

Copying structs as bytes (`MemoryMarshal.AsBytes`, `MemoryMarshal.Cast`, MemoryPack arrays of structs) is the fastest way for large arrays and allowed for **your own** structs: explicit field order, only fixed-size number fields, no padding (fill gaps by hand), a version in the name (`NpcV3`). Not allowed:

- **`DateTimeOffset`**: its layout differs between backends. A file from an IL2CPP player is read wrong by a CoreCLR player and the other way round, without an error ([test](../../numbers/save-data.md#one-file-two-backends)). Store UTC ticks as `long`.
- **`Entity`, `EntityId`, pointers, handles, instance ids**: valid only in the running session.
- **Structs with gaps, also `int?` and other `Nullable<T>`**: the gap holds random bytes, so equal states give different files and "did it change" checks fail.
- Types of packages or the engine whose fields you do not control.

## Files are untrusted input

Players share, edit and damage files. A reader checks before it allocates: `count >= 0`, `count <= bytesLeft / smallestElement`, string length against the bytes left, index and enum ranges where the value is used. Decompress into a buffer of the length the header states, with an own maximum. Never create a type from a name in the file (`TypeNameHandling`, MessagePack `Typeless`). One `catch` around the whole load goes on to the backup (`SaveFile.Load(path + ".bak")`). A checksum finds accidents, not cheaters: values that matter to other players belong on a server.

## Not for saves

- **`BinaryFormatter`**: runs any type the file names, and throws `PlatformNotSupportedException` in CoreCLR players. Old saves: read them once in an IL2CPP or Mono release, write the new format, keep the old file.
- **`JsonUtility` on objects with `UnityEngine.Object` fields**: it writes session ids that mean nothing in the next run.
- **Entities `SerializeUtility.SerializeWorld`**: any changed component type or package version makes the file unreadable. Good for a quick restart or a bug report within one build. For saves write one block per component type (count, version, data) with own ids instead of `Entity`.
- **`com.unity.serialization`**: no longer supported in 6000.7.

## Compression

- Compress for size, never for speed: every codec here is slower than an SSD. Reasons are a cloud quota, uploads, Android's 25 MB backup and Web's whole-file copies. Encode compactly first (short ids, no names, no values that can be computed again): less data also compresses faster.
- On the worker: `BrotliStream` with `CompressionLevel.Fastest`, or Zstandard level 3 where a native library is allowed ([libraries](libraries.md#collections-tables-and-ids)). Not `GZipStream`: on IL2CPP and Mono it ignores the level and is several times slower.
- Put the unpacked length in the header and hash the bytes as stored, so that a damaged file never reaches the decompressor.
