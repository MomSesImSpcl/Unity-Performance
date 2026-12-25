# Numbers: checked messages, random numbers, request limits, hit tests of a server

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Unity 6000.7.1f1, Windows x64 players without graphics, i7-5930K, CoreCLR and IL2CPP Master, median of 5 runs, 0 B unless stated. Values are CoreCLR / IL2CPP. Mono was not measured.

## Reading a message with checks

Rule: [data from outside](../knowledge/coding/outside-data.md#making-such-code-faster).

- 64 entities of 24 bytes, six fields, each with its range check, ns per entity: the reader of the page 4.9 / 5.6; one length check per entity and the fields read at fixed offsets 5.4 / 5.6; the same without range checks 2.3 / 2.3.

## Range test, limit, random number

- `(uint)value < count` 2.3 / 2.4 ns; `Enum.IsDefined` 15 / 367 ns, with garbage.
- `RateLimit.Allow` 3.4 / 3.5 ns.
- `RandomNumberGenerator.GetInt32(52)` 105 / 112 ns; `UnityEngine.Random.Range(0, 52)` 13 / 6.3 ns.

## Testing a shot against earlier positions

Rule: [hits](../knowledge/coding/movement-hits.md#hits).

- 64 players, one upright capsule each, positions between two stored ticks, nothing else in the scene. One shot: arithmetic without Burst 0.63 / 0.64 µs; all colliders moved back, `Physics.SyncTransforms`, `Physics.Raycast`, moved forward again 121 / 111 µs. 16 shots at the same moment: 11 / 14 µs against 135 / 133 µs. Both ways found the same player in 16 of 16 shots.
