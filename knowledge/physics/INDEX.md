# Physics

Physics CPU cost: stepping, colliders, rigidbodies, queries, 2D physics. Open only the topics that match the task.

- [Physics](physics.md): fixed timestep, collision matrix, colliders, raycasts, rigidbodies
- [Physics colliders and 2D](physics-colliders-2d.md): MeshCollider cooking, BakeMesh, broadphase, NonAlloc, 2D queries
- [Rigidbody modes](physics-rigidbody-modes.md): CCD modes, sleeping, solver, moved statics
- [Physics stepping](physics-stepping-diagnosis.md): spiral of doom, manual simulation, query-only, Profiler counters
- [Collider choice](physics-collider-choice.md): shape cost, compound colliders, cooking trade-offs, broad phase, `PhysicsSceneLoadScope`, Friction Type, terrain collider
- [Contacts and moves](physics-contacts-moves.md): contact modification, `ComputePenetration`, missing trigger exits, `Rigidbody.Move`, `ICollisionEventsJob`, simulation threading
- [Rigidbody 2D](physics-2d-bodies.md): body type cost, `simulated` vs toggling colliders, tilemap collider regeneration, 2D Profiler counters
- [Physics Core 2D](physics-core-2d.md): the 2D physics pick; Box2D v3 API and components: definitions, batches, jobs, world settings, capacity, callbacks, profiling
