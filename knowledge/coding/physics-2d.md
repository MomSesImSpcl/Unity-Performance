# 2D physics: Rigidbody2D, Collider2D, tilemap colliders, or Physics Core 2D

For 2D games and 2D colliders. Read [physics](physics.md) first: `Physics2D` queries, layers, trigger exits.

## Which 2D physics

- **Physics Core 2D** (`Unity.U2D.Physics`, the separate Box2D v3 world API) is the 2D physics pick: it stepped a 5,000-box pile more than 30x faster with 12 workers (more than 10x on one) and ran 1,000 raycasts more than 20x faster than Rigidbody 2D with Box Collider 2D on GameObjects (IL2CPP; [numbers](../../numbers/physics.md#2d-physics)). Its bodies need no GameObject (mirroring them to Transforms adds a write pass), and porting is an API rewrite. How to use it: [Physics Core 2D](physics-core-2d.md).
- **Rigidbody 2D and Collider 2D** are the rest of this page, for projects that stay with them. `Physics2D.jobOptions.useMultithreading` does not close the gap.

## Bodies and moving colliders

- **[2D]** **Body type cost**: Dynamic costs most (collides with every type), Kinematic less (no forces or gravity; collides only with Dynamic unless Use Full Kinematic Contacts is on), Static least. Changing Body Type recomputes mass and re-evaluates every contact of the attached colliders at the next FixedUpdate, so its cost grows with contacts and colliders: avoid frequent flips (grab, ragdoll toggles).
- **[2D]** Continuous collision detection costs more CPU than Discrete; avoid Sleeping Mode Never Sleep.
- **[2D]** **Move the body, not the Transform**: never move an attached Collider 2D through its Transform or offset; move the Rigidbody 2D. Colliders on one body form a compound and do not collide with each other. Colliders without a Rigidbody 2D share one hidden static body.
- **Moving 2D colliders**: a single Collider2D moved or reconfigured at runtime gets its own Rigidbody2D with Body Type Static (cheaper to simulate); a group moved together goes under one parent Rigidbody2D instead of moving each GameObject.
- **[2D]** **Pooled or paused bodies**: `Rigidbody2D.simulated = false` keeps the body, its colliders and joints in memory, removes their contacts and hides the colliders from queries. Toggling single Collider 2D or Joint 2D components instead destroys and recreates their internal objects (memory and CPU).

## Tilemap colliders and custom outlines

- **[2D]** **Tilemap colliders**: add a TilemapCollider2D, set its Composite Operation to **Merge** and add a **CompositeCollider2D** (Geometry Type **Outline**) on a **Static** Rigidbody2D: the tiles become one continuous collider, smoother and slightly cheaper. **Use Delaunay Mesh**: keep it off unless the Inspector's shape count drops for your outlines; on 10,000 tiles with concave custom outlines it changed neither the shape count nor build, edit or step time ([numbers](../../numbers/physics.md#2d-physics)). Keep a collider per tile only when tiles are added or removed at runtime.
- **[2D]** **Tilemap Collider 2D regeneration**: tile changes are batched and shapes regenerated in `LateUpdate`; `TilemapCollider2D.ProcessTilemapChanges()` forces it now, `hasTilemapChanges` tells whether work is pending. Past **Max Tile Change Count** (default 1000) pending changes, all shapes regenerate. On 10,000 concave-outline tiles without a Composite, 100 changed tiles cost about 40 ms in `ProcessTilemapChanges`, as much as building all 10,000, and a batch past the limit (1,001 tiles) 10x that ([numbers](../../numbers/physics.md#2d-physics)); process edits at most once per frame. Composite Collider 2D **Generation Type Manual** regenerates only on `GenerateGeometry()`, not on every change.
- **[2D]** **Custom Physics Outline** (Sprite Editor): keep outlines as simple as possible; complex shapes cost performance. Higher Outline Detail and Detect Holes add vertices and shapes.

## Profiler counters

**[2D]** **Physics 2D Profiler counters** (Editor and development players only; readable with `ProfilerRecorder`): Transform Sync bodies and colliders should stay near zero (don't move physics objects through Transforms; reparenting also syncs); many contacts added in one frame cause spikes, removing them is cheap; continuous islands and joints are expensive; one collider can produce many shapes (`Collider2D.shapeCount`).
