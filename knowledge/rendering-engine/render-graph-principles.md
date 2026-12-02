## Render Graph principles for Renderer Features

Code skeleton: [Renderer Features](../authoring/shaders-urp-features.md). Pass merging settings and framebuffer fetch: [URP settings](urp-settings.md).

- **Handles, not resources**: all Render Graph APIs use handles (mostly RTHandles for textures; also ComputeBuffers and RendererLists). Real resource references exist only inside a pass's execution code.
- **Declare every pass**: each pass states which resources it reads and writes. The graph builds from scratch every frame (setup, compile, execute), so it can change from frame to frame.
- **Compile step**: passes whose outputs no other pass uses are culled; resource lifetimes are computed. A culled pass never allocates its resources.
- **Memory**: a resource is provided just before the first pass that writes it and released after the last pass that reads it, so memory is reused across passes. Creating a resource returns a handle; the memory is provided later, when needed.
- **No persistence between executions**: resources created inside one graph run do not carry to the next frame. For history data (for example a previous-frame buffer), create the resource outside the graph and import it; the graph tracks its dependencies but not its lifetime.
- **Pass merging**: in the Render Graph Viewer (Window > Analysis > Render Graph Viewer) a pass whose output the next pass reads as a regular texture shows "Failed to merge". In Unity's tint example, switching to framebuffer fetch merged three passes (Draw Objects, copy, full screen) into one; the viewer marks such inputs with F. The fix, platform limits and fallback: [URP settings](urp-settings.md). Unity adds that the lower bandwidth can help when bandwidth-bound and generally reduces battery use.
- **Samples**: Package Manager > Universal RP > Samples > URP RenderGraph Samples.

Sources: https://unity.com/resources/introduction-to-urp-advanced-creators-unity-6 (p109-110, p118-120)
