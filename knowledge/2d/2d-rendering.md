# 2D rendering and lights

URP 2D Renderer: sprites, tilemaps, 2D lights. 2D physics: [Physics colliders and 2D](../physics/physics-colliders-2d.md). Skeletal 2D: [2D animation](../animation/2d-animation.md).

## 2D lights

- **[2D]** 2D light cost is fill rate: one large light can cost more than several small ones. Keep light areas small.
- **[2D]** Keep the **Light Render Texture** scale in the 2D Renderer asset as low as the look allows; fewer pixels to light.
- **[2D]** Lights batch only when contiguous Sorting Layers share the same lighting setup. Keep the number of Sorting Layers and blend styles on screen low (switching between them costs), and check batches with the **2D Light Batching Debugger**.
- **[2D]** Few shadow-casting lights on screen: switching to draw shadows is not cheap.
- **[2D]** With normal maps, set the light's normal-map **Quality** to Fast, not Accurate.
- **[2D]** **Max Light Render Textures** / **Max Shadow Render Textures**: higher values are faster (up to a limit) but use more memory; tune per project.
- **[2D]** One **Global Light 2D** per blend style per Sorting Layer; use it as the base light.
- **[2D]** Use the 2D Renderer with **Render Graph**: it merges render passes and skips resources the frame doesn't use.

## Sprites and batching

- **[2D]** Dense-mesh or skinned sprites: keep the **SRP Batcher**. Full Rect quads or very-low-vertex sprites: dynamic batching (SRP Batcher off for them) is better; see the dynamic batching limits in [DrawCalls and batching](../rendering-engine/drawcalls-batching.md).
- **[2D]** Sprite **Mesh Type Tight**, refined with **Custom Outline** in the Sprite Editor, skips transparent pixels and cuts overdraw. Round or regular-polygon sprites (e.g. particle sprites): use the Polygon outline mode.
- **[2D]** Sprite resolution: PPU = screen height in pixels / (orthographic size × 2) at the closest zoom, slightly higher for skeletal sprites. Don't author above that; lower it where high resolution isn't visible (memory).
- **[2D]** Pack sprites that appear together into one Sprite Atlas, and check atlases with the **Sprite Atlas Analyzer** (Unity 6.3, Window > Analysis): page count, wasted texture space, compression.

## Tilemaps and Sprite Shape

- **[2D]** Scenes with many sprites: one **Tilemap Renderer** instead of many Sprite Renderers (each has overhead).
- **[2D]** Sprite Shape: enable **Cache Geometry** (shown when Edit Spline is on).
