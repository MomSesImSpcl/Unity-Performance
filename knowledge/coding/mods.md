# Mods and user content: Steam Workshop, custom levels, image and archive uploads, scripts

Read this whole page before you write the code. It applies when the game loads something players made: Workshop or mod.io items, shared levels and blueprints, skins and custom images, avatars, music, zip archives, Lua or C# mods, a mods folder; and when players upload it. The bytes themselves: [data from outside](outside-data.md).

**Kind of project.** Mods are wanted in many offline and co-op games; do not restrict them. What this page protects is the player: another person's file must not run programs, overwrite files or break the save. Rules about who may play with which mods are needed only in shared and ranked matches.

## Decide first: data or code

| Mod may contain | Risk | Effort |
| --- | --- | --- |
| **data only** (JSON, own binary format, images, audio, AssetBundles without scripts of their own) | faults in readers | small; the default choice |
| **scripts in an interpreter** (Lua with only the functions you hand over) | endless loops, memory, whatever your functions allow | medium: limits for steps and memory, narrow functions |
| **WebAssembly modules** in an interpreter, with only the functions you hand over | whatever your functions allow; steps and memory can be limited | higher: check each module before it starts; modders need a compiler (C, Rust, Go; C# only with experimental tools) |
| **C# assemblies** | everything the player's account can do: files, network, programs | cannot be contained in the same process |

**Which one:**

1. **Data only**, as long as it covers what modders want to do.
2. **Lua** when mods need logic of their own and players pick their mods themselves (offline, co-op with friends). A bad mod can still fill the memory and end the game: with the tested engine nothing limits that.
3. **WebAssembly** when code from strangers runs without anybody checking it (public servers, mods that come with joining), or when mods calculate much. In the test it took 0.14 to 0.5x of Lua's time with 50 mods. The tested library is young, so plan for updates.

**2 or 3, or modded players who meet in multiplayer: read [mods with logic of their own](mod-scripts.md) next**: functions, versions, rights, joining, progress, mod kit. Engines, figures and the limits to switch on: [embedded scripting](../other-languages/embedded-scripting.md#scripts-from-strangers-what-to-switch-on).

**There is no safe way to run foreign C# inside the game.** Code access security has no effect in modern .NET, a namespace filter is passed by reflection, and IL2CPP cannot load assemblies at all. If the project wants C# mods all the same: the player switches them on, a clear sentence says that mods are programs with full rights, only from the folder the player chose, never downloaded and started by joining a server.

## A loader to start from

Copy [`templates/ModLoader.cs`](../../templates/ModLoader.cs) (tests: [`ModLoaderTests.cs`](../../templates/ModLoaderTests.cs)) unless the project has a loader already. It finds the mods, checks their descriptions, puts them into an order and keeps the game running when one is broken. Your part is the reader for what a file means, with the checks below. For a game that only loads single levels or pictures it is too much: there `TryResolve` below and your reader are enough.

- **One folder per mod with a `mod.json`**: id, name, version, version of your mod format (`api`), required mods with their lowest version. Keep the format free of any one store: a store only delivers folders.
- **The id never changes** and names the mod's section in a save. Names for content are `mod id:own name`, so two mods never collide by accident.
- **`api` is a number of your own, not the version of the game.** Raise it only when modders must know about a change, and keep reading older ones as long as it is cheap. Without it every update switches off every mod, or none that should be.
- **The order is the same on every computer**: required mods first, otherwise by id. If two mods change the same value, the later one wins; show that in the log, or modders search for hours.
- **First read everything, then change the game.** An exception in the middle otherwise leaves half a mod behind.
- **A crash is not an exception.** A broken bundle can end the process. So the loader writes down which mod it is loading, and when the next start finds that note, it starts without mods and names the suspect.
- **Starting without mods must not cost the save.** Do not open a save with mods automatically then: ask, and keep what belongs to missing mods.
- **Read JSON with `Mod.ReadJson`, not with `JsonUtility` directly**: a small file nested deeply enough [ends the whole game](outside-data.md#what-to-check-and-before-what), and no `catch` helps. The values are still unchecked afterwards: limits, ids and NaN are your part.
- **Data needs no permissions**: it cannot do anything by itself. They come with scripts.
- **The game calculates the hash of a mod.** One written in the description proves nothing: the author writes both. Calculate it on a worker, and only for a game with others.

## Loading data mods

- **Own names, own folder.** The loader above lists the files once and opens only names from that list, so a path in a mod cannot lead out. Without it: address a mod by its id, take file names from an allow-list (`a-z 0-9 _ -`, limited length, known extension) and build the path yourself. A path from a file is checked before opening:

```csharp
static bool TryResolve(string root, string relative, out string full)   // root: without separator at the end
{
    full = null;
    root = Path.GetFullPath(root);   // persistentDataPath has '/' on Windows, GetFullPath gives '\\'
    if (string.IsNullOrEmpty(relative) || relative.Length > 200) return false;
    foreach (char c in relative)
        if (!(c is >= 'a' and <= 'z' or >= '0' and <= '9' or '_' or '-' or '.' or '/')) return false;
    if (relative.Contains("..")) return false;
    string p = Path.GetFullPath(Path.Combine(root, relative));
    if (!p.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)) return false;
    full = p;
    return true;
}
```

  `Path.Combine` drops the root when the second part is absolute, so the comparison afterwards is needed. The code does not catch Windows device names (`con`, `nul`) and a dot at the end (`a.` opens `a`): refuse them too, or put a prefix and an extension of your own around the name.
- **Archives**: go through the entries yourself. Limits for the number of entries, the unpacked size of each and of all together, counted while writing, not read from the header. `ZipFile.ExtractToDirectory` refuses paths outside the target but knows no size limit. Refuse entries that are links. Unpack into an empty temporary folder, check, then rename.
- **Images**: limit the file size, then read width and height from the header before decoding; a small file can claim 30,000 × 30,000 pixels. For PNG: the 8 signature bytes, then width and height as big-endian `int` at bytes 16 and 20. `Texture2D.LoadImage` changes the size and format of the texture to whatever the file says. Check the result, compress it, and destroy it when unused.
- **AssetBundles**: contain no code, but can refer to scripts the game has: a prefab may carry any of your `MonoBehaviour`s with any values. For untrusted sources prefer your own level format. If bundles are used: load, go through all components and accept only a list of allowed types, before anything is instantiated. No types with `UnityEvent` fields on the list: a `Button` calls whatever method and value its author has set. A `ScriptableObject` runs `OnEnable` while it is loaded, before any check of yours, so `OnEnable` of your own types must do no harm with any field values.
- **Levels**: limits for objects, lights, sizes, nesting, text; positions finite and within the world; ids from the game's list. Load over several frames with a way to cancel.
- **Faults stay with the mod**: one broken mod is switched off with a message that names it, the game goes on. Mod data in the save has its own section, so that the save loads without the mod.
- Text from mods (names, descriptions) goes to labels without rich text; links open only after a question and only `https://`.

## Multiplayer

- Clients compare a list of mod ids, versions and hashes when joining (`Mod.ComputeHash`, on a worker). This finds different versions between honest players; a changed client can send any list. What to do with the result, and mods that come by joining: [multiplayer](mod-scripts.md#multiplayer).
- The server uses its own copy of rules and values. A mod on the client changes its display only.
- Ranked: the owner of the project decides whether mods are off there. Cosmetic data mods usually do no harm; a transparent wall texture does, if positions behind walls are sent, see [what the client gets to see](movement-hits.md#what-the-client-gets-to-see).

## Uploads to your own server

- The server checks everything again: size, type by content and not by extension, dimensions; it stores pictures newly encoded, under a name of its own, on a separate domain or storage without execution.
- Limits per account and day; reporting, hiding and an appeal; an adult-content and copyright process is a decision for the owner of the project.
- With Workshop or mod.io the platform stores and distributes, but it does not guarantee that a file is harmless for your reader. For the Workshop also handle `m_bUserNeedsToAcceptWorkshopLegalAgreement`.

## Tests

Archive with `../`, absolute path, 100,000 entries, 1 MB that unpacks to 10 GB, the same name twice; JSON with 100,000 brackets inside each other, tried in a player and not only in the Editor; image with 30,000 × 30,000 in the header, cut off, wrong extension; level with unknown ids, NaN positions, a million objects; each refused with a message, without files outside the folder, and the next mod still loads.
