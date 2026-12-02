# Decals, Line Renderer and Trail Renderer cost

Decal technique and fading: [URP settings](../rendering-engine/urp-settings.md). Batching in general: [DrawCalls and batching](../rendering-engine/drawcalls-batching.md). Decal setup: [Decals and materials](../authoring/shaders-decals-materials.md).

## Decals (URP)

- Decal Projectors do **not** use the SRP Batcher (by design, they use material property blocks). Reduce draw calls with **GPU instancing** instead: all decals must share one Material with **Enable GPU Instancing** on.
- Many decal looks, few materials: put the textures in one **atlas** and pick the part per projector with its UV offset properties. With instancing on, all instances of the four-decal atlas example render in one instanced draw call.
- The Decal Renderer Feature does not project onto **transparent** surfaces.
- A Decal Projector needs a Material with the Decal Shader Graph (`Shader Graphs/Decal`).

## Line Renderer

- One Line Renderer draws one continuous line. Separate lines need separate GameObjects, each with its own Line Renderer.
- It renders polygons with a width in world units, not pixel-wide strokes.
- It uses the same line algorithm as the Trail Renderer.

## Trail Renderer

- Points live for **Time** seconds and are spaced by **Min Vertex Distance**.
- **Corner Vertices** and **End Cap Vertices** add vertices to round corners and caps.
- The Width curve and Color gradient are sampled at each vertex, so accuracy is limited by the vertex count; more vertices can approximate a detailed gradient better.
- **Emitting** off stops adding points (pause and unpause trail generation). **AutoDestruct** destroys the GameObject after it has not moved for Time seconds.
- **Generate Lighting Data** builds normals and tangents, needed for Materials that use scene lighting. **Cast Shadows** Off avoids shadow casting for the renderer when a Light would otherwise shine on it. **Motion Vectors** Force No Motion turns off motion tracking for the renderer. These are the manual's option descriptions; their cost depends on the pipeline and platform, so measure.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/visual-effects/decals/renderer-feature-decal/decal, https://docs.unity.com/en-us/engine/6000.6/manual/visual-effects/lines-trails-billboards/rendering-lines/line-rendering-introduction, https://docs.unity.com/en-us/engine/6000.6/manual/visual-effects/lines-trails-billboards/rendering-trails/class-trail-renderer
