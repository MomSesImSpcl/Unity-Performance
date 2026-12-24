# Sub Emitters: secondary effects

Unity 6.7; `ps.subEmitters`. Each entry names a child system, a condition, inherited properties and Emit Probability. Build child configurations once; do not add another child every time a pooled effect plays.

- **Birth** emits from a parent particle through its lifetime; supports child emission rates and multiple bursts. Useful for rocket trails, moving sparks shedding smaller sparks, embers shedding smoke.
- **Collision** emits at cosmetic particle collisions; configure the parent's Collision module first. Use for droplets producing splashes.
- **Death** emits when a particle expires: firework shell to starburst, energy orb to puff. Killing/clearing a system during reuse is not a dependable way to request a gameplay impact.
- **Trigger** uses configured particle trigger interaction; test condition/callback configuration in the target version.
- **Manual**: call `TriggerSubEmitter(index)` for active parent particles, or the overload for selected particles; use direct child `Emit` if no parent-particle relation is needed.

Collision, Death, Trigger and Manual children support only a single emission burst; do not depend on rate-over-time or multiple bursts there. Set child Play On Awake off so it does not emit independently. Keep the assigned system in the effect's child hierarchy, as required by the API. Inherit Color/Size/Rotation/Lifetime/Duration only when intended; inherited lifetime shortens children by the parent's age. On Death nothing is left: with `InheritLifetime` no child survived (measured), so use `InheritNothing` or `InheritColor` there. Stop Actions do not run on sub-emitters. Velocity inheritance is configured through the child's Inherit Velocity module.

API setup: `sub.enabled = true; sub.AddSubEmitter(child, ParticleSystemSubEmitterType.Death, ParticleSystemSubEmitterProperties.InheritColor);`. `SetSubEmitterEmitProbability` controls sampling. Remove/reuse known entries during generation; avoid cycles in the parent/child graph.

Derived budget: P parents × eligible events/parent × probability × C child-burst particles, plus descendants. This is an expectation when probability <1, not a safe peak cap. Use probability 1, all parents colliding and overlapping lifetimes for conservative capacity tests. [Quality](quality.md), [fireworks](../particle-recipes/fireworks.md).

Sources: [Sub Emitters](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysSubEmitModule.html), [AddSubEmitter](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.SubEmittersModule.AddSubEmitter.html).
