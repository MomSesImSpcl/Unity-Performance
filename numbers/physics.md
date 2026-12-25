# Numbers: physics, 2D physics, NavMesh agents

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Unity 6000.7.1f1, Windows x64 players, i7-5930K.

## Moving kinematic bodies

Rule: [moving bodies](../knowledge/coding/physics.md#moving-bodies).

- **Moving a Rigidbody**: in FixedUpdate with `Rigidbody.Move(position, rotation)`, which, when both change, halved the script cost of moving 1,000 kinematic bodies against `MovePosition` plus `MoveRotation` (0.15 vs 0.31 ms per step, 6000.7.1f1, i7-5930K, IL2CPP Release; 0.21 vs 0.38 ms on Mono Release; the simulation step stayed at 0.40 ms); never by writing `transform.position`.

## MeshCollider cooking

Rule: [colliders](../knowledge/coding/colliders.md#meshcollider-cooking).

- A clean 50,562-triangle mesh took 21-25 ms to cook on the main thread with any option set (6000.7.1f1, i7-5930K, IL2CPP and Mono Release); clearing `EnableMeshCleaning` and `WeldColocatedVertices` saved at most about 2 ms and no physics memory, and clearing every option cost 16% more physics memory (Mono Development).
- Eight meshes baked in an `IJobParallelFor` took 44.5 ms against 188 ms one after another on the main thread (4.2x; 6000.7.1f1, i7-5930K, IL2CPP Release; 5.4x on Mono Release).

## Friction types

Rule: [Friction Type](../knowledge/coding/physics-settings.md#friction-type).

- The manual calls it the most accurate and most expensive, but on 100 stacks of 10 boxes kept awake it was the cheapest and stable (0.70 ms per step, 6000.7.1f1, i7-5930K, IL2CPP Release); Two-directional cost 5-12% more and was as stable, One-directional let 86% of the boxes fall.

## 2D physics

Rule: [2D physics](../knowledge/coding/physics-2d.md).

- The separate Box2D v3 world API, [Physics Core 2D](../knowledge/coding/physics-core-2d.md), is the 2D physics pick: it stepped a 5,000-box pile in 0.71-0.87 ms against 34-35 ms and ran 1,000 raycasts in 0.66-0.83 ms against 19-20 ms for Rigidbody 2D with Box Collider 2D on GameObjects (IL2CPP Release, 6000.7.1f1, i7-5930K, High performance plan; 12 workers, 2.2-2.8 ms step on one).
- Physics 2D multithreading (`Physics2D.jobOptions.useMultithreading`) still took 24 ms per step (Mono Release).
- On 10,000 concave-outline tiles, no Composite (6000.7.1f1, i7-5930K, IL2CPP Release): 100 changed tiles cost about 40 ms in `ProcessTilemapChanges`, as much as building all 10,000, and a batch past the limit (1,001 tiles) 10x that; process edits at most once per frame.
- **Use Delaunay Mesh**: keep it off unless the Inspector's shape count drops for your outlines; on 10,000 tiles with concave custom outlines it changed neither the shape count nor build, edit or step time (6000.7.1f1, i7-5930K, IL2CPP and Mono Release).

## Unity Physics collision events

Rule: [collision events](../knowledge/coding/physics-contacts.md#unity-physics-entities-collision-events).

- **Unity Physics (ECS) collision events**: `ICollisionEventsJob.ScheduleParallel` pays off with many events or real work per event: 4,948 events per step took 38 against 89 µs for `Schedule` with a trivial body and 0.94 against 7.95 ms with about 1.6 µs of work each; 604 trivial events were 16-18% slower in parallel (Unity Physics 6.7.0, batch 32, IL2CPP player, CoreCLR alike, i7-5930K).

## NavMesh agents

Rule: [NavMesh](../knowledge/coding/navmesh.md).

- 5,000 `NavMeshAgent`s on open ground took 3.3 ms per frame with Obstacle Avoidance None, 12.3 ms with Low and 15.6 ms with High (1,000 agents: 0.7, 2.1, 2.9 ms; 6000.7.1f1 IL2CPP player, CoreCLR within 15%, i7-5930K, no garbage).
- **Thousands of agents on open ground**: [Nebukam ORCA](https://github.com/Nebukam/com.nebukam.orca) 2.0.1 (MIT, Burst jobs) avoided and moved 5,000 agents for 0.72 ms per frame, 1,000 for 0.21 ms, Transform writes included.
