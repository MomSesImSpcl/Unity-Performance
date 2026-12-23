# Author a uGUI material without losing UI behavior

Unity 6.7 / Shader Graph 17.7. Use a Canvas Graph target supported by the active pipeline, or a handwritten UI shader with the same renderer contract. Assign the material to a Graphic (Image/RawImage); an ordinary MeshRenderer shader does not acquire UI semantics from its name.

Preserve mesh vertex color, inherited alpha, stencil state for Mask, RectMask2D clipping/softness and the target's blend convention. Test nested masks, CanvasGroup fading and disabled/interactable states. Graph Canvas Color is a UI input, distinct from an arbitrary exposed tint. Multiplying alpha twice produces dark edges; replacing vertex alpha can bypass fades.

**Reconstructible shape flow**: element-local coordinates → aspect-correct [rounded-box SDF](../shader-techniques/sdf-shapes.md) → antialiased fill/border masks. Lerp fill/border colors; apply hover/press highlight through its own mask; multiply the target's Canvas tint once and connect final Base Color/Alpha. Keep glow/dissolve masks away from text unless that is intentional.

Define the size/control interface explicitly. For an original graph, `_RectSize` can mean width/height in UI local units; convert pixel radii consistently with Canvas scaling. Update on dimensions/layout changes, not just first enable. In the **installed 17.7 sample**, RectTransformSize instead writes **`_RectTransformInfo` Vector4** (size, scale factor, reference pixels-per-unit) through IMaterialModifier. Some sample documentation names an older `_RectTransformSize`; inspect the component and subgraph actually used.

For per-widget parameters, keep one owned material instance or an intentional UI vertex-data contract. A material shared by several buttons also shares its property values. uGUI can build stencil-modified rendering materials; use its material-modifier/dirty-material lifecycle so size/state values survive rebuilding. Destroy owned clones and preserve materials owned by Mask/other components. [Runtime control](runtime-control.md), [existing UI material context](../ui/ui-gpu-cost.md).

Keep text on a separate unchanged Graphic when only the background changes. TextMeshPro requires its SDF font atlas, glyph metrics, padding and material contract; a generic Canvas image graph is not a drop-in TMP text shader. [UI/text family](../shader-recipes/ui-surfaces-text.md).

Validate Overlay, Screen Space Camera and World Space separately, with actual mask/fade/resize behavior. A material preview or successful mesh bake does not verify its Canvas path.

Sources: [17.7 UGUI samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-UGUI-Shaders.html), [aspect-ratio setup](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-UGUI-Shaders-How-tos-aspect-ratio.html).
