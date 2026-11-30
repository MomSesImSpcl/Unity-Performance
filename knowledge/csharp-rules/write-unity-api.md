## Unity API discipline [HARD RULE]

- Cache `GetComponent`, `Camera.main`, `Transform` and other references outside loops; never `Find*`, `FindObjectOfType` or `SendMessage` on hot paths.
- Use the NonAlloc physics family with pre-allocated buffers, `GetComponents(List<T>)`, `Mesh.GetVertices(List<T>)`, `CompareTag`, and `Input.GetTouch(i)`. Avoid `.tag`/`.name` reads.
- Hash `Animator.StringToHash` and `Shader.PropertyToID` once into `static readonly int`; set per-renderer values with `MaterialPropertyBlock` instead of `renderer.material` (which instantiates a material).
- No `Instantiate`/`Destroy` churn: use `ObjectPool<T>` with a `maxSize` cap, warm it during loading, clear references on release, and cover every return path. No synchronous `Resources.Load` on interaction paths.
- Thousands of objects with their own `Update`: move to a manager that loops over them once per frame.
