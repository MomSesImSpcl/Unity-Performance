# Numbers: Unity API calls

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Mono and IL2CPP release players, Windows x64.

## Transform writes

`SetPositionAndRotation` against separate writes to `position` and `rotation`: [rule](../knowledge/coding/unity-api-calls.md#transforms).

- It saves tens of nanoseconds per write: the combined call costs one single write plus 3-17 ns, two separate writes one single write plus 13-45 ns on a leaf and 47-105 ns on a transform with 20 children (Mono and IL2CPP release players, Windows x64), so it matters at hundreds of writes per frame.

## GC cost of GameObjects

- Hierarchy shape does not change GC cost: a collection pays per live managed wrapper (about 5-12 ns per GameObject-plus-Transform pair) and MonoBehaviour (12-20 ns each), measured in Mono and IL2CPP release players on Windows x64.
