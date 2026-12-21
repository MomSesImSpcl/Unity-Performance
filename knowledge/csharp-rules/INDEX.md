# C# / Unity rules

Write-time hard rules, precedence, universal hard rules, XML docs. Open only the topics that match the task.

- [Precedence and applicability](precedence-and-applicability.md): project conventions win; HARD RULE vs DEFAULT; which paths are hot
- [Write-time scope and deliverables](write-scope.md): hot-path definition; state complexity, N and allocation profile
- [Write-time algorithm rules](write-algorithms.md): complexity × frequency, no hidden O(N), hoisting, sqrMagnitude, exception cost (`throw`/`catch` vs `TryParse`)
- [Zero allocation (1): strings, LINQ, closures, temporary memory](write-zero-alloc-strings-closures-buffers.md): per-frame strings, LINQ/yield ban, delegates, stackalloc/ArrayPool
- [Zero allocation (2): pre-sizing, budgets, pools, boxing, coroutines, logging](write-zero-alloc-pools-boxing-logging.md): pool warm-up vs cap, returning buffers, cached yields
- [Enum to and from text](enum-text.md): `Enum.ToString`/`IsDefined`/`TryParse` costs, switches, generated methods
- [Unity API discipline](write-unity-api.md): caching, NonAlloc, hashed IDs, MaterialPropertyBlock, ObjectPool, managers
- [Data and types](write-data-types.md): in/readonly struct, generic constraints, sealed, TryXxx, properties
- [Lifecycle and correctness](write-lifecycle.md): unsubscribe, return/stop on every path, static reset basics, liveness, dependencies, naming, sizes
- [XML doc tags: which one when](xml-doc-tags.md): each recommended tag and when to use it; tags not used
- [Documentation rules](documentation.md): XML docs on every member, `<see cref>`, formatting tags, events, re-check after changes
- [Five goals for every line](five-goals.md): efficiency, space, zero GC, cohesion/coupling, naming
- [Universal hard rules 1–7](universal-hard-rules-1-7.md): complexity declaration, no allocation, dependencies, errors, magic numbers, shared state
- [Universal hard rules 8–11](universal-hard-rules-8-11.md): size defaults, lifecycle and async ordering, signal trust, twin implementations
- [C#/Unity language hard rules](csharp-language-rules.md): zero-GC clauses, struct passing, API discipline, properties, exceptions, events
- [Static reset, no domain reload](static-reset-no-domain-reload.md): OnEnteringPlayMode, AutoStaticsCleanup, traps
- [Static initialization in players](static-init-players.md): fresh statics, module initializer order
- [Formatting and declarations](style-formatting-declarations.md): braces, spacing, editorconfig, properties, var
- [Namespaces, types, events](naming-namespaces-events.md): namespaces, Action events, e-book vs plugin
