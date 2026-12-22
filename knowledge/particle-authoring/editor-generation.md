# Generate reusable particle assets in the Editor

Unity 6.7. Put tooling in an Editor assembly/folder. Use public module, material, texture, mesh and prefab APIs; serialized graph/YAML schemas are not stable generation APIs. [Runtime setup](runtime-generation.md) supplies module configuration.

1. Pick a project-owned output folder and stable asset names. Inspect existing assets/GUIDs and prefab variants first. Record which assets the generator owns. Do not overwrite an artist's edited asset because its filename matches.
2. Create temporary root/child GameObjects, materials, textures and meshes. Register scene-object creation with `Undo.RegisterCreatedObjectUndo`; record existing object/property edits with the appropriate Undo API. Asset creation/import and file writes are not fully undone by scene Undo: document that scope.
3. Configure all modules, child references, shared material references, texture import and quality variants. Use `AssetDatabase.GenerateUniqueAssetPath` for genuinely new assets; rerunning must reuse explicitly owned assets or ask before replacing edited ones, not generate endless copies.
4. Persist textures/materials/meshes first. `AssetDatabase.CreateAsset` creates native assets; PNG generation writes bytes, imports the path and configures a `TextureImporter`. Do not leave a prefab referencing transient material/mesh instances.
5. Save root with `PrefabUtility.SaveAsPrefabAsset(root, assetPath, out bool success)` and check success. Existing prefab updates: `LoadPrefabContents`, change owned components only, save, then `UnloadPrefabContents` in `finally`. Preserve variants, overrides, unrelated children and GUIDs.
6. Release temporary scene objects/resources in `finally`. Save modified assets and select the result. If batching `StartAssetEditing`, pair `StopAssetEditing` in `finally`; deferred imports may affect when returned assets are available.

Generation should expose meaningful artistic controls (scale, palette, timing, style, quality), with deterministic seed previews. Preview via `Simulate(time, withChildren:true, restart:true, fixedTimeStep:true)` at several times; clear before each comparison. Test replay, stop-tail, pause, parent movement, 0.25×/4× scale and repeated generation.

`Simulate` pauses the system; it is not a runtime completion/callback test. In the [6000.7.1f1 probe](../../research/particles/editor-probe.md), a stopped/manual-simulated system had zero live particles yet `IsAlive(true)` remained true while paused. Test pool completion during actual gameplay; don't substitute preview particle count for hierarchy/trail completion.

Shader Graph/VFX Graph: adapt a compatible authored template through supported exposed properties and reusable subgraphs. Do not promise arbitrary node construction through a stable public runtime API. [Graph authoring](vfx-graph.md).

Sources: [SaveAsPrefabAsset](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/PrefabUtility.SaveAsPrefabAsset.html), [Undo](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Undo.RegisterCreatedObjectUndo.html), [AssetDatabase](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AssetDatabase.html).
