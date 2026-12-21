### 5. Hidden allocations in Unity APIs

| API | Problem | Replacement |
|-----|------|------|
| `Physics.RaycastAll` / `OverlapSphere` (3D) | Returns a new array each call | `RaycastNonAlloc` / `OverlapSphereNonAlloc` (current in 6.6) + a pre-allocated buffer; for many rays, batched `RaycastCommand` |
| `Physics2D.RaycastAll` / `OverlapCircleAll` (2D) | Returns a new array each call; the 2D `*NonAlloc` methods are obsolete in 6.6 | The overloads that take a `ContactFilter2D` plus an array, a `List<T>` or a `NativeArray` |
| `GetComponents<T>()` | Returns a new array | The `GetComponents(List<T>)` overload that reuses a list |
| `Mesh.vertices` / `triangles` | Copies the whole array on every access | `GetVertices(List<Vector3>)` / the Advanced Mesh API |
| `gameObject.tag` / `name` | Allocates a string on every access | `CompareTag()`, or `CompareTag(TagHandle)` with a handle from `TagHandle.GetExistingTag` taken once (can be faster); cache the name |
| `Input.touches` | Allocates an array | `Input.GetTouch(i)` + `touchCount`, or the new Input System |
| `GetOutputData` / `GetSpectrumData` (`AudioSource`, `AudioListener`) that return a `float[]` | Allocated a new array per call; compile errors in 6.7 | The overloads that fill a caller-supplied `float[]`, allocated once |
| `Animator.SetFloat("Speed", v)` | Hashes the string every call | `static readonly int SpeedId = Animator.StringToHash("Speed")` |
| `renderer.material.SetColor("_Color", c)` | Same as above; reading `renderer.material`/`materials` instantiates a material copy (`SetColor` on a shared material does not) | `Shader.PropertyToID`; `MaterialPropertyBlock` only in the Built-in RP or for explicit instancing (URP/HDRP: an MPB breaks SRP Batcher and GPU Resident Drawer compatibility) |
| `Camera.main` | Internally cached since 2020.2, but still has lookup semantics | Cache the reference at initialization (safe across versions) |
| Deep chained `transform` access | Each level's property call has cost | Cache the `Transform` reference on hot paths; for bulk position read/write use `Transform.GetPositionAndRotation` or the jobs TransformAccessArray. The job is not automatically faster: copying entity positions to flat root Transforms cost 29-30 ns per object from a main-thread loop on IL2CPP Master and 47-49 ns on Mono at 1,000 and 10,000 objects, against 41-43 ns at 10,000, 57-59 ns at 1,000 and 157-179 ns at 100 for a Burst `IJobParallelForTransform`: slower than the loop except on Mono at 10,000 (12% faster), so measure first (Windows x64 players, 6000.6.11f1, Entities 6.6.0, Burst 2.0.0, i7-5930K; no renderers, position only) |
| `GetComponent<T>()` for a missing component | Allocates in the Editor | `TryGetComponent(out T c)`; it saves only that Editor allocation |
| `FindObjectsOfType<T>()` | Obsolete in 6.6, as are the `FindObjectsByType` overloads that take a `FindObjectsSortMode` | `FindObjectsByType<T>()` or `FindObjectsByType(Type, FindObjectsInactive)` |
