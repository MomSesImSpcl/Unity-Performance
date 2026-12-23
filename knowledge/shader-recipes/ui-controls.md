# SRA-34: Buttons, bars, radial indicators and highlights

Follow [conventions](conventions.md). Choose [uGUI Canvas](../shader-authoring/ui-canvas.md) or [UITK UI](../shader-authoring/ui-toolkit.md) target. Preserve vertex/element tint, opacity and hierarchy clipping. Layout coordinates, texture UV and output pixels are different inputs.

**Controls:** `_Progress`/`_Hover`/`_Pressed` [0,1], `_Radius`/`_StrokeWidth` layout units, `_FillColor`/`_TrackColor`, `_HighlightPhase`, `_Size` in the exact component/graph contract. Artistic start: 6 layout-unit radius and 1-unit stroke. Installed uGUI helper writes `_RectTransformInfo` Vector4; UITK sample size helper writes `_RectSize`. Do not guess `_RectTransformSize` from stale documentation.

**Graph rounded bar:** layout/local UV → center and multiply element dimensions → rounded-box SDF → fill coverage; local X → threshold Progress → progress mask; Lerp track/fill by mask → multiply SDF coverage and host tint/alpha. HLSL uses `length(max(q,0))+min(max(q.x,q.y),0)-radius` for box field, antialias with fwidth, and the same progress mask. [Shapes](../shader-techniques/sdf-shapes.md).

**Radial:** angle from centered coordinates with declared start/direction → compare normalized angle to Progress; intersect with circle/ring mask. Handle Progress=0/1 explicitly and center singularity. Loading indicator rotates an arc; cooldown reverses/advances fill; health/mana uses gameplay state and a delayed damage bar; selection/hover uses border/rim/sweep with bounded envelope.

**Button:** Hover/Pressed blend base/outline/gradient; a diagonal smooth sweep adds moving highlights within the shape. Press transform animation may belong to the UI element, preserving text layout/hit target. Animated icons use a supported texture/flipbook path. Item rarity/reward reveal uses a protected symbol/color plus [card-like border/transition](card-borders.md).

Runtime owns per-control material/binding where required, updates size after layout and marks UITK repaint after mutation. uGUI IMaterialModifier/stencil materials can replace a base material; update through the correct path. Keep focus/disabled/keyboard interaction visible, not only mouse hover.

Low: native sliced image/fill plus tint; richer: aspect-correct SDF, stroke/sweep and separate text. Verify wide/tall/zero-small rects, DPI, Canvas/panel fade, Mask/RectMask2D/UITK clipping, text and overlapping controls. Elliptical circles/uneven corners indicate wrong aspect/size. [Existing UI guidance](../ui/ui-gpu-cost.md).

Sources: [17.7 UGUI samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-UGUI-Shaders.html), [Unity UI introduction](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/ui-shader-graph/introduction-to).
