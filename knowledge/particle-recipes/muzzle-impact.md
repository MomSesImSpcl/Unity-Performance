# Muzzle flashes, tracers, ricochets and surface impacts

ID: fx.combat-impact. Family: combat. Keywords: bullet hit, metal spark, stone chip, wood splinter, shield hit. [Conventions](reading-recipes.md); suggested 0.3 m muzzle and 0.5 m impact, camera 3–10 m. Assets: flash/star, streak, puff, fragment mesh; optional decal.

Muzzle: attached Local flash quad/mesh, burst 1–2, life 0.04–0.08 s, sharp core with Flash alpha; use alternating bounded rotation/shape, not a long smoke-like flame. Small World-space smoke puff starts after flash, life 0.3–0.7 s, low alpha. Audio/light requested once per shot; camera/exposure must preserve aiming visibility.

Tracer: line or fast streak with explicit start/end from gameplay; it is not the collision authority. A bullet travelling too fast to see can use a short delayed line segment rather than frame-dependent particle collision.

Impact: root's local forward (+Z) on the normal ([Axes](../particle-authoring/axes-units-defaults.md)), World space, narrow cone. Metal = 6–12 streaks, speed 2–6 m/s, life 0.1–0.4 s, gravity, bright to orange Fade. Stone = 3–6 chips plus 2–4 muted puffs, life 0.3–0.8 s. Wood = a few elongated splinters with 3D spin. Shield = colored ring and brief ripple, not material debris. Use gameplay hit normal/material to pick the recipe; [secondary emission](../particle-techniques/secondary-emission.md) handles decorative particle contacts.

Pool flash and impact separately so a reused weapon doesn't erase world-space hit tails. Hundreds of impacts per second: [one shared system per layer](../vfx/particle-system-cost.md#hundreds-of-small-hits-bullet-impacts-one-shared-particle-system-per-layer) instead of a pool. Decals need their own capped lifetime/renderer support. Minimal/low omit decals/light and use one flash+puff; high adds supported lighting and selected fragment collision. Dull sparks → fix initial directional velocity and life before adding bloom; incorrect orientation → verify cone local axis. [Quality](../particle-authoring/quality.md).

Sources: [Renderer](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysRendererModule.html), [Collision](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysCollisionModule.html).
