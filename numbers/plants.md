# Numbers: plants that bend and swing back

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. 6000.7.1f1, URP 17.7, Windows x64 release players (IL2CPP Master / CoreCLR), i7-5930K, GTX 1080 Ti, 1280 x 720.

## Field with 256 cells, actor array, one script per plant

Rule: [plants in a side view](../knowledge/shader-techniques/interaction-fields.md#plants-in-a-side-view-that-bend-away-from-a-character-and-swing-back). 28 m of ground, all on the screen, 4 characters that walk without a stop, median of 5 runs. Game time runs at 60 frames per second, so every form does the same physics work per frame. "Script" is a trigger, a spring and a turned Transform per plant, awake only while it swings.

| Plants | Empty scene | Field, 2 strips | Actor array, 2 strips (no swing) | Script per plant |
| --- | --- | --- | --- | --- |
| 100 | 0.48 / 0.47 ms | 0.55 / 0.54 ms | 0.51 / 0.52 ms | 0.63 / 0.68 ms |
| 1,000 | 0.49 / 0.47 ms | 0.61 / 0.54 ms | 0.56 / 0.53 ms | 1.5 / 2.1 ms |
| 5,000 | 0.35 / 0.30 ms | 0.42 / 0.40 ms | 0.42 / 0.38 ms | 12 / 15 ms |

One step of the field: 4.0 / 3.8 µs, asleep 0.38 / 0.79 µs, 0 B.

## Spring at different frame rates

Let go at 1, stiffness 120, damping 0.25, 3 s, steps of at most 1/60 s: at 10 to 60 fps at most 0.047 from the exact curve, at 240 fps 0.012; first swing to the other side 0.45 (exact 0.44). The held spring (400, damping 1) with the damping at the start of the step grows without end below 25 fps; with the damping at the end of the step it ends at 1.004 or less.
