# Numbers: networking

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. All tables but those of the last section are calculated by a simulation without an engine and without a network, with fixed random seeds: they show errors and counts, not milliseconds.

## Input queue after a stall

Rule: [clock that follows the server's input buffer](../knowledge/networking/latency-prediction.md). 30 ticks per second, the client stalls for 0.5 s after 5 s and then sends the missed inputs at once. Inputs that wait on the server:

| Time in s | 4 | 7 | 12 | 25 |
| --- | --- | --- | --- | --- |
| client keeps its speed | 0 | 15 | 15 | 15 |
| client runs at 0.9 to 1.1x by the queue | 2 | 12 | 2 | 2 |

15 waiting inputs are 0.5 s of extra delay that never goes away by itself.

## Changes over a lossy channel

Rule: [changes over an unreliable channel](../knowledge/networking/tick-bandwidth-interest.md#changes-over-an-unreliable-channel). 200 values, 5 % of them change per tick, 300 ticks at 30 per second, then 300 ticks without a change; round trip 6 ticks; mean of 20 seeds. Share of wrong values on the receiver while values change / 10 s after the last change, and values sent per tick:

| Compare against | 2 % loss | sent | 5 % loss | sent |
| --- | --- | --- | --- | --- |
| last sent | 1.8 % / 1.9 % | 5.0 | 4.7 % / 4.3 % | 5.0 |
| last sent, each value once per second in full | 1.0 % / 0.0 % | 11.5 | 2.5 % / 0.0 % | 11.5 |
| last acknowledged | 0.1 % / 0.0 % | 26.7 | 0.3 % / 0.0 % | 26.9 |

## Rounded positions and rotations

Rule: [fewer bits](../knowledge/networking/tick-bandwidth-interest.md#fewer-bits-compress-positions-and-rotations). 200,000 random rotations as "smallest three"; error in degrees, mean / largest:

| Bits | rounded | cut off |
| --- | --- | --- |
| 29 | 0.169 / 0.454 | 0.338 / 0.928 |
| 32 | 0.084 / 0.233 | 0.169 / 0.452 |
| 35 | 0.042 / 0.116 | 0.084 / 0.229 |
| 47 | 0.003 / 0.007 | 0.005 / 0.014 |

- Random bits instead of a real rotation: in 3.5 % of the cases the value under the root is negative, so an unchecked receiver gets `NaN`.
- Positions in steps of 1 cm: rounded at most 5 mm off, cut off up to 10 mm and always toward zero.

## Appearing and disappearing at the border

Rule: [interest management](../knowledge/networking/tick-bandwidth-interest.md). 200 units walk at random with 4 m/s around the edge of a 100 m circle, 10 minutes. Appear and disappear events per minute by the margin between showing and hiding:

| Checked every | 0 m | 5 m | 10 m | 20 m |
| --- | --- | --- | --- | --- |
| 0.1 s | 139 | 114 | 100 | 81 |
| 0.5 s | 135 | 113 | 99 | 80 |

## Replay with Rigidbody physics

Rule: [replaying with Rigidbody physics](../knowledge/networking/latency-prediction.md#replaying-with-rigidbody-physics). PhysX, Unity 6000.7.1f1, Windows x64 release players (IL2CPP Master / CoreCLR), i7-5930K. Ten ticks of 1/60 s for one box with forces from stored inputs; the other bodies are boxes that slide on a floor and never sleep. ms, median of 30 replays per run and of all runs:

| Other bodies | the whole scene | others kinematic meanwhile, velocities given back | the predicted body in its own physics scene |
| --- | --- | --- | --- |
| 0 | 0.63 / 0.74 | 0.57 / 0.72 | 0.55 / 0.72 |
| 100 | 2.7 | 1.2 / 1.5 | 0.58 / 0.70 |
| 1,000 | 8.6 / 8.5 | 4.1 / 4.3 | 0.61 / 0.69 |

Prediction against a server in the same process, 60 s at 60 ticks, states ten ticks late and rounded to 1 cm, a push of up to 5.7 m/s every 2.5 s that only the server knows:

| Correction | replays for 3,590 states | median error | largest error |
| --- | --- | --- | --- |
| none | 0 | 1,976 m | 6,312 m |
| every state | 3,590 | 0.5 cm | 85 cm |
| off by more than 5 cm | 28 | 0.8 cm | 85 cm |

The largest error is the push itself, before the client hears of it.
