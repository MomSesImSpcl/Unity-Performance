# Physics steps and project settings: Fixed Timestep, manual simulation, broad phase, friction, Profiler

For changing how and when 3D physics steps, and for finding what a step costs. Queries, moving bodies, hits: [physics](physics.md). Auto sync, Layer Collision Matrix, solver iterations, sleeping and reused `Collision` objects are on that page too. `Time` values and hitches in scripts: [frame time](frame-time.md).

## Fixed Timestep and catch-up steps

- **Fixed Timestep**: default 0.02 (50 Hz); for games insensitive to precision, set 0.0333 and save a third of physics cost outright (Unity's e-book uses 0.035 for 30 fps on low-end devices: slightly above the frame time). **Never set it below the render frame time** (death spiral: multiple physics catch-up steps within one frame → more stutter → even more catch-up).
- **Smaller step vs larger step**: smaller is more accurate and stable but costs more CPU; larger costs less CPU but risks tunneling and jitter.
- **Spiral of doom**: on weak devices or an overloaded main thread, physics runs extra fixed steps to catch up; each extra step lengthens the frame and causes more steps next frame. Example from the manual: 35 ms of game logic with a 20 ms (50 Hz) Fixed Timestep might need two physics steps instead of one.
- **Detect it**: CPU Usage Profiler, Hierarchy view, **Calls** column of `Physics.Processing` / `Physics.Simulate`. 2 means two simulation calls in the last logical frame; a count close to 10 might indicate an issue. Fix by lowering simulation frequency (larger Fixed Timestep), then find the heavy frame that forced the catch-up (graphics cost counts too).
- **Maximum Allowed Timestep** (`Time.maximumDeltaTime`, default 0.3333 s; 0.1 s as an optional tuning value): caps the time physics simulates between two frames, and so how many catch-up steps run in one frame; lower values trade accuracy. Physics then runs slightly slower than real time instead of spiralling; the manual says to use it carefully, as the simulation can appear to slow down.

## Simulation mode: manual steps and games without physics

- **No physics in the game, only queries**: `Physics.simulationMode = SimulationMode.Script` and explicit `Physics.SyncTransforms()`. With no simulation step, Transforms you move are not pushed to the physics structures, so queries can use stale positions: call `Physics.SyncTransforms()` once per frame before the queries.
- **No 3D physics at all, queries included**: GameObject SDK None (Project Settings > Physics, Editor restart) lets Strip Engine Code remove the physics integration; every physics API stops working.
- **Manual stepping**: Simulation Mode = Script, set before any simulation runs, then you must call `Physics.Simulate(step)` with a fixed step (e.g. the Fixed Timestep value), not `Time.deltaTime`: a large variable step can be costlier and less accurate, and variable steps can cause tunneling or jitter. A variable step can also destabilize the simulation, above all in complex scenes or with very uneven frame times.
- **Multi-scene physics**: extra physics scenes (prediction, isolating a detailed character) cannot auto-simulate; enable each one's simulation from script. Scene loads started inside `using (new PhysicsSceneLoadScope(physicsScene))` put their colliders into that physics scene instead of the default one.
- **Simulation threading**: Project Settings > Physics has a choice between multi-threaded and single-threaded GameObject physics simulation (in the release notes of Unity 6.7; the setting is already stored by 6000.6.11f1); Unity gives no cost guidance for it.

## Broad phase

- **Broadphase**: for large, mostly flat worlds with many colliders, switch Project Settings > Physics > BroadPhase Type from Sweep and Prune to Automatic Box Pruning (grid computed for you) or Multibox Pruning (you set world bounds and cell count).
- Sweep and Prune (SAP) is the default and can give false positives in large flat worlds. Automatic Box Pruning suits large open worlds or many static or slow colliders; it has an initial grid build cost, and its grid upkeep can outweigh gains when many objects cross cells quickly, and a big runtime change of world bounds can spike. SAP is better for small dense scenes or many fast movers. If you time it, compare the broad phase time.

## Friction Type

Project Settings > Physics, no scripting API: keep Patch Friction (the default). The manual calls it the most accurate and most expensive, but on 100 stacks of 10 boxes kept awake it was the cheapest and stable; Two-directional cost 5-12% more and was as stable, One-directional let 86% of the boxes fall ([numbers](../../numbers/physics.md#friction-types)). The result depends on the game's own contacts.

## Profiler names and counters

- **Profiler task names**: `Pxs` = PhysX solver (joints, contact resolution); `ScScene` = scene update, broad and narrow phase, integration.
- **Physics Profiler counters**: Active Dynamic Bodies (not sleeping) vs Dynamic Bodies; Continuous Overlaps (overlaps solved with CCD); Physics Queries (raycasts, shapecasts); Colliders/Rigidbodies Synced (synced with Transforms); Broadphase Adds/Removes (colliders added or removed); Narrowphase Touches (collision events lost or new since the last frame); Static Colliders (colliders without a Rigidbody or ArticulationBody). 2D counters: [2D physics](physics-2d.md#profiler-counters).
