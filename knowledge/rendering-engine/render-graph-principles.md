## Render Graph principles for Renderer Features

Code skeleton: [Renderer Features](../authoring/shaders-urp-features.md). Pass merging settings and framebuffer fetch: [URP settings](urp-settings.md).

- **Handles, not resources**: all Render Graph APIs use handles (mostly RTHandles for textures; also ComputeBuffers and RendererLists). Real resource references exist only inside a pass's execution code.
- **Declare every pass**: each pass states which resources it reads and writes. The graph builds from scratch every frame (setup, compile, execute), so it can change from frame to frame.
- **Compile step**: passes whose outputs no other pass uses are culled; resource lifetimes are computed. A culled pass never allocates its resources. Passes that use imported textures are never culled.
- **Memory**: a resource is provided just before the first pass that writes it and released after the last pass that reads it, so memory is reused across passes. Creating a resource returns a handle; the memory is provided later, when needed.
- **No persistence between executions**: resources created inside one graph run do not carry to the next frame. For history data (for example a previous-frame buffer), create the resource outside the graph and import it; the graph tracks its dependencies but not its lifetime.
- **Pass merging**: in the Render Graph Viewer (Window > Analysis > Render Graph Viewer) a pass whose output the next pass reads as a regular texture shows "Failed to merge". In Unity's tint example, switching to framebuffer fetch merged three passes (Draw Objects, copy, full screen) into one; the viewer marks such inputs with F. The fix, platform limits and fallback: [URP settings](urp-settings.md). Unity adds that the lower bandwidth can help when bandwidth-bound and generally reduces battery use.
- **Pass types**: only raster passes (`AddRasterRenderPass`) can merge; an `AddUnsafePass` pass never merges and gets less validation, so use it only when you need the `CommandBuffer` API. Use `AddComputePass` for compute work.
- **Fewer passes**: each pass costs CPU time, so do not split passes only to organize code. Reuse URP's Copy Color and Copy Depth results (request them with `ScriptableRenderPass.ConfigureInput`) instead of copying again. Do not use `CommandBuffer.Blit`, `Graphics.Blit` or `RenderingUtils.Blit` in URP passes: they can break XR and do not work with native render passes; use `Blitter`, `AddBlitPass` or `AddCopyPass`.
- **Viewer on a Player**: needs a Development Build with Managed Code Variant Debug or Checked.
- **Samples**: Package Manager > Universal RP > Samples > URP RenderGraph Samples.

Sources: https://unity.com/resources/introduction-to-urp-advanced-creators-unity-6 (p109-110, p118-120), https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/optimize, https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/introduction, https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/customizing-urp/blit-overview
