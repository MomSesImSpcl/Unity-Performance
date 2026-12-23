# SRA-35: UI surfaces, blur, text and transitions

Follow [conventions](conventions.md). Use actual [Canvas](../shader-authoring/ui-canvas.md)/[UITK](../shader-authoring/ui-toolkit.md) targets. UI Toolkit UI Shader Graph renders elements; Filter Shader Graph processes subtrees. Font atlases and vector/gradient element sources are not ordinary artwork textures.

**Properties:** `_TopColor`/`_BottomColor`, `_GradientAngle`, `_BlurRadius` pixels, `_GlassTint`, `_NoiseStrength`, `_Reveal` [0,1], `_TextEffectPhase`. Artistic start: glass tint alpha 0.15 and 4 px blur; output depends on actual background source/resolution. Required assets include an owned background capture/filter input and proper font/SDF data for text.

**Graph surface:** Element Layout/local UV → Dot with gradient direction → Saturate → Lerp colors; mix artwork/noise; apply element/vertex tint, original coverage and hierarchy clipping. A glass panel samples a separately captured/filtered background, then tints/masks it. Overlay Canvas Scene Color is not a guaranteed copy of UI behind the panel; avoid capture feedback. [Fullscreen/filter ownership](../shader-authoring/fullscreen.md).

**Text:** preserve UITK Render Type Branch handling for Solid/Texture/SDF Text/Bitmap Text/Gradient and Sample Element Texture semantics. Gradient can use layout UV; glyph edge/outline/glow must preserve the target's text coverage/scale. uGUI TextMeshPro uses its own SDF shader/material properties, padding and mask/stencil variants; do not assign an arbitrary image shader to TMP and expect correct text. Vertex animation can offset glyph vertices with an owned mesh-data update path; atlas UV is for glyph sampling, not whole-line coordinates.

**HLSL:** color/gradient math transfers, but retain the host's UI/text shader includes, clip/stencil, alpha and font-distance decoding. SDF outline/glow thresholds need the font's distance spread/scale; generic `sample.r>0.5` loses text quality. Separate text from blurred/distorted backgrounds when clarity matters.

**Transitions:** local mask/erosion affects one element; screen wipes/fades belong to a top overlay/fullscreen owner; UI dissolve preserves mask/opacity and explicit endpoints. Animated backgrounds use bounded flow/patterns. Low: standard UI/TMP materials and color; richer: supported UI filter, text-aware graph and staged surfaces.

Runtime tracks layout/scale, material ownership, repaint and cleanup; avoid frame-by-frame font material duplication. Verify font sizes, small text, clipping, parent opacity, DPI, resize and subtree filter order. Missing text often means render-type branches were removed; a blur sampling itself indicates ownership/order failure. [Existing UI cost authority](../ui/ui-gpu-cost.md).

Sources: [Unity UI Shader Graph](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/ui-shader-graph/introduction-to), [17.7 UI samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-UGUI-Shaders.html).
