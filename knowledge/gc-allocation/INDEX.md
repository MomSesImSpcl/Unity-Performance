# GC allocation sources

Boxing, closures, LINQ, strings, Unity API allocations, pooling, coroutines, GC settings. Open only the topics that match the task.

- [Boxing](boxing.md): struct as interface/object, default struct equality, generic interface casts, foreach over interfaces
- [Closures and delegates](closures-delegates.md): capturing lambdas, cached static delegates, invoke cost per shape, IComparer, subscriptions
- [LINQ and iterators](linq-iterators.md): LINQ ban on hot paths, foreach over concrete types
- [Strings](strings.md): per-frame text, StringBuilder/ZString, TMP SetText, ordinal comparison
- [Hidden allocations in Unity APIs](unity-api-allocations.md): array-returning APIs, tag/name, string parameter hashing, Camera.main
- [Object lifecycle: pooling](pooling.md): ObjectPool, ListPool family, ArrayPool, warm-up and acceptance
- [Coroutines and async](coroutines-async.md): cached yield objects, Awaitable, UniTask
- [The GC strategy itself](gc-strategy.md): peak over mean, allocate large first, incremental GC, deliberate GC.Collect, GCMode
- [Full-set coverage: non-generic enumerators, method groups, string family](enumerator-boxing-coverage.md): Transform children, ArrayList/Hashtable enumerator boxing; checking every axis
- [Coroutine cost and lifetime](coroutine-cost-lifetime.md): fewer coroutines, stop rules, Awaitable
- [GC modes and heap](gc-modes-heap-behavior.md): incremental limits, GCMode, loading heap growth
- [Incremental GC costs](incremental-gc-costs.md): write barrier per reference store per backend, fallback to a full collection, unsliced finalizer walk
- [Allocation checklist](managed-allocation-checklist.md): arrays, params, big arrays, reflection cache
- [GCHandle and weak lookups](gchandle-weak-lookups.md): strong and weak handle cost per backend, WeakReference, ConditionalWeakTable
- [Extension methods on hot paths](extension-methods-hot-paths.md): no boxed struct receivers, `in` for large structs, inlining only when measured
