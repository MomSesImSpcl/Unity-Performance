# Healing aura, buffs, debuffs and area indicators

ID: fx.healing. Family: magic/status. Keywords: regen, aura, runes, enchantment, protective circle, poison status. [Conventions](reading-recipes.md); suggested 1 m character, camera 4–8 m. Assets: ring/rune, soft mote/star; optional mesh ribbon. Shuriken + mesh, any supported pipeline with matching material.

Hierarchy `Host/Aura/Ring,Motes,Orbit`; optional World-space ground seal is a separate owner. Ring follows host Local, horizontal near feet, slow bounded pulse. Do not parent it to a rotating bone if the intended orientation is world-horizontal.

Motes: Circle radius 0.4 m laid flat (emitter rotated -90° on X), Start Speed 0 and Velocity over Lifetime Y 0.5–1 m/s in World space, since a Circle only pushes outward in its plane; 8–15/s, life 0.6–1.2 s, size 0.03–0.08 m. Fade alpha, size (0,0.2), (0.2,1), (1,0); warm white → green/cyan palette. Local for orbiting attached motes; World for rising particles that leave behind a moving host. A healing pulse can burst 8–12 outward motes + 1 ring over 0.4 s.

Use a distinct readable silhouette for buff/debuff and team; color alone is insufficient. Poison status may fall/drip and erode rather than rise; enchantment follows the weapon surface; earth buffs use shard geometry. Ground telegraph radius is gameplay-controlled; keep its border clear and distinct from decorative sparks. Avoid opaque fog around feet that hides positioning.

Start/stop from status lifecycle, not every frame the health value changes. Stop emission on removal, drain tails, reset custom host transform and palette on pool reuse. Low/minimal: one ring/pulse; medium adds motes; high adds slow orbit and selected lighting. Aura trailing incorrectly → inspect simulation/custom space; wrong floor orientation → inspect root axes/parent. [Orbit](../particle-techniques/orbit-vortex.md), [quality](../particle-authoring/quality.md).

Sources: [Main](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysMainModule.html), [Velocity](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVelOverLifeModule.html).
