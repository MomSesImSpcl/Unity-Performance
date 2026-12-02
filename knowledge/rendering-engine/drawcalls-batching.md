# Engine-side optimization: rendering / physics / asset memory (including Unity 6 frontier features)

## 1. DrawCalls and batching (the CPU-side rendering bottleneck)

In priority order, high to low. On modern pipelines (URP/HDRP), reach for these techniques in this sequence:

1. **SRP Batcher** (on by default in URP/HDRP — confirm it hasn't been disabled): merges setup by shader variant; requires materials to use a compatible shader (properties in a CBUFFER). Confirm it's working by looking for "SRP Batch" groupings in the Frame Debugger.
2. **GPU Resident Drawer** (Unity 6, the frontier first choice): enable it in the **Rendering section of the URP/HDRP Asset** (URP requires the rendering path to be Forward+ or Deferred+; HDRP has no such requirement), set BatchRendererGroup Variants to Keep All in Graphics settings, and confirm SRP Batcher is on. Underneath it uses `BatchRendererGroup` to keep the draw data for static GameObject geometry resident on the GPU and merge instances automatically — **saving up to ~50% of CPU rendering submission cost in large scenes** (Unity's own figure: up to 50%), with no code changes and no hand-placed instancing. Caveats: it covers MeshRenderer only (skinned meshes, particles, and VFX Graph are unsupported), and statically batched geometry can't use it (both can coexist in a project, not on the same geometry).
3. **GPU Occlusion Culling** (Unity 6, pairs with the above): uses the previous frame's depth for a Hi-Z test to cull occluded objects on the GPU, **with no baking**, and works in dynamic scenes; addresses overdraw and wasted DrawCalls. Traditional baked occlusion culling still applies to fixed-structure indoor levels.
4. **GPU Instancing**: check Enable Instancing for large numbers of repeats of the same mesh and material (grass, trees, bullet patterns); Shader Graph supports it in URP/HDRP, but on SRP Batcher-compatible shaders the SRP Batcher takes priority and the checkbox has no effect; for procedural mass drawing go straight to `Graphics.RenderMeshInstanced` / `RenderMeshIndirect`.
5. **Static Batching**: the old technique — merges static meshes at the cost of memory (vertex duplication); statically batched geometry can't use GPU Resident Drawer (both can coexist in a project, not on the same geometry).
6. **Atlas and material convergence**: put UI and sprites into a SpriteAtlas; converge the scene's material count (use MaterialPropertyBlock for skinning variants instead of copying materials).

Acceptance metrics: **SetPass Calls** (the most expensive — a shader state change) and **Batches** in Stats/Profiler.

More batching rules:

- **SRP Batcher**: restrict materials to a few compatible shaders (e.g. URP/HDRP Lit and Unlit) with as few keywords and variants as possible; many materials are fine.
- **Lightmaps**: atlas size is a trade-off between texture switching (fewer atlases, fewer draw calls), memory, packing efficiency and loading granularity; see [Lighting and lightmaps](../lighting/lighting-lightmaps.md).
- Dynamic and runtime static batching, GPU Resident Drawer prerequisites, procedural instancing, compute-driven drawing, graphics jobs: [Instancing and GPU-driven drawing](instancing-gpu-driven.md).
