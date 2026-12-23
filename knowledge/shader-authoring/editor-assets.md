# Generate shader assets through supported workflows

Unity 6.7. Separate Editor-time asset authoring from runtime property/resource control. Use predictable project-owned paths and stable shader/property names; inspect existing assets and project conventions before updating them.

1. Choose a handwritten ShaderLab/HLSL source or a version-matched Graph/template. For Graph topology, author in the Editor or duplicate a compatible existing graph with its dependencies. GraphData/internal serialization is not a stable public graph-building API; do not promise arbitrary JSON generation across versions.
2. Generate original text/texture/mesh data into owned paths. Import with AssetDatabase.ImportAsset or Refresh as appropriate. Resolve Shader/Texture/Mesh assets after imports complete; a text file on disk is not yet a compiled shader.
3. Check compiler messages and compatibility. Use ShaderUtil.ShaderHasError/GetShaderMessages in Editor tooling where available, then force the intended material/pass through an actual scene render. Warnings and missing dependencies need explicit treatment.
4. Create a material from the resolved shader, assign typed values/textures and save with AssetDatabase.CreateAsset. On rerun update the existing owned material rather than delete/recreate its GUID. Preserve unrelated properties/assets and user overrides; fail clearly on unexpected types/path ownership.
5. Build the renderer/prefab with matching geometry, materials and required components. Register scene-object creation/changes with Undo; asset-file writes have a separate lifetime and are not automatically undone with the hierarchy. Save prefabs through PrefabUtility, checking success.
6. Release temporary materials/meshes/textures and unload prefab contents in finally. Save modified assets. If batching imports with StartAssetEditing, always StopAssetEditing in finally; deferred imports can change when results become available.

For Shader Graph samples, Package Manager imports versioned sample content. Keep its licensing and dependencies intact in the project; read-only research of nodes/edges is different from distributing copied assets. Adapt exposed material properties and project-owned Sub Graphs first. Inspect generated HLSL when needed, but editing that generated output does not maintain the original graph.

A practical generator exposes palette, scale, timing, masks and quality choices; it also records what it owns so a second run is reviewable. Validate import, rerun/GUID stability, prefab references, scene Undo and Player shader inclusion. [Material inspectors](shadergui.md), [validation](validation.md), [existing asset workflow](../authoring/asset-pipeline-prefabs.md).

Sources: [AssetDatabase](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AssetDatabase.html), [PrefabUtility](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/PrefabUtility.html), [17.7 sample import](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/ShaderGraph-Samples-Import.html).
