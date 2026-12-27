# Refactoring: split a large class, untangle references, clean up existing code

The core lens: cohesion looks at *reasons to change*, coupling looks at *blast radius* — the number of files one requirement change forces you to touch is a direct measurement of coupling. What a new class or system should look like: [new class](new-class.md), [systems](systems.md). Finding everything a change affects: [change safely](../project-guide/change-safely.md); migrating in steps: [old code](../project-guide/old-code.md); handing over a half-finished one: [handover](../project-guide/handover.md).

## Signs that a class does too much

| Symptom | Ruling | Fix |
|------|-----|------|
| The class name can't express its responsibility, or it's named `Manager/Util/Common/Misc` and contains everything | Responsibilities never divided | Group by "whose requirement would change this code," and extract each group into its own type |
| Several groups of methods in one class each use only their own group of fields, with zero overlap | False cohesion (several classes sharing one room) | Split by the field–method usage matrix: one class per connected component |
| Changing one feature means scrolling up and down through several places in the same class (fields, init, update, cleanup) | Organized by "lifecycle phase" rather than by feature | Slice vertically by feature: each feature carries its own init/update/cleanup (componentization, System-ization) |
| An over-long function with section comments `// step1 // step2` | Function-level low cohesion | Extract each step into a private function; the original becomes a table of contents |
| The same three-to-five parameters always appear together (`x,y,z`, `userId,roleId,serverId`) | Data clump | Package them into a struct or record (a positional record needs an internal `IsExternalInit` declared in its assembly; on hot paths a struct: in Unity 6.6's C# 9 a `record` is a heap-allocated class with virtual equality calls, and `record struct` does not exist), and pull the functions that only operate on that clump into it |
| A utility class that keeps growing | The sediment tank became a landfill | Once a utility function is bound to a domain type, move it into that type's module |

**Metrics for reference** (trends matter more than absolute values): a low proportion of pairwise field sharing among a class's public methods → split it; a steadily rising average number of files touched per PR → the boundaries are rotting.

**Clean is not the same as compact.** Splitting a class by responsibility may add lines, yet each class is easier to read. A split `Paddle` example: `PaddleData` (or a ScriptableObject), `PaddleInput`, `PaddleMovement`, `PaddleAudio`, `PaddleLogic`, and a thin `Paddle` that wires them.

## Other smells

They are signs, not proof of a problem.

| Smell | Check |
|---|---|
| Enigmatic naming | Rename to plain intent |
| Needless complexity, God object | Split into parts with one responsibility each |
| Inflexibility: a small change touches many places | A class has more than one responsibility |
| Fragility: a minor change and everything stops working | Often a sign of a problem; investigate |
| Immobility: reuse elsewhere needs many dependencies | Decouple how the logic works |
| Copy-pasted code | Extract the logic into one method |
| Comment on every line | Rename and split until the name says it |

## Moves against coupling

1. **Extract an interface downward**: when an upper layer is referenced by a lower one, extract the handful of upper-layer methods actually used into an interface placed in the lower layer (or a separate abstraction package), and have the upper layer implement it.
2. **Extract the shared dependency**: for an A↔B cycle, find the data or abstraction both care about and extract it into C; keep whatever one-directional dependency remains.
3. **Parameterize away globals**: convert `Instance` call sites to constructor injection. When it can't all be done at once, first assemble everything uniformly at the composition root (the entry point), then replace the existing sites incrementally.
4. **Componentize the god class**: split a God Class into components using the [cohesion criteria](#signs-that-a-class-does-too-much) usage matrix; the original class degrades into a composition shell and slims down over time. Keeping it alive by "adding one more partial" is banned.
5. **Isolate third parties behind an anti-corruption layer**: SDK, engine, and ORM types may not seep into business signatures; wrap them in your own narrow interface so that swapping vendors changes only that layer. (Unity: `MonoBehaviour` is only a shell, with logic in plain C# classes — this both isolates the engine and makes unit testing possible, which directly benefits the zero-GC and performance testing systems.)

## Habits

- **Clean up incrementally, every day, and budget time for it**, in the code the current task touches. Name an unrelated problem in one line instead of fixing it on the side, unless the cleanup is the task. Stop at production standard: refactor when it helps someone, not for its own sake.
- **Plan, then adapt.** Expect to prune and rewrite as requirements change.
- **Consistency over preference:** treat similar things the same way (naming, folders, resources); one style guide the whole team follows, so the project reads as if one author wrote it.

## Tests: assemblies and a test-first loop

- [DEFAULT] EditMode and PlayMode tests live in separate test assemblies.
- Test-driven loop (optional workflow): 1. Add one test for one new behavior. 2. Run it; it must fail, or the test is not valid. 3. Write the simplest code that passes. 4. Run the whole suite; change only the new code until all pass. 5. Refactor to the style guide, run the suite after each refactor. 6. Repeat with small commits; when stuck, roll back to the last commit. Tooling: [Unity Test Framework](../authoring/unity-test-framework.md), [test assemblies](../guides/script-templates.md).
