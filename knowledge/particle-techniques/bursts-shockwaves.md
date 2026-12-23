# Radial bursts, directional bursts and shockwaves

Unity 6.7. Use for explosions, splashes, impacts, spawn/reward pops and telegraphs.

**Radial**: rates zero, one burst at t=0, Sphere/Circle Shape, outward Start Speed, bounded variation, World space. Use Hemisphere against a surface. Burst Spread creates even spokes; Random gives irregular clustering. Add drag for an explosive start that settles, rather than high constant outward speed forever.

**Directional**: orient Cone/Hemisphere axis to the impact normal or travel direction. Narrow cone + stretched billboards = sparks; broad cone + gravity = droplets. Align direction, geometry and material streak axis; an elongated texture alone doesn't determine particle velocity.

**Ring**: use one ring mesh/card when a continuous wave is required; a Circle emitter creates separate particles. Suggested 2 m stylized contact ring: 0.3 s lifetime, diameter multiplier keys (0,0.05), (0.2,0.5), (1,1); alpha (0,1), (0.6,0.6), (1,0). Set final diameter from gameplay scale; optional erosion breaks a perfect circle. Contracting variants reverse growth for suction/charge.

**Shockwave**: synchronize the expanding ring with a low-contrast dust ring and optional refractive shell. Geometry controls silhouette; distortion controls scene displacement. Disable distortion first for low quality. Keep visual radius aligned with the authoritative telegraph when the wave communicates danger.

Vary angular coverage for wall hits, squash the ring to an ellipse for oblique perspective, replace soft cards with stepped sprites for anime/pixel art. Reject a wave that looks circular only from the preview camera. [Meshes](../particle-authoring/meshes.md), [quality](../particle-authoring/quality.md).

Sources: [Emission](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysEmissionModule.html), [Shape](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html), [explosion breakdown](https://danielilett.com/2022-03-05-tut5-23-botw-bomb/).
