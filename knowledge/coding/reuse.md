# Reuse: search first, shared helpers, extension methods, shared packages

Read this page before you write a helper, extension method, utility class or other code that is not tied to one feature.

## Search before you write

- **[HARD RULE] Search before you write**: before writing a helper, search for one that already does it, in this order: the project's own code, the installed packages (including a configured shared helper package), then the engine and BCL API (`Mathf`, `Vector3`, `UnityEngine.Pool`, `System.Linq` off hot paths). If the helper search tool is available, use it first: search with `find_helper`, confirm a match with LSP hover where a C# language server runs, then read the file; without the tool (Codex, or the server not running), run `node <plugin>/dist/helper-index.cjs find "<query>"` in a shell, else grep `Assets/`, `Packages/` and `Library/PackageCache/`. A second copy of existing logic is rejected in review; extend or fix the existing one instead.
- **Use what Unity already has**; examples from Unity's C# style guide: Hexagonal Tilemap, `UnityEngine.Pool`. The best code is no code.
- **DRY means one copy of the logic, not never repeated text.** Two copy-pasted methods that differ only in which particle system and clip they use (`PlayExplosionA`, `PlayExplosionB`) become one method that takes both as arguments. Similar code can stand for different rules: merge it only if a change to one must always change the other. A shop price and a repair price that share a formula today stay two methods. A shared method that keeps gaining parameters and branches for single callers was the wrong merge: split it again.

## Where shared code goes

- **[DEFAULT] Where shared logic goes**: logic needed in two or more places, or clearly general (vector, collection, string, transform, math), becomes a static helper or extension method in the shared utilities location of the lowest layer that needs it, so no lower layer has to reach upward ([coupling criteria](systems.md#dependencies-who-may-reference-whom)).
- **[DEFAULT] Estimate reuse when writing new code**: general and likely to repeat → extract now; game-specific and used once → keep it local and extract on the second use. Don't build "for later" variants nobody calls ([design anti-patterns](review.md#interfaces-with-one-implementation-and-layers-that-only-forward), over-abstraction).
- **[DEFAULT] Project-agnostic helpers**: a helper is project-agnostic when it uses no types from the project's own assemblies and holds no project rules: general math, vector, collection, string or transform logic.

## Extension methods and helper classes

- **[DEFAULT] One static class per extended type or concern**: `Vector3Extensions`, `TransformExtensions`, `ListExtensions`; no catch-all `Utils`/`Helpers` class ([semantic naming](new-class.md#what-names-say) rule 5).
- **Name honestly**: the name says what the method does and what it costs (`SqrDistanceTo`, not `Near`); an expensive or allocating extension never looks like a cheap property-style call.
- **Don't extend what you don't own with domain behaviour**: `enemy.transform.ApplyDamage()` hides game rules on an engine type. Logic that belongs to a domain type lives in that type or its system; extensions on foreign types stay general-purpose.
- **On hot paths** extension methods follow the zero-allocation rules like any other code: [extension methods on hot paths](garbage.md#extension-methods-and-helpers-that-hot-code-calls). `static void Foo(this IShape s)` boxes every struct receiver: use a generic constraint, `static void Foo<T>(this T s) where T : struct, IShape`. No LINQ, closures or hidden allocations inside an extension a hot path calls; the caller can't see them.

## Package-first development

- **[DEFAULT] Package-first development (opt-in)**: with a mode set (plugin options or `promotion.mode` in `unity-perf.json`), decide where code goes **before** writing it. Project-agnostic code (helpers, types, components, editor tools, package fixes) goes straight into the shared package, even with one caller. Edit the package only in its git submodule (`Packages/<package>`, or via a `file:` dependency; never `Library/PackageCache`), by its rules, with tests; the project commits the updated submodule. Modes:
  - `disabled` (default): use the package, never change it.
  - `local`: commit on a local branch in the submodule (pushed to the user's fork); no upstream PR.
  - `contributor`: one branch and upstream PR per helper group, Conventional Commits title; the owner merges.
  - `maintainer`: as contributor, run the package tests, auto-merge only if `main` requires a status check (else the user merges). Never change the repository rules or required checks.

  Local work never waits for upstream. Before the next change, merge upstream `main` into the submodule branch and rerun the tests.
