# 2D art pipeline: setup, sprite import, atlases, sorting [2D]

Open when: setting up a 2D project, importing sprites (PNG, PSD, Aseprite), packing atlases, or fixing draw order. Tilemaps and Sprite Shape: [2D tilemaps](2d-tilemaps-sprite-shape.md). Rigs and 2D lights: [2D animation and lights](2d-animation-lights.md).

Sprite resolution (PPU), Mesh Type, atlas checks, 2D light cost: [2D rendering](2d-rendering.md).

## Project setup

- Universal 2D template: URP with the 2D Renderer, Global Light 2D, orthographic camera, and the 2D packages (Animation, Aseprite and PSD Importers, Pixel Perfect, SpriteShape, Tilemap Editor and Extras).
- 2D Renderer Data: Default Material Type (Lit with 2D lights, Unlit without), Light Blend Styles, Camera Sorting Layer Texture (lets Shader Graph read the rendered layers, e.g. water reflection).
- Sizes: 1 unit = 1 m, player 0.5 to 2 units tall, tiles 1 unit. Orthographic Size is half the visible height. Perspective camera only for parallax by Z depth.
- Cinemachine 2D: Cinemachine Camera with Tracking Target, no Look At, Position Composer; Confiner 2D needs a Polygon or Composite Collider 2D bigger than the view.
- Pixel art: Filter Mode Point, Compression None, one PPU everywhere, Pixel Perfect Camera.

## Import

- Sprite Mode: Single, Multiple (sheets, tiles, 9-slice; slice in the Sprite Editor), Polygon (round or regular shapes, less overdraw).
- PSD Importer: use `.psb`, or switch a `.psd` to the PSD Importer in the Inspector (the default texture importer flattens layers). Layers become sprites; for characters enable Individual Sprites (Mosaic), Use as Rig, Use Layer Group (groups for swappable parts); Import Hidden Layers for swap variants; pick layers in Layer Management. Saving the file updates Unity.
- Aseprite Importer: drop `.aseprite` in; Tags (Idle, Walk) become animation clips, Slices mark parts; Unity 6 also builds Tilemap assets from Aseprite tilemaps.
- Sprite Editor: Custom Outline (tight mesh, less overdraw), Custom Physics Outline (keep it simple; Detect Holes adds shapes), Secondary Textures (normal map `_NormalMap`, mask map `_MaskTex`, read by 2D lights and Shader Graph), Skinning Editor (rigs), pivot and 9-slice borders.
- Secondary texture imports: Texture Type Normal map for normals, Default or Single Channel for masks.
- Sprite Libraries (category and label) drive Sprite Resolver swaps; atlases are for rendering. They work together, and with Addressables.

## Sprite Atlas

- Create > 2D > Sprite Atlas; add folders of base sprites only: their normal and mask maps pack into matching secondary atlases with their own compression (e.g. half-res normals).
- Pack sprites seen together; tiles and sprites with hard edges: Allow Rotation off, Alpha Dilation on, enough Padding.

## Draw order

- Sorting Layer decides first, then Order in Layer; equal values fall back to distance to camera (or the custom sort axis). Set Sorting Layers on placement; plan them with 2D lights in mind, keep them few and use Order in Layer within one.
- Top-down or brawler depth: 2D Renderer Transparency Sort Mode Custom Axis, Transparency Sort Axis (0, 1, 0); Sprite Sort Point Pivot with pivots at the feet.
- Multi-sprite characters: a Sorting Group on the root, or parts of two characters interleave.
- Sprite Mask: in Unity 6 any 2D renderer (tilemap, rigged character) can be the Mask Source; the masked sprite sets Mask Interaction. Unity 6.7 ships it as a built-in package (`com.unity.modules.spritemask`) that can be disabled.
