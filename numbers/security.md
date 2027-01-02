# Numbers: checked messages, deep JSON, mods, random numbers, request limits, hit tests of a server, protected values, Easy Anti-Cheat

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Unity 6000.7.1f1, Windows x64 players without graphics, i7-5930K, CoreCLR and IL2CPP Master, median of 5 runs, 0 B unless stated. Values are CoreCLR / IL2CPP. Mono was not measured.

## Reading a message with checks

Rule: [data from outside](../knowledge/coding/outside-data.md#making-such-code-faster).

- 64 entities of 24 bytes, six fields, each with its range check, ns per entity: the reader of the page 4.9 / 5.6; one length check per entity and the fields read at fixed offsets 5.4 / 5.6; the same without range checks 2.3 / 2.3.

## Deep JSON and loading mods

Rules: [nesting](../knowledge/coding/outside-data.md#what-to-check-and-before-what), [a loader for mods](../knowledge/coding/mods.md#a-loader-to-start-from). Unity 6000.7.1f1, Windows, CoreCLR / IL2CPP.

- `JsonUtility.FromJson` with brackets inside each other: the process ends between 11,600 and 11,900 / 11,900 and 12,300 levels on the main thread, between 12,600 and 13,200 on a worker, the same for `[` and `{`. The Editor (Mono) throws a `StackOverflowException` instead, which can be caught.
- `ModLoader`, 50 mods with 200 files each that all require each other in a row: find, check and order 28 to 99 / 45 to 98 ms; the note before each mod 0.25 / 0.4 ms. `ComputeHash` of one mod with 10 MB in 200 files: 61 to 69 / 155 to 158 ms, the first time after the files were written 1.3 / 1.5 s.

## Range test, limit, random number

- `(uint)value < count` 2.3 / 2.4 ns; `Enum.IsDefined` 15 / 367 ns, with garbage.
- `RateLimit.Allow` 3.4 / 3.5 ns.
- `RandomNumberGenerator.GetInt32(52)` 105 / 112 ns; `UnityEngine.Random.Range(0, 52)` 13 / 6.3 ns.

## Testing a shot against earlier positions

Rule: [hits](../knowledge/coding/movement-hits.md#hits).

- 64 players, one upright capsule each, positions between two stored ticks, nothing else in the scene. One shot: arithmetic without Burst 0.63 / 0.64 µs; all colliders moved back, `Physics.SyncTransforms`, `Physics.Raycast`, moved forward again 121 / 111 µs. 16 shots at the same moment: 11 / 14 µs against 135 / 133 µs. Both ways found the same player in 16 of 16 shots.

## Protected values

Rule: [protected values and detectors](../knowledge/coding/cheat-detection.md#protected-values-and-detectors-inside-the-game). Measured with one paid toolkit; other code of this kind has other costs.

- Change a value, plain and protected: `int` 1.9 and 25 / 1.7 and 46 ns; `float` 2.8 and 31 / 2.5 and 63 ns; `Vector3` 2.8 and 63 / 2.5 and 77 ns. No garbage.
- Sum over an array of 4,096 `int`, per element: 0.35 and 6.2 / 0.64 and 18 ns.
- Size: `int` 16 bytes, `float` 20, `Vector3` 32.
- Protected prefs, one `int`: write 17.9 / 18.4 µs, read 20.0 / 21.1 µs. Kept in one file in memory: write 0.053 / 0.19 µs with 32 / about 48 B of garbage, read 0.024 / 0.081 µs without, save 1,000 entries 4.4 / 1.5 to 3.8 ms.
- Encrypted file of 1 MB: write 4.0 / 19.9 ms, read 3.2 / 21.5 ms; `File.ReadAllBytes` alone 0.35 / 0.68 ms.
- Frame of about 0.3 ms: 150 changed protected values or all wall checks within the scatter of 0.05 ms; all detectors except the one for injected code, a clock check every 3 s and one prefs write per frame about 0.03 ms and 33 / 48 B of garbage.
- Hash of all game files: 0.34 / 0.38 s with one thread, 0.18 / 0.33 s with four; longest frame meanwhile 51 / 6 ms.

## Start with Easy Anti-Cheat

Rule: [Easy Anti-Cheat in a Unity build](../knowledge/coding/cheat-detection.md#easy-anti-cheat-in-a-unity-build). EOS plugin 6.3.2, with graphics (GTX 1080 Ti), 4,000 moving transforms in a nearly empty scene, service already installed, no protected session. The same signed player started directly and through the launcher, median of 5 pairs.

- From the click to the first frame: 3.7 s and 13.0 s / 2.8 s and 11.7 s. One of the 5 CoreCLR starts took 23.4 s, cause unknown.
- Frame time: 0.363 and 0.475 ms / 0.327 and 0.433 ms. Whether the difference grows with the scene was not tested.
- Garbage: the same with and without it.
