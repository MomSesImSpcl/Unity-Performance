# Baseline anti-patterns, group B (continued)

| # | Anti-pattern | Problem | Fix |
|---|--------|------|------|
| 10 | `tag == "xxx"` / accessing `.tag` | String allocation + comparison | `CompareTag("xxx")` |
| 11 | `Vector3.Distance` used only for comparison | A wasted square root | Compare `sqrMagnitude` against a squared value |
| 12 | Hundreds or thousands of MonoBehaviours each with an empty or tiny Update | Per-object engine↔managed call overhead | Drive them from one manager; remove Update when it isn't needed |
| 13 | `new WaitForSeconds` inside a coroutine loop | Allocates every iteration | Cache the yield object; or switch to Awaitable/UniTask |
| 14 | `SetActive` toggling an entire UI tree every frame | Triggers rebuild + Awake | See [Canvas splitting](../ui/canvas-splitting.md) (Canvas toggling / CanvasGroup) |
| 15 | `Resources.Load` synchronously loading a large asset / synchronously Instantiating a large batch at once | Main thread freeze / BigJank | Addressables async + preloading; for bulk instantiation use `InstantiateAsync` with per-frame integration (2022.3.20+) |
| 16 | Interpolation / `string.Join` / LINQ projection inside a log call's arguments | **Arguments are eagerly evaluated before the call** — with the log switch off, the allocation and computation happen anyway | Put `[Conditional("MACRO")]` on the log method (the whole call, argument evaluation included, is stripped at compile time); if that's impossible, wrap the call site in `#if`; never do collection projection inside log arguments |
| 17 | Reflection into private members as a fallback (`GetField(NonPublic)`) / reflection on hot paths | Slow + silently breaks when a field is renamed + AOT stripping risk | Have the data layer expose an explicit initialization/access interface (put the contract in the open); where dynamism is genuinely needed, cache a delegate at startup or use a source generator |
