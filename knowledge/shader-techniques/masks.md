# Mask sources, composition and ownership

Unity 6.7. A mask is a scalar with declared range, channel, space and meaning. Separate material coverage, layer selection, emission regions and gameplay state even when packed into one texture.

**Graph:** sample a linear mask texture → Split selected channel → optional Remap/One Minus → Saturate → Lerp(A,B,T). For multiplicative constraints use Multiply; intersection of binary masks is min, union max. A weighted sum requires normalization if weights are intended to partition coverage. Keep the final artwork alpha separate from a foil/color mask.

**HLSL:** `result=lerp(base,layer,saturate(mask*strength))`. Height blend: derive `w=max(height+paintWeight-cutoff,0)` and normalize the layer weights with a guarded denominator; provide a fallback layer for all-zero weights. Height and paint weights need defined ranges. This is an artistic height blend, not a terrain integration implementation by itself.

| Source | Correct anchor / integration |
| --- | --- |
| Texture / vertex color | Declare channel and UV set; vertex density limits spatial detail |
| Object-space plane | Signed `dot(position-origin,normal)`; transform both into one space |
| World zone | Stable world origin/scale, shared by interacting objects |
| Screen region | Correct eye/viewport UV; camera movement changes the projection |
| Stencil | Writer/read reference, read/write masks and ordering; reserve bits with the renderer |
| SpriteMask | Sprite target's supported mask contract and renderer interaction |
| Canvas Mask / RectMask2D | uGUI stencil versus rectangular clip contract; preserve alpha/vertex color |
| UITK clipping | UI target/element hierarchy; unrelated to uGUI stencil property conventions |

Stencil values are shared camera state; using all bits can conflict with deferred/renderer reservations or another card. A writer must run before its reader; overlapping cards may need unique ownership, a texture mask or separate UI hierarchy. [Passes](../shader-authoring/passes.md), [uGUI](../shader-authoring/ui-canvas.md), [UITK](../shader-authoring/ui-toolkit.md).

For non-destructive reveals animate a mask property from runtime/animation. For actual cutout feed coverage into [clipping/erosion](erosion.md) and repeat it in depth/shadow passes. For an invisible layer do not accidentally erase the base layer's alpha. Test white, black, gradients, overlapping writers and hierarchy clipping. A debug view showing mask in grayscale separates coordinate/packing bugs from color blending.

Applications: paint/rust, terrain layers, card readable-text exclusions, shield impacts, sprite selection and UI progress. [Existing render-state guidance](../shaders/shaderlab-render-state.md).

Sources: [ShaderLab stencil](https://docs.unity3d.com/6000.7/Documentation/Manual/SL-Stencil.html), [17.7 UGUI samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-UGUI-Shaders.html).
