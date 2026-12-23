# Pixel-art landing dust and 2D effect adaptation

ID: fx.pixel-2d. Family: 2D/stylized. Keywords: sprite particles, hand-drawn smoke, cartoon impact, orthographic, parallax, sprite edge. [Conventions](reading-recipes.md); suggested 16 pixels/unit character art, 0.5 m landing puff, orthographic camera with matching pixel density. The PPU is an example, not a project default.

Assets: project-owned 4–6 frame dust sheet with identical cell size/pivot, limited palette, point-filtered texture. Shuriken Sprite/Grid Texture Sheet Animation or a small animated SpriteRenderer; compatible unlit sprite/particle material. Match sorting layer/order and renderer features. URP 2D lighting requires compatible sprite targets/materials; do not assume a 3D Lit particle shader consumes 2D lights.

Landing: two outward puffs on the ground, burst 2–4, life 0.2–0.4 s, size tied to pixel density, horizontal speed 0.3–0.6 m/s, little/no Z motion, step through frames at an authored cadence. Use shape changes rather than soft alpha fading; last frame empties/dissolves in palette. Small debris pixels can travel on fixed discrete arcs. Ordinary smooth noise and bloom break pixel identity.

Hand-drawn/cartoon: larger silhouettes, faster squash/stretch, a few frame-timed impact stars/speed lines. 2.5D/parallax: separate depth layers with controlled relative drift, not arbitrary 3D rotations. Sprite-body/edge emission uses Shape Sprite/SpriteRenderer or a sampled mask; persistent attachment needs more than Local space if source deforms.

Gameplay landing contact supplies position, normal, size and event once. Clear before reuse and avoid long trails bridging teleports. Minimal/low: one short sprite animation; high: more authored frames/layers rather than millions of dots. Shimmer → inspect camera snapping, reference resolution, subpixel motion, filter and compression; different PPU between textures changes apparent size. [2D art pipeline](../2d/2d-art-pipeline.md), [quality](../particle-authoring/quality.md).

Sources: [Texture Sheet Animation](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTexSheetAnimModule.html), [Renderer](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysRendererModule.html).
