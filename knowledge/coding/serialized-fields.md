# Serialized fields and Inspector data: `[SerializeField]`, `[SerializeReference]`, enums, dictionaries, `OnValidate`

Read this whole page before you write the code. It applies to every field that shows in the Inspector or is stored in a scene, prefab or ScriptableObject: new and renamed fields, enums, interfaces, subclasses, `Dictionary` and `HashSet` fields, `OnValidate`, `ISerializationCallbackReceiver`. Files that your own code writes: [bytes and files](bytes-files.md). Assets that hold shared data: [ScriptableObjects](scriptableobjects.md).

## Names, values and groups

- **Renaming a serialized field**: add `[FormerlySerializedAs("oldName")]` (namespace `UnityEngine.Serialization`), or every scene, prefab and asset silently loses the value. Keep the attribute until all assets have been re-saved.
- **One serialized field, one purpose.** Never reuse a designer's start value as the live value (`health` set in the Inspector and then decremented at runtime): copy it into a separate runtime field. Otherwise ScriptableObject assets get modified in Play Mode and the Editor keeps the changed value.
- **Group related Inspector data in a `[Serializable]` struct or class** (`PlayerStats` with speed, hit points, flags) and serialize one field of that type, instead of many loose fields on the component.
- **`[Range(min, max)]` on bounded serialized numbers**: the Inspector shows a slider and can't assign a value outside the range. Code that writes the field isn't checked; for rules between fields use `OnValidate`.
- **`OnValidate` validates and clamps Inspector values** (ranges, required references). It runs in the Editor only, on load and on every change, so keep it cheap and side-effect-free: don't modify other objects, create objects or start work from it.

```csharp
[SerializeField] private float _minSpeed = 1f;
[SerializeField] private float _maxSpeed = 5f;

private void OnValidate() => _maxSpeed = Mathf.Max(_minSpeed, _maxSpeed);
```

## Tooltips and headers

- **[DEFAULT] `[EditorTooltip("…")]` and `[EditorHeader("…")]` instead of Unity's `[Tooltip]` and `[Header]`**, in all new code. They look the same in the Inspector. The texts of Unity's attributes can be read in the finished game; removing them with stripping is not reliable (in a real game 331 of 419 tooltips were left on IL2CPP with High). Of the two new ones the compiler leaves out every use in a Player; saved values load as before.
- **Where they come from**: the package `com.momsesimspcl.utilities` 5.1.1 or newer, `using MomSesImSpcl.Utilities;`. Below an `.asmdef`, reference the assembly `MomSesImSpcl.Utilities`. The package needs Unity 6000.6; on an older version copy the files.
- **Without the package** (tested on 6000.1): copy the files once from `utilities/Packages/com.momsesimspcl.utilities/` in this plugin, unchanged. `EditorTooltipAttribute.cs` and `EditorHeaderAttribute.cs` (in `Runtime/Attributes/`) go to the shared runtime code; `EditorHeaderDrawer.cs` (in `Editor/PropertyDrawers/`) goes to an `Editor` folder, since Unity does not draw a class that derives from `HeaderAttribute`. If an Inspector extension then leaves out tooltips or changes the headers, it needs an addition; the package has one in `Editor/` for the extension named in its README. Delete the copies when the package is installed later.
- **Unity's own attributes stay** where the project has settled on them or its owner wants neither package nor copies. Follow that in new code, suggest the change once, and change existing scripts only when asked.
- **Samples and templates**: the samples in these pages use the new names. The files in `templates/` use Unity's, so that they compile in every project: change them when you copy one.
- **`[ContextMenu]` has no such version** (the class is sealed), and its text ships too: `#if UNITY_EDITOR` around the whole method if only the Editor uses it, else around the attribute line. A serialized field that only the Editor needs may stand in `#if UNITY_EDITOR`: Unity leaves the field and its value out of the build, and the fields after it still load (checked with a scene, a prefab, a ScriptableObject and an AssetBundle in 6000.7.1f1 IL2CPP and CoreCLR players). The other way round, a field that exists only in the Player, is not supported.
- **A DLL compiled in the Editor keeps its texts.**

## Enums

**Serialized enums store the integer**, not the name. Give every member an explicit value and only append new members; never insert, reorder or remove one, or every asset that stored the old number now means a different member. Retire a member by keeping its value unused. Categories that designers extend often: [extendable enum assets](scriptableobjects.md#extendable-enum-c-enum-or-assets).

## Interfaces and subclasses: `[SerializeReference]`

- **Interfaces are not serialized by `[SerializeField]`.** Options: `[SerializeReference]` for plain C# implementations; or serialize a `UnityEngine.Object` field (a MonoBehaviour or ScriptableObject) and check in `OnValidate` that it implements the interface, then cast once at startup.
- **Polymorphic data**: `[SerializeReference]` serializes a field by its runtime type (managed references), so a field of an abstract class or interface type can hold different plain C# implementations. The Inspector has no menu for the class: [type picker](../authoring/editor-tooling.md#choose-the-class-of-a-serializereference-field-in-the-inspector-type-picker). Not for `UnityEngine.Object` types (those serialize as asset references with `[SerializeField]`).
- **It costs more than inline fields**: managed references are written by `rid` with a type triple (`class`, `ns`, `asm`) in a `references` block and re-created on read (`JsonUtility` restores subclasses and null in players and the Editor). `Instantiate` plus destroy of a component with 16 such items took 3.5-3.7x as long as with the same items inline, a `JsonUtility` round trip of one item 3-4x, and every `FromJsonOverwrite` re-creates the objects, so it allocates where inline items with value-type data cost 0 B ([numbers](../../numbers/serialized-fields.md#serializereference)). Asset load cost was not measured.

## Dictionaries and sets

- **From Unity 6.6 on**; older versions need two `List`s and `OnAfterDeserialize`, as below. **`Dictionary<TKey, TValue>` fields** are serialized when declared exactly as `Dictionary<TKey, TValue>` with `[SerializeField]` (public alone is not enough). Keys and values must be serializable, keys not `IEnumerable` except `string`; dictionaries may be values; 64-bit enum keys or values are errors (UAC1011). Give value-type keys `IEquatable<T>` and `GetHashCode`: without them hashing and equality fall back to reflection, which the Manual calls slow. Loading costs one hash and insert per entry through the field's comparer. Dictionaries as values, and the comparer rule below, are explained only in the 6.7 Manual; the 6.6 Manual uses both in its examples (not tested in 6.6).
- **Large dictionaries, or prefabs instantiated often**: two hand-written `List`s rebuilt into a pre-sized dictionary in `OnAfterDeserialize` load faster: per `Instantiate` at 10,000 `int` entries 5x on IL2CPP and 2x on CoreCLR, at 100 entries 2.2x and 1.3x ([numbers](../../numbers/serialized-fields.md#dictionary-fields)). The lists hold every entry a second time unless you clear them there. If you clear them, `OnBeforeSerialize` must fill them again from the dictionary: `Instantiate` runs it on the source object first ([callbacks](#serialization-callbacks-on-prefabs-you-spawn)), so otherwise the clone is empty. Everywhere else use the native field.
- **Comparer and lifetime**: on load Unity clears and refills the dictionary already in the field, so a comparer passed to the constructor in the field declaration survives domain reloads, scene and asset loads and `Instantiate`; one assigned at runtime, inside a struct or in a dictionary value falls back to the default comparer. Never assign a new dictionary in `Awake`, `OnEnable` or `Start`: it discards the loaded entries.
- **`HashSet<T>` fields are not serialized**: `[SerializeField] HashSet<int>` compiles with only the analyzer warning UAC1009 and loads empty. Serialize a `List<T>` and build the set in `OnAfterDeserialize`.

## Serialization callbacks on prefabs you spawn

**`Instantiate` serializes too**: in a player each call runs `OnBeforeSerialize` once on the source object, then `OnAfterDeserialize` on the clone (asset and scene loads only the latter), so keep `OnBeforeSerialize` cheap on prefabs you spawn.

## TypeTrees in AssetBundles and content files

**TypeTrees**: AssetBundles and content files store them by default, and loading a file loads all its TypeTrees (shared between files with identical trees), so memory grows with the number and complexity of unique types. A type unchanged since the build reads at full speed; one changed since is read field by field, which is slower. `BuildAssetBundleOptions.DisableWriteTypeTree` (content directories: `BuildContentOptions.DisableWriteTypeTree` plus `SerializeUnityVersion`) shrinks builds, but only for content always rebuilt with the player, and that content cannot load in the Editor; live-service content that must survive script changes keeps them. Addressables' TypeTree Option Extract stores them in one separate file (new projects only).

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/code-reload-serialization/script-serialization/dictionaries, https://docs.unity.com/en-us/engine/6000.7/manual/assets-and-media/assets-managing-runtime/assets-typetrees
