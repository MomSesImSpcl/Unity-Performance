### 5. Hidden allocations in Unity APIs

| API | Problem | Replacement |
|-----|------|------|
| `Physics.RaycastAll` / `OverlapSphere` | Returns a new array each call | `RaycastNonAlloc` / `OverlapSphereNonAlloc` + a pre-allocated buffer |
| `GetComponents<T>()` | Returns a new array | The `GetComponents(List<T>)` overload that reuses a list |
| `Mesh.vertices` / `triangles` | Copies the whole array on every access | `GetVertices(List<Vector3>)` / the Advanced Mesh API |
| `gameObject.tag` / `name` | Allocates a string on every access | `CompareTag()`; cache the name |
| `Input.touches` | Allocates an array | `Input.GetTouch(i)` + `touchCount`, or the new Input System |
| `Animator.SetFloat("Speed", v)` | Hashes the string every call | `static readonly int SpeedId = Animator.StringToHash("Speed")` |
| `material.SetColor("_Color", c)` | Same as above + material instantiation | `Shader.PropertyToID` + MaterialPropertyBlock |
| `Camera.main` | Internally cached since 2020.2, but still has lookup semantics | Cache the reference at initialization (safe across versions) |
| Deep chained `transform` access | Each level's property call has cost | Cache the `Transform` reference on hot paths; for bulk position read/write use `Transform.GetPositionAndRotation` or the jobs TransformAccessArray |
