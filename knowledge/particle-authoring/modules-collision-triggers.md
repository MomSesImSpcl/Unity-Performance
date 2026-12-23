# Collision and Triggers

Unity 6.7; `ps.collision`, `ps.trigger`. Cosmetic collision must not decide damage, pickups or server authority. [Cost](../vfx/particle-system-cost.md) remains authoritative.

**Collision**: Planes use transform-defined surfaces; World queries 2D or 3D colliders. Dampen removes speed, Bounce reflects it, Lifetime Loss ages particles on hit. Min/Max Kill Speed removes particles after collision. Radius Scale changes the test radius; Visualize Bounds reveals the approximation. Collides With filters layers; Enable Dynamic Colliders includes moving geometry; Max Collision Shapes limits candidates. Medium and Low Quality use a voxel cache that only suits static colliders; moving ones need High. Voxel Size trades accuracy against cache memory.

Enable Send Collision Messages for `OnParticleCollision(GameObject other)`. A callback is not one callback per particle; retrieve contacts with `GetCollisionEvents(other, cachedList)` and use contact intersection/normal for oriented sparks, splashes or marks. Pre-size/reuse lists. Thin surfaces and fast particles can miss; use gameplay raycasts for authoritative bullet hits. Collision sub-emitters can handle decorative impacts without a script.

**Triggers**: assign colliders in the module; choose Ignore, Kill or Callback separately for Inside, Outside, Enter and Exit. Callback fills a list available inside `OnParticleTrigger()` via `GetTriggerParticles(ParticleSystemTriggerEventType.Enter, cachedList)`. Change those particle structs and call `SetTriggerParticles` to apply edits. A Rigidbody's `OnTriggerEnter` is a different API.

Collider Query Mode Disabled avoids extra collider information, One supplies the first collider, All supplies all overlapping colliders. Radius Scale and Visualize Bounds help align the apparent event with the graphic; compare actual callbacks rather than trusting transparent texture edges. Inside callbacks every frame cost more than an Enter-only cosmetic event.

Rain: prefer a ground plane or masked surface emission for distant splashes; near-camera droplets may use collision + a single child burst. Dust: damp/kill at ground; debris: sparse bounces. Test 2D vs 3D mode, layers, dynamic colliders, high velocity and low frame rate. [Secondary emission](../particle-techniques/secondary-emission.md), [diagnostics](troubleshooting-runtime.md).

Sources: [Collision](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysCollisionModule.html), [Triggers](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTriggersModule.html), [trigger API](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticlePhysicsExtensions.GetTriggerParticles.html).
