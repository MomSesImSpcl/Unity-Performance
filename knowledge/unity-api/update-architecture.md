## 3. Update architecture

When thousands of MonoBehaviours each have their own Update, the engine→managed per-object call overhead alone eats several milliseconds (regardless of the function body). Move objects that scale (units, bullets, buffs) to the **manager pattern**:

```csharp
// One UnitSystem.Update() that for-loops over List<Unit> calling unit.Tick(dt)
// Gains: a single cross-boundary call; can be spread across frames (1/N per frame);
// can be rate-reduced by distance; and can later be ported to a Job
```

Companion measures: stop updating invisible objects (`OnBecameInvisible`, or manage visibility yourself); time-slice low-priority logic; set `Application.targetFrameRate` explicitly (mobile defaults to 30).
