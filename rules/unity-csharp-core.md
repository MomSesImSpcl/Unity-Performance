---
paths: ["**/*.cs"]
---

# Unity C# core write rules

Short form of the write-time rules; full wording in the unity-perf plugin's `knowledge/coding/`. Project conventions take precedence over [DEFAULT]; a [HARD RULE] violation fails review.

Hot path = every frame or high frequency: Update/LateUpdate/FixedUpdate, coroutine loops, combat, UI refresh, network send/receive, spawn peaks, any path every interaction goes through.

- [HARD RULE] Hot-path code states its complexity, the upper bound of N and its allocation profile (0 B/frame, or what allocates and when).
- [HARD RULE] Think complexity × call frequency × max N. No hidden O(N) in loops (`List.Contains`/`Remove(item)`/`IndexOf`; small N: a scan can beat hashing, limits in [lookups](../knowledge/coding/lookups.md)); hoist invariants (fields, statics, lengths, `ref`/pointer reads), accumulators; across frames, dirty list if few change.
- [HARD RULE] Hot path: while writing, apply every fitting layer of the [optimization ladder](../knowledge/coding/optimization-ladder.md), L0 to L4 (algorithm, allocation, data layout, compiler, Burst/SIMD); L5 unsafe only as its topic allows. Suggest helpful packages or plugins with why; add only on a yes. No profiling, benchmarks or reviews unless asked.
- [DEFAULT] On hot paths these rules win over "write less code"; elsewhere prefer the shortest clear code that keeps them.
- [DEFAULT] Job result not needed this frame: `Complete()` it in a later frame (readers get data one step old); needed this frame: schedule early, complete late. `Complete()` right after `Schedule()` blocks the main thread for the whole job.
- [HARD RULE] 0 B/frame on hot paths: no string concatenation, interpolation or `string.Format`; no LINQ; no `params` arguments; no per-frame iterator allocations (`foreach` over `Transform`; start coroutines rarely, cache yield instructions); no capturing lambdas; at C# 9 no method-group conversions; no boxing (struct as interface or `object`, `foreach` over interface-typed collections). Pre-size collections; temporary memory via `stackalloc` + `Span<T>` (≤512 B, not in loops; zeroed on each call unless `[SkipLocalsInit]`) or pools returned in `finally`/`using` once nothing else holds the buffer.
- [HARD RULE] Cache `GetComponent`/`Camera.main` (refresh on scene loads or camera swaps); no `Find*`/`SendMessage` on hot paths; 3D NonAlloc physics, `CompareTag`, `StringToHash`/`PropertyToID` in `static readonly int`, `MaterialPropertyBlock` in Built-in RP or for explicit instancing (URP/HDRP: Material Variants; an MPB breaks the SRP Batcher and GPU Resident Drawer). `ObjectPool<T>`: warm-up = realistic peak, `maxSize` = idle cap; no `Instantiate`/`Destroy` churn.
- [DEFAULT] Before writing a new system, check the [package catalog](../knowledge/packages/INDEX.md) and the project's `.unity-perf/package-overrides.md`; the project's choice wins.
- [HARD RULE] Every subscription unsubscribed; every borrowed or started thing returned or stopped on completion, abort, repeat trigger and host destruction; unregister in `OnDestroy`. Callbacks that can outlive their host check liveness first; no `?.`/`??`/`is null`/`is not null` on `UnityEngine.Object`. With domain reload off (may be on or off: check it), reset the statics that hold session state ([static reset](../knowledge/csharp-rules/static-reset-no-domain-reload.md)).
- [HARD RULE] Reuse before writing: search project code, packages, engine/BCL (`find_helper` or grep); logic used twice or clearly general becomes a shared helper/extension ([reuse](../knowledge/coding/reuse.md)).
- [HARD RULE] No silent errors; one-directional dependencies; named constants; no globally writable singletons or public mutable fields; names carry units (`TimeoutMs`), booleans read as positive questions.
- [HARD RULE] XML docs on every type and member (`[Tooltip]` on serialized fields), `<see cref>` for every reference; end every line but the last with `<br/>` (IDE hovers merge plain line breaks), side notes in `<i>`, warnings in `<b>`; re-check affected docs after every change. Full rules: [XML docs](../knowledge/coding/xml-docs.md).
- [DEFAULT] `in` for structs over 16 B in non-inlined calls (sizes per platform and backend: [data layout](../knowledge/coding/data-layout.md)), `readonly struct`; `TryXxx` instead of `throw` on hot paths; functions ≤50 lines, ≤4 parameters, ≤3 nesting levels.
