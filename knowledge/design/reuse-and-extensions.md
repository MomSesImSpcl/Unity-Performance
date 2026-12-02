## Reuse first: shared helpers and extension methods

- **[HARD RULE] Search before you write**: before writing a helper, search the codebase, the installed packages and the engine/BCL API for one that already does it (`Mathf`, `Vector3`, `UnityEngine.Pool`, `System.Linq` off hot paths, the project's own extensions). A second copy of existing logic is rejected in review; extend or fix the existing one instead.
- **[DEFAULT] Where shared logic goes**: logic needed in two or more places, or clearly general (vector, collection, string, transform, math), becomes a static helper or extension method in the shared utilities location of the lowest layer that needs it, so no lower layer has to reach upward ([coupling criteria](coupling.md)).
- **[DEFAULT] Estimate reuse when writing new code**: general and likely to repeat → extract now; game-specific and used once → keep it local and extract on the second use. Don't build "for later" variants nobody calls ([design anti-patterns](design-anti-patterns.md), over-abstraction).
- **[DEFAULT] One static class per extended type or concern**: `Vector3Extensions`, `TransformExtensions`, `ListExtensions`; no catch-all `Utils`/`Helpers` class ([semantic naming](semantic-naming.md) rule 5).
- **Name honestly**: the name says what the method does and what it costs (`SqrDistanceTo`, not `Near`); an expensive or allocating extension never looks like a cheap property-style call.
- **Don't extend what you don't own with domain behaviour**: `enemy.transform.ApplyDamage()` hides game rules on an engine type. Logic that belongs to a domain type lives in that type or its system; extensions on foreign types stay general-purpose.

### Extension methods on hot paths

They follow the zero-allocation rules like any other code:

- **No interface-typed `this` on structs**: `static void Foo(this IShape s)` boxes every struct receiver. Use a generic constraint: `static void Foo<T>(this T s) where T : struct, IShape` ([boxing](../gc-allocation/boxing.md)).
- **Large structs by `in`** (`this in PathNode node`) to avoid copies; the struct should be a `readonly struct`, or member calls on an `in` receiver make defensive copies ([C# 9+ tools](../compiler-runtime/function-pointers.md)).
- **`[MethodImpl(MethodImplOptions.AggressiveInlining)]` only when a measurement shows the call matters** ([inlining](../compiler-runtime/inlining.md)).
- No LINQ, closures or hidden allocations inside an extension a hot path calls; the caller can't see them.
