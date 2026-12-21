# Debugging and testing in the Editor

Open when: debugging gameplay or physics, making logs useful or attaching an IDE debugger. Tests: [Unity Test Framework](unity-test-framework.md). Editor shortcuts and setup: [Editor productivity](editor-productivity.md).

## Debug API

- `Debug.Break()` pauses Play mode (at the end of the frame) so you can inspect state that is hard to catch by hand.
- `Debug.Assert(health <= maxHealth, "Health above max", this)` logs an error when false. It only compiles where `UNITY_ASSERTIONS` is defined (Editor, Development players, and players on the Checked or Debug managed code variant; the Manual calls the Development part temporary), so the condition must have no side effects.
- Pass a context object: `Debug.LogWarning("No spawn point", this)`. Clicking the Console entry highlights the object.
- Rich text in messages: `<b>`, `<i>`, `<color=orange>`, `<size=14>`.
- `Debug.isDebugBuild` is true in the Editor and development builds (a call and a branch per use; the code stays in the build). To strip code, gate on the symbol for the intent: `UNITY_ASSERTIONS` (asserts), `UNITY_ENABLE_CHECKS` (validation), `UNITY_INCLUDE_INSTRUMENTATION` (markers, diagnostic logs). The Editor defines all three, so `UNITY_EDITOR ||` is redundant; a Development player on the Release variant defines only `UNITY_ASSERTIONS`. `DEVELOPMENT_BUILD` is deprecated in 6.6 (warning UAC0009, an error under warnings-as-errors) and no longer emitted in 6.8.
- `UNITY_64` is deprecated in 6.6 (warning UAC0008) and was never defined on iOS, Android, UWP, QNX or Embedded Linux. Test bitness with `sizeof(IntPtr) == 8` (unsafe context), which folds to a constant on Mono and in IL2CPP Windows x64 Master and Release builds (clang builds not checked). `IntPtr.Size == 8` folds on Mono and in IL2CPP Master (`/LTCG`), but an IL2CPP Windows Release build (no `/GL`) calls its getter and compares on every loop iteration: read it into a local before hot loops.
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
