# BT2: Probe: one reactive tree in nine forms, blackboard shapes

- URL: none (own probe, scratch project)
- Retrieved: 2026-12-25; Unity 6000.7.1f1, Burst 2.0.0, IL2CPP Master and CoreCLR
- License: own code
- Status: done

Setup: Windows 10 x64 non-development players, i7-5930K (6 cores, 12 threads), High performance plan. Tree: root selector, checked from the top on every tick, with 8 (or 32) branches of two number comparisons and one action, then an idle action. State per agent: 48 bytes (8 floats, active action, counters) in one array for every managed form and the plain Burst jobs. A tick decides, and counts a switch when the action changes; actions do no work, so the figures are the cost of deciding. Every form gave the same actions and the same number of switches (checksum per row, same on both backends).

- mixed: random values; between two passes 10 % of the agents get new ones, so walks end at different branches.
- full: every branch passes its first condition and fails its second, so each tick runs all conditions and all agents take the same way.

100 passes per run, median; first run dropped, median of 5 runs; ns per agent and tick; warm-up 1 s per row on CoreCLR.

Noise: other programs used 13-90 % of the processor. The runs of one row spread (highest minus lowest, divided by the median) by up to 187 % on IL2CPP and 226 % on CoreCLR, mostly upwards; the lowest run is given where it is more than 15 % below the median and matters. Parallel rows suffer most.

## Findings

### BT2-F01: Hand-written decisions cost half or less of any data-driven form on the main thread; a tree of objects per agent costs 2 to 4 times one shared tree at 10,000 agents, plus 1.3 to 6.5 KB each
- Topics: memory-layout, dod, unity-compat
- Claim: 10,000 agents, 0 B per tick in all rows:

| Form | mixed, 8 branches: IL2CPP | CoreCLR | full, 8: IL2CPP | CoreCLR | mixed, 32: IL2CPP | CoreCLR | full, 32: IL2CPP | CoreCLR |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| node objects per agent | 133 | 179 (lowest 95) | 147 | 129 (90) | 457 | 384 | 689 | 608 |
| node objects, one tree shared | 63.8 | 48.8 | 65.2 | 40.4 | 111 | 124 (84) | 218 | 160 |
| recursive walk over a node array | 66.8 | 78.1 | 81.8 | 86.8 | 132 | 197 (146) | 319 | 339 |
| jump table | 57.7 | 37.4 | 95.3 | 36.8 | 141 | 69.6 | 456 | 161 |
| hand-written `if` chain | 20.4 | 19.3 | 6.2 | 7.5 | 29.3 | 27.4 | 19.5 | 20.9 |

- By count (mixed, 8 branches; IL2CPP / CoreCLR), 100, 1,000, 10,000, 100,000 agents: objects per agent 57 / 51, 83 / 109 (77), 133 / 179 (95), 155 / 169; shared objects 47 / 28, 63 / 47, 64 / 49, 66 / 50; hand-written 6.8 / 5.5, 19 / 18, 20 / 19, 21 / 20.
- Creating the objects per agent: 34 nodes 2.4 us and 1.7 KB on IL2CPP, 3.3-4.7 us and 1.3 KB on CoreCLR; 130 nodes 10 us and 6.5 KB, 11-12 us and 4.9 KB.
- Mechanism: per-agent trees leave the cache as the count grows, a shared tree stays in it.
- The jump table against shared objects depends on the backend: 1.0-1.8 times faster on CoreCLR, between 1.1 times faster and 2.1 times slower on IL2CPP. Likely cause, not isolated: the C++ compiler and Burst turn the choice of the next index into a data dependency, so each step waits for the one before, while CoreCLR's branch can be predicted. The recursive walk is never faster than shared objects.
- Conditions: conditions are plain comparisons. With real work in conditions and actions all differences shrink.
- Applies to: IL2CPP, CoreCLR, Windows x64
- Evidence: E5
- Overlaps: V51A-F05 (libraries)

### BT2-F02: Burst alone does not speed up a hand-written decision; worker threads do from several thousand agents, and a form that computes all branches four agents at a time is 1.4 to 3.3 times faster when agents differ
- Topics: burst-jobs, simd
- Claim: mixed, 8 branches, IL2CPP player (CoreCLR within noise the same, Burst code is identical):

| Agents | jump table `Run` | parallel | hand-written `Run` | parallel | four at a time `Run` | parallel | hand-written C#, no job |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 240 | 3,291 | 198 | 3,213 | - | - | 7.7 |
| 100 | 41.6 | 85.8 | 7.0 | 46.9 | 7.2 | 45.0 | 6.8 |
| 1,000 | 56.5 | 39.1 | 17.2 | 26.3 | 6.0 | 10.3 | 18.9 |
| 10,000 | 57.4 | 9.8 | 18.6 | 5.4 | 5.8 | 4.4 | 20.4 |
| 100,000 | 57.7 | 6.9 | 19.0 | 2.8 | 5.8 | 1.6 | 21.1 |

- 32 branches, 10,000 agents: mixed hand-written 28.6, four at a time 20.3, parallel 8.1 and 8.7; full 21.0, 20.2, 7.1 and 6.6. 8 branches, full: 5.1, 5.8, 1.7 and 4.4.
- The parallel job (batch 256, completed at once) loses where the whole single-threaded pass takes up to about 20 us, wins 1.3 to 3 times at about 55 us and 2.3 to 9 times from about 190 us.
- Mechanism: the hand-written chain ends early at a different line per agent: mispredicted branches, which Burst has too. In "full" all agents take the same way, nothing is mispredicted, and the gain of the four-at-a-time form is gone.
- Conditions: the four-at-a-time form keeps one array per value; copying from the 48-byte structs is not included.
- Applies to: Windows x64, AVX2, 11 workers
- Evidence: E5

### BT2-F03: Deciding again only for the 10 % of agents whose inputs changed cuts a pass to about a seventh
- Topics: dod
- Claim: shared objects, mixed, 10,000 agents: 9.4 instead of 63.8 ns per agent on IL2CPP, 7.4 instead of 48.8 on CoreCLR; 32 branches 14.3 instead of 111 and 11.1 instead of 124.
- Conditions: a ready list of the changed agents; the pass still touches every agent once to apply its action. Setting the marks is not included.
- Evidence: E5

### BT2-F04: A blackboard of `Dictionary<string, object>` costs 35 to 90 times a struct of fields, and 24 B per number written
- Topics: allocation-gc, algorithms-collections
- Claim: one agent tick with 8 reads and 2 writes, ns and bytes:

| Blackboard | IL2CPP | CoreCLR |
| --- | --- | --- |
| `Dictionary<string, object>` | 317, about 48 B | 142, 48 B |
| `Dictionary<string, float>` | 211 | 106 |
| `Dictionary<int, object>` | 262, about 48 B | 81 |
| `float[]` per agent | 9.1 | 7.9 |
| struct fields | 3.5 | 4.0 |

- `Dictionary<int, object>` on CoreCLR: 48 B as well. Bytes on IL2CPP are heap growth (57-61 B), the two boxes are the same.
- Conditions: constant keys, so the string's hash is computed anew on every access; 8 entries.
- Evidence: E5

## Excluded

- Unity Behavior and other libraries: V51A-F05.
- Entities: not run; proposal in `research/systems-integration.md`.
