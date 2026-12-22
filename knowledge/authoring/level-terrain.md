# Terrain: sculpting, settings and cost

Open when: sculpting or painting terrain, adding grass, detail meshes or trees, or tuning terrain cost. Other level tools: [level tools](level-tools.md). LOD: [LOD](../rendering-engine/lod-mesh-lod-lod-group.md).

## Sculpting

- GameObject > 3D Object > Terrain. Paint Terrain tools: Raise/Lower, Set Height, Smooth, Stamp, Paint Texture (Terrain Layers), Paint Holes; trees and detail (grass) painting.
- Terrain Tools package: extra brushes (noise, erosion) and heightmap import/export; build large worlds from neighbour tiles. Default brush sizes are large: lower them for small levels.

## Cost levers

Unity gives no timings: measure frame time and triangle count on the target. Distances set too short show popping.
- **Per tile** (Terrain Settings): higher **Pixel Error** simplifies the generated mesh (cheaper, less faithful); **Base Map Dist.** sets where full splat texturing switches to a low-resolution composite; **Draw Instanced** renders the terrain instanced; Cast Shadows can be Off; ray tracing support and per-tile Reflection Probes blending cost performance. Higher heightmap, detail and texture resolutions cost memory and processing.
- **Details** (grass, detail meshes): **Detail Distance** culls them; **Detail Density Scale** (0-1) thins every detail with Affected by Density Scaling on, a lever per quality tier; **Detail Resolution Per Patch** trades draw calls against triangles (patches cull as a batch; Unity recommends 16, higher for sparse grass seen far away). Unity recommends instanced detail meshes (Use GPU Instancing); Vertex Lit meshes merge into one mesh with simple shading and an instance limit.
- **Trees**: Tree Distance, Billboard Start, Fade Length and Max Mesh Trees (beyond it every tree is a billboard) apply to Tree Editor trees; SpeedTree uses its LODGroup, per-LOD effect toggles and Wind Quality (higher costs more). Billboards get no point or spot light.
- **Runtime-created terrains**: keep one Terrain in a built scene so the terrain resources ship.
- **Collider**: TerrainCollider suits almost every case. For large flat areas or low-accuracy collisions, give it a lower-resolution copy of the TerrainData (ignore the Inspector warning about differing data), or a MeshCollider from a simplified mesh of the exported heightmap (Terrain Tools).

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/creating-environments/script-terrain/terrain-other-settings, https://docs.unity.com/en-us/engine/6000.7/manual/creating-environments/script-terrain/terrain-grass, https://docs.unity.com/en-us/engine/6000.7/manual/creating-environments/script-terrain/terrain-trees/class-tree/terrain-tree-performance, https://docs.unity.com/en-us/engine/6000.7/manual/creating-environments/script-terrain/terrain-trees/speed-tree/class-speed-tree-importer/speed-tree-importer-model, https://docs.unity.com/en-us/engine/6000.7/manual/creating-environments/script-terrain/terrain-runtime, https://docs.unity.com/en-us/engine/6000.7/manual/physics-section/physics-overview/collision-section/collider-shapes/terrain-colliders/introduction
