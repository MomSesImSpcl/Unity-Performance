# Reconstruct a Shader Graph deliberately

Unity 6.7 / Shader Graph 17.7. Select the [target](pipelines.md), then its Graph Settings: material model, surface, blend, render face, alpha clipping, depth and applicable stencil/pass overrides. Lit and Unlit have different Master Stack inputs.

1. Define Blackboard properties with stable Reference names, types, units, defaults and useful artist ranges. Expose values needing material control; keep internal constants inside the graph. Use named categories for surface, motion, masks and quality.
2. Supply vertex Position/Normal/Tangent only for deliberate geometry changes. Connect final object-space Position to the Vertex stack. A fragment-only offset changes a texture, not the silhouette or shadow geometry.
3. Work in named groups: coordinates → sample/pattern → mask → shading → output. Record connections as `source.output → destination.input`, including coordinate modes and texture Type. For example `UV0 → Tiling And Offset.UV`, `Time.Time × _ScrollSpeed → Offset`, transformed UV → Sample Texture 2D.UV, RGB × tint → Base Color.
4. For transparent Unlit, send the intended straight/premultiplied color and alpha to the target's matching blend configuration. For clipping, Alpha and Alpha Clip Threshold define visibility; use the same material logic in generated depth/shadow passes.
5. For Lit, route albedo to Base Color, normal data through the correct normal interpretation, metallic/specular/smoothness to their intended blocks and glow to Emission. A numeric mask is linear data; a painted color is usually sRGB. [Material inputs](materials.md).
6. Reuse [Sub Graphs/Custom Functions](subgraphs-functions.md), give them explicit input spaces/units, and check generated code for uncertain behavior. Preview lighting/resources differ from the actual scene.

Precision is a graph/node contract, not an artistic quality slider. Read existing [precision](../shaders/hlsl-precision.md) when large coordinates, depth or small mask edges need it. Boolean properties, Branch nodes and keywords are distinct; [existing Graph semantics](../shaders/shader-graph-performance.md) explain them without requiring new optimization rules.

Use the installed Node Reference and Feature Examples to inspect a node's actual ports and defaults. Graph asset JSON/record layouts are implementation details; author through the Editor or adapt a versioned template via supported asset/material APIs. [Generation](editor-assets.md).

Sources: [Shader Graph creation](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom/shader-graph), [Node Reference samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Node-Reference.html).
