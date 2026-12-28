# SEC10: Own test: a paid toolkit inside the game and Easy Anti-Cheat in Unity 6000.7

- Retrieved: 2026-12-26; own tests, plus the toolkit's manual where marked
- Setup: Unity 6000.7.1f1, Windows 10 x64 release players, i7-5930K. A paid toolkit with protected values, protected saves and detectors (licensed copy, version of December 2026; its name is left out on purpose), EOS plugin for Unity 6.3.2 with a product of its own in Epic's developer portal. Timing as in SEC9: 800 ms warm-up, 9 samples of at least 40 ms, 6 starts, the first discarded, CPU load below 30 % before and after.
- Cheats were simulated inside the test program; no real speed tool, memory editor or wall cheat was used. Garbage is counted per call, apart from the time: exact on CoreCLR. On IL2CPP it is the growth of the heap: it includes the rounding of the allocator (128 B on CoreCLR show as 146 B) and misses objects that fill places freed earlier, so a figure below the one of CoreCLR is too low and a 0 means "none seen".
- Status: done for Windows. Not tested: Android, iOS, WebGL, macOS, Linux; a real speed tool, memory editor or wall cheat; play of several hours.

## Findings

### SEC10-F01: Changing a protected number costs 11 to 31 times a plain field and it takes 3 to 5 times the memory, without garbage
- Claim, median of 5 starts, ns:

| | CoreCLR plain | CoreCLR protected | IL2CPP plain | IL2CPP protected |
| --- | --- | --- | --- | --- |
| `int` += | 1.9 | 25 | 1.7 | 46 |
| `float` += | 2.8 | 31 | 2.5 | 63 |
| `Vector3` += | 2.8 | 63 | 2.5 | 77 |
| sum over an array of 4,096 `int`, per element | 0.35 | 6.2 | 0.64 | 18 |
| read an `int` | - | 5.3 | - | 17 |
| read a `string` of 10 letters | - | 59 | - | 257 |

- Garbage, on its own: none for the numbers on both backends; the `string` see SEC10-F12.
- The running detector for changed values made none of them slower. Size, both backends: 16 bytes for `int`, 20 for `float`, 32 for `Vector3`.
- The toolkit's manual says the same in words: only for long-lived values worth protecting, not for locals, large arrays or hot loops; changing a serialized field to a protected type loses its saved values.
- Evidence: E5; last line E1 (manual)

### SEC10-F02: The detector reports a changed value but does not undo it
- Claim: a protected `int` whose stored bits were changed led to a report, and the read gave the changed number. Same on CoreCLR and IL2CPP. The program has to decide what happens then.
- Evidence: E5, one run per backend

### SEC10-F03: The speed detector stays quiet during hitches and reports a directly set time scale
- Claim: 15 hitches of 0.3 s, 5 of 2 s and one of 8 s: no report, also not with a check every 0.1 s, no tolerated misses, or the audio clock added. `Time.timeScale` set directly: false report after 2 to 4 s. The same through the toolkit's own call for it, inside a time span the game had announced to it, or with the watching of the time scale switched off: none. Same on CoreCLR and IL2CPP.
- Use: every slow motion and pause of the game has to go through the toolkit once this detector runs.
- Evidence: E5, one run per backend

### SEC10-F04: The injection detector gives a false report on CoreCLR and does not exist on IL2CPP
- Claim: in an unchanged CoreCLR player, with the toolkit's list of known assemblies built in, it reported `System.Private.CoreLib` at once. On IL2CPP the toolkit leaves this detector out.
- With a list made from the assemblies of the same build: quiet for 5 s, and an unknown assembly was reported at once. With the list of another build of the same project: false report again (`Microsoft.CSharp`). The list has to be made anew whenever packages or build options change.
- Evidence: E5, one run

### SEC10-F05: Easy Anti-Cheat runs with CoreCLR and IL2CPP players of Unity 6000.7
- Claim, both backends: signed build started through `EACLauncher.exe`: the launcher reported the module as loaded in the game, and `GetAntiCheatClientInterface()` returned an object. Started directly, the same call returns null, on CoreCLR and IL2CPP: the game has to handle null.
- Conditions: the service was already on the computer from another game, disabled. The launcher switched it on, updated it and downloaded about 37 MB, without asking for administrator rights. A first installation was not seen.
- Evidence: E5

### SEC10-F06: A changed file is reported, the game goes on
- Claim: one byte added to a file in `StreamingAssets` after signing: `AddNotifyClientIntegrityViolated` was called with `GameFileMismatch` and the file name. The game kept running; the reaction is up to its code.
- Evidence: E5, one run, CoreCLR

### SEC10-F07: Unity calls the build "Succeeded" although it is not signed
- Claim: plugin 6.3.2 looks for `anticheat_integritytool64.exe`, its package holds `anticheat_integritytool.exe`. Without "Path to EAC Integrity Tool" set, signing fails with an exception. With a certificate that does not belong to the product id the tool refuses. `BuildResult` was `Succeeded` both times, with `BuildSummary.totalErrors` 1 and 2; the signed build had 0.
- Use: a release build checks that `EasyAntiCheat/Certificates` holds `base.bin`, `base.cer` and `runtime.conf`, and that `BuildSummary.totalErrors` is 0.
- Evidence: E5

### SEC10-F08: Without its product settings the EOS plugin crashes the player before any C# code
- Claim: with only `eos_windows_config.json` in `StreamingAssets/EOS`, the CoreCLR player crashed in the plugin's native part at start; with `eos_product_config.json` and `eos_steam_config.json` added it ran. A build without `eos_windows_config.json` is refused by the plugin.
- Conditions: seen on CoreCLR; which of the two files it needs was not told apart.
- Evidence: E5

### SEC10-F09: Without Internet the game starts unprotected, and its own code cannot see that
- Claim, both backends, launcher cut off from the network: with the module of an earlier start on the disk, the launcher gives up after about 3 s, uses that module and starts the game. Without one it logs `launching with null client`, still reports the module as loaded in the game, and starts the game without protection. In the game `GetAntiCheatClientInterface()` is not null and no integrity report arrives, the same as with protection.
- Use: a game that must not run unprotected has to learn it from the server or the other players of a protected session. The SDK has the value `NullClient` for that.
- Conditions: only the launcher was cut off. A protected session (`BeginSession`) was not opened, so what the server sees is not tested.
- Evidence: E5; the `NullClient` value E1 (SDK)

### SEC10-F10: Normal play can raise the alarm for changed values
- Claim, both backends:
  - A protected `Vector2` or `Vector3` that holds NaN or infinity is reported as soon as it is read. `float`, `double` and `Quaternion` with the same content are not.
  - `++` on a protected `int` that was written with the detector on, done while the detector is stopped, is reported after the detector starts again. `+= 1` is not.
  - One thread writes and another reads without a lock: `Vector3` gave wrong values and a report on both backends, `int` on CoreCLR (in this run not on IL2CPP).
  - No report for normal, tiny, largest and smallest values, zero and minus zero in 12 types, for values written before the detector starts, or for values saved in an asset.
- After its first report one detector component stays silent, also after stop and start. Removing it and starting a new one a frame later arms it again.
- Evidence: E5

### SEC10-F11: Protected values break Burst jobs
- Claim: a protected `int` in a Burst job stops the player build (`BC1001` for reading, `BC1045` for writing). In the Editor there is only a log entry, and all Burst jobs of that compile run as managed code. Components, systems and jobs without Burst work, except for the protected `string` (manual).
- Evidence: E5, Entities and Burst of Unity 6000.7

### SEC10-F12: Protected `int`, `float` and vectors make no garbage; protected `decimal`, `BigInteger`, `Guid`, text and prefs do
- Claim, bytes per call, CoreCLR / IL2CPP:

| Call | Write | Read |
| --- | --- | --- |
| all whole numbers, `float`, `double`, `bool`, `char`, vectors, `Quaternion`, `DateTime`, `DateTimeOffset` | 0 / 0 | 0 / 0 |
| `decimal` | 0 / 64 | 0 / 64 |
| `string`, 10 letters | 200 / 256 | 96 / 111 |
| `BigInteger` | 32 / 48 | 32 / 48 |
| `Guid` | 40 / 64 | 0 / 0 |
| protected prefs, `int` | 392 / 549 | 392 / 541 |
| protected prefs, 100 letters | 936 / 1,081 | 1,160 / 1,327 |
| protected prefs kept in one file, `int` | 32 / about 48 | 0 / 0 |

- The 48 B come from the run of SEC10-F18 with one write per frame over 10,000 frames. Counted over 500 calls the heap showed 0 to 8 B, because the objects filled freed places.
- An encrypted file of 1 MB: write 1.0 MB, read 3.4 / 4.9 MB; `File.ReadAllBytes` alone 1.0 MB.
- Use: keep text and prefs values in a plain field and touch the protected copy only when the value changes.
- Evidence: E5

### SEC10-F13: Protected saves: what a changed file, another device and a deleted key do
- Claim, both backends:
  - One changed bit in a protected file: reported, the result says "failed", but the changed data is handed over all the same. In the last bytes of an encrypted file: no data and a general error, no report. Code has to test the result before it uses the data.
  - `PlayerPrefs.DeleteAll()` also deletes the toolkit's key. What the protected prefs save afterwards reads right until the game closes and is gone at the next start, without a report. The toolkit's own call to delete all prefs does not have this effect.
  - Data locked to another device: no data and a report by default; with the lock switched off it is read without a word. The strictest lock also refuses the player's own older saves that were never locked.
  - `XmlSerializer` writes nothing for a protected field and gives no error. `BinaryFormatter` throws on CoreCLR, because .NET removed it.
- Evidence: E5

### SEC10-F14: The clock check tells a jump from a wrong clock and treats a missing server as an error
- Claim, both backends, own server: the clock 50 minutes wrong with a limit of 30: "wrong time". A jump of 2 h since the last good check: cheat report, and the detector stops. A clock that is wrong from the first check on: only "wrong time". No server, no answer in time, status 500 or no `Date` header: an error, no cheat report. One check makes 1.7 KB of garbage on CoreCLR and 0.7 KB on IL2CPP.
- Use: handle "wrong time" as well as the cheat report. The default address belongs to a third party; an own server avoids that.
- Evidence: E5

### SEC10-F15: The checks for walking and shooting through walls need 6 to 38 s for an alarm
- Claim: with the hidden test wall switched off, alarm after 6 s (`Rigidbody`), 10 s (`CharacterController`) and 38 s (raycast) with default settings. No false alarm in 45 s of quiet, with hitches up to 4 s, and with time scale 0 and 5.
- Conditions: Direct3D 12. Built-in pipeline on CoreCLR and IL2CPP, URP on CoreCLR.
- Evidence: E5

### SEC10-F16: The hash of the game files finds one changed byte, and nothing happens by itself
- Claim, both backends: in an unchanged build the running game and the build tool gave the same hash, for the whole and for each file (126 files on CoreCLR, 18 on IL2CPP). After one changed byte in one file exactly that file and the whole differed; the game started and ran on. Garbage once per run about 0.3 MB on CoreCLR and 1.2 MB on IL2CPP.
- Use: compare on a server. A comparison inside the game can be removed together with the change.
- Evidence: E5

### SEC10-F17: Easy Anti-Cheat adds about 9 s to the start and 0.11 ms to every frame, and no garbage
- Claim, the same signed player started directly and through `EACLauncher.exe`, medians:

| | CoreCLR direct | CoreCLR with it | IL2CPP direct | IL2CPP with it |
| --- | --- | --- | --- | --- |
| From the click to the first frame | 3.7 s | 13.0 s | 2.8 s | 11.7 s |
| of it before the game process exists | 0.03 s | 3.7 s | 0.02 s | 3.7 s |
| Frame time | 0.363 ms | 0.475 ms | 0.327 ms | 0.433 ms |

- Range of the starts with it: 12.4 to 13.2 s and once 23.4 s on CoreCLR, 11.2 to 12.0 s on IL2CPP. The slow start also passed the load check; its cause is unknown.
- Garbage, on its own: about 8 KB in the whole measured time on CoreCLR, the same with and without it; none seen on IL2CPP.
- Conditions: 5 pairs per backend after one discarded, order swapped every pair, CPU load below 30 % before and after. Nearly empty scene with 4,000 moving transforms, 640 x 360. Service already installed, Internet available, no protected session (`BeginSession`) opened. Whether the 0.11 ms grow with the scene is not known.
- Evidence: E5

### SEC10-F18: Saves are the expensive part of the toolkit, its detectors cost about 0.03 ms per frame together
- Claim, medians of 2 starts with 7 samples each:

| Call | CoreCLR | IL2CPP | Without protection, CoreCLR / IL2CPP |
| --- | --- | --- | --- |
| write one number, vector or `Quaternion` | 12 to 26 ns | 24 to 42 ns | see SEC10-F01 |
| read one | 4 to 36 ns | 7 to 48 ns | |
| protected prefs, `int`, write | 17.9 µs | 18.4 µs | 16.0 / 15.3 µs |
| protected prefs, `int`, read | 20.0 µs | 21.1 µs | 8.9 / 7.1 µs |
| protected prefs kept in one file, `int`, write | 0.053 µs | 0.19 µs | |
| the same, read | 0.024 µs | 0.081 µs | |
| the same, save 1,000 entries | 4.4 ms | 1.5 and 3.8 ms | |
| the same, load 1,000 entries | 0.30 ms | 0.91 ms | |
| encrypted file, 10 KB, write | 2.3 ms | 5.3 ms | 2.7 / 2.7 ms |
| encrypted file, 10 KB, read | 0.16 ms | 0.45 ms | 0.05 / 0.16 ms |
| encrypted file, 1 MB, write | 4.0 ms | 19.9 ms | 5.8 / 5.6 ms |
| encrypted file, 1 MB, read | 3.2 ms | 21.5 ms | 0.35 / 0.68 ms |
| file with a check only, 1 MB, read | 3.0 ms | 5.1 ms | 0.35 / 0.68 ms |
| hash of all game files, 1 thread | 0.34 s | 0.38 s | |
| hash of all game files, 4 threads | 0.18 s | 0.33 s | |

- During the hash one frame took 45 to 51 ms on CoreCLR and 4 to 6 ms on IL2CPP.
- Frame time, plain test scene about 0.3 ms: 150 protected values changed per frame, and the wall checks one by one or together, stayed within the scatter of about 0.05 ms. All detectors except the one for injected code, a clock check every 3 s and one write to the one-file prefs per frame: about 0.03 ms more in the median, 33 B of garbage per frame on CoreCLR and 48 B on IL2CPP, nearly all of it on CoreCLR from the prefs write.
- Conditions: CPU load below 30 % before and after. File cache warm; one disk. CoreCLR hashed 126 files, IL2CPP 18. The scene is nearly empty, so a loaded processor can show other figures.
- Use: hold protected values in one file in memory and save it at a checkpoint, a pause or a loading screen, not with every change; compute the hash at a loading screen.
- Evidence: E5
