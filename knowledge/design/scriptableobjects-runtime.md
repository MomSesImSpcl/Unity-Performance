# ScriptableObjects at runtime

Lifetime, copies and persistence of ScriptableObject (SO) data. Basics and the Editor persistence trap: [ScriptableObjects](scriptableobjects.md).

## Callbacks

- An SO gets no `Update`, `Start` or `FixedUpdate`; other methods run only when code calls them.
- `Awake`: when the SO is created, and when the game launches or a scene loads that references the asset.
- `OnEnable`: right after `Awake` on load, during `ScriptableObject.CreateInstance`, and after every script recompile.
- `OnDisable`: when a scene loads that no longer references the asset, before `OnDestroy`, and before every script recompile. Entering Play Mode runs `OnDisable` then `OnEnable`.
- `OnDestroy`: when the asset is deleted or code destroys the SO. Editor only: `OnValidate` (load, Inspector change) and `Reset`.

So `OnEnable` is not a session start; reset runtime state from the owner, as the persistence trap rule says.

## Per-instance copies

Several users sharing one asset that must each change its data: each user calls `Instantiate(asset)` once (at spawn, never per frame) and works on its copy; the asset stays a read-only template. SOs can't reference scene objects (like prefabs): a method that needs scene objects takes them as parameters, often the calling component itself.

## SOs created at runtime

- Whoever calls `ScriptableObject.CreateInstance` or `Instantiate(asset)` owns the result and destroys it (`Destroy` in its own `OnDestroy`), like any other owned object ([scenes and lifetime](../unity-api/scenes-lifetime.md)).
- Set every reference to it to `null` before `Destroy`. `Destroy` frees only the native part; the managed shell stays until no reference is left and assets are unloaded (scene change or `Resources.UnloadUnusedAssets`).
- Runtime-created SOs are destroyed when the application quits or the Editor leaves Play Mode; don't rely on that as cleanup.

## Persistence and mods

- SO data is read-only for persistence: runtime changes are lost in a build at the next launch. Saves, settings and mod data live in an external format (JSON, binary) and are loaded into SOs.
- Load JSON into an SO with `JsonUtility.FromJsonOverwrite(json, so)`, on an existing asset or one from `CreateInstance`. `JsonUtility.FromJson<T>` can't create `UnityEngine.Object` types. Other JSON: System.Text.Json ([serialization libraries](../zero-gc/serialization-packets-libraries.md)).
- Data authored as text (level layouts, mod packs shipped with the game): as a recommended default, convert it to SO assets at build time. Loading an SO asset avoids the temporary objects of text parsing, but deserialization still allocates the asset's managed arrays and strings, once per load: a `Resources.Load` of an SO holding 100 16-char ASCII strings and a `List<int>` of 1,000 allocated about 11.8 KB (28-38 µs) in Mono and IL2CPP Windows x64 players (Unity 6.6, i7-5930K), all at load (reading the fields afterwards added 0 B). An asset unloaded and loaded again is deserialized again.
- Player-editable files are untrusted input: validate every value after loading; keep currency and account data on the server.
