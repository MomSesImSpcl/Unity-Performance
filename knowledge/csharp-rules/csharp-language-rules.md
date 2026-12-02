# Language-specific hard rules (C#/Unity · Go · C++ · Java · Lua)

Beyond the four universal pillars, each language has its own rules where a violation reliably causes an incident. This file collects only the hard rules and hot-path disciplines; it is not a language tutorial.

## §1 C# / Unity

**Zero-GC clauses (the everyday-coding version; for systematic remediation switch to the csharp-zero-gc skill):**

1. **[HARD RULE] Hot paths (Update / combat / UI refresh / network send-receive) hit GC Alloc = 0 B within a frame.** Check the five allocation sources by default: string concatenation; LINQ; closure capture (require a static lambda or explicit state); temporary collections (use the three-tier buffer strategy: `stackalloc` ≤512 B → ArrayPool/ListPool → resident pre-allocation); boxing (a struct passed as an interface, an enum used as a dictionary key on legacy Mono, `params`).
2. **[HARD RULE] Struct parameter passing**: structs larger than 16 B are passed with `in`; hot-path calls on struct implementations go through a generic constraint (`where T : IEffect`), never an interface-typed parameter (which boxes).
3. **[HARD RULE] Unity API discipline**: cache `GetComponent` / `Camera.main` outside loops; use the NonAlloc physics family; compare tags with `CompareTag`; no `Find` / `SendMessage` on hot paths; cache and reuse coroutine `yield` objects, and prefer UniTask/Awaitable for new code.
4. **[DEFAULT] Properties do O(1) side-effect-free reads only**; anything with IO or computation is renamed to a method (`Load…` / `Calc…`).
5. **[DEFAULT] `readonly struct` with `readonly` fields is the default form**; mutable structs may not be used as dictionary values or returned from properties (copy-semantics traps).
6. **[DEFAULT] Exceptions are for exceptional cases only**: expected failures (not found, validation failed) return `bool TryXxx(out)` or a Result type. `try`/`catch` on a hot path is acceptable; `throw` is not.
7. **Event and delegate subscriptions must be paired with unsubscription** (symmetrically in OnEnable/OnDisable in Unity), otherwise you get leaks plus ghost callbacks. `async void` is permitted only in event handlers; everything else is `async UniTask/Task`.
