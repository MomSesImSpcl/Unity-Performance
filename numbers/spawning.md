# Numbers: pools, Instantiate, AddComponent

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Windows x64 release players, i7-5930K where stated.

## Object pool

Rule: [example](../knowledge/coding/spawning.md#example-a-pool-with-unityenginepool).

- **The pick, measured** (6000.7.1f1 IL2CPP Master, i7-5930K): `ObjectPool<T>` and a hand `Stack<T>` tie at 19-40 ns per get and release.
- For GameObjects `SetActive` over the hierarchy decides (0.65 µs with 1 child, 1.1 µs with 10, 5.4 µs with 100), so keep pooled hierarchies small instead of tuning the pool.

## Instantiate

Rule: [`Instantiate` without a pool](../knowledge/coding/spawning.md#instantiate-without-a-pool).

- Parent and pose passed to `Instantiate`, against `SetParent` and position writes afterwards: It saves about 2-7 µs per object (roughly 10-30%) in Mono and IL2CPP release players on Windows x64, so it matters at hundreds of spawns per frame; one probe version showed the opposite, so treat the gain as likely, not certain.
- **No `AddComponent` in per-frame spawning**: Unity checks for duplicate and required components on every call; `new GameObject` plus three `AddComponent` calls cost about 1.2x `Instantiate` of a template with the same components (2-4 µs more per object in Mono and IL2CPP release players, Windows x64; mobile not measured).
