# Code in a build: what each backend reveals and what to remove

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Everything here is free for players: no extra checks, no online duty. Do it before you think about [obfuscation](obfuscation.md). Assets: [build contents](build-contents.md).

## Backends (Unity 6.7)

| Backend | What ships | For a reader | Notes |
| :--- | :--- | :--- | :--- |
| Mono (default where available) | Your assemblies as IL, with names of types, methods, fields and parameters | Easy: public tools show C# close to the original, without comments and names of local variables | Check every desktop and Android profile; nobody chose this on purpose |
| IL2CPP | Native code, plus a metadata file | Harder: function bodies are native. Names of types, methods, private fields, parameters and enum members, and all texts of the code, are readable in `global-metadata.dat` | The only backend on iOS, consoles, Web and for Android ARM64; Android ARMv7 can still use Mono, and there Mono is the default. Decompilers and language models work on native code too |
| CoreCLR (technical preview, desktop) | Assemblies in the folder `Managed` next to the program | Like Mono | Unity says not to use it for production |

**Changing Mono to IL2CPP for protection** pays on desktop when the code has value, no C# mods are planned and the longer build is acceptable. It removes the readable assemblies. It does not hide names, texts, assets or numbers.

Burst code is native on every backend. The C# version of a job is in the assemblies too.

## Remove before a release

| What | How | Why |
| :--- | :--- | :--- |
| **Unreleased and internal code** | Own assembly with a define constraint (`<symbol> || UNITY_EDITOR`, so that the Editor always has it); or `#if` with the same condition around the file. The release profile does not set the symbol | Code that is only switched off is in the build, with names and texts, also at stripping level High. This is the most valuable row |
| `..._BackUpThisFolder_ButDontShipItWithYourGame` | Delete from the upload, archive privately | Contains debug symbols, the C++ made from your scripts and the readable managed assemblies: with it, IL2CPP hides nothing |
| `..._BurstDebugInformation_DoNotShip` | The same, if your version creates it. In a Windows build of 6000.7 the data was in the folder above | Debug data of Burst code |
| `*.pdb`, `*_s.debug`, `*.dSYM`, symbol zip files | *Copy PDB files* off; never upload them with the game | Names, lines, paths of the build machine |
| Development Build, Script Debugging, Deep Profiling | Off for every build that leaves the team, playtests included | Opens the profiler and debugger connection, adds assertions |
| Logs | Own log method with `[Conditional("...")]`. `Debug.Log` stays in release builds. A `Conditional` method also drops its arguments, so their texts go too | Logs explain the code. They end up in public bug reports |
| IL2CPP *Stacktrace Information* | *Method Name* for release | The other value ships `il2cpp.usym` with line numbers and source paths |
| Full stack traces for normal logs | *None* or *ScriptOnly* | Less detail in public logs |
| Web *Debug Symbols* | Off, or keep the symbol file off the server | The visitor's browser receives everything the server offers |
| Secrets, internal addresses, test accounts | Never in the client; see [server](server-side.md) and [studio access](studio-access.md) | A text search finds them on every backend |

**Managed stripping** at a higher level ships less unused code. It renames nothing, and at every level it keeps each class of your assemblies that derives from `MonoBehaviour` or `ScriptableObject`, even when no scene or asset uses it, with its unused debug methods. Only a define constraint or `#if` takes an unreleased component out. Test reflection after raising it; keep `link.xml` entries narrow.

**The path of the build folder** is in `GameAssembly.dll` or in the assemblies. Build in a folder without user, project or partner names.

**Texts in code** stay readable on all backends: messages, keys, column names, prompts. Do not write into a text what must stay secret.

## Keep crash reports readable without shipping symbols

1. The build machine creates the symbols: IL2CPP debug folder, Android symbol zip (*Public* or *Debugging*), PDB or dSYM files, mapping files of an obfuscator.
2. Store them per version and platform in a place with few readers. Name them with the build number and the hash of the program.
3. Upload them from the build job to the crash service with an account that can only upload. Google Play takes mapping and native symbol files per version. Unity's and Sentry's upload tools can run without a person.
4. Decide on source context: Sentry can also store pieces of source code. That sends source to a third party.
5. Before the release: crash the test build once on purpose and read the report.
6. Keep symbols as long as the version is played. Some services delete them; Sentry removes debug files after 90 days without use.

## Look at the result

Do this with your own build, on the files you upload:

1. List all files. Nothing with `DoNotShip`, `DontShip`, `.pdb`, `.dSYM`, `.debug`, `.map`, `.cs`, `.symbols.json`.
2. Search all files for 5 to 10 texts: a cut feature's class name, an unreleased character, an internal host, the path of the build folder, a log message, a test key. Search UTF-8 and UTF-16.
3. On Mono and CoreCLR: list the assemblies in the `Managed` folder (Mono: below `..._Data`). No editor, test or tool assembly.

Any hit goes back to the table above. What stays: the names and logic of the features you ship.

[ReleaseCheck.cs](templates/ReleaseCheck.cs) does most of it: it stops a release build with wrong settings or debug files, and `ReleaseCheck.CheckUpload(folder)` checks the files you upload. Set up: switch `cleanRelease` in [switches](switches.md).

**Check:** the three steps run on the build machine and stop the upload on a hit.
**Undo:** each row is one build setting or one packaging step. Going back to Mono needs a full test, as does going to IL2CPP.

*Evidence: [findings](../../research/game-protection/findings/code-exposure.md) C-F01 to C-F19 and the exposure test in [benchmarks](../../research/game-protection/benchmarks/README.md). "Easy" and "harder" are judgments, not measured times.*
