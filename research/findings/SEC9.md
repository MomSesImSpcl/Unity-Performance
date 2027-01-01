# SEC9: Own measurement: checked reader, request limit, random numbers, hit tests

- Retrieved: 2026-12-25; own benchmark, no outside source
- Setup: Unity 6000.7.1f1, Windows 10 x64 players started with `-batchmode -nographics`, i7-5930K, CoreCLR (release build) and IL2CPP Master. Per case 800 ms warm-up, then 9 samples of at least 40 ms; 6 starts per player, the first discarded, median of the 5 run medians. A start counted only with CPU load below 30 % directly before and after it.
- Status: done; Mono, Burst, ARM and other platforms not measured

A first series was thrown away: without the warm-up the CoreCLR samples of the readers fell into the change of JIT tiers, and the IL2CPP series ran while other programs used the processor.

## Findings

### SEC9-F01: The reader that remembers its first error costs as much as one length check per record
- Claim: ns per entity of 24 bytes with six range-checked fields, 64 per message, median (range of the run medians): page reader CoreCLR 4.9 (4.3 to 5.9), IL2CPP 5.6 (5.5 to 6.0); one slice per entity with fixed offsets 5.4 (5.0 to 6.0) and 5.6 (5.5 to 5.9); the same without range checks 2.3 (2.1 to 2.9) and 2.3 (2.2 to 2.3). No allocation.
- Use: no second, less safe reader is needed. The earlier tip "one check per block, then the fields" was removed from the page for these two backends.
- Evidence: E5

### SEC9-F02: Testing a shot by arithmetic is far cheaper than moving colliders back
- Claim: 64 players, one upright capsule each. One shot 0.63 and 0.64 us against 121 and 111 us (CoreCLR, IL2CPP); 16 shots at the same earlier moment 11.3 and 14.3 us against 135 and 133 us. Moving back and forth is nearly the whole cost, the single ray only about 1 us. Both ways named the same player for 16 of 16 shots.
- Conditions: no level geometry and no hitboxes per limb in the scene; arithmetic without Burst; `Physics.SyncTransforms` twice per rewind.
- Evidence: E5

### SEC9-F03: Costs of the other checks on the pages
- Claim, ns per call, CoreCLR and IL2CPP: `RateLimit.Allow` 3.4 and 3.5; range test of an enum 2.3 and 2.4; `Enum.IsDefined(typeof(T), int)` 15 and 367, both with garbage collections; `RandomNumberGenerator.GetInt32(52)` 105 and 112; `UnityEngine.Random.Range(0, 52)` 13 and 6.3.
- Evidence: E5. The console value of SEC5-F03 (376 ns on CoreCLR) came from a single short run and is replaced by this one for players.

### SEC9-F04: The request guard costs 1 to 4 ns more than the limit alone
- Retrieved: 2027-01-01, own measurement with [`templates/RequestGuard.cs`](../../templates/RequestGuard.cs)
- Claim, ns per call, CoreCLR and IL2CPP: new number 6.3 to 7.1 and 9.7 to 9.9; repeated number 6.7 to 7.4 and 10.0 to 10.1; the limit alone in the same loop 5.0 to 5.3 and 6.3 to 6.4. No allocation, 32 bytes per player and kind of request.
- Claim: 400,000 hostile numbers per player build (repeated, late, far ahead) got the same verdict as from a full memory of all numbers. Of 100,000 requests in 10 seconds with a limit of 2 per second and a burst of 5, 24 came through.
- Conditions: Unity 6000.7.1f1, Windows x64 release players, IL2CPP Release, 800 guards in an array, median of 20 rounds, two starts per player. Not tested: a real network library, other platforms.
- Evidence: E5
