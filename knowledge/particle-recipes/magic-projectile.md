# Magical projectile, fireball, ice shard and meteor

ID: fx.magic-projectile. Family: magic/combat. Keywords: spiral trail, poison bolt, fire spell, water spell, plasma projectile. [Conventions](reading-recipes.md); suggested 0.4 m core, camera 5–12 m, projectile lifetime owned by gameplay. Assets: core mesh, flame/energy mask, streak/ribbon, impact prefab.

Hierarchy `Projectile/Core,Flame,Orbit,Tail`; `Impact` is a separately pooled effect. Gameplay moves the root and supplies hit position/normal. Core/short orbit Local, long tail World; detach tail on impact instead of destroying it with the projectile.

Core: emissive mesh or alpha body + additive halo, avoid relying only on bloom. Flame: narrow backward Cone, 20–35/s, life 0.15–0.35 s, size 0.15–0.3 m, white/yellow → orange → red, shrink/Fade. Tail: world-space puffs or ribbon, 0.2–0.5 s, controlled drag; Rate over Distance for even spacing. Optional orbit uses [spiral](../particle-techniques/orbit-vortex.md) with one short turn over life, not random jitter.

Impact: trigger [explosion](explosion.md) once, scaled to spell role; damage comes from the hit event. Fire uses embers/smoke; ice uses shard meshes and frost puffs; poison uses alpha liquid mass + green/purple drift; wind uses thin arcs and low-opacity streaks; earth uses heavier fragments; water uses [splash](liquids.md). Meteor adds longer trail and broader ground dust, rather than a uniformly enlarged flash.

Low/mobile: core + short ribbon + simple impact, no orbit/refraction/light; high adds appropriate flipbooks, lighting and selected distortion. Clear histories on spawn/teleport, reset palettes/seeds on reuse. Tail dragged with projectile → check Local/World and detached ownership; unreadable white ball → reduce halo and retain colored silhouette. [Quality](../particle-authoring/quality.md), [lifecycle](../particle-authoring/lifecycle.md).

Sources: [Trails](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTrailsModule.html), [Velocity](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVelOverLifeModule.html), [explosion breakdown](https://danielilett.com/2022-03-05-tut5-23-botw-bomb/).
