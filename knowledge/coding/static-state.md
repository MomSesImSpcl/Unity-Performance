# Static state: static fields and events, singletons, caches, entering Play mode without domain reload, start-up code

Read this whole page before you add a mutable static field, a static event, a singleton (`Instance`), a type-keyed cache or a static pool, before you read the `Instance` of a singleton that creates itself, or before you write code that runs at start-up (`[RuntimeInitializeOnLoadMethod]`, `[InitializeOnLoad]`, module initializers). Typical bugs it prevents: a value, subscriber or destroyed object from the last Play session is still there in the next one; it works in a build but not on the second Play.

## Reset session state

- **[HARD RULE]** With domain reload disabled (Enter Play Mode Options; it may be on or off, [check it](#what-persists-with-domain-reload-off)), every static that holds session state (fields, events, cached singletons) is reset, otherwise values leak from one play session into the next: `[OnEnteringPlayMode]` or `[AutoStaticsCleanup]` (from Unity 6000.5, [next section](#reset-by-hand-or-with-an-attribute)), or a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` method.
- New code prefers the `Unity.Scripting.LifecycleManagement` attributes, which the Manual says work with any future scripting runtime, unlike `[InitializeOnLoad]` and `[RuntimeInitializeOnLoadMethod]`: `[OnEnteringPlayMode]` also runs when a player starts (`[OnExitingPlayMode]` when it quits), so reset code needs no `#if UNITY_EDITOR`; type discovery and type-keyed caches go in `[OnCodeLoaded]` (players too, before objects are restored).

## Reset by hand or with an attribute

- **Manual reset** (these attributes, `[AutoStaticsCleanup]`/`[NoAutoStaticsCleanup]` and the UAL analyzers exist from Unity 6000.5): `[OnEnteringPlayMode]` / `[OnExitingPlayMode]` on static methods (manual example: a `static partial class`). Resetting on exit is often most efficient; reset on entry instead if code also runs in Edit mode and can change statics there.
- **Automatic reset**: `[AutoStaticsCleanup]` resets a static field on entering Play mode; `[NoAutoStaticsCleanup]` opts out. The type and all its containing types must be `partial`, also for an attribute on a member: UAL0012 with the analyzer on, a CS0260 compile error with it off. The analyzer runs whenever domain reload is off; `build_property.UnityEnableAutoStaticsCleanupAnalysis = false` opts an assembly out (`true` forces it on) in a `.globalconfig` that has `is_global = true` (without it Unity passes the file but its lines have no effect; the Manual says the line can be omitted). Unity passes exactly one `.globalconfig` per assembly: `<asmdef name>.globalconfig` beside the asmdef, else `Default.globalconfig`; nothing is merged, so repeat shared lines in each file. UAL0010 to UAL0013 are warnings, UAL0012 too (the Manual calls it an error), so the project compiles: UAL0010 on a class with unannotated mutable statics, UAL0013 on each such member (`static readonly` arrays and constants are not reported).
- **Which attribute**: events, delegates, lists of user objects, Unity object references get `[AutoStaticsCleanup]`. ID counters (uniqueness must persist) and cached immutable `GUIStyle`/`GUIContent` get `[NoAutoStaticsCleanup]`.

### Traps

- **Initializer traps**: a non-readonly field's inline initializer re-runs each Play transition (fresh instance). A `readonly` collection is not replaced; `Clear()` is called on it. Static constructors do not re-run, so an `[AutoStaticsCleanup]` field set only in one comes back as its default (0, null), not its last or initial value: move setup into an `[OnEnteringPlayMode]` method. Explicit static constructor plus `[AutoStaticsCleanup]` members triggers UAL0014.
- **Dispose**: if the field type has an accessible parameterless `Dispose`, it is called on the old value before a non-readonly field is reset; structs are disposed even when default, so make `Dispose` safe on a default instance.
- **Edit-mode scripts**: domain reload off skips `OnDisable`, scene reload off skips `OnDestroy`, so neither suits resetting state there.

## What persists with domain reload off

- **What persists** with domain reload off on entering Play mode (it may be on or off: in 6000.7.1f1, new projects, from `-createProject` or the two bundled Hub templates (URP Blank, 2D), start with it off, while an upgraded project keeps its stored setting, so a 6000.6 `-createProject` project still reloads; check Project Settings > Editor > Enter Play Mode Settings): non-serialized fields (MonoBehaviours, ScriptableObjects, plain C# types), static variables, and static event subscribers all keep their values between Play sessions. `[ExecuteAlways]`/`[ExecuteInEditMode]` scripts get no extra `OnDisable`/`OnEnable`.
- Enter Play Mode Options has two toggles: Domain Reload (recreates scripting state) and Scene Reload (destroys and reloads the scene). Turning either off shortens entering Play Mode. Behaviour that differs from a build with either off: turn it back on to confirm the cause before debugging further.

## In players

- **Players**: domain reload settings affect only Editor Play mode; players start with fresh statics.
- The `[AutoStaticsCleanup]` generator's reset registration has no `UNITY_EDITOR` guard and compiles into players: once per cleaned type at type initialization it creates a delegate and a cleanup object, takes a lock, inserts into a list and adds a static constructor (on IL2CPP that brings class-initialization checks on static access from other types). It runs in each annotated type's static constructor at the type's first use, not at player start-up. In Windows x64 players that first use cost about 46 µs more on Mono (JIT included) and 1.4 µs more on IL2CPP Master than the same plain type, plus about 320 B, once per process, whatever the number of annotated fields ([numbers](../../numbers/static-state.md#first-use-of-an-annotated-type)). So prefer one annotated holder type with many fields over many annotated types, and on Mono keep the first use of annotated types off a hot first frame.

## Setup at start-up: not in a module initializer

Put setup in `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`, or from Unity 6000.5 in the [lifecycle attributes](#reset-session-state), not in a module initializer (C# 9; a self-declared `ModuleInitializerAttribute` compiles, but Unity lists module initializers as unsupported). Module initializers run at a different moment per backend ([numbers](../../numbers/static-state.md#module-initializers)):

- **IL2CPP** (Windows x64 Master players; Release not run): every module initializer, of assemblies used or not, inside runtime start-up, before the first `[RuntimeInitializeOnLoadMethod]` callback (`SubsystemRegistration`). Whether Unity APIs work inside an IL2CPP module initializer, which runs before engine start-up, was not tested.
- **Mono** (Windows x64 players): an assembly's initializer right before its first `SubsystemRegistration` callback, and that of an assembly without callbacks only at its first called method, after the first frame; a small static method the JIT inlined into another assembly does not trigger it.
- In the Editor a module initializer runs once per domain: with domain reload off not per Play session, so per-session setup in it is skipped from the second session on (6000.6.11f1).
- Test a library that registers through a module initializer (MessagePack v4) in both backends.

## Singletons that create themselves

**[HARD RULE]** No globally writable singletons. Use a [persistent scene](scenes.md#persistent-scene-instead-of-dontdestroyonload), [injected dependencies](systems.md#dependencies-who-may-reference-whom) or a [ScriptableObject](scriptableobjects.md#scriptableobject-or-dontdestroyonload-singleton) instead. Where the project already has singletons that create themselves:

Bare access to a singleton `Instance` getter whose implicit instantiation has side effects (MonoSingleton classes: with no instance, it does new GameObject + AddComponent + a full set of event/message registrations): a "just reading some state" context accidentally creates an entire system — usually on the busiest frame.

- Always guard read contexts with `HasInstance()` before accessing (return the semantically equivalent value directly when there's no instance).
- The subtler form: **someone in the file already established a `HasInstance()` guard convention (even with a comment), but the other call sites don't follow it**. **Once you find a guard pattern, you must grep every comparable call site and check consistency — "a guard exists" ≠ "the guard is followed"**.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/code-reload-serialization/code-reload/code-reloading-editor/domain-reloading, https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/scripting-backends/mono
