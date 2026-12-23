# Sub Graphs and Custom Functions

Shader Graph 17.7. Open to reuse a node group or to put HLSL into a graph.

**Sub Graph**: select nodes > right-click > Convert To > Sub-graph, or Create > Shader Graph > Sub Graph. Blackboard properties become inputs, the Output node's ports become outputs. Set the menu path in its Graph Settings (`Custom/Shapes`). Good candidates: UV panning, rounded box, dissolve edge, tone steps.

A Sub Graph that uses `ddx`, `ddy`, `fwidth`, DDXY or a Sample Texture 2D with automatic mip works only in the fragment stage, not before Vertex Position. For a vertex effect use Sample Texture 2D LOD.

**Keywords in Sub Graphs** (Boolean Keyword, Enum Keyword) reach the main graph. A keyword of type Shader Feature gets no variants from there unless **Promote to final Shader** is on (select the keyword in the Sub Graph, Graph Inspector > Node Settings).

**Custom Function node, Type File**: one `.hlsl` with include guard, both precisions. In the node enter Name `RoundedMask` **without** suffix and add the ports in the same order as the parameters.

```hlsl
#ifndef ROUNDED_MASK_INCLUDED
#define ROUNDED_MASK_INCLUDED

void RoundedMask_float(float Distance, out float Mask)
{
    Mask = saturate(0.5 - Distance / max(fwidth(Distance), 1e-5));
}

void RoundedMask_half(half Distance, out half Mask)
{
    Mask = saturate(0.5 - Distance / max(fwidth(Distance), 1e-3));
}
#endif
```

- Texture port: the parameter is `UnityTexture2D Tex`. Sample with `SAMPLE_TEXTURE2D(Tex.tex, Tex.samplerstate, UV)`; size in `Tex.texelSize`. A bare `Texture2D` does not compile against the port.
- `#ifdef SHADERGRAPH_PREVIEW` returns a fixed value where the preview has no lights or camera textures.
- Type String takes only the function body; there `$precision` is replaced, in a file it is not.

**Reflected function**: the same HLSL file as a real node in the Create Node menu, no manual ports:

```hlsl
#include "ShaderApiReflectionSupport.hlsl"

///<funchints>
///     <sg:ProviderKey>Studio.RoundedMask</sg:ProviderKey>
///     <sg:DisplayName>Rounded Mask</sg:DisplayName>
///     <sg:SearchCategory>Custom/Shapes</sg:SearchCategory>
///</funchints>
UNITY_EXPORT_REFLECTION
float RoundedMask(float distance)
{
    return saturate(0.5 - distance / max(fwidth(distance), 1e-5));
}
```

The ProviderKey is mandatory and should never change: graphs find the function by it, also after its signature changes. `<paramhints name="distance">` blocks set port names, ranges and defaults; examples: `ShaderFunctionReflectionReference.hlsl` in the sample **Node Reference**.

**What goes wrong**
- `undeclared identifier RoundedMask_half`: the node runs in half precision, only `_float` exists.
- `redefinition`: two files declare the same name, or the include guard is missing.
- Magenta after moving the file: the node still points to the old asset; assign Source again.
- Port order swapped: the shader compiles and the picture is wrong.

[Lighting functions](custom-lighting.md), [ready noise and shape functions](templates.md), [create graphs from code](editor-assets.md).

Sources: Shader Graph docs `Custom-Function-Node`, `Sub-graph`, `Keywords`; `ShaderApiReflectionSupport.hlsl`.
