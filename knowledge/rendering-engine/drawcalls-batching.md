# Engine-side optimization: rendering / physics / asset memory (including Unity 6 frontier features)

## 1. DrawCalls and batching (the CPU-side rendering bottleneck)

In priority order, high to low. On modern pipelines (URP/HDRP), reach for these techniques in this sequence:

1. **SRP Batcher** (on by default in URP/HDRP — confirm it hasn't been disabled): merges setup by shader variant; requires materials to use a compatible shader (properties in a CBUFFER). Confirm it's working by looking for "SRP Batch" groupings in the Frame Debugger.
2. **GPU Resident Drawer** (Unity 6, the frontier first choice): enable it in the **Rendering section of the URP/HDRP Asset** (URP requires the rendering path to be Forward+ or Deferred+; HDRP has no such requirement), set BatchRendererGroup Variants to Keep All in Graphics settings, and confirm SRP Batcher is on. Underneath it uses `BatchRendererGroup` to keep the draw data for static GameObject geometry resident on the GPU and merge instances automatically — **saving up to ~50% of CPU rendering submission cost in large scenes** (Unity's own figure: up to 50%), with no code changes and no hand-placed instancing. Caveats: it covers MeshRenderer only (skinned meshes, particles, and VFX Graph are unsupported), and it's an either/or evaluation against Static Batching.
3. **GPU Occlusion Culling** (Unity 6, pairs with the above): uses the previous frame's depth for a Hi-Z test to cull occluded objects on the GPU, **with no baking**, and works in dynamic scenes; addresses overdraw and wasted DrawCalls. Traditional baked occlusion culling still applies to fixed-structure indoor levels.
4. **GPU Instancing**: check Enable Instancing for large numbers of repeats of the same mesh and material (grass, trees, bullet patterns); for procedural mass drawing go straight to `Graphics.RenderMeshInstanced` / `RenderMeshIndirect`.
5. **Static Batching**: the old technique — merges static meshes at the cost of memory (vertex duplication); an either/or evaluation against GPU Resident Drawer.
6. **Atlas and material convergence**: put UI and sprites into a SpriteAtlas; converge the scene's material count (use MaterialPropertyBlock for skinning variants instead of copying materials).

Acceptance metrics: **SetPass Calls** (the most expensive — a shader state change) and **Batches** in Stats/Profiler.

More batching rules:

- **SRP Batcher**: restrict materials to a few compatible shaders (e.g. URP/HDRP Lit and Unlit) with as few keywords and variants as possible; many materials are fine.
- **Dynamic batching**: enable only with many tiny meshes (≤ 300 vertices and ≤ 900 vertex attributes each); otherwise it wastes CPU searching for candidates.
- **Runtime static batching**: for levels built at runtime from non-moving parts, call `StaticBatchingUtility.Combine` once after building.
- **Lightmaps**: bake at the largest atlas size that fits memory; fewer lightmaps mean fewer material state changes.
- **GPU Resident Drawer** needs compute shaders: **[mobile]** unavailable on OpenGL ES-only Android devices (Vulkan/Metal only).
- **Rarely animated skinned meshes**: freeze the pose with `SkinnedMeshRenderer.BakeMesh` and swap to a plain MeshRenderer while idle.
- **[PC]**/**[console]** Graphics Jobs Mode Split (Player > Other Settings; DX12 on Windows, Vulkan) spreads render command work over cores; gains scale with draw call count. Use it instead of the legacy and native modes.
