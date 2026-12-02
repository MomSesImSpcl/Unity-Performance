# VFX authoring: Particle System and VFX Graph

Open when: creating or editing a particle effect or a VFX Graph. Playing it from gameplay, Timeline and URP outputs: [VFX gameplay and URP](vfx-gameplay-urp.md).

Which system, Capacity, Bounds, cost: [Particles and VFX](../rendering-engine/particles-vfx.md). Attributes, GPU events, collisions: [VFX Graph data and events](../rendering-engine/particles-vfx-graph.md).

## Particle System (CPU)

- GameObject > Effects > Particle System. Main module: Duration, Looping, Start Lifetime/Speed/Size, Gravity Modifier, Simulation Space (World leaves particles behind a moving emitter), Play On Awake, Stop Action (Disable, Destroy, or Callback to `OnParticleSystemStopped`).
- Emission: Rate over Time or Distance, Bursts (one-shot: Looping off, one burst at 0). Shape: the volume or surface (mesh, sprite) particles start from, and their start direction.
- Over Lifetime modules change color, size, velocity. Texture Sheet Animation plays a flipbook grid. Trails for bullets and magic. Lights module: real lights on a ratio of particles, keep it small.
- Renderer: Billboard modes or Mesh (the mesh needs Read/Write enabled). URP materials: Particles Unlit, Simple Lit, Lit, or a Shader Graph.
- Sub Emitters module: spawn another system on Birth, Collision, Death, Trigger or Manual (`ParticleSystem.TriggerSubEmitter`), optionally inheriting color, size, rotation or lifetime.
- Collision module (Planes or World) with Send Collision Messages calls `OnParticleCollision`; the Triggers module calls `OnParticleTrigger`.

## VFX Graph (GPU, needs compute shaders)

- Create > Visual Effects > Visual Effect Graph opens a template picker (default graphs or Learning Templates). Drag the asset into the scene: a GameObject with a Visual Effect component; many objects can share one asset.
- A System is a vertical stack of Contexts: Spawn (how many, when: burst, loop, delay), Initialize (start attributes, Capacity, Bounds), Update (forces, noise, collision, every frame), Output (look; several outputs per system allowed). Blocks inside a Context run top to bottom.
- Operators flow left to right and compute values for Block ports; Space creates nodes. The L/W button on a Context switches Local/World space.
- Blackboard (Shift+1): Properties are Exposed (green dot: shown in the Inspector, settable from C#) or constant; sort them into Categories. Attributes tab: drop on the workspace for Get Attribute, on a Context for a Set Attribute Block; custom attributes get a type.
- Frequent attributes: `position`, `velocity`, `age`, `lifetime`, `color`, `alpha`, `size`, `scale`, `texIndex` (flipbook frame).
- Subgraphs: select nodes > Convert To Subgraph Operator or Block, or create an empty one from the Project window Create menu. Exposed properties are inputs; properties in the Output category are outputs.
- A Block's activation port (bool) switches it per particle; a Block statically off is compiled out.
- The link button in the graph window attaches it to the selected instance: Scene gizmos edit Block values, VFX Control drives playback.

## Samples worth copying

- Learning Templates (Package Manager > Visual Effect Graph > Samples; URP and HDRP, Unity 6+): Contexts & Data Flow, Spawn Context, Capacity Count, Multiple Outputs, Bounds, orientation and rotation, flipbooks, pivots, mesh and texture sampling, collisions, decals, Particle Strips (trails). Start from the closest one.
- VFX Graph Additions: small fire, smoke, sparks, electricity graphs; the Bonfire combines three Subgraphs.
