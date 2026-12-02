# VFX Graph data, events and collisions

System choice, capacity, bounds and rendering cost: [Particles and VFX](particles-vfx.md).

## Attributes and blocks

- Most attributes are stored per particle, so memory grows with particle count times attributes. A system stores only the attributes its blocks and operators use (others fall back to a constant default); check what it stores in the **System Attribute Summary** in the Inspector and drop attribute use the effect doesn't need.
- Blocks that are statically inactive (Activation port off) are stripped at compile time and cost nothing at runtime.

## Keep work on the GPU

- Chain systems with **GPU Events** (Trigger Event On Die, Trigger Event Rate, Trigger Event Always) instead of round-tripping through C#.
- **Output Events** to C# (Output Event Handler) carry only the attribute values set in the Spawn context; later changes in the graph never reach the script.
- Many scene objects feeding one graph (positions, colors): pass one **GraphicsBuffer** of structs through a single Blackboard property instead of one exposed property per object.
- Repeated copies of the same effect: VFX Graph **instancing** batches them.

## Baked instead of simulated

- Pre-render expensive simulations (smoke, fire, explosions) into **flipbook** texture sheets and play them back; blend frames with motion vectors so the sheet can be smaller.
- Lit smoke: **six-way lighting** (baked lightmaps from six directions in two textures) reacts to real-time lights without volumetric rendering.

## Collisions

- Prefer primitive **Collision Shape** blocks, or collide against the camera **depth buffer** (fast, on the GPU).
- Use a **Signed Distance Field** only when primitives are not precise enough: detailed meshes need high-resolution 3D textures (memory). Runtime SDF baking is expensive: bake at low resolution, and only every Nth frame.
