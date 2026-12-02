# 2D tilemaps and Sprite Shape [2D]

Open when: building 2D levels with tilemaps (Tile Palette, Rule Tile, AutoTile) or Sprite Shape splines, or fixing tile seams. Sprite import and atlases: [2D art pipeline](2d-art-pipeline.md).

Tilemap colliders and custom physics shapes: [Physics colliders and 2D](../rendering-engine/physics-colliders-2d.md). Tilemap Renderer vs many Sprite Renderers, Sprite Shape Cache Geometry: [2D rendering](../rendering-engine/2d-rendering.md).

## Tilemaps

- Packages: 2D Tilemap Editor and 2D Tilemap Extras (Rule Tile, GameObject Brush, custom brushes and tiles).
- GameObject > 2D Object > Tilemap > Rectangular, Hexagonal or Isometric creates a Grid with a child Tilemap (Tilemap + Tilemap Renderer). One Grid holds several tilemaps (ground, water, props) with one cell size; keep the tilemap count low and set each one's Sorting Layer.
- Window > 2D > Tile Palette > Create New Palette; drag sprites or a sliced sheet into it, saving the generated Tile assets to a folder.
- Tools: Select (S), Move (M), Brush (B), Box Fill (U), Picker (I), Eraser (D), Flood Fill (G), rotate `[` `]`, flip Shift+`[` `]`. Pick the Active Tilemap first. Brush Picks store favorite tiles, including rotated ones and GameObjects; Tilemap Focus shows only the selected tilemap.
- GameObject Brush paints prefabs (pickups, hazards) on the grid.
- Rule Tile: a list of rules, each a 3x3 neighbor matrix plus the sprite to use (arrow: neighbor must be this tile, X: must not). Borders and corners paint themselves. A Rule Override Tile reuses the rules with other sprites.
- AutoTile (Unity 6.1+): slice the sheet, create an AutoTile asset, add the sheet to Used Textures, paint the mask over each tile's filled area (tiles with equal masks are highlighted). Add a variant sheet and enable Random to break repetition.
- Lit tiles: a normal map and mask map with the same layout as the sheet, added as Secondary Textures on it.
- Code: `tilemap.WorldToCell(worldPos)`, `GetTile<T>(cell)`, `SetTile(cell, tile)`; `SetTiles` or `SetTilesBlock` for many cells at once; `RefreshTile` after changing a tile's data. Data per cell (soil, watered) lives in your own map keyed by cell.

## Seams and texture bleeding

- Smoothed (non-pixel) tiles show gaps from filtering: pack them in a Sprite Atlas with Allow Rotation off, Alpha Dilation on and Padding, or give sheet tiles extruded edges; a slight overlap between tiles hides the rest.
- Pixel art: Filter Mode Point, Compression None, Pixel Perfect Camera; no seams from smoothing.

## Sprite Shape

- Use it for organic terrain, hills, vines, roads; tilemaps suit grid levels, pixel art and buildings. Both can coexist.
- GameObject > 2D Object > Sprite Shape > Open or Closed Shape. The Sprite Shape Profile holds sprites per angle range (edges swap on slopes) and the Fill texture for closed shapes (Wrap Mode Repeat).
- Edit Spline in the Inspector: click to add points, Delete removes; Tangent Mode Linear, Continuous or Broken; snapping to the grid.
- Physics: add a Polygon or Edge Collider 2D; the controller keeps it in sync with the spline.
- Fill and edge materials accept Shader Graph sprite shaders. Runtime changes through `SpriteShapeController.spline` (`SetPosition`, `InsertPointAt`) regenerate the mesh, so change rarely; Unity 6 Custom Geometry scripts can edit the generated mesh.
