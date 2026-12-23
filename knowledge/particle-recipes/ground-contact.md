# Footsteps, landing dust, sliding and tire contact

ID: fx.contact. Family: environment interaction. Keywords: jump dust, mud splash, skid, wheel spray, snow burst, grass fragments. [Conventions](reading-recipes.md); suggested 0.5–1 m footprint/landing area, camera 3–8 m. Assets: dust puff, streak, surface-specific fragments; marks use decals/meshes.

Get one authoritative contact point, normal, surface type and intensity from gameplay/animation coordination. Pool a variant matched to material. Root at contact with local forward along the normal (`Quaternion.LookRotation(normal)`), because Hemisphere and Cone emit along +Z ([Axes](../particle-authoring/axes-units-defaults.md)); live dust World space. Do not spawn both from an animation event and a physics callback for the same footfall.

Footstep: Hemisphere burst 3–6, life 0.2–0.5 s, speed 0.2–0.7 m/s, size 0.1–0.25 m; surface tint, PuffSize/Fade. Landing: broader ring/hemisphere burst 8–16, life 0.3–0.7 s, speed 1–2 m/s, drag to settle, 2–4 small fragments. Pixel variant uses a few discrete frames; [pixel/2D](pixel-2d.md).

Sliding/tire dust: Rate over Distance for even placement, continuous low emission only while grounded and slipping; velocity away from travel, world-space tail, small noise. Tire smoke has longer lighter puffs; wheel spray uses [liquid drops](liquids.md); snow/sand creates muted low arcs, mud uses heavier opaque fragments. Grass fragments require silhouettes and restrained collision, not dust-colored circles.

Footprints/skid marks persist as surface geometry/decal with separate lifetime; particles are temporary motion. Stop on lost contact, clear on teleport, detach the tail when the host despawns. Scale density with measured contact intensity without changing gameplay traction.

Minimal: one sprite/flipbook; low: a few puffs; high: selected fragment collision and persistent marks. Dust hiding feet → reduce height, opacity and overlapping layers. Floating cloud → check contact normal and World space. [Burst technique](../particle-techniques/bursts-shockwaves.md), [quality](../particle-authoring/quality.md).

Sources: [Emission](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysEmissionModule.html), [Shape](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html).
