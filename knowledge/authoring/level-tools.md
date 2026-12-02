# Level tools: ProBuilder, Polybrush, Splines, Terrain, Starter Assets

Open when: greyboxing or modelling in the Editor, painting meshes, laying out paths, sculpting terrain or adding a test character. Process: [level design process](level-design-process.md).

## ProBuilder

- Install from Package Manager; on URP/HDRP also import the matching support sample (materials), or shapes render wrong. Window: Tools > ProBuilder > ProBuilder Window.
- **Create**: New Shape (pick shape, pivot, size), New Poly Shape (draw an outline, extrude; good for floor plans). Primitives get a MeshCollider and a 1 m grid material.
- **Modes**: Object, Vertex, Edge, Face; bind shortcuts. A regular mesh needs ProBuilderize before editing.
- **Common actions**: Extrude, Bevel, Insert Edge Loop, Subdivide, Merge Objects, Mirror, Flip Normals (turn a box into a room), Conform Normals, Center Pivot, Freeze Transform, Set Trigger / Set Collider.
- **Smoothing groups**: new shapes are smoothed; turn Smooth off, then assign faces to numbered groups in the Smooth Group Editor. Faces in different groups get a hard edge.
- **UV Editor**: Auto mode (default) keeps tiling when you resize, enough for blockouts. Manual mode for unwrapping against a painted texture; render the UV template, paint it in a DCC, reuse it as the material's base map. UV2 (lightmaps) updates automatically; turn that off while editing heavy meshes and regenerate before baking.
- **Colour coding**: Vertex Colors palette, saved and shared team-wide. Sizes: Tools > ProBuilder > Dimensions Overlay.
- **Hand-off**: FBX Exporter package, GameObject > Export To FBX keeps exact sizes for artists. Static level MeshColliders: [cooking options](../rendering-engine/physics-colliders-2d.md).

## Polybrush

Tools > Polybrush > Polybrush Window. Modes: Sculpt (push/pull vertices), Smooth, Color (vertex colours), Texture (blend textures), Scatter (paint prefabs on a surface). Texture mode needs a blend shader from the package Samples for your pipeline: create a material from it, assign its textures, then paint.

## Splines (Unity 2022 LTS+)

- GameObject > Spline > Draw Splines Tool creates a `SplineContainer`.
- Components: **SplineInstantiate** (fences, trees, stones along the path), **SplineAnimate** (move a camera or object along it), **SplineExtrude** (tube mesh: pipes, ropes, cables).
- Code: `container.EvaluatePosition(t)` / `EvaluateTangent(t)` with `t` in 0..1 (world space, `float3`); `SplineUtility.GetNearestPoint` for snapping.

## Terrain

- GameObject > 3D Object > Terrain. Paint Terrain tools: Raise/Lower, Set Height, Smooth, Stamp, Paint Texture (Terrain Layers), Paint Holes; trees and detail (grass) painting.
- Terrain Tools package: extra brushes (noise, erosion) and heightmap import/export; build large worlds from neighbour tiles. Default brush sizes are large: lower them for small levels.
- Settings: heightmap resolution, Pixel Error, draw/detail distances, Draw Instanced.

## Starter Assets

- Free First Person / Third Person packs (Asset Store): CharacterController + Input System + Cinemachine. Open the `Playground` scene, or drop the player, input and camera prefabs into your level.
- Magenta materials: Window > Rendering > Render Pipeline Converter > Material Upgrade.
- CharacterController ignores forces and doesn't push Rigidbodies unless a script does (`BasicRigidBodyPush`). Tune move speed, sprint, jump height and gravity on the controller; record them on the metrics page.
- Tilemap levels (2D): [tilemap colliders](../rendering-engine/physics-colliders-2d.md).
