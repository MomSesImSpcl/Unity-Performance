# Compute-driven particles, indirect mesh draws, baked vertex animation

Dispatch sizing and the shared buffer: [Instancing and GPU-driven drawing](../rendering-engine/instancing-gpu-driven.md). Choosing a system: [Particles and VFX](particles-vfx.md).

## When it fits

- Compute suits any heavy task that applies the same calculation to many entities: particles, grass, hair, crowds, flocking. With instanced meshes Unity says tens of thousands of meshes work and, depending on the GPU, a million low-polygon meshes; it gives no numbers for your target, so measure.
- GPU Resident Drawer does not handle Skinned Mesh Renderers, VFX Graph or Particle Systems: [GPU Resident Drawer conditions](../rendering-engine/gpu-resident-drawer-conditions.md).

## Particles as points

- Particle state (position, velocity, life) lives in one `ComputeBuffer` the kernel updates; the vertex-fragment shader reads it as `StructuredBuffer` (it does not write; the kernel does).
- Draw with `Graphics.RenderPrimitives(renderParams, MeshTopology.Points, 1, particleCount)`: vertices per instance 1, instance count = particles. Set a large `RenderParams.worldBounds`. Index the buffer by `SV_InstanceID`.
- **Points are 1 pixel with Direct3D 11 and 12**: a `PSIZE` output changes the size only with other graphics APIs. For particles with a size draw quads: `MeshTopology.Triangles`, 6 vertices per instance, and build the corner from `SV_VertexID` in the vertex shader.
- Respawn in the kernel when life is below 0, using a fast random function (XorShift, its seed passed through a hash first: one step on neighbouring particle indices shows patterns, [hashes](../shaders/hlsl-procedural-math.md)); scale movement by `deltaTime` passed each frame.

## Meshes by indirect draw

1. Create a `GraphicsBuffer` with `Target.IndirectArguments` holding one `IndirectDrawIndexedArgs`: `indexCountPerInstance = mesh.GetIndexCount(0)`, `instanceCount = count`; `SetData` once.
2. Each frame: set time and `deltaTime`, `Dispatch`, then `Graphics.RenderMeshIndirect(renderParams, mesh, argsBuffer)`.
3. In a custom Lit vertex pass, read the instance record by `instanceID`, build a matrix from its position and direction, and multiply the object-space position and normal by it.

## Baked vertex animation (many animated meshes without skinning)

- Bake poses once at start: play the clip in an Animator, step it with zero delta time, call `SkinnedMeshRenderer.BakeMesh`, and store each pose's vertices in one `Vector4` buffer of `vertexCount * numOfFrames` (16 bytes per element).
- Use `numOfFrames = Mathf.ClosestPowerOfTwo(frameRate * length)`; the source says a power of two is more efficient because the value is used so often to index the buffer. That holds only if the code wraps and indexes with masks and shifts (`frame & (numOfFrames - 1)`): compilers turn only constant power-of-two divisors into masks ([integer division](../shaders/hlsl-arithmetic.md)).
- Vertex shader reads `buffer[vertexID * numOfFrames + frame]`; add `SV_VertexID` to the input struct. Optional keyword `FRAME_INTERPOLATION` lerps to the next frame by the fraction of `frame`, at the cost of a second fetch.
- Advance each instance's `frame` in the kernel from its speed, wrapping at `numOfFrames`, so faster movers animate faster.

## Flocking in a kernel

- Separation, alignment and cohesion; only boids within `neighbourDistance` count. Separation weights each neighbour by `1/dist - 1/neighbourDistance`: strong when close, zero at the limit.

Sources: https://unity.com/resources/create-shaders-visual-effects-urp-unity-6 (p21-p22, p129-p150)
