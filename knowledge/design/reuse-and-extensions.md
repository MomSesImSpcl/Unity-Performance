## Reuse first: shared helpers and extension methods

- **[HARD RULE] Search before you write**: before writing a helper, search for one that already does it, in this order: the project's own code, the installed packages (including a configured shared helper package), then the engine and BCL API (`Mathf`, `Vector3`, `UnityEngine.Pool`, `System.Linq` off hot paths). If the helper search tool is available, use it first: search with `find_helper`, confirm a match with LSP hover where a C# language server runs, then read the file; without the tool (Codex, or the server not running), run `node <plugin>/dist/helper-index.cjs find "<query>"` in a shell, else grep `Assets/`, `Packages/` and `Library/PackageCache/`. A second copy of existing logic is rejected in review; extend or fix the existing one instead.
- **[DEFAULT] Where shared logic goes**: logic needed in two or more places, or clearly general (vector, collection, string, transform, math), becomes a static helper or extension method in the shared utilities location of the lowest layer that needs it, so no lower layer has to reach upward ([coupling criteria](coupling.md)).
- **[DEFAULT] Project-agnostic helpers**: a helper is project-agnostic when it uses no types from the project's own assemblies and holds no project rules: general math, vector, collection, string or transform logic.
- **[DEFAULT] Promotion to a shared helper package (opt-in)**: only when it is turned on: by the user's plugin options (Claude Code, a default for every project) or by `promotion.enabled: true` in the project's `unity-perf.json`, which overrides the options field by field. Every new project-agnostic helper group (one helper, or several on the same extended type or concern) then goes through three PRs:
  1. Project PR: the helper and its test go into the project's shared utilities location, marked `// promote: <package> #<package-PR>`.
  2. Package PR: in the same session, the same helper and test go to the configured package, following its contribution rules; the two PRs link each other.
  3. Swap PR: after the package PR is merged and released, a project PR bumps the package version, deletes the local copy and updates references.

  If the reviewer rejects the package PR, the helper stays local and its marker is removed. With promotion off (the default), stop at step 1 and add no marker.
- **[DEFAULT] Estimate reuse when writing new code**: general and likely to repeat → extract now; game-specific and used once → keep it local and extract on the second use. Don't build "for later" variants nobody calls ([design anti-patterns](design-anti-patterns.md), over-abstraction).
- **[DEFAULT] One static class per extended type or concern**: `Vector3Extensions`, `TransformExtensions`, `ListExtensions`; no catch-all `Utils`/`Helpers` class ([semantic naming](semantic-naming.md) rule 5).
- **Name honestly**: the name says what the method does and what it costs (`SqrDistanceTo`, not `Near`); an expensive or allocating extension never looks like a cheap property-style call.
- **Don't extend what you don't own with domain behaviour**: `enemy.transform.ApplyDamage()` hides game rules on an engine type. Logic that belongs to a domain type lives in that type or its system; extensions on foreign types stay general-purpose.

### Extension methods on hot paths

They follow the zero-allocation rules like any other code: [extension methods on hot paths](../gc-allocation/extension-methods-hot-paths.md).
