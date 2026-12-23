# Splashes, fountains, bubbles, wakes and stylized liquids

ID: fx.liquids. Family: water/liquid. Keywords: droplets, drip, spray, river foam, boat wake, slime, ink, lava, acid. [Conventions](reading-recipes.md); suggested 1 m splash, camera 3–8 m. Assets: drop/streak, surface ring, foam mask; optional continuous stream mesh.

**Splash** root's local forward (+Z) on the surface normal ([Axes](../particle-authoring/axes-units-defaults.md)): Hemisphere/Cone burst 12–24, speed 1.5–3 m/s, life 0.3–0.7 s, gravity 1, small stretched billboards. Add 1 expanding surface ripple (0.4 s), 2–4 foam cards (0.5–1 s), Fade alpha. White-to-water-tint drops, no universal additive material. A crown mesh or flipbook supplies the connected initial splash silhouette.

**Fountain/jet**: continuous narrow Cone with physical arc. Derived constant gravity: apex time `vUp/g`, rise `vUp*vUp/(2*g)`; use project gravity and choose lifetime to cover the return. Speed/shape variation breaks identical arcs. Drips are sparse point emissions with a contact splash; use a mesh for continuous laminar water.

**Bubbles/underwater sediment**: slow upward velocity, small noise, alpha or refractive rim sprite, life 1–3 s; sediment drifts rather than rising identically. Match underwater lighting/tint; a Fresnel sphere costs more geometry than a rim card.

**Wake/propeller wash**: World-space surface foam, Rate over Distance, broadening size and fade; align streaks to travel, reset on teleport. Current transports old foam; Local space would glue it to the boat.

Slime/ink = thicker opaque/alpha mass, slower breakup; lava = mesh flow + emissive cracks + sparse embers; acid/magic = palette and bubbles, without changing collision authority. Low tier omits refraction/collision and uses authored impact sheets; high adds supported surface shading. [Burst](../particle-techniques/bursts-shockwaves.md), [lifecycle](../particle-authoring/lifecycle.md), [quality](../particle-authoring/quality.md).

Sources: [Shape](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html), [Collision](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysCollisionModule.html), [rain/water shading](https://danielilett.com/2020-05-19-tut5-7-urp-rain/).
