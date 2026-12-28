# Rename, move or delete scripts, types, fields and assets: trace GUIDs, prefabs, variants, UnityEvents

Scenes, prefabs and assets use code and other assets through ids and strings that no compiler checks. Before you rename, move or delete, find those uses; afterwards, check that the values are still there.

## Who uses this script, prefab or asset, is it still used: GUID, overrides, UnityEvent listeners, animation events

1. Read the GUID in the `.meta` file. It names the asset. A file id names one object inside that asset and is not unique across assets.
2. Search the bare GUID, without `guid:` in front (Addressables write `m_GUID:`, assembly definitions `GUID:`), in all text files below `Assets`, `Packages` and `ProjectSettings`, `.meta` files included, and in local packages outside the project. `m_Script` points to the script of a component; other fields point to one object. References inside the same file have a file id without a GUID.
3. Follow base prefabs, nested prefabs, variants and scene overrides in both directions. An override keeps the old field name even when all C# code compiles.
4. A UnityEvent listener stores a reference to its target, plus the method name and argument type as text: a renamed method, or one with other parameters, loses its listener without a compile error. Animation events store the function name, in `.anim` files and, for clips inside models, in the model's `.meta`. Rename tools often miss both.
5. `[SerializeReference]` data stores assembly, namespace and class. Look also for property paths in custom inspectors, animation clips and bindings.

Name what text search cannot see: binary assets, bundles from elsewhere, packages you do not have, content loaded by a name built at run time. Do not save all assets again only to make the search easier.

## Rename or move a MonoBehaviour, class, field or prefab without losing references and values

- A `.meta` file moves with its file. Never create a new GUID to solve a search problem.
- **Renamed field:** `[FormerlySerializedAs("oldName")]` keeps the value ([serialized fields](../coding/serialized-fields.md)). It does **not** cover a changed field type, a renamed or moved class, UnityEvent method names, animation property paths, keys in your own save files or network messages. Unity documents it as Editor-only, so content bundles built before the rename are built again for the new player. Check each of these on its own.
- **Renamed component or ScriptableObject class:** class, `.cs` and `.cs.meta` in one step; references survive.
- **Renamed or moved class in `[SerializeReference]` fields:** they become `null` with no compile error. `[MovedFrom(true, …)]` names what changed: `sourceClassName`, `sourceNamespace` or `sourceAssembly`. How to apply and check it: [details](../coding/assemblies-packages.md#split-an-existing-project-into-assemblies).
- **Delete:** no C# reference does not mean unused. Check assets, strings, defines, save readers and outside users first.
- Before a larger change keep a sample: base prefab, a variant, a scene with overrides, an old save. Afterwards open the same ones, compare values, look for missing scripts, and read the asset diff for changes you did not want.

Without Unity you can report only the links you found in text; import, overrides and run time stay unchecked, so say that.

## GUID, path and key: three identities of an asset

GUID, path and key are different things. Renaming a file keeps the GUID but changes a `Resources` path, and an Addressables key or an id in saves can still hold the old name. Trace each on its own.

## Generated code and files: do not edit by hand

Find the generator, its input and the command or menu that runs it, and note them where the project keeps its documents. Fix the input or the generator, never the output by hand: the next run overwrites it. Keep generated files apart from files people edit. Keep the project's present choice about version control; a generated asset that scenes, prefabs or other assets reference is committed with its `.meta`.
