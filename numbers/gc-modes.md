# Numbers: GC modes

Measurements behind the rules of [GC modes and the managed heap](../knowledge/coding/gc-modes.md), for doubts about a rule. You do not need them to apply it.

## Heap growth

- Mono and IL2CPP players. A burst of garbage never grew an empty heap; over 64 MB of live data it grew 16-32 MB with Incremental GC on and 48-64 MB with it off.

## Incremental against non-incremental

- "It" is Incremental GC. Over 300 frames allocating 12,000 small objects each on a 55 MB heap, Mono and IL2CPP players with it off collected 3 times instead of 9, but each collection paused the allocating frame, the worst by 31-43 ms (incremental worst 4.4-4.7 ms; CoreCLR's gen-0 worst 3.7 ms; 6000.7.1f1, Windows x64, i7-5930K).
