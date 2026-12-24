# Lasers, energy beams, tractor beams and scanning

ID: fx.beam. Family: science fiction. Keywords: plasma, laser, teleport beam, scan, charging station, energy core, warp. [Conventions](reading-recipes.md); suggested 5 m beam, camera 5–15 m. Assets: line/ribbon or cone mesh, tiling energy mask, endpoint spark.

Hierarchy `Beam/Core,Halo,Source,Impact`. Gameplay supplies current source, hit endpoint and contact normal; line/mesh connects them. Use a constant narrow core plus wider low-alpha halo, UV scrolling along beam, brief startup flash. Suggested core width 0.03–0.08 m, halo 2–3× wider; scale to camera and intended power, not a universal laser width.

Continuous endpoint: 8–15 sparks/s, life 0.1–0.3 s, outward cone along surface normal, small flash alpha. Add smoke/heat only on surfaces where meaningful. Stop beam immediately on release, let impact smoke drain. Cache arrays/materials and avoid allocating one object per segment per frame. Validate target liveness and coincident endpoints.

Tractor beam = cone/ribbon boundary + inward axial motes or helix, slower pulse; teleport column = vertical mesh, rising strips and one disappearance/reappearance event. Scan = moving thin plane/ring and surface shader intersection, not particles occupying an entire volume. Energy core/charging station = bounded [pulse/orbit](../particle-techniques/flash-glow.md) feeding toward a focal mesh. Warp/hyperspace = camera-relative streak field plus an optional full-screen pass, with comfort controls.

Minimal/low: one line and contact sprite, no scene-color sampling. High: supported distortion, dynamic lighting and secondary branches. Opaque-looking tube → reduce halo and separate core; oblique view vanishes → inspect ribbon alignment or use crossed planes/mesh consciously. [Implementation](../particle-authoring/implementation.md), [quality](../particle-authoring/quality.md).

Sources: [Line Renderer](https://docs.unity3d.com/6000.7/Documentation/Manual/class-LineRenderer.html), [Mesh](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Mesh.html).
