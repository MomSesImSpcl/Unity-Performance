# Reconstruct a Fullscreen Shader Graph effect

Unity 6.7 / Shader Graph 17.7 / URP. Create **Shader Graph > URP > Fullscreen Shader Graph**, not an ordinary surface graph. The renderer feature supplies the source image; the graph does not schedule itself.

**Grayscale with strength:** Blackboard Float `_Blend` [0,1], default 0. URP Sample Buffer, Source Buffer **Blit Source** → Split RGB → Dot Product with Vector3 (0.2126,0.7152,0.0722) → grayscale scalar replicated to RGB. Original RGB into Lerp.A, grayscale into B, Blend into T → Fragment Base Color. Preserve sampled source alpha through the supported output path if alpha matters. Coefficients assume linear Rec.709/sRGB primaries; evaluate the [injection/color domain](color-science.md).

Create a material; assign it to Full Screen Pass Renderer Feature on the camera's active renderer. Set injection deliberately, **Fetch Color Buffer on** for source sampling, Requirements **None** for this color-only effect. Requirements Color is opaque-only data, not the current Blit Source. Set the actual material pass. Turn off Fetch only when the shader truly doesn't sample the image (e.g. supported hardware blend-only overlay).

**Pixel operation:** Screen Position Default XY → Multiply `_LogicalSize` → Floor → Add 0.5 → Divide LogicalSize → URP Sample Buffer.UV. Use the actual source/viewport convention; don't divide already normalized coordinates by W again. For neighbor filters offset by pixel units divided by source dimensions. [Spatial filters](spatial-filters.md), [inputs/masks](masks-inputs.md).

**Depth/normal/motion:** add only the required feature inputs, use the matching node/helper/decoder and declare representation. World reconstruction needs the correct inverse view-projection and raw-depth conversion. A successful normal-map preview is not camera normals. [Depth](depth-world.md).

Reuse Sub Graphs for pure color/mask/UV math; bounded loops can use Custom Function HLSL. Name inputs/outputs and their spaces/units; keep source sampling separate from an abstract scalar function where portability helps. Graph JSON serialization is implementation data, not a supported arbitrary-generation API. Import/compile edited assets through Unity, inspect generated HLSL and verify build variants.

For Volume activation, the built-in feature does not automatically read a custom Volume Float; use [the tested renderer/Volume bridge](renderer-volume.md). Default strength zero must produce identity. Test colored corners, alpha, neutral/active endpoints, aspect, scale and UI inclusion. [Existing pass engineering](../post-processing/custom-postfx-render-graph.md).

Sources: [6.7 low-code example](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/custom-effect-low-code), [Fullscreen reference](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/built-in/shaders-in-universalrp/prebuilt-shader-graphs-urp/fullscreen).
