# Keep color, shadows, depth and motion consistent

Unity 6.7. Choose passes by the active pipeline/renderer and features. Graph-generated passes supply much of the integration; handwritten shaders must implement it deliberately. [Pipeline choice](pipelines.md), [render state](../shaders/shaderlab-render-state.md).

| Consumer | Required surface agreement |
| --- | --- |
| Forward color | The selected renderer's LightMode, lighting model and material/render state |
| Deferred/GBuffer | Correct packing and material flags for that pipeline; arbitrary toon lighting cannot be encoded just by renaming a Forward pass |
| ShadowCaster | Same vertex displacement and alpha clipping; shadow bias/light direction use pipeline helpers |
| DepthOnly | Visible geometry and cutouts agree with color; required when the camera/feature draws a depth prepass rather than relying on a copy |
| Depth normals | Normal space/encoding and pass tag match the consumer; URP paths can require DepthNormals or DepthNormalsOnly |
| Motion vectors | Current and previous transforms/deformation, with the correct camera/object motion contract; external animated globals need previous values too |
| Meta/lightmapping | Albedo/emission supplied for baking where applicable; animated noise should not accidentally bake an arbitrary frame |
| Selection/picking | Editor interaction matches the intended geometry; check when custom passes replace normal rendering |

Share alpha/deformation functions in HLSLINCLUDE or includes instead of maintaining slightly different copies. For Graph, connect deformation to Vertex Position and inspect generated passes; custom code depending on time, buffers or global properties still needs a previous-frame policy. A shadow can follow geometry while its normal/velocity data remains wrong.

URP `UsePass` can reuse a compatible pass only if its property names, constant-buffer layout, clipping and deformation assumptions agree. A generic Lit ShadowCaster is not a correct shadow for a custom waving/dissolving surface. Adapt the versioned target template when those assumptions differ.

Render queues schedule draws; ZWrite/ZTest/Blend/Cull/Stencil configure how they affect buffers. Transparent depth writes are an effect-specific choice and can change sorting/intersection results. Stencil bits may be reserved by the renderer; use its documented masks, not every value from the storage type's full range.

Verify with a receiving plane, a depth/normal debug view, moving camera/object and clipping extremes. Use Frame Debugger to confirm actual pass selection and feature order; a successful color screenshot alone cannot establish companion-pass correctness.

Sources: [ShaderLab pass reference](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/reference/sl-reference/sl-sub-shader-pass), [URP shader implementations](https://github.com/Unity-Technologies/Graphics/tree/6000.7/staging/Packages/com.unity.render-pipelines.universal/Shaders).
