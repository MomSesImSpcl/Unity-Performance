## 3. Physics

| Setting | Recommendation |
|------|------|
| Fixed Timestep | Default 0.02 (50 Hz); for games insensitive to precision, set 0.0333 and save a third of physics cost outright. **Never set it below the render frame time** (death spiral: multiple physics catch-up steps within one frame → more stutter → even more catch-up) |
| Layer Collision Matrix | Uncheck every layer pair that never needs to collide — a zero-cost, high-payoff item |
| Colliders | No MeshCollider on dynamic objects (compose Box/Capsule/Sphere instead); convex MeshColliders are expensive too |
| Auto Sync Transforms | Off (it's already off by default); avoids the sync storm of "change a Transform → immediately query physics" |
| Raycasts | Always pass a LayerMask and a maxDistance; batch them through RaycastCommand (see [engine-supplied batch job APIs](../jobs-burst-dots/batch-job-apis.md)) |
| Rigidbody | Let resting objects sleep properly (don't wake them by applying a tiny force every frame); moving static geometry needs a kinematic Rigidbody, not a bare Collider |
