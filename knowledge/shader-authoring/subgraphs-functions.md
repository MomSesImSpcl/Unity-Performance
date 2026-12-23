# Reusable Sub Graphs and Custom Functions

Shader Graph 17.7. A reusable block needs a small contract: input/output names, units, coordinate space, value range, supported shader stage, required textures/samplers and target dependencies. Prefer explicit inputs over hidden material/global state.

**Sub Graph**: create one for operations such as UV panning, rounded-box masks, flow phases, foil coordinates or burn edges. Define properties as inputs, connect results to Output ports, save and use the Sub Graph node in a main graph. It does not choose the main graph's pipeline/surface state. Supply master-graph keywords explicitly when a dependency requires them; do not assume nested keyword declarations propagate.

**Custom Function, File mode**: use a project-owned .hlsl include with a guard. Function Name in the node is the base name, e.g. `RoundedMask`; file implementations use the precision suffix:

```hlsl
// Returns an antialiased edge from a signed distance; fragment stage only.
void RoundedMask_float(float Distance, out float Mask)
{
    float width = max(fwidth(Distance), 1e-5);
    Mask = saturate(0.5 - Distance / width);
}
```

Add a Float input `Distance` and Float output `Mask`; select Float precision or also implement `_half` deliberately. File mode does not expand `$precision` into arbitrary source text; String mode supports the node's `$precision` token. Do not suffix the node's Function Name twice.

Texture ports use Graph's Unity texture wrappers in modern Graphs (e.g. `UnityTexture2D`), rather than assuming a bare Texture2D port also carries its sampler. Match the wrapper/type and use its texture/sampler data according to the installed node documentation. Keep include paths/dependencies valid after moving assets.

Functions using scene lighting, camera textures or resource buffers need target includes, keywords and preview fallbacks. `SHADERGRAPH_PREVIEW` can supply a neutral value; it must not hide a missing runtime implementation. Derivatives such as fwidth/ddx/ddy require a valid fragment-stage context, so a Sub Graph using them cannot simply be connected to Vertex Position or compute code.

Check function ports and real graph outputs after import, then compile the target variants and inspect the scene. The sample custom-lighting functions are useful API studies, not a version-independent code generator. [Lighting](custom-lighting.md), [Editor assets](editor-assets.md), [stage constraints](../shaders/shader-stages-interpolators.md).

Source: [Custom Function node 17.7](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Custom-Function-Node.html), [Sub Graph](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Sub-graph.html).
