# Shaders for uGUI (Canvas)

Unity 6.7 / Shader Graph 17.7. Open for Image, RawImage, buttons, bars and cards on a Canvas. The Canvas expects a contract for tint, fading and masks; a mesh shader on an Image ignores it. TextMeshPro has its own SDF shaders: [UI surfaces and text](../shader-recipes/ui-surfaces-text.md).

**Handwritten**: copy `UguiEffect.shader` with `UiEffectSize.cs` ([templates](templates.md)) and replace only the effect function. The contract it keeps:

| Part | Names |
| --- | --- |
| Mask component | properties `_StencilComp`, `_Stencil`, `_StencilOp`, `_StencilWriteMask`, `_StencilReadMask`, `_ColorMask`, used in the `Stencil` block and `ColorMask [_ColorMask]` |
| RectMask2D | `#pragma multi_compile_local _ UNITY_UI_CLIP_RECT`; `_ClipRect`, `_UIMaskSoftnessX`, `_UIMaskSoftnessY` |
| Graphic color, CanvasGroup alpha | vertex color, multiplied **once** |
| Sprite or texture | `_MainTex` with `[PerRendererData]`, plus `_TextureSampleAdd` |
| State | `ZTest [unity_GUIZTestMode]`, `ZWrite Off`, `Cull Off`, queue Transparent |

**Graph**: Create > Shader Graph > URP > Canvas Shader Graph, or the template **UGUI Canvas Basic** or **UGUI Canvas Meter**. Ready examples (meters, SciFi and Aqua buttons, halftone, hexagon blur): Shader Graph sample **UGUI Shaders**.

- The target multiplies Base Color and Alpha by the Graphic's color and the CanvasGroup alpha itself. Multiply it again in the graph and the tint is squared: a panel at alpha 0.5 shows at 0.25.
- To use the tint yourself (tint only the background, not the border), turn on Graph Settings > **Disable Color Tint** and multiply by the **Canvas Color** Sub Graph.
- Connect straight color, not multiplied by alpha: the target does that at the end. RectMask2D and Mask work without nodes.

**Size and shape.** UV 0 to 1 stretches with the rect, so circles become ellipses. Work in UI units: `p = (uv - 0.5) * _RectSize.xy`, then a [rounded box](../shader-techniques/sdf-shapes.md) with a radius in the same units and `saturate(0.5 - d / fwidth(d))` as edge. `UiEffectSize.cs` writes `_RectSize`; the graph sample's `RectTransformSize` writes `_RectTransformInfo` (size, scale factor, pixels per unit). For a sprite from an atlas or a sliced Image the UV is not 0 to 1: use `_SpriteRect` from the same component.

**Brightness.** Colors above 1 do not fade visibly: white of 1.8 at alpha 0.5 still looks white. Keep UI colors at 1 or below; with a Canvas in Screen Space - Overlay nothing blooms either.

**Values per element.** All Images with one material share its values, and `Mask` renders with a copy of the material. A script that writes to the asset's material therefore changes all elements or none. Change values through a component with `IMaterialModifier`, such as `UiEffectSize.SetFloat`.

**What goes wrong**
- Visible under a Mask, outside a scroll view, or not fading: contract parts are missing; compare with the table.
- Dark edge around the shape: color multiplied by alpha twice.
- Effect is cut off at the border: the quad ends there; make the rect larger than the shape by the glow width.
- Unreadable label: keep text as a separate object above the effect, never inside it.

A preview shows the look only; check Mask, RectMask2D and CanvasGroup in the real Canvas: [render, look, fix](validation.md).

Sources: Shader Graph `CanvasSubTarget.cs`, sample UGUI Shaders; URP `CanvasPass.hlsl`.
