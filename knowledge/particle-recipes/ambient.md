# Ambient dust, fog, leaves, pollen and fireflies

ID: fx.ambient. Family: atmosphere. Keywords: mist, light-beam dust, petals, insects, magical motes, distant flock. [Conventions](reading-recipes.md); suggested 5 m localized volume, camera 3–10 m. Assets: soft dust, leaf/petal sprite or low-poly mesh; fog belongs partly to scene lighting/volumes.

Box/volume birth, World space, loop. Dust/pollen blockout: 5–15/s, life 3–6 s, size 0.01–0.04 m, speed near zero, low-strength/low-frequency Noise and slow shared wind. Fade alpha. Use a subtle lit/masked response for dust in a light beam; additive glow everywhere makes ordinary dust look magical.

Leaves/petals: sparse broad birth area, gravity/downward velocity 0.2–0.6 m/s, 2–5 s life, bounded 3D tumble, sideways drift; non-symmetric sprite/mesh. Pivot offset and slow rotation sell flutter. A leaf sprite viewed edge-on can vanish; choose two-sided or mesh art deliberately.

Fireflies/magic motes: small core + halo, pulsed intensity/alpha with staggered phase, coherent looping drift. Keep each light optional/capped; sprite glow alone is usually enough. Birds/distant flocks need recognizable animated silhouettes or instanced meshes; a Particle System is a carrier, not flock behavior. Close interactive swarms may need dedicated agents rather than cosmetic noise.

Ground fog/clouds: first consider pipeline fog/volume or a controlled mesh; a few large alpha cards can dominate fill cost. Layer sparse low-contrast puffs only where silhouettes remain stable from the camera.

Minimal/low: local sparse volume and simpler art; high: lit dust, richer leaf animation, supported volume solution. Disable emission far away and avoid cycling huge full-scene bounds. Flat fog → inspect lighting and volume strategy; repetitive leaves → vary size/rotation/phase. [Flow](../particle-techniques/flow-turbulence.md), [quality](../particle-authoring/quality.md).

Sources: [Shape](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html), [Noise](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysNoiseModule.html).
