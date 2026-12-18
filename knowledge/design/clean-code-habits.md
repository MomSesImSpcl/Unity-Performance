## Clean-code habits, smells and a test loop

Source: Unity's C# style guide e-book (Unity 6). Complements [design anti-patterns](design-anti-patterns.md), [cohesion](cohesion.md) and [reuse](reuse-and-extensions.md).

### Habits
- **Use what Unity already has** ([search before you write](reuse-and-extensions.md)); e-book examples: Hexagonal Tilemap, `UnityEngine.Pool`. The best code is no code.
- **Fix the root cause, not the symptom.** A quick `if (x == null) return;` for a NullReferenceException may hide a bad call deeper down. Ask why it happens first.
- **Build only what you need now (YAGNI);** keep it simple (KISS).
- **Clean up incrementally, every day, and budget time for it.** Stop at production standard: refactor when it helps someone, not for its own sake.
- **Plan, then adapt.** Expect to prune and rewrite as requirements change.
- **Consistency over preference:** treat similar things the same way (naming, folders, resources); one style guide the whole team follows, so the project reads as if one author wrote it.
- **Clean is not the same as compact.** Splitting a class by responsibility may add lines, yet each class is easier to read. A split `Paddle` example: `PaddleData` (or a ScriptableObject), `PaddleInput`, `PaddleMovement`, `PaddleAudio`, `PaddleLogic`, and a thin `Paddle` that wires them.
- **DRY means one copy of the logic, not never repeated text.** Two copy-pasted methods that differ only in which particle system and clip they use (`PlayExplosionA`, `PlayExplosionB`) become one method that takes both as arguments.

### Smells worth a look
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

### Test-driven loop (optional workflow)
1. Add one test for one new behavior. 2. Run it; it must fail, or the test is not valid. 3. Write the simplest code that passes. 4. Run the whole suite; change only the new code until all pass. 5. Refactor to the style guide, run the suite after each refactor. 6. Repeat with small commits; when stuck, roll back to the last commit. Tooling: [Unity Test Framework](../authoring/unity-test-framework.md), [test assemblies](../guides/script-templates.md).

Sources: https://unity.com/resources/c-sharp-style-guide-unity-6 (p6-8, p38-47, p54-55, p62-63)
