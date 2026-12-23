# Shaders for sprites (SpriteRenderer, Tilemap)

Unity 6.7 / URP 17.7. Open for the host rules: which target, tint, flip, light, values per sprite. Coordinates inside an atlas: [atlas UV](../shader-techniques/atlas-uv.md). Sprites on a Canvas (Image) follow [Canvas rules](ui-canvas.md).

**Choose the target** (Create > Shader Graph > URP)

| Look | Graph | Notes |
| --- | --- | --- |
| flash, outline, dissolve, recolor, glow | Sprite Unlit | works with the 2D and the Universal Renderer |
| normal 2D light | Sprite Lit | needs the 2D Renderer and a Light 2D, otherwise black |
| light bands, emission in the dark | Sprite Custom Lit | you add the light with **Sample Light Texture** (Input > 2D): [sprite lighting](../shader-recipes/sprite-lighting.md) |

**Handwritten**: copy `UrpSprite.shader` with `SpriteUvRect.cs` ([templates](templates.md)).

**Texture**: the property needs the Reference name `_MainTex`; the SpriteRenderer fills it. Secondary textures `_NormalMap` and `_MaskTex` are assigned in the Sprite Editor > Secondary Textures and must have the same layout as the sprite.

**Tint once.** The Graph targets multiply by the SpriteRenderer color themselves. Multiply by Vertex Color in the graph as well and the tint and fade are squared. For an effect that must ignore the tint (white hit flash on a red sprite), turn on Graph Settings > **Disable Color Tint** and place the Vertex Color yourself.

**Flip and color in a handwritten shader** arrive per renderer, not in the mesh. Without these lines Flip X, Flip Y and Color do nothing:

```hlsl
#include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
// vertex function
output.positionCS = TransformObjectToHClip(UnityFlipSprite(input.positionOS, unity_SpriteProps.xy));
output.color = input.color * _Color * unity_SpriteColor;
```

**State**: queue Transparent, `Cull Off` (flipping mirrors the mesh), `ZWrite Off`, `Blend One OneMinusSrcAlpha` with color multiplied by alpha, or `Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha` with straight color. Sprite Mask needs nothing in the shader; set Mask Interaction on the renderer.

**Import settings that decide the result**

| Setting | Why |
| --- | --- |
| Mesh Type **Full Rect** | Tight cuts off outline, glow and displaced pixels |
| transparent border as wide as the glow | nothing is drawn outside the mesh |
| Sprite Atlas: Allow Rotation off, Tight Packing off | the local 0 to 1 rectangle is only then true |
| Alpha Is Transparency on | no dark or white fringe |

**Values per sprite**: `MaterialPropertyBlock`, or an own `new Material`; for one number or a small packed color `spriteRenderer.SetShaderUserValue(uint)` (namespace `UnityEngine.U2D`), read as `unity_RendererUserValue`. Every animation frame has another rect in the atlas; `SpriteUvRect.cs` follows it.

**What goes wrong**
- Neighbor sprites appear at the edge: a sample left the sprite's rect; clamp alpha to `_SpriteRect` as the template does.
- Effect is larger or shifted on some frames: raw atlas UV instead of the local one.
- Pattern jumps between batched sprites: object position is not reliable for sprites that Unity batches; use the local UV or the world position.
- Object looks right in the material preview and wrong in the game: the preview has no atlas, no tint and no 2D light.

Recipes: [outline](../shader-recipes/sprite-outlines.md), [color](../shader-recipes/sprite-color.md), [surface](../shader-recipes/sprite-surface.md).

Sources: URP `Shaders/2D/Sprite-Unlit-Default.shader`, `SpriteUnlitPass.hlsl`, `SpriteSubTargetUtility.cs`; Manual `urp/SecondaryTextures`.
