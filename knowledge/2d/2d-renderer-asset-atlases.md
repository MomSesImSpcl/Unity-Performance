# 2D Renderer asset settings and sprite atlases

2D light cost, batching, PPU: [2D rendering and lights](2d-rendering.md).

## Renderer 2D asset

- **[2D]** **Depth/Stencil Buffer**: disable to gain performance, especially on mobile, if nothing needs it (Sprite Masks do).
- **[2D]** **Camera Sorting Layer Texture**: set Foremost Sorting Layer to Disabled if no custom shader reads `CameraSortingLayerTexture`; that skips the color buffer capture. **Downsampling** lowers the texture's resolution: 2x Bilinear (half), 4x Box or 4x Bilinear (quarter); None keeps full resolution.
- **[2D]** **Post-processing Enabled** off when unused: Unity leaves its passes, shaders and textures out of the build.
- **[2D]** **Default Material Type** (material for new sprites): Unlit (`2D/Sprite-Unlit-Default`, 2D lights don't affect it) or Lit (`2D/Sprite-Lit-Default`).
- **[2D]** Defaults: light Render Scale 0.5 (of screen resolution), Max Light Render Textures 4, Max Shadow Render Textures 1.
- **[2D]** **HDR Emulation Scale** (platforms without HDR): set to the combined maximum light brightness; reduce it if bands of lit color show.

## Sprite Atlas organization

- One atlas per set of sprites used at the same time, e.g. one per scene, so Unity doesn't load unused sprites.
- Separate atlases by compression need (detailed characters vs. less-detailed environment) and for frequently vs. infrequently used sprites.
- With the SRP Batcher the draw call count may not drop, but performance still improves by a similar amount. The separation above keeps Unity from sending several atlases in one draw call.
- Atlas V1 (Unity 2022.2 and earlier) assets: upgrade to V2.

## Variants and late binding

- **Variant atlas**: Type Variant with a Master Atlas; same sprites, lower resolution through Scale (0.5 gives half the width and height). By default parent and variant are both in the build and Unity picks one randomly; control it with `SpriteAtlas.GetSprite`, manual loading, or Include in Build off on the parent. Both off: sprites are invisible.
- **Late binding**: turn Include in Build off and load the atlas yourself in `SpriteAtlasManager.atlasRequested` (handler gets the name and a callback; pass the atlas to `callback(atlas)`). Load from Resources or an AssetBundle. Put the atlas and its sprites in the same bundle to avoid duplicates. An atlas in a bundle with Include in Build on loads automatically.
- Use cases: a lower-resolution variant by hardware, or a sprite set only when a later level needs it.

## 2D Profiler (Sprites)

- Sprite Count includes culled sprites, Sprites rendered excludes them: a large gap means many loaded sprites are not rendered. Same for SpriteAtlas Count (loaded, used or not) vs. SpriteAtlases rendered.
- Low **Usage %** on an atlas or texture: wasted texture space; analyze it with the Sprite Atlas Analyzer.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/unity2d/2d-urp/2drenderer-data-overview, https://docs.unity.com/en-us/engine/6000.6/manual/unity2d/sprite/atlas, https://docs.unity.com/en-us/engine/6000.6/manual/unity2d/sprite/atlas/atlas-introduction, https://docs.unity.com/en-us/engine/6000.6/manual/unity2d/sprite/atlas/master-variant-sprite-atlases, https://docs.unity.com/en-us/engine/6000.6/manual/unity2d/sprite/atlas/load-sprite-atlas-spriteatlasmanageratlasrequested, https://docs.unity.com/en-us/engine/6000.6/manual/unity2d/sprite/profiler-2d
