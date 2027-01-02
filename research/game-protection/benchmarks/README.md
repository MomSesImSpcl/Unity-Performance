# Benchmarks of the game protection module

Own synthetic projects only. State: 2026-12-25. Unity 6000.7.1f1, Windows, Player builds.

## 1. Exposure test: what do the shipped files contain?

**Question:** which names, texts and assets of a project are in the files a player receives, per backend and setting?

**Method:** a small project with marked names and texts: a used class, an unused class, a class behind a run time flag, a class behind `#if`, a log, a `[Conditional]` log, an asset that only a list refers to, an unused asset in `Resources`, a note in `StreamingAssets`, an unreferenced texture. Each configuration is built, then [scan.mjs](scan.mjs) searches every file for the markers in UTF-8 and UTF-16. No tool that opens or decompiles a build is used, so a hit means "readable by plain search", and no hit does not mean "secret".

**Result** (Windows, x64; "in" means found in a file that a player receives):

| Marker | IL2CPP, stripping Minimal | IL2CPP, High | CoreCLR, Minimal | CoreCLR, High |
| :--- | :--- | :--- | :--- | :--- |
| Names of used classes, methods, private fields, enum members, the Burst job | in `global-metadata.dat` | in `global-metadata.dat` | in the assemblies | in the assemblies |
| Parameter names | in `global-metadata.dat` | in `global-metadata.dat` | in the assemblies | not found |
| Local variable names | not found | not found | not found | not found |
| Texts in used code, `Debug.Log` included | in `global-metadata.dat` | in `global-metadata.dat` | in the assemblies | in the assemblies |
| Unused class: name and text | in | not found | in | not found |
| Method behind a run time flag that is always off: name and text | **in** | **in** | **in** | **in** |
| Class behind `#if` of a symbol that is not set | not found | not found | not found | not found |
| Text of a `[Conditional]` log | not found | not found | not found | not found |
| Asset that only a field of a scene object refers to: its text and the name of its texture | – | in `sharedassets0.assets` | in `sharedassets0.assets` | – |
| Texture that nothing refers to: its name | – | not found | not found | – |
| Unused asset in `Resources`: its text | in `resources.assets` | in | in | in |
| Note in `StreamingAssets` | in, unchanged | in | in | in |
| Folder path of the build machine | in `GameAssembly.dll` | in `GameAssembly.dll` | in `Assembly-CSharp.dll` | only in debug files |

"–": not tested in this configuration.

- With the symbol set, the class behind `#if` is in the build with name and text, so the test can see it.
- IL2CPP *Stacktrace Information* = *Method Name and Line Number* adds `il2cpp.usym` to the shipped files. It contains the source path of the build machine.
- A Development Build has the same hits as the release build and is 125.5 MiB instead of 66.1 MiB (both stripping Minimal).
- The folder `..._BackUpThisFolder_ButDontShipItWithYourGame` held 194 MiB to 222 MiB with IL2CPP: the PDB file, the generated C++ and **the managed assemblies**, which are readable like a Mono build. Burst's debug text is in there too; a separate folder `..._BurstDebugInformation_DoNotShip` was not created.
- With CoreCLR the assemblies are in the folder `Managed` next to the program, not below `..._Data`.
- `BuildReport.packedAssets` was empty in builds that could reuse the content of the build before. A check that reads it must treat an empty list as "not checked" and ask for a clean build. [BuildContentCheck.cs](../../../optional/game-protection/templates/BuildContentCheck.cs) does: it stopped the build for unlisted assets, it stopped it for an empty list, and a clean build with everything on the list succeeded.

**Release check** (2027-01-01, Unity 6000.7.1f1, Windows x64, small test game): [ReleaseCheck.cs](../../../optional/game-protection/templates/ReleaseCheck.cs) in 20 builds.

- Stopped before the build started: Mono, CoreCLR, stripping *Minimal* and *Disabled*, source lines in IL2CPP, full stack traces for normal logs, default keys of Obfuz 4.0.0, a typing error in the rules, an editor-only script, and a dedicated server on Mono while the game itself used IL2CPP.
- Stopped after the build, on IL2CPP and CoreCLR: an editor-only asset, copied PDB files. On CoreCLR also a cached build whose report lists no assets.
- Passed: a clean release on IL2CPP and on CoreCLR with `allow managed`, and a Development Build, which is not checked.
- The search found a log text in `global-metadata.dat` (IL2CPP) and in the game's assembly (CoreCLR). The name of an unused static class was in `globalgamemanagers.assets` on both, at stripping level High.
- `CheckUpload` stopped the untouched IL2CPP output because of its private folder, and let the CoreCLR output pass.
- Not tested: other platforms, build profiles, a large game.

**Signed downloads** (2027-01-01, Unity 6000.7.1f1, Windows x64, stripping High, IL2CPP and CoreCLR): [SignedContent.cs](../../../optional/game-protection/templates/SignedContent.cs) in a player against a small web server on the same PC.

- Refused, with the old content still in use: a changed file, a file of 30 MiB in place of a few bytes (stopped while it arrived), a missing file, a changed list, a list signed with a foreign key, a list for testers, a missing list, an older list (also after a restart and in a new installation of a newer game).
- A cancelled update and one stopped by a disk error went on later and became complete. An LZ4 AssetBundle loads under its hash as file name.
- Cost, CoreCLR and IL2CPP: checking a list of 301 files 1.7 and 1.3 ms; checking and taking over a file of 40 MiB 287 and 560 ms on a worker. Longest frame during an update with 301 files and 40 MiB: 6.8 and 5.1 ms.
- Edit Mode tests: every single byte of a list changed, and the list cut at every length: always refused.
- Not tested: other platforms, a real delivery network, phones.

**Tester number** (2027-01-01, Unity 6000.7.1f1, Windows x64, Built-in Render Pipeline, 1280x720, stripping High, IL2CPP and CoreCLR): [TesterMark.cs](../../../optional/game-protection/templates/TesterMark.cs) in playtest and release builds of the same small game.

- The finished files of the release builds contain none of its names and texts, those of the playtest builds do. The folder that Unity marks as not to ship was left out.
- The number of the account and the number of the file appear in the picture and in `Player.log`. After a forced crash, the log in the crash folder contains it.
- Readable by eye in the middle quarter of a screenshot, scaled to 854x480 and saved as JPEG with quality 20.
- Cost: no garbage, and no difference in frame time above the noise (0.344 ms with and without on IL2CPP, 0.352 and 0.350 ms on CoreCLR). A first version that drew each number as text made 1.3 to 1.6 KB of garbage per frame and took 0.12 ms: IMGUI makes 40 bytes for each text it draws.
- Not tested: URP and HDRP, HDR output, other platforms, a video filmed from the screen, the upload of a crash report to Unity.

**Servers that players host** (2027-01-01, Unity 6000.7.1f1, Netcode for GameObjects 3.2.1, stripping High): a small shop game with shared rules, server rules behind `UNITY_SERVER || UNITY_EDITOR` and studio code behind `STUDIO_SERVER || UNITY_EDITOR`. Six Windows clients and six Windows dedicated servers: plain, Obfuscar 3.0.6 (names) and Obfuz 4.0.0 (names, constants, control flow), each on IL2CPP and CoreCLR; one more server with the studio code; four Linux servers.

- Connections: each client joined each Windows server, asked for a price and a reward and compared the price with its own. 329 of 330 joins gave the right result. One client with Obfuscar on IL2CPP was let in by a server of the same kind and then got no answer within 25 s. The cause is unknown; it did not come back in 288 further joins, 52 of them with this pair.
- Texts in the finished files: the class, method and item names of the server rules were in every plain server and in no client. With Obfuscar the method name was gone, with Obfuz the item names too. The class name was in `globalgamemanagers.assets` of every server. The key and the address of the studio were only in the server built with `STUDIO_SERVER`.
- A join ticket that had run out, was for another server, was signed with a foreign key, was empty or had been used before: refused on all seven Windows servers, and the client got the reason.
- Linux: IL2CPP (plain and with both tools) and CoreCLR (Obfuz) built, with the same names in the files. They need glibc 2.34 and did not start on the Debian 11 of the test PC.
- Not tested: a running Linux server, hosting from the menu of the game, other network libraries, an attack on a server program.

## 2. Cost of checking and decrypting a bundle

**Question:** what do a CRC check, a SHA-256 hash, AES decryption and a decrypting stream add to loading an LZ4 AssetBundle?

**Method:** one bundle with eight 2048 x 2048 noise textures, one case per process, several processes per case, median reported: load from file; load from file with CRC; read into memory and load; hash the file, then load from file; read, decrypt with AES-CBC, load from memory. Time to the open bundle and to all loaded assets; peak of committed memory. The file cache is warm.

**Result** (Core i7-5930K, SSD, warm file cache, `-batchmode -nographics`, so without upload to the graphics card; stripping High for IL2CPP, Minimal for CoreCLR; bundle of 42.7 MiB, 8 textures; 15 rounds, one process per case and round, mixed order; processor load before the start 8 %). Median, with minimum and maximum:

| Case | IL2CPP: all loaded, ms | CoreCLR: all loaded, ms | IL2CPP: peak memory, MiB more | CoreCLR: peak memory, MiB more |
| :--- | ---: | ---: | ---: | ---: |
| `LoadFromFile` | 30 (28 to 43) | 34 (32 to 39) | 38 | 34 |
| `LoadFromFile` with CRC | 156 (152 to 173) | 166 (156 to 202) | 43 | 47 |
| SHA-256 of the file, then `LoadFromFile` | 596 (526 to 1011) | 333 (296 to 422) | 46 | 34 |
| Read all bytes, `LoadFromMemory` | 108 (91 to 121) | 118 (94 to 136) | 162 | 176 |
| Read all bytes, AES-CBC, `LoadFromMemory` | 1084 (1006 to 1587) | 180 (171 to 245) | 246 | 351 |

- The CRC check reads the whole bundle first: about 0.13 s more for this size, with nearly the same memory.
- `System.Security.Cryptography` is much slower under IL2CPP than under CoreCLR: AES about 1 s against 0.06 s on top of the load from memory, SHA-256 about 0.57 s against 0.30 s on top of the load from file.
- Loading from memory costs a copy of the bundle. Decrypting needs a second one for the encrypted bytes: 6 to 10 times the additional peak memory of `LoadFromFile`.
- Noise textures do not compress, so a real bundle of the same size on disk holds more content. Only one size, one desktop processor and one library were measured. AES-GCM, phones and a cold cache were not.
- 15 rounds is the upper limit of the script: the last five rounds still differed by more than 5 % in at least one case.

**Streams** (2026-12-28, same PC, bundle and method; processor load before and after 28 % and 15 % for IL2CPP, 10 % and 19 % for CoreCLR). "One" loads one of the eight textures. Garbage: all bytes allocated during the load, on IL2CPP the growth of the heap with the collector switched off, on CoreCLR `GC.GetTotalAllocatedBytes`; the profiler's garbage counter reads 0 in release players.

| Case | IL2CPP: loaded, ms | CoreCLR: loaded, ms | IL2CPP / CoreCLR: peak memory, MiB more | IL2CPP / CoreCLR: garbage, KiB |
| :--- | ---: | ---: | ---: | ---: |
| `LoadFromFile` | 30 (27 to 33) | 34 (31 to 39) | 38 / 42 | 16 / 38 |
| `LoadFromStream`, plain `FileStream` | 97 (32 to 127) | 94 (91 to 101) | 47 / 43 | 168 / 44 |
| Decrypting stream | 122 (113 to 214) | 124 (122 to 142) | 31 / 30 | 240 / 269 |
| The same code without Burst | 948 (914 to 1228) | 566 (515 to 706) | 32 / 30 | 236 / 239 |
| AES-256 in counter mode and HMAC-SHA256 of .NET, same blocks | 1521 (1441 to 2516) | 340 (315 to 471) | 32 / 31 | 840 / 454 |
| One, `LoadFromFile` | 6 (6 to 11) | 14 (10 to 15) | 13 / 13 | 16 / 39 |
| One, Decrypting stream | 17 (17 to 24) | 28 (27 to 44) | 19 / 18 | 240 / 270 |
| One, whole file with AES-CBC, `LoadFromMemory` | 1131 (1014 to 1821) | 165 (162 to 179) | 250 / 341 | 131,096 / 218,472 |

- Of the 64 KiB block buffer, every stream needed one: it is part of the garbage. The rest is mostly the read buffer that Unity allocates in the size passed to `LoadFromStream`.

**Hitches while loading** (2026-12-28, same PC and bundle, `-batchmode` with a graphics device; 5 processes per case in mixed order with three loads each; processor load before and after 15 % and 8 %; a first run at 13 % and 14 % gave the same picture). Frames ran without a limit. Garbage as above, IL2CPP counts in steps of 4 KB. The stream is the version that hands its block on to the next stream.

| Case | IL2CPP: loaded, ms | IL2CPP: longest frame, ms | CoreCLR: loaded, ms | CoreCLR: longest frame, ms | IL2CPP: garbage of a later load, KB |
| :--- | ---: | ---: | ---: | ---: | ---: |
| `LoadFromFile`, synchronous | 34 (29 to 42) | 35 (30 to 43) | 34 (29 to 45) | 35 (30 to 48) | 0 |
| `LoadFromFileAsync` | 37 (27 to 45) | 0.8 (0.4 to 2.1) | 36 (28 to 45) | 1.4 (0.4 to 13.3) | 0 |
| `LoadFromStreamAsync`, plain `FileStream` | 32 (24 to 283) | 0.5 (0.5 to 1.9) | 32 (28 to 108) | 1.3 (0.3 to 12.6) | 78 |
| Decrypting stream, synchronous | 121 (112 to 127) | 122 (113 to 128) | 125 (110 to 155) | 127 (111 to 160) | 8 |
| Decrypting stream, asynchronous | 128 (113 to 158) | 0.8 (0.5 to 1.7) | 121 (111 to 163) | 2.1 (0.5 to 14.7) | 78 |
| The same, read buffer 32 KiB instead of 64 KiB | 117 (107 to 132) | 0.8 (0.5 to 1.7) | 123 (109 to 159) | 2.2 (0.3 to 14.9) | 49 |
| Scene bundle, plain, asynchronous | 25 (21 to 32) | 13.0 (12.4 to 14.4) | 30 (23 to 48) | 13.9 (12.9 to 21.4) | 8 |
| Scene bundle and shared bundle, encrypted, asynchronous | 22 (21 to 29) | 11.9 (11.5 to 12.9) | 23 (22 to 56) | 13.5 (12.3 to 29.9) | 152 |

- All reads of the encrypted bundle together take 98 to 105 ms, those of a plain `FileStream` 13 to 14 ms. The 94 to 97 ms for a plain `FileStream` in the table before did not come back: here only single loads took 100 ms and more, mostly the first one of a process.


## 3. Which cryptography calls work in a Player?

**Question:** which calls for checking a signature and for encrypting files work at run time? All of them compile.

**Method:** A small test script (not published) runs each call once with known data, also with changed data that must be refused. One Windows Player per backend, stripping High.

| Call | IL2CPP | Mono | CoreCLR |
| :--- | :--- | :--- | :--- |
| `RSA.Create`, `ImportParameters`, `VerifyData` (SHA-256, PKCS #1) | works | works | works |
| `RSA.ImportRSAPublicKey` | `PlatformNotSupportedException` | `PlatformNotSupportedException` | works |
| `ECDsa.Create` with `SignData` and `VerifyData` | `NotImplementedException` | `NotImplementedException` | works |
| `AesGcm` | `PlatformNotSupportedException` | `PlatformNotSupportedException` | works |
| `Aes` (CBC, random IV), `HMACSHA256`, `CryptographicOperations.FixedTimeEquals` | works | works | works |

Not run on other platforms. The same builds tested the content check: without a list it warns and writes what the build contains, and a clean build passes with exactly that list, a file name with `#` included. With assets missing from the list a release build fails and a Development Build passes, and a second list for a demo stops content that the full list allows (Mono Players, 2026-12-26).

## Repeat the tests

1. New Unity project with the packages Burst and Collections. Copy [probe](probe/) to `Assets/Probe`, move `Core.cs` into a folder of its own with an assembly definition `SecretCoreAssembly`, add [BuildContentCheck.cs](../../../optional/game-protection/templates/BuildContentCheck.cs) to the `Editor` folder.
2. Put a text file `internal_notes.json` with the text `STREAMING_NOTE_7738` into `Assets/StreamingAssets`. Create the folders `Assets/Art` and `Assets/Resources`.
3. Set `PROBE_OUT` to an empty folder and `PROBE_CFGS` to the variants, for example `il-high:il2cpp:High:-,clr-min:coreclr:Minimal:-`, and start the Editor with `-batchmode -quit -executeMethod ProbeBuild.Run`. Flags after the third colon: `dev`, `lines`, `full`, `list`, `all`, `found`, `clean`, joined by `+`. Only in a throwaway project: the probe changes backend and stripping, and deletes `ProjectSettings/BuildContentAllowlist.txt` and the folders of earlier variants in `PROBE_OUT`.
4. In `markers.txt` replace `BUILD_FOLDER_NAME` by a part of your build path. Run `node scan.mjs <PROBE_OUT> probe/markers.txt`. It finds only Windows and Linux builds; it skips macOS, Android and Web builds without a message.

The test code for parts 2 and 3 is not published.

## 4. Ready to run, not measured

| Question | Baseline and variants | Measure | Notes |
| :--- | :--- | :--- | :--- |
| Stripping level against size and exposure | Minimal, Low, Medium, High on a project with several packages | Size, hits in the exposure test, failing reflection tests | The synthetic project is too small for a size statement |
| Patch size with encrypted bundles | Bundle set, one texture changed: plain LZ4; AES with a new random value per build; AES only for changed files | Size of the store's patch | Needs the store's build tool, not its account |
| Loading on a slow disk and a phone | The cases of test 2 | Time, peak memory, battery | Cold file cache: restart between runs |
| Cost of an integrity service at start and purchase | None, once per session, per purchase | Added time, requests per day, share of answers without a verdict | Needs a store account |
| Visible mark in the picture | None, one text element, moving text | GPU and CPU frame time; readable after compression and cropping to half | Readability judged by three people |
| Server-side generation | On the device, on a server in the same and in another region | Waiting time, cost per 1,000 calls | Needs a backend account |

**Rules for all runs:** Player builds, never the Editor; IL2CPP and CoreCLR; the plain build of the same commit as the baseline; order of the variants mixed; at least ten processes per case for start and load times; name hardware, driver, Unity and package versions, backend, stripping and power plan. Report speed apart from protection: a slow measure is not a strong one. Do not state how long a protection holds.

## 5. A formula against values calculated in advance

**Question:** what does a table made in the Editor cost or gain against the formula, and what does it still give away? Measured on 2027-01-02.

**Setup:** Unity 6000.7.1f1, Windows x64 Players without graphics, i7-5930K, IL2CPP Master and CoreCLR, stripping High, no Burst. Price for level 1 to 100 and condition 0 to 100: growth per level times a power of the condition, with a soft upper limit; five numbers, `MathF.Pow` twice. Table: 10,100 `float` in a `ScriptableObject`. Small table: 12 by 11 values, bilinear. 1,048,576 random inputs per pass, median of 9 passes, two starts per backend.

| ns per value, loop included | IL2CPP | CoreCLR |
| :--- | ---: | ---: |
| Loop alone | 1.1 | 1.1 |
| Formula | 55.3 and 55.5 | 34.8 and 38.1 |
| Full table | 2.7 and 2.6 | 3.2 and 3.2 |
| Small table | 10.8 and 11.2 | 20.6 and 20.7 |

**In the files** (plain search): with the formula in the game its method name, and its growth and limit as `float`, were in `GameAssembly.dll` and `global-metadata.dat`, or in `Assembly-CSharp.dll`. With only the table none of them was there. The values of the table were in `sharedassets0.assets` both times.

**Working the formula out** (least squares on the logarithm, plain Python, a few seconds):

| Known to the copier | Error inside the table | Error for levels 101 to 150 |
| :--- | :--- | :--- |
| Full table, right kind of formula | 0.000 % | 0.000 % |
| The same, values rounded to whole numbers | 0.8 % on average, from rounding of small prices | 0.15 % on average |
| Full table, right kind but without the upper limit | 13.6 % on average | more than 1,000 % on average |
| Full table, polynomial of degree 6 in both inputs | 0.06 % on average, 0.3 % at most | 185 % on average |
| 10 rounded values from all levels, right kind | median 0.2 to 2.8 % | median 0.5 to 20 % |
| 50 rounded values from all levels, right kind | median 0.1 to 0.9 % | median 0.2 to 2.8 % |
| 200 rounded values of levels 1 to 40, right kind | median 0.4 to 1.9 % | median 33 to 1,035 % |

The last three rows: five random draws each, range over the draws. Of six start values for the search two missed the solution; a copier tries several.

**Limits:** one formula. The script was written by somebody who knew its kind; how often a stranger guesses it was not tested. No agent or person attacked a build here. A table that does not fit the cache beside other data is slower than measured.
