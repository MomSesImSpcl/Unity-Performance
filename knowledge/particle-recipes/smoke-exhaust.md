# Smoke, steam, ash and speed-driven exhaust

ID: fx.exhaust. Family: combustion/vehicles. Keywords: chimney, rocket, jet, thruster, cinders, engine. [Conventions](reading-recipes.md); suggested nozzle 0.3 m wide, camera 5–15 m. Assets: smoke flipbook, flame/streak mask, cone mesh for a coherent jet.

Hierarchy `Nozzle/Core,Plume,Embers`; core Local, detached plume World. Shuriken plus optional mesh shader; VFX Graph for dense distant exhaust on supported targets.

- **Core**: narrow cone mesh or short-lived particles, additive/emissive material; length/intensity responds to normalized throttle, not raw speed without clamping. Start life 0.08–0.2 s, 15–30/s, size 0.1–0.3 m; blue-white/orange at base, alpha dies quickly.
- **Plume**: Cone, 8–15/s, life 0.6–1.5 s, backward speed 1–3 m/s, start size 0.2–0.4 m, expanding PuffSize/Fade. Use inherited emitter velocity for detached momentum; small lateral Noise and drag. Steam = lighter alpha material and faster fade, not additive white glow.
- **Embers/ash**: sparse intermittent particles, contrasting shape, no dense smoke-colored streaks. Industrial/chimney smoke rises slowly with a long expanding tail instead of a directional engine jet.

Cache module/property handles. Update throttle, emission and cone scale without allocating new curves/materials. Smooth changes over time; zero throttle stops emission while tails remain. Derived constant-speed tail length ≈ speed × lifetime; acceleration and host movement affect the result. Teleport/reuse clears plume and trail history.

Low/minimal: one animated cone + a few puffs. High/cinematic: richer flipbook, selected lighting and heat haze; preserve silhouette at distance. Exhaust moving with the car → inspect World space and inheritance; jet stretching on camera motion → check stretched-billboard camera scale. [Motion](../particle-authoring/modules-motion.md), [quality](../particle-authoring/quality.md).

Sources: [Main](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysMainModule.html), [inherit velocity](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysInheritVelocity.html), [lifetime by speed](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysLifetimeByEmitterSpeedModule.html).
