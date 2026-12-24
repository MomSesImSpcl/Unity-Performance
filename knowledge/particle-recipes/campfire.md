# Campfire, candle, torch and burning surfaces

ID: fx.campfire. Family: combustion. Keywords: flame, bonfire, fireplace, blue fire, burning ground. [Conventions](reading-recipes.md); suggested 1 m fire, camera 4–8 m. Shuriken layers; Built-in/URP/HDRP with matching materials. Assets: tapered flame mask/flipbook, soft smoke mask, streak; optional light.

Hierarchy `Fire/Flames,Smoke,Embers,Light`. Loop the emitters; keep independent times and fixed preview seeds.

- **Flames**: Cone radius 0.25 m, narrow angle, orient local forward upward; 25–45/s, lifetime 0.35–0.75 s, speed 0.5–1 m/s, size 0.3–0.6 m. World space for a stationary fire. Color keys (0,warm white), (0.25,yellow), (0.7,orange), (1,dark red), Fade alpha; size (0,0.5), (0.2,1), (1,0.05). Small sideways Noise, preserve upward flow. [Glow](../particle-authoring/urp-material-script.md) 1: at 4, with dense flames already at 2, the overlapping cards turned the base white; embers can take 4.
- **Smoke**: alpha-blended irregular sheet, 4–8/s, life 1.5–3 s, speed 0.3–0.6 m/s upward, size 0.4–0.8 m, PuffSize/Fade. Dark grey → lighter grey; no additive blend. Spawn slightly above the hot base.
- **Embers**: 2–5/s, life 0.5–1.5 s, small upward streaks, weak gravity/drag, orange → dim red, fade/shrink. Keep them sparse.
- **Light**: one bounded animated light near the fuel, not a light per ember. Optional low-strength heat haze above the source.

Stop emission to extinguish, let smoke finish, then pool. Moving torch: attached flame core Local, detached smoke/embers World; inspect inheritance and parent scale. Candle = one small flame mesh/card with minimal smoke; bonfire = broader irregular sources and slower smoke, not uniform scaling alone. Burning character/object uses [surface emission](../particle-techniques/surface-morph.md).

Low/minimal: flame + a few smoke cards, no refraction/light. High: evolving flipbook/lit smoke. Floating circles → improve flame silhouette/age erosion before increasing count. [Puffs](../particle-techniques/puffs-flipbooks.md), [cost](../vfx/particle-system-cost.md).

Sources: [Shape](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html), [Noise](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysNoiseModule.html), [Unity particle samples](https://github.com/UnityTechnologies/ParticleFeatures_2018.3).
