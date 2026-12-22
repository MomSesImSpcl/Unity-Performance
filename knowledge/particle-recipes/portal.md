# Spiral portal, suction, summoning and teleport

ID: fx.portal. Family: magic/energy. Keywords: inward spiral, wormhole, summoning circle, teleportation, attraction. [Conventions](reading-recipes.md); suggested 2 m opening, camera 4–10 m. Assets: ring mesh, procedural vortex mask, streak; optional scene-color shader.

Hierarchy `Portal/Frame,Surface,Spiral,OpenCloseBurst`. Use a scrolling/eroding mesh for the continuous opening, Shuriken or supported VFX Graph 17.7 for orbit particles. A gameplay teleport does not require rendering a view into another scene; an actual view portal needs its own camera/rendering solution.

Spiral: Circle edge radius 0.9 m, rates 30–60/s, life 0.8–1.5 s, small 0.02–0.05 m streaks; Start Speed near zero, negative Radial and Orbital velocity around portal normal. Approximate one turn while moving toward a 0.1 m capture radius; fade/shrink at center. Use consistent Local space if the portal moves. [Parametric alternative](../particle-techniques/orbit-vortex.md) gives exact paths.

Surface: polar UV flow, dark colored body + bright uneven edge, slow erosion; halo stays lower contrast than rim. Open: 0.2–0.4 s expansion from center plus 8–12 sparks. Close: reverse radial intent, shrink surface and stop emission before tails clear. Gameplay owns activation/teleport timing; waiting for random decorative particles must not decide readiness.

Low/minimal: one animated ring/surface, sparse sparks. High: richer GPU strips, supported refraction and illumination. The inspected 2020 tutorial demonstrates millions of particles on its own hardware; those counts/FPS are not a Unity 6.7 budget. Avoid adopting them as defaults. Missing center → check winding/alpha and bounds; chaotic suction → isolate orbital/radial axes without noise. [Quality](../particle-authoring/quality.md).

Sources: [portal tutorial](https://danielilett.com/2020-06-14-tut5-8-urp-vfx-portal/), [Velocity](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVelOverLifeModule.html).
