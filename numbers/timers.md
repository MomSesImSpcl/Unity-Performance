# Numbers: coroutines and own runners

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. 6000.7.1f1, Windows x64 release players (IL2CPP Master / CoreCLR), i7-5930K; frame time above an empty scene, median of 5 rounds in random order. Differences below about 0.05 ms are noise.

Rule: [thousands of coroutines that take a step every frame](../knowledge/coding/timers-events.md#thousands-of-coroutines-that-take-a-step-every-frame-own-sequence-runner).

| 10,000 running | per frame |
| --- | --- |
| coroutines that wait 0.5 s (`WaitForSeconds`, shared) | 0.014 / 0.0057 ms |
| `Sequences`, each waits 0.5 s | 0.0044 / 0.019 ms |
| struct timers in an array | 0.0037 / 0.0033 ms |
| coroutines with `yield return null` | 4.0 / 5.1 ms |
| `Sequences`, a step every frame | 0.065 / 0.032 ms |

Start of one with two steps: coroutine 0.71 / 4.1 µs and 441 B, sequence 0.057 / 0.025 µs and 24 B (the iterator object in both; bytes counted on CoreCLR).
