# Scenes: loading, boot scene, services that live across scene changes

For code that loads or unloads scenes (main menu, level select, load the next level or map, restart), keeps managers and services (audio, input, save system) alive between scenes (`DontDestroyOnLoad`), or starts the game from a boot or bootstrap scene.

## Persistent scene instead of DontDestroyOnLoad

- Don't use `DontDestroyOnLoad`, and no [singletons](static-state.md#singletons-that-create-themselves). Keep long-lived objects (services, audio, input, save system) in a **persistent scene** that stays loaded, and load gameplay and menu scenes next to it with `SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive)`. Unload them explicitly with `SceneManager.UnloadSceneAsync`. Loading details: [Startup and scene transitions](../rendering-engine/startup-scene-transitions.md).
- **Make the content scene the active one** with `SceneManager.SetActiveScene`. Otherwise everything created by scripts without a parent lands in the persistent scene and survives the level, and skybox, ambient light and fog come from the persistent scene. From then on, objects that long-lived systems create without a parent land in the content scene and die with it: give pools and services a parent in the persistent scene. With several content scenes, the one that holds the lighting settings is the active one.
- **References between scenes cannot be saved.** Put objects that need each other into the same scene. What must cross the border: the loader calls `Init` on the root object of the loaded scene and passes the long-lived systems, or scene objects register in `OnEnable` with a [runtime set](scriptableobjects.md#runtime-set) asset, or with a passed system inside `Init`.
- **Do both in a `SceneManager.sceneLoaded` handler**: `SetActiveScene(scene)`, then `Init`. It runs after `Awake` and `OnEnable` and before `Start`; `AsyncOperation.completed` and a coroutine that yields on the load continue only after `Update`. What the scene's scripts create in `Awake` or `OnEnable` still lands in the previous active scene: give it a parent.
- **Boot scene as composition root**: build index 0 creates the long-lived systems, wires their references, then loads the first content scene additively. With Addressables or another content build it only loads the persistent scene, and that scene is the composition root ([why](scriptableobjects.md#event-channel)). Systems receive dependencies from it; the few app-wide ones that would pass through classes that do not use them get one static access point, set here ([access to shared systems](shared-access.md)). The boot code calls the systems' `Init` methods in the order they need. Script execution order does not replace that: it does not apply across additively loaded scenes, and equal values have no defined order.
- Force the boot scene in Play Mode so the Editor runs the same startup as a build. The SOLID e-book uses an editor script; `EditorSceneManager.playModeStartScene` does it directly:

```csharp
#if UNITY_EDITOR
internal static class PlayModeBootScene
{
    [InitializeOnLoadMethod]
    static void Hook() => EditorApplication.playModeStateChanged += Choose;

    // Not at Editor start: assets may not be imported then, and the scene would be null without a message.
    static void Choose(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode) return;
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        // Play Mode tests start in a scene of their own. With another one the test run waits forever.
        bool isTestRun = SceneManager.GetActiveScene().path.StartsWith("Assets/InitTestScene", StringComparison.Ordinal);
        EditorSceneManager.playModeStartScene = isTestRun || scenes.Length == 0 ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(scenes[0].path);
    }
}
#endif
```

The scenes open in the Editor are restored when Play Mode exits. If boot should load the scene you were editing, an editor script must store its path before Play Mode starts (unverified: the e-book does the restore with its own script).

Settings, inventory or save slots that need no scene object: a [ScriptableObject held by reference](scriptableobjects.md#scriptableobject-or-dontdestroyonload-singleton).

## When a scene changes

- **Load maps and menus with `LoadSceneAsync`**, also when only one scene is open: `LoadScene` freezes the game until everything is there. One `loading` flag in the loader refuses further requests until it is done, or a double click on "Next map" loads twice.
- Objects of the unloaded scene are destroyed without going through your pools and managers: they unregister in `OnDestroy` ([lifecycle](lifecycle.md#undo-everything-you-start)).
- In Debug builds, check that every pool got its objects back ([leak counting](spawning.md#return-and-reset)).
- Scene change and start-up are the most crowded frames: no synchronous disk, clipboard or device calls in them ([list](unity-api-calls.md#system-calls-on-crowded-frames)), and [no heavy work in `Awake`, `OnEnable` or `Start`](lifecycle.md#start-up-keep-awake-onenable-and-start-light).
