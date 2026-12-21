# High cohesion, low coupling: actionable criteria and refactoring moves

Everyone can say "high cohesion, low coupling." This file covers only **how to judge it and how to fix it**. The core lens: cohesion looks at *reasons to change*, coupling looks at *blast radius* — the number of files one requirement change forces you to touch is a direct measurement of coupling.

## §1 Cohesion criteria (what belongs together)

**The test: what changes together lives together; what doesn't, doesn't.** A class or module's single responsibility means exactly one class of requirement can force it to change.

| Symptom | Ruling | Fix |
|------|-----|------|
| The class name can't express its responsibility, or it's named `Manager/Util/Common/Misc` and contains everything | Responsibilities never divided | Group by "whose requirement would change this code," and extract each group into its own type |
| Several groups of methods in one class each use only their own group of fields, with zero overlap | False cohesion (several classes sharing one room) | Split by the field–method usage matrix: one class per connected component |
| Changing one feature means scrolling up and down through several places in the same class (fields, init, update, cleanup) | Organized by "lifecycle phase" rather than by feature | Slice vertically by feature: each feature carries its own init/update/cleanup (componentization, System-ization) |
| An over-long function with section comments `// step1 // step2` | Function-level low cohesion | Extract each step into a private function; the original becomes a table of contents |
| The same three-to-five parameters always appear together (`x,y,z`, `userId,roleId,serverId`) | Data clump | Package them into a struct or record (a positional record needs an internal `IsExternalInit` declared in its assembly; on hot paths a struct: in Unity 6.6's C# 9 a `record` is a heap-allocated class with virtual equality calls, and `record struct` does not exist), and pull the functions that only operate on that clump into it |
| A utility class that keeps growing | The sediment tank became a landfill | Once a utility function is bound to a domain type, move it into that type's module |

**Metrics for reference** (trends matter more than absolute values): a low proportion of pairwise field sharing among a class's public methods → split it; a steadily rising average number of files touched per PR → the boundaries are rotting.
