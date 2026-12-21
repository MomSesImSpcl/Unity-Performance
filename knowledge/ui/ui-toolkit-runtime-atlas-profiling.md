## UI Toolkit runtime: usage hints, dynamic atlas, platform limits, profiling

Extends [UI Toolkit performance](ui-toolkit.md).

### Usage hints

- `UsageHints` values: `DynamicTransform`, `GroupTransform`, `MaskContainer`, `DynamicColor`. They can cut draw calls and avoid geometry regeneration. `DynamicColor` reads colors from a GPU buffer, so color changes skip mesh regeneration; color transitions add it automatically, and a mesh modifier cancels it unless registered with `MeshModifierOptions.NoVertexColorAccess`. Set hints at edit time or before the element joins a panel: a transition that adds a missing hint regenerates the render data of the element and its children for a frame.
- **`DynamicTransform`** sends transform updates to the GPU instead of rebuilding the mesh on the CPU. Set in UI Builder, UXML (`usage-hints="DynamicTransform"`) or C#. Animation rules: [UI Toolkit performance](ui-toolkit.md).

### Dynamic atlas

- Textures used together should share an atlas so they do not break batches. Sprite Atlas = manual control; dynamic atlas = textures added and removed automatically as elements reference them.
- It starts at a minimum size and doubles horizontally or vertically up to the maximum (Panel Settings > Dynamic Atlas Settings). **On low-memory devices** set a lower maximum than the default (the manual's example: 2048 px instead of 4096 px).
- Filters (Dynamic Atlas Settings > Active Filters) decide which textures enter. Check in the Frame Debugger that textures enter the atlas; texture changes break batches.
- Custom filter: `PanelSettings.dynamicAtlasSettings.customFilter = (Texture2D t, ref DynamicAtlasFilters f) => ...`, e.g. `f &= ~DynamicAtlasFilters.Size` for one large texture. Set it in `OnEnable`, back to `null` in `OnDisable`.

### Platform and mesh limits

- **[mobile] [web]** Some Android devices and the Web platform cannot partially patch index buffers: UI Toolkit still works but may slow down. Limit simultaneously animated elements and profile on the target device.
- Changing an element's width or height rebuilds its geometry, and tessellation is expensive. When animating, textures or 2D sprites instead of rounded corners and borders perform better, at the cost of flexibility and reuse.

### Profiling

- The UI Toolkit Details Profiler module charts per frame: Batches, Draw Calls, Vertices, Indices, Hierarchy Changes, Panel Changes, Visual Element Count and Event Count.
- Per batch it gives the **Breaking Reason**: Default Material Change, Immediate Command, Material Change, Page Change, Ranges Buffer Full, Render Chain Cut, Scissor Change, Stencil Ref Change, Texture Slots Exhausted, View Change. Select a panel to see how often each reason occurred that frame.
- Panels process changes in a deferred pass, so one user action can register several changes.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-performance-consideration-runtime/uie-use-usage-hints-to-reduce-draw-calls-and-geometry-regeneration, https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-performance-consideration-runtime/uie-control-textures-of-the-dynamic-atlas, https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-performance-consideration-runtime/uie-platform-and-mesh, https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/uielements/uie-test-ui/profile-ui/profiler-details-module-reference
