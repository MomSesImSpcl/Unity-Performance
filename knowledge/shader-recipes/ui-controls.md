# Buttons, frames, selection and reward highlights in UI

Meters, cooldowns and loading arcs: [UI meters](ui-meters.md). Glass and backgrounds: [UI surfaces](ui-surfaces-text.md).

**Host decides who applies tint and fade**

| | uGUI: Canvas target | UI Toolkit: UI target (URP only) |
| --- | --- | --- |
| Tint and alpha | the target multiplies Image color and CanvasGroup alpha after the graph, then clips and premultiplies. Connect plain color and your shape coverage only | the target applies clipping and element opacity; the tint does belong in the graph (Element Tint node or the Default nodes) |
| Own use of the tint | Graph Settings > **Disable Color Tint** on, then the Canvas Color Sub Graph once | |
| Size | `_RectTransformInfo` (width, height, canvas scale, pixels per unit) from the sample component RectTransform Size; `_RectSize` in the template | `_RectSize` from the sample's ElementSizeBinding |
| State | `_State`: 0 normal, 1 highlighted, 2 pressed, 3 selected, 4 disabled | same |

Multiplying the Canvas color a second time fades a 0.5 panel to 0.25. UI highlights stay at 1 or below: 1.8 at panel alpha 0.5 is still 0.9 and does not look faded. `-unity-material` is inherited: give child elements `-unity-material: none`.

**Start from a sample** (Package Manager > Shader Graph > UGUI Shaders or UI Toolkit Shaders): Simple Button, Aqua Button, SciFi Button, Tab Button; Sub Graphs Rectangle, Pill, Anti-Aliasing, Animated Sheen, Selectable State Compare.

**Button in one fragment** (units of the rect)
```hlsl
float2 p = (uv - 0.5) * _RectSize.xy;                // UI units, not 0..1
float d  = SdRoundedBox(p, _RectSize.xy * 0.5 - _Margin, _Radius);
float px = max(fwidth(d), 1e-4);
float fill = saturate(0.5 - d / px);
float stroke = saturate(0.5 - (abs(d + _Stroke * 0.5) - _Stroke * 0.5) / px);
float glow = pow(saturate(1 - max(d, 0) / _Margin), 2) * _Glow;
float3 c = lerp(_Bottom, _Top, uv.y) * lerp(1, 0.8, _Pressed);
c = lerp(c, _Line, stroke);
c = lerp(_GlowColor, c, fill);
float alpha = max(fill, glow);
```
`SdRoundedBox`: [templates](../shader-authoring/templates.md). Start: radius 12, stroke 2, bottom 0.75 of top, `_Margin` 16. The glow lies inside the rect, so make the rect larger than the visible button by `_Margin` and set Raycast Padding to the same amount.

**States** (ease each value over 0.1 s)

| State | Change |
| --- | --- |
| Hover, focus | glow 0.5, stroke color to accent, scale 1.03 |
| Pressed | brightness 0.8, glow 0, content 2 units down |
| Selected | steady stroke 3, glow 0.35 |
| Disabled | saturation 0, alpha 0.5, no motion |

Give keyboard and gamepad focus the same look as hover.

**Sweep over a button**: 0.6 s, then 4 s pause, strength 0.3: [card borders](card-borders.md) has the sweep, the light running around a frame and the glow.

**Marching selection frame**: `dash = step(0.5, frac(Lap(p) * count - t * 1.5))` on the stroke, count about lap length / 16.

**Reward reveal**: rays behind the item, `ray = smoothstep(0.35, 0.65, 0.5 + 0.5 * cos(angle * 12 + t * 0.6)) * saturate(1 - r)`, strength 0.35; item scales 0.6 to 1.1 to 1 in 0.35 s; one sweep.

**Rarity**: background gradient in the rarity color, plus a symbol or number of stars. Color alone fails for color-blind players.

Hand-written uGUI shader: keep the template's `_Stencil` properties, `_ClipRect` code and keyword `UNITY_UI_CLIP_RECT`, or Mask and RectMask2D stop working.

Host details: [uGUI](../shader-authoring/ui-canvas.md), [UI Toolkit](../shader-authoring/ui-toolkit.md).
