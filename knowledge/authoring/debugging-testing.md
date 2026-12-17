# Debugging and testing in the Editor

Open when: debugging gameplay or physics, making logs useful, attaching an IDE debugger, or setting up Unity Test Framework tests. Editor shortcuts and setup: [Editor productivity](editor-productivity.md).

## Debug API

- `Debug.Break()` pauses Play mode (at the end of the frame) so you can inspect state that is hard to catch by hand.
- `Debug.Assert(health <= maxHealth, "Health above max", this)` logs an error when false. It only compiles where `UNITY_ASSERTIONS` is defined (Editor and development builds), so the condition must have no side effects.
- Pass a context object: `Debug.LogWarning("No spawn point", this)`. Clicking the Console entry highlights the object.
- Rich text in messages: `<b>`, `<i>`, `<color=orange>`, `<size=14>`.
- `Debug.isDebugBuild` is true in the Editor and development builds; `#if DEVELOPMENT_BUILD || UNITY_EDITOR` strips the code instead.
- Strip log calls and set stack traces for release: [Code hygiene](../unity-api/code-hygiene-logging-async.md), [B16](../unity-api/antipatterns-b10-b17.md).
- Console ⋮ menu: Log Entry line count, Collapse, Clear on Play, Error Pause (pauses on the first error).

## Physics

- After a raycast, draw it: `Debug.DrawRay(origin, dir * maxDistance, hit ? Color.green : Color.red, 1f)`; `Debug.DrawLine(a, b)` for segments. Scene view always, Game view only with Gizmos on.
- **Window > Analysis > Physics Debugger** shows colliders, contacts and query shapes, filtered by layer.

## Playtesting aids

- A sandbox scene with every enemy and interactable, to test without playing through.
- Cheats (unlock, invincible, add money) as menu items enabled only in Play mode: [Editor windows and menus](editor-tooling-windows-gizmos.md).
- A shortcut that logs the player's world position, to tie bugs to places.

## IDE debugging

- Preferences > External Tools > **External Script Editor**: Visual Studio, Rider or VS Code (with its IDE package installed); **Regenerate project files** if the solution is stale.
- Breakpoints need **Debug** code optimization: the bug icon at the bottom-right of the Editor switches it (Release mode runs faster but skips breakpoints).
- Attach the IDE to the Unity Editor, then enter Play mode. Players: **Development Build** + **Script Debugging** (optionally Wait For Managed Debugger), then attach to the player.

## Unity Test Framework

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
