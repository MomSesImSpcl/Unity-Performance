## 5. Startup and scene transitions

- Load scenes asynchronously with `SceneManager.LoadSceneAsync` + `allowSceneActivation` to control the activation moment; stream large scenes in and out as Additive sub-scenes.
- **`Application.backgroundLoadingPriority`** caps the main-thread time per frame that all async loads (`LoadSceneAsync`, `Resources.LoadAsync`, AssetBundle loads) spend integrating objects (GPU upload of textures and meshes, audio preparation): Low 2 ms, BelowNormal 4 ms (default; UWP High, consoles Normal), Normal 10 ms, High 50 ms (Unity's values). Raise it behind loading screens, lower it while streaming during gameplay. Players only, not the Editor; one large asset can overrun the cap. Profiler marker: `Application.Integrate Assets in Background`.
- **Async instantiation `Object.InstantiateAsync` (2022.3.20f1+ / Unity 6)**: instantiating heavy prefabs no longer blocks the main thread — after snapshotting the source object, most of the work happens asynchronously, leaving only the final integration and Awake on the main thread, and the integration stage can be budgeted per frame with `AsyncInstantiateOperation.SetIntegrationTimeMS()`:

```csharp
// Bulk load: instantiate N asynchronously in one call (enemy waves, filling lists, warming pools);
// supports parent / positions / rotations parameters
AsyncInstantiateOperation<Enemy> op = Object.InstantiateAsync(enemyPrefab, 20, parent, positions, rotations);
op.SetIntegrationTimeMS(2f);          // at most 2 ms of main-thread integration per frame, flattening the spike
yield return op;                       // await in a coroutine; op.completed callback or WaitForCompletion() also work
Enemy[] enemies = op.Result;
// Call op.Cancel() when leaving the scene. This is the first choice for warming object pools on a loading
// screen and for spawning enemies on scene entry — it cures "spawning a wave causes a BigJank."
// Combined with Addressables: LoadAssetAsync for the prefab → InstantiateAsync for the volume.
```

  Note: Awake/OnEnable still fire on the main thread at the integration pace — if the prefab carries heavy Awake logic, going async flattens the peak without reducing the total, so heavy initialization still has to be deferred or spread across frames yourself.
- Put shader warm-up on the loading screen (`ShaderVariantCollection.WarmUp` only on Direct3D 11, OpenGL and WebGL; on Vulkan, Direct3D 12 and Metal it can create the wrong PSOs, so use the PSO tracing below) to cure "the first cast of an ability hitches."
- Do object pool warm-up (preferably with the bulk InstantiateAsync above) and JIT/metadata initialization (IL2CPP first access to a type) together during loading.
- **PSO tracing and precooking** (Unity 6; Metal, Vulkan, Direct3D 12): drivers compile pipeline states at first use, which stutters (Profiler markers `Shader.CreateGPUProgram`, `CreateGraphicsGraphicsPipelineImpl`). Trace with a `GraphicsStateCollection`: `BeginTrace` at scene or app start, `EndTrace` at the end, `SaveToFile`. Trace in the Player, one collection per graphics API. During loading call `WarmUp` (all) or `WarmUpProgressively` (a set number per frame). Driver and OS updates invalidate the driver's PSO cache, so keep warming.

Sources: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Application-backgroundLoadingPriority.html, https://docs.unity.com/en-us/engine/6000.7/manual/assets-and-media/assets-managing-runtime/content-directories/load
