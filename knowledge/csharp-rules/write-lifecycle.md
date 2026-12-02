## Lifecycle and correctness [HARD RULE]

- Every subscription has a matching unsubscription (OnEnable/OnDisable); every borrowed or started thing (pool object, coroutine, tween, timer) is returned or stopped on completion, abort, repeat trigger and host destruction.
- Anything tracked by a manager, pool or registry stays correct when it is destroyed outside the API (direct `Destroy`, scene unload): unregister in `OnDestroy`. Objects that must call back into their manager get the reference when they're spawned or created, not through a global lookup.
- Callbacks that can outlive their host check liveness on their first line. No `?.` or `??` on `UnityEngine.Object`. Tap-triggered requests need in-flight protection that resets on success and failure.
- With domain reload disabled (Enter Play Mode Options; the Play default in Unity 6.6, version-dependent), every static that holds session state (fields, events, cached singletons) is reset, otherwise values leak from one play session into the next: `[OnEnteringPlayMode]` or `[AutoStaticsCleanup]` ([static reset](static-reset-no-domain-reload.md)), or a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` method.
- Enter Play Mode Options has two toggles: Domain Reload (recreates scripting state) and Scene Reload (destroys and reloads the scene). Turning either off shortens entering Play Mode. Behaviour that differs from a build with either off: turn it back on to confirm the cause before debugging further.
- Errors are never silent: no empty `catch`, no logging-and-continuing into a bad state.
- Every `switch` has a `default` that logs an error or throws on an unexpected value, even when the cases cover every current value: a value added or cast later must not fall through silently. Not on hot paths: there, `Debug.Assert` or a `[Conditional]` log ([zero alloc: logging](write-zero-alloc-pools-boxing-logging.md)).
- One-directional dependencies: lower layers never reference upper ones (notify upward with events, callbacks or interfaces), and no circular references between modules. Single responsibility, expressible in one sentence.
- Across a module boundary expose interfaces or plain data, not implementation classes; parameters take the smallest capability they need.
- Named constants instead of magic numbers (find the authoritative definition first); no globally writable singletons or public mutable fields.
- Naming: one spelling per element across the repo; names carry units and spaces (`TimeoutMs`, `posWorld`); booleans read as positive questions (`IsAlive`, `HasLoaded`); function names are honest verb + object, with side effects in the name.
- [DEFAULT] Functions ≤50 lines, ≤4 parameters, ≤3 nesting levels; comments explain why.
