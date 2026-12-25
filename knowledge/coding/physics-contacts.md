# Contacts: contact arrays, one-way walls and conveyors, pushing out of overlaps, Unity Physics collision events

For code that works on contacts themselves. Ordinary hits and triggers: [physics](physics.md#hits-and-triggers).

## Many contacts: arrays instead of callbacks

For bulk or Jobs processing prefer contact arrays (`Physics.ContactEvent`: contiguous contact data; collisions only, no triggers). They beat callbacks only with `Physics.invokeCollisionCallbacks = false`, a global switch that stops every `OnCollision*` message; with the default both paths run and you pay for both. Per contact pair above no reporting (PhysX, Mono and IL2CPP release players, one Windows x64 desktop): `ContactEvent` with callbacks off about 0.4-0.6 µs, callbacks with reuse 0.6-2 µs, without reuse 3-5 µs.

- **Which colliders are reported**: only those with `Collider.providesContacts = true` or with a script on them or their Rigidbody that has `OnCollisionStay`; with only `OnCollisionEnter` or `OnCollisionExit`, stay contacts are missing. Set this up before the bodies touch: added to bodies that already rested on the ground, it reported nothing in our test, without an error.
- **How long the data is valid**: for code in the callback only during the callback. A job scheduled in the callback may read the array until the next simulation step: complete it at the start of the next `FixedUpdate`, not in the callback.

## Conveyors and one-way walls: contact modification

**Contact modification**: `Collider.hasModifiableContacts = true` sends that collider's pairs to `Physics.ContactModifyEvent` before the solver responds (target velocity for a conveyor, `IgnoreContact` for a one-way wall). The handler runs on PhysX worker threads, possibly several times per step: compare `colliderEntityId`/`otherColliderEntityId` with cached ids before looping contacts, allocate nothing (on Mono and IL2CPP a managed allocation takes the GC's global lock), write results to a thread-safe or per-call buffer and act on them in FixedUpdate.

## Pushing out of overlaps without a Rigidbody

**Depenetration without a Rigidbody** (kinematic controllers, spawn placement): gather candidates with `Physics.OverlapBoxNonAlloc` into a reused array, skip the own collider, call `Physics.ComputePenetration` per candidate and sum `direction * distance` into one correction. One of the two colliders must be a Box, Sphere, Capsule or convex Mesh collider; the pose can be hypothetical, so a move can be tested before it is applied. A summed correction can push into a third collider or the ground: check again after applying it. The reused array must hold the peak count of candidates: more are silently dropped.

## Unity Physics (Entities): collision events

`ICollisionEventsJob.ScheduleParallel` pays off with many events or real work per event: at about 5,000 events per step it took less than half the time of `Schedule` with a trivial body and about an eighth with about 1.6 µs of work each; about 600 trivial events were 16-18% slower in parallel ([numbers](../../numbers/physics.md#unity-physics-collision-events)). The parallel body must be thread-safe: writes keyed by `BodyIndexA` alone are not. Both calls do nothing, without an error, unless the simulation type is Unity Physics. Entities in general: [Entities](ecs.md).
