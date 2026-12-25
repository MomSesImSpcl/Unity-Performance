# Numbers: allocation checks

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Windows x64. Rules: [allocation checks](../knowledge/coding/allocation-checks.md).

## Canary in non-development players

- In non-development Windows x64 Mono and IL2CPP Master test players `Is.Not.AllocatingGCMemory()` passed an allocating canary in 3 of 3 runs each, and again under both the Checked variant (the Test Runner's default) and the Release variant, while Development Mono and IL2CPP test players and Editor Play mode failed it (Test Framework 1.8.0).

## Empty player

- **Empty-player baseline**: an empty-scene Development player allocated 0 B per frame over 1,100 frames with the Input System active (Mono and IL2CPP) and with an Entities default world of empty systems (Mono), no uGUI or UI Toolkit (6000.7.1f1, Windows x64, i7-5930K).
