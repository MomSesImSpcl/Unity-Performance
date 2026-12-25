# Unity API calls with hidden costs: GetComponent, Camera.main, Find, tags, materials, physics queries, Transforms

Read this whole page before you write the code. It applies to scripts that find or read other objects and components (`GetComponent`, `Camera.main`, `Find`, `tag`, `name`), set Animator or shader values, read a singleton (`X.Instance`), cast rays, move Transforms, load assets (`Resources.Load`: a sound, icon or config), write logs, read private members by reflection (`GetField`) or ask the system (device ID, clipboard, `PlayerPrefs`), above all in `Update` and other code that runs often.

## Find and cache objects and components

- **[HARD RULE]** Cache `GetComponent`, `Transform` and other references outside loops; never `Find*` or `SendMessage` on hot paths. `FindObjectOfType` and `FindFirstObjectByType` are obsolete in 6.6 (the latter relies on instance ID ordering): use `FindAnyObjectByType` or a `FindObjectsByType` overload without a sort mode, and keep those off hot paths too.
- **When**: on hot paths (lookups per frame, per object or per loop iteration) cache the reference in Awake/Start and refresh it when it can change (camera swaps, scene loads); keep lookup APIs out of those paths.
- **[HARD RULE]** `Camera.main` has no managed cache in 6.6: each read is a native lookup, about 20-50 ns in Mono and IL2CPP Windows x64 players (below `GetComponent<Transform>()` at 70-190 ns), so one read per frame is negligible. Cache it in a field where it is read per object or per loop iteration, refresh the field when the main camera can change (scene loads, camera swaps), and test it with `==` where the camera can be destroyed.
- **Children by name**: no lookups by a **concatenated string name** on hot paths (`Transform.Find($"card_{i}")`, `GetAnchor($"...")`-style wrappers — interpolation allocation plus a name-by-name linear comparison). Replace name lookups with **direct indexing into a serialized array by (enum, index)** — zero allocation, zero comparison.
- `GameObject.TryGetComponent<T>` is one fast-path call like `GetComponent<T>` and, per the Scripting Reference, does not allocate in the Editor when the component is missing.
- **Reading `X.Instance` of a singleton that creates itself** creates the entire system if there is none yet: guard read contexts with `HasInstance()` ([singletons that create themselves](static-state.md#singletons-that-create-themselves)).

## Calls that return new strings or arrays

- **[HARD RULE]** Use `GetComponents(List<T>)`, `Mesh.GetVertices(List<T>)`, `CompareTag`, and `Input.GetTouch(i)` (legacy Input Manager; the Input System package is its recommended replacement).
- **[HARD RULE]** Avoid `.tag`/`.name` reads: each read builds a new managed string. `tag == "xxx"` becomes `CompareTag("xxx")`.
- More such APIs: [hidden allocations in Unity APIs](unity-api-allocations.md).

## Animator parameters, shader properties and materials

- **[HARD RULE]** Hash `Animator.StringToHash` and `Shader.PropertyToID` once into `static readonly int` (on IL2CPP a read of it in a class with a static initializer can carry a class-initialization check, so copy the id into a local before a hot loop). Setting parameters by string hashes the string every call.
- **[HARD RULE]** Don't set values through `renderer.material`: reading it silently instantiates a material copy (leak + broken batching). Instead:
  - **All renderers with the material change together**: `sharedMaterial`. It edits the asset itself, and in the Editor the change is saved in the asset file permanently. So change a copy: one `new Material(asset)`, assigned to the `sharedMaterial` of all of them; the script that created it destroys it in its `OnDestroy`.
  - **Values per renderer, Built-in Render Pipeline or explicit instancing**: `MaterialPropertyBlock`.
  - **Values per renderer, URP and HDRP**: not `MaterialPropertyBlock`, which makes the renderer incompatible with the SRP Batcher and the GPU Resident Drawer ([which draw call method](../rendering-engine/draw-call-method-choice.md)). Fixed values such as team colors: Material Variants. Values that change at run time (hit flash, tint, charge level): `renderer.SetShaderUserValue(uint)` for one number or packed color, which keeps batching intact but needs a shader that reads it, or a `new Material` as above for one renderer with its own animated values ([drive a shader from C#](../shader-authoring/runtime-control.md)).

## Physics queries

- **[HARD RULE]** Use the 3D NonAlloc family (current in 6.6) with pre-allocated buffers. The results buffer never grows: size it for the peak hit count, or hits are silently dropped. Overloads of `Physics.Raycast` and friends that return arrays allocate an array each call.
- **[HARD RULE]** 2D: the `Physics2D` `*NonAlloc` methods are obsolete in 6.6 (one `RaycastNonAlloc` overload excepted): use the `ContactFilter2D` overloads with a reused array or `List<T>` (the `PhysicsScene2D` `NativeArray` overloads allocate native memory per call; dispose it unless `Temp`).
- **Many queries**: batched `RaycastCommand`/`OverlapSphereCommand` jobs are an option ([engine batch jobs](jobs-engine-apis.md)).

## Transforms

- **`transform.SetPositionAndRotation(pos, rot)`** instead of setting `position` and `rotation` separately: one transform update instead of two. It saves tens of nanoseconds per write, so it matters at hundreds of writes per frame ([numbers](../../numbers/unity-api-calls.md#transform-writes)). `SetLocalPositionAndRotation` behaves the same.
- **Flat hierarchies**: don't nest GameObjects that don't need a parent. Unity updates transforms on worker threads per root hierarchy, so many small roots parallelize and deep shared hierarchies don't; a write to a transform with 20 children costs about twice a leaf write. Hierarchy shape does not change GC cost: a collection pays per live managed wrapper and per MonoBehaviour ([numbers](../../numbers/unity-api-calls.md#gc-cost-of-gameobjects)). Animated hierarchies: [Animator binding](../animation/animator-binding.md).
- **Parent and pose of a new object**: pass them to `Instantiate` ([spawning](spawning.md#instantiate-without-a-pool)).
- **Distances used only for comparison**: compare `sqrMagnitude` against a squared value instead of `Vector3.Distance`. The wasted square root matters only in large inner loops (in a loop whose body is only the length, `sqrMagnitude` ran about 2x faster in Unity 2022.3; inside a larger body the saving shrinks). More: [squared distances](loops.md#early-exits-and-distances).

## Many objects with their own `Update`

Hundreds or thousands of objects with their own `Update`: drive them from one manager that loops over them once per frame, [HARD RULE] for thousands ([manager loop](timers-events.md#many-objects-that-update-every-frame)).

## Loading assets

**[HARD RULE]** No synchronous `Resources.Load` on interaction paths (a sound, icon or config loaded on a button press): a large asset freezes the main thread. Use a direct reference for content that is small or always needed, Addressables async + preloading for large content that is not ([which one](project-structure.md#assets-loaded-at-runtime-direct-reference-addressables-or-resources)). Adding Addressables is a project-wide choice: ask first. A project that already loads from `Resources` keeps it: load behind the loading screen or with `Resources.LoadAsync`.

## Allocations in the C# around these calls

On hot paths read [zero garbage](garbage.md) too: LINQ, `foreach` over an interface type, string building, lambdas and methods passed as callbacks, and boxing allocate without a visible `new`.

## Log calls

**Arguments are eagerly evaluated before the call**: with interpolation, `string.Join` or LINQ projection inside a log call's arguments, the allocation and computation happen even with the log switch off.

- Put `[Conditional("MACRO")]` on the log method (the whole call, argument evaluation included, is stripped at compile time; the method must return void, the symbol is tested in the calling assembly, not in the log method's assembly, and a delegate to the method does not compile).
- If that's impossible, wrap the call site in `#if`.
- Never do collection projection inside log arguments.
- Stack traces and debug drawing: [logging](logging.md).

## System calls on crowded frames

Startup, login, scene change and entering a room are already the most crowded frames (loading + UI construction + network responses). Synchronous system calls there directly lengthen the moment the user feels most: explicit `PlayerPrefs.Save()` ([what belongs in it](save-files.md)), reading the system clipboard (`GUIUtility.systemCopyBuffer`, which can block for hundreds of ms on iOS and raise a privacy prompt), repeatedly calling JNI platform APIs like `SystemInfo.deviceUniqueIdentifier`, synchronous file IO.

- Cache process-invariant values (device ID and the like) once statically.
- Delete explicit Save/flush calls (leave it to the engine lifecycle) or move them to an idle frame.
- Defer reading system resources like the clipboard until they're actually consumed.
- **Audit method: list the critical frame's call chain and check it for synchronous system calls one by one.**
- **`Application.genuine`**: read it once and keep the result, never in frame updates or time-critical code: Unity's Manual calls the check resource-intensive. At start-up or in a menu is fine; test `Application.genuineCheckAvailable` first.

## Reflection

Reflection into private members as a fallback (`GetField(NonPublic)`) and reflection on hot paths are slow, silently break when a field is renamed, and risk AOT stripping.

- Have the data layer expose an explicit initialization/access interface (put the contract in the open).
- Where dynamism is genuinely needed, cache a delegate at startup with `Delegate.CreateDelegate` (under IL2CPP `Expression.Compile` runs an interpreter and Reflection.Emit throws) and keep reflected members with `[Preserve]` or `link.xml`, or use a source generator.

## Open only if

- you cast many rays, check many overlaps or move many Transforms at once: [engine batch jobs](jobs-engine-apis.md)
- you create or destroy objects: [spawning](spawning.md)
- you subscribe to events, start coroutines or check whether an object is destroyed: [lifecycle](lifecycle.md)
