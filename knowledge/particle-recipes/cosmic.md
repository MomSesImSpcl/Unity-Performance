# Stars, nebulae, galaxies, accretion disks and aurorae

ID: fx.cosmic. Family: space. Keywords: starfield, comet, meteor, black hole, planetary ring, solar flare, cosmic dust. [Conventions](reading-recipes.md); suggested stylized 10 m display viewed from 15 m, not astronomical physical scale. Assets: small star masks, ribbon/annulus meshes, low-frequency colored noise.

Starfield: sky/background texture or sparse far particles with bounded brightness; preserve parallax intentionally. Suggested local display 100–300 long-lived tiny sprites, seeded positions, no per-frame regeneration; use a shader/instanced field for larger scale. Shooting stars/comets use a short bright head + world-space tapered trail; meteors add [projectile impact](magic-projectile.md).

Galaxy/planetary ring: annulus mesh and stable seeded point distribution, asymmetric density arms, slow orbit; a transparent disc supplies broad color, particles supply bright detail. Nebula/clouds: a few controlled mesh/volume layers with internal depth cues; giant alpha cards can saturate fill rate. Solar flares/wind = directed ribbons and sparse curved streaks, not an isotropic explosion.

Black hole: dark occluding center + luminous accretion disk/ring + controlled lens/distortion shader. Decorative particles orbit with a safe inner capture radius. This is an artistic approximation; it is not physically accurate gravitational lensing. Aurora: vertically draped ribbon meshes, UV/color bands moving along them, soft bounded noise, additive/alpha appropriate to scene.

Keep camera-relative/floating-origin transforms consistent; do not let tiny particles occupy real astronomical distances. Minimal/low uses background/mesh patterns; high adds supported GPU points/volume/refraction with explicit budget. Reduce flashes and retain gameplay contrast. Repetitive spiral → vary density/phase rather than randomizing position every frame. [Orbit](../particle-techniques/orbit-vortex.md), [quality](../particle-authoring/quality.md).

Sources: [Shape](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html), [Velocity](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVelOverLifeModule.html), [shader shapes](https://thebookofshaders.com/07/).
