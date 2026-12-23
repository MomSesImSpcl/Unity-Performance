# The shader looks wrong: symptom, cause, fix

Unity 6.7. Open for wrong color, shape or edges. The picture is technically right but looks poor: [render, look, fix](validation.md). Fault only in the UI, the build or on a device: [integration](troubleshoot-integration.md).

**Find the broken step**: return one intermediate value as color and look at it: `return half4(frac(uv), 0, 1);`, `return half4(normalWS * 0.5 + 0.5, 1);`, `return half4(mask.xxx, 1);`. In a graph connect it to Base Color, Material Unlit. Start at the coordinates and stop at the first wrong picture.

| Symptom | Usual cause | Fix |
| --- | --- | --- |
| Magenta | compile error, or a shader for another pipeline | read the messages in the shader's Inspector; URP needs the tag `"RenderPipeline" = "UniversalPipeline"` |
| Cyan | variant is still compiling in the Editor | wait; it is not a fault |
| Invisible, no error | Depth Priming on and the shader has no DepthOnly or DepthNormals pass; or alpha 0, or faces culled | add the [passes](passes.md); test with `Cull Off` and alpha 1 |
| Black | metal without reflections, no light, NaN from `pow` of a negative number or `normalize` of 0 | Reflection Probe or skybox; `pow(max(x, 1e-4), p)`; `SafeNormalize` |
| White, no detail | sum above 1 and bloom, or an unassigned texture (default white) | lower the additive strengths, see [look values](look-values.md); assign the texture |
| Too bright or washed out masks | mask texture imported as sRGB | turn sRGB off |
| Square outline around the shape | alpha not connected, Surface Type Opaque, or the effect does not reach 0 at the edge | Transparent; multiply by a mask that ends before UV 0 and 1 |
| Dark or white fringe | color outside the shape is black or white | Alpha Is Transparency on import, or premultiplied blend |
| Circles are ellipses | UV without aspect | multiply x by width / height, or pass the size |
| Pattern stretched on balls and slopes | UV or one-axis projection | [mapping](../shader-techniques/mapping.md): triplanar, object position |
| Visible seam line in a polar or tiled pattern | mip jump at the UV wrap | `SAMPLE_TEXTURE2D_GRAD` or fixed mip; whole number of repeats |
| Highlight on the wrong side | Main Light Direction sign, normal map green channel, mirrored tangent | Negate in the graph; flip green on import; `tangentWS.w` |
| Shading stays flat on a moved surface | old normals | recompute from two shifted points: [vertex motion](../shader-techniques/vertex-deformation.md) |
| Object vanishes at the screen edge | vertices moved outside the bounds | larger bounds: `renderer.localBounds` |
| Outline torn at hard edges | split normals | smooth normals in the mesh, or a screen-space outline |
| Shadow does not follow dissolve or motion | ShadowCaster and DepthOnly without the same clip or offset | share one function in all passes |
| Shimmering when small or moving | features below one pixel, `step` edges | `smoothstep` with `fwidth`, fade fine detail, mipmaps |
| Transparent parts in wrong order | no depth write, sorting by object center | separate objects, Sorting Priority, or depth pre-pass: [transparency](../shader-techniques/transparency.md) |
| Jitter or steps after minutes, or far from the origin | large float values, `half` for time or position | `float`; `frac(_Time.y * speed)` before use |

Numbers and precision: [numerics](../shaders/shader-numerics.md). Texture sampling: [sampling](../shaders/texture-sampling.md).

Sources: Manual `AsynchronousShaderCompilation-introduction`; URP pass sources; Shader Graph `Main-Light-Direction-Node`.
