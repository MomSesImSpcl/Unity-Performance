# Numbers: grid paths and crowds

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. 6000.7.1f1, Windows x64 release players (IL2CPP Master / CoreCLR), i7-5930K (6 cores, 11 workers), Burst with safety checks off as in every release player; median of 5 repetitions per run and of all runs.

## One path

Rule: [the search](../knowledge/coding/grid-paths.md#the-search). Start and goal at random places with a way between them, 200 pairs (50 from 512 cells per side on), 8 directions, no extra costs. "Every fifth": a wall on every fifth cell at random. "Rooms": rooms of 15 x 15 cells with doors two cells wide, one wall in seven closed. µs per path, one thread:

| Cells | every fifth, Burst | rooms, Burst | open ground, Burst | rooms, managed |
| --- | --- | --- | --- | --- |
| 128 x 128 | 37 | 58 | 3.7 / 3.8 | 74 / 115 |
| 256 x 256 | 151 / 152 | 225 / 226 | 8.4 | 289 / 433 |
| 512 x 512 | 637 / 636 | 828 / 822 | 18 | |
| 1,024 x 1,024 | 3,080 / 3,108 | 3,919 / 3,900 | 43 / 42 | |

Same ground as a NavMesh (256 x 256 m, agent radius 0.25 m, voxel 0.125 m), the same 200 pairs:

| Ground | `NavMesh.CalculatePath` | complete | `NavWorld` query in a Burst job, 65,535 nodes | bake |
| --- | --- | --- | --- | --- |
| rooms | 98 / 96 µs | 200 of 200 | 96 / 95 µs | 142 / 143 ms |
| every fifth | 894 / 886 µs | 129 of 200 | 1,377 / 1,384 µs | 171 / 176 ms |

## Flow field, impossible goal, edit

Rules: [flow field](../knowledge/coding/crowds.md#flow-field-one-search-for-all), [the map](../knowledge/coding/grid-paths.md#the-map). Map with rooms, ms, Burst, one thread:

| Cells | flow field | goal without a way | the same with the region test | `GridEdit`, one cell | `GridEdit`, whole map |
| --- | --- | --- | --- | --- | --- |
| 128 x 128 | 0.59 / 0.60 | 0.65 | under 0.001 | 0.10 / 0.094 | 0.29 / 0.30 |
| 256 x 256 | 2.5 | 2.7 / 2.6 | under 0.001 | 0.38 / 0.39 | 1.2 |
| 512 x 512 | 11 | 10 | under 0.001 | 1.7 / 1.6 | 4.9 / 4.8 |
| 1,024 x 1,024 | 59 | 50 | under 0.001 | 7.3 / 7.1 | 20 |

One field costs as much as 10 to 18 random paths on the maps with walls and 160 to 1,589 on open ground.

## Crowd with one goal

Rule: [stopping at a common goal](../knowledge/coding/crowds.md#stopping-at-a-common-goal). Map with rooms, 256 x 256 cells, units of 0.4 m radius at 4 m/s, 30 steps per second, 300 s.

| Units | one step | stopped walking | still pushed about at the end (over 0.2 m in 2 s) | in a wall |
| --- | --- | --- | --- | --- |
| 1,000 | 0.088 / 0.087 ms | 1,000 | 0 | 0 |
| 10,000 | 0.33 ms | 10,000 | 73 | 0 |

100 `NavMeshAgent`s (radius 0.4 m, 4 m/s, high quality avoidance, stopping distance 0) that start within 6 m of their one goal: after 25 s none had arrived, and all still walked.
