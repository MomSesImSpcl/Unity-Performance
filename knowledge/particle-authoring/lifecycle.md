# Particle playback, completion and pooling

Unity 6.7. Cache root/child systems, renderers, lights and trail renderers at setup. One owner decides playback and return to pool. [Existing pooling policy](../coding/spawning.md) and [gameplay events](../authoring/vfx-gameplay-urp.md) apply.

**Acquire**: stop/clear particles and trails before moving. Set parent, pose, uniform scale, palette, quality and seeds. Reset lights, renderer state, emission rates, custom properties, callbacks and animation state changed by the previous use. Set `playOnAwake=false`; do not let `OnEnable` both configure and start the effect. Play independent layers explicitly when the hierarchy also contains sub-emitter-only children; those must not independently emit. `Play(true)` propagates playback to children.

**Stop**: `Stop(true, StopEmitting)` ends emission but lets living particles fade. `StopEmittingAndClear` is for cancellation/reuse, where immediate disappearance is intended. A looping child can keep the hierarchy alive forever. Duration is not the lifetime of the whole effect: delays, repeated bursts, sub-emitters and remaining trails extend it.

**Release**: use an owner completion check including all participating systems/trails (`IsAlive(true)` plus any separately managed TrailRenderer/VFX/light/animation tails). A root's `OnParticleSystemStopped` callback does not prove unrelated siblings are done. Test `Die With Particles=false` explicitly. Disable automatic Destroy/Disable actions that bypass the pool. Culling Mode Automatic pauses only looping systems offscreen, so default one-shots finish. Systems paused by script or by an explicit Pause mode may never finish; give those a bounded cancellation. One-shots whose length is known: keep the end time instead of asking every running effect each frame ([cost](../../numbers/particles.md#is-the-effect-over)).

**Moving hosts**: Local for attached cores/runes, World for detached smoke/sparks. Detach tail emitters when the projectile/character is removed, with their own lifetime owner. Clear before teleport and `TrailRenderer.Clear()` before reuse. Reparenting must not jump world particles. Custom simulation space references must be reassigned to the current host.

**Repeatability**: explicit child seeds and fixed-step `Simulate` support comparisons; deterministic visuals across platforms, frame rates or physics events are not guaranteed. Gameplay state must remain authoritative elsewhere. Avoid per-frame material/curve/list creation; vary cached properties and `EmitParams` instead.

Sources: [Stop](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.Stop.html), [IsAlive](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.IsAlive.html), [Main](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysMainModule.html).
