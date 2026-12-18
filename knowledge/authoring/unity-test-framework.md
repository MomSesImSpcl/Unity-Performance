# Unity Test Framework

Open when: setting up Edit Mode or Play Mode tests or running them in CI. Debugging: [Debugging and testing](debugging-testing.md).

- **Window > General > Test Runner**. Create a test assembly folder from there; it adds an asmdef referencing NUnit and the test runner. Reference your runtime asmdef from it.
- **Edit Mode** tests (asmdef platform Editor only): plain `[Test]` methods, no frames.
- **Play Mode** tests: `[UnityTest]` returns `IEnumerator`; `yield return null` advances one frame.

```csharp
[UnityTest]
public IEnumerator Spawner_SpawnsOnStart()
{
    var go = new GameObject("Spawner", typeof(Spawner));
    yield return null;
    Assert.AreEqual(3, Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length);
    Object.Destroy(go);
}
```

- CI: `Unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml` (no `-quit`: it stops before tests finish).
- Timing and allocation tests: [Performance testing](../measurement/unity-performance-testing.md).
