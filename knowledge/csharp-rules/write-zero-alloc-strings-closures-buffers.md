## Zero allocation on hot paths [HARD RULE: 0 B/frame]

- **Strings:** never concatenate, interpolate or `string.Format` per frame. Update text only when the value changes; use TMP `SetText("Gold: {0}", gold)`, a cached number-string table, or ZString. Compare with `StringComparison.Ordinal`. Convert hot string keys to int IDs at startup.
- **LINQ and `yield`:** banned on hot paths. Use `for` loops and reused lists.
- **Closures and delegates:** lambdas that capture allocate every call, and so does converting a method group to a delegate. Cache delegates in fields; use `static` lambdas with explicit state. `event +=`/`-=` reallocates the invocation list, so keep subscriptions off hot paths, or use interface callbacks over a preallocated list.
- **Temporary memory** ([three-tier buffers](../zero-gc/three-tier-buffers.md)): `stackalloc` + `Span<T>` for ≤512 B in the current frame; `ArrayPool<T>.Shared`, `ListPool<T>` and the other `UnityEngine.Pool` collection pools for larger or multi-frame buffers (always return them in `finally`/`using`); pre-allocated resident buffers for large, long-lived data.
