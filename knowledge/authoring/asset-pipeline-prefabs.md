# Asset pipeline: Presets, import automation, prefabs, trim sheets

Open when: setting default import or component settings, writing an `AssetPostprocessor`, structuring prefabs from models or for a team, planning trim sheets.

## Presets

- **Create**: the Preset icon (top-right of a component or importer) > **Save current to…** makes a `.preset` asset. Pick it in the same dialog to apply; drag a component Preset into the Hierarchy for a new GameObject.
- **Defaults**: Project Settings > **Preset Manager** sets a default Preset per type. **Filter** limits it by path, case-sensitive: `glob:"Assets/Art/Normals/**.png"`. Matching Presets apply top to bottom: general ones first, specific ones below.
- Defaults apply only to **new** components and assets (and component Reset), not on Reimport of existing assets: fix those by hand or with a postprocessor.
- Settings windows (Tags and Layers, Physics) take Presets too: reuse them across projects.

## AssetPostprocessor

One script enforces import rules on every asset. Which settings: [Textures and meshes](../rendering-engine/textures-meshes.md).

```csharp
sealed class UiTextureRules : AssetPostprocessor
{
    public override uint GetVersion() => 2;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Art/UI/")) return;
        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.mipmapEnabled = false;
    }
}
```

- `OnPreprocessTexture/Model/Audio` change importer settings before import; `OnPostprocessTexture(Texture2D)` / `OnPostprocessModel(GameObject)` edit the imported result; static `OnPostprocessAllAssets` sees imported, deleted and moved paths (naming and folder checks).
- Bump `GetVersion()` when the rules change: Unity reimports what this postprocessor handled.
- Defaults artists may tweak later: apply them only when `assetImporter.importSettingsMissing` (first import).
- Imports are cached and, with Parallel Import, may run in a worker (6.7: also prefabs, shaders, text, fonts, native assets, VFX Graph): use only the file and its settings; never load or modify other assets or Editor settings.
- Folder-based Presets from code: `preset.ApplyTo(assetImporter)` in `OnPreprocessAsset`.

## Prefabs for teams

- **Models**: don't edit an FBX-converted prefab. Select the model > Create > **Prefab Variant** and add colliders and scripts there; model changes (even hierarchy changes) flow through without replacing scene instances.
- **Variants** for families (enemy types with other stats or materials): the base holds shared parts, variants override. A variant's base can be a model prefab or another variant; Revert returns to the base.
- **Nested Prefabs**: build big objects from smaller prefab assets (building > rooms > furniture), so people edit different files and merge less.
- **Overrides**: a blue bar marks them; the **Overrides** dropdown applies or reverts. Applying from a nested instance asks which prefab level gets the change. Many scene overrides on one instance: make a variant.
- **Replace instances**: Ctrl/Cmd-drag a prefab onto instances in the Hierarchy.
- Conflicts: Smart Merge (UnityYAMLMerge) as the merge tool.

## Trim sheets

One texture of full-width horizontal strips (moldings, edges, panels). UV-map many meshes onto strips and tile along U; one material serves walls, frames and pipes, so fewer textures and batches ([batching](../rendering-engine/drawcalls-batching.md)). Agree texel density and strip heights first; pad between strips so mips don't bleed.
