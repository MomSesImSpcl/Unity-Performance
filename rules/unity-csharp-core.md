---
paths: ["**/*.cs"]
---

# Unity C# core write rules

Short form of the write-time rules; full wording in the unity-perf plugin's `knowledge/csharp-rules/`. Project conventions take precedence over [DEFAULT]; a [HARD RULE] violation fails review.

Hot path = every frame or high frequency: Update/LateUpdate/FixedUpdate, coroutine loops, combat, UI refresh, network send/receive, spawn peaks, any path every interaction goes through.

- [HARD RULE] Hot-path code states its complexity, the upper bound of N and its allocation profile (0 B/frame, or what allocates and when).
- [HARD RULE] Think complexity × call frequency × max N. No hidden O(N) in loops (`List.Contains`/`Remove(item)`/`IndexOf`); hoist invariants; cache plus dirty flag across frames.
- [HARD RULE] Hot path: while writing, apply every fitting layer of the optimization ladder, L0 to L4 (algorithm, allocation, data layout, compiler, Burst/SIMD); L5 unsafe only as its topic allows. Suggest (never add) packages or plugins that would help, with why. No profiling, benchmarks or reviews unless asked.
- [HARD RULE] 0 B/frame on hot paths: no string concatenation, interpolation or `string.Format`; no LINQ; no per-frame iterator allocations (start coroutines rarely, cache yield instructions); no capturing lambdas or method-group-to-delegate conversions; no boxing (struct as interface or `object`, `params object[]`, `foreach` over interface-typed collections or `Transform`). Pre-size collections; temporary memory via `stackalloc` + `Span<T>` (≤512 B) or pools returned in `finally`/`using`; cache `WaitForSeconds`.
- [HARD RULE] Cache `GetComponent`/`Camera.main`; no `Find*`/`SendMessage` on hot paths; NonAlloc physics, `CompareTag`, `StringToHash`/`PropertyToID` in `static readonly int`, `MaterialPropertyBlock` in Built-in RP or for explicit instancing (URP/HDRP: Material Variants; an MPB breaks the SRP Batcher and GPU Resident Drawer). `ObjectPool<T>`: warm-up = realistic peak, `maxSize` = hard cap; no `Instantiate`/`Destroy` churn.
- [DEFAULT] Before writing a new system, check the [package catalog](../knowledge/packages/INDEX.md) and the project's `.unity-perf/package-overrides.md`; the project's choice wins.
- [HARD RULE] Every subscription unsubscribed; every borrowed or started thing returned or stopped on completion, abort, repeat trigger and host destruction; unregister in `OnDestroy`. Callbacks that can outlive their host check liveness first; no `?.`/`??` on `UnityEngine.Object`. With domain reload off (the Play default in Unity 6.6; version-dependent), reset the statics that hold session state ([static reset](../knowledge/csharp-rules/static-reset-no-domain-reload.md)).
- [HARD RULE] Reuse before writing: search project code, packages, engine/BCL (`find_helper` or grep); logic used twice or clearly general becomes a shared helper/extension (opt-in promotion: design reuse topic).
- [HARD RULE] No silent errors; one-directional dependencies; named constants; no globally writable singletons or public mutable fields; names carry units (`TimeoutMs`), booleans read as positive questions.
- [HARD RULE] XML docs on every type and member (`[Tooltip]` on serialized fields), `<see cref>` for every reference; end each line with `<br/>` (IDE hovers merge plain line breaks), side notes in `<i>`, warnings in `<b>`; re-check affected docs after every change. Full rules: documentation and XML doc tags topics.
- [DEFAULT] `in` for structs over 16 B, `readonly struct`; `TryXxx` instead of `throw` on hot paths; functions ≤50 lines, ≤4 parameters, ≤3 nesting levels.
