# Mobile-friendly waterfall

ID: fx.waterfall. Family: water. Keywords: cascade, toxic waterfall, foam, spray, falling liquid. [Conventions](reading-recipes.md); suggested 2 m wide × 5 m high fall, camera 8–15 m. Assets: UV-mapped strip mesh, tiling flow/noise, foam mask, soft mist; matching pipeline material.

Hierarchy `Fall/Sheet,BaseFoam,Spray,Mist`. Use a mesh shader for the coherent sheet, Shuriken for secondary spray/mist. Mesh UV follows flow downward; scroll two differently scaled noise layers, mask edges, retain a clear main stream. Optional depth intersection foam requires renderer depth support; mobile baseline can use manually placed foam.

- Sheet: stretch mesh to terrain, repeat UV along length, directional bright bands and bounded opacity. Avoid stacking several nearly full-screen transparent sheets.
- Foam: horizontal irregular cards/mesh at impact, looping soft motion, surface-matched white/blue-green palette; do not make a glowing solid disc.
- Spray: Cone/Hemisphere facing upward from base, 15–30/s, life 0.3–0.6 s, speed 1–2 m/s, size 0.03–0.08 m, gravity, Fade. Collision optional and limited to near layer.
- Mist: 3–8/s, life 0.8–1.6 s, size 0.4–0.8 m, slow outward/upward flow, PuffSize/Fade; alpha blended.

Loop independently with staggered particle ages. Scaling the fall changes mesh length/UV repeats and flight time; do not uniformly scale every speed/lifetime. Emit spray only at the actual base. Stop/restart near-camera layers without resetting the whole waterfall.

Minimal/low: one unlit scrolling mesh, foam mesh, a few puffs; medium adds spray; high adds supported refraction/lighting and dense mist. Preserve downward silhouette and base contact. Dark seams → inspect wrap and UV gutters; floating mist → correct flow direction; popping → include sheet displacement and spray in bounds. [Flow](../particle-techniques/flow-turbulence.md), [cost](../vfx/particle-system-cost.md).

Sources: [waterfall artist discussion](https://realtimevfx.com/t/waterfall-scene-made-with-the-help-of-shader-graph/11086), [Noise](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysNoiseModule.html).
