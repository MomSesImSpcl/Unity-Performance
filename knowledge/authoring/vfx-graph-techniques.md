## VFX Graph techniques: strips, sampling, flipbooks, collisions

Open when: building a VFX Graph with trails or ribbons, effects on a mesh or character, flipbook smoke, or baking Point Cache and SDF assets.

Basics: [VFX authoring](vfx-authoring.md). Cost and limits: [VFX data assets](../vfx/vfx-data-assets-hlsl.md).

**Particle Strips** (trails, ribbons, cables)
1. Use Initialize, Update and Output **ParticleStrip** Contexts. In Initialize set **Strip Capacity** (max strips) and **Particles Per Strip** (points per strip).
2. Strip attributes: `stripIndex` (which strip), `particleIndexInStrip` (unique position in the strip), `spawnIndexInStrip` (not unique: particles born on different frames can share a value).
3. One burst, many strips: `stripIndex = spawnIndex / particlesPerStrip`. Periodic bursts: store the Loop Index (e.g. in `texIndex`) in Spawn and use it as the strip index.
4. Output **Tiling Mode**: Stretch, Repeat Per Segment or Custom sets texture mapping along the strip.
5. A hidden parent system with **Trigger Event Rate** (GPU Event) can drive the strips; each point then takes wind, force and turbulence on its own.
- Templates: Strip Properties, Strip SpawnRate, Multi-Strip SpawnRate, Multi-Strip Single Burst, Multi-Strip Periodic Burst, Strip GPU Event.

**Sampling shapes**
- **Position (Mesh)** Block or **Sample Mesh** Operator (mesh sampling is experimental): Placement Mode Vertex, Edge or Surface. Texture: **Sample Texture 2D** with rejection by a threshold.
- Skinned character: add **Position (Skinned Mesh)** to a Context, expose a Skinned Mesh Renderer property on the Blackboard and connect it to the Skinned Mesh flow port, assign the renderer in the Inspector. Add a VFX Property Binder with a Transform in World space (set the Set Position Block to World too); in Unity 2021 LTS also a Mesh Transform Property Binder for the skeleton's base transform (not needed in 2022.2 or newer).

**Outputs, orientation, flipbooks**
- **Orient** Block: Face Camera, Fixed Axis, Advanced. Angular velocity (set in Initialize, update in Update) looks more natural than animating `angle`. `pivot` offsets the rotation center; animate it for petals that break away.
- Flipbook: Output UV Mode Flipbook; drive `texIndex` or use the Flipbook Block. Blend Frames smooths frames; motion vector blending allows fewer frames and slow motion.
- Six-way smoke: texture 1 RGB = top, left, right, A = bottom; texture 2 RGB = front, back, one extra map, A = optional emissive mask.
- Frames: render a sequence in Unity or a DCC tool, merge in the **Image Sequencer** (VFXToolbox), retime, play with the Flipbook Player Block.

**Collisions (Unity 6)**
- **Collision Shape** Block replaces the separate collider Blocks; chain several in one Context. New attributes: `hasCollisionEvent`, `collisionEventCount`, `collisionEventPosition`, `collisionEventNormal`.
- Decals on hit (if precision isn't a concern): collide with the camera depth buffer, trigger a GPU Event, pass position, color and size to a decal system, and compute depth normals to orient them.

**Baking assets**: Point Cache from Window > Visual Effects > Utilities > Point Cache Bake Tool (mesh or texture, Point Count, Save to pCache file). SDF from the SDF Bake Tool (mesh or prefab); Houdini exporters ship in VFXToolbox. Use the Point Cache or SDF Operator and Blocks (e.g. Conform to Signed Distance Field) in the graph.

Sources: https://unity.com/resources/creating-advanced-vfx-unity6 (p62-p78, p84-p85, p90-p91, p95-p96, p102-p106, p140-p145)
