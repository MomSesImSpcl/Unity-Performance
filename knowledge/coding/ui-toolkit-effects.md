# UI Toolkit filters, blur, shadows, custom materials and custom geometry (`generateVisualContent`)

For effects on `VisualElement`s. Batches in general: [UI Toolkit](ui-toolkit.md#batches-images-and-masks), [rendering](ui-toolkit-rendering.md). Writing the shader: [UI Toolkit shaders](../shader-authoring/ui-toolkit.md).

## Shadows and gradients

- **Shadows**: `box-shadow` (6.7; follows the rectangle, drawn even on a transparent element) is cheaper than the `drop-shadow` filter, which needs extra textures and draws.
- **Gradients**: `linear-gradient()`/`radial-gradient()` in USS (6.7) instead of images: [styling](ui-toolkit-styling.md#gradients-gaps-and-draw-order-67).

## Filters and blur

- **Filters**: the element and its subtree render to a texture drawn back as one quad (View Change break); `backdrop-filter` halts the render pass (Immediate Command) and does not work in World Space. In 6.7 the same filter pass of many elements draws in one batch; Panel Settings **Filter Texture Budget** trades GPU memory for fewer filter draws (Automatic chooses; keep it small on low-memory devices).
- **Custom filter passes**: turn on GPU instancing on the pass material, with an instancing variant in the shader, so many elements share one draw. Set values through parameter bindings or `writeParametersCallback` with `FilterParameterWriter` (batchable), not `applySettingsCallback` with a `MaterialPropertyBlock` (one element at a time); `GetOrAddMatrixRef` and its siblings write in place.
- The Profiler module does not report filter draws: use the Frame Debugger and the `UIR.DrawInstancedQuads` marker.

## Custom materials (`-unity-material`)

- **Custom materials** (`-unity-material`): every switch between the default and a custom material breaks the batch. Neighbours batch only with the same material asset and no per-element property values; two assets never batch even with one shader, and an element that sets values (`MaterialDefinition.SetFloat`) never batches. Share one asset, keep its users adjacent in draw order, or use one material with a dynamic branch.
- **Extra Vertex Channels** (Panel Settings) add 16 bytes per channel to every vertex of the panel: leave `None` unless a shader reads them, and set them in the asset (a change after rendering starts rebuilds the panel's render chain).

## Custom geometry (`generateVisualContent`)

- **Custom geometry**: tessellate large `generateVisualContent` meshes in a job: `AllocateTempMesh` and `DrawMesh` on the main thread, then `AddMeshGenerationJob(handle)`; or a `MeshGenerationNode` with `TempMeshAllocator` inside the job. Slices must stay valid until the repaint ends. Small shapes: main thread or `Painter2D`.
