# Numbers: Particle Systems

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. 6000.7.1f1, URP 17.7, Windows x64 release players (IL2CPP Master / CoreCLR), i7-5930K, GTX 1080 Ti, 1280 x 720; main thread per frame above the same scene without the effect, median of 5 rounds in random order.

## Many small hits

Rule: [one shared system per layer](../knowledge/vfx/particle-system-cost.md#hundreds-of-small-hits-bullet-impacts-one-shared-particle-system-per-layer). A hit is a flash (1 particle), sparks (12) and a puff (5), three systems, 0.12 to 0.6 s.

| Hits per second | pool, `SetActive` | pool, always active, `Play` | one shared system per layer, `Emit` |
| --- | --- | --- | --- |
| 100 | 0.31 / 0.34 ms | 0.32 / 0.36 ms | 0.14 / 0.13 ms |
| 600 | 1.9 / 2.2 ms | 2.0 / 2.2 ms | 0.18 / 0.17 ms |

The GPU does the same work in all three. No garbage in any of them.

## Is the effect over

300 effects with four systems each, asked every frame: `IsAlive(true)` 0.078 / 0.099 ms, `IsAlive(false)` 0.029 / 0.054 ms, comparing a stored end time 0.00080 ms.

## Damage numbers

Rule: [damage numbers](../knowledge/coding/damage-numbers.md). Numbers of up to five digits that rise for 0.8 s.

| Numbers alive | pooled TextMeshPro | particles | one new number: TextMeshPro, particle |
| --- | --- | --- | --- |
| 100 | 0.49 / 0.35 ms | 0.10 / 0.086 ms | 15 µs, 5.4 / 5.6 µs |
| 1,000 | 4.6 / 3.0 ms | 0.11 ms | 5 / 6.2 µs, 4 / 4.1 µs |

`SetText` with a number and `Emit` leave no garbage.
