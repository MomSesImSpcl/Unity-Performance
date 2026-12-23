# SRA-19: Outlines, selection and X-ray visibility

Follow [conventions](conventions.md). Choose the geometry/data source rather than treating all outlines as one shader. [Sprite silhouettes](sprite-outlines.md) use a different local/atlas sampling path.

| Route | Contract and reconstruction |
| --- | --- |
| Inverted hull | Extra pass/renderer: front culling, expand along chosen smooth normals; object/world width changes with distance |
| Clip/screen extrusion | Project a valid normal/tangent direction, normalize in screen units, offset clip XY by pixelWidth*2/viewport*clipW; handle degenerate projections |
| Screen edges | Depth/normal/color source → neighborhood differences → threshold/smooth mask → composite outline |
| Selected object mask | Render selected geometry into owned mask/ID/depth → dilate/edge → composite with explicit visible/occluded policy |
| X-ray | Own selected-object pass with deliberate ZTest against scene and mask/depth; limit effect to intended occluded regions |

**Graph:** geometry route adds converted normal offset in Vertex Position and sets supported culling/depth; screen route uses Fullscreen target, offsets neighbor UV by actual input texel size, compares decoded depth/normals, then Lerp scene/outlineColor. A renderer feature/custom pass is needed when the target cannot express the extra draw/data source. [Integration](../shader-authoring/fullscreen.md).

**HLSL edge example:** `edge=max(abs(depthR-depthL),abs(depthU-depthD))`; use linear depth and distance-aware thresholds when the width/contrast must be stable. Normal edges compare vectors in one space. Color edges also detect painted texture detail. Sobel/Roberts neighborhood shape changes the result. Depth/normal silhouettes cannot distinguish every object without IDs.

**Controls:** `_OutlineColor`, `_WidthPixels` >=0, `_DepthThreshold` positive matching units, `_NormalThreshold` [0,2] dot/difference convention, selected ID/mask. Artistic start: 2 px outline, tune at actual resolution. Runtime owns selection membership and masks; stencil must reserve bits with other passes/cards.

Low route: hull with authored smooth extrusion normals; richer: ID/depth-aware screen outline, occlusion styling and stable anti-aliasing. Hard-normal hulls crack; smoothing extrusion data or topology addresses the cause. Lines changing width with distance indicate world-width extrusion. Transparent/missing-depth objects need a separate source.

Verify overlapping selected objects, hard edges, thin meshes, camera distance, MSAA/TAA, dynamic resolution and both XR eyes. X-ray/highlight behavior should respect the game's intended visibility design. [Existing render-state guidance](../shaders/shaderlab-render-state.md).

Sources: [Daniel Ilett fullscreen outlines](https://danielilett.com/2023-03-21-tut7-1-fullscreen-outlines/), [existing outline recipe](../authoring/shaders-recipes.md).
