## Instancing and GPU-driven drawing

Priority order and the SRP Batcher: [DrawCalls and batching](drawcalls-batching.md).

- **Dynamic batching**: enable only with many tiny meshes (≤ 300 vertices and ≤ 900 vertex attributes each); otherwise it wastes CPU searching for candidates.
- **Runtime static batching**: for levels built at runtime from non-moving parts, call `StaticBatchingUtility.Combine` once after building.
- **GPU Resident Drawer** needs compute shaders: **[mobile]** unavailable on OpenGL ES-only Android devices (Vulkan/Metal only).
- **Rarely animated skinned meshes**: freeze the pose with `SkinnedMeshRenderer.BakeMesh` and swap to a plain MeshRenderer while idle.
- **[PC]**/**[console]** Graphics Jobs Mode Split (Player > Other Settings; DX12 on Windows, Vulkan) spreads render command work over cores; gains scale with draw call count. Use it instead of the legacy and native modes.
- **GPU Resident Drawer prerequisites**: BatchRendererGroup Variants Keep All compiles extra shader variants, so build times grow. Using the `BatchRendererGroup` API directly also needs unsafe code allowed in Player settings.
- **Procedural instancing**: Unity's grass sample (62,500 blades, M2 MacBook Air) ran at about 20–30 fps as GameObjects under the SRP Batcher, ~50 fps with GPU instancing and 377 fps with `Graphics.RenderMeshPrimitives` (one draw call). Keep per-instance data (e.g. positions) in a `ComputeBuffer` set on the material, and add `#pragma instancing_options procedural:<function>` to the shader (in Shader Graph via a Custom Function node) to read it by `unity_InstanceID`.
- **Compute dispatch**: read the kernel's thread group size with `ComputeShader.GetKernelThreadGroupSizes` and dispatch `Mathf.CeilToInt(count / (float)threadsX)` groups; the last group can overrun, so the kernel must ignore indices `>= count`. Bind one GPU buffer to both the compute shader and the material (`SetBuffer`) and draw from it, with no CPU readback.
