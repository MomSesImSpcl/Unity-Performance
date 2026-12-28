# Sprite dissolve, freeze, wobble, refraction, reflection and trails

Start: Sprite Unlit graph, or Sprite Custom Lit when 2D lights matter. Neither has an Emission block: hot edges go into Base Color ([sprite lighting](sprite-lighting.md)). The target applies the renderer tint itself ([sprite color](sprite-color.md)). `localUV` = 0 to 1 over the sprite ([atlas UV](../shader-techniques/atlas-uv.md)).

**Dissolve and burn.** The threshold starts below 0, so nothing glows at rest.
```hlsl
float n = saturate(noise / 0.875);               // Simple Noise, scale 12 on localUV, ends at 0.875
float d = n - lerp(-_Edge, 1.001, _Amount);      // _Edge 0.12
float e = 1 - smoothstep(0, _Edge, d);           // 1 at the cut
c = lerp(c, _Char, smoothstep(0, 0.5, e)) + _Hot * smoothstep(0.55, 1, e);
alpha *= step(0, d);                             // char 0.12 0.05 0.03, hot 2 0.7 0.1 (HDR)
```
Duration 0.8 s. From below: `n = lerp(n, localUV.y, 0.6)`.

**Freeze**, in this order
1. Growth from the feet: `n = lerp(noise, localUV.y, 0.5)`; `g = saturate((_Freeze * 1.2 - n) / 0.2)`.
2. Ice color from brightness `l`: `ice = lerp(float3(0.12, 0.32, 0.62), float3(0.85, 0.97, 1), saturate(l * 2.2))`.
3. Cracks: `v = Voronoi(localUV * 7, 1)`; `ice += 0.35 * (1 - smoothstep(0, 0.06, v.y - v.x))`, function in [templates](../shader-authoring/templates.md), or a line texture.
4. `c = lerp(c, ice, 0.85 * g) + 0.6 * 4 * g * (1 - g)`: the last term is the white frost front.
5. Stop the Animator; thaw by running `_Freeze` back in 0.4 s.

**Poison, gold, stone, shock, fire, curse**, and a look that grows from the point of the hit: [status looks](sprite-status.md).

**Wobble, heat, underwater** (moves the picture, not the outline): `uv.x += sin(localUV.y * 19 + t * 4) * 1.5 * texel.x * anchor`, anchor = `localUV.y` for something that stands. Needs a Full Rect mesh and empty border; return alpha 0 outside the sprite rect.

**Wind on the mesh**: Position (Object) → `x += sin(t * 2 + worldX * 0.6) * 0.08 * h * h` → Vertex Position, `h` = height above the root in units. A Full Rect sprite has 4 corners and only shears; a bend needs more vertices (Custom Outline). Grass and reeds that bend away from a character and swing back: [plants in a side view](../shader-techniques/interaction-fields.md#plants-in-a-side-view-that-bend-away-from-a-character-and-swing-back).

**Refraction (glass, water, shockwave).** The 2D Renderer never fills the Opaque Texture, so Scene Color stays empty. Use its own copy:
1. 2D Renderer asset > Camera Sorting Layer Texture > **Foremost Sorting Layer** = last layer to show through.
2. Put the glass sprite on a later Sorting Layer.
3. Sprite Unlit graph: Texture 2D property, Reference `_CameraSortingLayerTexture`, Scope **Global**. Sample it at Screen Position + `(noise.xy * 2 - 1) * 0.015 * mask`.
4. Multiply by a tint (0.8 0.95 1), Alpha = shape coverage.

Shockwave: offset = `normalize(p) * 0.03 * ring`, `ring = 1 - smoothstep(0, 0.08, abs(length(p) - radius))`.

**Reflection on water**: the same texture, mirrored at the water line (orthographic camera, not rotated):
`uv.y = screenUV.y + (_WaterY - worldPos.y) / unity_OrthoParams.y`, then `uv.x += sin(worldPos.y * 12 + t * 2) * 0.004`. In a graph the divisor is Height of the Camera node. Strength 0.5 at the line, 0 one unit below it. What is off screen cannot be reflected; then use a second, flipped renderer.

**Trail**: afterimages are pooled SpriteRenderers with the same sprite and flip, one every 0.05 s, one color through the flash amount, alpha 0.5 to 0 in 0.3 s, lower Order in Layer. A ribbon is a Trail Renderer: [trails](particle-trails.md).

More: [erosion](../shader-techniques/erosion.md), [flow](../shader-techniques/flow.md). Source: Unity 6.7 Manual, 2D Renderer asset, Camera Sorting Layer Texture.
