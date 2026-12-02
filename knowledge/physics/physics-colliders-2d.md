## Physics colliders, cooking, broadphase and 2D

Settings and stepping: [Physics](physics.md).

- **Prebake Collision Meshes**: check it in Player Settings whenever possible.
- **MeshCollider cooking options**: for meshes that already have clean triangles, clear `EnableMeshCleaning` and `WeldColocatedVertices` in `MeshCollider.cookingOptions` (keep them for procedural meshes built at runtime); keep `CookForFasterSimulation` on (the default: faster runtime collisions at the cost of cook time). **[PC]** keep `UseFastMidphase` on (faster PhysX 4.1 midphase).
- **Runtime MeshCollider**: adding a MeshCollider to a new mesh cooks it on the main thread. Call `Physics.BakeMesh` first, ideally in a job across worker threads; a MeshCollider referencing that mesh then reuses the baked data.
- **Broadphase**: for large, mostly flat worlds with many colliders, switch Project Settings > Physics > BroadPhase Type from Sweep and Prune to Automatic Box Pruning (grid computed for you) or Multibox Pruning (you set world bounds and cell count).
- **Non-allocating 3D queries**: use the `NonAlloc` variants (`OverlapSphereNonAlloc`, `RaycastNonAlloc`, ...) for multi-result queries. [HARD RULE] The results buffer never grows: size it for the peak hit count, or hits are silently dropped.
- **2D queries**: `Physics2D` has no `NonAlloc` methods; use the overloads that take a `ContactFilter2D` plus a reused `List<T>` or array, e.g. `Physics2D.Raycast(origin, dir, filter, results)`.
- **Moving 2D colliders**: a single Collider2D moved or reconfigured at runtime gets its own Rigidbody2D with Body Type Static (cheaper to simulate); a group moved together goes under one parent Rigidbody2D instead of moving each GameObject.
- **[2D]** **Tilemap colliders**: add a TilemapCollider2D, set its Composite Operation to **Merge** and add a **CompositeCollider2D** (Geometry Type **Outline**) on a **Static** Rigidbody2D: the tiles become one continuous collider, smoother and slightly cheaper. Enable **Use Delaunay Mesh** on the TilemapCollider2D for fewer, larger shapes. Keep a collider per tile only when tiles are added or removed at runtime.
- **[2D]** **Custom Physics Shape** (Sprite Editor): keep shapes as simple as possible; complex shapes cost performance.
