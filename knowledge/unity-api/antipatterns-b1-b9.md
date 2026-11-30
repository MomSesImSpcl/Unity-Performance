# Baseline anti-patterns, group B

## Group B: API usage and allocation anti-patterns

| # | Anti-pattern | Problem | Fix |
|---|--------|------|------|
| 1 | `GetComponent` / `Camera.main` (older versions) / `FindObjectOfType` inside Update; also looking up children by a **concatenated string name** on hot paths (`Transform.Find($"card_{i}")`, `GetAnchor($"...")`-style wrappers — interpolation allocation plus a name-by-name linear comparison) | Per-frame or per-event lookup cost | Cache the reference in Awake/Start; lookup APIs are only permitted during initialization; replace name lookups with **direct indexing into a serialized array by (enum, index)** — zero allocation, zero comparison |
| 2 | LINQ on hot paths, or `foreach` over an interface-typed collection | Hidden GC allocation | for loops over a List/array; LINQ only off hot paths |
| 3 | String concatenation / `$""` interpolation on hot paths | Per-frame string allocation | Cache invariant text; reuse a StringBuilder; format numbers with allocation-free APIs |
| 4 | Lambdas capturing outer variables / `new`ing a delegate every frame | Closure class allocation | Cache the delegate; use static lambdas; avoid subscribing/unsubscribing on hot paths |
| 5 | Value type boxing (object parameters, non-generic containers, concatenating an int into a string) | Boxing allocation | Generic APIs; supply a comparer for enum dictionary keys (on older runtimes) |
| 6 | `Instantiate` / `Destroy` of high-frequency objects (bullets, floating text, effects) | Allocation + GC + Awake cost | `UnityEngine.Pool.ObjectPool<T>` |
| 7 | Overloads of `Physics.Raycast` and friends that return arrays | Allocates an array each call | NonAlloc overloads / a pre-allocated buffer / batched RaycastCommand |
| 8 | Reading `renderer.material` | Silently instantiates a material copy (leak + broken batching) | `sharedMaterial` or `MaterialPropertyBlock` |
| 9 | Setting Animator/Shader parameters by string | Hashes the string every call | Cache ints with `Animator.StringToHash` / `Shader.PropertyToID` |
