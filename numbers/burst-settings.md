# Numbers: Burst settings

Measurements behind the rules of [Burst build settings](../knowledge/coding/burst-build-settings.md), for doubts about a rule. You do not need them to apply it. Setup: Burst 2.0.0 (built into Unity 6.6), Windows x64, i7-5930K (AVX2 target).

## Safety checks in the Editor

- Timed on 4,096-`int` loops, checks on made an Editor `NativeArray` sum 6.8x and a store loop 20x slower, `NativeList` and `UnsafeList` loops unchanged; with checks off the Editor `NativeArray` sum still ran 1.5x slower than in Mono and IL2CPP Master release players.

## OptimizeFor

- `OptimizeFor`: Default, Balanced, Performance and FastCompilation gave identical x64 code on about 35 small methods and on a job of about 8,700 instructions (X64_SSE2 and AVX2), and FastCompilation compiled within 3% of Balanced, so leave it at Default unless the Inspector shows a difference.

## Native Debug Mode

- Native Debug Mode Compilation slowed Editor Burst jobs 3.0-3.7x on a float loop, a job with an explicit `OptimizeFor.Performance` included, and is a per-user preference shared by every project: turn it off after native debugging.
