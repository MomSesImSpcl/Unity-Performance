# Physics and finding things nearby: raycasts, nearest target, in range, line of sight, hits, triggers, Rigidbody

Read this whole page before you write the code. It applies to code that finds the nearest enemy, checks what is in range or in sight, casts rays (shots, clicks, ground checks), reacts to hits and triggers (`OnCollisionEnter`, `OnTriggerEnter`), moves bodies (`Rigidbody`, `CharacterController`, platforms, projectiles, jumps, knockback) or adds colliders, in 3D and 2D. Projectiles, area damage and status effects on many objects: [many-object gameplay](many-object-gameplay.md) too.

## Nearest, in range, neighbours: physics query or own loop

- **What does a ray or a moving shape hit** (line of sight, bullets, clicks, ground): a [physics query](#queries-rays-overlaps-shape-casts). It finds colliders only.
- **Which objects are in range, and they have colliders**: an overlap query with a reused buffer, `Physics.OverlapSphereNonAlloc` in 3D, a `ContactFilter2D` overload in 2D ([queries](#queries-rays-overlaps-shape-casts)). Nearest: compare squared distances over the results; the buffer must hold all of them, or the nearest can be missing.
- **Which objects are in range or nearest, and you keep a list of them** (enemies, towers, pickups): one pass over their positions in an array, comparing squared distance, needs no collider. The cost is searches per frame × objects: a few searches against some hundred objects need nothing more.
- **Every object looks for its neighbours** (flocking, separation): that product is N². Use a uniform grid, the first choice before a quadtree or KD-tree, for moving objects a flat one rebuilt each frame by counting sort ([spatial grids](spatial-grids.md)); for thousands of objects do it in [Burst](burst-jobs.md).
- **Which of many objects are near one point** (the player, the camera), with a reaction only when that changes: `CullingGroup` with distance bands; its results are one cull late ([visibility](update-loops.md#visibility-for-many-objects)).

Overlap queries and an own loop over positions were not timed against each other.

## Queries: rays, overlaps, shape casts

- **Raycasts**: always pass a LayerMask and a maxDistance. Many per frame: batch them through `RaycastCommand`, overlap checks through `OverlapSphereCommand` ([engine batch jobs](jobs-engine-apis.md#batched-queries)).
- **Non-allocating 3D queries**: use the `NonAlloc` variants (`OverlapSphereNonAlloc`, `RaycastNonAlloc`, ...) for multi-result queries. [HARD RULE] The results buffer never grows: size it for the peak hit count, or hits are silently dropped. The 3D `NonAlloc` methods are current in 6.6 and 6.7; only the 2D ones are obsolete.
- **2D queries**: the `Physics2D` `*NonAlloc` methods (`RaycastNonAlloc`, `LinecastNonAlloc`, `CircleCastNonAlloc` and others) are `[Obsolete]` (a warning, not an error) and hidden from IntelliSense; one `RaycastNonAlloc` overload stays un-obsoleted for XR Interaction Toolkit. Use the overloads that take a `ContactFilter2D` plus a reused `List<T>` or array, e.g. `Physics2D.Raycast(origin, dir, filter, results)`. `PhysicsScene2D` also has `Raycast`/`Linecast` overloads that return a `NativeArray<RaycastHit2D>`: native memory allocated per call, dispose it unless its allocator is `Temp`.
- **Transforms moved before a query (3D)**: the physics structures get the new positions at the next physics step or at `Physics.SyncTransforms()`; until then queries use stale positions. Call `Physics.SyncTransforms()` once before a batch of queries or `Rigidbody.position` reads that need moved Transforms, not per query. `Physics.autoSyncTransforms` is deprecated (default false): leave it off; this avoids the sync storm of "change a Transform → immediately query physics".
- **A game without physics simulation** (Script mode) has no step that syncs, so it needs that call once per frame before the queries: [simulation mode](physics-settings.md#simulation-mode-manual-steps-and-games-without-physics).

## Moving bodies

- **Kinematic Rigidbody** (platforms, doors, anything a script moves): in FixedUpdate with `Rigidbody.Move(position, rotation)`, which follows the body's interpolation setting; setting `Rigidbody.position` / `rotation` teleports it, and never write `transform.position`. When position and rotation both change, one `Move` took about half the script time of `MovePosition` plus `MoveRotation` on 1,000 kinematic bodies ([numbers](../../numbers/physics.md#moving-kinematic-bodies)).
- **Dynamic Rigidbody**: move it in FixedUpdate with `AddForce` and `AddTorque`; set `linearVelocity` only for a sudden change such as a jump, not every physics step. Never write its `transform.position` either.
- A CharacterController collides only when moved with `CharacterController.Move`.
- **A static collider (no Rigidbody) that moves**: moved occasionally: accumulate the changes and sync once before the physics step (write the Transform once: that step takes it over, and only a query before it needs `Physics.SyncTransforms()`); moved often: add a kinematic Rigidbody and move it with `Rigidbody.Move`. Do not add a Rigidbody for an occasional move when the object needs no simulation.
- **2D**: move the Rigidbody 2D (kinematic: `Rigidbody2D.MovePosition` in FixedUpdate, or `MovePositionAndRotation` when both change), never an attached Collider 2D through its Transform or offset ([2D bodies](physics-2d.md#bodies-and-moving-colliders)).

### Fast bodies that tunnel through walls

**Collision Detection per body**: start every Rigidbody on Discrete (the default; the manual calls it the most performant, but fast bodies can tunnel). If fast bodies tunnel, try **Continuous Speculative** (static and dynamic colliders; the manual calls it often the best choice for CCD, generally balanced). Use **Continuous** when tunneling through static geometry persists. **Continuous Dynamic** is a last resort for critical fast body vs fast body cases; its cost grows with potential interactions. Apply the Continuous modes only to bodies that need them.

### Resting bodies and stacks

- **Sleeping**: a body sleeps when it moves slower than the Sleep Threshold (project-wide setting or `Rigidbody.sleepThreshold`). Sleeping bodies are left out of physics calculations; a collision or force wakes them. Pays off with many props that settle (destructibles, puzzles); less gain when bodies keep moving fast. Let resting objects sleep properly: don't wake them by applying a tiny force every frame.
- **Avoid needless `Rigidbody.WakeUp`**: continuously waking bodies removes the saving. Small persistent contacts or wrong sleep settings can also keep bodies awake: find them in the Physics Debugger (Window > Analysis > Physics Debugger; shows sleep state). Check state with `Rigidbody.IsSleeping`.
- **Solver iterations** (jittering stacks, joint stability: the manual's cases for a per-body override): keep `Physics.defaultSolverIterations` low; raise `Rigidbody.solverIterations` only on the bodies that need accuracy. It costs CPU for that body only; raising the global Default Solver Iterations affects every body.

## Hits and triggers

- **`OnCollisionEnter/Stay/Exit`**: keep `Physics.reuseCollisionCallbacks` enabled (the default; Project Settings > Physics > Reuse Collision Callbacks), else every one of them allocates a `Collision`. Never keep a reused `Collision` after the callback: its data is valid only inside that callback, so copy the values you need.
- **Trigger exits do not always arrive**: disabling or destroying a collider inside a trigger sends no `OnTriggerExit`, which leaves pooled objects counted as inside; [what to do where exits matter](spawning.md#colliders-trigger-exits-do-not-arrive). A disabled MonoBehaviour still receives trigger events; a deactivated GameObject does not.
- **The hit object does not destroy itself** inside a trigger or collision callback: it reports the hit, and its [owner releases or destroys it](spawning.md#the-owner-releases-or-destroys).
- **Which object was hit**: `CompareTag`, not `tag ==`, which builds a new string per read ([Unity API calls](unity-api-calls.md#calls-that-return-new-strings-or-arrays)).
- **Layer Collision Matrix** (Project Settings > Physics): uncheck every layer pair that never needs to collide — a zero-cost, high-payoff item. After disabling pairs, verify in the Physics Profiler module that broad phase pairs, narrow phase checks and active contacts drop.
- **Contacts in bulk or in jobs**: contact arrays (`Physics.ContactEvent`) beat callbacks only with `Physics.invokeCollisionCallbacks = false`, a global switch that stops every `OnCollision*` message, and report only colliders with `providesContacts` or a collision script: [contact arrays](physics-contacts.md#many-contacts-arrays-instead-of-callbacks).

## Colliders

- **Dynamic objects**: no MeshCollider; compose Box/Capsule/Sphere instead. Convex MeshColliders are expensive too, and a non-convex one cannot sit on a non-kinematic Rigidbody ([collider choice](colliders.md#which-shape)).
- **A MeshCollider for a mesh built at runtime** cooks the mesh on the main thread when it is added. Call `Physics.BakeMesh` first, ideally in a job, with the collider's cooking options, and leave the mesh unchanged afterwards, or it is cooked again without a message: [runtime meshes](colliders.md#meshcollider-for-a-mesh-built-at-runtime).

## 2D games

There are two APIs. Physics Core 2D (`Unity.U2D.Physics`, Box2D v3) is the 2D physics pick: it stepped a pile of 5,000 boxes more than 30x faster than Rigidbody 2D on GameObjects with 12 workers, more than 10x on one (IL2CPP). Its bodies need no GameObject (mirroring them to Transforms adds a write pass), and porting a project that uses Rigidbody 2D is an API rewrite ([which one](physics-2d.md#which-2d-physics)).

## Open only if

- you write 2D physics with Rigidbody 2D or tilemap colliders: [2D physics](physics-2d.md); with `PhysicsWorld`: [Physics Core 2D](physics-core-2d.md)
- you choose between collider shapes, cook meshes or use terrain or cloth: [colliders](colliders.md)
- you build a conveyor, a one-way wall or your own character controller, read thousands of contacts or use Unity Physics (Entities) collision events: [contacts](physics-contacts.md)
- you change Fixed Timestep or another physics setting, step physics yourself, use several physics scenes or read the Physics Profiler: [steps and settings](physics-settings.md)
- you cast hundreds of rays, check many overlaps or search many paths at once: [engine batch jobs](jobs-engine-apis.md)
- characters walk on a NavMesh: [NavMesh](navmesh.md)
