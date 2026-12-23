# Custom URP post effect with Render Graph

Open when: writing or reviewing a custom full-screen effect.

Skeleton: [Renderer Features](../authoring/shaders-urp-features.md). [Framebuffer fetch](../shaders/gpu-tile-based.md).

- **Gate before `EnqueuePass`** [DEFAULT]: URP takes `ConfigureInput` and `requiresIntermediateTexture` from every enqueued pass, even one that returns early in `RecordRenderGraph`: depth work, motion vectors, Copy Color, intermediate, Final Blit. In `AddRenderPasses` return when the stack component is null or `!IsActive()`; `IsActive` must cover every visible parameter.
- **Template traps** (Create > Scripting > URP Post-process Volume Scripts): intensity defaults to 1, copied by the build into the Default Volume Profile: it runs on every camera without a Volume; default to 0. `Dispose` uses the pass that `Create` leaves null without a material (throws at player quit): `m_FullScreenPass?.Dispose()`.
- **Materials** [DEFAULT]: `Create` runs on `OnEnable`, `OnValidate` and each renderer build; `Dispose` only at renderer teardown. Create the material if null, `CoreUtils.Destroy` it in `Dispose`, or each call leaks. Serialize a `Shader` field (kept in builds) over `Shader.Find`; build the pass in `Create`.
- **Per frame**: cached property IDs; `static` render lambdas (capturing lambdas and method groups allocate per call); pooled PassData: set every field.
- **The pass**: `AddBlitPass`, or `AddRasterRenderPass` with `Blitter`, into a new texture (camera color descriptor, `clearBuffer = false`), then `resourceData.cameraColor = dst`: no copy back, but breaks camera stacks. `AccessFlags.WriteAll` if full. Per-pixel reads: `SetInputAttachment` (merges on tile); neighbour taps: `UseTexture`.
- **`ConfigureInput` only what is sampled**: Normal adds a depth-normals prepass, Depth a copy (a prepass before After Rendering Opaques), Color the opaque-only Copy Color.
- **Full Screen Pass Renderer Feature**: Fetch Color Buffer (default on) adds a "Copy Color Full Screen" pass and target, then reloads the camera color; off for a blend-only tint or fade, which merges with UberPost. After post (default), both cost an intermediate and Final Blit. A one-tap material cost 0.10 ms at 1080p, 0.44 at 4K, with Requirements Everything 0.42 / 1.08 (GTX 1080 Ti, D3D12, CPU-bound: reads high). No Volume gate: `SetActive(false)` when idle. Tile-Only Mode rejects Fetch Color Buffer, Color, and Depth or Motion without Normal after Before Rendering Opaques.
- **Camera filtering**: `AddRenderPasses` runs for every camera. Skip `CameraType.Preview`, `Reflection`, `!postProcessEnabled`, Overlay cameras for once-per-stack effects, depth-only cameras.
- **History** [HARD RULE]: graph textures die each frame; import an RTHandle. Reset accumulation when it is reallocated (size, format) or on a camera cut.
- **HDR output** [HARD RULE]: with HDR output and post on, passes at or after After Rendering Post Processing tonemap and encode themselves (`cameraData.isHDROutputActive`, `HDROutputUtils`, `HDR_INPUT`); Before Rendering Post Processing needs nothing.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass, https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/graphics-color/hdr/hdr-in-urp/troubleshoot-hdr-custom-pass, com.unity.render-pipelines.universal@17.7.0 Editor/RendererFeatures/NewPostProcessRendererFeature.cs.txt, Runtime/ScriptableRendererFeature.cs, Runtime/RendererFeatures/FullScreenPassRendererFeature.cs
