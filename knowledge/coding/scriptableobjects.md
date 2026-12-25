# ScriptableObjects: shared data, runtime changes, event channels, strategy assets, runtime sets

Read this whole page before you write a ScriptableObject type or code that changes its data. It applies to item, weapon, enemy and level definitions, settings and balancing assets, abilities as assets, event channels, registries of live objects, an input reader and any class with `[CreateAssetMenu]`.

A ScriptableObject (SO) asset holds data or behaviour once; objects reference the asset instead of copying it into their own fields.

## ScriptableObject or component field

- **Shared data (flyweight)** [DEFAULT]: values that several prefabs or scenes share, or of which designers make many variants (faction stats, item definitions), live once in an SO at any count; each component keeps only its own state (health, position) plus the reference. Values of one prefab only: serialized fields on that prefab, which already are the same for all its instances. Moving them into an SO only to save memory is worth it at large counts: compare managed sizes before and after in the Memory Profiler. Tens of thousands of similar entities with regular logic → [Entities](ecs.md#when-entities-is-the-better-choice-and-when-not) instead.
- **One field, one meaning** [HARD RULE]: never reuse a field or asset for a second purpose; add a new one.
- **A list of all items, levels or characters** loads everything its direct references reach together with the first object that holds the list. That is fine while all of it fits in memory; otherwise keep small data direct and heavy content behind a loadable reference ([large catalogue](project-structure.md#assets-loaded-at-runtime-direct-reference-addressables-or-resources)).

## Runtime changes and the Editor persistence trap

- **Editor persistence trap** [HARD RULE]: a runtime write to an SO's serialized field changes the asset in the Editor (it survives leaving Play mode) but not in a build (reset every launch). Runtime-mutable SO data keeps a serialized `InitialValue` plus a `[NonSerialized]` `RuntimeValue`; code writes only `RuntimeValue`, and the owner resets it explicitly when a session starts (don't rely on a load callback alone; with domain reload off an already loaded asset isn't reloaded).
- `OnEnable` is not a session start; reset runtime state from the owner ([when the callbacks run](#callbacks)).
- Several users sharing one asset that must each change its data: each user calls `Instantiate(asset)` once (at spawn, never per frame) and works on its copy; the asset stays a read-only template. SOs can't reference scene objects (like prefabs): a method that needs scene objects takes them as parameters, often the calling component itself.

## Type object, strategy asset or subclass

- **Type object**: many variants of one thing (weapons, items, enemy kinds) are one class plus one SO per variant holding what differs; a designer adds a variant by creating an asset, not a subclass. Subclass only when behaviour differs, and then prefer the strategy asset.
- **Strategy as an asset**: an abstract `Ability : ScriptableObject` with `public abstract void Use(GameObject user)`, one `[CreateAssetMenu]` subclass per behaviour; the client serializes an `Ability` field and swaps assets in the Inspector or at runtime. Every user shares the asset, so `Use` keeps per-user state on the caller, never in SO fields.
- **Effects and abilities that last**: the asset is only the definition (values, duration, icon). Each use creates its own running object with target, source and end time: a struct in a list, or a pooled instance. A target or timer stored in the asset is shared, so the second cast overwrites the first.

## Prefab or ScriptableObject

**Prefab or SO**: must every instance stay identical in components and hierarchy → one prefab; may instances differ → prefab overrides or variants; must selected data change for all instances at once → reference an SO.

## ScriptableObject or DontDestroyOnLoad singleton

**Instead of a `DontDestroyOnLoad` singleton**: data or an event channel that isn't tied to a scene (settings, item definitions) is an SO asset held by serialized reference, so a test asset can be swapped in; a system that needs `Update`, coroutines or scene objects is a component in the persistent scene ([which form](shared-access.md#which-form-to-use)). No static `Instance`, no `Find*` lookup ([design anti-patterns](review.md#singletons-everywhere)).

Keep the asset referenced by a scene that stays loaded: `OnDisable` runs when a scene loads that no longer references it ([callbacks](#callbacks)), and an asset unloaded and loaded again is deserialized again, so its `[NonSerialized]` runtime values are gone.

## Event channel

- **Event channel**: the SO asset is the channel; raisers and listeners reference the asset, never each other. Listeners register in `OnEnable` and unregister in `OnDisable`; raising iterates the listener list backwards so a listener may unregister during the callback. Inside the SO use a C# `event Action<T>` or, for frequent events, an interface list ([allocation-free events](timers-events.md#events)); `UnityEvent` only on a listener component whose response a designer wires in the Inspector. Events state facts ([module communication](systems.md#direct-call-event-or-mediator)). A channel has no memory: [a value is not an event](systems.md#direct-call-event-or-mediator).
- **One asset is one channel for every instance** of a prefab. Events of a single object are a C# event on its component; the health bar gets that component from whoever creates it. Use a channel only for something that exists once, or pass the sender as payload when listeners want all of them (a kill counter).
- **With Addressables, AssetBundles or content directories**: the Player build and each content build hold their own copy of an asset that both reference; with AssetBundles, so does every bundle that uses an asset which is not itself assigned to one. At runtime the copies are different objects: events and [runtime sets](#runtime-set) do not connect, runtime values differ, and assets compared by reference are not equal. The Editor hides this while it loads from the Asset Database, so check it in a player build. Assign every such asset to a group or bundle itself, build everything that shares it in one content build, and let nothing in the Player build reference it, also not through a prefab or a `Resources` asset. The boot scene then only loads the persistent scene, which is content too and holds the long-lived systems.
- **Before you rename or delete a method, or say that nothing uses an event**, search the scenes, prefabs and assets too: `UnityEvent` targets are stored by method name, channel links by asset GUID. A search in the `.cs` files finds neither. Search `.unity`, `.prefab`, `.asset`, `.anim`, `.playable` and the `.meta` files of models (Animation Events) for the method name, and for a channel the `guid` from its `.asset.meta`.
- A `[CustomEditor(typeof(VoidEventChannel))]` with `DrawDefaultInspector()` plus a "Raise Event" button calling `Raise()` lets you fire a channel by hand in Play Mode. Channels with a payload keep a serialized debug value that the button passes.
- The channel may log its registered listeners for tracing who reacts. Editor scripts live in an Editor-only assembly; debug fields and logs stay inside `#if UNITY_EDITOR`.

## Runtime set

An SO registry of live scene objects, replacing `FindObjectsByType`, `FindWithTag` and singleton lists. Members add themselves in `OnEnable` and remove themselves in `OnDisable`; users read the set through a serialized reference.

```csharp
public abstract class RuntimeSet<T> : ScriptableObject
{
    private readonly HashSet<T> _items = new();
    public int Count => _items.Count;
    public void Add(T item) => _items.Add(item);
    public void Remove(T item) => _items.Remove(item);
    public void Clear() => _items.Clear();
    public HashSet<T>.Enumerator GetEnumerator() => _items.GetEnumerator();
}
```

- Membership is a `HashSet` (O(1)), not `List.Contains` before `Add` (hidden O(N), [A2](loops.md#do-less-work-first)); its iteration order is unspecified. Need order or index access: a `List` where each member stores its index and removal swaps the last element into the gap.
- `GetEnumerator` returns the struct enumerator, so `foreach` doesn't allocate. Don't expose the set as an interface (boxed enumerator) or the mutable collection. Members must not join or leave during iteration.
- An asset can't serialize scene objects: a serialized list shows "Type mismatch" in the Inspector. Keep the collection non-serialized, as above.
- The owner calls `Clear()` at session start; with domain reload off the set keeps last session's (destroyed) entries.

## Extendable enum: C# enum or assets

A category (damage type, item slot) as thin SO assets compared by reference instead of a C# `enum`. Designers add a value by creating an asset; data and logic go on the asset (`public bool Beats(Hand other) => other.Weakness == this;`) instead of lookup tables. Asset references don't survive saves or network messages: give each asset a stable serialized id and resolve ids through a table built once at load.

## Input reader

An SO wraps the Input System's `InputAction`s (implementing the generated actions interface) and re-raises plain C# events (`event Action<Vector2> MoveChanged`). Consumers reference the reader asset and subscribe in `OnEnable`; rebinding or replacing actions changes only the reader. An anti-corruption layer ([adapter](design-patterns.md#third-party-sdk-engine-or-legacy-types-adapter)); overkill for a small game.

## Interfaces in the Inspector

**Interfaces aren't serialized**: a `[SerializeField] IDamageable` field doesn't show in the Inspector. Serialize the concrete `MonoBehaviour` or `ScriptableObject`, cast once in `Awake` (`if (source is IDamageable d) _target = d; else Debug.LogError(...)`) and use the cached field afterwards; never cast per call.

## Callbacks

- An SO gets no `Update`, `Start` or `FixedUpdate`; other methods run only when code calls them.
- `Awake`: when the SO is created, and when the game launches or a scene loads that references the asset.
- `OnEnable`: right after `Awake` on load, during `ScriptableObject.CreateInstance`, and after every script recompile.
- `OnDisable`: when a scene loads that no longer references the asset, before `OnDestroy`, and before every script recompile. Entering Play Mode runs `OnDisable` then `OnEnable`.
- `OnDestroy`: when the asset is deleted or code destroys the SO. Editor only: `OnValidate` (load, Inspector change) and `Reset`.

## Assets created at runtime

- Whoever calls `ScriptableObject.CreateInstance` or `Instantiate(asset)` owns the result and destroys it (`Destroy` in its own `OnDestroy`), like any other owned object ([scenes and lifetime](spawning.md#the-owner-releases-or-destroys)).
- Set every reference to it to `null` before `Destroy`. `Destroy` frees only the native part; the managed shell stays until no reference is left and assets are unloaded (scene change or `Resources.UnloadUnusedAssets`).
- Runtime-created SOs are destroyed when the application quits or the Editor leaves Play Mode; don't rely on that as cleanup.

## Saves, JSON and mods

- SO data is read-only for persistence: runtime changes are lost in a build at the next launch. Saves, settings and mod data live in an external format (JSON, binary; [save data](save-data.md)) and are loaded into SOs.
- Load JSON into an SO with `JsonUtility.FromJsonOverwrite(json, so)`, on an existing asset or one from `CreateInstance`. `JsonUtility.FromJson<T>` can't create `UnityEngine.Object` types. Other JSON: System.Text.Json ([serialization libraries](bytes-files.md#json)). Overwriting an existing asset writes its serialized fields, so the [persistence trap](#runtime-changes-and-the-editor-persistence-trap) applies to it in the Editor.
- Data authored as text (level layouts, mod packs shipped with the game): as a recommended default, convert it to SO assets at build time. Loading an SO asset avoids the temporary objects of text parsing, but deserialization still allocates the asset's managed arrays and strings, once per load, all at load ([numbers](../../numbers/structure.md#loading-a-scriptableobject)). An asset unloaded and loaded again is deserialized again.
- Player-editable files are untrusted input: validate every value after loading; keep currency and account data on the server.
