## 3. Update architecture

When thousands of MonoBehaviours each have their own Update, the engine→managed per-object call overhead adds up regardless of the function body: about 95-200 ns per behaviour per frame in Mono and IL2CPP release players on Windows x64 (0.1-0.2 ms per 1,000 behaviours), 20-80 times a manager loop's 2-7 ns per object. Several milliseconds take roughly 15,000-30,000 behaviours on that desktop; mobile was not measured. Move objects that scale (units, bullets, buffs) to the **manager pattern**:

```csharp
// One UnitSystem.Update() that for-loops over List<Unit> calling unit.Tick(dt)
// Gains: a single cross-boundary call; can be spread across frames (1/N per frame);
// can be rate-reduced by distance; and can later be ported to a Job
```

Companion measures: stop updating invisible objects (`OnBecameInvisible`, or manage visibility yourself); time-slice low-priority logic; set `Application.targetFrameRate` explicitly (mobile defaults to 30).
