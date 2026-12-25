# Numbers: AI behavior

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Unity 6000.7.1f1, Burst 2.0.0, Windows x64 non-development players (IL2CPP Master, CoreCLR), i7-5930K (6 cores, 11 workers), median of 5 runs, ns per agent and decision, 0 B. Other programs were running; where the lowest run was more than 15 % below the median it stands in brackets.

## One reactive tree in nine forms

Rules: [which form](../knowledge/coding/ai-behavior.md#which-form-to-use), [state and blackboard](../knowledge/coding/behavior-trees.md#state-and-blackboard), [a tree as data](../knowledge/coding/behavior-trees.md#a-tree-as-data), [jobs](../knowledge/coding/ai-scheduling.md#jobs-and-burst).

Root selector, checked from the top on every tick, 8 or 32 branches of two number comparisons and one action, then an idle action; 48 bytes of state per agent. All forms gave the same decisions. "Mixed": agents end at different branches. "All alike": every agent runs all conditions and ends at the idle action.

10,000 agents on the main thread, IL2CPP / CoreCLR:

| Form | mixed, 8 branches | all alike, 8 | mixed, 32 | all alike, 32 |
| --- | --- | --- | --- | --- |
| node objects per agent | 133 / 179 (95) | 147 / 129 (90) | 457 / 384 | 689 / 608 |
| node objects, one tree for all agents | 64 / 49 | 65 / 40 | 111 / 124 (84) | 218 / 160 |
| recursive walk over an array of nodes | 67 / 78 | 82 / 87 | 132 / 197 (146) | 319 / 339 |
| jump table | 58 / 37 | 95 / 37 | 141 / 70 | 456 / 161 |
| written as code | 20 / 19 | 6.2 / 7.5 | 29 / 27 | 20 / 21 |

- Node objects per agent also cost 1.3 KB (CoreCLR) or 1.7 KB (IL2CPP) per agent for 34 nodes, 4.9 or 6.5 KB for 130 nodes, and 2 to 12 µs to create. With 100 agents they were 1.2 to 1.8 times slower than one shared tree, with 10,000 2 to 4 times.

Burst jobs, mixed, 8 branches (IL2CPP player; CoreCLR the same within noise):

| Agents | jump table, `Run` / parallel | written as code, `Run` / parallel | four agents at a time, `Run` / parallel | written as code, no job |
| --- | --- | --- | --- | --- |
| 100 | 42 / 86 | 7.0 / 47 | 7.2 / 45 | 6.8 |
| 1,000 | 57 / 39 | 17 / 26 | 6.0 / 10 | 19 |
| 10,000 | 57 / 9.8 | 19 / 5.4 | 5.8 / 4.4 | 20 |
| 100,000 | 58 / 6.9 | 19 / 2.8 | 5.8 / 1.6 | 21 |

- The parallel job, completed at once, lost where the whole pass takes about 20 µs or less on one thread and won from about 50 µs: 1,000 agents for the jump table, between 1,000 and 10,000 for the other two.
- Four at a time against code with early exits, on one thread from 1,000 agents: 3 times faster with 8 branches, 1.4 times with 32. As a parallel job 1.2 to 2.6 times with 8, none with 32. No gain when all agents take the same way. Copying from structs to the arrays is not included.

## Blackboard

Rule: [state and blackboard](../knowledge/coding/behavior-trees.md#state-and-blackboard). One agent tick with 8 reads and 2 writes, in ns:

| Blackboard | IL2CPP | CoreCLR | Garbage |
| --- | --- | --- | --- |
| `Dictionary<string, object>` | 317 | 142 | 48 B |
| `Dictionary<int, object>` | 262 | 81 | 48 B |
| `Dictionary<string, float>` | 211 | 106 | 0 |
| `float[]` per agent, by slot number | 9.1 | 7.9 | 0 |
| fields of a struct | 3.5 | 4.0 | 0 |

## Only agents whose inputs changed

Rule: [skip agents that have nothing to decide](../knowledge/coding/ai-scheduling.md#skip-agents-that-have-nothing-to-decide). 10,000 agents, shared node objects, 10 % with new values per tick: 9.4 instead of 64 ns per agent on IL2CPP, 7.4 instead of 49 on CoreCLR. The pass got a ready list of the changed agents and still visited every agent once to go on with its action; setting marks and testing them was not measured.

## Unity Behavior

Rule: [Unity Behavior](../knowledge/coding/unity-behavior.md). `com.unity.behavior` 1.0.17, 31 nodes whose leaves only count, 1,000 agents, IL2CPP / CoreCLR:

- The whole tree is evaluated: 11.3 / 7.7 µs per agent and tick; one leaf goes on running: 0.30 / 0.32 µs, with the `BehaviorGraphAgent` component 0.43 / 0.57 µs; 0 B. The same tree written as code: 0.03 and 0.003 µs.
- Creating one agent: 0.12 / 0.35 ms and 13.5 / 10.6 KB; with 127 nodes 0.42 / 0.77 ms and 48 / 30 KB.
