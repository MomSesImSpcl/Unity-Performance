# Snow, blizzards, hail and dust storms

ID: fx.storm. Family: weather. Keywords: wind, sandstorm, falling snow, flurry, storm cloud, tornado. [Conventions](reading-recipes.md); suggested camera-local 10×6×10 m volume, camera at character height. Assets: snowflake/soft fleck, dust mask, optional ice mesh.

Box volume follows camera, living particles World space. Suggested light snow: 40–100/s, life 2–4 s, Start Speed 0 with World-space Velocity over Lifetime Y -0.5 to -1 m/s (a Box emits along +Z), size 0.02–0.06 m, slow random Z rotation. Near layer has larger/slower flakes, far layer smaller/denser; keep brightness below gameplay targets. Alpha-blended material with Fade; low-frequency lateral Noise plus shared wind velocity.

Blizzard = stronger coherent sideways motion, reduced contrast/visibility through scene fog plus denser bounded flakes. Do not create fog by simply adding hundreds of huge overlapping cards. Hail = small mesh/streaks, faster gravity, sparse near-ground bounces; sand/dust = warm irregular masks, lower altitude and ground-level flow. Tornado combines a funnel mesh with [vortex](../particle-techniques/orbit-vortex.md) particles and debris; the funnel silhouette need not be a dense cloud.

Spawn only where exposed; use region masks/roofs and avoid weather inside interiors. Wrap/reseed distant weather carefully on camera motion; clear when teleporting rather than drawing a trail across the world. [Rain](rain.md) provides the ground-contact pattern; do not query collisions for every distant flake.

Minimal/low: scene fog + sparse near flecks, no collisions. Medium: near/far layers; high/cinematic: supported GPU field, selected collisions and richer flake art. Inspect bounds and screen coverage, not just live count. Synchronized flakes → vary lifetime/size and noise field phase; camera-attached curtain → use World space. [Quality](../particle-authoring/quality.md), [flow](../particle-techniques/flow-turbulence.md).

Sources: [Noise](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysNoiseModule.html), [External Forces](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysExtForceModule.html).
