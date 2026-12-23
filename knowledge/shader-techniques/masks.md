# Masks: readable shapes, layers and clipping

Unity 6.7. A mask is a 0 to 1 value that decides where a second look appears. Open for rust, dirt, layered materials, readable patterns, UI and sprite masking.

**Combine**: `lerp(base, layer, mask)`; intersection `a * b`, union `max(a, b)`, cut out `a * (1 - b)`. Import mask textures with sRGB off. Keep the picture's own alpha separate from an effect mask.

**Readable at a distance**
- Contrast: raw noise is gray soup. `smoothstep(0.5 - w, 0.5 + w, n)` with w 0.05 (cut-out paint) to 0.2 (soft stain).
- Coverage: 20 to 40 % of the surface. Near 50 % nobody sees what is pattern and what is ground.
- Size: the main shapes at least 1/10 of the object, and at least 6 pixels on the screen.
- Protect faces, text and icons with an extra mask: `mask *= 1 - 0.8 * protect`.
- Check it as a gray thumbnail 64 pixels high.

**Layers of different size.** Give each scale one job. An object of 1 m at 5 m distance, 60° field of view, 1080 lines, is 187 pixels high:

| Layer | Shapes per meter | Pixels each | Job and strength |
| --- | --- | --- | --- |
| Large | 2 | 94 | decides where, full contrast |
| Medium | 9 | 21 | breaks up the edges, half contrast |
| Fine sparkle | 60 | 3 | 2 to 5 % of the cells, HDR × 4 |

```hlsl
float big = smoothstep(0.4, 0.6, ValueNoise(uv * 2) + 0.25 * (ValueNoise(uv * 9 + 5.3) - 0.5));
float2 g = uv * 60;
float spark = step(0.97, HashInt2(int2(floor(g))).x) * step(length(frac(g) - 0.5), 0.4)
            * saturate(2 - 3 * fwidth(g.x));             // gone below 1.5 pixels per cell
color = lerp(_BaseColor.rgb, _LayerColor.rgb, big) + spark * big * 4;
```

The medium noise is added **before** the threshold, so it shapes the edge; added to the color it would only look dirty. At 10 m every number halves and the sparkle fades out by itself. Functions: [noise](noise.md).

**Height blend**: sand fills the joints first, instead of a see-through mix

```hlsl
float2 h = float2(hA, hB) + float2(1 - paint, paint);    // heights 0..1, paint 0 = A, 1 = B
float2 w = max(h - (max(h.x, h.y) - 0.2), 0);            // 0.2 = softness of the seam
w /= w.x + w.y;                                          // never 0: the higher layer keeps 0.2
```

**Where a mask comes from**: vertex color (one value per vertex, soft); world height `saturate((posWS.y - start) / range)`; up-facing `smoothstep(0.5, 0.8, N.y)` for snow and dust; edges and cavities from a baked map; screen position for scans. [Mapping](mapping.md).

**Clipping by the engine**

| Need | Use |
| --- | --- |
| Window, portal, X-ray | Stencil: the writer renders first (lower queue), Ref equal in both, Comp Equal in the reader |
| Sprites | SpriteMask and the Mask Interaction of the SpriteRenderer |
| uGUI | Mask uses the stencil properties, RectMask2D uses `_ClipRect`: the shader must support both. [uGUI](../shader-authoring/ui-canvas.md) |
| UI Toolkit | overflow of the element. [UI Toolkit](../shader-authoring/ui-toolkit.md) |

Stencil bits are shared by the whole camera; use Read Mask and Write Mask with one free bit. [Render state](../shaders/shaderlab-render-state.md).

**What goes wrong**: rectangle around a sprite (effect mask replaced the alpha instead of multiplying it); layer missing (mask read from a channel that is empty).

[Reveal with a mask](erosion.md), [shapes as masks](sdf-shapes.md).

Sources: [ShaderLab stencil](https://docs.unity3d.com/6000.7/Documentation/Manual/SL-Stencil.html); pixel sizes calculated from the field of view.
