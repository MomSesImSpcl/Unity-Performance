# Build a full-screen visual effect

Unity 6.7. Full-screen shading operates on an image/camera buffer, not an ordinary object's material UVs. Choose the [pipeline's integration](../authoring/shaders-urp-features.md) and state when the source image is captured: before/after transparents, before/after post-processing, HDR/tonemapped and camera stack position.

**URP Graph route**: create a Fullscreen Shader Graph. URP Sample Buffer, Source = Blit Source → desired image math → Base Color; output alpha according to the pass/compositing contract. Assign a material to a Full Screen Pass Renderer Feature on the camera's active renderer. Set injection point and request Depth/Normal/Motion only for inputs actually used. Do not substitute Scene Color for the current full-screen source without checking timing.

**Reconstruction example, edge ink**: sample the source/depth/normal at center and chosen neighboring pixel offsets. Convert `_ThicknessPixels` to normalized offsets using the actual source texel size. Compare depth in compatible units and normals in the same encoding/space; combine thresholds into an edge mask; lerp original color to ink with it. [Outline family](../shader-recipes/outlines-selection.md), [depth](../shader-techniques/depth.md).

**HLSL route**: use the pipeline's full-screen/blit vertex and texture helpers, including source scale/bias and XR texture macros. In URP Render Graph, declare source reads/destination writes and schedule a material blit; avoid reading and writing the same texture without the supported mechanism. Keep temporary handles inside their valid graph lifetime. The existing [Renderer Feature overview](../authoring/shaders-urp-features.md) owns the C# integration pattern.

HDRP custom post-processing uses its matching CustomPostProcessVolumeComponent/Render path and injection point; Built-in image-effect callbacks/Graphics.Blit are a different integration. Do not transplant Built-in OnRenderImage into URP. UI Toolkit subtree filters are a separate target too.

Separate the effect formula from the image-processing algorithm/integration. Use existing post-processing guidance for bloom/blur/temporal architecture and [render graph constraints](../rendering-engine/render-graph-principles.md); do not duplicate a complete optimization library inside each recipe.

Test a colored corner grid, camera motion, transparent content, dynamic resolution, camera stacks, scene/game cameras and both stereo eyes when relevant. Expect correct source region, pixel width and injection order; a preview texture cannot establish those properties. Record a fallback when a depth/normal/motion source is unavailable.

Sources: [6.7 Fullscreen Graph reference](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/built-in/shaders-in-universalrp/prebuilt-shader-graphs-urp/fullscreen), [URP Render Graph samples](https://github.com/Unity-Technologies/Graphics/tree/6000.7/staging/Packages/com.unity.render-pipelines.universal/Samples~/URPRenderGraphSamples).
