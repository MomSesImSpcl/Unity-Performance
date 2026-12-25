## 3. Physics

| Setting | Recommendation |
|------|------|
| Fixed Timestep | Default 0.02 (50 Hz); for games insensitive to precision, set 0.0333 and save a third of physics cost outright (Unity's e-book uses 0.035 for 30 fps on low-end devices: slightly above the frame time). **Never set it below the render frame time** (death spiral: multiple physics catch-up steps within one frame → more stutter → even more catch-up) |
| Layer Collision Matrix | Uncheck every layer pair that never needs to collide — a zero-cost, high-payoff item |
| Colliders | No MeshCollider on dynamic objects (compose Box/Capsule/Sphere instead); convex MeshColliders are expensive too |
| Auto Sync Transforms | Deprecated (`Physics.autoSyncTransforms`): leave it off and sync explicitly with `Physics.SyncTransforms()`; avoids the sync storm of "change a Transform → immediately query physics" |
| Raycasts | Always pass a LayerMask and a maxDistance; batch them through RaycastCommand (see [engine-supplied batch job APIs](../coding/jobs-engine-apis.md#batched-queries)) |
| Rigidbody | Let resting objects sleep properly (don't wake them by applying a tiny force every frame); a static collider (no Rigidbody) moved occasionally: accumulate the changes and sync once before the physics step; moved often: add a kinematic Rigidbody (moved via `Rigidbody.position` / `rotation`) |
| Collision callbacks | keep `Physics.reuseCollisionCallbacks` enabled (the default; Project Settings > Physics > Reuse Collision Callbacks), else every `OnCollisionEnter/Stay/Exit` allocates a `Collision`; never keep a reused `Collision` after the callback; for bulk or Jobs processing prefer contact arrays (`Physics.ContactEvent`: contiguous contact data, valid only during the callback; set scripts and `providesContacts` before bodies touch). They beat callbacks only with `Physics.invokeCollisionCallbacks = false`, a global switch that stops every `OnCollision*` message; with the default both paths run and you pay for both. Per contact pair above no reporting (PhysX, Mono and IL2CPP release players, one Windows x64 desktop): `ContactEvent` with callbacks off about 0.4-0.6 µs, callbacks with reuse 0.6-2 µs, without reuse 3-5 µs |
| Maximum Allowed Timestep | `Time.maximumDeltaTime` (default 0.3333 s; 0.1 s as an optional tuning value) caps how many catch-up steps run in one frame (lower values trade accuracy: physics appears to slow down after a hitch) |
| Simulation mode | No physics in the game: `Physics.simulationMode = SimulationMode.Script` and explicit `Physics.SyncTransforms()`. No 3D physics at all: GameObject SDK None (Project Settings > Physics, Editor restart) lets Strip Engine Code remove the physics integration; every physics API stops working. Manual stepping: Script mode + `Physics.Simulate` with a fixed step, not `Time.deltaTime` (a variable step can destabilize complex scenes or very uneven frame times) |
| Solver iterations | Keep `Physics.defaultSolverIterations` low; raise `Rigidbody.solverIterations` only on the bodies that need accuracy |
| Manual sync | With auto sync off, call `Physics.SyncTransforms()` once before a batch of queries or `Rigidbody.position` reads that need moved Transforms, not per query |
| Cloth | Keep the cloth mesh's vertex count as low as still moves believably; Cloth collides only with Capsule and Sphere colliders (combine several for complex shapes) |

Colliders, cooking, broadphase and 2D: [Physics colliders and 2D](physics-colliders-2d.md). Contacts, depenetration, moves: [Contacts and moves](physics-contacts-moves.md).
