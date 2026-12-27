# Colliders: shape choice, compound colliders, MeshCollider cooking, runtime meshes, terrain, cloth

For choosing or creating colliders. Queries, moving bodies, hits: [physics](physics.md). 2D colliders: [2D physics](physics-2d.md).

## Which shape

- **Shape cost**: the manual's collider table goes from most to least performant: Sphere, Capsule, Box, convex MeshCollider, non-convex MeshCollider. It is general guidance per collider, tied to fit: use a convex MeshCollider only when primitives or compound colliders cannot approximate the geometry.
- **Non-convex MeshCollider**: only for static geometry needing precise surfaces. It cannot sit on a non-kinematic Rigidbody; a dynamic Rigidbody MeshCollider must be convex.
- **Compound collider** (several primitive colliders): cheaper than a complex MeshCollider on a dynamic object, costlier than one primitive. Use as few primitives as keep detection acceptable. Use it for complex shapes on dynamic objects, as an alternative to a costly convex MeshCollider, or for character hitboxes.
- **Terrain collider**: right in almost all cases. Large flat areas or low-accuracy collisions: give the collider a lower-resolution copy of the TerrainData, or a simplified mesh in a MeshCollider (accuracy loss).
- **Cloth**: keep the cloth mesh's vertex count as low as still moves believably; Cloth collides only with Capsule and Sphere colliders (combine several for complex shapes).

## MeshCollider cooking

- **Prebake Collision Meshes**: check it in Player Settings whenever possible.
- **MeshCollider cooking options**: keep the defaults (Everything enabled), also for meshes cooked at runtime. A clean 50,562-triangle mesh took 21-25 ms to cook on the main thread with any option set; clearing `EnableMeshCleaning` and `WeldColocatedVertices` saved at most about 2 ms and no physics memory, and clearing every option cost 16% more physics memory ([numbers](../../numbers/physics.md#meshcollider-cooking)). Any non-default option also needs a Read/Write mesh (a second copy of its data, see [assets memory](../rendering-engine/assets-memory.md)). **[PC]** keep `UseFastMidphase` on (faster PhysX 4.1 midphase).
- **What the options do**, per the manual: Cook For Faster Simulation often speeds simulation of complex, often-colliding meshes; Enable Mesh Cleaning gives more robust collisions and Weld Colocated Vertices fewer vertices to check; Use Fast Midphase can speed queries on some meshes but may reduce precision. The manual's extra cooking time did not show on a clean mesh.

## MeshCollider for a mesh built at runtime

**Runtime MeshCollider**: adding a MeshCollider to a new mesh cooks it on the main thread. Call `Physics.BakeMesh` first, ideally in a job across worker threads; a MeshCollider referencing that mesh with the same cooking options then reuses the baked data. It is cooked again if the mesh changed after the bake or the Transform is skewed, or has negative scale on a convex collider. In a player `BakeMesh` needs a Read/Write mesh. Eight meshes baked in an `IJobParallelFor` were done more than 4x faster than one after another on the main thread ([numbers](../../numbers/physics.md#meshcollider-cooking)).
