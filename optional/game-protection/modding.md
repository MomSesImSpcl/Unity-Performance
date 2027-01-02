# Mods and protection together

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Mods are normal use, not an attack. They extend the life of many PC games and conflict with hardening. Decide for one of the two early; doing both needs a clean border. How to build it (functions, rights, joining, progress, mod kit) stands in [mods](../../knowledge/coding/mods.md) and [mods with logic of their own](../../knowledge/coding/mod-scripts.md); this page holds only what matters next to protection.

## Choose the kind of mod

| Kind | Protects your code | Risk for players | Works with IL2CPP | Use it for |
| :--- | :--- | :--- | :--- | :--- |
| **Data mods**: tables, levels, pictures, sounds in documented formats | Yes | Low, if the reader checks sizes, types and paths | Yes | **Default** |
| **Scripts in an embedded language** (such as Lua) with a small API | Yes, only the API is visible | Medium. Depends on what the API allows | Interpreter without code generation: yes; test yours | New rules and events |
| **WebAssembly modules** | Yes | Lowest for code: isolated by design, can be interrupted; the limits must be [switched on](../../knowledge/other-languages/embedded-scripting.md#scripts-from-strangers-what-to-switch-on) | Yes, with an interpreter (WaaS, tested on Windows) | Untrusted code, if you can afford the integration |
| **C# assemblies** against a public API | Only what is not in the API | **Full rights of the game**: files, network, everything. .NET has no supported sandbox inside a process | No, not without extra runtimes such as HybridCLR, which load code but do not isolate it | Mono games with an established community, with a clear warning |

## Draw the border

1. **Own assembly for the public API**, with interfaces and plain data types. The protected core refers to it, never the other way round.
2. Keep its names: no renaming, and `[Preserve]` or `link.xml` against stripping. Everything behind it may be stripped or obfuscated ([obfuscation](obfuscation.md)).
3. **Version it.** Mods declare the API version. Changes that break mods come with a new major version and a notice.
4. Give rights one by one: this mod may add items, that one may draw interface. No right means no function, not a warning.
5. Extend by events and registration, not by patching. When modders need to patch, a function is missing in the API.
6. A mod kit contains the API, formats, examples and assets you made for it. **Never the project, internal tools, keys or bought assets.** Mods get their own bundles; the game's protected ones stay apart, and no function of the API opens them. Unity's Asset Store license allows assets embedded in your product, not handing them on.

## Check mods as foreign data

- Fixed list of file types, size limits, limits for numbers of objects and picture sizes. Refuse paths with `..`, absolute paths and links.
- No serializers that create any type from the file. Read into plain data types.
- Lua: load text only, not compiled chunks. Remove `io`, `os`, file and load functions. Set your own limits for steps and time; memory could not be limited in the engine tested ([what to switch on](../../knowledge/other-languages/embedded-scripting.md#scripts-from-strangers-what-to-switch-on)).
- A mod that fails is switched off, and the game starts without mods after a crash.
- AssetBundles from mods can refer to scripts in your build and set any serialized value. Treat them like code, not like pictures.

## Multiplayer and servers

- The server decides which mods run and what their messages may change. Clients prove nothing about their own files.
- Ranked play without mods, or with a fixed list. Community servers may do what they want, apart from your economy.
- Server mods run on the host's machine with the server's rights. Give servers no keys that are worth stealing.

## Publishing and rights

- **Steam Workshop:** new items stay hidden until the author accepts Steam's agreement. The game checks `m_bUserNeedsToAcceptWorkshopLegalAgreement` and leads the author there.
- **mod.io:** Unity plug-in for 2021.3 and later, automatic scan and moderation in several levels (vendor). A scan does not replace isolation.
- Write rules for mods: may they be sold, who owns them, may you use them, what about foreign brands. Have a lawyer write them; the terms of the platforms were not read here.
- Give a way to report mods, and name who decides.

## With other protection

- Checks of game files must leave the mod folder alone.
- A mod that slows the game down or pauses it does so through the game's own function, otherwise the speed check reports honest players.
- The API gives out no formulas, hidden positions or content that is not out yet. Protecting a value and handing it to every mod is no protection.
- Obfuscating a game that already has code mods breaks them all. Tell the community before, or leave it.
- Data mods and server-side economy fit together well; code mods and client-side secrets do not.

**Check:** load a mod with a wrong type, a huge picture, a path outside the folder and an endless loop: the game keeps running and names the mod. Load last version's sample mod after each update.
**Undo:** a switch "start without mods". Published API parts cannot be taken back without breaking mods, so begin small.

*Evidence: [findings](../../research/game-protection/findings/modding.md) M-F01 to M-F13. Border rules, limits and the multiplayer part are reasoning.*
