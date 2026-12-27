# Rename, move or delete scripts, types, fields and assets: trace GUIDs, prefabs, variants, UnityEvents

Scenes, prefabs and assets use code and other assets through ids and strings that no compiler checks. Before you rename, move or delete, find those uses; afterwards, check that the values are still there.

## Who uses this script, prefab or asset, is it still used: GUID, overrides, UnityEvent listeners, animation events

1. Read the GUID in the `.meta` file. It names the asset. A file id names one object inside that asset and is not unique across assets.
2. Search the GUID in `.unity`, `.prefab`, `.asset`, `.controller`, `.anim` and settings files. `m_Script` points to the script of a component; other fields point to one object. References inside the same file have a file id without a GUID.
3. Follow base prefabs, nested prefabs, variants and scene overrides in both directions. An override keeps the old field name even when all C# code compiles.
4. UnityEvents store the target, the type and the method name as text, so a renamed method loses its listener; animation events store the function name. Rename tools often miss them.
5. `[SerializeReference]` data stores assembly, namespace and class. Look also for property paths in custom inspectors, animation clips and bindings.

Name what text search cannot see: binary assets, bundles from elsewhere, packages you do not have, content loaded by a name built at run time. Do not save all assets again only to make the search easier.

## Rename or move a MonoBehaviour, class, field or prefab without losing references and values

- A `.meta` file moves with its file. Never create a new GUID to solve a search problem.
- **Renamed field:** `[FormerlySerializedAs("oldName")]` keeps the value ([serialized fields](../coding/serialized-fields.md)). It does **not** cover a changed field type, a renamed or moved class, UnityEvent method names, animation property paths, keys in your own save files or network messages. Check each of these on its own.
- **Renamed or moved class** used through `[SerializeReference]`: the fields can become empty without an error; the fix stands in [assemblies and packages](../coding/assemblies-packages.md).
- **Delete:** no C# reference does not mean unused. Check assets, strings, defines, save readers and outside users first.
- Before a larger change keep a sample: base prefab, a variant, a scene with overrides, an old save. Afterwards open the same ones, compare values, look for missing scripts, and read the asset diff for changes you did not want.

Without Unity you can report only the links you found in text; import, overrides and run time stay unchecked, so say that.

## GUID, path and key: three identities of an asset

GUID, path and key are different things. Renaming a file keeps the GUID but changes a `Resources` path, and an Addressables key or an id in saves can still hold the old name. Trace each on its own.

## Generated code and files: do not edit by hand

Find the generator, its input and the command or menu that runs it, and note them where the project keeps its documents. Fix the input or the generator, never the output by hand: the next run overwrites it. Keep generated files apart from files people edit. Put them under version control only if the project needs that to rebuild.
