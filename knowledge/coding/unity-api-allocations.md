# Unity APIs that allocate, and what to call instead: RaycastAll, GetComponents, Mesh.vertices, tag, Input.touches

For engine calls that return a new array or string, or hash a string on every call. Caching, materials and physics queries as rules: [Unity API calls](unity-api-calls.md).

| API | Problem | Replacement |
|-----|------|------|
| `Physics.RaycastAll` / `OverlapSphere` (3D) | Returns a new array each call | `RaycastNonAlloc` / `OverlapSphereNonAlloc` (current in 6.6) + a pre-allocated buffer, sized for the peak hit count: it never grows, and further hits are dropped silently; for many rays, batched `RaycastCommand` |
| `Physics2D.RaycastAll` / `OverlapCircleAll` (2D) | Returns a new array each call; the 2D `*NonAlloc` methods are obsolete in 6.6 | The overloads that take a `ContactFilter2D` plus a reused array or `List<T>`; the `PhysicsScene2D` overloads that return a `NativeArray` allocate native memory per call: dispose it unless its allocator is `Temp` |
| `GetComponents<T>()` | Returns a new array | The `GetComponents(List<T>)` overload that reuses a list |
| `Mesh.vertices` / `triangles` | Copies the whole array on every access | `GetVertices(List<Vector3>)` / the Advanced Mesh API |
| `gameObject.tag` / `name` | Allocates a string on every access | `CompareTag()`, or `CompareTag(TagHandle)` with a handle from `TagHandle.GetExistingTag` taken once (can be faster); cache the name |
| `Input.touches` | Allocates an array | `Input.GetTouch(i)` + `touchCount`, or the new Input System |
| `GetOutputData` / `GetSpectrumData` (`AudioSource`, `AudioListener`) that return a `float[]` | Allocated a new array per call; compile errors in 6.7 | The overloads that fill a caller-supplied `float[]`, allocated once |
| `Animator.SetFloat("Speed", v)` | Hashes the string every call | `static readonly int SpeedId = Animator.StringToHash("Speed")` |
| `renderer.material.SetColor("_Color", c)` | Same as above; reading `renderer.material`/`materials` instantiates a material copy (`SetColor` on a shared material does not) | `Shader.PropertyToID`; `MaterialPropertyBlock` only in the Built-in RP or for explicit instancing (URP/HDRP: an MPB breaks SRP Batcher and GPU Resident Drawer compatibility) |
| `Camera.main` | Cached inside the engine since 2020.2, but without a managed cache in 6.6: each read is a native lookup | Cache the reference where it is read per object or per loop iteration, and refresh it when the main camera can change ([when](unity-api-calls.md#find-and-cache-objects-and-components)) |
| Deep chained `transform` access | Each level's property call has cost | Cache the `Transform` reference on hot paths; for bulk position read/write use `Transform.GetPositionAndRotation` or the jobs TransformAccessArray, which is not automatically faster (below) |
| `GetComponent<T>()` for a missing component | Allocates in the Editor | `TryGetComponent(out T c)`; it saves only that Editor allocation |
| `FindObjectsOfType<T>()` | Obsolete in 6.6, as are the `FindObjectsByType` overloads that take a `FindObjectsSortMode` | `FindObjectsByType<T>()` or `FindObjectsByType(Type, FindObjectsInactive)` |
| `Animator.parameters` | Returns an array | `parameterCount` + `GetParameter` |
| `Renderer.sharedMaterials` | Returns an array | `GetSharedMaterials` |

- **Every Unity API that returns an array copies it on each access**: when you must read one, cache it in a local before the loop. Hoist `Input.touchCount` out of the loop condition.
- **Position copies to many Transforms**: a Burst `IJobParallelForTransform` was slower than a plain main-thread loop over flat root Transforms at 100, 1,000 and 10,000 objects on IL2CPP Master, and at 100 and 1,000 on Mono; at 10,000 on Mono it was 12% faster (Windows x64 players, positions only; [numbers](../../numbers/garbage.md#copying-positions-to-transforms)). Another test, in 6000.7.1f1 players with 10,000 root objects, had the job at half the loop's time on Mono and at the same time on IL2CPP: [many Transforms](jobs-engine-apis.md#many-transforms).
