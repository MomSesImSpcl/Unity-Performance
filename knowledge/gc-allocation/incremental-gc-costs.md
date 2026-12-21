## Incremental GC costs

Part of [GC modes and heap](gc-modes-heap-behavior.md).

- **Incremental costs**: a write barrier runs on every reference store into the heap, allocation or not (also `null` stores and stores through `ref`, even into stack locals); code that writes only values pays nothing. Mono players' JIT emits it when the runtime starts in incremental mode; IL2CPP compiles it in only with Incremental GC on. In Windows x64 Mono and IL2CPP Master players an array reference store cost about 13 ns (Mono) and 9 ns (IL2CPP) more with it on than off, literal `null` and struct-field stores included, while an `int` store cost the same; a class-field store took 14.6 ns (Mono) and 9.3-9.5 ns (IL2CPP Master and Release) on, 0.5-0.7 ns off (i7-5930K). IL2CPP builds followed the setting each time, but the define `ENABLE_SCRIPTING_GC_WBARRIERS` stays 1 with it off: check `GarbageCollector.isIncremental`, not the define. Heavy reference churn can stop marking from finishing; the GC then falls back to a full non-incremental collection (a spike). So in some projects disabling incremental GC improves performance; measure with and without (per-frame figure: [The GC strategy itself](gc-strategy.md)).

Source: https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/incremental-garbage-collection
