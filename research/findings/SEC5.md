# SEC5: Time, rewards, random outcomes

- URL: per finding
- Retrieved: 2026-12-25
- License: documentation, described in own words
- Status: partial (Unity time APIs across suspend, predictability of the generators still to read)

## Findings

### SEC5-F01: Device time can be set by the player; the reward clock belongs to the server
- Claim: Unity's Cloud Code guide names time travel on the device and differing time zones as the reasons to take the time from the server, stores the end of a cooldown there and checks it there.
- Source: https://docs.unity.com/en-us/cloud-code/3.2/scripts/use-cases/server-time-anti-cheat. Evidence: E1

### SEC5-F02: Start and end of a level are two server calls that are compared
- Claim: Unity's example stores the start (level, items used) and checks at the end that the same level is finished and the score lies in the possible range.
- Source: https://docs.unity.com/en-us/cloud-code/3.2/cheat-prevention. Evidence: E1

### SEC5-F03: `RandomNumberGenerator.GetInt32` costs about 1.4 us on Mono and 0.4 us on CoreCLR
- Claim: 1,430 ns and 376 ns per call for a range of 52 (one run of 200,000 calls after warm-up, console program, Windows x64, i7-5930K); 4 KB through `GetBytes` 4.1 us and 2.2 us.
- Use: fast enough for shuffling and loot on a server, too slow per particle.
- Evidence: E4, not a player measurement; IL2CPP not run

### SEC5-F04: `System.Random` with a seed gives the same sequence on Mono and CoreCLR
- Claim: `new Random(42).Next()` is 1434747710 on both. Who knows or guesses the seed (time, match number) knows every later value.
- Evidence: E4 (same run); second sentence follows from the algorithm being fixed
