# Numbers: LINQ, boxing, struct parameters, large arrays, write barrier, async methods

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Windows x64 players; the CPU stands with the figures that name one.

## LINQ calls

Rule: [LINQ and `foreach`](../knowledge/coding/linq-foreach.md).

- Unity 6.6 ships the pre-.NET 5 System.Linq; measured in Windows x64 Mono and IL2CPP Master players (Release not timed) on sources held as `IEnumerable<int>`: `Count()`, `First()`, `Last()` and `ElementAt()` take the `ICollection<T>`/`IList<T>` path and allocated 0 B on a `List<int>` and an `int[]` (`Count()` also on a `HashSet<int>`); `Any()` allocated one enumerator per call on a non-empty collection (48 B on a `List<int>` or `HashSet<int>`, 32 B on Mono and 48 B on IL2CPP for an `int[]`, 126-174 ns per call; 0 B on an empty array), so replacing it with `Count`/`Length` is a real fix (Roslynator RCS1080, off by default); `Any(p)`, `First(p)` and `Count(p)` allocated one 32-48 B enumerator per call and `Where(p).Any()/First()/Count()` one 48-80 B iterator.

## Predicate methods of `List<T>`

Rule: [where a predicate stays](../knowledge/coding/linq-foreach.md#where-a-predicate-stays).

- In 6000.7.1f1 Windows x64 players (i7-5930K) `TrueForAll` and `Find` ran 3.6-11.5x faster than `All(p)` and `FirstOrDefault(p)`, which allocated a 33-41 B enumerator per call, and matched a hand loop on IL2CPP; on Mono they beat it, as the `List<T>` indexer checks version and bounds.

## Default struct equality

Rule: [structs as keys](../knowledge/coding/boxing.md#structs-as-keys-default-equality).

- Unity 6.6 x64 Mono and IL2CPP players (i7-5930K): 30-2,400 ns and 0-176 B per `Equals`/`GetHashCode` call, against 1-23 ns and 0 B with `IEquatable<T>`.
- The hash XORs all fields, so swapped or equal values collide: key sets collapsed to 32 or 79 distinct hashes and dictionary hits ran about 100-1,800x slower.
- On IL2CPP the hash is a per-type constant XOR the fields (libil2cpp `ValueType.cpp`), so an `(x, y)` key on a 256 x 256 grid has only 256 distinct hashes (an A* sample: 400-600x slower per node).

## Structs by `in`

Rule: [extension methods and helpers](../knowledge/coding/garbage.md#extension-methods-and-helpers-that-hot-code-calls).

- The gain depends on the backend, for a method that is not inlined: on Mono by value took 1.5x as long as `in` at 16 B, 2.1x at 32 B and 3.4x at 64 B (`long` fields; equal at 8 B, while 8-16 B `float` structs already took 2.4-2.7x); on IL2CPP Master and Release the two were within about one cycle up to 32 B, and by value, which copies the struct to a stack slot and calls the same body, cost more only at 64 B with all fields read (1.38x Master, 1.13x Release); in a Burst 2.0.0 job (AVX2 target, the same code in Mono and IL2CPP Master players) by value matched `in` at 8 and 16 B and cost 1.16-1.22x at 32 B, 1.35-1.37x at 64 B and 1.23-1.27x for a `float4x4`, because from 32 B the caller copies the struct to the stack before every call. Windows x64 players (Unity 6.6, i7-5930K); an inlined callee not measured.

## Large arrays

Rule: [large arrays](../knowledge/coding/gc-strategy.md#large-arrays).

- **Large arrays**: no element count changes how the GC treats an array: arrays of pointer-free elements (primitives, structs without references) are never scanned at any length, arrays of references are scanned word by word at every length (unused capacity included), and arrays of structs that hold references are marked per element (a full collection over 1M structs: 0.2-0.3 ms without a reference field, about 7.5 ms with one `object` field, Mono and IL2CPP players).

## Finalizers

Rule: [finalizers and weak references](../knowledge/coding/gc-strategy.md#finalizers-and-weak-references).

- x64 Mono and IL2CPP Release. An empty finalizer made an allocation 8-17x dearer (3x with `GC.SuppressFinalize` in the constructor); 100,000 live finalizable objects made each full collection 3x slower, `WeakReference`s 6-14x.

## Write barrier

Rule: [what Incremental GC costs](../knowledge/coding/gc-strategy.md#what-incremental-gc-costs-your-code).

- "It" is Incremental GC. It is not free: every reference store into the heap runs a write barrier, about 14 ns per store on Mono players and 9.5-10 ns on IL2CPP x64 (compiled into IL2CPP builds only with Incremental GC on), so 100,000 stores per frame cost about 1 ms (IL2CPP) to 1.5 ms (Mono) on an i7-5930K; the Manual's "~1 ms" names no device or workload and is no ceiling.
- In Windows x64 Mono and IL2CPP Master players an array reference store cost about 13 ns (Mono) and 9 ns (IL2CPP) more with it on than off, literal `null` and struct-field stores included, while an `int` store cost the same; a class-field store took 14.6 ns (Mono) and 9.3-9.5 ns (IL2CPP Master and Release) on, 0.5-0.7 ns off (i7-5930K).
- IL2CPP builds followed the setting each time, but the define `ENABLE_SCRIPTING_GC_WBARRIERS` stays 1 with it off: check `GarbageCollector.isIncremental`, not the define.

## Async methods that suspend

Rule: [coroutines and async](../knowledge/coding/garbage.md#coroutines-and-async).

- With `Task` the rule is: hot-path async must complete synchronously most of the time (a suspending `async Task` allocates on every call: awaited by an `async Task` on Unity's main thread, 480 B of objects, 495 heap bytes on Mono and 546 on IL2CPP Master in Windows x64 players, 303 and 354 when the result is dropped); otherwise switch to polling or callbacks.

## Copying positions to Transforms

Rule: [Unity APIs that allocate](../knowledge/coding/unity-api-allocations.md).

| API | Problem | Replacement |
|-----|------|------|
| Deep chained `transform` access | Each level's property call has cost | Cache the `Transform` reference on hot paths; for bulk position read/write use `Transform.GetPositionAndRotation` or the jobs TransformAccessArray. The job is not automatically faster: copying entity positions to flat root Transforms cost 29-30 ns per object from a main-thread loop on IL2CPP Master and 47-49 ns on Mono at 1,000 and 10,000 objects, against 41-43 ns at 10,000, 57-59 ns at 1,000 and 157-179 ns at 100 for a Burst `IJobParallelForTransform`: slower than the loop except on Mono at 10,000 (12% faster), so measure first (Windows x64 players, 6000.6.11f1, Entities 6.6.0, Burst 2.0.0, i7-5930K; no renderers, position only) |
