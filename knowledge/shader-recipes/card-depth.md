# Card layers: parallax, art over the frame, flip, window into a scene

Coordinates `p` (card heights) and `s` (view slope): [card foil](card-foil.md). Tilt itself: [card tilt](card-tilt-interaction.md).

**Layered picture.** Cut the art into sky, middle, subject (alpha), then text and frame.
```hlsl
float2 LayerUV(float2 p, float2 s, float depth) { return (p - s * depth) / (_ArtSize * (1 + depth)) + 0.5; }
float4 sky  = SAMPLE_TEXTURE2D(_Sky, sampler_Sky, LayerUV(p, s, 0.15));
float4 mid  = SAMPLE_TEXTURE2D(_Mid, sampler_Mid, LayerUV(p, s, 0.08));
float4 subj = SAMPLE_TEXTURE2D(_Subject, sampler_Subject, LayerUV(p, s, 0.03));
float  shadow = SAMPLE_TEXTURE2D_LOD(_Subject, sampler_Subject, LayerUV(p, s, 0.08) + float2(-0.015, 0.02), 5).a;
float3 rgb = lerp(sky.rgb, mid.rgb, mid.a) * (1 - 0.5 * shadow * (1 - subj.a));
rgb = lerp(rgb, subj.rgb, subj.a);        // then foil, then text and frame at depth 0
```
`_ArtSize` = picture size in `p` units. Positive depth lies behind the card face; negative stands in front.

Sizes that show: at a 15° tilt (`s` 0.27) depth 0.15 moves the sky by 4 % of the card height, 16 px on a 400 px card. A depth of 0.02 moves it 2 px and looks like nothing. The `1 + depth` enlarges the picture so that its edge stays out of view up to `s` 0.5.

Text and frame never shift. If the text slides, it was sampled with a layer UV. One depth map instead of layers: [parallax](../shader-techniques/parallax.md); it stretches at hard outlines, so layers suit characters better.

**Art that leaves the frame.** A shader draws only inside its mesh or rect.
- One mesh or rect, 15 % larger than the card: draw card, then frame, then `rgb = lerp(rgb, subj.rgb, subj.a * over)` with `over = smoothstep(0, 0.02, p.y - _BreakLine)`: the subject covers the frame only above the line. `alpha = max(card, subj.a * over)`.
- Or a second object: uGUI Image after the frame in the Hierarchy, Sprite with a higher Order in Layer, or a quad 0.03 in front of a mesh card, which also gives real parallax.
A shadow of the subject on the frame sells the effect.

**Flip**
- Mesh: rotate 180° about Y in 0.45 s, smoothstep, lifted by 0.2 at the middle. Graph Settings > Render Face **Both**, Is Front Face node → Branch between front and back art; back UV `1 - uv.x`. HLSL: `Cull Off` and `bool front : SV_IsFrontFace`. A card with separate front and back quads needs none of this.
- uGUI and UI Toolkit draw both sides and have no back: swap the content at 90°, `bool back = Vector3.Dot(card.forward, viewDirection) < 0`, and give the back content scale x -1. A simple version: scale x 1 to 0, swap, 0 to 1, 0.15 s each.

**Window into a small 3D scene** (mesh card, URP Forward or Forward+)
1. Window quad: Unlit graph, Graph Settings > **Override Stencil**, Stencil Ref 1, Compare Function Always, Pass Replace; drawn first (render queue 1999), no visible color.
2. Everything in the scene behind it: Lit graph with Override Stencil, Ref 1, Compare Function **Equal**.
3. Depth: the scene stands behind the card face, so the card itself needs a hole there, or the window must write far depth.
Only 0 to 15 are free, one number per visible card; overlapping cards need different ones. Sample: Shader Graph Stencil Override Samples (URP package). uGUI: use Mask or RectMask2D. A cheap room without a scene: UVInteriorCubemap Sub Graph.

Order from back to front: sky, middle, subject shadow, subject, foil, frame, art over the frame, text. More: [frames](card-borders.md), [composition](../shader-authoring/composition.md), [masks](../shader-techniques/masks.md).
