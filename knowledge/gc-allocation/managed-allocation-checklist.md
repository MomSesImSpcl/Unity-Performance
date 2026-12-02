## Managed allocation checklist: arrays, params, reflection, strings

Array-returning APIs table: [Hidden allocations in Unity APIs](unity-api-allocations.md). Closures: [Closures and delegates](closures-delegates.md).

- **Returned arrays**: a method that returns a new array allocates every call. Pass a caller-allocated array to fill. To return an empty set, return a preallocated static zero-length array, not a new empty one. Every Unity API that returns an array copies it on each access: when you must read one, cache it in a local before the loop (the manual's loop reading `mesh.vertices` made 4 copies per iteration).
- **Array API swaps named by the manual**: `Animator.parameters` to `parameterCount` + `GetParameter`; `Renderer.sharedMaterials` to `GetSharedMaterials`. Hoist `Input.touchCount` out of the loop condition.
- **Large arrays**: over 10,000 elements the GC may treat them as long pointer lists to check (it treats pointer-sized fields as pointers): more memory pressure, slower GC, more random values that look like heap addresses, more fragmentation. Use `NativeArray`/`Unity.Collections` (usable with jobs and Burst).
- **`params`**: each call allocates an array. Use overloads without `params` where available.
- **Boxing signs**: CPU traces show `Box(...)` calls; IL shows the `box` instruction. Compilers and IDEs do not warn.
- **Strings** (more in [Strings](strings.md)): put the static label ("Score: ") and the changing number in two UI text objects, so no concatenation is needed.
- **Reflection**: Mono and IL2CPP cache `System.Reflection` objects and never collect them, so the GC scans them for the app's lifetime. Avoid `Assembly.GetTypes` and `Type.GetMethods` at runtime. Scan in the Editor and store the type names in a ScriptableObject/JSON, or generate a C# file with a static `Type[]` of `typeof(...)` (no runtime reflection).

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/optimizing-code-managed-memory/arrays, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/optimizing-code-managed-memory/reference-types, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-memory/managed-memory/gc-avoid-reflection
