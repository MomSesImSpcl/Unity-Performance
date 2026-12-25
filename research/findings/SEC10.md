# SEC10: Own test: Anti-Cheat Toolkit and Easy Anti-Cheat in Unity 6000.7

- Retrieved: 2026-12-26; own tests, plus the vendor's manual where marked
- Setup: Unity 6000.7.1f1, Windows 10 x64 release players, i7-5930K. Anti-Cheat Toolkit 6.9.3 (paid, licensed copy), EOS plugin for Unity 6.3.2 with a product of its own in Epic's developer portal. Timing as in SEC9: 800 ms warm-up, 9 samples of at least 40 ms, 6 starts, the first discarded, CPU load below 30 % before and after.
- Status: partial. Open: toolkit timing on IL2CPP; Easy Anti-Cheat on IL2CPP; start and frame time with and without Easy Anti-Cheat; start without Internet

## Findings

### SEC10-F01: Changing a protected number costs 11 to 22 times a plain field and it takes 3 to 5 times the memory, without garbage
- Claim, CoreCLR, ns, plain and protected: `int` += 1.9 and 25; `float` += 2.8 and 31; `Vector3` += 2.8 and 63; sum over an array of 4,096 `int` per element 0.35 and 6.2. Reading a protected `string` 59 ns with garbage each time. The running detector for changed values adds nothing measurable. Size 16 bytes for `int`, 20 for `float`, 32 for `Vector3`.
- Conditions: IL2CPP not measured yet.
- Vendor's manual says the same in words: only for long-lived values worth protecting, not for locals, large arrays or hot loops; changing a serialized field to a protected type loses its saved values.
- Evidence: E5; last line E1, https://docs.codestage.net/actk/manual/obscured-types.html

### SEC10-F02: The detector reports a changed value but does not undo it
- Claim: a protected `int` whose stored bits were changed led to a report, and the read gave the changed number. Same on CoreCLR and IL2CPP. The program has to decide what happens then.
- Evidence: E5, one run per backend

### SEC10-F03: The speed detector stays quiet during hitches and reports a directly set time scale
- Claim: 15 hitches of 0.3 s, 5 of 2 s and one of 8 s: no report. `Time.timeScale = 0.2` set directly: false report after about 2 s. The same through the toolkit's `SpeedHackDetector.SetTimeScale`: none. Same on CoreCLR and IL2CPP, default settings.
- Use: every slow motion and pause of the game has to go through the toolkit once this detector runs.
- Evidence: E5, one run per backend

### SEC10-F04: The injection detector gives a false report on CoreCLR and does not exist on IL2CPP
- Claim: in an unchanged CoreCLR player, with the toolkit's list of known assemblies built in, it reported `System.Private.CoreLib` at once. The source leaves the detector out on IL2CPP. The manual's `InjectionDetector.IsSupported` is not in version 6.9.3.
- Conditions: default list, no own entries added.
- Evidence: E5, one run

### SEC10-F05: Easy Anti-Cheat runs with a CoreCLR player of Unity 6000.7
- Claim: signed build started through `EACLauncher.exe`: the launcher reported the module as loaded in the game, and `GetAntiCheatClientInterface()` returned an object. Started directly, the same call returns null, on CoreCLR and IL2CPP: the game has to handle null.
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
