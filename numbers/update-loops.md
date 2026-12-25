# Numbers: update loops, batch engine calls

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Windows x64 release players, Mono and IL2CPP; mobile not measured.

## One Update per object

When thousands of MonoBehaviours each have their own Update, the engine→managed per-object call overhead adds up regardless of the function body: about 95-200 ns per behaviour per frame in Mono and IL2CPP release players on Windows x64 (0.1-0.2 ms per 1,000 behaviours), 20-80 times a manager loop's 2-7 ns per object.

## Transform span methods

In Windows x64 Mono and IL2CPP Master players (Release not timed) `TransformPoints` was 3.9-5.3x faster than per-point `TransformPoint` at 10 points and 8.6-46x from 100 points (more for a transform 8 levels deep), and 1.1-6.5x faster than a loop over a cached `localToWorldMatrix`: no size threshold, no allocation.

## SetGameObjectsActive

`GameObject.SetGameObjectsActive` (`ReadOnlySpan<EntityId>` or `NativeArray<EntityId>`) is not a speed-up: 2-6% faster than a `SetActive` loop on Mono and not faster on IL2CPP Master at 10 to 10,000 objects, because the per-object native activation dominates (280-300 ns per toggle on Mono, about 650 ns on IL2CPP, for empty objects).
