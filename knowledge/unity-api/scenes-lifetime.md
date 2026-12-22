# Scenes and object lifetime

## Persistent scene instead of DontDestroyOnLoad

- Don't use `DontDestroyOnLoad` (and no singletons, see [B23](antipatterns-b23-b24.md)). Keep long-lived objects (services, audio, input, save system) in a **persistent scene** that stays loaded, and load gameplay and menu scenes next to it with `SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive)`. Unload them explicitly with `SceneManager.UnloadSceneAsync`. Loading details: [Startup and scene transitions](../rendering-engine/startup-scene-transitions.md).
- **Boot scene as composition root**: build index 0 creates the long-lived systems, wires their references, then loads the first content scene additively. Systems receive dependencies from it, never through global lookups.
- Force the boot scene in Play Mode so the Editor runs the same startup as a build. The SOLID e-book uses an editor script; `EditorSceneManager.playModeStartScene` does it directly:

```csharp
#if UNITY_EDITOR
[InitializeOnLoad]
internal static class PlayModeBootScene
{
    static PlayModeBootScene() => EditorSceneManager.playModeStartScene =
        AssetDatabase.LoadAssetAtPath<SceneAsset>(EditorBuildSettings.scenes[0].path);
}
#endif
```

  The scenes open in the Editor are restored when Play Mode exits. If boot should load the scene you were editing, an editor script must store its path before Play Mode starts (unverified: the e-book does the restore with its own script).

## The owner destroys what it owns

- An entity never destroys itself inside a trigger or collision callback. It reports what happened (an event, or a callback it got from its owner when it was spawned), and the owner (spawner, pool, wave system) releases or destroys it. Return a callback instead of setting a flag someone polls.
- This keeps pools, registries and counters correct, matching the lifecycle rule that managers unregister what they track ([lifecycle rules](../csharp-rules/write-lifecycle.md)).
- Disabling or destroying a collider (or its GameObject) inside a trigger sends no `OnTriggerExit`, so a pooled object deactivated there leaves stale occupancy counts; a disabled script still gets trigger events (a deactivated GameObject does not). Where exits matter, record overlaps of the colliders that matter on entry, check them each physics step, and clear the record in the trigger's `OnDisable`.

## Clean shutdown

After Play Mode exits, nothing may survive: no static state, no `DontDestroyOnLoad` objects, no running tasks or subscriptions to static events. With domain reload disabled, reset statics as described in the lifecycle rules.

## Keep startup callbacks light

Don't run heavy work (bulk instantiation, large data parsing, network or file I/O) in `Awake`, `OnEnable` or `Start`: it all runs before the first frame is shown and becomes one long freeze. Do the minimum there, then continue after the first frame (`await Awaitable.NextFrameAsync(destroyCancellationToken)` or a coroutine `yield return null`) and spread the rest across frames or the loading screen.
